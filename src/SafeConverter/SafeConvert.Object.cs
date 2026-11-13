namespace SafeConverter;

/// <summary>
/// 类型转换
/// </summary>
public static partial class SafeConvert {

    #region ToBoolOrNullFromObject

    /// <summary>
    /// 转换为可空布尔值
    /// </summary>
    /// <param name="input">输入值</param>
    public static bool? ToBoolOrNullFromObject( object input ) {
        if ( input == null )
            return null;
        Type type = input.GetType();
        if ( type == typeof( bool ) )
            return (bool)input;
        if ( type == typeof( string ) )
            return CharSpanParser.Parse<bool?>( (string)input );
        if ( type == typeof( int ) )
            return (int)input != 0;
        if ( type.IsEnum ) {
            Int128? value = EnumHelper.GetRawValueFromObject( input );
            return value.HasValue ? value.Value != 0 : null;
        }
        return ToBoolOrNullFromObjectRest( type, input );
    }

    /// <summary>
    /// 转换为可空布尔值
    /// </summary>
    private static bool? ToBoolOrNullFromObjectRest( Type type, object input ) {
        if ( type == typeof( char ) )
            return (char)input != 0;
        if ( type == typeof( byte ) )
            return (byte)input != 0;
        if ( type == typeof( sbyte ) )
            return (sbyte)input != 0;
        if ( type == typeof( short ) )
            return (short)input != 0;
        if ( type == typeof( ushort ) )
            return (ushort)input != 0;
        if ( type == typeof( uint ) )
            return (uint)input != 0;
        if ( type == typeof( long ) )
            return (long)input != 0;
        if ( type == typeof( ulong ) )
            return (ulong)input != 0;
        if ( type == typeof( float ) )
            return (float)input != 0f;
        if ( type == typeof( double ) )
            return (double)input != 0d;
        if ( type == typeof( decimal ) )
            return (decimal)input != 0m;
        if ( type == typeof( byte[] ) )
            return BufferConvert.ReadBoolOrNull( (byte[])input );
        return null;
    }

    #endregion

    #region ToByteOrNullFromObject

    /// <summary>
    /// 转换为8位可空无符号整数 - object
    /// </summary>
    /// <param name="input">输入值</param>
    public static byte? ToByteOrNullFromObject( object input ) {
        if ( input == null )
            return null;
        Type type = input.GetType();
        if ( type == typeof( byte ) )
            return (byte)input;
        if ( type == typeof( string ) )
            return CharSpanParser.Parse<byte?>( (string)input );
        if ( type == typeof( int ) )
            return ConvertToByte( (int)input );
        if ( type.IsEnum ) {
            int? value = EnumHelper.GetValue( type, input );
            return value.HasValue ? ConvertToByte( value.Value ) : null;
        }
        return ToByteOrNullFromObjectRest( type, input );
    }

    /// <summary>
    /// 转换为8位可空无符号整数
    /// </summary>
    private static byte? ToByteOrNullFromObjectRest( Type type, object input ) {
        if ( type == typeof( bool ) )
            return ConvertToByte( (bool)input );
        if ( type == typeof( char ) )
            return ConvertToByte( (char)input );
        if ( type == typeof( sbyte ) )
            return ConvertToByte( (sbyte)input );
        if ( type == typeof( short ) )
            return ConvertToByte( (short)input );
        if ( type == typeof( ushort ) )
            return ConvertToByte( (ushort)input );
        if ( type == typeof( uint ) )
            return ConvertToByte( (uint)input );
        if ( type == typeof( long ) )
            return ConvertToByte( (long)input );
        if ( type == typeof( ulong ) )
            return ConvertToByte( (ulong)input );
        if ( type == typeof( float ) )
            return ConvertToByte( (float)input );
        if ( type == typeof( double ) )
            return ConvertToByte( (double)input );
        if ( type == typeof( decimal ) )
            return ConvertToByte( (decimal)input );
        if ( type == typeof( byte[] ) )
            return BufferConvert.ReadByteOrNull( (byte[])input );
        return null;
    }

    #endregion

    #region ToSByteOrNullFromObject

    /// <summary>
    /// 转换为8位可空有符号整数 - object
    /// </summary>
    /// <param name="input">输入值</param>
    public static sbyte? ToSByteOrNullFromObject( object input ) {
        if ( input == null )
            return null;
        Type type = input.GetType();
        if ( type == typeof( sbyte ) )
            return (sbyte)input;
        if ( type == typeof( string ) )
            return CharSpanParser.Parse<sbyte?>( (string)input );
        if ( type == typeof( int ) )
            return ConvertToSByte( (int)input );
        if ( type.IsEnum ) {
            int? value = EnumHelper.GetValue( type, input );
            return value.HasValue ? ConvertToSByte( value.Value ) : null;
        }
        return ToSByteOrNullFromObjectRest( type, input );
    }

    /// <summary>
    /// 转换为8位可空有符号整数
    /// </summary>
    private static sbyte? ToSByteOrNullFromObjectRest( Type type, object input ) {
        if ( type == typeof( bool ) )
            return ConvertToSByte( (bool)input );
        if ( type == typeof( char ) )
            return ConvertToSByte( (char)input );
        if ( type == typeof( byte ) )
            return ConvertToSByte( (byte)input );
        if ( type == typeof( short ) )
            return ConvertToSByte( (short)input );
        if ( type == typeof( ushort ) )
            return ConvertToSByte( (ushort)input );
        if ( type == typeof( uint ) )
            return ConvertToSByte( (uint)input );
        if ( type == typeof( long ) )
            return ConvertToSByte( (long)input );
        if ( type == typeof( ulong ) )
            return ConvertToSByte( (ulong)input );
        if ( type == typeof( float ) )
            return ConvertToSByte( (float)input );
        if ( type == typeof( double ) )
            return ConvertToSByte( (double)input );
        if ( type == typeof( decimal ) )
            return ConvertToSByte( (decimal)input );
        if ( type == typeof( byte[] ) )
            return BufferConvert.ReadSByteOrNull( (byte[])input );
        return null;
    }
    #endregion

    #region ToInt16OrNullFromObject

    /// <summary>
    /// 转换为可空16位有符号整数 - object
    /// </summary>
    /// <param name="input">输入值</param>
    public static short? ToInt16OrNullFromObject( object input ) {
        return ToShortOrNullFromObject( input );
    }

    /// <summary>
    /// 转换为可空16位有符号整数 - object
    /// </summary>
    /// <param name="input">输入值</param>
    public static short? ToShortOrNullFromObject( object input ) {
        if ( input == null )
            return null;
        Type type = input.GetType();
        if ( type == typeof( short ) )
            return (short)input;
        if ( type == typeof( string ) )
            return CharSpanParser.Parse<short?>( (string)input );
        if ( type == typeof( int ) )
            return ConvertToShort( (int)input );
        if ( type.IsEnum ) {
            int? value = EnumHelper.GetValue( type, input );
            return value.HasValue ? ConvertToShort( value.Value ) : null;
        }
        return ToShortOrNullFromObjectRest( type, input );
    }

    /// <summary>
    /// 转换为可空16位有符号整数
    /// </summary>
    private static short? ToShortOrNullFromObjectRest( Type type, object input ) {
        if ( type == typeof( bool ) )
            return ConvertToShort( (bool)input );
        if ( type == typeof( char ) )
            return ConvertToShort( (char)input );
        if ( type == typeof( byte ) )
            return (byte)input;
        if ( type == typeof( sbyte ) )
            return (sbyte)input;
        if ( type == typeof( ushort ) )
            return ConvertToShort( (ushort)input );
        if ( type == typeof( uint ) )
            return ConvertToShort( (uint)input );
        if ( type == typeof( long ) )
            return ConvertToShort( (long)input );
        if ( type == typeof( ulong ) )
            return ConvertToShort( (ulong)input );
        if ( type == typeof( float ) )
            return ConvertToShort( (float)input );
        if ( type == typeof( double ) )
            return ConvertToShort( (double)input );
        if ( type == typeof( decimal ) )
            return ConvertToShort( (decimal)input );
        if ( type == typeof( byte[] ) )
            return BufferConvert.ReadInt16OrNull( (byte[])input );
        return null;
    }

    #endregion

    #region ToUInt16OrNullFromObject

    /// <summary>
    /// 转换为可空16位无符号整数 - object
    /// </summary>
    /// <param name="input">输入值</param>
    public static ushort? ToUInt16OrNullFromObject( object input ) {
        return ToUShortOrNullFromObject( input );
    }

    /// <summary>
    /// 转换为可空16位无符号整数 - object
    /// </summary>
    /// <param name="input">输入值</param>
    public static ushort? ToUShortOrNullFromObject( object input ) {
        if ( input == null )
            return null;
        Type type = input.GetType();
        if ( type == typeof( ushort ) )
            return (ushort)input;
        if ( type == typeof( string ) )
            return CharSpanParser.Parse<ushort?>( (string)input );
        if ( type == typeof( int ) )
            return ConvertToUShort( (int)input );
        if ( type.IsEnum ) {
            int? value = EnumHelper.GetValue( type, input );
            return value.HasValue ? ConvertToUShort( value.Value ) : null;
        }
        return ToUShortOrNullFromObjectRest( type, input );
    }

    /// <summary>
    /// 转换为可空16位无符号整数
    /// </summary>
    private static ushort? ToUShortOrNullFromObjectRest( Type type, object input ) {
        if ( type == typeof( bool ) )
            return ConvertToUShort( (bool)input );
        if ( type == typeof( char ) )
            return ConvertToUShort( (char)input );
        if ( type == typeof( byte ) )
            return (byte)input;
        if ( type == typeof( sbyte ) )
            return ConvertToUShort( (sbyte)input );
        if ( type == typeof( short ) )
            return ConvertToUShort( (short)input );
        if ( type == typeof( uint ) )
            return ConvertToUShort( (uint)input );
        if ( type == typeof( long ) )
            return ConvertToUShort( (long)input );
        if ( type == typeof( ulong ) )
            return ConvertToUShort( (ulong)input );
        if ( type == typeof( float ) )
            return ConvertToUShort( (float)input );
        if ( type == typeof( double ) )
            return ConvertToUShort( (double)input );
        if ( type == typeof( decimal ) )
            return ConvertToUShort( (decimal)input );
        if ( type == typeof( byte[] ) )
            return BufferConvert.ReadUInt16OrNull( (byte[])input );
        return null;
    }

    #endregion

    #region ToInt32OrNullFromObject

    /// <summary>
    /// 转换为可空32位有符号整数 - object
    /// </summary>
    /// <param name="input">输入值</param>
    public static int? ToInt32OrNullFromObject( object input ) {
        return ToIntOrNullFromObject( input );
    }

    /// <summary>
    /// 转换为可空32位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    public static int? ToIntOrNullFromObject( object input ) {
        if ( input == null )
            return null;
        // 常见装箱类型用模式匹配直达,避免 GetType 虚调用后再比较类型句柄
        if ( input is int intValue )
            return intValue;
        if ( input is string text )
            return CharSpanParser.ParseInt32OrNull( text );
        if ( input is long longValue )
            return ConvertToInt( longValue );
        if ( input is System.Enum )
            return EnumHelper.GetValue( input.GetType(), input );
        Type type = input.GetType();
        return ToIntOrNullFromObjectRest( type, input );
    }

    /// <summary>
    /// 转换为可空32位有符号整数
    /// </summary>
    private static int? ToIntOrNullFromObjectRest( Type type, object input ) {
        if ( type == typeof( bool ) )
            return ConvertToInt( (bool)input );
        if ( type == typeof( char ) )
            return (char)input;
        if ( type == typeof( byte ) )
            return (byte)input;
        if ( type == typeof( sbyte ) )
            return (sbyte)input;
        if ( type == typeof( short ) )
            return (short)input;
        if ( type == typeof( ushort ) )
            return (ushort)input;
        if ( type == typeof( uint ) )
            return ConvertToInt( (uint)input );
        if ( type == typeof( ulong ) )
            return ConvertToInt( (ulong)input );
        if ( type == typeof( float ) )
            return ConvertToInt( (float)input );
        if ( type == typeof( double ) )
            return ConvertToInt( (double)input );
        if ( type == typeof( decimal ) )
            return ConvertToInt( (decimal)input );
        if ( type == typeof( byte[] ) )
            return BufferConvert.ReadInt32OrNull( (byte[])input );
        return null;
    }

    #endregion

    #region ToUInt32OrNullFromObject

    /// <summary>
    /// 转换为可空32位无符号整数 - object
    /// </summary>
    /// <param name="input">输入值</param>
    public static uint? ToUInt32OrNullFromObject( object input ) {
        return ToUIntOrNullFromObject( input );
    }

    /// <summary>
    /// 转换为可空32位无符号整数 - object
    /// </summary>
    /// <param name="input">输入值</param>
    public static uint? ToUIntOrNullFromObject( object input ) {
        if ( input == null )
            return null;
        Type type = input.GetType();
        if ( type == typeof( uint ) )
            return (uint)input;
        if ( type == typeof( string ) )
            return CharSpanParser.Parse<uint?>( (string)input );
        if ( type == typeof( int ) )
            return ConvertToUInt( (int)input );
        if ( type.IsEnum ) {
            ulong? enumVal = EnumHelper.GetULongValueFromObject( input );
            return enumVal.HasValue ? ConvertToUInt( enumVal.Value ) : null;
        }
        return ToUIntOrNullFromObjectRest( type, input );
    }

    /// <summary>
    /// 转换为可空32位无符号整数
    /// </summary>
    private static uint? ToUIntOrNullFromObjectRest( Type type, object input ) {
        if ( type == typeof( bool ) )
            return ConvertToUInt( (bool)input );
        if ( type == typeof( char ) )
            return ConvertToUInt( (char)input );
        if ( type == typeof( byte ) )
            return (byte)input;
        if ( type == typeof( sbyte ) )
            return ConvertToUInt( (sbyte)input );
        if ( type == typeof( short ) )
            return ConvertToUInt( (short)input );
        if ( type == typeof( ushort ) )
            return (ushort)input;
        if ( type == typeof( long ) )
            return ConvertToUInt( (long)input );
        if ( type == typeof( ulong ) )
            return ConvertToUInt( (ulong)input );
        if ( type == typeof( float ) )
            return ConvertToUInt( (float)input );
        if ( type == typeof( double ) )
            return ConvertToUInt( (double)input );
        if ( type == typeof( decimal ) )
            return ConvertToUInt( (decimal)input );
        if ( type == typeof( byte[] ) )
            return BufferConvert.ReadUInt32OrNull( (byte[])input );
        return null;
    }

    #endregion

    #region ToInt64OrNullFromObject

    /// <summary>
    /// 转换为可空64位有符号整数 - object
    /// </summary>
    /// <param name="input">输入值</param>
    public static long? ToInt64OrNullFromObject( object input ) {
        return ToLongOrNullFromObject( input );
    }

    /// <summary>
    /// 转换为可空64位有符号整数 - object
    /// </summary>
    /// <param name="input">输入值</param>
    public static long? ToLongOrNullFromObject( object input ) {
        if ( input == null )
            return null;
        Type type = input.GetType();
        if ( type == typeof( long ) )
            return (long)input;
        if ( type == typeof( string ) )
            return CharSpanParser.Parse<long?>( (string)input );
        if ( type == typeof( int ) )
            return (int)input;
        if ( type.IsEnum )
            return EnumHelper.GetLongValueFromObject( input );
        return ToLongOrNullFromObjectRest( type, input );
    }

    /// <summary>
    /// 转换为可空64位有符号整数
    /// </summary>
    private static long? ToLongOrNullFromObjectRest( Type type, object input ) {
        if ( type == typeof( bool ) )
            return ConvertToLong( (bool)input );
        if ( type == typeof( char ) )
            return ConvertToLong( (char)input );
        if ( type == typeof( byte ) )
            return (byte)input;
        if ( type == typeof( sbyte ) )
            return (sbyte)input;
        if ( type == typeof( short ) )
            return (short)input;
        if ( type == typeof( ushort ) )
            return (ushort)input;
        if ( type == typeof( uint ) )
            return (uint)input;
        if ( type == typeof( ulong ) )
            return ConvertToLong( (ulong)input );
        if ( type == typeof( float ) )
            return ConvertToLong( (float)input );
        if ( type == typeof( double ) )
            return ConvertToLong( (double)input );
        if ( type == typeof( decimal ) )
            return ConvertToLong( (decimal)input );
        if ( type == typeof( byte[] ) )
            return BufferConvert.ReadInt64OrNull( (byte[])input );
        return null;
    }

    #endregion

    #region ToUInt64OrNullFromObject

    /// <summary>
    /// 转换为可空64位无符号整数 - object
    /// </summary>
    /// <param name="input">输入值</param>
    public static ulong? ToUInt64OrNullFromObject( object input ) {
        return ToULongOrNullFromObject( input );
    }

    /// <summary>
    /// 转换为可空64位无符号整数 - object
    /// </summary>
    /// <param name="input">输入值</param>
    public static ulong? ToULongOrNullFromObject( object input ) {
        if ( input == null )
            return null;
        Type type = input.GetType();
        if ( type == typeof( ulong ) )
            return (ulong)input;
        if ( type == typeof( string ) )
            return CharSpanParser.Parse<ulong?>( (string)input );
        if ( type == typeof( int ) )
            return ConvertToULong( (int)input );
        if ( type.IsEnum )
            return EnumHelper.GetULongValueFromObject( input );
        return ToULongOrNullFromObjectRest( type, input );
    }

    /// <summary>
    /// 转换为可空64位无符号整数
    /// </summary>
    private static ulong? ToULongOrNullFromObjectRest( Type type, object input ) {
        if ( type == typeof( bool ) )
            return ConvertToULong( (bool)input );
        if ( type == typeof( char ) )
            return ConvertToULong( (char)input );
        if ( type == typeof( byte ) )
            return (byte)input;
        if ( type == typeof( sbyte ) )
            return ConvertToULong( (sbyte)input );
        if ( type == typeof( short ) )
            return ConvertToULong( (short)input );
        if ( type == typeof( ushort ) )
            return (ushort)input;
        if ( type == typeof( uint ) )
            return (uint)input;
        if ( type == typeof( long ) )
            return ConvertToULong( (long)input );
        if ( type == typeof( float ) )
            return ConvertToULong( (float)input );
        if ( type == typeof( double ) )
            return ConvertToULong( (double)input );
        if ( type == typeof( decimal ) )
            return ConvertToULong( (decimal)input );
        if ( type == typeof( byte[] ) )
            return BufferConvert.ReadUInt64OrNull( (byte[])input );
        return null;
    }
    #endregion

    #region ToFloatOrNullFromObject

    /// <summary>
    /// 转换为可空32位单精度浮点数 - object
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="digits">保留的小数位数，采用四舍五入, 值为 null 时保持原值</param>
    public static float? ToFloatOrNullFromObject( object input, int? digits = null ) {
        if ( input == null )
            return null;
        Type type = input.GetType();
        float? value = null;
        if ( type == typeof( float ) )
            value = (float)input;
        else if ( type == typeof( string ) )
            value = CharSpanParser.Parse<float?>( (string)input );
        else if ( type == typeof( double ) )
            value = ConvertToFloat( (double)input );
        else if ( type == typeof( int ) )
            value = (int)input;
        else if ( type.IsEnum ) {
            Int128? raw = EnumHelper.GetRawValueFromObject( input );
            value = raw.HasValue ? (float)raw.Value : null;
        }
        else {
            value = ToFloatOrNullFromObjectRest( type, input );
        }
        return Rounding( value, digits );
    }

    /// <summary>
    /// 转换为可空32位单精度浮点数
    /// </summary>
    private static float? ToFloatOrNullFromObjectRest( Type type, object input ) {
        if ( type == typeof( bool ) )
            return ConvertToFloat( (bool)input );
        if ( type == typeof( char ) )
            return ConvertToFloat( (char)input );
        if ( type == typeof( byte ) )
            return (byte)input;
        if ( type == typeof( sbyte ) )
            return (sbyte)input;
        if ( type == typeof( short ) )
            return (short)input;
        if ( type == typeof( ushort ) )
            return (ushort)input;
        if ( type == typeof( uint ) )
            return (uint)input;
        if ( type == typeof( long ) )
            return (long)input;
        if ( type == typeof( ulong ) )
            return (ulong)input;
        if ( type == typeof( decimal ) )
            return (float)(decimal)input;
        if ( type == typeof( byte[] ) )
            return BufferConvert.ReadSingleOrNull( (byte[])input );
        return null;
    }

    #endregion

    #region ToDoubleOrNullFromObject

    /// <summary>
    /// 转换为可空64位双精度浮点数 - object
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="digits">保留的小数位数，采用四舍五入, 值为 null 时保持原值</param>
    public static double? ToDoubleOrNullFromObject( object input, int? digits = null ) {
        if ( input == null )
            return null;
        Type type = input.GetType();
        double? value = null;
        if ( type == typeof( double ) )
            value = (double)input;
        else if ( type == typeof( string ) )
            value = CharSpanParser.Parse<double?>( (string)input );
        else if ( type == typeof( int ) )
            value = (int)input;
        else if ( type == typeof( float ) )
            value = (float)input;
        else if ( type.IsEnum ) {
            Int128? raw = EnumHelper.GetRawValueFromObject( input );
            value = raw.HasValue ? (double)raw.Value : null;
        }
        else {
            value = ToDoubleOrNullFromObjectRest( type, input );
        }
        return Rounding( value, digits );
    }

    /// <summary>
    /// 转换为可空64位双精度浮点数
    /// </summary>
    private static double? ToDoubleOrNullFromObjectRest( Type type, object input ) {
        if ( type == typeof( bool ) )
            return ConvertToDouble( (bool)input );
        if ( type == typeof( char ) )
            return ConvertToDouble( (char)input );
        if ( type == typeof( byte ) )
            return (byte)input;
        if ( type == typeof( sbyte ) )
            return (sbyte)input;
        if ( type == typeof( short ) )
            return (short)input;
        if ( type == typeof( ushort ) )
            return (ushort)input;
        if ( type == typeof( uint ) )
            return (uint)input;
        if ( type == typeof( long ) )
            return (long)input;
        if ( type == typeof( ulong ) )
            return (ulong)input;
        if ( type == typeof( decimal ) )
            return (double)(decimal)input;
        if ( type == typeof( byte[] ) )
            return BufferConvert.ReadDoubleOrNull( (byte[])input );
        return null;
    }

    #endregion

    #region ToDecimalOrNullFromObject

    /// <summary>
    /// 转换为可空128位高精度十进制浮点数 - object
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="digits">保留的小数位数，采用四舍五入, 值为 null 时保持原值</param>
    public static decimal? ToDecimalOrNullFromObject( object input, int? digits = null ) {
        if ( input == null )
            return null;
        Type type = input.GetType();
        decimal? value = null;
        if ( type == typeof( decimal ) )
            value = (decimal)input;
        else if ( type == typeof( string ) )
            value = CharSpanParser.Parse<decimal?>( (string)input );
        else if ( type == typeof( int ) )
            value = (int)input;
        else if ( type == typeof( float ) )
            value = ConvertToDecimal( (float)input );
        else if ( type == typeof( double ) )
            value = ConvertToDecimal( (double)input );
        else if ( type.IsEnum ) {
            Int128? raw = EnumHelper.GetRawValueFromObject( input );
            value = raw.HasValue ? (decimal)raw.Value : null;
        }
        else {
            value = ToDecimalOrNullFromObjectRest( type, input );
        }
        return Rounding( value, digits );
    }

    /// <summary>
    /// 转换为可空128位高精度十进制浮点数
    /// </summary>
    private static decimal? ToDecimalOrNullFromObjectRest( Type type, object input ) {
        if ( type == typeof( bool ) )
            return ConvertToDecimal( (bool)input );
        if ( type == typeof( char ) )
            return ConvertToDecimal( (char)input );
        if ( type == typeof( byte ) )
            return (byte)input;
        if ( type == typeof( sbyte ) )
            return (sbyte)input;
        if ( type == typeof( short ) )
            return (short)input;
        if ( type == typeof( ushort ) )
            return (ushort)input;
        if ( type == typeof( uint ) )
            return (uint)input;
        if ( type == typeof( long ) )
            return (long)input;
        if ( type == typeof( ulong ) )
            return (ulong)input;
        if ( type == typeof( byte[] ) )
            return BufferConvert.ReadDecimalOrNull( (byte[])input );
        return null;
    }

    #endregion

    #region ToDateTimeOrNullFromObject

    /// <summary>
    /// 转换为可空日期时间 - object
    /// </summary>
    /// <param name="input">输入值</param>
    public static DateTime? ToDateTimeOrNullFromObject( object input ) {
        if ( input == null )
            return null;
        Type type = input.GetType();
        if ( type == typeof( DateTime ) )
            return (DateTime)input;
        if ( type == typeof( DateTimeOffset ) )
            return ( (DateTimeOffset)input ).DateTime;
        if ( type == typeof( DateOnly ) )
            return ( (DateOnly)input ).ToDateTime( TimeOnly.MinValue );
        if ( type == typeof( string ) )
            return CharSpanParser.Parse<DateTime?>( (string)input );
        if ( type == typeof( long ) )
            return ConvertToDateTime( (long)input );
        if ( type == typeof( int ) )
            return ConvertToDateTime( (int)input );
        if ( type == typeof( uint ) )
            return ConvertToDateTime( (uint)input );
        if ( type.IsEnum ) {
            long? value = EnumHelper.GetLongValueFromObject( input );
            return value.HasValue ? ConvertToDateTime( value.Value ) : null;
        }
        return ToDateTimeOrNullFromObjectRest( type, input );
    }

    /// <summary>
    /// 转换为可空日期时间
    /// </summary>
    private static DateTime? ToDateTimeOrNullFromObjectRest( Type type, object input ) {
        if ( type == typeof( char ) )
            return ConvertToDateTime( (long)(char)input );
        if ( type == typeof( ulong ) )
            return ConvertToDateTime( (ulong)input );
        if ( type == typeof( byte[] ) )
            return BufferConvert.ReadDateTimeOrNull( (byte[])input );
        return null;
    }

    /// <summary>
    /// 转换为可空日期偏移 - object,支持 DateTime/DateOnly/字符串
    /// </summary>
    /// <param name="input">输入值</param>
    public static DateTimeOffset? ToDateTimeOffsetOrNullFromObject( object input ) {
        if( input == null )
            return null;
        if( input is DateTimeOffset offset )
            return offset;
        if( input is DateTime dateTime )
            return new DateTimeOffset( dateTime );
        if( input is DateOnly dateOnly )
            return new DateTimeOffset( dateOnly.ToDateTime( TimeOnly.MinValue ) );
        if( input is string text )
            return CharSpanParser.Parse<DateTimeOffset?>( text );
        return null;
    }

    /// <summary>
    /// 转换为可空日期 - object,支持 DateTime/DateTimeOffset/字符串
    /// </summary>
    /// <param name="input">输入值</param>
    public static DateOnly? ToDateOnlyOrNullFromObject( object input ) {
        if( input == null )
            return null;
        if( input is DateOnly dateOnly )
            return dateOnly;
        if( input is DateTime dateTime )
            return DateOnly.FromDateTime( dateTime );
        if( input is DateTimeOffset offset )
            return DateOnly.FromDateTime( offset.DateTime );
        if( input is string text )
            return CharSpanParser.Parse<DateOnly?>( text );
        return null;
    }

    /// <summary>
    /// 转换为可空时间 - object,支持 DateTime/DateTimeOffset/TimeSpan/字符串
    /// </summary>
    /// <param name="input">输入值</param>
    public static TimeOnly? ToTimeOnlyOrNullFromObject( object input ) {
        if( input == null )
            return null;
        if( input is TimeOnly timeOnly )
            return timeOnly;
        if( input is DateTime dateTime )
            return TimeOnly.FromDateTime( dateTime );
        if( input is DateTimeOffset offset )
            return TimeOnly.FromDateTime( offset.DateTime );
        if( input is TimeSpan timeSpan )
            return timeSpan >= TimeSpan.Zero && timeSpan < TimeSpan.FromDays( 1 ) ? TimeOnly.FromTimeSpan( timeSpan ) : null;
        if( input is string text )
            return CharSpanParser.Parse<TimeOnly?>( text );
        return null;
    }

    /// <summary>
    /// 转换为可空时间跨度 - object,支持 TimeSpan/字符串/二进制/整数 Ticks
    /// </summary>
    /// <param name="input">输入值</param>
    public static TimeSpan? ToTimeSpanOrNullFromObject( object input ) {
        if( input == null )
            return null;
        if( input is TimeSpan timeSpan )
            return timeSpan;
        if( input is string text )
            return TimeSpanParser.TryParse( text, out TimeSpan parsed ) ? parsed : null;
        if( input is byte[] bytes )
            return BufferConvert.ReadTimeSpanOrNull( bytes );
        if( Validation.IsInteger( input ) ) {
            Int128? ticks = EnumHelper.GetRawValueFromObject( input );
            if( ticks.HasValue && ticks.Value >= long.MinValue && ticks.Value <= long.MaxValue )
                return new TimeSpan( (long)ticks.Value );
        }
        return null;
    }

    /// <summary>
    /// 转换为可空字符 - object,支持 char/字符串/二进制
    /// </summary>
    /// <param name="input">输入值</param>
    public static char? ToCharOrNullFromObject( object input ) {
        if( input == null )
            return null;
        if( input is char charValue )
            return charValue;
        if( input is string text )
            return CharSpanParser.Parse<char?>( text );
        if( input is byte[] bytes )
            return BufferConvert.ReadCharOrNull( bytes );
        return null;
    }

    #endregion

    #region ToGuidOrNullFromObject

    /// <summary>
    /// 转换为可空 Guid - object
    /// </summary>
    /// <param name="input">输入值</param>
    public static Guid? ToGuidOrNullFromObject( object input ) {
        if ( input == null )
            return null;
        Type type = input.GetType();
        if ( type == typeof( Guid ) )
            return (Guid)input;
        if ( type == typeof( string ) )
            return CharSpanParser.Parse<Guid?>( (string)input );
        if ( type.IsEnum ) {
            Int128? value = EnumHelper.GetRawValueFromObject( input );
            return value.HasValue ? new Guid( unchecked( (uint)value.Value ), 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 ) : null;
        }
        return ToGuidOrNullFromObjectRest( type, input );
    }

    /// <summary>
    /// 转换为可空 Guid
    /// </summary>
    private static Guid? ToGuidOrNullFromObjectRest( Type type, object input ) {
        if ( type == typeof( char ) ) {
            char value = (char)input;
            return value == '\0' ? null : new Guid( value, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 );
        }
        if ( type == typeof( byte[] ) )
            return BufferConvert.ReadGuidOrNull( (byte[])input );
        return null;
    }

    #endregion

    #region To

    /// <summary>
    /// 通用泛型转换
    /// </summary>
    /// <typeparam name="T">目标类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static T To<T>( object input ) {
        if ( input == null )
            return default;
        if ( input is T typed )
            return typed;
        Type targetType = typeof( T );
        // 枚举优先分流:避免在目标类型链末尾才命中,string->enum 快数倍
        if ( TypeMeta<T>.IsEnum ) {
            if ( input is string name )
                return EnumParser.Parse<T>( name );
            return EnumHelper.ParseFromObject<T>( input );
        }
        if ( targetType == typeof( int ) ) {
            int? value = ToIntOrNullFromObject( input );
            return value.HasValue ? GenericTypeConverter.FromInt<T>( value.Value ) : default;
        }
        if ( targetType == typeof( long ) ) {
            long? value = ToLongOrNullFromObject( input );
            return value.HasValue ? GenericTypeConverter.FromLong<T>( value.Value ) : default;
        }
        if ( targetType == typeof( double ) ) {
            double? value = ToDoubleOrNullFromObject( input );
            return value.HasValue ? GenericTypeConverter.FromDouble<T>( value.Value ) : default;
        }
        if ( targetType == typeof( bool ) ) {
            bool? value = ToBoolOrNullFromObject( input );
            return value.HasValue ? GenericTypeConverter.FromBool<T>( value.Value ) : default;
        }
        if ( targetType == typeof( DateTime ) ) {
            DateTime? value = ToDateTimeOrNullFromObject( input );
            return value.HasValue ? GenericTypeConverter.FromDateTime<T>( value.Value ) : default;
        }
        if ( targetType == typeof( Guid ) ) {
            Guid? value = ToGuidOrNullFromObject( input );
            return value.HasValue ? GenericTypeConverter.FromGuid<T>( value.Value ) : default;
        }
        if ( targetType == typeof( string ) )
            return GenericTypeConverter.FromString<T>( ToInvariantString( input ) );
        if ( targetType == typeof( byte[] ) ) {
            // 输入与目标同型时已由 input is T 提前返回,这里只需处理字符串
            if ( input is string text )
                return GenericTypeConverter.FromByteArray<T>( BufferConvert.ToBytes( text ) );
            return default;
        }
        if ( targetType == typeof( char ) ) {
            char? value = ToCharOrNullFromObject( input );
            return value.HasValue ? GenericTypeConverter.FromChar<T>( value.Value ) : default;
        }
        if ( targetType == typeof( char? ) ) {
            return (T)(object)ToCharOrNullFromObject( input );
        }
        if ( targetType == typeof( TimeSpan ) ) {
            TimeSpan? value = ToTimeSpanOrNullFromObject( input );
            return value.HasValue ? GenericTypeConverter.FromTimeSpan<T>( value.Value ) : default;
        }
        if ( targetType == typeof( TimeSpan? ) ) {
            return (T)(object)ToTimeSpanOrNullFromObject( input );
        }
        if ( targetType == typeof( DateTimeOffset ) ) {
            DateTimeOffset? value = ToDateTimeOffsetOrNullFromObject( input );
            return value.HasValue ? GenericTypeConverter.FromDateTimeOffset<T>( value.Value ) : default;
        }
        if ( targetType == typeof( DateTimeOffset? ) ) {
            return (T)(object)ToDateTimeOffsetOrNullFromObject( input );
        }
        if ( targetType == typeof( DateOnly ) ) {
            DateOnly? value = ToDateOnlyOrNullFromObject( input );
            return value.HasValue ? GenericTypeConverter.FromDateOnly<T>( value.Value ) : default;
        }
        if ( targetType == typeof( DateOnly? ) ) {
            return (T)(object)ToDateOnlyOrNullFromObject( input );
        }
        if ( targetType == typeof( TimeOnly ) ) {
            TimeOnly? value = ToTimeOnlyOrNullFromObject( input );
            return value.HasValue ? GenericTypeConverter.FromTimeOnly<T>( value.Value ) : default;
        }
        if ( targetType == typeof( TimeOnly? ) ) {
            return (T)(object)ToTimeOnlyOrNullFromObject( input );
        }
        if ( targetType == typeof( bool? ) ) {
            bool? value = ToBoolOrNullFromObject( input );
            return (T)(object)value;
        }
        if ( targetType == typeof( int? ) ) {
            int? value = ToIntOrNullFromObject( input );
            return (T)(object)value;
        }
        if ( targetType == typeof( long? ) ) {
            long? value = ToLongOrNullFromObject( input );
            return (T)(object)value;
        }
        if ( targetType == typeof( double? ) ) {
            double? value = ToDoubleOrNullFromObject( input );
            return (T)(object)value;
        }
        if ( targetType == typeof( decimal? ) ) {
            decimal? value = ToDecimalOrNullFromObject( input );
            return (T)(object)value;
        }
        if ( targetType == typeof( float? ) ) {
            float? value = ToFloatOrNullFromObject( input );
            return (T)(object)value;
        }
        if ( targetType == typeof( DateTime? ) ) {
            DateTime? value = ToDateTimeOrNullFromObject( input );
            return (T)(object)value;
        }
        if ( targetType == typeof( Guid? ) ) {
            Guid? value = ToGuidOrNullFromObject( input );
            return (T)(object)value;
        }
        if ( targetType == typeof( byte? ) ) {
            byte? value = ToByteOrNullFromObject( input );
            return (T)(object)value;
        }
        if ( targetType == typeof( sbyte? ) ) {
            sbyte? value = ToSByteOrNullFromObject( input );
            return (T)(object)value;
        }
        if ( targetType == typeof( short? ) ) {
            short? value = ToShortOrNullFromObject( input );
            return (T)(object)value;
        }
        if ( targetType == typeof( ushort? ) ) {
            ushort? value = ToUShortOrNullFromObject( input );
            return (T)(object)value;
        }
        if ( targetType == typeof( uint? ) ) {
            uint? value = ToUIntOrNullFromObject( input );
            return (T)(object)value;
        }
        if ( targetType == typeof( ulong? ) ) {
            ulong? value = ToULongOrNullFromObject( input );
            return (T)(object)value;
        }
        return ToRest<T>( targetType, input );
    }

    /// <summary>
    /// 通用泛型转换
    /// </summary>
    private static T ToRest<T>( Type targetType, object input ) {
        if ( targetType == typeof( decimal ) ) {
            decimal? value = ToDecimalOrNullFromObject( input );
            return value.HasValue ? GenericTypeConverter.FromDecimal<T>( value.Value ) : default;
        }
        if ( targetType == typeof( float ) ) {
            float? value = ToFloatOrNullFromObject( input );
            return value.HasValue ? GenericTypeConverter.FromFloat<T>( value.Value ) : default;
        }
        if ( targetType == typeof( byte ) ) {
            byte? value = ToByteOrNullFromObject( input );
            return value.HasValue ? GenericTypeConverter.FromByte<T>( value.Value ) : default;
        }
        if ( targetType == typeof( sbyte ) ) {
            sbyte? value = ToSByteOrNullFromObject( input );
            return value.HasValue ? GenericTypeConverter.FromSByte<T>( value.Value ) : default;
        }
        if ( targetType == typeof( short ) ) {
            short? value = ToShortOrNullFromObject( input );
            return value.HasValue ? GenericTypeConverter.FromShort<T>( value.Value ) : default;
        }
        if ( targetType == typeof( ushort ) ) {
            ushort? value = ToUShortOrNullFromObject( input );
            return value.HasValue ? GenericTypeConverter.FromUShort<T>( value.Value ) : default;
        }
        if ( targetType == typeof( uint ) ) {
            uint? value = ToUIntOrNullFromObject( input );
            return value.HasValue ? GenericTypeConverter.FromUInt<T>( value.Value ) : default;
        }
        if ( targetType == typeof( ulong ) ) {
            ulong? value = ToULongOrNullFromObject( input );
            return value.HasValue ? GenericTypeConverter.FromULong<T>( value.Value ) : default;
        }
        return default;
    } 

    #endregion
}