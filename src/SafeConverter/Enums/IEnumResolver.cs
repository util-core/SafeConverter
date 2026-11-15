namespace SafeConverter.Enums;

/// <summary>
/// 枚举解析器
/// </summary>
public interface IEnumResolver {
    /// <summary>
    /// 解析枚举值
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="value">枚举值</param>
    bool TryParseValue( ReadOnlySpan<char> input, out Int128 value );
    /// <summary>
    /// 判断枚举值是否已定义
    /// </summary>
    /// <param name="value">枚举值</param>
    bool IsDefined( Int128 value );
    /// <summary>
    /// 获取枚举名称
    /// </summary>
    /// <param name="value">枚举值</param>
    /// <param name="name">枚举名称</param>
    bool TryGetName( Int128 value, out string name );
    /// <summary>
    /// 获取枚举描述
    /// </summary>
    /// <param name="value">枚举值</param>
    /// <param name="description">枚举描述</param>
    bool TryGetDescription( Int128 value, out string description );
}

/// <summary>
/// 枚举解析器
/// </summary>
/// <typeparam name="TEnum">枚举类型</typeparam>
public interface IEnumResolver<TEnum> : IEnumResolver {
    /// <summary>
    /// 按名称解析枚举
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="value">枚举实例</param>
    bool TryParseByName( ReadOnlySpan<char> input, out TEnum value );
    /// <summary>
    /// 按名称解析枚举
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="value">枚举实例</param>
    bool TryParseByName( ReadOnlySpan<byte> input, out TEnum value );
    /// <summary>
    /// 校验枚举值并转换为实例,未定义返回 false
    /// </summary>
    /// <param name="value">枚举值</param>
    /// <param name="result">枚举实例</param>
    bool TryGetInstance( Int128 value, out TEnum result );
}
