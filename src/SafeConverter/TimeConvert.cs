namespace SafeConverter;

/// <summary>
/// 时间转换工具类
/// </summary>
public static class TimeConvert {

    #region 字段

    /// <summary>
    /// 本地时区,默认取系统时区。仅供测试注入带 DST 规则的时区,
    /// 修改方须置于 TimeConvertGlobalSwitches 集合并在 try/finally 中还原;生产代码只读。
    /// </summary>
    internal static TimeZoneInfo LocalZone = TimeZoneInfo.Local;

    #endregion

    #region 常量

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

    #endregion

    #region IsUseUtc

    /// <summary>
    /// 是否使用Utc日期,默认值: false
    /// </summary>
    public static bool IsUseUtc { get; set; }

    #endregion

    #region UnspecifiedIsUtc

    /// <summary>
    /// 未指定时区日期是否按Utc解释,默认值: false
    /// </summary>
    public static bool UnspecifiedIsUtc { get; set; }

    #endregion

    #region Normalize

    /// <summary>
    /// 标准化日期
    /// </summary>
    /// <param name="date">日期</param>
    public static DateTime? Normalize( DateTime? date ) {
        return Normalize( date, null );
    }

    /// <summary>
    /// 标准化日期
    /// </summary>
    /// <param name="date">日期</param>
    /// <param name="options">转换选项</param>
    public static DateTime? Normalize( DateTime? date, TimeConvertOptions options ) {
        if( date == null )
            return null;
        return NormalizeCore( date.Value, options );
    }

    /// <summary>
    /// 转换为标准化日期
    /// </summary>
    private static DateTime NormalizeCore( DateTime date, TimeConvertOptions options ) {
        if( options?.IsUseUtc ?? IsUseUtc )
            return NormalizeToUtcTime( date, options );
        return NormalizeToLocalTime( date, options );
    }

    /// <summary>
    /// 转换为UTC日期
    /// </summary>
    private static DateTime NormalizeToUtcTime( DateTime date, TimeConvertOptions options ) {
        if( date.Kind == DateTimeKind.Utc )
            return date;
        bool unspecifiedIsUtc = options?.UnspecifiedIsUtc ?? UnspecifiedIsUtc;
        if( date.Kind == DateTimeKind.Unspecified && unspecifiedIsUtc )
            return DateTime.SpecifyKind( date, DateTimeKind.Utc );
        return WallToUtc( date );
    }

    /// <summary>
    /// 转换为本地日期
    /// </summary>
    private static DateTime NormalizeToLocalTime( DateTime date, TimeConvertOptions options ) {
        if( date.Kind == DateTimeKind.Local )
            return date;
        bool unspecifiedIsUtc = options?.UnspecifiedIsUtc ?? UnspecifiedIsUtc;
        if( date.Kind == DateTimeKind.Unspecified && unspecifiedIsUtc == false )
            return DateTime.SpecifyKind( date, DateTimeKind.Local );
        return UtcToWall( date.Ticks );
    }

    /// <summary>
    /// 墙上时间按 LocalZone 转 UTC 刻度,越界钳制,不抛异常
    /// </summary>
    private static DateTime WallToUtc( DateTime wall ) {
        TimeSpan offset = LocalZone.GetUtcOffset( DateTime.SpecifyKind( wall, DateTimeKind.Unspecified ) );
        long utcTicks = wall.Ticks - offset.Ticks;
        if( utcTicks < DateTime.MinValue.Ticks )
            utcTicks = DateTime.MinValue.Ticks;
        else if( utcTicks > DateTime.MaxValue.Ticks )
            utcTicks = DateTime.MaxValue.Ticks;
        return new DateTime( utcTicks, DateTimeKind.Utc );
    }

    /// <summary>
    /// UTC 刻度按 LocalZone 转本地墙上时间,越界钳制,不抛异常
    /// </summary>
    internal static DateTime UtcToWall( long utcTicks ) {
        TimeSpan offset = LocalZone.GetUtcOffset( new DateTime( utcTicks, DateTimeKind.Utc ) );
        long wallTicks = utcTicks + offset.Ticks;
        if( wallTicks < DateTime.MinValue.Ticks )
            wallTicks = DateTime.MinValue.Ticks;
        else if( wallTicks > DateTime.MaxValue.Ticks )
            wallTicks = DateTime.MaxValue.Ticks;
        return new DateTime( wallTicks, DateTimeKind.Local );
    }

    /// <summary>
    /// 标准化日期
    /// </summary>
    /// <param name="date">日期</param>
    public static DateTime Normalize( DateTime date ) {
        return NormalizeCore( date, null );
    }

    /// <summary>
    /// 标准化日期,使用调用方提供的选项
    /// </summary>
    /// <param name="date">日期</param>
    /// <param name="options">转换选项</param>
    public static DateTime Normalize( DateTime date, TimeConvertOptions options ) {
        return NormalizeCore( date, options );
    }

    /// <summary>
    /// 标准化带偏移时间
    /// </summary>
    /// <param name="offsetTime">带偏移时间</param>
    public static DateTimeOffset? Normalize( DateTimeOffset? offsetTime ) {
        return Normalize( offsetTime, null );
    }

    /// <summary>
    /// 标准化带偏移时间
    /// </summary>
    /// <param name="offsetTime">带偏移时间</param>
    /// <param name="options">转换选项</param>
    public static DateTimeOffset? Normalize( DateTimeOffset? offsetTime, TimeConvertOptions options ) {
        if( offsetTime == null )
            return null;
        return Normalize( offsetTime.Value, options );
    }

    /// <summary>
    /// 标准化带偏移时间
    /// </summary>
    /// <param name="offsetTime">带偏移时间</param>
    public static DateTimeOffset Normalize( DateTimeOffset offsetTime ) {
        return Normalize( offsetTime, null );
    }

    /// <summary>
    /// 标准化带偏移时间
    /// </summary>
    /// <param name="offsetTime">带偏移时间</param>
    /// <param name="options">转换选项</param>
    public static DateTimeOffset Normalize( DateTimeOffset offsetTime, TimeConvertOptions options ) {
        if( options?.IsUseUtc ?? IsUseUtc )
            return offsetTime.ToUniversalTime();
        long utcTicks = offsetTime.UtcTicks;
        TimeSpan offset = LocalZone.GetUtcOffset( new DateTime( utcTicks, DateTimeKind.Utc ) );
        long wallTicks = utcTicks + offset.Ticks;
        if( wallTicks < DateTime.MinValue.Ticks )
            wallTicks = DateTime.MinValue.Ticks;
        else if( wallTicks > DateTime.MaxValue.Ticks )
            wallTicks = DateTime.MaxValue.Ticks;
        return new DateTimeOffset( wallTicks, offset );
    }

    #endregion

    #region TryNormalizeLocal

    /// <summary>
    /// 按本地时间语义标准化日期时间
    /// </summary>
    /// <param name="dateTime">未指定时区的日期时间</param>
    /// <param name="result">标准化结果</param>
    internal static bool TryNormalizeLocal( DateTime dateTime, out DateTimeOffset result ) {
        result = default;
        bool unspecifiedIsUtc = dateTime.Kind == DateTimeKind.Unspecified && UnspecifiedIsUtc;
        TimeSpan offset = unspecifiedIsUtc ? TimeSpan.Zero : LocalZone.GetUtcOffset( DateTime.SpecifyKind( dateTime, DateTimeKind.Unspecified ) );
        return TryNormalizeOffset( dateTime, offset, out result );
    }

    #endregion

    #region TryNormalizeOffset

    /// <summary>
    /// 按指定偏移标准化日期时间,结果与 Normalize(DateTimeOffset) 一致
    /// </summary>
    /// <param name="dateTime">未指定时区的日期时间</param>
    /// <param name="offset">源时区偏移</param>
    /// <param name="result">标准化结果</param>
    internal static bool TryNormalizeOffset( DateTime dateTime, TimeSpan offset, out DateTimeOffset result ) {
        result = default;
        long utcTicks = dateTime.Ticks - offset.Ticks;
        if( utcTicks < DateTime.MinValue.Ticks || utcTicks > DateTime.MaxValue.Ticks )
            return false;
        if( IsUseUtc ) {
            result = new DateTimeOffset( utcTicks, TimeSpan.Zero );
            return true;
        }
        TimeSpan localOffset = LocalZone.GetUtcOffset( new DateTime( utcTicks, DateTimeKind.Utc ) );
        long localTicks = utcTicks + localOffset.Ticks;
        if( localTicks < DateTime.MinValue.Ticks )
            localTicks = DateTime.MinValue.Ticks;
        else if( localTicks > DateTime.MaxValue.Ticks )
            localTicks = DateTime.MaxValue.Ticks;
        result = new DateTimeOffset( localTicks, localOffset );
        return true;
    }

    #endregion

    #region GetTimeFromUnixTimeMilliseconds

    /// <summary>
    /// 从Unix时间戳获取日期,精确到毫秒
    /// </summary>
    /// <param name="milliseconds">毫秒数</param>
    public static DateTime GetTimeFromUnixTimeMilliseconds( long milliseconds ) {
        if( milliseconds < MinUnixMilliseconds || milliseconds > MaxUnixMilliseconds )
            return default;
        if( IsUseUtc )
            return DateTimeOffset.FromUnixTimeMilliseconds( milliseconds ).UtcDateTime;
        return UtcToWall( DateTimeOffset.FromUnixTimeMilliseconds( milliseconds ).UtcTicks );
    }

    #endregion

    #region GetTimeFromUnixTimeSeconds

    /// <summary>
    /// 从Unix时间戳获取日期,精确到秒
    /// </summary>
    /// <param name="seconds">秒数</param>
    public static DateTime GetTimeFromUnixTimeSeconds( long seconds ) {
        if( seconds < MinUnixSeconds || seconds > MaxUnixSeconds )
            return default;
        if( IsUseUtc )
            return DateTimeOffset.FromUnixTimeSeconds( seconds ).UtcDateTime;
        return UtcToWall( DateTimeOffset.FromUnixTimeSeconds( seconds ).UtcTicks );
    }

    #endregion
}
