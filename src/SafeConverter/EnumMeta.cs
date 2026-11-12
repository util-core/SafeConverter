namespace SafeConverter;

/// <summary>
/// 枚举元数据缓存,每枚举类型一份,未注册时在首次访问后允许晚注册补齐
/// </summary>
/// <typeparam name="T">枚举类型</typeparam>
public static class EnumMeta<T> {
    /// <summary>
    /// 缓存的非强类型元数据
    /// </summary>
    private static IEnumMeta _meta = EnumMetaCatalog.GetMeta( TypeMeta<T>.UnderlyingType );
    /// <summary>
    /// 缓存的强类型元数据
    /// </summary>
    private static IEnumMeta<T> _typedMeta = _meta as IEnumMeta<T>;

    /// <summary>
    /// 枚举元数据,未注册时为 null
    /// </summary>
    public static IEnumMeta Meta => _meta ??= EnumMetaCatalog.GetMeta( TypeMeta<T>.UnderlyingType );

    /// <summary>
    /// 强类型枚举元数据,未注册或类型不匹配时为 null
    /// </summary>
    public static IEnumMeta<T> TypedMeta => _typedMeta ??= Meta as IEnumMeta<T>;
}
