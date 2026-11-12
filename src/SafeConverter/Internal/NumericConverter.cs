namespace SafeConverter.Internal;

/// <summary>
/// 数值转换器
/// </summary>
internal static class NumericConverter {
    /// <summary>
    /// 数值类型转为 int,无法转换或超出范围返回0
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="value">输入值</param>
    public static int ToInt32<T>( T value ) {
        return ToInt32OrNull( value ) ?? 0;
    }

    /// <summary>
    /// 数值类型转为 int?,无法转换或超出范围返回null
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="value">输入值</param>
    public static int? ToInt32OrNull<T>( T value ) {
        var type = typeof( T );
        if ( type == typeof( byte ) )
            return GenericTypeConverter.ToByte( value );
        if ( type == typeof( sbyte ) )
            return GenericTypeConverter.ToSByte( value );
        if ( type == typeof( short ) )
            return GenericTypeConverter.ToShort( value );
        if ( type == typeof( ushort ) )
            return GenericTypeConverter.ToUShort( value );
        if ( type == typeof( int ) )
            return GenericTypeConverter.ToInt( value );
        return ToInt32OrNullRest( value, type );
    }

    /// <summary>
    /// 数值类型转为 int?,无法转换或超出范围返回null
    /// </summary>
    private static int? ToInt32OrNullRest<T>( T value, Type type ) {
        if ( type == typeof( byte? ) )
            return GenericTypeConverter.ToNullableByte( value );
        if ( type == typeof( sbyte? ) )
            return GenericTypeConverter.ToNullableSByte( value );
        if ( type == typeof( short? ) )
            return GenericTypeConverter.ToNullableShort( value );
        if ( type == typeof( ushort? ) )
            return GenericTypeConverter.ToNullableUShort( value );
        if ( type == typeof( int? ) )
            return GenericTypeConverter.ToNullableInt( value );
        if ( type == typeof( uint ) )
            return ConvertToInt( GenericTypeConverter.ToUInt( value ) );
        if ( type == typeof( long ) )
            return ConvertToInt( GenericTypeConverter.ToLong( value ) );
        if ( type == typeof( ulong ) )
            return ConvertToInt( GenericTypeConverter.ToULong( value ) );
        if ( type == typeof( uint? ) ) {
            var result = GenericTypeConverter.ToNullableUInt( value );
            return result.HasValue ? ConvertToInt( result.Value ) : null;
        }
        if ( type == typeof( long? ) ) {
            var result = GenericTypeConverter.ToNullableLong( value );
            return result.HasValue ? ConvertToInt( result.Value ) : null;
        }
        if ( type == typeof( ulong? ) ) {
            var result = GenericTypeConverter.ToNullableULong( value );
            return result.HasValue ? ConvertToInt( result.Value ) : null;
        }
        return null;
    }

    /// <summary>
    /// uint转为int?,超出范围返回null
    /// </summary>
    private static int? ConvertToInt( uint value ) {
        if ( value <= int.MaxValue )
            return (int)value;
        return null;
    }

    /// <summary>
    /// long转为int?,超出范围返回null
    /// </summary>
    private static int? ConvertToInt( long value ) {
        if ( value >= int.MinValue && value <= int.MaxValue )
            return (int)value;
        return null;
    }

    /// <summary>
    /// ulong转为int?,超出范围返回null
    /// </summary>
    private static int? ConvertToInt( ulong value ) {
        if ( value <= int.MaxValue )
            return (int)value;
        return null;
    }
}
