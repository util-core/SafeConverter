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
    /// 常见日期时间模式列表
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
    /// <param name="isClean">是否清理</param>
    /// <param name="result">解析结果</param>
    [EnumParse]
    public static bool TryParse<T>( ReadOnlySpan<byte> input, bool isClean, out T result ) {
        if ( isClean )
            input = SpanCleaner.Clean( input );
        if( input.IsEmpty ) {
            result = default;
            return false;
        }
        if( typeof( T ) == typeof( string ) ) {
            result = GenericTypeConverter.FromString<T>( Encoding.UTF8.GetString( input ) );
            return true;
        }
        if( typeof( T ) == typeof( object ) )
            return TryParseObject( input, out result );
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
        if( typeof( T ) == typeof( decimal ) || typeof( T ) == typeof( decimal? ) )
            return TryParseDecimal( input, out result );
        if ( TypeMeta<T>.IsEnum )
            return TryParseEnum( input, out result );
        if ( typeof( T ) == typeof( DateTimeOffset ) || typeof( T ) == typeof( DateTimeOffset? ) )
            return TryParseDateTimeOffset( input, out result );
        if ( typeof( T ) == typeof( DateOnly ) || typeof( T ) == typeof( DateOnly? ) )
            return TryParseDateOnly( input, out result );
        if ( typeof( T ) == typeof( TimeOnly ) || typeof( T ) == typeof( TimeOnly? ) )
            return TryParseTimeOnly( input, out result );
        if ( typeof( T ) == typeof( TimeSpan ) || typeof( T ) == typeof( TimeSpan? ) )
            return TryParseTimeSpan( input, out result );
        if ( typeof( T ) == typeof( short ) || typeof( T ) == typeof( short? ) )
            return TryParseShort( input, out result );
        if ( typeof( T ) == typeof( ushort ) || typeof( T ) == typeof( ushort? ) )
            return TryParseUShort( input, out result );
        if ( typeof( T ) == typeof( byte ) || typeof( T ) == typeof( byte? ) )
            return TryParseByte( input, out result );
        if ( typeof( T ) == typeof( sbyte ) || typeof( T ) == typeof( sbyte? ) )
            return TryParseSByte( input, out result );
        if ( typeof( T ) == typeof( uint ) || typeof( T ) == typeof( uint? ) )
            return TryParseUInt( input, out result );
        if ( typeof( T ) == typeof( ulong ) || typeof( T ) == typeof( ulong? ) )
            return TryParseULong( input, out result );
        if ( typeof( T ) == typeof( float ) || typeof( T ) == typeof( float? ) )
            return TryParseFloat( input, out result );
        if ( typeof( T ) == typeof( char ) || typeof( T ) == typeof( char? ) )
            return TryParseChar( input, out result );
        if( typeof( T ) == typeof( byte[] ) )
            return TryParseByteArray( input, out result );
        result = default;
        return false;
    }

    /// <summary>
    /// 解析utf8字节片段为 bool 类型
    /// </summary>
    public static bool TryParseBool<T>( ReadOnlySpan<byte> value, out T result ) {
        result = default;
        if ( typeof( T ) != typeof( bool ) && typeof( T ) != typeof( bool? ) )
            return false;
        if ( value.IsEmpty )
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
        if ( AsciiNumberParser.TryGetIntegerPart( value, out ReadOnlySpan<byte> integer ) == false )
            return false;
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
        if ( TryParseByteCore( value, out byte resultValue, truncateFraction ) ) {
            result = GenericTypeConverter.FromByte<T>( resultValue );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 byte 类型核心
    /// </summary>
    private static bool TryParseByteCore( ReadOnlySpan<byte> value, out byte result, bool truncateFraction = true ) {
        IntParseStatus status = AsciiNumberParser.TryParseByte( value, truncateFraction, out result );
        if( status == IntParseStatus.Success )
            return true;
        if( status == IntParseStatus.Overflow || status == IntParseStatus.Invalid )
            return false;
        if( status == IntParseStatus.Grouped ) {
            status = AsciiNumberParser.TryParseByteGrouped( value, truncateFraction, out result );
            if( status == IntParseStatus.Success )
                return true;
            if( status == IntParseStatus.Overflow )
                return false;
        }
        if ( Validation.IsHexPrefix( value ) ) {
            var hexSpan = value.Slice( 2 );
            return byte.TryParse( hexSpan, HexStyle, InvariantCulture, out result );
        }
        if ( byte.TryParse( value, IntegerStyle, InvariantCulture, out result ) )
            return true;
        if ( truncateFraction == false )
            return false;
        if ( AsciiNumberParser.TryGetIntegerPart( value, out ReadOnlySpan<byte> byteInteger ) == false )
            return false;
        return byte.TryParse( byteInteger, IntegerStyle, InvariantCulture, out result );
    }

    /// <summary>
    /// 解析为 short 类型
    /// </summary>
    private static bool TryParseShort<T>( ReadOnlySpan<byte> value, out T result, bool truncateFraction = true ) {
        result = default;
        if ( TryParseShortCore( value, out short resultValue, truncateFraction ) ) {
            result = GenericTypeConverter.FromShort<T>( resultValue );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 short 类型核心
    /// </summary>
    private static bool TryParseShortCore( ReadOnlySpan<byte> value, out short result, bool truncateFraction = true ) {
        IntParseStatus status = AsciiNumberParser.TryParseInt16( value, truncateFraction, out result );
        if( status == IntParseStatus.Success )
            return true;
        if( status == IntParseStatus.Overflow || status == IntParseStatus.Invalid )
            return false;
        if( status == IntParseStatus.Grouped ) {
            status = AsciiNumberParser.TryParseInt16Grouped( value, truncateFraction, out result );
            if( status == IntParseStatus.Success )
                return true;
            if( status == IntParseStatus.Overflow )
                return false;
        }
        if ( Validation.IsHexPrefix( value ) ) {
            var hexSpan = value.Slice( 2 );
            return short.TryParse( hexSpan, HexStyle, InvariantCulture, out result );
        }
        if ( short.TryParse( value, IntegerStyle, InvariantCulture, out result ) )
            return true;
        if ( truncateFraction == false )
            return false;
        if ( AsciiNumberParser.TryGetIntegerPart( value, out ReadOnlySpan<byte> shortInteger ) == false )
            return false;
        return short.TryParse( shortInteger, IntegerStyle, InvariantCulture, out result );
    }

    /// <summary>
    /// 解析为 ushort 类型
    /// </summary>
    private static bool TryParseUShort<T>( ReadOnlySpan<byte> value, out T result, bool truncateFraction = true ) {
        result = default;
        if ( TryParseUShortCore( value, out ushort resultValue, truncateFraction ) ) {
            result = GenericTypeConverter.FromUShort<T>( resultValue );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 ushort 类型核心
    /// </summary>
    private static bool TryParseUShortCore( ReadOnlySpan<byte> value, out ushort result, bool truncateFraction = true ) {
        IntParseStatus status = AsciiNumberParser.TryParseUInt16( value, truncateFraction, out result );
        if( status == IntParseStatus.Success )
            return true;
        if( status == IntParseStatus.Overflow || status == IntParseStatus.Invalid )
            return false;
        if( status == IntParseStatus.Grouped ) {
            status = AsciiNumberParser.TryParseUInt16Grouped( value, truncateFraction, out result );
            if( status == IntParseStatus.Success )
                return true;
            if( status == IntParseStatus.Overflow )
                return false;
        }
        if ( Validation.IsHexPrefix( value ) ) {
            var hexSpan = value.Slice( 2 );
            return ushort.TryParse( hexSpan, HexStyle, InvariantCulture, out result );
        }
        if ( ushort.TryParse( value, IntegerStyle, InvariantCulture, out result ) )
            return true;
        if ( truncateFraction == false )
            return false;
        if ( AsciiNumberParser.TryGetIntegerPart( value, out ReadOnlySpan<byte> ushortInteger ) == false )
            return false;
        return ushort.TryParse( ushortInteger, IntegerStyle, InvariantCulture, out result );
    }

    /// <summary>
    /// 解析为 int 类型
    /// </summary>
    private static bool TryParseInt<T>( ReadOnlySpan<byte> value, out T result, bool truncateFraction = true ) {
        result = default;
        if ( TryParseInt32( value, out int resultValue, truncateFraction ) ) {
            result = GenericTypeConverter.FromInt<T>( resultValue );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 int 类型核心
    /// </summary>
    private static bool TryParseInt32( ReadOnlySpan<byte> value, out int result, bool truncateFraction = true ) {
        IntParseStatus status = AsciiNumberParser.TryParseInt32( value, truncateFraction, out result );
        if ( status == IntParseStatus.Success )
            return true;
        if ( status == IntParseStatus.Overflow || status == IntParseStatus.Invalid )
            return false;
        if ( status == IntParseStatus.Grouped ) {
            status = AsciiNumberParser.TryParseInt32Grouped( value, truncateFraction, out result );
            if ( status == IntParseStatus.Success )
                return true;
            if ( status == IntParseStatus.Overflow )
                return false;
        }
        if ( Validation.IsHexPrefix( value ) ) {
            var hexSpan = value.Slice( 2 );
            return int.TryParse( hexSpan, HexStyle, InvariantCulture, out result );
        }
        if ( int.TryParse( value, IntegerStyle, InvariantCulture, out result ) )
            return true;
        if ( truncateFraction == false )
            return false;
        if ( AsciiNumberParser.TryGetIntegerPart( value, out ReadOnlySpan<byte> intInteger ) == false )
            return false;
        return int.TryParse( intInteger, IntegerStyle, InvariantCulture, out result );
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
        if ( AsciiNumberParser.TryGetIntegerPart( value, out ReadOnlySpan<byte> uintInteger ) == false )
            return false;
        if ( uint.TryParse( uintInteger, IntegerStyle, InvariantCulture, out resultValue ) ) {
            result = GenericTypeConverter.FromUInt<T>( resultValue );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 long 类型
    /// </summary>
    private static bool TryParseLong<T>( ReadOnlySpan<byte> value, out T result, bool truncateFraction = true ) {
        result = default;
        if ( TryParseInt64( value, out long resultValue, truncateFraction ) ) {
            result = GenericTypeConverter.FromLong<T>( resultValue );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 long 类型核心
    /// </summary>
    private static bool TryParseInt64( ReadOnlySpan<byte> value, out long result, bool truncateFraction = true ) {
        IntParseStatus status = AsciiNumberParser.TryParseInt64( value, truncateFraction, out result );
        if ( status == IntParseStatus.Success )
            return true;
        if ( status == IntParseStatus.Overflow || status == IntParseStatus.Invalid )
            return false;
        if ( status == IntParseStatus.Grouped ) {
            status = AsciiNumberParser.TryParseInt64Grouped( value, truncateFraction, out result );
            if ( status == IntParseStatus.Success )
                return true;
            if ( status == IntParseStatus.Overflow )
                return false;
        }
        if ( Validation.IsHexPrefix( value ) ) {
            var hexSpan = value.Slice( 2 );
            return long.TryParse( hexSpan, HexStyle, InvariantCulture, out result );
        }
        if ( long.TryParse( value, IntegerStyle, InvariantCulture, out result ) )
            return true;
        if ( truncateFraction == false )
            return false;
        if ( AsciiNumberParser.TryGetIntegerPart( value, out ReadOnlySpan<byte> longInteger ) == false )
            return false;
        return long.TryParse( longInteger, IntegerStyle, InvariantCulture, out result );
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
        if ( AsciiNumberParser.TryGetIntegerPart( value, out ReadOnlySpan<byte> ulongInteger ) == false )
            return false;
        if ( ulong.TryParse( ulongInteger, IntegerStyle, InvariantCulture, out resultValue ) ) {
            result = GenericTypeConverter.FromULong<T>( resultValue );
            return true;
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
        if ( AsciiNumberParser.TryParseDoubleSimple( value, out double resultValue )
            || double.TryParse( value, FloatStyle, InvariantCulture, out resultValue ) ) {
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
        DecimalParseStatus status = AsciiNumberParser.TryParseDecimalSimple( value, out decimal resultValue );
        if ( status == DecimalParseStatus.Success ) {
            result = GenericTypeConverter.FromDecimal<T>( resultValue );
            return true;
        }
        if ( status == DecimalParseStatus.Invalid )
            return false;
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
        if ( TryParseDateTimeCore( value, out var date ) ) {
            result = GenericTypeConverter.FromDateTime<T>( TimeConvert.Normalize( date ) );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 DateTime 类型
    /// </summary>
    private static bool TryParseDateTimeCore( ReadOnlySpan<byte> value, out DateTime result ) {
        result = default;
        if ( TryParseUnixTimestamp( value, out DateTime date ) ) {
            result = date;
            return true;
        }
        if ( DateTextParser.TryParseCompact( value, out result ) )
            return true;
        if ( DateTextParser.TryParseIso( value, out result ) )
            return true;
        if ( DateTextParser.IsIsoDateTimeStructure( value ) )
            return false;
        if ( DateTextParser.TryParseIsoDate( value, out result ) )
            return true;
        if ( DateTextParser.IsIsoDateStructure( value ) )
            return false;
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
        if ( value.Length > 13 && value[0] != (byte)'0' )
            return false;
        ulong timestamp = 0;
        for ( int i = 0; i < value.Length; i++ ) {
            uint digit = (uint)( value[i] - (byte)'0' );
            if ( digit > 9 )
                return false;
            if ( timestamp > (ulong)long.MaxValue / 10 )
                return false;
            timestamp = timestamp * 10 + digit;
        }
        if ( timestamp > long.MaxValue )
            return false;
        if ( TimestampHelper.TryConvert( (long)timestamp, out var date ) ) {
            result = date;
            return true;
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
        if ( TryParseDateTimeOffsetCore( value, out DateTimeOffset dateTimeOffset ) ) {
            result = GenericTypeConverter.FromDateTimeOffset<T>( dateTimeOffset );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 DateTimeOffset 类型核心逻辑
    /// </summary>
    private static bool TryParseDateTimeOffsetCore( ReadOnlySpan<byte> value, out DateTimeOffset result ) {
        result = default;
        if ( TryParseUnixTimestamp( value, out DateTime date ) ) {
            result = new DateTimeOffset( TimeConvert.Normalize( date ) );
            return true;
        }
        bool isCompact = value.Length == 8 || value.Length == 14;
        if ( isCompact && DateTextParser.TryParseCompact( value, out date ) )
            return TimeConvert.TryNormalizeLocal( date, out result );
        if ( DateTextParser.TryParseIsoOffset( value, out date, out TimeSpan offset ) )
            return TimeConvert.TryNormalizeOffset( date, offset, out result );
        if ( DateTextParser.IsIsoOffsetStructure( value ) )
            return false;
        if ( DateTextParser.TryParseIso( value, out date ) )
            return TimeConvert.TryNormalizeLocal( date, out result );
        if ( DateTextParser.IsIsoDateTimeStructure( value ) )
            return false;
        if ( DateTextParser.TryParseIsoDate( value, out date ) )
            return TimeConvert.TryNormalizeLocal( date, out result );
        if ( DateTextParser.IsIsoDateStructure( value ) )
            return false;
        int maxCharCount = value.Length;
        if ( maxCharCount > StackAllocThreshold )
            return false;
        Span<char> buffer = stackalloc char[maxCharCount];
        int written = System.Text.Encoding.UTF8.GetChars( value, buffer );
        ReadOnlySpan<char> charSpan = buffer.Slice( 0, written );
        if ( DateTimeOffset.TryParse( charSpan, InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out DateTimeOffset dateTimeOffset ) ) {
            result = TimeConvert.Normalize( dateTimeOffset );
            return true;
        }
        if ( DateTimeOffset.TryParseExact( charSpan, DatePatterns, InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out dateTimeOffset ) ) {
            result = TimeConvert.Normalize( dateTimeOffset );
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
        if ( TryParseDateOnlyCore( value, out DateOnly dateOnly ) ) {
            result = GenericTypeConverter.FromDateOnly<T>( dateOnly );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 DateOnly 类型核心逻辑
    /// </summary>
    private static bool TryParseDateOnlyCore( ReadOnlySpan<byte> value, out DateOnly result ) {
        result = default;
        int length = value.Length;
        if ( ( length == 8 || length == 14 ) && DateTextParser.TryParseCompactDateOnly( value, out result ) )
            return true;
        if ( DateTextParser.TryParseIsoDateOnly( value, out result ) )
            return true;
        if ( DateTextParser.IsIsoDateStructure( value ) )
            return false;
        if ( length == 19 ) {
            if ( ( value[10] | 0x20 ) == (byte)'t' && DateTextParser.TryParseIso( value, out DateTime dateTime ) ) {
                result = DateOnly.FromDateTime( dateTime );
                return true;
            }
            if ( DateTextParser.IsIsoDateTimeStructure( value ) )
                return false;
        }
        int maxCharCount = value.Length;
        if ( maxCharCount > StackAllocThreshold )
            return false;
        Span<char> buffer = stackalloc char[maxCharCount];
        int written = System.Text.Encoding.UTF8.GetChars( value, buffer );
        ReadOnlySpan<char> charSpan = buffer.Slice( 0, written );
        if ( DateOnly.TryParse( charSpan, InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out DateOnly dateOnly ) ) {
            result = dateOnly;
            return true;
        }
        if ( DateOnly.TryParseExact( charSpan, DatePatterns, InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out dateOnly ) ) {
            result = dateOnly;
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
        if ( TryParseTimeOnlyCore( value, out TimeOnly timeOnly ) ) {
            result = GenericTypeConverter.FromTimeOnly<T>( timeOnly );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 TimeOnly 类型核心逻辑
    /// </summary>
    private static bool TryParseTimeOnlyCore( ReadOnlySpan<byte> value, out TimeOnly result ) {
        result = default;
        int length = value.Length;
        if ( length == 19 && ( value[10] | 0x20 ) == (byte)'t' && DateTextParser.TryParseIso( value, out DateTime dateTime ) ) {
            result = TimeOnly.FromDateTime( dateTime );
            return true;
        }
        if ( length == 19 && DateTextParser.IsIsoDateTimeStructure( value ) )
            return false;
        TimeParseStatus status = TimeTextParser.TryParse( value, out TimeOnly timeOnly );
        if ( status == TimeParseStatus.Success ) {
            result = timeOnly;
            return true;
        }
        if ( status == TimeParseStatus.Invalid )
            return false;
        int maxCharCount = value.Length;
        if ( maxCharCount > StackAllocThreshold )
            return false;
        Span<char> buffer = stackalloc char[maxCharCount];
        int written = Encoding.UTF8.GetChars( value, buffer );
        ReadOnlySpan<char> charSpan = buffer.Slice( 0, written );
        if ( TimeOnly.TryParse( charSpan, InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out timeOnly ) ) {
            result = timeOnly;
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
        if ( GuidTextParser.TryParse( input, out Guid guid ) ) {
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
        if ( EnumParser.TryParse( value, false, out T enumResult ) ) {
            result = enumResult;
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析 UTF-8 字节为 byte[]
    /// </summary>
    private static bool TryParseByteArray<T>( ReadOnlySpan<byte> value, out T result ) {
        result = GenericTypeConverter.FromByteArray<T>( value.ToArray() );
        return true;
    }

    /// <summary>
    /// 解析为 string 类型
    /// </summary>
    public static bool TryParseString<T>( ReadOnlySpan<byte> value, out T result ) {
        result = default;
        if ( typeof( T ) != typeof( string ) )
            return false;
        result = GenericTypeConverter.FromString<T>( Encoding.UTF8.GetString( value ) );
        return true;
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
        if ( TryParseDateTimeOffset( value, out DateTimeOffset dateTimeOffsetValue ) ) {
            obj = dateTimeOffsetValue;
            result = (T)obj;
            return true;
        }
        if ( TryParseTimeSpan( value, out TimeSpan timeSpanValue ) ) {
            obj = timeSpanValue;
            result = (T)obj;
            return true;
        }
        result = (T)(object)System.Text.Encoding.UTF8.GetString( value );
        return true;
    }
}