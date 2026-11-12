using SafeConverter;
using System.ComponentModel;
namespace SafeConverter.Tests;

/// <summary>
/// 测试枚举
/// </summary>
public enum TestStatus {
    [Description( "无状态" )]
    None = 0,
    [Description( "运行中" )]
    Running = 1,
    [Description( "成功" )]
    Success = 2,
    [Description( "失败" )]
    Fail = 3
}