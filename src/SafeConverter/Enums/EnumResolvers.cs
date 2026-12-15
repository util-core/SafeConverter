namespace SafeConverter.Enums;

/// <summary>
/// 枚举解析器入口
/// </summary>
/// <typeparam name="T">枚举类型</typeparam>
public static class EnumResolvers<T> {
    /// <summary>
    /// 解析器缓存项
    /// </summary>
    private static readonly Lazy<IEnumResolver<T>> _cache = new( Resolve, LazyThreadSafetyMode.PublicationOnly );
    /// <summary>
    /// 已解析的解析器
    /// </summary>
    private static volatile IEnumResolver<T> _resolver;

    /// <summary>
    /// 枚举解析器
    /// </summary>
    public static IEnumResolver<T> Resolver {
        get {
            IEnumResolver<T> resolver = _resolver;
            if( resolver == null ) {
                resolver = _cache.Value;
                _resolver = resolver;
            }
            return resolver;
        }
    }

    /// <summary>
    /// 从目录解析缓存项
    /// </summary>
    private static IEnumResolver<T> Resolve() {
        return EnumResolverCatalog.GetResolver( typeof( T ) ) as IEnumResolver<T>;
    }
}
