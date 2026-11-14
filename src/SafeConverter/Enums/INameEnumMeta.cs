namespace SafeConverter.Enums;

/// <summary>
/// 枚举名称查表元数据
/// </summary>
/// <typeparam name="TEnum">枚举类型</typeparam>
public interface INameEnumMeta<TEnum> {
    /// <summary>
    /// 按名称查表解析枚举文本,未命中返回 false
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="value">解析结果</param>
    bool TryParseName( ReadOnlySpan<char> input, out TEnum value );
}
