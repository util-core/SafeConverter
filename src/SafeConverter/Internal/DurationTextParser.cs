namespace SafeConverter.Internal;

using System.Numerics;
using System.Runtime.InteropServices;

/// <summary>
/// 时长文本快速解析,支持简易时长格式,如 10s、50ms、1h30m、1.5d
/// </summary>
internal static class DurationTextParser {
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
    /// ASCII 数字零
    /// </summary>
    private const uint Zero = (uint)'0';
    /// <summary>
    /// 标准格式最大文本长度
    /// </summary>
    private const int MaxStandardLength = 32;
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
        if( input.IsEmpty )
            return false;
        bool isAscii = true;
        bool hasDot = false;
        foreach( byte b in input ) {
            if( b > 0x7F ) {
                isAscii = false;
                break;
            }
            if( b == (byte)'.' )
                hasDot = true;
        }
        if( isAscii ) {
            if( hasDot == false && TryParseDuration( input, out result ) )
                return true;
            if( TryParseStandardFast( input, out result ) )
                return true;
            if( hasDot == false ) {
                if( CanBeStandardFallback( input ) == false )
                    return false;
                return TryParseStandard( input, out result );
            }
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
        if( input.IsEmpty )
            return false;
        if( TryParseDuration( input, out result ) )
            return true;
        if( TryParseStandardFast( input, out result ) )
            return true;
        if( CanBeStandardFallback( input ) == false )
            return false;
        return TimeSpan.TryParse( input, InvariantCulture, out result );
    }

    /// <summary>
    /// 尝试快速解析标准格式时间跨度,支持 [-]d.hh:mm[:ss[.fffffff]]、[-]hh:mm[:ss[.fffffff]] 与纯天数
    /// </summary>
    private static bool TryParseStandardFast<TElement>( ReadOnlySpan<TElement> value, out TimeSpan result )
        where TElement : unmanaged, INumber<TElement> {
        result = default;
        int length = value.Length;
        if( length == 0 || length > MaxStandardLength )
            return false;
        int index = 0;
        bool negative = false;
        if( uint.CreateChecked( value[0] ) == (uint)'-' ) {
            negative = true;
            index = 1;
        }
        if( TryReadComponent( value, ref index, out long firstValue ) == false )
            return false;
        if( index == length )
            return TryBuildStandard( negative, firstValue, 0, 0, 0, 0, out result );
        uint separator = uint.CreateChecked( value[index] );
        if( separator == (uint)'.' ) {
            index++;
            if( TryReadComponent( value, ref index, out long hours ) == false || hours > 23 )
                return false;
            if( index >= length || uint.CreateChecked( value[index] ) != (uint)':' )
                return false;
            index++;
            if( TryReadComponent( value, ref index, out long minutes ) == false || minutes > 59 )
                return false;
            long seconds = 0;
            long fractionTicks = 0;
            if( index < length && uint.CreateChecked( value[index] ) == (uint)':' ) {
                index++;
                if( TryReadComponent( value, ref index, out seconds ) == false || seconds > 59 )
                    return false;
                if( index < length && uint.CreateChecked( value[index] ) == (uint)'.' ) {
                    index++;
                    if( TryReadFraction( value, ref index, out fractionTicks ) == false )
                        return false;
                }
            }
            if( index != length )
                return false;
            return TryBuildStandard( negative, firstValue, hours, minutes, seconds, fractionTicks, out result );
        }
        if( separator != (uint)':' || firstValue > 23 )
            return false;
        index++;
        if( TryReadComponent( value, ref index, out long minute ) == false || minute > 59 )
            return false;
        long second = 0;
        long fraction = 0;
        if( index < length && uint.CreateChecked( value[index] ) == (uint)':' ) {
            index++;
            if( TryReadComponent( value, ref index, out second ) == false || second > 59 )
                return false;
            if( index < length && uint.CreateChecked( value[index] ) == (uint)'.' ) {
                index++;
                if( TryReadFraction( value, ref index, out fraction ) == false )
                    return false;
            }
        }
        if( index != length )
            return false;
        return TryBuildStandard( negative, 0, firstValue, minute, second, fraction, out result );
    }

    /// <summary>
    /// 读取一个十进制整数分量
    /// </summary>
    private static bool TryReadComponent<TElement>( ReadOnlySpan<TElement> value, ref int index, out long result )
        where TElement : unmanaged, INumber<TElement> {
        result = 0;
        int start = index;
        while( index < value.Length ) {
            uint digit = uint.CreateChecked( value[index] ) - Zero;
            if( digit > 9 )
                break;
            if( result > ( long.MaxValue - digit ) / 10 ) {
                index = value.Length;
                return false;
            }
            result = result * 10 + (long)digit;
            index++;
        }
        return index > start;
    }

    /// <summary>
    /// 读取 1-7 位小数秒并折算为 tick
    /// </summary>
    private static bool TryReadFraction<TElement>( ReadOnlySpan<TElement> value, ref int index, out long result )
        where TElement : unmanaged, INumber<TElement> {
        result = 0;
        int digits = 0;
        while( index < value.Length ) {
            uint digit = uint.CreateChecked( value[index] ) - Zero;
            if( digit > 9 || digits >= 7 )
                return false;
            result = result * 10 + (long)digit;
            digits++;
            index++;
        }
        if( digits == 0 )
            return false;
        for( int i = digits; i < 7; i++ )
            result *= 10;
        return true;
    }

    /// <summary>
    /// 校验分量范围并构造时间跨度
    /// </summary>
    private static bool TryBuildStandard( bool negative, long days, long hours, long minutes, long seconds, long fractionTicks, out TimeSpan result ) {
        result = default;
        if( days > long.MaxValue / TimeSpan.TicksPerDay )
            return false;
        long ticks = days * TimeSpan.TicksPerDay;
        long timeTicks = ( ( hours * 60 + minutes ) * 60 + seconds ) * TimeSpan.TicksPerSecond + fractionTicks;
        if( ticks > long.MaxValue - timeTicks )
            return false;
        ticks += timeTicks;
        result = new TimeSpan( negative ? -ticks : ticks );
        return true;
    }

    /// <summary>
    /// 快速路径失败后是否仍可能被 BCL 标准解析接受,用于避免对明显非法 ASCII 输入执行转码
    /// </summary>
    private static bool CanBeStandardFallback<TElement>( ReadOnlySpan<TElement> value )
        where TElement : unmanaged, INumber<TElement> {
        for( int i = 0; i < value.Length; i++ ) {
            uint c = uint.CreateChecked( value[i] );
            if( c > 0x7F )
                return true;
            if( c - Zero <= 9 || c == (uint)'-' || c == (uint)':' || c == (uint)'.'
                || c == (uint)' ' || c == (uint)'\t' || c == (uint)'\n' || c == (uint)'\r' || c == (uint)'\f' || c == (uint)'\v' )
                continue;
            return false;
        }
        return true;
    }

    /// <summary>
    /// 按元素类型解析时间跨度
    /// </summary>
    internal static bool TryParseValue<TElement>( ReadOnlySpan<TElement> input, out TimeSpan result )
        where TElement : unmanaged, INumber<TElement> {
        if( typeof( TElement ) == typeof( char ) )
            return TryParse( MemoryMarshal.Cast<TElement, char>( input ), out result );
        if( typeof( TElement ) == typeof( byte ) )
            return TryParse( MemoryMarshal.Cast<TElement, byte>( input ), out result );
        result = default;
        return false;
    }

    /// <summary>
    /// 转码后执行完整字符解析
    /// </summary>
    private static bool TryParseTranscoded( ReadOnlySpan<byte> input, out TimeSpan result ) {
        result = default;
        if( input.Length > StackAllocThreshold )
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
        if( input.Length > StackAllocThreshold )
            return false;
        Span<char> charBuffer = stackalloc char[input.Length];
        int written = Encoding.UTF8.GetChars( input, charBuffer );
        return TimeSpan.TryParse( charBuffer.Slice( 0, written ), InvariantCulture, out result );
    }

    /// <summary>
    /// 解析简易时长格式
    /// </summary>
    private static bool TryParseDuration<TElement>( ReadOnlySpan<TElement> value, out TimeSpan result )
        where TElement : unmanaged, INumber<TElement> {
        result = default;
        int length = value.Length;
        int position = 0;
        long totalTicks = 0;
        bool hasComponent = false;
        bool isNegative = false;
        while( position < length ) {
            SkipWhiteSpace( value, ref position );
            if( position >= length )
                break;
            uint sign = uint.CreateChecked( value[position] );
            if( sign == (uint)'-' || sign == (uint)'+' ) {
                if( hasComponent )
                    return false;
                isNegative = sign == (uint)'-';
                position++;
            }
            int numberStart = position;
            bool hasDot = false;
            while( position < length ) {
                uint c = uint.CreateChecked( value[position] );
                if( c - Zero <= 9 ) {
                    position++;
                    continue;
                }
                if( c == (uint)'.' && hasDot == false ) {
                    hasDot = true;
                    position++;
                    continue;
                }
                break;
            }
            if( position == numberStart )
                return false;
            int numberEnd = position;
            SkipWhiteSpace( value, ref position );
            int unitStart = position;
            while( position < length && IsAsciiLetter( uint.CreateChecked( value[position] ) ) )
                position++;
            if( position == unitStart )
                return false;
            DurationUnit unit = MapUnit( value.Slice( unitStart, position - unitStart ) );
            if( unit == DurationUnit.Unknown )
                return false;
            ReadOnlySpan<TElement> numberText = value.Slice( numberStart, numberEnd - numberStart );
            long componentTicks;
            if( hasDot ) {
                if( typeof( TElement ) != typeof( char ) )
                    return false;
                ReadOnlySpan<char> charNumberText = MemoryMarshal.Cast<TElement, char>( numberText );
                if( double.TryParse( charNumberText, DurationNumberStyle, InvariantCulture, out double number ) == false )
                    return false;
                try {
                    componentTicks = ConvertFraction( number, unit );
                }
                catch( OverflowException ) {
                    return false;
                }
            }
            else {
                if( TryParseDigits( numberText, out long number ) == false )
                    return false;
                long unitTicks = GetUnitTicks( unit );
                if( number > long.MaxValue / unitTicks )
                    return false;
                componentTicks = number <= DoubleExactLimit / unitTicks
                    ? number * unitTicks
                    : ConvertFraction( number, unit );
            }
            if( totalTicks > long.MaxValue - componentTicks )
                return false;
            totalTicks += componentTicks;
            hasComponent = true;
        }
        if( hasComponent == false )
            return false;
        result = new TimeSpan( isNegative ? -totalTicks : totalTicks );
        return true;
    }

    /// <summary>
    /// 大数分量转换,守卫窗口内数字乘以单位刻度不会溢出
    /// </summary>
    private static long ConvertFraction( double number, DurationUnit unit ) {
        return unit switch {
            DurationUnit.Millisecond => TimeSpan.FromMilliseconds( number ).Ticks,
            DurationUnit.Second => TimeSpan.FromSeconds( number ).Ticks,
            DurationUnit.Minute => TimeSpan.FromMinutes( number ).Ticks,
            DurationUnit.Hour => TimeSpan.FromHours( number ).Ticks,
            _ => TimeSpan.FromDays( number ).Ticks,
        };
    }

    /// <summary>
    /// 解析无符号十进制整数,溢出返回失败
    /// </summary>
    private static bool TryParseDigits<TElement>( ReadOnlySpan<TElement> text, out long result )
        where TElement : unmanaged, INumber<TElement> {
        result = 0;
        foreach( TElement item in text ) {
            uint digit = uint.CreateChecked( item ) - Zero;
            if( result > ( long.MaxValue - digit ) / 10 )
                return false;
            result = result * 10 + (long)digit;
        }
        return true;
    }

    /// <summary>
    /// 读取单位,大小写不敏感
    /// </summary>
    private static DurationUnit MapUnit<TElement>( ReadOnlySpan<TElement> unit )
        where TElement : unmanaged, INumber<TElement> {
        if( unit.Length == 1 ) {
            uint c = uint.CreateChecked( unit[0] ) | 0x20;
            return c switch {
                (uint)'s' => DurationUnit.Second,
                (uint)'m' => DurationUnit.Minute,
                (uint)'h' => DurationUnit.Hour,
                (uint)'d' => DurationUnit.Day,
                _ => DurationUnit.Unknown,
            };
        }
        if( unit.Length == 2
            && ( uint.CreateChecked( unit[0] ) | 0x20 ) == (uint)'m'
            && ( uint.CreateChecked( unit[1] ) | 0x20 ) == (uint)'s' )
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
    private static void SkipWhiteSpace<TElement>( ReadOnlySpan<TElement> value, ref int position )
        where TElement : unmanaged, INumber<TElement> {
        while( position < value.Length && char.IsWhiteSpace( (char)uint.CreateChecked( value[position] ) ) )
            position++;
    }

    /// <summary>
    /// 是否为 ASCII 字母
    /// </summary>
    private static bool IsAsciiLetter( uint value ) {
        uint lower = value | 0x20;
        return lower >= (uint)'a' && lower <= (uint)'z';
    }
}
