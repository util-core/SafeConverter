namespace SafeConverter.Internal;

/// <summary>
/// 固定格式日期文本快速解析
/// </summary>
internal static class DateTextParser {
    /// <summary>
    /// 尝试解析 8 位或 14 位紧凑日期
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="result">解析结果</param>
    public static bool TryParseCompact( ReadOnlySpan<char> value, out DateTime result ) {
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
    /// 尝试解析 8 位或 14 位紧凑日期的 UTF-8 文本
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="result">解析结果</param>
    public static bool TryParseCompact( ReadOnlySpan<byte> value, out DateTime result ) {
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
    public static bool TryParseCompactDateOnly( ReadOnlySpan<char> value, out DateOnly result ) {
        if( TryParseCompact( value, out DateTime dateTime ) ) {
            result = DateOnly.FromDateTime( dateTime );
            return true;
        }
        result = default;
        return false;
    }

    /// <summary>
    /// 尝试解析 8 位或 14 位紧凑日期的 UTF-8 文本为 DateOnly
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="result">解析结果</param>
    public static bool TryParseCompactDateOnly( ReadOnlySpan<byte> value, out DateOnly result ) {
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
    public static bool TryParseIso( ReadOnlySpan<char> value, out DateTime result ) {
        result = default;
        if( value.Length != 19 )
            return false;
        return TryReadIsoComponents( value, out result );
    }

    /// <summary>
    /// 尝试解析固定 19 位日期时间的 UTF-8 文本
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="result">解析结果</param>
    public static bool TryParseIso( ReadOnlySpan<byte> value, out DateTime result ) {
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
    public static bool TryParseIsoOffset( ReadOnlySpan<char> value, out DateTime result, out TimeSpan offset ) {
        result = default;
        offset = default;
        int length = value.Length;
        if( length == 20 ) {
            char zone = value[19];
            if( zone != 'Z' && zone != 'z' )
                return false;
        }
        else if( length == 25 ) {
            char sign = value[19];
            if( sign != '+' && sign != '-' )
                return false;
            if( value[22] != ':' )
                return false;
            if( TryReadDigits( value, 20, 2, out int offsetHours ) == false
                || TryReadDigits( value, 23, 2, out int offsetMinutes ) == false )
                return false;
            if( offsetHours > 14 || offsetMinutes > 59 || ( offsetHours == 14 && offsetMinutes != 0 ) )
                return false;
            int totalMinutes = offsetHours * 60 + offsetMinutes;
            offset = TimeSpan.FromMinutes( sign == '-' ? -totalMinutes : totalMinutes );
        }
        else {
            return false;
        }
        return TryReadIsoComponents( value, out result );
    }

    /// <summary>
    /// 尝试解析带 Z 或 ±HH:mm 偏移的 ISO 日期时间 UTF-8 文本
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="result">解析结果</param>
    /// <param name="offset">时区偏移</param>
    public static bool TryParseIsoOffset( ReadOnlySpan<byte> value, out DateTime result, out TimeSpan offset ) {
        result = default;
        offset = default;
        int length = value.Length;
        if( length == 20 ) {
            byte zone = value[19];
            if( zone != (byte)'Z' && zone != (byte)'z' )
                return false;
        }
        else if( length == 25 ) {
            byte sign = value[19];
            if( sign != (byte)'+' && sign != (byte)'-' )
                return false;
            if( value[22] != (byte)':' )
                return false;
            if( TryReadDigits( value, 20, 2, out int offsetHours ) == false
                || TryReadDigits( value, 23, 2, out int offsetMinutes ) == false )
                return false;
            if( offsetHours > 14 || offsetMinutes > 59 || ( offsetHours == 14 && offsetMinutes != 0 ) )
                return false;
            int totalMinutes = offsetHours * 60 + offsetMinutes;
            offset = TimeSpan.FromMinutes( sign == '-' ? -totalMinutes : totalMinutes );
        }
        else {
            return false;
        }
        return TryReadIsoComponents( value, out result );
    }

    /// <summary>
    /// 解析 19 位 ISO 日期时间前缀的各分量
    /// </summary>
    private static bool TryReadIsoComponents( ReadOnlySpan<char> value, out DateTime result ) {
        result = default;
        if( value.Length < 19 )
            return false;
        char separator = value[4];
        if( separator != '-' && separator != '/' )
            return false;
        if( value[7] != separator || ( value[10] != ' ' && ( value[10] | 0x20 ) != 't' ) || value[13] != ':' || value[16] != ':' )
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
    /// 解析 19 位 ISO 日期时间前缀的各分量
    /// </summary>
    private static bool TryReadIsoComponents( ReadOnlySpan<byte> value, out DateTime result ) {
        result = default;
        if( value.Length < 19 )
            return false;
        byte separator = value[4];
        if( separator != (byte)'-' && separator != (byte)'/' )
            return false;
        if( value[7] != separator || ( value[10] != (byte)' ' && ( value[10] | 0x20 ) != (byte)'t' ) || value[13] != (byte)':' || value[16] != (byte)':' )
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
    public static bool TryParseIsoDate( ReadOnlySpan<char> value, out DateTime result ) {
        result = default;
        if( value.Length != 10 )
            return false;
        char separator = value[4];
        if( separator != '-' && separator != '/' )
            return false;
        if( value[7] != separator )
            return false;
        if( TryReadDigits( value, 0, 4, out int year ) == false
            || TryReadDigits( value, 5, 2, out int month ) == false
            || TryReadDigits( value, 8, 2, out int day ) == false )
            return false;
        return TryBuild( year, month, day, 0, 0, 0, out result );
    }

    /// <summary>
    /// 尝试解析固定 10 位日期文本的 UTF-8 版本
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="result">解析结果</param>
    public static bool TryParseIsoDate( ReadOnlySpan<byte> value, out DateTime result ) {
        result = default;
        if( value.Length != 10 )
            return false;
        byte separator = value[4];
        if( separator != (byte)'-' && separator != (byte)'/' )
            return false;
        if( value[7] != separator )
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
    public static bool TryParseIsoDateOnly( ReadOnlySpan<char> value, out DateOnly result ) {
        if( TryParseIsoDate( value, out DateTime dateTime ) ) {
            result = DateOnly.FromDateTime( dateTime );
            return true;
        }
        result = default;
        return false;
    }

    /// <summary>
    /// 尝试解析 10 位 ISO 日期的 UTF-8 文本为 DateOnly
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="result">解析结果</param>
    public static bool TryParseIsoDateOnly( ReadOnlySpan<byte> value, out DateOnly result ) {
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
    public static bool IsIsoDateStructure( ReadOnlySpan<char> value ) {
        if( value.Length != 10 )
            return false;
        char separator = value[4];
        if( separator != '-' && separator != '/' )
            return false;
        if( value[7] != separator )
            return false;
        for( int i = 0; i < value.Length; i++ ) {
            if( i == 4 || i == 7 )
                continue;
            if( (uint)( value[i] - '0' ) > 9 )
                return false;
        }
        return true;
    }

    /// <summary>
    /// 是否为 10 位 ISO 日期结构的 UTF-8 版本
    /// </summary>
    /// <param name="value">输入文本</param>
    public static bool IsIsoDateStructure( ReadOnlySpan<byte> value ) {
        if( value.Length != 10 )
            return false;
        byte separator = value[4];
        if( separator != (byte)'-' && separator != (byte)'/' )
            return false;
        if( value[7] != separator )
            return false;
        for( int i = 0; i < value.Length; i++ ) {
            if( i == 4 || i == 7 )
                continue;
            if( (uint)( value[i] - (byte)'0' ) > 9 )
                return false;
        }
        return true;
    }

    /// <summary>
    /// 是否为带 Z 或 ±HH:mm 偏移的 ISO 日期时间结构(不校验日期分量)
    /// </summary>
    /// <param name="value">输入文本</param>
    public static bool IsIsoOffsetStructure( ReadOnlySpan<char> value ) {
        int length = value.Length;
        if( length == 20 ) {
            char zone = value[19];
            if( zone != 'Z' && zone != 'z' )
                return false;
        }
        else if( length == 25 ) {
            char sign = value[19];
            if( sign != '+' && sign != '-' )
                return false;
            if( value[22] != ':' )
                return false;
            if( (uint)( value[20] - '0' ) > 9 || (uint)( value[21] - '0' ) > 9
                || (uint)( value[23] - '0' ) > 9 || (uint)( value[24] - '0' ) > 9 )
                return false;
        }
        else {
            return false;
        }
        return IsIsoPrefixStructure( value );
    }

    /// <summary>
    /// 是否为带 Z 或 ±HH:mm 偏移的 ISO 日期时间结构(不校验日期分量)
    /// </summary>
    /// <param name="value">输入文本</param>
    public static bool IsIsoOffsetStructure( ReadOnlySpan<byte> value ) {
        int length = value.Length;
        if( length == 20 ) {
            byte zone = value[19];
            if( zone != (byte)'Z' && zone != (byte)'z' )
                return false;
        }
        else if( length == 25 ) {
            byte sign = value[19];
            if( sign != (byte)'+' && sign != (byte)'-' )
                return false;
            if( value[22] != (byte)':' )
                return false;
            if( (uint)( value[20] - (byte)'0' ) > 9 || (uint)( value[21] - (byte)'0' ) > 9
                || (uint)( value[23] - (byte)'0' ) > 9 || (uint)( value[24] - (byte)'0' ) > 9 )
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
    public static bool IsIsoDateTimeStructure( ReadOnlySpan<char> value ) {
        if( value.Length != 19 )
            return false;
        return IsIsoPrefixStructure( value );
    }

    /// <summary>
    /// 是否为 19 位 ISO 日期时间结构的 UTF-8 版本
    /// </summary>
    /// <param name="value">输入文本</param>
    public static bool IsIsoDateTimeStructure( ReadOnlySpan<byte> value ) {
        if( value.Length != 19 )
            return false;
        return IsIsoPrefixStructure( value );
    }

    /// <summary>
    /// 是否为 19 位 ISO 日期时间前缀结构(不校验日期分量)
    /// </summary>
    private static bool IsIsoPrefixStructure( ReadOnlySpan<char> value ) {
        char separator = value[4];
        if( separator != '-' && separator != '/' )
            return false;
        if( value[7] != separator )
            return false;
        if( ( value[10] != ' ' && ( value[10] | 0x20 ) != 't' ) || value[13] != ':' || value[16] != ':' )
            return false;
        for( int i = 0; i < 19; i++ ) {
            if( i == 4 || i == 7 || i == 10 || i == 13 || i == 16 )
                continue;
            if( (uint)( value[i] - '0' ) > 9 )
                return false;
        }
        return true;
    }

    /// <summary>
    /// 是否为 19 位 ISO 日期时间前缀结构的 UTF-8 版本(不校验日期分量)
    /// </summary>
    private static bool IsIsoPrefixStructure( ReadOnlySpan<byte> value ) {
        byte separator = value[4];
        if( separator != (byte)'-' && separator != (byte)'/' )
            return false;
        if( value[7] != separator )
            return false;
        if( ( value[10] != (byte)' ' && ( value[10] | 0x20 ) != (byte)'t' ) || value[13] != (byte)':' || value[16] != (byte)':' )
            return false;
        for( int i = 0; i < 19; i++ ) {
            if( i == 4 || i == 7 || i == 10 || i == 13 || i == 16 )
                continue;
            if( (uint)( value[i] - (byte)'0' ) > 9 )
                return false;
        }
        return true;
    }

    /// <summary>
    /// 读取固定位数的 ASCII 数字
    /// </summary>
    private static bool TryReadDigits( ReadOnlySpan<char> value, int start, int count, out int result ) {
        result = 0;
        for( int i = 0; i < count; i++ ) {
            uint digit = (uint)( value[start + i] - '0' );
            if( digit > 9 )
                return false;
            result = result * 10 + (int)digit;
        }
        return true;
    }

    /// <summary>
    /// 读取固定位数的 ASCII 数字字节
    /// </summary>
    private static bool TryReadDigits( ReadOnlySpan<byte> value, int start, int count, out int result ) {
        result = 0;
        for( int i = 0; i < count; i++ ) {
            uint digit = (uint)( value[start + i] - (byte)'0' );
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
