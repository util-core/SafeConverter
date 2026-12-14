namespace SafeConverter;

/// <summary>
/// 枚举解析器
/// </summary>
public static class EnumParser {

    #region TryParse

    /// <summary>
    /// 解析枚举
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">枚举实例</param>
    [EnumParse]
    public static bool TryParse<TEnum>( ReadOnlySpan<byte> input, out TEnum result ) {
        return TryParse( input, true, out result );
    }

    /// <summary>
    /// 解析枚举
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="isClean">是否清理</param>
    /// <param name="result">枚举实例</param>
    [EnumParse]
    public static bool TryParse<TEnum>( ReadOnlySpan<byte> input, bool isClean, out TEnum result ) {
        result = default;
        if( input.Length > EnumHelper.MaxInputBytes )
            return false;
        if( isClean )
            input = SpanCleaner.Clean( input );
        if( input.IsEmpty )
            return false;
        var resolver = EnumResolvers<TEnum>.Resolver;
        if( resolver == null )
            return false;
        if( resolver.TryParseValue( input, out Int128 value ) == false )
            return false;
        return resolver.TryGetInstance( value, out result );
    }

    /// <summary>
    /// 解析枚举
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="value">枚举字符串</param>
    /// <param name="result">枚举实例</param>
    [EnumParse]
    public static bool TryParse<TEnum>( ReadOnlySpan<char> value, out TEnum result ) {
        return TryParse( value, true, out result );
    }

    /// <summary>
    /// 解析枚举
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="value">枚举字符串</param>
    /// <param name="isClean">是否清理</param>
    /// <param name="result">枚举实例</param>
    [EnumParse]
    public static bool TryParse<TEnum>( ReadOnlySpan<char> value, bool isClean, out TEnum result ) {
        result = default;
        if( isClean )
            value = SpanCleaner.Clean( value );
        if( value.IsEmpty )
            return false;
        var resolver = EnumResolvers<TEnum>.Resolver;
        if( resolver == null )
            return false;
        if( resolver.TryParseValue( value, out Int128 parsed ) == false )
            return false;
        return resolver.TryGetInstance( parsed, out result );
    }

    /// <summary>
    /// 解析枚举
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="value">枚举值</param>
    /// <param name="result">枚举实例</param>
    [EnumParse]
    public static bool TryParse<TEnum>( int value, out TEnum result ) {
        result = default;
        return TryGetValidatedInstance( value, out result );
    }

    /// <summary>
    /// 校验枚举值并转换为实例
    /// </summary>
    internal static bool TryGetValidatedInstance<TEnum>( Int128 value, out TEnum result ) {
        if( IsDefinedValue<TEnum>( value ) == false ) {
            result = default;
            return false;
        }
        return EnumResolvers<TEnum>.Resolver.TryGetInstance( value, out result );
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
        if( default( TInput ) is null && input is null )
            return false;
        if( TypeMeta<TEnum>.IsEnum == false )
            return false;
        if( typeof( TInput ) == typeof( TEnum ) ) {
            IEnumResolver<TEnum> resolver = EnumResolvers<TEnum>.Resolver;
            if( resolver == null )
                return false;
            TEnum instance = GenericTypeConverter.To<TInput, TEnum>( input );
            Int128? numericValue = resolver.GetValue( instance );
            if( numericValue.HasValue == false || resolver.IsDefined( numericValue.Value ) == false )
                return false;
            result = instance;
            return true;
        }
        if( typeof( TInput ) == typeof( int ) )
            return TryParse( GenericTypeConverter.ToInt( input ), out result );
        if( typeof( TInput ) == typeof( int? ) )
            return TryParse( GenericTypeConverter.ToNullableInt( input ).Value, out result );
        if( typeof( TInput ) == typeof( string ) )
            return TryParse<TEnum>( GenericTypeConverter.ToString( input ), out result );        
        if( TypeMeta<TInput>.IsValueType == false )
            return TryParseFromObject( input, out result );
        if( TypeMeta<TInput>.IsEnum ) {
            Int128? numericValue = GetNumericValue( input );
            return numericValue.HasValue && TryGetValidatedInstance( numericValue.Value, out result );
        }
        Int128 value;
        if( typeof( TInput ) == typeof( byte ) )
            value = GenericTypeConverter.ToByte( input );
        else if( typeof( TInput ) == typeof( byte? ) )
            value = GenericTypeConverter.ToNullableByte( input ).Value;
        else if( typeof( TInput ) == typeof( sbyte ) )
            value = GenericTypeConverter.ToSByte( input );
        else if( typeof( TInput ) == typeof( sbyte? ) )
            value = GenericTypeConverter.ToNullableSByte( input ).Value;
        else if( typeof( TInput ) == typeof( short ) )
            value = GenericTypeConverter.ToShort( input );
        else if( typeof( TInput ) == typeof( short? ) )
            value = GenericTypeConverter.ToNullableShort( input ).Value;
        else if( typeof( TInput ) == typeof( ushort ) )
            value = GenericTypeConverter.ToUShort( input );
        else if( typeof( TInput ) == typeof( ushort? ) )
            value = GenericTypeConverter.ToNullableUShort( input ).Value;
        else if( typeof( TInput ) == typeof( uint ) )
            value = GenericTypeConverter.ToUInt( input );
        else if( typeof( TInput ) == typeof( uint? ) )
            value = GenericTypeConverter.ToNullableUInt( input ).Value;
        else if( typeof( TInput ) == typeof( long ) )
            value = GenericTypeConverter.ToLong( input );
        else if( typeof( TInput ) == typeof( long? ) )
            value = GenericTypeConverter.ToNullableLong( input ).Value;
        else if( typeof( TInput ) == typeof( ulong ) )
            value = GenericTypeConverter.ToULong( input );
        else if( typeof( TInput ) == typeof( ulong? ) )
            value = GenericTypeConverter.ToNullableULong( input ).Value;
        else
            return false;
        return TryGetValidatedInstance( value, out result );
    }

    /// <summary>
    /// 获取枚举值
    /// </summary>
    internal static Int128? GetNumericValue<TEnum>( TEnum input ) {
        return EnumResolvers<TEnum>.Resolver?.GetValue( input );
    }

    /// <summary>
    /// 获取枚举的 long 值
    /// </summary>
    internal static long? GetLongValue<TEnum>( TEnum input ) {
        Int128? value = GetNumericValue( input );
        if( value.HasValue == false || value.Value < long.MinValue || value.Value > long.MaxValue )
            return null;
        return (long)value.Value;
    }

    /// <summary>
    /// 获取枚举的 ulong 值
    /// </summary>
    internal static ulong? GetULongValue<TEnum>( TEnum input ) {
        Int128? value = GetNumericValue( input );
        if( value.HasValue == false || value.Value < 0 || value.Value > ulong.MaxValue )
            return null;
        return (ulong)value.Value;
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
        if( input == null )
            return false;
        if( input is string name )
            return TryParse<TEnum>( name, out result );
        Int128? value = GetNumericValueFromObject( input );
        return value.HasValue && TryGetValidatedInstance( value.Value, out result );
    }

    /// <summary>
    /// 获取装箱枚举的整数值
    /// </summary>
    internal static Int128? GetNumericValueFromObject( object input ) {
        if( input is Enum ) {
            return Type.GetTypeCode( input.GetType() ) switch {
                TypeCode.Byte => (byte)input,
                TypeCode.SByte => (sbyte)input,
                TypeCode.Int16 => (short)input,
                TypeCode.UInt16 => (ushort)input,
                TypeCode.Int32 => (int)input,
                TypeCode.UInt32 => (uint)input,
                TypeCode.Int64 => (long)input,
                TypeCode.UInt64 => (ulong)input,
                _ => null
            };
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
    /// 获取装箱枚举的 long 值
    /// </summary>
    internal static long? GetLongValueFromObject( object input ) {
        Int128? value = GetNumericValueFromObject( input );
        if( value.HasValue == false || value.Value < long.MinValue || value.Value > long.MaxValue )
            return null;
        return (long)value.Value;
    }

    /// <summary>
    /// 获取装箱枚举的 ulong 值
    /// </summary>
    internal static ulong? GetULongValueFromObject( object input ) {
        Int128? value = GetNumericValueFromObject( input );
        if( value.HasValue == false || value.Value < 0 || value.Value > ulong.MaxValue )
            return null;
        return (ulong)value.Value;
    }

    #endregion

    #region IsDefined

    /// <summary>
    /// 判断枚举值是否存在
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="input">枚举值</param>
    [EnumParse]
    public static bool IsDefined<TEnum>( int input ) {
        return IsDefinedValue<TEnum>( input );
    }

    /// <summary>
    /// 判断枚举值是否已定义
    /// </summary>
    internal static bool IsDefinedValue<TEnum>( Int128 value ) {
        return IsDefinedValue( EnumResolvers<TEnum>.Resolver, value );
    }

    /// <summary>
    /// 判断枚举值是否已定义
    /// </summary>
    internal static bool IsDefinedValue( IEnumResolver resolver, Int128 value ) {
        if( resolver == null )
            return false;
        return resolver.IsDefined( value );
    }

    /// <summary>
    /// 判断枚举成员是否存在
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="input">枚举名称或值</param>
    [EnumParse]
    public static bool IsDefined<TEnum>( ReadOnlySpan<char> input ) {
        input = SpanCleaner.Clean( input );
        if( input.IsEmpty )
            return false;
        var resolver = EnumResolvers<TEnum>.Resolver;
        if( resolver == null )
            return false;
        return resolver.TryParseValue( input, out _ );
    }

    /// <summary>
    /// 判断枚举成员是否存在
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="input">枚举名称或值</param>
    [EnumParse]
    public static bool IsDefined<TEnum>( ReadOnlySpan<byte> input ) {
        if( input.Length > EnumHelper.MaxInputBytes )
            return false;
        input = SpanCleaner.Clean( input );
        if( input.IsEmpty )
            return false;
        var resolver = EnumResolvers<TEnum>.Resolver;
        if( resolver == null )
            return false;
        return resolver.TryParseValue( input, out _ );
    }

    #endregion

    #region TryGetNumericValue

    /// <summary>
    /// 获取枚举成员值
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="input">枚举实例</param>
    /// <param name="value">成员值</param>
    [EnumParse]
    public static bool TryGetNumericValue<TEnum>( TEnum input, out Int128 value ) {
        Int128? underlyingValue = GetNumericValue( input );
        value = underlyingValue.GetValueOrDefault();
        return underlyingValue.HasValue;
    }

    /// <summary>
    /// 获取枚举成员值
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="input">枚举成员名或值</param>
    /// <param name="value">成员值</param>
    [EnumParse]
    public static bool TryGetNumericValue<TEnum>( string input, out Int128 value ) {
        value = default;
        if( string.IsNullOrEmpty( input ) )
            return false;
        var resolver = EnumResolvers<TEnum>.Resolver;
        if( resolver == null )
            return false;
        ReadOnlySpan<char> span = SpanCleaner.Clean( input.AsSpan() );
        return span.IsEmpty == false && resolver.TryParseValue( span, out value );
    }

    /// <summary>
    /// 获取枚举成员值
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="input">枚举成员名、值或实例</param>
    /// <param name="value">成员值</param>
    [EnumParse]
    public static bool TryGetNumericValue<TEnum>( object input, out Int128 value ) {
        value = default;
        if( input is string text )
            return TryGetNumericValue<TEnum>( text, out value );
        if( input is Enum ) {
            if( input.GetType() != TypeMeta<TEnum>.UnderlyingType )
                return false;
            Int128? enumValue = GetNumericValueFromObject( input );
            value = enumValue.GetValueOrDefault();
            return enumValue.HasValue;
        }
        Int128? underlyingValue = GetNumericValueFromObject( input );
        if( underlyingValue.HasValue == false || IsDefinedValue<TEnum>( underlyingValue.Value ) == false )
            return false;
        value = underlyingValue.Value;
        return true;
    }

    /// <summary>
    /// 获取枚举成员值
    /// </summary>
    /// <param name="enumType">枚举类型</param>
    /// <param name="input">枚举成员名、值或实例</param>
    /// <param name="value">成员值</param>
    public static bool TryGetNumericValue( Type enumType, object input, out Int128 value ) {
        value = default;
        if( enumType == null )
            return false;
        Type realEnumType = UnderlyingTypeCache.Get( enumType );
        var resolver = EnumResolverCatalog.GetResolver( realEnumType );
        if( resolver == null )
            return false;
        if( input is string textValue ) {
            ReadOnlySpan<char> text = SpanCleaner.Clean( textValue.AsSpan() );
            return text.IsEmpty == false && resolver.TryParseValue( text, out value );
        }
        if( input is Enum ) {
            if( input.GetType() != realEnumType )
                return false;
            Int128? enumValue = GetNumericValueFromObject( input );
            value = enumValue.GetValueOrDefault();
            return enumValue.HasValue;
        }
        Int128? underlyingValue = GetNumericValueFromObject( input );
        if( underlyingValue.HasValue == false || resolver.IsDefined( underlyingValue.Value ) == false )
            return false;
        value = underlyingValue.Value;
        return true;
    }

    #endregion

    #region TryGetValue

    /// <summary>
    /// 获取枚举成员值
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="input">枚举实例</param>
    /// <param name="value">成员值</param>
    [EnumParse]
    public static bool TryGetValue<TEnum>( TEnum input, out int value ) {
        if( TryGetNumericValue( input, out Int128 numeric ) == false
            || numeric < int.MinValue || numeric > int.MaxValue ) {
            value = default;
            return false;
        }
        value = (int)numeric;
        return true;
    }

    /// <summary>
    /// 获取枚举成员值
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="input">枚举成员名或值</param>
    /// <param name="value">成员值</param>
    [EnumParse]
    public static bool TryGetValue<TEnum>( string input, out int value ) {
        if( TryGetNumericValue<TEnum>( input, out Int128 numeric ) == false
            || numeric < int.MinValue || numeric > int.MaxValue ) {
            value = default;
            return false;
        }
        value = (int)numeric;
        return true;
    }

    /// <summary>
    /// 获取枚举成员值
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="input">枚举成员名、值或实例</param>
    /// <param name="value">成员值</param>
    [EnumParse]
    public static bool TryGetValue<TEnum>( object input, out int value ) {
        if( TryGetNumericValue<TEnum>( input, out Int128 numeric ) == false
            || numeric < int.MinValue || numeric > int.MaxValue ) {
            value = default;
            return false;
        }
        value = (int)numeric;
        return true;
    }

    /// <summary>
    /// 获取枚举成员值
    /// </summary>
    /// <param name="enumType">枚举类型</param>
    /// <param name="input">枚举成员名、值或实例</param>
    /// <param name="value">成员值</param>
    public static bool TryGetValue( Type enumType, object input, out int value ) {
        if( TryGetNumericValue( enumType, input, out Int128 numeric ) == false
            || numeric < int.MinValue || numeric > int.MaxValue ) {
            value = default;
            return false;
        }
        value = (int)numeric;
        return true;
    }

    /// <summary>
    /// 获取装箱枚举实例的成员值,直接使用实例运行时类型查找解析器
    /// </summary>
    internal static bool TryGetValueFromInstance( object input, out int value ) {
        value = default;
        if( input is not Enum )
            return false;
        Type enumType = input.GetType();
        if( EnumResolverCatalog.GetResolver( enumType ) == null )
            return false;
        switch( Type.GetTypeCode( enumType ) ) {
            case TypeCode.Byte:
                value = (byte)input;
                return true;
            case TypeCode.SByte:
                value = (sbyte)input;
                return true;
            case TypeCode.Int16:
                value = (short)input;
                return true;
            case TypeCode.UInt16:
                value = (ushort)input;
                return true;
            case TypeCode.Int32:
                value = (int)input;
                return true;
            case TypeCode.UInt32: {
                uint numeric = (uint)input;
                if( numeric > int.MaxValue )
                    return false;
                value = (int)numeric;
                return true;
            }
            case TypeCode.Int64: {
                long numeric = (long)input;
                if( numeric < int.MinValue || numeric > int.MaxValue )
                    return false;
                value = (int)numeric;
                return true;
            }
            case TypeCode.UInt64: {
                ulong numeric = (ulong)input;
                if( numeric > int.MaxValue )
                    return false;
                value = (int)numeric;
                return true;
            }
            default:
                return false;
        }
    }

    #endregion

    #region TryGetDescription

    /// <summary>
    /// 获取枚举描述
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="input">枚举实例</param>
    /// <param name="description">枚举描述</param>
    public static bool TryGetDescription<TEnum>( TEnum input, out string description ) {
        var resolver = EnumResolvers<TEnum>.Resolver;
        if( resolver == null ) {
            description = null;
            return false;
        }
        Int128? value = GetNumericValue( input );
        if( value.HasValue == false ) {
            description = null;
            return false;
        }
        return resolver.TryGetDescription( value.Value, out description );
    }

    /// <summary>
    /// 获取枚举描述
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="value">枚举值</param>
    /// <param name="description">枚举描述</param>
    public static bool TryGetDescription<TEnum>( int value, out string description ) {
        var resolver = EnumResolvers<TEnum>.Resolver;
        if( resolver == null ) {
            description = null;
            return false;
        }
        return resolver.TryGetDescription( value, out description );
    }

    /// <summary>
    /// 获取枚举描述
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="input">枚举成员名或值</param>
    /// <param name="description">枚举描述</param>
    public static bool TryGetDescription<TEnum>( string input, out string description ) {
        var resolver = EnumResolvers<TEnum>.Resolver;
        if( resolver == null || TryGetNumericValue<TEnum>( input, out Int128 value ) == false ) {
            description = null;
            return false;
        }
        return resolver.TryGetDescription( value, out description );
    }

    /// <summary>
    /// 获取枚举描述
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="input">枚举成员名、值或实例</param>
    /// <param name="description">枚举描述</param>
    public static bool TryGetDescription<TEnum>( object input, out string description ) {
        var resolver = EnumResolvers<TEnum>.Resolver;
        if( resolver == null || TryGetNumericValue<TEnum>( input, out Int128 value ) == false ) {
            description = null;
            return false;
        }
        return resolver.TryGetDescription( value, out description );
    }

    /// <summary>
    /// 获取枚举描述
    /// </summary>
    /// <param name="enumType">枚举类型</param>
    /// <param name="input">枚举成员名、值或实例</param>
    /// <param name="description">枚举描述</param>
    public static bool TryGetDescription( Type enumType, object input, out string description ) {
        var resolver = EnumResolverCatalog.GetResolver( enumType );
        if( resolver == null || TryGetNumericValue( enumType, input, out Int128 value ) == false ) {
            description = null;
            return false;
        }
        return resolver.TryGetDescription( value, out description );
    }

    #endregion

    #region GetItems

    /// <summary>
    /// 获取枚举项列表
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    [EnumParse]
    public static IReadOnlyList<EnumItem> GetItems<TEnum>() {
        var resolver = EnumResolvers<TEnum>.Resolver;
        if( resolver == null )
            return Array.Empty<EnumItem>();
        return resolver.GetItems();
    }

    #endregion
}
