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
        if( Validation.IsInteger( input ) ) {
            if( int.TryParse( input, out int number ) )
                return EnumMeta<TEnum>.Meta.ValueToNameMap.ContainsKey( number );
        }
        return EnumMeta<TEnum>.Meta.NameToValueMap.ContainsKey( input );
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
        var meta = EnumMeta<TEnum>.Meta;
        if( meta == null )
            return null;
        return GetIntValue( input, meta.DataType, TypeMeta<TEnum>.IsNullable );
    }

    /// <summary>
    /// 获取枚举的整数值
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="input">枚举实例</param>
    /// <param name="dataType">枚举底层数据类型</param>
    /// <param name="isNullable">是否可空</param>
    public static int? GetIntValue<TEnum>( TEnum input, System.Type dataType, bool isNullable ) {
        if( dataType == typeof( int ) ) {
            if( isNullable == false )
                return GenericTypeConverter.To<TEnum, int>( input );
            return GenericTypeConverter.To<TEnum, int?>( input );
        }
        return GetIntValueRest( input, dataType, isNullable );
    }

    /// <summary>
    /// 获取非 int 底层类型的枚举整数值
    /// </summary>
    private static int? GetIntValueRest<TEnum>( TEnum input, System.Type dataType, bool isNullable ) {
        if( isNullable == false ) {
            return dataType switch {
                System.Type t when t == typeof( byte ) => GenericTypeConverter.To<TEnum, byte>( input ),
                System.Type t when t == typeof( sbyte ) => GenericTypeConverter.To<TEnum, sbyte>( input ),
                System.Type t when t == typeof( short ) => GenericTypeConverter.To<TEnum, short>( input ),
                System.Type t when t == typeof( ushort ) => GenericTypeConverter.To<TEnum, ushort>( input ),
                System.Type t when t == typeof( uint ) => SafeCast( GenericTypeConverter.To<TEnum, uint>( input ) ),
                System.Type t when t == typeof( long ) => SafeCast( GenericTypeConverter.To<TEnum, long>( input ) ),
                System.Type t when t == typeof( ulong ) => SafeCast( GenericTypeConverter.To<TEnum, ulong>( input ) ),
                _ => null
            };
        }
        return dataType switch {
            System.Type t when t == typeof( byte ) => GenericTypeConverter.To<TEnum, byte?>( input ),
            System.Type t when t == typeof( sbyte ) => GenericTypeConverter.To<TEnum, sbyte?>( input ),
            System.Type t when t == typeof( short ) => GenericTypeConverter.To<TEnum, short?>( input ),
            System.Type t when t == typeof( ushort ) => GenericTypeConverter.To<TEnum, ushort?>( input ),
            System.Type t when t == typeof( uint ) => SafeCast( GenericTypeConverter.To<TEnum, uint?>( input ) ),
            System.Type t when t == typeof( long ) => SafeCast( GenericTypeConverter.To<TEnum, long?>( input ) ),
            System.Type t when t == typeof( ulong ) => SafeCast( GenericTypeConverter.To<TEnum, ulong?>( input ) ),
            _ => null
        };
    }

    /// <summary>
    /// 安全转换为 int
    /// </summary>
    private static int? SafeCast( uint? value ) {
        if( value.HasValue == false )
            return null;
        if( value.Value <= int.MaxValue )
            return (int)value.Value;
        return null;
    }

    /// <summary>
    /// 安全转换为 int
    /// </summary>
    private static int? SafeCast( long? value ) {
        if( value.HasValue == false )
            return null;
        if( value.Value >= int.MinValue && value.Value <= int.MaxValue )
            return (int)value.Value;
        return null;
    }

    /// <summary>
    /// 安全转换为 int
    /// </summary>
    private static int? SafeCast( ulong? value ) {
        if( value.HasValue == false )
            return null;
        if( value.Value <= int.MaxValue )
            return (int)value.Value;
        return null;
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
            return SafeCast( uintValue );
        if( input is long longValue )
            return SafeCast( longValue );
        if( input is ulong ulongValue )
            return SafeCast( ulongValue );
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
        if( input is string value )
            return GetValue<TEnum>( value );
        if( input is TEnum enumValue )
            return GetValue( enumValue );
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
            if( meta != null && meta.TryParse( value.AsSpan(), out int parsed ) )
                return parsed;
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
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="value">枚举值</param>
    [EnumParse]
    public static TEnum Parse<TEnum>( byte value ) {
        return Parse<TEnum>( NumericConverter.ToInt32( value ) );
    }

    /// <summary>
    /// 解析枚举
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="value">枚举值</param>
    [EnumParse]
    public static TEnum Parse<TEnum>( byte? value ) {
        return Parse<TEnum>( NumericConverter.ToInt32( value ) );
    }

    /// <summary>
    /// 解析枚举
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="value">枚举值</param>
    [EnumParse]
    public static TEnum Parse<TEnum>( sbyte value ) {
        return Parse<TEnum>( NumericConverter.ToInt32( value ) );
    }

    /// <summary>
    /// 解析枚举
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="value">枚举值</param>
    [EnumParse]
    public static TEnum Parse<TEnum>( sbyte? value ) {
        return Parse<TEnum>( NumericConverter.ToInt32( value ) );
    }

    /// <summary>
    /// 解析枚举
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="value">枚举值</param>
    [EnumParse]
    public static TEnum Parse<TEnum>( short value ) {
        return Parse<TEnum>( NumericConverter.ToInt32( value ) );
    }

    /// <summary>
    /// 解析枚举
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="value">枚举值</param>
    [EnumParse]
    public static TEnum Parse<TEnum>( short? value ) {
        return Parse<TEnum>( NumericConverter.ToInt32( value ) );
    }

    /// <summary>
    /// 解析枚举
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="value">枚举值</param>
    [EnumParse]
    public static TEnum Parse<TEnum>( ushort value ) {
        return Parse<TEnum>( NumericConverter.ToInt32( value ) );
    }

    /// <summary>
    /// 解析枚举
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="value">枚举值</param>
    [EnumParse]
    public static TEnum Parse<TEnum>( ushort? value ) {
        return Parse<TEnum>( NumericConverter.ToInt32( value ) );
    }

    /// <summary>
    /// 解析枚举
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="value">枚举值</param>
    [EnumParse]
    public static TEnum Parse<TEnum>( int? value ) {
        if( value.HasValue == false )
            return default;
        return Parse<TEnum>( value.Value );
    }

    /// <summary>
    /// 解析枚举
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="value">枚举值</param>
    [EnumParse]
    public static TEnum Parse<TEnum>( uint value ) {
        return Parse<TEnum>( NumericConverter.ToInt32( value ) );
    }

    /// <summary>
    /// 解析枚举
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="value">枚举值</param>
    [EnumParse]
    public static TEnum Parse<TEnum>( uint? value ) {
        return Parse<TEnum>( NumericConverter.ToInt32( value ) );
    }

    /// <summary>
    /// 解析枚举
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="value">枚举值</param>
    [EnumParse]
    public static TEnum Parse<TEnum>( long value ) {
        return Parse<TEnum>( NumericConverter.ToInt32( value ) );
    }

    /// <summary>
    /// 解析枚举
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="value">枚举值</param>
    [EnumParse]
    public static TEnum Parse<TEnum>( long? value ) {
        return Parse<TEnum>( NumericConverter.ToInt32( value ) );
    }

    /// <summary>
    /// 解析枚举
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="value">枚举值</param>
    [EnumParse]
    public static TEnum Parse<TEnum>( ulong value ) {
        return Parse<TEnum>( NumericConverter.ToInt32( value ) );
    }

    /// <summary>
    /// 解析枚举
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="value">枚举值</param>
    [EnumParse]
    public static TEnum Parse<TEnum>( ulong? value ) {
        return Parse<TEnum>( NumericConverter.ToInt32( value ) );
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
        if( TypeMeta<TInput>.IsEnum )
            return Parse<TEnum>( GetValue( input ) );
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
            return Parse<TEnum>( value );
        }
        if( typeof( TInput ).IsValueType == false )
            return ParseFromObject<TEnum>( input );
        return ParseRest<TInput, TEnum>( input );
    }

    /// <summary>
    /// 解析数值类型的枚举实例
    /// </summary>
    private static TEnum ParseRest<TInput, TEnum>( TInput input ) {
        if( typeof( TInput ) == typeof( byte ) ) {
            byte value = GenericTypeConverter.ToByte( input );
            return Parse<TEnum>( value );
        }
        if( typeof( TInput ) == typeof( byte? ) ) {
            byte? value = GenericTypeConverter.ToNullableByte( input );
            return Parse<TEnum>( value );
        }
        if( typeof( TInput ) == typeof( sbyte ) ) {
            sbyte value = GenericTypeConverter.ToSByte( input );
            return Parse<TEnum>( value );
        }
        if( typeof( TInput ) == typeof( sbyte? ) ) {
            sbyte? value = GenericTypeConverter.ToNullableSByte( input );
            return Parse<TEnum>( value );
        }
        if( typeof( TInput ) == typeof( short ) ) {
            short value = GenericTypeConverter.ToShort( input );
            return Parse<TEnum>( value );
        }
        if( typeof( TInput ) == typeof( short? ) ) {
            short? value = GenericTypeConverter.ToNullableShort( input );
            return Parse<TEnum>( value );
        }
        if( typeof( TInput ) == typeof( ushort ) ) {
            ushort value = GenericTypeConverter.ToUShort( input );
            return Parse<TEnum>( value );
        }
        if( typeof( TInput ) == typeof( ushort? ) ) {
            ushort? value = GenericTypeConverter.ToNullableUShort( input );
            return Parse<TEnum>( value );
        }
        if( typeof( TInput ) == typeof( uint ) ) {
            uint value = GenericTypeConverter.ToUInt( input );
            return Parse<TEnum>( value );
        }
        if( typeof( TInput ) == typeof( uint? ) ) {
            uint? value = GenericTypeConverter.ToNullableUInt( input );
            return Parse<TEnum>( value );
        }
        if( typeof( TInput ) == typeof( long ) ) {
            long value = GenericTypeConverter.ToLong( input );
            return Parse<TEnum>( value );
        }
        if( typeof( TInput ) == typeof( long? ) ) {
            long? value = GenericTypeConverter.ToNullableLong( input );
            return Parse<TEnum>( value );
        }
        if( typeof( TInput ) == typeof( ulong ) ) {
            ulong value = GenericTypeConverter.ToULong( input );
            return Parse<TEnum>( value );
        }
        if( typeof( TInput ) == typeof( ulong? ) ) {
            ulong? value = GenericTypeConverter.ToNullableULong( input );
            return Parse<TEnum>( value );
        }
        return default;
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
        var value = GetValue<TEnum>( input );
        if( value == null )
            return default;
        return Parse<TEnum>( value.Value );
    }

    #endregion
}
