namespace SafeConverter;

/// <summary>
/// 类型转换 - 可判失败的 TryTo 与 ToOrNull 入口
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
            // 同型 byte[] 已由 input is T 提前返回,这里只处理文本
            if( input is string text ) {
                result = GenericTypeConverter.FromByteArray<T>( BufferConvert.ToBytes( text ) );
                return true;
            }
            return false;
        }
        if( TypeMeta<T>.IsEnum )
            return TryToEnum( input, out result );
        if( targetType == typeof( bool ) ) {
            bool? value = ToBoolOrNullFromObject( input );
            return TryAssign( value, out result );
        }
        if( targetType == typeof( bool? ) ) {
            bool? value = ToBoolOrNullFromObject( input );
            result = (T)(object)value;
            return value.HasValue;
        }
        if( targetType == typeof( int ) ) {
            int? value = ToIntOrNullFromObject( input );
            return TryAssign( value, out result );
        }
        if( targetType == typeof( int? ) ) {
            int? value = ToIntOrNullFromObject( input );
            result = (T)(object)value;
            return value.HasValue;
        }
        if( targetType == typeof( long ) ) {
            long? value = ToLongOrNullFromObject( input );
            return TryAssign( value, out result );
        }
        if( targetType == typeof( long? ) ) {
            long? value = ToLongOrNullFromObject( input );
            result = (T)(object)value;
            return value.HasValue;
        }
        if( targetType == typeof( double ) ) {
            double? value = ToDoubleOrNullFromObject( input );
            return TryAssign( value, out result );
        }
        if( targetType == typeof( double? ) ) {
            double? value = ToDoubleOrNullFromObject( input );
            result = (T)(object)value;
            return value.HasValue;
        }
        if( targetType == typeof( decimal ) ) {
            decimal? value = ToDecimalOrNullFromObject( input );
            return TryAssign( value, out result );
        }
        if( targetType == typeof( decimal? ) ) {
            decimal? value = ToDecimalOrNullFromObject( input );
            result = (T)(object)value;
            return value.HasValue;
        }
        if( targetType == typeof( float ) ) {
            float? value = ToFloatOrNullFromObject( input );
            return TryAssign( value, out result );
        }
        if( targetType == typeof( float? ) ) {
            float? value = ToFloatOrNullFromObject( input );
            result = (T)(object)value;
            return value.HasValue;
        }
        if( targetType == typeof( byte ) ) {
            byte? value = ToByteOrNullFromObject( input );
            return TryAssign( value, out result );
        }
        if( targetType == typeof( byte? ) ) {
            byte? value = ToByteOrNullFromObject( input );
            result = (T)(object)value;
            return value.HasValue;
        }
        if( targetType == typeof( sbyte ) ) {
            sbyte? value = ToSByteOrNullFromObject( input );
            return TryAssign( value, out result );
        }
        if( targetType == typeof( sbyte? ) ) {
            sbyte? value = ToSByteOrNullFromObject( input );
            result = (T)(object)value;
            return value.HasValue;
        }
        if( targetType == typeof( short ) ) {
            short? value = ToShortOrNullFromObject( input );
            return TryAssign( value, out result );
        }
        if( targetType == typeof( short? ) ) {
            short? value = ToShortOrNullFromObject( input );
            result = (T)(object)value;
            return value.HasValue;
        }
        if( targetType == typeof( ushort ) ) {
            ushort? value = ToUShortOrNullFromObject( input );
            return TryAssign( value, out result );
        }
        if( targetType == typeof( ushort? ) ) {
            ushort? value = ToUShortOrNullFromObject( input );
            result = (T)(object)value;
            return value.HasValue;
        }
        if( targetType == typeof( uint ) ) {
            uint? value = ToUIntOrNullFromObject( input );
            return TryAssign( value, out result );
        }
        if( targetType == typeof( uint? ) ) {
            uint? value = ToUIntOrNullFromObject( input );
            result = (T)(object)value;
            return value.HasValue;
        }
        if( targetType == typeof( ulong ) ) {
            ulong? value = ToULongOrNullFromObject( input );
            return TryAssign( value, out result );
        }
        if( targetType == typeof( ulong? ) ) {
            ulong? value = ToULongOrNullFromObject( input );
            result = (T)(object)value;
            return value.HasValue;
        }
        if( targetType == typeof( DateTime ) ) {
            DateTime? value = ToDateTimeOrNullFromObject( input );
            return TryAssign( value, out result );
        }
        if( targetType == typeof( DateTime? ) ) {
            DateTime? value = ToDateTimeOrNullFromObject( input );
            result = (T)(object)value;
            return value.HasValue;
        }
        if( targetType == typeof( Guid ) ) {
            Guid? value = ToGuidOrNullFromObject( input );
            return TryAssign( value, out result );
        }
        if( targetType == typeof( Guid? ) ) {
            Guid? value = ToGuidOrNullFromObject( input );
            result = (T)(object)value;
            return value.HasValue;
        }
        if( targetType == typeof( char ) ) {
            return TryToChar( input, out result );
        }
        if( targetType == typeof( char? ) ) {
            char? value = ToCharOrNullFromObject( input );
            result = (T)(object)value;
            return value.HasValue;
        }
        if( targetType == typeof( TimeSpan ) ) {
            TimeSpan? value = ToTimeSpanOrNullFromObject( input );
            return TryAssign( value, out result );
        }
        if( targetType == typeof( TimeSpan? ) ) {
            TimeSpan? value = ToTimeSpanOrNullFromObject( input );
            result = (T)(object)value;
            return value.HasValue;
        }
        if( targetType == typeof( DateTimeOffset ) ) {
            DateTimeOffset? value = ToDateTimeOffsetOrNullFromObject( input );
            return TryAssign( value, out result );
        }
        if( targetType == typeof( DateTimeOffset? ) ) {
            DateTimeOffset? value = ToDateTimeOffsetOrNullFromObject( input );
            result = (T)(object)value;
            return value.HasValue;
        }
        if( targetType == typeof( DateOnly ) ) {
            DateOnly? value = ToDateOnlyOrNullFromObject( input );
            return TryAssign( value, out result );
        }
        if( targetType == typeof( DateOnly? ) ) {
            DateOnly? value = ToDateOnlyOrNullFromObject( input );
            result = (T)(object)value;
            return value.HasValue;
        }
        if( targetType == typeof( TimeOnly ) ) {
            TimeOnly? value = ToTimeOnlyOrNullFromObject( input );
            return TryAssign( value, out result );
        }
        if( targetType == typeof( TimeOnly? ) ) {
            TimeOnly? value = ToTimeOnlyOrNullFromObject( input );
            result = (T)(object)value;
            return value.HasValue;
        }
        return false;
    }

    /// <summary>
    /// 尝试转换字符跨度为目标类型
    /// </summary>
    /// <typeparam name="T">目标类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">转换结果</param>
    public static bool TryTo<T>( ReadOnlySpan<char> input, out T result ) {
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
        if( input is null )
            return false;
        return TryTo( (object)input, out result );
    }

    /// <summary>
    /// 转换为目标类型,失败时返回 default/null
    /// </summary>
    /// <typeparam name="T">目标类型</typeparam>
    /// <param name="input">输入值</param>
    public static T ToOrNull<T>( object input ) {
        return TryTo<T>( input, out T result ) ? result : default;
    }

    /// <summary>
    /// 尝试将输入转换为枚举,存在元数据时校验已定义值或合法 Flags 组合
    /// </summary>
    private static bool TryToEnum<T>( object input, out T result ) {
        result = default;
        if( input is string text )
            return EnumParser.TryParse<T>( text, out result );
        Int128? raw = EnumHelper.GetRawValueFromObject( input );
        if( raw.HasValue == false )
            return false;
        return EnumHelper.TryParseRaw( raw.Value, out result );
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

    #endregion
}
