using System.ComponentModel;

namespace SafeConverter.Sample.Samples;

/// <summary>
/// 示例字节枚举,覆盖 byte 底层类型
/// </summary>
public enum SampleByteEnum : byte {
    /// <summary>
    /// 零
    /// </summary>
    Zero = 0,
    /// <summary>
    /// 一
    /// </summary>
    One = 1,
    /// <summary>
    /// 最大值
    /// </summary>
    Max = byte.MaxValue
}

/// <summary>
/// 示例有符号字节枚举,覆盖 sbyte 底层类型与负值成员
/// </summary>
public enum SampleSByteEnum : sbyte {
    /// <summary>
    /// 负值
    /// </summary>
    Negative = -2,
    /// <summary>
    /// 零
    /// </summary>
    Zero = 0,
    /// <summary>
    /// 正值
    /// </summary>
    Positive = 3
}

/// <summary>
/// 示例短整型枚举,覆盖 short 底层类型与负值成员
/// </summary>
public enum SampleShortEnum : short {
    /// <summary>
    /// 负值
    /// </summary>
    Negative = -300,
    /// <summary>
    /// 零
    /// </summary>
    Zero = 0,
    /// <summary>
    /// 正值
    /// </summary>
    Positive = 300
}

/// <summary>
/// 示例无符号短整型枚举,覆盖 ushort 底层类型
/// </summary>
public enum SampleUShortEnum : ushort {
    /// <summary>
    /// 零
    /// </summary>
    Zero = 0,
    /// <summary>
    /// 最大值
    /// </summary>
    Max = ushort.MaxValue
}

/// <summary>
/// 示例整型枚举,覆盖 int 底层类型与正负边界
/// </summary>
public enum SampleIntEnum : int {
    /// <summary>
    /// 最小值
    /// </summary>
    Min = int.MinValue,
    /// <summary>
    /// 零
    /// </summary>
    Zero = 0,
    /// <summary>
    /// 最大值
    /// </summary>
    Max = int.MaxValue
}

/// <summary>
/// 示例无符号整型枚举,覆盖 uint 底层类型,最大值超出 int 范围
/// </summary>
public enum SampleUIntEnum : uint {
    /// <summary>
    /// 零
    /// </summary>
    Zero = 0,
    /// <summary>
    /// 最大值
    /// </summary>
    Max = uint.MaxValue
}

/// <summary>
/// 示例长整型枚举,覆盖 long 底层类型与超出 int 范围的大值
/// </summary>
public enum SampleLongEnum : long {
    /// <summary>
    /// 小值
    /// </summary>
    Small = 1,
    /// <summary>
    /// 大值
    /// </summary>
    Big = 1L << 40,
    /// <summary>
    /// 负一
    /// </summary>
    Minus = -1
}

/// <summary>
/// 示例无符号长整型枚举,覆盖 ulong 底层类型与超大值
/// </summary>
public enum SampleULongEnum : ulong {
    /// <summary>
    /// 小值
    /// </summary>
    Small = 1,
    /// <summary>
    /// 大值
    /// </summary>
    Big = 1UL << 62
}

/// <summary>
/// 示例状态枚举,带成员描述
/// </summary>
public enum SampleStatus {
    /// <summary>
    /// 待处理
    /// </summary>
    [Description( "待处理" )]
    Pending = 0,
    /// <summary>
    /// 运行中
    /// </summary>
    [Description( "运行中" )]
    Running = 1,
    /// <summary>
    /// 成功
    /// </summary>
    [Description( "成功" )]
    Succeeded = 2,
    /// <summary>
    /// 失败
    /// </summary>
    [Description( "失败" )]
    Failed = 3
}

/// <summary>
/// 示例 Flags 权限枚举,覆盖 int 底层类型,组合值需按掩码校验
/// </summary>
[Flags]
public enum SamplePermissions : int {
    /// <summary>
    /// 无权限
    /// </summary>
    None = 0,
    /// <summary>
    /// 读取
    /// </summary>
    Read = 1,
    /// <summary>
    /// 写入
    /// </summary>
    Write = 2,
    /// <summary>
    /// 执行
    /// </summary>
    Execute = 4,
    /// <summary>
    /// 全部权限
    /// </summary>
    All = Read | Write | Execute
}

/// <summary>
/// 示例字节 Flags 权限枚举,覆盖 byte 底层类型与窄类型掩码组合校验
/// </summary>
[Flags]
public enum SampleBytePermissions : byte {
    /// <summary>
    /// 无权限
    /// </summary>
    None = 0,
    /// <summary>
    /// 读取
    /// </summary>
    Read = 1,
    /// <summary>
    /// 写入
    /// </summary>
    Write = 2,
    /// <summary>
    /// 执行
    /// </summary>
    Execute = 4,
    /// <summary>
    /// 全部权限
    /// </summary>
    All = Read | Write | Execute
}

/// <summary>
/// 示例同值多名枚举,First 与 Second 共享值 1,名称查找均可用
/// </summary>
public enum SampleAliasEnum {
    /// <summary>
    /// 第一
    /// </summary>
    First = 1,
    /// <summary>
    /// 第二,与 First 同值
    /// </summary>
    Second = 1,
    /// <summary>
    /// 第三
    /// </summary>
    Third = 2
}

/// <summary>
/// 示例大小写冲突枚举,同名不同大小写,名称查找按底层无符号值升序先命中,与 BCL 忽略大小写语义一致
/// </summary>
public enum SampleCaseConflictEnum {
    /// <summary>
    /// 首个 Value
    /// </summary>
    Value = 1,
    /// <summary>
    /// 小写 value
    /// </summary>
    value = 2
}

/// <summary>
/// 示例非 ASCII 成员名枚举,UTF-8 查找未命中时回退字符解码路径
/// </summary>
public enum SampleLanguageEnum {
    /// <summary>
    /// 中文
    /// </summary>
    中文 = 1,
    /// <summary>
    /// 英文
    /// </summary>
    English = 2
}
