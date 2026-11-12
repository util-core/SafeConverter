namespace SafeConverter;

/// <summary>
/// 枚举元数据目录
/// </summary>
public static class EnumMetaCatalog {
    /// <summary>
    /// 枚举类型到枚举元数据的映射,支持并发读写
    /// </summary>
    private static readonly ConcurrentDictionary<Type, IEnumMeta> _meta = new();

    /// <summary>
    /// 获取枚举元数据
    /// </summary>
    /// <param name="enumType">枚举类型</param>
    public static IEnumMeta GetMeta( Type enumType ) => enumType != null && _meta.TryGetValue( enumType, out var meta ) ? meta : null;

    /// <summary>
    /// 添加枚举元数据,重复注册时以最后一次为准
    /// </summary>
    /// <param name="enumType">枚举类型</param>
    /// <param name="meta">枚举元数据</param>
    public static void Add( Type enumType, IEnumMeta meta ) {
        if( enumType == null || meta == null )
            return;
        _meta[enumType] = meta;
    }
}
