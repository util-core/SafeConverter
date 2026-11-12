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
    public static T Parse<T>( ReadOnlySpan<char> input, bool isClean = true ) {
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
    public static bool TryParse<T>( ReadOnlySpan<char> input, out T result ) {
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
    public static bool TryParse<T>( ReadOnlySpan<char> input, bool isClean, out T result ) {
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
    private static bool TryParseRest<T>( ReadOnlySpan<char> value, out T result ) {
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
    /// 是否包含多个小数点
    /// </summary>
    private static bool HasMultipleDots( ReadOnlySpan<char> value ) {
        int firstDot = value.IndexOf( '.' );
        return firstDot >= 0 && value.Slice( firstDot + 1 ).IndexOf( '.' ) >= 0;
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
            char c0 = char.ToLowerInvariant( value[0] );
            char c1 = char.ToLowerInvariant( value[1] );
            if ( c0 == 'n' && c1 == 'o' ) {
                result = GenericTypeConverter.FromBool<T>( false );
                return true;
            }
            return false;
        }
        if ( value.Length == 3 ) {
            char c0 = char.ToLowerInvariant( value[0] );
            char c1 = char.ToLowerInvariant( value[1] );
            char c2 = char.ToLowerInvariant( value[2] );
            if ( c0 == 'y' && c1 == 'e' && c2 == 's' ) {
                result = GenericTypeConverter.FromBool<T>( true );
                return true;
            }
            return false;
        }
        if ( value.Length == 4 ) {
            char c0 = char.ToLowerInvariant( value[0] );
            char c1 = char.ToLowerInvariant( value[1] );
            char c2 = char.ToLowerInvariant( value[2] );
            char c3 = char.ToLowerInvariant( value[3] );
            if ( c0 == 't' && c1 == 'r' && c2 == 'u' && c3 == 'e' ) {
                result = GenericTypeConverter.FromBool<T>( true );
                return true;
            }
            return false;
        }
        if ( value.Length == 5 ) {
            char c0 = char.ToLowerInvariant( value[0] );
            char c1 = char.ToLowerInvariant( value[1] );
            char c2 = char.ToLowerInvariant( value[2] );
            char c3 = char.ToLowerInvariant( value[3] );
            char c4 = char.ToLowerInvariant( value[4] );
            if ( c0 == 'f' && c1 == 'a' && c2 == 'l' && c3 == 's' && c4 == 'e' ) {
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
        if ( AsciiNumberParser.TryParse( value, (ulong)sbyte.MaxValue, out ulong digits ) ) {
            result = GenericTypeConverter.FromSByte<T>( (sbyte)digits );
            return true;
        }
        if ( sbyte.TryParse( value, IntegerStyle, InvariantCulture, out sbyte resultValue ) ) {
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
        if ( AsciiNumberParser.TryGetIntegerPart( value, out ReadOnlySpan<char> integer ) == false )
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
    private static bool TryParseByte<T>( ReadOnlySpan<char> value, out T result, bool truncateFraction = true ) {
        result = default;
        if ( AsciiNumberParser.TryParse( value, byte.MaxValue, out ulong digits ) ) {
            result = GenericTypeConverter.FromByte<T>( (byte)digits );
            return true;
        }
        if ( byte.TryParse( value, IntegerStyle, InvariantCulture, out byte resultValue ) ) {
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
        int dotIndex = value.IndexOf( '.' );
        if ( dotIndex >= 0 && value.Slice( dotIndex + 1 ).IndexOf( '.' ) >= 0 )
            return false;
        if ( dotIndex >= 0 ) {
            ReadOnlySpan<char> integer = value.Slice( 0, dotIndex );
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
    private static bool TryParseShort<T>( ReadOnlySpan<char> value, out T result, bool truncateFraction = true ) {
        result = default;
        if ( AsciiNumberParser.TryParse( value, (ulong)short.MaxValue, out ulong digits ) ) {
            result = GenericTypeConverter.FromShort<T>( (short)digits );
            return true;
        }
        if( short.TryParse( value, IntegerStyle, InvariantCulture, out short resultValue ) ) {
            result = GenericTypeConverter.FromShort<T>( resultValue );
            return true;
        }
        if( Validation.IsHexPrefix( value ) ) {
            var hexSpan = value.Slice( 2 );
            if( short.TryParse( hexSpan, HexStyle, InvariantCulture, out resultValue ) ) {
                result = GenericTypeConverter.FromShort<T>( resultValue );
                return true;
            }
        }
        if ( truncateFraction == false )
            return false;
        int dotIndex = value.IndexOf( '.' );
        if ( dotIndex >= 0 && value.Slice( dotIndex + 1 ).IndexOf( '.' ) >= 0 )
            return false;
        if ( dotIndex < 0 )
            return false;
        ReadOnlySpan<char> integer = value.Slice( 0, dotIndex );
        if ( short.TryParse( integer, IntegerStyle, InvariantCulture, out resultValue ) ) {
            result = GenericTypeConverter.FromShort<T>( resultValue );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 ushort 类型
    /// </summary>
    private static bool TryParseUShort<T>( ReadOnlySpan<char> value, out T result, bool truncateFraction = true ) {
        result = default;
        if ( AsciiNumberParser.TryParse( value, ushort.MaxValue, out ulong digits ) ) {
            result = GenericTypeConverter.FromUShort<T>( (ushort)digits );
            return true;
        }
        if ( ushort.TryParse( value, IntegerStyle, InvariantCulture, out ushort resultValue ) ) {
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
        int dotIndex = value.IndexOf( '.' );
        if ( dotIndex >= 0 && value.Slice( dotIndex + 1 ).IndexOf( '.' ) >= 0 )
            return false;
        if ( dotIndex >= 0 ) {
            ReadOnlySpan<char> integer = value.Slice( 0, dotIndex );
            if ( ushort.TryParse( integer, IntegerStyle, InvariantCulture, out resultValue ) ) {
                result = GenericTypeConverter.FromUShort<T>( resultValue );
                return true;
            }
            return false;
        }        
        return false;
    }

    /// <summary>
    /// 解析为可空 int,跳过泛型分发与 FromInt 桥接
    /// </summary>
    /// <param name="input">输入值</param>
    internal static int? ParseInt32OrNull( ReadOnlySpan<char> input ) {
        if ( input.IsEmpty )
            return null;
        input = SpanCleaner.Clean( input );
        return TryParseInt32( input, out int result ) ? result : null;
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
    /// 解析为 int 类型核心,不经过泛型桥接
    /// </summary>
    private static bool TryParseInt32( ReadOnlySpan<char> value, out int result, bool truncateFraction = true ) {
        result = 0;
        if ( AsciiNumberParser.TryParse( value, int.MaxValue, out ulong digits ) ) {
            result = (int)digits;
            return true;
        }
        if ( HasMultipleDots( value ) )
            return false;
        if ( int.TryParse( value, IntegerStyle, InvariantCulture, out result ) )
            return true;
        if ( Validation.IsHexPrefix( value ) ) {
            var hexSpan = value.Slice( 2 );
            if ( int.TryParse( hexSpan, HexStyle, InvariantCulture, out result ) )
                return true;
        }
        if ( truncateFraction == false )
            return false;
        int dotIndex = value.IndexOf( '.' );
        if ( dotIndex >= 0 && value.Slice( dotIndex + 1 ).IndexOf( '.' ) >= 0 )
            return false;
        if ( dotIndex >= 0 ) {
            ReadOnlySpan<char> integer = value.Slice( 0, dotIndex );
            if ( int.TryParse( integer, IntegerStyle, InvariantCulture, out result ) )
                return true;
            return false;
        }
        return false;
    }

    /// <summary>
    /// 解析为 uint 类型
    /// </summary>
    private static bool TryParseUInt<T>( ReadOnlySpan<char> value, out T result, bool truncateFraction = true ) {
        result = default;
        if ( AsciiNumberParser.TryParse( value, uint.MaxValue, out ulong digits ) ) {
            result = GenericTypeConverter.FromUInt<T>( (uint)digits );
            return true;
        }
        if ( uint.TryParse( value, IntegerStyle, InvariantCulture, out uint resultValue ) ) {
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
        int dotIndex = value.IndexOf( '.' );
        if ( dotIndex >= 0 && value.Slice( dotIndex + 1 ).IndexOf( '.' ) >= 0 )
            return false;
        if ( dotIndex >= 0 ) {
            ReadOnlySpan<char> integer = value.Slice( 0, dotIndex );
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
    private static bool TryParseLong<T>( ReadOnlySpan<char> value, out T result, bool truncateFraction = true ) {
        result = default;
        if ( AsciiNumberParser.TryParse( value, long.MaxValue, out ulong digits ) ) {
            result = GenericTypeConverter.FromLong<T>( (long)digits );
            return true;
        }
        if ( HasMultipleDots( value ) )
            return false;
        if ( long.TryParse( value, IntegerStyle, InvariantCulture, out long resultValue ) ) {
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
        int dotIndex = value.IndexOf( '.' );
        if ( dotIndex >= 0 && value.Slice( dotIndex + 1 ).IndexOf( '.' ) >= 0 )
            return false;
        if ( dotIndex >= 0 ) {
            ReadOnlySpan<char> integer = value.Slice( 0, dotIndex );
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
    private static bool TryParseULong<T>( ReadOnlySpan<char> value, out T result, bool truncateFraction = true ) {
        result = default;
        if ( AsciiNumberParser.TryParse( value, ulong.MaxValue, out ulong digits ) ) {
            result = GenericTypeConverter.FromULong<T>( digits );
            return true;
        }
        if ( ulong.TryParse( value, IntegerStyle, InvariantCulture, out ulong resultValue ) ) {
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
        int dotIndex = value.IndexOf( '.' );
        if ( dotIndex >= 0 && value.Slice( dotIndex + 1 ).IndexOf( '.' ) >= 0 )
            return false;
        if ( dotIndex >= 0 ) {
            ReadOnlySpan<char> integer = value.Slice( 0, dotIndex );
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
    private static bool TryParseFloat<T>( ReadOnlySpan<char> value, out T result ) {
        result = default;
        if ( float.TryParse( value, FloatStyle, InvariantCulture, out float resultValue ) ) {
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
        if ( double.TryParse( value, FloatStyle, InvariantCulture, out double resultValue ) ) {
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
        ReadOnlySpan<char> span = input;
        ReadOnlySpan<char> clean = SpanCleaner.Clean( span );
        if ( clean.Length == span.Length )
            return decimal.TryParse( input, DecimalStyle, InvariantCulture, out result );
        return decimal.TryParse( clean, DecimalStyle, InvariantCulture, out result );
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
    /// 解析 decimal 核心(输入已清洗)
    /// </summary>
    private static bool TryParseDecimalCore( ReadOnlySpan<char> value, out decimal result ) {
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
    /// 解析为 DateTime 类型核心逻辑
    /// </summary>
    private static bool TryParseDateTimeCore( ReadOnlySpan<char> value, out DateTime result ) {
        result = default;
        if ( TryParseUnixTimestamp( value, out DateTime date ) ) {
            result = date;
            return true;
        }
        bool isCompact = IsCompactDate( value );
        if ( isCompact && DateTextParser.TryParseCompact( value, out result ) )
            return true;
        if ( DateTextParser.TryParseIso( value, out result ) )
            return true;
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
        foreach( var c in value ) {
            if( char.IsDigit( c ) == false )
                return false;
        }
        if( long.TryParse( value, NumberStyles.None, InvariantCulture, out long num ) ) {
            if( TimestampHelper.TryConvert( num, out var date ) ) {
                result = date;
                return true;
            }
        }
        return false;
    }

    /// <summary>
    /// 是否为紧凑日期(8位日期或14位日期时间,全部为数字)
    /// </summary>
    private static bool IsCompactDate( ReadOnlySpan<char> value ) {
        if( value.Length != 8 && value.Length != 14 )
            return false;
        for( int i = 0; i < value.Length; i++ ) {
            if( (uint)( value[i] - '0' ) > 9 )
                return false;
        }
        return true;
    }

    /// <summary>
    /// 解析为 DateTimeOffset 类型
    /// </summary>
    private static bool TryParseDateTimeOffset<T>( ReadOnlySpan<char> value, out T result ) {
        result = default;
        if ( TryParseUnixTimestamp( value, out DateTime date ) ) {
            DateTimeOffset offset = new DateTimeOffset( TimeConvert.Normalize( date ) );
            result = GenericTypeConverter.FromDateTimeOffset<T>( offset );
            return true;
        }
        if ( DateTimeOffset.TryParse( value, InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out DateTimeOffset dateTimeOffset ) ) {
            result = GenericTypeConverter.FromDateTimeOffset<T>( TimeConvert.Normalize( dateTimeOffset ) );
            return true;
        }
        if ( DateTimeOffset.TryParseExact( value, DatePatterns, InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out dateTimeOffset ) ) {
            result = GenericTypeConverter.FromDateTimeOffset<T>( TimeConvert.Normalize( dateTimeOffset ) );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 DateOnly 类型
    /// </summary>
    private static bool TryParseDateOnly<T>( ReadOnlySpan<char> value, out T result ) {
        result = default;
        if ( DateOnly.TryParse( value, InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out DateOnly dateOnly ) ) {
            result = GenericTypeConverter.FromDateOnly<T>( dateOnly );
            return true;
        }
        if ( DateOnly.TryParseExact( value, DatePatterns, InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out dateOnly ) ) {
            result = GenericTypeConverter.FromDateOnly<T>( dateOnly );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 TimeOnly 类型
    /// </summary>
    private static bool TryParseTimeOnly<T>( ReadOnlySpan<char> value, out T result ) {
        result = default;
        if ( TimeOnly.TryParse( value, InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out TimeOnly timeOnly ) ) {
            result = GenericTypeConverter.FromTimeOnly<T>( timeOnly );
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
        ReadOnlySpan<char> span = input;
        ReadOnlySpan<char> clean = SpanCleaner.Clean( span );
        if ( clean.Length == span.Length ) {
            if ( Guid.TryParse( input, out result ) )
                return true;
            return TryParseGuidHex( span, out result );
        }
        return TryParseGuidCore( clean, out result );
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
        input = SpanCleaner.Clean( input );
        return TryParseGuidCore( input, out result );
    }

    /// <summary>
    /// 解析为可空 Guid
    /// </summary>
    /// <param name="input">输入值</param>
    internal static Guid? ParseGuidOrNull( string input ) {
        return TryParseGuid( input, out Guid result ) ? result : null;
    }

    /// <summary>
    /// 解析为可空 Guid,跳过泛型分发与 FromGuid 桥接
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
        if ( TryParseGuidCore( input, out Guid guid ) ) {
            result = GenericTypeConverter.FromGuid<T>( guid );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析为 Guid 类型核心(输入已清洗),不经过泛型桥接
    /// </summary>
    private static bool TryParseGuidCore( ReadOnlySpan<char> input, out Guid result ) {
        result = default;
        if ( Guid.TryParse( input, out result ) )
            return true;
        return TryParseGuidHex( input, out result );
    }

    /// <summary>
    /// 解析 0x 前缀的 32 位十六进制 Guid
    /// </summary>
    private static bool TryParseGuidHex( ReadOnlySpan<char> input, out Guid result ) {
        result = default;
        if ( input.Length < 2 || Validation.IsHexPrefix( input ) == false )
            return false;
        ReadOnlySpan<char> hex = input.Slice( 2 );
        if ( hex.Length != 32 )
            return false;
        return Guid.TryParseExact( hex, "N", out result );
    }

    /// <summary>
    /// 解析为枚举类型
    /// </summary>
    private static bool TryParseEnum<T>( ReadOnlySpan<char> value, out T result ) {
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
    private static bool TryParseString<T>( ReadOnlySpan<char> value, out T result ) {
        result = GenericTypeConverter.FromString<T>( value.ToString() );
        return true;
    }

    /// <summary>
    /// 解析为 object 类型,string 作为最后兜底,保证前面的数值/时间分支可达
    /// </summary>
    private static bool TryParseObject<T>( ReadOnlySpan<char> value, out T result ) {
        result = default;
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
        if ( TryParseDecimalCore( value, out decimal decimalValue ) ) {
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