namespace SafeConverter;

/// <summary>
/// 字节 Span 解析器
/// </summary>
public static class ByteSpanParser {
    /// <summary>
    /// 十进制数字解析样式，仅允许正负数字
    /// </summary>
    private const NumberStyles IntegerStyle = NumberStyles.Integer | NumberStyles.AllowThousands;
    /// <summary>
    /// 十六进制数字解析样式，仅支持0-9、A-F、a-f字符
    /// </summary>
    private const NumberStyles HexStyle = NumberStyles.HexNumber;
    /// <summary>
    /// 浮点数解析样式，支持正负、小数点、科学计数法
    /// </summary>
    private const NumberStyles FloatStyle = NumberStyles.Float | NumberStyles.AllowThousands;
    /// <summary>
    /// decimal解析样式,支持正负号、小数点
    /// </summary>
    private const NumberStyles DecimalStyle = NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign | NumberStyles.AllowThousands;
    /// <summary>
    /// 固定不变区域文化
    /// </summary>
    private static readonly CultureInfo InvariantCulture = CultureInfo.InvariantCulture;
    /// <summary>
    /// 栈分配最大阈值
    /// </summary>
    private const int StackAllocThreshold = 256;
    /// <summary>
    /// 字符 .
    /// </summary>
    private const byte Dot = 0x2E;
    /// <summary>
    /// 补充常见日期时间模式列表
    /// </summary>
    private static readonly string[] DatePatterns = [
        "yyyyMMddHHmmss",
        "yyyyMMdd",
    ];

    /// <summary>
    /// 解析指定类型
    /// </summary>
    /// <typeparam name="T">目标类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="isClean">是否清理,默认值: true</param>
    [EnumParse]
    public static T Parse<T>( ReadOnlySpan<byte> input, bool isClean = true ) {
        if ( input.IsEmpty )
            return default;
        if ( TryParse<T>( input, isClean, out var result ) )
            return result;
        return default;
    }

    /// <summary>
    /// 解析指定类型
    /// </summary>
    /// <typeparam name="T">目标类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">解析结果</param>
    [EnumParse]
    public static bool TryParse<T>( ReadOnlySpan<byte> input, out T result ) {        
        return TryParse( input, true, out result );
    }

    /// <summary>
    /// 解析指定类型
    /// </summary>
    /// <typeparam name="T">目标类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="isClean">是否清理,默认值: true</param>
    /// <param name="result">解析结果</param>
    [EnumParse]
    public static bool TryParse<T>( ReadOnlySpan<byte> input, bool isClean, out T result ) {
        if ( input.IsEmpty ) {
            result = default;
            return false;
        }
        if ( isClean )
            input = SpanCleaner.Clean( input );
        if ( typeof( T ) == typeof( int ) || typeof( T ) == typeof( int? ) )
            return TryParseInt( input, out result );
        if ( typeof( T ) == typeof( long ) || typeof( T ) == typeof( long? ) )
            return TryParseLong( input, out result );
        if ( typeof( T ) == typeof( bool ) || typeof( T ) == typeof( bool? ) )
            return TryParseBool( input, out result );
        if ( typeof( T ) == typeof( double ) || typeof( T ) == typeof( double? ) )
            return TryParseDouble( input, out result );
        if ( typeof( T ) == typeof( DateTime ) || typeof( T ) == typeof( DateTime? ) )
            return TryParseDateTime( input, out result );
        if ( typeof( T ) == typeof( Guid ) || typeof( T ) == typeof( Guid? ) )
            return TryParseGuid( input, out result );
        if ( TypeMeta<T>.IsEnum )
            return TryParseEnum( input, out result );
        return TryParseRest( input, out result );
    }

    /// <summary>
    /// 解析字符串为指定类型
    /// </summary>
    private static bool TryParseRest<T>( ReadOnlySpan<byte> value, out T result ) {
        result = default;
        if ( typeof( T ) == typeof( DateTimeOffset ) || typeof( T ) == typeof( DateTimeOffset? ) )
            return TryParseDateTimeOffset( value, out result );
        if ( typeof( T ) == typeof( DateOnly ) || typeof( T ) == typeof( DateOnly? ) )
            return TryParseDateOnly( value, out result );
        if ( typeof( T ) == typeof( TimeOnly ) || typeof( T ) == typeof( TimeOnly? ) )
            return TryParseTimeOnly( value, out result );
        if ( typeof( T ) == typeof( TimeSpan ) || typeof( T ) == typeof( TimeSpan? ) )
            return TryParseTimeSpan( value, out result );
        if ( typeof( T ) == typeof( short ) || typeof( T ) == typeof( short? ) )
            return TryParseShort( value, out result );
        if ( typeof( T ) == typeof( ushort ) || typeof( T ) == typeof( ushort? ) )
            return TryParseUShort( value, out result );
        if ( typeof( T ) == typeof( byte ) || typeof( T ) == typeof( byte? ) )
            return TryParseByte( value, out result );
        if ( typeof( T ) == typeof( sbyte ) || typeof( T ) == typeof( sbyte? ) )
            return TryParseSByte( value, out result );
        if ( typeof( T ) == typeof( uint ) || typeof( T ) == typeof( uint? ) )
            return TryParseUInt( value, out result );
        if ( typeof( T ) == typeof( ulong ) || typeof( T ) == typeof( ulong? ) )
            return TryParseULong( value, out result );
        if ( typeof( T ) == typeof( float ) || typeof( T ) == typeof( float? ) )
            return TryParseFloat( value, out result );
        if ( typeof( T ) == typeof( decimal ) || typeof( T ) == typeof( decimal? ) )
            return TryParseDecimal( value, out result );
        if ( typeof( T ) == typeof( char ) || typeof( T ) == typeof( char? ) )
            return TryParseChar( value, out result );
        if ( typeof( T ) == typeof( string ) )
            return TryParseString( value, out result );
        if ( typeof( T ) == typeof( object ) )
            return TryParseObject( value, out result );
        return false;
    }

    /// <summary>
    /// 解析utf8字节片段为 bool 类型
    /// </summary>
    public static bool TryParseBool<T>( ReadOnlySpan<byte> value, out T result ) {
        result = default;
        if ( typeof( T ) != typeof( bool ) && typeof( T ) != typeof( bool? ) )
            return false;
        if ( value.Length == 1 ) {
            if ( value[0] == (byte)'1' ) {
                result = GenericTypeConverter.FromBool<T>( true );
                return true;
            }
            if ( value[0] == (byte)'0' ) {
                result = GenericTypeConverter.FromBool<T>( false );
                return true;
            }
            return false;
        }
        if ( value.Length == 2 ) {
            byte c0 = ToLower( value[0] );
            byte c1 = ToLower( value[1] );
            if ( c0 == (byte)'n' && c1 == (byte)'o' ) {
                result = GenericTypeConverter.FromBool<T>( false );
                return true;
            }
            return false;
        }
        if ( value.Length == 3 ) {
            byte c0 = ToLower( value[0] );
            byte c1 = ToLower( value[1] );
            byte c2 = ToLower( value[2] );
            if ( c0 == (byte)'y' && c1 == (byte)'e' && c2 == (byte)'s' ) {
                result = GenericTypeConverter.FromBool<T>( true );
                return true;
            }
            return false;
        }
        if ( value.Length == 4 ) {
            byte c0 = ToLower( value[0] );
            byte c1 = ToLower( value[1] );
            byte c2 = ToLower( value[2] );
            byte c3 = ToLower( value[3] );
            if ( c0 == (byte)'t' && c1 == (byte)'r' && c2 == (byte)'u' && c3 == (byte)'e' ) {
                result = GenericTypeConverter.FromBool<T>( true );
                return true;
            }
            return false;
        }
        if ( value.Length == 5 ) {
            byte c0 = ToLower( value[0] );
            byte c1 = ToLower( value[1] );
            byte c2 = ToLower( value[2] );
            byte c3 = ToLower( value[3] );
            byte c4 = ToLower( value[4] );
            if ( c0 == (byte)'f' && c1 == (byte)'a' && c2 == (byte)'l' && c3 == (byte)'s' && c4 == (byte)'e' ) {
                result = GenericTypeConverter.FromBool<T>( false );
                return true;
            }
            return false;
        }
        return false;
    }

    /// <summary>
    /// 是否包含多个小数点
    /// </summary>
    private static bool HasMultipleDots( ReadOnlySpan<byte> value ) {
        int firstDot = value.IndexOf( Dot );
        return firstDot >= 0 && value.Slice( firstDot + 1 ).IndexOf( Dot ) >= 0;
    }

    /// <summary>
    /// 转换为小写
    /// </summary>
    private static byte ToLower( byte b ) {
        return (byte)( b | 0x20 );
    }

    /// <summary>
    /// 解析为 sbyte 类型
    /// </summary>
    private static bool TryParseSByte<T>( ReadOnlySpan<byte> value, out T result, bool truncateFraction = true ) {
        result = default;
        if ( AsciiNumberParser.TryParse( value, (ulong)sbyte.MaxValue, out ulong digits ) ) {
            result = GenericTypeConverter.FromSByte<T>( (sbyte)digits );
            return true;
        }
        sbyte resultValue;
        if ( sbyte.TryParse( value, IntegerStyle, InvariantCulture, out resultValue ) ) {
            result = GenericTypeConverter.FromSByte<T>( resultValue );
            return true;
        }
        if ( Validation.IsHexPrefix( value ) ) {
            var hexSpan = value.Slice( 2 );
            if ( sbyte.TryParse( hexSpan, HexStyle, InvariantCulture, out resultValue ) ) {
                result = GenericTypeConverter.FromSByte<T>( resultValue );
                return true;
            }
        }
        if ( truncateFraction == false )
            return false;
        int dotIndex = value.IndexOf( Dot );
        if ( dotIndex >= 0 && value.Slice( dotIndex + 1 ).IndexOf( Dot ) >= 0 )
            return false;
        if ( dotIndex < 0 )
            return false;
        ReadOnlySpan<byte> integer = value.Slice( 0, dotIndex );
        if ( sbyte.TryParse( integer, IntegerStyle, InvariantCulture, out resultValue ) ) {
            result = GenericTypeConverter.FromSByte<T>( resultValue );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 byte 类型
    /// </summary>
    private static bool TryParseByte<T>( ReadOnlySpan<byte> value, out T result, bool truncateFraction = true ) {
        result = default;
        if ( AsciiNumberParser.TryParse( value, byte.MaxValue, out ulong digits ) ) {
            result = GenericTypeConverter.FromByte<T>( (byte)digits );
            return true;
        }
        byte resultValue;
        if ( byte.TryParse( value, IntegerStyle, InvariantCulture, out resultValue ) ) {
            result = GenericTypeConverter.FromByte<T>( resultValue );
            return true;
        }
        if ( Validation.IsHexPrefix( value ) ) {
            var hexSpan = value.Slice( 2 );
            if ( byte.TryParse( hexSpan, HexStyle, InvariantCulture, out resultValue ) ) {
                result = GenericTypeConverter.FromByte<T>( resultValue );
                return true;
            }
        }
        if ( truncateFraction == false )
            return false;
        int dotIndex = value.IndexOf( Dot );
        if ( dotIndex >= 0 && value.Slice( dotIndex + 1 ).IndexOf( Dot ) >= 0 )
            return false;
        if ( dotIndex >= 0 ) {
            ReadOnlySpan<byte> integer = value.Slice( 0, dotIndex );
            if ( byte.TryParse( integer, IntegerStyle, InvariantCulture, out resultValue ) ) {
                result = GenericTypeConverter.FromByte<T>( resultValue );
                return true;
            }
            return false;
        }
        return false;
    }

    /// <summary>
    /// 解析为 short 类型
    /// </summary>
    private static bool TryParseShort<T>( ReadOnlySpan<byte> value, out T result, bool truncateFraction = true ) {
        result = default;
        if ( AsciiNumberParser.TryParse( value, (ulong)short.MaxValue, out ulong digits ) ) {
            result = GenericTypeConverter.FromShort<T>( (short)digits );
            return true;
        }
        short resultValue;
        if ( short.TryParse( value, IntegerStyle, InvariantCulture, out resultValue ) ) {
            result = GenericTypeConverter.FromShort<T>( resultValue );
            return true;
        }
        if ( Validation.IsHexPrefix( value ) ) {
            var hexSpan = value.Slice( 2 );
            if ( short.TryParse( hexSpan, HexStyle, InvariantCulture, out resultValue ) ) {
                result = GenericTypeConverter.FromShort<T>( resultValue );
                return true;
            }
        }
        if ( truncateFraction == false )
            return false;
        int dotIndex = value.IndexOf( Dot );
        if ( dotIndex >= 0 && value.Slice( dotIndex + 1 ).IndexOf( Dot ) >= 0 )
            return false;
        if ( dotIndex < 0 )
            return false;
        ReadOnlySpan<byte> integer = value.Slice( 0, dotIndex );
        if ( short.TryParse( integer, IntegerStyle, InvariantCulture, out resultValue ) ) {
            result = GenericTypeConverter.FromShort<T>( resultValue );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 ushort 类型
    /// </summary>
    private static bool TryParseUShort<T>( ReadOnlySpan<byte> value, out T result, bool truncateFraction = true ) {
        result = default;
        if ( AsciiNumberParser.TryParse( value, ushort.MaxValue, out ulong digits ) ) {
            result = GenericTypeConverter.FromUShort<T>( (ushort)digits );
            return true;
        }
        ushort resultValue;
        if ( ushort.TryParse( value, IntegerStyle, InvariantCulture, out resultValue ) ) {
            result = GenericTypeConverter.FromUShort<T>( resultValue );
            return true;
        }
        if ( Validation.IsHexPrefix( value ) ) {
            var hexSpan = value.Slice( 2 );
            if ( ushort.TryParse( hexSpan, HexStyle, InvariantCulture, out resultValue ) ) {
                result = GenericTypeConverter.FromUShort<T>( resultValue );
                return true;
            }
        }
        if ( truncateFraction == false )
            return false;
        int dotIndex = value.IndexOf( Dot );
        if ( dotIndex >= 0 && value.Slice( dotIndex + 1 ).IndexOf( Dot ) >= 0 )
            return false;
        if ( dotIndex >= 0 ) {
            ReadOnlySpan<byte> integer = value.Slice( 0, dotIndex );
            if ( ushort.TryParse( integer, IntegerStyle, InvariantCulture, out resultValue ) ) {
                result = GenericTypeConverter.FromUShort<T>( resultValue );
                return true;
            }
            return false;
        }
        return false;
    }

    /// <summary>
    /// 解析为 int 类型
    /// </summary>
    private static bool TryParseInt<T>( ReadOnlySpan<byte> value, out T result, bool truncateFraction = true ) {
        result = default;
        if ( AsciiNumberParser.TryParse( value, int.MaxValue, out ulong digits ) ) {
            result = GenericTypeConverter.FromInt<T>( (int)digits );
            return true;
        }
        if ( HasMultipleDots( value ) )
            return false;
        int resultValue;
        if ( int.TryParse( value, IntegerStyle, InvariantCulture, out resultValue ) ) {
            result = GenericTypeConverter.FromInt<T>( resultValue );
            return true;
        }
        if ( Validation.IsHexPrefix( value ) ) {
            var hexSpan = value.Slice( 2 );
            if ( int.TryParse( hexSpan, HexStyle, InvariantCulture, out resultValue ) ) {
                result = GenericTypeConverter.FromInt<T>( resultValue );
                return true;
            }
        }
        if ( truncateFraction == false )
            return false;
        int dotIndex = value.IndexOf( Dot );
        if ( dotIndex >= 0 && value.Slice( dotIndex + 1 ).IndexOf( Dot ) >= 0 )
            return false;
        if ( dotIndex >= 0 ) {
            ReadOnlySpan<byte> integer = value.Slice( 0, dotIndex );
            if ( int.TryParse( integer, IntegerStyle, InvariantCulture, out resultValue ) ) {
                result = GenericTypeConverter.FromInt<T>( resultValue );
                return true;
            }
            return false;
        }
        return false;
    }

    /// <summary>
    /// 解析为 uint 类型
    /// </summary>
    private static bool TryParseUInt<T>( ReadOnlySpan<byte> value, out T result, bool truncateFraction = true ) {
        result = default;
        if ( AsciiNumberParser.TryParse( value, uint.MaxValue, out ulong digits ) ) {
            result = GenericTypeConverter.FromUInt<T>( (uint)digits );
            return true;
        }
        uint resultValue;
        if ( uint.TryParse( value, IntegerStyle, InvariantCulture, out resultValue ) ) {
            result = GenericTypeConverter.FromUInt<T>( resultValue );
            return true;
        }
        if ( Validation.IsHexPrefix( value ) ) {
            var hexSpan = value.Slice( 2 );
            if ( uint.TryParse( hexSpan, HexStyle, InvariantCulture, out resultValue ) ) {
                result = GenericTypeConverter.FromUInt<T>( resultValue );
                return true;
            }
        }
        if ( truncateFraction == false )
            return false;
        int dotIndex = value.IndexOf( Dot );
        if ( dotIndex >= 0 && value.Slice( dotIndex + 1 ).IndexOf( Dot ) >= 0 )
            return false;
        if ( dotIndex >= 0 ) {
            ReadOnlySpan<byte> integer = value.Slice( 0, dotIndex );
            if ( uint.TryParse( integer, IntegerStyle, InvariantCulture, out resultValue ) ) {
                result = GenericTypeConverter.FromUInt<T>( resultValue );
                return true;
            }
            return false;
        }
        return false;
    }

    /// <summary>
    /// 解析为 long 类型
    /// </summary>
    private static bool TryParseLong<T>( ReadOnlySpan<byte> value, out T result, bool truncateFraction = true ) {
        result = default;
        if ( AsciiNumberParser.TryParse( value, long.MaxValue, out ulong digits ) ) {
            result = GenericTypeConverter.FromLong<T>( (long)digits );
            return true;
        }
        if ( HasMultipleDots( value ) )
            return false;
        long resultValue;
        if ( long.TryParse( value, IntegerStyle, InvariantCulture, out resultValue ) ) {
            result = GenericTypeConverter.FromLong<T>( resultValue );
            return true;
        }
        if ( Validation.IsHexPrefix( value ) ) {
            var hexSpan = value.Slice( 2 );
            if ( long.TryParse( hexSpan, HexStyle, InvariantCulture, out resultValue ) ) {
                result = GenericTypeConverter.FromLong<T>( resultValue );
                return true;
            }
        }
        if ( truncateFraction == false )
            return false;
        int dotIndex = value.IndexOf( Dot );
        if ( dotIndex >= 0 && value.Slice( dotIndex + 1 ).IndexOf( Dot ) >= 0 )
            return false;
        if ( dotIndex >= 0 ) {
            ReadOnlySpan<byte> integer = value.Slice( 0, dotIndex );
            if ( long.TryParse( integer, IntegerStyle, InvariantCulture, out resultValue ) ) {
                result = GenericTypeConverter.FromLong<T>( resultValue );
                return true;
            }
            return false;
        }
        return false;
    }

    /// <summary>
    /// 解析为 ulong 类型
    /// </summary>
    private static bool TryParseULong<T>( ReadOnlySpan<byte> value, out T result, bool truncateFraction = true ) {
        result = default;
        if ( AsciiNumberParser.TryParse( value, ulong.MaxValue, out ulong digits ) ) {
            result = GenericTypeConverter.FromULong<T>( digits );
            return true;
        }
        if ( value.IsEmpty )
            return false;
        ulong resultValue;
        if ( ulong.TryParse( value, IntegerStyle, InvariantCulture, out resultValue ) ) {
            result = GenericTypeConverter.FromULong<T>( resultValue );
            return true;
        }
        if ( Validation.IsHexPrefix( value ) ) {
            var hexSpan = value.Slice( 2 );
            if ( ulong.TryParse( hexSpan, HexStyle, InvariantCulture, out resultValue ) ) {
                result = GenericTypeConverter.FromULong<T>( resultValue );
                return true;
            }
        }
        if ( truncateFraction == false )
            return false;
        int dotIndex = value.IndexOf( Dot );
        if ( dotIndex >= 0 && value.Slice( dotIndex + 1 ).IndexOf( Dot ) >= 0 )
            return false;
        if ( dotIndex >= 0 ) {
            ReadOnlySpan<byte> integer = value.Slice( 0, dotIndex );
            if ( ulong.TryParse( integer, IntegerStyle, InvariantCulture, out resultValue ) ) {
                result = GenericTypeConverter.FromULong<T>( resultValue );
                return true;
            }
            return false;
        }
        return false;
    }

    /// <summary>
    /// 解析为 float 类型
    /// </summary>
    private static bool TryParseFloat<T>( ReadOnlySpan<byte> value, out T result ) {
        result = default;
        float resultValue;
        if ( float.TryParse( value, FloatStyle, InvariantCulture, out resultValue ) ) {
            result = GenericTypeConverter.FromFloat<T>( resultValue );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 double 类型
    /// </summary>
    private static bool TryParseDouble<T>( ReadOnlySpan<byte> value, out T result ) {
        result = default;
        double resultValue;
        if ( double.TryParse( value, FloatStyle, InvariantCulture, out resultValue ) ) {
            result = GenericTypeConverter.FromDouble<T>( resultValue );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 decimal 类型
    /// </summary>
    private static bool TryParseDecimal<T>( ReadOnlySpan<byte> value, out T result ) {
        result = default;
        decimal resultValue;
        if ( decimal.TryParse( value, DecimalStyle, InvariantCulture, out resultValue ) ) {
            result = GenericTypeConverter.FromDecimal<T>( resultValue );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 char 类型
    /// </summary>
    /// <typeparam name="T">目标类型</typeparam>
    /// <param name="value">UTF8字节输入</param>
    /// <param name="result">解析输出值</param>
    private static bool TryParseChar<T>( ReadOnlySpan<byte> value, out T result ) {
        result = default;
        if ( value.Length > 3 )
            return false;
        if ( value.Length == 1 ) {
            byte b = value[0];
            if ( b <= 0x7F ) {
                result = GenericTypeConverter.FromChar<T>( (char)b );
                return true;
            }
        }
        int maxCharCount = value.Length;
        Span<char> buffer = stackalloc char[maxCharCount];
        int written = System.Text.Encoding.UTF8.GetChars( value, buffer );
        ReadOnlySpan<char> charSpan = buffer.Slice( 0, written );
        if ( charSpan.Length != 1 )
            return false;
        result = GenericTypeConverter.FromChar<T>( charSpan[0] );
        return true;
    }

    /// <summary>
    /// 解析为 DateTime 类型
    /// </summary>
    public static bool TryParseDateTime<T>( ReadOnlySpan<byte> value, out T result ) {
        result = default;
        if ( typeof( T ) != typeof( DateTime ) && typeof( T ) != typeof( DateTime? ) )
            return false;
        if ( TryParseDateTimeCore<T>( value, out var date ) ) {
            result = GenericTypeConverter.FromDateTime<T>( TimeConvert.Normalize( date ) );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 DateTime 类型
    /// </summary>
    private static bool TryParseDateTimeCore<T>( ReadOnlySpan<byte> value, out DateTime result ) {
        result = default;
        if ( TryParseUnixTimestamp( value, out DateTime date ) ) {
            result = date;
            return true;
        }
        if ( DateTextParser.TryParseCompact( value, out result ) )
            return true;
        if ( DateTextParser.TryParseIso( value, out result ) )
            return true;
        int maxCharCount = value.Length;
        if ( maxCharCount > StackAllocThreshold )
            return false;
        Span<char> buffer = stackalloc char[maxCharCount];
        int written = System.Text.Encoding.UTF8.GetChars( value, buffer );
        ReadOnlySpan<char> charSpan = buffer.Slice( 0, written );
        if ( DateTime.TryParse( charSpan, InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out DateTime datetime ) ) {
            result = datetime;
            return true;
        }
        if ( DateTime.TryParseExact( charSpan, DatePatterns, InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out datetime ) ) {
            result = datetime;
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 Unix 时间戳
    /// </summary>
    private static bool TryParseUnixTimestamp( ReadOnlySpan<byte> value, out DateTime result ) {
        result = default;
        if ( value.Length < 10 )
            return false;
        for ( int i = 0; i < value.Length; i++ ) {
            byte b = value[i];
            if ( b < (byte)'0' || b > (byte)'9' )
                return false;
        }
        if ( long.TryParse( value, NumberStyles.None, InvariantCulture, out long num ) ) {
            if ( TimestampHelper.TryConvert( num, out var date ) ) {
                result = date;
                return true;
            }
        }
        return false;
    }

    /// <summary>
    /// 解析为 DateTimeOffset 类型
    /// </summary>
    public static bool TryParseDateTimeOffset<T>( ReadOnlySpan<byte> value, out T result ) {
        result = default;
        if ( typeof( T ) != typeof( DateTimeOffset ) && typeof( T ) != typeof( DateTimeOffset? ) )
            return false;
        if ( TryParseUnixTimestamp( value, out DateTime date ) ) {
            DateTimeOffset offset = new DateTimeOffset( TimeConvert.Normalize( date ) );
            result = GenericTypeConverter.FromDateTimeOffset<T>( offset );
            return true;
        }
        int maxCharCount = value.Length;
        if ( maxCharCount > StackAllocThreshold )
            return false;
        Span<char> buffer = stackalloc char[maxCharCount];
        int written = System.Text.Encoding.UTF8.GetChars( value, buffer );
        ReadOnlySpan<char> charSpan = buffer.Slice( 0, written );
        if ( DateTimeOffset.TryParse( charSpan, InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out DateTimeOffset dateTimeOffset ) ) {
            result = GenericTypeConverter.FromDateTimeOffset<T>( TimeConvert.Normalize( dateTimeOffset ) );
            return true;
        }
        if ( DateTimeOffset.TryParseExact( charSpan, DatePatterns, InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out dateTimeOffset ) ) {
            result = GenericTypeConverter.FromDateTimeOffset<T>( TimeConvert.Normalize( dateTimeOffset ) );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 DateOnly 类型
    /// </summary>
    public static bool TryParseDateOnly<T>( ReadOnlySpan<byte> value, out T result ) {
        result = default;
        if ( typeof( T ) != typeof( DateOnly ) && typeof( T ) != typeof( DateOnly? ) )
            return false;
        int maxCharCount = value.Length;
        if ( maxCharCount > StackAllocThreshold )
            return false;
        Span<char> buffer = stackalloc char[maxCharCount];
        int written = System.Text.Encoding.UTF8.GetChars( value, buffer );
        ReadOnlySpan<char> charSpan = buffer.Slice( 0, written );
        if ( DateOnly.TryParse( charSpan, InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out DateOnly dateOnly ) ) {
            result = GenericTypeConverter.FromDateOnly<T>( dateOnly );
            return true;
        }
        if ( DateOnly.TryParseExact( charSpan, DatePatterns, InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out dateOnly ) ) {
            result = GenericTypeConverter.FromDateOnly<T>( dateOnly );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 TimeOnly 类型
    /// </summary>
    public static bool TryParseTimeOnly<T>( ReadOnlySpan<byte> value, out T result ) {
        result = default;
        if ( typeof( T ) != typeof( TimeOnly ) && typeof( T ) != typeof( TimeOnly? ) )
            return false;
        int maxCharCount = value.Length;
        if ( maxCharCount > StackAllocThreshold )
            return false;
        Span<char> buffer = stackalloc char[maxCharCount];
        int written = System.Text.Encoding.UTF8.GetChars( value, buffer );
        ReadOnlySpan<char> charSpan = buffer.Slice( 0, written );
        if ( TimeOnly.TryParse( charSpan, InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out TimeOnly timeOnly ) ) {
            result = GenericTypeConverter.FromTimeOnly<T>( timeOnly );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 TimeSpan 类型
    /// </summary>
    private static bool TryParseTimeSpan<T>( ReadOnlySpan<byte> value, out T result ) {
        result = default;
        if ( TimeSpanParser.TryParse( value, out var timeSpan ) ) {
            result = GenericTypeConverter.FromTimeSpan<T>( timeSpan );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 Guid 类型
    /// </summary>
    public static bool TryParseGuid<T>( ReadOnlySpan<byte> input, out T result ) {
        result = default;
        if ( typeof( T ) != typeof( Guid ) && typeof( T ) != typeof( Guid? ) )
            return false;
        Guid guid;
        if ( Guid.TryParse( input, out guid ) ) {
            result = GenericTypeConverter.FromGuid<T>( guid );
            return true;
        }
        if ( input.Length < 2 || Validation.IsHexPrefix( input ) == false )
            return false;
        ReadOnlySpan<byte> hex = input.Slice( 2 );
        if ( hex.Length != 32 )
            return false;
        int maxCharCount = hex.Length;
        Span<char> buffer = stackalloc char[maxCharCount];
        int written = System.Text.Encoding.UTF8.GetChars( hex, buffer );
        ReadOnlySpan<char> charSpan = buffer.Slice( 0, written );
        if ( Guid.TryParseExact( charSpan, "N", out guid ) ) {
            result = GenericTypeConverter.FromGuid<T>( guid );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为枚举类型
    /// </summary>
    private static bool TryParseEnum<T>( ReadOnlySpan<byte> value, out T result ) {
        result = default;
        if ( EnumParser.TryParse( value, out T enumResult ) ) {
            result = enumResult;
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 string 类型
    /// </summary>
    public static bool TryParseString<T>( ReadOnlySpan<byte> value, out T result ) {
        result = default;
        if ( typeof( T ) != typeof( string ) )
            return false;
        int maxCharCount = value.Length;
        if ( maxCharCount <= StackAllocThreshold ) {
            Span<char> charBuffer = stackalloc char[maxCharCount];
            int written = System.Text.Encoding.UTF8.GetChars( value, charBuffer );
            ReadOnlySpan<char> charSpan = charBuffer.Slice( 0, written );
            result = GenericTypeConverter.FromString<T>( charSpan.ToString() );
            return true;
        }
        char[] poolBuffer = ArrayPool<char>.Shared.Rent( maxCharCount );
        try {
            Span<char> charBuffer = poolBuffer.AsSpan();
            int written = System.Text.Encoding.UTF8.GetChars( value, charBuffer );
            ReadOnlySpan<char> charSpan = charBuffer.Slice( 0, written );
            result = GenericTypeConverter.FromString<T>( charSpan.ToString() );
            return true;
        }
        finally {
            ArrayPool<char>.Shared.Return( poolBuffer );
        }
    }

    /// <summary>
    /// 解析为 object 类型
    /// </summary>
    public static bool TryParseObject<T>( ReadOnlySpan<byte> value, out T result ) {
        result = default;
        if ( typeof( T ) != typeof( object ) )
            return false;
        object obj;
        if ( TryParseBool( value, out bool boolValue ) ) {
            obj = boolValue;
            result = (T)obj;
            return true;
        }
        if ( TryParseInt( value, out int intValue, false ) ) {
            obj = intValue;
            result = (T)obj;
            return true;
        }
        if ( TryParseLong( value, out long longValue, false ) ) {
            obj = longValue;
            result = (T)obj;
            return true;
        }
        if ( TryParseDouble( value, out double doubleValue ) ) {
            obj = doubleValue;
            result = (T)obj;
            return true;
        }
        if ( TryParseGuid( value, out Guid guidValue ) ) {
            obj = guidValue;
            result = (T)obj;
            return true;
        }
        if ( TryParseDateTime( value, out DateTime dateTimeValue ) ) {
            obj = dateTimeValue;
            result = (T)obj;
            return true;
        }
        if ( TryParseDecimal( value, out decimal decimalValue ) ) {
            obj = decimalValue;
            result = (T)obj;
            return true;
        }
        if ( TryParseDateTimeOffset( value, out DateTimeOffset dateTimeOffsetValue ) ) {
            obj = dateTimeOffsetValue;
            result = (T)obj;
            return true;
        }
        if ( TryParseByte( value, out byte byteValue, false ) ) {
            obj = byteValue;
            result = (T)obj;
            return true;
        }
        if ( TryParseShort( value, out short shortValue, false ) ) {
            obj = shortValue;
            result = (T)obj;
            return true;
        }
        if ( TryParseFloat( value, out float floatValue ) ) {
            obj = floatValue;
            result = (T)obj;
            return true;
        }
        if ( TryParseDateOnly( value, out DateOnly dateOnlyValue ) ) {
            obj = dateOnlyValue;
            result = (T)obj;
            return true;
        }
        if ( TryParseTimeOnly( value, out TimeOnly timeOnlyValue ) ) {
            obj = timeOnlyValue;
            result = (T)obj;
            return true;
        }
        if ( TryParseTimeSpan( value, out TimeSpan timeSpanValue ) ) {
            obj = timeSpanValue;
            result = (T)obj;
            return true;
        }
        if ( TryParseUShort( value, out ushort ushortValue, false ) ) {
            obj = ushortValue;
            result = (T)obj;
            return true;
        }
        if ( TryParseSByte( value, out sbyte sbyteValue, false ) ) {
            obj = sbyteValue;
            result = (T)obj;
            return true;
        }
        if ( TryParseUInt( value, out uint uintValue, false ) ) {
            obj = uintValue;
            result = (T)obj;
            return true;
        }
        if ( TryParseULong( value, out ulong ulongValue, false ) ) {
            obj = ulongValue;
            result = (T)obj;
            return true;
        }
        if ( TryParseString( value, out string stringValue ) ) {
            obj = stringValue;
            result = (T)obj;
            return true;
        }
        return false;
    }
}