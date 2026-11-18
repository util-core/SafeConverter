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
    /// long 负数取值的绝对值上限
    /// </summary>
    private const ulong Int64NegativeLimit = 9223372036854775808UL;
    /// <summary>
    /// long 十位累加前允许的最大值
    /// </summary>
    private const ulong MaxBeforeInt64Scale = 922337203685477580UL;
    /// <summary>
    /// double 可精确表示的最大整数(2^53)
    /// </summary>
    private const ulong MaxExactDoubleInteger = 1UL << 53;
    /// <summary>
    /// double 简单小数快路径使用的 10 的幂(10^22 仍可精确表示)
    /// </summary>
    private static readonly double[] DoublePowersOfTen = [
        1e0, 1e1, 1e2, 1e3, 1e4, 1e5, 1e6, 1e7, 1e8, 1e9, 1e10, 1e11,
        1e12, 1e13, 1e14, 1e15, 1e16, 1e17, 1e18, 1e19, 1e20, 1e21, 1e22,
    ];
    /// <summary>
    /// float 简单小数快路径使用的 10 的幂(10^10 仍可精确表示)
    /// </summary>
    private static readonly float[] FloatPowersOfTen = [
        1e0f, 1e1f, 1e2f, 1e3f, 1e4f, 1e5f, 1e6f, 1e7f, 1e8f, 1e9f, 1e10f,
    ];
    /// <summary>
    /// float 可精确表示的最大整数(2^24)
    /// </summary>
    private const ulong MaxExactFloatInteger = 1UL << 24;
    /// <summary>
    /// decimal 尾数上限除以 10(上限为 2^96 - 1)
    /// </summary>
    private static readonly UInt128 DecimalMaxMantissaDiv10 = ( UInt128.MaxValue >> 32 ) / 10;
    /// <summary>
    /// decimal 累加从 64 位提升到 128 位的阈值(10^18,加上一位仍不溢出 ulong)
    /// </summary>
    private const ulong MaxBeforeWideScale = 1_000_000_000_000_000_000UL;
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
    /// 尝试快速解析 long,支持可选正负号、纯数字和单个小数点的整数截断
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="truncateFraction">是否截断小数部分</param>
    /// <param name="result">解析结果</param>
    public static IntParseStatus TryParseInt64( ReadOnlySpan<char> value, bool truncateFraction, out long result ) {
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
        ulong limit = negative ? Int64NegativeLimit : (ulong)long.MaxValue;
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
            if( accumulator > MaxBeforeInt64Scale )
                return IntParseStatus.Overflow;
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
        result = negative ? unchecked( (long)( 0UL - accumulator ) ) : (long)accumulator;
        return IntParseStatus.Success;
    }

    /// <summary>
    /// 尝试快速解析 UTF-8 long,支持可选正负号、纯数字和单个小数点的整数截断
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="truncateFraction">是否截断小数部分</param>
    /// <param name="result">解析结果</param>
    public static IntParseStatus TryParseInt64( ReadOnlySpan<byte> value, bool truncateFraction, out long result ) {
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
        ulong limit = negative ? Int64NegativeLimit : (ulong)long.MaxValue;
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
            if( accumulator > MaxBeforeInt64Scale )
                return IntParseStatus.Overflow;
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
        result = negative ? unchecked( (long)( 0UL - accumulator ) ) : (long)accumulator;
        return IntParseStatus.Success;
    }

    /// <summary>
    /// 尝试快速解析带千分位分隔符的 long
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="truncateFraction">是否截断小数部分</param>
    /// <param name="result">解析结果</param>
    public static IntParseStatus TryParseInt64Grouped( ReadOnlySpan<char> value, bool truncateFraction, out long result ) {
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
        ulong limit = negative ? Int64NegativeLimit : (ulong)long.MaxValue;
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
            if( accumulator > MaxBeforeInt64Scale )
                return IntParseStatus.Overflow;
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
        result = negative ? unchecked( (long)( 0UL - accumulator ) ) : (long)accumulator;
        return IntParseStatus.Success;
    }

    /// <summary>
    /// 尝试快速解析带千分位分隔符的 UTF-8 long
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="truncateFraction">是否截断小数部分</param>
    /// <param name="result">解析结果</param>
    public static IntParseStatus TryParseInt64Grouped( ReadOnlySpan<byte> value, bool truncateFraction, out long result ) {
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
        ulong limit = negative ? Int64NegativeLimit : (ulong)long.MaxValue;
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
            if( accumulator > MaxBeforeInt64Scale )
                return IntParseStatus.Overflow;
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
        result = negative ? unchecked( (long)( 0UL - accumulator ) ) : (long)accumulator;
        return IntParseStatus.Success;
    }

    /// <summary>
    /// 尝试快速解析 short,支持可选正负号、纯数字和单个小数点的整数截断
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="truncateFraction">是否截断小数部分</param>
    /// <param name="result">解析结果</param>
    public static IntParseStatus TryParseInt16( ReadOnlySpan<char> value, bool truncateFraction, out short result ) {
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
        ulong limit = negative ? 32768UL : (ulong)short.MaxValue;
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
        result = negative ? unchecked( (short)( 0UL - accumulator ) ) : (short)accumulator;
        return IntParseStatus.Success;
    }

    /// <summary>
    /// 尝试快速解析 UTF-8 short,支持可选正负号、纯数字和单个小数点的整数截断
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="truncateFraction">是否截断小数部分</param>
    /// <param name="result">解析结果</param>
    public static IntParseStatus TryParseInt16( ReadOnlySpan<byte> value, bool truncateFraction, out short result ) {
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
        ulong limit = negative ? 32768UL : (ulong)short.MaxValue;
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
        result = negative ? unchecked( (short)( 0UL - accumulator ) ) : (short)accumulator;
        return IntParseStatus.Success;
    }

    /// <summary>
    /// 尝试快速解析带千分位分隔符的 short
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="truncateFraction">是否截断小数部分</param>
    /// <param name="result">解析结果</param>
    public static IntParseStatus TryParseInt16Grouped( ReadOnlySpan<char> value, bool truncateFraction, out short result ) {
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
        ulong limit = negative ? 32768UL : (ulong)short.MaxValue;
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
        result = negative ? unchecked( (short)( 0UL - accumulator ) ) : (short)accumulator;
        return IntParseStatus.Success;
    }

    /// <summary>
    /// 尝试快速解析带千分位分隔符的 UTF-8 short
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="truncateFraction">是否截断小数部分</param>
    /// <param name="result">解析结果</param>
    public static IntParseStatus TryParseInt16Grouped( ReadOnlySpan<byte> value, bool truncateFraction, out short result ) {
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
        ulong limit = negative ? 32768UL : (ulong)short.MaxValue;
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
        result = negative ? unchecked( (short)( 0UL - accumulator ) ) : (short)accumulator;
        return IntParseStatus.Success;
    }

    /// <summary>
    /// 尝试快速解析 ushort,支持可选正负号(负号仅接受全零)、纯数字和单个小数点的整数截断
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="truncateFraction">是否截断小数部分</param>
    /// <param name="result">解析结果</param>
    public static IntParseStatus TryParseUInt16( ReadOnlySpan<char> value, bool truncateFraction, out ushort result ) {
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
        ulong limit = ushort.MaxValue;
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
        if( negative ) {
            if( accumulator != 0 )
                return IntParseStatus.Invalid;
            result = 0;
            return IntParseStatus.Success;
        }
        result = (ushort)accumulator;
        return IntParseStatus.Success;
    }

    /// <summary>
    /// 尝试快速解析 UTF-8 ushort,支持可选正负号(负号仅接受全零)、纯数字和单个小数点的整数截断
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="truncateFraction">是否截断小数部分</param>
    /// <param name="result">解析结果</param>
    public static IntParseStatus TryParseUInt16( ReadOnlySpan<byte> value, bool truncateFraction, out ushort result ) {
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
        ulong limit = ushort.MaxValue;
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
        if( negative ) {
            if( accumulator != 0 )
                return IntParseStatus.Invalid;
            result = 0;
            return IntParseStatus.Success;
        }
        result = (ushort)accumulator;
        return IntParseStatus.Success;
    }

    /// <summary>
    /// 尝试快速解析带千分位分隔符的 ushort,负号仅接受全零
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="truncateFraction">是否截断小数部分</param>
    /// <param name="result">解析结果</param>
    public static IntParseStatus TryParseUInt16Grouped( ReadOnlySpan<char> value, bool truncateFraction, out ushort result ) {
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
        ulong limit = ushort.MaxValue;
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
        if( negative ) {
            if( accumulator != 0 )
                return IntParseStatus.Invalid;
            result = 0;
            return IntParseStatus.Success;
        }
        result = (ushort)accumulator;
        return IntParseStatus.Success;
    }

    /// <summary>
    /// 尝试快速解析带千分位分隔符的 UTF-8 ushort,负号仅接受全零
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="truncateFraction">是否截断小数部分</param>
    /// <param name="result">解析结果</param>
    public static IntParseStatus TryParseUInt16Grouped( ReadOnlySpan<byte> value, bool truncateFraction, out ushort result ) {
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
        ulong limit = ushort.MaxValue;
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
        if( negative ) {
            if( accumulator != 0 )
                return IntParseStatus.Invalid;
            result = 0;
            return IntParseStatus.Success;
        }
        result = (ushort)accumulator;
        return IntParseStatus.Success;
    }

    /// <summary>
    /// 尝试快速解析 uint,支持可选正负号(负号仅接受全零)、纯数字和单个小数点的整数截断
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="truncateFraction">是否截断小数部分</param>
    /// <param name="result">解析结果</param>
    public static IntParseStatus TryParseUInt32( ReadOnlySpan<char> value, bool truncateFraction, out uint result ) {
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
        ulong limit = uint.MaxValue;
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
        if( negative ) {
            if( accumulator != 0 )
                return IntParseStatus.Invalid;
            result = 0;
            return IntParseStatus.Success;
        }
        result = (uint)accumulator;
        return IntParseStatus.Success;
    }

    /// <summary>
    /// 尝试快速解析 UTF-8 uint,支持可选正负号(负号仅接受全零)、纯数字和单个小数点的整数截断
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="truncateFraction">是否截断小数部分</param>
    /// <param name="result">解析结果</param>
    public static IntParseStatus TryParseUInt32( ReadOnlySpan<byte> value, bool truncateFraction, out uint result ) {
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
        ulong limit = uint.MaxValue;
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
        if( negative ) {
            if( accumulator != 0 )
                return IntParseStatus.Invalid;
            result = 0;
            return IntParseStatus.Success;
        }
        result = (uint)accumulator;
        return IntParseStatus.Success;
    }

    /// <summary>
    /// 尝试快速解析带千分位分隔符的 uint,负号仅接受全零
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="truncateFraction">是否截断小数部分</param>
    /// <param name="result">解析结果</param>
    public static IntParseStatus TryParseUInt32Grouped( ReadOnlySpan<char> value, bool truncateFraction, out uint result ) {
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
        ulong limit = uint.MaxValue;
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
        if( negative ) {
            if( accumulator != 0 )
                return IntParseStatus.Invalid;
            result = 0;
            return IntParseStatus.Success;
        }
        result = (uint)accumulator;
        return IntParseStatus.Success;
    }

    /// <summary>
    /// 尝试快速解析带千分位分隔符的 UTF-8 uint,负号仅接受全零
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="truncateFraction">是否截断小数部分</param>
    /// <param name="result">解析结果</param>
    public static IntParseStatus TryParseUInt32Grouped( ReadOnlySpan<byte> value, bool truncateFraction, out uint result ) {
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
        ulong limit = uint.MaxValue;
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
        if( negative ) {
            if( accumulator != 0 )
                return IntParseStatus.Invalid;
            result = 0;
            return IntParseStatus.Success;
        }
        result = (uint)accumulator;
        return IntParseStatus.Success;
    }

    /// <summary>
    /// 尝试快速解析 ulong,支持可选正负号(负号仅接受全零)、纯数字和单个小数点的整数截断
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="truncateFraction">是否截断小数部分</param>
    /// <param name="result">解析结果</param>
    public static IntParseStatus TryParseUInt64( ReadOnlySpan<char> value, bool truncateFraction, out ulong result ) {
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
            if( accumulator > MaxBeforeScale )
                return IntParseStatus.Overflow;
            ulong scaled = accumulator * 10;
            if( scaled > ulong.MaxValue - digit )
                return IntParseStatus.Overflow;
            accumulator = scaled + digit;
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
        if( negative ) {
            if( accumulator != 0 )
                return IntParseStatus.Invalid;
            result = 0;
            return IntParseStatus.Success;
        }
        result = accumulator;
        return IntParseStatus.Success;
    }

    /// <summary>
    /// 尝试快速解析 UTF-8 ulong,支持可选正负号(负号仅接受全零)、纯数字和单个小数点的整数截断
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="truncateFraction">是否截断小数部分</param>
    /// <param name="result">解析结果</param>
    public static IntParseStatus TryParseUInt64( ReadOnlySpan<byte> value, bool truncateFraction, out ulong result ) {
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
            if( accumulator > MaxBeforeScale )
                return IntParseStatus.Overflow;
            ulong scaled = accumulator * 10;
            if( scaled > ulong.MaxValue - digit )
                return IntParseStatus.Overflow;
            accumulator = scaled + digit;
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
        if( negative ) {
            if( accumulator != 0 )
                return IntParseStatus.Invalid;
            result = 0;
            return IntParseStatus.Success;
        }
        result = accumulator;
        return IntParseStatus.Success;
    }

    /// <summary>
    /// 尝试快速解析带千分位分隔符的 ulong,负号仅接受全零
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="truncateFraction">是否截断小数部分</param>
    /// <param name="result">解析结果</param>
    public static IntParseStatus TryParseUInt64Grouped( ReadOnlySpan<char> value, bool truncateFraction, out ulong result ) {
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
            if( accumulator > MaxBeforeScale )
                return IntParseStatus.Overflow;
            ulong scaled = accumulator * 10;
            if( scaled > ulong.MaxValue - digit )
                return IntParseStatus.Overflow;
            accumulator = scaled + digit;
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
        if( negative ) {
            if( accumulator != 0 )
                return IntParseStatus.Invalid;
            result = 0;
            return IntParseStatus.Success;
        }
        result = accumulator;
        return IntParseStatus.Success;
    }

    /// <summary>
    /// 尝试快速解析带千分位分隔符的 UTF-8 ulong,负号仅接受全零
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="truncateFraction">是否截断小数部分</param>
    /// <param name="result">解析结果</param>
    public static IntParseStatus TryParseUInt64Grouped( ReadOnlySpan<byte> value, bool truncateFraction, out ulong result ) {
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
            if( accumulator > MaxBeforeScale )
                return IntParseStatus.Overflow;
            ulong scaled = accumulator * 10;
            if( scaled > ulong.MaxValue - digit )
                return IntParseStatus.Overflow;
            accumulator = scaled + digit;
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
        if( negative ) {
            if( accumulator != 0 )
                return IntParseStatus.Invalid;
            result = 0;
            return IntParseStatus.Success;
        }
        result = accumulator;
        return IntParseStatus.Success;
    }

    /// <summary>
    /// 尝试快速解析 byte,支持可选正负号(负号仅接受全零)、纯数字和单个小数点的整数截断
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="truncateFraction">是否截断小数部分</param>
    /// <param name="result">解析结果</param>
    public static IntParseStatus TryParseByte( ReadOnlySpan<char> value, bool truncateFraction, out byte result ) {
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
        ulong limit = byte.MaxValue;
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
        if( negative ) {
            if( accumulator != 0 )
                return IntParseStatus.Invalid;
            result = 0;
            return IntParseStatus.Success;
        }
        result = (byte)accumulator;
        return IntParseStatus.Success;
    }

    /// <summary>
    /// 尝试快速解析 UTF-8 byte,支持可选正负号(负号仅接受全零)、纯数字和单个小数点的整数截断
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="truncateFraction">是否截断小数部分</param>
    /// <param name="result">解析结果</param>
    public static IntParseStatus TryParseByte( ReadOnlySpan<byte> value, bool truncateFraction, out byte result ) {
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
        ulong limit = byte.MaxValue;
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
        if( negative ) {
            if( accumulator != 0 )
                return IntParseStatus.Invalid;
            result = 0;
            return IntParseStatus.Success;
        }
        result = (byte)accumulator;
        return IntParseStatus.Success;
    }

    /// <summary>
    /// 尝试快速解析带千分位分隔符的 byte,负号仅接受全零
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="truncateFraction">是否截断小数部分</param>
    /// <param name="result">解析结果</param>
    public static IntParseStatus TryParseByteGrouped( ReadOnlySpan<char> value, bool truncateFraction, out byte result ) {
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
        ulong limit = byte.MaxValue;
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
        if( negative ) {
            if( accumulator != 0 )
                return IntParseStatus.Invalid;
            result = 0;
            return IntParseStatus.Success;
        }
        result = (byte)accumulator;
        return IntParseStatus.Success;
    }

    /// <summary>
    /// 尝试快速解析带千分位分隔符的 UTF-8 byte,负号仅接受全零
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="truncateFraction">是否截断小数部分</param>
    /// <param name="result">解析结果</param>
    public static IntParseStatus TryParseByteGrouped( ReadOnlySpan<byte> value, bool truncateFraction, out byte result ) {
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
        ulong limit = byte.MaxValue;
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
        if( negative ) {
            if( accumulator != 0 )
                return IntParseStatus.Invalid;
            result = 0;
            return IntParseStatus.Success;
        }
        result = (byte)accumulator;
        return IntParseStatus.Success;
    }

    /// <summary>
    /// 尝试快速解析 sbyte,支持可选正负号、纯数字和单个小数点的整数截断
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="truncateFraction">是否截断小数部分</param>
    /// <param name="result">解析结果</param>
    public static IntParseStatus TryParseSByte( ReadOnlySpan<char> value, bool truncateFraction, out sbyte result ) {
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
        ulong limit = negative ? 128UL : (ulong)sbyte.MaxValue;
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
        result = negative ? unchecked( (sbyte)( 0UL - accumulator ) ) : (sbyte)accumulator;
        return IntParseStatus.Success;
    }

    /// <summary>
    /// 尝试快速解析 UTF-8 sbyte,支持可选正负号、纯数字和单个小数点的整数截断
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="truncateFraction">是否截断小数部分</param>
    /// <param name="result">解析结果</param>
    public static IntParseStatus TryParseSByte( ReadOnlySpan<byte> value, bool truncateFraction, out sbyte result ) {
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
        ulong limit = negative ? 128UL : (ulong)sbyte.MaxValue;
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
        result = negative ? unchecked( (sbyte)( 0UL - accumulator ) ) : (sbyte)accumulator;
        return IntParseStatus.Success;
    }

    /// <summary>
    /// 尝试快速解析带千分位分隔符的 sbyte
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="truncateFraction">是否截断小数部分</param>
    /// <param name="result">解析结果</param>
    public static IntParseStatus TryParseSByteGrouped( ReadOnlySpan<char> value, bool truncateFraction, out sbyte result ) {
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
        ulong limit = negative ? 128UL : (ulong)sbyte.MaxValue;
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
        result = negative ? unchecked( (sbyte)( 0UL - accumulator ) ) : (sbyte)accumulator;
        return IntParseStatus.Success;
    }

    /// <summary>
    /// 尝试快速解析带千分位分隔符的 UTF-8 sbyte
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="truncateFraction">是否截断小数部分</param>
    /// <param name="result">解析结果</param>
    public static IntParseStatus TryParseSByteGrouped( ReadOnlySpan<byte> value, bool truncateFraction, out sbyte result ) {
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
        ulong limit = negative ? 128UL : (ulong)sbyte.MaxValue;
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
        result = negative ? unchecked( (sbyte)( 0UL - accumulator ) ) : (sbyte)accumulator;
        return IntParseStatus.Success;
    }

    /// <summary>
    /// 尝试快速解析简单十进制 double(无指数,支持整数部分千分位,有效数字在 2^53 内)
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="result">解析结果</param>
    public static bool TryParseDoubleSimple( ReadOnlySpan<char> value, out double result ) {
        result = 0;
        if( value.IsEmpty )
            return false;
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
        ulong accumulator = 0;
        int integerDigits = 0;
        int fractionDigits = 0;
        int digitCount = 0;
        bool seenDot = false;
        for( ; index < value.Length; index++ ) {
            char c = value[index];
            if( c == DotChar ) {
                if( seenDot )
                    return false;
                seenDot = true;
                continue;
            }
            if( c == ',' ) {
                if( seenDot || integerDigits == 0 )
                    return false;
                continue;
            }
            uint digit = (uint)( c - '0' );
            if( digit > 9 )
                return false;
            if( seenDot ) {
                fractionDigits++;
                if( fractionDigits > 22 )
                    return false;
            }
            else {
                integerDigits++;
            }
            accumulator = accumulator * 10 + digit;
            if( accumulator > MaxExactDoubleInteger )
                return false;
            digitCount++;
        }
        if( digitCount == 0 )
            return false;
        double parsed = accumulator;
        if( fractionDigits > 0 )
            parsed /= DoublePowersOfTen[fractionDigits];
        result = negative ? -parsed : parsed;
        return true;
    }

    /// <summary>
    /// 尝试快速解析简单十进制 UTF-8 double(无指数,支持整数部分千分位,有效数字在 2^53 内)
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="result">解析结果</param>
    public static bool TryParseDoubleSimple( ReadOnlySpan<byte> value, out double result ) {
        result = 0;
        if( value.IsEmpty )
            return false;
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
        ulong accumulator = 0;
        int integerDigits = 0;
        int fractionDigits = 0;
        int digitCount = 0;
        bool seenDot = false;
        for( ; index < value.Length; index++ ) {
            byte c = value[index];
            if( c == DotByte ) {
                if( seenDot )
                    return false;
                seenDot = true;
                continue;
            }
            if( c == (byte)',' ) {
                if( seenDot || integerDigits == 0 )
                    return false;
                continue;
            }
            uint digit = (uint)( c - (byte)'0' );
            if( digit > 9 )
                return false;
            if( seenDot ) {
                fractionDigits++;
                if( fractionDigits > 22 )
                    return false;
            }
            else {
                integerDigits++;
            }
            accumulator = accumulator * 10 + digit;
            if( accumulator > MaxExactDoubleInteger )
                return false;
            digitCount++;
        }
        if( digitCount == 0 )
            return false;
        double parsed = accumulator;
        if( fractionDigits > 0 )
            parsed /= DoublePowersOfTen[fractionDigits];
        result = negative ? -parsed : parsed;
        return true;
    }

    /// <summary>
    /// 尝试快速解析简单十进制 float(无指数,支持整数部分千分位)
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="result">解析结果</param>
    public static bool TryParseFloatSimple( ReadOnlySpan<char> value, out float result ) {
        result = 0;
        if( value.IsEmpty )
            return false;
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
        ulong accumulator = 0;
        int integerDigits = 0;
        int fractionDigits = 0;
        int digitCount = 0;
        bool seenDot = false;
        for( ; index < value.Length; index++ ) {
            char c = value[index];
            if( c == DotChar ) {
                if( seenDot )
                    return false;
                seenDot = true;
                continue;
            }
            if( c == ',' ) {
                if( seenDot || integerDigits == 0 )
                    return false;
                continue;
            }
            uint digit = (uint)( c - '0' );
            if( digit > 9 )
                return false;
            if( seenDot ) {
                fractionDigits++;
                if( fractionDigits > 10 )
                    return false;
            }
            else {
                integerDigits++;
            }
            if( accumulator > MaxBeforeScale )
                return false;
            ulong scaled = accumulator * 10;
            if( scaled > ulong.MaxValue - digit )
                return false;
            accumulator = scaled + digit;
            digitCount++;
        }
        if( digitCount == 0 )
            return false;
        float parsed;
        if( fractionDigits > 0 ) {
            if( accumulator > MaxExactFloatInteger )
                return false;
            parsed = (float)accumulator / FloatPowersOfTen[fractionDigits];
        }
        else {
            parsed = accumulator;
        }
        result = negative ? -parsed : parsed;
        return true;
    }

    /// <summary>
    /// 尝试快速解析简单十进制 UTF-8 float(无指数,支持整数部分千分位)
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="result">解析结果</param>
    public static bool TryParseFloatSimple( ReadOnlySpan<byte> value, out float result ) {
        result = 0;
        if( value.IsEmpty )
            return false;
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
        ulong accumulator = 0;
        int integerDigits = 0;
        int fractionDigits = 0;
        int digitCount = 0;
        bool seenDot = false;
        for( ; index < value.Length; index++ ) {
            byte c = value[index];
            if( c == DotByte ) {
                if( seenDot )
                    return false;
                seenDot = true;
                continue;
            }
            if( c == (byte)',' ) {
                if( seenDot || integerDigits == 0 )
                    return false;
                continue;
            }
            uint digit = (uint)( c - (byte)'0' );
            if( digit > 9 )
                return false;
            if( seenDot ) {
                fractionDigits++;
                if( fractionDigits > 10 )
                    return false;
            }
            else {
                integerDigits++;
            }
            if( accumulator > MaxBeforeScale )
                return false;
            ulong scaled = accumulator * 10;
            if( scaled > ulong.MaxValue - digit )
                return false;
            accumulator = scaled + digit;
            digitCount++;
        }
        if( digitCount == 0 )
            return false;
        float parsed;
        if( fractionDigits > 0 ) {
            if( accumulator > MaxExactFloatInteger )
                return false;
            parsed = (float)accumulator / FloatPowersOfTen[fractionDigits];
        }
        else {
            parsed = accumulator;
        }
        result = negative ? -parsed : parsed;
        return true;
    }

    /// <summary>
    /// 尝试把简单十进制文本解析为 decimal
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="result">解析结果</param>
    public static DecimalParseStatus TryParseDecimalSimple( ReadOnlySpan<char> value, out decimal result ) {
        result = 0m;
        if( value.IsEmpty )
            return DecimalParseStatus.Invalid;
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
        ulong mantissa64 = 0;
        UInt128 mantissa = default;
        bool wide = false;
        int integerDigits = 0;
        int fractionDigits = 0;
        int digitCount = 0;
        bool seenDot = false;
        for( ; index < value.Length; index++ ) {
            char c = value[index];
            if( c == DotChar ) {
                if( seenDot )
                    return DecimalParseStatus.Invalid;
                seenDot = true;
                continue;
            }
            if( c == ',' ) {
                if( seenDot || integerDigits == 0 )
                    return DecimalParseStatus.Invalid;
                continue;
            }
            uint digit = (uint)( c - '0' );
            if( digit > 9 )
                return DecimalParseStatus.Invalid;
            if( seenDot ) {
                fractionDigits++;
                if( fractionDigits > 28 )
                    return DecimalParseStatus.Fallback;
            }
            else {
                integerDigits++;
            }
            if( wide == false ) {
                if( mantissa64 > MaxBeforeWideScale ) {
                    wide = true;
                    mantissa = (UInt128)mantissa64 * 10 + digit;
                }
                else {
                    mantissa64 = mantissa64 * 10 + digit;
                }
            }
            else {
                if( mantissa > DecimalMaxMantissaDiv10 || ( mantissa == DecimalMaxMantissaDiv10 && digit > 5 ) ) {
                    if( seenDot == false || fractionDigits == 0 )
                        return DecimalParseStatus.Invalid;
                    return DecimalParseStatus.Fallback;
                }
                mantissa = mantissa * 10 + digit;
            }
            digitCount++;
        }
        if( digitCount == 0 )
            return DecimalParseStatus.Invalid;
        UInt128 valueBits = wide ? mantissa : mantissa64;
        unchecked {
            result = new decimal(
                (int)(uint)valueBits,
                (int)(uint)( valueBits >> 32 ),
                (int)(uint)( valueBits >> 64 ),
                negative,
                (byte)fractionDigits );
        }
        return DecimalParseStatus.Success;
    }

    /// <summary>
    /// 尝试把简单十进制 UTF-8 文本解析为 decimal
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="result">解析结果</param>
    public static DecimalParseStatus TryParseDecimalSimple( ReadOnlySpan<byte> value, out decimal result ) {
        result = 0m;
        if( value.IsEmpty )
            return DecimalParseStatus.Invalid;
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
        ulong mantissa64 = 0;
        UInt128 mantissa = default;
        bool wide = false;
        int integerDigits = 0;
        int fractionDigits = 0;
        int digitCount = 0;
        bool seenDot = false;
        for( ; index < value.Length; index++ ) {
            byte c = value[index];
            if( c == DotByte ) {
                if( seenDot )
                    return DecimalParseStatus.Invalid;
                seenDot = true;
                continue;
            }
            if( c == (byte)',' ) {
                if( seenDot || integerDigits == 0 )
                    return DecimalParseStatus.Invalid;
                continue;
            }
            uint digit = (uint)( c - (byte)'0' );
            if( digit > 9 )
                return DecimalParseStatus.Invalid;
            if( seenDot ) {
                fractionDigits++;
                if( fractionDigits > 28 )
                    return DecimalParseStatus.Fallback;
            }
            else {
                integerDigits++;
            }
            if( wide == false ) {
                if( mantissa64 > MaxBeforeWideScale ) {
                    wide = true;
                    mantissa = (UInt128)mantissa64 * 10 + digit;
                }
                else {
                    mantissa64 = mantissa64 * 10 + digit;
                }
            }
            else {
                if( mantissa > DecimalMaxMantissaDiv10 || ( mantissa == DecimalMaxMantissaDiv10 && digit > 5 ) ) {
                    if( seenDot == false || fractionDigits == 0 )
                        return DecimalParseStatus.Invalid;
                    return DecimalParseStatus.Fallback;
                }
                mantissa = mantissa * 10 + digit;
            }
            digitCount++;
        }
        if( digitCount == 0 )
            return DecimalParseStatus.Invalid;
        UInt128 valueBits = wide ? mantissa : mantissa64;
        unchecked {
            result = new decimal(
                (int)(uint)valueBits,
                (int)(uint)( valueBits >> 32 ),
                (int)(uint)( valueBits >> 64 ),
                negative,
                (byte)fractionDigits );
        }
        return DecimalParseStatus.Success;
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
