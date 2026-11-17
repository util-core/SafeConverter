namespace SafeConverter;

/// <summary>
/// 时间转换选项,用于替代进程级静态开关,支持多租户/多线程隔离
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
        return Normalize( date, null );
    }

    /// <summary>
    /// 标准化日期,使用调用方提供的选项,避免依赖进程级静态开关
    /// </summary>
    /// <param name="date">日期</param>
    /// <param name="options">转换选项,null 时使用静态默认值</param>
    public static System.DateTime? Normalize( System.DateTime? date, TimeConvertOptions options ) {
        if( date == null )
            return null;
        return NormalizeCore( date.Value, options );
    }

    /// <summary>
    /// 转换为标准化日期
    /// </summary>
    private static System.DateTime NormalizeCore( System.DateTime date, TimeConvertOptions options ) {
        if( date == MinDate )
            return System.DateTime.SpecifyKind( MinDate, date.Kind );
        if( options?.IsUseUtc ?? IsUseUtc )
            return NormalizeToUtcTime( date, options );
        return NormalizeToLocalTime( date, options );
    }

    /// <summary>
    /// 转换为UTC日期
    /// </summary>
    private static System.DateTime NormalizeToUtcTime( System.DateTime date, TimeConvertOptions options ) {
        if( date.Kind == System.DateTimeKind.Utc )
            return date;
        bool unspecifiedIsUtc = options?.UnspecifiedIsUtc ?? UnspecifiedIsUtc;
        if( date.Kind == System.DateTimeKind.Unspecified && unspecifiedIsUtc )
            return System.DateTime.SpecifyKind( date, System.DateTimeKind.Utc );
        return date.ToUniversalTime();
    }

    /// <summary>
    /// 转换为本地日期
    /// </summary>
    private static System.DateTime NormalizeToLocalTime( System.DateTime date, TimeConvertOptions options ) {
        if( date.Kind == System.DateTimeKind.Local )
            return date;
        bool unspecifiedIsUtc = options?.UnspecifiedIsUtc ?? UnspecifiedIsUtc;
        if( date.Kind == System.DateTimeKind.Unspecified && unspecifiedIsUtc == false )
            return System.DateTime.SpecifyKind( date, System.DateTimeKind.Local );
        return date.ToLocalTime();
    }

    /// <summary>
    /// 标准化日期
    /// </summary>
    /// <param name="date">日期</param>
    public static System.DateTime Normalize( System.DateTime date ) {
        return NormalizeCore( date, null );
    }

    /// <summary>
    /// 标准化日期,使用调用方提供的选项
    /// </summary>
    /// <param name="date">日期</param>
    /// <param name="options">转换选项,null 时使用静态默认值</param>
    public static System.DateTime Normalize( System.DateTime date, TimeConvertOptions options ) {
        return NormalizeCore( date, options );
    }

    /// <summary>
    /// 标准化带偏移时间
    /// </summary>
    /// <param name="offsetTime">带偏移时间</param>
    public static System.DateTimeOffset? Normalize( System.DateTimeOffset? offsetTime ) {
        return Normalize( offsetTime, null );
    }

    /// <summary>
    /// 标准化带偏移时间,使用调用方提供的选项
    /// </summary>
    /// <param name="offsetTime">带偏移时间</param>
    /// <param name="options">转换选项,null 时使用静态默认值</param>
    public static System.DateTimeOffset? Normalize( System.DateTimeOffset? offsetTime, TimeConvertOptions options ) {
        if( offsetTime == null )
            return null;
        return Normalize( offsetTime.Value, options );
    }

    /// <summary>
    /// 标准化带偏移时间
    /// </summary>
    /// <param name="offsetTime">带偏移时间</param>
    public static System.DateTimeOffset Normalize( System.DateTimeOffset offsetTime ) {
        return Normalize( offsetTime, null );
    }

    /// <summary>
    /// 标准化带偏移时间,使用调用方提供的选项
    /// </summary>
    /// <param name="offsetTime">带偏移时间</param>
    /// <param name="options">转换选项,null 时使用静态默认值</param>
    public static System.DateTimeOffset Normalize( System.DateTimeOffset offsetTime, TimeConvertOptions options ) {
        if( options?.IsUseUtc ?? IsUseUtc )
            return offsetTime.ToUniversalTime();
        return offsetTime.ToLocalTime();
    }

    /// <summary>
    /// 按本地时间语义标准化日期时间,无偏移信息时与 DateTimeOffset 的本地假设一致
    /// </summary>
    /// <param name="dateTime">未指定时区的日期时间</param>
    /// <param name="result">标准化结果</param>
    internal static bool TryNormalizeLocal( System.DateTime dateTime, out System.DateTimeOffset result ) {
        result = default;
        System.TimeSpan offset = System.TimeZoneInfo.Local.GetUtcOffset( dateTime );
        return TryNormalizeOffset( dateTime, offset, out result );
    }

    /// <summary>
    /// 按指定偏移标准化日期时间,结果与 Normalize(DateTimeOffset) 一致
    /// </summary>
    /// <param name="dateTime">未指定时区的日期时间</param>
    /// <param name="offset">源时区偏移</param>
    /// <param name="result">标准化结果</param>
    internal static bool TryNormalizeOffset( System.DateTime dateTime, System.TimeSpan offset, out System.DateTimeOffset result ) {
        result = default;
        long utcTicks = dateTime.Ticks - offset.Ticks;
        if( utcTicks < System.DateTime.MinValue.Ticks || utcTicks > System.DateTime.MaxValue.Ticks )
            return false;
        if( IsUseUtc ) {
            result = new System.DateTimeOffset( utcTicks, System.TimeSpan.Zero );
            return true;
        }
        System.TimeSpan localOffset = System.TimeZoneInfo.Local.GetUtcOffset( new System.DateTime( utcTicks, System.DateTimeKind.Utc ) );
        long localTicks = utcTicks + localOffset.Ticks;
        if( localTicks < System.DateTime.MinValue.Ticks )
            localTicks = System.DateTime.MinValue.Ticks;
        else if( localTicks > System.DateTime.MaxValue.Ticks )
            localTicks = System.DateTime.MaxValue.Ticks;
        result = new System.DateTimeOffset( localTicks, localOffset );
        return true;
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
