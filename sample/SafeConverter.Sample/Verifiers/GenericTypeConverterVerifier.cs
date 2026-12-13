namespace SafeConverter.Sample.Verifiers;

/// <summary>
/// GenericTypeConverter 示例:泛型桥接与位重解释
/// </summary>
public static class GenericTypeConverterVerifier {

    #region Verify

    /// <summary>
    /// 演示全部桥接方法
    /// </summary>
    public static void Verify() {
        VerifyIntegers();
        VerifyFloatingPoint();
        VerifySpecial();
        VerifyTo();
    }

    #endregion

    #region 整数

    /// <summary>
    /// 演示整数与可空整数的桥接
    /// </summary>
    private static void VerifyIntegers() {
        Require( GenericTypeConverter.FromByte<byte>( 42 ) == 42, "FromByte<byte>" );
        Require( GenericTypeConverter.FromByte<byte?>( 42 ) == 42, "FromByte<byte?>" );
        Require( GenericTypeConverter.ToByte<byte>( 42 ) == 42, "ToByte<byte>" );
        Require( GenericTypeConverter.ToNullableByte<byte?>( 42 ) == 42, "ToNullableByte<byte?>" );

        Require( GenericTypeConverter.FromSByte<sbyte>( -42 ) == -42, "FromSByte<sbyte>" );
        Require( GenericTypeConverter.FromSByte<sbyte?>( -42 ) == -42, "FromSByte<sbyte?>" );
        Require( GenericTypeConverter.ToSByte<sbyte>( -42 ) == -42, "ToSByte<sbyte>" );
        Require( GenericTypeConverter.ToNullableSByte<sbyte?>( -42 ) == -42, "ToNullableSByte<sbyte?>" );

        Require( GenericTypeConverter.FromShort<short>( -300 ) == -300, "FromShort<short>" );
        Require( GenericTypeConverter.FromShort<short?>( -300 ) == -300, "FromShort<short?>" );
        Require( GenericTypeConverter.ToShort<short>( -300 ) == -300, "ToShort<short>" );
        Require( GenericTypeConverter.ToNullableShort<short?>( -300 ) == -300, "ToNullableShort<short?>" );

        Require( GenericTypeConverter.FromUShort<ushort>( 60000 ) == 60000, "FromUShort<ushort>" );
        Require( GenericTypeConverter.FromUShort<ushort?>( 60000 ) == 60000, "FromUShort<ushort?>" );
        Require( GenericTypeConverter.ToUShort<ushort>( 60000 ) == 60000, "ToUShort<ushort>" );
        Require( GenericTypeConverter.ToNullableUShort<ushort?>( 60000 ) == 60000, "ToNullableUShort<ushort?>" );

        Require( GenericTypeConverter.FromInt<int>( 42 ) == 42, "FromInt<int>" );
        Require( GenericTypeConverter.FromInt<int?>( 42 ) == 42, "FromInt<int?>" );
        Require( GenericTypeConverter.ToInt<int>( 42 ) == 42, "ToInt<int>" );
        Require( GenericTypeConverter.ToNullableInt<int?>( 42 ) == 42, "ToNullableInt<int?>" );

        Require( GenericTypeConverter.FromUInt<uint>( 42U ) == 42U, "FromUInt<uint>" );
        Require( GenericTypeConverter.FromUInt<uint?>( 42U ) == 42U, "FromUInt<uint?>" );
        Require( GenericTypeConverter.ToUInt<uint>( 42U ) == 42U, "ToUInt<uint>" );
        Require( GenericTypeConverter.ToNullableUInt<uint?>( 42U ) == 42U, "ToNullableUInt<uint?>" );

        Require( GenericTypeConverter.FromLong<long>( 42L ) == 42L, "FromLong<long>" );
        Require( GenericTypeConverter.FromLong<long?>( 42L ) == 42L, "FromLong<long?>" );
        Require( GenericTypeConverter.ToLong<long>( 42L ) == 42L, "ToLong<long>" );
        Require( GenericTypeConverter.ToNullableLong<long?>( 42L ) == 42L, "ToNullableLong<long?>" );

        Require( GenericTypeConverter.FromULong<ulong>( 42UL ) == 42UL, "FromULong<ulong>" );
        Require( GenericTypeConverter.FromULong<ulong?>( 42UL ) == 42UL, "FromULong<ulong?>" );
        Require( GenericTypeConverter.ToULong<ulong>( 42UL ) == 42UL, "ToULong<ulong>" );
        Require( GenericTypeConverter.ToNullableULong<ulong?>( 42UL ) == 42UL, "ToNullableULong<ulong?>" );
    }

    #endregion

    #region 浮点

    /// <summary>
    /// 演示浮点与 decimal 的桥接
    /// </summary>
    private static void VerifyFloatingPoint() {
        Require( GenericTypeConverter.FromFloat<float>( 1.5f ) == 1.5f, "FromFloat<float>" );
        Require( GenericTypeConverter.FromFloat<float?>( 1.5f ) == 1.5f, "FromFloat<float?>" );
        Require( GenericTypeConverter.ToFloat<float>( 1.5f ) == 1.5f, "ToFloat<float>" );
        Require( GenericTypeConverter.ToNullableFloat<float?>( 1.5f ) == 1.5f, "ToNullableFloat<float?>" );

        Require( GenericTypeConverter.FromDouble<double>( 1.5 ) == 1.5, "FromDouble<double>" );
        Require( GenericTypeConverter.FromDouble<double?>( 1.5 ) == 1.5, "FromDouble<double?>" );
        Require( GenericTypeConverter.ToDouble<double>( 1.5 ) == 1.5, "ToDouble<double>" );
        Require( GenericTypeConverter.ToNullableDouble<double?>( 1.5 ) == 1.5, "ToNullableDouble<double?>" );

        Require( GenericTypeConverter.FromDecimal<decimal>( 1.5m ) == 1.5m, "FromDecimal<decimal>" );
        Require( GenericTypeConverter.FromDecimal<decimal?>( 1.5m ) == 1.5m, "FromDecimal<decimal?>" );
        Require( GenericTypeConverter.ToDecimal<decimal>( 1.5m ) == 1.5m, "ToDecimal<decimal>" );
        Require( GenericTypeConverter.ToNullableDecimal<decimal?>( 1.5m ) == 1.5m, "ToNullableDecimal<decimal?>" );
    }

    #endregion

    #region 特殊类型

    /// <summary>
    /// 演示布尔、字符、Guid、时间与引用类型的桥接
    /// </summary>
    private static void VerifySpecial() {
        Require( GenericTypeConverter.FromBool<bool>( true ), "FromBool<bool>" );
        Require( GenericTypeConverter.FromBool<bool?>( true ) == true, "FromBool<bool?>" );
        Require( GenericTypeConverter.ToBool<bool>( true ), "ToBool<bool>" );
        Require( GenericTypeConverter.ToNullableBool<bool?>( true ) == true, "ToNullableBool<bool?>" );

        Require( GenericTypeConverter.FromChar<char>( 'A' ) == 'A', "FromChar<char>" );
        Require( GenericTypeConverter.FromChar<char?>( 'A' ) == 'A', "FromChar<char?>" );
        Require( GenericTypeConverter.ToChar<char>( 'A' ) == 'A', "ToChar<char>" );
        Require( GenericTypeConverter.ToNullableChar<char?>( 'A' ) == 'A', "ToNullableChar<char?>" );

        Guid guid = Guid.Parse( "0f8fad5b-d9cb-469f-a165-70867728950e" );
        Require( GenericTypeConverter.FromGuid<Guid>( guid ) == guid, "FromGuid<Guid>" );
        Require( GenericTypeConverter.FromGuid<Guid?>( guid ) == guid, "FromGuid<Guid?>" );
        Require( GenericTypeConverter.ToGuid<Guid>( guid ) == guid, "ToGuid<Guid>" );
        Require( GenericTypeConverter.ToNullableGuid<Guid?>( guid ) == guid, "ToNullableGuid<Guid?>" );

        DateTime date = new DateTime( 2023, 1, 15, 12, 0, 0, DateTimeKind.Utc );
        Require( GenericTypeConverter.FromDateTime<DateTime>( date ) == date, "FromDateTime<DateTime>" );
        Require( GenericTypeConverter.FromDateTime<DateTime?>( date ) == date, "FromDateTime<DateTime?>" );
        Require( GenericTypeConverter.ToDateTime<DateTime>( date ) == date, "ToDateTime<DateTime>" );
        Require( GenericTypeConverter.ToNullableDateTime<DateTime?>( date ) == date, "ToNullableDateTime<DateTime?>" );

        DateTimeOffset offset = new DateTimeOffset( 2023, 1, 15, 12, 0, 0, TimeSpan.FromHours( 8 ) );
        Require( GenericTypeConverter.FromDateTimeOffset<DateTimeOffset>( offset ) == offset, "FromDateTimeOffset<DateTimeOffset>" );
        Require( GenericTypeConverter.FromDateTimeOffset<DateTimeOffset?>( offset ) == offset, "FromDateTimeOffset<DateTimeOffset?>" );
        Require( GenericTypeConverter.ToDateTimeOffset<DateTimeOffset>( offset ) == offset, "ToDateTimeOffset<DateTimeOffset>" );
        Require( GenericTypeConverter.ToNullableDateTimeOffset<DateTimeOffset?>( offset ) == offset, "ToNullableDateTimeOffset<DateTimeOffset?>" );

        DateOnly dateOnly = new DateOnly( 2023, 1, 15 );
        Require( GenericTypeConverter.FromDateOnly<DateOnly>( dateOnly ) == dateOnly, "FromDateOnly<DateOnly>" );
        Require( GenericTypeConverter.FromDateOnly<DateOnly?>( dateOnly ) == dateOnly, "FromDateOnly<DateOnly?>" );
        Require( GenericTypeConverter.ToDateOnly<DateOnly>( dateOnly ) == dateOnly, "ToDateOnly<DateOnly>" );
        Require( GenericTypeConverter.ToNullableDateOnly<DateOnly?>( dateOnly ) == dateOnly, "ToNullableDateOnly<DateOnly?>" );

        TimeOnly timeOnly = new TimeOnly( 12, 34, 56 );
        Require( GenericTypeConverter.FromTimeOnly<TimeOnly>( timeOnly ) == timeOnly, "FromTimeOnly<TimeOnly>" );
        Require( GenericTypeConverter.FromTimeOnly<TimeOnly?>( timeOnly ) == timeOnly, "FromTimeOnly<TimeOnly?>" );
        Require( GenericTypeConverter.ToTimeOnly<TimeOnly>( timeOnly ) == timeOnly, "ToTimeOnly<TimeOnly>" );
        Require( GenericTypeConverter.ToNullableTimeOnly<TimeOnly?>( timeOnly ) == timeOnly, "ToNullableTimeOnly<TimeOnly?>" );

        TimeSpan duration = TimeSpan.FromMinutes( 90 );
        Require( GenericTypeConverter.FromTimeSpan<TimeSpan>( duration ) == duration, "FromTimeSpan<TimeSpan>" );
        Require( GenericTypeConverter.FromTimeSpan<TimeSpan?>( duration ) == duration, "FromTimeSpan<TimeSpan?>" );
        Require( GenericTypeConverter.ToTimeSpan<TimeSpan>( duration ) == duration, "ToTimeSpan<TimeSpan>" );
        Require( GenericTypeConverter.ToNullableTimeSpan<TimeSpan?>( duration ) == duration, "ToNullableTimeSpan<TimeSpan?>" );

        string text = "hello";
        Require( ReferenceEquals( GenericTypeConverter.FromString<string>( text ), text ), "FromString<string>" );
        Require( ReferenceEquals( GenericTypeConverter.ToString<string>( text ), text ), "ToString<string>" );
        byte[] bytes = { 1, 2, 3 };
        Require( ReferenceEquals( GenericTypeConverter.FromByteArray<byte[]>( bytes ), bytes ), "FromByteArray<byte[]>" );
        Require( ReferenceEquals( GenericTypeConverter.ToByteArray<byte[]>( bytes ), bytes ), "ToByteArray<byte[]>" );
    }

    #endregion

    #region To

    /// <summary>
    /// 演示位重解释、引用转换与不支持组合的异常
    /// </summary>
    private static void VerifyTo() {
        Require( GenericTypeConverter.To<int, uint>( -1 ) == uint.MaxValue, "To<int,uint> 位重解释" );
        Require( GenericTypeConverter.To<int, float>( 1 ) == BitConverter.Int32BitsToSingle( 1 ), "To<int,float> 位重解释" );
        DateTime date = new DateTime( 2023, 1, 15, 12, 0, 0, DateTimeKind.Unspecified );
        Require( GenericTypeConverter.To<DateTime, long>( date ) == date.Ticks, "To<DateTime,long>" );
        Require( GenericTypeConverter.To<long, DateTime>( date.Ticks ) == date, "To<long,DateTime>" );
        string text = "hello";
        object reference = GenericTypeConverter.To<string, object>( text );
        Require( ReferenceEquals( reference, text ), "To<string,object> 向上转换" );
        Require( GenericTypeConverter.To<object, string>( text ) == text, "To<object,string> 运行时转换" );

        bool unsupported = false;
        try {
            GenericTypeConverter.To<int, long>( 1 );
        }
        catch( NotSupportedException ) {
            unsupported = true;
        }
        Require( unsupported, "To<int,long> 不支持组合抛出异常" );
    }

    #endregion
}
