namespace SafeConverter.Tests;

/// <summary>
/// 小写先声明的大小写冲突枚举
/// </summary>
public enum LowerFirstConflictEnum {
    a = 2,
    A = 1
}

/// <summary>
/// 关键字成员名枚举
/// </summary>
public enum KeywordNameEnum {
    @class = 1,
    @event = 2
}

/// <summary>
/// 非 ASCII 成员名枚举
/// </summary>
public enum AccentNameEnum {
    Café = 1
}

/// <summary>
/// 超过 256 字节的成员名枚举
/// </summary>
public enum LongNameEnum {
    VeryLongNameForUtf8ZeroTranscodeProbe_ABCDEFGHIJABCDEFGHIJABCDEFGHIJABCDEFGHIJABCDEFGHIJABCDEFGHIJABCDEFGHIJABCDEFGHIJABCDEFGHIJABCDEFGHIJABCDEFGHIJABCDEFGHIJABCDEFGHIJABCDEFGHIJABCDEFGHIJABCDEFGHIJABCDEFGHIJABCDEFGHIJABCDEFGHIJABCDEFGHIJABCDEFGHIJABCDEFGHIJABCDEFGHIJABCDEFGHIJABCDEFGHIJ = 1
}
