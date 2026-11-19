namespace SafeConverter;

/// <summary>
/// 字符 Span 解析器
/// </summary>
public static class CharSpanParser {
    /// <summary>
    /// 十进制数字解析样式
    /// </summary>
    private const NumberStyles IntegerStyle = NumberStyles.Integer | NumberStyles.AllowThousands;
    /// <summary>
    /// 十六进制数字解析样式
    /// </summary>
    private const NumberStyles HexStyle = NumberStyles.HexNumber;
    /// <summary>
    /// 浮点数解析样式
    /// </summary>
    private const NumberStyles FloatStyle = NumberStyles.Float | NumberStyles.AllowThousands;
    /// <summary>
    /// decimal解析样式
    /// </summary>
    private const NumberStyles DecimalStyle = NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign | NumberStyles.AllowThousands;
    /// <summary>
    /// 固定不变区域文化
    /// </summary>
    private static readonly CultureInfo InvariantCulture = CultureInfo.InvariantCulture;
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
    public static bool TryParse<T>( ReadOnlySpan<char> input, out T result ) {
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
    public static bool TryParse<T>( ReadOnlySpan<char> input, bool isClean, out T result ) {
        if ( isClean )
            input = SpanCleaner.Clean( input );
        if( input.IsEmpty ) {
            result = default;
            return false;
        }
        if( typeof( T ) == typeof( string ) ) {
            result = GenericTypeConverter.FromString<T>( new string( input ) );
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
    /// 解析字符片段为 bool 类型
    /// </summary>
    private static bool TryParseBool<T>( ReadOnlySpan<char> value, out T result ) {
        result = default;
        if ( value.IsEmpty )
            return false;
        if ( value.Length == 1 ) {
            if ( value[0] == '1' ) {
                result = GenericTypeConverter.FromBool<T>( true );
                return true;
            }
            if ( value[0] == '0' ) {
                result = GenericTypeConverter.FromBool<T>( false );
                return true;
            }
            return false;
        }
        if ( value.Length == 2 ) {
            if ( ( value[0] | 0x20 ) == 'n' && ( value[1] | 0x20 ) == 'o' ) {
                result = GenericTypeConverter.FromBool<T>( false );
                return true;
            }
            return false;
        }
        if ( value.Length == 3 ) {
            if ( ( value[0] | 0x20 ) == 'y' && ( value[1] | 0x20 ) == 'e' && ( value[2] | 0x20 ) == 's' ) {
                result = GenericTypeConverter.FromBool<T>( true );
                return true;
            }
            return false;
        }
        if ( value.Length == 4 ) {
            if ( ( value[0] | 0x20 ) == 't' && ( value[1] | 0x20 ) == 'r'
                && ( value[2] | 0x20 ) == 'u' && ( value[3] | 0x20 ) == 'e' ) {
                result = GenericTypeConverter.FromBool<T>( true );
                return true;
            }
            return false;
        }
        if ( value.Length == 5 ) {
            if ( ( value[0] | 0x20 ) == 'f' && ( value[1] | 0x20 ) == 'a' && ( value[2] | 0x20 ) == 'l'
                && ( value[3] | 0x20 ) == 's' && ( value[4] | 0x20 ) == 'e' ) {
                result = GenericTypeConverter.FromBool<T>( false );
                return true;
            }
            return false;
        }
        return false;
    }

    /// <summary>
    /// 解析为 sbyte 类型
    /// </summary>
    private static bool TryParseSByte<T>( ReadOnlySpan<char> value, out T result, bool truncateFraction = true ) {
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
    private static bool TryParseSByteCore( ReadOnlySpan<char> value, out sbyte result, bool truncateFraction = true ) {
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
        if( AsciiNumberParser.TryGetIntegerPart( value, out ReadOnlySpan<char> sbyteInteger ) == false )
            return false;
        return sbyte.TryParse( sbyteInteger, IntegerStyle, InvariantCulture, out result );
    }

    /// <summary>
    /// 解析为 byte 类型
    /// </summary>
    private static bool TryParseByte<T>( ReadOnlySpan<char> value, out T result, bool truncateFraction = true ) {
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
    private static bool TryParseByteCore( ReadOnlySpan<char> value, out byte result, bool truncateFraction = true ) {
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
        if( Validation.IsHexPrefix( value ) ) {
            var hexSpan = value.Slice( 2 );
            return byte.TryParse( hexSpan, HexStyle, InvariantCulture, out result );
        }
        if( byte.TryParse( value, IntegerStyle, InvariantCulture, out result ) )
            return true;
        if( truncateFraction == false )
            return false;
        if( AsciiNumberParser.TryGetIntegerPart( value, out ReadOnlySpan<char> byteInteger ) == false )
            return false;
        return byte.TryParse( byteInteger, IntegerStyle, InvariantCulture, out result );
    }

    /// <summary>
    /// 解析为 short 类型
    /// </summary>
    private static bool TryParseShort<T>( ReadOnlySpan<char> value, out T result, bool truncateFraction = true ) {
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
    private static bool TryParseShortCore( ReadOnlySpan<char> value, out short result, bool truncateFraction = true ) {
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
        if( Validation.IsHexPrefix( value ) ) {
            var hexSpan = value.Slice( 2 );
            return short.TryParse( hexSpan, HexStyle, InvariantCulture, out result );
        }
        if( short.TryParse( value, IntegerStyle, InvariantCulture, out result ) )
            return true;
        if( truncateFraction == false )
            return false;
        if( AsciiNumberParser.TryGetIntegerPart( value, out ReadOnlySpan<char> shortInteger ) == false )
            return false;
        return short.TryParse( shortInteger, IntegerStyle, InvariantCulture, out result );
    }

    /// <summary>
    /// 解析为 ushort 类型
    /// </summary>
    private static bool TryParseUShort<T>( ReadOnlySpan<char> value, out T result, bool truncateFraction = true ) {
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
    private static bool TryParseUShortCore( ReadOnlySpan<char> value, out ushort result, bool truncateFraction = true ) {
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
        if( Validation.IsHexPrefix( value ) ) {
            var hexSpan = value.Slice( 2 );
            return ushort.TryParse( hexSpan, HexStyle, InvariantCulture, out result );
        }
        if( ushort.TryParse( value, IntegerStyle, InvariantCulture, out result ) )
            return true;
        if( truncateFraction == false )
            return false;
        if( AsciiNumberParser.TryGetIntegerPart( value, out ReadOnlySpan<char> ushortInteger ) == false )
            return false;
        return ushort.TryParse( ushortInteger, IntegerStyle, InvariantCulture, out result );
    }

    /// <summary>
    /// 解析为 int,自动清理输入
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">解析结果</param>
    internal static bool TryParseInt32( ReadOnlySpan<char> input, out int result ) {
        result = default;
        if ( input.IsEmpty )
            return false;
        return TryParseInt32( SpanCleaner.Clean( input ), out result, true );
    }

    /// <summary>
    /// 解析为 int 类型
    /// </summary>
    private static bool TryParseInt<T>( ReadOnlySpan<char> value, out T result, bool truncateFraction = true ) {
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
    private static bool TryParseInt32( ReadOnlySpan<char> value, out int result, bool truncateFraction = true ) {
        IntParseStatus status = AsciiNumberParser.TryParseInt32( value, truncateFraction, out result );
        if( status == IntParseStatus.Success )
            return true;
        if( status == IntParseStatus.Overflow || status == IntParseStatus.Invalid )
            return false;
        if( status == IntParseStatus.Grouped ) {
            status = AsciiNumberParser.TryParseInt32Grouped( value, truncateFraction, out result );
            if( status == IntParseStatus.Success )
                return true;
            if( status == IntParseStatus.Overflow )
                return false;
        }
        if( Validation.IsHexPrefix( value ) ) {
            var hexSpan = value.Slice( 2 );
            return int.TryParse( hexSpan, HexStyle, InvariantCulture, out result );
        }
        if( int.TryParse( value, IntegerStyle, InvariantCulture, out result ) )
            return true;
        if( truncateFraction == false )
            return false;
        if( AsciiNumberParser.TryGetIntegerPart( value, out ReadOnlySpan<char> intInteger ) == false )
            return false;
        return int.TryParse( intInteger, IntegerStyle, InvariantCulture, out result );
    }

    /// <summary>
    /// 解析为 uint 类型
    /// </summary>
    private static bool TryParseUInt<T>( ReadOnlySpan<char> value, out T result, bool truncateFraction = true ) {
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
    private static bool TryParseUIntCore( ReadOnlySpan<char> value, out uint result, bool truncateFraction = true ) {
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
        if( AsciiNumberParser.TryGetIntegerPart( value, out ReadOnlySpan<char> uintInteger ) == false )
            return false;
        return uint.TryParse( uintInteger, IntegerStyle, InvariantCulture, out result );
    }

    /// <summary>
    /// 解析为 long 类型
    /// </summary>
    private static bool TryParseLong<T>( ReadOnlySpan<char> value, out T result, bool truncateFraction = true ) {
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
    private static bool TryParseInt64( ReadOnlySpan<char> value, out long result, bool truncateFraction = true ) {
        IntParseStatus status = AsciiNumberParser.TryParseInt64( value, truncateFraction, out result );
        if( status == IntParseStatus.Success )
            return true;
        if( status == IntParseStatus.Overflow || status == IntParseStatus.Invalid )
            return false;
        if( status == IntParseStatus.Grouped ) {
            status = AsciiNumberParser.TryParseInt64Grouped( value, truncateFraction, out result );
            if( status == IntParseStatus.Success )
                return true;
            if( status == IntParseStatus.Overflow )
                return false;
        }
        if( Validation.IsHexPrefix( value ) ) {
            var hexSpan = value.Slice( 2 );
            return long.TryParse( hexSpan, HexStyle, InvariantCulture, out result );
        }
        if( long.TryParse( value, IntegerStyle, InvariantCulture, out result ) )
            return true;
        if( truncateFraction == false )
            return false;
        if( AsciiNumberParser.TryGetIntegerPart( value, out ReadOnlySpan<char> longInteger ) == false )
            return false;
        return long.TryParse( longInteger, IntegerStyle, InvariantCulture, out result );
    }

    /// <summary>
    /// 解析为 ulong 类型
    /// </summary>
    private static bool TryParseULong<T>( ReadOnlySpan<char> value, out T result, bool truncateFraction = true ) {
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
    private static bool TryParseULongCore( ReadOnlySpan<char> value, out ulong result, bool truncateFraction = true ) {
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
        if( AsciiNumberParser.TryGetIntegerPart( value, out ReadOnlySpan<char> ulongInteger ) == false )
            return false;
        return ulong.TryParse( ulongInteger, IntegerStyle, InvariantCulture, out result );
    }

    /// <summary>
    /// 解析为 float 类型
    /// </summary>
    private static bool TryParseFloat<T>( ReadOnlySpan<char> value, out T result ) {
        result = default;
        if ( AsciiNumberParser.TryParseFloatSimple( value, out float resultValue )
            || float.TryParse( value, FloatStyle, InvariantCulture, out resultValue ) ) {
            result = GenericTypeConverter.FromFloat<T>( resultValue );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 double 类型
    /// </summary>
    private static bool TryParseDouble<T>( ReadOnlySpan<char> value, out T result ) {
        result = default;
        if ( AsciiNumberParser.TryParseDoubleSimple( value, out double resultValue )
            || double.TryParse( value, FloatStyle, InvariantCulture, out resultValue ) ) {
            result = GenericTypeConverter.FromDouble<T>( resultValue );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析 decimal
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">解析结果</param>
    internal static bool TryParseDecimal( string input, out decimal result ) {
        result = 0m;
        if ( string.IsNullOrEmpty( input ) )
            return false;
        return TryParseDecimalCore( SpanCleaner.Clean( input.AsSpan() ), out result );
    }

    /// <summary>
    /// 解析 decimal
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">解析结果</param>
    internal static bool TryParseDecimal( ReadOnlySpan<char> input, out decimal result ) {
        result = 0m;
        if ( input.IsEmpty )
            return false;
        input = SpanCleaner.Clean( input );
        return TryParseDecimalCore( input, out result );
    }

    /// <summary>
    /// 解析为 decimal 类型
    /// </summary>
    private static bool TryParseDecimal<T>( ReadOnlySpan<char> value, out T result ) {
        result = default;
        if ( TryParseDecimalCore( value, out decimal resultValue ) ) {
            result = GenericTypeConverter.FromDecimal<T>( resultValue );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析 decimal 核心
    /// </summary>
    private static bool TryParseDecimalCore( ReadOnlySpan<char> value, out decimal result ) {
        DecimalParseStatus status = AsciiNumberParser.TryParseDecimalSimple( value, out result );
        if ( status == DecimalParseStatus.Success )
            return true;
        if ( status == DecimalParseStatus.Invalid )
            return false;
        return decimal.TryParse( value, DecimalStyle, InvariantCulture, out result );
    }

    /// <summary>
    /// 解析为 char 类型
    /// </summary>
    private static bool TryParseChar<T>( ReadOnlySpan<char> value, out T result ) {
        result = default;
        if ( value.Length != 1 )
            return false;
        result = GenericTypeConverter.FromChar<T>( value[0] );
        return true;
    }

    /// <summary>
    /// 解析为 DateTime 类型
    /// </summary>
    private static bool TryParseDateTime<T>( ReadOnlySpan<char> value, out T result ) {
        result = default;
        if ( TryParseDateTimeCore( value, out var date ) ) {
            result = GenericTypeConverter.FromDateTime<T>( TimeConvert.Normalize( date ) );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 DateTime 类型核心
    /// </summary>
    private static bool TryParseDateTimeCore( ReadOnlySpan<char> value, out DateTime result ) {
        result = default;
        if ( TryParseUnixTimestamp( value, out DateTime date ) ) {
            result = date;
            return true;
        }
        bool isCompact = value.Length == 8 || value.Length == 14;
        if ( isCompact && DateTextParser.TryParseCompact( value, out result ) )
            return true;
        if ( DateTextParser.TryParseIso( value, out result ) )
            return true;
        if ( DateTextParser.IsIsoDateTimeStructure( value ) )
            return false;
        if ( DateTextParser.TryParseIsoDate( value, out result ) )
            return true;
        if ( DateTextParser.IsIsoDateStructure( value ) )
            return false;
        if ( isCompact && DateTime.TryParseExact( value, DatePatterns, InvariantCulture, DateTimeStyles.None, out DateTime datetime ) ) {
            result = datetime;
            return true;
        }
        if ( DateTime.TryParse( value, InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out datetime ) ) {
            result = datetime;
            return true;
        }
        if ( isCompact )
            return false;
        if ( DateTime.TryParseExact( value, DatePatterns, InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out datetime ) ) {
            result = datetime;
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 Unix 时间戳
    /// </summary>
    private static bool TryParseUnixTimestamp( ReadOnlySpan<char> value, out DateTime result ) {
        result = default;
        if( value.Length < 10 )
            return false;
        if( value.Length > 13 && value[0] != '0' )
            return false;
        ulong timestamp = 0;
        for( int i = 0; i < value.Length; i++ ) {
            uint digit = (uint)( value[i] - '0' );
            if( digit > 9 )
                return false;
            if( timestamp > (ulong)long.MaxValue / 10 )
                return false;
            timestamp = timestamp * 10 + digit;
        }
        if( timestamp > long.MaxValue )
            return false;
        if( TimestampHelper.TryConvert( (long)timestamp, out var date ) ) {
            result = date;
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 DateTimeOffset 类型
    /// </summary>
    private static bool TryParseDateTimeOffset<T>( ReadOnlySpan<char> value, out T result ) {
        result = default;
        if ( TryParseDateTimeOffsetCore( value, out DateTimeOffset dateTimeOffset ) ) {
            result = GenericTypeConverter.FromDateTimeOffset<T>( dateTimeOffset );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 DateTimeOffset 类型核心
    /// </summary>
    private static bool TryParseDateTimeOffsetCore( ReadOnlySpan<char> value, out DateTimeOffset result ) {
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
        if ( DateTimeOffset.TryParse( value, InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out DateTimeOffset dateTimeOffset ) ) {
            result = TimeConvert.Normalize( dateTimeOffset );
            return true;
        }
        if ( DateTimeOffset.TryParseExact( value, DatePatterns, InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out dateTimeOffset ) ) {
            result = TimeConvert.Normalize( dateTimeOffset );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 DateOnly 类型
    /// </summary>
    private static bool TryParseDateOnly<T>( ReadOnlySpan<char> value, out T result ) {
        result = default;
        if ( TryParseDateOnlyCore( value, out DateOnly dateOnly ) ) {
            result = GenericTypeConverter.FromDateOnly<T>( dateOnly );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 DateOnly 类型核心
    /// </summary>
    private static bool TryParseDateOnlyCore( ReadOnlySpan<char> value, out DateOnly result ) {
        result = default;
        int length = value.Length;
        if ( ( length == 8 || length == 14 ) && DateTextParser.TryParseCompactDateOnly( value, out result ) )
            return true;
        if ( DateTextParser.TryParseIsoDateOnly( value, out result ) )
            return true;
        if ( DateTextParser.IsIsoDateStructure( value ) )
            return false;
        if ( length == 19 ) {
            if ( ( value[10] | 0x20 ) == 't' && DateTextParser.TryParseIso( value, out DateTime dateTime ) ) {
                result = DateOnly.FromDateTime( dateTime );
                return true;
            }
            if ( DateTextParser.IsIsoDateTimeStructure( value ) )
                return false;
        }
        if ( DateOnly.TryParse( value, InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out DateOnly dateOnly ) ) {
            result = dateOnly;
            return true;
        }
        if ( DateOnly.TryParseExact( value, DatePatterns, InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out dateOnly ) ) {
            result = dateOnly;
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 TimeOnly 类型
    /// </summary>
    private static bool TryParseTimeOnly<T>( ReadOnlySpan<char> value, out T result ) {
        result = default;
        if ( TryParseTimeOnlyCore( value, out TimeOnly timeOnly ) ) {
            result = GenericTypeConverter.FromTimeOnly<T>( timeOnly );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 TimeOnly 类型核心
    /// </summary>
    private static bool TryParseTimeOnlyCore( ReadOnlySpan<char> value, out TimeOnly result ) {
        result = default;
        int length = value.Length;
        if ( length == 19 && ( value[10] | 0x20 ) == 't' && DateTextParser.TryParseIso( value, out DateTime dateTime ) ) {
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
        if ( TimeOnly.TryParse( value, InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out timeOnly ) ) {
            result = timeOnly;
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 TimeSpan 类型
    /// </summary>
    private static bool TryParseTimeSpan<T>( ReadOnlySpan<char> value, out T result ) {
        result = default;
        if ( TimeSpanParser.TryParse( value, out var timeSpan ) ) {
            result = GenericTypeConverter.FromTimeSpan<T>( timeSpan );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析 Guid
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">解析结果</param>
    internal static bool TryParseGuid( string input, out Guid result ) {
        result = default;
        if ( string.IsNullOrEmpty( input ) )
            return false;
        return GuidTextParser.TryParse( SpanCleaner.Clean( input.AsSpan() ), out result );
    }

    /// <summary>
    /// 解析 Guid
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">解析结果</param>
    internal static bool TryParseGuid( ReadOnlySpan<char> input, out Guid result ) {
        result = default;
        if ( input.IsEmpty )
            return false;
        return GuidTextParser.TryParse( SpanCleaner.Clean( input ), out result );
    }

    /// <summary>
    /// 解析为可空 Guid
    /// </summary>
    /// <param name="input">输入值</param>
    internal static Guid? ParseGuidOrNull( string input ) {
        return TryParseGuid( input, out Guid result ) ? result : null;
    }

    /// <summary>
    /// 解析为可空 Guid
    /// </summary>
    /// <param name="input">输入值</param>
    internal static Guid? ParseGuidOrNull( ReadOnlySpan<char> input ) {
        return TryParseGuid( input, out Guid result ) ? result : null;
    }

    /// <summary>
    /// 解析为 Guid 类型
    /// </summary>
    private static bool TryParseGuid<T>( ReadOnlySpan<char> input, out T result ) {
        result = default;
        if ( GuidTextParser.TryParse( input, out Guid guid ) ) {
            result = GenericTypeConverter.FromGuid<T>( guid );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为枚举类型
    /// </summary>
    private static bool TryParseEnum<T>( ReadOnlySpan<char> value, out T result ) {
        result = default;
        if ( EnumParser.TryParse( value, false, out T enumResult ) ) {
            result = enumResult;
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析 UTF-8 文本为 byte[]
    /// </summary>
    private static bool TryParseByteArray<T>( ReadOnlySpan<char> value, out T result ) {
        int byteCount = GetUtf8ByteCount( value, out bool hasSurrogate );
        byte[] bytes = GC.AllocateUninitializedArray<byte>( byteCount );
        if ( hasSurrogate ) {
            OperationStatus status = Utf8.FromUtf16( value, bytes, out _, out int written, true, true );
            if ( status != OperationStatus.Done || written != byteCount )
                bytes = Encoding.UTF8.GetBytes( value.ToString() );
        }
        else
            Encoding.UTF8.GetBytes( value, bytes );
        result = GenericTypeConverter.FromByteArray<T>( bytes );
        return true;
    }

    /// <summary>
    /// 计算 UTF-8 字节数并标记是否含代理项
    /// </summary>
    private static int GetUtf8ByteCount( ReadOnlySpan<char> value, out bool hasSurrogate ) {
        int byteCount = 0;
        hasSurrogate = false;
        for ( int i = 0; i < value.Length; i++ ) {
            char c = value[i];
            if ( c <= 0x7F )
                byteCount += 1;
            else if ( c <= 0x7FF )
                byteCount += 2;
            else if ( char.IsHighSurrogate( c ) && i + 1 < value.Length && char.IsLowSurrogate( value[i + 1] ) ) {
                byteCount += 4;
                hasSurrogate = true;
                i++;
            }
            else {
                byteCount += 3;
                if ( char.IsSurrogate( c ) )
                    hasSurrogate = true;
            }
        }
        return byteCount;
    }

    /// <summary>
    /// 解析为 object 类型
    /// </summary>
    public static bool TryParseObject<T>( ReadOnlySpan<char> value, out T result ) {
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
    private static bool TryParseObjectCore( ReadOnlySpan<char> value, out object result ) {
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
            result = value.ToString();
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
        if ( ( isDurationShape || value.IndexOf( ':' ) >= 0 )
            && TryParseTimeSpan( value, out TimeSpan timeSpanValue ) ) {
            result = timeSpanValue;
            return true;
        }
        result = value.ToString();
        return true;
    }

    /// <summary>
    /// 是否为 object 推断的数值起始字符
    /// </summary>
    private static bool IsObjectNumberStart( char value ) {
        return ( value >= '0' && value <= '9' )
            || value == '+' || value == '-'
            || value == '.' || value == ','
            || char.IsWhiteSpace( value );
    }

    /// <summary>
    /// 是否存在小数点或指数标记(十六进制除外)
    /// </summary>
    private static bool HasFractionOrExponent( ReadOnlySpan<char> value ) {
        if ( Validation.IsHexPrefix( value ) )
            return false;
        return value.IndexOfAny( '.', 'e', 'E' ) >= 0;
    }

    /// <summary>
    /// 是否可能为浮点数,用于跳过日期/时长等明显非数值形状的 BCL 浮点尝试
    /// </summary>
    private static bool CouldBeDouble( ReadOnlySpan<char> value ) {
        if ( IsSpecialDoubleWord( value ) )
            return true;
        int start = 0;
        int end = value.Length;
        while ( start < end && char.IsWhiteSpace( value[start] ) )
            start++;
        while ( end > start && char.IsWhiteSpace( value[end - 1] ) )
            end--;
        if ( start == end )
            return false;
        bool hasDigit = false;
        for ( int i = start; i < end; i++ ) {
            char c = value[i];
            if ( c >= '0' && c <= '9' ) {
                hasDigit = true;
                continue;
            }
            if ( c == '.' || c == ',' || c == 'e' || c == 'E' )
                continue;
            if ( c == '+' || c == '-' ) {
                if ( i == start || value[i - 1] == 'e' || value[i - 1] == 'E' )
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
    private static bool IsSpecialDoubleWord( ReadOnlySpan<char> value ) {
        if ( !value.IsEmpty && ( value[0] == '+' || value[0] == '-' ) )
            value = value.Slice( 1 );
        if ( value.Length == 3 ) {
            return ( value[0] | 0x20 ) == 'n'
                && ( value[1] | 0x20 ) == 'a'
                && ( value[2] | 0x20 ) == 'n';
        }
        if ( value.Length == 8 ) {
            return ( value[0] | 0x20 ) == 'i'
                && ( value[1] | 0x20 ) == 'n'
                && ( value[2] | 0x20 ) == 'f'
                && ( value[3] | 0x20 ) == 'i'
                && ( value[4] | 0x20 ) == 'n'
                && ( value[5] | 0x20 ) == 'i'
                && ( value[6] | 0x20 ) == 't'
                && ( value[7] | 0x20 ) == 'y';
        }
        return false;
    }

    /// <summary>
    /// 是否为 Guid 的可能形状
    /// </summary>
    private static bool IsGuidShape( ReadOnlySpan<char> value ) {
        int length = value.Length;
        if ( length == 32 || length == 36 || length == 38 )
            return true;
        if ( length == 34 && Validation.IsHexPrefix( value ) )
            return true;
        char first = value[0];
        if ( first == '{' || first == '(' )
            return true;
        return char.IsWhiteSpace( first ) || char.IsWhiteSpace( value[length - 1] );
    }

    /// <summary>
    /// 是否包含 ASCII 数字
    /// </summary>
    private static bool ContainsDigit( ReadOnlySpan<char> value ) {
        for ( int i = 0; i < value.Length; i++ ) {
            char c = value[i];
            if ( c >= '0' && c <= '9' )
                return true;
        }
        return false;
    }

    /// <summary>
    /// 是否为 d/h/m/s 单位组成的纯时长形状
    /// </summary>
    private static bool IsDurationShape( ReadOnlySpan<char> value ) {
        bool hasDigit = false;
        bool hasUnit = false;
        for ( int i = 0; i < value.Length; i++ ) {
            char c = value[i];
            if ( c >= '0' && c <= '9' ) {
                hasDigit = true;
                continue;
            }
            if ( c == '.' || c == '+' || c == '-' || c == ',' || char.IsWhiteSpace( c ) )
                continue;
            char lower = (char)( c | 0x20 );
            if ( lower == 'd' || lower == 'h' || lower == 'm' || lower == 's' ) {
                hasUnit = true;
                continue;
            }
            return false;
        }
        return hasDigit && hasUnit;
    }
}