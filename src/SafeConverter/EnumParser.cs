namespace SafeConverter;

/// <summary>
/// 枚举解析器
/// </summary>
public static class EnumParser {

    #region 字段

    /// <summary>
    /// UTF-8 名称输入的硬上限,超过该长度直接拒绝,避免内存放大
    /// </summary>
    private const int MaxInputBytes = 64 * 1024;

    /// <summary>
    /// 栈上字符缓冲区上限,超过后使用 ArrayPool
    /// </summary>
    private const int StackAllocThreshold = 256;

    #endregion

    #region TryParse

    /// <summary>
    /// 解析枚举
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">枚举实例</param>
    [EnumParse]
    public static bool TryParse<TEnum>( ReadOnlySpan<byte> input, out TEnum result ) {
        result = default;
        if( TypeMeta<TEnum>.IsEnum == false )
            return false;
        if( input.Length > MaxInputBytes )
            return false;
        input = SpanCleaner.Clean( input );
        if( input.IsEmpty )
            return false;
        var resolver = EnumResolvers<TEnum>.Resolver;
        if( resolver == null )
            return false;
        if( resolver.TryParseByName( input, out TEnum parsed ) ) {
            result = parsed;
            return true;
        }
        if( TryParseNumericValue( input, out Int128 fastValue ) && TryParseRaw( fastValue, out result ) )
            return true;
        int maxCharCount = input.Length;
        if( maxCharCount <= StackAllocThreshold ) {
            Span<char> charBuffer = stackalloc char[maxCharCount];
            int written = Encoding.UTF8.GetChars( input, charBuffer );
            return TryParse( charBuffer.Slice( 0, written ), out result );
        }
        char[] poolBuffer = ArrayPool<char>.Shared.Rent( maxCharCount );
        try {
            Span<char> charBuffer = poolBuffer.AsSpan();
            int written = Encoding.UTF8.GetChars( input, charBuffer );
            return TryParse( charBuffer.Slice( 0, written ), out result );
        }
        finally {
            ArrayPool<char>.Shared.Return( poolBuffer );
        }
    }

    /// <summary>
    /// 解析枚举,依赖源生成的枚举解析器
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="value">枚举字符串</param>
    /// <param name="result">枚举实例</param>
    [EnumParse]
    public static bool TryParse<TEnum>( ReadOnlySpan<char> value, out TEnum result ) {
        result = default;
        if( TypeMeta<TEnum>.IsEnum == false )
            return false;
        value = SpanCleaner.Clean( value );
        if( value.IsEmpty )
            return false;
        var resolver = EnumResolvers<TEnum>.Resolver;
        if( resolver == null )
            return false;
        char first = value[0];
        if( ( first >= '0' && first <= '9' ) || first == '-' ) {
            if( Int128.TryParse( value, out Int128 numericValue ) )
                return TryParseRaw( numericValue, out result );
        }
        if( resolver.TryParseByName( value, out TEnum named ) ) {
            result = named;
            return true;
        }
        if( resolver.TryParseValue( value, out Int128 value128 ) == false )
            return false;
        return TryParseRaw( value128, out result );
    }

    /// <summary>
    /// 解析枚举
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="value">枚举值</param>
    /// <param name="result">枚举实例</param>
    [EnumParse]
    public static bool TryParse<TEnum>( int value, out TEnum result ) {
        return TryParseRaw<TEnum>( value, out result );
    }

    /// <summary>
    /// 解析枚举
    /// </summary>
    /// <typeparam name="TInput">输入类型</typeparam>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">枚举实例</param>
    public static bool TryParse<TInput, TEnum>( TInput input, out TEnum result ) {
        result = default;
        if( input == null )
            return false;
        if( TypeMeta<TEnum>.IsEnum == false )
            return false;
        if( typeof( TInput ) == typeof( TEnum ) ) {
            result = GenericTypeConverter.To<TInput, TEnum>( input );
            return true;
        }
        if( TypeMeta<TEnum>.UnderlyingType == TypeMeta<TInput>.UnderlyingType ) {
            result = (TEnum)(object)input;
            return true;
        }
        if( TypeMeta<TInput>.IsEnum ) {
            Int128? rawValue = GetRawValue( input );
            return rawValue.HasValue && TryParseRaw<TEnum>( rawValue.Value, out result );
        }
        if( typeof( TInput ) == typeof( int ) ) {
            int value = GenericTypeConverter.ToInt( input );
            return TryParse<TEnum>( value, out result );
        }
        if( typeof( TInput ) == typeof( string ) ) {
            string value = GenericTypeConverter.ToString( input );
            return TryParse<TEnum>( value, out result );
        }
        if( typeof( TInput ) == typeof( int? ) ) {
            int? value = GenericTypeConverter.ToNullableInt( input );
            return value.HasValue && TryParseRaw<TEnum>( value.Value, out result );
        }
        if( typeof( TInput ).IsValueType == false )
            return TryParseFromObject<TEnum>( input, out result );
        return ParseRest<TInput, TEnum>( input, out result );
    }

    /// <summary>
    /// 获取枚举实例的整数值,未注册返回 null
    /// </summary>
    internal static Int128? GetRawValue<TEnum>( TEnum input ) {
        if( TypeMeta<TEnum>.IsEnum == false )
            return null;
        if( EnumResolvers<TEnum>.Resolver == null )
            return null;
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
    /// 解析纯十进制整数,非纯整数返回 false
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="value">枚举值</param>
    private static bool TryParseNumericValue( ReadOnlySpan<byte> input, out Int128 value ) {
        if( input[0] == (byte)'-' ) {
            if( Utf8Parser.TryParse( input, out long signed, out int consumedSigned ) == false || consumedSigned != input.Length ) {
                value = default;
                return false;
            }
            value = signed;
            return true;
        }
        if( Utf8Parser.TryParse( input, out ulong unsigned, out int consumedUnsigned ) == false || consumedUnsigned != input.Length ) {
            value = default;
            return false;
        }
        value = unsigned;
        return true;
    }

    /// <summary>
    /// 解析数值类型的枚举实例
    /// </summary>
    private static bool ParseRest<TInput, TEnum>( TInput input, out TEnum result ) {
        result = default;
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
            return false;
        return TryParseRaw<TEnum>( raw, out result );
    }

    /// <summary>
    /// 将已校验的枚举值转换为枚举实例
    /// </summary>
    internal static bool TryParseRaw<TEnum>( Int128 value, out TEnum result ) {
        result = default;
        var resolver = EnumResolvers<TEnum>.Resolver;
        if( resolver == null || IsDefinedValue( resolver, value ) == false )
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

    /// <summary>
    /// 获取枚举真实底层类型的 TypeCode
    /// </summary>
    private static TypeCode GetUnderlyingTypeCode<TEnum>() {
        System.Type enumType = TypeMeta<TEnum>.UnderlyingType;
        if( enumType == null )
            return TypeCode.Empty;
        enumType = Nullable.GetUnderlyingType( enumType ) ?? enumType;
        return Type.GetTypeCode( enumType );
    }

    #endregion

    #region TryParseFromObject

    /// <summary>
    /// 从对象解析枚举
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">枚举实例</param>
    [EnumParse]
    public static bool TryParseFromObject<TEnum>( object input, out TEnum result ) {
        result = default;
        if( input == null || TypeMeta<TEnum>.IsEnum == false )
            return false;
        if( input is string name )
            return TryParse<TEnum>( name, out result );
        Int128? raw = GetRawValueFromObject( input );
        if( raw.HasValue )
            return TryParseRaw<TEnum>( raw.Value, out result );
        int? value = GetValue<TEnum>( input );
        return value.HasValue && TryParse<TEnum>( value.Value, out result );
    }

    /// <summary>
    /// 获取装箱枚举的整数值
    /// </summary>
    internal static Int128? GetRawValueFromObject( object input ) {
        if( input is System.Enum ) {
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

    #endregion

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
        var resolver = EnumResolvers<TEnum>.Resolver;
        return resolver != null && IsDefinedValue( resolver, input );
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
        var resolver = EnumResolvers<TEnum>.Resolver;
        if( resolver == null )
            return false;
        ReadOnlySpan<char> value = SpanCleaner.Clean( input.AsSpan() );
        if( value.IsEmpty )
            return false;
        if( resolver.TryParseValue( value, out Int128 parsed ) == false )
            return false;
        return IsDefinedValue( resolver, parsed );
    }

    /// <summary>
    /// 判断枚举成员是否存在
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="input">UTF-8 编码的枚举名称或值</param>
    [EnumParse]
    public static bool IsDefined<TEnum>( ReadOnlySpan<byte> input ) {
        if( TypeMeta<TEnum>.IsEnum == false )
            return false;
        var resolver = EnumResolvers<TEnum>.Resolver;
        if( resolver == null )
            return false;
        if( input.Length > MaxInputBytes )
            return false;
        ReadOnlySpan<byte> value = SpanCleaner.Clean( input );
        if( value.IsEmpty )
            return false;
        if( resolver.TryParseByName( value, out _ ) )
            return true;
        if( TryParseNumericValue( value, out Int128 fastValue ) )
            return IsDefinedValue( resolver, fastValue );
        return TryParse( input, out TEnum _ );
    }

    /// <summary>
    /// 判断枚举值是否已定义
    /// </summary>
    internal static bool IsDefinedValue( IEnumResolver resolver, Int128 value ) {
        if( resolver == null )
            return false;
        return resolver.IsDefined( value );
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
        return GetValidatedIntValue( EnumResolvers<TEnum>.Resolver, raw.Value );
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
            if( input.GetType() != targetEnumType )
                return null;
        }
        else if( Validation.IsInteger( input ) == false ) {
            return null;
        }
        Int128? raw = GetRawValueFromObject( input );
        return raw.HasValue ? GetValidatedIntValue( EnumResolvers<TEnum>.Resolver, raw.Value ) : null;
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
            var textResolver = EnumResolverCatalog.GetResolver( realEnumType );
            ReadOnlySpan<char> text = SpanCleaner.Clean( value.AsSpan() );
            if( textResolver != null && text.IsEmpty == false
                && textResolver.TryParseValue( text, out Int128 parsed )
                && parsed >= int.MinValue && parsed <= int.MaxValue
                && IsDefinedValue( textResolver, parsed ) )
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
        return raw.HasValue ? GetValidatedIntValue( EnumResolverCatalog.GetResolver( realEnumType ), raw.Value ) : null;
    }

    /// <summary>
    /// 校验枚举值并转换为 int,未注册或未定义返回 null
    /// </summary>
    private static int? GetValidatedIntValue( IEnumResolver resolver, Int128 raw ) {
        if( raw < int.MinValue || raw > int.MaxValue )
            return null;
        if( resolver == null || IsDefinedValue( resolver, raw ) == false )
            return null;
        return (int)raw;
    }

    #endregion

    #region GetDescription

    /// <summary>
    /// 获取枚举描述,未注册或值未定义时返回 null
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="input">枚举实例</param>
    public static string GetDescription<TEnum>( TEnum input ) {
        var resolver = EnumResolvers<TEnum>.Resolver;
        if( resolver == null )
            return null;
        Int128? raw = GetRawValue( input );
        if( raw.HasValue == false )
            return null;
        return resolver.TryGetDescription( raw.Value, out string description ) ? description : null;
    }

    #endregion
}
