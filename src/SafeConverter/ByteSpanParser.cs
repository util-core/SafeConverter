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
        if( typeof( T ) == typeof( object ) ) {
            bool success = TryParseObjectCore( input, out object obj );
            result = GenericTypeConverter.To<object, T>( obj );
            return success;
        }
        if( typeof( T ) == typeof( byte[] ) )
            return TryParseByteArray( input, out result );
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
        if ( TryParseSByteCore( value, out sbyte resultValue, truncateFraction ) ) {
            result = GenericTypeConverter.FromSByte<T>( resultValue );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 sbyte 类型核心
    /// </summary>
    private static bool TryParseSByteCore( ReadOnlySpan<byte> value, out sbyte result, bool truncateFraction = true ) {
        IntParseStatus status = AsciiNumberParser.TryParseSByte( value, truncateFraction, out result );
        if( status == IntParseStatus.Success )
            return true;
        if( status == IntParseStatus.Overflow || status == IntParseStatus.Invalid )
            return false;
        if( status == IntParseStatus.Grouped ) {
            status = AsciiNumberParser.TryParseSByteGrouped( value, truncateFraction, out result );
            if( status == IntParseStatus.Success )
                return true;
            if( status == IntParseStatus.Overflow )
                return false;
        }
        if( Validation.IsHexPrefix( value ) ) {
            var hexSpan = value.Slice( 2 );
            return sbyte.TryParse( hexSpan, HexStyle, InvariantCulture, out result );
        }
        if( sbyte.TryParse( value, IntegerStyle, InvariantCulture, out result ) )
            return true;
        if( truncateFraction == false )
            return false;
        if( AsciiNumberParser.TryGetIntegerPart( value, out ReadOnlySpan<byte> sbyteInteger ) == false )
            return false;
        return sbyte.TryParse( sbyteInteger, IntegerStyle, InvariantCulture, out result );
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
        if ( TryParseUIntCore( value, out uint resultValue, truncateFraction ) ) {
            result = GenericTypeConverter.FromUInt<T>( resultValue );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 uint 类型核心
    /// </summary>
    private static bool TryParseUIntCore( ReadOnlySpan<byte> value, out uint result, bool truncateFraction = true ) {
        IntParseStatus status = AsciiNumberParser.TryParseUInt32( value, truncateFraction, out result );
        if( status == IntParseStatus.Success )
            return true;
        if( status == IntParseStatus.Overflow || status == IntParseStatus.Invalid )
            return false;
        if( status == IntParseStatus.Grouped ) {
            status = AsciiNumberParser.TryParseUInt32Grouped( value, truncateFraction, out result );
            if( status == IntParseStatus.Success )
                return true;
            if( status == IntParseStatus.Overflow )
                return false;
        }
        if( Validation.IsHexPrefix( value ) ) {
            var hexSpan = value.Slice( 2 );
            return uint.TryParse( hexSpan, HexStyle, InvariantCulture, out result );
        }
        if( uint.TryParse( value, IntegerStyle, InvariantCulture, out result ) )
            return true;
        if( truncateFraction == false )
            return false;
        if( AsciiNumberParser.TryGetIntegerPart( value, out ReadOnlySpan<byte> uintInteger ) == false )
            return false;
        return uint.TryParse( uintInteger, IntegerStyle, InvariantCulture, out result );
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
        if ( TryParseULongCore( value, out ulong resultValue, truncateFraction ) ) {
            result = GenericTypeConverter.FromULong<T>( resultValue );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 ulong 类型核心
    /// </summary>
    private static bool TryParseULongCore( ReadOnlySpan<byte> value, out ulong result, bool truncateFraction = true ) {
        IntParseStatus status = AsciiNumberParser.TryParseUInt64( value, truncateFraction, out result );
        if( status == IntParseStatus.Success )
            return true;
        if( status == IntParseStatus.Overflow || status == IntParseStatus.Invalid )
            return false;
        if( status == IntParseStatus.Grouped ) {
            status = AsciiNumberParser.TryParseUInt64Grouped( value, truncateFraction, out result );
            if( status == IntParseStatus.Success )
                return true;
            if( status == IntParseStatus.Overflow )
                return false;
        }
        if( Validation.IsHexPrefix( value ) ) {
            var hexSpan = value.Slice( 2 );
            return ulong.TryParse( hexSpan, HexStyle, InvariantCulture, out result );
        }
        if( ulong.TryParse( value, IntegerStyle, InvariantCulture, out result ) )
            return true;
        if( truncateFraction == false )
            return false;
        if( AsciiNumberParser.TryGetIntegerPart( value, out ReadOnlySpan<byte> ulongInteger ) == false )
            return false;
        return ulong.TryParse( ulongInteger, IntegerStyle, InvariantCulture, out result );
    }

    /// <summary>
    /// 解析为 float 类型
    /// </summary>
    private static bool TryParseFloat<T>( ReadOnlySpan<byte> value, out T result ) {
        result = default;
        float resultValue;
        if ( AsciiNumberParser.TryParseFloatSimple( value, out resultValue )
            || float.TryParse( value, FloatStyle, InvariantCulture, out resultValue ) ) {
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
        if ( value.Length == 1 ) {
            byte b = value[0];
            if ( b <= 0x7F ) {
                result = GenericTypeConverter.FromChar<T>( (char)b );
                return true;
            }
            return TryParseCharFallback( value, out result );
        }
        if ( value.Length == 2 ) {
            byte b0 = value[0];
            if ( b0 <= 0x7F )
                return false;
            if ( b0 >= 0xC2 && b0 <= 0xDF && ( value[1] & 0xC0 ) == 0x80 ) {
                result = GenericTypeConverter.FromChar<T>( (char)( ( ( b0 & 0x1F ) << 6 ) | ( value[1] & 0x3F ) ) );
                return true;
            }
            return TryParseCharFallback( value, out result );
        }
        if ( value.Length == 3 ) {
            byte b0 = value[0];
            if ( b0 <= 0x7F )
                return false;
            if ( b0 >= 0xE0 && b0 <= 0xEF ) {
                byte b1 = value[1];
                byte b2 = value[2];
                bool validSecond = b0 == 0xE0
                    ? b1 >= 0xA0 && b1 <= 0xBF
                    : b0 == 0xED
                        ? b1 >= 0x80 && b1 <= 0x9F
                        : ( b1 & 0xC0 ) == 0x80;
                if ( validSecond && ( b2 & 0xC0 ) == 0x80 ) {
                    result = GenericTypeConverter.FromChar<T>( (char)( ( ( b0 & 0x0F ) << 12 ) | ( ( b1 & 0x3F ) << 6 ) | ( b2 & 0x3F ) ) );
                    return true;
                }
            }
            return TryParseCharFallback( value, out result );
        }
        return false;
    }

    /// <summary>
    /// 解析非法或截断 UTF-8 为单个替换字符
    /// </summary>
    private static bool TryParseCharFallback<T>( ReadOnlySpan<byte> value, out T result ) {
        result = default;
        Span<char> buffer = stackalloc char[value.Length];
        int written = Encoding.UTF8.GetChars( value, buffer );
        if ( written != 1 )
            return false;
        result = GenericTypeConverter.FromChar<T>( buffer[0] );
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
    /// 解析为 DateTimeOffset 类型核心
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
    /// 解析为 DateOnly 类型核心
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
        int written = Encoding.UTF8.GetChars( value, buffer );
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
    /// 解析为 TimeOnly 类型核心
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
        byte[] bytes = GC.AllocateUninitializedArray<byte>( value.Length );
        value.CopyTo( bytes );
        result = GenericTypeConverter.FromByteArray<T>( bytes );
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
        bool success = TryParseObjectCore( value, out object obj );
        result = GenericTypeConverter.To<object, T>( obj );
        return success;
    }

    /// <summary>
    /// 解析为 object 类型核心
    /// </summary>
    private static bool TryParseObjectCore( ReadOnlySpan<byte> value, out object result ) {
        result = null;
        if ( value.IsEmpty ) {
            result = string.Empty;
            return true;
        }
        if ( TryParseBool( value, out bool boolValue ) ) {
            result = boolValue;
            return true;
        }
        if ( IsObjectNumberStart( value[0] ) ) {
            if ( TryParseInt32( value, out int intValue, false ) ) {
                result = intValue;
                return true;
            }
            if ( HasFractionOrExponent( value ) == false ) {
                if ( TryParseInt64( value, out long longValue, false ) ) {
                    result = longValue;
                    return true;
                }
                if ( TryParseULongCore( value, out ulong ulongValue, false ) ) {
                    result = ulongValue;
                    return true;
                }
            }
            if ( CouldBeDouble( value ) && TryParseDouble( value, out double doubleValue ) ) {
                result = doubleValue;
                return true;
            }
        }
        else if ( IsSpecialDoubleWord( value ) && TryParseDouble( value, out double specialValue ) ) {
            result = specialValue;
            return true;
        }
        if ( IsGuidShape( value ) && GuidTextParser.TryParse( value, out Guid guidValue ) ) {
            result = guidValue;
            return true;
        }
        if ( ContainsDigit( value ) == false ) {
            result = Encoding.UTF8.GetString( value );
            return true;
        }
        bool isDurationShape = IsDurationShape( value );
        if ( isDurationShape && TryParseTimeSpan( value, out TimeSpan durationValue ) ) {
            result = durationValue;
            return true;
        }
        if ( TryParseDateTime( value, out DateTime dateTimeValue ) ) {
            result = dateTimeValue;
            return true;
        }
        if ( TryParseDateTimeOffset( value, out DateTimeOffset dateTimeOffsetValue ) ) {
            result = dateTimeOffsetValue;
            return true;
        }
        if ( ( isDurationShape || value.IndexOf( (byte)':' ) >= 0 )
            && TryParseTimeSpan( value, out TimeSpan timeSpanValue ) ) {
            result = timeSpanValue;
            return true;
        }
        result = Encoding.UTF8.GetString( value );
        return true;
    }

    /// <summary>
    /// 是否为 object 推断的数值起始字符
    /// </summary>
    private static bool IsObjectNumberStart( byte value ) {
        return ( value >= (byte)'0' && value <= (byte)'9' )
            || value == (byte)'+' || value == (byte)'-'
            || value == (byte)'.' || value == (byte)','
            || IsAsciiWhiteSpace( value );
    }

    /// <summary>
    /// 是否 ASCII 空白
    /// </summary>
    private static bool IsAsciiWhiteSpace( byte value ) {
        return value == (byte)' ' || value == (byte)'\t' || value == (byte)'\n'
            || value == (byte)'\r' || value == (byte)'\f' || value == (byte)'\v';
    }

    /// <summary>
    /// 是否存在小数点或指数标记(十六进制除外)
    /// </summary>
    private static bool HasFractionOrExponent( ReadOnlySpan<byte> value ) {
        if ( Validation.IsHexPrefix( value ) )
            return false;
        return value.IndexOfAny( (byte)'.', (byte)'e', (byte)'E' ) >= 0;
    }

    /// <summary>
    /// 是否可能为浮点数,用于跳过日期/时长等明显非数值形状的 BCL 浮点尝试
    /// </summary>
    private static bool CouldBeDouble( ReadOnlySpan<byte> value ) {
        if ( IsSpecialDoubleWord( value ) )
            return true;
        int start = 0;
        int end = value.Length;
        while ( start < end && IsAsciiWhiteSpace( value[start] ) )
            start++;
        while ( end > start && IsAsciiWhiteSpace( value[end - 1] ) )
            end--;
        if ( start == end )
            return false;
        bool hasDigit = false;
        for ( int i = start; i < end; i++ ) {
            byte c = value[i];
            if ( c >= (byte)'0' && c <= (byte)'9' ) {
                hasDigit = true;
                continue;
            }
            if ( c == (byte)'.' || c == (byte)',' || c == (byte)'e' || c == (byte)'E' )
                continue;
            if ( c == (byte)'+' || c == (byte)'-' ) {
                if ( i == start || value[i - 1] == (byte)'e' || value[i - 1] == (byte)'E' )
                    continue;
                return false;
            }
            return false;
        }
        return hasDigit;
    }

    /// <summary>
    /// 是否为 NaN 或 Infinity(BCL 忽略大小写)
    /// </summary>
    private static bool IsSpecialDoubleWord( ReadOnlySpan<byte> value ) {
        if ( !value.IsEmpty && ( value[0] == (byte)'+' || value[0] == (byte)'-' ) )
            value = value.Slice( 1 );
        if ( value.Length == 3 ) {
            return ToLower( value[0] ) == (byte)'n'
                && ToLower( value[1] ) == (byte)'a'
                && ToLower( value[2] ) == (byte)'n';
        }
        if ( value.Length == 8 ) {
            return ToLower( value[0] ) == (byte)'i'
                && ToLower( value[1] ) == (byte)'n'
                && ToLower( value[2] ) == (byte)'f'
                && ToLower( value[3] ) == (byte)'i'
                && ToLower( value[4] ) == (byte)'n'
                && ToLower( value[5] ) == (byte)'i'
                && ToLower( value[6] ) == (byte)'t'
                && ToLower( value[7] ) == (byte)'y';
        }
        return false;
    }

    /// <summary>
    /// 是否为 Guid 的可能形状
    /// </summary>
    private static bool IsGuidShape( ReadOnlySpan<byte> value ) {
        int length = value.Length;
        if ( length == 32 || length == 36 || length == 38 )
            return true;
        if ( length == 34 && Validation.IsHexPrefix( value ) )
            return true;
        byte first = value[0];
        if ( first == (byte)'{' || first == (byte)'(' )
            return true;
        return IsAsciiWhiteSpace( first ) || IsAsciiWhiteSpace( value[length - 1] );
    }

    /// <summary>
    /// 是否包含 ASCII 数字
    /// </summary>
    private static bool ContainsDigit( ReadOnlySpan<byte> value ) {
        for ( int i = 0; i < value.Length; i++ ) {
            byte c = value[i];
            if ( c >= (byte)'0' && c <= (byte)'9' )
                return true;
        }
        return false;
    }

    /// <summary>
    /// 是否为 d/h/m/s 单位组成的纯时长形状
    /// </summary>
    private static bool IsDurationShape( ReadOnlySpan<byte> value ) {
        bool hasDigit = false;
        bool hasUnit = false;
        for ( int i = 0; i < value.Length; i++ ) {
            byte c = value[i];
            if ( c >= (byte)'0' && c <= (byte)'9' ) {
                hasDigit = true;
                continue;
            }
            if ( c == (byte)'.' || c == (byte)'+' || c == (byte)'-' || c == (byte)','
                || IsAsciiWhiteSpace( c ) )
                continue;
            byte lower = ToLower( c );
            if ( lower == (byte)'d' || lower == (byte)'h' || lower == (byte)'m' || lower == (byte)'s' ) {
                hasUnit = true;
                continue;
            }
            return false;
        }
        return hasDigit && hasUnit;
    }
}