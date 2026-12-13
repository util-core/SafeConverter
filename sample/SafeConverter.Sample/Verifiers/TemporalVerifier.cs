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
        Require( SafeConvert.TryToDateTime( (object)"2023-01-01", out DateTime v3 ) && v3 == new DateTime( 2023, 1, 1 ), "TryToDateTime(object)" );
        Require( SafeConvert.TryToDateTime( new DateTime( 2023, 1, 1 ), out DateTime v4 ), "TryToDateTime<TInput>" );
        Require( SafeConvert.TryTo<DateTime>( "2023-01-01", out DateTime v5 ) && v5 == new DateTime( 2023, 1, 1 ), "TryTo<TResult>" );
        Require( SafeConvert.TryTo<DateTime?>( "2023-01-01", out DateTime? nullable ) && nullable == new DateTime( 2023, 1, 1 ), "TryTo<DateTime?>" );
    }

    /// <summary>
    /// 验证 TimeSpan 全部入口
    /// </summary>
    public static void VerifyTimeSpan() {
        Require( SafeConvert.TryToTimeSpan( "1h30m", out TimeSpan v1 ) && v1 == TimeSpan.FromMinutes( 90 ), "TryToTimeSpan(string)" );
        Require( SafeConvert.TryToTimeSpan( string.Empty, out _ ) == false, "TryToTimeSpan(empty)" );
        Require( SafeConvert.TryToTimeSpan( (object)"1h30m", out TimeSpan v3 ) && v3 == TimeSpan.FromMinutes( 90 ), "TryToTimeSpan(object)" );
        Require( SafeConvert.TryToTimeSpan( TimeSpan.FromMinutes( 90 ), out TimeSpan v4 ), "TryToTimeSpan<TInput>" );
        Require( SafeConvert.TryTo<TimeSpan>( "1h30m", out TimeSpan v5 ) && v5 == TimeSpan.FromMinutes( 90 ), "TryTo<TResult>" );
    }

    /// <summary>
    /// 验证 DateTimeOffset 全部入口
    /// </summary>
    public static void VerifyDateTimeOffset() {
        string text = "2023-01-15T12:34:56+08:00";
        DateTime expectedUtc = new DateTime( 2023, 1, 15, 4, 34, 56, DateTimeKind.Utc );
        DateTimeOffset sample = new DateTimeOffset( 2023, 1, 15, 12, 34, 56, TimeSpan.FromHours( 8 ) );
        Require( SafeConvert.TryToDateTimeOffset( text, out DateTimeOffset v1 ) && v1.UtcDateTime == expectedUtc, "TryToDateTimeOffset(string)" );
        Require( SafeConvert.TryToDateTimeOffset( string.Empty, out _ ) == false, "TryToDateTimeOffset(empty)" );
        Require( SafeConvert.TryToDateTimeOffset( (object)text, out DateTimeOffset v3 ) && v3.UtcDateTime == expectedUtc, "TryToDateTimeOffset(object)" );
        Require( SafeConvert.TryToDateTimeOffset( sample, out DateTimeOffset v4 ) && v4 == sample, "TryToDateTimeOffset<TInput>" );
        Require( SafeConvert.TryTo<DateTimeOffset>( text, out DateTimeOffset v5 ) && v5.UtcDateTime == expectedUtc, "TryTo<TResult>" );
        Require( SafeConvert.TryTo<DateTimeOffset?>( sample, out DateTimeOffset? nullable ) && nullable == sample, "TryTo<DateTimeOffset?>" );
    }

    /// <summary>
    /// 验证 DateOnly 全部入口
    /// </summary>
    public static void VerifyDateOnly() {
        Require( SafeConvert.TryToDateOnly( "2023-01-01", out DateOnly v1 ) && v1 == new DateOnly( 2023, 1, 1 ), "TryToDateOnly(string)" );
        Require( SafeConvert.TryToDateOnly( string.Empty, out _ ) == false, "TryToDateOnly(empty)" );
        Require( SafeConvert.TryToDateOnly( (object)"2023-01-01", out DateOnly v3 ) && v3 == new DateOnly( 2023, 1, 1 ), "TryToDateOnly(object)" );
        Require( SafeConvert.TryToDateOnly( new DateOnly( 2023, 1, 1 ), out DateOnly v4 ), "TryToDateOnly<TInput>" );
        Require( SafeConvert.TryTo<DateOnly>( "2023-01-01", out DateOnly v5 ) && v5 == new DateOnly( 2023, 1, 1 ), "TryTo<TResult>" );
    }

    /// <summary>
    /// 验证 TimeOnly 全部入口
    /// </summary>
    public static void VerifyTimeOnly() {
        Require( SafeConvert.TryToTimeOnly( "12:30", out TimeOnly v1 ) && v1 == new TimeOnly( 12, 30 ), "TryToTimeOnly(string)" );
        Require( SafeConvert.TryToTimeOnly( string.Empty, out _ ) == false, "TryToTimeOnly(empty)" );
        Require( SafeConvert.TryToTimeOnly( (object)"12:30", out TimeOnly v3 ) && v3 == new TimeOnly( 12, 30 ), "TryToTimeOnly(object)" );
        Require( SafeConvert.TryToTimeOnly( new TimeOnly( 12, 30 ), out TimeOnly v4 ), "TryToTimeOnly<TInput>" );
        Require( SafeConvert.TryTo<TimeOnly>( "12:30", out TimeOnly v5 ) && v5 == new TimeOnly( 12, 30 ), "TryTo<TResult>" );
    }
}
