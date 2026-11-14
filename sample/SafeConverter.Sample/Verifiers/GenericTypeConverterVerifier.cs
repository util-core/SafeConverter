namespace SafeConverter.Sample.Verifiers;

/// <summary>
/// GenericTypeConverter 全重载调用验证
/// </summary>
public static class GenericTypeConverterVerifier {

    #region 字段

    /// <summary>
    /// 二进制缓冲区
    /// </summary>
    private static readonly byte[] _bytes = new byte[64];

    #endregion

    #region Verify

    /// <summary>
    /// 调用 GenericTypeConverter 的全部公开重载
    /// </summary>
    public static void Verify() {
        Span<byte> writable = stackalloc byte[64];
        GenericTypeConverter.FromByte<byte>( (byte)42 );
        GenericTypeConverter.ToByte<byte>( (byte)42 );
        GenericTypeConverter.ToNullableByte<byte?>( (byte)42 );
        GenericTypeConverter.FromSByte<sbyte>( (sbyte)42 );
        GenericTypeConverter.ToSByte<sbyte>( (sbyte)42 );
        GenericTypeConverter.ToNullableSByte<sbyte?>( (sbyte)42 );
        GenericTypeConverter.FromShort<short>( (short)42 );
        GenericTypeConverter.ToShort<short>( (short)42 );
        GenericTypeConverter.ToNullableShort<short?>( (short)42 );
        GenericTypeConverter.FromUShort<ushort>( (ushort)42 );
        GenericTypeConverter.ToUShort<ushort>( (ushort)42 );
        GenericTypeConverter.ToNullableUShort<ushort?>( (ushort)42 );
        GenericTypeConverter.FromInt<int>( 42 );
        GenericTypeConverter.ToInt<int>( 42 );
        GenericTypeConverter.ToNullableInt<int?>( 42 );
        GenericTypeConverter.FromUInt<uint>( 42U );
        GenericTypeConverter.ToUInt<uint>( 42U );
        GenericTypeConverter.ToNullableUInt<uint?>( 42U );
        GenericTypeConverter.FromLong<long>( 42L );
        GenericTypeConverter.ToLong<long>( 42L );
        GenericTypeConverter.ToNullableLong<long?>( 42L );
        GenericTypeConverter.FromULong<ulong>( 42UL );
        GenericTypeConverter.ToULong<ulong>( 42UL );
        GenericTypeConverter.ToNullableULong<ulong?>( 42UL );
        GenericTypeConverter.FromFloat<float>( 42.5f );
        GenericTypeConverter.ToFloat<float>( 42.5f );
        GenericTypeConverter.ToNullableFloat<float?>( 42.5f );
        GenericTypeConverter.FromDouble<double>( 42.5 );
        GenericTypeConverter.ToDouble<double>( 42.5 );
        GenericTypeConverter.ToNullableDouble<double?>( 42.5 );
        GenericTypeConverter.FromDecimal<decimal>( 42.5m );
        GenericTypeConverter.ToDecimal<decimal>( 42.5m );
        GenericTypeConverter.ToNullableDecimal<decimal?>( 42.5m );
        GenericTypeConverter.FromBool<bool>( true );
        GenericTypeConverter.ToBool<bool>( true );
        GenericTypeConverter.ToNullableBool<bool?>( true );
        GenericTypeConverter.FromChar<char>( 'A' );
        GenericTypeConverter.ToChar<char>( 'A' );
        GenericTypeConverter.ToNullableChar<char?>( 'A' );
        GenericTypeConverter.FromGuid<Guid>( Guid.Empty );
        GenericTypeConverter.ToGuid<Guid>( Guid.Empty );
        GenericTypeConverter.ToNullableGuid<Guid?>( Guid.Empty );
        GenericTypeConverter.FromDateTime<DateTime>( new DateTime( 2023, 1, 1 ) );
        GenericTypeConverter.ToDateTime<DateTime>( new DateTime( 2023, 1, 1 ) );
        GenericTypeConverter.ToNullableDateTime<DateTime?>( new DateTime( 2023, 1, 1 ) );
        GenericTypeConverter.FromDateTimeOffset<DateTimeOffset>( new DateTimeOffset( 2023, 1, 1, 0, 0, 0, TimeSpan.Zero ) );
        GenericTypeConverter.ToDateTimeOffset<DateTimeOffset>( new DateTimeOffset( 2023, 1, 1, 0, 0, 0, TimeSpan.Zero ) );
        GenericTypeConverter.ToNullableDateTimeOffset<DateTimeOffset?>( default );
        GenericTypeConverter.FromDateOnly<DateOnly>( new DateOnly( 2023, 1, 1 ) );
        GenericTypeConverter.ToDateOnly<DateOnly>( new DateOnly( 2023, 1, 1 ) );
        GenericTypeConverter.ToNullableDateOnly<DateOnly?>( default );
        GenericTypeConverter.FromTimeOnly<TimeOnly>( new TimeOnly( 12, 0 ) );
        GenericTypeConverter.ToTimeOnly<TimeOnly>( new TimeOnly( 12, 0 ) );
        GenericTypeConverter.ToNullableTimeOnly<TimeOnly?>( default );
        GenericTypeConverter.FromTimeSpan<TimeSpan>( TimeSpan.FromMinutes( 1 ) );
        GenericTypeConverter.ToTimeSpan<TimeSpan>( TimeSpan.FromMinutes( 1 ) );
        GenericTypeConverter.ToNullableTimeSpan<TimeSpan?>( TimeSpan.FromMinutes( 1 ) );
        GenericTypeConverter.FromString<string>( "42" );
        GenericTypeConverter.ToString<string>( "42" );
        GenericTypeConverter.FromByteArray<byte[]>( _bytes );
        GenericTypeConverter.ToByteArray<byte[]>( _bytes );
        GenericTypeConverter.To<int, int>( 42 );
    }

    #endregion
}
