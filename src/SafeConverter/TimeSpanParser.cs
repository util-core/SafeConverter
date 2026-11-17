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
    private const int StackAllocThreshold = 4096;
    /// <summary>
    /// double 语义边界
    /// </summary>
    private const long DoubleExactLimit = 1L << 52;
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
        bool isAscii = true;
        bool hasDot = false;
        foreach ( byte b in input ) {
            if ( b > 0x7F ) {
                isAscii = false;
                break;
            }
            if ( b == (byte)'.' )
                hasDot = true;
        }
        if ( isAscii && hasDot == false ) {
            if ( TryParseDuration( input, out result ) )
                return true;
            return TryParseStandard( input, out result );
        }
        return TryParseTranscoded( input, out result );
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
    /// 转码后执行完整字符解析
    /// </summary>
    private static bool TryParseTranscoded( ReadOnlySpan<byte> input, out TimeSpan result ) {
        result = default;
        if ( input.Length > StackAllocThreshold )
            return false;
        Span<char> charBuffer = stackalloc char[input.Length];
        int written = Encoding.UTF8.GetChars( input, charBuffer );
        return TryParse( charBuffer.Slice( 0, written ), out result );
    }

    /// <summary>
    /// 转码后执行标准格式回退
    /// </summary>
    private static bool TryParseStandard( ReadOnlySpan<byte> input, out TimeSpan result ) {
        result = default;
        if ( input.Length > StackAllocThreshold )
            return false;
        Span<char> charBuffer = stackalloc char[input.Length];
        int written = Encoding.UTF8.GetChars( input, charBuffer );
        return TimeSpan.TryParse( charBuffer.Slice( 0, written ), InvariantCulture, out result );
    }

    /// <summary>
    /// 解析简易时长格式
    /// </summary>
    private static bool TryParseDuration( ReadOnlySpan<char> value, out TimeSpan result ) {
        result = default;
        int length = value.Length;
        int position = 0;
        long totalTicks = 0;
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
            bool hasDot = false;
            while ( position < length ) {
                char c = value[position];
                if ( char.IsAsciiDigit( c ) ) {
                    position++;
                    continue;
                }
                if ( c == '.' && hasDot == false ) {
                    hasDot = true;
                    position++;
                    continue;
                }
                break;
            }
            if ( position == numberStart )
                return false;
            int numberEnd = position;
            SkipWhiteSpace( value, ref position );
            int unitStart = position;
            while ( position < length && char.IsAsciiLetter( value[position] ) )
                position++;
            if ( position == unitStart )
                return false;
            DurationUnit unit = MapUnit( value.Slice( unitStart, position - unitStart ) );
            if ( unit == DurationUnit.Unknown )
                return false;
            ReadOnlySpan<char> numberText = value.Slice( numberStart, numberEnd - numberStart );
            long componentTicks;
            if ( hasDot ) {
                if ( double.TryParse( numberText, DurationNumberStyle, InvariantCulture, out double number ) == false )
                    return false;
                if ( double.IsNaN( number ) || double.IsInfinity( number ) )
                    return false;
                try {
                    componentTicks = unit switch {
                        DurationUnit.Millisecond => TimeSpan.FromMilliseconds( number ).Ticks,
                        DurationUnit.Second => TimeSpan.FromSeconds( number ).Ticks,
                        DurationUnit.Minute => TimeSpan.FromMinutes( number ).Ticks,
                        DurationUnit.Hour => TimeSpan.FromHours( number ).Ticks,
                        _ => TimeSpan.FromDays( number ).Ticks,
                    };
                }
                catch ( OverflowException ) {
                    return false;
                }
            }
            else {
                if ( TryParseDigits( numberText, out long number ) == false )
                    return false;
                long unitTicks = GetUnitTicks( unit );
                if ( number > long.MaxValue / unitTicks )
                    return false;
                if ( number <= DoubleExactLimit / unitTicks )
                    componentTicks = number * unitTicks;
                else if ( TryConvertFraction( number, unit, out componentTicks ) == false )
                    return false;
            }
            if ( totalTicks > long.MaxValue - componentTicks )
                return false;
            totalTicks += componentTicks;
            hasComponent = true;
        }
        if ( hasComponent == false )
            return false;
        result = new TimeSpan( isNegative ? -totalTicks : totalTicks );
        return true;
    }

    /// <summary>
    /// 解析简易整数时长格式的 UTF-8 版本,仅处理全 ASCII 且无小数点的输入
    /// </summary>
    private static bool TryParseDuration( ReadOnlySpan<byte> value, out TimeSpan result ) {
        result = default;
        int length = value.Length;
        int position = 0;
        long totalTicks = 0;
        bool hasComponent = false;
        bool isNegative = false;
        while ( position < length ) {
            SkipWhiteSpace( value, ref position );
            if ( position >= length )
                break;
            if ( value[position] == (byte)'-' || value[position] == (byte)'+' ) {
                if ( hasComponent )
                    return false;
                isNegative = value[position] == (byte)'-';
                position++;
            }
            int numberStart = position;
            while ( position < length && IsAsciiDigit( value[position] ) )
                position++;
            if ( position == numberStart )
                return false;
            int numberEnd = position;
            SkipWhiteSpace( value, ref position );
            int unitStart = position;
            while ( position < length && IsAsciiLetter( value[position] ) )
                position++;
            if ( position == unitStart )
                return false;
            DurationUnit unit = MapUnit( value.Slice( unitStart, position - unitStart ) );
            if ( unit == DurationUnit.Unknown )
                return false;
            ReadOnlySpan<byte> numberText = value.Slice( numberStart, numberEnd - numberStart );
            if ( TryParseDigits( numberText, out long number ) == false )
                return false;
            long unitTicks = GetUnitTicks( unit );
            if ( number > long.MaxValue / unitTicks )
                return false;
            long componentTicks;
            if ( number <= DoubleExactLimit / unitTicks )
                componentTicks = number * unitTicks;
            else if ( TryConvertFraction( number, unit, out componentTicks ) == false )
                return false;
            if ( totalTicks > long.MaxValue - componentTicks )
                return false;
            totalTicks += componentTicks;
            hasComponent = true;
        }
        if ( hasComponent == false )
            return false;
        result = new TimeSpan( isNegative ? -totalTicks : totalTicks );
        return true;
    }

    /// <summary>
    /// 小数分量转换,溢出与 TimeSpan.FromX 一致返回失败
    /// </summary>
    private static bool TryConvertFraction( double number, DurationUnit unit, out long ticks ) {
        try {
            ticks = unit switch {
                DurationUnit.Millisecond => TimeSpan.FromMilliseconds( number ).Ticks,
                DurationUnit.Second => TimeSpan.FromSeconds( number ).Ticks,
                DurationUnit.Minute => TimeSpan.FromMinutes( number ).Ticks,
                DurationUnit.Hour => TimeSpan.FromHours( number ).Ticks,
                _ => TimeSpan.FromDays( number ).Ticks,
            };
            return true;
        }
        catch ( OverflowException ) {
            ticks = 0;
            return false;
        }
    }

    /// <summary>
    /// 解析无符号十进制整数,溢出返回失败
    /// </summary>
    private static bool TryParseDigits( ReadOnlySpan<char> text, out long result ) {
        result = 0;
        foreach ( char c in text ) {
            uint digit = (uint)( c - '0' );
            if ( result > ( long.MaxValue - digit ) / 10 )
                return false;
            result = result * 10 + (long)digit;
        }
        return true;
    }

    /// <summary>
    /// 解析无符号十进制整数的 UTF-8 版本,溢出返回失败
    /// </summary>
    private static bool TryParseDigits( ReadOnlySpan<byte> text, out long result ) {
        result = 0;
        foreach ( byte b in text ) {
            uint digit = (uint)( b - (byte)'0' );
            if ( result > ( long.MaxValue - digit ) / 10 )
                return false;
            result = result * 10 + (long)digit;
        }
        return true;
    }

    /// <summary>
    /// 读取单位,大小写不敏感
    /// </summary>
    private static DurationUnit MapUnit( ReadOnlySpan<char> unit ) {
        if ( unit.Length == 1 ) {
            char c = (char)( unit[0] | 0x20 );
            return c switch {
                's' => DurationUnit.Second,
                'm' => DurationUnit.Minute,
                'h' => DurationUnit.Hour,
                'd' => DurationUnit.Day,
                _ => DurationUnit.Unknown,
            };
        }
        if ( unit.Length == 2 && ( unit[0] | 0x20 ) == 'm' && ( unit[1] | 0x20 ) == 's' )
            return DurationUnit.Millisecond;
        return DurationUnit.Unknown;
    }

    /// <summary>
    /// 读取单位的 UTF-8 版本,大小写不敏感
    /// </summary>
    private static DurationUnit MapUnit( ReadOnlySpan<byte> unit ) {
        if ( unit.Length == 1 ) {
            byte c = (byte)( unit[0] | 0x20 );
            return c switch {
                (byte)'s' => DurationUnit.Second,
                (byte)'m' => DurationUnit.Minute,
                (byte)'h' => DurationUnit.Hour,
                (byte)'d' => DurationUnit.Day,
                _ => DurationUnit.Unknown,
            };
        }
        if ( unit.Length == 2 && ( unit[0] | 0x20 ) == (byte)'m' && ( unit[1] | 0x20 ) == (byte)'s' )
            return DurationUnit.Millisecond;
        return DurationUnit.Unknown;
    }

    /// <summary>
    /// 获取单位的 tick 数
    /// </summary>
    private static long GetUnitTicks( DurationUnit unit ) {
        return unit switch {
            DurationUnit.Millisecond => 10_000,
            DurationUnit.Second => 10_000_000,
            DurationUnit.Minute => 600_000_000,
            DurationUnit.Hour => 36_000_000_000,
            _ => 864_000_000_000,
        };
    }

    /// <summary>
    /// 跳过空白字符
    /// </summary>
    private static void SkipWhiteSpace( ReadOnlySpan<char> value, ref int position ) {
        while ( position < value.Length && char.IsWhiteSpace( value[position] ) )
            position++;
    }

    /// <summary>
    /// 跳过空白字节的 UTF-8 版本
    /// </summary>
    private static void SkipWhiteSpace( ReadOnlySpan<byte> value, ref int position ) {
        while ( position < value.Length && IsWhiteSpace( value[position] ) )
            position++;
    }

    /// <summary>
    /// 是否为 ASCII 空白字符
    /// </summary>
    private static bool IsWhiteSpace( byte value ) {
        return value == 0x20 || (uint)( value - 0x09 ) <= 4;
    }

    /// <summary>
    /// 是否为 ASCII 数字
    /// </summary>
    private static bool IsAsciiDigit( byte value ) {
        return (uint)( value - (byte)'0' ) <= 9;
    }

    /// <summary>
    /// 是否为 ASCII 字母
    /// </summary>
    private static bool IsAsciiLetter( byte value ) {
        uint lower = (uint)( value | 0x20 );
        return lower >= (uint)'a' && lower <= (uint)'z';
    }

    /// <summary>
    /// 时长单位
    /// </summary>
    private enum DurationUnit {
        /// <summary>
        /// 毫秒
        /// </summary>
        Millisecond,
        /// <summary>
        /// 秒
        /// </summary>
        Second,
        /// <summary>
        /// 分
        /// </summary>
        Minute,
        /// <summary>
        /// 时
        /// </summary>
        Hour,
        /// <summary>
        /// 天
        /// </summary>
        Day,
        /// <summary>
        /// 未知单位
        /// </summary>
        Unknown,
    }
}
