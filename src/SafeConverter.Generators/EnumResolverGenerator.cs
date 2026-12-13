namespace SafeConverter.Generators;

/// <summary>
/// 枚举解析器源生成器
/// </summary>
[Generator]
public sealed class EnumResolverGenerator : IIncrementalGenerator {

    #region 常量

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

    /// <summary>
    /// 生成文件扩展名
    /// </summary>
    private const string GeneratedFileExtension = ".g.cs";

    #endregion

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
                .Select( static ( compilation, _ ) => new EnumResolverPipeline( new EnumInfoCollection( EnumResolverCollector.Collect( compilation ) ), EnumResolverIgnoreFilter.Read( compilation ) ) );
        var index = context.CompilationProvider
                .Select( static ( compilation, cancellationToken ) => CompilationIndex.From( compilation, cancellationToken ) );
        context.RegisterSourceOutput( entries.Combine( enums ).Combine( index ),
            static ( productionContext, pair ) => Generate( productionContext, pair.Right, pair.Left.Left.Merge( pair.Left.Right.Infos ), pair.Left.Right.Patterns ) );
    }

    /// <summary>
    /// 是否为候选入口调用节点:仅泛型调用或 Try 前缀调用,避免普通调用点触发语义查询
    /// </summary>
    private static bool IsEntryCall( SyntaxNode node, CancellationToken cancellationToken ) {
        if( node is not InvocationExpressionSyntax invocation )
            return false;
        if( HasGenericTypeArgument( invocation.Expression ) )
            return true;
        string name = GetInvokedName( invocation.Expression );
        return name != null && name.StartsWith( "Try", StringComparison.Ordinal );
    }

    /// <summary>
    /// 调用表达式中是否包含泛型类型实参
    /// </summary>
    private static bool HasGenericTypeArgument( ExpressionSyntax expression ) {
        switch( expression ) {
            case GenericNameSyntax:
                return true;
            case MemberAccessExpressionSyntax member:
                return member.Name is GenericNameSyntax || HasGenericTypeArgument( member.Expression );
            case MemberBindingExpressionSyntax binding:
                return binding.Name is GenericNameSyntax;
            case InvocationExpressionSyntax invocation:
                return HasGenericTypeArgument( invocation.Expression );
            case ParenthesizedExpressionSyntax parenthesized:
                return HasGenericTypeArgument( parenthesized.Expression );
            case ConditionalAccessExpressionSyntax conditional:
                return HasGenericTypeArgument( conditional.Expression ) || HasGenericTypeArgument( conditional.WhenNotNull );
            case ElementAccessExpressionSyntax elementAccess:
                return HasGenericTypeArgument( elementAccess.Expression );
            default:
                foreach( var child in expression.ChildNodes() ) {
                    if( child is GenericNameSyntax )
                        return true;
                    if( child is ExpressionSyntax childExpression && HasGenericTypeArgument( childExpression ) )
                        return true;
                }
                return false;
        }
    }

    /// <summary>
    /// 取调用表达式的被调方法名
    /// </summary>
    private static string GetInvokedName( ExpressionSyntax expression ) {
        switch( expression ) {
            case SimpleNameSyntax simple:
                return simple.Identifier.ValueText;
            case MemberAccessExpressionSyntax member:
                return member.Name.Identifier.ValueText;
            case MemberBindingExpressionSyntax binding:
                return binding.Name.Identifier.ValueText;
            case InvocationExpressionSyntax invocation:
                return GetInvokedName( invocation.Expression );
            case ParenthesizedExpressionSyntax parenthesized:
                return GetInvokedName( parenthesized.Expression );
            case ConditionalAccessExpressionSyntax conditional:
                return GetInvokedName( conditional.WhenNotNull );
            default:
                return null;
        }
    }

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
            EnumResolverCollector.AddFromType( compilation, typeArgument, builder, visited );
        for( var container = method.ContainingType; container != null; container = container.ContainingType )
            foreach( var typeArgument in container.TypeArguments )
                EnumResolverCollector.AddFromType( compilation, typeArgument, builder, visited );
        foreach( var argument in ( (InvocationExpressionSyntax)context.Node ).ArgumentList.Arguments )
            EnumResolverCollector.AddFromType( compilation, context.SemanticModel.GetTypeInfo( argument.Expression, cancellationToken ).Type, builder, visited );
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

    #region 生成枚举解析器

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
                    var hintName = allocator.Allocate( EnumResolverEmitter.ClassNameBase( TypeNameText.StripGlobal( info.FullName ) ) );
                    var className = hintName.Substring( 0, hintName.Length - GeneratedFileExtension.Length );
                    context.AddSource( hintName, SourceText.From( EnumResolverEmitter.BuildResolverSource( info, className, fileScope ), Encoding.UTF8 ) );
                    registrations.Add( EnumResolverEmitter.BuildAddStatement( info, className, fileScope ) );
                }
                catch( Exception exception ) {
                    context.ReportDiagnostic( Diagnostic.Create( GenerationFailed, Location.None, TypeNameText.StripGlobal( info.FullName ), exception.Message ) );
                }
            }
            context.AddSource( EnumResolverNames.InitializerClass + GeneratedFileExtension, SourceText.From( EnumResolverEmitter.BuildInitializerSource( registrations, fileScope ), Encoding.UTF8 ) );
            context.AddSource( "EnumNumericParser" + GeneratedFileExtension, SourceText.From( EnumResolverEmitter.BuildNumericParserSource( fileScope ), Encoding.UTF8 ) );
        }
        catch( Exception exception ) {
            context.ReportDiagnostic( Diagnostic.Create( GenerationFailed, Location.None, "<unknown>", exception.Message ) );
        }
    }

    #endregion
}
