namespace SafeConverter;

/// <summary>
/// 类型转换
/// </summary>
public static partial class SafeConvert {

    #region ToBool

    /// <summary>
    /// 转换为布尔值
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static bool ToBool<T>( T input ) {
        return ToBoolOrNull( input ) ?? false;
    }

    /// <summary>
    /// 转换为布尔值
    /// </summary>
    /// <param name="input">输入值</param>
    public static bool ToBool( string input ) {
        return ToBoolOrNull( input ) ?? false;
    }

    /// <summary>
    /// 转换为布尔值
    /// </summary>
    /// <param name="input">输入值</param>
    public static bool ToBool( ReadOnlySpan<char> input ) {
        return ToBoolOrNull( input ) ?? false;
    }

    /// <summary>
    /// 转换为布尔值
    /// </summary>
    /// <param name="input">输入值</param>
    public static bool ToBool( ReadOnlySpan<byte> input ) {
        return ToBoolOrNull( input ) ?? false;
    }

    #endregion

    #region ToBoolOrNull

    /// <summary>
    /// 转换为可空布尔值
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static bool? ToBoolOrNull<T>( T input ) {
        if ( input == null )
            return null;
        if ( typeof( T ) == typeof( bool ) )
            return GenericTypeConverter.ToBool( input );
        if ( typeof( T ) == typeof( bool? ) )
            return GenericTypeConverter.ToNullableBool( input );
        if ( typeof( T ) == typeof( string ) ) {
            string value = GenericTypeConverter.ToString( input );
            return CharSpanParser.Parse<bool?>( value );
        }
        if ( typeof( T ) == typeof( int ) ) {
            int value = GenericTypeConverter.ToInt( input );
            return value != 0;
        }
        if ( typeof( T ) == typeof( int? ) ) {
            int value = GenericTypeConverter.ToNullableInt( input ).Value;
            return value != 0;
        }
        if ( typeof( T ) == typeof( char ) )
            return GenericTypeConverter.ToChar( input ) != 0;
        if ( TypeMeta<T>.IsEnum ) {
            var raw = EnumHelper.GetRawValue( input );
            return raw.HasValue ? raw.Value != 0 : null;
        }
        if ( typeof( T ).IsValueType == false )
            return ToBoolOrNullFromObject( input );
        return ToBoolOrNullRest( input );
    }

    /// <summary>
    /// 转换为可空布尔值
    /// </summary>
    private static bool? ToBoolOrNullRest<T>( T input ) {
        if ( typeof( T ) == typeof( long? ) ) {
            long value = GenericTypeConverter.ToNullableLong( input ).Value;
            return value != 0;
        }
        if ( typeof( T ) == typeof( long ) ) {
            long value = GenericTypeConverter.ToLong( input );
            return value != 0;
        }
        if ( typeof( T ) == typeof( double? ) ) {
            double value = GenericTypeConverter.ToNullableDouble( input ).Value;
            return value != 0d;
        }
        if ( typeof( T ) == typeof( double ) ) {
            double value = GenericTypeConverter.ToDouble( input );
            return value != 0d;
        }
        if ( typeof( T ) == typeof( byte? ) ) {
            byte value = GenericTypeConverter.ToNullableByte( input ).Value;
            return value != 0;
        }
        if ( typeof( T ) == typeof( byte ) ) {
            byte value = GenericTypeConverter.ToByte( input );
            return value != 0;
        }
        if ( typeof( T ) == typeof( sbyte? ) ) {
            sbyte value = GenericTypeConverter.ToNullableSByte( input ).Value;
            return value != 0;
        }
        if ( typeof( T ) == typeof( sbyte ) ) {
            sbyte value = GenericTypeConverter.ToSByte( input );
            return value != 0;
        }
        if ( typeof( T ) == typeof( short? ) ) {
            short value = GenericTypeConverter.ToNullableShort( input ).Value;
            return value != 0;
        }
        if ( typeof( T ) == typeof( short ) ) {
            short value = GenericTypeConverter.ToShort( input );
            return value != 0;
        }
        if ( typeof( T ) == typeof( ushort? ) ) {
            ushort value = GenericTypeConverter.ToNullableUShort( input ).Value;
            return value != 0;
        }
        if ( typeof( T ) == typeof( ushort ) ) {
            ushort value = GenericTypeConverter.ToUShort( input );
            return value != 0;
        }
        if ( typeof( T ) == typeof( uint? ) ) {
            uint value = GenericTypeConverter.ToNullableUInt( input ).Value;
            return value != 0;
        }
        if ( typeof( T ) == typeof( uint ) ) {
            uint value = GenericTypeConverter.ToUInt( input );
            return value != 0;
        }
        if ( typeof( T ) == typeof( ulong? ) ) {
            ulong value = GenericTypeConverter.ToNullableULong( input ).Value;
            return value != 0;
        }
        if ( typeof( T ) == typeof( ulong ) ) {
            ulong value = GenericTypeConverter.ToULong( input );
            return value != 0;
        }
        if ( typeof( T ) == typeof( float? ) ) {
            float value = GenericTypeConverter.ToNullableFloat( input ).Value;
            return value != 0f;
        }
        if ( typeof( T ) == typeof( float ) ) {
            float value = GenericTypeConverter.ToFloat( input );
            return value != 0f;
        }
        if ( typeof( T ) == typeof( decimal? ) ) {
            decimal value = GenericTypeConverter.ToNullableDecimal( input ).Value;
            return value != 0m;
        }
        if ( typeof( T ) == typeof( decimal ) ) {
            decimal value = GenericTypeConverter.ToDecimal( input );
            return value != 0m;
        }
        return null;
    }

    /// <summary>
    /// 转换为可空布尔值
    /// </summary>
    /// <param name="input">输入值</param>
    public static bool? ToBoolOrNull( string input ) {
        if ( input == null )
            return null;
        return CharSpanParser.TryParse<bool>( input, out bool parsed ) ? parsed : null;
    }

    /// <summary>
    /// 转换为可空布尔值
    /// </summary>
    /// <param name="input">输入值</param>
    public static bool? ToBoolOrNull( ReadOnlySpan<char> input ) {
        return CharSpanParser.TryParse<bool>( input, out bool parsed ) ? parsed : null;
    }

    /// <summary>
    /// 转换为可空布尔值
    /// </summary>
    /// <param name="input">只读字节跨度</param>
    public static bool? ToBoolOrNull( ReadOnlySpan<byte> input ) {
        return BufferConvert.ReadBoolOrNull( input );
    }

    #endregion

    #region ToByte

    /// <summary>
    /// 转换为8位无符号整数
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static byte ToByte<T>( T input ) {
        return ToByteOrNull( input ) ?? 0;
    }

    /// <summary>
    /// 转换为8位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static byte ToByte( ReadOnlySpan<char> input ) {
        return ToByteOrNull( input ) ?? 0;
    }

    /// <summary>
    /// 转换为8位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static byte ToByte( ReadOnlySpan<byte> input ) {
        return ToByteOrNull( input ) ?? 0;
    }

    #endregion

    #region ToByteOrNull

    /// <summary>
    /// 转换为8位可空无符号整数
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static byte? ToByteOrNull<T>( T input ) {
        if ( input == null )
            return null;
        if ( typeof( T ) == typeof( object ) )
            return ToByteOrNullFromObject( input );
        if ( typeof( T ) == typeof( byte ) )
            return GenericTypeConverter.ToByte( input );
        if ( typeof( T ) == typeof( byte? ) )
            return GenericTypeConverter.ToNullableByte( input );
        if ( typeof( T ) == typeof( int ) ) {
            int value = GenericTypeConverter.ToInt( input );
            return ConvertToByte( value );
        }
        if ( typeof( T ) == typeof( int? ) ) {
            int value = GenericTypeConverter.ToNullableInt( input ).Value;
            return ConvertToByte( value );
        }
        if ( typeof( T ) == typeof( string ) ) {
            string value = GenericTypeConverter.ToString( input );
            return CharSpanParser.Parse<byte?>( value );
        }
        if ( typeof( T ) == typeof( long ) ) {
            long value = GenericTypeConverter.ToLong( input );
            return ConvertToByte( value );
        }
        if ( typeof( T ) == typeof( long? ) ) {
            long value = GenericTypeConverter.ToNullableLong( input ).Value;
            return ConvertToByte( value );
        }
        if ( typeof( T ) == typeof( char ) ) {
            char value = GenericTypeConverter.ToChar( input );
            return ConvertToByte( value );
        }
        if ( TypeMeta<T>.IsEnum ) {
            var value = EnumHelper.GetValue( input );
            return value.HasValue ? ConvertToByte( value.Value ) : null;
        }
        if ( typeof( T ).IsValueType == false )
            return ToByteOrNullFromObject( input );
        return ToByteOrNullRest( input );
    }

    /// <summary>
    /// 转换为8位可空无符号整数
    /// </summary>
    private static byte? ToByteOrNullRest<T>( T input ) {
        if ( typeof( T ) == typeof( bool? ) ) {
            bool value = GenericTypeConverter.ToNullableBool( input ).Value;
            return ConvertToByte( value );
        }
        if ( typeof( T ) == typeof( bool ) ) {
            bool value = GenericTypeConverter.ToBool( input );
            return ConvertToByte( value );
        }
        if ( typeof( T ) == typeof( sbyte? ) ) {
            sbyte value = GenericTypeConverter.ToNullableSByte( input ).Value;
            return ConvertToByte( value );
        }
        if ( typeof( T ) == typeof( sbyte ) ) {
            sbyte value = GenericTypeConverter.ToSByte( input );
            return ConvertToByte( value );
        }
        if ( typeof( T ) == typeof( short? ) ) {
            short value = GenericTypeConverter.ToNullableShort( input ).Value;
            return ConvertToByte( value );
        }
        if ( typeof( T ) == typeof( short ) ) {
            short value = GenericTypeConverter.ToShort( input );
            return ConvertToByte( value );
        }
        if ( typeof( T ) == typeof( ushort? ) ) {
            ushort value = GenericTypeConverter.ToNullableUShort( input ).Value;
            return ConvertToByte( value );
        }
        if ( typeof( T ) == typeof( ushort ) ) {
            ushort value = GenericTypeConverter.ToUShort( input );
            return ConvertToByte( value );
        }
        if ( typeof( T ) == typeof( uint? ) ) {
            uint value = GenericTypeConverter.ToNullableUInt( input ).Value;
            return ConvertToByte( value );
        }
        if ( typeof( T ) == typeof( uint ) ) {
            uint value = GenericTypeConverter.ToUInt( input );
            return ConvertToByte( value );
        }
        if ( typeof( T ) == typeof( long? ) ) {
            long value = GenericTypeConverter.ToNullableLong( input ).Value;
            return ConvertToByte( value );
        }
        if ( typeof( T ) == typeof( long ) ) {
            long value = GenericTypeConverter.ToLong( input );
            return ConvertToByte( value );
        }
        if ( typeof( T ) == typeof( ulong? ) ) {
            ulong value = GenericTypeConverter.ToNullableULong( input ).Value;
            return ConvertToByte( value );
        }
        if ( typeof( T ) == typeof( ulong ) ) {
            ulong value = GenericTypeConverter.ToULong( input );
            return ConvertToByte( value );
        }
        if ( typeof( T ) == typeof( float? ) ) {
            float value = GenericTypeConverter.ToNullableFloat( input ).Value;
            return ConvertToByte( value );
        }
        if ( typeof( T ) == typeof( float ) ) {
            float value = GenericTypeConverter.ToFloat( input );
            return ConvertToByte( value );
        }
        if ( typeof( T ) == typeof( double? ) ) {
            double value = GenericTypeConverter.ToNullableDouble( input ).Value;
            return ConvertToByte( value );
        }
        if ( typeof( T ) == typeof( double ) ) {
            double value = GenericTypeConverter.ToDouble( input );
            return ConvertToByte( value );
        }
        if ( typeof( T ) == typeof( decimal? ) ) {
            decimal value = GenericTypeConverter.ToNullableDecimal( input ).Value;
            return ConvertToByte( value );
        }
        if ( typeof( T ) == typeof( decimal ) ) {
            decimal value = GenericTypeConverter.ToDecimal( input );
            return ConvertToByte( value );
        }
        return null;
    }

    /// <summary>
    /// 将char转换为byte?
    /// </summary>
    private static byte? ConvertToByte( char value ) {
        if ( value <= byte.MaxValue )
            return (byte)value;
        return null;
    }

    /// <summary>
    /// 将bool转换为byte?
    /// </summary>
    private static byte? ConvertToByte( bool value ) {
        return value ? (byte)1 : (byte)0;
    }

    /// <summary>
    /// 将sbyte转换为byte?
    /// </summary>
    private static byte? ConvertToByte( sbyte value ) {
        if ( value >= 0 )
            return (byte)value;
        return null;
    }

    /// <summary>
    /// 将short转换为byte?
    /// </summary>
    private static byte? ConvertToByte( short value ) {
        if ( value >= 0 && value <= byte.MaxValue )
            return (byte)value;
        return null;
    }

    /// <summary>
    /// 将ushort转换为byte?
    /// </summary>
    private static byte? ConvertToByte( ushort value ) {
        if ( value <= byte.MaxValue )
            return (byte)value;
        return null;
    }

    /// <summary>
    /// 将int转换为byte?
    /// </summary>
    private static byte? ConvertToByte( int value ) {
        if ( value >= 0 && value <= byte.MaxValue )
            return (byte)value;
        return null;
    }

    /// <summary>
    /// 将uint转换为byte?
    /// </summary>
    private static byte? ConvertToByte( uint value ) {
        if ( value <= byte.MaxValue )
            return (byte)value;
        return null;
    }

    /// <summary>
    /// 将long转换为byte?
    /// </summary>
    private static byte? ConvertToByte( long value ) {
        if ( value >= 0 && value <= byte.MaxValue )
            return (byte)value;
        return null;
    }

    /// <summary>
    /// 将ulong转换为byte?
    /// </summary>
    private static byte? ConvertToByte( ulong value ) {
        if ( value <= byte.MaxValue )
            return (byte)value;
        return null;
    }

    /// <summary>
    /// 将float转换为byte?
    /// </summary>
    private static byte? ConvertToByte( float value ) {
        float trunc = MathF.Truncate( value );
        if ( trunc >= 0 && trunc <= byte.MaxValue )
            return (byte)trunc;
        return null;
    }

    /// <summary>
    /// 将double转换为byte?
    /// </summary>
    private static byte? ConvertToByte( double value ) {
        double trunc = Math.Truncate( value );
        if ( trunc >= 0 && trunc <= byte.MaxValue )
            return (byte)trunc;
        return null;
    }

    /// <summary>
    /// 将decimal转换为byte?
    /// </summary>
    private static byte? ConvertToByte( decimal value ) {
        decimal trunc = decimal.Truncate( value );
        if ( trunc >= 0 && trunc <= byte.MaxValue )
            return (byte)trunc;
        return null;
    }

    /// <summary>
    /// 转换为8位可空无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static byte? ToByteOrNull( ReadOnlySpan<char> input ) {
        return CharSpanParser.TryParse<byte>( input, out byte parsed ) ? parsed : null;
    }

    /// <summary>
    /// 转换为可空8位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static byte? ToByteOrNull( ReadOnlySpan<byte> input ) {
        return BufferConvert.ReadByteOrNull( input );
    }

    #endregion

    #region ToSByte

    /// <summary>
    /// 转换为8位有符号整数
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static sbyte ToSByte<T>( T input ) {
        return ToSByteOrNull( input ) ?? 0;
    }

    /// <summary>
    /// 转换为8位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static sbyte ToSByte( ReadOnlySpan<char> input ) {
        return ToSByteOrNull( input ) ?? 0;
    }

    /// <summary>
    /// 转换为8位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static sbyte ToSByte( ReadOnlySpan<byte> input ) {
        return ToSByteOrNull( input ) ?? 0;
    }

    #endregion

    #region ToSByteOrNull

    /// <summary>
    /// 转换为8位可空有符号整数
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static sbyte? ToSByteOrNull<T>( T input ) {
        if ( input == null )
            return null;
        if ( typeof( T ) == typeof( sbyte ) )
            return GenericTypeConverter.ToSByte( input );
        if ( typeof( T ) == typeof( sbyte? ) )
            return GenericTypeConverter.ToNullableSByte( input );
        if ( typeof( T ) == typeof( int ) ) {
            int value = GenericTypeConverter.ToInt( input );
            return ConvertToSByte( value );
        }
        if ( typeof( T ) == typeof( int? ) ) {
            int value = GenericTypeConverter.ToNullableInt( input ).Value;
            return ConvertToSByte( value );
        }
        if ( typeof( T ) == typeof( string ) ) {
            string value = GenericTypeConverter.ToString( input );
            return CharSpanParser.Parse<sbyte?>( value );
        }
        if ( typeof( T ) == typeof( char ) ) {
            char value = GenericTypeConverter.ToChar( input );
            return ConvertToSByte( value );
        }
        if ( TypeMeta<T>.IsEnum ) {
            var value = EnumHelper.GetValue( input );
            return value.HasValue ? ConvertToSByte( value.Value ) : null;
        }
        if ( typeof( T ).IsValueType == false )
            return ToSByteOrNullFromObject( input );
        return ToSByteOrNullRest( input );
    }

    /// <summary>
    /// 转换为8位可空有符号整数
    /// </summary>
    private static sbyte? ToSByteOrNullRest<T>( T input ) {
        if ( typeof( T ) == typeof( bool? ) ) {
            bool value = GenericTypeConverter.ToNullableBool( input ).Value;
            return ConvertToSByte( value );
        }
        if ( typeof( T ) == typeof( bool ) ) {
            bool value = GenericTypeConverter.ToBool( input );
            return ConvertToSByte( value );
        }
        if ( typeof( T ) == typeof( byte? ) ) {
            byte value = GenericTypeConverter.ToNullableByte( input ).Value;
            return ConvertToSByte( value );
        }
        if ( typeof( T ) == typeof( byte ) ) {
            byte value = GenericTypeConverter.ToByte( input );
            return ConvertToSByte( value );
        }
        if ( typeof( T ) == typeof( short? ) ) {
            short value = GenericTypeConverter.ToNullableShort( input ).Value;
            return ConvertToSByte( value );
        }
        if ( typeof( T ) == typeof( short ) ) {
            short value = GenericTypeConverter.ToShort( input );
            return ConvertToSByte( value );
        }
        if ( typeof( T ) == typeof( ushort? ) ) {
            ushort value = GenericTypeConverter.ToNullableUShort( input ).Value;
            return ConvertToSByte( value );
        }
        if ( typeof( T ) == typeof( ushort ) ) {
            ushort value = GenericTypeConverter.ToUShort( input );
            return ConvertToSByte( value );
        }
        if ( typeof( T ) == typeof( uint? ) ) {
            uint value = GenericTypeConverter.ToNullableUInt( input ).Value;
            return ConvertToSByte( value );
        }
        if ( typeof( T ) == typeof( uint ) ) {
            uint value = GenericTypeConverter.ToUInt( input );
            return ConvertToSByte( value );
        }
        if ( typeof( T ) == typeof( long? ) ) {
            long value = GenericTypeConverter.ToNullableLong( input ).Value;
            return ConvertToSByte( value );
        }
        if ( typeof( T ) == typeof( long ) ) {
            long value = GenericTypeConverter.ToLong( input );
            return ConvertToSByte( value );
        }
        if ( typeof( T ) == typeof( ulong? ) ) {
            ulong value = GenericTypeConverter.ToNullableULong( input ).Value;
            return ConvertToSByte( value );
        }
        if ( typeof( T ) == typeof( ulong ) ) {
            ulong value = GenericTypeConverter.ToULong( input );
            return ConvertToSByte( value );
        }
        if ( typeof( T ) == typeof( float? ) ) {
            float value = GenericTypeConverter.ToNullableFloat( input ).Value;
            return ConvertToSByte( value );
        }
        if ( typeof( T ) == typeof( float ) ) {
            float value = GenericTypeConverter.ToFloat( input );
            return ConvertToSByte( value );
        }
        if ( typeof( T ) == typeof( double? ) ) {
            double value = GenericTypeConverter.ToNullableDouble( input ).Value;
            return ConvertToSByte( value );
        }
        if ( typeof( T ) == typeof( double ) ) {
            double value = GenericTypeConverter.ToDouble( input );
            return ConvertToSByte( value );
        }
        if ( typeof( T ) == typeof( decimal? ) ) {
            decimal value = GenericTypeConverter.ToNullableDecimal( input ).Value;
            return ConvertToSByte( value );
        }
        if ( typeof( T ) == typeof( decimal ) ) {
            decimal value = GenericTypeConverter.ToDecimal( input );
            return ConvertToSByte( value );
        }
        return null;
    }

    /// <summary>
    /// 将char转换为sbyte?
    /// </summary>
    private static sbyte? ConvertToSByte( char value ) {
        if ( value <= sbyte.MaxValue )
            return (sbyte)value;
        return null;
    }

    /// <summary>
    /// 将bool转换为sbyte?
    /// </summary>
    private static sbyte? ConvertToSByte( bool value ) {
        return value ? (sbyte)1 : (sbyte)0;
    }

    /// <summary>
    /// 将byte转换为sbyte?
    /// </summary>
    private static sbyte? ConvertToSByte( byte value ) {
        if ( value <= sbyte.MaxValue )
            return (sbyte)value;
        return null;
    }

    /// <summary>
    /// 将short转换为sbyte?
    /// </summary>
    private static sbyte? ConvertToSByte( short value ) {
        if ( value >= sbyte.MinValue && value <= sbyte.MaxValue )
            return (sbyte)value;
        return null;
    }

    /// <summary>
    /// 将ushort转换为sbyte?
    /// </summary>
    private static sbyte? ConvertToSByte( ushort value ) {
        if ( value <= sbyte.MaxValue )
            return (sbyte)value;
        return null;
    }

    /// <summary>
    /// 将int转换为sbyte?
    /// </summary>
    private static sbyte? ConvertToSByte( int value ) {
        if ( value >= sbyte.MinValue && value <= sbyte.MaxValue )
            return (sbyte)value;
        return null;
    }

    /// <summary>
    /// 将uint转换为sbyte?
    /// </summary>
    private static sbyte? ConvertToSByte( uint value ) {
        if ( value <= sbyte.MaxValue )
            return (sbyte)value;
        return null;
    }

    /// <summary>
    /// 将long转换为sbyte?
    /// </summary>
    private static sbyte? ConvertToSByte( long value ) {
        if ( value >= sbyte.MinValue && value <= sbyte.MaxValue )
            return (sbyte)value;
        return null;
    }

    /// <summary>
    /// 将ulong转换为sbyte?
    /// </summary>
    private static sbyte? ConvertToSByte( ulong value ) {
        if ( value <= (ulong)sbyte.MaxValue )
            return (sbyte)value;
        return null;
    }

    /// <summary>
    /// 将float转换为sbyte?
    /// </summary>
    private static sbyte? ConvertToSByte( float value ) {
        float trunc = MathF.Truncate( value );
        if ( trunc >= sbyte.MinValue && trunc <= sbyte.MaxValue )
            return (sbyte)trunc;
        return null;
    }

    /// <summary>
    /// 将double转换为sbyte?
    /// </summary>
    private static sbyte? ConvertToSByte( double value ) {
        double trunc = Math.Truncate( value );
        if ( trunc >= sbyte.MinValue && trunc <= sbyte.MaxValue )
            return (sbyte)trunc;
        return null;
    }

    /// <summary>
    /// 将decimal转换为sbyte?
    /// </summary>
    private static sbyte? ConvertToSByte( decimal value ) {
        decimal trunc = decimal.Truncate( value );
        if ( trunc >= sbyte.MinValue && trunc <= sbyte.MaxValue )
            return (sbyte)trunc;
        return null;
    }

    /// <summary>
    /// 转换为8位可空有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static sbyte? ToSByteOrNull( ReadOnlySpan<char> input ) {
        return CharSpanParser.TryParse<sbyte>( input, out sbyte parsed ) ? parsed : null;
    }

    /// <summary>
    /// 转换为可空8位有符号整数
    /// </summary>
    /// <param name="input">输入字节跨度</param>
    public static sbyte? ToSByteOrNull( ReadOnlySpan<byte> input ) {
        return BufferConvert.ReadSByteOrNull( input );
    }

    #endregion

    #region ToInt16

    /// <summary>
    /// 转换为 16 位有符号整数
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static short ToInt16<T>( T input ) {
        return ToShortOrNull( input ) ?? 0;
    }

    /// <summary>
    /// 转换为 16 位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static short ToInt16( ReadOnlySpan<char> input ) {
        return ToInt16OrNull( input ) ?? 0;
    }

    /// <summary>
    /// 转换为 16 位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序，默认值: true</param>
    public static short ToInt16( ReadOnlySpan<byte> input, bool isLittleEndian = true ) {
        return ToInt16OrNull( input, isLittleEndian ) ?? 0;
    }

    /// <summary>
    /// 转换为 16 位有符号整数
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static short ToShort<T>( T input ) {
        return ToInt16( input );
    }

    /// <summary>
    /// 转换为 16 位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static short ToShort( ReadOnlySpan<char> input ) {
        return ToInt16( input );
    }

    /// <summary>
    /// 转换为 16 位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序，默认值: true</param>
    public static short ToShort( ReadOnlySpan<byte> input, bool isLittleEndian = true ) {
        return ToInt16( input, isLittleEndian );
    }

    #endregion

    #region ToInt16OrNull

    /// <summary>
    /// 转换为16位可空有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static short? ToInt16OrNull<T>( T input ) {
        return ToShortOrNull( input );
    }

    /// <summary>
    /// 转换为可空16位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static short? ToInt16OrNull( ReadOnlySpan<char> input ) {
        return ToShortOrNull( input );
    }

    /// <summary>
    /// 转换为可空16位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static short? ToInt16OrNull( ReadOnlySpan<byte> input, bool isLittleEndian = true ) {
        return ToShortOrNull( input, isLittleEndian );
    }

    /// <summary>
    /// 转换为可空16位有符号整数
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static short? ToShortOrNull<T>( T input ) {
        if ( input == null )
            return null;
        if ( typeof( T ) == typeof( short ) )
            return GenericTypeConverter.ToShort( input );
        if ( typeof( T ) == typeof( short? ) )
            return GenericTypeConverter.ToNullableShort( input );
        if ( typeof( T ) == typeof( int ) ) {
            int value = GenericTypeConverter.ToInt( input );
            return ConvertToShort( value );
        }
        if ( typeof( T ) == typeof( int? ) ) {
            int value = GenericTypeConverter.ToNullableInt( input ).Value;
            return ConvertToShort( value );
        }
        if ( typeof( T ) == typeof( string ) ) {
            string value = GenericTypeConverter.ToString( input );
            return CharSpanParser.Parse<short?>( value );
        }
        if ( typeof( T ) == typeof( char ) ) {
            char value = GenericTypeConverter.ToChar( input );
            return ConvertToShort( value );
        }
        if ( TypeMeta<T>.IsEnum ) {
            var value = EnumHelper.GetValue( input );
            return value.HasValue ? ConvertToShort( value.Value ) : null;
        }
        if ( typeof( T ).IsValueType == false )
            return ToShortOrNullFromObject( input );
        return ToShortOrNullRest( input );
    }

    /// <summary>
    /// 转换为可空16位有符号整数
    /// </summary>
    private static short? ToShortOrNullRest<T>( T input ) {
        if ( typeof( T ) == typeof( bool? ) ) {
            bool value = GenericTypeConverter.ToNullableBool( input ).Value;
            return ConvertToShort( value );
        }
        if ( typeof( T ) == typeof( bool ) ) {
            bool value = GenericTypeConverter.ToBool( input );
            return ConvertToShort( value );
        }
        if ( typeof( T ) == typeof( byte? ) )
            return GenericTypeConverter.ToNullableByte( input ).Value;
        if ( typeof( T ) == typeof( byte ) )
            return GenericTypeConverter.ToByte( input );
        if ( typeof( T ) == typeof( sbyte? ) )
            return GenericTypeConverter.ToNullableSByte( input ).Value;
        if ( typeof( T ) == typeof( sbyte ) )
            return GenericTypeConverter.ToSByte( input );
        if ( typeof( T ) == typeof( ushort? ) ) {
            ushort value = GenericTypeConverter.ToNullableUShort( input ).Value;
            return ConvertToShort( value );
        }
        if ( typeof( T ) == typeof( ushort ) ) {
            ushort value = GenericTypeConverter.ToUShort( input );
            return ConvertToShort( value );
        }
        if ( typeof( T ) == typeof( uint? ) ) {
            uint value = GenericTypeConverter.ToNullableUInt( input ).Value;
            return ConvertToShort( value );
        }
        if ( typeof( T ) == typeof( uint ) ) {
            uint value = GenericTypeConverter.ToUInt( input );
            return ConvertToShort( value );
        }
        if ( typeof( T ) == typeof( long? ) ) {
            long value = GenericTypeConverter.ToNullableLong( input ).Value;
            return ConvertToShort( value );
        }
        if ( typeof( T ) == typeof( long ) ) {
            long value = GenericTypeConverter.ToLong( input );
            return ConvertToShort( value );
        }
        if ( typeof( T ) == typeof( ulong? ) ) {
            ulong value = GenericTypeConverter.ToNullableULong( input ).Value;
            return ConvertToShort( value );
        }
        if ( typeof( T ) == typeof( ulong ) ) {
            ulong value = GenericTypeConverter.ToULong( input );
            return ConvertToShort( value );
        }
        if ( typeof( T ) == typeof( float? ) ) {
            float value = GenericTypeConverter.ToNullableFloat( input ).Value;
            return ConvertToShort( value );
        }
        if ( typeof( T ) == typeof( float ) ) {
            float value = GenericTypeConverter.ToFloat( input );
            return ConvertToShort( value );
        }
        if ( typeof( T ) == typeof( double? ) ) {
            double value = GenericTypeConverter.ToNullableDouble( input ).Value;
            return ConvertToShort( value );
        }
        if ( typeof( T ) == typeof( double ) ) {
            double value = GenericTypeConverter.ToDouble( input );
            return ConvertToShort( value );
        }
        if ( typeof( T ) == typeof( decimal? ) ) {
            decimal value = GenericTypeConverter.ToNullableDecimal( input ).Value;
            return ConvertToShort( value );
        }
        if ( typeof( T ) == typeof( decimal ) ) {
            decimal value = GenericTypeConverter.ToDecimal( input );
            return ConvertToShort( value );
        }
        return null;
    }

    /// <summary>
    /// 将char转换为short?
    /// </summary>
    private static short? ConvertToShort( char value ) {
        if ( value <= short.MaxValue )
            return (short)value;
        return null;
    }

    /// <summary>
    /// 将bool转换为short?
    /// </summary>
    private static short? ConvertToShort( bool value ) {
        return value ? (short)1 : (short)0;
    }

    /// <summary>
    /// 将ushort转换为short?
    /// </summary>
    private static short? ConvertToShort( ushort value ) {
        if ( value <= short.MaxValue )
            return (short)value;
        return null;
    }

    /// <summary>
    /// 将int转换为short?
    /// </summary>
    private static short? ConvertToShort( int value ) {
        if ( value >= short.MinValue && value <= short.MaxValue )
            return (short)value;
        return null;
    }

    /// <summary>
    /// 将uint转换为short?
    /// </summary>
    private static short? ConvertToShort( uint value ) {
        if ( value <= (uint)short.MaxValue )
            return (short)value;
        return null;
    }

    /// <summary>
    /// 将long转换为short?
    /// </summary>
    private static short? ConvertToShort( long value ) {
        if ( value >= short.MinValue && value <= short.MaxValue )
            return (short)value;
        return null;
    }

    /// <summary>
    /// 将ulong转换为short?
    /// </summary>
    private static short? ConvertToShort( ulong value ) {
        if ( value <= (ulong)short.MaxValue )
            return (short)value;
        return null;
    }

    /// <summary>
    /// 将float转换为short?
    /// </summary>
    private static short? ConvertToShort( float value ) {
        float trunc = MathF.Truncate( value );
        if ( trunc >= short.MinValue && trunc <= short.MaxValue )
            return (short)trunc;
        return null;
    }

    /// <summary>
    /// 将double转换为short?
    /// </summary>
    private static short? ConvertToShort( double value ) {
        double trunc = Math.Truncate( value );
        if ( trunc >= short.MinValue && trunc <= short.MaxValue )
            return (short)trunc;
        return null;
    }

    /// <summary>
    /// 将decimal转换为short?
    /// </summary>
    private static short? ConvertToShort( decimal value ) {
        decimal trunc = decimal.Truncate( value );
        if ( trunc >= short.MinValue && trunc <= short.MaxValue )
            return (short)trunc;
        return null;
    }

    /// <summary>
    /// 转换为可空16位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static short? ToShortOrNull( ReadOnlySpan<char> input ) {
        return CharSpanParser.TryParse<short>( input, out short parsed ) ? parsed : null;
    }

    /// <summary>
    /// 转换为可空16位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static short? ToShortOrNull( ReadOnlySpan<byte> input, bool isLittleEndian = true ) {
        return BufferConvert.ReadInt16OrNull( input, isLittleEndian );
    }

    #endregion

    #region ToUInt16

    /// <summary>
    /// 转换为 16 位无符号整数
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static ushort ToUInt16<T>( T input ) {
        return ToUShortOrNull( input ) ?? 0;
    }

    /// <summary>
    /// 转换为 16 位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static ushort ToUInt16( ReadOnlySpan<char> input ) {
        return ToUInt16OrNull( input ) ?? 0;
    }

    /// <summary>
    /// 转换为 16 位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序，默认值: true</param>
    public static ushort ToUInt16( ReadOnlySpan<byte> input, bool isLittleEndian = true ) {
        return ToUInt16OrNull( input, isLittleEndian ) ?? 0;
    }

    /// <summary>
    /// 转换为 16 位无符号整数
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static ushort ToUShort<T>( T input ) {
        return ToUInt16( input );
    }

    /// <summary>
    /// 转换为 16 位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static ushort ToUShort( ReadOnlySpan<char> input ) {
        return ToUInt16( input );
    }

    /// <summary>
    /// 转换为 16 位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序，默认值: true</param>
    public static ushort ToUShort( ReadOnlySpan<byte> input, bool isLittleEndian = true ) {
        return ToUInt16( input, isLittleEndian );
    }

    #endregion

    #region ToUInt16OrNull

    /// <summary>
    /// 转换为16位可空无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static ushort? ToUInt16OrNull<T>( T input ) {
        return ToUShortOrNull( input );
    }

    /// <summary>
    /// 转换为可空16位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static ushort? ToUInt16OrNull( ReadOnlySpan<char> input ) {
        return ToUShortOrNull( input );
    }

    /// <summary>
    /// 转换为可空16位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static ushort? ToUInt16OrNull( ReadOnlySpan<byte> input, bool isLittleEndian = true ) {
        return ToUShortOrNull( input, isLittleEndian );
    }

    /// <summary>
    /// 转换为可空16位无符号整数
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static ushort? ToUShortOrNull<T>( T input ) {
        if ( input == null )
            return null;
        if ( typeof( T ) == typeof( ushort ) )
            return GenericTypeConverter.ToUShort( input );
        if ( typeof( T ) == typeof( ushort? ) )
            return GenericTypeConverter.ToNullableUShort( input );
        if ( typeof( T ) == typeof( int ) ) {
            int value = GenericTypeConverter.ToInt( input );
            return ConvertToUShort( value );
        }
        if ( typeof( T ) == typeof( int? ) ) {
            int value = GenericTypeConverter.ToNullableInt( input ).Value;
            return ConvertToUShort( value );
        }
        if ( typeof( T ) == typeof( string ) ) {
            string value = GenericTypeConverter.ToString( input );
            return CharSpanParser.Parse<ushort?>( value );
        }
        if ( typeof( T ) == typeof( char ) ) {
            char value = GenericTypeConverter.ToChar( input );
            return ConvertToUShort( value );
        }
        if ( TypeMeta<T>.IsEnum ) {
            var value = EnumHelper.GetValue( input );
            return value.HasValue ? ConvertToUShort( value.Value ) : null;
        }
        if ( typeof( T ).IsValueType == false )
            return ToUShortOrNullFromObject( input );
        return ToUShortOrNullRest( input );
    }

    /// <summary>
    /// 转换为可空16位无符号整数
    /// </summary>
    private static ushort? ToUShortOrNullRest<T>( T input ) {
        if ( typeof( T ) == typeof( bool? ) ) {
            bool value = GenericTypeConverter.ToNullableBool( input ).Value;
            return ConvertToUShort( value );
        }
        if ( typeof( T ) == typeof( bool ) ) {
            bool value = GenericTypeConverter.ToBool( input );
            return ConvertToUShort( value );
        }
        if ( typeof( T ) == typeof( byte? ) )
            return GenericTypeConverter.ToNullableByte( input ).Value;
        if ( typeof( T ) == typeof( byte ) )
            return GenericTypeConverter.ToByte( input );
        if ( typeof( T ) == typeof( sbyte? ) ) {
            sbyte value = GenericTypeConverter.ToNullableSByte( input ).Value;
            return ConvertToUShort( value );
        }
        if ( typeof( T ) == typeof( sbyte ) ) {
            sbyte value = GenericTypeConverter.ToSByte( input );
            return ConvertToUShort( value );
        }
        if ( typeof( T ) == typeof( short? ) ) {
            short value = GenericTypeConverter.ToNullableShort( input ).Value;
            return ConvertToUShort( value );
        }
        if ( typeof( T ) == typeof( short ) ) {
            short value = GenericTypeConverter.ToShort( input );
            return ConvertToUShort( value );
        }
        if ( typeof( T ) == typeof( uint? ) ) {
            uint value = GenericTypeConverter.ToNullableUInt( input ).Value;
            return ConvertToUShort( value );
        }
        if ( typeof( T ) == typeof( uint ) ) {
            uint value = GenericTypeConverter.ToUInt( input );
            return ConvertToUShort( value );
        }
        if ( typeof( T ) == typeof( long? ) ) {
            long value = GenericTypeConverter.ToNullableLong( input ).Value;
            return ConvertToUShort( value );
        }
        if ( typeof( T ) == typeof( long ) ) {
            long value = GenericTypeConverter.ToLong( input );
            return ConvertToUShort( value );
        }
        if ( typeof( T ) == typeof( ulong? ) ) {
            ulong value = GenericTypeConverter.ToNullableULong( input ).Value;
            return ConvertToUShort( value );
        }
        if ( typeof( T ) == typeof( ulong ) ) {
            ulong value = GenericTypeConverter.ToULong( input );
            return ConvertToUShort( value );
        }
        if ( typeof( T ) == typeof( float? ) ) {
            float value = GenericTypeConverter.ToNullableFloat( input ).Value;
            return ConvertToUShort( value );
        }
        if ( typeof( T ) == typeof( float ) ) {
            float value = GenericTypeConverter.ToFloat( input );
            return ConvertToUShort( value );
        }
        if ( typeof( T ) == typeof( double? ) ) {
            double value = GenericTypeConverter.ToNullableDouble( input ).Value;
            return ConvertToUShort( value );
        }
        if ( typeof( T ) == typeof( double ) ) {
            double value = GenericTypeConverter.ToDouble( input );
            return ConvertToUShort( value );
        }
        if ( typeof( T ) == typeof( decimal? ) ) {
            decimal value = GenericTypeConverter.ToNullableDecimal( input ).Value;
            return ConvertToUShort( value );
        }
        if ( typeof( T ) == typeof( decimal ) ) {
            decimal value = GenericTypeConverter.ToDecimal( input );
            return ConvertToUShort( value );
        }
        return null;
    }

    /// <summary>
    /// 将char转换为ushort?
    /// </summary>
    private static ushort? ConvertToUShort( char value ) {
        return value;
    }

    /// <summary>
    /// 将bool转换为ushort?
    /// </summary>
    private static ushort? ConvertToUShort( bool value ) {
        return value ? (ushort)1 : (ushort)0;
    }

    /// <summary>
    /// 将sbyte转换为ushort?
    /// </summary>
    private static ushort? ConvertToUShort( sbyte value ) {
        if ( value >= 0 )
            return (ushort)value;
        return null;
    }

    /// <summary>
    /// 将short转换为ushort?
    /// </summary>
    private static ushort? ConvertToUShort( short value ) {
        if ( value >= 0 )
            return (ushort)value;
        return null;
    }

    /// <summary>
    /// 将int转换为ushort?
    /// </summary>
    private static ushort? ConvertToUShort( int value ) {
        if ( value >= ushort.MinValue && value <= ushort.MaxValue )
            return (ushort)value;
        return null;
    }

    /// <summary>
    /// 将uint转换为ushort?
    /// </summary>
    private static ushort? ConvertToUShort( uint value ) {
        if ( value <= ushort.MaxValue )
            return (ushort)value;
        return null;
    }

    /// <summary>
    /// 将long转换为ushort?
    /// </summary>
    private static ushort? ConvertToUShort( long value ) {
        if ( value >= ushort.MinValue && value <= ushort.MaxValue )
            return (ushort)value;
        return null;
    }

    /// <summary>
    /// 将ulong转换为ushort?
    /// </summary>
    private static ushort? ConvertToUShort( ulong value ) {
        if ( value <= ushort.MaxValue )
            return (ushort)value;
        return null;
    }

    /// <summary>
    /// 将float转换为ushort?
    /// </summary>
    private static ushort? ConvertToUShort( float value ) {
        float trunc = MathF.Truncate( value );
        if ( trunc >= ushort.MinValue && trunc <= ushort.MaxValue )
            return (ushort)trunc;
        return null;
    }

    /// <summary>
    /// 将double转换为ushort?
    /// </summary>
    private static ushort? ConvertToUShort( double value ) {
        double trunc = Math.Truncate( value );
        if ( trunc >= ushort.MinValue && trunc <= ushort.MaxValue )
            return (ushort)trunc;
        return null;
    }

    /// <summary>
    /// 将decimal转换为ushort?
    /// </summary>
    private static ushort? ConvertToUShort( decimal value ) {
        decimal trunc = decimal.Truncate( value );
        if ( trunc >= ushort.MinValue && trunc <= ushort.MaxValue )
            return (ushort)trunc;
        return null;
    }

    /// <summary>
    /// 转换为可空16位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static ushort? ToUShortOrNull( ReadOnlySpan<char> input ) {
        return CharSpanParser.TryParse<ushort>( input, out ushort parsed ) ? parsed : null;
    }

    /// <summary>
    /// 转换为可空16位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static ushort? ToUShortOrNull( ReadOnlySpan<byte> input, bool isLittleEndian = true ) {
        return BufferConvert.ReadUInt16OrNull( input, isLittleEndian );
    }

    #endregion    

    #region ToInt32

    /// <summary>
    /// 转换为 32 位有符号整数
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static int ToInt32<T>( T input ) {
        return ToIntOrNull( input ) ?? 0;
    }

    /// <summary>
    /// 转换为 32 位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static int ToInt32( string input ) {
        return ToIntOrNull( input ) ?? 0;
    }

    /// <summary>
    /// 转换为 32 位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static int ToInt32( ReadOnlySpan<char> input ) {
        return ToIntOrNull( input ) ?? 0;
    }

    /// <summary>
    /// 转换为 32 位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序，默认值: true</param>
    public static int ToInt32( ReadOnlySpan<byte> input, bool isLittleEndian = true ) {
        return ToIntOrNull( input, isLittleEndian ) ?? 0;
    }

    /// <summary>
    /// 转换为 32 位有符号整数
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static int ToInt<T>( T input ) {
        return ToIntOrNull( input ) ?? 0;
    }

    /// <summary>
    /// 转换为 32 位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static int ToInt( string input ) {
        return ToIntOrNull( input ) ?? 0;
    }

    /// <summary>
    /// 转换为 32 位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static int ToInt( ReadOnlySpan<char> input ) {
        return ToIntOrNull( input ) ?? 0;
    }

    /// <summary>
    /// 转换为 32 位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序，默认值: true</param>
    public static int ToInt( ReadOnlySpan<byte> input, bool isLittleEndian = true ) {
        return ToIntOrNull( input, isLittleEndian ) ?? 0;
    }

    #endregion

    #region ToInt32OrNull

    /// <summary>
    /// 转换为32位可空有符号整数
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static int? ToInt32OrNull<T>( T input ) {
        return ToIntOrNull( input );
    }

    /// <summary>
    /// 转换为可空32位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static int? ToInt32OrNull( string input ) {
        return ToIntOrNull( input );
    }

    /// <summary>
    /// 转换为可空32位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static int? ToInt32OrNull( ReadOnlySpan<char> input ) {
        return ToIntOrNull( input );
    }

    /// <summary>
    /// 转换为可空32位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static int? ToInt32OrNull( ReadOnlySpan<byte> input, bool isLittleEndian = true ) {
        return ToIntOrNull( input, isLittleEndian );
    }

    /// <summary>
    /// 转换为可空32位有符号整数
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static int? ToIntOrNull<T>( T input ) {
        if ( input == null )
            return null;
        if ( typeof( T ) == typeof( object ) )
            return ToIntOrNullFromObject( input );
        if ( typeof( T ) == typeof( int ) )
            return GenericTypeConverter.ToInt( input );
        if ( typeof( T ) == typeof( int? ) )
            return GenericTypeConverter.ToNullableInt( input );
        if ( typeof( T ) == typeof( string ) ) {
            string value = GenericTypeConverter.ToString( input );
            return CharSpanParser.ParseInt32OrNull( value );
        }
        if ( typeof( T ) == typeof( double? ) ) {
            double value = GenericTypeConverter.ToNullableDouble( input ).Value;
            return ConvertToInt( value );
        }
        if ( typeof( T ) == typeof( double ) ) {
            double value = GenericTypeConverter.ToDouble( input );
            return ConvertToInt( value );
        }
        if ( typeof( T ) == typeof( long ) ) {
            long value = GenericTypeConverter.ToLong( input );
            return ConvertToInt( value );
        }
        if ( typeof( T ) == typeof( long? ) ) {
            long value = GenericTypeConverter.ToNullableLong( input ).Value;
            return ConvertToInt( value );
        }
        if ( typeof( T ) == typeof( char ) ) {
            char value = GenericTypeConverter.ToChar( input );
            return ConvertToInt( value );
        }
        if ( TypeMeta<T>.IsEnum )
            return EnumHelper.GetValue( input );
        if ( typeof( T ).IsValueType == false )
            return ToIntOrNullFromObject( input );
        return ToIntOrNullRest( input );
    }

    /// <summary>
    /// 转换为可空32位有符号整数
    /// </summary>
    private static int? ToIntOrNullRest<T>( T input ) {
        if ( typeof( T ) == typeof( bool? ) ) {
            bool value = GenericTypeConverter.ToNullableBool( input ).Value;
            return ConvertToInt( value );
        }
        if ( typeof( T ) == typeof( bool ) ) {
            bool value = GenericTypeConverter.ToBool( input );
            return ConvertToInt( value );
        }
        if ( typeof( T ) == typeof( byte? ) )
            return GenericTypeConverter.ToNullableByte( input ).Value;
        if ( typeof( T ) == typeof( byte ) )
            return GenericTypeConverter.ToByte( input );
        if ( typeof( T ) == typeof( sbyte? ) )
            return GenericTypeConverter.ToNullableSByte( input ).Value;
        if ( typeof( T ) == typeof( sbyte ) )
            return GenericTypeConverter.ToSByte( input );
        if ( typeof( T ) == typeof( short? ) )
            return GenericTypeConverter.ToNullableShort( input ).Value;
        if ( typeof( T ) == typeof( short ) )
            return GenericTypeConverter.ToShort( input );
        if ( typeof( T ) == typeof( ushort? ) )
            return GenericTypeConverter.ToNullableUShort( input ).Value;
        if ( typeof( T ) == typeof( ushort ) )
            return GenericTypeConverter.ToUShort( input );
        if ( typeof( T ) == typeof( uint? ) ) {
            uint value = GenericTypeConverter.ToNullableUInt( input ).Value;
            return ConvertToInt( value );
        }
        if ( typeof( T ) == typeof( uint ) ) {
            uint value = GenericTypeConverter.ToUInt( input );
            return ConvertToInt( value );
        }
        if ( typeof( T ) == typeof( ulong? ) ) {
            ulong value = GenericTypeConverter.ToNullableULong( input ).Value;
            return ConvertToInt( value );
        }
        if ( typeof( T ) == typeof( ulong ) ) {
            ulong value = GenericTypeConverter.ToULong( input );
            return ConvertToInt( value );
        }
        if ( typeof( T ) == typeof( float? ) ) {
            float value = GenericTypeConverter.ToNullableFloat( input ).Value;
            return ConvertToInt( value );
        }
        if ( typeof( T ) == typeof( float ) ) {
            float value = GenericTypeConverter.ToFloat( input );
            return ConvertToInt( value );
        }        
        if ( typeof( T ) == typeof( decimal? ) ) {
            decimal value = GenericTypeConverter.ToNullableDecimal( input ).Value;
            return ConvertToInt( value );
        }
        if ( typeof( T ) == typeof( decimal ) ) {
            decimal value = GenericTypeConverter.ToDecimal( input );
            return ConvertToInt( value );
        }
        return null;
    }

    /// <summary>
    /// 将char转换为int?
    /// </summary>
    private static int? ConvertToInt( char value ) {
        return value;
    }

    /// <summary>
    /// 将bool转换为int?
    /// </summary>
    private static int? ConvertToInt( bool value ) {
        return value ? 1 : 0;
    }

    /// <summary>
    /// 将uint转换为int?
    /// </summary>
    private static int? ConvertToInt( uint value ) {
        if ( value <= int.MaxValue )
            return (int)value;
        return null;
    }

    /// <summary>
    /// 将long转换为int?
    /// </summary>
    private static int? ConvertToInt( long value ) {
        if ( value >= int.MinValue && value <= int.MaxValue )
            return (int)value;
        return null;
    }

    /// <summary>
    /// 将ulong转换为int?
    /// </summary>
    private static int? ConvertToInt( ulong value ) {
        if ( value <= int.MaxValue )
            return (int)value;
        return null;
    }

    /// <summary>
    /// 将float转换为int?
    /// </summary>
    private static int? ConvertToInt( float value ) {
        float trunc = MathF.Truncate( value );
        if ( trunc >= -2147483648f && trunc < 2147483648f )
            return (int)trunc;
        return null;
    }

    /// <summary>
    /// 将double转换为int?
    /// </summary>
    private static int? ConvertToInt( double value ) {
        double trunc = Math.Truncate( value );
        if ( trunc >= int.MinValue && trunc <= int.MaxValue )
            return (int)trunc;
        return null;
    }

    /// <summary>
    /// 将decimal转换为int?
    /// </summary>
    private static int? ConvertToInt( decimal value ) {
        decimal trunc = decimal.Truncate( value );
        if ( trunc >= int.MinValue && trunc <= int.MaxValue )
            return (int)trunc;
        return null;
    }

    /// <summary>
    /// 转换为可空32位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static int? ToIntOrNull( string input ) {
        if ( input == null )
            return null;
        return CharSpanParser.ParseInt32OrNull( input );
    }

    /// <summary>
    /// 转换为可空32位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static int? ToIntOrNull( ReadOnlySpan<char> input ) {
        return CharSpanParser.ParseInt32OrNull( input );
    }

    /// <summary>
    /// 转换为可空32位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static int? ToIntOrNull( ReadOnlySpan<byte> input, bool isLittleEndian = true ) {
        return BufferConvert.ReadInt32OrNull( input, isLittleEndian );
    }

    #endregion

    #region ToUInt32

    /// <summary>
    /// 转换为 32 位无符号整数
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static uint ToUInt32<T>( T input ) {
        return ToUInt32OrNull( input ) ?? 0U;
    }

    /// <summary>
    /// 转换为 32 位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static uint ToUInt32( ReadOnlySpan<char> input ) {
        return ToUInt32OrNull( input ) ?? 0U;
    }

    /// <summary>
    /// 转换为 32 位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序，默认值: true</param>
    public static uint ToUInt32( ReadOnlySpan<byte> input, bool isLittleEndian = true ) {
        return ToUInt32OrNull( input, isLittleEndian ) ?? 0U;
    }

    /// <summary>
    /// 转换为 32 位无符号整数
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static uint ToUInt<T>( T input ) {
        return ToUInt32( input );
    }

    /// <summary>
    /// 转换为 32 位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static uint ToUInt( ReadOnlySpan<char> input ) {
        return ToUInt32( input );
    }

    /// <summary>
    /// 转换为 32 位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序，默认值: true</param>
    public static uint ToUInt( ReadOnlySpan<byte> input, bool isLittleEndian = true ) {
        return ToUInt32( input, isLittleEndian );
    }

    #endregion

    #region ToUInt32OrNull

    /// <summary>
    /// 转换为可空32位无符号整数
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static uint? ToUInt32OrNull<T>( T input ) {
        return ToUIntOrNull( input );
    }

    /// <summary>
    /// 转换为可空32位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static uint? ToUInt32OrNull( ReadOnlySpan<char> input ) {
        return ToUIntOrNull( input );
    }

    /// <summary>
    /// 转换为可空32位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static uint? ToUInt32OrNull( ReadOnlySpan<byte> input, bool isLittleEndian = true ) {
        return ToUIntOrNull( input, isLittleEndian );
    }

    /// <summary>
    /// 转换为可空32位无符号整数
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static uint? ToUIntOrNull<T>( T input ) {
        if ( input == null )
            return null;
        if ( typeof( T ) == typeof( uint ) )
            return GenericTypeConverter.ToUInt( input );
        if ( typeof( T ) == typeof( uint? ) )
            return GenericTypeConverter.ToNullableUInt( input );
        if ( typeof( T ) == typeof( int ) ) {
            int value = GenericTypeConverter.ToInt( input );
            return ConvertToUInt( value );
        }
        if ( typeof( T ) == typeof( int? ) ) {
            int value = GenericTypeConverter.ToNullableInt( input ).Value;
            return ConvertToUInt( value );
        }
        if ( typeof( T ) == typeof( string ) ) {
            string value = GenericTypeConverter.ToString( input );
            return CharSpanParser.Parse<uint?>( value );
        }
        if ( typeof( T ) == typeof( char ) ) {
            char value = GenericTypeConverter.ToChar( input );
            return ConvertToUInt( value );
        }
        if ( TypeMeta<T>.IsEnum ) {
            ulong? value = EnumHelper.GetULongValue( input );
            return value.HasValue ? ConvertToUInt( value.Value ) : null;
        }
        if ( typeof( T ).IsValueType == false )
            return ToUIntOrNullFromObject( input );
        return ToUIntOrNullRest( input );
    }

    /// <summary>
    /// 转换为可空32位无符号整数
    /// </summary>
    private static uint? ToUIntOrNullRest<T>( T input ) {
        if ( typeof( T ) == typeof( bool? ) ) {
            bool value = GenericTypeConverter.ToNullableBool( input ).Value;
            return ConvertToUInt( value );
        }
        if ( typeof( T ) == typeof( bool ) ) {
            bool value = GenericTypeConverter.ToBool( input );
            return ConvertToUInt( value );
        }
        if ( typeof( T ) == typeof( byte? ) )
            return GenericTypeConverter.ToNullableByte( input ).Value;
        if ( typeof( T ) == typeof( byte ) )
            return GenericTypeConverter.ToByte( input );
        if ( typeof( T ) == typeof( sbyte? ) ) {
            sbyte value = GenericTypeConverter.ToNullableSByte( input ).Value;
            return ConvertToUInt( value );
        }
        if ( typeof( T ) == typeof( sbyte ) ) {
            sbyte value = GenericTypeConverter.ToSByte( input );
            return ConvertToUInt( value );
        }
        if ( typeof( T ) == typeof( short? ) ) {
            short value = GenericTypeConverter.ToNullableShort( input ).Value;
            return ConvertToUInt( value );
        }
        if ( typeof( T ) == typeof( short ) ) {
            short value = GenericTypeConverter.ToShort( input );
            return ConvertToUInt( value );
        }
        if ( typeof( T ) == typeof( ushort? ) )
            return GenericTypeConverter.ToNullableUShort( input ).Value;
        if ( typeof( T ) == typeof( ushort ) )
            return GenericTypeConverter.ToUShort( input );
        if ( typeof( T ) == typeof( long? ) ) {
            long value = GenericTypeConverter.ToNullableLong( input ).Value;
            return ConvertToUInt( value );
        }
        if ( typeof( T ) == typeof( long ) ) {
            long value = GenericTypeConverter.ToLong( input );
            return ConvertToUInt( value );
        }
        if ( typeof( T ) == typeof( ulong? ) ) {
            ulong value = GenericTypeConverter.ToNullableULong( input ).Value;
            return ConvertToUInt( value );
        }
        if ( typeof( T ) == typeof( ulong ) ) {
            ulong value = GenericTypeConverter.ToULong( input );
            return ConvertToUInt( value );
        }
        if ( typeof( T ) == typeof( float? ) ) {
            float value = GenericTypeConverter.ToNullableFloat( input ).Value;
            return ConvertToUInt( value );
        }
        if ( typeof( T ) == typeof( float ) ) {
            float value = GenericTypeConverter.ToFloat( input );
            return ConvertToUInt( value );
        }
        if ( typeof( T ) == typeof( double? ) ) {
            double value = GenericTypeConverter.ToNullableDouble( input ).Value;
            return ConvertToUInt( value );
        }
        if ( typeof( T ) == typeof( double ) ) {
            double value = GenericTypeConverter.ToDouble( input );
            return ConvertToUInt( value );
        }
        if ( typeof( T ) == typeof( decimal? ) ) {
            decimal value = GenericTypeConverter.ToNullableDecimal( input ).Value;
            return ConvertToUInt( value );
        }
        if ( typeof( T ) == typeof( decimal ) ) {
            decimal value = GenericTypeConverter.ToDecimal( input );
            return ConvertToUInt( value );
        }
        return null;
    }

    /// <summary>
    /// 将char转换为uint?
    /// </summary>
    private static uint? ConvertToUInt( char value ) {
        return value;
    }

    /// <summary>
    /// 将bool转换为uint?
    /// </summary>
    private static uint? ConvertToUInt( bool value ) {
        return value ? 1U : 0U;
    }

    /// <summary>
    /// 将sbyte转换为 uint?
    /// </summary>
    private static uint? ConvertToUInt( sbyte value ) {
        if ( value >= 0 )
            return (uint)value;
        return null;
    }

    /// <summary>
    /// 将short转换为 uint?
    /// </summary>
    private static uint? ConvertToUInt( short value ) {
        if ( value >= 0 )
            return (uint)value;
        return null;
    }

    /// <summary>
    /// 将int转换为 uint?
    /// </summary>
    private static uint? ConvertToUInt( int value ) {
        if ( value >= 0 )
            return (uint)value;
        return null;
    }

    /// <summary>
    /// 将long转换为 uint?
    /// </summary>
    private static uint? ConvertToUInt( long value ) {
        if ( value >= 0 && value <= uint.MaxValue )
            return (uint)value;
        return null;
    }

    /// <summary>
    /// 将ulong转换为 uint?
    /// </summary>
    private static uint? ConvertToUInt( ulong value ) {
        if ( value <= uint.MaxValue )
            return (uint)value;
        return null;
    }

    /// <summary>
    /// 将float转换为 uint?
    /// </summary>
    private static uint? ConvertToUInt( float value ) {
        float trunc = MathF.Truncate( value );
        if ( trunc >= 0 && trunc < 4294967296f )
            return (uint)trunc;
        return null;
    }

    /// <summary>
    /// 将double转换为 uint?
    /// </summary>
    private static uint? ConvertToUInt( double value ) {
        double trunc = Math.Truncate( value );
        if ( trunc >= 0 && trunc <= uint.MaxValue )
            return (uint)trunc;
        return null;
    }

    /// <summary>
    /// 将decimal转换为 uint?
    /// </summary>
    private static uint? ConvertToUInt( decimal value ) {
        decimal trunc = decimal.Truncate( value );
        if ( trunc >= 0 && trunc <= uint.MaxValue )
            return (uint)trunc;
        return null;
    }

    /// <summary>
    /// 转换为可空32位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static uint? ToUIntOrNull( ReadOnlySpan<char> input ) {
        return CharSpanParser.TryParse<uint>( input, out uint parsed ) ? parsed : null;
    }

    /// <summary>
    /// 转换为可空32位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static uint? ToUIntOrNull( ReadOnlySpan<byte> input, bool isLittleEndian = true ) {
        return BufferConvert.ReadUInt32OrNull( input, isLittleEndian );
    }

    #endregion

    #region ToInt64

    /// <summary>
    /// 转换为 64 位有符号整数
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static long ToInt64<T>( T input ) {
        return ToInt64OrNull( input ) ?? 0;
    }

    /// <summary>
    /// 转换为 64 位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static long ToInt64( ReadOnlySpan<char> input ) {
        return ToInt64OrNull( input ) ?? 0;
    }

    /// <summary>
    /// 转换为 64 位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序，默认值: true</param>
    public static long ToInt64( ReadOnlySpan<byte> input, bool isLittleEndian = true ) {
        return ToInt64OrNull( input, isLittleEndian ) ?? 0;
    }

    /// <summary>
    /// 转换为 64 位有符号整数
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static long ToLong<T>( T input ) {
        return ToInt64( input );
    }

    /// <summary>
    /// 转换为 64 位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static long ToLong( ReadOnlySpan<char> input ) {
        return ToInt64( input );
    }

    /// <summary>
    /// 转换为 64 位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序，默认值: true</param>
    public static long ToLong( ReadOnlySpan<byte> input, bool isLittleEndian = true ) {
        return ToInt64( input, isLittleEndian );
    }

    #endregion

    #region ToInt64OrNull

    /// <summary>
    /// 转换为64位可空有符号整数
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static long? ToInt64OrNull<T>( T input ) {
        return ToLongOrNull( input );
    }

    /// <summary>
    /// 转换为可空64位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static long? ToInt64OrNull( ReadOnlySpan<char> input ) {
        return ToLongOrNull( input );
    }

    /// <summary>
    /// 转换为可空64位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static long? ToInt64OrNull( ReadOnlySpan<byte> input, bool isLittleEndian = true ) {
        return ToLongOrNull( input, isLittleEndian );
    }

    /// <summary>
    /// 转换为可空64位有符号整数
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static long? ToLongOrNull<T>( T input ) {
        if ( input == null )
            return null;
        if ( typeof( T ) == typeof( long ) )
            return GenericTypeConverter.ToLong( input );
        if ( typeof( T ) == typeof( long? ) )
            return GenericTypeConverter.ToNullableLong( input ).Value;
        if ( typeof( T ) == typeof( int ) )
            return GenericTypeConverter.ToInt( input );
        if ( typeof( T ) == typeof( int? ) )
            return GenericTypeConverter.ToNullableInt( input ).Value;
        if ( typeof( T ) == typeof( string ) ) {
            string value = GenericTypeConverter.ToString( input );
            return CharSpanParser.Parse<long?>( value );
        }
        if ( typeof( T ) == typeof( char ) ) {
            char value = GenericTypeConverter.ToChar( input );
            return ConvertToLong( value );
        }
        if ( TypeMeta<T>.IsEnum )
            return EnumHelper.GetLongValue( input );
        if ( typeof( T ).IsValueType == false )
            return ToLongOrNullFromObject( input );
        return ToLongOrNullRest( input );
    }

    /// <summary>
    /// 转换为可空64位有符号整数
    /// </summary>
    private static long? ToLongOrNullRest<T>( T input ) {
        if ( typeof( T ) == typeof( bool? ) ) {
            bool value = GenericTypeConverter.ToNullableBool( input ).Value;
            return ConvertToLong( value );
        }
        if ( typeof( T ) == typeof( bool ) ) {
            bool value = GenericTypeConverter.ToBool( input );
            return ConvertToLong( value );
        }
        if ( typeof( T ) == typeof( byte? ) )
            return GenericTypeConverter.ToNullableByte( input ).Value;
        if ( typeof( T ) == typeof( byte ) )
            return GenericTypeConverter.ToByte( input );
        if ( typeof( T ) == typeof( sbyte? ) )
            return GenericTypeConverter.ToNullableSByte( input ).Value;
        if ( typeof( T ) == typeof( sbyte ) )
            return GenericTypeConverter.ToSByte( input );
        if ( typeof( T ) == typeof( short? ) )
            return GenericTypeConverter.ToNullableShort( input ).Value;
        if ( typeof( T ) == typeof( short ) )
            return GenericTypeConverter.ToShort( input );
        if ( typeof( T ) == typeof( ushort? ) )
            return GenericTypeConverter.ToNullableUShort( input ).Value;
        if ( typeof( T ) == typeof( ushort ) )
            return GenericTypeConverter.ToUShort( input );
        if ( typeof( T ) == typeof( uint? ) )
            return GenericTypeConverter.ToNullableUInt( input ).Value;
        if ( typeof( T ) == typeof( uint ) )
            return GenericTypeConverter.ToUInt( input );
        if ( typeof( T ) == typeof( ulong? ) ) {
            ulong value = GenericTypeConverter.ToNullableULong( input ).Value;
            return ConvertToLong( value );
        }
        if ( typeof( T ) == typeof( ulong ) ) {
            ulong value = GenericTypeConverter.ToULong( input );
            return ConvertToLong( value );
        }
        if ( typeof( T ) == typeof( float? ) ) {
            float value = GenericTypeConverter.ToNullableFloat( input ).Value;
            return ConvertToLong( value );
        }
        if ( typeof( T ) == typeof( float ) ) {
            float value = GenericTypeConverter.ToFloat( input );
            return ConvertToLong( value );
        }
        if ( typeof( T ) == typeof( double? ) ) {
            double value = GenericTypeConverter.ToNullableDouble( input ).Value;
            return ConvertToLong( value );
        }
        if ( typeof( T ) == typeof( double ) ) {
            double value = GenericTypeConverter.ToDouble( input );
            return ConvertToLong( value );
        }
        if ( typeof( T ) == typeof( decimal? ) ) {
            decimal value = GenericTypeConverter.ToNullableDecimal( input ).Value;
            return ConvertToLong( value );
        }
        if ( typeof( T ) == typeof( decimal ) ) {
            decimal value = GenericTypeConverter.ToDecimal( input );
            return ConvertToLong( value );
        }
        return null;
    }

    /// <summary>
    /// 将char转换为long?
    /// </summary>
    private static long? ConvertToLong( char value ) {
        return value;
    }

    /// <summary>
    /// 将bool转换为long?
    /// </summary>
    private static long? ConvertToLong( bool value ) {
        return value ? 1L : 0L;
    }

    /// <summary>
    /// 将ulong转换为long?
    /// </summary>
    private static long? ConvertToLong( ulong value ) {
        if ( value <= long.MaxValue )
            return (long)value;
        return null;
    }

    /// <summary>
    /// 将float转换为long?
    /// </summary>
    private static long? ConvertToLong( float value ) {
        float trunc = MathF.Truncate( value );
        // 上界取 2^63 开区间:float 无法表示 long.MaxValue,必须排除 2^63 本身
        if ( trunc >= -9223372036854775808f && trunc < 9223372036854775808f )
            return (long)trunc;
        return null;
    }

    /// <summary>
    /// 将double转换为long?
    /// </summary>
    private static long? ConvertToLong( double value ) {
        double trunc = Math.Truncate( value );
        // 上界取 2^63 开区间,避免 2^63 通过检查后被 saturating cast 成 long.MaxValue
        if ( trunc >= -9223372036854775808d && trunc < 9223372036854775808d )
            return (long)trunc;
        return null;
    }

    /// <summary>
    /// 将decimal转换为long?
    /// </summary>
    private static long? ConvertToLong( decimal value ) {
        decimal trunc = decimal.Truncate( value );
        if ( trunc >= long.MinValue && trunc <= long.MaxValue )
            return (long)trunc;
        return null;
    }

    /// <summary>
    /// 转换为可空64位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static long? ToLongOrNull( ReadOnlySpan<char> input ) {
        return CharSpanParser.TryParse<long>( input, out long parsed ) ? parsed : null;
    }

    /// <summary>
    /// 转换为可空64位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static long? ToLongOrNull( ReadOnlySpan<byte> input, bool isLittleEndian = true ) {
        return BufferConvert.ReadInt64OrNull( input, isLittleEndian );
    }

    #endregion

    #region ToUInt64

    /// <summary>
    /// 转换为 64 位无符号整数
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static ulong ToUInt64<T>( T input ) {
        return ToUInt64OrNull( input ) ?? 0UL;
    }

    /// <summary>
    /// 转换为 64 位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static ulong ToUInt64( ReadOnlySpan<char> input ) {
        return ToUInt64OrNull( input ) ?? 0UL;
    }

    /// <summary>
    /// 转换为 64 位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序，默认值: true</param>
    public static ulong ToUInt64( ReadOnlySpan<byte> input, bool isLittleEndian = true ) {
        return ToUInt64OrNull( input, isLittleEndian ) ?? 0UL;
    }

    /// <summary>
    /// 转换为 64 位无符号整数
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static ulong ToULong<T>( T input ) {
        return ToUInt64( input );
    }

    /// <summary>
    /// 转换为 64 位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static ulong ToULong( ReadOnlySpan<char> input ) {
        return ToUInt64( input );
    }

    /// <summary>
    /// 转换为 64 位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序，默认值: true</param>
    public static ulong ToULong( ReadOnlySpan<byte> input, bool isLittleEndian = true ) {
        return ToUInt64( input, isLittleEndian );
    }

    #endregion

    #region ToUInt64OrNull

    /// <summary>
    /// 转换为可空64位无符号整数
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static ulong? ToUInt64OrNull<T>( T input ) {
        return ToULongOrNull( input );
    }

    /// <summary>
    /// 转换为可空64位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static ulong? ToUInt64OrNull( ReadOnlySpan<char> input ) {
        return ToULongOrNull( input );
    }

    /// <summary>
    /// 转换为可空64位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static ulong? ToUInt64OrNull( ReadOnlySpan<byte> input, bool isLittleEndian = true ) {
        return ToULongOrNull( input, isLittleEndian );
    }

    /// <summary>
    /// 转换为可空64位无符号整数
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static ulong? ToULongOrNull<T>( T input ) {
        if ( input == null )
            return null;
        if ( typeof( T ) == typeof( ulong ) )
            return GenericTypeConverter.ToULong( input );
        if ( typeof( T ) == typeof( ulong? ) )
            return GenericTypeConverter.ToNullableULong( input ).Value;
        if ( typeof( T ) == typeof( int ) ) {
            int value = GenericTypeConverter.ToInt( input );
            return ConvertToULong( value );
        }
        if ( typeof( T ) == typeof( int? ) ) {
            int value = GenericTypeConverter.ToNullableInt( input ).Value;
            return ConvertToULong( value );
        }
        if ( typeof( T ) == typeof( string ) ) {
            string value = GenericTypeConverter.ToString( input );
            return CharSpanParser.Parse<ulong?>( value );
        }
        if ( typeof( T ) == typeof( char ) ) {
            char value = GenericTypeConverter.ToChar( input );
            return ConvertToULong( value );
        }
        if ( TypeMeta<T>.IsEnum )
            return EnumHelper.GetULongValue( input );
        if ( typeof( T ).IsValueType == false )
            return ToULongOrNullFromObject( input );
        return ToULongOrNullRest( input );
    }

    /// <summary>
    /// 转换为可空64位无符号整数
    /// </summary>
    private static ulong? ToULongOrNullRest<T>( T input ) {
        if ( typeof( T ) == typeof( bool? ) ) {
            bool value = GenericTypeConverter.ToNullableBool( input ).Value;
            return ConvertToULong( value );
        }
        if ( typeof( T ) == typeof( bool ) ) {
            bool value = GenericTypeConverter.ToBool( input );
            return ConvertToULong( value );
        }
        if ( typeof( T ) == typeof( byte? ) )
            return GenericTypeConverter.ToNullableByte( input ).Value;
        if ( typeof( T ) == typeof( byte ) )
            return GenericTypeConverter.ToByte( input );
        if ( typeof( T ) == typeof( sbyte? ) ) {
            sbyte value = GenericTypeConverter.ToNullableSByte( input ).Value;
            return ConvertToULong( value );
        }
        if ( typeof( T ) == typeof( sbyte ) ) {
            sbyte value = GenericTypeConverter.ToSByte( input );
            return ConvertToULong( value );
        }
        if ( typeof( T ) == typeof( short? ) ) {
            short value = GenericTypeConverter.ToNullableShort( input ).Value;
            return ConvertToULong( value );
        }
        if ( typeof( T ) == typeof( short ) ) {
            short value = GenericTypeConverter.ToShort( input );
            return ConvertToULong( value );
        }
        if ( typeof( T ) == typeof( ushort? ) )
            return GenericTypeConverter.ToNullableUShort( input ).Value;
        if ( typeof( T ) == typeof( ushort ) )
            return GenericTypeConverter.ToUShort( input );
        if ( typeof( T ) == typeof( int? ) ) {
            int value = GenericTypeConverter.ToNullableInt( input ).Value;
            return ConvertToULong( value );
        }
        if ( typeof( T ) == typeof( int ) ) {
            int value = GenericTypeConverter.ToInt( input );
            return ConvertToULong( value );
        }
        if ( typeof( T ) == typeof( uint? ) )
            return GenericTypeConverter.ToNullableUInt( input ).Value;
        if ( typeof( T ) == typeof( uint ) )
            return GenericTypeConverter.ToUInt( input );
        if ( typeof( T ) == typeof( long? ) ) {
            long value = GenericTypeConverter.ToNullableLong( input ).Value;
            return ConvertToULong( value );
        }
        if ( typeof( T ) == typeof( long ) ) {
            long value = GenericTypeConverter.ToLong( input );
            return ConvertToULong( value );
        }
        if ( typeof( T ) == typeof( ulong? ) )
            return GenericTypeConverter.ToNullableULong( input ).Value;
        if ( typeof( T ) == typeof( ulong ) )
            return GenericTypeConverter.ToULong( input );
        if ( typeof( T ) == typeof( float? ) ) {
            float value = GenericTypeConverter.ToNullableFloat( input ).Value;
            return ConvertToULong( value );
        }
        if ( typeof( T ) == typeof( float ) ) {
            float value = GenericTypeConverter.ToFloat( input );
            return ConvertToULong( value );
        }
        if ( typeof( T ) == typeof( double? ) ) {
            double value = GenericTypeConverter.ToNullableDouble( input ).Value;
            return ConvertToULong( value );
        }
        if ( typeof( T ) == typeof( double ) ) {
            double value = GenericTypeConverter.ToDouble( input );
            return ConvertToULong( value );
        }
        if ( typeof( T ) == typeof( decimal? ) ) {
            decimal value = GenericTypeConverter.ToNullableDecimal( input ).Value;
            return ConvertToULong( value );
        }
        if ( typeof( T ) == typeof( decimal ) ) {
            decimal value = GenericTypeConverter.ToDecimal( input );
            return ConvertToULong( value );
        }
        return null;
    }

    /// <summary>
    /// 将 char 转换为 ulong?
    /// </summary>
    private static ulong? ConvertToULong( char value ) {
        return value;
    }

    /// <summary>
    /// 将bool转换为 ulong?
    /// </summary>
    private static ulong? ConvertToULong( bool value ) {
        return value ? 1UL : 0UL;
    }

    /// <summary>
    /// 将 sbyte 转换为 ulong?
    /// </summary>
    private static ulong? ConvertToULong( sbyte value ) {
        if ( value >= 0 )
            return (ulong)value;
        return null;
    }

    /// <summary>
    /// 将 short 转换为 ulong?
    /// </summary>
    private static ulong? ConvertToULong( short value ) {
        if ( value >= 0 )
            return (ulong)value;
        return null;
    }

    /// <summary>
    /// 将 int 转换为 ulong?
    /// </summary>
    private static ulong? ConvertToULong( int value ) {
        if ( value >= 0 )
            return (ulong)value;
        return null;
    }

    /// <summary>
    /// 将 long 转换为 ulong?
    /// </summary>
    private static ulong? ConvertToULong( long value ) {
        if ( value >= 0 )
            return (ulong)value;
        return null;
    }

    /// <summary>
    /// 将 float 转换为 ulong?
    /// </summary>
    private static ulong? ConvertToULong( float value ) {
        float trunc = MathF.Truncate( value );
        if ( trunc >= 0 && trunc < 18446744073709551616f )
            return (ulong)trunc;
        return null;
    }

    /// <summary>
    /// 将 double 转换为 ulong?
    /// </summary>
    private static ulong? ConvertToULong( double value ) {
        double trunc = Math.Truncate( value );
        if ( trunc >= 0 && trunc < 18446744073709551616d )
            return (ulong)trunc;
        return null;
    }

    /// <summary>
    /// 将 decimal 转换为 ulong?
    /// </summary>
    private static ulong? ConvertToULong( decimal value ) {
        decimal trunc = decimal.Truncate( value );
        if ( trunc >= 0 && trunc <= ulong.MaxValue )
            return (ulong)trunc;
        return null;
    }

    /// <summary>
    /// 转换为可空64位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static ulong? ToULongOrNull( ReadOnlySpan<char> input ) {
        return CharSpanParser.TryParse<ulong>( input, out ulong parsed ) ? parsed : null;
    }

    /// <summary>
    /// 转换为可空64位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static ulong? ToULongOrNull( ReadOnlySpan<byte> input, bool isLittleEndian = true ) {
        return BufferConvert.ReadUInt64OrNull( input, isLittleEndian );
    }

    #endregion  

    #region ToSingle

    /// <summary>
    /// 转换为 32 位单精度浮点数
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="digits">保留的小数位数，采用四舍五入, 值为 null 时保持原值</param>
    [EnumParse]
    public static float ToSingle<T>( T input, int? digits = null ) {
        return ToSingleOrNull( input, digits ) ?? 0f;
    }

    /// <summary>
    /// 转换为 32 位单精度浮点数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="digits">保留的小数位数，采用四舍五入, 值为 null 时保持原值</param>
    public static float ToSingle( ReadOnlySpan<char> input, int? digits = null ) {
        return ToSingleOrNull( input, digits ) ?? 0f;
    }

    /// <summary>
    /// 转换为 32 位单精度浮点数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序，默认值: true</param>
    /// <param name="digits">保留的小数位数，采用四舍五入, 值为 null 时保持原值</param>
    public static float ToSingle( ReadOnlySpan<byte> input, bool isLittleEndian = true, int? digits = null ) {
        return ToSingleOrNull( input, isLittleEndian, digits ) ?? 0f;
    }

    /// <summary>
    /// 转换为 32 位单精度浮点数
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="digits">保留的小数位数，采用四舍五入, 值为 null 时保持原值</param>
    [EnumParse]
    public static float ToFloat<T>( T input, int? digits = null ) {
        return ToSingle( input, digits );
    }

    /// <summary>
    /// 转换为 32 位单精度浮点数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="digits">保留的小数位数，采用四舍五入, 值为 null 时保持原值</param>
    public static float ToFloat( ReadOnlySpan<char> input, int? digits = null ) {
        return ToSingle( input, digits );
    }

    /// <summary>
    /// 转换为 32 位单精度浮点数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序，默认值: true</param>
    /// <param name="digits">保留的小数位数，采用四舍五入, 值为 null 时保持原值</param>
    public static float ToFloat( ReadOnlySpan<byte> input, bool isLittleEndian = true, int? digits = null ) {
        return ToSingle( input, isLittleEndian, digits );
    }

    #endregion

    #region ToSingleOrNull

    /// <summary>
    /// 转换为可空32位单精度浮点数
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="digits">保留的小数位数，采用四舍五入, 值为 null 时保持原值</param>
    [EnumParse]
    public static float? ToSingleOrNull<T>( T input, int? digits = null ) {
        return ToFloatOrNull( input, digits );
    }

    /// <summary>
    /// 转换为可空32位单精度浮点数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="digits">保留的小数位数，采用四舍五入, 值为 null 时保持原值</param>
    public static float? ToSingleOrNull( ReadOnlySpan<char> input, int? digits = null ) {
        return ToFloatOrNull( input, digits );
    }

    /// <summary>
    /// 转换为可空32位单精度浮点数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    /// <param name="digits">保留的小数位数，采用四舍五入, 值为 null 时保持原值</param>
    public static float? ToSingleOrNull( ReadOnlySpan<byte> input, bool isLittleEndian = true, int? digits = null ) {
        return ToFloatOrNull( input, isLittleEndian, digits );
    }

    /// <summary>
    /// 转换为可空32位单精度浮点数
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="digits">保留的小数位数，采用四舍五入, 值为 null 时保持原值</param>
    [EnumParse]
    public static float? ToFloatOrNull<T>( T input, int? digits = null ) {
        if ( input == null )
            return null;
        float? value;
        if ( typeof( T ) == typeof( float ) ) {
            value = GenericTypeConverter.ToFloat( input );
        } else if ( typeof( T ) == typeof( float? ) ) {
            value = GenericTypeConverter.ToNullableFloat( input );
        } else if ( typeof( T ) == typeof( string ) ) {
            string raw = GenericTypeConverter.ToString( input );
            value = CharSpanParser.Parse<float?>( raw );
        } else if ( typeof( T ) == typeof( double ) ) {
            double raw = GenericTypeConverter.ToDouble( input );
            value = ConvertToFloat( raw );
        } else if ( typeof( T ) == typeof( double? ) ) {
            double raw = GenericTypeConverter.ToNullableDouble( input ).Value;
            value = ConvertToFloat( raw );
        } else if ( typeof( T ) == typeof( int ) ) {
            value = GenericTypeConverter.ToInt( input );
        } else if ( typeof( T ) == typeof( int? ) ) {
            value = GenericTypeConverter.ToNullableInt( input ).Value;
        } else if ( typeof( T ) == typeof( char ) ) {
            value = ConvertToFloat( GenericTypeConverter.ToChar( input ) );
        } else if ( TypeMeta<T>.IsEnum ) {
            var raw = EnumHelper.GetRawValue( input );
            value = raw.HasValue ? (float)raw.Value : null;
        } else if ( typeof( T ).IsValueType == false ) {
            value = ToFloatOrNullFromObject( input );
        } else {
            value = ToFloatOrNullRest( input );
        }
        return Rounding( value, digits );
    }

    /// <summary>
    /// 转换为可空32位单精度浮点数
    /// </summary>
    private static float? ToFloatOrNullRest<T>( T input ) {
        if ( typeof( T ) == typeof( bool? ) ) {
            bool value = GenericTypeConverter.ToNullableBool( input ).Value;
            return ConvertToFloat( value );
        }
        if ( typeof( T ) == typeof( bool ) ) {
            bool value = GenericTypeConverter.ToBool( input );
            return ConvertToFloat( value );
        }
        if ( typeof( T ) == typeof( byte? ) )
            return GenericTypeConverter.ToNullableByte( input ).Value;
        if ( typeof( T ) == typeof( byte ) )
            return GenericTypeConverter.ToByte( input );
        if ( typeof( T ) == typeof( sbyte? ) )
            return GenericTypeConverter.ToNullableSByte( input ).Value;
        if ( typeof( T ) == typeof( sbyte ) )
            return GenericTypeConverter.ToSByte( input );
        if ( typeof( T ) == typeof( short? ) )
            return GenericTypeConverter.ToNullableShort( input ).Value;
        if ( typeof( T ) == typeof( short ) )
            return GenericTypeConverter.ToShort( input );
        if ( typeof( T ) == typeof( ushort? ) )
            return GenericTypeConverter.ToNullableUShort( input ).Value;
        if ( typeof( T ) == typeof( ushort ) )
            return GenericTypeConverter.ToUShort( input );
        if ( typeof( T ) == typeof( uint? ) )
            return GenericTypeConverter.ToNullableUInt( input ).Value;
        if ( typeof( T ) == typeof( uint ) )
            return GenericTypeConverter.ToUInt( input );
        if ( typeof( T ) == typeof( long? ) )
            return GenericTypeConverter.ToNullableLong( input ).Value;
        if ( typeof( T ) == typeof( long ) )
            return GenericTypeConverter.ToLong( input );
        if ( typeof( T ) == typeof( ulong? ) )
            return GenericTypeConverter.ToNullableULong( input ).Value;
        if ( typeof( T ) == typeof( ulong ) )
            return GenericTypeConverter.ToULong( input );
        if ( typeof( T ) == typeof( decimal? ) ) {
            decimal value = GenericTypeConverter.ToNullableDecimal( input ).Value;
            return (float)value;
        }
        if ( typeof( T ) == typeof( decimal ) ) {
            decimal value = GenericTypeConverter.ToDecimal( input );
            return (float)value;
        }
        return null;
    }

    /// <summary>
    /// 将char转换为 float?
    /// </summary>
    private static float? ConvertToFloat( char value ) {
        return value;
    }

    /// <summary>
    /// 将bool转换为 float?
    /// </summary>
    private static float? ConvertToFloat( bool value ) {
        return value ? 1f : 0f;
    }

    /// <summary>
    /// 将double转换为float?
    /// </summary>
    private static float? ConvertToFloat( double value ) {
        if ( value >= float.MinValue && value <= float.MaxValue )
            return (float)value;
        return null;
    }

    /// <summary>
    /// 四舍五入
    /// </summary>
    private static float? Rounding( float? value, int? digits ) {
        if ( value == null )
            return null;
        float result = value.Value;
        if ( float.IsInfinity( result ) || float.IsNaN( result ) )
            return null;
        if ( digits == null || digits < 0 )
            return value;
        int scale = digits.Value > 6 ? 6 : digits.Value;
        return float.Round( value.Value, scale, MidpointRounding.AwayFromZero );
    }

    /// <summary>
    /// 转换为可空32位单精度浮点数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="digits">保留的小数位数，采用四舍五入, 值为 null 时保持原值</param>
    public static float? ToFloatOrNull( ReadOnlySpan<char> input, int? digits = null ) {
        float? result = CharSpanParser.Parse<float?>( input );
        return Rounding( result, digits );
    }

    /// <summary>
    /// 转换为可空32位单精度浮点数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    /// <param name="digits">保留的小数位数，采用四舍五入, 值为 null 时保持原值</param>
    public static float? ToFloatOrNull( ReadOnlySpan<byte> input, bool isLittleEndian = true, int? digits = null ) {
        float? result = BufferConvert.ReadSingleOrNull( input, isLittleEndian );
        return Rounding( result, digits );
    }

    #endregion

    #region ToDouble

    /// <summary>
    /// 转换为 64 位双精度浮点数
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="digits">保留的小数位数，采用四舍五入, 值为 null 时保持原值</param>
    [EnumParse]
    public static double ToDouble<T>( T input, int? digits = null ) {
        return ToDoubleOrNull( input, digits ) ?? 0d;
    }

    /// <summary>
    /// 转换为 64 位双精度浮点数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="digits">保留的小数位数，采用四舍五入, 值为 null 时保持原值</param>
    public static double ToDouble( ReadOnlySpan<char> input, int? digits = null ) {
        return ToDoubleOrNull( input, digits ) ?? 0d;
    }

    /// <summary>
    /// 转换为 64 位双精度浮点数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序，默认值: true</param>
    /// <param name="digits">保留的小数位数，采用四舍五入, 值为 null 时保持原值</param>
    public static double ToDouble( ReadOnlySpan<byte> input, bool isLittleEndian = true, int? digits = null ) {
        return ToDoubleOrNull( input, isLittleEndian, digits ) ?? 0d;
    }

    #endregion

    #region ToDoubleOrNull

    /// <summary>
    /// 转换为可空64位双精度浮点数
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="digits">保留的小数位数，采用四舍五入, 值为 null 时保持原值</param>
    [EnumParse]
    public static double? ToDoubleOrNull<T>( T input, int? digits = null ) {
        if ( input == null )
            return null;
        double? value;
        if ( typeof( T ) == typeof( double ) ) {
            value = GenericTypeConverter.ToDouble( input );
        } else if ( typeof( T ) == typeof( double? ) ) {
            value = GenericTypeConverter.ToNullableDouble( input );
        } else if ( typeof( T ) == typeof( string ) ) {
            string stringValue = GenericTypeConverter.ToString( input );
            value = CharSpanParser.Parse<double?>( stringValue );
        } else if ( typeof( T ) == typeof( int ) ) {
            value = GenericTypeConverter.ToInt( input );
        } else if ( typeof( T ) == typeof( int? ) ) {
            value = GenericTypeConverter.ToNullableInt( input ).Value;
        } else if ( typeof( T ) == typeof( char ) ) {
            value = ConvertToDouble( GenericTypeConverter.ToChar( input ) );
        } else if ( TypeMeta<T>.IsEnum ) {
            var raw = EnumHelper.GetRawValue( input );
            value = raw.HasValue ? (double)raw.Value : null;
        } else if ( typeof( T ).IsValueType == false ) {
            value = ToDoubleOrNullFromObject( input );
        } else {
            value = ToDoubleOrNullRest( input );
        }
        return Rounding( value, digits );
    }

    /// <summary>
    /// 转换为可空64位双精度浮点数
    /// </summary>
    private static double? ToDoubleOrNullRest<T>( T input ) {
        if ( typeof( T ) == typeof( bool? ) ) {
            bool value = GenericTypeConverter.ToNullableBool( input ).Value;
            return ConvertToDouble( value );
        }
        if ( typeof( T ) == typeof( bool ) ) {
            bool value = GenericTypeConverter.ToBool( input );
            return ConvertToDouble( value );
        }
        if ( typeof( T ) == typeof( byte? ) )
            return GenericTypeConverter.ToNullableByte( input ).Value;
        if ( typeof( T ) == typeof( byte ) )
            return GenericTypeConverter.ToByte( input );
        if ( typeof( T ) == typeof( sbyte? ) )
            return GenericTypeConverter.ToNullableSByte( input ).Value;
        if ( typeof( T ) == typeof( sbyte ) )
            return GenericTypeConverter.ToSByte( input );
        if ( typeof( T ) == typeof( short? ) )
            return GenericTypeConverter.ToNullableShort( input ).Value;
        if ( typeof( T ) == typeof( short ) )
            return GenericTypeConverter.ToShort( input );
        if ( typeof( T ) == typeof( ushort? ) )
            return GenericTypeConverter.ToNullableUShort( input ).Value;
        if ( typeof( T ) == typeof( ushort ) )
            return GenericTypeConverter.ToUShort( input );
        if ( typeof( T ) == typeof( uint? ) )
            return GenericTypeConverter.ToNullableUInt( input ).Value;
        if ( typeof( T ) == typeof( uint ) )
            return GenericTypeConverter.ToUInt( input );
        if ( typeof( T ) == typeof( long? ) )
            return GenericTypeConverter.ToNullableLong( input ).Value;
        if ( typeof( T ) == typeof( long ) )
            return GenericTypeConverter.ToLong( input );
        if ( typeof( T ) == typeof( ulong? ) )
            return GenericTypeConverter.ToNullableULong( input ).Value;
        if ( typeof( T ) == typeof( ulong ) )
            return GenericTypeConverter.ToULong( input );
        if ( typeof( T ) == typeof( float? ) ) {
            float value = GenericTypeConverter.ToNullableFloat( input ).Value;
            return (double)value;
        }
        if ( typeof( T ) == typeof( float ) ) {
            float value = GenericTypeConverter.ToFloat( input );
            return (double)value;
        }
        if ( typeof( T ) == typeof( decimal? ) ) {
            decimal value = GenericTypeConverter.ToNullableDecimal( input ).Value;
            return (double)value;
        }
        if ( typeof( T ) == typeof( decimal ) ) {
            decimal value = GenericTypeConverter.ToDecimal( input );
            return (double)value;
        }
        return null;
    }

    /// <summary>
    /// 将char转换为 double?
    /// </summary>
    private static double? ConvertToDouble( char value ) {
        return value;
    }

    /// <summary>
    /// 将bool转换为 double?
    /// </summary>
    private static double? ConvertToDouble( bool value ) {
        return value ? 1d : 0d;
    }

    /// <summary>
    /// 双精度浮点数四舍五入处理
    /// </summary>
    /// <param name="value">待处理浮点值</param>
    /// <param name="digits">保留的小数位数，null/负数时保持原值</param>
    private static double? Rounding( double? value, int? digits ) {
        if ( value.HasValue == false )
            return null;
        double result = value.Value;
        if ( double.IsInfinity( result ) || double.IsNaN( result ) )
            return null;
        if ( digits.HasValue == false || digits.Value < 0 )
            return result;
        int scale = digits.Value > 15 ? 15 : digits.Value;
        return double.Round( result, scale, MidpointRounding.AwayFromZero );
    }

    /// <summary>
    /// 转换为可空64位双精度浮点数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="digits">保留的小数位数，采用四舍五入, 值为 null 时保持原值</param>
    public static double? ToDoubleOrNull( ReadOnlySpan<char> input, int? digits = null ) {
        double? result = CharSpanParser.Parse<double?>( input );
        return Rounding( result, digits );
    }

    /// <summary>
    /// 转换为可空64位双精度浮点数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    /// <param name="digits">保留的小数位数，采用四舍五入, 值为 null 时保持原值</param>
    public static double? ToDoubleOrNull( ReadOnlySpan<byte> input, bool isLittleEndian = true, int? digits = null ) {
        double? result = BufferConvert.ReadDoubleOrNull( input, isLittleEndian );
        return Rounding( result, digits );
    }

    #endregion

    #region ToDecimal

    /// <summary>
    /// 转换为 128 位高精度十进制浮点数
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="digits">保留的小数位数，采用四舍五入, 值为 null 时保持原值</param>
    [EnumParse]
    public static decimal ToDecimal<T>( T input, int? digits = null ) {
        return ToDecimalOrNull( input, digits ) ?? 0m;
    }

    /// <summary>
    /// 转换为 128 位高精度十进制浮点数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="digits">保留的小数位数，采用四舍五入, 值为 null 时保持原值</param>
    public static decimal ToDecimal( string input, int? digits = null ) {
        if ( input == null )
            return 0m;
        return CharSpanParser.TryParseDecimal( input, out decimal value ) ? Rounding( value, digits ) : 0m;
    }

    /// <summary>
    /// 转换为 128 位高精度十进制浮点数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="digits">保留的小数位数，采用四舍五入, 值为 null 时保持原值</param>
    public static decimal ToDecimal( ReadOnlySpan<char> input, int? digits = null ) {
        return CharSpanParser.TryParseDecimal( input, out decimal value ) ? Rounding( value, digits ) : 0m;
    }

    /// <summary>
    /// 转换为 128 位高精度十进制浮点数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序，默认值: true</param>
    /// <param name="digits">保留的小数位数，采用四舍五入, 值为 null 时保持原值</param>
    public static decimal ToDecimal( ReadOnlySpan<byte> input, bool isLittleEndian = true, int? digits = null ) {
        return ToDecimalOrNull( input, isLittleEndian, digits ) ?? 0m;
    }

    #endregion

    #region ToDecimalOrNull

    /// <summary>
    /// 转换为可空128位高精度十进制浮点数
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="digits">保留的小数位数，采用四舍五入, 值为 null 时保持原值</param>
    [EnumParse]
    public static decimal? ToDecimalOrNull<T>( T input, int? digits = null ) {
        if ( input == null )
            return null;
        decimal? value;
        if ( typeof( T ) == typeof( decimal ) ) {
            value = GenericTypeConverter.ToDecimal( input );
        } else if ( typeof( T ) == typeof( decimal? ) ) {
            value = GenericTypeConverter.ToNullableDecimal( input );
        } else if ( typeof( T ) == typeof( double ) ) {
            double raw = GenericTypeConverter.ToDouble( input );
            value = ConvertToDecimal( raw );
        } else if ( typeof( T ) == typeof( double? ) ) {
            double raw = GenericTypeConverter.ToNullableDouble( input ).Value;
            value = ConvertToDecimal( raw );
        } else if ( typeof( T ) == typeof( string ) ) {
            string raw = GenericTypeConverter.ToString( input );
            value = CharSpanParser.Parse<decimal?>( raw );
        } else if ( typeof( T ) == typeof( int ) ) {
            value = GenericTypeConverter.ToInt( input );
        } else if ( typeof( T ) == typeof( int? ) ) {
            value = GenericTypeConverter.ToNullableInt( input ).Value;
        } else if ( typeof( T ) == typeof( char ) ) {
            value = ConvertToDecimal( GenericTypeConverter.ToChar( input ) );
        } else if ( TypeMeta<T>.IsEnum ) {
            var raw = EnumHelper.GetRawValue( input );
            value = raw.HasValue ? (decimal)raw.Value : null;
        } else if ( typeof( T ).IsValueType == false ) {
            value = ToDecimalOrNullFromObject( input );
        } else {
            value = ToDecimalOrNullRest( input );
        }
        return Rounding( value, digits );
    }

    /// <summary>
    /// 转换为可空128位高精度十进制浮点数
    /// </summary>
    private static decimal? ToDecimalOrNullRest<T>( T input ) {
        if ( typeof( T ) == typeof( bool? ) ) {
            bool value = GenericTypeConverter.ToNullableBool( input ).Value;
            return ConvertToDecimal( value );
        }
        if ( typeof( T ) == typeof( bool ) ) {
            bool value = GenericTypeConverter.ToBool( input );
            return ConvertToDecimal( value );
        }
        if ( typeof( T ) == typeof( byte? ) )
            return GenericTypeConverter.ToNullableByte( input ).Value;
        if ( typeof( T ) == typeof( byte ) )
            return GenericTypeConverter.ToByte( input );
        if ( typeof( T ) == typeof( sbyte? ) )
            return GenericTypeConverter.ToNullableSByte( input ).Value;
        if ( typeof( T ) == typeof( sbyte ) )
            return GenericTypeConverter.ToSByte( input );
        if ( typeof( T ) == typeof( short? ) )
            return GenericTypeConverter.ToNullableShort( input ).Value;
        if ( typeof( T ) == typeof( short ) )
            return GenericTypeConverter.ToShort( input );
        if ( typeof( T ) == typeof( ushort? ) )
            return GenericTypeConverter.ToNullableUShort( input ).Value;
        if ( typeof( T ) == typeof( ushort ) )
            return GenericTypeConverter.ToUShort( input );
        if ( typeof( T ) == typeof( uint? ) )
            return GenericTypeConverter.ToNullableUInt( input ).Value;
        if ( typeof( T ) == typeof( uint ) )
            return GenericTypeConverter.ToUInt( input );
        if ( typeof( T ) == typeof( long? ) )
            return GenericTypeConverter.ToNullableLong( input ).Value;
        if ( typeof( T ) == typeof( long ) )
            return GenericTypeConverter.ToLong( input );
        if ( typeof( T ) == typeof( ulong? ) )
            return GenericTypeConverter.ToNullableULong( input ).Value;
        if ( typeof( T ) == typeof( ulong ) )
            return GenericTypeConverter.ToULong( input );
        if ( typeof( T ) == typeof( float? ) ) {
            float value = GenericTypeConverter.ToNullableFloat( input ).Value;
            return ConvertToDecimal( value );
        }
        if ( typeof( T ) == typeof( float ) ) {
            float value = GenericTypeConverter.ToFloat( input );
            return ConvertToDecimal( value );
        }
        return null;
    }

    /// <summary>
    /// 将char转换为decimal?
    /// </summary>
    private static decimal? ConvertToDecimal( char value ) {
        return value;
    }

    /// <summary>
    /// 将bool转换为 decimal?
    /// </summary>
    private static decimal? ConvertToDecimal( bool value ) {
        return value ? 1m : 0m;
    }

    /// <summary>
    /// 将float转换为decimal?，超出decimal范围返回null
    /// </summary>
    private static decimal? ConvertToDecimal( float value ) {
        if ( float.IsNaN( value ) || float.IsInfinity( value ) )
            return null;
        try {
            return (decimal)value;
        }
        catch( OverflowException ) {
            return null;
        }
    }

    /// <summary>
    /// 将double转换为decimal?，超出decimal范围返回null
    /// </summary>
    private static decimal? ConvertToDecimal( double value ) {
        if ( double.IsNaN( value ) || double.IsInfinity( value ) )
            return null;
        try {
            return (decimal)value;
        }
        catch( OverflowException ) {
            return null;
        }
    }

    /// <summary>
    /// 十进制数值四舍五入处理
    /// </summary>
    /// <param name="value">待处理高精度小数</param>
    /// <param name="digits">保留小数位数，null/负数时直接返回原值</param>
    private static decimal Rounding( decimal value, int? digits ) {
        if ( digits.HasValue == false || digits.Value < 0 )
            return value;
        int scale = digits.Value > 28 ? 28 : digits.Value;
        return decimal.Round( value, scale, MidpointRounding.AwayFromZero );
    }

    /// <summary>
    /// 十进制数值四舍五入处理
    /// </summary>
    /// <param name="value">待处理高精度小数</param>
    /// <param name="digits">保留小数位数，null/负数时直接返回原值</param>
    private static decimal? Rounding( decimal? value, int? digits ) {
        if ( value.HasValue == false || digits.HasValue == false || digits.Value < 0 )
            return value;
        int scale = digits.Value > 28 ? 28 : digits.Value;
        return decimal.Round( value.Value, scale, MidpointRounding.AwayFromZero );
    }

    /// <summary>
    /// 转换为可空128位高精度十进制浮点数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="digits">保留的小数位数，采用四舍五入, 值为 null 时保持原值</param>
    public static decimal? ToDecimalOrNull( string input, int? digits = null ) {
        if ( input == null )
            return null;
        return CharSpanParser.TryParseDecimal( input, out decimal value ) ? Rounding( value, digits ) : null;
    }

    /// <summary>
    /// 转换为可空128位高精度十进制浮点数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="digits">保留的小数位数，采用四舍五入, 值为 null 时保持原值</param>
    public static decimal? ToDecimalOrNull( ReadOnlySpan<char> input, int? digits = null ) {
        return CharSpanParser.TryParseDecimal( input, out decimal value ) ? Rounding( value, digits ) : null;
    }

    /// <summary>
    /// 转换为可空128位高精度十进制浮点数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    /// <param name="digits">保留的小数位数，采用四舍五入, 值为 null 时保持原值</param>
    public static decimal? ToDecimalOrNull( ReadOnlySpan<byte> input, bool isLittleEndian = true, int? digits = null ) {
        decimal? result = BufferConvert.ReadDecimalOrNull( input, isLittleEndian );
        return Rounding( result, digits );
    }

    #endregion

    #region ToDateTime

    /// <summary>
    /// 转换为日期时间
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static DateTime ToDateTime<T>( T input ) {
        return ToDateTimeOrNull( input ) ?? default;
    }

    /// <summary>
    /// 转换为日期时间
    /// </summary>
    /// <param name="input">输入值</param>
    public static DateTime ToDateTime( string input ) {
        return ToDateTimeOrNull( input ) ?? default;
    }

    /// <summary>
    /// 转换为日期时间
    /// </summary>
    /// <param name="input">输入值</param>
    public static DateTime ToDateTime( ReadOnlySpan<char> input ) {
        return ToDateTimeOrNull( input ) ?? default;
    }

    /// <summary>
    /// 转换为日期时间
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static DateTime ToDateTime( ReadOnlySpan<byte> input, bool isLittleEndian = true ) {
        return ToDateTimeOrNull( input, isLittleEndian ) ?? default;
    }

    #endregion

    #region ToDateTimeOrNull

    /// <summary>
    /// 转换为可空日期时间
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static DateTime? ToDateTimeOrNull<T>( T input ) {
        if ( input == null )
            return null;
        if ( typeof( T ) == typeof( DateTime ) )
            return GenericTypeConverter.ToDateTime( input );
        if ( typeof( T ) == typeof( DateTime? ) )
            return GenericTypeConverter.ToNullableDateTime( input );
        if ( typeof( T ) == typeof( string ) ) {
            string value = GenericTypeConverter.ToString( input );
            return CharSpanParser.Parse<DateTime?>( value );
        }
        if ( typeof( T ) == typeof( long ) )
            return ConvertToDateTime( GenericTypeConverter.ToLong( input ) );
        if ( typeof( T ) == typeof( long? ) )
            return ConvertToDateTime( GenericTypeConverter.ToNullableLong( input ).Value );
        if ( typeof( T ) == typeof( int ) )
            return ConvertToDateTime( GenericTypeConverter.ToInt( input ) );
        if ( typeof( T ) == typeof( int? ) )
            return ConvertToDateTime( GenericTypeConverter.ToNullableInt( input ).Value );
        if ( typeof( T ) == typeof( uint ) )
            return ConvertToDateTime( GenericTypeConverter.ToUInt( input ) );
        if ( typeof( T ) == typeof( uint? ) )
            return ConvertToDateTime( GenericTypeConverter.ToNullableUInt( input ).Value );
        if ( typeof( T ) == typeof( char ) )
            return ConvertToDateTime( (long)GenericTypeConverter.ToChar( input ) );
        if ( TypeMeta<T>.IsEnum ) {
            var value = EnumHelper.GetLongValue( input );
            return value.HasValue ? ConvertToDateTime( value.Value ) : null;
        }
        if ( typeof( T ).IsValueType == false )
            return ToDateTimeOrNullFromObject( input );
        return ToDateTimeOrNullRest( input );
    }

    /// <summary>
    /// 转换为可空日期时间
    /// </summary>
    private static DateTime? ToDateTimeOrNullRest<T>( T input ) {
        if ( typeof( T ) == typeof( ulong ) )
            return ConvertToDateTime( GenericTypeConverter.ToULong( input ) );
        if ( typeof( T ) == typeof( ulong? ) )
            return ConvertToDateTime( GenericTypeConverter.ToNullableULong( input ).Value );
        return null;
    }

    /// <summary>
    /// 将long转换为DateTime?
    /// </summary>
    private static DateTime? ConvertToDateTime( long value ) {
        if( TimestampHelper.TryConvert( value, out var date ) )
            return TimeConvert.Normalize( date );
        if( value >= DateTime.MinValue.Ticks && value <= DateTime.MaxValue.Ticks )
            return TimeConvert.Normalize( new DateTime( value ) );
        return null;
    }

    /// <summary>
    /// 将ulong转换为DateTime?
    /// </summary>
    private static DateTime? ConvertToDateTime( ulong value ) {
        if ( value > long.MaxValue )
            return null;
        return ConvertToDateTime( (long)value );
    }

    /// <summary>
    /// 转换为可空日期时间
    /// </summary>
    /// <param name="input">输入值</param>
    public static DateTime? ToDateTimeOrNull( string input ) {
        if( input == null )
            return null;
        return CharSpanParser.TryParse<DateTime>( input, out DateTime parsed ) ? parsed : null;
    }

    /// <summary>
    /// 转换为可空日期时间
    /// </summary>
    /// <param name="input">输入值</param>
    public static DateTime? ToDateTimeOrNull( ReadOnlySpan<char> input ) {
        return CharSpanParser.TryParse<DateTime>( input, out DateTime parsed ) ? parsed : null;
    }

    /// <summary>
    /// 转换为可空日期时间
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static DateTime? ToDateTimeOrNull( ReadOnlySpan<byte> input, bool isLittleEndian = true ) {
        return BufferConvert.ReadDateTimeOrNull( input, isLittleEndian );
    }

    #endregion

    #region ToGuid

    /// <summary>
    /// 转换为 Guid
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static Guid ToGuid<T>( T input ) {
        return ToGuidOrNull( input ) ?? Guid.Empty;
    }

    /// <summary>
    /// 转换为 Guid
    /// </summary>
    /// <param name="input">输入值</param>
    public static Guid ToGuid( string input ) {
        return CharSpanParser.TryParseGuid( input, out Guid value ) ? value : Guid.Empty;
    }

    /// <summary>
    /// 转换为 Guid
    /// </summary>
    /// <param name="input">输入值</param>
    public static Guid ToGuid( ReadOnlySpan<char> input ) {
        return CharSpanParser.TryParseGuid( input, out Guid value ) ? value : Guid.Empty;
    }

    /// <summary>
    /// 转换为 Guid
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static Guid ToGuid( ReadOnlySpan<byte> input, bool isLittleEndian = true ) {
        return ToGuidOrNull( input, isLittleEndian ) ?? Guid.Empty;
    }

    #endregion

    #region ToGuidOrNull

    /// <summary>
    /// 转换为可空 Guid
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static Guid? ToGuidOrNull<T>( T input ) {
        if ( input == null )
            return null;
        if ( typeof( T ) == typeof( Guid ) )
            return GenericTypeConverter.ToGuid( input );
        if ( typeof( T ) == typeof( Guid? ) )
            return GenericTypeConverter.ToNullableGuid( input );
        if ( typeof( T ) == typeof( string ) ) {
            string value = GenericTypeConverter.ToString( input );
            return CharSpanParser.ParseGuidOrNull( value );
        }
        if ( typeof( T ) == typeof( char ) ) {
            char value = GenericTypeConverter.ToChar( input );
            return value == '\0' ? null : new Guid( value, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 );
        }
        if ( TypeMeta<T>.IsEnum ) {
            var raw = EnumHelper.GetRawValue( input );
            if( raw.HasValue == false )
                return null;
            return new Guid( unchecked( (uint)raw.Value ), 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 );
        }
        if ( typeof( T ).IsValueType == false )
            return ToGuidOrNullFromObject( input );
        return null;
    }

    /// <summary>
    /// 转换为可空 Guid
    /// </summary>
    /// <param name="input">输入值</param>
    public static Guid? ToGuidOrNull( string input ) {
        if ( input == null )
            return null;
        return CharSpanParser.ParseGuidOrNull( input );
    }

    /// <summary>
    /// 转换为可空 Guid
    /// </summary>
    /// <param name="input">输入字符只读跨度</param>
    public static Guid? ToGuidOrNull( ReadOnlySpan<char> input ) {
        return CharSpanParser.ParseGuidOrNull( input );
    }

    /// <summary>
    /// 转换为可空 Guid
    /// </summary>
    /// <param name="input">输入字节只读跨度</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static Guid? ToGuidOrNull( ReadOnlySpan<byte> input, bool isLittleEndian = true ) {
        return BufferConvert.ReadGuidOrNull( input, isLittleEndian );
    }

    #endregion

    #region TimeSpan / DateTimeOffset / DateOnly / TimeOnly / char

    /// <summary>
    /// 转换为时间跨度
    /// </summary>
    /// <param name="input">输入值</param>
    public static TimeSpan ToTimeSpan( string input ) {
        return ToTimeSpanOrNull( input ) ?? default;
    }

    /// <summary>
    /// 转换为时间跨度
    /// </summary>
    /// <param name="input">输入值</param>
    public static TimeSpan ToTimeSpan( ReadOnlySpan<char> input ) {
        return ToTimeSpanOrNull( input ) ?? default;
    }

    /// <summary>
    /// 转换为时间跨度,字节跨度按 Ticks 二进制读取
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static TimeSpan ToTimeSpan( ReadOnlySpan<byte> input, bool isLittleEndian = true ) {
        return ToTimeSpanOrNull( input, isLittleEndian ) ?? default;
    }

    /// <summary>
    /// 转换为可空时间跨度
    /// </summary>
    /// <param name="input">输入值</param>
    public static TimeSpan? ToTimeSpanOrNull( string input ) {
        if( input == null )
            return null;
        return TimeSpanParser.TryParse( input, out TimeSpan result ) ? result : null;
    }

    /// <summary>
    /// 转换为可空时间跨度
    /// </summary>
    /// <param name="input">输入值</param>
    public static TimeSpan? ToTimeSpanOrNull( ReadOnlySpan<char> input ) {
        return TimeSpanParser.TryParse( input, out TimeSpan result ) ? result : null;
    }

    /// <summary>
    /// 转换为可空时间跨度,字节跨度按 Ticks 二进制读取
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static TimeSpan? ToTimeSpanOrNull( ReadOnlySpan<byte> input, bool isLittleEndian = true ) {
        long? ticks = BufferConvert.ReadInt64OrNull( input, isLittleEndian );
        return ticks.HasValue ? new TimeSpan( ticks.Value ) : null;
    }

    /// <summary>
    /// 转换为带偏移时间
    /// </summary>
    /// <param name="input">输入值</param>
    public static DateTimeOffset ToDateTimeOffset( string input ) {
        return ToDateTimeOffsetOrNull( input ) ?? default;
    }

    /// <summary>
    /// 转换为带偏移时间
    /// </summary>
    /// <param name="input">输入值</param>
    public static DateTimeOffset ToDateTimeOffset( ReadOnlySpan<char> input ) {
        return CharSpanParser.Parse<DateTimeOffset>( input );
    }

    /// <summary>
    /// 转换为可空带偏移时间
    /// </summary>
    /// <param name="input">输入值</param>
    public static DateTimeOffset? ToDateTimeOffsetOrNull( string input ) {
        if( input == null )
            return null;
        return CharSpanParser.TryParse<DateTimeOffset>( input, out DateTimeOffset result ) ? result : null;
    }

    /// <summary>
    /// 转换为可空带偏移时间
    /// </summary>
    /// <param name="input">输入值</param>
    public static DateTimeOffset? ToDateTimeOffsetOrNull( ReadOnlySpan<char> input ) {
        return CharSpanParser.TryParse<DateTimeOffset>( input, out DateTimeOffset result ) ? result : null;
    }

    /// <summary>
    /// 转换为日期
    /// </summary>
    /// <param name="input">输入值</param>
    public static DateOnly ToDateOnly( string input ) {
        return ToDateOnlyOrNull( input ) ?? default;
    }

    /// <summary>
    /// 转换为日期
    /// </summary>
    /// <param name="input">输入值</param>
    public static DateOnly ToDateOnly( ReadOnlySpan<char> input ) {
        return CharSpanParser.Parse<DateOnly>( input );
    }

    /// <summary>
    /// 转换为可空日期
    /// </summary>
    /// <param name="input">输入值</param>
    public static DateOnly? ToDateOnlyOrNull( string input ) {
        if( input == null )
            return null;
        return CharSpanParser.TryParse<DateOnly>( input, out DateOnly result ) ? result : null;
    }

    /// <summary>
    /// 转换为可空日期
    /// </summary>
    /// <param name="input">输入值</param>
    public static DateOnly? ToDateOnlyOrNull( ReadOnlySpan<char> input ) {
        return CharSpanParser.TryParse<DateOnly>( input, out DateOnly result ) ? result : null;
    }

    /// <summary>
    /// 转换为时间
    /// </summary>
    /// <param name="input">输入值</param>
    public static TimeOnly ToTimeOnly( string input ) {
        return ToTimeOnlyOrNull( input ) ?? default;
    }

    /// <summary>
    /// 转换为时间
    /// </summary>
    /// <param name="input">输入值</param>
    public static TimeOnly ToTimeOnly( ReadOnlySpan<char> input ) {
        return CharSpanParser.Parse<TimeOnly>( input );
    }

    /// <summary>
    /// 转换为可空时间
    /// </summary>
    /// <param name="input">输入值</param>
    public static TimeOnly? ToTimeOnlyOrNull( string input ) {
        if( input == null )
            return null;
        return CharSpanParser.TryParse<TimeOnly>( input, out TimeOnly result ) ? result : null;
    }

    /// <summary>
    /// 转换为可空时间
    /// </summary>
    /// <param name="input">输入值</param>
    public static TimeOnly? ToTimeOnlyOrNull( ReadOnlySpan<char> input ) {
        return CharSpanParser.TryParse<TimeOnly>( input, out TimeOnly result ) ? result : null;
    }

    /// <summary>
    /// 转换为字符
    /// </summary>
    /// <param name="input">输入值</param>
    public static char ToChar( string input ) {
        return ToCharOrNull( input ) ?? default;
    }

    /// <summary>
    /// 转换为字符
    /// </summary>
    /// <param name="input">输入值</param>
    public static char ToChar( ReadOnlySpan<char> input ) {
        return CharSpanParser.Parse<char>( input );
    }

    /// <summary>
    /// 转换为可空字符
    /// </summary>
    /// <param name="input">输入值</param>
    public static char? ToCharOrNull( string input ) {
        if( input == null )
            return null;
        return CharSpanParser.TryParse<char>( input, out char result ) ? result : null;
    }

    /// <summary>
    /// 转换为可空字符
    /// </summary>
    /// <param name="input">输入值</param>
    public static char? ToCharOrNull( ReadOnlySpan<char> input ) {
        return CharSpanParser.TryParse<char>( input, out char result ) ? result : null;
    }

    #endregion

    #region ToBytes

    /// <summary>
    /// 转换为字节数组
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序，默认值: true</param>
    [EnumParse]
    public static byte[] ToBytes<T>( T input, bool isLittleEndian = true ) {
        if ( input == null )
            return null;
        if ( typeof( T ) == typeof( byte[] ) )
            return GenericTypeConverter.ToByteArray( input );
        if ( typeof( T ) == typeof( bool ) ) {
            bool value = GenericTypeConverter.ToBool( input );
            return BufferConvert.ToBytes( value );
        }
        if ( typeof( T ) == typeof( bool? ) ) {
            bool? nullableValue = GenericTypeConverter.ToNullableBool( input );
            return BufferConvert.ToBytes( nullableValue.Value );
        }
        if ( typeof( T ) == typeof( byte ) ) {
            byte value = GenericTypeConverter.ToByte( input );
            return BufferConvert.ToBytes( value );
        }
        if ( typeof( T ) == typeof( byte? ) ) {
            byte? nullableValue = GenericTypeConverter.ToNullableByte( input );
            return BufferConvert.ToBytes( nullableValue.Value );
        }
        if ( typeof( T ) == typeof( sbyte ) ) {
            sbyte value = GenericTypeConverter.ToSByte( input );
            return BufferConvert.ToBytes( value );
        }
        if ( typeof( T ) == typeof( sbyte? ) ) {
            sbyte? nullableValue = GenericTypeConverter.ToNullableSByte( input );
            return BufferConvert.ToBytes( nullableValue.Value );
        }
        if ( typeof( T ) == typeof( short ) ) {
            short value = GenericTypeConverter.ToShort( input );
            return BufferConvert.ToBytes( value, isLittleEndian );
        }
        if ( typeof( T ) == typeof( short? ) ) {
            short? nullableValue = GenericTypeConverter.ToNullableShort( input );
            return BufferConvert.ToBytes( nullableValue.Value, isLittleEndian );
        }
        if ( typeof( T ) == typeof( ushort ) ) {
            ushort value = GenericTypeConverter.ToUShort( input );
            return BufferConvert.ToBytes( value, isLittleEndian );
        }
        if ( typeof( T ) == typeof( ushort? ) ) {
            ushort? nullableValue = GenericTypeConverter.ToNullableUShort( input );
            return BufferConvert.ToBytes( nullableValue.Value, isLittleEndian );
        }
        if ( typeof( T ) == typeof( char ) ) {
            char value = GenericTypeConverter.ToChar( input );
            return BufferConvert.ToBytes( value, isLittleEndian );
        }
        if ( typeof( T ) == typeof( char? ) ) {
            char? nullableValue = GenericTypeConverter.ToNullableChar( input );
            return BufferConvert.ToBytes( nullableValue.Value, isLittleEndian );
        }
        if ( typeof( T ) == typeof( int ) ) {
            int value = GenericTypeConverter.ToInt( input );
            return BufferConvert.ToBytes( value, isLittleEndian );
        }
        if ( typeof( T ) == typeof( int? ) ) {
            int? nullableValue = GenericTypeConverter.ToNullableInt( input );
            return BufferConvert.ToBytes( nullableValue.Value, isLittleEndian );
        }
        if ( typeof( T ) == typeof( uint ) ) {
            uint value = GenericTypeConverter.ToUInt( input );
            return BufferConvert.ToBytes( value, isLittleEndian );
        }
        if ( typeof( T ) == typeof( uint? ) ) {
            uint? nullableValue = GenericTypeConverter.ToNullableUInt( input );
            return BufferConvert.ToBytes( nullableValue.Value, isLittleEndian );
        }
        if ( typeof( T ) == typeof( float ) ) {
            float value = GenericTypeConverter.ToFloat( input );
            return BufferConvert.ToBytes( value, isLittleEndian );
        }
        if ( typeof( T ) == typeof( float? ) ) {
            float? nullableValue = GenericTypeConverter.ToNullableFloat( input );
            return BufferConvert.ToBytes( nullableValue.Value, isLittleEndian );
        }
        if ( typeof( T ) == typeof( long ) ) {
            long value = GenericTypeConverter.ToLong( input );
            return BufferConvert.ToBytes( value, isLittleEndian );
        }
        if ( typeof( T ) == typeof( long? ) ) {
            long? nullableValue = GenericTypeConverter.ToNullableLong( input );
            return BufferConvert.ToBytes( nullableValue.Value, isLittleEndian );
        }
        if ( typeof( T ) == typeof( ulong ) ) {
            ulong value = GenericTypeConverter.ToULong( input );
            return BufferConvert.ToBytes( value, isLittleEndian );
        }
        if ( typeof( T ) == typeof( ulong? ) ) {
            ulong? nullableValue = GenericTypeConverter.ToNullableULong( input );
            return BufferConvert.ToBytes( nullableValue.Value, isLittleEndian );
        }
        if ( typeof( T ) == typeof( double ) ) {
            double value = GenericTypeConverter.ToDouble( input );
            return BufferConvert.ToBytes( value, isLittleEndian );
        }
        if ( typeof( T ) == typeof( double? ) ) {
            double? nullableValue = GenericTypeConverter.ToNullableDouble( input );
            return BufferConvert.ToBytes( nullableValue.Value, isLittleEndian );
        }
        if ( typeof( T ) == typeof( decimal ) ) {
            decimal value = GenericTypeConverter.ToDecimal( input );
            return BufferConvert.ToBytes( value, isLittleEndian );
        }
        if ( typeof( T ) == typeof( decimal? ) ) {
            decimal? nullableValue = GenericTypeConverter.ToNullableDecimal( input );
            return BufferConvert.ToBytes( nullableValue.Value, isLittleEndian );
        }
        if ( typeof( T ) == typeof( DateTime ) ) {
            DateTime value = GenericTypeConverter.ToDateTime( input );
            return BufferConvert.ToBytes( value, isLittleEndian );
        }
        if ( typeof( T ) == typeof( DateTime? ) ) {
            DateTime? nullableValue = GenericTypeConverter.ToNullableDateTime( input );
            return BufferConvert.ToBytes( nullableValue.Value, isLittleEndian );
        }
        if ( typeof( T ) == typeof( TimeSpan ) ) {
            TimeSpan value = GenericTypeConverter.ToTimeSpan( input );
            return BufferConvert.ToBytes( value, isLittleEndian );
        }
        if ( typeof( T ) == typeof( TimeSpan? ) ) {
            TimeSpan? nullableValue = GenericTypeConverter.ToNullableTimeSpan( input );
            return BufferConvert.ToBytes( nullableValue.Value, isLittleEndian );
        }
        if ( typeof( T ) == typeof( Guid ) ) {
            Guid value = GenericTypeConverter.ToGuid( input );
            return BufferConvert.ToBytes( value, isLittleEndian );
        }
        if ( typeof( T ) == typeof( Guid? ) ) {
            Guid? nullableValue = GenericTypeConverter.ToNullableGuid( input );
            return BufferConvert.ToBytes( nullableValue.Value, isLittleEndian );
        }
        if ( typeof( T ) == typeof( string ) ) {
            string value = GenericTypeConverter.ToString( input );
            return BufferConvert.ToBytes( value );
        }
        return null;
    }

    #endregion

    #region ToBase64

    /// <summary>
    /// 转换为base64字符串
    /// </summary>
    /// <param name="input">输入值</param>        
    public static string ToBase64( string input ) {
        if ( string.IsNullOrWhiteSpace( input ) )
            return string.Empty;
        return System.Convert.ToBase64String( Encoding.UTF8.GetBytes( input ) );
    }

    #endregion

    #region ToGuidList

    /// <summary>
    /// 转换为Guid集合
    /// </summary>
    /// <param name="input">以逗号分隔的Guid集合字符串，范例:83B0233C-A24F-49FD-8083-1337209EBC9A,EAB523C6-2FE7-47BE-89D5-C6D440C3033A</param>
    public static List<Guid> ToGuidList( ReadOnlySpan<char> input ) {
        return ToList<Guid>( input );
    }

    #endregion

    #region ToList

    /// <summary>
    /// 泛型集合转换
    /// </summary>
    /// <typeparam name="T">目标类型</typeparam>
    /// <param name="input">以逗号分隔的元素集合字符串，范例:83B0233C-A24F-49FD-8083-1337209EBC9A,EAB523C6-2FE7-47BE-89D5-C6D440C3033A</param>
    [EnumParse]
    public static List<T> ToList<T>( ReadOnlySpan<char> input ) {
        var result = new List<T>();
        if ( input.IsEmpty )
            return result;
        foreach ( var item in input.Split( ',' ) ) {
            ReadOnlySpan<char> segment = input[item];
            if ( SpanCleaner.Clean( segment ).IsEmpty )
                continue;
            if ( CharSpanParser.TryParse<T>( segment, out var value ) )
                result.Add( value );
        }
        return result;
    }

    #endregion

    #region String overloads

    /// <summary>
    /// 转换为8位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static byte ToByte( string input ) {
        return ToByteOrNull( input ) ?? 0;
    }

    /// <summary>
    /// 转换为可空8位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static byte? ToByteOrNull( string input ) {
        if ( input == null )
            return null;
        return CharSpanParser.TryParse<byte>( input, out byte parsed ) ? parsed : null;
    }

    /// <summary>
    /// 转换为8位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static sbyte ToSByte( string input ) {
        return ToSByteOrNull( input ) ?? 0;
    }

    /// <summary>
    /// 转换为可空8位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static sbyte? ToSByteOrNull( string input ) {
        if ( input == null )
            return null;
        return CharSpanParser.TryParse<sbyte>( input, out sbyte parsed ) ? parsed : null;
    }

    /// <summary>
    /// 转换为16位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static short ToShort( string input ) {
        return ToShortOrNull( input ) ?? 0;
    }

    /// <summary>
    /// 转换为16位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static short ToInt16( string input ) {
        return ToShort( input );
    }

    /// <summary>
    /// 转换为可空16位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static short? ToShortOrNull( string input ) {
        if ( input == null )
            return null;
        return CharSpanParser.TryParse<short>( input, out short parsed ) ? parsed : null;
    }

    /// <summary>
    /// 转换为可空16位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static short? ToInt16OrNull( string input ) {
        return ToShortOrNull( input );
    }

    /// <summary>
    /// 转换为16位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static ushort ToUShort( string input ) {
        return ToUShortOrNull( input ) ?? 0;
    }

    /// <summary>
    /// 转换为16位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static ushort ToUInt16( string input ) {
        return ToUShort( input );
    }

    /// <summary>
    /// 转换为可空16位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static ushort? ToUShortOrNull( string input ) {
        if ( input == null )
            return null;
        return CharSpanParser.TryParse<ushort>( input, out ushort parsed ) ? parsed : null;
    }

    /// <summary>
    /// 转换为可空16位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static ushort? ToUInt16OrNull( string input ) {
        return ToUShortOrNull( input );
    }

    /// <summary>
    /// 转换为32位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static uint ToUInt( string input ) {
        return ToUIntOrNull( input ) ?? 0;
    }

    /// <summary>
    /// 转换为32位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static uint ToUInt32( string input ) {
        return ToUInt( input );
    }

    /// <summary>
    /// 转换为可空32位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static uint? ToUIntOrNull( string input ) {
        if ( input == null )
            return null;
        return CharSpanParser.TryParse<uint>( input, out uint parsed ) ? parsed : null;
    }

    /// <summary>
    /// 转换为可空32位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static uint? ToUInt32OrNull( string input ) {
        return ToUIntOrNull( input );
    }

    /// <summary>
    /// 转换为64位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static long ToLong( string input ) {
        return ToLongOrNull( input ) ?? 0;
    }

    /// <summary>
    /// 转换为64位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static long ToInt64( string input ) {
        return ToLong( input );
    }

    /// <summary>
    /// 转换为可空64位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static long? ToLongOrNull( string input ) {
        if ( input == null )
            return null;
        return CharSpanParser.TryParse<long>( input, out long parsed ) ? parsed : null;
    }

    /// <summary>
    /// 转换为可空64位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static long? ToInt64OrNull( string input ) {
        return ToLongOrNull( input );
    }

    /// <summary>
    /// 转换为64位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static ulong ToULong( string input ) {
        return ToULongOrNull( input ) ?? 0;
    }

    /// <summary>
    /// 转换为64位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static ulong ToUInt64( string input ) {
        return ToULong( input );
    }

    /// <summary>
    /// 转换为可空64位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static ulong? ToULongOrNull( string input ) {
        if ( input == null )
            return null;
        return CharSpanParser.TryParse<ulong>( input, out ulong parsed ) ? parsed : null;
    }

    /// <summary>
    /// 转换为可空64位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static ulong? ToUInt64OrNull( string input ) {
        return ToULongOrNull( input );
    }

    /// <summary>
    /// 转换为32位单精度浮点数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="digits">保留的小数位数，采用四舍五入, 值为 null 时保持原值</param>
    public static float ToFloat( string input, int? digits = null ) {
        return ToFloatOrNull( input, digits ) ?? 0f;
    }

    /// <summary>
    /// 转换为32位单精度浮点数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="digits">保留的小数位数，采用四舍五入, 值为 null 时保持原值</param>
    public static float ToSingle( string input, int? digits = null ) {
        return ToFloat( input, digits );
    }

    /// <summary>
    /// 转换为可空32位单精度浮点数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="digits">保留的小数位数，采用四舍五入, 值为 null 时保持原值</param>
    public static float? ToFloatOrNull( string input, int? digits = null ) {
        if ( input == null )
            return null;
        return Rounding( CharSpanParser.Parse<float?>( input ), digits );
    }

    /// <summary>
    /// 转换为可空32位单精度浮点数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="digits">保留的小数位数，采用四舍五入, 值为 null 时保持原值</param>
    public static float? ToSingleOrNull( string input, int? digits = null ) {
        return ToFloatOrNull( input, digits );
    }

    /// <summary>
    /// 转换为64位双精度浮点数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="digits">保留的小数位数，采用四舍五入, 值为 null 时保持原值</param>
    public static double ToDouble( string input, int? digits = null ) {
        return ToDoubleOrNull( input, digits ) ?? 0d;
    }

    /// <summary>
    /// 转换为可空64位双精度浮点数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="digits">保留的小数位数，采用四舍五入, 值为 null 时保持原值</param>
    public static double? ToDoubleOrNull( string input, int? digits = null ) {
        if ( input == null )
            return null;
        return Rounding( CharSpanParser.Parse<double?>( input ), digits );
    }

    #endregion

    #region To

    /// <summary>
    /// 通用泛型转换
    /// </summary>
    /// <typeparam name="TInput">输入类型</typeparam>
    /// <typeparam name="TResult">返回类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static TResult To<TInput, TResult>( TInput input ) {
        if ( input == null )
            return default;
        if ( typeof( TInput ) == typeof( object ) )
            return To<TResult>( (object)input );
        if ( typeof( TResult ) == typeof( int ) ) {
            int value = ToInt( input );
            return GenericTypeConverter.FromInt<TResult>( value );
        }
        if ( typeof( TResult ) == typeof( int? ) ) {
            int? nullableValue = ToIntOrNull( input );
            if ( nullableValue == null )
                return default;
            return GenericTypeConverter.FromInt<TResult>( nullableValue.Value );
        }
        if ( typeof( TResult ) == typeof( double ) ) {
            double value = ToDouble( input );
            return GenericTypeConverter.FromDouble<TResult>( value );
        }
        if ( typeof( TResult ) == typeof( double? ) ) {
            double? nullableValue = ToDoubleOrNull( input );
            if ( nullableValue == null )
                return default;
            return GenericTypeConverter.FromDouble<TResult>( nullableValue.Value );
        }
        if ( typeof( TResult ) == typeof( bool ) ) {
            bool value = ToBool( input );
            return GenericTypeConverter.FromBool<TResult>( value );
        }
        if ( typeof( TResult ) == typeof( bool? ) ) {
            bool? nullableValue = ToBoolOrNull( input );
            if ( nullableValue == null )
                return default;
            return GenericTypeConverter.FromBool<TResult>( nullableValue.Value );
        }
        if ( typeof( TResult ) == typeof( DateTime ) ) {
            DateTime value = ToDateTime( input );
            return GenericTypeConverter.FromDateTime<TResult>( value );
        }
        if ( typeof( TResult ) == typeof( DateTime? ) ) {
            DateTime? nullableValue = ToDateTimeOrNull( input );
            if ( nullableValue == null )
                return default;
            return GenericTypeConverter.FromDateTime<TResult>( nullableValue.Value );
        }
        if ( typeof( TResult ) == typeof( Guid ) ) {
            Guid value = ToGuid( input );
            return GenericTypeConverter.FromGuid<TResult>( value );
        }
        if ( typeof( TResult ) == typeof( Guid? ) ) {
            Guid? nullableValue = ToGuidOrNull( input );
            if ( nullableValue == null )
                return default;
            return GenericTypeConverter.FromGuid<TResult>( nullableValue.Value );
        }
        if ( typeof( TResult ) == typeof( char ) ) {
            if ( input is string text && CharSpanParser.TryParse<char>( text, out char parsedChar ) )
                return GenericTypeConverter.FromChar<TResult>( parsedChar );
            if ( input is byte[] charBytes && BufferConvert.ReadCharOrNull( charBytes ) is char binaryChar )
                return GenericTypeConverter.FromChar<TResult>( binaryChar );
            if ( typeof( TInput ) == typeof( char ) )
                return GenericTypeConverter.FromChar<TResult>( GenericTypeConverter.ToChar( input ) );
            return default;
        }
        if ( typeof( TResult ) == typeof( char? ) ) {
            if ( input is string text && CharSpanParser.TryParse<char?>( text, out char? parsedChar ) )
                return (TResult)(object)parsedChar;
            if ( input is byte[] charBytes )
                return (TResult)(object)BufferConvert.ReadCharOrNull( charBytes );
            if ( typeof( TInput ) == typeof( char ) )
                return (TResult)(object)(char?)GenericTypeConverter.ToChar( input );
            return default;
        }
        if ( typeof( TResult ) == typeof( TimeSpan ) ) {
            if ( input is TimeSpan timeSpan )
                return (TResult)(object)timeSpan;
            if ( input is string timeSpanText && TimeSpanParser.TryParse( timeSpanText, out TimeSpan parsedTimeSpan ) )
                return (TResult)(object)parsedTimeSpan;
            if ( input is byte[] timeSpanBytes && BufferConvert.ReadInt64OrNull( timeSpanBytes ) is long ticks )
                return (TResult)(object)new TimeSpan( ticks );
            return default;
        }
        if ( typeof( TResult ) == typeof( TimeSpan? ) ) {
            if ( input is TimeSpan timeSpan )
                return (TResult)(object)(TimeSpan?)timeSpan;
            if ( input is string timeSpanText && TimeSpanParser.TryParse( timeSpanText, out TimeSpan parsedTimeSpan ) )
                return (TResult)(object)(TimeSpan?)parsedTimeSpan;
            if ( input is byte[] timeSpanBytes && BufferConvert.ReadInt64OrNull( timeSpanBytes ) is long ticks )
                return (TResult)(object)(TimeSpan?)new TimeSpan( ticks );
            return default;
        }
        if ( typeof( TResult ) == typeof( DateTimeOffset ) ) {
            if ( input is DateTimeOffset offset )
                return (TResult)(object)offset;
            if ( input is string offsetText )
                return GenericTypeConverter.FromDateTimeOffset<TResult>( CharSpanParser.Parse<DateTimeOffset>( offsetText ) );
            return default;
        }
        if ( typeof( TResult ) == typeof( DateTimeOffset? ) ) {
            if ( input is DateTimeOffset offset )
                return (TResult)(object)(DateTimeOffset?)offset;
            if ( input is string offsetText )
                return (TResult)(object)CharSpanParser.Parse<DateTimeOffset?>( offsetText );
            return default;
        }
        if ( typeof( TResult ) == typeof( DateOnly ) ) {
            if ( input is DateOnly dateOnly )
                return (TResult)(object)dateOnly;
            if ( input is string dateText )
                return GenericTypeConverter.FromDateOnly<TResult>( CharSpanParser.Parse<DateOnly>( dateText ) );
            return default;
        }
        if ( typeof( TResult ) == typeof( DateOnly? ) ) {
            if ( input is DateOnly dateOnly )
                return (TResult)(object)(DateOnly?)dateOnly;
            if ( input is string dateText )
                return (TResult)(object)CharSpanParser.Parse<DateOnly?>( dateText );
            return default;
        }
        if ( typeof( TResult ) == typeof( TimeOnly ) ) {
            if ( input is TimeOnly timeOnly )
                return (TResult)(object)timeOnly;
            if ( input is string timeText )
                return GenericTypeConverter.FromTimeOnly<TResult>( CharSpanParser.Parse<TimeOnly>( timeText ) );
            return default;
        }
        if ( typeof( TResult ) == typeof( TimeOnly? ) ) {
            if ( input is TimeOnly timeOnly )
                return (TResult)(object)(TimeOnly?)timeOnly;
            if ( input is string timeText )
                return (TResult)(object)CharSpanParser.Parse<TimeOnly?>( timeText );
            return default;
        }
        if ( TypeMeta<TResult>.IsEnum )
            return EnumHelper.Parse<TInput, TResult>( input );
        if ( typeof( TResult ) == typeof( long ) ) {
            long value = ToLong( input );
            return GenericTypeConverter.FromLong<TResult>( value );
        }
        if ( typeof( TResult ) == typeof( long? ) ) {
            long? nullableValue = ToLongOrNull( input );
            if ( nullableValue == null )
                return default;
            return GenericTypeConverter.FromLong<TResult>( nullableValue.Value );
        }
        if ( typeof( TResult ) == typeof( string ) )
            return GenericTypeConverter.FromString<TResult>( ToInvariantString( input ) );
        if ( typeof( TResult ) == typeof( object ) )
            return (TResult)(object)input;
        return ToRest<TInput, TResult>( input );
    }

    /// <summary>
    /// 使用固定区域文化格式化,格式化异常时返回空字符串
    /// </summary>
    private static string ToInvariantString( object input ) {
        if( input is IFormattable formattable ) {
            try {
                return formattable.ToString( null, CultureInfo.InvariantCulture );
            }
            catch( Exception ) {
                return string.Empty;
            }
        }
        try {
            return input.ToString();
        }
        catch( Exception ) {
            return string.Empty;
        }
    }

    /// <summary>
    /// 通用泛型转换
    /// </summary>
    /// <param name="input">输入值</param>
    private static TResult ToRest<TInput, TResult>( TInput input ) {
        if ( typeof( TResult ) == typeof( float ) ) {
            float value = ToFloat( input );
            return GenericTypeConverter.FromFloat<TResult>( value );
        }
        if ( typeof( TResult ) == typeof( float? ) ) {
            float? nullableValue = ToFloatOrNull( input );
            if ( nullableValue == null )
                return default;
            return GenericTypeConverter.FromFloat<TResult>( nullableValue.Value );
        }
        if ( typeof( TResult ) == typeof( decimal ) ) {
            decimal value = ToDecimal( input );
            return GenericTypeConverter.FromDecimal<TResult>( value );
        }
        if ( typeof( TResult ) == typeof( decimal? ) ) {
            decimal? nullableValue = ToDecimalOrNull( input );
            if ( nullableValue == null )
                return default;
            return GenericTypeConverter.FromDecimal<TResult>( nullableValue.Value );
        }
        if ( typeof( TResult ) == typeof( byte ) ) {
            byte value = ToByte( input );
            return GenericTypeConverter.FromByte<TResult>( value );
        }
        if ( typeof( TResult ) == typeof( byte? ) ) {
            byte? nullableValue = ToByteOrNull( input );
            if ( nullableValue == null )
                return default;
            return GenericTypeConverter.FromByte<TResult>( nullableValue.Value );
        }
        if ( typeof( TResult ) == typeof( short ) ) {
            short value = ToShort( input );
            return GenericTypeConverter.FromShort<TResult>( value );
        }
        if ( typeof( TResult ) == typeof( short? ) ) {
            short? nullableValue = ToShortOrNull( input );
            if ( nullableValue == null )
                return default;
            return GenericTypeConverter.FromShort<TResult>( nullableValue.Value );
        }
        if ( typeof( TResult ) == typeof( sbyte ) ) {
            sbyte value = ToSByte( input );
            return GenericTypeConverter.FromSByte<TResult>( value );
        }
        if ( typeof( TResult ) == typeof( sbyte? ) ) {
            sbyte? nullableValue = ToSByteOrNull( input );
            if ( nullableValue == null )
                return default;
            return GenericTypeConverter.FromSByte<TResult>( nullableValue.Value );
        }        
        if ( typeof( TResult ) == typeof( ushort ) ) {
            ushort value = ToUShort( input );
            return GenericTypeConverter.FromUShort<TResult>( value );
        }
        if ( typeof( TResult ) == typeof( ushort? ) ) {
            ushort? nullableValue = ToUShortOrNull( input );
            if ( nullableValue == null )
                return default;
            return GenericTypeConverter.FromUShort<TResult>( nullableValue.Value );
        }        
        if ( typeof( TResult ) == typeof( uint ) ) {
            uint value = ToUInt( input );
            return GenericTypeConverter.FromUInt<TResult>( value );
        }
        if ( typeof( TResult ) == typeof( uint? ) ) {
            uint? nullableValue = ToUIntOrNull( input );
            if ( nullableValue == null )
                return default;
            return GenericTypeConverter.FromUInt<TResult>( nullableValue.Value );
        }        
        if ( typeof( TResult ) == typeof( ulong ) ) {
            ulong value = ToULong( input );
            return GenericTypeConverter.FromULong<TResult>( value );
        }
        if ( typeof( TResult ) == typeof( ulong? ) ) {
            ulong? nullableValue = ToULongOrNull( input );
            if ( nullableValue == null )
                return default;
            return GenericTypeConverter.FromULong<TResult>( nullableValue.Value );
        }
        if ( typeof( TResult ) == typeof( byte[] ) ) {
            byte[] value = ToBytes( input );
            return GenericTypeConverter.FromByteArray<TResult>( value );
        }
        return default;
    }

    /// <summary>
    /// 通用泛型转换
    /// </summary>
    /// <typeparam name="T">目标类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static T To<T>( bool input ) {
        return To<bool, T>( input );
    }

    /// <summary>
    /// 通用泛型转换
    /// </summary>
    /// <typeparam name="T">目标类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static T To<T>( bool? input ) {
        if ( input.HasValue == false )
            return default;
        return To<T>( input.Value );
    }

    /// <summary>
    /// 通用泛型转换
    /// </summary>
    /// <typeparam name="T">目标类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static T To<T>( byte input ) {
        return To<byte, T>( input );
    }

    /// <summary>
    /// 通用泛型转换
    /// </summary>
    /// <typeparam name="T">目标类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static T To<T>( byte? input ) {
        if ( input.HasValue == false )
            return default;
        return To<T>( input.Value );
    }

    /// <summary>
    /// 通用泛型转换
    /// </summary>
    /// <typeparam name="T">目标类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static T To<T>( sbyte input ) {
        return To<sbyte, T>( input );
    }

    /// <summary>
    /// 通用泛型转换
    /// </summary>
    /// <typeparam name="T">目标类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static T To<T>( sbyte? input ) {
        if ( input.HasValue == false )
            return default;
        return To<T>( input.Value );
    }

    /// <summary>
    /// 通用泛型转换
    /// </summary>
    /// <typeparam name="T">目标类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static T To<T>( short input ) {
        return To<short, T>( input );
    }

    /// <summary>
    /// 通用泛型转换
    /// </summary>
    /// <typeparam name="T">目标类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static T To<T>( short? input ) {
        if ( input.HasValue == false )
            return default;
        return To<T>( input.Value );
    }

    /// <summary>
    /// 通用泛型转换
    /// </summary>
    /// <typeparam name="T">目标类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static T To<T>( ushort input ) {
        return To<ushort, T>( input );
    }

    /// <summary>
    /// 通用泛型转换
    /// </summary>
    /// <typeparam name="T">目标类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static T To<T>( ushort? input ) {
        if ( input.HasValue == false )
            return default;
        return To<T>( input.Value );
    }

    /// <summary>
    /// 通用泛型转换
    /// </summary>
    /// <typeparam name="T">目标类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static T To<T>( int input ) {
        return To<int, T>( input );
    }

    /// <summary>
    /// 通用泛型转换
    /// </summary>
    /// <typeparam name="T">目标类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static T To<T>( int? input ) {
        if ( input.HasValue == false )
            return default;
        return To<T>( input.Value );
    }

    /// <summary>
    /// 通用泛型转换
    /// </summary>
    /// <typeparam name="T">目标类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static T To<T>( uint input ) {
        return To<uint, T>( input );
    }

    /// <summary>
    /// 通用泛型转换
    /// </summary>
    /// <typeparam name="T">目标类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static T To<T>( uint? input ) {
        if ( input.HasValue == false )
            return default;
        return To<T>( input.Value );
    }

    /// <summary>
    /// 通用泛型转换
    /// </summary>
    /// <typeparam name="T">目标类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static T To<T>( long input ) {
        return To<long, T>( input );
    }

    /// <summary>
    /// 通用泛型转换
    /// </summary>
    /// <typeparam name="T">目标类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static T To<T>( long? input ) {
        if ( input.HasValue == false )
            return default;
        return To<T>( input.Value );
    }

    /// <summary>
    /// 通用泛型转换
    /// </summary>
    /// <typeparam name="T">目标类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static T To<T>( ulong input ) {
        return To<ulong, T>( input );
    }

    /// <summary>
    /// 通用泛型转换
    /// </summary>
    /// <typeparam name="T">目标类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static T To<T>( ulong? input ) {
        if ( input.HasValue == false )
            return default;
        return To<T>( input.Value );
    }

    /// <summary>
    /// 通用泛型转换
    /// </summary>
    /// <typeparam name="T">目标类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static T To<T>( float input ) {
        return To<float, T>( input );
    }

    /// <summary>
    /// 通用泛型转换
    /// </summary>
    /// <typeparam name="T">目标类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static T To<T>( float? input ) {
        if ( input.HasValue == false )
            return default;
        return To<T>( input.Value );
    }

    /// <summary>
    /// 通用泛型转换
    /// </summary>
    /// <typeparam name="T">目标类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static T To<T>( double input ) {
        return To<double, T>( input );
    }

    /// <summary>
    /// 通用泛型转换
    /// </summary>
    /// <typeparam name="T">目标类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static T To<T>( double? input ) {
        if ( input.HasValue == false )
            return default;
        return To<T>( input.Value );
    }

    /// <summary>
    /// 通用泛型转换
    /// </summary>
    /// <typeparam name="T">目标类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static T To<T>( decimal input ) {
        return To<decimal, T>( input );
    }

    /// <summary>
    /// 通用泛型转换
    /// </summary>
    /// <typeparam name="T">目标类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static T To<T>( decimal? input ) {
        if ( input.HasValue == false )
            return default;
        return To<T>( input.Value );
    }

    /// <summary>
    /// 通用泛型转换
    /// </summary>
    /// <typeparam name="T">目标类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static T To<T>( DateTime input ) {
        return To<DateTime, T>( input );
    }

    /// <summary>
    /// 通用泛型转换
    /// </summary>
    /// <typeparam name="T">目标类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static T To<T>( DateTime? input ) {
        if ( input.HasValue == false )
            return default;
        return To<T>( input.Value );
    }

    /// <summary>
    /// 通用泛型转换
    /// </summary>
    /// <typeparam name="T">目标类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static T To<T>( Guid input ) {
        return To<Guid, T>( input );
    }

    /// <summary>
    /// 通用泛型转换
    /// </summary>
    /// <typeparam name="T">目标类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static T To<T>( Guid? input ) {
        if ( input.HasValue == false )
            return default;
        return To<T>( input.Value );
    }

    /// <summary>
    /// 通用泛型转换
    /// </summary>
    /// <typeparam name="T">目标类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static T To<T>( ReadOnlySpan<char> input ) {
        return CharSpanParser.Parse<T>( input );
    }

    /// <summary>
    /// 通用泛型转换,字节跨度按二进制读取
    /// </summary>
    /// <typeparam name="T">目标类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    [EnumParse]
    public static T To<T>( ReadOnlySpan<byte> input, bool isLittleEndian = true ) {
        Type targetType = typeof( T );
        if ( targetType == typeof( bool ) )
            return GenericTypeConverter.FromBool<T>( BufferConvert.ReadBoolOrNull( input ) ?? false );
        if ( targetType == typeof( bool? ) )
            return (T)(object)BufferConvert.ReadBoolOrNull( input );
        if ( targetType == typeof( byte ) )
            return GenericTypeConverter.FromByte<T>( BufferConvert.ReadByteOrNull( input ) ?? 0 );
        if ( targetType == typeof( byte? ) )
            return (T)(object)BufferConvert.ReadByteOrNull( input );
        if ( targetType == typeof( sbyte ) )
            return GenericTypeConverter.FromSByte<T>( BufferConvert.ReadSByteOrNull( input ) ?? 0 );
        if ( targetType == typeof( sbyte? ) )
            return (T)(object)BufferConvert.ReadSByteOrNull( input );
        if ( targetType == typeof( short ) )
            return GenericTypeConverter.FromShort<T>( BufferConvert.ReadInt16OrNull( input, isLittleEndian ) ?? 0 );
        if ( targetType == typeof( short? ) )
            return (T)(object)BufferConvert.ReadInt16OrNull( input, isLittleEndian );
        if ( targetType == typeof( ushort ) )
            return GenericTypeConverter.FromUShort<T>( BufferConvert.ReadUInt16OrNull( input, isLittleEndian ) ?? 0 );
        if ( targetType == typeof( ushort? ) )
            return (T)(object)BufferConvert.ReadUInt16OrNull( input, isLittleEndian );
        if ( targetType == typeof( int ) )
            return GenericTypeConverter.FromInt<T>( BufferConvert.ReadInt32OrNull( input, isLittleEndian ) ?? 0 );
        if ( targetType == typeof( int? ) )
            return (T)(object)BufferConvert.ReadInt32OrNull( input, isLittleEndian );
        if ( targetType == typeof( uint ) )
            return GenericTypeConverter.FromUInt<T>( BufferConvert.ReadUInt32OrNull( input, isLittleEndian ) ?? 0 );
        if ( targetType == typeof( uint? ) )
            return (T)(object)BufferConvert.ReadUInt32OrNull( input, isLittleEndian );
        if ( targetType == typeof( long ) )
            return GenericTypeConverter.FromLong<T>( BufferConvert.ReadInt64OrNull( input, isLittleEndian ) ?? 0 );
        if ( targetType == typeof( long? ) )
            return (T)(object)BufferConvert.ReadInt64OrNull( input, isLittleEndian );
        if ( targetType == typeof( ulong ) )
            return GenericTypeConverter.FromULong<T>( BufferConvert.ReadUInt64OrNull( input, isLittleEndian ) ?? 0 );
        if ( targetType == typeof( ulong? ) )
            return (T)(object)BufferConvert.ReadUInt64OrNull( input, isLittleEndian );
        if ( targetType == typeof( float ) )
            return GenericTypeConverter.FromFloat<T>( BufferConvert.ReadSingleOrNull( input, isLittleEndian ) ?? 0f );
        if ( targetType == typeof( float? ) )
            return (T)(object)BufferConvert.ReadSingleOrNull( input, isLittleEndian );
        if ( targetType == typeof( double ) )
            return GenericTypeConverter.FromDouble<T>( BufferConvert.ReadDoubleOrNull( input, isLittleEndian ) ?? 0d );
        if ( targetType == typeof( double? ) )
            return (T)(object)BufferConvert.ReadDoubleOrNull( input, isLittleEndian );
        if ( targetType == typeof( decimal ) )
            return GenericTypeConverter.FromDecimal<T>( BufferConvert.ReadDecimalOrNull( input, isLittleEndian ) ?? 0m );
        if ( targetType == typeof( decimal? ) )
            return (T)(object)BufferConvert.ReadDecimalOrNull( input, isLittleEndian );
        if ( targetType == typeof( char ) )
            return GenericTypeConverter.FromChar<T>( BufferConvert.ReadCharOrNull( input, isLittleEndian ) ?? '\0' );
        if ( targetType == typeof( char? ) )
            return (T)(object)BufferConvert.ReadCharOrNull( input, isLittleEndian );
        if ( targetType == typeof( DateTime ) )
            return GenericTypeConverter.FromDateTime<T>( BufferConvert.ReadDateTimeOrNull( input, isLittleEndian ) ?? default );
        if ( targetType == typeof( DateTime? ) )
            return (T)(object)BufferConvert.ReadDateTimeOrNull( input, isLittleEndian );
        if ( targetType == typeof( Guid ) )
            return GenericTypeConverter.FromGuid<T>( BufferConvert.ReadGuidOrNull( input, isLittleEndian ) ?? Guid.Empty );
        if ( targetType == typeof( Guid? ) )
            return (T)(object)BufferConvert.ReadGuidOrNull( input, isLittleEndian );
        if ( targetType == typeof( string ) )
            return GenericTypeConverter.FromString<T>( BufferConvert.ReadString( input ) );
        if ( targetType == typeof( byte[] ) )
            return GenericTypeConverter.FromByteArray<T>( input.ToArray() );
        if ( targetType == typeof( TimeSpan ) ) {
            long? ticks = BufferConvert.ReadInt64OrNull( input, isLittleEndian );
            return GenericTypeConverter.FromTimeSpan<T>( ticks.HasValue ? new TimeSpan( ticks.Value ) : default );
        }
        if ( targetType == typeof( TimeSpan? ) ) {
            long? ticks = BufferConvert.ReadInt64OrNull( input, isLittleEndian );
            return (T)(object)( ticks.HasValue ? new TimeSpan( ticks.Value ) : (TimeSpan?)null );
        }
        return default;
    }

    /// <summary>
    /// 通用泛型转换
    /// </summary>
    /// <typeparam name="T">目标类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    [EnumParse]
    public static T To<T>( byte[] input, bool isLittleEndian = true ) {
        if( input == null )
            return default;
        if( typeof( T ) == typeof( byte[] ) )
            return GenericTypeConverter.FromByteArray<T>( input );
        if( typeof( T ) == typeof( string ) )
            return GenericTypeConverter.FromString<T>( ToInvariantString( input ) );
        if( typeof( T ) == typeof( object ) )
            return (T)(object)input;
        return To<T>( input.AsSpan(), isLittleEndian );
    }

    #endregion    
}