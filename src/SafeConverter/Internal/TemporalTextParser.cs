namespace SafeConverter.Internal;

/// <summary>
/// 时间族文本解析公共入口
/// </summary>
internal static class TemporalTextParser {
    /// <summary>
    /// 栈分配最大阈值
    /// </summary>
    private const int Utf8StackAllocThreshold = 256;
    /// <summary>
    /// ASCII 数字零
    /// </summary>
    private const uint Zero = (uint)'0';
    /// <summary>
    /// 固定不变区域文化
    /// </summary>
    private static readonly CultureInfo InvariantCulture = CultureInfo.InvariantCulture;
    /// <summary>
    /// 常见日期时间模式列表
    /// </summary>
    private static readonly string[] DatePatterns = [
        "yyyyMMddHHmmss",
        "yyyyMMdd",
    ];

    /// <summary>
    /// 解析为 DateTime 类型
    /// </summary>
    public static bool TryParseDateTime<TElement, T>( ReadOnlySpan<TElement> value, out T result )
        where TElement : unmanaged, INumber<TElement> {
        result = default;
        if( TryParseDateTimeCore( value, out DateTime date ) ) {
            result = GenericTypeConverter.FromDateTime<T>( TimeConvert.Normalize( date ) );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 DateTime 类型核心
    /// </summary>
    private static bool TryParseDateTimeCore<TElement>( ReadOnlySpan<TElement> value, out DateTime result )
        where TElement : unmanaged, INumber<TElement> {
        result = default;
        if( TryParseUnixTimestamp( value, out DateTime date, out _ ) ) {
            result = date;
            return true;
        }
        bool isCompact = value.Length == 8 || value.Length == 14;
        if( isCompact && DateTextParser.TryParseCompact( value, out result ) )
            return true;
        if( DateTextParser.TryParseIso( value, out result ) )
            return true;
        if( DateTextParser.IsIsoDateTimeStructure( value ) )
            return false;
        if( DateTextParser.TryParseIsoDate( value, out result ) )
            return true;
        if( DateTextParser.IsIsoDateStructure( value ) )
            return false;
        return TryParseDateTimeFallback( value, isCompact, out result );
    }

    /// <summary>
    /// 解析为 DateTime 类型 BCL 回退
    /// </summary>
    private static bool TryParseDateTimeFallback<TElement>( ReadOnlySpan<TElement> value, bool isCompact, out DateTime result )
        where TElement : unmanaged, INumber<TElement> {
        result = default;
        if( CanUseTemporalFallback( value, true ) == false )
            return false;
        if( typeof( TElement ) == typeof( char ) )
            return TryParseDateTimeChars( MemoryMarshal.Cast<TElement, char>( value ), isCompact, out result );
        if( value.Length > Utf8StackAllocThreshold )
            return false;
        Span<char> charBuffer = stackalloc char[value.Length];
        int written = Encoding.UTF8.GetChars( MemoryMarshal.Cast<TElement, byte>( value ), charBuffer );
        return TryParseDateTimeChars( charBuffer.Slice( 0, written ), isCompact, out result );
    }

    /// <summary>
    /// 解析为 DateTime 类型字符回退
    /// </summary>
    private static bool TryParseDateTimeChars( ReadOnlySpan<char> value, bool isCompact, out DateTime result ) {
        result = default;
        if( DateTime.TryParse( value, InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out DateTime datetime ) ) {
            result = datetime;
            return true;
        }
        if( isCompact )
            return false;
        if( DateTime.TryParseExact( value, DatePatterns, InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out datetime ) ) {
            result = datetime;
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 Unix 时间戳
    /// </summary>
    private static bool TryParseUnixTimestamp<TElement>( ReadOnlySpan<TElement> value, out DateTime result, out long utcTicks )
        where TElement : unmanaged, INumber<TElement> {
        result = default;
        utcTicks = default;
        if( value.Length < 10 )
            return false;
        if( value.Length > 13 && uint.CreateChecked( value[0] ) != Zero )
            return false;
        ulong timestamp = 0;
        for( int i = 0; i < value.Length; i++ ) {
            uint digit = uint.CreateChecked( value[i] ) - Zero;
            if( digit > 9 )
                return false;
            if( timestamp > (ulong)long.MaxValue / 10 )
                return false;
            timestamp = timestamp * 10 + digit;
        }
        if( timestamp > long.MaxValue )
            return false;
        if( TimestampHelper.TryConvert( (long)timestamp, out DateTime date, out utcTicks ) ) {
            result = date;
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 DateTimeOffset 类型
    /// </summary>
    public static bool TryParseDateTimeOffset<TElement, T>( ReadOnlySpan<TElement> value, out T result )
        where TElement : unmanaged, INumber<TElement> {
        result = default;
        if( TryParseDateTimeOffsetCore( value, out DateTimeOffset dateTimeOffset ) ) {
            result = GenericTypeConverter.FromDateTimeOffset<T>( dateTimeOffset );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 DateTimeOffset 类型核心
    /// </summary>
    private static bool TryParseDateTimeOffsetCore<TElement>( ReadOnlySpan<TElement> value, out DateTimeOffset result )
        where TElement : unmanaged, INumber<TElement> {
        result = default;
        if( TryParseUnixTimestamp( value, out DateTime date, out long utcTicks ) ) {
            result = TimeConvert.Normalize( new DateTimeOffset( utcTicks, TimeSpan.Zero ) );
            return true;
        }
        bool isCompact = value.Length == 8 || value.Length == 14;
        if( isCompact && DateTextParser.TryParseCompact( value, out date ) )
            return TimeConvert.TryNormalizeLocal( date, out result );
        if( DateTextParser.TryParseIsoOffset( value, out date, out TimeSpan offset ) )
            return TimeConvert.TryNormalizeOffset( date, offset, out result );
        if( DateTextParser.IsIsoOffsetStructure( value ) )
            return false;
        if( DateTextParser.TryParseIso( value, out date ) )
            return TimeConvert.TryNormalizeLocal( date, out result );
        if( DateTextParser.IsIsoDateTimeStructure( value ) )
            return false;
        if( DateTextParser.TryParseIsoDate( value, out date ) )
            return TimeConvert.TryNormalizeLocal( date, out result );
        if( DateTextParser.IsIsoDateStructure( value ) )
            return false;
        return TryParseDateTimeOffsetFallback( value, out result );
    }

    /// <summary>
    /// 解析为 DateTimeOffset 类型 BCL 回退
    /// </summary>
    private static bool TryParseDateTimeOffsetFallback<TElement>( ReadOnlySpan<TElement> value, out DateTimeOffset result )
        where TElement : unmanaged, INumber<TElement> {
        result = default;
        if( CanUseTemporalFallback( value, true ) == false )
            return false;
        if( typeof( TElement ) == typeof( char ) )
            return TryParseDateTimeOffsetChars( MemoryMarshal.Cast<TElement, char>( value ), out result );
        if( value.Length > Utf8StackAllocThreshold )
            return false;
        Span<char> charBuffer = stackalloc char[value.Length];
        int written = Encoding.UTF8.GetChars( MemoryMarshal.Cast<TElement, byte>( value ), charBuffer );
        return TryParseDateTimeOffsetChars( charBuffer.Slice( 0, written ), out result );
    }

    /// <summary>
    /// 解析为 DateTimeOffset 类型字符回退
    /// </summary>
    private static bool TryParseDateTimeOffsetChars( ReadOnlySpan<char> value, out DateTimeOffset result ) {
        result = default;
        if( DateTimeOffset.TryParse( value, InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out DateTimeOffset dateTimeOffset ) ) {
            if( TimeConvert.UnspecifiedIsUtc
                && DateTime.TryParse( value, InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out DateTime wallClock )
                && wallClock.Kind == DateTimeKind.Unspecified )
                return TimeConvert.TryNormalizeLocal( wallClock, out result );
            result = TimeConvert.Normalize( dateTimeOffset );
            return true;
        }
        if( DateTime.TryParseExact( value, DatePatterns, InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out DateTime compact ) )
            return TimeConvert.TryNormalizeLocal( compact, out result );
        return false;
    }

    /// <summary>
    /// 解析为 DateOnly 类型
    /// </summary>
    public static bool TryParseDateOnly<TElement, T>( ReadOnlySpan<TElement> value, out T result )
        where TElement : unmanaged, INumber<TElement> {
        result = default;
        if( TryParseDateOnlyCore( value, out DateOnly dateOnly ) ) {
            result = GenericTypeConverter.FromDateOnly<T>( dateOnly );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 DateOnly 类型核心
    /// </summary>
    private static bool TryParseDateOnlyCore<TElement>( ReadOnlySpan<TElement> value, out DateOnly result )
        where TElement : unmanaged, INumber<TElement> {
        result = default;
        int length = value.Length;
        if( ( length == 8 || length == 14 ) && DateTextParser.TryParseCompactDateOnly( value, out result ) )
            return true;
        if( DateTextParser.TryParseIsoDateOnly( value, out result ) )
            return true;
        if( DateTextParser.IsIsoDateStructure( value ) )
            return false;
        if( length == 19 ) {
            if( ( uint.CreateChecked( value[10] ) | 0x20 ) == (uint)'t' && DateTextParser.TryParseIso( value, out DateTime dateTime ) ) {
                result = DateOnly.FromDateTime( dateTime );
                return true;
            }
            if( DateTextParser.IsIsoDateTimeStructure( value ) )
                return false;
        }
        return TryParseDateOnlyFallback( value, out result );
    }

    /// <summary>
    /// 解析为 DateOnly 类型 BCL 回退
    /// </summary>
    private static bool TryParseDateOnlyFallback<TElement>( ReadOnlySpan<TElement> value, out DateOnly result )
        where TElement : unmanaged, INumber<TElement> {
        result = default;
        if( CanUseTemporalFallback( value, true ) == false )
            return false;
        if( typeof( TElement ) == typeof( char ) )
            return TryParseDateOnlyChars( MemoryMarshal.Cast<TElement, char>( value ), out result );
        if( value.Length > Utf8StackAllocThreshold )
            return false;
        Span<char> charBuffer = stackalloc char[value.Length];
        int written = Encoding.UTF8.GetChars( MemoryMarshal.Cast<TElement, byte>( value ), charBuffer );
        return TryParseDateOnlyChars( charBuffer.Slice( 0, written ), out result );
    }

    /// <summary>
    /// 解析为 DateOnly 类型字符回退
    /// </summary>
    private static bool TryParseDateOnlyChars( ReadOnlySpan<char> value, out DateOnly result ) {
        result = default;
        if( DateOnly.TryParse( value, InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out DateOnly dateOnly ) ) {
            result = dateOnly;
            return true;
        }
        if( DateOnly.TryParseExact( value, DatePatterns, InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out dateOnly ) ) {
            result = dateOnly;
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 TimeOnly 类型
    /// </summary>
    public static bool TryParseTimeOnly<TElement, T>( ReadOnlySpan<TElement> value, out T result )
        where TElement : unmanaged, INumber<TElement> {
        result = default;
        if( TryParseTimeOnlyCore( value, out TimeOnly timeOnly ) ) {
            result = GenericTypeConverter.FromTimeOnly<T>( timeOnly );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 TimeOnly 类型核心
    /// </summary>
    private static bool TryParseTimeOnlyCore<TElement>( ReadOnlySpan<TElement> value, out TimeOnly result )
        where TElement : unmanaged, INumber<TElement> {
        result = default;
        int length = value.Length;
        if( length == 19
            && ( uint.CreateChecked( value[10] ) | 0x20 ) == (uint)'t'
            && DateTextParser.TryParseIso( value, out DateTime dateTime ) ) {
            result = TimeOnly.FromDateTime( dateTime );
            return true;
        }
        if( length == 19 && DateTextParser.IsIsoDateTimeStructure( value ) )
            return false;
        TimeParseStatus status = TimeTextParser.TryParse( value, out TimeOnly timeOnly );
        if( status == TimeParseStatus.Success ) {
            result = timeOnly;
            return true;
        }
        if( status == TimeParseStatus.Invalid )
            return false;
        return TryParseTimeOnlyFallback( value, out result );
    }

    /// <summary>
    /// 解析为 TimeOnly 类型 BCL 回退
    /// </summary>
    private static bool TryParseTimeOnlyFallback<TElement>( ReadOnlySpan<TElement> value, out TimeOnly result )
        where TElement : unmanaged, INumber<TElement> {
        result = default;
        if( CanUseTemporalFallback( value, true ) == false )
            return false;
        if( typeof( TElement ) == typeof( char ) )
            return TryParseTimeOnlyChars( MemoryMarshal.Cast<TElement, char>( value ), out result );
        if( value.Length > Utf8StackAllocThreshold )
            return false;
        Span<char> charBuffer = stackalloc char[value.Length];
        int written = Encoding.UTF8.GetChars( MemoryMarshal.Cast<TElement, byte>( value ), charBuffer );
        return TryParseTimeOnlyChars( charBuffer.Slice( 0, written ), out result );
    }

    /// <summary>
    /// 解析为 TimeOnly 类型字符回退
    /// </summary>
    private static bool TryParseTimeOnlyChars( ReadOnlySpan<char> value, out TimeOnly result ) {
        result = default;
        if( TimeOnly.TryParse( value, InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out TimeOnly timeOnly ) ) {
            result = timeOnly;
            return true;
        }
        return false;
    }

    /// <summary>
    /// 判断文本是否值得进入区域文化回退解析
    /// </summary>
    private static bool CanUseTemporalFallback<TElement>( ReadOnlySpan<TElement> value, bool requireCompactLength )
        where TElement : unmanaged, INumber<TElement> {
        bool hasDigit = false;
        bool hasNonDigit = false;
        for( int i = 0; i < value.Length; i++ ) {
            uint digit = uint.CreateChecked( value[i] ) - Zero;
            if( digit <= 9 )
                hasDigit = true;
            else
                hasNonDigit = true;
        }
        if( hasDigit == false )
            return false;
        if( requireCompactLength && hasNonDigit == false && value.Length != 8 && value.Length != 14 )
            return false;
        return true;
    }

    /// <summary>
    /// 解析为 TimeSpan 类型
    /// </summary>
    public static bool TryParseTimeSpan<TElement, T>( ReadOnlySpan<TElement> value, out T result )
        where TElement : unmanaged, INumber<TElement> {
        result = default;
        if( DurationTextParser.TryParseValue( value, out TimeSpan timeSpan ) ) {
            result = GenericTypeConverter.FromTimeSpan<T>( timeSpan );
            return true;
        }
        return false;
    }
}
