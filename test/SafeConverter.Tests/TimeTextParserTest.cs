namespace SafeConverter.Internal;

/// <summary>
/// 固定格式时间文本快速解析测试
/// </summary>
public class TimeTextParserTest {

    #region 测试初始化

    /// <summary>
    /// 把文本转为 UTF-8 字节
    /// </summary>
    private static byte[] ToUtf8( string value ) {
        return Encoding.UTF8.GetBytes( value );
    }

    /// <summary>
    /// 断言字符与 UTF-8 入口返回同一状态与结果
    /// </summary>
    private static void AssertMatches( string text, TimeParseStatus status, TimeOnly expected ) {
        Assert.Equal( status, TimeTextParser.TryParse( text.AsSpan(), out TimeOnly charValue ) );
        Assert.Equal( expected, charValue );
        Assert.Equal( status, TimeTextParser.TryParse( ToUtf8( text ), out TimeOnly byteValue ) );
        Assert.Equal( expected, byteValue );
    }

    #endregion

    #region TryParse

    /// <summary>
    /// 测试解析成功 - 固定时分秒与 1-2 位非补零
    /// </summary>
    [Fact]
    public void TestTryParse_Success() {
        AssertMatches( "12:34:56", TimeParseStatus.Success, new TimeOnly( 12, 34, 56 ) );
        AssertMatches( "12:34", TimeParseStatus.Success, new TimeOnly( 12, 34 ) );
        AssertMatches( "1:2:3", TimeParseStatus.Success, new TimeOnly( 1, 2, 3 ) );
        AssertMatches( "0:0", TimeParseStatus.Success, new TimeOnly( 0, 0 ) );
        AssertMatches( "23:59:59", TimeParseStatus.Success, new TimeOnly( 23, 59, 59 ) );
    }

    /// <summary>
    /// 测试解析成功 - 小数秒按 tick 缩放与尾点
    /// </summary>
    [Fact]
    public void TestTryParse_FractionTicks() {
        TimeOnly baseTime = new TimeOnly( 12, 34, 56 );
        AssertMatches( "12:34:56.1", TimeParseStatus.Success, baseTime.Add( TimeSpan.FromTicks( 1_000_000 ) ) );
        AssertMatches( "12:34:56.123", TimeParseStatus.Success, baseTime.Add( TimeSpan.FromTicks( 1_230_000 ) ) );
        AssertMatches( "12:34:56.1234567", TimeParseStatus.Success, baseTime.Add( TimeSpan.FromTicks( 1_234_567 ) ) );
        AssertMatches( "23:59:59.9999999", TimeParseStatus.Success, new TimeOnly( 23, 59, 59 ).Add( TimeSpan.FromTicks( 9_999_999 ) ) );
        AssertMatches( "12:34:56.", TimeParseStatus.Success, baseTime );
        AssertMatches( "12:34.", TimeParseStatus.Success, new TimeOnly( 12, 34 ) );
    }

    /// <summary>
    /// 测试结构匹配但分量非法 - 返回 Invalid 不回退
    /// </summary>
    [Fact]
    public void TestTryParse_Invalid() {
        AssertMatches( "24:00:00", TimeParseStatus.Invalid, default );
        AssertMatches( "24:00", TimeParseStatus.Invalid, default );
        AssertMatches( "23:60:00", TimeParseStatus.Invalid, default );
        AssertMatches( "23:59:60", TimeParseStatus.Invalid, default );
    }

    /// <summary>
    /// 测试不属于固定结构 - 返回 Unsupported 交由通用解析
    /// </summary>
    [Fact]
    public void TestTryParse_Unsupported() {
        string[] cases = [
            "",
            "12",
            "12:",
            "12:34:",
            "12:34:56 PM",
            "12:34 PM",
            "12:34:56.12345678",
            "12:34.5",
            "2023-01-15T12:34:56",
            "12:34:56Z",
            "1:234:56",
            "12:34:56:78",
            "garbage",
        ];
        foreach ( string text in cases )
            AssertMatches( text, TimeParseStatus.Unsupported, default );
    }

    #endregion
}
