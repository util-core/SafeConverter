namespace SafeConverter.Sample.Verifiers;

/// <summary>
/// TimeConvert 示例:日期归一化与 Unix 时间戳转换
/// </summary>
public static class TimeConvertVerifier {

    #region Verify

    /// <summary>
    /// 演示全部 Normalize 重载与 Unix 时间戳入口
    /// </summary>
    public static void Verify() {
        bool useUtc = TimeConvert.IsUseUtc;
        bool unspecifiedIsUtc = TimeConvert.UnspecifiedIsUtc;
        try {
            VerifyDateTime();
            VerifyDateTimeOffset();
            VerifyUnixTime();
            VerifyUnspecifiedIsUtc();
        }
        finally {
            TimeConvert.IsUseUtc = useUtc;
            TimeConvert.UnspecifiedIsUtc = unspecifiedIsUtc;
        }
    }

    #endregion

    #region DateTime

    /// <summary>
    /// 演示 DateTime 与 DateTime? 归一化
    /// </summary>
    private static void VerifyDateTime() {
        TimeConvert.IsUseUtc = true;
        DateTime utc = new DateTime( 2023, 1, 15, 12, 0, 0, DateTimeKind.Utc );
        Require( TimeConvert.Normalize( utc ) == utc, "Normalize(DateTime) UTC 原样返回" );
        Require( TimeConvert.Normalize( (DateTime?)null ) == null, "Normalize(DateTime?) null" );
        Require( TimeConvert.Normalize( (DateTime?)utc ) == utc, "Normalize(DateTime?) UTC" );
        Require( TimeConvert.Normalize( utc, new TimeConvertOptions { IsUseUtc = true } ) == utc, "Normalize(DateTime,options) UTC" );

        DateTime unspecified = new DateTime( 2023, 1, 15, 12, 0, 0, DateTimeKind.Unspecified );
        DateTime markedUtc = TimeConvert.Normalize( unspecified, new TimeConvertOptions { IsUseUtc = true, UnspecifiedIsUtc = true } );
        Require( markedUtc == unspecified && markedUtc.Kind == DateTimeKind.Utc, "Normalize UnspecifiedIsUtc" );
        Require( TimeConvert.Normalize( (DateTime?)unspecified, new TimeConvertOptions { IsUseUtc = true, UnspecifiedIsUtc = true } ) == markedUtc, "Normalize(DateTime?,options)" );

        TimeConvert.IsUseUtc = false;
        DateTime local = TimeConvert.Normalize( unspecified );
        Require( local == unspecified && local.Kind == DateTimeKind.Local, "Normalize 默认标记本地时间" );
        Require( TimeConvert.Normalize( DateTime.MinValue ).Kind == DateTimeKind.Local, "Normalize MinValue 归一化为本地" );
        Require( TimeConvert.Normalize( utc, new TimeConvertOptions { IsUseUtc = true } ).Kind == DateTimeKind.Utc, "Normalize options 覆盖全局开关" );
    }

    #endregion

    #region DateTimeOffset

    /// <summary>
    /// 演示 DateTimeOffset 与 DateTimeOffset? 归一化
    /// </summary>
    private static void VerifyDateTimeOffset() {
        DateTimeOffset beijing = new DateTimeOffset( 2023, 1, 15, 12, 0, 0, TimeSpan.FromHours( 8 ) );
        TimeConvert.IsUseUtc = true;
        Require( TimeConvert.Normalize( (DateTimeOffset?)null ) == null, "Normalize(DateTimeOffset?) null" );
        Require( TimeConvert.Normalize( beijing ).Offset == TimeSpan.Zero, "Normalize(DateTimeOffset) 转 UTC" );
        Require( TimeConvert.Normalize( beijing, new TimeConvertOptions { IsUseUtc = true } ).Offset == TimeSpan.Zero, "Normalize(DateTimeOffset,options) 转 UTC" );
        Require( TimeConvert.Normalize( (DateTimeOffset?)beijing, new TimeConvertOptions { IsUseUtc = true } ).Value.Offset == TimeSpan.Zero, "Normalize(DateTimeOffset?,options)" );

        TimeConvert.IsUseUtc = false;
        DateTimeOffset local = TimeConvert.Normalize( beijing );
        Require( local.ToUniversalTime() == beijing.ToUniversalTime(), "Normalize(DateTimeOffset) 保持时刻" );
        Require( local.Offset == TimeZoneInfo.Local.GetUtcOffset( local.UtcDateTime ), "Normalize(DateTimeOffset) 使用本地偏移" );
        Require( TimeConvert.Normalize( (DateTimeOffset?)beijing ).Value.ToUniversalTime() == beijing.ToUniversalTime(), "Normalize(DateTimeOffset?) 保持时刻" );
    }

    #endregion

    #region Unix 时间戳

    /// <summary>
    /// 演示秒与毫秒时间戳,以及越界返回默认值
    /// </summary>
    private static void VerifyUnixTime() {
        const long seconds = 1673757296L;
        const long milliseconds = 1673757296000L;
        DateTime expected = DateTimeOffset.FromUnixTimeSeconds( seconds ).UtcDateTime;

        TimeConvert.IsUseUtc = true;
        Require( TimeConvert.GetTimeFromUnixTimeSeconds( seconds ) == expected, "GetTimeFromUnixTimeSeconds UTC" );
        Require( TimeConvert.GetTimeFromUnixTimeMilliseconds( milliseconds ) == expected, "GetTimeFromUnixTimeMilliseconds UTC" );
        Require( TimeConvert.GetTimeFromUnixTimeSeconds( long.MaxValue ) == default, "GetTimeFromUnixTimeSeconds 越界" );
        Require( TimeConvert.GetTimeFromUnixTimeMilliseconds( long.MinValue ) == default, "GetTimeFromUnixTimeMilliseconds 越界" );

        TimeConvert.IsUseUtc = false;
        Require( TimeConvert.GetTimeFromUnixTimeSeconds( seconds ).ToUniversalTime() == expected, "GetTimeFromUnixTimeSeconds 本地时间" );
        Require( TimeConvert.GetTimeFromUnixTimeMilliseconds( milliseconds ).ToUniversalTime() == expected, "GetTimeFromUnixTimeMilliseconds 本地时间" );
    }

    #endregion

    #region UnspecifiedIsUtc

    /// <summary>
    /// 演示全局未指定时区开关与时间转换选项属性读写
    /// </summary>
    private static void VerifyUnspecifiedIsUtc() {
        DateTime unspecified = new DateTime( 2023, 1, 15, 12, 0, 0, DateTimeKind.Unspecified );
        TimeConvert.IsUseUtc = true;
        TimeConvert.UnspecifiedIsUtc = true;
        Require( TimeConvert.UnspecifiedIsUtc, "UnspecifiedIsUtc 设置为 true" );
        DateTime markedUtc = TimeConvert.Normalize( unspecified );
        Require( markedUtc == unspecified && markedUtc.Kind == DateTimeKind.Utc, "UnspecifiedIsUtc 按 UTC 解释" );

        TimeConvert.UnspecifiedIsUtc = false;
        TimeConvert.IsUseUtc = false;
        Require( TimeConvert.UnspecifiedIsUtc == false, "UnspecifiedIsUtc 设置为 false" );
        DateTime markedLocal = TimeConvert.Normalize( unspecified );
        Require( markedLocal == unspecified && markedLocal.Kind == DateTimeKind.Local, "UnspecifiedIsUtc 关闭时按本地时间标记" );

        TimeConvertOptions options = new TimeConvertOptions {
            IsUseUtc = true,
            UnspecifiedIsUtc = true
        };
        Require( options.IsUseUtc && options.UnspecifiedIsUtc, "TimeConvertOptions 属性读写" );
    }

    #endregion
}
