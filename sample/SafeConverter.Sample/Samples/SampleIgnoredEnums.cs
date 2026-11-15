using SafeConverter;

[assembly: IgnoreEnumResolver( typeof( SafeConverter.Sample.Samples.SampleIgnoredColor ) )]
[assembly: IgnoreEnumResolver( "SafeConverter.Sample.Samples.SampleIgnoredAnimal" )]

namespace SafeConverter.Sample.Samples;

/// <summary>
/// 被忽略的示例枚举,按类型忽略,不生成解析器
/// </summary>
public enum SampleIgnoredColor {
    /// <summary>
    /// 无
    /// </summary>
    None = 0,
    /// <summary>
    /// 白色
    /// </summary>
    White = 1
}

/// <summary>
/// 被忽略的示例枚举,按全名忽略,不生成解析器
/// </summary>
public enum SampleIgnoredAnimal {
    /// <summary>
    /// 猫
    /// </summary>
    Cat = 1,
    /// <summary>
    /// 狗
    /// </summary>
    Dog = 2
}
