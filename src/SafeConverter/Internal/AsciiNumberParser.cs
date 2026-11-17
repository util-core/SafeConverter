namespace SafeConverter.Internal;

/// <summary>
/// 纯 ASCII 数字文本快速解析
/// </summary>
internal static class AsciiNumberParser {
    /// <summary>
    /// 十位累加前允许的最大值
    /// </summary>
    private const ulong MaxBeforeScale = 1844674407370955161UL;
    /// <summary>
    /// 字符小数点
    /// </summary>
    private const char DotChar = '.';
    /// <summary>
    /// UTF-8 小数点
    /// </summary>
    private const byte DotByte = (byte)'.';

    /// <summary>
    /// 尝试把纯数字文本解析为不超过指定上限的无符号整数
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="max">允许的最大值</param>
    /// <param name="result">解析结果</param>
    public static bool TryParse( ReadOnlySpan<char> value, ulong max, out ulong result ) {
        result = 0;
        if( value.IsEmpty )
            return false;
        ulong accumulator = 0;
        for( int i = 0; i < value.Length; i++ ) {
            uint digit = (uint)( value[i] - '0' );
            if( digit > 9 )
                return false;
            if( accumulator > MaxBeforeScale )
                return false;
            ulong scaled = accumulator * 10;
            if( scaled > ulong.MaxValue - digit )
                return false;
            accumulator = scaled + digit;
        }
        if( accumulator > max )
            return false;
        result = accumulator;
        return true;
    }

    /// <summary>
    /// 尝试把纯数字 UTF-8 文本解析为不超过指定上限的无符号整数
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="max">允许的最大值</param>
    /// <param name="result">解析结果</param>
    public static bool TryParse( ReadOnlySpan<byte> value, ulong max, out ulong result ) {
        result = 0;
        if( value.IsEmpty )
            return false;
        ulong accumulator = 0;
        for( int i = 0; i < value.Length; i++ ) {
            uint digit = (uint)( value[i] - (byte)'0' );
            if( digit > 9 )
                return false;
            if( accumulator > MaxBeforeScale )
                return false;
            ulong scaled = accumulator * 10;
            if( scaled > ulong.MaxValue - digit )
                return false;
            accumulator = scaled + digit;
        }
        if( accumulator > max )
            return false;
        result = accumulator;
        return true;
    }

    /// <summary>
    /// 尝试快速解析 int,支持可选正负号、纯数字和单个小数点的整数截断
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="truncateFraction">是否截断小数部分</param>
    /// <param name="result">解析结果</param>
    public static IntParseStatus TryParseInt32( ReadOnlySpan<char> value, bool truncateFraction, out int result ) {
        result = 0;
        if( value.IsEmpty )
            return IntParseStatus.NotNumeric;
        int index = 0;
        bool negative = false;
        char first = value[0];
        if( first == '-' ) {
            negative = true;
            index = 1;
        }
        else if( first == '+' ) {
            index = 1;
        }
        ulong limit = negative ? 2147483648UL : int.MaxValue;
        ulong accumulator = 0;
        int start = index;
        for( ; index < value.Length; index++ ) {
            char c = value[index];
            if( c == DotChar )
                break;
            uint digit = (uint)( c - '0' );
            if( digit > 9 ) {
                if( c == ',' )
                    return index > start ? IntParseStatus.Grouped : IntParseStatus.NotNumeric;
                if( c > 0x7F || c == ' ' || c == '\t' || c == '\n' || c == '\r' || c == '\f' || c == '\v' )
                    return IntParseStatus.NotNumeric;
                if( ( c == 'x' || c == 'X' ) && index == 1 && first == '0' )
                    return IntParseStatus.NotNumeric;
                return IntParseStatus.Invalid;
            }
            accumulator = accumulator * 10 + digit;
            if( accumulator > limit )
                return IntParseStatus.Overflow;
        }
        if( index == start )
            return IntParseStatus.Invalid;
        if( index < value.Length ) {
            if( truncateFraction == false )
                return IntParseStatus.NotNumeric;
            index++;
            for( ; index < value.Length; index++ ) {
                if( (uint)( value[index] - '0' ) > 9 )
                    return IntParseStatus.Invalid;
            }
        }
        result = negative ? (int)( -(long)accumulator ) : (int)accumulator;
        return IntParseStatus.Success;
    }

    /// <summary>
    /// 尝试快速解析 UTF-8 int,支持可选正负号、纯数字和单个小数点的整数截断
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="truncateFraction">是否截断小数部分</param>
    /// <param name="result">解析结果</param>
    public static IntParseStatus TryParseInt32( ReadOnlySpan<byte> value, bool truncateFraction, out int result ) {
        result = 0;
        if( value.IsEmpty )
            return IntParseStatus.NotNumeric;
        int index = 0;
        bool negative = false;
        byte first = value[0];
        if( first == (byte)'-' ) {
            negative = true;
            index = 1;
        }
        else if( first == (byte)'+' ) {
            index = 1;
        }
        ulong limit = negative ? 2147483648UL : int.MaxValue;
        ulong accumulator = 0;
        int start = index;
        for( ; index < value.Length; index++ ) {
            byte c = value[index];
            if( c == DotByte )
                break;
            uint digit = (uint)( c - (byte)'0' );
            if( digit > 9 ) {
                if( c == (byte)',' )
                    return index > start ? IntParseStatus.Grouped : IntParseStatus.NotNumeric;
                if( c > 0x7F || c == (byte)' ' || c == (byte)'\t' || c == (byte)'\n' || c == (byte)'\r' || c == (byte)'\f' || c == (byte)'\v' )
                    return IntParseStatus.NotNumeric;
                if( ( c == (byte)'x' || c == (byte)'X' ) && index == 1 && first == (byte)'0' )
                    return IntParseStatus.NotNumeric;
                return IntParseStatus.Invalid;
            }
            accumulator = accumulator * 10 + digit;
            if( accumulator > limit )
                return IntParseStatus.Overflow;
        }
        if( index == start )
            return IntParseStatus.Invalid;
        if( index < value.Length ) {
            if( truncateFraction == false )
                return IntParseStatus.NotNumeric;
            index++;
            for( ; index < value.Length; index++ ) {
                if( (uint)( value[index] - (byte)'0' ) > 9 )
                    return IntParseStatus.Invalid;
            }
        }
        result = negative ? (int)( -(long)accumulator ) : (int)accumulator;
        return IntParseStatus.Success;
    }

    /// <summary>
    /// 尝试快速解析带千分位分隔符的 int
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="truncateFraction">是否截断小数部分</param>
    /// <param name="result">解析结果</param>
    public static IntParseStatus TryParseInt32Grouped( ReadOnlySpan<char> value, bool truncateFraction, out int result ) {
        result = 0;
        if( value.IsEmpty )
            return IntParseStatus.NotNumeric;
        int index = 0;
        bool negative = false;
        char first = value[0];
        if( first == '-' ) {
            negative = true;
            index = 1;
        }
        else if( first == '+' ) {
            index = 1;
        }
        ulong limit = negative ? 2147483648UL : int.MaxValue;
        ulong accumulator = 0;
        int integerDigits = 0;
        bool hasSeparator = false;
        for( ; index < value.Length; index++ ) {
            char c = value[index];
            if( c == ',' ) {
                if( integerDigits == 0 )
                    return IntParseStatus.NotNumeric;
                hasSeparator = true;
                continue;
            }
            if( c == DotChar )
                break;
            uint digit = (uint)( c - '0' );
            if( digit > 9 )
                return IntParseStatus.NotNumeric;
            integerDigits++;
            accumulator = accumulator * 10 + digit;
            if( accumulator > limit )
                return IntParseStatus.Overflow;
        }
        if( integerDigits == 0 || hasSeparator == false )
            return IntParseStatus.NotNumeric;
        if( index < value.Length ) {
            if( truncateFraction == false )
                return IntParseStatus.NotNumeric;
            index++;
            for( ; index < value.Length; index++ ) {
                if( (uint)( value[index] - '0' ) > 9 )
                    return IntParseStatus.NotNumeric;
            }
        }
        result = negative ? (int)( -(long)accumulator ) : (int)accumulator;
        return IntParseStatus.Success;
    }

    /// <summary>
    /// 尝试快速解析带千分位分隔符的 UTF-8 int
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="truncateFraction">是否截断小数部分</param>
    /// <param name="result">解析结果</param>
    public static IntParseStatus TryParseInt32Grouped( ReadOnlySpan<byte> value, bool truncateFraction, out int result ) {
        result = 0;
        if( value.IsEmpty )
            return IntParseStatus.NotNumeric;
        int index = 0;
        bool negative = false;
        byte first = value[0];
        if( first == (byte)'-' ) {
            negative = true;
            index = 1;
        }
        else if( first == (byte)'+' ) {
            index = 1;
        }
        ulong limit = negative ? 2147483648UL : int.MaxValue;
        ulong accumulator = 0;
        int integerDigits = 0;
        bool hasSeparator = false;
        for( ; index < value.Length; index++ ) {
            byte c = value[index];
            if( c == (byte)',' ) {
                if( integerDigits == 0 )
                    return IntParseStatus.NotNumeric;
                hasSeparator = true;
                continue;
            }
            if( c == DotByte )
                break;
            uint digit = (uint)( c - (byte)'0' );
            if( digit > 9 )
                return IntParseStatus.NotNumeric;
            integerDigits++;
            accumulator = accumulator * 10 + digit;
            if( accumulator > limit )
                return IntParseStatus.Overflow;
        }
        if( integerDigits == 0 || hasSeparator == false )
            return IntParseStatus.NotNumeric;
        if( index < value.Length ) {
            if( truncateFraction == false )
                return IntParseStatus.NotNumeric;
            index++;
            for( ; index < value.Length; index++ ) {
                if( (uint)( value[index] - (byte)'0' ) > 9 )
                    return IntParseStatus.NotNumeric;
            }
        }
        result = negative ? (int)( -(long)accumulator ) : (int)accumulator;
        return IntParseStatus.Success;
    }

    /// <summary>
    /// 尝试取唯一小数点之前的整数部分
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="integer">小数点之前的片段</param>
    public static bool TryGetIntegerPart( ReadOnlySpan<char> value, out ReadOnlySpan<char> integer ) {
        int dotIndex = value.IndexOf( DotChar );
        if( dotIndex < 0 || value.Slice( dotIndex + 1 ).IndexOf( DotChar ) >= 0 ) {
            integer = default;
            return false;
        }
        ReadOnlySpan<char> fraction = value.Slice( dotIndex + 1 );
        foreach( char c in fraction ) {
            if( (uint)( c - '0' ) > 9 ) {
                integer = default;
                return false;
            }
        }
        integer = value.Slice( 0, dotIndex );
        return true;
    }

    /// <summary>
    /// 尝试取唯一小数点之前的 UTF-8 整数部分
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="integer">小数点之前的片段</param>
    public static bool TryGetIntegerPart( ReadOnlySpan<byte> value, out ReadOnlySpan<byte> integer ) {
        int dotIndex = value.IndexOf( DotByte );
        if( dotIndex < 0 || value.Slice( dotIndex + 1 ).IndexOf( DotByte ) >= 0 ) {
            integer = default;
            return false;
        }
        ReadOnlySpan<byte> fraction = value.Slice( dotIndex + 1 );
        foreach( byte b in fraction ) {
            if( (uint)( b - (byte)'0' ) > 9 ) {
                integer = default;
                return false;
            }
        }
        integer = value.Slice( 0, dotIndex );
        return true;
    }
}
