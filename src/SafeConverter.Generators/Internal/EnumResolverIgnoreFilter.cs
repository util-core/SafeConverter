namespace SafeConverter.Generators.Internal;

/// <summary>
/// 枚举解析器忽略过滤器
/// </summary>
internal sealed class EnumResolverIgnoreFilter {
    /// <summary>
    /// 忽略模式,类型全名模式与程序集名模式,值相等用于增量缓存
    /// </summary>
    internal sealed record IgnorePatterns( ImmutableArray<string> TypePatterns, ImmutableArray<string> AssemblyPatterns ) {
        /// <summary>
        /// 无模式
        /// </summary>
        public static readonly IgnorePatterns Empty = new( ImmutableArray<string>.Empty, ImmutableArray<string>.Empty );
    }

    /// <summary>
    /// 枚举全名模式
    /// </summary>
    private readonly List<string> _typePatterns;
    /// <summary>
    /// 程序集名模式
    /// </summary>
    private readonly List<string> _assemblyPatterns;

    /// <summary>
    /// 按忽略模式初始化过滤器
    /// </summary>
    /// <param name="patterns">程序集级特性声明的忽略模式</param>
    public EnumResolverIgnoreFilter( IgnorePatterns patterns ) {
        _typePatterns = patterns.TypePatterns.ToBuilder().ToList();
        _assemblyPatterns = patterns.AssemblyPatterns.ToBuilder().ToList();
    }

    /// <summary>
    /// 从本程序集的程序集级特性收集忽略模式,构造实参与命名参数均可,引用程序集上的同名特性不生效
    /// </summary>
    /// <param name="compilation">当前编译单元</param>
    public static IgnorePatterns Read( Compilation compilation ) {
        var typePatterns = new List<string>();
        var assemblyPatterns = new List<string>();
        foreach( var attribute in compilation.Assembly.GetAttributes() ) {
            if( attribute.AttributeClass?.ToDisplayString() != EnumResolverNames.IgnoreAttribute )
                continue;
            foreach( var argument in attribute.ConstructorArguments ) {
                if( argument.Value is ITypeSymbol type )
                    Add( typePatterns, TypeNameText.StripGlobal( GeneratedSource.Full( type ) ) );
                if( argument.Value is string fullName )
                    Add( typePatterns, fullName );
            }
            foreach( var named in attribute.NamedArguments ) {
                if( named.Value.Value == null )
                    continue;
                if( named.Key == "EnumType" && named.Value.Value is ITypeSymbol type )
                    Add( typePatterns, TypeNameText.StripGlobal( GeneratedSource.Full( type ) ) );
                else if( named.Key == "FullName" && named.Value.Value is string fullName )
                    Add( typePatterns, fullName );
                else if( named.Key == "AssemblyName" && named.Value.Value is string assemblyName )
                    Add( assemblyPatterns, assemblyName );
            }
        }
        return new IgnorePatterns( typePatterns.ToImmutableArray(), assemblyPatterns.ToImmutableArray() );
    }

    /// <summary>
    /// 添加忽略模式,空模式直接丢弃
    /// </summary>
    private static void Add( List<string> patterns, string pattern ) {
        if( string.IsNullOrEmpty( pattern ) )
            return;
        patterns.Add( pattern );
    }

    /// <summary>
    /// 判定枚举是否被忽略,全名命中类型模式或程序集名命中程序集模式即忽略
    /// </summary>
    public bool IsIgnored( string fullName, string assemblyName ) {
        foreach( var pattern in _typePatterns ) {
            if( IsMatch( fullName, pattern ) )
                return true;
        }
        if( string.IsNullOrEmpty( assemblyName ) )
            return false;
        foreach( var pattern in _assemblyPatterns ) {
            if( IsMatch( assemblyName, pattern ) )
                return true;
        }
        return false;
    }

    /// <summary>
    /// 按*通配符匹配,*匹配任意长度字符,无*时精确比较;
    /// 多星模式贪心首配会遮挡末段正确位置,星号处回溯重试保证整串可匹配时不漏配
    /// </summary>
    private static bool IsMatch( string value, string pattern ) {
        if( string.IsNullOrEmpty( value ) )
            return false;
        var valueIndex = 0;
        var patternIndex = 0;
        var starIndex = -1;
        var valueMark = 0;
        while( valueIndex < value.Length ) {
            if( patternIndex < pattern.Length && pattern[patternIndex] == '*' ) {
                starIndex = patternIndex++;
                valueMark = valueIndex;
                continue;
            }
            if( patternIndex < pattern.Length && pattern[patternIndex] == value[valueIndex] ) {
                patternIndex++;
                valueIndex++;
                continue;
            }
            if( starIndex < 0 )
                return false;
            patternIndex = starIndex + 1;
            valueIndex = ++valueMark;
        }
        while( patternIndex < pattern.Length && pattern[patternIndex] == '*' )
            patternIndex++;
        return patternIndex == pattern.Length;
    }
}
