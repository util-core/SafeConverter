namespace SafeConverter;

/// <summary>
/// 枚举元数据
/// </summary>
public interface IEnumMeta {
    /// <summary>
    /// 枚举基础数据类型
    /// </summary>
    Type DataType { get; }
    /// <summary>
    /// 是否标记了 Flags 特性
    /// </summary>
    bool IsFlags { get; }
    /// <summary>
    /// 枚举名称到值映射字典
    /// </summary>
    IReadOnlyDictionary<string, Int128> NameToValueMap { get; }
    /// <summary>
    /// 枚举值到名称映射字典
    /// </summary>
    IReadOnlyDictionary<Int128, string> ValueToNameMap { get; }
    /// <summary>
    /// 枚举值到描述映射字典
    /// </summary>
    IReadOnlyDictionary<Int128, string> ValueToDescriptionMap { get; }
    /// <summary>
    /// 解析枚举成员名或值
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="value">解析结果</param>
    bool TryParse( ReadOnlySpan<char> input, out Int128 value );
}
