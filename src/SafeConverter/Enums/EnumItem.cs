namespace SafeConverter.Enums;

/// <summary>
/// 枚举项
/// </summary>
public sealed class EnumItem {
    /// <summary>
    /// 初始化枚举项
    /// </summary>
    /// <param name="name">名称</param>
    /// <param name="value">值</param>
    /// <param name="description">描述</param>
    public EnumItem( string name, Int128 value, string description ) {
        Name = name;
        Value = value;
        Description = description;
    }

    /// <summary>
    /// 获取枚举名称
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// 获取枚举值
    /// </summary>
    public Int128 Value { get; }

    /// <summary>
    /// 获取枚举描述
    /// </summary>
    public string Description { get; }
}
