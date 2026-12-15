namespace SafeConverter;

/// <summary>
/// 泛型类型转换器
/// </summary>
public static class GenericTypeConverter {

    #region byte

    /// <summary>
    /// 将 byte 转换为泛型
    /// </summary>
    public static T FromByte<T>( byte value ) {
        if ( typeof( T ) == typeof( byte ) )
            return Unsafe.As<byte, T>( ref value );
        if ( typeof( T ) == typeof( byte? ) ) {
            byte? nullableValue = value;
            return Unsafe.As<byte?, T>( ref nullableValue );
        }
        throw Unsupported( typeof( byte ), typeof( T ) );
    }

    /// <summary>
    /// 将泛型转换为 byte
    /// </summary>
    public static byte ToByte<T>( T value ) {
        if ( typeof( T ) == typeof( byte ) )
            return Unsafe.As<T, byte>( ref value );
        throw Unsupported( typeof( T ), typeof( byte ) );
    }

    /// <summary>
    /// 将泛型转换为 byte?
    /// </summary>
    public static byte? ToNullableByte<T>( T value ) {
        if ( typeof( T ) == typeof( byte? ) )
            return Unsafe.As<T, byte?>( ref value );
        throw Unsupported( typeof( T ), typeof( byte? ) );
    }

    /// <summary>
    /// 构造不支持转换异常
    /// </summary>
    private static Exception Unsupported( Type from, Type to ) {
        return new NotSupportedException( $"不支持将 {from.Name} 转换为类型 {to.Name}" );
    }

    #endregion

    #region sbyte

    /// <summary>
    /// 将 sbyte 转换为泛型
    /// </summary>
    public static T FromSByte<T>( sbyte value ) {
        if ( typeof( T ) == typeof( sbyte ) )
            return Unsafe.As<sbyte, T>( ref value );
        if ( typeof( T ) == typeof( sbyte? ) ) {
            sbyte? nullableValue = value;
            return Unsafe.As<sbyte?, T>( ref nullableValue );
        }
        throw Unsupported( typeof( sbyte ), typeof( T ) );
    }

    /// <summary>
    /// 将泛型转换为 sbyte
    /// </summary>
    public static sbyte ToSByte<T>( T value ) {
        if ( typeof( T ) == typeof( sbyte ) )
            return Unsafe.As<T, sbyte>( ref value );
        throw Unsupported( typeof( T ), typeof( sbyte ) );
    }

    /// <summary>
    /// 将泛型转换为 sbyte?
    /// </summary>
    public static sbyte? ToNullableSByte<T>( T value ) {
        if ( typeof( T ) == typeof( sbyte? ) )
            return Unsafe.As<T, sbyte?>( ref value );
        throw Unsupported( typeof( T ), typeof( sbyte? ) );
    }

    #endregion

    #region short

    /// <summary>
    /// 将 short 转换为泛型
    /// </summary>
    public static T FromShort<T>( short value ) {
        if ( typeof( T ) == typeof( short ) )
            return Unsafe.As<short, T>( ref value );
        if ( typeof( T ) == typeof( short? ) ) {
            short? nullableValue = value;
            return Unsafe.As<short?, T>( ref nullableValue );
        }
        throw Unsupported( typeof( short ), typeof( T ) );
    }

    /// <summary>
    /// 将泛型转换为 short
    /// </summary>
    public static short ToShort<T>( T value ) {
        if ( typeof( T ) == typeof( short ) )
            return Unsafe.As<T, short>( ref value );
        throw Unsupported( typeof( T ), typeof( short ) );
    }

    /// <summary>
    /// 将泛型转换为 short?
    /// </summary>
    public static short? ToNullableShort<T>( T value ) {
        if ( typeof( T ) == typeof( short? ) )
            return Unsafe.As<T, short?>( ref value );
        throw Unsupported( typeof( T ), typeof( short? ) );
    }

    #endregion

    #region ushort

    /// <summary>
    /// 将 ushort 转换为泛型
    /// </summary>
    public static T FromUShort<T>( ushort value ) {
        if ( typeof( T ) == typeof( ushort ) )
            return Unsafe.As<ushort, T>( ref value );
        if ( typeof( T ) == typeof( ushort? ) ) {
            ushort? nullableValue = value;
            return Unsafe.As<ushort?, T>( ref nullableValue );
        }
        throw Unsupported( typeof( ushort ), typeof( T ) );
    }

    /// <summary>
    /// 将泛型转换为 ushort
    /// </summary>
    public static ushort ToUShort<T>( T value ) {
        if ( typeof( T ) == typeof( ushort ) )
            return Unsafe.As<T, ushort>( ref value );
        throw Unsupported( typeof( T ), typeof( ushort ) );
    }

    /// <summary>
    /// 将泛型转换为 ushort?
    /// </summary>
    public static ushort? ToNullableUShort<T>( T value ) {
        if ( typeof( T ) == typeof( ushort? ) )
            return Unsafe.As<T, ushort?>( ref value );
        throw Unsupported( typeof( T ), typeof( ushort? ) );
    }

    #endregion

    #region int

    /// <summary>
    /// 将 int 转换为泛型
    /// </summary>
    public static T FromInt<T>( int value ) {
        if ( typeof( T ) == typeof( int ) )
            return Unsafe.As<int, T>( ref value );
        if ( typeof( T ) == typeof( int? ) ) {
            int? nullableValue = value;
            return Unsafe.As<int?, T>( ref nullableValue );
        }
        throw Unsupported( typeof( int ), typeof( T ) );
    }

    /// <summary>
    /// 将泛型转换为 int
    /// </summary>
    public static int ToInt<T>( T value ) {
        if ( typeof( T ) == typeof( int ) )
            return Unsafe.As<T, int>( ref value );
        throw Unsupported( typeof( T ), typeof( int ) );
    }

    /// <summary>
    /// 将泛型转换为 int?
    /// </summary>
    public static int? ToNullableInt<T>( T value ) {
        if ( typeof( T ) == typeof( int? ) )
            return Unsafe.As<T, int?>( ref value );
        throw Unsupported( typeof( T ), typeof( int? ) );
    }

    #endregion

    #region uint

    /// <summary>
    /// 将 uint 转换为泛型
    /// </summary>
    public static T FromUInt<T>( uint value ) {
        if ( typeof( T ) == typeof( uint ) )
            return Unsafe.As<uint, T>( ref value );
        if ( typeof( T ) == typeof( uint? ) ) {
            uint? nullableValue = value;
            return Unsafe.As<uint?, T>( ref nullableValue );
        }
        throw Unsupported( typeof( uint ), typeof( T ) );
    }

    /// <summary>
    /// 将泛型转换为 uint
    /// </summary>
    public static uint ToUInt<T>( T value ) {
        if ( typeof( T ) == typeof( uint ) )
            return Unsafe.As<T, uint>( ref value );
        throw Unsupported( typeof( T ), typeof( uint ) );
    }

    /// <summary>
    /// 将泛型转换为 uint?
    /// </summary>
    public static uint? ToNullableUInt<T>( T value ) {
        if ( typeof( T ) == typeof( uint? ) )
            return Unsafe.As<T, uint?>( ref value );
        throw Unsupported( typeof( T ), typeof( uint? ) );
    }

    #endregion

    #region long

    /// <summary>
    /// 将 long 转换为泛型
    /// </summary>
    public static T FromLong<T>( long value ) {
        if ( typeof( T ) == typeof( long ) )
            return Unsafe.As<long, T>( ref value );
        if ( typeof( T ) == typeof( long? ) ) {
            long? nullableValue = value;
            return Unsafe.As<long?, T>( ref nullableValue );
        }
        throw Unsupported( typeof( long ), typeof( T ) );
    }

    /// <summary>
    /// 将泛型转换为 long
    /// </summary>
    public static long ToLong<T>( T value ) {
        if ( typeof( T ) == typeof( long ) )
            return Unsafe.As<T, long>( ref value );
        throw Unsupported( typeof( T ), typeof( long ) );
    }

    /// <summary>
    /// 将泛型转换为 long?
    /// </summary>
    public static long? ToNullableLong<T>( T value ) {
        if ( typeof( T ) == typeof( long? ) )
            return Unsafe.As<T, long?>( ref value );
        throw Unsupported( typeof( T ), typeof( long? ) );
    }

    #endregion

    #region ulong

    /// <summary>
    /// 将 ulong 转换为泛型
    /// </summary>
    public static T FromULong<T>( ulong value ) {
        if ( typeof( T ) == typeof( ulong ) )
            return Unsafe.As<ulong, T>( ref value );
        if ( typeof( T ) == typeof( ulong? ) ) {
            ulong? nullableValue = value;
            return Unsafe.As<ulong?, T>( ref nullableValue );
        }
        throw Unsupported( typeof( ulong ), typeof( T ) );
    }

    /// <summary>
    /// 将泛型转换为 ulong
    /// </summary>
    public static ulong ToULong<T>( T value ) {
        if ( typeof( T ) == typeof( ulong ) )
            return Unsafe.As<T, ulong>( ref value );
        throw Unsupported( typeof( T ), typeof( ulong ) );
    }

    /// <summary>
    /// 将泛型转换为 ulong?
    /// </summary>
    public static ulong? ToNullableULong<T>( T value ) {
        if ( typeof( T ) == typeof( ulong? ) )
            return Unsafe.As<T, ulong?>( ref value );
        throw Unsupported( typeof( T ), typeof( ulong? ) );
    }

    #endregion

    #region float

    /// <summary>
    /// 将 float 转换为泛型
    /// </summary>
    public static T FromFloat<T>( float value ) {
        if ( typeof( T ) == typeof( float ) )
            return Unsafe.As<float, T>( ref value );
        if ( typeof( T ) == typeof( float? ) ) {
            float? nullableValue = value;
            return Unsafe.As<float?, T>( ref nullableValue );
        }
        throw Unsupported( typeof( float ), typeof( T ) );
    }

    /// <summary>
    /// 将泛型转换为 float
    /// </summary>
    public static float ToFloat<T>( T value ) {
        if ( typeof( T ) == typeof( float ) )
            return Unsafe.As<T, float>( ref value );
        throw Unsupported( typeof( T ), typeof( float ) );
    }

    /// <summary>
    /// 将泛型转换为 float?
    /// </summary>
    public static float? ToNullableFloat<T>( T value ) {
        if ( typeof( T ) == typeof( float? ) )
            return Unsafe.As<T, float?>( ref value );
        throw Unsupported( typeof( T ), typeof( float? ) );
    }

    #endregion

    #region double

    /// <summary>
    /// 将 double 转换为泛型
    /// </summary>
    public static T FromDouble<T>( double value ) {
        if ( typeof( T ) == typeof( double ) )
            return Unsafe.As<double, T>( ref value );
        if ( typeof( T ) == typeof( double? ) ) {
            double? nullableValue = value;
            return Unsafe.As<double?, T>( ref nullableValue );
        }
        throw Unsupported( typeof( double ), typeof( T ) );
    }

    /// <summary>
    /// 将泛型转换为 double
    /// </summary>
    public static double ToDouble<T>( T value ) {
        if ( typeof( T ) == typeof( double ) )
            return Unsafe.As<T, double>( ref value );
        throw Unsupported( typeof( T ), typeof( double ) );
    }

    /// <summary>
    /// 将泛型转换为 double?
    /// </summary>
    public static double? ToNullableDouble<T>( T value ) {
        if ( typeof( T ) == typeof( double? ) )
            return Unsafe.As<T, double?>( ref value );
        throw Unsupported( typeof( T ), typeof( double? ) );
    }

    #endregion

    #region decimal

    /// <summary>
    /// 将 decimal 转换为泛型
    /// </summary>
    public static T FromDecimal<T>( decimal value ) {
        if ( typeof( T ) == typeof( decimal ) )
            return Unsafe.As<decimal, T>( ref value );
        if ( typeof( T ) == typeof( decimal? ) ) {
            decimal? nullableValue = value;
            return Unsafe.As<decimal?, T>( ref nullableValue );
        }
        throw Unsupported( typeof( decimal ), typeof( T ) );
    }

    /// <summary>
    /// 将泛型转换为 decimal
    /// </summary>
    public static decimal ToDecimal<T>( T value ) {
        if ( typeof( T ) == typeof( decimal ) )
            return Unsafe.As<T, decimal>( ref value );
        throw Unsupported( typeof( T ), typeof( decimal ) );
    }

    /// <summary>
    /// 将泛型转换为 decimal?
    /// </summary>
    public static decimal? ToNullableDecimal<T>( T value ) {
        if ( typeof( T ) == typeof( decimal? ) )
            return Unsafe.As<T, decimal?>( ref value );
        throw Unsupported( typeof( T ), typeof( decimal? ) );
    }

    #endregion

    #region bool

    /// <summary>
    /// 将 bool 转换为泛型
    /// </summary>
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    public static T FromBool<T>( bool value ) {
        if ( typeof( T ) == typeof( bool ) )
            return Unsafe.As<bool, T>( ref value );
        if ( typeof( T ) == typeof( bool? ) ) {
            bool? nullableValue = value;
            return Unsafe.As<bool?, T>( ref nullableValue );
        }
        throw Unsupported( typeof( bool ), typeof( T ) );
    }

    /// <summary>
    /// 将泛型转换为 bool
    /// </summary>
    public static bool ToBool<T>( T value ) {
        if ( typeof( T ) == typeof( bool ) )
            return Unsafe.As<T, bool>( ref value );
        throw Unsupported( typeof( T ), typeof( bool ) );
    }

    /// <summary>
    /// 将泛型转换为 bool?
    /// </summary>
    public static bool? ToNullableBool<T>( T value ) {
        if ( typeof( T ) == typeof( bool? ) )
            return Unsafe.As<T, bool?>( ref value );
        throw Unsupported( typeof( T ), typeof( bool? ) );
    }

    #endregion

    #region char

    /// <summary>
    /// 将 char 转换为泛型
    /// </summary>
    public static T FromChar<T>( char value ) {
        if ( typeof( T ) == typeof( char ) )
            return Unsafe.As<char, T>( ref value );
        if ( typeof( T ) == typeof( char? ) ) {
            char? nullableValue = value;
            return Unsafe.As<char?, T>( ref nullableValue );
        }
        throw Unsupported( typeof( char ), typeof( T ) );
    }

    /// <summary>
    /// 将泛型转换为 char
    /// </summary>
    public static char ToChar<T>( T value ) {
        if ( typeof( T ) == typeof( char ) )
            return Unsafe.As<T, char>( ref value );
        throw Unsupported( typeof( T ), typeof( char ) );
    }

    /// <summary>
    /// 将泛型转换为 char?
    /// </summary>
    public static char? ToNullableChar<T>( T value ) {
        if ( typeof( T ) == typeof( char? ) )
            return Unsafe.As<T, char?>( ref value );
        throw Unsupported( typeof( T ), typeof( char? ) );
    }

    #endregion

    #region Guid

    /// <summary>
    /// 将 Guid 转换为泛型
    /// </summary>
    public static T FromGuid<T>( Guid value ) {
        if ( typeof( T ) == typeof( Guid ) )
            return Unsafe.As<Guid, T>( ref value );
        if ( typeof( T ) == typeof( Guid? ) ) {
            Guid? nullableValue = value;
            return Unsafe.As<Guid?, T>( ref nullableValue );
        }
        throw Unsupported( typeof( Guid ), typeof( T ) );
    }

    /// <summary>
    /// 将泛型转换为 Guid
    /// </summary>
    public static Guid ToGuid<T>( T value ) {
        if ( typeof( T ) == typeof( Guid ) )
            return Unsafe.As<T, Guid>( ref value );
        throw Unsupported( typeof( T ), typeof( Guid ) );
    }

    /// <summary>
    /// 将泛型转换为 Guid?
    /// </summary>
    public static Guid? ToNullableGuid<T>( T value ) {
        if ( typeof( T ) == typeof( Guid? ) )
            return Unsafe.As<T, Guid?>( ref value );
        throw Unsupported( typeof( T ), typeof( Guid? ) );
    }

    #endregion

    #region DateTime

    /// <summary>
    /// 将 DateTime 转换为泛型
    /// </summary>
    public static T FromDateTime<T>( DateTime value ) {
        if ( typeof( T ) == typeof( DateTime ) )
            return Unsafe.As<DateTime, T>( ref value );
        if ( typeof( T ) == typeof( DateTime? ) ) {
            DateTime? nullableValue = value;
            return Unsafe.As<DateTime?, T>( ref nullableValue );
        }
        throw Unsupported( typeof( DateTime ), typeof( T ) );
    }

    /// <summary>
    /// 将泛型转换为 DateTime
    /// </summary>
    public static DateTime ToDateTime<T>( T value ) {
        if ( typeof( T ) == typeof( DateTime ) )
            return Unsafe.As<T, DateTime>( ref value );
        throw Unsupported( typeof( T ), typeof( DateTime ) );
    }

    /// <summary>
    /// 将泛型转换为 DateTime?
    /// </summary>
    public static DateTime? ToNullableDateTime<T>( T value ) {
        if ( typeof( T ) == typeof( DateTime? ) )
            return Unsafe.As<T, DateTime?>( ref value );
        throw Unsupported( typeof( T ), typeof( DateTime? ) );
    }

    #endregion

    #region DateTimeOffset

    /// <summary>
    /// 将 DateTimeOffset 转换为泛型
    /// <typeparam name="T">目标类型</typeparam>
    /// <param name="value">值</param>
    /// </summary>
    public static T FromDateTimeOffset<T>( DateTimeOffset value ) {
        if ( typeof( T ) == typeof( DateTimeOffset ) )
            return Unsafe.As<DateTimeOffset, T>( ref value );
        if ( typeof( T ) == typeof( DateTimeOffset? ) ) {
            DateTimeOffset? nullableValue = value;
            return Unsafe.As<DateTimeOffset?, T>( ref nullableValue );
        }
        throw Unsupported( typeof( DateTimeOffset ), typeof( T ) );
    }

    /// <summary>
    /// 将泛型转换为 DateTimeOffset
    /// </summary>
    public static DateTimeOffset ToDateTimeOffset<T>( T value ) {
        if ( typeof( T ) == typeof( DateTimeOffset ) )
            return Unsafe.As<T, DateTimeOffset>( ref value );
        throw Unsupported( typeof( T ), typeof( DateTimeOffset ) );
    }

    /// <summary>
    /// 将泛型转换为 DateTimeOffset?
    /// </summary>
    public static DateTimeOffset? ToNullableDateTimeOffset<T>( T value ) {
        if ( typeof( T ) == typeof( DateTimeOffset? ) )
            return Unsafe.As<T, DateTimeOffset?>( ref value );
        throw Unsupported( typeof( T ), typeof( DateTimeOffset? ) );
    }

    #endregion

    #region DateOnly

    /// <summary>
    /// 将 DateOnly 转换为泛型
    /// </summary>
    public static T FromDateOnly<T>( DateOnly value ) {
        if ( typeof( T ) == typeof( DateOnly ) )
            return Unsafe.As<DateOnly, T>( ref value );
        if ( typeof( T ) == typeof( DateOnly? ) ) {
            DateOnly? nullableValue = value;
            return Unsafe.As<DateOnly?, T>( ref nullableValue );
        }
        throw Unsupported( typeof( DateOnly ), typeof( T ) );
    }

    /// <summary>
    /// 将泛型转换为 DateOnly
    /// </summary>
    public static DateOnly ToDateOnly<T>( T value ) {
        if ( typeof( T ) == typeof( DateOnly ) )
            return Unsafe.As<T, DateOnly>( ref value );
        throw Unsupported( typeof( T ), typeof( DateOnly ) );
    }

    /// <summary>
    /// 将泛型转换为 DateOnly?
    /// </summary>
    public static DateOnly? ToNullableDateOnly<T>( T value ) {
        if ( typeof( T ) == typeof( DateOnly? ) )
            return Unsafe.As<T, DateOnly?>( ref value );
        throw Unsupported( typeof( T ), typeof( DateOnly? ) );
    }

    #endregion

    #region TimeOnly

    /// <summary>
    /// 将 TimeOnly 转换为泛型
    /// </summary>
    public static T FromTimeOnly<T>( TimeOnly value ) {
        if ( typeof( T ) == typeof( TimeOnly ) )
            return Unsafe.As<TimeOnly, T>( ref value );
        if ( typeof( T ) == typeof( TimeOnly? ) ) {
            TimeOnly? nullableValue = value;
            return Unsafe.As<TimeOnly?, T>( ref nullableValue );
        }
        throw Unsupported( typeof( TimeOnly ), typeof( T ) );
    }

    /// <summary>
    /// 将泛型转换为 TimeOnly
    /// </summary>
    public static TimeOnly ToTimeOnly<T>( T value ) {
        if ( typeof( T ) == typeof( TimeOnly ) )
            return Unsafe.As<T, TimeOnly>( ref value );
        throw Unsupported( typeof( T ), typeof( TimeOnly ) );
    }

    /// <summary>
    /// 将泛型转换为 TimeOnly?
    /// </summary>
    public static TimeOnly? ToNullableTimeOnly<T>( T value ) {
        if ( typeof( T ) == typeof( TimeOnly? ) )
            return Unsafe.As<T, TimeOnly?>( ref value );
        throw Unsupported( typeof( T ), typeof( TimeOnly? ) );
    }

    #endregion

    #region TimeSpan

    /// <summary>
    /// 将 TimeSpan 转换为泛型
    /// </summary>
    public static T FromTimeSpan<T>( TimeSpan value ) {
        if ( typeof( T ) == typeof( TimeSpan ) )
            return Unsafe.As<TimeSpan, T>( ref value );
        if ( typeof( T ) == typeof( TimeSpan? ) ) {
            TimeSpan? nullableValue = value;
            return Unsafe.As<TimeSpan?, T>( ref nullableValue );
        }
        throw Unsupported( typeof( TimeSpan ), typeof( T ) );
    }

    /// <summary>
    /// 将泛型转换为 TimeSpan
    /// </summary>
    public static TimeSpan ToTimeSpan<T>( T value ) {
        if ( typeof( T ) == typeof( TimeSpan ) )
            return Unsafe.As<T, TimeSpan>( ref value );
        throw Unsupported( typeof( T ), typeof( TimeSpan ) );
    }

    /// <summary>
    /// 将泛型转换为 TimeSpan?
    /// </summary>
    public static TimeSpan? ToNullableTimeSpan<T>( T value ) {
        if ( typeof( T ) == typeof( TimeSpan? ) )
            return Unsafe.As<T, TimeSpan?>( ref value );
        throw Unsupported( typeof( T ), typeof( TimeSpan? ) );
    }

    #endregion

    #region String

    /// <summary>
    /// 将 string 转换为泛型
    /// </summary>
    public static T FromString<T>( string value ) {
        if ( typeof( T ) == typeof( string ) )
            return Unsafe.As<string, T>( ref value );
        throw Unsupported( typeof( string ), typeof( T ) );
    }

    /// <summary>
    /// 将泛型转换为 string
    /// </summary>
    public static string ToString<T>( T value ) {
        if ( typeof( T ) == typeof( string ) )
            return Unsafe.As<T, string>( ref value );
        throw Unsupported( typeof( T ), typeof( string ) );
    }

    #endregion

    #region ByteArray

    /// <summary>
    /// 将 byte[] 转换为泛型
    /// </summary>
    public static T FromByteArray<T>( byte[] value ) {
        if ( typeof( T ) == typeof( byte[] ) )
            return Unsafe.As<byte[], T>( ref value );
        throw Unsupported( typeof( byte[] ), typeof( T ) );
    }

    /// <summary>
    /// 将泛型转换为 byte[]
    /// </summary>
    public static byte[] ToByteArray<T>( T value ) {
        if ( typeof( T ) == typeof( byte[] ) )
            return Unsafe.As<T, byte[]>( ref value );
        throw Unsupported( typeof( T ), typeof( byte[] ) );
    }

    #endregion

    #region To

    /// <summary>
    /// 将源类型转换为目标类型,要求源与目标内存布局兼容
    /// </summary>
    /// <typeparam name="TSource">源类型</typeparam>
    /// <typeparam name="TTarget">返回目标类型</typeparam>
    /// <param name="source">源值</param>
    public static TTarget To<TSource, TTarget>( TSource source ) {
        Type sourceType = typeof( TSource );
        Type targetType = typeof( TTarget );
        if( sourceType == targetType )
            return Unsafe.As<TSource, TTarget>( ref source );
        bool sourceIsReference = sourceType.IsValueType == false;
        if( sourceIsReference != ( targetType.IsValueType == false ) )
            throw Unsupported( sourceType, targetType );
        if( sourceIsReference ) {
            // 引用类型只允许安全向上转换;向下转换仅在运行时类型确实匹配时按普通引用转换完成
            if( targetType.IsAssignableFrom( sourceType ) )
                return Unsafe.As<TSource, TTarget>( ref source );
            if( source == null )
                return default;
            if( targetType.IsInstanceOfType( source ) )
                return (TTarget)(object)source;
            throw Unsupported( sourceType, targetType );
        }
        // 值类型要求尺寸相同且都不含引用
        if( RuntimeHelpers.IsReferenceOrContainsReferences<TSource>() || RuntimeHelpers.IsReferenceOrContainsReferences<TTarget>()
            || Unsafe.SizeOf<TSource>() != Unsafe.SizeOf<TTarget>() )
            throw Unsupported( sourceType, targetType );
        return Unsafe.As<TSource, TTarget>( ref source );
    } 

    #endregion
}