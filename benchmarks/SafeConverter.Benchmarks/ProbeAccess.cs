using System;

namespace SafeConverterBenchmarks;

/// <summary>
/// 基准专用标志枚举,用于验证 Flags 组合解析
/// </summary>
[Flags]
public enum ProbeAccess {
    None = 0,
    Read = 1,
    Write = 2,
    Execute = 4
}
