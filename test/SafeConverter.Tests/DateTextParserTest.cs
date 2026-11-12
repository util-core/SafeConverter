namespace SafeConverter.Internal;

/// <summary>
/// 固定格式日期文本快速解析测试
/// </summary>
public class DateTextParserTest {

    #region 测试初始化

    /// <summary>
    /// 把文本转为 UTF-8 字节
    /// </summary>
    private static byte[] ToUtf8( string value ) {
        return Encoding.UTF8.GetBytes( value );
    }

    #endregion

    #region TryParseCompact

    /// <summary>
    /// 测试解析 8 位与 14 位紧凑日期
    /// </summary>
    [Fact]
    public void TestTryParseCompact_Valid() {
        Assert.True( DateTextParser.TryParseCompact( "20231231".AsSpan(), out DateTime result ) );
        Assert.Equal( new DateTime( 2023, 12, 31 ), result );
        Assert.Equal( DateTimeKind.Unspecified, result.Kind );
        Assert.True( DateTextParser.TryParseCompact( "20230115123456".AsSpan(), out result ) );
        Assert.Equal( new DateTime( 2023, 1, 15, 12, 34, 56 ), result );

        Assert.True( DateTextParser.TryParseCompact( ToUtf8( "20231231" ), out result ) );
        Assert.Equal( new DateTime( 2023, 12, 31 ), result );
        Assert.True( DateTextParser.TryParseCompact( ToUtf8( "20230115123456" ), out result ) );
        Assert.Equal( new DateTime( 2023, 1, 15, 12, 34, 56 ), result );
    }

    /// <summary>
    /// 测试非法紧凑日期交回通用解析
    /// </summary>
    [Fact]
    public void TestTryParseCompact_Invalid() {
        string[] cases = [ "", "2023123", "202312311", "2023123a", "00000000", "20230230", "20231301", "20230115123460", "20230115253456" ];
        foreach ( string text in cases ) {
            Assert.False( DateTextParser.TryParseCompact( text.AsSpan(), out _ ) );
            Assert.False( DateTextParser.TryParseCompact( ToUtf8( text ), out _ ) );
        }
    }

    #endregion

    #region TryParseIso

    /// <summary>
    /// 测试解析常见分隔符的 19 位日期时间
    /// </summary>
    [Fact]
    public void TestTryParseIso_Separators() {
        DateTime expected = new DateTime( 2023, 1, 15, 12, 34, 56 );
        string[] cases = [ "2023-01-15 12:34:56", "2023/01/15 12:34:56", "2023-01-15T12:34:56" ];
        foreach ( string text in cases ) {
            Assert.True( DateTextParser.TryParseIso( text.AsSpan(), out DateTime result ) );
            Assert.Equal( expected, result );
            Assert.Equal( DateTimeKind.Unspecified, result.Kind );
            Assert.True( DateTextParser.TryParseIso( ToUtf8( text ), out result ) );
            Assert.Equal( expected, result );
        }
    }

    /// <summary>
    /// 测试非法 19 位日期时间交回通用解析
    /// </summary>
    [Fact]
    public void TestTryParseIso_Invalid() {
        string[] cases = [ "", "2023-01-15", "2023-01-15 12:34:56Z", "2023-02-30 12:34:56", "2023-01-15 25:34:56", "2023-01-15 12:60:56", "2023-01-1a 12:34:56", "2023.01.15 12:34:56" ];
        foreach ( string text in cases ) {
            Assert.False( DateTextParser.TryParseIso( text.AsSpan(), out _ ) );
            Assert.False( DateTextParser.TryParseIso( ToUtf8( text ), out _ ) );
        }
    }

    /// <summary>
    /// 测试快速路径结果与通用日期解析一致
    /// </summary>
    [Fact]
    public void TestTryParseIso_MatchesBcl() {
        string[] cases = [ "2023-01-15 12:34:56", "2023-02-28 00:00:00", "2023-12-31 23:59:59" ];
        foreach ( string text in cases ) {
            Assert.True( DateTime.TryParse( text, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out DateTime bclResult ) );
            Assert.True( DateTextParser.TryParseIso( text.AsSpan(), out DateTime fastResult ) );
            Assert.Equal( bclResult.Ticks, fastResult.Ticks );
            Assert.Equal( bclResult.Kind, fastResult.Kind );
        }
    }

    #endregion
}
