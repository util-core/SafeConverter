namespace SafeConverter.Enums;

/// <summary>
/// 与目录版本绑定的元数据快照
/// </summary>
/// <typeparam name="T">枚举类型</typeparam>
internal sealed class EnumMetaHolder<T> {
    /// <summary>
    /// 创建元数据快照
    /// </summary>
    /// <param name="meta">非强类型元数据</param>
    /// <param name="typedMeta">强类型元数据</param>
    /// <param name="version">快照对应的目录版本</param>
    internal EnumMetaHolder( IEnumMeta meta, IEnumMeta<T> typedMeta, int version ) {
        Meta = meta;
        TypedMeta = typedMeta;
        Version = version;
    }

    /// <summary>
    /// 非强类型元数据
    /// </summary>
    internal IEnumMeta Meta { get; }

    /// <summary>
    /// 强类型元数据
    /// </summary>
    internal IEnumMeta<T> TypedMeta { get; }

    /// <summary>
    /// 快照对应的目录版本
    /// </summary>
    internal int Version { get; }
}
