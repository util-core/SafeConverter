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
