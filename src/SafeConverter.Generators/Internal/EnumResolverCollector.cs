namespace SafeConverter.Generators.Internal;

/// <summary>
/// 枚举收集器
/// </summary>
internal static class EnumResolverCollector {
    /// <summary>
    /// 收集本编译单元声明的枚举与本库成员使用的外部枚举
    /// </summary>
    public static ImmutableArray<EnumInfo> Collect( Compilation compilation ) {
        if( compilation.GetTypeByMetadataName( EnumResolverNames.ResolverInterface ) == null )
            return ImmutableArray<EnumInfo>.Empty;
        var builder = ImmutableArray.CreateBuilder<EnumInfo>();
        var visited = new HashSet<string>( StringComparer.Ordinal );
        CollectNamespace( compilation, compilation.Assembly.GlobalNamespace, builder, visited );
        return builder.ToImmutable();
    }

    /// <summary>
    /// 递归收集命名空间成员中的枚举
    /// </summary>
    private static void CollectNamespace( Compilation compilation, INamespaceSymbol namespaceSymbol, ImmutableArray<EnumInfo>.Builder builder, HashSet<string> visited ) {
        foreach( var member in namespaceSymbol.GetMembers() ) {
            if( member is INamespaceSymbol nestedNamespace ) {
                CollectNamespace( compilation, nestedNamespace, builder, visited );
                continue;
            }
            if( member is INamedTypeSymbol type )
                CollectType( compilation, type, builder, visited );
        }
    }

    /// <summary>
    /// 递归收集类型及其嵌套类型中的枚举,并收集类型成员使用的枚举
    /// </summary>
    private static void CollectType( Compilation compilation, INamedTypeSymbol type, ImmutableArray<EnumInfo>.Builder builder, HashSet<string> visited ) {
        if( type.TypeKind == TypeKind.Enum ) {
            Add( compilation, type, builder, visited );
            return;
        }
        foreach( var nested in type.GetTypeMembers() )
            CollectType( compilation, nested, builder, visited );
        CollectUsed( compilation, type, builder, visited );
    }

    /// <summary>
    /// 收集类型成员定义中使用的枚举
    /// </summary>
    private static void CollectUsed( Compilation compilation, INamedTypeSymbol type, ImmutableArray<EnumInfo>.Builder builder, HashSet<string> visited ) {
        foreach( var member in type.GetMembers() ) {
            switch( member ) {
                case IFieldSymbol field:
                    AddFromType( compilation, field.Type, builder, visited );
                    continue;
                case IPropertySymbol property:
                    AddFromType( compilation, property.Type, builder, visited );
                    continue;
                case IMethodSymbol method:
                    if( method.AssociatedSymbol != null || method.IsImplicitlyDeclared )
                        continue;
                    AddFromType( compilation, method.ReturnType, builder, visited );
                    foreach( var parameter in method.Parameters )
                        AddFromType( compilation, parameter.Type, builder, visited );
                    continue;
            }
        }
    }

    /// <summary>
    /// 从成员类型中逐层解包出枚举并收集,可空、数组与泛型实参递归展开
    /// </summary>
    public static void AddFromType( Compilation compilation, ITypeSymbol type, ImmutableArray<EnumInfo>.Builder builder, HashSet<string> visited ) {
        if( type == null )
            return;
        if( type is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } nullable ) {
            AddFromType( compilation, nullable.TypeArguments[0], builder, visited );
            return;
        }
        if( type is IArrayTypeSymbol array ) {
            AddFromType( compilation, array.ElementType, builder, visited );
            return;
        }
        if( type.TypeKind == TypeKind.Enum ) {
            if( type is INamedTypeSymbol enumType )
                Add( compilation, enumType, builder, visited );
            return;
        }
        if( type is not INamedTypeSymbol named )
            return;
        foreach( var argument in named.TypeArguments )
            AddFromType( compilation, argument, builder, visited );
    }

    /// <summary>
    /// 收集单个枚举,只收集一次且必须能被产物引用
    /// </summary>
    private static void Add( Compilation compilation, INamedTypeSymbol type, ImmutableArray<EnumInfo>.Builder builder, HashSet<string> visited ) {
        if( IsAccessible( compilation, type ) == false )
            return;
        var fullName = GeneratedSource.Full( type );
        var key = ( type.ContainingAssembly?.Name ?? string.Empty ) + "|" + fullName;
        if( visited.Add( key ) == false )
            return;
        builder.Add( BuildEnumInfo( type, fullName ) );
    }

    /// <summary>
    /// 判定枚举能否被产物引用
    /// </summary>
    private static bool IsAccessible( Compilation compilation, INamedTypeSymbol type ) {
        if( type.IsImplicitlyDeclared )
            return false;
        if( IsOpenGenericContainer( type ) )
            return false;
        if( IsFileLocalChain( type ) )
            return false;
        if( compilation.IsSymbolAccessibleWithin( type, compilation.Assembly ) == false )
            return false;
        return IsExternal( compilation, type ) == false || IsPublicChain( type );
    }

    /// <summary>
    /// 枚举是否声明于其它程序集
    /// </summary>
    private static bool IsExternal( Compilation compilation, INamedTypeSymbol type )
        => SymbolEqualityComparer.Default.Equals( type.ContainingAssembly, compilation.Assembly ) == false;

    /// <summary>
    /// 枚举及其各级包含类型是否全部public
    /// </summary>
    private static bool IsPublicChain( INamedTypeSymbol type ) {
        for( var current = type; current != null; current = current.ContainingType ) {
            if( current.DeclaredAccessibility != Accessibility.Public )
                return false;
        }
        return true;
    }

    /// <summary>
    /// 枚举或其包含类型是否为文件局部类型,这类枚举无法被其它文件的产物引用
    /// </summary>
    private static bool IsFileLocalChain( INamedTypeSymbol type ) {
        for( var current = type; current != null; current = current.ContainingType ) {
            if( current.IsFileLocal )
                return true;
        }
        return false;
    }

    /// <summary>
    /// 枚举是否位于未绑定泛型容器内,这类枚举无法以封闭类型引用
    /// </summary>
    private static bool IsOpenGenericContainer( INamedTypeSymbol type ) {
        for( var current = type.ContainingType; current != null; current = current.ContainingType ) {
            if( current.IsGenericType == false )
                continue;
            foreach( var argument in current.TypeArguments ) {
                if( argument is ITypeParameterSymbol )
                    return true;
            }
        }
        return false;
    }

    /// <summary>
    /// 构建枚举信息
    /// </summary>
    private static EnumInfo BuildEnumInfo( INamedTypeSymbol symbol, string fullName ) {
        var members = ImmutableArray.CreateBuilder<EnumMember>();
        foreach( var member in symbol.GetMembers() ) {
            if( member is not IFieldSymbol field || field.ConstantValue == null )
                continue;
            string description = null;
            foreach( var attribute in field.GetAttributes() ) {
                if( attribute.AttributeClass?.ToDisplayString() != EnumResolverNames.DescriptionAttribute )
                    continue;
                if( attribute.ConstructorArguments.Length > 0 )
                    description = attribute.ConstructorArguments[0].Value as string;
            }
            members.Add( new EnumMember( field.Name, description, field.ConstantValue ) );
        }
        var underlyingType = GeneratedSource.Full( symbol.EnumUnderlyingType );
        bool isFlags = symbol.GetAttributes().Any( attribute => attribute.AttributeClass?.ToDisplayString() == "System.FlagsAttribute" );
        return new EnumInfo( fullName, symbol.ContainingAssembly?.Name, underlyingType, isFlags, members.ToImmutable() );
    }
}
