namespace SafeConverter.Enums;

/// <summary>
/// 解析器快照,单字段原子发布
/// </summary>
/// <typeparam name="T">枚举类型</typeparam>
internal sealed class EnumResolverHolder<T> {
    /// <summary>
    /// 创建解析器快照
    /// </summary>
    /// <param name="meta">枚举解析器</param>
    internal EnumResolverHolder( IEnumResolver meta ) {
        Meta = meta;
    }

    /// <summary>
    /// 枚举解析器
    /// </summary>
    internal IEnumResolver Meta { get; }
}
