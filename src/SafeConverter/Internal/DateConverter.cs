namespace SafeConverter.Internal;

/// <summary>
/// 日期转换器
/// </summary>
internal static class DateConverter {
    /// <summary>
    /// 日期格式
    /// </summary>
    private static readonly string[] DatePatterns = [
        "yyyyMMddHHmmss",
        "yyyyMMdd",
    ];

    /// <summary>
    /// 转换为可空日期时间
    /// </summary>
    /// <param name="value">输入值</param>
    public static DateTime? ToDateTimeOrNull( string value ) {
        if( string.IsNullOrEmpty( value ) )
            return null;
        return TryConvert( value, out var date ) ? TimeConvert.Normalize( date ) : null;
    }

    /// <summary>
    /// 转换为日期时间核心逻辑
    /// </summary>
    private static bool TryConvert( string value, out DateTime result ) {
        result = default;
        if( TryParseUnixTimestamp( value, out result ) )
            return true;
        // 纯数字 8/14 位即紧凑日期,直接走精确格式,避免 DateTime.TryParse 的失败成本
        bool isCompact = IsCompactDate( value );
        if( isCompact && DateTime.TryParseExact( value, DatePatterns, CultureInfo.InvariantCulture, DateTimeStyles.None, out result ) )
            return true;
        if( DateTime.TryParse( value, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out result ) )
            return true;
        if( isCompact )
            return false;
        return DateTime.TryParseExact( value, DatePatterns, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out result );
    }

    /// <summary>
    /// 是否为紧凑日期(8位日期或14位日期时间,全部为数字)
    /// </summary>
    internal static bool IsCompactDate( ReadOnlySpan<char> value ) {
        if( value.Length != 8 && value.Length != 14 )
            return false;
        for( int i = 0; i < value.Length; i++ ) {
            if( (uint)( value[i] - '0' ) > 9 )
                return false;
        }
        return true;
    }

    /// <summary>
    /// 解析为 Unix 时间戳
    /// </summary>
    private static bool TryParseUnixTimestamp( string value, out DateTime result ) {
        result = default;
        if( value.Length != 10 && value.Length != 13 )
            return false;
        foreach( var c in value ) {
            if( char.IsDigit( c ) == false )
                return false;
        }
        if( long.TryParse( value, out long num ) == false )
            return false;
        if( num is >= 10000000000 and <= 9999999999999 ) {
            result = TimeConvert.GetTimeFromUnixTimeMilliseconds( num );
            return true;
        }
        if( num is >= 1000000000 and <= 9999999999 ) {
            result = TimeConvert.GetTimeFromUnixTimeSeconds( num );
            return true;
        }
        return false;
    }
}
