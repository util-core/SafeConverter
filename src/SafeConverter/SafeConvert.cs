namespace SafeConverter;

/// <summary>
/// 类型转换
/// </summary>
public static partial class SafeConvert {

    #region TryTo

    /// <summary>
    /// 尝试转换对象为目标类型,失败时返回 false 且 result 为 default
    /// </summary>
    /// <typeparam name="T">目标类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryTo<T>( object input, out T result ) {
        result = default;
        if( input == null )
            return false;
        if( input is T typed ) {
            result = typed;
            return true;
        }
        Type targetType = typeof( T );
        if( targetType == typeof( object ) ) {
            result = (T)input;
            return true;
        }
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
    /// 尝试将输入转换为枚举,存在解析器时校验已定义值或合法 Flags 组合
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
    /// 尝试转换字符跨度为目标类型,按目标类型转发到具名入口
    /// </summary>
    /// <typeparam name="T">目标类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryTo<T>( ReadOnlySpan<char> input, out T result ) {
        Type targetType = typeof( T );
        if( targetType == typeof( bool ) ) {
            if( TryToBool( input, out bool value ) == false ) {
                result = default;
                return false;
            }
            result = (T)(object)value;
            return true;
        }
        if( targetType == typeof( byte ) ) {
            if( TryToByte( input, out byte value ) == false ) {
                result = default;
                return false;
            }
            result = (T)(object)value;
            return true;
        }
        if( targetType == typeof( sbyte ) ) {
            if( TryToSByte( input, out sbyte value ) == false ) {
                result = default;
                return false;
            }
            result = (T)(object)value;
            return true;
        }
        if( targetType == typeof( short ) ) {
            if( TryToInt16( input, out short value ) == false ) {
                result = default;
                return false;
            }
            result = (T)(object)value;
            return true;
        }
        if( targetType == typeof( ushort ) ) {
            if( TryToUInt16( input, out ushort value ) == false ) {
                result = default;
                return false;
            }
            result = (T)(object)value;
            return true;
        }
        if( targetType == typeof( int ) ) {
            if( TryToInt32( input, out int value ) == false ) {
                result = default;
                return false;
            }
            result = (T)(object)value;
            return true;
        }
        if( targetType == typeof( uint ) ) {
            if( TryToUInt32( input, out uint value ) == false ) {
                result = default;
                return false;
            }
            result = (T)(object)value;
            return true;
        }
        if( targetType == typeof( long ) ) {
            if( TryToInt64( input, out long value ) == false ) {
                result = default;
                return false;
            }
            result = (T)(object)value;
            return true;
        }
        if( targetType == typeof( ulong ) ) {
            if( TryToUInt64( input, out ulong value ) == false ) {
                result = default;
                return false;
            }
            result = (T)(object)value;
            return true;
        }
        if( targetType == typeof( float ) ) {
            if( TryToSingle( input, out float value ) == false ) {
                result = default;
                return false;
            }
            result = (T)(object)value;
            return true;
        }
        if( targetType == typeof( double ) ) {
            if( TryToDouble( input, out double value ) == false ) {
                result = default;
                return false;
            }
            result = (T)(object)value;
            return true;
        }
        if( targetType == typeof( decimal ) ) {
            if( TryToDecimal( input, out decimal value ) == false ) {
                result = default;
                return false;
            }
            result = (T)(object)value;
            return true;
        }
        if( targetType == typeof( DateTime ) ) {
            if( TryToDateTime( input, out DateTime value ) == false ) {
                result = default;
                return false;
            }
            result = (T)(object)value;
            return true;
        }
        if( targetType == typeof( Guid ) ) {
            if( TryToGuid( input, out Guid value ) == false ) {
                result = default;
                return false;
            }
            result = (T)(object)value;
            return true;
        }
        if( targetType == typeof( TimeSpan ) ) {
            if( TryToTimeSpan( input, out TimeSpan value ) == false ) {
                result = default;
                return false;
            }
            result = (T)(object)value;
            return true;
        }
        if( targetType == typeof( DateTimeOffset ) ) {
            if( TryToDateTimeOffset( input, out DateTimeOffset value ) == false ) {
                result = default;
                return false;
            }
            result = (T)(object)value;
            return true;
        }
        if( targetType == typeof( DateOnly ) ) {
            if( TryToDateOnly( input, out DateOnly value ) == false ) {
                result = default;
                return false;
            }
            result = (T)(object)value;
            return true;
        }
        if( targetType == typeof( TimeOnly ) ) {
            if( TryToTimeOnly( input, out TimeOnly value ) == false ) {
                result = default;
                return false;
            }
            result = (T)(object)value;
            return true;
        }
        if( targetType == typeof( char ) ) {
            if( TryToChar( input, out char value ) == false ) {
                result = default;
                return false;
            }
            result = (T)(object)value;
            return true;
        }
        return CharSpanParser.TryParse<T>( input, out result );
    }

    /// <summary>
    /// 尝试转换任意输入为目标类型,复用对象分派
    /// </summary>
    /// <typeparam name="TInput">输入类型</typeparam>
    /// <typeparam name="TResult">目标类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryTo<TInput, TResult>( TInput input, out TResult result ) {
        result = default;
        if( typeof( TInput ) == typeof( object ) )
            return TryTo<TResult>( (object)input, out result );
        Type targetType = typeof( TResult );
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
        if( targetType == typeof( byte[] ) ) {
            if( TryToBytes( input, true, out byte[] value ) == false )
                return false;
            result = (TResult)(object)value;
            return true;
        }
        if( targetType == typeof( object ) ) {
            if( typeof( TInput ).IsValueType == false && (object)input == null )
                return false;
            result = (TResult)(object)input;
            return true;
        }
        if( targetType == typeof( string ) ) {
            if( typeof( TInput ).IsValueType == false && (object)input == null )
                return false;
            result = GenericTypeConverter.FromString<TResult>( ToInvariantString( input ) );
            return true;
        }
        if( TypeMeta<TResult>.IsEnum ) {
            if( typeof( TInput ).IsValueType == false && (object)input == null )
                return false;
            return TryToEnum<TResult>( (object)input, out result );
        }
        if( typeof( TInput ).IsValueType == false )
            return TryTo<TResult>( (object)input, out result );
        return false;
    }

    /// <summary>
    /// 可空值成功时写入结果
    /// </summary>
    private static bool TryAssignValue<T>( T? value, out T result ) where T : struct {
        result = value.GetValueOrDefault();
        return value.HasValue;
    }

    /// <summary>
    /// 尝试将二进制字节跨度读取为目标类型
    /// </summary>
    /// <typeparam name="T">目标类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryTo<T>( ReadOnlySpan<byte> input, out T result ) {
        return TryTo<T>( input, true, out result );
    }

    /// <summary>
    /// 尝试将二进制字节跨度按端序读取为目标类型
    /// </summary>
    /// <typeparam name="T">目标类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序</param>
    /// <param name="result">转换结果</param>
    [EnumParse]
    public static bool TryTo<T>( ReadOnlySpan<byte> input, bool isLittleEndian, out T result ) {
        Type targetType = typeof( T );
        if( targetType == typeof( bool ) ) {
            result = GenericTypeConverter.FromBool<T>( BufferConvert.ReadBoolOrNull( input ) ?? false );
            return true;
        }
        if( targetType == typeof( bool? ) ) {
            result = (T)(object)BufferConvert.ReadBoolOrNull( input );
            return true;
        }
        if( targetType == typeof( byte ) ) {
            result = GenericTypeConverter.FromByte<T>( BufferConvert.ReadByteOrNull( input ) ?? 0 );
            return true;
        }
        if( targetType == typeof( byte? ) ) {
            result = (T)(object)BufferConvert.ReadByteOrNull( input );
            return true;
        }
        if( targetType == typeof( sbyte ) ) {
            result = GenericTypeConverter.FromSByte<T>( BufferConvert.ReadSByteOrNull( input ) ?? 0 );
            return true;
        }
        if( targetType == typeof( sbyte? ) ) {
            result = (T)(object)BufferConvert.ReadSByteOrNull( input );
            return true;
        }
        if( targetType == typeof( short ) ) {
            result = GenericTypeConverter.FromShort<T>( BufferConvert.ReadInt16OrNull( input, isLittleEndian ) ?? 0 );
            return true;
        }
        if( targetType == typeof( short? ) ) {
            result = (T)(object)BufferConvert.ReadInt16OrNull( input, isLittleEndian );
            return true;
        }
        if( targetType == typeof( ushort ) ) {
            result = GenericTypeConverter.FromUShort<T>( BufferConvert.ReadUInt16OrNull( input, isLittleEndian ) ?? 0 );
            return true;
        }
        if( targetType == typeof( ushort? ) ) {
            result = (T)(object)BufferConvert.ReadUInt16OrNull( input, isLittleEndian );
            return true;
        }
        if( targetType == typeof( int ) ) {
            result = GenericTypeConverter.FromInt<T>( BufferConvert.ReadInt32OrNull( input, isLittleEndian ) ?? 0 );
            return true;
        }
        if( targetType == typeof( int? ) ) {
            result = (T)(object)BufferConvert.ReadInt32OrNull( input, isLittleEndian );
            return true;
        }
        if( targetType == typeof( uint ) ) {
            result = GenericTypeConverter.FromUInt<T>( BufferConvert.ReadUInt32OrNull( input, isLittleEndian ) ?? 0 );
            return true;
        }
        if( targetType == typeof( uint? ) ) {
            result = (T)(object)BufferConvert.ReadUInt32OrNull( input, isLittleEndian );
            return true;
        }
        if( targetType == typeof( long ) ) {
            result = GenericTypeConverter.FromLong<T>( BufferConvert.ReadInt64OrNull( input, isLittleEndian ) ?? 0 );
            return true;
        }
        if( targetType == typeof( long? ) ) {
            result = (T)(object)BufferConvert.ReadInt64OrNull( input, isLittleEndian );
            return true;
        }
        if( targetType == typeof( ulong ) ) {
            result = GenericTypeConverter.FromULong<T>( BufferConvert.ReadUInt64OrNull( input, isLittleEndian ) ?? 0 );
            return true;
        }
        if( targetType == typeof( ulong? ) ) {
            result = (T)(object)BufferConvert.ReadUInt64OrNull( input, isLittleEndian );
            return true;
        }
        if( targetType == typeof( float ) ) {
            result = GenericTypeConverter.FromFloat<T>( BufferConvert.ReadSingleOrNull( input, isLittleEndian ) ?? 0f );
            return true;
        }
        if( targetType == typeof( float? ) ) {
            result = (T)(object)BufferConvert.ReadSingleOrNull( input, isLittleEndian );
            return true;
        }
        if( targetType == typeof( double ) ) {
            result = GenericTypeConverter.FromDouble<T>( BufferConvert.ReadDoubleOrNull( input, isLittleEndian ) ?? 0d );
            return true;
        }
        if( targetType == typeof( double? ) ) {
            result = (T)(object)BufferConvert.ReadDoubleOrNull( input, isLittleEndian );
            return true;
        }
        if( targetType == typeof( decimal ) ) {
            result = GenericTypeConverter.FromDecimal<T>( BufferConvert.ReadDecimalOrNull( input, isLittleEndian ) ?? 0m );
            return true;
        }
        if( targetType == typeof( decimal? ) ) {
            result = (T)(object)BufferConvert.ReadDecimalOrNull( input, isLittleEndian );
            return true;
        }
        if( targetType == typeof( char ) ) {
            result = GenericTypeConverter.FromChar<T>( BufferConvert.ReadCharOrNull( input, isLittleEndian ) ?? '\0' );
            return true;
        }
        if( targetType == typeof( char? ) ) {
            result = (T)(object)BufferConvert.ReadCharOrNull( input, isLittleEndian );
            return true;
        }
        if( targetType == typeof( DateTime ) ) {
            result = GenericTypeConverter.FromDateTime<T>( BufferConvert.ReadDateTimeOrNull( input, isLittleEndian ) ?? default );
            return true;
        }
        if( targetType == typeof( DateTime? ) ) {
            result = (T)(object)BufferConvert.ReadDateTimeOrNull( input, isLittleEndian );
            return true;
        }
        if( targetType == typeof( Guid ) ) {
            result = GenericTypeConverter.FromGuid<T>( BufferConvert.ReadGuidOrNull( input, isLittleEndian ) ?? Guid.Empty );
            return true;
        }
        if( targetType == typeof( Guid? ) ) {
            result = (T)(object)BufferConvert.ReadGuidOrNull( input, isLittleEndian );
            return true;
        }
        if( targetType == typeof( string ) ) {
            result = GenericTypeConverter.FromString<T>( BufferConvert.ReadString( input ) );
            return true;
        }
        if( targetType == typeof( byte[] ) ) {
            result = GenericTypeConverter.FromByteArray<T>( input.ToArray() );
            return true;
        }
        if( targetType == typeof( TimeSpan ) ) {
            long? ticks = BufferConvert.ReadInt64OrNull( input, isLittleEndian );
            result = GenericTypeConverter.FromTimeSpan<T>( ticks.HasValue ? new TimeSpan( ticks.Value ) : default );
            return true;
        }
        if( targetType == typeof( TimeSpan? ) ) {
            long? ticks = BufferConvert.ReadInt64OrNull( input, isLittleEndian );
            result = (T)(object)( ticks.HasValue ? new TimeSpan( ticks.Value ) : (TimeSpan?)null );
            return true;
        }
        result = default;
        return false;
    }

    /// <summary>
    /// 尝试将字节数组读取为目标类型
    /// </summary>
    /// <typeparam name="T">目标类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryTo<T>( byte[] input, out T result ) {
        return TryTo<T>( input, true, out result );
    }

    /// <summary>
    /// 尝试将字节数组按端序读取为目标类型
    /// </summary>
    /// <typeparam name="T">目标类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序</param>
    /// <param name="result">转换结果</param>
    [EnumParse]
    public static bool TryTo<T>( byte[] input, bool isLittleEndian, out T result ) {
        result = default;
        if( input == null )
            return false;
        if( typeof( T ) == typeof( byte[] ) ) {
            result = GenericTypeConverter.FromByteArray<T>( input );
            return true;
        }
        if( typeof( T ) == typeof( object ) ) {
            result = (T)(object)input;
            return true;
        }
        return TryTo<T>( input.AsSpan(), isLittleEndian, out result );
    }

    #endregion

    #region TryToInt32

    /// <summary>
    /// 尝试将泛型输入转换为 32 位有符号整数
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    [EnumParse]
    public static bool TryToInt32<T>( T input, out int result ) {
        result = default;
        if( default( T ) is null && EqualityComparer<T>.Default.Equals( input, default ) )
            return false;
        if( typeof( T ) == typeof( object ) )
            return TryToInt32( (object)input, out result );
        if( typeof( T ) == typeof( int ) )
            return TryAssignInt32( GenericTypeConverter.ToInt( input ), out result );
        if( typeof( T ) == typeof( int? ) )
            return TryAssignInt32( GenericTypeConverter.ToNullableInt( input ), out result );
        if( typeof( T ) == typeof( string ) )
            return TryToInt32( GenericTypeConverter.ToString( input ), out result );
        if( typeof( T ) == typeof( double? ) )
            return TryAssignInt32( ConvertToInt( GenericTypeConverter.ToNullableDouble( input ).Value ), out result );
        if( typeof( T ) == typeof( double ) )
            return TryAssignInt32( ConvertToInt( GenericTypeConverter.ToDouble( input ) ), out result );
        if( typeof( T ) == typeof( long ) )
            return TryAssignInt32( ConvertToInt( GenericTypeConverter.ToLong( input ) ), out result );
        if( typeof( T ) == typeof( long? ) )
            return TryAssignInt32( ConvertToInt( GenericTypeConverter.ToNullableLong( input ).Value ), out result );
        if( typeof( T ) == typeof( char ) )
            return TryAssignInt32( ConvertToInt( GenericTypeConverter.ToChar( input ) ), out result );
        if( typeof( T ) == typeof( char? ) )
            return TryAssignInt32( ConvertToInt( GenericTypeConverter.ToNullableChar( input ).Value ), out result );
        if( typeof( T ) == typeof( bool? ) )
            return TryAssignInt32( ConvertToInt( GenericTypeConverter.ToNullableBool( input ).Value ), out result );
        if( typeof( T ) == typeof( bool ) )
            return TryAssignInt32( ConvertToInt( GenericTypeConverter.ToBool( input ) ), out result );
        if( typeof( T ) == typeof( byte? ) )
            return TryAssignInt32( GenericTypeConverter.ToNullableByte( input ).Value, out result );
        if( typeof( T ) == typeof( byte ) )
            return TryAssignInt32( GenericTypeConverter.ToByte( input ), out result );
        if( typeof( T ) == typeof( sbyte? ) )
            return TryAssignInt32( GenericTypeConverter.ToNullableSByte( input ).Value, out result );
        if( typeof( T ) == typeof( sbyte ) )
            return TryAssignInt32( GenericTypeConverter.ToSByte( input ), out result );
        if( typeof( T ) == typeof( short? ) )
            return TryAssignInt32( GenericTypeConverter.ToNullableShort( input ).Value, out result );
        if( typeof( T ) == typeof( short ) )
            return TryAssignInt32( GenericTypeConverter.ToShort( input ), out result );
        if( typeof( T ) == typeof( ushort? ) )
            return TryAssignInt32( GenericTypeConverter.ToNullableUShort( input ).Value, out result );
        if( typeof( T ) == typeof( ushort ) )
            return TryAssignInt32( GenericTypeConverter.ToUShort( input ), out result );
        if( typeof( T ) == typeof( uint? ) )
            return TryAssignInt32( ConvertToInt( GenericTypeConverter.ToNullableUInt( input ).Value ), out result );
        if( typeof( T ) == typeof( uint ) )
            return TryAssignInt32( ConvertToInt( GenericTypeConverter.ToUInt( input ) ), out result );
        if( typeof( T ) == typeof( ulong? ) )
            return TryAssignInt32( ConvertToInt( GenericTypeConverter.ToNullableULong( input ).Value ), out result );
        if( typeof( T ) == typeof( ulong ) )
            return TryAssignInt32( ConvertToInt( GenericTypeConverter.ToULong( input ) ), out result );
        if( typeof( T ) == typeof( float? ) )
            return TryAssignInt32( ConvertToInt( GenericTypeConverter.ToNullableFloat( input ).Value ), out result );
        if( typeof( T ) == typeof( float ) )
            return TryAssignInt32( ConvertToInt( GenericTypeConverter.ToFloat( input ) ), out result );
        if( typeof( T ) == typeof( decimal? ) )
            return TryAssignInt32( ConvertToInt( GenericTypeConverter.ToNullableDecimal( input ).Value ), out result );
        if( typeof( T ) == typeof( decimal ) )
            return TryAssignInt32( ConvertToInt( GenericTypeConverter.ToDecimal( input ) ), out result );
        if( TypeMeta<T>.IsEnum )
            return EnumParser.TryGetValue( input, out result );
        if( TypeMeta<T>.IsValueType == false )
            return TryToInt32( (object)input, out result );
        return false;
    }

    /// <summary>
    /// 可空 32 位有符号整数有值时写入结果
    /// </summary>
    private static bool TryAssignInt32( int? value, out int result ) {
        result = value.GetValueOrDefault();
        return value.HasValue;
    }

    /// <summary>
    /// 尝试将装箱对象转换为 32 位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    private static bool TryToInt32( object input, out int result ) {
        result = default;
        if( input == null )
            return false;
        if( input is int intValue )
            return TryAssignInt32( intValue, out result );
        if( input is string text )
            return TryToInt32( text, out result );
        if( input is long longValue )
            return TryAssignInt32( ConvertToInt( longValue ), out result );
        if( input is System.Enum )
            return EnumParser.TryGetValue( input.GetType(), input, out result );
        Type type = input.GetType();
        if( type == typeof( bool ) )
            return TryAssignInt32( ConvertToInt( (bool)input ), out result );
        if( type == typeof( char ) )
            return TryAssignInt32( (char)input, out result );
        if( type == typeof( byte ) )
            return TryAssignInt32( (byte)input, out result );
        if( type == typeof( sbyte ) )
            return TryAssignInt32( (sbyte)input, out result );
        if( type == typeof( short ) )
            return TryAssignInt32( (short)input, out result );
        if( type == typeof( ushort ) )
            return TryAssignInt32( (ushort)input, out result );
        if( type == typeof( uint ) )
            return TryAssignInt32( ConvertToInt( (uint)input ), out result );
        if( type == typeof( ulong ) )
            return TryAssignInt32( ConvertToInt( (ulong)input ), out result );
        if( type == typeof( float ) )
            return TryAssignInt32( ConvertToInt( (float)input ), out result );
        if( type == typeof( double ) )
            return TryAssignInt32( ConvertToInt( (double)input ), out result );
        if( type == typeof( decimal ) )
            return TryAssignInt32( ConvertToInt( (decimal)input ), out result );
        if( type == typeof( byte[] ) )
            return TryAssignInt32( BufferConvert.ReadInt32OrNull( (byte[])input ), out result );
        return false;
    }

    /// <summary>
    /// 尝试将字符串转换为 32 位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    private static bool TryToInt32( string input, out int result ) {
        if( input == null ) {
            result = default;
            return false;
        }
        return TryToInt32( input.AsSpan(), out result );
    }

    /// <summary>
    /// 尝试将字符跨度转换为 32 位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToInt32( ReadOnlySpan<char> input, out int result ) {
        return TryAssignInt32( CharSpanParser.ParseInt32OrNull( input ), out result );
    }

    /// <summary>
    /// 尝试将二进制字节跨度按端序读取为 32 位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序</param>
    /// <param name="result">转换结果</param>
    public static bool TryToInt32( ReadOnlySpan<byte> input, bool isLittleEndian, out int result ) {
        return TryAssignInt32( BufferConvert.ReadInt32OrNull( input, isLittleEndian ), out result );
    }

    /// <summary>
    /// 尝试将 UTF-8 文本字节跨度解析为 32 位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToInt32FromUtf8( ReadOnlySpan<byte> input, out int result ) {
        return ByteSpanParser.TryParse<int>( input, out result );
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

    #endregion

    #region TryToBool

    /// <summary>
    /// 尝试将泛型输入转换为布尔值
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    [EnumParse]
    public static bool TryToBool<T>( T input, out bool result ) {
        result = default;
        if( default( T ) is null && EqualityComparer<T>.Default.Equals( input, default ) )
            return false;
        if( typeof( T ) == typeof( bool ) )
            return TryAssignValue( (bool?)(GenericTypeConverter.ToBool( input )), out result );
        if( typeof( T ) == typeof( bool? ) )
            return TryAssignValue( (bool?)(GenericTypeConverter.ToNullableBool( input )), out result );
        if( typeof( T ) == typeof( string ) ) {
            string value = GenericTypeConverter.ToString( input );
            return TryAssignValue( (bool?)(ParseOrDefault<bool?>( value )), out result );
        }
        if( typeof( T ) == typeof( int ) ) {
            int value = GenericTypeConverter.ToInt( input );
            return TryAssignValue( (bool?)(value != 0), out result );
        }
        if( typeof( T ) == typeof( int? ) ) {
            int value = GenericTypeConverter.ToNullableInt( input ).Value;
            return TryAssignValue( (bool?)(value != 0), out result );
        }
        if( typeof( T ) == typeof( char ) )
            return TryAssignValue( (bool?)(GenericTypeConverter.ToChar( input ) != 0), out result );
        if( TypeMeta<T>.IsEnum ) {
            var value = EnumParser.GetNumericValue( input );
            return TryAssignValue( (bool?)(value.HasValue ? value.Value != 0 : null), out result );
        }
        if( typeof( T ).IsValueType == false )
            return TryAssignValue( (bool?)(( TryToBool( (object)input, out bool parsedValue11 ) ? (bool?)parsedValue11 : null )), out result );
        return TryAssignValue( (bool?)(ToBoolOrNullRest( input )), out result );
    }

    /// <summary>
    /// 尝试将装箱对象转换为布尔值
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToBool( object input, out bool result ) {
        result = default;
        if( input == null )
            return false;
        Type type = input.GetType();
        if( type == typeof( bool ) )
            return TryAssignValue( (bool?)((bool)input), out result );
        if( type == typeof( string ) )
            return TryAssignValue( (bool?)(ParseOrDefault<bool?>( (string)input )), out result );
        if( type == typeof( int ) )
            return TryAssignValue( (bool?)((int)input != 0), out result );
        if( type.IsEnum ) {
            Int128? value = EnumParser.GetNumericValueFromObject( input );
            return TryAssignValue( (bool?)(value.HasValue ? value.Value != 0 : null), out result );
        }
        return TryAssignValue( (bool?)(ToBoolOrNullFromObjectRest( type, input )), out result );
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
        return TryAssignValue( (bool?)(CharSpanParser.TryParse<bool>( input, out bool parsed ) ? parsed : null), out result );
    }

    /// <summary>
    /// 尝试将字符跨度转换为布尔值
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToBool( ReadOnlySpan<char> input, out bool result ) {
        result = default;
        return TryAssignValue( (bool?)(CharSpanParser.TryParse<bool>( input, out bool parsed ) ? parsed : null), out result );
    }

    /// <summary>
    /// 尝试从二进制字节跨度读取布尔值
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToBool( ReadOnlySpan<byte> input, out bool result ) {
        result = default;
        return TryAssignValue( (bool?)(BufferConvert.ReadBoolOrNull( input )), out result );
    }

    /// <summary>
    /// 尝试将 UTF-8 文本字节跨度解析为布尔值
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToBoolFromUtf8( ReadOnlySpan<byte> input, out bool result ) {
        return ByteSpanParser.TryParse<bool>( input, out result );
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

    #region TryToByte

    /// <summary>
    /// 尝试将泛型输入转换为字节
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    [EnumParse]
    public static bool TryToByte<T>( T input, out byte result ) {
        result = default;
        if( default( T ) is null && EqualityComparer<T>.Default.Equals( input, default ) )
            return false;
        if( typeof( T ) == typeof( object ) )
            return TryAssignValue( (byte?)(( TryToByte( (object)input, out byte parsedValue12 ) ? (byte?)parsedValue12 : null )), out result );
        if( typeof( T ) == typeof( byte ) )
            return TryAssignValue( (byte?)(GenericTypeConverter.ToByte( input )), out result );
        if( typeof( T ) == typeof( byte? ) )
            return TryAssignValue( (byte?)(GenericTypeConverter.ToNullableByte( input )), out result );
        if( typeof( T ) == typeof( int ) ) {
            int value = GenericTypeConverter.ToInt( input );
            return TryAssignValue( (byte?)(ConvertToByte( value )), out result );
        }
        if( typeof( T ) == typeof( int? ) ) {
            int value = GenericTypeConverter.ToNullableInt( input ).Value;
            return TryAssignValue( (byte?)(ConvertToByte( value )), out result );
        }
        if( typeof( T ) == typeof( string ) ) {
            string value = GenericTypeConverter.ToString( input );
            return TryAssignValue( (byte?)(ParseOrDefault<byte?>( value )), out result );
        }
        if( typeof( T ) == typeof( long ) ) {
            long value = GenericTypeConverter.ToLong( input );
            return TryAssignValue( (byte?)(ConvertToByte( value )), out result );
        }
        if( typeof( T ) == typeof( long? ) ) {
            long value = GenericTypeConverter.ToNullableLong( input ).Value;
            return TryAssignValue( (byte?)(ConvertToByte( value )), out result );
        }
        if( typeof( T ) == typeof( char ) ) {
            char value = GenericTypeConverter.ToChar( input );
            return TryAssignValue( (byte?)(ConvertToByte( value )), out result );
        }
        if( TypeMeta<T>.IsEnum ) {
            if( EnumParser.TryGetValue( input, out int enumValue ) == false )
                return false;
            return TryAssignValue( ConvertToByte( enumValue ), out result );
        }
        if( typeof( T ).IsValueType == false )
            return TryAssignValue( (byte?)(( TryToByte( (object)input, out byte parsedValue13 ) ? (byte?)parsedValue13 : null )), out result );
        return TryAssignValue( (byte?)(ToByteOrNullRest( input )), out result );
    }

    /// <summary>
    /// 尝试将装箱对象转换为字节
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToByte( object input, out byte result ) {
        result = default;
        if( input == null )
            return false;
        Type type = input.GetType();
        if( type == typeof( byte ) )
            return TryAssignValue( (byte?)((byte)input), out result );
        if( type == typeof( string ) )
            return TryAssignValue( (byte?)(ParseOrDefault<byte?>( (string)input )), out result );
        if( type == typeof( int ) )
            return TryAssignValue( (byte?)(ConvertToByte( (int)input )), out result );
        if( type.IsEnum ) {
            if( EnumParser.TryGetValue( type, input, out int enumValue ) == false )
                return false;
            return TryAssignValue( ConvertToByte( enumValue ), out result );
        }
        return TryAssignValue( (byte?)(ToByteOrNullFromObjectRest( type, input )), out result );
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
        return TryAssignValue( (byte?)(CharSpanParser.TryParse<byte>( input, out byte parsed ) ? parsed : null), out result );
    }

    /// <summary>
    /// 尝试将字符跨度转换为字节
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToByte( ReadOnlySpan<char> input, out byte result ) {
        result = default;
        return TryAssignValue( (byte?)(CharSpanParser.TryParse<byte>( input, out byte parsed ) ? parsed : null), out result );
    }

    /// <summary>
    /// 尝试从二进制字节跨度读取字节
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToByte( ReadOnlySpan<byte> input, out byte result ) {
        result = default;
        return TryAssignValue( (byte?)(BufferConvert.ReadByteOrNull( input )), out result );
    }

    /// <summary>
    /// 尝试将 UTF-8 文本字节跨度解析为字节
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToByteFromUtf8( ReadOnlySpan<byte> input, out byte result ) {
        return ByteSpanParser.TryParse<byte>( input, out result );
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

    #region TryToSByte

    /// <summary>
    /// 尝试将泛型输入转换为有符号字节
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    [EnumParse]
    public static bool TryToSByte<T>( T input, out sbyte result ) {
        result = default;
        if( default( T ) is null && EqualityComparer<T>.Default.Equals( input, default ) )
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
            int value = GenericTypeConverter.ToNullableInt( input ).Value;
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
    /// 尝试将装箱对象转换为有符号字节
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
    /// 尝试将字符跨度转换为有符号字节
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToSByte( ReadOnlySpan<char> input, out sbyte result ) {
        result = default;
        return TryAssignValue( (sbyte?)(CharSpanParser.TryParse<sbyte>( input, out sbyte parsed ) ? parsed : null), out result );
    }

    /// <summary>
    /// 尝试从二进制字节跨度读取有符号字节
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToSByte( ReadOnlySpan<byte> input, out sbyte result ) {
        result = default;
        return TryAssignValue( (sbyte?)(BufferConvert.ReadSByteOrNull( input )), out result );
    }

    /// <summary>
    /// 尝试将 UTF-8 文本字节跨度解析为有符号字节
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToSByteFromUtf8( ReadOnlySpan<byte> input, out sbyte result ) {
        return ByteSpanParser.TryParse<sbyte>( input, out result );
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
    /// 尝试将泛型输入转换为16 位有符号整数
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    [EnumParse]
    public static bool TryToInt16<T>( T input, out short result ) {
        result = default;
        if( default( T ) is null && EqualityComparer<T>.Default.Equals( input, default ) )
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
            int value = GenericTypeConverter.ToNullableInt( input ).Value;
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
    /// 尝试将装箱对象转换为16 位有符号整数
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
    /// 尝试将字符串转换为16 位有符号整数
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
    /// 尝试将字符跨度转换为16 位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToInt16( ReadOnlySpan<char> input, out short result ) {
        result = default;
        return TryAssignValue( (short?)(CharSpanParser.TryParse<short>( input, out short parsed ) ? parsed : null), out result );
    }

    /// <summary>
    /// 尝试将二进制字节跨度按端序读取为16 位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序</param>
    /// <param name="result">转换结果</param>
    public static bool TryToInt16( ReadOnlySpan<byte> input, bool isLittleEndian, out short result ) {
        result = default;
        return TryAssignValue( (short?)(BufferConvert.ReadInt16OrNull( input, isLittleEndian )), out result );
    }

    /// <summary>
    /// 尝试将 UTF-8 文本字节跨度解析为16 位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToInt16FromUtf8( ReadOnlySpan<byte> input, out short result ) {
        return ByteSpanParser.TryParse<short>( input, out result );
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
    /// 尝试将泛型输入转换为16 位无符号整数
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    [EnumParse]
    public static bool TryToUInt16<T>( T input, out ushort result ) {
        result = default;
        if( default( T ) is null && EqualityComparer<T>.Default.Equals( input, default ) )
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
            int value = GenericTypeConverter.ToNullableInt( input ).Value;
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
    /// 尝试将装箱对象转换为16 位无符号整数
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
    /// 尝试将字符串转换为16 位无符号整数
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
    /// 尝试将字符跨度转换为16 位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToUInt16( ReadOnlySpan<char> input, out ushort result ) {
        result = default;
        return TryAssignValue( (ushort?)(CharSpanParser.TryParse<ushort>( input, out ushort parsed ) ? parsed : null), out result );
    }

    /// <summary>
    /// 尝试将二进制字节跨度按端序读取为16 位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序</param>
    /// <param name="result">转换结果</param>
    public static bool TryToUInt16( ReadOnlySpan<byte> input, bool isLittleEndian, out ushort result ) {
        result = default;
        return TryAssignValue( (ushort?)(BufferConvert.ReadUInt16OrNull( input, isLittleEndian )), out result );
    }

    /// <summary>
    /// 尝试将 UTF-8 文本字节跨度解析为16 位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToUInt16FromUtf8( ReadOnlySpan<byte> input, out ushort result ) {
        return ByteSpanParser.TryParse<ushort>( input, out result );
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
    /// 尝试将泛型输入转换为32 位无符号整数
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    [EnumParse]
    public static bool TryToUInt32<T>( T input, out uint result ) {
        result = default;
        if( default( T ) is null && EqualityComparer<T>.Default.Equals( input, default ) )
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
            int value = GenericTypeConverter.ToNullableInt( input ).Value;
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
        if( TypeMeta<T>.IsEnum ) {
            ulong? value = EnumParser.GetULongValue( input );
            return TryAssignValue( (uint?)(value.HasValue ? ConvertToUInt( value.Value ) : null), out result );
        }
        if( typeof( T ).IsValueType == false )
            return TryAssignValue( (uint?)(( TryToUInt32( (object)input, out uint parsedValue17 ) ? (uint?)parsedValue17 : null )), out result );
        return TryAssignValue( (uint?)(ToUIntOrNullRest( input )), out result );
    }

    /// <summary>
    /// 尝试将装箱对象转换为32 位无符号整数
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
    /// 尝试将字符串转换为32 位无符号整数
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
    /// 尝试将字符跨度转换为32 位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToUInt32( ReadOnlySpan<char> input, out uint result ) {
        result = default;
        return TryAssignValue( (uint?)(CharSpanParser.TryParse<uint>( input, out uint parsed ) ? parsed : null), out result );
    }

    /// <summary>
    /// 尝试将二进制字节跨度按端序读取为32 位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序</param>
    /// <param name="result">转换结果</param>
    public static bool TryToUInt32( ReadOnlySpan<byte> input, bool isLittleEndian, out uint result ) {
        result = default;
        return TryAssignValue( (uint?)(BufferConvert.ReadUInt32OrNull( input, isLittleEndian )), out result );
    }

    /// <summary>
    /// 尝试将 UTF-8 文本字节跨度解析为32 位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToUInt32FromUtf8( ReadOnlySpan<byte> input, out uint result ) {
        return ByteSpanParser.TryParse<uint>( input, out result );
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
    /// 尝试将泛型输入转换为64 位有符号整数
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    [EnumParse]
    public static bool TryToInt64<T>( T input, out long result ) {
        result = default;
        if( default( T ) is null && EqualityComparer<T>.Default.Equals( input, default ) )
            return false;
        if( typeof( T ) == typeof( long ) )
            return TryAssignValue( (long?)(GenericTypeConverter.ToLong( input )), out result );
        if( typeof( T ) == typeof( long? ) )
            return TryAssignValue( (long?)(GenericTypeConverter.ToNullableLong( input ).Value), out result );
        if( typeof( T ) == typeof( int ) )
            return TryAssignValue( (long?)(GenericTypeConverter.ToInt( input )), out result );
        if( typeof( T ) == typeof( int? ) )
            return TryAssignValue( (long?)(GenericTypeConverter.ToNullableInt( input ).Value), out result );
        if( typeof( T ) == typeof( string ) ) {
            string value = GenericTypeConverter.ToString( input );
            return TryAssignValue( (long?)(ParseOrDefault<long?>( value )), out result );
        }
        if( typeof( T ) == typeof( char ) ) {
            char value = GenericTypeConverter.ToChar( input );
            return TryAssignValue( (long?)(ConvertToLong( value )), out result );
        }
        if( TypeMeta<T>.IsEnum )
            return TryAssignValue( (long?)(EnumParser.GetLongValue( input )), out result );
        if( typeof( T ).IsValueType == false )
            return TryAssignValue( (long?)(( TryToInt64( (object)input, out long parsedValue18 ) ? (long?)parsedValue18 : null )), out result );
        return TryAssignValue( (long?)(ToLongOrNullRest( input )), out result );
    }

    /// <summary>
    /// 尝试将装箱对象转换为64 位有符号整数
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
    /// 尝试将字符串转换为64 位有符号整数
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
    /// 尝试将字符跨度转换为64 位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToInt64( ReadOnlySpan<char> input, out long result ) {
        result = default;
        return TryAssignValue( (long?)(CharSpanParser.TryParse<long>( input, out long parsed ) ? parsed : null), out result );
    }

    /// <summary>
    /// 尝试将二进制字节跨度按端序读取为64 位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序</param>
    /// <param name="result">转换结果</param>
    public static bool TryToInt64( ReadOnlySpan<byte> input, bool isLittleEndian, out long result ) {
        result = default;
        return TryAssignValue( (long?)(BufferConvert.ReadInt64OrNull( input, isLittleEndian )), out result );
    }

    /// <summary>
    /// 尝试将 UTF-8 文本字节跨度解析为64 位有符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToInt64FromUtf8( ReadOnlySpan<byte> input, out long result ) {
        return ByteSpanParser.TryParse<long>( input, out result );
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
    /// 尝试将泛型输入转换为64 位无符号整数
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    [EnumParse]
    public static bool TryToUInt64<T>( T input, out ulong result ) {
        result = default;
        if( default( T ) is null && EqualityComparer<T>.Default.Equals( input, default ) )
            return false;
        if( typeof( T ) == typeof( ulong ) )
            return TryAssignValue( (ulong?)(GenericTypeConverter.ToULong( input )), out result );
        if( typeof( T ) == typeof( ulong? ) )
            return TryAssignValue( (ulong?)(GenericTypeConverter.ToNullableULong( input ).Value), out result );
        if( typeof( T ) == typeof( int ) ) {
            int value = GenericTypeConverter.ToInt( input );
            return TryAssignValue( (ulong?)(ConvertToULong( value )), out result );
        }
        if( typeof( T ) == typeof( int? ) ) {
            int value = GenericTypeConverter.ToNullableInt( input ).Value;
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
        if( TypeMeta<T>.IsEnum )
            return TryAssignValue( (ulong?)(EnumParser.GetULongValue( input )), out result );
        if( typeof( T ).IsValueType == false )
            return TryAssignValue( (ulong?)(( TryToUInt64( (object)input, out ulong parsedValue19 ) ? (ulong?)parsedValue19 : null )), out result );
        return TryAssignValue( (ulong?)(ToULongOrNullRest( input )), out result );
    }

    /// <summary>
    /// 尝试将装箱对象转换为64 位无符号整数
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
    /// 尝试将字符串转换为64 位无符号整数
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
    /// 尝试将字符跨度转换为64 位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToUInt64( ReadOnlySpan<char> input, out ulong result ) {
        result = default;
        return TryAssignValue( (ulong?)(CharSpanParser.TryParse<ulong>( input, out ulong parsed ) ? parsed : null), out result );
    }

    /// <summary>
    /// 尝试将二进制字节跨度按端序读取为64 位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序</param>
    /// <param name="result">转换结果</param>
    public static bool TryToUInt64( ReadOnlySpan<byte> input, bool isLittleEndian, out ulong result ) {
        result = default;
        return TryAssignValue( (ulong?)(BufferConvert.ReadUInt64OrNull( input, isLittleEndian )), out result );
    }

    /// <summary>
    /// 尝试将 UTF-8 文本字节跨度解析为64 位无符号整数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToUInt64FromUtf8( ReadOnlySpan<byte> input, out ulong result ) {
        return ByteSpanParser.TryParse<ulong>( input, out result );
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
    /// 尝试将泛型输入转换为单精度浮点数
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    [EnumParse]
    public static bool TryToSingle<T>( T input, out float result ) {
        return TryToSingle( input, null, out result );
    }

    /// <summary>
    /// 尝试将装箱对象转换为单精度浮点数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToSingle( object input, out float result ) {
        return TryToSingle( input, null, out result );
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
    /// 尝试将字符跨度转换为单精度浮点数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToSingle( ReadOnlySpan<char> input, out float result ) {
        return TryToSingle( input, null, out result );
    }

    /// <summary>
    /// 尝试将二进制字节跨度按端序读取为单精度浮点数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序</param>
    /// <param name="result">转换结果</param>
    public static bool TryToSingle( ReadOnlySpan<byte> input, bool isLittleEndian, out float result ) {
        return TryToSingle( input, isLittleEndian, null, out result );
    }

    /// <summary>
    /// 尝试将 UTF-8 文本字节跨度解析为单精度浮点数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToSingleFromUtf8( ReadOnlySpan<byte> input, out float result ) {
        return ByteSpanParser.TryParse<float>( input, out result );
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
        if( default( T ) is null && EqualityComparer<T>.Default.Equals( input, default ) )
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
            double number = GenericTypeConverter.ToNullableDouble( input ).Value;
            value = ConvertToFloat( number );
        } else if( typeof( T ) == typeof( int ) ) {
            value = GenericTypeConverter.ToInt( input );
        } else if( typeof( T ) == typeof( int? ) ) {
            value = GenericTypeConverter.ToNullableInt( input ).Value;
        } else if( typeof( T ) == typeof( char ) ) {
            value = ConvertToFloat( GenericTypeConverter.ToChar( input ) );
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
    public static bool TryToSingle( ReadOnlySpan<byte> input, bool isLittleEndian, int? digits, out float result ) {
        result = default;
        float? parsedValue = BufferConvert.ReadSingleOrNull( input, isLittleEndian );
        return TryAssignValue( (float?)(Rounding( parsedValue, digits )), out result );
    }
    #endregion

    #region TryToDouble

    /// <summary>
    /// 尝试将泛型输入转换为双精度浮点数
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    [EnumParse]
    public static bool TryToDouble<T>( T input, out double result ) {
        return TryToDouble( input, null, out result );
    }

    /// <summary>
    /// 尝试将装箱对象转换为双精度浮点数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToDouble( object input, out double result ) {
        return TryToDouble( input, null, out result );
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
    /// 尝试将字符跨度转换为双精度浮点数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToDouble( ReadOnlySpan<char> input, out double result ) {
        return TryToDouble( input, null, out result );
    }

    /// <summary>
    /// 尝试将二进制字节跨度按端序读取为双精度浮点数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序</param>
    /// <param name="result">转换结果</param>
    public static bool TryToDouble( ReadOnlySpan<byte> input, bool isLittleEndian, out double result ) {
        return TryToDouble( input, isLittleEndian, null, out result );
    }

    /// <summary>
    /// 尝试将 UTF-8 文本字节跨度解析为双精度浮点数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToDoubleFromUtf8( ReadOnlySpan<byte> input, out double result ) {
        return ByteSpanParser.TryParse<double>( input, out result );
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
        if( default( T ) is null && EqualityComparer<T>.Default.Equals( input, default ) )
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
            value = GenericTypeConverter.ToNullableInt( input ).Value;
        } else if( typeof( T ) == typeof( char ) ) {
            value = ConvertToDouble( GenericTypeConverter.ToChar( input ) );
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
    public static bool TryToDouble( ReadOnlySpan<byte> input, bool isLittleEndian, int? digits, out double result ) {
        result = default;
        double? parsedValue = BufferConvert.ReadDoubleOrNull( input, isLittleEndian );
        return TryAssignValue( (double?)(Rounding( parsedValue, digits )), out result );
    }
    #endregion

    #region TryToDecimal

    /// <summary>
    /// 尝试将泛型输入转换为十进制数
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    [EnumParse]
    public static bool TryToDecimal<T>( T input, out decimal result ) {
        return TryToDecimal( input, null, out result );
    }

    /// <summary>
    /// 尝试将装箱对象转换为十进制数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToDecimal( object input, out decimal result ) {
        return TryToDecimal( input, null, out result );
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
    /// 尝试将字符跨度转换为十进制数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToDecimal( ReadOnlySpan<char> input, out decimal result ) {
        return TryToDecimal( input, null, out result );
    }

    /// <summary>
    /// 尝试将二进制字节跨度按端序读取为十进制数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序</param>
    /// <param name="result">转换结果</param>
    public static bool TryToDecimal( ReadOnlySpan<byte> input, bool isLittleEndian, out decimal result ) {
        return TryToDecimal( input, isLittleEndian, null, out result );
    }

    /// <summary>
    /// 尝试将 UTF-8 文本字节跨度解析为十进制数
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToDecimalFromUtf8( ReadOnlySpan<byte> input, out decimal result ) {
        return ByteSpanParser.TryParse<decimal>( input, out result );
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
    /// 将float转换为decimal?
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
    /// 将double转换为decimal?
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
        if( default( T ) is null && EqualityComparer<T>.Default.Equals( input, default ) )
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
            double number = GenericTypeConverter.ToNullableDouble( input ).Value;
            value = ConvertToDecimal( number );
        } else if( typeof( T ) == typeof( string ) ) {
            string text = GenericTypeConverter.ToString( input );
            value = ParseOrDefault<decimal?>( text );
        } else if( typeof( T ) == typeof( int ) ) {
            value = GenericTypeConverter.ToInt( input );
        } else if( typeof( T ) == typeof( int? ) ) {
            value = GenericTypeConverter.ToNullableInt( input ).Value;
        } else if( typeof( T ) == typeof( char ) ) {
            value = ConvertToDecimal( GenericTypeConverter.ToChar( input ) );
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
        return TryAssignValue( (decimal?)(CharSpanParser.TryParseDecimal( input, out decimal value ) ? Rounding( value, digits ) : null), out result );
    }

    /// <summary>
    /// 尝试转换输入并按指定小数位四舍五入
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="digits">保留的小数位数,值为 null 时保持原值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToDecimal( ReadOnlySpan<char> input, int? digits, out decimal result ) {
        result = default;
        return TryAssignValue( (decimal?)(CharSpanParser.TryParseDecimal( input, out decimal value ) ? Rounding( value, digits ) : null), out result );
    }

    /// <summary>
    /// 尝试转换输入并按指定小数位四舍五入
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序</param>
    /// <param name="digits">保留的小数位数,值为 null 时保持原值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToDecimal( ReadOnlySpan<byte> input, bool isLittleEndian, int? digits, out decimal result ) {
        result = default;
        decimal? parsedValue = BufferConvert.ReadDecimalOrNull( input, isLittleEndian );
        return TryAssignValue( (decimal?)(Rounding( parsedValue, digits )), out result );
    }
    #endregion

    #region TryToDateTime

    /// <summary>
    /// 尝试将泛型输入转换为日期时间
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    [EnumParse]
    public static bool TryToDateTime<T>( T input, out DateTime result ) {
        result = default;
        if( default( T ) is null && EqualityComparer<T>.Default.Equals( input, default ) )
            return false;
        if( typeof( T ) == typeof( DateTime ) )
            return TryAssignValue( (DateTime?)(GenericTypeConverter.ToDateTime( input )), out result );
        if( typeof( T ) == typeof( DateTime? ) )
            return TryAssignValue( (DateTime?)(GenericTypeConverter.ToNullableDateTime( input )), out result );
        if( typeof( T ) == typeof( string ) ) {
            string value = GenericTypeConverter.ToString( input );
            return TryAssignValue( (DateTime?)(ParseOrDefault<DateTime?>( value )), out result );
        }
        if( typeof( T ) == typeof( long ) )
            return TryAssignValue( (DateTime?)(ConvertToDateTime( GenericTypeConverter.ToLong( input ) )), out result );
        if( typeof( T ) == typeof( long? ) )
            return TryAssignValue( (DateTime?)(ConvertToDateTime( GenericTypeConverter.ToNullableLong( input ).Value )), out result );
        if( typeof( T ) == typeof( int ) )
            return TryAssignValue( (DateTime?)(ConvertToDateTime( GenericTypeConverter.ToInt( input ) )), out result );
        if( typeof( T ) == typeof( int? ) )
            return TryAssignValue( (DateTime?)(ConvertToDateTime( GenericTypeConverter.ToNullableInt( input ).Value )), out result );
        if( typeof( T ) == typeof( uint ) )
            return TryAssignValue( (DateTime?)(ConvertToDateTime( GenericTypeConverter.ToUInt( input ) )), out result );
        if( typeof( T ) == typeof( uint? ) )
            return TryAssignValue( (DateTime?)(ConvertToDateTime( GenericTypeConverter.ToNullableUInt( input ).Value )), out result );
        if( typeof( T ) == typeof( char ) )
            return TryAssignValue( (DateTime?)(ConvertToDateTime( (long)GenericTypeConverter.ToChar( input ) )), out result );
        if( typeof( T ) == typeof( DateTimeOffset ) || typeof( T ) == typeof( DateOnly ) )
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
    /// 尝试将装箱对象转换为日期时间
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToDateTime( object input, out DateTime result ) {
        result = default;
        if( input == null )
            return false;
        Type type = input.GetType();
        if( type == typeof( DateTime ) )
            return TryAssignValue( (DateTime?)((DateTime)input), out result );
        if( type == typeof( DateTimeOffset ) )
            return TryAssignValue( (DateTime?)(( (DateTimeOffset)input ).DateTime), out result );
        if( type == typeof( DateOnly ) )
            return TryAssignValue( (DateTime?)(( (DateOnly)input ).ToDateTime( TimeOnly.MinValue )), out result );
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
    /// 尝试将字符跨度转换为日期时间
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToDateTime( ReadOnlySpan<char> input, out DateTime result ) {
        result = default;
        return TryAssignValue( (DateTime?)(CharSpanParser.TryParse<DateTime>( input, out DateTime parsed ) ? parsed : null), out result );
    }

    /// <summary>
    /// 尝试将二进制字节跨度按端序读取为日期时间
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序</param>
    /// <param name="result">转换结果</param>
    public static bool TryToDateTime( ReadOnlySpan<byte> input, bool isLittleEndian, out DateTime result ) {
        result = default;
        return TryAssignValue( (DateTime?)(BufferConvert.ReadDateTimeOrNull( input, isLittleEndian )), out result );
    }

    /// <summary>
    /// 尝试将 UTF-8 文本字节跨度解析为日期时间
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToDateTimeFromUtf8( ReadOnlySpan<byte> input, out DateTime result ) {
        return ByteSpanParser.TryParse<DateTime>( input, out result );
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
    /// 尝试将泛型输入转换为Guid
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    [EnumParse]
    public static bool TryToGuid<T>( T input, out Guid result ) {
        result = default;
        if( default( T ) is null && EqualityComparer<T>.Default.Equals( input, default ) )
            return false;
        if( typeof( T ) == typeof( Guid ) )
            return TryAssignValue( (Guid?)(GenericTypeConverter.ToGuid( input )), out result );
        if( typeof( T ) == typeof( Guid? ) )
            return TryAssignValue( (Guid?)(GenericTypeConverter.ToNullableGuid( input )), out result );
        if( typeof( T ) == typeof( string ) ) {
            string value = GenericTypeConverter.ToString( input );
            return TryAssignValue( (Guid?)(CharSpanParser.ParseGuidOrNull( value )), out result );
        }
        if( typeof( T ) == typeof( char ) ) {
            char value = GenericTypeConverter.ToChar( input );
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
    /// 尝试将装箱对象转换为Guid
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToGuid( object input, out Guid result ) {
        result = default;
        if( input == null )
            return false;
        Type type = input.GetType();
        if( type == typeof( Guid ) )
            return TryAssignValue( (Guid?)((Guid)input), out result );
        if( type == typeof( string ) )
            return TryAssignValue( (Guid?)(ParseOrDefault<Guid?>( (string)input )), out result );
        if( type.IsEnum ) {
            Int128? value = EnumParser.GetNumericValueFromObject( input );
            return TryAssignValue( (Guid?)(value.HasValue ? new Guid( unchecked( (uint)value.Value ), 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 ) : null), out result );
        }
        return TryAssignValue( (Guid?)(ToGuidOrNullFromObjectRest( type, input )), out result );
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
        return TryAssignValue( (Guid?)(CharSpanParser.ParseGuidOrNull( input )), out result );
    }

    /// <summary>
    /// 尝试将字符跨度转换为Guid
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToGuid( ReadOnlySpan<char> input, out Guid result ) {
        result = default;
        return TryAssignValue( (Guid?)(CharSpanParser.ParseGuidOrNull( input )), out result );
    }

    /// <summary>
    /// 尝试将二进制字节跨度按端序读取为Guid
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序</param>
    /// <param name="result">转换结果</param>
    public static bool TryToGuid( ReadOnlySpan<byte> input, bool isLittleEndian, out Guid result ) {
        result = default;
        return TryAssignValue( (Guid?)(BufferConvert.ReadGuidOrNull( input, isLittleEndian )), out result );
    }

    /// <summary>
    /// 尝试将 UTF-8 文本字节跨度解析为Guid
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToGuidFromUtf8( ReadOnlySpan<byte> input, out Guid result ) {
        return ByteSpanParser.TryParse<Guid>( input, out result );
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
    /// 尝试将泛型输入转换为时间跨度
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    [EnumParse]
    public static bool TryToTimeSpan<T>( T input, out TimeSpan result ) {
        result = default;
        if( typeof( T ) == typeof( string ) ) {
            return TryToTimeSpan( GenericTypeConverter.ToString( input ), out result );
        }
        if( typeof( T ) == typeof( TimeSpan ) ) {
            result = GenericTypeConverter.ToTimeSpan( input );
            return true;
        }
        if( typeof( T ) == typeof( long ) ) {
            result = new TimeSpan( GenericTypeConverter.ToLong( input ) );
            return true;
        }
        if( typeof( T ) == typeof( int ) ) {
            result = new TimeSpan( GenericTypeConverter.ToInt( input ) );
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
    /// 尝试将装箱对象转换为时间跨度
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

    /// <summary>
    /// 尝试将字符跨度转换为时间跨度
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToTimeSpan( ReadOnlySpan<char> input, out TimeSpan result ) {
        result = default;
        return TryAssignValue( (TimeSpan?)(TimeSpanParser.TryParse( input, out TimeSpan parsedValue ) ? parsedValue : null), out result );
    }

    /// <summary>
    /// 尝试将二进制字节跨度按端序读取为时间跨度
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序</param>
    /// <param name="result">转换结果</param>
    public static bool TryToTimeSpan( ReadOnlySpan<byte> input, bool isLittleEndian, out TimeSpan result ) {
        result = default;
        long? ticks = BufferConvert.ReadInt64OrNull( input, isLittleEndian );
        return TryAssignValue( (TimeSpan?)(ticks.HasValue ? new TimeSpan( ticks.Value ) : null), out result );
    }

    /// <summary>
    /// 尝试将 UTF-8 文本字节跨度解析为时间跨度
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToTimeSpanFromUtf8( ReadOnlySpan<byte> input, out TimeSpan result ) {
        return ByteSpanParser.TryParse<TimeSpan>( input, out result );
    }

    #endregion

    #region TryToDateTimeOffset

    /// <summary>
    /// 尝试将泛型输入转换为带偏移时间
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    [EnumParse]
    public static bool TryToDateTimeOffset<T>( T input, out DateTimeOffset result ) {
        result = default;
        if( typeof( T ) == typeof( string ) ) {
            return TryToDateTimeOffset( GenericTypeConverter.ToString( input ), out result );
        }
        if( typeof( T ) == typeof( DateTimeOffset ) ) {
            result = GenericTypeConverter.ToDateTimeOffset( input );
            return true;
        }
        if( typeof( T ) == typeof( DateTime ) ) {
            result = new DateTimeOffset( GenericTypeConverter.ToDateTime( input ) );
            return true;
        }
        if( typeof( T ) == typeof( DateOnly ) ) {
            result = new DateTimeOffset( GenericTypeConverter.ToDateOnly( input ).ToDateTime( TimeOnly.MinValue ) );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 尝试将装箱对象转换为带偏移时间
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToDateTimeOffset( object input, out DateTimeOffset result ) {
        result = default;
        if( input == null )
            return false;
        if( input is DateTimeOffset offset )
            return TryAssignValue( (DateTimeOffset?)(offset), out result );
        if( input is DateTime dateTime )
            return TryAssignValue( (DateTimeOffset?)(new DateTimeOffset( dateTime )), out result );
        if( input is DateOnly dateOnly )
            return TryAssignValue( (DateTimeOffset?)(new DateTimeOffset( dateOnly.ToDateTime( TimeOnly.MinValue ) )), out result );
        if( input is string text )
            return TryAssignValue( (DateTimeOffset?)(ParseOrDefault<DateTimeOffset?>( text )), out result );
        return false;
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

    /// <summary>
    /// 尝试将字符跨度转换为带偏移时间
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToDateTimeOffset( ReadOnlySpan<char> input, out DateTimeOffset result ) {
        result = default;
        return TryAssignValue( (DateTimeOffset?)(CharSpanParser.TryParse<DateTimeOffset>( input, out DateTimeOffset parsedValue ) ? parsedValue : null), out result );
    }

    /// <summary>
    /// 尝试将 UTF-8 文本字节跨度解析为带偏移时间
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToDateTimeOffsetFromUtf8( ReadOnlySpan<byte> input, out DateTimeOffset result ) {
        return ByteSpanParser.TryParse<DateTimeOffset>( input, out result );
    }

    #endregion

    #region TryToDateOnly

    /// <summary>
    /// 尝试将泛型输入转换为日期
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    [EnumParse]
    public static bool TryToDateOnly<T>( T input, out DateOnly result ) {
        result = default;
        if( typeof( T ) == typeof( string ) ) {
            return TryToDateOnly( GenericTypeConverter.ToString( input ), out result );
        }
        if( typeof( T ) == typeof( DateOnly ) ) {
            result = GenericTypeConverter.ToDateOnly( input );
            return true;
        }
        if( typeof( T ) == typeof( DateTime ) ) {
            result = DateOnly.FromDateTime( GenericTypeConverter.ToDateTime( input ) );
            return true;
        }
        if( typeof( T ) == typeof( DateTimeOffset ) ) {
            result = DateOnly.FromDateTime( GenericTypeConverter.ToDateTimeOffset( input ).DateTime );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 尝试将装箱对象转换为日期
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
            return TryAssignValue( (DateOnly?)(DateOnly.FromDateTime( dateTime )), out result );
        if( input is DateTimeOffset offset )
            return TryAssignValue( (DateOnly?)(DateOnly.FromDateTime( offset.DateTime )), out result );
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

    /// <summary>
    /// 尝试将字符跨度转换为日期
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToDateOnly( ReadOnlySpan<char> input, out DateOnly result ) {
        result = default;
        return TryAssignValue( (DateOnly?)(CharSpanParser.TryParse<DateOnly>( input, out DateOnly parsedValue ) ? parsedValue : null), out result );
    }

    /// <summary>
    /// 尝试将 UTF-8 文本字节跨度解析为日期
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToDateOnlyFromUtf8( ReadOnlySpan<byte> input, out DateOnly result ) {
        return ByteSpanParser.TryParse<DateOnly>( input, out result );
    }

    #endregion

    #region TryToTimeOnly

    /// <summary>
    /// 尝试将泛型输入转换为时间
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    [EnumParse]
    public static bool TryToTimeOnly<T>( T input, out TimeOnly result ) {
        result = default;
        if( typeof( T ) == typeof( string ) ) {
            return TryToTimeOnly( GenericTypeConverter.ToString( input ), out result );
        }
        if( typeof( T ) == typeof( TimeOnly ) ) {
            result = GenericTypeConverter.ToTimeOnly( input );
            return true;
        }
        if( typeof( T ) == typeof( DateTime ) ) {
            result = TimeOnly.FromDateTime( GenericTypeConverter.ToDateTime( input ) );
            return true;
        }
        if( typeof( T ) == typeof( DateTimeOffset ) ) {
            result = TimeOnly.FromDateTime( GenericTypeConverter.ToDateTimeOffset( input ).DateTime );
            return true;
        }
        if( typeof( T ) == typeof( TimeSpan ) ) {
            TimeSpan span = GenericTypeConverter.ToTimeSpan( input );
            if( span < TimeSpan.Zero || span >= TimeSpan.FromDays( 1 ) )
            return false;
            result = TimeOnly.FromTimeSpan( span );
            return true;
        }
        return false;
    }

    /// <summary>
    /// 尝试将装箱对象转换为时间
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
            return TryAssignValue( (TimeOnly?)(TimeOnly.FromDateTime( dateTime )), out result );
        if( input is DateTimeOffset offset )
            return TryAssignValue( (TimeOnly?)(TimeOnly.FromDateTime( offset.DateTime )), out result );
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

    /// <summary>
    /// 尝试将字符跨度转换为时间
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToTimeOnly( ReadOnlySpan<char> input, out TimeOnly result ) {
        result = default;
        return TryAssignValue( (TimeOnly?)(CharSpanParser.TryParse<TimeOnly>( input, out TimeOnly parsedValue ) ? parsedValue : null), out result );
    }

    /// <summary>
    /// 尝试将 UTF-8 文本字节跨度解析为时间
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToTimeOnlyFromUtf8( ReadOnlySpan<byte> input, out TimeOnly result ) {
        return ByteSpanParser.TryParse<TimeOnly>( input, out result );
    }

    #endregion

    #region TryToChar

    /// <summary>
    /// 尝试将泛型输入转换为字符
    /// </summary>
    /// <typeparam name="T">输入类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    [EnumParse]
    public static bool TryToChar<T>( T input, out char result ) {
        result = default;
        if( typeof( T ) == typeof( string ) ) {
            return TryToChar( GenericTypeConverter.ToString( input ), out result );
        }
        if( typeof( T ) == typeof( char ) ) {
            result = GenericTypeConverter.ToChar( input );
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
    /// 尝试将装箱对象转换为字符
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

    /// <summary>
    /// 尝试将字符跨度转换为字符
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToChar( ReadOnlySpan<char> input, out char result ) {
        result = default;
        return TryAssignValue( (char?)(CharSpanParser.TryParse<char>( input, out char parsedValue ) ? parsedValue : null), out result );
    }

    /// <summary>
    /// 尝试将 UTF-8 文本字节跨度解析为字符
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToCharFromUtf8( ReadOnlySpan<byte> input, out char result ) {
        return ByteSpanParser.TryParse<char>( input, out result );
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
    [EnumParse]
    public static bool TryToBytes<T>( T input, bool isLittleEndian, out byte[] result ) {
        result = ToBytesCore( input, isLittleEndian );
        if( result == null )
            return false;
        return true;
    }

    /// <summary>
    /// 按输入类型写出字节数组
    /// </summary>
    private static byte[] ToBytesCore<T>( T input, bool isLittleEndian ) {
        if( default( T ) is null && EqualityComparer<T>.Default.Equals( input, default ) )
            return null;
        if( typeof( T ) == typeof( byte[] ) )
            return GenericTypeConverter.ToByteArray( input );
        if( typeof( T ) == typeof( bool ) ) {
            bool value = GenericTypeConverter.ToBool( input );
            return BufferConvert.ToBytes( value );
        }
        if( typeof( T ) == typeof( bool? ) ) {
            bool? nullableValue = GenericTypeConverter.ToNullableBool( input );
            return BufferConvert.ToBytes( nullableValue.Value );
        }
        if( typeof( T ) == typeof( byte ) ) {
            byte value = GenericTypeConverter.ToByte( input );
            return BufferConvert.ToBytes( value );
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
        if( typeof( T ) == typeof( int ) ) {
            int value = GenericTypeConverter.ToInt( input );
            return BufferConvert.ToBytes( value, isLittleEndian );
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
        if( typeof( T ) == typeof( long ) ) {
            long value = GenericTypeConverter.ToLong( input );
            return BufferConvert.ToBytes( value, isLittleEndian );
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
        if( typeof( T ) == typeof( string ) ) {
            string value = GenericTypeConverter.ToString( input );
            return BufferConvert.ToBytes( value );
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
        result = new List<T>();
        if( input.IsEmpty )
            return true;
        int startIndex = 0;
        while( startIndex <= input.Length ) {
            ReadOnlySpan<char> remaining = input.Slice( startIndex );
            int commaIndex = remaining.IndexOf( ',' );
            ReadOnlySpan<char> segment = commaIndex < 0 ? remaining : remaining.Slice( 0, commaIndex );
            if( SpanCleaner.Clean( segment ).IsEmpty == false && CharSpanParser.TryParse<T>( segment, out var value ) )
                result.Add( value );
            if( commaIndex < 0 )
                break;
            startIndex += commaIndex + 1;
        }
        return true;
    }

    #endregion

    #region TryToBase64

    /// <summary>
    /// 尝试将字符串编码为 base64 字符串
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryToBase64( string input, out string result ) {
        result = string.Empty;
        if( string.IsNullOrWhiteSpace( input ) )
            return true;
        result = System.Convert.ToBase64String( Encoding.UTF8.GetBytes( input ) );
        return true;
    }

    #endregion

    #region 辅助操作

    /// <summary>
    /// 解析指定类型,失败返回默认值
    /// </summary>
    private static T ParseOrDefault<T>( ReadOnlySpan<char> input ) {
        CharSpanParser.TryParse<T>( input, out var result );
        return result;
    }

    #endregion
}
