namespace SafeConverter.Internal;

using System.Numerics;

/// <summary>
/// 固定格式时间文本快速解析
/// </summary>
internal static class TimeTextParser {
    /// <summary>
    /// ASCII 数字零
    /// </summary>
    private const uint Zero = (uint)'0';
    /// <summary>
    /// 时间分隔冒号
    /// </summary>
    private const uint Colon = (uint)':';
    /// <summary>
    /// 小数秒点号
    /// </summary>
    private const uint Dot = (uint)'.';

    /// <summary>
    /// 尝试解析时间文本
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="result">解析结果</param>
    public static TimeParseStatus TryParse<TElement>( ReadOnlySpan<TElement> value, out TimeOnly result )
        where TElement : unmanaged, INumber<TElement> {
        result = default;
        int length = value.Length;
        int index = 0;
        if( TryReadDigits( value, ref index, out int hour ) == false )
            return TimeParseStatus.Unsupported;
        if( index >= length || uint.CreateChecked( value[index] ) != Colon )
            return TimeParseStatus.Unsupported;
        index++;
        if( TryReadDigits( value, ref index, out int minute ) == false )
            return TimeParseStatus.Unsupported;
        int second = 0;
        long fractionTicks = 0;
        bool hasSeconds = false;
        if( index < length && uint.CreateChecked( value[index] ) == Colon ) {
            index++;
            if( TryReadDigits( value, ref index, out second ) == false )
                return TimeParseStatus.Unsupported;
            hasSeconds = true;
        }
        if( index < length && uint.CreateChecked( value[index] ) == Dot ) {
            index++;
            if( hasSeconds == false ) {
                if( index != length )
                    return TimeParseStatus.Unsupported;
            }
            else {
                int digits = 0;
                long fraction = 0;
                while( index < length ) {
                    uint digit = uint.CreateChecked( value[index] ) - Zero;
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
    private static bool TryReadDigits<TElement>( ReadOnlySpan<TElement> value, ref int index, out int result )
        where TElement : unmanaged, INumber<TElement> {
        result = 0;
        if( index >= value.Length )
            return false;
        uint digit = uint.CreateChecked( value[index] ) - Zero;
        if( digit > 9 )
            return false;
        result = (int)digit;
        index++;
        if( index < value.Length ) {
            uint next = uint.CreateChecked( value[index] ) - Zero;
            if( next <= 9 ) {
                result = result * 10 + (int)next;
                index++;
            }
        }
        return true;
    }
}
