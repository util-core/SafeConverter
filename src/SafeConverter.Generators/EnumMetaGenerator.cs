namespace SafeConverter.Generators;

/// <summary>
/// 枚举元数据源生成器
/// </summary>
[Generator]
public sealed class EnumMetaGenerator : IIncrementalGenerator {

    /// <summary>
    /// 生成失败诊断,避免异常以 CS8785 污染编译
    /// </summary>
    private static readonly DiagnosticDescriptor GenerationFailed = new(
        id: "SCGEN001",
        title: "枚举元数据生成失败",
        messageFormat: "为枚举 {0} 生成元数据时发生异常: {1}",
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
                .Select( static ( compilation, _ ) => new EnumMetaPipeline( new EnumInfoCollection( Collect( compilation ) ), EnumMetaIgnoreFilter.Read( compilation ) ) );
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
        if( compilation.GetTypeByMetadataName( EnumMetaNames.EnumMetaInterface ) == null )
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
                if( attribute.AttributeClass?.ToDisplayString() == EnumMetaNames.EnumParseAttribute )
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
        if( compilation.GetTypeByMetadataName( EnumMetaNames.EnumMetaInterface ) == null )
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
    /// 构建枚举元数据信息
    /// </summary>
    private static EnumInfo BuildEnumInfo( INamedTypeSymbol symbol, string fullName ) {
        var members = ImmutableArray.CreateBuilder<EnumMember>();
        foreach( var member in symbol.GetMembers() ) {
            if( member is not IFieldSymbol field || field.ConstantValue == null )
                continue;
            string description = null;
            foreach( var attribute in field.GetAttributes() ) {
                if( attribute.AttributeClass?.ToDisplayString() != EnumMetaNames.DescriptionAttribute )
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

    #region 生成枚举元数据

    /// <summary>
    /// 生成文件扩展名
    /// </summary>
    private const string GeneratedFileExtension = ".g.cs";

    /// <summary>
    /// 生成枚举元数据实现与模块初始化器,同一枚举只生成一次,被忽略的枚举跳过
    /// </summary>
    private static void Generate( SourceProductionContext context, CompilationIndex index, EnumInfoCollection collection, EnumMetaIgnoreFilter.IgnorePatterns patterns ) {
        try {
            var filter = new EnumMetaIgnoreFilter( patterns );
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
            var scope = new ImportScope( index, EnumMetaNames.ImportNamespaces, distinct.SelectMany( i => new[] { i.FullName, i.UnderlyingType } ) );
            var fileScope = scope.ForFile( EnumMetaNames.GeneratedNamespace );
            var allocator = new HintNameAllocator( new[] { EnumMetaNames.InitializerClass } );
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
            GeneratedSource.AppendInitializer( initializer, EnumMetaNames.InitializerClass,
                "枚举元数据源生成初始化器", "注册枚举元数据", registrations );
            context.AddSource( EnumMetaNames.InitializerClass + GeneratedFileExtension, SourceText.From( Wrap( initializer.ToString(), fileScope.Imports ), Encoding.UTF8 ) );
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
        return ( dot < 0 ? fullName : fullName.Substring( dot + 1 ) ) + "EnumMeta";
    }

    /// <summary>
    /// 生成单个枚举的IEnumMeta实现
    /// </summary>
    private static string BuildMetaClass( EnumInfo info, string className, ImportScope scope ) {
        var enumRef = scope.Reference( info.FullName );
        var underlyingRef = scope.Reference( info.UnderlyingType );
        var enumMetaRef = scope.Reference( "SafeConverter.IEnumMeta" );
        var typeRef = scope.Reference( "System.Type" );
        var int128Ref = scope.Reference( "System.Int128" );
        var readOnlyDictionaryRef = scope.Reference( "System.Collections.Generic.IReadOnlyDictionary" );
        var dictionaryRef = scope.Reference( "System.Collections.Generic.Dictionary" );
        var stringComparerRef = scope.Reference( "System.StringComparer" );
        var systemEnumRef = scope.Reference( "System.Enum" );
        var readOnlySpanRef = scope.Reference( "System.ReadOnlySpan" );
        var byValue = new Dictionary<decimal, EnumMember>();
        var byName = new HashSet<string>( StringComparer.OrdinalIgnoreCase );
        foreach( var member in info.Members ) {
            // 别名值成员与运行时 Enum.GetName 口径对齐:同值取先声明的成员,运行时对同值成员返回先声明者,生成侧钉住先声明者保证确定性
            if( TryToDecimal( member.Value, out decimal key ) == false )
                continue;
            if( byValue.ContainsKey( key ) )
                continue;
            byValue[key] = member;
        }
        var builder = new StringBuilder();
        builder.AppendLine( "/// <summary>" );
        builder.AppendLine( $"/// {TypeNameText.StripGlobal( info.FullName )} 枚举元数据" );
        builder.AppendLine( "/// </summary>" );
        builder.AppendLine( $"internal sealed class {className} : {enumMetaRef}<{enumRef}>, {enumMetaRef}<{enumRef}?> {{" );
        builder.AppendLine( "    /// <summary>" );
        builder.AppendLine( "    /// 枚举基础数据类型" );
        builder.AppendLine( "    /// </summary>" );
        builder.AppendLine( $"    public {typeRef} DataType => typeof( {underlyingRef} );" );
        builder.AppendLine();
        builder.AppendLine( "    /// <summary>" );
        builder.AppendLine( "    /// 是否标记了 Flags 特性" );
        builder.AppendLine( "    /// </summary>" );
        builder.AppendLine( $"    public bool IsFlags => {( info.IsFlags ? "true" : "false" )};" );
        builder.AppendLine();
        builder.AppendLine( "    /// <summary>" );
        builder.AppendLine( "    /// 枚举名称到值映射字典" );
        builder.AppendLine( "    /// </summary>" );
        builder.AppendLine( $"    public {readOnlyDictionaryRef}<string, {int128Ref}> NameToValueMap {{ get; }} = new {dictionaryRef}<string, {int128Ref}>( {stringComparerRef}.OrdinalIgnoreCase ) {{" );
        foreach( var member in info.Members ) {
            if( TryToDecimal( member.Value, out decimal value ) == false )
                continue;
            if( byName.Add( member.Name ) == false )
                continue;
            builder.AppendLine( $"        [{DefaultValueFormatter.Quote( member.Name )}] = {FormatValue( member.Value )}," );
        }
        builder.AppendLine( "    };" );
        builder.AppendLine();
        builder.AppendLine( "    /// <summary>" );
        builder.AppendLine( "    /// 枚举值到名称映射字典" );
        builder.AppendLine( "    /// </summary>" );
        builder.AppendLine( $"    public {readOnlyDictionaryRef}<{int128Ref}, string> ValueToNameMap {{ get; }} = new {dictionaryRef}<{int128Ref}, string>() {{" );
        foreach( var pair in byValue )
            builder.AppendLine( $"        [{pair.Key.ToString( CultureInfo.InvariantCulture )}] = {DefaultValueFormatter.Quote( pair.Value.Name )}," );
        builder.AppendLine( "    };" );
        builder.AppendLine();
        builder.AppendLine( "    /// <summary>" );
        builder.AppendLine( "    /// 枚举值到描述映射字典" );
        builder.AppendLine( "    /// </summary>" );
        builder.AppendLine( $"    public {readOnlyDictionaryRef}<{int128Ref}, string> ValueToDescriptionMap {{ get; }} = new {dictionaryRef}<{int128Ref}, string>() {{" );
        foreach( var pair in byValue )
            builder.AppendLine( $"        [{pair.Key.ToString( CultureInfo.InvariantCulture )}] = {DefaultValueFormatter.Quote( pair.Value.Description ?? pair.Value.Name )}," );
        builder.AppendLine( "    };" );
        builder.AppendLine();
        builder.AppendLine( "    /// <summary>" );
        builder.AppendLine( "    /// 解析枚举成员名或值" );
        builder.AppendLine( "    /// </summary>" );
        builder.AppendLine( $"    public bool TryParse( {readOnlySpanRef}<char> input, out {enumRef} value ) {{" );
        builder.AppendLine( $"        return {systemEnumRef}.TryParse( input, true, out value );" );
        builder.AppendLine( "    }" );
        builder.AppendLine();
        builder.AppendLine( "    /// <summary>" );
        builder.AppendLine( "    /// 解析枚举成员名或值,可空返回" );
        builder.AppendLine( "    /// </summary>" );
        builder.AppendLine( $"    public bool TryParse( {readOnlySpanRef}<char> input, out {enumRef}? value ) {{" );
        builder.AppendLine( $"        if( {systemEnumRef}.TryParse<{enumRef}>( input, true, out var result ) ) {{" );
        builder.AppendLine( "            value = result;" );
        builder.AppendLine( "            return true;" );
        builder.AppendLine( "        }" );
        builder.AppendLine( "        value = null;" );
        builder.AppendLine( "        return false;" );
        builder.AppendLine( "    }" );
        builder.AppendLine();
        builder.AppendLine( "    /// <summary>" );
        builder.AppendLine( "    /// 解析枚举成员名或值" );
        builder.AppendLine( "    /// </summary>" );
        builder.AppendLine( $"    public bool TryParse( {readOnlySpanRef}<char> input, out {int128Ref} value ) {{" );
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
        => $"{scope.Reference( EnumMetaNames.Catalog )}.Add( typeof( {scope.Reference( info.FullName )} ), new {className}() );";

    /// <summary>
    /// 包裹产物到源生成命名空间
    /// </summary>
    private static string Wrap( string inner, string[] imports ) => GeneratedSource.Wrap( inner, imports, EnumMetaNames.GeneratedNamespace );

    #endregion
}
