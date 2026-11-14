namespace SafeConverter.Enums;

/// <summary>
/// 枚举元数据
/// </summary>
/// <typeparam name="TEnum">枚举类型</typeparam>
public interface IEnumMeta<TEnum> : IEnumMeta {
    /// <summary>
    /// 解析枚举成员名或值
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="value">解析结果</param>
    bool TryParse( ReadOnlySpan<char> input, out TEnum value );
}
