namespace SafeConverter.Sample.Verifiers;

/// <summary>
/// TemporalVerifier 类型入口验证
/// </summary>
public static class TemporalVerifier {
    /// <summary>
    /// 验证 DateTime 全部入口
    /// </summary>
    public static void VerifyDateTime() {
        Require( SafeConvert.TryToDateTime( "2023-01-01", out DateTime v1 ) && v1 == new DateTime( 2023, 1, 1 ), "TryToDateTime(string)" );
        Require( SafeConvert.TryToDateTime( string.Empty, out _ ) == false, "TryToDateTime(empty)" );
        Require( SafeConvert.TryToDateTime( "2023-01-01".AsSpan(), out DateTime v2 ) && v2 == new DateTime( 2023, 1, 1 ), "TryToDateTime(span<char>)" );
        Require( SafeConvert.TryToDateTime( (object)"2023-01-01", out DateTime v3 ) && v3 == new DateTime( 2023, 1, 1 ), "TryToDateTime(object)" );
        Require( SafeConvert.TryToDateTime( new DateTime( 2023, 1, 1 ), out DateTime v4 ), "TryToDateTime<TInput>" );
        Require( SafeConvert.TryTo<DateTime>( "2023-01-01", out DateTime v5 ) && v5 == new DateTime( 2023, 1, 1 ), "TryTo<TResult>" );
        SafeConvert.TryToDateTimeFromUtf8( Encoding.UTF8.GetBytes( "2023-01-01" ), out _ );
        SafeConvert.TryToDateTime( new ReadOnlySpan<byte>( new byte[16] ), true, out _ );
    }

    /// <summary>
    /// 验证 TimeSpan 全部入口
    /// </summary>
    public static void VerifyTimeSpan() {
        Require( SafeConvert.TryToTimeSpan( "1h30m", out TimeSpan v1 ) && v1 == TimeSpan.FromMinutes( 90 ), "TryToTimeSpan(string)" );
        Require( SafeConvert.TryToTimeSpan( string.Empty, out _ ) == false, "TryToTimeSpan(empty)" );
        Require( SafeConvert.TryToTimeSpan( "1h30m".AsSpan(), out TimeSpan v2 ) && v2 == TimeSpan.FromMinutes( 90 ), "TryToTimeSpan(span<char>)" );
        Require( SafeConvert.TryToTimeSpan( (object)"1h30m", out TimeSpan v3 ) && v3 == TimeSpan.FromMinutes( 90 ), "TryToTimeSpan(object)" );
        Require( SafeConvert.TryToTimeSpan( TimeSpan.FromMinutes( 90 ), out TimeSpan v4 ), "TryToTimeSpan<TInput>" );
        Require( SafeConvert.TryTo<TimeSpan>( "1h30m", out TimeSpan v5 ) && v5 == TimeSpan.FromMinutes( 90 ), "TryTo<TResult>" );
        SafeConvert.TryToTimeSpanFromUtf8( Encoding.UTF8.GetBytes( "1h30m" ), out _ );
        SafeConvert.TryToTimeSpan( new ReadOnlySpan<byte>( new byte[16] ), true, out _ );
    }

    /// <summary>
    /// 验证 DateTimeOffset 全部入口
    /// </summary>
    public static void VerifyDateTimeOffset() {
        Require( SafeConvert.TryToDateTimeOffset( string.Empty, out _ ) == false, "TryToDateTimeOffset(empty)" );
        SafeConvert.TryToDateTimeOffsetFromUtf8( Encoding.UTF8.GetBytes( "2023-01-01T12:30:00+08:00" ), out _ );
    }

    /// <summary>
    /// 验证 DateOnly 全部入口
    /// </summary>
    public static void VerifyDateOnly() {
        Require( SafeConvert.TryToDateOnly( "2023-01-01", out DateOnly v1 ) && v1 == new DateOnly( 2023, 1, 1 ), "TryToDateOnly(string)" );
        Require( SafeConvert.TryToDateOnly( string.Empty, out _ ) == false, "TryToDateOnly(empty)" );
        Require( SafeConvert.TryToDateOnly( "2023-01-01".AsSpan(), out DateOnly v2 ) && v2 == new DateOnly( 2023, 1, 1 ), "TryToDateOnly(span<char>)" );
        Require( SafeConvert.TryToDateOnly( (object)"2023-01-01", out DateOnly v3 ) && v3 == new DateOnly( 2023, 1, 1 ), "TryToDateOnly(object)" );
        Require( SafeConvert.TryToDateOnly( new DateOnly( 2023, 1, 1 ), out DateOnly v4 ), "TryToDateOnly<TInput>" );
        Require( SafeConvert.TryTo<DateOnly>( "2023-01-01", out DateOnly v5 ) && v5 == new DateOnly( 2023, 1, 1 ), "TryTo<TResult>" );
        SafeConvert.TryToDateOnlyFromUtf8( Encoding.UTF8.GetBytes( "2023-01-01" ), out _ );
    }

    /// <summary>
    /// 验证 TimeOnly 全部入口
    /// </summary>
    public static void VerifyTimeOnly() {
        Require( SafeConvert.TryToTimeOnly( "12:30", out TimeOnly v1 ) && v1 == new TimeOnly( 12, 30 ), "TryToTimeOnly(string)" );
        Require( SafeConvert.TryToTimeOnly( string.Empty, out _ ) == false, "TryToTimeOnly(empty)" );
        Require( SafeConvert.TryToTimeOnly( "12:30".AsSpan(), out TimeOnly v2 ) && v2 == new TimeOnly( 12, 30 ), "TryToTimeOnly(span<char>)" );
        Require( SafeConvert.TryToTimeOnly( (object)"12:30", out TimeOnly v3 ) && v3 == new TimeOnly( 12, 30 ), "TryToTimeOnly(object)" );
        Require( SafeConvert.TryToTimeOnly( new TimeOnly( 12, 30 ), out TimeOnly v4 ), "TryToTimeOnly<TInput>" );
        Require( SafeConvert.TryTo<TimeOnly>( "12:30", out TimeOnly v5 ) && v5 == new TimeOnly( 12, 30 ), "TryTo<TResult>" );
        SafeConvert.TryToTimeOnlyFromUtf8( Encoding.UTF8.GetBytes( "12:30" ), out _ );
    }
}
