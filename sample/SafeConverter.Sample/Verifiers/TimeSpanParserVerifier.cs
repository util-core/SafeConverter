namespace SafeConverter.Sample.Verifiers;

/// <summary>
/// TimeSpanParser 示例:解析 Duration 语法与 BCL 标准格式
/// </summary>
public static class TimeSpanParserVerifier {

    #region Verify

    /// <summary>
    /// 演示 UTF-8 与字符跨度两种输入
    /// </summary>
    public static void Verify() {
        Require( TimeSpanParser.TryParse( "1h30m"u8, out TimeSpan duration ) && duration == TimeSpan.FromMinutes( 90 ), "TimeSpanParser.TryParse(UTF-8)" );
        Require( TimeSpanParser.TryParse( "1.5d".AsSpan(), out TimeSpan days ) && days == TimeSpan.FromHours( 36 ), "TimeSpanParser.TryParse(char span)" );
        Require( TimeSpanParser.TryParse( "-30s"u8, out TimeSpan negative ) && negative == TimeSpan.FromSeconds( -30 ), "TimeSpanParser.TryParse 负值" );
        Require( TimeSpanParser.TryParse( "01:30:00".AsSpan(), out TimeSpan bcl ) && bcl == TimeSpan.FromMinutes( 90 ), "TimeSpanParser.TryParse BCL 格式" );
        Require( TimeSpanParser.TryParse( "not-a-duration"u8, out _ ) == false, "TimeSpanParser.TryParse 非法输入" );
    }

    #endregion
}
