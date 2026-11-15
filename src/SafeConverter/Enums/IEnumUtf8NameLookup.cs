namespace SafeConverter.Enums;

/// <summary>
/// UTF-8 枚举名称查找器
/// </summary>
/// <typeparam name="TEnum">枚举类型</typeparam>
public interface IEnumUtf8NameLookup<TEnum> {
    /// <summary>
    /// 按名称解析枚举
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="value">枚举实例</param>
    bool TryParseByName( ReadOnlySpan<byte> input, out TEnum value );
}
