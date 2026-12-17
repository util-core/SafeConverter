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
            bool success = ObjectTextParser.TryParseObject( input, out object obj );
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
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    public static bool TryParseBool( ReadOnlySpan<char> value, out bool result ) {
        return NumberTextParser.TryParseBool( value, out result );
    }

    /// <summary>
    /// 解析为 bool 类型
    /// </summary>
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private static bool TryParseBool<T>( ReadOnlySpan<char> value, out T result ) {
        result = default;
        if( NumberTextParser.TryParseBool( value, out bool parsed ) ) {
            result = GenericTypeConverter.FromBool<T>( parsed );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 sbyte 类型
    /// </summary>
    public static bool TryParseSByte( ReadOnlySpan<char> value, out sbyte result ) {
        result = default;
        if ( TryParseSByteCore( value, out sbyte resultValue, true ) ) {
            result = resultValue;
            return true;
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
        if( AsciiNumberParser.TryGetIntegerPart( value, out ReadOnlySpan<char> sbyteInteger ) == false )
            return false;
        return sbyte.TryParse( sbyteInteger, IntegerStyle, InvariantCulture, out result );
    }

    /// <summary>
    /// 解析为 byte 类型
    /// </summary>
    public static bool TryParseByte( ReadOnlySpan<char> value, out byte result ) {
        result = default;
        if ( TryParseByteCore( value, out byte resultValue, true ) ) {
            result = resultValue;
            return true;
        }
        return false;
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
        if( AsciiNumberParser.TryGetIntegerPart( value, out ReadOnlySpan<char> byteInteger ) == false )
            return false;
        return byte.TryParse( byteInteger, IntegerStyle, InvariantCulture, out result );
    }

    /// <summary>
    /// 解析为 short 类型
    /// </summary>
    public static bool TryParseInt16( ReadOnlySpan<char> value, out short result ) {
        result = default;
        if ( TryParseShortCore( value, out short resultValue, true ) ) {
            result = resultValue;
            return true;
        }
        return false;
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
        if( AsciiNumberParser.TryGetIntegerPart( value, out ReadOnlySpan<char> shortInteger ) == false )
            return false;
        return short.TryParse( shortInteger, IntegerStyle, InvariantCulture, out result );
    }

    /// <summary>
    /// 解析为 ushort 类型
    /// </summary>
    public static bool TryParseUInt16( ReadOnlySpan<char> value, out ushort result ) {
        result = default;
        if ( TryParseUShortCore( value, out ushort resultValue, true ) ) {
            result = resultValue;
            return true;
        }
        return false;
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
        if( AsciiNumberParser.TryGetIntegerPart( value, out ReadOnlySpan<char> ushortInteger ) == false )
            return false;
        return ushort.TryParse( ushortInteger, IntegerStyle, InvariantCulture, out result );
    }

    /// <summary>
    /// 解析为 int 类型
    /// </summary>
    public static bool TryParseInt32( ReadOnlySpan<char> value, out int result ) {
        result = default;
        if ( TryParseInt32Core( value, out int resultValue, true ) ) {
            result = resultValue;
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 int 类型
    /// </summary>
    private static bool TryParseInt<T>( ReadOnlySpan<char> value, out T result, bool truncateFraction = true ) {
        result = default;
        if ( TryParseInt32Core( value, out int resultValue, truncateFraction ) ) {
            result = GenericTypeConverter.FromInt<T>( resultValue );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 int 类型核心
    /// </summary>
    private static bool TryParseInt32Core( ReadOnlySpan<char> value, out int result, bool truncateFraction = true ) {
        return NumberTextParser.TryParseInt32( value, truncateFraction, out result );
    }

    /// <summary>
    /// 解析为 uint 类型
    /// </summary>
    public static bool TryParseUInt32( ReadOnlySpan<char> value, out uint result ) {
        result = default;
        if ( TryParseUIntCore( value, out uint resultValue, true ) ) {
            result = resultValue;
            return true;
        }
        return false;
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
        if( AsciiNumberParser.TryGetIntegerPart( value, out ReadOnlySpan<char> uintInteger ) == false )
            return false;
        return uint.TryParse( uintInteger, IntegerStyle, InvariantCulture, out result );
    }

    /// <summary>
    /// 解析为 long 类型
    /// </summary>
    public static bool TryParseInt64( ReadOnlySpan<char> value, out long result ) {
        result = default;
        if ( TryParseInt64Core( value, out long resultValue, true ) ) {
            result = resultValue;
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 long 类型
    /// </summary>
    private static bool TryParseLong<T>( ReadOnlySpan<char> value, out T result, bool truncateFraction = true ) {
        result = default;
        if ( TryParseInt64Core( value, out long resultValue, truncateFraction ) ) {
            result = GenericTypeConverter.FromLong<T>( resultValue );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 long 类型核心
    /// </summary>
    private static bool TryParseInt64Core( ReadOnlySpan<char> value, out long result, bool truncateFraction = true ) {
        return NumberTextParser.TryParseInt64( value, truncateFraction, out result );
    }

    /// <summary>
    /// 解析为 ulong 类型
    /// </summary>
    public static bool TryParseUInt64( ReadOnlySpan<char> value, out ulong result ) {
        result = default;
        if ( TryParseULongCore( value, out ulong resultValue, true ) ) {
            result = resultValue;
            return true;
        }
        return false;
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
        return NumberTextParser.TryParseUInt64( value, truncateFraction, out result );
    }

    /// <summary>
    /// 解析为 float 类型
    /// </summary>
    public static bool TryParseSingle( ReadOnlySpan<char> value, out float result ) {
        result = default;
        if ( AsciiNumberParser.TryParseFloatSimple( value, out float resultValue ) ) {
            result = resultValue;
            return true;
        }
        if ( NumberTextParser.CanUseFloatFallback( value ) == false )
            return false;
        if ( float.TryParse( value, FloatStyle, InvariantCulture, out resultValue ) ) {
            result = resultValue;
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 float 类型
    /// </summary>
    private static bool TryParseFloat<T>( ReadOnlySpan<char> value, out T result ) {
        result = default;
        if ( TryParseSingle( value, out float resultValue ) ) {
            result = GenericTypeConverter.FromFloat<T>( resultValue );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 double 类型
    /// </summary>
    public static bool TryParseDouble( ReadOnlySpan<char> value, out double result ) {
        result = default;
        if( NumberTextParser.TryParseDouble( value, out double resultValue ) ) {
            result = resultValue;
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 double 类型
    /// </summary>
    private static bool TryParseDouble<T>( ReadOnlySpan<char> value, out T result ) {
        result = default;
        if( TryParseDouble( value, out double resultValue ) ) {
            result = GenericTypeConverter.FromDouble<T>( resultValue );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 decimal 类型
    /// </summary>
    public static bool TryParseDecimal( ReadOnlySpan<char> value, out decimal result ) {
        result = default;
        if ( TryParseDecimalCore( value, out decimal resultValue ) ) {
            result = resultValue;
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 decimal 类型
    /// </summary>
    private static bool TryParseDecimal<T>( ReadOnlySpan<char> value, out T result ) {
        result = default;
        if ( TryParseDecimal( value, out decimal resultValue ) ) {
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
    public static bool TryParseChar( ReadOnlySpan<char> value, out char result ) {
        result = default;
        if ( value.Length != 1 )
            return false;
        result = value[0];
        return true;
    }

    /// <summary>
    /// 解析为 char 类型
    /// </summary>
    private static bool TryParseChar<T>( ReadOnlySpan<char> value, out T result ) {
        result = default;
        if ( TryParseChar( value, out char resultValue ) ) {
            result = GenericTypeConverter.FromChar<T>( resultValue );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 DateTime 类型
    /// </summary>
    public static bool TryParseDateTime( ReadOnlySpan<char> value, out DateTime result ) {
        return TemporalTextParser.TryParseDateTime<char, DateTime>( value, out result );
    }

    /// <summary>
    /// 解析为 DateTime 类型
    /// </summary>
    private static bool TryParseDateTime<T>( ReadOnlySpan<char> value, out T result ) {
        result = default;
        return TemporalTextParser.TryParseDateTime<char, T>( value, out result );
    }

    /// <summary>
    /// 解析为 DateTimeOffset 类型
    /// </summary>
    public static bool TryParseDateTimeOffset( ReadOnlySpan<char> value, out DateTimeOffset result ) {
        return TemporalTextParser.TryParseDateTimeOffset<char, DateTimeOffset>( value, out result );
    }

    /// <summary>
    /// 解析为 DateTimeOffset 类型
    /// </summary>
    private static bool TryParseDateTimeOffset<T>( ReadOnlySpan<char> value, out T result ) {
        result = default;
        return TemporalTextParser.TryParseDateTimeOffset<char, T>( value, out result );
    }

    /// <summary>
    /// 解析为 DateOnly 类型
    /// </summary>
    public static bool TryParseDateOnly( ReadOnlySpan<char> value, out DateOnly result ) {
        return TemporalTextParser.TryParseDateOnly<char, DateOnly>( value, out result );
    }

    /// <summary>
    /// 解析为 DateOnly 类型
    /// </summary>
    private static bool TryParseDateOnly<T>( ReadOnlySpan<char> value, out T result ) {
        result = default;
        return TemporalTextParser.TryParseDateOnly<char, T>( value, out result );
    }

    /// <summary>
    /// 解析为 TimeOnly 类型
    /// </summary>
    public static bool TryParseTimeOnly( ReadOnlySpan<char> value, out TimeOnly result ) {
        return TemporalTextParser.TryParseTimeOnly<char, TimeOnly>( value, out result );
    }

    /// <summary>
    /// 解析为 TimeOnly 类型
    /// </summary>
    private static bool TryParseTimeOnly<T>( ReadOnlySpan<char> value, out T result ) {
        result = default;
        return TemporalTextParser.TryParseTimeOnly<char, T>( value, out result );
    }

    /// <summary>
    /// 解析为 TimeSpan 类型
    /// </summary>
    public static bool TryParseTimeSpan( ReadOnlySpan<char> value, out TimeSpan result ) {
        result = default;
        return TemporalTextParser.TryParseTimeSpan<char, TimeSpan>( value, out result );
    }

    /// <summary>
    /// 解析为 TimeSpan 类型
    /// </summary>
    private static bool TryParseTimeSpan<T>( ReadOnlySpan<char> value, out T result ) {
        result = default;
        return TemporalTextParser.TryParseTimeSpan<char, T>( value, out result );
    }

    /// <summary>
    /// 解析为 Guid 类型
    /// </summary>
    public static bool TryParseGuid( ReadOnlySpan<char> input, out Guid result ) {
        return GuidTextParser.TryParse( input, out result );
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
    public static bool TryParseBytes( ReadOnlySpan<char> value, out byte[] result ) {
        int byteCount = GetUtf8ByteCount( value, out bool hasSurrogate );
        byte[] bytes = GC.AllocateUninitializedArray<byte>( byteCount );
        if ( hasSurrogate ) {
            OperationStatus status = Utf8.FromUtf16( value, bytes, out _, out int written, true, true );
            if ( status != OperationStatus.Done || written != byteCount )
                bytes = Encoding.UTF8.GetBytes( value.ToString() );
        }
        else
            Encoding.UTF8.GetBytes( value, bytes );
        result = bytes;
        return true;
    }

    /// <summary>
    /// 解析为 byte[] 类型
    /// </summary>
    private static bool TryParseByteArray<T>( ReadOnlySpan<char> value, out T result ) {
        result = default;
        if( TryParseBytes( value, out byte[] bytes ) ) {
            result = GenericTypeConverter.FromByteArray<T>( bytes );
            return true;
        }
        return false;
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
    /// 解析为 string 类型
    /// </summary>
    public static bool TryParseString( ReadOnlySpan<char> value, out string result ) {
        result = new string( value );
        return true;
    }

    /// <summary>
    /// 解析为 object 类型
    /// </summary>
    public static bool TryParseObject( ReadOnlySpan<char> value, out object result ) {
        return ObjectTextParser.TryParseObject( value, out result );
    }
}
