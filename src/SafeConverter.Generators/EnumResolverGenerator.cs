namespace SafeConverter.Generators;

/// <summary>
/// 枚举解析器源生成器
/// </summary>
[Generator]
public sealed class EnumResolverGenerator : IIncrementalGenerator {
    /// <summary>
    /// 生成失败诊断,避免异常以 CS8785 污染编译
    /// </summary>
    private static readonly DiagnosticDescriptor GenerationFailed = new(
        id: "SCGEN001",
        title: "枚举解析器生成失败",
        messageFormat: "为枚举 {0} 生成解析器时发生异常: {1}",
        category: "SafeConverter",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true );

    #region 初始化生成器

    /// <inheritdoc/>
    public void Initialize( IncrementalGeneratorInitializationContext context ) {
        var entries = context.SyntaxProvider
                .CreateSyntaxProvider( IsEntryCall, Transform )
                .Where( static infos => infos.IsEmpty == false )
                .SelectMany( static ( infos, _ ) => infos )
                .Collect()
                .Select( static ( infos, _ ) => new EnumInfoCollection( infos ) );
        var enums = context.CompilationProvider
                .Select( static ( compilation, _ ) => new EnumResolverPipeline( new EnumInfoCollection( Collect( compilation ) ), EnumResolverIgnoreFilter.Read( compilation ) ) );
        var index = context.CompilationProvider
                .Select( static ( compilation, cancellationToken ) => CompilationIndex.From( compilation, cancellationToken ) );
        context.RegisterSourceOutput( entries.Combine( enums ).Combine( index ),
            static ( productionContext, pair ) => Generate( productionContext, pair.Right, pair.Left.Left.Merge( pair.Left.Right.Infos ), pair.Left.Right.Patterns ) );
    }

    /// <summary>
    /// 是否为候选入口调用节点
    /// </summary>
    private static bool IsEntryCall( SyntaxNode node, CancellationToken cancellationToken ) => node is InvocationExpressionSyntax;

    /// <summary>
    /// 从入口方法调用点提取类型实参、所在泛型容器的类型实参与实参类型,收集其中的枚举,用于补收方法体中使用的外部枚举;
    /// 开放泛型容器的类型参数不构成收集
    /// </summary>
    private static ImmutableArray<EnumInfo> Transform( GeneratorSyntaxContext context, CancellationToken cancellationToken ) {
        var compilation = context.SemanticModel.Compilation;
        if( compilation.GetTypeByMetadataName( EnumResolverNames.ResolverInterface ) == null )
            return ImmutableArray<EnumInfo>.Empty;
        if( context.SemanticModel.GetSymbolInfo( context.Node, cancellationToken ).Symbol is not IMethodSymbol method )
            return ImmutableArray<EnumInfo>.Empty;
        if( HasEntryAttribute( method ) == false )
            return ImmutableArray<EnumInfo>.Empty;
        var builder = ImmutableArray.CreateBuilder<EnumInfo>();
        var visited = new HashSet<string>( StringComparer.Ordinal );
        foreach( var typeArgument in method.TypeArguments )
            AddFromType( compilation, typeArgument, builder, visited );
        for( var container = method.ContainingType; container != null; container = container.ContainingType )
            foreach( var typeArgument in container.TypeArguments )
                AddFromType( compilation, typeArgument, builder, visited );
        foreach( var argument in ( (InvocationExpressionSyntax)context.Node ).ArgumentList.Arguments )
            AddFromType( compilation, context.SemanticModel.GetTypeInfo( argument.Expression, cancellationToken ).Type, builder, visited );
        return builder.ToImmutable();
    }

    /// <summary>
    /// 方法或其重写基类是否标记枚举解析入口特性
    /// </summary>
    private static bool HasEntryAttribute( IMethodSymbol method ) {
        var current = method;
        while( current != null ) {
            foreach( var attribute in current.GetAttributes() ) {
                if( attribute.AttributeClass?.ToDisplayString() == EnumResolverNames.EnumParseAttribute )
                    return true;
            }
            current = current.OverriddenMethod;
        }
        return false;
    }

    #endregion

    #region 收集枚举

    /// <summary>
    /// 收集本编译单元声明的枚举与本库成员使用的外部枚举
    /// </summary>
    private static ImmutableArray<EnumInfo> Collect( Compilation compilation ) {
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
    private static void AddFromType( Compilation compilation, ITypeSymbol type, ImmutableArray<EnumInfo>.Builder builder, HashSet<string> visited ) {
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

    #endregion

    #region 生成枚举解析器

    /// <summary>
    /// 生成文件扩展名
    /// </summary>
    private const string GeneratedFileExtension = ".g.cs";

    /// <summary>
    /// 名称桶启用分桶查找的最小成员数
    /// </summary>
    private const int NameBucketThreshold = 8;

    /// <summary>
    /// 枚举数值文本快速解析辅助类
    /// </summary>
    private const string NumericHelperSource = @"
/// <summary>
/// 枚举数值文本快速解析
/// </summary>
internal static class EnumNumericParser {
    /// <summary>
    /// 解析 char 整数
    /// </summary>
    public static bool TryParseInt32( ReadOnlySpan<char> input, out int value ) {
        value = 0;
        if( input.IsEmpty )
            return false;
        int index = 0;
        bool negative = false;
        char first = input[0];
        if( first == '-' ) {
            negative = true;
            index = 1;
        }
        else if( first == '+' ) {
            index = 1;
        }
        ulong limit = negative ? 2147483648UL : int.MaxValue;
        ulong accumulator = 0;
        int start = index;
        for( ; index < input.Length; index++ ) {
            uint digit = (uint)( input[index] - '0' );
            if( digit > 9 )
                return false;
            accumulator = accumulator * 10 + digit;
            if( accumulator > limit )
                return false;
        }
        if( index == start )
            return false;
        value = negative ? (int)( -(long)accumulator ) : (int)accumulator;
        return true;
    }

    /// <summary>
    /// 解析 char 长整数
    /// </summary>
    public static bool TryParseInt64( ReadOnlySpan<char> input, out long value ) {
        value = 0;
        if( input.IsEmpty )
            return false;
        int index = 0;
        bool negative = false;
        char first = input[0];
        if( first == '-' ) {
            negative = true;
            index = 1;
        }
        else if( first == '+' ) {
            index = 1;
        }
        ulong limit = negative ? 9223372036854775808UL : long.MaxValue;
        ulong accumulator = 0;
        int start = index;
        for( ; index < input.Length; index++ ) {
            uint digit = (uint)( input[index] - '0' );
            if( digit > 9 )
                return false;
            if( accumulator > 1844674407370955161UL || ( accumulator == 1844674407370955161UL && digit > 5 ) )
                return false;
            accumulator = accumulator * 10 + digit;
            if( accumulator > limit )
                return false;
        }
        if( index == start )
            return false;
        value = negative ? unchecked( (long)( 0UL - accumulator ) ) : (long)accumulator;
        return true;
    }

    /// <summary>
    /// 解析 UTF-8 整数
    /// </summary>
    public static bool TryParseInt32( ReadOnlySpan<byte> input, out int value ) {
        value = 0;
        if( input.IsEmpty )
            return false;
        int index = 0;
        bool negative = false;
        byte first = input[0];
        if( first == (byte)'-' ) {
            negative = true;
            index = 1;
        }
        else if( first == (byte)'+' ) {
            index = 1;
        }
        ulong limit = negative ? 2147483648UL : int.MaxValue;
        ulong accumulator = 0;
        int start = index;
        for( ; index < input.Length; index++ ) {
            uint digit = (uint)( input[index] - (byte)'0' );
            if( digit > 9 )
                return false;
            accumulator = accumulator * 10 + digit;
            if( accumulator > limit )
                return false;
        }
        if( index == start )
            return false;
        value = negative ? (int)( -(long)accumulator ) : (int)accumulator;
        return true;
    }

    /// <summary>
    /// 解析 UTF-8 长整数
    /// </summary>
    public static bool TryParseInt64( ReadOnlySpan<byte> input, out long value ) {
        value = 0;
        if( input.IsEmpty )
            return false;
        int index = 0;
        bool negative = false;
        byte first = input[0];
        if( first == (byte)'-' ) {
            negative = true;
            index = 1;
        }
        else if( first == (byte)'+' ) {
            index = 1;
        }
        ulong limit = negative ? 9223372036854775808UL : long.MaxValue;
        ulong accumulator = 0;
        int start = index;
        for( ; index < input.Length; index++ ) {
            uint digit = (uint)( input[index] - (byte)'0' );
            if( digit > 9 )
                return false;
            if( accumulator > 1844674407370955161UL || ( accumulator == 1844674407370955161UL && digit > 5 ) )
                return false;
            accumulator = accumulator * 10 + digit;
            if( accumulator > limit )
                return false;
        }
        if( index == start )
            return false;
        value = negative ? unchecked( (long)( 0UL - accumulator ) ) : (long)accumulator;
        return true;
    }
}
";

    /// <summary>
    /// 生成枚举解析器实现与模块初始化器,同一枚举只生成一次,被忽略的枚举跳过
    /// </summary>
    private static void Generate( SourceProductionContext context, CompilationIndex index, EnumInfoCollection collection, EnumResolverIgnoreFilter.IgnorePatterns patterns ) {
        try {
            var filter = new EnumResolverIgnoreFilter( patterns );
            var distinct = new List<EnumInfo>();
            var visited = new HashSet<string>();
            foreach( var info in collection.Items ) {
                if( filter.IsIgnored( TypeNameText.StripGlobal( info.FullName ), info.AssemblyName ) )
                    continue;
                if( visited.Add( ( info.AssemblyName ?? string.Empty ) + "|" + info.FullName ) )
                    distinct.Add( info );
            }
            if( distinct.Count == 0 )
                return;
            var scope = new ImportScope( index, EnumResolverNames.ImportNamespaces, distinct.SelectMany( i => new[] { i.FullName, i.UnderlyingType } ) );
            var fileScope = scope.ForFile( EnumResolverNames.GeneratedNamespace );
            var allocator = new HintNameAllocator( new[] { EnumResolverNames.InitializerClass } );
            var registrations = new List<string>();
            foreach( var info in distinct ) {
                try {
                    var hintName = allocator.Allocate( ClassNameBase( TypeNameText.StripGlobal( info.FullName ) ) );
                    var className = hintName.Substring( 0, hintName.Length - GeneratedFileExtension.Length );
                    context.AddSource( hintName, SourceText.From( Wrap( BuildMetaClass( info, className, fileScope ), fileScope.Imports ), Encoding.UTF8 ) );
                    registrations.Add( BuildAddStatement( info, className, fileScope ) );
                }
                catch( Exception exception ) {
                    context.ReportDiagnostic( Diagnostic.Create( GenerationFailed, Location.None, TypeNameText.StripGlobal( info.FullName ), exception.Message ) );
                }
            }
            var initializer = new StringBuilder();
            GeneratedSource.AppendInitializer( initializer, EnumResolverNames.InitializerClass,
                "枚举解析器源生成初始化器", "注册枚举解析器", registrations );
            context.AddSource( EnumResolverNames.InitializerClass + GeneratedFileExtension, SourceText.From( Wrap( initializer.ToString(), fileScope.Imports ), Encoding.UTF8 ) );
            context.AddSource( "EnumNumericParser" + GeneratedFileExtension, SourceText.From( Wrap( NumericHelperSource, fileScope.Imports ), Encoding.UTF8 ) );
        }
        catch( Exception exception ) {
            context.ReportDiagnostic( Diagnostic.Create( GenerationFailed, Location.None, "<unknown>", exception.Message ) );
        }
    }

    /// <summary>
    /// 取枚举简单名组成产物类名基线,撞名与非法字符由 HintNameAllocator 处理
    /// </summary>
    private static string ClassNameBase( string fullName ) {
        var dot = fullName.LastIndexOf( '.' );
        return ( dot < 0 ? fullName : fullName.Substring( dot + 1 ) ) + "EnumResolver";
    }

    /// <summary>
    /// 生成单个枚举的IEnumResolver实现
    /// </summary>
    private static string BuildMetaClass( EnumInfo info, string className, ImportScope scope ) {
        var enumRef = scope.Reference( info.FullName );
        var underlyingRef = scope.Reference( info.UnderlyingType );
        var enumMetaRef = scope.Reference( "SafeConverter.Enums.IEnumResolver" );
        var enumItemRef = scope.Reference( "SafeConverter.Enums.EnumItem" );
        var enumHelperRef = scope.Reference( "SafeConverter.Enums.EnumHelper" );
        var int128Ref = scope.Reference( "System.Int128" );
        var numberStylesRef = scope.Reference( "System.Globalization.NumberStyles" );
        var cultureInfoRef = scope.Reference( "System.Globalization.CultureInfo" );
        var readOnlySpanRef = scope.Reference( "System.ReadOnlySpan" );
        var iReadOnlyListRef = scope.Reference( "System.Collections.Generic.IReadOnlyList" );
        var stringComparisonRef = scope.Reference( "System.StringComparison" );
        var utf8ParserRef = scope.Reference( "System.Buffers.Text.Utf8Parser" );
        var byValue = new Dictionary<decimal, EnumMember>();
        var itemMembers = new List<EnumMember>();
        var itemValues = new HashSet<decimal>();
        var mapMembers = new List<EnumMember>();
        var byName = new HashSet<string>( StringComparer.Ordinal );
        foreach( var member in info.Members ) {
            if( TryToDecimal( member.Value, out decimal key ) == false )
                continue;
            if( byValue.ContainsKey( key ) == false )
                byValue[key] = member;
            if( itemValues.Add( key ) )
                itemMembers.Add( member );
            if( byName.Add( member.Name ) )
                mapMembers.Add( member );
        }
        var lookupBuckets = mapMembers
            .GroupBy( member => member.Name.Length )
            .OrderBy( group => group.Key )
            .ToArray();
        var utf8Buckets = mapMembers
            .GroupBy( member => Encoding.UTF8.GetByteCount( member.Name ) )
            .OrderBy( group => group.Key )
            .ToArray();
        var builder = new StringBuilder();
        builder.AppendLine( "/// <summary>" );
        builder.AppendLine( $"/// {TypeNameText.StripGlobal( info.FullName )} 枚举解析器" );
        builder.AppendLine( "/// </summary>" );
        builder.AppendLine( $"internal sealed class {className} : {enumMetaRef}<{enumRef}>, {enumMetaRef}<{enumRef}?> {{" );
        builder.AppendLine();
        builder.AppendLine( "    #region IsDefined" );
        builder.AppendLine();
        AppendIsDefined( builder, int128Ref, underlyingRef, byValue, info.IsFlags );
        builder.AppendLine();
        builder.AppendLine( "    #endregion" );
        builder.AppendLine();
        builder.AppendLine( "    #region TryGetName" );
        builder.AppendLine();
        AppendTryGetName( builder, int128Ref, underlyingRef, byValue );
        builder.AppendLine();
        builder.AppendLine( "    #endregion" );
        builder.AppendLine();
        builder.AppendLine( "    #region TryGetDescription" );
        builder.AppendLine();
        AppendTryGetDescription( builder, int128Ref, underlyingRef, byValue );
        builder.AppendLine();
        builder.AppendLine( "    #endregion" );
        builder.AppendLine();
        builder.AppendLine( "    #region GetItems" );
        builder.AppendLine();
        AppendGetItems( builder, iReadOnlyListRef, enumItemRef, itemMembers );
        builder.AppendLine();
        builder.AppendLine( "    #endregion" );
        builder.AppendLine();
        builder.AppendLine( "    #region GetValue" );
        builder.AppendLine();
        AppendGetValue( builder, int128Ref, underlyingRef, enumRef );
        builder.AppendLine();
        builder.AppendLine( "    #endregion" );
        builder.AppendLine();
        builder.AppendLine( "    #region TryGetInstance" );
        builder.AppendLine();
        AppendTryGetInstance( builder, int128Ref, underlyingRef, enumRef );
        builder.AppendLine();
        builder.AppendLine( "    #endregion" );
        builder.AppendLine();
        builder.AppendLine( "    #region TryParseValue" );
        builder.AppendLine();
        AppendTryParseValueChar( builder, int128Ref, readOnlySpanRef, numberStylesRef, cultureInfoRef, enumHelperRef, info.IsFlags );
        builder.AppendLine();
        AppendTryParseNumericChar( builder, underlyingRef, int128Ref, readOnlySpanRef, numberStylesRef, cultureInfoRef );
        builder.AppendLine();
        AppendTryParseNameChar( builder, enumRef, underlyingRef, int128Ref, readOnlySpanRef, stringComparisonRef, lookupBuckets );
        builder.AppendLine();
        if( info.IsFlags ) {
            AppendTryParseCombinationChar( builder, int128Ref, readOnlySpanRef );
            builder.AppendLine();
        }
        AppendTryParseValueUtf8( builder, int128Ref, readOnlySpanRef, enumHelperRef );
        builder.AppendLine();
        AppendTryParseNumericUtf8( builder, underlyingRef, int128Ref, readOnlySpanRef, utf8ParserRef );
        builder.AppendLine();
        AppendTryParseNameUtf8( builder, enumRef, underlyingRef, int128Ref, readOnlySpanRef, enumHelperRef, utf8Buckets );
        builder.AppendLine();
        builder.AppendLine( "    #endregion" );
        builder.AppendLine( "}" );
        builder.AppendLine();
        return builder.ToString();
    }

    /// <summary>
    /// 底层类型是否为无符号
    /// </summary>
    private static bool IsUnsignedUnderlying( string underlyingRef ) {
        return underlyingRef is "byte" or "ushort" or "uint" or "ulong";
    }

    /// <summary>
    /// 生成枚举值范围守卫,越界值不可能命中成员或组合,同时防止窄类型截断误判
    /// </summary>
    private static string BuildRangeGuard( string underlyingRef ) {
        return IsUnsignedUnderlying( underlyingRef )
            ? $"        if( value < 0 || value > {underlyingRef}.MaxValue ) {{"
            : $"        if( value < {underlyingRef}.MinValue || value > {underlyingRef}.MaxValue ) {{";
    }

    /// <summary>
    /// 生成枚举值定义校验方法:范围守卫后按底层类型 switch,精确成员走 or 模式,
    /// Flags 枚举未命中成员时按内联掩码校验合法组合,非 Flags 直接拒绝
    /// </summary>
    private static void AppendIsDefined( StringBuilder builder, string int128Ref, string underlyingRef, Dictionary<decimal, EnumMember> byValue, bool isFlags ) {
        builder.AppendLine( "    /// <inheritdoc />" );
        builder.AppendLine( $"    public bool IsDefined( {int128Ref} value ) {{" );
        builder.AppendLine( BuildRangeGuard( underlyingRef ) );
        builder.AppendLine( "            return false;" );
        builder.AppendLine( "        }" );
        builder.AppendLine( $"        return ({underlyingRef})value switch {{" );
        if( byValue.Count > 0 ) {
            var memberCases = string.Join( " or ", byValue.Values.Select( member => FormatValue( member.Value ) ) );
            builder.AppendLine( $"            {memberCases} => true," );
        }
        if( isFlags ) {
            var maskExpression = byValue.Count == 0
                ? $"{int128Ref}.Zero"
                : string.Join( " | ", byValue.Values.Select( member => FormatValue( member.Value ) ) );
            builder.AppendLine( $"            _ => ( value & ~( {maskExpression} ) ) == {int128Ref}.Zero" );
        } else {
            builder.AppendLine( "            _ => false" );
        }
        builder.AppendLine( "        };" );
        builder.AppendLine( "    }" );
    }

    /// <summary>
    /// 生成枚举值取名称方法:范围守卫后按底层类型 switch
    /// </summary>
    private static void AppendTryGetName( StringBuilder builder, string int128Ref, string underlyingRef, Dictionary<decimal, EnumMember> byValue ) {
        builder.AppendLine( "    /// <inheritdoc />" );
        builder.AppendLine( $"    public bool TryGetName( {int128Ref} value, out string name ) {{" );
        builder.AppendLine( BuildRangeGuard( underlyingRef ) );
        builder.AppendLine( "            name = null;" );
        builder.AppendLine( "            return false;" );
        builder.AppendLine( "        }" );
        builder.AppendLine( $"        name = ({underlyingRef})value switch {{" );
        foreach( var member in byValue.Values )
            builder.AppendLine( $"            {FormatValue( member.Value )} => {DefaultValueFormatter.Quote( member.Name )}," );
        builder.AppendLine( "            _ => null" );
        builder.AppendLine( "        };" );
        builder.AppendLine( "        return name != null;" );
        builder.AppendLine( "    }" );
    }

    /// <summary>
    /// 生成枚举值取描述方法:范围守卫后按底层类型 switch,未声明描述回退枚举名
    /// </summary>
    private static void AppendTryGetDescription( StringBuilder builder, string int128Ref, string underlyingRef, Dictionary<decimal, EnumMember> byValue ) {
        builder.AppendLine( "    /// <inheritdoc />" );
        builder.AppendLine( $"    public bool TryGetDescription( {int128Ref} value, out string description ) {{" );
        builder.AppendLine( BuildRangeGuard( underlyingRef ) );
        builder.AppendLine( "            description = null;" );
        builder.AppendLine( "            return false;" );
        builder.AppendLine( "        }" );
        builder.AppendLine( $"        description = ({underlyingRef})value switch {{" );
        foreach( var member in byValue.Values )
            builder.AppendLine( $"            {FormatValue( member.Value )} => {DefaultValueFormatter.Quote( member.Description ?? member.Name )}," );
        builder.AppendLine( "            _ => null" );
        builder.AppendLine( "        };" );
        builder.AppendLine( "        return description != null;" );
        builder.AppendLine( "    }" );
    }

    /// <summary>
    /// 生成枚举项列表:静态数组按声明顺序保存名称/值/描述,别名同值仅保留首成员,GetItems 直接复用共享数组零分配
    /// </summary>
    private static void AppendGetItems( StringBuilder builder, string iReadOnlyListRef, string enumItemRef, List<EnumMember> members ) {
        builder.AppendLine( "    /// <summary>" );
        builder.AppendLine( "    /// 枚举项列表" );
        builder.AppendLine( "    /// </summary>" );
        builder.AppendLine( $"    private static readonly {enumItemRef}[] _items = new {enumItemRef}[] {{" );
        foreach( var member in members )
            builder.AppendLine( $"        new {enumItemRef}( {DefaultValueFormatter.Quote( member.Name )}, {FormatValue( member.Value )}, {DefaultValueFormatter.Quote( member.Description ?? member.Name )} )," );
        builder.AppendLine( "    };" );
        builder.AppendLine();
        builder.AppendLine( "    /// <inheritdoc />" );
        builder.AppendLine( $"    public {iReadOnlyListRef}<{enumItemRef}> GetItems() {{" );
        builder.AppendLine( "        return _items;" );
        builder.AppendLine( "    }" );
    }

    /// <summary>
    /// 生成枚举实例转底层整数值方法
    /// </summary>
    private static void AppendGetValue( StringBuilder builder, string int128Ref, string underlyingRef, string enumRef ) {
        builder.AppendLine( "    /// <inheritdoc />" );
        builder.AppendLine( $"    public {int128Ref}? GetValue( {enumRef} input ) {{" );
        builder.AppendLine( $"        return ({int128Ref})({underlyingRef})input;" );
        builder.AppendLine( "    }" );
        builder.AppendLine();
        builder.AppendLine( "    /// <inheritdoc />" );
        builder.AppendLine( $"    public {int128Ref}? GetValue( {enumRef}? input ) {{" );
        builder.AppendLine( "        if( input.HasValue == false )" );
        builder.AppendLine( "            return null;" );
        builder.AppendLine( $"        return ({int128Ref})({underlyingRef})input.GetValueOrDefault();" );
        builder.AppendLine( "    }" );
    }

    /// <summary>
    /// 生成枚举值转实例方法:按生成期已知底层类型直接转换,不校验定义
    /// </summary>
    private static void AppendTryGetInstance( StringBuilder builder, string int128Ref, string underlyingRef, string enumRef ) {
        builder.AppendLine( "    /// <inheritdoc />" );
        builder.AppendLine( $"    public bool TryGetInstance( {int128Ref} value, out {enumRef} result ) {{" );
        builder.AppendLine( $"        result = ({enumRef})({underlyingRef})value;" );
        builder.AppendLine( "        return true;" );
        builder.AppendLine( "    }" );
        builder.AppendLine();
        builder.AppendLine( "    /// <inheritdoc />" );
        builder.AppendLine( $"    public bool TryGetInstance( {int128Ref} value, out {enumRef}? result ) {{" );
        builder.AppendLine( $"        result = ({enumRef})({underlyingRef})value;" );
        builder.AppendLine( "        return true;" );
        builder.AppendLine( "    }" );
    }

    /// <summary>
    /// 生成按长度分桶的枚举名称查找方法,名称命中即返回底层值
    /// </summary>
    private static void AppendTryParseNameChar( StringBuilder builder, string enumRef, string underlyingRef, string int128Ref,
            string readOnlySpanRef, string stringComparisonRef, IGrouping<int, EnumMember>[] buckets ) {
        builder.AppendLine( "    /// <summary>" );
        builder.AppendLine( "    /// 按名称解析枚举值" );
        builder.AppendLine( "    /// </summary>" );
        builder.AppendLine( $"    private bool TryParseName( {readOnlySpanRef}<char> input, out {int128Ref} value ) {{" );
        if( buckets.Length > 0 ) {
            builder.AppendLine( "        switch( input.Length ) {" );
            foreach( var bucket in buckets ) {
                var members = bucket.OrderBy( member => ToUnsignedSortKey( member.Value ) ).ToArray();
                builder.AppendLine( $"        case {bucket.Key}:" );
                if( members.Length >= NameBucketThreshold && TryChooseDiscriminator( members, out int position ) )
                    AppendNameDiscriminatedChar( builder, enumRef, underlyingRef, int128Ref, stringComparisonRef, members, position );
                else
                    AppendNameLinearChar( builder, enumRef, underlyingRef, int128Ref, stringComparisonRef, members, "            " );
                builder.AppendLine( "            break;" );
            }
            builder.AppendLine( "        }" );
        }
        builder.AppendLine( "        value = default;" );
        builder.AppendLine( "        return false;" );
        builder.AppendLine( "    }" );
    }

    /// <summary>
    /// 生成按长度分桶的 UTF-8 名称查找方法,非 ASCII 名称按字节精确匹配
    /// </summary>
    private static void AppendTryParseNameUtf8( StringBuilder builder, string enumRef, string underlyingRef, string int128Ref,
            string readOnlySpanRef, string enumHelperRef, IGrouping<int, EnumMember>[] buckets ) {
        builder.AppendLine( "    /// <summary>" );
        builder.AppendLine( "    /// 按 UTF-8 名称解析枚举值" );
        builder.AppendLine( "    /// </summary>" );
        builder.AppendLine( $"    private bool TryParseName( {readOnlySpanRef}<byte> input, out {int128Ref} value ) {{" );
        if( buckets.Length > 0 ) {
            builder.AppendLine( "        switch( input.Length ) {" );
            foreach( var bucket in buckets ) {
                var members = bucket.OrderBy( member => ToUnsignedSortKey( member.Value ) ).ToArray();
                builder.AppendLine( $"        case {bucket.Key}:" );
                if( members.Length >= NameBucketThreshold
                    && members.All( member => IsAsciiName( member ) )
                    && TryChooseDiscriminator( members, out int position ) )
                    AppendNameDiscriminatedUtf8( builder, enumRef, underlyingRef, int128Ref, enumHelperRef, members, position );
                else
                    AppendNameLinearUtf8( builder, enumRef, underlyingRef, int128Ref, enumHelperRef, members, "            " );
                builder.AppendLine( "            break;" );
            }
            builder.AppendLine( "        }" );
        }
        builder.AppendLine( "        value = default;" );
        builder.AppendLine( "        return false;" );
        builder.AppendLine( "    }" );
    }

    /// <summary>
    /// 生成 char 名称线性比较
    /// </summary>
    private static void AppendNameLinearChar( StringBuilder builder, string enumRef, string underlyingRef, string int128Ref,
            string stringComparisonRef, IEnumerable<EnumMember> members, string indent ) {
        foreach( var member in members ) {
            builder.AppendLine( $"{indent}if( input.Equals( {DefaultValueFormatter.Quote( member.Name )}, {stringComparisonRef}.OrdinalIgnoreCase ) ) {{" );
            builder.AppendLine( $"{indent}    value = ({int128Ref})({underlyingRef}){enumRef}.{MemberReference( member.Name )};" );
            builder.AppendLine( $"{indent}    return true;" );
            builder.AppendLine( $"{indent}}}" );
        }
    }

    /// <summary>
    /// 生成 UTF-8 名称线性比较
    /// </summary>
    private static void AppendNameLinearUtf8( StringBuilder builder, string enumRef, string underlyingRef, string int128Ref,
            string enumHelperRef, IEnumerable<EnumMember> members, string indent ) {
        foreach( var member in members ) {
            builder.AppendLine( $"{indent}if( {enumHelperRef}.EqualsAsciiIgnoreCase( input, {DefaultValueFormatter.Quote( member.Name )}u8 ) ) {{" );
            builder.AppendLine( $"{indent}    value = ({int128Ref})({underlyingRef}){enumRef}.{MemberReference( member.Name )};" );
            builder.AppendLine( $"{indent}    return true;" );
            builder.AppendLine( $"{indent}}}" );
        }
    }

    /// <summary>
    /// 生成 char 名称分桶比较
    /// </summary>
    private static void AppendNameDiscriminatedChar( StringBuilder builder, string enumRef, string underlyingRef, string int128Ref,
            string stringComparisonRef, EnumMember[] members, int position ) {
        builder.AppendLine( $"            char key = input[{position}];" );
        builder.AppendLine( "            if( (uint)( key - 'a' ) <= 25 )" );
        builder.AppendLine( "                key = (char)( key - 32 );" );
        builder.AppendLine( "            else if( key >= (char)128 )" );
        builder.AppendLine( "                key = char.ToUpperInvariant( key );" );
        builder.AppendLine( "            switch( key ) {" );
        foreach( var group in members.GroupBy( member => AsciiUpper( member.Name[position] ) ).OrderBy( group => group.Key ) ) {
            builder.AppendLine( $"            case {CharLiteral( group.Key )}:" );
            AppendNameLinearChar( builder, enumRef, underlyingRef, int128Ref, stringComparisonRef, group, "                " );
            builder.AppendLine( "                break;" );
        }
        builder.AppendLine( "            }" );
    }

    /// <summary>
    /// 生成 UTF-8 名称分桶比较
    /// </summary>
    private static void AppendNameDiscriminatedUtf8( StringBuilder builder, string enumRef, string underlyingRef, string int128Ref,
            string enumHelperRef, EnumMember[] members, int position ) {
        builder.AppendLine( $"            byte key = input[{position}];" );
        builder.AppendLine( "            if( (uint)( key - 'A' ) <= 25 )" );
        builder.AppendLine( "                key = (byte)( key + 32 );" );
        builder.AppendLine( "            switch( key ) {" );
        foreach( var group in members.GroupBy( member => AsciiLower( member.Name[position] ) ).OrderBy( group => group.Key ) ) {
            builder.AppendLine( $"            case (byte){CharLiteral( group.Key )}:" );
            AppendNameLinearUtf8( builder, enumRef, underlyingRef, int128Ref, enumHelperRef, group, "                " );
            builder.AppendLine( "                break;" );
        }
        builder.AppendLine( "            }" );
    }

    /// <summary>
    /// 选择名称桶内区分度最高的 ASCII 字符位置
    /// </summary>
    private static bool TryChooseDiscriminator( EnumMember[] members, out int position ) {
        position = -1;
        int length = members[0].Name.Length;
        int bestMaxGroup = int.MaxValue;
        int bestDistinct = 0;
        for( int candidate = 0; candidate < length; candidate++ ) {
            var counts = new Dictionary<char, int>();
            bool ascii = true;
            foreach( var member in members ) {
                char value = member.Name[candidate];
                if( value >= 128 ) {
                    ascii = false;
                    break;
                }
                char key = AsciiLower( value );
                counts.TryGetValue( key, out int count );
                counts[key] = count + 1;
            }
            if( ascii == false || counts.Count < 2 )
                continue;
            int maxGroup = 0;
            foreach( var count in counts.Values ) {
                if( count > maxGroup )
                    maxGroup = count;
            }
            if( maxGroup < bestMaxGroup || ( maxGroup == bestMaxGroup && counts.Count > bestDistinct ) ) {
                bestMaxGroup = maxGroup;
                bestDistinct = counts.Count;
                position = candidate;
            }
        }
        return position >= 0;
    }

    /// <summary>
    /// 名称是否全为 ASCII
    /// </summary>
    private static bool IsAsciiName( EnumMember member ) {
        foreach( char value in member.Name ) {
            if( value >= 128 )
                return false;
        }
        return true;
    }

    /// <summary>
    /// ASCII 小写折叠
    /// </summary>
    private static char AsciiLower( char value ) {
        return value >= 'A' && value <= 'Z' ? (char)( value + 32 ) : value;
    }

    /// <summary>
    /// ASCII 大写折叠
    /// </summary>
    private static char AsciiUpper( char value ) {
        return value >= 'a' && value <= 'z' ? (char)( value - 32 ) : value;
    }

    /// <summary>
    /// char 字面量
    /// </summary>
    private static string CharLiteral( char value ) {
        if( value == '\'' )
            return "'\\''";
        if( value == '\\' )
            return "'\\\\'";
        if( value == '\0' )
            return "'\\0'";
        if( value == '\n' )
            return "'\\n'";
        if( value == '\r' )
            return "'\\r'";
        if( value == '\t' )
            return "'\\t'";
        return "'" + value + "'";
    }

    /// <summary>
    /// 生成 char 枚举值解析方法:首字符分流数值与名称,数值转换后按定义校验;
    /// 仅 Flags 枚举额外尝试逗号分隔的名称/数值组合
    /// </summary>
    private static void AppendTryParseValueChar( StringBuilder builder, string int128Ref, string readOnlySpanRef,
            string numberStylesRef, string cultureInfoRef, string enumHelperRef, bool isFlags ) {
        builder.AppendLine( "    /// <inheritdoc />" );
        builder.AppendLine( $"    public bool TryParseValue( {readOnlySpanRef}<char> input, out {int128Ref} value ) {{" );
        builder.AppendLine( "        value = default;" );
        builder.AppendLine( "        if( input.IsEmpty )" );
        builder.AppendLine( "            return false;" );
        builder.AppendLine( $"        bool numericStart = {enumHelperRef}.IsNumericStart( input[0] );" );
        builder.AppendLine( "        if( numericStart ) {" );
        builder.AppendLine( "            if( TryParseNumeric( input, out value ) ) {" );
        builder.AppendLine( "                if( IsDefined( value ) )" );
        builder.AppendLine( "                    return true;" );
        builder.AppendLine( "                value = default;" );
        builder.AppendLine( "                return false;" );
        builder.AppendLine( "            }" );
        builder.AppendLine( "        }" );
        builder.AppendLine( "        if( TryParseName( input, out value ) )" );
        builder.AppendLine( "            return true;" );
        if( isFlags ) {
            builder.AppendLine( "        if( input.IndexOf( ',' ) >= 0 ) {" );
            builder.AppendLine( "            if( TryParseCombination( input, out value ) && IsDefined( value ) )" );
            builder.AppendLine( "                return true;" );
            builder.AppendLine( "            value = default;" );
            builder.AppendLine( "            return false;" );
            builder.AppendLine( "        }" );
        }
        builder.AppendLine( "        value = default;" );
        builder.AppendLine( "        return false;" );
        builder.AppendLine( "    }" );
    }

    /// <summary>
    /// 生成 UTF-8 枚举值解析方法:ASCII 名称/数值直接解析,逗号组合与非 ASCII 输入统一回退 char 解析器
    /// </summary>
    private static void AppendTryParseValueUtf8( StringBuilder builder, string int128Ref, string readOnlySpanRef, string enumHelperRef ) {
        builder.AppendLine( "    /// <inheritdoc />" );
        builder.AppendLine( $"    public bool TryParseValue( {readOnlySpanRef}<byte> input, out {int128Ref} value ) {{" );
        builder.AppendLine( "        value = default;" );
        builder.AppendLine( "        if( input.IsEmpty )" );
        builder.AppendLine( "            return false;" );
        builder.AppendLine( $"        bool numericStart = {enumHelperRef}.IsNumericStart( input[0] );" );
        builder.AppendLine( "        if( numericStart ) {" );
        builder.AppendLine( "            if( TryParseNumeric( input, out value ) ) {" );
        builder.AppendLine( "                if( IsDefined( value ) )" );
        builder.AppendLine( "                    return true;" );
        builder.AppendLine( "                value = default;" );
        builder.AppendLine( "                return false;" );
        builder.AppendLine( "            }" );
        builder.AppendLine( "        }" );
        builder.AppendLine( "        if( TryParseName( input, out value ) )" );
        builder.AppendLine( "            return true;" );
        builder.AppendLine( "        if( input.IndexOf( (byte)',' ) >= 0 )" );
        builder.AppendLine( $"            return {enumHelperRef}.TryParseUtf8Fallback( this, input, out value );" );
        builder.AppendLine( $"        if( numericStart || {enumHelperRef}.ContainsNonAscii( input ) )" );
        builder.AppendLine( $"            return {enumHelperRef}.TryParseUtf8Fallback( this, input, out value );" );
        builder.AppendLine( "        value = default;" );
        builder.AppendLine( "        return false;" );
        builder.AppendLine( "    }" );
    }

    /// <summary>
    /// 生成 char 底层类型数值解析方法
    /// </summary>
    private static void AppendTryParseNumericChar( StringBuilder builder, string underlyingRef, string int128Ref,
            string readOnlySpanRef, string numberStylesRef, string cultureInfoRef ) {
        builder.AppendLine( "    /// <summary>" );
        builder.AppendLine( "    /// 解析底层类型数值" );
        builder.AppendLine( "    /// </summary>" );
        builder.AppendLine( $"    private bool TryParseNumeric( {readOnlySpanRef}<char> input, out {int128Ref} value ) {{" );
        AppendFastNumeric( builder, underlyingRef );
        builder.AppendLine( $"        if( {underlyingRef}.TryParse( input, {numberStylesRef}.Integer, {cultureInfoRef}.InvariantCulture, out {underlyingRef} numeric ) ) {{" );
        builder.AppendLine( "            value = numeric;" );
        builder.AppendLine( "            return true;" );
        builder.AppendLine( "        }" );
        builder.AppendLine( "        value = default;" );
        builder.AppendLine( "        return false;" );
        builder.AppendLine( "    }" );
    }

    /// <summary>
    /// 生成 UTF-8 底层类型数值解析方法
    /// </summary>
    private static void AppendTryParseNumericUtf8( StringBuilder builder, string underlyingRef, string int128Ref,
            string readOnlySpanRef, string utf8ParserRef ) {
        builder.AppendLine( "    /// <summary>" );
        builder.AppendLine( "    /// 解析底层类型数值" );
        builder.AppendLine( "    /// </summary>" );
        builder.AppendLine( $"    private bool TryParseNumeric( {readOnlySpanRef}<byte> input, out {int128Ref} value ) {{" );
        AppendFastNumeric( builder, underlyingRef );
        builder.AppendLine( $"        if( {utf8ParserRef}.TryParse( input, out {underlyingRef} numeric, out int consumed ) && consumed == input.Length ) {{" );
        builder.AppendLine( "            value = numeric;" );
        builder.AppendLine( "            return true;" );
        builder.AppendLine( "        }" );
        builder.AppendLine( "        value = default;" );
        builder.AppendLine( "        return false;" );
        builder.AppendLine( "    }" );
    }

    /// <summary>
    /// 生成数值快路径:ASCII 符号与数字直接解析,其余输入回退 BCL
    /// </summary>
    private static void AppendFastNumeric( StringBuilder builder, string underlyingRef ) {
        string method;
        string type;
        if( underlyingRef is "int" or "short" or "sbyte" or "byte" or "ushort" ) {
            method = "TryParseInt32";
            type = "int";
        }
        else if( underlyingRef is "long" or "uint" or "ulong" ) {
            method = "TryParseInt64";
            type = "long";
        }
        else {
            return;
        }
        builder.AppendLine( $"        if( EnumNumericParser.{method}( input, out {type} fast ) ) {{" );
        string range = underlyingRef switch {
            "short" => "fast < short.MinValue || fast > short.MaxValue",
            "sbyte" => "fast < sbyte.MinValue || fast > sbyte.MaxValue",
            "byte" => "fast < 0 || fast > byte.MaxValue",
            "ushort" => "fast < 0 || fast > ushort.MaxValue",
            "uint" => "fast < 0 || fast > uint.MaxValue",
            "ulong" => "fast < 0",
            _ => null,
        };
        if( range != null ) {
            builder.AppendLine( $"            if( {range} ) {{" );
            builder.AppendLine( "                value = default;" );
            builder.AppendLine( "                return false;" );
            builder.AppendLine( "            }" );
        }
        builder.AppendLine( "            value = fast;" );
        builder.AppendLine( "            return true;" );
        builder.AppendLine( "        }" );
    }

    /// <summary>
    /// 生成 char 逗号分隔名称/数值组合解析方法:逐段去除空白后按名称或数值解析并位或,
    /// 末位分隔符与空段视为非法,最终值由调用方统一做定义校验
    /// </summary>
    private static void AppendTryParseCombinationChar( StringBuilder builder, string int128Ref, string readOnlySpanRef ) {
        builder.AppendLine( "    /// <summary>" );
        builder.AppendLine( "    /// 解析逗号分隔的名称/数值组合" );
        builder.AppendLine( "    /// </summary>" );
        builder.AppendLine( $"    private bool TryParseCombination( {readOnlySpanRef}<char> input, out {int128Ref} value ) {{" );
        builder.AppendLine( "        value = default;" );
        builder.AppendLine( "        bool parsed = false;" );
        builder.AppendLine( "        while( input.IsEmpty == false ) {" );
        builder.AppendLine( "            int separator = input.IndexOf( ',' );" );
        builder.AppendLine( "            if( separator == input.Length - 1 ) {" );
        builder.AppendLine( "                value = default;" );
        builder.AppendLine( "                return false;" );
        builder.AppendLine( "            }" );
        builder.AppendLine( $"            {readOnlySpanRef}<char> segment;" );
        builder.AppendLine( "            if( separator < 0 ) {" );
        builder.AppendLine( "                segment = input;" );
        builder.AppendLine( "                input = default;" );
        builder.AppendLine( "            }" );
        builder.AppendLine( "            else {" );
        builder.AppendLine( "                segment = input.Slice( 0, separator );" );
        builder.AppendLine( "                input = input.Slice( separator + 1 );" );
        builder.AppendLine( "            }" );
        builder.AppendLine( "            segment = segment.Trim();" );
        builder.AppendLine( "            if( segment.IsEmpty ) {" );
        builder.AppendLine( "                value = default;" );
        builder.AppendLine( "                return false;" );
        builder.AppendLine( "            }" );
        builder.AppendLine( $"            if( TryParseName( segment, out {int128Ref} named ) ) {{" );
        builder.AppendLine( "                value |= named;" );
        builder.AppendLine( "            }" );
        builder.AppendLine( $"            else if( TryParseNumeric( segment, out {int128Ref} numeric ) ) {{" );
        builder.AppendLine( "                value |= numeric;" );
        builder.AppendLine( "            }" );
        builder.AppendLine( "            else {" );
        builder.AppendLine( "                value = default;" );
        builder.AppendLine( "                return false;" );
        builder.AppendLine( "            }" );
        builder.AppendLine( "            parsed = true;" );
        builder.AppendLine( "        }" );
        builder.AppendLine( "        if( parsed == false ) {" );
        builder.AppendLine( "            value = default;" );
        builder.AppendLine( "            return false;" );
        builder.AppendLine( "        }" );
        builder.AppendLine( "        return true;" );
        builder.AppendLine( "    }" );
    }

    /// <summary>
    /// 取底层值的无符号位模式作为排序键,复现 BCL Enum.GetNames 按无符号值升序的顺序,
    /// 大小写冲突的成员按该顺序先命中,从而与 BCL 忽略大小写解析结果一致
    /// </summary>
    private static ulong ToUnsignedSortKey( object value ) {
        return value switch {
            sbyte v => unchecked( (ulong)(long)v ),
            short v => unchecked( (ulong)(long)v ),
            int v => unchecked( (ulong)(long)v ),
            long v => unchecked( (ulong)v ),
            byte v => v,
            ushort v => v,
            uint v => v,
            ulong v => v,
            _ => unchecked( (ulong)Convert.ToInt64( value, CultureInfo.InvariantCulture ) )
        };
    }

    /// <summary>
    /// 转义枚举成员名中的关键字
    /// </summary>
    private static string MemberReference( string name ) {
        if( SyntaxFacts.GetKeywordKind( name ) != SyntaxKind.None || SyntaxFacts.GetContextualKeywordKind( name ) != SyntaxKind.None )
            return "@" + name;
        return name;
    }

    /// <summary>
    /// 将枚举常量值转为 decimal 值,用于生成期去重与排序
    /// </summary>
    private static bool TryToDecimal( object value, out decimal result ) {
        try {
            result = Convert.ToDecimal( value, CultureInfo.InvariantCulture );
            return true;
        }
        catch {
            result = 0m;
            return false;
        }
    }

    /// <summary>
    /// 将枚举常量值格式化为可隐式转换为 Int128 的数字字面量
    /// </summary>
    private static string FormatValue( object value ) {
        return value switch {
            sbyte v => v.ToString( CultureInfo.InvariantCulture ),
            byte v => v.ToString( CultureInfo.InvariantCulture ),
            short v => v.ToString( CultureInfo.InvariantCulture ),
            ushort v => v.ToString( CultureInfo.InvariantCulture ),
            int v => v.ToString( CultureInfo.InvariantCulture ),
            uint v => v.ToString( CultureInfo.InvariantCulture ) + "U",
            long v => v.ToString( CultureInfo.InvariantCulture ) + "L",
            ulong v => v.ToString( CultureInfo.InvariantCulture ) + "UL",
            _ => Convert.ToString( value, CultureInfo.InvariantCulture )
        };
    }

    /// <summary>
    /// 生成单个枚举的添加语句
    /// </summary>
    private static string BuildAddStatement( EnumInfo info, string className, ImportScope scope )
        => $"{scope.Reference( EnumResolverNames.Catalog )}.Add( typeof( {scope.Reference( info.FullName )} ), new {className}() );";

    /// <summary>
    /// 包裹产物到源生成命名空间
    /// </summary>
    private static string Wrap( string inner, string[] imports ) => GeneratedSource.Wrap( inner, imports, EnumResolverNames.GeneratedNamespace );

    #endregion
}
