namespace SafeConverter;

/// <summary>
/// 枚举转换辅助
/// </summary>
public static class EnumHelper {

    #region IsDefined

    /// <summary>
    /// 判断枚举成员是否存在
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="input">枚举值</param>
    [EnumParse]
    public static bool IsDefined<TEnum>( int input ) {
        if( TypeMeta<TEnum>.IsEnum == false )
            return false;
        var meta = EnumMeta<TEnum>.Meta;
        if( meta == null )
            return false;
        return meta.ValueToNameMap.ContainsKey( input );
    }

    /// <summary>
    /// 判断枚举成员是否存在
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="input">枚举成员名</param>
    [EnumParse]
    public static bool IsDefined<TEnum>( string input ) {
        if( string.IsNullOrEmpty( input ) )
            return false;
        if( TypeMeta<TEnum>.IsEnum == false )
            return false;
        var meta = EnumMeta<TEnum>.Meta;
        if( meta == null )
            return false;
        ReadOnlySpan<char> value = SpanCleaner.Clean( input.AsSpan() );
        if( value.IsEmpty )
            return false;
        if( Int128.TryParse( value, NumberStyles.Integer, CultureInfo.InvariantCulture, out Int128 number ) )
            return meta.ValueToNameMap.ContainsKey( number );
        return meta.NameToValueMap.ContainsKey( value.ToString() );
    }

    #endregion

    #region GetIntValue

    /// <summary>
    /// 获取枚举的整数值
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="input">枚举实例</param>
    [EnumParse]
    public static int? GetIntValue<TEnum>( TEnum input ) {
        Int128? raw = GetRawValue( input );
        if( raw.HasValue == false || raw.Value < int.MinValue || raw.Value > int.MaxValue )
            return null;
        return (int)raw.Value;
    }

    #endregion

    #region GetRawValue

    /// <summary>
    /// 获取枚举的原始整数值,覆盖全部底层类型
    /// </summary>
    internal static Int128? GetRawValue<TEnum>( TEnum input ) {
        if( TypeMeta<TEnum>.IsEnum == false )
            return null;
        var meta = EnumMeta<TEnum>.Meta;
        System.Type dataType = meta?.DataType ?? TypeMeta<TEnum>.UnderlyingType;
        if( TypeMeta<TEnum>.IsNullable == false ) {
            return dataType switch {
                System.Type t when t == typeof( byte ) => GenericTypeConverter.To<TEnum, byte>( input ),
                System.Type t when t == typeof( sbyte ) => GenericTypeConverter.To<TEnum, sbyte>( input ),
                System.Type t when t == typeof( short ) => GenericTypeConverter.To<TEnum, short>( input ),
                System.Type t when t == typeof( ushort ) => GenericTypeConverter.To<TEnum, ushort>( input ),
                System.Type t when t == typeof( int ) => GenericTypeConverter.To<TEnum, int>( input ),
                System.Type t when t == typeof( uint ) => GenericTypeConverter.To<TEnum, uint>( input ),
                System.Type t when t == typeof( long ) => GenericTypeConverter.To<TEnum, long>( input ),
                System.Type t when t == typeof( ulong ) => GenericTypeConverter.To<TEnum, ulong>( input ),
                _ => null
            };
        }
        return dataType switch {
            System.Type t when t == typeof( byte ) => GenericTypeConverter.To<TEnum, byte?>( input ),
            System.Type t when t == typeof( sbyte ) => GenericTypeConverter.To<TEnum, sbyte?>( input ),
            System.Type t when t == typeof( short ) => GenericTypeConverter.To<TEnum, short?>( input ),
            System.Type t when t == typeof( ushort ) => GenericTypeConverter.To<TEnum, ushort?>( input ),
            System.Type t when t == typeof( int ) => GenericTypeConverter.To<TEnum, int?>( input ),
            System.Type t when t == typeof( uint ) => GenericTypeConverter.To<TEnum, uint?>( input ),
            System.Type t when t == typeof( long ) => GenericTypeConverter.To<TEnum, long?>( input ),
            System.Type t when t == typeof( ulong ) => GenericTypeConverter.To<TEnum, ulong?>( input ),
            _ => null
        };
    }

    /// <summary>
    /// 获取枚举的 long 值,超出范围返回 null
    /// </summary>
    internal static long? GetLongValue<TEnum>( TEnum input ) {
        Int128? raw = GetRawValue( input );
        if( raw.HasValue == false || raw.Value < long.MinValue || raw.Value > long.MaxValue )
            return null;
        return (long)raw.Value;
    }

    /// <summary>
    /// 获取枚举的 ulong 值,负值或超出范围返回 null
    /// </summary>
    internal static ulong? GetULongValue<TEnum>( TEnum input ) {
        Int128? raw = GetRawValue( input );
        if( raw.HasValue == false || raw.Value < 0 || raw.Value > ulong.MaxValue )
            return null;
        return (ulong)raw.Value;
    }

    /// <summary>
    /// 获取装箱枚举的原始整数值
    /// </summary>
    internal static Int128? GetRawValueFromObject( object input ) {
        if( input is System.Enum ) {
            try {
                return (Int128)( (IConvertible)input ).ToDecimal( CultureInfo.InvariantCulture );
            }
            catch( OverflowException ) {
                return null;
            }
        }
        if( input is ulong ulongValue )
            return ulongValue;
        if( input is long longValue )
            return longValue;
        if( input is uint uintValue )
            return uintValue;
        if( input is int intValue )
            return intValue;
        if( input is ushort ushortValue )
            return ushortValue;
        if( input is short shortValue )
            return shortValue;
        if( input is byte byteValue )
            return byteValue;
        if( input is sbyte sbyteValue )
            return sbyteValue;
        return null;
    }

    /// <summary>
    /// 获取装箱枚举的 long 值,超出范围返回 null
    /// </summary>
    internal static long? GetLongValueFromObject( object input ) {
        Int128? raw = GetRawValueFromObject( input );
        if( raw.HasValue == false || raw.Value < long.MinValue || raw.Value > long.MaxValue )
            return null;
        return (long)raw.Value;
    }

    /// <summary>
    /// 获取装箱枚举的 ulong 值,负值或超出范围返回 null
    /// </summary>
    internal static ulong? GetULongValueFromObject( object input ) {
        Int128? raw = GetRawValueFromObject( input );
        if( raw.HasValue == false || raw.Value < 0 || raw.Value > ulong.MaxValue )
            return null;
        return (ulong)raw.Value;
    }

    /// <summary>
    /// 判断原始值是否为已定义成员或合法的 Flags 组合
    /// </summary>
    internal static bool IsDefinedValue( IEnumMeta meta, Int128 value ) {
        if( meta == null )
            return false;
        if( meta.ValueToNameMap.ContainsKey( value ) )
            return true;
        if( meta.IsFlags == false )
            return false;
        Int128 mask = Int128.Zero;
        foreach( Int128 key in meta.ValueToNameMap.Keys )
            mask |= key;
        return ( value & ~mask ) == Int128.Zero;
    }

    #endregion

    #region GetIntValueFromObject

    /// <summary>
    /// 获取装箱枚举的整数值
    /// </summary>
    /// <param name="input">枚举实例或枚举值</param>
    public static int? GetIntValueFromObject( object input ) {
        if( input is int value )
            return value;
        if( input is byte byteValue )
            return byteValue;
        if( input is sbyte sbyteValue )
            return sbyteValue;
        if( input is short shortValue )
            return shortValue;
        if( input is ushort ushortValue )
            return ushortValue;
        if( input is uint uintValue )
            return uintValue <= int.MaxValue ? (int)uintValue : null;
        if( input is long longValue )
            return longValue >= int.MinValue && longValue <= int.MaxValue ? (int)longValue : null;
        if( input is ulong ulongValue )
            return ulongValue <= int.MaxValue ? (int)ulongValue : null;
        if( input is System.Enum )
            return GetEnumIntValue( input );
        return null;
    }

    /// <summary>
    /// 获取装箱枚举的整数值
    /// </summary>
    private static int? GetEnumIntValue( object input ) {
        try {
            return ( (IConvertible)input ).ToInt32( CultureInfo.InvariantCulture );
        }
        catch( OverflowException ) {
            return null;
        }
    }

    #endregion

    #region GetValue

    /// <summary>
    /// 获取枚举成员值
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="input">枚举实例</param>
    [EnumParse]
    public static int? GetValue<TEnum>( TEnum input ) {
        if( TypeMeta<TEnum>.IsEnum == false )
            return null;
        return GetIntValue( input );
    }

    /// <summary>
    /// 获取枚举成员值
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="input">枚举成员名、值或实例</param>
    [EnumParse]
    public static int? GetValue<TEnum>( object input ) {
        if( input == null )
            return null;
        if( TypeMeta<TEnum>.IsEnum == false )
            return null;
        if( Validation.IsInteger( input ) || input is System.Enum )
            return GetIntValueFromObject( input );
        if( input is string )
            return GetValue( typeof( TEnum ), input );
        return null;
    }

    /// <summary>
    /// 获取枚举成员值
    /// </summary>
    /// <param name="enumType">枚举类型</param>
    /// <param name="input">枚举成员名、值或实例</param>
    public static int? GetValue( System.Type enumType, object input ) {
        if( input == null || enumType == null )
            return null;
        System.Type realEnumType = Nullable.GetUnderlyingType( enumType ) ?? enumType;
        if( realEnumType.IsEnum == false )
            return null;
        if( Validation.IsInteger( input ) || input.GetType() == realEnumType )
            return GetIntValueFromObject( input );
        if( input is string value ) {
            var meta = EnumMetaCatalog.GetMeta( realEnumType );
            ReadOnlySpan<char> text = SpanCleaner.Clean( value.AsSpan() );
            if( meta != null && text.IsEmpty == false
                && meta.TryParse( text, out Int128 parsed )
                && parsed >= int.MinValue && parsed <= int.MaxValue
                && IsDefinedValue( meta, parsed ) )
                return (int)parsed;
            return null;
        }
        return null;
    }

    #endregion

    #region Parse

    /// <summary>
    /// 解析枚举
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="input">枚举成员名或值</param>
    [EnumParse]
    public static TEnum Parse<TEnum>( ReadOnlySpan<char> input ) {
        if( input.IsEmpty )
            return default;
        return EnumParser.Parse<TEnum>( input );
    }

    /// <summary>
    /// 解析枚举
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="value">枚举值</param>
    [EnumParse]
    public static TEnum Parse<TEnum>( int value ) {
        if( IsDefined<TEnum>( value ) == false )
            return default;
        var meta = EnumMeta<TEnum>.Meta;
        if( meta == null )
            return default;
        if( meta.DataType == typeof( int ) ) {
            if( TypeMeta<TEnum>.IsNullable == false )
                return GenericTypeConverter.To<int, TEnum>( value );
            return GenericTypeConverter.To<int?, TEnum>( value );
        }
        return ParseIntRest<TEnum>( value );
    }

    /// <summary>
    /// 解析非 int 底层类型的枚举实例
    /// </summary>
    private static TEnum ParseIntRest<TEnum>( int value ) {
        var dataType = EnumMeta<TEnum>.Meta.DataType;
        if( TypeMeta<TEnum>.IsNullable == false ) {
            return dataType switch {
                System.Type t when t == typeof( byte ) => GenericTypeConverter.To<byte, TEnum>( (byte)value ),
                System.Type t when t == typeof( sbyte ) => GenericTypeConverter.To<sbyte, TEnum>( (sbyte)value ),
                System.Type t when t == typeof( short ) => GenericTypeConverter.To<short, TEnum>( (short)value ),
                System.Type t when t == typeof( ushort ) => GenericTypeConverter.To<ushort, TEnum>( (ushort)value ),
                System.Type t when t == typeof( uint ) => GenericTypeConverter.To<uint, TEnum>( (uint)value ),
                System.Type t when t == typeof( long ) => GenericTypeConverter.To<long, TEnum>( value ),
                System.Type t when t == typeof( ulong ) => GenericTypeConverter.To<ulong, TEnum>( (ulong)value ),
                _ => default
            };
        }
        return dataType switch {
            System.Type t when t == typeof( byte ) => GenericTypeConverter.To<byte?, TEnum>( (byte)value ),
            System.Type t when t == typeof( sbyte ) => GenericTypeConverter.To<sbyte?, TEnum>( (sbyte)value ),
            System.Type t when t == typeof( short ) => GenericTypeConverter.To<short?, TEnum>( (short)value ),
            System.Type t when t == typeof( ushort ) => GenericTypeConverter.To<ushort?, TEnum>( (ushort)value ),
            System.Type t when t == typeof( uint ) => GenericTypeConverter.To<uint?, TEnum>( (uint)value ),
            System.Type t when t == typeof( long ) => GenericTypeConverter.To<long?, TEnum>( value ),
            System.Type t when t == typeof( ulong ) => GenericTypeConverter.To<ulong?, TEnum>( (ulong)value ),
            _ => default
        };
    }

    /// <summary>
    /// 解析枚举
    /// </summary>
    /// <typeparam name="TInput">输入类型</typeparam>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="input">输入值</param>
    public static TEnum Parse<TInput, TEnum>( TInput input ) {
        if( input == null )
            return default;
        if( TypeMeta<TEnum>.IsEnum == false )
            return default;
        if( typeof( TInput ) == typeof( TEnum ) )
            return GenericTypeConverter.To<TInput, TEnum>( input );
        if( TypeMeta<TEnum>.UnderlyingType == TypeMeta<TInput>.UnderlyingType )
            return (TEnum)(object)input;
        if( TypeMeta<TInput>.IsEnum ) {
            Int128? rawValue = GetRawValue( input );
            return rawValue.HasValue ? ParseRaw<TEnum>( rawValue.Value ) : default;
        }
        if( typeof( TInput ) == typeof( int ) ) {
            int value = GenericTypeConverter.ToInt( input );
            return Parse<TEnum>( value );
        }
        if( typeof( TInput ) == typeof( string ) ) {
            string value = GenericTypeConverter.ToString( input );
            return Parse<TEnum>( value );
        }
        if( typeof( TInput ) == typeof( int? ) ) {
            int? value = GenericTypeConverter.ToNullableInt( input );
            return value.HasValue ? ParseRaw<TEnum>( value.Value ) : default;
        }
        if( typeof( TInput ).IsValueType == false )
            return ParseFromObject<TEnum>( input );
        return ParseRest<TInput, TEnum>( input );
    }

    /// <summary>
    /// 解析数值类型的枚举实例
    /// </summary>
    private static TEnum ParseRest<TInput, TEnum>( TInput input ) {
        Int128 raw;
        if( typeof( TInput ) == typeof( byte ) )
            raw = GenericTypeConverter.ToByte( input );
        else if( typeof( TInput ) == typeof( byte? ) )
            raw = GenericTypeConverter.ToNullableByte( input ).Value;
        else if( typeof( TInput ) == typeof( sbyte ) )
            raw = GenericTypeConverter.ToSByte( input );
        else if( typeof( TInput ) == typeof( sbyte? ) )
            raw = GenericTypeConverter.ToNullableSByte( input ).Value;
        else if( typeof( TInput ) == typeof( short ) )
            raw = GenericTypeConverter.ToShort( input );
        else if( typeof( TInput ) == typeof( short? ) )
            raw = GenericTypeConverter.ToNullableShort( input ).Value;
        else if( typeof( TInput ) == typeof( ushort ) )
            raw = GenericTypeConverter.ToUShort( input );
        else if( typeof( TInput ) == typeof( ushort? ) )
            raw = GenericTypeConverter.ToNullableUShort( input ).Value;
        else if( typeof( TInput ) == typeof( int ) )
            raw = GenericTypeConverter.ToInt( input );
        else if( typeof( TInput ) == typeof( int? ) )
            raw = GenericTypeConverter.ToNullableInt( input ).Value;
        else if( typeof( TInput ) == typeof( uint ) )
            raw = GenericTypeConverter.ToUInt( input );
        else if( typeof( TInput ) == typeof( uint? ) )
            raw = GenericTypeConverter.ToNullableUInt( input ).Value;
        else if( typeof( TInput ) == typeof( long ) )
            raw = GenericTypeConverter.ToLong( input );
        else if( typeof( TInput ) == typeof( long? ) )
            raw = GenericTypeConverter.ToNullableLong( input ).Value;
        else if( typeof( TInput ) == typeof( ulong ) )
            raw = GenericTypeConverter.ToULong( input );
        else if( typeof( TInput ) == typeof( ulong? ) )
            raw = GenericTypeConverter.ToNullableULong( input ).Value;
        else
            return default;
        return ParseRaw<TEnum>( raw );
    }

    #endregion

    #region ParseFromObject

    /// <summary>
    /// 从对象解析枚举
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static TEnum ParseFromObject<TEnum>( object input ) {
        if( input == null )
            return default;
        if( TypeMeta<TEnum>.IsEnum == false )
            return default;
        if( input is string name )
            return EnumParser.Parse<TEnum>( name );
        Int128? raw = GetRawValueFromObject( input );
        if( raw.HasValue )
            return ParseRaw<TEnum>( raw.Value );
        var value = GetValue<TEnum>( input );
        if( value == null )
            return default;
        return Parse<TEnum>( value.Value );
    }

    /// <summary>
    /// 将原始整数值转换为枚举实例
    /// </summary>
    private static TEnum ParseRaw<TEnum>( Int128 value ) {
        var meta = EnumMeta<TEnum>.Meta;
        if( meta == null || IsDefinedValue( meta, value ) == false )
            return default;
        bool isNullable = TypeMeta<TEnum>.IsNullable;
        if( meta.DataType == typeof( long ) && value >= long.MinValue && value <= long.MaxValue )
            return isNullable ? GenericTypeConverter.To<long?, TEnum>( (long)value ) : GenericTypeConverter.To<long, TEnum>( (long)value );
        if( meta.DataType == typeof( ulong ) && value >= 0 && value <= ulong.MaxValue )
            return isNullable ? GenericTypeConverter.To<ulong?, TEnum>( (ulong)value ) : GenericTypeConverter.To<ulong, TEnum>( (ulong)value );
        if( meta.DataType == typeof( uint ) && value >= 0 && value <= uint.MaxValue )
            return isNullable ? GenericTypeConverter.To<uint?, TEnum>( (uint)value ) : GenericTypeConverter.To<uint, TEnum>( (uint)value );
        if( meta.DataType == typeof( ushort ) && value >= 0 && value <= ushort.MaxValue )
            return isNullable ? GenericTypeConverter.To<ushort?, TEnum>( (ushort)value ) : GenericTypeConverter.To<ushort, TEnum>( (ushort)value );
        if( meta.DataType == typeof( byte ) && value >= 0 && value <= byte.MaxValue )
            return isNullable ? GenericTypeConverter.To<byte?, TEnum>( (byte)value ) : GenericTypeConverter.To<byte, TEnum>( (byte)value );
        if( meta.DataType == typeof( sbyte ) && value >= sbyte.MinValue && value <= sbyte.MaxValue )
            return isNullable ? GenericTypeConverter.To<sbyte?, TEnum>( (sbyte)value ) : GenericTypeConverter.To<sbyte, TEnum>( (sbyte)value );
        if( meta.DataType == typeof( short ) && value >= short.MinValue && value <= short.MaxValue )
            return isNullable ? GenericTypeConverter.To<short?, TEnum>( (short)value ) : GenericTypeConverter.To<short, TEnum>( (short)value );
        if( value < int.MinValue || value > int.MaxValue )
            return default;
        return Parse<TEnum>( (int)value );
    }

    #endregion
}
