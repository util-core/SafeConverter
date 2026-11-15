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
        var int128Ref = scope.Reference( "System.Int128" );
        var systemEnumRef = scope.Reference( "System.Enum" );
        var readOnlySpanRef = scope.Reference( "System.ReadOnlySpan" );
        var stringComparisonRef = scope.Reference( "System.StringComparison" );
        var byValue = new Dictionary<decimal, EnumMember>();
        var groupCount = new Dictionary<string, int>( StringComparer.OrdinalIgnoreCase );
        var mapMembers = new List<EnumMember>();
        var byName = new HashSet<string>( StringComparer.OrdinalIgnoreCase );
        foreach( var member in info.Members ) {
            if( TryToDecimal( member.Value, out decimal key ) == false )
                continue;
            if( byValue.ContainsKey( key ) == false )
                byValue[key] = member;
            groupCount.TryGetValue( member.Name, out int count );
            groupCount[member.Name] = count + 1;
            if( byName.Add( member.Name ) )
                mapMembers.Add( member );
        }
        var lookupBuckets = mapMembers
            .Where( member => groupCount[member.Name] == 1 )
            .GroupBy( member => member.Name.Length )
            .OrderBy( group => group.Key )
            .ToArray();
        var utf8Buckets = lookupBuckets
            .SelectMany( group => group )
            .Where( member => IsAsciiName( member.Name ) )
            .GroupBy( member => member.Name.Length )
            .OrderBy( group => group.Key )
            .ToArray();
        var builder = new StringBuilder();
        builder.AppendLine( "/// <summary>" );
        builder.AppendLine( $"/// {TypeNameText.StripGlobal( info.FullName )} 枚举解析器" );
        builder.AppendLine( "/// </summary>" );
        builder.AppendLine( $"internal sealed class {className} : {enumMetaRef}<{enumRef}>, {enumMetaRef}<{enumRef}?> {{" );
        AppendIsDefined( builder, int128Ref, underlyingRef, byValue, info.IsFlags );
        builder.AppendLine();
        AppendTryGetName( builder, int128Ref, underlyingRef, byValue );
        builder.AppendLine();
        AppendTryGetDescription( builder, int128Ref, underlyingRef, byValue );
        builder.AppendLine();
        AppendTryGetInstance( builder, int128Ref, underlyingRef, enumRef );
        builder.AppendLine();
        AppendNameLookup( builder, enumRef, readOnlySpanRef, stringComparisonRef, lookupBuckets );
        builder.AppendLine();
        AppendUtf8NameLookup( builder, enumRef, readOnlySpanRef, utf8Buckets );
        builder.AppendLine();
        builder.AppendLine( "    /// <summary>" );
        builder.AppendLine( "    /// 解析枚举值" );
        builder.AppendLine( "    /// </summary>" );
        builder.AppendLine( $"    public bool TryParseValue( {readOnlySpanRef}<char> input, out {int128Ref} value ) {{" );
        builder.AppendLine( $"        if( TryParseByName( input, out {enumRef} resolved ) ) {{" );
        builder.AppendLine( $"            value = ({underlyingRef})resolved;" );
        builder.AppendLine( "            return true;" );
        builder.AppendLine( "        }" );
        builder.AppendLine( $"        if( {systemEnumRef}.TryParse<{enumRef}>( input, true, out var result ) ) {{" );
        builder.AppendLine( $"            value = ({underlyingRef})result;" );
        builder.AppendLine( "            return true;" );
        builder.AppendLine( "        }" );
        builder.AppendLine( "        value = default;" );
        builder.AppendLine( "        return false;" );
        builder.AppendLine( "    }" );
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
        builder.AppendLine( "    /// <summary>" );
        builder.AppendLine( "    /// 判断枚举值是否已定义" );
        builder.AppendLine( "    /// </summary>" );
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
        builder.AppendLine( "    /// <summary>" );
        builder.AppendLine( "    /// 获取枚举名称" );
        builder.AppendLine( "    /// </summary>" );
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
        builder.AppendLine( "    /// <summary>" );
        builder.AppendLine( "    /// 获取枚举描述" );
        builder.AppendLine( "    /// </summary>" );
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
    /// 生成枚举值转实例方法:IsDefined 校验后按生成期已知底层类型直接转换
    /// </summary>
    private static void AppendTryGetInstance( StringBuilder builder, string int128Ref, string underlyingRef, string enumRef ) {
        builder.AppendLine( "    /// <summary>" );
        builder.AppendLine( "    /// 校验枚举值并转换为实例,未定义返回 false" );
        builder.AppendLine( "    /// </summary>" );
        builder.AppendLine( $"    public bool TryGetInstance( {int128Ref} value, out {enumRef} result ) {{" );
        builder.AppendLine( "        result = default;" );
        builder.AppendLine( "        if( IsDefined( value ) == false )" );
        builder.AppendLine( "            return false;" );
        builder.AppendLine( $"        result = ({enumRef})({underlyingRef})value;" );
        builder.AppendLine( "        return true;" );
        builder.AppendLine( "    }" );
        builder.AppendLine();
        builder.AppendLine( $"    public bool TryGetInstance( {int128Ref} value, out {enumRef}? result ) {{" );
        builder.AppendLine( $"        if( TryGetInstance( value, out {enumRef} resolved ) ) {{" );
        builder.AppendLine( "            result = resolved;" );
        builder.AppendLine( "            return true;" );
        builder.AppendLine( "        }" );
        builder.AppendLine( "        result = default;" );
        builder.AppendLine( "        return false;" );
        builder.AppendLine( "    }" );
    }

    /// <summary>
    /// 生成按长度分桶的枚举名称查找方法
    /// </summary>
    private static void AppendNameLookup( StringBuilder builder, string enumRef, string readOnlySpanRef, string stringComparisonRef, IGrouping<int, EnumMember>[] buckets ) {
        builder.AppendLine( "    /// <summary>" );
        builder.AppendLine( "    /// 按名称解析枚举" );
        builder.AppendLine( "    /// </summary>" );
        builder.AppendLine( $"    public bool TryParseByName( {readOnlySpanRef}<char> input, out {enumRef} value ) {{" );
        if( buckets.Length > 0 ) {
            builder.AppendLine( "        switch( input.Length ) {" );
            foreach( var bucket in buckets ) {
                builder.AppendLine( $"        case {bucket.Key}:" );
                foreach( var member in bucket ) {
                    builder.AppendLine( $"            if( input.Equals( {DefaultValueFormatter.Quote( member.Name )}.AsSpan(), {stringComparisonRef}.OrdinalIgnoreCase ) ) {{" );
                    builder.AppendLine( $"                value = {enumRef}.{MemberReference( member.Name )};" );
                    builder.AppendLine( "                return true;" );
                    builder.AppendLine( "            }" );
                }
                builder.AppendLine( "            break;" );
            }
            builder.AppendLine( "        }" );
        }
        builder.AppendLine( "        value = default;" );
        builder.AppendLine( "        return false;" );
        builder.AppendLine( "    }" );
        builder.AppendLine();
        builder.AppendLine( "    /// <summary>" );
        builder.AppendLine( "    /// 按名称解析枚举,可空返回" );
        builder.AppendLine( "    /// </summary>" );
        builder.AppendLine( $"    public bool TryParseByName( {readOnlySpanRef}<char> input, out {enumRef}? value ) {{" );
        builder.AppendLine( $"        if( TryParseByName( input, out {enumRef} resolved ) ) {{" );
        builder.AppendLine( "            value = resolved;" );
        builder.AppendLine( "            return true;" );
        builder.AppendLine( "        }" );
        builder.AppendLine( "        value = null;" );
        builder.AppendLine( "        return false;" );
        builder.AppendLine( "    }" );
    }

    /// <summary>
    /// 生成 UTF-8 字节查找方法与两份强类型实现
    /// </summary>
    private static void AppendUtf8NameLookup( StringBuilder builder, string enumRef, string readOnlySpanRef, IGrouping<int, EnumMember>[] buckets ) {
        builder.AppendLine( "    /// <summary>" );
        builder.AppendLine( "    /// 逐字节进行 ASCII 大小写不敏感比较" );
        builder.AppendLine( "    /// </summary>" );
        builder.AppendLine( $"    private static bool EqualsAsciiIgnoreCase( {readOnlySpanRef}<byte> input, {readOnlySpanRef}<byte> name ) {{" );
        builder.AppendLine( "        if( input.Length != name.Length )" );
        builder.AppendLine( "            return false;" );
        builder.AppendLine( "        for( int i = 0; i < input.Length; i++ ) {" );
        builder.AppendLine( "            byte left = input[i];" );
        builder.AppendLine( "            byte right = name[i];" );
        builder.AppendLine( "            if( left == right )" );
        builder.AppendLine( "                continue;" );
        builder.AppendLine( "            if( left >= 65 && left <= 90 )" );
        builder.AppendLine( "                left = (byte)( left + 32 );" );
        builder.AppendLine( "            if( right >= 65 && right <= 90 )" );
        builder.AppendLine( "                right = (byte)( right + 32 );" );
        builder.AppendLine( "            if( left != right )" );
        builder.AppendLine( "                return false;" );
        builder.AppendLine( "        }" );
        builder.AppendLine( "        return true;" );
        builder.AppendLine( "    }" );
        builder.AppendLine();
        builder.AppendLine( "    /// <summary>" );
        builder.AppendLine( "    /// 按名称解析枚举" );
        builder.AppendLine( "    /// </summary>" );
        builder.AppendLine( $"    public bool TryParseByName( {readOnlySpanRef}<byte> input, out {enumRef} value ) {{" );
        if( buckets.Length > 0 ) {
            builder.AppendLine( "        switch( input.Length ) {" );
            foreach( var bucket in buckets ) {
                builder.AppendLine( $"        case {bucket.Key}:" );
                foreach( var member in bucket ) {
                    builder.AppendLine( $"            if( EqualsAsciiIgnoreCase( input, {DefaultValueFormatter.Quote( member.Name )}u8 ) ) {{" );
                    builder.AppendLine( $"                value = {enumRef}.{MemberReference( member.Name )};" );
                    builder.AppendLine( "                return true;" );
                    builder.AppendLine( "            }" );
                }
                builder.AppendLine( "            break;" );
            }
            builder.AppendLine( "        }" );
        }
        builder.AppendLine( "        value = default;" );
        builder.AppendLine( "        return false;" );
        builder.AppendLine( "    }" );
        builder.AppendLine();
        builder.AppendLine( "    /// <summary>" );
        builder.AppendLine( "    /// 按名称解析枚举,可空返回" );
        builder.AppendLine( "    /// </summary>" );
        builder.AppendLine( $"    public bool TryParseByName( {readOnlySpanRef}<byte> input, out {enumRef}? value ) {{" );
        builder.AppendLine( $"        if( TryParseByName( input, out {enumRef} resolved ) ) {{" );
        builder.AppendLine( "            value = resolved;" );
        builder.AppendLine( "            return true;" );
        builder.AppendLine( "        }" );
        builder.AppendLine( "        value = null;" );
        builder.AppendLine( "        return false;" );
        builder.AppendLine( "    }" );
    }

    /// <summary>
    /// 成员名是否全为 ASCII 字符
    /// </summary>
    private static bool IsAsciiName( string name ) {
        foreach( char c in name ) {
            if( c > 0x7F )
                return false;
        }
        return true;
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
