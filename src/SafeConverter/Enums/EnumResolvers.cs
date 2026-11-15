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
    /// 枚举解析器
    /// </summary>
    public static IEnumResolver<T> Resolver => _cache.Value;

    /// <summary>
    /// 从目录解析缓存项
    /// </summary>
    private static IEnumResolver<T> Resolve() {
        return ( IEnumResolver<T> )EnumResolverCatalog.GetResolver( typeof( T ) );
    }
}
