namespace SafeConverter;

/// <summary>
/// 时间跨度解析器,支持简易时长格式,如 10s、50ms、1h30m、1.5d
/// </summary>
public static class TimeSpanParser {
    /// <summary>
    /// 时间跨度数字解析样式
    /// </summary>
    private const NumberStyles DurationNumberStyle = NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign;
    /// <summary>
    /// 栈分配最大阈值
    /// </summary>
    private const int StackAllocThreshold = 256;
    /// <summary>
    /// 固定不变区域文化
    /// </summary>
    private static readonly CultureInfo InvariantCulture = CultureInfo.InvariantCulture;

    /// <summary>
    /// 解析时间跨度
    /// </summary>
    /// <param name="input">输入值,支持 d/h/m/s/ms 单位,范例: 10s、50ms、1h30m、1.5h、-30s</param>
    /// <param name="result">解析结果</param>
    public static bool TryParse( ReadOnlySpan<byte> input, out TimeSpan result ) {
        result = default;
        if ( input.IsEmpty )
            return false;
        int maxCharCount = input.Length;
        if ( maxCharCount <= StackAllocThreshold ) {
            Span<char> charBuffer = stackalloc char[maxCharCount];
            int written = Encoding.UTF8.GetChars( input, charBuffer );
            return TryParse( charBuffer.Slice( 0, written ), out result );
        }
        char[] poolBuffer = ArrayPool<char>.Shared.Rent( maxCharCount );
        try {
            Span<char> charBuffer = poolBuffer.AsSpan();
            int written = Encoding.UTF8.GetChars( input, charBuffer );
            return TryParse( charBuffer.Slice( 0, written ), out result );
        }
        finally {
            ArrayPool<char>.Shared.Return( poolBuffer );
        }
    }

    /// <summary>
    /// 解析时间跨度
    /// </summary>
    /// <param name="input">输入值,支持 d/h/m/s/ms 单位,范例: 10s、50ms、1h30m、1.5h、-30s</param>
    /// <param name="result">解析结果</param>
    public static bool TryParse( ReadOnlySpan<char> input, out TimeSpan result ) {
        result = default;
        if ( input.IsEmpty )
            return false;
        if ( TryParseDuration( input, out result ) )
            return true;
        return TimeSpan.TryParse( input, InvariantCulture, out result );
    }

    /// <summary>
    /// 解析简易格式
    /// </summary>
    private static bool TryParseDuration( ReadOnlySpan<char> value, out TimeSpan result ) {
        result = default;
        int length = value.Length;
        int position = 0;
        TimeSpan total = TimeSpan.Zero;
        bool hasComponent = false;
        bool isNegative = false;
        while ( position < length ) {
            SkipWhiteSpace( value, ref position );
            if ( position >= length )
                break;
            if ( value[position] == '-' || value[position] == '+' ) {
                if ( hasComponent )
                    return false;
                isNegative = value[position] == '-';
                position++;
            }
            int numberStart = position;
            int digitStart = position;
            while ( position < length && ( char.IsAsciiDigit( value[position] ) || value[position] == '.' ) )
                position++;
            if ( position == digitStart )
                return false;
            if ( double.TryParse( value.Slice( numberStart, position - numberStart ), DurationNumberStyle, InvariantCulture, out double number ) == false )
                return false;
            if ( double.IsNaN( number ) || double.IsInfinity( number ) )
                return false;
            SkipWhiteSpace( value, ref position );
            int unitStart = position;
            while ( position < length && char.IsAsciiLetter( value[position] ) )
                position++;
            if ( position == unitStart )
                return false;
            ReadOnlySpan<char> unit = value.Slice( unitStart, position - unitStart );
            try {
                if ( unit.Equals( "ms", StringComparison.OrdinalIgnoreCase ) )
                    total += TimeSpan.FromMilliseconds( number );
                else if ( unit.Equals( "s", StringComparison.OrdinalIgnoreCase ) )
                    total += TimeSpan.FromSeconds( number );
                else if ( unit.Equals( "m", StringComparison.OrdinalIgnoreCase ) )
                    total += TimeSpan.FromMinutes( number );
                else if ( unit.Equals( "h", StringComparison.OrdinalIgnoreCase ) )
                    total += TimeSpan.FromHours( number );
                else if ( unit.Equals( "d", StringComparison.OrdinalIgnoreCase ) )
                    total += TimeSpan.FromDays( number );
                else
                    return false;
            }
            catch ( OverflowException ) {
                return false;
            }
            hasComponent = true;
        }
        if ( hasComponent == false )
            return false;
        if ( isNegative ) {
            try {
                total = total.Negate();
            }
            catch ( OverflowException ) {
                return false;
            }
        }
        result = total;
        return true;
    }

    /// <summary>
    /// 跳过空白字符
    /// </summary>
    private static void SkipWhiteSpace( ReadOnlySpan<char> value, ref int position ) {
        while ( position < value.Length && char.IsWhiteSpace( value[position] ) )
            position++;
    }
}
