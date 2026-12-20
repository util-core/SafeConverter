using SafeConverter;

[assembly: IgnoreEnumResolver( typeof( SafeConverter.Sample.Samples.SampleIgnoredColor ) )]
[assembly: IgnoreEnumResolver( "SafeConverter.Sample.Samples.SampleIgnoredAnimal" )]
[assembly: IgnoreEnumResolver( FullName = "SafeConverter.Sample.Samples.SampleIgnoredBird" )]
[assembly: IgnoreEnumResolver( AssemblyName = "ThirdParty.*" )]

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

/// <summary>
/// 被忽略的示例枚举,按 FullName 命名属性忽略,不生成解析器
/// </summary>
public enum SampleIgnoredBird {
    /// <summary>
    /// 麻雀
    /// </summary>
    Sparrow = 1,
    /// <summary>
    /// 鸽子
    /// </summary>
    Pigeon = 2
}
