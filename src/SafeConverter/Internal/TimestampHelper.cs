namespace SafeConverter.Internal;

/// <summary>
/// 时间戳辅助类
/// </summary>
internal static class TimestampHelper {
    /// <summary>
    /// 将时间戳数值转换为日期时间,自动识别秒与毫秒量级
    /// </summary>
    /// <param name="timestamp">时间戳</param>
    /// <param name="date">输出时间</param>
    public static bool TryConvert( long timestamp, out DateTime date ) {
        return TryConvert( timestamp, out date, out _ );
    }

    /// <summary>
    /// 将时间戳转换为日期时间,并输出绝对时刻刻度
    /// </summary>
    /// <param name="timestamp">时间戳</param>
    /// <param name="date">输出时间</param>
    /// <param name="utcTicks">绝对时刻刻度</param>
    public static bool TryConvert( long timestamp, out DateTime date, out long utcTicks ) {
        date = default;
        utcTicks = default;
        if( timestamp is >= 10000000000 and <= 9999999999999 ) {
            utcTicks = DateTimeOffset.FromUnixTimeMilliseconds( timestamp ).UtcTicks;
            date = TimeConvert.GetTimeFromUnixTimeMilliseconds( timestamp );
            return true;
        }
        if( timestamp is >= 1000000000 and <= 9999999999 ) {
            utcTicks = DateTimeOffset.FromUnixTimeSeconds( timestamp ).UtcTicks;
            date = TimeConvert.GetTimeFromUnixTimeSeconds( timestamp );
            return true;
        }
        return false;
    }
}
