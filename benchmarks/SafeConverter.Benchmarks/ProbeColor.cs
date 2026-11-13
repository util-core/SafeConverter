using System.ComponentModel;

namespace SafeConverterBenchmarks;

/// <summary>
/// 基准专用枚举。生成器会为消费程序集内的全部枚举生成元数据,
/// 用于验证 enum→int 与 string→enum 的生成器路径。
/// </summary>
public enum ProbeColor {
    Red = 1,
    Green = 2,
    Blue = 3
}

/// <summary>
/// 带描述的枚举,用于覆盖 EnumHelper.GetDescription / ParseDescription / TryParseDescription。
/// </summary>
public enum ProbeDescribedColor {
    [Description( "红色" )]
    Red = 1,
    [Description( "绿色" )]
    Green = 2,
    [Description( "蓝色" )]
    Blue = 3
}

/// <summary>
/// 64 成员枚举,用于验证名称查找在较大元数据下的成本。
/// </summary>
public enum ProbeLargeEnum {
    Member01 = 1,
    Member02 = 2,
    Member03 = 3,
    Member04 = 4,
    Member05 = 5,
    Member06 = 6,
    Member07 = 7,
    Member08 = 8,
    Member09 = 9,
    Member10 = 10,
    Member11 = 11,
    Member12 = 12,
    Member13 = 13,
    Member14 = 14,
    Member15 = 15,
    Member16 = 16,
    Member17 = 17,
    Member18 = 18,
    Member19 = 19,
    Member20 = 20,
    Member21 = 21,
    Member22 = 22,
    Member23 = 23,
    Member24 = 24,
    Member25 = 25,
    Member26 = 26,
    Member27 = 27,
    Member28 = 28,
    Member29 = 29,
    Member30 = 30,
    Member31 = 31,
    Member32 = 32,
    Member33 = 33,
    Member34 = 34,
    Member35 = 35,
    Member36 = 36,
    Member37 = 37,
    Member38 = 38,
    Member39 = 39,
    Member40 = 40,
    Member41 = 41,
    Member42 = 42,
    Member43 = 43,
    Member44 = 44,
    Member45 = 45,
    Member46 = 46,
    Member47 = 47,
    Member48 = 48,
    Member49 = 49,
    Member50 = 50,
    Member51 = 51,
    Member52 = 52,
    Member53 = 53,
    Member54 = 54,
    Member55 = 55,
    Member56 = 56,
    Member57 = 57,
    Member58 = 58,
    Member59 = 59,
    Member60 = 60,
    Member61 = 61,
    Member62 = 62,
    Member63 = 63,
    Member64 = 64
}
