namespace SafeConverter.Internal;

using System.Numerics;

/// <summary>
/// 固定格式日期文本快速解析
/// </summary>
internal static class DateTextParser {
    /// <summary>
    /// ASCII 数字零
    /// </summary>
    private const uint Zero = (uint)'0';
    /// <summary>
    /// 日期分隔符
    /// </summary>
    private const uint Dash = (uint)'-';
    /// <summary>
    /// 日期分隔符
    /// </summary>
    private const uint Slash = (uint)'/';
    /// <summary>
    /// 日期时间分隔空格
    /// </summary>
    private const uint Space = (uint)' ';
    /// <summary>
    /// 日期时间分隔小写 t
    /// </summary>
    private const uint LowerT = (uint)'t';
    /// <summary>
    /// 时间分隔冒号
    /// </summary>
    private const uint Colon = (uint)':';
    /// <summary>
    /// 正偏移符号
    /// </summary>
    private const uint Plus = (uint)'+';
    /// <summary>
    /// 负偏移符号
    /// </summary>
    private const uint Minus = (uint)'-';
    /// <summary>
    /// UTC 标记大写 Z
    /// </summary>
    private const uint UpperZ = (uint)'Z';
    /// <summary>
    /// UTC 标记小写 z
    /// </summary>
    private const uint LowerZ = (uint)'z';

    /// <summary>
    /// 尝试解析 8 位或 14 位紧凑日期
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="result">解析结果</param>
    public static bool TryParseCompact<TElement>( ReadOnlySpan<TElement> value, out DateTime result )
        where TElement : unmanaged, INumber<TElement> {
        result = default;
        if( value.Length != 8 && value.Length != 14 )
            return false;
        if( TryReadDigits( value, 0, 4, out int year ) == false
            || TryReadDigits( value, 4, 2, out int month ) == false
            || TryReadDigits( value, 6, 2, out int day ) == false )
            return false;
        int hour = 0;
        int minute = 0;
        int second = 0;
        if( value.Length == 14
            && ( TryReadDigits( value, 8, 2, out hour ) == false
            || TryReadDigits( value, 10, 2, out minute ) == false
            || TryReadDigits( value, 12, 2, out second ) == false ) )
            return false;
        return TryBuild( year, month, day, hour, minute, second, out result );
    }

    /// <summary>
    /// 尝试解析 8 位或 14 位紧凑日期为 DateOnly
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="result">解析结果</param>
    public static bool TryParseCompactDateOnly<TElement>( ReadOnlySpan<TElement> value, out DateOnly result )
        where TElement : unmanaged, INumber<TElement> {
        if( TryParseCompact( value, out DateTime dateTime ) ) {
            result = DateOnly.FromDateTime( dateTime );
            return true;
        }
        result = default;
        return false;
    }

    /// <summary>
    /// 尝试解析固定 19 位日期时间文本
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="result">解析结果</param>
    public static bool TryParseIso<TElement>( ReadOnlySpan<TElement> value, out DateTime result )
        where TElement : unmanaged, INumber<TElement> {
        result = default;
        if( value.Length != 19 )
            return false;
        return TryReadIsoComponents( value, out result );
    }

    /// <summary>
    /// 尝试解析带 Z 或 ±HH:mm 偏移的 ISO 日期时间文本
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="result">解析结果</param>
    /// <param name="offset">时区偏移</param>
    public static bool TryParseIsoOffset<TElement>( ReadOnlySpan<TElement> value, out DateTime result, out TimeSpan offset )
        where TElement : unmanaged, INumber<TElement> {
        result = default;
        offset = default;
        int length = value.Length;
        if( length == 20 ) {
            uint zone = uint.CreateChecked( value[19] );
            if( zone != UpperZ && zone != LowerZ )
                return false;
        }
        else if( length == 25 ) {
            uint sign = uint.CreateChecked( value[19] );
            if( sign != Plus && sign != Minus )
                return false;
            if( uint.CreateChecked( value[22] ) != Colon )
                return false;
            if( TryReadDigits( value, 20, 2, out int offsetHours ) == false
                || TryReadDigits( value, 23, 2, out int offsetMinutes ) == false )
                return false;
            if( offsetHours > 14 || offsetMinutes > 59 || ( offsetHours == 14 && offsetMinutes != 0 ) )
                return false;
            int totalMinutes = offsetHours * 60 + offsetMinutes;
            offset = TimeSpan.FromMinutes( sign == Minus ? -totalMinutes : totalMinutes );
        }
        else {
            return false;
        }
        return TryReadIsoComponents( value, out result );
    }

    /// <summary>
    /// 解析 19 位 ISO 日期时间前缀的各分量
    /// </summary>
    private static bool TryReadIsoComponents<TElement>( ReadOnlySpan<TElement> value, out DateTime result )
        where TElement : unmanaged, INumber<TElement> {
        result = default;
        if( value.Length < 19 )
            return false;
        uint separator = uint.CreateChecked( value[4] );
        if( separator != Dash && separator != Slash )
            return false;
        uint dateTimeSeparator = uint.CreateChecked( value[10] );
        if( uint.CreateChecked( value[7] ) != separator
            || ( dateTimeSeparator != Space && ( dateTimeSeparator | 0x20 ) != LowerT )
            || uint.CreateChecked( value[13] ) != Colon
            || uint.CreateChecked( value[16] ) != Colon )
            return false;
        if( TryReadDigits( value, 0, 4, out int year ) == false
            || TryReadDigits( value, 5, 2, out int month ) == false
            || TryReadDigits( value, 8, 2, out int day ) == false
            || TryReadDigits( value, 11, 2, out int hour ) == false
            || TryReadDigits( value, 14, 2, out int minute ) == false
            || TryReadDigits( value, 17, 2, out int second ) == false )
            return false;
        return TryBuild( year, month, day, hour, minute, second, out result );
    }

    /// <summary>
    /// 尝试解析固定 10 位日期文本
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="result">解析结果</param>
    public static bool TryParseIsoDate<TElement>( ReadOnlySpan<TElement> value, out DateTime result )
        where TElement : unmanaged, INumber<TElement> {
        result = default;
        if( value.Length != 10 )
            return false;
        uint separator = uint.CreateChecked( value[4] );
        if( separator != Dash && separator != Slash )
            return false;
        if( uint.CreateChecked( value[7] ) != separator )
            return false;
        if( TryReadDigits( value, 0, 4, out int year ) == false
            || TryReadDigits( value, 5, 2, out int month ) == false
            || TryReadDigits( value, 8, 2, out int day ) == false )
            return false;
        return TryBuild( year, month, day, 0, 0, 0, out result );
    }

    /// <summary>
    /// 尝试解析 10 位 ISO 日期为 DateOnly
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="result">解析结果</param>
    public static bool TryParseIsoDateOnly<TElement>( ReadOnlySpan<TElement> value, out DateOnly result )
        where TElement : unmanaged, INumber<TElement> {
        if( TryParseIsoDate( value, out DateTime dateTime ) ) {
            result = DateOnly.FromDateTime( dateTime );
            return true;
        }
        result = default;
        return false;
    }

    /// <summary>
    /// 是否为 10 位 ISO 日期结构(不校验日期分量)
    /// </summary>
    /// <param name="value">输入文本</param>
    public static bool IsIsoDateStructure<TElement>( ReadOnlySpan<TElement> value )
        where TElement : unmanaged, INumber<TElement> {
        if( value.Length != 10 )
            return false;
        uint separator = uint.CreateChecked( value[4] );
        if( separator != Dash && separator != Slash )
            return false;
        if( uint.CreateChecked( value[7] ) != separator )
            return false;
        for( int i = 0; i < value.Length; i++ ) {
            if( i == 4 || i == 7 )
                continue;
            if( uint.CreateChecked( value[i] ) - Zero > 9 )
                return false;
        }
        return true;
    }

    /// <summary>
    /// 是否为带 Z 或 ±HH:mm 偏移的 ISO 日期时间结构(不校验日期分量)
    /// </summary>
    /// <param name="value">输入文本</param>
    public static bool IsIsoOffsetStructure<TElement>( ReadOnlySpan<TElement> value )
        where TElement : unmanaged, INumber<TElement> {
        int length = value.Length;
        if( length == 20 ) {
            uint zone = uint.CreateChecked( value[19] );
            if( zone != UpperZ && zone != LowerZ )
                return false;
        }
        else if( length == 25 ) {
            uint sign = uint.CreateChecked( value[19] );
            if( sign != Plus && sign != Minus )
                return false;
            if( uint.CreateChecked( value[22] ) != Colon )
                return false;
            if( uint.CreateChecked( value[20] ) - Zero > 9 || uint.CreateChecked( value[21] ) - Zero > 9
                || uint.CreateChecked( value[23] ) - Zero > 9 || uint.CreateChecked( value[24] ) - Zero > 9 )
                return false;
        }
        else {
            return false;
        }
        return IsIsoPrefixStructure( value );
    }

    /// <summary>
    /// 是否为 19 位 ISO 日期时间结构(不校验日期分量)
    /// </summary>
    /// <param name="value">输入文本</param>
    public static bool IsIsoDateTimeStructure<TElement>( ReadOnlySpan<TElement> value )
        where TElement : unmanaged, INumber<TElement> {
        if( value.Length != 19 )
            return false;
        return IsIsoPrefixStructure( value );
    }

    /// <summary>
    /// 是否为 19 位 ISO 日期时间前缀结构(不校验日期分量)
    /// </summary>
    private static bool IsIsoPrefixStructure<TElement>( ReadOnlySpan<TElement> value )
        where TElement : unmanaged, INumber<TElement> {
        uint separator = uint.CreateChecked( value[4] );
        if( separator != Dash && separator != Slash )
            return false;
        if( uint.CreateChecked( value[7] ) != separator )
            return false;
        uint dateTimeSeparator = uint.CreateChecked( value[10] );
        if( ( dateTimeSeparator != Space && ( dateTimeSeparator | 0x20 ) != LowerT )
            || uint.CreateChecked( value[13] ) != Colon
            || uint.CreateChecked( value[16] ) != Colon )
            return false;
        for( int i = 0; i < 19; i++ ) {
            if( i == 4 || i == 7 || i == 10 || i == 13 || i == 16 )
                continue;
            if( uint.CreateChecked( value[i] ) - Zero > 9 )
                return false;
        }
        return true;
    }

    /// <summary>
    /// 读取固定位数的 ASCII 数字
    /// </summary>
    private static bool TryReadDigits<TElement>( ReadOnlySpan<TElement> value, int start, int count, out int result )
        where TElement : unmanaged, INumber<TElement> {
        result = 0;
        for( int i = 0; i < count; i++ ) {
            uint digit = uint.CreateChecked( value[start + i] ) - Zero;
            if( digit > 9 )
                return false;
            result = result * 10 + (int)digit;
        }
        return true;
    }

    /// <summary>
    /// 校验日期各分量并构造未指定时区的日期
    /// </summary>
    private static bool TryBuild( int year, int month, int day, int hour, int minute, int second, out DateTime result ) {
        result = default;
        if( year < 1 || year > 9999 || month < 1 || month > 12 || hour > 23 || minute > 59 || second > 59 )
            return false;
        if( day < 1 || day > DateTime.DaysInMonth( year, month ) )
            return false;
        result = new DateTime( year, month, day, hour, minute, second );
        return true;
    }
}
