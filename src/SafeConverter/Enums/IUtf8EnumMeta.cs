namespace SafeConverter.Enums;

/// <summary>
/// UTF-8 枚举名称元数据
/// </summary>
/// <typeparam name="TEnum">枚举类型</typeparam>
public interface IUtf8EnumMeta<TEnum> {
    /// <summary>
    /// 按名称查表解析 UTF-8 文本,未命中返回 false
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="value">解析结果</param>
    bool TryParseName( ReadOnlySpan<byte> input, out TEnum value );
}
