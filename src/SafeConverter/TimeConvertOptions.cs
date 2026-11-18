namespace SafeConverter;

/// <summary>
/// 时间转换选项
/// </summary>
public sealed class TimeConvertOptions {
    /// <summary>
    /// 是否使用Utc日期,默认值: false
    /// </summary>
    public bool IsUseUtc { get; set; }
    /// <summary>
    /// 当日期 Kind 属性为 DateTimeKind.Unspecified 时,是否将其当做 Utc 日期,默认值: false
    /// </summary>
    public bool UnspecifiedIsUtc { get; set; }
}
