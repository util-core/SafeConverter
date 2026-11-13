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
        return meta != null && IsDefinedValue( meta, input );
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
        if( meta.TryParse( value, out Int128 parsed ) == false )
            return false;
        return IsDefinedValue( meta, parsed );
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
        // 未注册元数据时保持原有零抛错语义:无法获取原始值
        if( EnumMeta<TEnum>.Meta == null )
            return null;
        // 以枚举真实底层类型为准,不信任可被手动注册篡改的 DataType
        System.Type enumType = TypeMeta<TEnum>.UnderlyingType;
        if( enumType == null )
            return null;
        enumType = Nullable.GetUnderlyingType( enumType ) ?? enumType;
        TypeCode typeCode = Type.GetTypeCode( enumType );
        try {
            if( TypeMeta<TEnum>.IsNullable == false ) {
                return typeCode switch {
                    TypeCode.Byte => GenericTypeConverter.To<TEnum, byte>( input ),
                    TypeCode.SByte => GenericTypeConverter.To<TEnum, sbyte>( input ),
                    TypeCode.Int16 => GenericTypeConverter.To<TEnum, short>( input ),
                    TypeCode.UInt16 => GenericTypeConverter.To<TEnum, ushort>( input ),
                    TypeCode.Int32 => GenericTypeConverter.To<TEnum, int>( input ),
                    TypeCode.UInt32 => GenericTypeConverter.To<TEnum, uint>( input ),
                    TypeCode.Int64 => GenericTypeConverter.To<TEnum, long>( input ),
                    TypeCode.UInt64 => GenericTypeConverter.To<TEnum, ulong>( input ),
                    _ => null
                };
            }
            return typeCode switch {
                TypeCode.Byte => GenericTypeConverter.To<TEnum, byte?>( input ),
                TypeCode.SByte => GenericTypeConverter.To<TEnum, sbyte?>( input ),
                TypeCode.Int16 => GenericTypeConverter.To<TEnum, short?>( input ),
                TypeCode.UInt16 => GenericTypeConverter.To<TEnum, ushort?>( input ),
                TypeCode.Int32 => GenericTypeConverter.To<TEnum, int?>( input ),
                TypeCode.UInt32 => GenericTypeConverter.To<TEnum, uint?>( input ),
                TypeCode.Int64 => GenericTypeConverter.To<TEnum, long?>( input ),
                TypeCode.UInt64 => GenericTypeConverter.To<TEnum, ulong?>( input ),
                _ => null
            };
        }
        catch( NotSupportedException ) {
            return null;
        }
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
            // 直接按枚举底层类型拆箱,避免 Enum.IConvertible 每次装箱底层值
            try {
                return Type.GetTypeCode( input.GetType() ) switch {
                    TypeCode.Byte => (byte)(object)input,
                    TypeCode.SByte => (sbyte)(object)input,
                    TypeCode.Int16 => (short)(object)input,
                    TypeCode.UInt16 => (ushort)(object)input,
                    TypeCode.Int32 => (int)(object)input,
                    TypeCode.UInt32 => (uint)(object)input,
                    TypeCode.Int64 => (long)(object)input,
                    TypeCode.UInt64 => (ulong)(object)input,
                    _ => null
                };
            }
            catch( InvalidCastException ) {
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
        // 生成元数据将 DefinedMask 覆盖为常量,手动元数据使用接口默认实现
        return ( value & ~meta.DefinedMask ) == Int128.Zero;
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
        Int128? raw = GetRawValueFromObject( input );
        if( raw.HasValue == false || raw.Value < int.MinValue || raw.Value > int.MaxValue )
            return null;
        return (int)raw.Value;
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
        Int128? raw = GetRawValue( input );
        if( raw.HasValue == false )
            return null;
        return GetValidatedIntValue( EnumMeta<TEnum>.Meta, raw.Value );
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
        if( input is string )
            return GetValue( typeof( TEnum ), input );
        System.Type targetEnumType = TypeMeta<TEnum>.UnderlyingType;
        if( targetEnumType == null )
            return null;
        targetEnumType = Nullable.GetUnderlyingType( targetEnumType ) ?? targetEnumType;
        if( input is System.Enum ) {
            // 拒绝另一个枚举类型的实例,避免底层值相同就通过
            if( input.GetType() != targetEnumType )
                return null;
        }
        else if( Validation.IsInteger( input ) == false ) {
            return null;
        }
        Int128? raw = GetRawValueFromObject( input );
        return raw.HasValue ? GetValidatedIntValue( EnumMeta<TEnum>.Meta, raw.Value ) : null;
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
        if( input is string value ) {
            var textMeta = EnumMetaCatalog.GetMeta( realEnumType );
            ReadOnlySpan<char> text = SpanCleaner.Clean( value.AsSpan() );
            if( textMeta != null && text.IsEmpty == false
                && textMeta.TryParse( text, out Int128 parsed )
                && parsed >= int.MinValue && parsed <= int.MaxValue
                && IsDefinedValue( textMeta, parsed ) )
                return (int)parsed;
            return null;
        }
        if( input is System.Enum ) {
            if( input.GetType() != realEnumType )
                return null;
        }
        else if( Validation.IsInteger( input ) == false ) {
            return null;
        }
        Int128? raw = GetRawValueFromObject( input );
        return raw.HasValue ? GetValidatedIntValue( EnumMetaCatalog.GetMeta( realEnumType ), raw.Value ) : null;
    }

    /// <summary>
    /// 校验原始值并转换为 int;存在元数据时必须为已定义成员或合法 Flags 组合
    /// </summary>
    private static int? GetValidatedIntValue( IEnumMeta meta, Int128 raw ) {
        if( raw < int.MinValue || raw > int.MaxValue )
            return null;
        if( meta != null && IsDefinedValue( meta, raw ) == false )
            return null;
        return (int)raw;
    }

    #endregion

    #region Description

    /// <summary>
    /// 获取枚举成员描述,未注册或值未定义时返回 null
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="input">枚举实例</param>
    public static string GetDescription<TEnum>( TEnum input ) {
        var meta = EnumMeta<TEnum>.Meta;
        if( meta == null )
            return null;
        Int128? raw = GetRawValue( input );
        if( raw.HasValue == false )
            return null;
        return meta.ValueToDescriptionMap.TryGetValue( raw.Value, out string description ) ? description : null;
    }

    /// <summary>
    /// 按描述解析枚举,未匹配返回 default
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="input">枚举描述</param>
    public static TEnum ParseDescription<TEnum>( string input ) {
        return TryParseDescription( input, out TEnum result ) ? result : default;
    }

    /// <summary>
    /// 尝试按描述解析枚举,忽略大小写
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="input">枚举描述</param>
    /// <param name="result">解析结果</param>
    public static bool TryParseDescription<TEnum>( string input, out TEnum result ) {
        result = default;
        if( string.IsNullOrEmpty( input ) )
            return false;
        var meta = EnumMeta<TEnum>.Meta;
        if( meta == null )
            return false;
        ReadOnlySpan<char> value = SpanCleaner.Clean( input.AsSpan() );
        if( value.IsEmpty )
            return false;
        string description = value.ToString();
        foreach( KeyValuePair<Int128, string> pair in meta.ValueToDescriptionMap ) {
            if( string.Equals( pair.Value, description, StringComparison.OrdinalIgnoreCase ) )
                return TryParseRaw( pair.Key, out result );
        }
        return false;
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
        return ParseIntRest<TEnum>( value );
    }

    /// <summary>
    /// 解析非 int 底层类型的枚举实例
    /// </summary>
    private static TEnum ParseIntRest<TEnum>( int value ) {
        TypeCode typeCode = GetUnderlyingTypeCode<TEnum>();
        if( TypeMeta<TEnum>.IsNullable == false ) {
            return typeCode switch {
                TypeCode.Byte => GenericTypeConverter.To<byte, TEnum>( (byte)value ),
                TypeCode.SByte => GenericTypeConverter.To<sbyte, TEnum>( (sbyte)value ),
                TypeCode.Int16 => GenericTypeConverter.To<short, TEnum>( (short)value ),
                TypeCode.UInt16 => GenericTypeConverter.To<ushort, TEnum>( (ushort)value ),
                TypeCode.Int32 => GenericTypeConverter.To<int, TEnum>( value ),
                TypeCode.UInt32 => GenericTypeConverter.To<uint, TEnum>( (uint)value ),
                TypeCode.Int64 => GenericTypeConverter.To<long, TEnum>( value ),
                TypeCode.UInt64 => GenericTypeConverter.To<ulong, TEnum>( (ulong)value ),
                _ => default
            };
        }
        return typeCode switch {
            TypeCode.Byte => GenericTypeConverter.To<byte?, TEnum>( (byte)value ),
            TypeCode.SByte => GenericTypeConverter.To<sbyte?, TEnum>( (sbyte)value ),
            TypeCode.Int16 => GenericTypeConverter.To<short?, TEnum>( (short)value ),
            TypeCode.UInt16 => GenericTypeConverter.To<ushort?, TEnum>( (ushort)value ),
            TypeCode.Int32 => GenericTypeConverter.To<int?, TEnum>( value ),
            TypeCode.UInt32 => GenericTypeConverter.To<uint?, TEnum>( (uint)value ),
            TypeCode.Int64 => GenericTypeConverter.To<long?, TEnum>( value ),
            TypeCode.UInt64 => GenericTypeConverter.To<ulong?, TEnum>( (ulong)value ),
            _ => default
        };
    }

    /// <summary>
    /// 获取枚举真实底层类型的 TypeCode,不依赖可被篡改的元数据 DataType
    /// </summary>
    private static TypeCode GetUnderlyingTypeCode<TEnum>() {
        System.Type enumType = TypeMeta<TEnum>.UnderlyingType;
        if( enumType == null )
            return TypeCode.Empty;
        enumType = Nullable.GetUnderlyingType( enumType ) ?? enumType;
        return Type.GetTypeCode( enumType );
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
        return TryParseRaw<TEnum>( value, out TEnum result ) ? result : default;
    }

    /// <summary>
    /// 将已校验的原始整数值转换为枚举实例
    /// </summary>
    internal static bool TryParseRaw<TEnum>( Int128 value, out TEnum result ) {
        result = default;
        var meta = EnumMeta<TEnum>.Meta;
        if( meta == null || IsDefinedValue( meta, value ) == false )
            return false;
        bool isNullable = TypeMeta<TEnum>.IsNullable;
        try {
            switch( GetUnderlyingTypeCode<TEnum>() ) {
                case TypeCode.Byte:
                    if( value < byte.MinValue || value > byte.MaxValue )
                        return false;
                    result = isNullable ? GenericTypeConverter.To<byte?, TEnum>( (byte)value ) : GenericTypeConverter.To<byte, TEnum>( (byte)value );
                    return true;
                case TypeCode.SByte:
                    if( value < sbyte.MinValue || value > sbyte.MaxValue )
                        return false;
                    result = isNullable ? GenericTypeConverter.To<sbyte?, TEnum>( (sbyte)value ) : GenericTypeConverter.To<sbyte, TEnum>( (sbyte)value );
                    return true;
                case TypeCode.Int16:
                    if( value < short.MinValue || value > short.MaxValue )
                        return false;
                    result = isNullable ? GenericTypeConverter.To<short?, TEnum>( (short)value ) : GenericTypeConverter.To<short, TEnum>( (short)value );
                    return true;
                case TypeCode.UInt16:
                    if( value < 0 || value > ushort.MaxValue )
                        return false;
                    result = isNullable ? GenericTypeConverter.To<ushort?, TEnum>( (ushort)value ) : GenericTypeConverter.To<ushort, TEnum>( (ushort)value );
                    return true;
                case TypeCode.Int32:
                    if( value < int.MinValue || value > int.MaxValue )
                        return false;
                    result = isNullable ? GenericTypeConverter.To<int?, TEnum>( (int)value ) : GenericTypeConverter.To<int, TEnum>( (int)value );
                    return true;
                case TypeCode.UInt32:
                    if( value < 0 || value > uint.MaxValue )
                        return false;
                    result = isNullable ? GenericTypeConverter.To<uint?, TEnum>( (uint)value ) : GenericTypeConverter.To<uint, TEnum>( (uint)value );
                    return true;
                case TypeCode.Int64:
                    if( value < long.MinValue || value > long.MaxValue )
                        return false;
                    result = isNullable ? GenericTypeConverter.To<long?, TEnum>( (long)value ) : GenericTypeConverter.To<long, TEnum>( (long)value );
                    return true;
                case TypeCode.UInt64:
                    if( value < 0 || value > ulong.MaxValue )
                        return false;
                    result = isNullable ? GenericTypeConverter.To<ulong?, TEnum>( (ulong)value ) : GenericTypeConverter.To<ulong, TEnum>( (ulong)value );
                    return true;
                default:
                    return false;
            }
        }
        catch( NotSupportedException ) {
            return false;
        }
    }

    #endregion
}
