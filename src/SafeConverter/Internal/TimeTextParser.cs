namespace SafeConverter.Internal;

/// <summary>
/// 固定格式时间文本快速解析
/// </summary>
internal static class TimeTextParser {
    /// <summary>
    /// 尝试解析时间文本
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="result">解析结果</param>
    public static TimeParseStatus TryParse( ReadOnlySpan<char> value, out TimeOnly result ) {
        result = default;
        int length = value.Length;
        int index = 0;
        if( TryReadDigits( value, ref index, out int hour ) == false )
            return TimeParseStatus.Unsupported;
        if( index >= length || value[index] != ':' )
            return TimeParseStatus.Unsupported;
        index++;
        if( TryReadDigits( value, ref index, out int minute ) == false )
            return TimeParseStatus.Unsupported;
        int second = 0;
        long fractionTicks = 0;
        bool hasSeconds = false;
        if( index < length && value[index] == ':' ) {
            index++;
            if( TryReadDigits( value, ref index, out second ) == false )
                return TimeParseStatus.Unsupported;
            hasSeconds = true;
        }
        if( index < length && value[index] == '.' ) {
            index++;
            if( hasSeconds == false ) {
                if( index != length )
                    return TimeParseStatus.Unsupported;
            }
            else {
                int digits = 0;
                long fraction = 0;
                while( index < length ) {
                    uint digit = (uint)( value[index] - '0' );
                    if( digit > 9 )
                        break;
                    if( digits >= 7 )
                        return TimeParseStatus.Unsupported;
                    fraction = fraction * 10 + digit;
                    digits++;
                    index++;
                }
                for( int i = digits; i < 7; i++ )
                    fraction *= 10;
                fractionTicks = fraction;
            }
        }
        if( index != length )
            return TimeParseStatus.Unsupported;
        if( hour > 23 || minute > 59 || second > 59 )
            return TimeParseStatus.Invalid;
        long ticks = ( ( hour * 60L + minute ) * 60 + second ) * TimeSpan.TicksPerSecond + fractionTicks;
        result = new TimeOnly( ticks );
        return TimeParseStatus.Success;
    }

    /// <summary>
    /// 尝试解析时间文本的 UTF-8 版本
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="result">解析结果</param>
    public static TimeParseStatus TryParse( ReadOnlySpan<byte> value, out TimeOnly result ) {
        result = default;
        int length = value.Length;
        int index = 0;
        if( TryReadDigits( value, ref index, out int hour ) == false )
            return TimeParseStatus.Unsupported;
        if( index >= length || value[index] != (byte)':' )
            return TimeParseStatus.Unsupported;
        index++;
        if( TryReadDigits( value, ref index, out int minute ) == false )
            return TimeParseStatus.Unsupported;
        int second = 0;
        long fractionTicks = 0;
        bool hasSeconds = false;
        if( index < length && value[index] == (byte)':' ) {
            index++;
            if( TryReadDigits( value, ref index, out second ) == false )
                return TimeParseStatus.Unsupported;
            hasSeconds = true;
        }
        if( index < length && value[index] == (byte)'.' ) {
            index++;
            if( hasSeconds == false ) {
                if( index != length )
                    return TimeParseStatus.Unsupported;
            }
            else {
                int digits = 0;
                long fraction = 0;
                while( index < length ) {
                    uint digit = (uint)( value[index] - (byte)'0' );
                    if( digit > 9 )
                        break;
                    if( digits >= 7 )
                        return TimeParseStatus.Unsupported;
                    fraction = fraction * 10 + digit;
                    digits++;
                    index++;
                }
                for( int i = digits; i < 7; i++ )
                    fraction *= 10;
                fractionTicks = fraction;
            }
        }
        if( index != length )
            return TimeParseStatus.Unsupported;
        if( hour > 23 || minute > 59 || second > 59 )
            return TimeParseStatus.Invalid;
        long ticks = ( ( hour * 60L + minute ) * 60 + second ) * TimeSpan.TicksPerSecond + fractionTicks;
        result = new TimeOnly( ticks );
        return TimeParseStatus.Success;
    }

    /// <summary>
    /// 读取 1-2 位数字
    /// </summary>
    private static bool TryReadDigits( ReadOnlySpan<char> value, ref int index, out int result ) {
        result = 0;
        if( index >= value.Length )
            return false;
        uint digit = (uint)( value[index] - '0' );
        if( digit > 9 )
            return false;
        result = (int)digit;
        index++;
        if( index < value.Length ) {
            uint next = (uint)( value[index] - '0' );
            if( next <= 9 ) {
                result = result * 10 + (int)next;
                index++;
            }
        }
        return true;
    }

    /// <summary>
    /// 读取 1-2 位数字的 UTF-8 版本
    /// </summary>
    private static bool TryReadDigits( ReadOnlySpan<byte> value, ref int index, out int result ) {
        result = 0;
        if( index >= value.Length )
            return false;
        uint digit = (uint)( value[index] - (byte)'0' );
        if( digit > 9 )
            return false;
        result = (int)digit;
        index++;
        if( index < value.Length ) {
            uint next = (uint)( value[index] - (byte)'0' );
            if( next <= 9 ) {
                result = result * 10 + (int)next;
                index++;
            }
        }
        return true;
    }
}
