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
    /// 解析枚举值
    /// </summary>
    /// <param name="input">UTF-8 输入值</param>
    /// <param name="value">枚举值</param>
    bool TryParseValue( ReadOnlySpan<byte> input, out Int128 value );
    /// <summary>
    /// 判断枚举值是否定义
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
    /// <summary>
    /// 获取枚举项列表
    /// </summary>
    IReadOnlyList<EnumItem> GetItems();
}

/// <summary>
/// 枚举解析器
/// </summary>
/// <typeparam name="TEnum">枚举类型</typeparam>
public interface IEnumResolver<TEnum> : IEnumResolver {
    /// <summary>
    /// 获取枚举值
    /// </summary>
    Int128? GetValue( TEnum input );
    /// <summary>
    /// 获取枚举实例
    /// </summary>
    /// <param name="value">枚举值</param>
    /// <param name="result">枚举实例</param>
    bool TryGetInstance( Int128 value, out TEnum result );
}
