namespace SafeConverter;

/// <summary>
/// 类型转换
/// </summary>
public static partial class SafeConvert {

    #region TryTo

    /// <summary>
    /// 转换对象为目标类型
    /// </summary>
    /// <typeparam name="T">目标类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryTo<T>( object input, out T result ) {
        result = default;
        if( input == null )
            return false;
        if( input is T typed ) {
            if( TypeMeta<T>.IsEnum )
                return TryToEnum( input, out result );
            result = typed;
            return true;
        }
        Type targetType = typeof( T );
        if( targetType == typeof( string ) ) {
            result = GenericTypeConverter.FromString<T>( ToInvariantString( input ) );
            return true;
        }
        if( targetType == typeof( byte[] ) ) {
            if( input is string text ) {
                result = GenericTypeConverter.FromByteArray<T>( BufferConvert.ToBytes( text ) );
                return true;
            }
            return false;
        }
        if( TypeMeta<T>.IsEnum )
            return TryToEnum( input, out result );
        if( targetType == typeof( bool ) ) {
            bool? value = TryToBool( input, out bool parsed ) ? parsed : null;
            return TryAssign( value, out result );
        }
        if( targetType == typeof( bool? ) ) {
            bool? value = TryToBool( input, out bool parsed ) ? parsed : null;
            result = (T)(object)value;
            return value.HasValue;
        }
        if( targetType == typeof( int ) ) {
            int? value = TryToInt32( input, out int parsed ) ? parsed : null;
            return TryAssign( value, out result );
        }
        if( targetType == typeof( int? ) ) {
            int? value = TryToInt32( input, out int parsed ) ? parsed : null;
            result = (T)(object)value;
            return value.HasValue;
        }
        if( targetType == typeof( long ) ) {
            long? value = ( TryToInt64( (object)input, out long parsedValue1 ) ? (long?)parsedValue1 : null );
            return TryAssign( value, out result );
        }
        if( targetType == typeof( long? ) ) {
            long? value = ( TryToInt64( (object)input, out long parsedValue2 ) ? (long?)parsedValue2 : null );
            result = (T)(object)value;
            return value.HasValue;
        }
        if( targetType == typeof( double ) ) {
            double? value = TryToDouble( input, out double parsed ) ? parsed : null;
            return TryAssign( value, out result );
        }
        if( targetType == typeof( double? ) ) {
            double? value = TryToDouble( input, out double parsed ) ? parsed : null;
            result = (T)(object)value;
            return value.HasValue;
        }
        if( targetType == typeof( decimal ) ) {
            decimal? value = TryToDecimal( input, out decimal parsed ) ? parsed : null;
            return TryAssign( value, out result );
        }
        if( targetType == typeof( decimal? ) ) {
            decimal? value = TryToDecimal( input, out decimal parsed ) ? parsed : null;
            result = (T)(object)value;
            return value.HasValue;
        }
        if( targetType == typeof( float ) ) {
            float? value = TryToSingle( input, out float parsed ) ? parsed : null;
            return TryAssign( value, out result );
        }
        if( targetType == typeof( float? ) ) {
            float? value = TryToSingle( input, out float parsed ) ? parsed : null;
            result = (T)(object)value;
            return value.HasValue;
        }
        if( targetType == typeof( byte ) ) {
            byte? value = TryToByte( input, out byte parsed ) ? parsed : null;
            return TryAssign( value, out result );
        }
        if( targetType == typeof( byte? ) ) {
            byte? value = TryToByte( input, out byte parsed ) ? parsed : null;
            result = (T)(object)value;
            return value.HasValue;
        }
        if( targetType == typeof( sbyte ) ) {
            sbyte? value = TryToSByte( input, out sbyte parsed ) ? parsed : null;
            return TryAssign( value, out result );
        }
        if( targetType == typeof( sbyte? ) ) {
            sbyte? value = TryToSByte( input, out sbyte parsed ) ? parsed : null;
            result = (T)(object)value;
            return value.HasValue;
        }
        if( targetType == typeof( short ) ) {
            short? value = ( TryToInt16( (object)input, out short parsedValue3 ) ? (short?)parsedValue3 : null );
            return TryAssign( value, out result );
        }
        if( targetType == typeof( short? ) ) {
            short? value = ( TryToInt16( (object)input, out short parsedValue4 ) ? (short?)parsedValue4 : null );
            result = (T)(object)value;
            return value.HasValue;
        }
        if( targetType == typeof( ushort ) ) {
            ushort? value = ( TryToUInt16( (object)input, out ushort parsedValue5 ) ? (ushort?)parsedValue5 : null );
            return TryAssign( value, out result );
        }
        if( targetType == typeof( ushort? ) ) {
            ushort? value = ( TryToUInt16( (object)input, out ushort parsedValue6 ) ? (ushort?)parsedValue6 : null );
            result = (T)(object)value;
            return value.HasValue;
        }
        if( targetType == typeof( uint ) ) {
            uint? value = ( TryToUInt32( (object)input, out uint parsedValue7 ) ? (uint?)parsedValue7 : null );
            return TryAssign( value, out result );
        }
        if( targetType == typeof( uint? ) ) {
            uint? value = ( TryToUInt32( (object)input, out uint parsedValue8 ) ? (uint?)parsedValue8 : null );
            result = (T)(object)value;
            return value.HasValue;
        }
        if( targetType == typeof( ulong ) ) {
            ulong? value = ( TryToUInt64( (object)input, out ulong parsedValue9 ) ? (ulong?)parsedValue9 : null );
            return TryAssign( value, out result );
        }
        if( targetType == typeof( ulong? ) ) {
            ulong? value = ( TryToUInt64( (object)input, out ulong parsedValue10 ) ? (ulong?)parsedValue10 : null );
            result = (T)(object)value;
            return value.HasValue;
        }
        if( targetType == typeof( DateTime ) ) {
            DateTime? value = TryToDateTime( input, out DateTime parsed ) ? parsed : null;
            return TryAssign( value, out result );
        }
        if( targetType == typeof( DateTime? ) ) {
            DateTime? value = TryToDateTime( input, out DateTime parsed ) ? parsed : null;
            result = (T)(object)value;
            return value.HasValue;
        }
        if( targetType == typeof( Guid ) ) {
            Guid? value = TryToGuid( input, out Guid parsed ) ? parsed : null;
            return TryAssign( value, out result );
        }
        if( targetType == typeof( Guid? ) ) {
            Guid? value = TryToGuid( input, out Guid parsed ) ? parsed : null;
            result = (T)(object)value;
            return value.HasValue;
        }
        if( targetType == typeof( char ) ) {
            return TryToChar( input, out result );
        }
        if( targetType == typeof( char? ) ) {
            char? value = TryToChar( input, out char parsed ) ? parsed : null;
            result = (T)(object)value;
            return value.HasValue;
        }
        if( targetType == typeof( TimeSpan ) ) {
            TimeSpan? value = TryToTimeSpan( input, out TimeSpan parsed ) ? parsed : null;
            return TryAssign( value, out result );
        }
        if( targetType == typeof( TimeSpan? ) ) {
            TimeSpan? value = TryToTimeSpan( input, out TimeSpan parsed ) ? parsed : null;
            result = (T)(object)value;
            return value.HasValue;
        }
        if( targetType == typeof( DateTimeOffset ) ) {
            DateTimeOffset? value = TryToDateTimeOffset( input, out DateTimeOffset parsed ) ? parsed : null;
            return TryAssign( value, out result );
        }
        if( targetType == typeof( DateTimeOffset? ) ) {
            DateTimeOffset? value = TryToDateTimeOffset( input, out DateTimeOffset parsed ) ? parsed : null;
            result = (T)(object)value;
            return value.HasValue;
        }
        if( targetType == typeof( DateOnly ) ) {
            DateOnly? value = TryToDateOnly( input, out DateOnly parsed ) ? parsed : null;
            return TryAssign( value, out result );
        }
        if( targetType == typeof( DateOnly? ) ) {
            DateOnly? value = TryToDateOnly( input, out DateOnly parsed ) ? parsed : null;
            result = (T)(object)value;
            return value.HasValue;
        }
        if( targetType == typeof( TimeOnly ) ) {
            TimeOnly? value = TryToTimeOnly( input, out TimeOnly parsed ) ? parsed : null;
            return TryAssign( value, out result );
        }
        if( targetType == typeof( TimeOnly? ) ) {
            TimeOnly? value = TryToTimeOnly( input, out TimeOnly parsed ) ? parsed : null;
            result = (T)(object)value;
            return value.HasValue;
        }
        return false;
    }

    /// <summary>
    /// 使用固定区域文化格式化,格式化异常时返回空字符串
    /// </summary>
    private static string ToInvariantString( object input ) {
        if( input is IFormattable formattable ) {
            try {
                return formattable.ToString( null, CultureInfo.InvariantCulture );
            }
            catch( Exception ex ) when( ex is not OutOfMemoryException ) {
                return string.Empty;
            }
        }
        try {
            return input.ToString();
        }
        catch( Exception ex ) when( ex is not OutOfMemoryException ) {
            return string.Empty;
        }
    }

    /// <summary>
    /// 尝试将输入转换为枚举
    /// </summary>
    private static bool TryToEnum<T>( object input, out T result ) {
        result = default;
        if( input is string text )
            return EnumParser.TryParse<T>( text, out result );
        Int128? value = EnumParser.GetNumericValueFromObject( input );
        if( value.HasValue == false )
            return false;
        return EnumParser.TryGetValidatedInstance( value.Value, out result );
    }

    /// <summary>
    /// 可空值成功时写入结果
    /// </summary>
    private static bool TryAssign<TSource, TTarget>( TSource? value, out TTarget result ) where TSource : struct {
        if( value.HasValue == false ) {
            result = default;
            return false;
        }
        result = (TTarget)(object)value.Value;
        return true;
    }

    /// <summary>
    /// 尝试将输入转换为字符
    /// </summary>
    private static bool TryToChar<T>( object input, out T result ) {
        result = default;
        if( input is char charValue ) {
            result = (T)(object)charValue;
            return true;
        }
        if( input is string text && CharSpanParser.TryParse<char>( text, out char parsedChar ) ) {
            result = (T)(object)parsedChar;
            return true;
        }
        if( input is byte[] bytes && BufferConvert.ReadCharOrNull( bytes ) is char binaryChar ) {
            result = (T)(object)binaryChar;
            return true;
        }
        return false;
    }

    /// <summary>
    /// 转换为目标类型
    /// </summary>
    /// <typeparam name="TInput">输入类型</typeparam>
    /// <typeparam name="TResult">目标类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryTo<TInput, TResult>( TInput input, out TResult result ) {
        result = default;
        if( default( TInput ) is null && input is null )
            return false;
        if( typeof( TInput ).IsValueType == false && typeof( TResult ).IsValueType == false && input is TResult typed ) {
            result = typed;
            return true;
        }
        if( typeof( TInput ) == typeof( object ) )
            return TryTo<TResult>( (object)input, out result );
        Type targetType = typeof( TResult );
        if( targetType == typeof( string ) ) {
            result = GenericTypeConverter.FromString<TResult>( ToInvariantString( input ) );
            return true;
        }
        if( targetType == typeof( object ) ) {
            result = (TResult)(object)input;
            return true;
        }
        if( targetType == typeof( byte[] ) ) {
            if( TryToBytes( input, true, out byte[] value ) == false )
                return false;
            result = (TResult)(object)value;
            return true;
        }
        if( targetType == typeof( bool ) || targetType == typeof( bool? ) ) {
            if( TryToBool( input, out bool value ) == false )
                return false;
            result = (TResult)(object)value;
            return true;
        }
        if( targetType == typeof( byte ) || targetType == typeof( byte? ) ) {
            if( TryToByte( input, out byte value ) == false )
                return false;
            result = (TResult)(object)value;
            return true;
        }
        if( targetType == typeof( sbyte ) || targetType == typeof( sbyte? ) ) {
            if( TryToSByte( input, out sbyte value ) == false )
                return false;
            result = (TResult)(object)value;
            return true;
        }
        if( targetType == typeof( short ) || targetType == typeof( short? ) ) {
            if( TryToInt16( input, out short value ) == false )
                return false;
            result = (TResult)(object)value;
            return true;
        }
        if( targetType == typeof( ushort ) || targetType == typeof( ushort? ) ) {
            if( TryToUInt16( input, out ushort value ) == false )
                return false;
            result = (TResult)(object)value;
            return true;
        }
        if( targetType == typeof( int ) || targetType == typeof( int? ) ) {
            if( TryToInt32( input, out int value ) == false )
                return false;
            result = (TResult)(object)value;
            return true;
        }
        if( targetType == typeof( uint ) || targetType == typeof( uint? ) ) {
            if( TryToUInt32( input, out uint value ) == false )
                return false;
            result = (TResult)(object)value;
            return true;
        }
        if( targetType == typeof( long ) || targetType == typeof( long? ) ) {
            if( TryToInt64( input, out long value ) == false )
                return false;
            result = (TResult)(object)value;
            return true;
        }
        if( targetType == typeof( ulong ) || targetType == typeof( ulong? ) ) {
            if( TryToUInt64( input, out ulong value ) == false )
                return false;
            result = (TResult)(object)value;
            return true;
        }
        if( targetType == typeof( float ) || targetType == typeof( float? ) ) {
            if( TryToSingle( input, out float value ) == false )
                return false;
            result = (TResult)(object)value;
            return true;
        }
        if( targetType == typeof( double ) || targetType == typeof( double? ) ) {
            if( TryToDouble( input, out double value ) == false )
                return false;
            result = (TResult)(object)value;
            return true;
        }
        if( targetType == typeof( decimal ) || targetType == typeof( decimal? ) ) {
            if( TryToDecimal( input, out decimal value ) == false )
                return false;
            result = (TResult)(object)value;
            return true;
        }
        if( targetType == typeof( DateTime ) || targetType == typeof( DateTime? ) ) {
            if( TryToDateTime( input, out DateTime value ) == false )
                return false;
            result = (TResult)(object)value;
            return true;
        }
        if( targetType == typeof( Guid ) || targetType == typeof( Guid? ) ) {
            if( TryToGuid( input, out Guid value ) == false )
                return false;
            result = (TResult)(object)value;
            return true;
        }
        if( targetType == typeof( TimeSpan ) || targetType == typeof( TimeSpan? ) ) {
            if( TryToTimeSpan( input, out TimeSpan value ) == false )
                return false;
            result = (TResult)(object)value;
            return true;
        }
        if( targetType == typeof( DateTimeOffset ) || targetType == typeof( DateTimeOffset? ) ) {
            if( TryToDateTimeOffset( input, out DateTimeOffset value ) == false )
                return false;
            result = (TResult)(object)value;
            return true;
        }
        if( targetType == typeof( DateOnly ) || targetType == typeof( DateOnly? ) ) {
            if( TryToDateOnly( input, out DateOnly value ) == false )
                return false;
            result = (TResult)(object)value;
            return true;
        }
        if( targetType == typeof( TimeOnly ) || targetType == typeof( TimeOnly? ) ) {
            if( TryToTimeOnly( input, out TimeOnly value ) == false )
                return false;
            result = (TResult)(object)value;
            return true;
        }
        if( targetType == typeof( char ) || targetType == typeof( char? ) ) {
            if( TryToChar( input, out char value ) == false )
                return false;
            result = (TResult)(object)value;
            return true;
        }
        if( TypeMeta<TResult>.IsEnum ) {
            if( typeof( TInput ) == typeof( TResult ) ) {
                Int128? numericValue = EnumParser.GetNumericValue( input );
                return numericValue.HasValue && EnumParser.TryGetValidatedInstance( numericValue.Value, out result );
            }
            return EnumParser.TryParse( input, out result );
        }
        if( typeof( TInput ).IsValueType == false && typeof( TResult ).IsValueType && input is TResult matched ) {
            result = matched;
            return true;
        }
        return false;
    }

    /// <summary>
    /// 可空值成功时写入结果
    /// </summary>
    private static bool TryAssignValue<T>( T? value, out T result ) where T : struct {
        result = value.GetValueOrDefault();
        return value.HasValue;
    }

    #endregion

    #region TryToInt32

    /// <summary>
    /// 转换为 32 位有符号整数
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    [EnumParse]
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    public static bool TryToInt32<T>( T input, out int result ) {
        if( typeof( T ) == typeof( object ) )
            return TryToInt32( (object)input, out result );
        if( typeof( T ) == typeof( int ) ) {
            result = GenericTypeConverter.ToInt( input );
            return true;
        }
        if( typeof( T ) == typeof( int? ) ) {
            if( input is null ) {
                result = default;
                return false;
            }
            result = GenericTypeConverter.ToNullableInt( input ).GetValueOrDefault();
            return true;
        }
        if( typeof( T ) == typeof( string ) )
            return TryToInt32( (string)(object)input, out result );
        if( typeof( T ) == typeof( long ) )
            return TryConvertToInt( GenericTypeConverter.ToLong( input ), out result );
        return TryToInt32Slow( input, out result );
    }

    /// <summary>
    /// 转换为 32 位有符号整数(慢路径)
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    private static bool TryToInt32Slow<T>( T input, out int result ) {
        result = default;
        if( default( T ) is null && input is null )
            return false;
        if( typeof( T ) == typeof( byte[] ) ) {
            int? value = BufferConvert.ReadInt32OrNull( GenericTypeConverter.ToByteArray( input ) );
            if( value.HasValue == false )
                return false;
            result = value.Value;
            return true;
        }
        if( TypeMeta<T>.IsValueType == false )
            return TryToInt32( (object)input, out result );
        if( typeof( T ) == typeof( long? ) )
            return TryConvertToInt( GenericTypeConverter.ToNullableLong( input ).GetValueOrDefault(), out result );
        if( typeof( T ) == typeof( double ) )
            return TryConvertToInt( GenericTypeConverter.ToDouble( input ), out result );
        if( typeof( T ) == typeof( double? ) )
            return TryConvertToInt( GenericTypeConverter.ToNullableDouble( input ).GetValueOrDefault(), out result );
        if( typeof( T ) == typeof( decimal ) )
            return TryConvertToInt( GenericTypeConverter.ToDecimal( input ), out result );
        if( typeof( T ) == typeof( decimal? ) )
            return TryConvertToInt( GenericTypeConverter.ToNullableDecimal( input ).GetValueOrDefault(), out result );
        if( typeof( T ) == typeof( uint ) )
            return TryConvertToInt( GenericTypeConverter.ToUInt( input ), out result );
        if( typeof( T ) == typeof( uint? ) )
            return TryConvertToInt( GenericTypeConverter.ToNullableUInt( input ).GetValueOrDefault(), out result );
        if( typeof( T ) == typeof( ulong ) )
            return TryConvertToInt( GenericTypeConverter.ToULong( input ), out result );
        if( typeof( T ) == typeof( ulong? ) )
            return TryConvertToInt( GenericTypeConverter.ToNullableULong( input ).GetValueOrDefault(), out result );
        if( typeof( T ) == typeof( float ) )
            return TryConvertToInt( GenericTypeConverter.ToFloat( input ), out result );
        if( typeof( T ) == typeof( float? ) )
            return TryConvertToInt( GenericTypeConverter.ToNullableFloat( input ).GetValueOrDefault(), out result );
        if( typeof( T ) == typeof( char ) ) {
            result = GenericTypeConverter.ToChar( input );
            return true;
        }
        if( typeof( T ) == typeof( char? ) ) {
            result = GenericTypeConverter.ToNullableChar( input ).GetValueOrDefault();
            return true;
        }
        if( typeof( T ) == typeof( bool ) ) {
            result = GenericTypeConverter.ToBool( input ) ? 1 : 0;
            return true;
        }
        if( typeof( T ) == typeof( bool? ) ) {
            result = GenericTypeConverter.ToNullableBool( input ).GetValueOrDefault() ? 1 : 0;
            return true;
        }
        if( typeof( T ) == typeof( byte ) ) {
            result = GenericTypeConverter.ToByte( input );
            return true;
        }
        if( typeof( T ) == typeof( byte? ) ) {
            result = GenericTypeConverter.ToNullableByte( input ).GetValueOrDefault();
            return true;
        }
        if( typeof( T ) == typeof( sbyte ) ) {
            result = GenericTypeConverter.ToSByte( input );
            return true;
        }
        if( typeof( T ) == typeof( sbyte? ) ) {
            result = GenericTypeConverter.ToNullableSByte( input ).GetValueOrDefault();
            return true;
        }
        if( typeof( T ) == typeof( short ) ) {
            result = GenericTypeConverter.ToShort( input );
            return true;
        }
        if( typeof( T ) == typeof( short? ) ) {
            result = GenericTypeConverter.ToNullableShort( input ).GetValueOrDefault();
            return true;
        }
        if( typeof( T ) == typeof( ushort ) ) {
            result = GenericTypeConverter.ToUShort( input );
            return true;
        }
        if( typeof( T ) == typeof( ushort? ) ) {
            result = GenericTypeConverter.ToNullableUShort( input ).GetValueOrDefault();
            return true;
        }
        if( TypeMeta<T>.IsEnum )
            return EnumParser.TryGetValue( input, out result );
        return false;
    }

    /// <summary>
    /// 转换为 32 位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToInt32( object input, out int result ) {
        result = default;
        if( input == null )
            return false;
        if( input is int intValue ) {
            result = intValue;
            return true;
        }
        if( input is string text )
            return TryToInt32( text, out result );
        if( input is long longValue )
            return TryConvertToInt( longValue, out result );
        if( input is Enum )
            return EnumParser.TryGetValueFromInstance( input, out result );
        Type type = input.GetType();
        if( type == typeof( bool ) ) {
            result = (bool)input ? 1 : 0;
            return true;
        }
        if( type == typeof( double ) )
            return TryConvertToInt( (double)input, out result );
        if( type == typeof( decimal ) )
            return TryConvertToInt( (decimal)input, out result );
        if( type == typeof( uint ) )
            return TryConvertToInt( (uint)input, out result );
        if( type == typeof( ulong ) )
            return TryConvertToInt( (ulong)input, out result );
        if( type == typeof( short ) ) {
            result = (short)input;
            return true;
        }
        if( type == typeof( ushort ) ) {
            result = (ushort)input;
            return true;
        }
        if( type == typeof( byte ) ) {
            result = (byte)input;
            return true;
        }
        if( type == typeof( sbyte ) ) {
            result = (sbyte)input;
            return true;
        }
        if( type == typeof( float ) )
            return TryConvertToInt( (float)input, out result );
        if( type == typeof( char ) ) {
            result = (char)input;
            return true;
        }
        if( type == typeof( byte[] ) ) {
            int? value = BufferConvert.ReadInt32OrNull( (byte[])input );
            if( value.HasValue == false )
                return false;
            result = value.Value;
            return true;
        }
        return false;
    }

    /// <summary>
    /// 尝试将字符串转换为 32 位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToInt32( string input, out int result ) {
        if( input == null ) {
            result = default;
            return false;
        }
        return CharSpanParser.TryParse<int>( input.AsSpan(), out result );
    }

    /// <summary>
    /// 将uint转换为int,超出范围返回false
    /// </summary>
    private static bool TryConvertToInt( uint value, out int result ) {
        if ( value <= int.MaxValue ) {
            result = (int)value;
            return true;
        }
        result = default;
        return false;
    }

    /// <summary>
    /// 将long转换为int,超出范围返回false
    /// </summary>
    private static bool TryConvertToInt( long value, out int result ) {
        if ( value >= int.MinValue && value <= int.MaxValue ) {
            result = (int)value;
            return true;
        }
        result = default;
        return false;
    }

    /// <summary>
    /// 将ulong转换为int,超出范围返回false
    /// </summary>
    private static bool TryConvertToInt( ulong value, out int result ) {
        if ( value <= int.MaxValue ) {
            result = (int)value;
            return true;
        }
        result = default;
        return false;
    }

    /// <summary>
    /// 将float转换为int,截断小数并检查范围
    /// </summary>
    private static bool TryConvertToInt( float value, out int result ) {
        if ( value >= -2147483648f && value < 2147483648f ) {
            result = (int)value;
            return true;
        }
        result = default;
        return false;
    }

    /// <summary>
    /// 将double转换为int,截断小数并检查范围
    /// </summary>
    private static bool TryConvertToInt( double value, out int result ) {
        if ( value > int.MinValue - 1d && value < int.MaxValue + 1d ) {
            result = (int)value;
            return true;
        }
        result = default;
        return false;
    }

    /// <summary>
    /// 将decimal转换为int,截断小数并检查范围
    /// </summary>
    private static bool TryConvertToInt( decimal value, out int result ) {
        decimal trunc = decimal.Truncate( value );
        if ( trunc >= int.MinValue && trunc <= int.MaxValue ) {
            result = (int)trunc;
            return true;
        }
        result = default;
        return false;
    }

    #endregion

    #region TryToBool

    /// <summary>
    /// 转换为布尔值
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    [EnumParse]
    public static bool TryToBool<T>( T input, out bool result ) {
        result = default;
        if( default( T ) is null && input is null )
            return false;
        if( typeof( T ) == typeof( bool ) ) {
            result = GenericTypeConverter.ToBool( input );
            return true;
        }
        if( typeof( T ) == typeof( bool? ) ) {
            result = GenericTypeConverter.ToNullableBool( input ).GetValueOrDefault();
            return true;
        }
        if( typeof( T ) == typeof( string ) )
            return TryToBool( GenericTypeConverter.ToString( input ), out result );
        if( typeof( T ) == typeof( int ) ) {
            result = GenericTypeConverter.ToInt( input ) != 0;
            return true;
        }
        if( typeof( T ) == typeof( int? ) ) {
            result = GenericTypeConverter.ToNullableInt( input ).GetValueOrDefault() != 0;
            return true;
        }
        if( typeof( T ) == typeof( char ) ) {
            result = GenericTypeConverter.ToChar( input ) != 0;
            return true;
        }
        if( typeof( T ) == typeof( char? ) ) {
            result = GenericTypeConverter.ToNullableChar( input ).GetValueOrDefault() != 0;
            return true;
        }
        if( typeof( T ) == typeof( ulong ) ) {
            result = GenericTypeConverter.ToULong( input ) != 0;
            return true;
        }
        if( typeof( T ) == typeof( ulong? ) ) {
            result = GenericTypeConverter.ToNullableULong( input ).GetValueOrDefault() != 0;
            return true;
        }
        if( typeof( T ) == typeof( byte[] ) ) {
            bool? value = BufferConvert.ReadBoolOrNull( GenericTypeConverter.ToByteArray( input ) );
            if( value.HasValue == false )
                return false;
            result = value.Value;
            return true;
        }
        if( TypeMeta<T>.IsEnum ) {
            Int128? value = EnumParser.GetNumericValue( input );
            if( value.HasValue == false )
                return false;
            result = value.Value != 0;
            return true;
        }
        if( typeof( T ).IsValueType == false )
            return TryToBool( (object)input, out result );
        return TryAssignValue( ToBoolOrNullRest( input ), out result );
    }

    /// <summary>
    /// 转换为布尔值
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToBool( object input, out bool result ) {
        result = default;
        if( input == null )
            return false;
        if( input is bool boolValue ) {
            result = boolValue;
            return true;
        }
        if( input is string text )
            return TryToBool( text, out result );
        if( input is System.Enum ) {
            switch( Type.GetTypeCode( input.GetType() ) ) {
                case TypeCode.Byte:
                    result = (byte)input != 0;
                    return true;
                case TypeCode.SByte:
                    result = (sbyte)input != 0;
                    return true;
                case TypeCode.Int16:
                    result = (short)input != 0;
                    return true;
                case TypeCode.UInt16:
                    result = (ushort)input != 0;
                    return true;
                case TypeCode.Int32:
                    result = (int)input != 0;
                    return true;
                case TypeCode.UInt32:
                    result = (uint)input != 0;
                    return true;
                case TypeCode.Int64:
                    result = (long)input != 0;
                    return true;
                case TypeCode.UInt64:
                    result = (ulong)input != 0;
                    return true;
            }
        }
        if( input is byte[] bytes ) {
            bool? value = BufferConvert.ReadBoolOrNull( bytes );
            if( value.HasValue == false )
                return false;
            result = value.Value;
            return true;
        }
        if( input is int intValue ) {
            result = intValue != 0;
            return true;
        }
        if( input is long longValue ) {
            result = longValue != 0;
            return true;
        }
        if( input is double doubleValue ) {
            result = doubleValue != 0d;
            return true;
        }
        if( input is decimal decimalValue ) {
            result = decimalValue != 0m;
            return true;
        }
        if( input is char charValue ) {
            result = charValue != 0;
            return true;
        }
        if( input is byte byteValue ) {
            result = byteValue != 0;
            return true;
        }
        if( input is sbyte sbyteValue ) {
            result = sbyteValue != 0;
            return true;
        }
        if( input is short shortValue ) {
            result = shortValue != 0;
            return true;
        }
        if( input is ushort ushortValue ) {
            result = ushortValue != 0;
            return true;
        }
        if( input is uint uintValue ) {
            result = uintValue != 0;
            return true;
        }
        if( input is ulong ulongValue ) {
            result = ulongValue != 0;
            return true;
        }
        if( input is float floatValue ) {
            result = floatValue != 0f;
            return true;
        }
        return false;
    }

    /// <summary>
    /// 尝试将字符串转换为布尔值
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToBool( string input, out bool result ) {
        result = default;
        if( input == null )
            return false;
        return CharSpanParser.TryParse<bool>( input, out result );
    }

    /// <summary>
    /// 解析指定类型,失败返回默认值
    /// </summary>
    private static T ParseOrDefault<T>( ReadOnlySpan<char> input ) {
        CharSpanParser.TryParse<T>( input, out var result );
        return result;
    }

    /// <summary>
    /// 转换为可空布尔值
    /// </summary>
    private static bool? ToBoolOrNullRest<T>( T input ) {
        if ( typeof( T ) == typeof( long? ) ) {
            long value = GenericTypeConverter.ToNullableLong( input ).GetValueOrDefault();
            return value != 0;
        }
        if ( typeof( T ) == typeof( long ) ) {
            long value = GenericTypeConverter.ToLong( input );
            return value != 0;
        }
        if ( typeof( T ) == typeof( double? ) ) {
            double value = GenericTypeConverter.ToNullableDouble( input ).GetValueOrDefault();
            return value != 0d;
        }
        if ( typeof( T ) == typeof( double ) ) {
            double value = GenericTypeConverter.ToDouble( input );
            return value != 0d;
        }
        if ( typeof( T ) == typeof( byte? ) ) {
            byte value = GenericTypeConverter.ToNullableByte( input ).GetValueOrDefault();
            return value != 0;
        }
        if ( typeof( T ) == typeof( byte ) ) {
            byte value = GenericTypeConverter.ToByte( input );
            return value != 0;
        }
        if ( typeof( T ) == typeof( sbyte? ) ) {
            sbyte value = GenericTypeConverter.ToNullableSByte( input ).GetValueOrDefault();
            return value != 0;
        }
        if ( typeof( T ) == typeof( sbyte ) ) {
            sbyte value = GenericTypeConverter.ToSByte( input );
            return value != 0;
        }
        if ( typeof( T ) == typeof( short? ) ) {
            short value = GenericTypeConverter.ToNullableShort( input ).GetValueOrDefault();
            return value != 0;
        }
        if ( typeof( T ) == typeof( short ) ) {
            short value = GenericTypeConverter.ToShort( input );
            return value != 0;
        }
        if ( typeof( T ) == typeof( ushort? ) ) {
            ushort value = GenericTypeConverter.ToNullableUShort( input ).GetValueOrDefault();
            return value != 0;
        }
        if ( typeof( T ) == typeof( ushort ) ) {
            ushort value = GenericTypeConverter.ToUShort( input );
            return value != 0;
        }
        if ( typeof( T ) == typeof( uint? ) ) {
            uint value = GenericTypeConverter.ToNullableUInt( input ).GetValueOrDefault();
            return value != 0;
        }
        if ( typeof( T ) == typeof( uint ) ) {
            uint value = GenericTypeConverter.ToUInt( input );
            return value != 0;
        }
        if ( typeof( T ) == typeof( float? ) ) {
            float value = GenericTypeConverter.ToNullableFloat( input ).GetValueOrDefault();
            return value != 0f;
        }
        if ( typeof( T ) == typeof( float ) ) {
            float value = GenericTypeConverter.ToFloat( input );
            return value != 0f;
        }
        if ( typeof( T ) == typeof( decimal? ) ) {
            decimal value = GenericTypeConverter.ToNullableDecimal( input ).GetValueOrDefault();
            return value != 0m;
        }
        if ( typeof( T ) == typeof( decimal ) ) {
            decimal value = GenericTypeConverter.ToDecimal( input );
            return value != 0m;
        }
        return null;
    }

    #endregion

    #region TryToByte

    /// <summary>
    /// 转换为字节
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    [EnumParse]
    public static bool TryToByte<T>( T input, out byte result ) {
        result = default;
        if( default( T ) is null && input is null )
            return false;
        if( typeof( T ) == typeof( object ) )
            return TryToByte( (object)input, out result );
        if( typeof( T ) == typeof( byte ) ) {
            result = GenericTypeConverter.ToByte( input );
            return true;
        }
        if( typeof( T ) == typeof( byte? ) ) {
            result = GenericTypeConverter.ToNullableByte( input ).GetValueOrDefault();
            return true;
        }
        if( typeof( T ) == typeof( int ) )
            return TryConvertToByte( GenericTypeConverter.ToInt( input ), out result );
        if( typeof( T ) == typeof( int? ) )
            return TryConvertToByte( GenericTypeConverter.ToNullableInt( input ).GetValueOrDefault(), out result );
        if( typeof( T ) == typeof( string ) )
            return TryToByte( GenericTypeConverter.ToString( input ), out result );
        if( typeof( T ) == typeof( byte[] ) ) {
            byte? value = BufferConvert.ReadByteOrNull( GenericTypeConverter.ToByteArray( input ) );
            if( value.HasValue == false )
                return false;
            result = value.Value;
            return true;
        }
        if( typeof( T ) == typeof( long ) )
            return TryConvertToByte( GenericTypeConverter.ToLong( input ), out result );
        if( typeof( T ) == typeof( long? ) )
            return TryConvertToByte( GenericTypeConverter.ToNullableLong( input ).GetValueOrDefault(), out result );
        if( typeof( T ) == typeof( char ) )
            return TryConvertToByte( GenericTypeConverter.ToChar( input ), out result );
        if( typeof( T ) == typeof( char? ) )
            return TryConvertToByte( GenericTypeConverter.ToNullableChar( input ).GetValueOrDefault(), out result );
        if( typeof( T ) == typeof( decimal ) )
            return TryConvertToByte( GenericTypeConverter.ToDecimal( input ), out result );
        if( typeof( T ) == typeof( decimal? ) )
            return TryConvertToByte( GenericTypeConverter.ToNullableDecimal( input ).GetValueOrDefault(), out result );
        if( typeof( T ) == typeof( ulong ) )
            return TryConvertToByte( GenericTypeConverter.ToULong( input ), out result );
        if( typeof( T ) == typeof( ulong? ) )
            return TryConvertToByte( GenericTypeConverter.ToNullableULong( input ).GetValueOrDefault(), out result );
        if( typeof( T ) == typeof( float ) )
            return TryConvertToByte( GenericTypeConverter.ToFloat( input ), out result );
        if( typeof( T ) == typeof( float? ) )
            return TryConvertToByte( GenericTypeConverter.ToNullableFloat( input ).GetValueOrDefault(), out result );
        if( typeof( T ) == typeof( double ) )
            return TryConvertToByte( GenericTypeConverter.ToDouble( input ), out result );
        if( typeof( T ) == typeof( double? ) )
            return TryConvertToByte( GenericTypeConverter.ToNullableDouble( input ).GetValueOrDefault(), out result );
        if( TypeMeta<T>.IsEnum ) {
            if( EnumParser.TryGetValue( input, out int enumValue ) == false )
                return false;
            return TryConvertToByte( enumValue, out result );
        }
        if( typeof( T ).IsValueType == false )
            return TryToByte( (object)input, out result );
        return TryConvertToByteRest( input, out result );
    }

    /// <summary>
    /// 转换为字节
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToByte( object input, out byte result ) {
        result = default;
        if( input == null )
            return false;
        if( input is byte byteValue ) {
            result = byteValue;
            return true;
        }
        if( input is string text )
            return TryToByte( text, out result );
        if( input is int intValue )
            return TryConvertToByte( intValue, out result );
        if( input is System.Enum ) {
            if( EnumParser.TryGetValueFromInstance( input, out int enumValue ) == false )
                return false;
            return TryConvertToByte( enumValue, out result );
        }
        if( input is byte[] bytes ) {
            byte? value = BufferConvert.ReadByteOrNull( bytes );
            if( value.HasValue == false )
                return false;
            result = value.Value;
            return true;
        }
        if( input is long longValue )
            return TryConvertToByte( longValue, out result );
        if( input is double doubleValue )
            return TryConvertToByte( doubleValue, out result );
        if( input is decimal decimalValue )
            return TryConvertToByte( decimalValue, out result );
        if( input is bool boolValue ) {
            result = boolValue ? (byte)1 : (byte)0;
            return true;
        }
        if( input is char charValue )
            return TryConvertToByte( charValue, out result );
        if( input is sbyte sbyteValue )
            return TryConvertToByte( sbyteValue, out result );
        if( input is short shortValue )
            return TryConvertToByte( shortValue, out result );
        if( input is ushort ushortValue )
            return TryConvertToByte( ushortValue, out result );
        if( input is uint uintValue )
            return TryConvertToByte( uintValue, out result );
        if( input is ulong ulongValue )
            return TryConvertToByte( ulongValue, out result );
        if( input is float floatValue )
            return TryConvertToByte( floatValue, out result );
        return false;
    }

    /// <summary>
    /// 尝试将字符串转换为字节
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToByte( string input, out byte result ) {
        result = default;
        if( input == null )
            return false;
        return CharSpanParser.TryParse<byte>( input, out result );
    }

    /// <summary>
    /// 转换其余数值类型为8位无符号整数,失败返回false
    /// </summary>
    private static bool TryConvertToByteRest<T>( T input, out byte result ) {
        if ( typeof( T ) == typeof( bool? ) )
            return TryConvertToByte( GenericTypeConverter.ToNullableBool( input ).GetValueOrDefault(), out result );
        if ( typeof( T ) == typeof( bool ) )
            return TryConvertToByte( GenericTypeConverter.ToBool( input ), out result );
        if ( typeof( T ) == typeof( sbyte? ) )
            return TryConvertToByte( GenericTypeConverter.ToNullableSByte( input ).GetValueOrDefault(), out result );
        if ( typeof( T ) == typeof( sbyte ) )
            return TryConvertToByte( GenericTypeConverter.ToSByte( input ), out result );
        if ( typeof( T ) == typeof( short? ) )
            return TryConvertToByte( GenericTypeConverter.ToNullableShort( input ).GetValueOrDefault(), out result );
        if ( typeof( T ) == typeof( short ) )
            return TryConvertToByte( GenericTypeConverter.ToShort( input ), out result );
        if ( typeof( T ) == typeof( ushort? ) )
            return TryConvertToByte( GenericTypeConverter.ToNullableUShort( input ).GetValueOrDefault(), out result );
        if ( typeof( T ) == typeof( ushort ) )
            return TryConvertToByte( GenericTypeConverter.ToUShort( input ), out result );
        if ( typeof( T ) == typeof( uint? ) )
            return TryConvertToByte( GenericTypeConverter.ToNullableUInt( input ).GetValueOrDefault(), out result );
        if ( typeof( T ) == typeof( uint ) )
            return TryConvertToByte( GenericTypeConverter.ToUInt( input ), out result );
        result = default;
        return false;
    }

    /// <summary>
    /// 将char转换为byte,超出范围返回false
    /// </summary>
    private static bool TryConvertToByte( char value, out byte result ) {
        if ( value <= byte.MaxValue ) {
            result = (byte)value;
            return true;
        }
        result = default;
        return false;
    }

    /// <summary>
    /// 将bool转换为byte
    /// </summary>
    private static bool TryConvertToByte( bool value, out byte result ) {
        result = value ? (byte)1 : (byte)0;
        return true;
    }

    /// <summary>
    /// 将sbyte转换为byte,负值返回false
    /// </summary>
    private static bool TryConvertToByte( sbyte value, out byte result ) {
        if ( value >= 0 ) {
            result = (byte)value;
            return true;
        }
        result = default;
        return false;
    }

    /// <summary>
    /// 将short转换为byte,超出范围返回false
    /// </summary>
    private static bool TryConvertToByte( short value, out byte result ) {
        if ( value >= 0 && value <= byte.MaxValue ) {
            result = (byte)value;
            return true;
        }
        result = default;
        return false;
    }

    /// <summary>
    /// 将ushort转换为byte,超出范围返回false
    /// </summary>
    private static bool TryConvertToByte( ushort value, out byte result ) {
        if ( value <= byte.MaxValue ) {
            result = (byte)value;
            return true;
        }
        result = default;
        return false;
    }

    /// <summary>
    /// 将int转换为byte,超出范围返回false
    /// </summary>
    private static bool TryConvertToByte( int value, out byte result ) {
        if ( value >= 0 && value <= byte.MaxValue ) {
            result = (byte)value;
            return true;
        }
        result = default;
        return false;
    }

    /// <summary>
    /// 将uint转换为byte,超出范围返回false
    /// </summary>
    private static bool TryConvertToByte( uint value, out byte result ) {
        if ( value <= byte.MaxValue ) {
            result = (byte)value;
            return true;
        }
        result = default;
        return false;
    }

    /// <summary>
    /// 将long转换为byte,超出范围返回false
    /// </summary>
    private static bool TryConvertToByte( long value, out byte result ) {
        if ( value >= 0 && value <= byte.MaxValue ) {
            result = (byte)value;
            return true;
        }
        result = default;
        return false;
    }

    /// <summary>
    /// 将ulong转换为byte,超出范围返回false
    /// </summary>
    private static bool TryConvertToByte( ulong value, out byte result ) {
        if ( value <= byte.MaxValue ) {
            result = (byte)value;
            return true;
        }
        result = default;
        return false;
    }

    /// <summary>
    /// 将float转换为byte,截断小数并检查范围
    /// </summary>
    private static bool TryConvertToByte( float value, out byte result ) {
        if ( value > -1f && value < byte.MaxValue + 1f ) {
            result = (byte)value;
            return true;
        }
        result = default;
        return false;
    }

    /// <summary>
    /// 将double转换为byte,截断小数并检查范围
    /// </summary>
    private static bool TryConvertToByte( double value, out byte result ) {
        if ( value > -1d && value < byte.MaxValue + 1d ) {
            result = (byte)value;
            return true;
        }
        result = default;
        return false;
    }

    /// <summary>
    /// 将decimal转换为byte,截断小数并检查范围
    /// </summary>
    private static bool TryConvertToByte( decimal value, out byte result ) {
        if ( value > -1m && value < byte.MaxValue + 1m ) {
            result = (byte)value;
            return true;
        }
        result = default;
        return false;
    }

    #endregion

    #region TryToSByte

    /// <summary>
    /// 转换为有符号字节
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    [EnumParse]
    public static bool TryToSByte<T>( T input, out sbyte result ) {
        result = default;
        if( default( T ) is null && input is null )
            return false;
        if( typeof( T ) == typeof( sbyte ) )
            return TryAssignValue( (sbyte?)(GenericTypeConverter.ToSByte( input )), out result );
        if( typeof( T ) == typeof( sbyte? ) )
            return TryAssignValue( (sbyte?)(GenericTypeConverter.ToNullableSByte( input )), out result );
        if( typeof( T ) == typeof( int ) ) {
            int value = GenericTypeConverter.ToInt( input );
            return TryAssignValue( (sbyte?)(ConvertToSByte( value )), out result );
        }
        if( typeof( T ) == typeof( int? ) ) {
            int value = GenericTypeConverter.ToNullableInt( input ).GetValueOrDefault();
            return TryAssignValue( (sbyte?)(ConvertToSByte( value )), out result );
        }
        if( typeof( T ) == typeof( string ) ) {
            string value = GenericTypeConverter.ToString( input );
            return TryAssignValue( (sbyte?)(ParseOrDefault<sbyte?>( value )), out result );
        }
        if( typeof( T ) == typeof( char ) ) {
            char value = GenericTypeConverter.ToChar( input );
            return TryAssignValue( (sbyte?)(ConvertToSByte( value )), out result );
        }
        if( typeof( T ) == typeof( char? ) ) {
            char value = GenericTypeConverter.ToNullableChar( input ).GetValueOrDefault();
            return TryAssignValue( (sbyte?)(ConvertToSByte( value )), out result );
        }
        if( TypeMeta<T>.IsEnum ) {
            if( EnumParser.TryGetValue( input, out int enumValue ) == false )
                return false;
            return TryAssignValue( ConvertToSByte( enumValue ), out result );
        }
        if( typeof( T ).IsValueType == false )
            return TryAssignValue( (sbyte?)(( TryToSByte( (object)input, out sbyte parsedValue14 ) ? (sbyte?)parsedValue14 : null )), out result );
        return TryAssignValue( (sbyte?)(ToSByteOrNullRest( input )), out result );
    }

    /// <summary>
    /// 转换为有符号字节
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToSByte( object input, out sbyte result ) {
        result = default;
        if( input == null )
            return false;
        Type type = input.GetType();
        if( type == typeof( sbyte ) )
            return TryAssignValue( (sbyte?)((sbyte)input), out result );
        if( type == typeof( string ) )
            return TryAssignValue( (sbyte?)(ParseOrDefault<sbyte?>( (string)input )), out result );
        if( type == typeof( int ) )
            return TryAssignValue( (sbyte?)(ConvertToSByte( (int)input )), out result );
        if( type.IsEnum ) {
            if( EnumParser.TryGetValue( type, input, out int enumValue ) == false )
                return false;
            return TryAssignValue( ConvertToSByte( enumValue ), out result );
        }
        return TryAssignValue( (sbyte?)(ToSByteOrNullFromObjectRest( type, input )), out result );
    }

    /// <summary>
    /// 尝试将字符串转换为有符号字节
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToSByte( string input, out sbyte result ) {
        result = default;
        if( input == null )
            return false;
        return TryAssignValue( (sbyte?)(CharSpanParser.TryParse<sbyte>( input, out sbyte parsed ) ? parsed : null), out result );
    }

    /// <summary>
    /// 转换为8位可空有符号整数
    /// </summary>
    private static sbyte? ToSByteOrNullRest<T>( T input ) {
        if ( typeof( T ) == typeof( bool? ) ) {
            bool value = GenericTypeConverter.ToNullableBool( input ).GetValueOrDefault();
            return ConvertToSByte( value );
        }
        if ( typeof( T ) == typeof( bool ) ) {
            bool value = GenericTypeConverter.ToBool( input );
            return ConvertToSByte( value );
        }
        if ( typeof( T ) == typeof( byte? ) ) {
            byte value = GenericTypeConverter.ToNullableByte( input ).GetValueOrDefault();
            return ConvertToSByte( value );
        }
        if ( typeof( T ) == typeof( byte ) ) {
            byte value = GenericTypeConverter.ToByte( input );
            return ConvertToSByte( value );
        }
        if ( typeof( T ) == typeof( short? ) ) {
            short value = GenericTypeConverter.ToNullableShort( input ).GetValueOrDefault();
            return ConvertToSByte( value );
        }
        if ( typeof( T ) == typeof( short ) ) {
            short value = GenericTypeConverter.ToShort( input );
            return ConvertToSByte( value );
        }
        if ( typeof( T ) == typeof( ushort? ) ) {
            ushort value = GenericTypeConverter.ToNullableUShort( input ).GetValueOrDefault();
            return ConvertToSByte( value );
        }
        if ( typeof( T ) == typeof( ushort ) ) {
            ushort value = GenericTypeConverter.ToUShort( input );
            return ConvertToSByte( value );
        }
        if ( typeof( T ) == typeof( uint? ) ) {
            uint value = GenericTypeConverter.ToNullableUInt( input ).GetValueOrDefault();
            return ConvertToSByte( value );
        }
        if ( typeof( T ) == typeof( uint ) ) {
            uint value = GenericTypeConverter.ToUInt( input );
            return ConvertToSByte( value );
        }
        if ( typeof( T ) == typeof( long? ) ) {
            long value = GenericTypeConverter.ToNullableLong( input ).GetValueOrDefault();
            return ConvertToSByte( value );
        }
        if ( typeof( T ) == typeof( long ) ) {
            long value = GenericTypeConverter.ToLong( input );
            return ConvertToSByte( value );
        }
        if ( typeof( T ) == typeof( ulong? ) ) {
            ulong value = GenericTypeConverter.ToNullableULong( input ).GetValueOrDefault();
            return ConvertToSByte( value );
        }
        if ( typeof( T ) == typeof( ulong ) ) {
            ulong value = GenericTypeConverter.ToULong( input );
            return ConvertToSByte( value );
        }
        if ( typeof( T ) == typeof( float? ) ) {
            float value = GenericTypeConverter.ToNullableFloat( input ).GetValueOrDefault();
            return ConvertToSByte( value );
        }
        if ( typeof( T ) == typeof( float ) ) {
            float value = GenericTypeConverter.ToFloat( input );
            return ConvertToSByte( value );
        }
        if ( typeof( T ) == typeof( double? ) ) {
            double value = GenericTypeConverter.ToNullableDouble( input ).GetValueOrDefault();
            return ConvertToSByte( value );
        }
        if ( typeof( T ) == typeof( double ) ) {
            double value = GenericTypeConverter.ToDouble( input );
            return ConvertToSByte( value );
        }
        if ( typeof( T ) == typeof( decimal? ) ) {
            decimal value = GenericTypeConverter.ToNullableDecimal( input ).GetValueOrDefault();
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

    #region TryToInt16

    /// <summary>
    /// 转换为 16 位有符号整数
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    [EnumParse]
    public static bool TryToInt16<T>( T input, out short result ) {
        result = default;
        if( default( T ) is null && input is null )
            return false;
        if( typeof( T ) == typeof( short ) )
            return TryAssignValue( (short?)(GenericTypeConverter.ToShort( input )), out result );
        if( typeof( T ) == typeof( short? ) )
            return TryAssignValue( (short?)(GenericTypeConverter.ToNullableShort( input )), out result );
        if( typeof( T ) == typeof( int ) ) {
            int value = GenericTypeConverter.ToInt( input );
            return TryAssignValue( (short?)(ConvertToShort( value )), out result );
        }
        if( typeof( T ) == typeof( int? ) ) {
            int value = GenericTypeConverter.ToNullableInt( input ).GetValueOrDefault();
            return TryAssignValue( (short?)(ConvertToShort( value )), out result );
        }
        if( typeof( T ) == typeof( string ) ) {
            string value = GenericTypeConverter.ToString( input );
            return TryAssignValue( (short?)(ParseOrDefault<short?>( value )), out result );
        }
        if( typeof( T ) == typeof( char ) ) {
            char value = GenericTypeConverter.ToChar( input );
            return TryAssignValue( (short?)(ConvertToShort( value )), out result );
        }
        if( typeof( T ) == typeof( char? ) ) {
            char value = GenericTypeConverter.ToNullableChar( input ).GetValueOrDefault();
            return TryAssignValue( (short?)(ConvertToShort( value )), out result );
        }
        if( TypeMeta<T>.IsEnum ) {
            if( EnumParser.TryGetValue( input, out int enumValue ) == false )
                return false;
            return TryAssignValue( ConvertToShort( enumValue ), out result );
        }
        if( typeof( T ).IsValueType == false )
            return TryAssignValue( (short?)(( TryToInt16( (object)input, out short parsedValue15 ) ? (short?)parsedValue15 : null )), out result );
        return TryAssignValue( (short?)(ToShortOrNullRest( input )), out result );
    }

    /// <summary>
    /// 转换为 16 位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToInt16( object input, out short result ) {
        result = default;
        if( input == null )
            return false;
        Type type = input.GetType();
        if( type == typeof( short ) )
            return TryAssignValue( (short?)((short)input), out result );
        if( type == typeof( string ) )
            return TryAssignValue( (short?)(ParseOrDefault<short?>( (string)input )), out result );
        if( type == typeof( int ) )
            return TryAssignValue( (short?)(ConvertToShort( (int)input )), out result );
        if( type.IsEnum ) {
            if( EnumParser.TryGetValue( type, input, out int enumValue ) == false )
                return false;
            return TryAssignValue( ConvertToShort( enumValue ), out result );
        }
        return TryAssignValue( (short?)(ToShortOrNullFromObjectRest( type, input )), out result );
    }

    /// <summary>
    /// 尝试将字符串转换为 16 位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToInt16( string input, out short result ) {
        result = default;
        if( input == null )
            return false;
        return TryAssignValue( (short?)(CharSpanParser.TryParse<short>( input, out short parsed ) ? parsed : null), out result );
    }

    /// <summary>
    /// 转换为可空16位有符号整数
    /// </summary>
    private static short? ToShortOrNullRest<T>( T input ) {
        if ( typeof( T ) == typeof( bool? ) ) {
            bool value = GenericTypeConverter.ToNullableBool( input ).GetValueOrDefault();
            return ConvertToShort( value );
        }
        if ( typeof( T ) == typeof( bool ) ) {
            bool value = GenericTypeConverter.ToBool( input );
            return ConvertToShort( value );
        }
        if ( typeof( T ) == typeof( byte? ) )
            return GenericTypeConverter.ToNullableByte( input ).GetValueOrDefault();
        if ( typeof( T ) == typeof( byte ) )
            return GenericTypeConverter.ToByte( input );
        if ( typeof( T ) == typeof( sbyte? ) )
            return GenericTypeConverter.ToNullableSByte( input ).GetValueOrDefault();
        if ( typeof( T ) == typeof( sbyte ) )
            return GenericTypeConverter.ToSByte( input );
        if ( typeof( T ) == typeof( ushort? ) ) {
            ushort value = GenericTypeConverter.ToNullableUShort( input ).GetValueOrDefault();
            return ConvertToShort( value );
        }
        if ( typeof( T ) == typeof( ushort ) ) {
            ushort value = GenericTypeConverter.ToUShort( input );
            return ConvertToShort( value );
        }
        if ( typeof( T ) == typeof( uint? ) ) {
            uint value = GenericTypeConverter.ToNullableUInt( input ).GetValueOrDefault();
            return ConvertToShort( value );
        }
        if ( typeof( T ) == typeof( uint ) ) {
            uint value = GenericTypeConverter.ToUInt( input );
            return ConvertToShort( value );
        }
        if ( typeof( T ) == typeof( long? ) ) {
            long value = GenericTypeConverter.ToNullableLong( input ).GetValueOrDefault();
            return ConvertToShort( value );
        }
        if ( typeof( T ) == typeof( long ) ) {
            long value = GenericTypeConverter.ToLong( input );
            return ConvertToShort( value );
        }
        if ( typeof( T ) == typeof( ulong? ) ) {
            ulong value = GenericTypeConverter.ToNullableULong( input ).GetValueOrDefault();
            return ConvertToShort( value );
        }
        if ( typeof( T ) == typeof( ulong ) ) {
            ulong value = GenericTypeConverter.ToULong( input );
            return ConvertToShort( value );
        }
        if ( typeof( T ) == typeof( float? ) ) {
            float value = GenericTypeConverter.ToNullableFloat( input ).GetValueOrDefault();
            return ConvertToShort( value );
        }
        if ( typeof( T ) == typeof( float ) ) {
            float value = GenericTypeConverter.ToFloat( input );
            return ConvertToShort( value );
        }
        if ( typeof( T ) == typeof( double? ) ) {
            double value = GenericTypeConverter.ToNullableDouble( input ).GetValueOrDefault();
            return ConvertToShort( value );
        }
        if ( typeof( T ) == typeof( double ) ) {
            double value = GenericTypeConverter.ToDouble( input );
            return ConvertToShort( value );
        }
        if ( typeof( T ) == typeof( decimal? ) ) {
            decimal value = GenericTypeConverter.ToNullableDecimal( input ).GetValueOrDefault();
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

    #region TryToUInt16

    /// <summary>
    /// 转换为 16 位无符号整数
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    [EnumParse]
    public static bool TryToUInt16<T>( T input, out ushort result ) {
        result = default;
        if( default( T ) is null && input is null )
            return false;
        if( typeof( T ) == typeof( ushort ) )
            return TryAssignValue( (ushort?)(GenericTypeConverter.ToUShort( input )), out result );
        if( typeof( T ) == typeof( ushort? ) )
            return TryAssignValue( (ushort?)(GenericTypeConverter.ToNullableUShort( input )), out result );
        if( typeof( T ) == typeof( int ) ) {
            int value = GenericTypeConverter.ToInt( input );
            return TryAssignValue( (ushort?)(ConvertToUShort( value )), out result );
        }
        if( typeof( T ) == typeof( int? ) ) {
            int value = GenericTypeConverter.ToNullableInt( input ).GetValueOrDefault();
            return TryAssignValue( (ushort?)(ConvertToUShort( value )), out result );
        }
        if( typeof( T ) == typeof( string ) ) {
            string value = GenericTypeConverter.ToString( input );
            return TryAssignValue( (ushort?)(ParseOrDefault<ushort?>( value )), out result );
        }
        if( typeof( T ) == typeof( char ) ) {
            char value = GenericTypeConverter.ToChar( input );
            return TryAssignValue( (ushort?)(ConvertToUShort( value )), out result );
        }
        if( typeof( T ) == typeof( char? ) ) {
            char value = GenericTypeConverter.ToNullableChar( input ).GetValueOrDefault();
            return TryAssignValue( (ushort?)(ConvertToUShort( value )), out result );
        }
        if( TypeMeta<T>.IsEnum ) {
            if( EnumParser.TryGetValue( input, out int enumValue ) == false )
                return false;
            return TryAssignValue( ConvertToUShort( enumValue ), out result );
        }
        if( typeof( T ).IsValueType == false )
            return TryAssignValue( (ushort?)(( TryToUInt16( (object)input, out ushort parsedValue16 ) ? (ushort?)parsedValue16 : null )), out result );
        return TryAssignValue( (ushort?)(ToUShortOrNullRest( input )), out result );
    }

    /// <summary>
    /// 转换为 16 位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToUInt16( object input, out ushort result ) {
        result = default;
        if( input == null )
            return false;
        Type type = input.GetType();
        if( type == typeof( ushort ) )
            return TryAssignValue( (ushort?)((ushort)input), out result );
        if( type == typeof( string ) )
            return TryAssignValue( (ushort?)(ParseOrDefault<ushort?>( (string)input )), out result );
        if( type == typeof( int ) )
            return TryAssignValue( (ushort?)(ConvertToUShort( (int)input )), out result );
        if( type.IsEnum ) {
            if( EnumParser.TryGetValue( type, input, out int enumValue ) == false )
                return false;
            return TryAssignValue( ConvertToUShort( enumValue ), out result );
        }
        return TryAssignValue( (ushort?)(ToUShortOrNullFromObjectRest( type, input )), out result );
    }

    /// <summary>
    /// 尝试将字符串转换为 16 位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToUInt16( string input, out ushort result ) {
        result = default;
        if( input == null )
            return false;
        return TryAssignValue( (ushort?)(CharSpanParser.TryParse<ushort>( input, out ushort parsed ) ? parsed : null), out result );
    }

    /// <summary>
    /// 转换为可空16位无符号整数
    /// </summary>
    private static ushort? ToUShortOrNullRest<T>( T input ) {
        if ( typeof( T ) == typeof( bool? ) ) {
            bool value = GenericTypeConverter.ToNullableBool( input ).GetValueOrDefault();
            return ConvertToUShort( value );
        }
        if ( typeof( T ) == typeof( bool ) ) {
            bool value = GenericTypeConverter.ToBool( input );
            return ConvertToUShort( value );
        }
        if ( typeof( T ) == typeof( byte? ) )
            return GenericTypeConverter.ToNullableByte( input ).GetValueOrDefault();
        if ( typeof( T ) == typeof( byte ) )
            return GenericTypeConverter.ToByte( input );
        if ( typeof( T ) == typeof( sbyte? ) ) {
            sbyte value = GenericTypeConverter.ToNullableSByte( input ).GetValueOrDefault();
            return ConvertToUShort( value );
        }
        if ( typeof( T ) == typeof( sbyte ) ) {
            sbyte value = GenericTypeConverter.ToSByte( input );
            return ConvertToUShort( value );
        }
        if ( typeof( T ) == typeof( short? ) ) {
            short value = GenericTypeConverter.ToNullableShort( input ).GetValueOrDefault();
            return ConvertToUShort( value );
        }
        if ( typeof( T ) == typeof( short ) ) {
            short value = GenericTypeConverter.ToShort( input );
            return ConvertToUShort( value );
        }
        if ( typeof( T ) == typeof( uint? ) ) {
            uint value = GenericTypeConverter.ToNullableUInt( input ).GetValueOrDefault();
            return ConvertToUShort( value );
        }
        if ( typeof( T ) == typeof( uint ) ) {
            uint value = GenericTypeConverter.ToUInt( input );
            return ConvertToUShort( value );
        }
        if ( typeof( T ) == typeof( long? ) ) {
            long value = GenericTypeConverter.ToNullableLong( input ).GetValueOrDefault();
            return ConvertToUShort( value );
        }
        if ( typeof( T ) == typeof( long ) ) {
            long value = GenericTypeConverter.ToLong( input );
            return ConvertToUShort( value );
        }
        if ( typeof( T ) == typeof( ulong? ) ) {
            ulong value = GenericTypeConverter.ToNullableULong( input ).GetValueOrDefault();
            return ConvertToUShort( value );
        }
        if ( typeof( T ) == typeof( ulong ) ) {
            ulong value = GenericTypeConverter.ToULong( input );
            return ConvertToUShort( value );
        }
        if ( typeof( T ) == typeof( float? ) ) {
            float value = GenericTypeConverter.ToNullableFloat( input ).GetValueOrDefault();
            return ConvertToUShort( value );
        }
        if ( typeof( T ) == typeof( float ) ) {
            float value = GenericTypeConverter.ToFloat( input );
            return ConvertToUShort( value );
        }
        if ( typeof( T ) == typeof( double? ) ) {
            double value = GenericTypeConverter.ToNullableDouble( input ).GetValueOrDefault();
            return ConvertToUShort( value );
        }
        if ( typeof( T ) == typeof( double ) ) {
            double value = GenericTypeConverter.ToDouble( input );
            return ConvertToUShort( value );
        }
        if ( typeof( T ) == typeof( decimal? ) ) {
            decimal value = GenericTypeConverter.ToNullableDecimal( input ).GetValueOrDefault();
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

    #region TryToUInt32

    /// <summary>
    /// 转换为 32 位无符号整数
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    [EnumParse]
    public static bool TryToUInt32<T>( T input, out uint result ) {
        result = default;
        if( default( T ) is null && input is null )
            return false;
        if( typeof( T ) == typeof( uint ) )
            return TryAssignValue( (uint?)(GenericTypeConverter.ToUInt( input )), out result );
        if( typeof( T ) == typeof( uint? ) )
            return TryAssignValue( (uint?)(GenericTypeConverter.ToNullableUInt( input )), out result );
        if( typeof( T ) == typeof( int ) ) {
            int value = GenericTypeConverter.ToInt( input );
            return TryAssignValue( (uint?)(ConvertToUInt( value )), out result );
        }
        if( typeof( T ) == typeof( int? ) ) {
            int value = GenericTypeConverter.ToNullableInt( input ).GetValueOrDefault();
            return TryAssignValue( (uint?)(ConvertToUInt( value )), out result );
        }
        if( typeof( T ) == typeof( string ) ) {
            string value = GenericTypeConverter.ToString( input );
            return TryAssignValue( (uint?)(ParseOrDefault<uint?>( value )), out result );
        }
        if( typeof( T ) == typeof( char ) ) {
            char value = GenericTypeConverter.ToChar( input );
            return TryAssignValue( (uint?)(ConvertToUInt( value )), out result );
        }
        if( typeof( T ) == typeof( char? ) ) {
            char value = GenericTypeConverter.ToNullableChar( input ).GetValueOrDefault();
            return TryAssignValue( (uint?)(ConvertToUInt( value )), out result );
        }
        if( TypeMeta<T>.IsEnum ) {
            ulong? value = EnumParser.GetULongValue( input );
            return TryAssignValue( (uint?)(value.HasValue ? ConvertToUInt( value.Value ) : null), out result );
        }
        if( typeof( T ).IsValueType == false )
            return TryAssignValue( (uint?)(( TryToUInt32( (object)input, out uint parsedValue17 ) ? (uint?)parsedValue17 : null )), out result );
        return TryAssignValue( (uint?)(ToUIntOrNullRest( input )), out result );
    }

    /// <summary>
    /// 转换为 32 位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToUInt32( object input, out uint result ) {
        result = default;
        if( input == null )
            return false;
        Type type = input.GetType();
        if( type == typeof( uint ) )
            return TryAssignValue( (uint?)((uint)input), out result );
        if( type == typeof( string ) )
            return TryAssignValue( (uint?)(ParseOrDefault<uint?>( (string)input )), out result );
        if( type == typeof( int ) )
            return TryAssignValue( (uint?)(ConvertToUInt( (int)input )), out result );
        if( type.IsEnum ) {
            ulong? enumVal = EnumParser.GetULongValueFromObject( input );
            return TryAssignValue( (uint?)(enumVal.HasValue ? ConvertToUInt( enumVal.Value ) : null), out result );
        }
        return TryAssignValue( (uint?)(ToUIntOrNullFromObjectRest( type, input )), out result );
    }

    /// <summary>
    /// 尝试将字符串转换为 32 位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToUInt32( string input, out uint result ) {
        result = default;
        if( input == null )
            return false;
        return TryAssignValue( (uint?)(CharSpanParser.TryParse<uint>( input, out uint parsed ) ? parsed : null), out result );
    }

    /// <summary>
    /// 转换为可空32位无符号整数
    /// </summary>
    private static uint? ToUIntOrNullRest<T>( T input ) {
        if ( typeof( T ) == typeof( bool? ) ) {
            bool value = GenericTypeConverter.ToNullableBool( input ).GetValueOrDefault();
            return ConvertToUInt( value );
        }
        if ( typeof( T ) == typeof( bool ) ) {
            bool value = GenericTypeConverter.ToBool( input );
            return ConvertToUInt( value );
        }
        if ( typeof( T ) == typeof( byte? ) )
            return GenericTypeConverter.ToNullableByte( input ).GetValueOrDefault();
        if ( typeof( T ) == typeof( byte ) )
            return GenericTypeConverter.ToByte( input );
        if ( typeof( T ) == typeof( sbyte? ) ) {
            sbyte value = GenericTypeConverter.ToNullableSByte( input ).GetValueOrDefault();
            return ConvertToUInt( value );
        }
        if ( typeof( T ) == typeof( sbyte ) ) {
            sbyte value = GenericTypeConverter.ToSByte( input );
            return ConvertToUInt( value );
        }
        if ( typeof( T ) == typeof( short? ) ) {
            short value = GenericTypeConverter.ToNullableShort( input ).GetValueOrDefault();
            return ConvertToUInt( value );
        }
        if ( typeof( T ) == typeof( short ) ) {
            short value = GenericTypeConverter.ToShort( input );
            return ConvertToUInt( value );
        }
        if ( typeof( T ) == typeof( ushort? ) )
            return GenericTypeConverter.ToNullableUShort( input ).GetValueOrDefault();
        if ( typeof( T ) == typeof( ushort ) )
            return GenericTypeConverter.ToUShort( input );
        if ( typeof( T ) == typeof( long? ) ) {
            long value = GenericTypeConverter.ToNullableLong( input ).GetValueOrDefault();
            return ConvertToUInt( value );
        }
        if ( typeof( T ) == typeof( long ) ) {
            long value = GenericTypeConverter.ToLong( input );
            return ConvertToUInt( value );
        }
        if ( typeof( T ) == typeof( ulong? ) ) {
            ulong value = GenericTypeConverter.ToNullableULong( input ).GetValueOrDefault();
            return ConvertToUInt( value );
        }
        if ( typeof( T ) == typeof( ulong ) ) {
            ulong value = GenericTypeConverter.ToULong( input );
            return ConvertToUInt( value );
        }
        if ( typeof( T ) == typeof( float? ) ) {
            float value = GenericTypeConverter.ToNullableFloat( input ).GetValueOrDefault();
            return ConvertToUInt( value );
        }
        if ( typeof( T ) == typeof( float ) ) {
            float value = GenericTypeConverter.ToFloat( input );
            return ConvertToUInt( value );
        }
        if ( typeof( T ) == typeof( double? ) ) {
            double value = GenericTypeConverter.ToNullableDouble( input ).GetValueOrDefault();
            return ConvertToUInt( value );
        }
        if ( typeof( T ) == typeof( double ) ) {
            double value = GenericTypeConverter.ToDouble( input );
            return ConvertToUInt( value );
        }
        if ( typeof( T ) == typeof( decimal? ) ) {
            decimal value = GenericTypeConverter.ToNullableDecimal( input ).GetValueOrDefault();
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

    #region TryToInt64

    /// <summary>
    /// 转换为 64 位有符号整数
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    [EnumParse]
    public static bool TryToInt64<T>( T input, out long result ) {
        result = default;
        if( default( T ) is null && input is null )
            return false;
        if( typeof( T ) == typeof( long ) )
            return TryAssignValue( (long?)(GenericTypeConverter.ToLong( input )), out result );
        if( typeof( T ) == typeof( long? ) )
            return TryAssignValue( (long?)(GenericTypeConverter.ToNullableLong( input ).GetValueOrDefault()), out result );
        if( typeof( T ) == typeof( int ) )
            return TryAssignValue( (long?)(GenericTypeConverter.ToInt( input )), out result );
        if( typeof( T ) == typeof( int? ) )
            return TryAssignValue( (long?)(GenericTypeConverter.ToNullableInt( input ).GetValueOrDefault()), out result );
        if( typeof( T ) == typeof( string ) ) {
            string value = GenericTypeConverter.ToString( input );
            return TryAssignValue( (long?)(ParseOrDefault<long?>( value )), out result );
        }
        if( typeof( T ) == typeof( char ) ) {
            char value = GenericTypeConverter.ToChar( input );
            return TryAssignValue( (long?)(ConvertToLong( value )), out result );
        }
        if( typeof( T ) == typeof( char? ) ) {
            char value = GenericTypeConverter.ToNullableChar( input ).GetValueOrDefault();
            return TryAssignValue( (long?)(ConvertToLong( value )), out result );
        }
        if( TypeMeta<T>.IsEnum )
            return TryAssignValue( (long?)(EnumParser.GetLongValue( input )), out result );
        if( typeof( T ).IsValueType == false )
            return TryAssignValue( (long?)(( TryToInt64( (object)input, out long parsedValue18 ) ? (long?)parsedValue18 : null )), out result );
        return TryAssignValue( (long?)(ToLongOrNullRest( input )), out result );
    }

    /// <summary>
    /// 转换为 64 位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToInt64( object input, out long result ) {
        result = default;
        if( input == null )
            return false;
        Type type = input.GetType();
        if( type == typeof( long ) )
            return TryAssignValue( (long?)((long)input), out result );
        if( type == typeof( string ) )
            return TryAssignValue( (long?)(ParseOrDefault<long?>( (string)input )), out result );
        if( type == typeof( int ) )
            return TryAssignValue( (long?)((int)input), out result );
        if( type.IsEnum )
            return TryAssignValue( (long?)(EnumParser.GetLongValueFromObject( input )), out result );
        return TryAssignValue( (long?)(ToLongOrNullFromObjectRest( type, input )), out result );
    }

    /// <summary>
    /// 尝试将字符串转换为 64 位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToInt64( string input, out long result ) {
        result = default;
        if( input == null )
            return false;
        return TryAssignValue( (long?)(CharSpanParser.TryParse<long>( input, out long parsed ) ? parsed : null), out result );
    }

    /// <summary>
    /// 转换为可空64位有符号整数
    /// </summary>
    private static long? ToLongOrNullRest<T>( T input ) {
        if ( typeof( T ) == typeof( bool? ) ) {
            bool value = GenericTypeConverter.ToNullableBool( input ).GetValueOrDefault();
            return ConvertToLong( value );
        }
        if ( typeof( T ) == typeof( bool ) ) {
            bool value = GenericTypeConverter.ToBool( input );
            return ConvertToLong( value );
        }
        if ( typeof( T ) == typeof( byte? ) )
            return GenericTypeConverter.ToNullableByte( input ).GetValueOrDefault();
        if ( typeof( T ) == typeof( byte ) )
            return GenericTypeConverter.ToByte( input );
        if ( typeof( T ) == typeof( sbyte? ) )
            return GenericTypeConverter.ToNullableSByte( input ).GetValueOrDefault();
        if ( typeof( T ) == typeof( sbyte ) )
            return GenericTypeConverter.ToSByte( input );
        if ( typeof( T ) == typeof( short? ) )
            return GenericTypeConverter.ToNullableShort( input ).GetValueOrDefault();
        if ( typeof( T ) == typeof( short ) )
            return GenericTypeConverter.ToShort( input );
        if ( typeof( T ) == typeof( ushort? ) )
            return GenericTypeConverter.ToNullableUShort( input ).GetValueOrDefault();
        if ( typeof( T ) == typeof( ushort ) )
            return GenericTypeConverter.ToUShort( input );
        if ( typeof( T ) == typeof( uint? ) )
            return GenericTypeConverter.ToNullableUInt( input ).GetValueOrDefault();
        if ( typeof( T ) == typeof( uint ) )
            return GenericTypeConverter.ToUInt( input );
        if ( typeof( T ) == typeof( ulong? ) ) {
            ulong value = GenericTypeConverter.ToNullableULong( input ).GetValueOrDefault();
            return ConvertToLong( value );
        }
        if ( typeof( T ) == typeof( ulong ) ) {
            ulong value = GenericTypeConverter.ToULong( input );
            return ConvertToLong( value );
        }
        if ( typeof( T ) == typeof( float? ) ) {
            float value = GenericTypeConverter.ToNullableFloat( input ).GetValueOrDefault();
            return ConvertToLong( value );
        }
        if ( typeof( T ) == typeof( float ) ) {
            float value = GenericTypeConverter.ToFloat( input );
            return ConvertToLong( value );
        }
        if ( typeof( T ) == typeof( double? ) ) {
            double value = GenericTypeConverter.ToNullableDouble( input ).GetValueOrDefault();
            return ConvertToLong( value );
        }
        if ( typeof( T ) == typeof( double ) ) {
            double value = GenericTypeConverter.ToDouble( input );
            return ConvertToLong( value );
        }
        if ( typeof( T ) == typeof( decimal? ) ) {
            decimal value = GenericTypeConverter.ToNullableDecimal( input ).GetValueOrDefault();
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
        if ( trunc >= -9223372036854775808f && trunc < 9223372036854775808f )
            return (long)trunc;
        return null;
    }

    /// <summary>
    /// 将double转换为long?
    /// </summary>
    private static long? ConvertToLong( double value ) {
        double trunc = Math.Truncate( value );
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

    #region TryToUInt64

    /// <summary>
    /// 转换为 64 位无符号整数
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    [EnumParse]
    public static bool TryToUInt64<T>( T input, out ulong result ) {
        result = default;
        if( default( T ) is null && input is null )
            return false;
        if( typeof( T ) == typeof( ulong ) )
            return TryAssignValue( (ulong?)(GenericTypeConverter.ToULong( input )), out result );
        if( typeof( T ) == typeof( ulong? ) )
            return TryAssignValue( (ulong?)(GenericTypeConverter.ToNullableULong( input ).GetValueOrDefault()), out result );
        if( typeof( T ) == typeof( int ) ) {
            int value = GenericTypeConverter.ToInt( input );
            return TryAssignValue( (ulong?)(ConvertToULong( value )), out result );
        }
        if( typeof( T ) == typeof( int? ) ) {
            int value = GenericTypeConverter.ToNullableInt( input ).GetValueOrDefault();
            return TryAssignValue( (ulong?)(ConvertToULong( value )), out result );
        }
        if( typeof( T ) == typeof( string ) ) {
            string value = GenericTypeConverter.ToString( input );
            return TryAssignValue( (ulong?)(ParseOrDefault<ulong?>( value )), out result );
        }
        if( typeof( T ) == typeof( char ) ) {
            char value = GenericTypeConverter.ToChar( input );
            return TryAssignValue( (ulong?)(ConvertToULong( value )), out result );
        }
        if( typeof( T ) == typeof( char? ) ) {
            char value = GenericTypeConverter.ToNullableChar( input ).GetValueOrDefault();
            return TryAssignValue( (ulong?)(ConvertToULong( value )), out result );
        }
        if( TypeMeta<T>.IsEnum )
            return TryAssignValue( (ulong?)(EnumParser.GetULongValue( input )), out result );
        if( typeof( T ).IsValueType == false )
            return TryAssignValue( (ulong?)(( TryToUInt64( (object)input, out ulong parsedValue19 ) ? (ulong?)parsedValue19 : null )), out result );
        return TryAssignValue( (ulong?)(ToULongOrNullRest( input )), out result );
    }

    /// <summary>
    /// 转换为 64 位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToUInt64( object input, out ulong result ) {
        result = default;
        if( input == null )
            return false;
        Type type = input.GetType();
        if( type == typeof( ulong ) )
            return TryAssignValue( (ulong?)((ulong)input), out result );
        if( type == typeof( string ) )
            return TryAssignValue( (ulong?)(ParseOrDefault<ulong?>( (string)input )), out result );
        if( type == typeof( int ) )
            return TryAssignValue( (ulong?)(ConvertToULong( (int)input )), out result );
        if( type.IsEnum )
            return TryAssignValue( (ulong?)(EnumParser.GetULongValueFromObject( input )), out result );
        return TryAssignValue( (ulong?)(ToULongOrNullFromObjectRest( type, input )), out result );
    }

    /// <summary>
    /// 尝试将字符串转换为 64 位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToUInt64( string input, out ulong result ) {
        result = default;
        if( input == null )
            return false;
        return TryAssignValue( (ulong?)(CharSpanParser.TryParse<ulong>( input, out ulong parsed ) ? parsed : null), out result );
    }

    /// <summary>
    /// 转换为可空64位无符号整数
    /// </summary>
    private static ulong? ToULongOrNullRest<T>( T input ) {
        if ( typeof( T ) == typeof( bool? ) ) {
            bool value = GenericTypeConverter.ToNullableBool( input ).GetValueOrDefault();
            return ConvertToULong( value );
        }
        if ( typeof( T ) == typeof( bool ) ) {
            bool value = GenericTypeConverter.ToBool( input );
            return ConvertToULong( value );
        }
        if ( typeof( T ) == typeof( byte? ) )
            return GenericTypeConverter.ToNullableByte( input ).GetValueOrDefault();
        if ( typeof( T ) == typeof( byte ) )
            return GenericTypeConverter.ToByte( input );
        if ( typeof( T ) == typeof( sbyte? ) ) {
            sbyte value = GenericTypeConverter.ToNullableSByte( input ).GetValueOrDefault();
            return ConvertToULong( value );
        }
        if ( typeof( T ) == typeof( sbyte ) ) {
            sbyte value = GenericTypeConverter.ToSByte( input );
            return ConvertToULong( value );
        }
        if ( typeof( T ) == typeof( short? ) ) {
            short value = GenericTypeConverter.ToNullableShort( input ).GetValueOrDefault();
            return ConvertToULong( value );
        }
        if ( typeof( T ) == typeof( short ) ) {
            short value = GenericTypeConverter.ToShort( input );
            return ConvertToULong( value );
        }
        if ( typeof( T ) == typeof( ushort? ) )
            return GenericTypeConverter.ToNullableUShort( input ).GetValueOrDefault();
        if ( typeof( T ) == typeof( ushort ) )
            return GenericTypeConverter.ToUShort( input );
        if ( typeof( T ) == typeof( uint? ) )
            return GenericTypeConverter.ToNullableUInt( input ).GetValueOrDefault();
        if ( typeof( T ) == typeof( uint ) )
            return GenericTypeConverter.ToUInt( input );
        if ( typeof( T ) == typeof( long? ) ) {
            long value = GenericTypeConverter.ToNullableLong( input ).GetValueOrDefault();
            return ConvertToULong( value );
        }
        if ( typeof( T ) == typeof( long ) ) {
            long value = GenericTypeConverter.ToLong( input );
            return ConvertToULong( value );
        }
        if ( typeof( T ) == typeof( float? ) ) {
            float value = GenericTypeConverter.ToNullableFloat( input ).GetValueOrDefault();
            return ConvertToULong( value );
        }
        if ( typeof( T ) == typeof( float ) ) {
            float value = GenericTypeConverter.ToFloat( input );
            return ConvertToULong( value );
        }
        if ( typeof( T ) == typeof( double? ) ) {
            double value = GenericTypeConverter.ToNullableDouble( input ).GetValueOrDefault();
            return ConvertToULong( value );
        }
        if ( typeof( T ) == typeof( double ) ) {
            double value = GenericTypeConverter.ToDouble( input );
            return ConvertToULong( value );
        }
        if ( typeof( T ) == typeof( decimal? ) ) {
            decimal value = GenericTypeConverter.ToNullableDecimal( input ).GetValueOrDefault();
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

    #region TryToSingle

    /// <summary>
    /// 转换为单精度浮点数
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    [EnumParse]
    public static bool TryToSingle<T>( T input, out float result ) {
        return TryToSingle( input, null, out result );
    }

    /// <summary>
    /// 转换为单精度浮点数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToSingle( object input, out float result ) {
        result = default;
        if( input == null )
            return false;
        Type type = input.GetType();
        if( type == typeof( float ) ) {
            float value = (float)input;
            if( float.IsNaN( value ) || float.IsInfinity( value ) )
                return false;
            result = value;
            return true;
        }
        if( type == typeof( string ) )
            return TryToSingle( (string)input, out result );
        if( type == typeof( double ) ) {
            float? value = ConvertToFloat( (double)input );
            if( value.HasValue == false )
                return false;
            result = value.Value;
            return true;
        }
        if( type == typeof( int ) ) {
            result = (int)input;
            return true;
        }
        if( type == typeof( long ) ) {
            result = (long)input;
            return true;
        }
        if( type == typeof( decimal ) ) {
            result = (float)(decimal)input;
            return true;
        }
        if( type.IsEnum ) {
            Int128? value = EnumParser.GetNumericValueFromObject( input );
            if( value.HasValue == false )
                return false;
            float converted = (float)value.Value;
            if( float.IsNaN( converted ) || float.IsInfinity( converted ) )
                return false;
            result = converted;
            return true;
        }
        float? rest = ToFloatOrNullFromObjectRest( type, input );
        if( rest.HasValue == false )
            return false;
        float restValue = rest.Value;
        if( float.IsNaN( restValue ) || float.IsInfinity( restValue ) )
            return false;
        result = restValue;
        return true;
    }

    /// <summary>
    /// 尝试将字符串转换为单精度浮点数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToSingle( string input, out float result ) {
        return TryToSingle( input, null, out result );
    }

    /// <summary>
    /// 转换为可空32位单精度浮点数
    /// </summary>
    private static float? ToFloatOrNullRest<T>( T input ) {
        if ( typeof( T ) == typeof( bool? ) ) {
            bool value = GenericTypeConverter.ToNullableBool( input ).GetValueOrDefault();
            return ConvertToFloat( value );
        }
        if ( typeof( T ) == typeof( bool ) ) {
            bool value = GenericTypeConverter.ToBool( input );
            return ConvertToFloat( value );
        }
        if ( typeof( T ) == typeof( byte? ) )
            return GenericTypeConverter.ToNullableByte( input ).GetValueOrDefault();
        if ( typeof( T ) == typeof( byte ) )
            return GenericTypeConverter.ToByte( input );
        if ( typeof( T ) == typeof( sbyte? ) )
            return GenericTypeConverter.ToNullableSByte( input ).GetValueOrDefault();
        if ( typeof( T ) == typeof( sbyte ) )
            return GenericTypeConverter.ToSByte( input );
        if ( typeof( T ) == typeof( short? ) )
            return GenericTypeConverter.ToNullableShort( input ).GetValueOrDefault();
        if ( typeof( T ) == typeof( short ) )
            return GenericTypeConverter.ToShort( input );
        if ( typeof( T ) == typeof( ushort? ) )
            return GenericTypeConverter.ToNullableUShort( input ).GetValueOrDefault();
        if ( typeof( T ) == typeof( ushort ) )
            return GenericTypeConverter.ToUShort( input );
        if ( typeof( T ) == typeof( uint? ) )
            return GenericTypeConverter.ToNullableUInt( input ).GetValueOrDefault();
        if ( typeof( T ) == typeof( uint ) )
            return GenericTypeConverter.ToUInt( input );
        if ( typeof( T ) == typeof( long? ) )
            return GenericTypeConverter.ToNullableLong( input ).GetValueOrDefault();
        if ( typeof( T ) == typeof( long ) )
            return GenericTypeConverter.ToLong( input );
        if ( typeof( T ) == typeof( ulong? ) )
            return GenericTypeConverter.ToNullableULong( input ).GetValueOrDefault();
        if ( typeof( T ) == typeof( ulong ) )
            return GenericTypeConverter.ToULong( input );
        if ( typeof( T ) == typeof( decimal? ) ) {
            decimal value = GenericTypeConverter.ToNullableDecimal( input ).GetValueOrDefault();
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

    /// <summary>
    /// 尝试转换输入并按指定小数位四舍五入
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="digits">保留的小数位数,值为 null 时保持原值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToSingle<T>( T input, int? digits, out float result ) {
        result = default;
        if( default( T ) is null && input is null )
            return false;
        float? value;
        if( typeof( T ) == typeof( float ) ) {
            value = GenericTypeConverter.ToFloat( input );
        } else if( typeof( T ) == typeof( float? ) ) {
            value = GenericTypeConverter.ToNullableFloat( input );
        } else if( typeof( T ) == typeof( string ) ) {
            string text = GenericTypeConverter.ToString( input );
            value = ParseOrDefault<float?>( text );
        } else if( typeof( T ) == typeof( double ) ) {
            double number = GenericTypeConverter.ToDouble( input );
            value = ConvertToFloat( number );
        } else if( typeof( T ) == typeof( double? ) ) {
            double number = GenericTypeConverter.ToNullableDouble( input ).GetValueOrDefault();
            value = ConvertToFloat( number );
        } else if( typeof( T ) == typeof( int ) ) {
            value = GenericTypeConverter.ToInt( input );
        } else if( typeof( T ) == typeof( int? ) ) {
            value = GenericTypeConverter.ToNullableInt( input ).GetValueOrDefault();
        } else if( typeof( T ) == typeof( char ) ) {
            value = ConvertToFloat( GenericTypeConverter.ToChar( input ) );
        } else if( typeof( T ) == typeof( char? ) ) {
            value = ConvertToFloat( GenericTypeConverter.ToNullableChar( input ).GetValueOrDefault() );
        } else if( TypeMeta<T>.IsEnum ) {
            var underlyingValue = EnumParser.GetNumericValue( input );
            value = underlyingValue.HasValue ? (float)underlyingValue.Value : null;
        } else if( typeof( T ).IsValueType == false ) {
            value = ( TryToSingle( (object)input, null, out float parsedValue20 ) ? (float?)parsedValue20 : null );
        } else {
            value = ToFloatOrNullRest( input );
        }
        return TryAssignValue( (float?)(Rounding( value, digits )), out result );
    }

    /// <summary>
    /// 尝试转换输入并按指定小数位四舍五入
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="digits">保留的小数位数,值为 null 时保持原值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToSingle( object input, int? digits, out float result ) {
        result = default;
        if( input == null )
            return false;
        Type type = input.GetType();
        float? value = null;
        if( type == typeof( float ) )
            value = (float)input;
        else if( type == typeof( string ) )
            value = ParseOrDefault<float?>( (string)input );
        else if( type == typeof( double ) )
            value = ConvertToFloat( (double)input );
        else if( type == typeof( int ) )
            value = (int)input;
        else if( type.IsEnum ) {
            Int128? underlyingValue = EnumParser.GetNumericValueFromObject( input );
            value = underlyingValue.HasValue ? (float)underlyingValue.Value : null;
        }
        else {
            value = ToFloatOrNullFromObjectRest( type, input );
        }
        return TryAssignValue( (float?)(Rounding( value, digits )), out result );
    }

    /// <summary>
    /// 尝试转换输入并按指定小数位四舍五入
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="digits">保留的小数位数,值为 null 时保持原值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToSingle( string input, int? digits, out float result ) {
        result = default;
        if( input == null )
            return false;
        return TryAssignValue( (float?)(Rounding( ParseOrDefault<float?>( input ), digits )), out result );
    }

    /// <summary>
    /// 尝试转换输入并按指定小数位四舍五入
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="digits">保留的小数位数,值为 null 时保持原值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToSingle( ReadOnlySpan<char> input, int? digits, out float result ) {
        result = default;
        float? parsedValue = ParseOrDefault<float?>( input );
        return TryAssignValue( (float?)(Rounding( parsedValue, digits )), out result );
    }

    /// <summary>
    /// 尝试转换输入并按指定小数位四舍五入
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序</param>
    /// <param name="digits">保留的小数位数,值为 null 时保持原值</param>
    /// <param name="result">转换结果</param>
    internal static bool TryToSingle( ReadOnlySpan<byte> input, bool isLittleEndian, int? digits, out float result ) {
        result = default;
        float? parsedValue = BufferConvert.ReadSingleOrNull( input, isLittleEndian );
        return TryAssignValue( (float?)(Rounding( parsedValue, digits )), out result );
    }

    #endregion

    #region TryToDouble

    /// <summary>
    /// 转换为双精度浮点数
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    [EnumParse]
    public static bool TryToDouble<T>( T input, out double result ) {
        return TryToDouble( input, null, out result );
    }

    /// <summary>
    /// 转换为双精度浮点数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToDouble( object input, out double result ) {
        result = default;
        if( input == null )
            return false;
        Type type = input.GetType();
        if( type == typeof( double ) ) {
            double value = (double)input;
            if( double.IsNaN( value ) || double.IsInfinity( value ) )
                return false;
            result = value;
            return true;
        }
        if( type == typeof( string ) )
            return TryToDouble( (string)input, out result );
        if( type == typeof( int ) ) {
            result = (int)input;
            return true;
        }
        if( type == typeof( long ) ) {
            result = (long)input;
            return true;
        }
        if( type == typeof( float ) ) {
            float value = (float)input;
            if( float.IsNaN( value ) || float.IsInfinity( value ) )
                return false;
            result = value;
            return true;
        }
        if( type == typeof( decimal ) ) {
            result = (double)(decimal)input;
            return true;
        }
        if( type.IsEnum ) {
            Int128? value = EnumParser.GetNumericValueFromObject( input );
            if( value.HasValue == false )
                return false;
            double converted = (double)value.Value;
            if( double.IsNaN( converted ) || double.IsInfinity( converted ) )
                return false;
            result = converted;
            return true;
        }
        double? rest = ToDoubleOrNullFromObjectRest( type, input );
        if( rest.HasValue == false )
            return false;
        double restValue = rest.Value;
        if( double.IsNaN( restValue ) || double.IsInfinity( restValue ) )
            return false;
        result = restValue;
        return true;
    }

    /// <summary>
    /// 尝试将字符串转换为双精度浮点数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToDouble( string input, out double result ) {
        return TryToDouble( input, null, out result );
    }

    /// <summary>
    /// 转换为可空64位双精度浮点数
    /// </summary>
    private static double? ToDoubleOrNullRest<T>( T input ) {
        if ( typeof( T ) == typeof( bool? ) ) {
            bool value = GenericTypeConverter.ToNullableBool( input ).GetValueOrDefault();
            return ConvertToDouble( value );
        }
        if ( typeof( T ) == typeof( bool ) ) {
            bool value = GenericTypeConverter.ToBool( input );
            return ConvertToDouble( value );
        }
        if ( typeof( T ) == typeof( byte? ) )
            return GenericTypeConverter.ToNullableByte( input ).GetValueOrDefault();
        if ( typeof( T ) == typeof( byte ) )
            return GenericTypeConverter.ToByte( input );
        if ( typeof( T ) == typeof( sbyte? ) )
            return GenericTypeConverter.ToNullableSByte( input ).GetValueOrDefault();
        if ( typeof( T ) == typeof( sbyte ) )
            return GenericTypeConverter.ToSByte( input );
        if ( typeof( T ) == typeof( short? ) )
            return GenericTypeConverter.ToNullableShort( input ).GetValueOrDefault();
        if ( typeof( T ) == typeof( short ) )
            return GenericTypeConverter.ToShort( input );
        if ( typeof( T ) == typeof( ushort? ) )
            return GenericTypeConverter.ToNullableUShort( input ).GetValueOrDefault();
        if ( typeof( T ) == typeof( ushort ) )
            return GenericTypeConverter.ToUShort( input );
        if ( typeof( T ) == typeof( uint? ) )
            return GenericTypeConverter.ToNullableUInt( input ).GetValueOrDefault();
        if ( typeof( T ) == typeof( uint ) )
            return GenericTypeConverter.ToUInt( input );
        if ( typeof( T ) == typeof( long? ) )
            return GenericTypeConverter.ToNullableLong( input ).GetValueOrDefault();
        if ( typeof( T ) == typeof( long ) )
            return GenericTypeConverter.ToLong( input );
        if ( typeof( T ) == typeof( ulong? ) )
            return GenericTypeConverter.ToNullableULong( input ).GetValueOrDefault();
        if ( typeof( T ) == typeof( ulong ) )
            return GenericTypeConverter.ToULong( input );
        if ( typeof( T ) == typeof( float? ) ) {
            float value = GenericTypeConverter.ToNullableFloat( input ).GetValueOrDefault();
            return (double)value;
        }
        if ( typeof( T ) == typeof( float ) ) {
            float value = GenericTypeConverter.ToFloat( input );
            return (double)value;
        }
        if ( typeof( T ) == typeof( decimal? ) ) {
            decimal value = GenericTypeConverter.ToNullableDecimal( input ).GetValueOrDefault();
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

    /// <summary>
    /// 尝试转换输入并按指定小数位四舍五入
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="digits">保留的小数位数,值为 null 时保持原值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToDouble<T>( T input, int? digits, out double result ) {
        result = default;
        if( default( T ) is null && input is null )
            return false;
        double? value;
        if( typeof( T ) == typeof( double ) ) {
            value = GenericTypeConverter.ToDouble( input );
        } else if( typeof( T ) == typeof( double? ) ) {
            value = GenericTypeConverter.ToNullableDouble( input );
        } else if( typeof( T ) == typeof( string ) ) {
            string stringValue = GenericTypeConverter.ToString( input );
            value = ParseOrDefault<double?>( stringValue );
        } else if( typeof( T ) == typeof( int ) ) {
            value = GenericTypeConverter.ToInt( input );
        } else if( typeof( T ) == typeof( int? ) ) {
            value = GenericTypeConverter.ToNullableInt( input ).GetValueOrDefault();
        } else if( typeof( T ) == typeof( char ) ) {
            value = ConvertToDouble( GenericTypeConverter.ToChar( input ) );
        } else if( typeof( T ) == typeof( char? ) ) {
            value = ConvertToDouble( GenericTypeConverter.ToNullableChar( input ).GetValueOrDefault() );
        } else if( TypeMeta<T>.IsEnum ) {
            var underlyingValue = EnumParser.GetNumericValue( input );
            value = underlyingValue.HasValue ? (double)underlyingValue.Value : null;
        } else if( typeof( T ).IsValueType == false ) {
            value = ( TryToDouble( (object)input, null, out double parsedValue21 ) ? (double?)parsedValue21 : null );
        } else {
            value = ToDoubleOrNullRest( input );
        }
        return TryAssignValue( (double?)(Rounding( value, digits )), out result );
    }

    /// <summary>
    /// 尝试转换输入并按指定小数位四舍五入
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="digits">保留的小数位数,值为 null 时保持原值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToDouble( object input, int? digits, out double result ) {
        result = default;
        if( input == null )
            return false;
        Type type = input.GetType();
        double? value = null;
        if( type == typeof( double ) )
            value = (double)input;
        else if( type == typeof( string ) )
            value = ParseOrDefault<double?>( (string)input );
        else if( type == typeof( int ) )
            value = (int)input;
        else if( type == typeof( float ) )
            value = (float)input;
        else if( type.IsEnum ) {
            Int128? underlyingValue = EnumParser.GetNumericValueFromObject( input );
            value = underlyingValue.HasValue ? (double)underlyingValue.Value : null;
        }
        else {
            value = ToDoubleOrNullFromObjectRest( type, input );
        }
        return TryAssignValue( (double?)(Rounding( value, digits )), out result );
    }

    /// <summary>
    /// 尝试转换输入并按指定小数位四舍五入
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="digits">保留的小数位数,值为 null 时保持原值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToDouble( string input, int? digits, out double result ) {
        result = default;
        if( input == null )
            return false;
        return TryAssignValue( (double?)(Rounding( ParseOrDefault<double?>( input ), digits )), out result );
    }

    /// <summary>
    /// 尝试转换输入并按指定小数位四舍五入
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="digits">保留的小数位数,值为 null 时保持原值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToDouble( ReadOnlySpan<char> input, int? digits, out double result ) {
        result = default;
        double? parsedValue = ParseOrDefault<double?>( input );
        return TryAssignValue( (double?)(Rounding( parsedValue, digits )), out result );
    }

    /// <summary>
    /// 尝试转换输入并按指定小数位四舍五入
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序</param>
    /// <param name="digits">保留的小数位数,值为 null 时保持原值</param>
    /// <param name="result">转换结果</param>
    internal static bool TryToDouble( ReadOnlySpan<byte> input, bool isLittleEndian, int? digits, out double result ) {
        result = default;
        double? parsedValue = BufferConvert.ReadDoubleOrNull( input, isLittleEndian );
        return TryAssignValue( (double?)(Rounding( parsedValue, digits )), out result );
    }
    #endregion

    #region TryToDecimal

    /// <summary>
    /// 转换为十进制数
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    [EnumParse]
    public static bool TryToDecimal<T>( T input, out decimal result ) {
        return TryToDecimal( input, null, out result );
    }

    /// <summary>
    /// 转换为十进制数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToDecimal( object input, out decimal result ) {
        result = default;
        if( input == null )
            return false;
        Type type = input.GetType();
        if( type == typeof( decimal ) ) {
            result = (decimal)input;
            return true;
        }
        if( type == typeof( string ) )
            return TryToDecimal( (string)input, out result );
        if( type == typeof( int ) ) {
            result = (int)input;
            return true;
        }
        if( type == typeof( long ) ) {
            result = (long)input;
            return true;
        }
        if( type == typeof( float ) ) {
            decimal? value = ConvertToDecimal( (float)input );
            if( value.HasValue == false )
                return false;
            result = value.Value;
            return true;
        }
        if( type == typeof( double ) ) {
            decimal? value = ConvertToDecimal( (double)input );
            if( value.HasValue == false )
                return false;
            result = value.Value;
            return true;
        }
        if( type.IsEnum ) {
            Int128? value = EnumParser.GetNumericValueFromObject( input );
            if( value.HasValue == false )
                return false;
            result = (decimal)value.Value;
            return true;
        }
        decimal? rest = ToDecimalOrNullFromObjectRest( type, input );
        if( rest.HasValue == false )
            return false;
        result = rest.Value;
        return true;
    }

    /// <summary>
    /// 尝试将字符串转换为十进制数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToDecimal( string input, out decimal result ) {
        return TryToDecimal( input, null, out result );
    }

    /// <summary>
    /// 转换为可空128位高精度十进制浮点数
    /// </summary>
    private static decimal? ToDecimalOrNullRest<T>( T input ) {
        if ( typeof( T ) == typeof( bool? ) ) {
            bool value = GenericTypeConverter.ToNullableBool( input ).GetValueOrDefault();
            return ConvertToDecimal( value );
        }
        if ( typeof( T ) == typeof( bool ) ) {
            bool value = GenericTypeConverter.ToBool( input );
            return ConvertToDecimal( value );
        }
        if ( typeof( T ) == typeof( byte? ) )
            return GenericTypeConverter.ToNullableByte( input ).GetValueOrDefault();
        if ( typeof( T ) == typeof( byte ) )
            return GenericTypeConverter.ToByte( input );
        if ( typeof( T ) == typeof( sbyte? ) )
            return GenericTypeConverter.ToNullableSByte( input ).GetValueOrDefault();
        if ( typeof( T ) == typeof( sbyte ) )
            return GenericTypeConverter.ToSByte( input );
        if ( typeof( T ) == typeof( short? ) )
            return GenericTypeConverter.ToNullableShort( input ).GetValueOrDefault();
        if ( typeof( T ) == typeof( short ) )
            return GenericTypeConverter.ToShort( input );
        if ( typeof( T ) == typeof( ushort? ) )
            return GenericTypeConverter.ToNullableUShort( input ).GetValueOrDefault();
        if ( typeof( T ) == typeof( ushort ) )
            return GenericTypeConverter.ToUShort( input );
        if ( typeof( T ) == typeof( uint? ) )
            return GenericTypeConverter.ToNullableUInt( input ).GetValueOrDefault();
        if ( typeof( T ) == typeof( uint ) )
            return GenericTypeConverter.ToUInt( input );
        if ( typeof( T ) == typeof( long? ) )
            return GenericTypeConverter.ToNullableLong( input ).GetValueOrDefault();
        if ( typeof( T ) == typeof( long ) )
            return GenericTypeConverter.ToLong( input );
        if ( typeof( T ) == typeof( ulong? ) )
            return GenericTypeConverter.ToNullableULong( input ).GetValueOrDefault();
        if ( typeof( T ) == typeof( ulong ) )
            return GenericTypeConverter.ToULong( input );
        if ( typeof( T ) == typeof( float? ) ) {
            float value = GenericTypeConverter.ToNullableFloat( input ).GetValueOrDefault();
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
    /// 将float转换为decimal?
    /// </summary>
    private static decimal? ConvertToDecimal( float value ) {
        if ( float.IsNaN( value ) || float.IsInfinity( value ) )
            return null;
        if ( value > (float)decimal.MaxValue || value < (float)decimal.MinValue )
            return null;
        return (decimal)value;
    }

    /// <summary>
    /// 将double转换为decimal?
    /// </summary>
    private static decimal? ConvertToDecimal( double value ) {
        if ( double.IsNaN( value ) || double.IsInfinity( value ) )
            return null;
        if ( value > (double)decimal.MaxValue || value < (double)decimal.MinValue )
            return null;
        return (decimal)value;
    }

    /// <summary>
    /// 十进制数值四舍五入处理
    /// </summary>
    private static decimal Rounding( decimal value, int? digits ) {
        if ( digits.HasValue == false || digits.Value < 0 )
            return value;
        int scale = digits.Value > 28 ? 28 : digits.Value;
        return decimal.Round( value, scale, MidpointRounding.AwayFromZero );
    }

    /// <summary>
    /// 十进制数值四舍五入处理
    /// </summary>
    private static decimal? Rounding( decimal? value, int? digits ) {
        if ( value.HasValue == false || digits.HasValue == false || digits.Value < 0 )
            return value;
        int scale = digits.Value > 28 ? 28 : digits.Value;
        return decimal.Round( value.Value, scale, MidpointRounding.AwayFromZero );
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

    /// <summary>
    /// 尝试转换输入并按指定小数位四舍五入
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="digits">保留的小数位数,值为 null 时保持原值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToDecimal<T>( T input, int? digits, out decimal result ) {
        result = default;
        if( default( T ) is null && input is null )
            return false;
        decimal? value;
        if( typeof( T ) == typeof( decimal ) ) {
            value = GenericTypeConverter.ToDecimal( input );
        } else if( typeof( T ) == typeof( decimal? ) ) {
            value = GenericTypeConverter.ToNullableDecimal( input );
        } else if( typeof( T ) == typeof( double ) ) {
            double number = GenericTypeConverter.ToDouble( input );
            value = ConvertToDecimal( number );
        } else if( typeof( T ) == typeof( double? ) ) {
            double number = GenericTypeConverter.ToNullableDouble( input ).GetValueOrDefault();
            value = ConvertToDecimal( number );
        } else if( typeof( T ) == typeof( string ) ) {
            string text = GenericTypeConverter.ToString( input );
            value = ParseOrDefault<decimal?>( text );
        } else if( typeof( T ) == typeof( int ) ) {
            value = GenericTypeConverter.ToInt( input );
        } else if( typeof( T ) == typeof( int? ) ) {
            value = GenericTypeConverter.ToNullableInt( input ).GetValueOrDefault();
        } else if( typeof( T ) == typeof( char ) ) {
            value = ConvertToDecimal( GenericTypeConverter.ToChar( input ) );
        } else if( typeof( T ) == typeof( char? ) ) {
            value = ConvertToDecimal( GenericTypeConverter.ToNullableChar( input ).GetValueOrDefault() );
        } else if( TypeMeta<T>.IsEnum ) {
            var underlyingValue = EnumParser.GetNumericValue( input );
            value = underlyingValue.HasValue ? (decimal)underlyingValue.Value : null;
        } else if( typeof( T ).IsValueType == false ) {
            value = ( TryToDecimal( (object)input, null, out decimal parsedValue22 ) ? (decimal?)parsedValue22 : null );
        } else {
            value = ToDecimalOrNullRest( input );
        }
        return TryAssignValue( (decimal?)(Rounding( value, digits )), out result );
    }

    /// <summary>
    /// 尝试转换输入并按指定小数位四舍五入
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="digits">保留的小数位数,值为 null 时保持原值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToDecimal( object input, int? digits, out decimal result ) {
        result = default;
        if( input == null )
            return false;
        Type type = input.GetType();
        decimal? value = null;
        if( type == typeof( decimal ) )
            value = (decimal)input;
        else if( type == typeof( string ) )
            value = ParseOrDefault<decimal?>( (string)input );
        else if( type == typeof( int ) )
            value = (int)input;
        else if( type == typeof( float ) )
            value = ConvertToDecimal( (float)input );
        else if( type == typeof( double ) )
            value = ConvertToDecimal( (double)input );
        else if( type.IsEnum ) {
            Int128? underlyingValue = EnumParser.GetNumericValueFromObject( input );
            value = underlyingValue.HasValue ? (decimal)underlyingValue.Value : null;
        }
        else {
            value = ToDecimalOrNullFromObjectRest( type, input );
        }
        return TryAssignValue( (decimal?)(Rounding( value, digits )), out result );
    }

    /// <summary>
    /// 尝试转换输入并按指定小数位四舍五入
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="digits">保留的小数位数,值为 null 时保持原值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToDecimal( string input, int? digits, out decimal result ) {
        result = default;
        if( input == null )
            return false;
        return TryAssignValue( (decimal?)(CharSpanParser.TryParse<decimal>( input, out decimal value ) ? Rounding( value, digits ) : null), out result );
    }

    /// <summary>
    /// 尝试转换输入并按指定小数位四舍五入
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="digits">保留的小数位数,值为 null 时保持原值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToDecimal( ReadOnlySpan<char> input, int? digits, out decimal result ) {
        result = default;
        return TryAssignValue( (decimal?)(CharSpanParser.TryParse<decimal>( input, out decimal value ) ? Rounding( value, digits ) : null), out result );
    }

    /// <summary>
    /// 尝试转换输入并按指定小数位四舍五入
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序</param>
    /// <param name="digits">保留的小数位数,值为 null 时保持原值</param>
    /// <param name="result">转换结果</param>
    internal static bool TryToDecimal( ReadOnlySpan<byte> input, bool isLittleEndian, int? digits, out decimal result ) {
        result = default;
        decimal? parsedValue = BufferConvert.ReadDecimalOrNull( input, isLittleEndian );
        return TryAssignValue( (decimal?)(Rounding( parsedValue, digits )), out result );
    }
    #endregion

    #region TryToDateTime

    /// <summary>
    /// 转换为日期时间
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    [EnumParse]
    public static bool TryToDateTime<T>( T input, out DateTime result ) {
        result = default;
        if( default( T ) is null && input is null )
            return false;
        if( typeof( T ) == typeof( DateTime ) )
            return TryAssignValue( (DateTime?)(TimeConvert.Normalize( GenericTypeConverter.ToDateTime( input ) )), out result );
        if( typeof( T ) == typeof( DateTime? ) )
            return TryAssignValue( (DateTime?)(TimeConvert.Normalize( GenericTypeConverter.ToNullableDateTime( input ).GetValueOrDefault() )), out result );
        if( typeof( T ) == typeof( string ) ) {
            string value = GenericTypeConverter.ToString( input );
            return TryAssignValue( (DateTime?)(ParseOrDefault<DateTime?>( value )), out result );
        }
        if( typeof( T ) == typeof( long ) )
            return TryAssignValue( (DateTime?)(ConvertToDateTime( GenericTypeConverter.ToLong( input ) )), out result );
        if( typeof( T ) == typeof( long? ) )
            return TryAssignValue( (DateTime?)(ConvertToDateTime( GenericTypeConverter.ToNullableLong( input ).GetValueOrDefault() )), out result );
        if( typeof( T ) == typeof( int ) )
            return TryAssignValue( (DateTime?)(ConvertToDateTime( GenericTypeConverter.ToInt( input ) )), out result );
        if( typeof( T ) == typeof( int? ) )
            return TryAssignValue( (DateTime?)(ConvertToDateTime( GenericTypeConverter.ToNullableInt( input ).GetValueOrDefault() )), out result );
        if( typeof( T ) == typeof( uint ) )
            return TryAssignValue( (DateTime?)(ConvertToDateTime( GenericTypeConverter.ToUInt( input ) )), out result );
        if( typeof( T ) == typeof( uint? ) )
            return TryAssignValue( (DateTime?)(ConvertToDateTime( GenericTypeConverter.ToNullableUInt( input ).GetValueOrDefault() )), out result );
        if( typeof( T ) == typeof( char ) )
            return TryAssignValue( (DateTime?)(ConvertToDateTime( (long)GenericTypeConverter.ToChar( input ) )), out result );
        if( typeof( T ) == typeof( char? ) )
            return TryAssignValue( (DateTime?)(ConvertToDateTime( (long)GenericTypeConverter.ToNullableChar( input ).GetValueOrDefault() )), out result );
        if( typeof( T ) == typeof( DateTimeOffset ) || typeof( T ) == typeof( DateOnly )
            || typeof( T ) == typeof( DateTimeOffset? ) || typeof( T ) == typeof( DateOnly? ) )
            return TryAssignValue( (DateTime?)(( TryToDateTime( (object)input, out DateTime parsedValue23 ) ? (DateTime?)parsedValue23 : null )), out result );
        if( TypeMeta<T>.IsEnum ) {
            var value = EnumParser.GetLongValue( input );
            return TryAssignValue( (DateTime?)(value.HasValue ? ConvertToDateTime( value.Value ) : null), out result );
        }
        if( typeof( T ).IsValueType == false )
            return TryAssignValue( (DateTime?)(( TryToDateTime( (object)input, out DateTime parsedValue24 ) ? (DateTime?)parsedValue24 : null )), out result );
        return TryAssignValue( (DateTime?)(ToDateTimeOrNullRest( input )), out result );
    }

    /// <summary>
    /// 转换为日期时间
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToDateTime( object input, out DateTime result ) {
        result = default;
        if( input == null )
            return false;
        Type type = input.GetType();
        if( type == typeof( DateTime ) )
            return TryAssignValue( (DateTime?)(TimeConvert.Normalize( (DateTime)input )), out result );
        if( type == typeof( DateTimeOffset ) ) {
            DateTimeOffset offsetTime = (DateTimeOffset)input;
            DateTime dateTime = TimeConvert.IsUseUtc ? offsetTime.UtcDateTime : offsetTime.LocalDateTime;
            return TryAssignValue( (DateTime?)(dateTime), out result );
        }
        if( type == typeof( DateOnly ) )
            return TryAssignValue( (DateTime?)(TimeConvert.Normalize( ( (DateOnly)input ).ToDateTime( TimeOnly.MinValue ) )), out result );
        if( type == typeof( string ) )
            return TryAssignValue( (DateTime?)(ParseOrDefault<DateTime?>( (string)input )), out result );
        if( type == typeof( long ) )
            return TryAssignValue( (DateTime?)(ConvertToDateTime( (long)input )), out result );
        if( type == typeof( int ) )
            return TryAssignValue( (DateTime?)(ConvertToDateTime( (int)input )), out result );
        if( type == typeof( uint ) )
            return TryAssignValue( (DateTime?)(ConvertToDateTime( (uint)input )), out result );
        if( type.IsEnum ) {
            long? value = EnumParser.GetLongValueFromObject( input );
            return TryAssignValue( (DateTime?)(value.HasValue ? ConvertToDateTime( value.Value ) : null), out result );
        }
        return TryAssignValue( (DateTime?)(ToDateTimeOrNullFromObjectRest( type, input )), out result );
    }

    /// <summary>
    /// 尝试将字符串转换为日期时间
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToDateTime( string input, out DateTime result ) {
        result = default;
        if( input == null )
            return false;
        return TryAssignValue( (DateTime?)(CharSpanParser.TryParse<DateTime>( input, out DateTime parsed ) ? parsed : null), out result );
    }

    /// <summary>
    /// 转换为可空日期时间
    /// </summary>
    private static DateTime? ToDateTimeOrNullRest<T>( T input ) {
        if ( typeof( T ) == typeof( ulong ) )
            return ConvertToDateTime( GenericTypeConverter.ToULong( input ) );
        if ( typeof( T ) == typeof( ulong? ) )
            return ConvertToDateTime( GenericTypeConverter.ToNullableULong( input ).GetValueOrDefault() );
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
    private static DateTime? ToDateTimeOrNullFromObjectRest( Type type, object input ) {
        if ( type == typeof( char ) )
            return ConvertToDateTime( (long)(char)input );
        if ( type == typeof( ulong ) )
            return ConvertToDateTime( (ulong)input );
        if ( type == typeof( byte[] ) )
            return BufferConvert.ReadDateTimeOrNull( (byte[])input );
        return null;
    }

    #endregion

    #region TryToGuid

    /// <summary>
    /// 转换为Guid
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    [EnumParse]
    public static bool TryToGuid<T>( T input, out Guid result ) {
        result = default;
        if( default( T ) is null && input is null )
            return false;
        if( typeof( T ) == typeof( Guid ) )
            return TryAssignValue( (Guid?)(GenericTypeConverter.ToGuid( input )), out result );
        if( typeof( T ) == typeof( Guid? ) )
            return TryAssignValue( (Guid?)(GenericTypeConverter.ToNullableGuid( input )), out result );
        if( typeof( T ) == typeof( string ) ) {
            string value = GenericTypeConverter.ToString( input );
            return TryAssignValue( (Guid?)(CharSpanParser.TryParse<Guid>( value, out Guid parsedGuid ) ? (Guid?)parsedGuid : null), out result );
        }
        if( typeof( T ) == typeof( char ) ) {
            char value = GenericTypeConverter.ToChar( input );
            return TryAssignValue( (Guid?)(value == '\0' ? null : new Guid( value, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 )), out result );
        }
        if( typeof( T ) == typeof( char? ) ) {
            char value = GenericTypeConverter.ToNullableChar( input ).GetValueOrDefault();
            return TryAssignValue( (Guid?)(value == '\0' ? null : new Guid( value, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 )), out result );
        }
        if( TypeMeta<T>.IsEnum ) {
            var value = EnumParser.GetNumericValue( input );
            if( value.HasValue == false )
                return false;
            return TryAssignValue( (Guid?)(new Guid( unchecked( (uint)value.Value ), 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 )), out result );
        }
        if( typeof( T ).IsValueType == false )
            return TryAssignValue( (Guid?)(( TryToGuid( (object)input, out Guid parsedValue25 ) ? (Guid?)parsedValue25 : null )), out result );
        return false;
    }

    /// <summary>
    /// 转换为Guid
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToGuid( object input, out Guid result ) {
        result = default;
        if( input == null )
            return false;
        Type type = input.GetType();
        if( type == typeof( Guid ) ) {
            result = (Guid)input;
            return true;
        }
        if( type == typeof( string ) )
            return TryToGuid( (string)input, out result );
        if( type.IsEnum ) {
            Int128? value = EnumParser.GetNumericValueFromObject( input );
            if( value.HasValue == false )
                return false;
            result = new Guid( unchecked( (uint)value.Value ), 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 );
            return true;
        }
        Guid? rest = ToGuidOrNullFromObjectRest( type, input );
        if( rest.HasValue == false )
            return false;
        result = rest.Value;
        return true;
    }

    /// <summary>
    /// 尝试将字符串转换为Guid
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToGuid( string input, out Guid result ) {
        result = default;
        if( input == null )
            return false;
        return CharSpanParser.TryParse<Guid>( input, out result );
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

    #region TryToTimeSpan

    /// <summary>
    /// 转换为时间跨度
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    [EnumParse]
    public static bool TryToTimeSpan<T>( T input, out TimeSpan result ) {
        result = default;
        if( default( T ) is null && input is null )
            return false;
        if( typeof( T ) == typeof( string ) ) {
            return TryToTimeSpan( (string)(object)input, out result );
        }
        if( typeof( T ) == typeof( TimeSpan ) ) {
            result = GenericTypeConverter.ToTimeSpan( input );
            return true;
        }
        if( typeof( T ) == typeof( TimeSpan? ) ) {
            result = GenericTypeConverter.ToNullableTimeSpan( input ).GetValueOrDefault();
            return true;
        }
        if( typeof( T ) == typeof( long ) ) {
            result = new TimeSpan( GenericTypeConverter.ToLong( input ) );
            return true;
        }
        if( typeof( T ) == typeof( long? ) ) {
            result = new TimeSpan( GenericTypeConverter.ToNullableLong( input ).GetValueOrDefault() );
            return true;
        }
        if( typeof( T ) == typeof( int ) ) {
            result = new TimeSpan( GenericTypeConverter.ToInt( input ) );
            return true;
        }
        if( typeof( T ) == typeof( int? ) ) {
            result = new TimeSpan( GenericTypeConverter.ToNullableInt( input ).GetValueOrDefault() );
            return true;
        }
        if( typeof( T ) == typeof( byte[] ) ) {
            TimeSpan? value = BufferConvert.ReadTimeSpanOrNull( Unsafe.As<T, byte[]>( ref input ) );
            result = value.GetValueOrDefault();
            return value.HasValue;
        }
        return false;
    }

    /// <summary>
    /// 转换为时间跨度
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToTimeSpan( object input, out TimeSpan result ) {
        result = default;
        if( input == null )
            return false;
        if( input is TimeSpan timeSpan )
            return TryAssignValue( (TimeSpan?)(timeSpan), out result );
        if( input is string text )
            return TryAssignValue( (TimeSpan?)(TimeSpanParser.TryParse( text, out TimeSpan parsed ) ? parsed : null), out result );
        if( input is byte[] bytes )
            return TryAssignValue( (TimeSpan?)(BufferConvert.ReadTimeSpanOrNull( bytes )), out result );
        if( Validation.IsInteger( input ) ) {
            Int128? ticks = EnumParser.GetNumericValueFromObject( input );
            if( ticks.HasValue && ticks.Value >= long.MinValue && ticks.Value <= long.MaxValue )
                return TryAssignValue( (TimeSpan?)(new TimeSpan( (long)ticks.Value )), out result );
        }
        return false;
    }

    /// <summary>
    /// 尝试将字符串转换为时间跨度
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToTimeSpan( string input, out TimeSpan result ) {
        result = default;
        if( input == null )
            return false;
        return TryAssignValue( (TimeSpan?)(TimeSpanParser.TryParse( input, out TimeSpan parsedValue ) ? parsedValue : null), out result );
    }

    #endregion

    #region TryToDateTimeOffset

    /// <summary>
    /// 转换为带偏移时间
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    [EnumParse]
    public static bool TryToDateTimeOffset<T>( T input, out DateTimeOffset result ) {
        result = default;
        if( default( T ) is null && input is null )
            return false;
        if( typeof( T ) == typeof( string ) ) {
            return TryToDateTimeOffset( GenericTypeConverter.ToString( input ), out result );
        }
        if( typeof( T ) == typeof( DateTimeOffset ) ) {
            result = TimeConvert.Normalize( GenericTypeConverter.ToDateTimeOffset( input ) );
            return true;
        }
        if( typeof( T ) == typeof( DateTimeOffset? ) ) {
            result = TimeConvert.Normalize( GenericTypeConverter.ToNullableDateTimeOffset( input ).GetValueOrDefault() );
            return true;
        }
        if( typeof( T ) == typeof( DateTime ) ) {
            return TryCreateDateTimeOffset( GenericTypeConverter.ToDateTime( input ), out result );
        }
        if( typeof( T ) == typeof( DateTime? ) ) {
            return TryCreateDateTimeOffset( GenericTypeConverter.ToNullableDateTime( input ).GetValueOrDefault(), out result );
        }
        if( typeof( T ) == typeof( DateOnly ) ) {
            return TryCreateDateTimeOffset( GenericTypeConverter.ToDateOnly( input ).ToDateTime( TimeOnly.MinValue ), out result );
        }
        if( typeof( T ) == typeof( DateOnly? ) ) {
            return TryCreateDateTimeOffset( GenericTypeConverter.ToNullableDateOnly( input ).GetValueOrDefault().ToDateTime( TimeOnly.MinValue ), out result );
        }
        return false;
    }

    /// <summary>
    /// 转换为带偏移时间
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToDateTimeOffset( object input, out DateTimeOffset result ) {
        result = default;
        if( input == null )
            return false;
        if( input is DateTimeOffset offset )
            return TryAssignValue( (DateTimeOffset?)(TimeConvert.Normalize( offset )), out result );
        if( input is DateTime dateTime )
            return TryCreateDateTimeOffset( dateTime, out result );
        if( input is DateOnly dateOnly )
            return TryCreateDateTimeOffset( dateOnly.ToDateTime( TimeOnly.MinValue ), out result );
        if( input is string text )
            return TryAssignValue( (DateTimeOffset?)(ParseOrDefault<DateTimeOffset?>( text )), out result );
        return false;
    }

    /// <summary>
    /// 由日期时间创建带偏移时间,本地时区换算后超出可表示范围时返回失败
    /// </summary>
    private static bool TryCreateDateTimeOffset( DateTime dateTime, out DateTimeOffset result ) {
        result = default;
        bool unspecifiedIsUtc = dateTime.Kind == DateTimeKind.Unspecified && TimeConvert.UnspecifiedIsUtc;
        TimeSpan offset;
        if( dateTime.Kind == DateTimeKind.Utc || unspecifiedIsUtc ) {
            offset = TimeSpan.Zero;
        }
        else {
            offset = TimeZoneInfo.Local.GetUtcOffset( dateTime );
            long utcTicks = dateTime.Ticks - offset.Ticks;
            if( utcTicks < DateTime.MinValue.Ticks || utcTicks > DateTime.MaxValue.Ticks )
                return false;
        }
        result = TimeConvert.Normalize( new DateTimeOffset( dateTime.Ticks, offset ) );
        return true;
    }

    /// <summary>
    /// 尝试将字符串转换为带偏移时间
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToDateTimeOffset( string input, out DateTimeOffset result ) {
        result = default;
        if( input == null )
            return false;
        return TryAssignValue( (DateTimeOffset?)(CharSpanParser.TryParse<DateTimeOffset>( input, out DateTimeOffset parsedValue ) ? parsedValue : null), out result );
    }

    #endregion

    #region TryToDateOnly

    /// <summary>
    /// 转换为日期
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    [EnumParse]
    public static bool TryToDateOnly<T>( T input, out DateOnly result ) {
        result = default;
        if( default( T ) is null && input is null )
            return false;
        if( typeof( T ) == typeof( string ) ) {
            return TryToDateOnly( GenericTypeConverter.ToString( input ), out result );
        }
        if( typeof( T ) == typeof( DateOnly ) ) {
            result = GenericTypeConverter.ToDateOnly( input );
            return true;
        }
        if( typeof( T ) == typeof( DateOnly? ) ) {
            result = GenericTypeConverter.ToNullableDateOnly( input ).GetValueOrDefault();
            return true;
        }
        if( typeof( T ) == typeof( DateTime ) ) {
            result = DateOnly.FromDateTime( TimeConvert.Normalize( GenericTypeConverter.ToDateTime( input ) ) );
            return true;
        }
        if( typeof( T ) == typeof( DateTime? ) ) {
            result = DateOnly.FromDateTime( TimeConvert.Normalize( GenericTypeConverter.ToNullableDateTime( input ).GetValueOrDefault() ) );
            return true;
        }
        if( typeof( T ) == typeof( DateTimeOffset ) ) {
            result = DateOnly.FromDateTime( TimeConvert.Normalize( GenericTypeConverter.ToDateTimeOffset( input ) ).DateTime );
            return true;
        }
        if( typeof( T ) == typeof( DateTimeOffset? ) ) {
            result = DateOnly.FromDateTime( TimeConvert.Normalize( GenericTypeConverter.ToNullableDateTimeOffset( input ).GetValueOrDefault() ).DateTime );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 转换为日期
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToDateOnly( object input, out DateOnly result ) {
        result = default;
        if( input == null )
            return false;
        if( input is DateOnly dateOnly )
            return TryAssignValue( (DateOnly?)(dateOnly), out result );
        if( input is DateTime dateTime )
            return TryAssignValue( (DateOnly?)(DateOnly.FromDateTime( TimeConvert.Normalize( dateTime ) )), out result );
        if( input is DateTimeOffset offset )
            return TryAssignValue( (DateOnly?)(DateOnly.FromDateTime( TimeConvert.Normalize( offset ).DateTime )), out result );
        if( input is string text )
            return TryAssignValue( (DateOnly?)(ParseOrDefault<DateOnly?>( text )), out result );
        return false;
    }

    /// <summary>
    /// 尝试将字符串转换为日期
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToDateOnly( string input, out DateOnly result ) {
        result = default;
        if( input == null )
            return false;
        return TryAssignValue( (DateOnly?)(CharSpanParser.TryParse<DateOnly>( input, out DateOnly parsedValue ) ? parsedValue : null), out result );
    }

    #endregion

    #region TryToTimeOnly

    /// <summary>
    /// 转换为时间
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    [EnumParse]
    public static bool TryToTimeOnly<T>( T input, out TimeOnly result ) {
        result = default;
        if( default( T ) is null && input is null )
            return false;
        if( typeof( T ) == typeof( string ) ) {
            return TryToTimeOnly( GenericTypeConverter.ToString( input ), out result );
        }
        if( typeof( T ) == typeof( TimeOnly ) ) {
            result = GenericTypeConverter.ToTimeOnly( input );
            return true;
        }
        if( typeof( T ) == typeof( TimeOnly? ) ) {
            result = GenericTypeConverter.ToNullableTimeOnly( input ).GetValueOrDefault();
            return true;
        }
        if( typeof( T ) == typeof( DateTime ) ) {
            result = TimeOnly.FromDateTime( TimeConvert.Normalize( GenericTypeConverter.ToDateTime( input ) ) );
            return true;
        }
        if( typeof( T ) == typeof( DateTime? ) ) {
            result = TimeOnly.FromDateTime( TimeConvert.Normalize( GenericTypeConverter.ToNullableDateTime( input ).GetValueOrDefault() ) );
            return true;
        }
        if( typeof( T ) == typeof( DateTimeOffset ) ) {
            result = TimeOnly.FromDateTime( TimeConvert.Normalize( GenericTypeConverter.ToDateTimeOffset( input ) ).DateTime );
            return true;
        }
        if( typeof( T ) == typeof( DateTimeOffset? ) ) {
            result = TimeOnly.FromDateTime( TimeConvert.Normalize( GenericTypeConverter.ToNullableDateTimeOffset( input ).GetValueOrDefault() ).DateTime );
            return true;
        }
        if( typeof( T ) == typeof( TimeSpan ) ) {
            TimeSpan span = GenericTypeConverter.ToTimeSpan( input );
            if( span < TimeSpan.Zero || span >= TimeSpan.FromDays( 1 ) )
                return false;
            result = TimeOnly.FromTimeSpan( span );
            return true;
        }
        if( typeof( T ) == typeof( TimeSpan? ) ) {
            TimeSpan span = GenericTypeConverter.ToNullableTimeSpan( input ).GetValueOrDefault();
            if( span < TimeSpan.Zero || span >= TimeSpan.FromDays( 1 ) )
                return false;
            result = TimeOnly.FromTimeSpan( span );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 转换为时间
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToTimeOnly( object input, out TimeOnly result ) {
        result = default;
        if( input == null )
            return false;
        if( input is TimeOnly timeOnly )
            return TryAssignValue( (TimeOnly?)(timeOnly), out result );
        if( input is DateTime dateTime )
            return TryAssignValue( (TimeOnly?)(TimeOnly.FromDateTime( TimeConvert.Normalize( dateTime ) )), out result );
        if( input is DateTimeOffset offset )
            return TryAssignValue( (TimeOnly?)(TimeOnly.FromDateTime( TimeConvert.Normalize( offset ).DateTime )), out result );
        if( input is TimeSpan timeSpan )
            return TryAssignValue( (TimeOnly?)(timeSpan >= TimeSpan.Zero && timeSpan < TimeSpan.FromDays( 1 ) ? TimeOnly.FromTimeSpan( timeSpan ) : null), out result );
        if( input is string text )
            return TryAssignValue( (TimeOnly?)(ParseOrDefault<TimeOnly?>( text )), out result );
        return false;
    }

    /// <summary>
    /// 尝试将字符串转换为时间
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToTimeOnly( string input, out TimeOnly result ) {
        result = default;
        if( input == null )
            return false;
        return TryAssignValue( (TimeOnly?)(CharSpanParser.TryParse<TimeOnly>( input, out TimeOnly parsedValue ) ? parsedValue : null), out result );
    }

    #endregion

    #region TryToChar

    /// <summary>
    /// 转换为字符
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    [EnumParse]
    public static bool TryToChar<T>( T input, out char result ) {
        result = default;
        if( default( T ) is null && input is null )
            return false;
        if( typeof( T ) == typeof( string ) ) {
            return TryToChar( GenericTypeConverter.ToString( input ), out result );
        }
        if( typeof( T ) == typeof( char ) ) {
            result = GenericTypeConverter.ToChar( input );
            return true;
        }
        if( typeof( T ) == typeof( char? ) ) {
            result = GenericTypeConverter.ToNullableChar( input ).GetValueOrDefault();
            return true;
        }
        if( typeof( T ) == typeof( byte[] ) ) {
            char? value = BufferConvert.ReadCharOrNull( Unsafe.As<T, byte[]>( ref input ) );
            result = value.GetValueOrDefault();
            return value.HasValue;
        }
        return false;
    }

    /// <summary>
    /// 转换为字符
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToChar( object input, out char result ) {
        result = default;
        if( input == null )
            return false;
        if( input is char charValue )
            return TryAssignValue( (char?)(charValue), out result );
        if( input is string text )
            return TryAssignValue( (char?)(ParseOrDefault<char?>( text )), out result );
        if( input is byte[] bytes )
            return TryAssignValue( (char?)(BufferConvert.ReadCharOrNull( bytes )), out result );
        return false;
    }

    /// <summary>
    /// 尝试将字符串转换为字符
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToChar( string input, out char result ) {
        result = default;
        if( input == null )
            return false;
        return TryAssignValue( (char?)(CharSpanParser.TryParse<char>( input, out char parsedValue ) ? parsedValue : null), out result );
    }

    #endregion

    #region TryToBytes

    /// <summary>
    /// 尝试将输入写为字节数组
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToBytes<T>( T input, out byte[] result ) {
        return TryToBytes( input, true, out result );
    }

    /// <summary>
    /// 尝试将输入按端序写为字节数组
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序</param>
    /// <param name="result">转换结果</param>
    internal static bool TryToBytes<T>( T input, bool isLittleEndian, out byte[] result ) {
        result = null;
        if( default( T ) is null && input is null )
            return false;
        if( typeof( T ) == typeof( byte[] ) ) {
            result = GenericTypeConverter.ToByteArray( input );
            return result != null;
        }
        if( typeof( T ) == typeof( int ) ) {
            result = BufferConvert.ToBytes( GenericTypeConverter.ToInt( input ), isLittleEndian );
            return true;
        }
        if( typeof( T ) == typeof( long ) ) {
            result = BufferConvert.ToBytes( GenericTypeConverter.ToLong( input ), isLittleEndian );
            return true;
        }
        if( typeof( T ) == typeof( bool ) ) {
            result = BufferConvert.ToBytes( GenericTypeConverter.ToBool( input ) );
            return true;
        }
        if( typeof( T ) == typeof( byte ) ) {
            result = BufferConvert.ToBytes( GenericTypeConverter.ToByte( input ) );
            return true;
        }
        if( typeof( T ) == typeof( string ) ) {
            result = BufferConvert.ToBytes( GenericTypeConverter.ToString( input ) );
            return result != null;
        }
        if( typeof( T ) == typeof( decimal ) ) {
            result = BufferConvert.ToBytes( GenericTypeConverter.ToDecimal( input ), isLittleEndian );
            return true;
        }
        if( typeof( T ) == typeof( Guid ) ) {
            result = BufferConvert.ToBytes( GenericTypeConverter.ToGuid( input ), isLittleEndian );
            return true;
        }
        result = ToBytesCore( input, isLittleEndian );
        return result != null;
    }

    /// <summary>
    /// 按输入类型写出字节数组
    /// </summary>
    private static byte[] ToBytesCore<T>( T input, bool isLittleEndian ) {
        if( typeof( T ) == typeof( bool? ) ) {
            bool? nullableValue = GenericTypeConverter.ToNullableBool( input );
            return BufferConvert.ToBytes( nullableValue.Value );
        }
        if( typeof( T ) == typeof( byte? ) ) {
            byte? nullableValue = GenericTypeConverter.ToNullableByte( input );
            return BufferConvert.ToBytes( nullableValue.Value );
        }
        if( typeof( T ) == typeof( sbyte ) ) {
            sbyte value = GenericTypeConverter.ToSByte( input );
            return BufferConvert.ToBytes( value );
        }
        if( typeof( T ) == typeof( sbyte? ) ) {
            sbyte? nullableValue = GenericTypeConverter.ToNullableSByte( input );
            return BufferConvert.ToBytes( nullableValue.Value );
        }
        if( typeof( T ) == typeof( short ) ) {
            short value = GenericTypeConverter.ToShort( input );
            return BufferConvert.ToBytes( value, isLittleEndian );
        }
        if( typeof( T ) == typeof( short? ) ) {
            short? nullableValue = GenericTypeConverter.ToNullableShort( input );
            return BufferConvert.ToBytes( nullableValue.Value, isLittleEndian );
        }
        if( typeof( T ) == typeof( ushort ) ) {
            ushort value = GenericTypeConverter.ToUShort( input );
            return BufferConvert.ToBytes( value, isLittleEndian );
        }
        if( typeof( T ) == typeof( ushort? ) ) {
            ushort? nullableValue = GenericTypeConverter.ToNullableUShort( input );
            return BufferConvert.ToBytes( nullableValue.Value, isLittleEndian );
        }
        if( typeof( T ) == typeof( char ) ) {
            char value = GenericTypeConverter.ToChar( input );
            return BufferConvert.ToBytes( value, isLittleEndian );
        }
        if( typeof( T ) == typeof( char? ) ) {
            char? nullableValue = GenericTypeConverter.ToNullableChar( input );
            return BufferConvert.ToBytes( nullableValue.Value, isLittleEndian );
        }
        if( typeof( T ) == typeof( int? ) ) {
            int? nullableValue = GenericTypeConverter.ToNullableInt( input );
            return BufferConvert.ToBytes( nullableValue.Value, isLittleEndian );
        }
        if( typeof( T ) == typeof( uint ) ) {
            uint value = GenericTypeConverter.ToUInt( input );
            return BufferConvert.ToBytes( value, isLittleEndian );
        }
        if( typeof( T ) == typeof( uint? ) ) {
            uint? nullableValue = GenericTypeConverter.ToNullableUInt( input );
            return BufferConvert.ToBytes( nullableValue.Value, isLittleEndian );
        }
        if( typeof( T ) == typeof( float ) ) {
            float value = GenericTypeConverter.ToFloat( input );
            return BufferConvert.ToBytes( value, isLittleEndian );
        }
        if( typeof( T ) == typeof( float? ) ) {
            float? nullableValue = GenericTypeConverter.ToNullableFloat( input );
            return BufferConvert.ToBytes( nullableValue.Value, isLittleEndian );
        }
        if( typeof( T ) == typeof( long? ) ) {
            long? nullableValue = GenericTypeConverter.ToNullableLong( input );
            return BufferConvert.ToBytes( nullableValue.Value, isLittleEndian );
        }
        if( typeof( T ) == typeof( ulong ) ) {
            ulong value = GenericTypeConverter.ToULong( input );
            return BufferConvert.ToBytes( value, isLittleEndian );
        }
        if( typeof( T ) == typeof( ulong? ) ) {
            ulong? nullableValue = GenericTypeConverter.ToNullableULong( input );
            return BufferConvert.ToBytes( nullableValue.Value, isLittleEndian );
        }
        if( typeof( T ) == typeof( double ) ) {
            double value = GenericTypeConverter.ToDouble( input );
            return BufferConvert.ToBytes( value, isLittleEndian );
        }
        if( typeof( T ) == typeof( double? ) ) {
            double? nullableValue = GenericTypeConverter.ToNullableDouble( input );
            return BufferConvert.ToBytes( nullableValue.Value, isLittleEndian );
        }
        if( typeof( T ) == typeof( decimal ) ) {
            decimal value = GenericTypeConverter.ToDecimal( input );
            return BufferConvert.ToBytes( value, isLittleEndian );
        }
        if( typeof( T ) == typeof( decimal? ) ) {
            decimal? nullableValue = GenericTypeConverter.ToNullableDecimal( input );
            return BufferConvert.ToBytes( nullableValue.Value, isLittleEndian );
        }
        if( typeof( T ) == typeof( DateTime ) ) {
            DateTime value = GenericTypeConverter.ToDateTime( input );
            return BufferConvert.ToBytes( value, isLittleEndian );
        }
        if( typeof( T ) == typeof( DateTime? ) ) {
            DateTime? nullableValue = GenericTypeConverter.ToNullableDateTime( input );
            return BufferConvert.ToBytes( nullableValue.Value, isLittleEndian );
        }
        if( typeof( T ) == typeof( TimeSpan ) ) {
            TimeSpan value = GenericTypeConverter.ToTimeSpan( input );
            return BufferConvert.ToBytes( value, isLittleEndian );
        }
        if( typeof( T ) == typeof( TimeSpan? ) ) {
            TimeSpan? nullableValue = GenericTypeConverter.ToNullableTimeSpan( input );
            return BufferConvert.ToBytes( nullableValue.Value, isLittleEndian );
        }
        if( typeof( T ) == typeof( Guid ) ) {
            Guid value = GenericTypeConverter.ToGuid( input );
            return BufferConvert.ToBytes( value, isLittleEndian );
        }
        if( typeof( T ) == typeof( Guid? ) ) {
            Guid? nullableValue = GenericTypeConverter.ToNullableGuid( input );
            return BufferConvert.ToBytes( nullableValue.Value, isLittleEndian );
        }
        return null;
    }

    #endregion

    #region TryToList

    /// <summary>
    /// 尝试将逗号分隔的字符跨度解析为集合
    /// </summary>
    /// <typeparam name="T">目标类型</typeparam>
    /// <param name="input">以逗号分隔的元素集合字符串</param>
    /// <param name="result">转换结果</param>
    [EnumParse]
    public static bool TryToList<T>( ReadOnlySpan<char> input, out List<T> result ) {
        if( input.IsEmpty ) {
            result = new List<T>();
            return true;
        }
        List<T> values = null;
        int startIndex = 0;
        while( startIndex <= input.Length ) {
            ReadOnlySpan<char> remaining = input.Slice( startIndex );
            int commaIndex = remaining.IndexOf( ',' );
            ReadOnlySpan<char> segment = commaIndex < 0 ? remaining : remaining.Slice( 0, commaIndex );
            ReadOnlySpan<char> cleaned = SpanCleaner.Clean( segment );
            if( cleaned.IsEmpty == false && CharSpanParser.TryParse<T>( cleaned, false, out var value ) ) {
                values ??= new List<T>( input.Count( ',' ) + 1 );
                values.Add( value );
            }
            if( commaIndex < 0 )
                break;
            startIndex += commaIndex + 1;
        }
        if( values == null ) {
            result = default;
            return false;
        }
        result = values;
        return true;
    }

    #endregion
}
