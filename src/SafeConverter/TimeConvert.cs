namespace SafeConverter;

/// <summary>
/// 时间转换工具类
/// </summary>
public static class TimeConvert {
    /// <summary>
    /// 是否使用Utc日期,默认值: false
    /// </summary>
    public static bool IsUseUtc { get; set; }

    /// <summary>
    /// 当日期 Kind 属性为 DateTimeKind.Unspecified 时,是否将其当做 Utc 日期,默认值: false
    /// </summary>
    public static bool UnspecifiedIsUtc { get; set; }

    /// <summary>
    /// 最小日期
    /// </summary>
    private static readonly System.DateTime MinDate = System.DateTime.MinValue;
    /// <summary>
    /// Unix 毫秒时间戳下限(对应 DateTime.MinValue)
    /// </summary>
    private const long MinUnixMilliseconds = -62135596800000L;
    /// <summary>
    /// Unix 毫秒时间戳上限(对应 DateTime.MaxValue)
    /// </summary>
    private const long MaxUnixMilliseconds = 253402300799999L;
    /// <summary>
    /// Unix 秒时间戳下限(对应 DateTime.MinValue)
    /// </summary>
    private const long MinUnixSeconds = -62135596800L;
    /// <summary>
    /// Unix 秒时间戳上限(对应 DateTime.MaxValue)
    /// </summary>
    private const long MaxUnixSeconds = 253402300799L;

    /// <summary>
    /// 标准化日期
    /// </summary>
    /// <param name="date">日期</param>
    public static System.DateTime? Normalize( System.DateTime? date ) {
        if( date == null )
            return null;
        return NormalizeCore( date.Value );
    }

    /// <summary>
    /// 转换为标准化日期
    /// </summary>
    private static System.DateTime NormalizeCore( System.DateTime date ) {
        if( date == MinDate )
            return MinDate;
        if( IsUseUtc )
            return NormalizeToUtcTime( date );
        return NormalizeToLocalTime( date );
    }

    /// <summary>
    /// 转换为UTC日期
    /// </summary>
    private static System.DateTime NormalizeToUtcTime( System.DateTime date ) {
        if( date.Kind == System.DateTimeKind.Utc )
            return date;
        if( date.Kind == System.DateTimeKind.Unspecified && UnspecifiedIsUtc )
            return System.DateTime.SpecifyKind( date, System.DateTimeKind.Utc );
        return date.ToUniversalTime();
    }

    /// <summary>
    /// 转换为本地日期
    /// </summary>
    private static System.DateTime NormalizeToLocalTime( System.DateTime date ) {
        if( date.Kind == System.DateTimeKind.Local )
            return date;
        if( date.Kind == System.DateTimeKind.Unspecified && UnspecifiedIsUtc == false )
            return System.DateTime.SpecifyKind( date, System.DateTimeKind.Local );
        return date.ToLocalTime();
    }

    /// <summary>
    /// 标准化日期
    /// </summary>
    /// <param name="date">日期</param>
    public static System.DateTime Normalize( System.DateTime date ) {
        return NormalizeCore( date );
    }

    /// <summary>
    /// 标准化带偏移时间
    /// </summary>
    /// <param name="offsetTime">带偏移时间</param>
    public static System.DateTimeOffset? Normalize( System.DateTimeOffset? offsetTime ) {
        if( offsetTime == null )
            return null;
        return Normalize( offsetTime.Value );
    }

    /// <summary>
    /// 标准化带偏移时间
    /// </summary>
    /// <param name="offsetTime">带偏移时间</param>
    public static System.DateTimeOffset Normalize( System.DateTimeOffset offsetTime ) {
        if( IsUseUtc )
            return offsetTime.ToUniversalTime();
        return offsetTime.ToLocalTime();
    }

    /// <summary>
    /// 从Unix时间戳获取日期,精确到毫秒
    /// </summary>
    /// <param name="milliseconds">毫秒数</param>
    public static System.DateTime GetTimeFromUnixTimeMilliseconds( long milliseconds ) {
        if( milliseconds < MinUnixMilliseconds || milliseconds > MaxUnixMilliseconds )
            return default;
        if( IsUseUtc )
            return System.DateTimeOffset.FromUnixTimeMilliseconds( milliseconds ).UtcDateTime;
        return System.DateTimeOffset.FromUnixTimeMilliseconds( milliseconds ).LocalDateTime;
    }

    /// <summary>
    /// 从Unix时间戳获取日期,精确到秒
    /// </summary>
    /// <param name="seconds">秒数</param>
    public static System.DateTime GetTimeFromUnixTimeSeconds( long seconds ) {
        if( seconds < MinUnixSeconds || seconds > MaxUnixSeconds )
            return default;
        if( IsUseUtc )
            return System.DateTimeOffset.FromUnixTimeSeconds( seconds ).UtcDateTime;
        return System.DateTimeOffset.FromUnixTimeSeconds( seconds ).LocalDateTime;
    }
}
