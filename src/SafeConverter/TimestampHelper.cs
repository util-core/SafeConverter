namespace SafeConverter;

/// <summary>
/// 时间戳辅助类
/// </summary>
public static class TimestampHelper {
    /// <summary>
    /// 将时间戳数值转换为日期时间,自动识别秒与毫秒量级
    /// </summary>
    /// <param name="timestamp">时间戳</param>
    /// <param name="date">输出时间</param>
    public static bool TryConvert( long timestamp, out System.DateTime date ) {
        date = default;
        if( timestamp is >= 10000000000 and <= 9999999999999 ) {
            date = TimeConvert.GetTimeFromUnixTimeMilliseconds( timestamp );
            return true;
        }
        if( timestamp is >= 1000000000 and <= 9999999999 ) {
            date = TimeConvert.GetTimeFromUnixTimeSeconds( timestamp );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 将时间戳数值转换为日期时间
    /// </summary>
    /// <param name="timestamp">时间戳</param>
    public static System.DateTime? ToDateTimeOrNull( long timestamp ) {
        if( TryConvert( timestamp, out var date ) )
            return TimeConvert.Normalize( date );
        return null;
    }
}
