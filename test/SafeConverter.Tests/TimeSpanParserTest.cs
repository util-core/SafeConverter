using SafeConverter;
namespace SafeConverter.Tests;

/// <summary>
/// 时间跨度解析器测试
/// </summary>
[Collection( "ZeroAllocation" )]
public class TimeSpanParserTest {

    #region TryParse

    /// <summary>
    /// 测试空输入与空白输入
    /// </summary>
    [Fact]
    public void TestTryParse_EmptyOrWhiteSpace() {
        Assert.False( TimeSpanParser.TryParse( "", out var result ) );
        Assert.False( TimeSpanParser.TryParse( " ", out result ) );
        Assert.False( TimeSpanParser.TryParse( "\t", out result ) );
        Assert.False( TimeSpanParser.TryParse( "\n", out result ) );
        Assert.False( TimeSpanParser.TryParse( " \t\n ", out result ) );
    }

    /// <summary>
    /// 测试单个单位
    /// </summary>
    [Fact]
    public void TestTryParse_SimpleUnits() {
        Assert.True( TimeSpanParser.TryParse( "10s", out var result ) );
        Assert.Equal( TimeSpan.FromSeconds( 10 ), result );

        Assert.True( TimeSpanParser.TryParse( "50ms", out result ) );
        Assert.Equal( TimeSpan.FromMilliseconds( 50 ), result );

        Assert.True( TimeSpanParser.TryParse( "1m", out result ) );
        Assert.Equal( TimeSpan.FromMinutes( 1 ), result );

        Assert.True( TimeSpanParser.TryParse( "1h", out result ) );
        Assert.Equal( TimeSpan.FromHours( 1 ), result );

        Assert.True( TimeSpanParser.TryParse( "2d", out result ) );
        Assert.Equal( TimeSpan.FromDays( 2 ), result );

        Assert.True( TimeSpanParser.TryParse( "0s", out result ) );
        Assert.Equal( TimeSpan.Zero, result );
    }

    /// <summary>
    /// 测试组合格式
    /// </summary>
    [Fact]
    public void TestTryParse_Combined() {
        Assert.True( TimeSpanParser.TryParse( "1h30m", out var result ) );
        Assert.Equal( new TimeSpan( 0, 1, 30, 0 ), result );

        Assert.True( TimeSpanParser.TryParse( "1h30m10s", out result ) );
        Assert.Equal( new TimeSpan( 0, 1, 30, 10 ), result );

        Assert.True( TimeSpanParser.TryParse( "1d 12h", out result ) );
        Assert.Equal( new TimeSpan( 1, 12, 0, 0 ), result );
    }

    /// <summary>
    /// 测试小数
    /// </summary>
    [Fact]
    public void TestTryParse_Fraction() {
        Assert.True( TimeSpanParser.TryParse( "1.5h", out var result ) );
        Assert.Equal( TimeSpan.FromHours( 1.5 ), result );

        Assert.True( TimeSpanParser.TryParse( "0.5ms", out result ) );
        Assert.Equal( TimeSpan.FromMilliseconds( 0.5 ), result );

        Assert.True( TimeSpanParser.TryParse( "1.5d", out result ) );
        Assert.Equal( TimeSpan.FromDays( 1.5 ), result );
    }

    /// <summary>
    /// 测试正负号
    /// </summary>
    [Fact]
    public void TestTryParse_Sign() {
        Assert.True( TimeSpanParser.TryParse( "-30s", out var result ) );
        Assert.Equal( TimeSpan.FromSeconds( -30 ), result );

        Assert.True( TimeSpanParser.TryParse( "+10s", out result ) );
        Assert.Equal( TimeSpan.FromSeconds( 10 ), result );

        Assert.True( TimeSpanParser.TryParse( "-1h30m", out result ) );
        Assert.Equal( new TimeSpan( 0, -1, -30, 0 ), result );
    }

    /// <summary>
    /// 测试单位大小写不敏感
    /// </summary>
    [Fact]
    public void TestTryParse_CaseInsensitive() {
        Assert.True( TimeSpanParser.TryParse( "10S", out var result ) );
        Assert.Equal( TimeSpan.FromSeconds( 10 ), result );

        Assert.True( TimeSpanParser.TryParse( "50MS", out result ) );
        Assert.Equal( TimeSpan.FromMilliseconds( 50 ), result );

        Assert.True( TimeSpanParser.TryParse( "1H30M", out result ) );
        Assert.Equal( new TimeSpan( 0, 1, 30, 0 ), result );

        Assert.True( TimeSpanParser.TryParse( "-30S", out result ) );
        Assert.Equal( TimeSpan.FromSeconds( -30 ), result );
    }

    /// <summary>
    /// 测试前后空白
    /// </summary>
    [Fact]
    public void TestTryParse_WhiteSpaceAround() {
        Assert.True( TimeSpanParser.TryParse( " 10 s ", out var result ) );
        Assert.Equal( TimeSpan.FromSeconds( 10 ), result );

        Assert.True( TimeSpanParser.TryParse( "\t10s\n", out result ) );
        Assert.Equal( TimeSpan.FromSeconds( 10 ), result );
    }

    /// <summary>
    /// 测试标准格式回退
    /// </summary>
    [Fact]
    public void TestTryParse_StandardFallback() {
        Assert.True( TimeSpanParser.TryParse( "1:30", out var result ) );
        Assert.Equal( new TimeSpan( 0, 1, 30, 0 ), result );

        Assert.True( TimeSpanParser.TryParse( "1.5:30", out result ) );
        Assert.Equal( new TimeSpan( 1, 5, 30, 0 ), result );

        // 纯数字按 .NET 标准语义解析为天数
        Assert.True( TimeSpanParser.TryParse( "10", out result ) );
        Assert.Equal( TimeSpan.FromDays( 10 ), result );

        Assert.True( TimeSpanParser.TryParse( "-10", out result ) );
        Assert.Equal( TimeSpan.FromDays( -10 ), result );
    }

    /// <summary>
    /// 测试非法输入与溢出
    /// </summary>
    [Fact]
    public void TestTryParse_Invalid() {
        Assert.False( TimeSpanParser.TryParse( "abc", out var result ) );
        Assert.False( TimeSpanParser.TryParse( "10x", out result ) );
        Assert.False( TimeSpanParser.TryParse( "1h30", out result ) );
        Assert.False( TimeSpanParser.TryParse( "1.5.5s", out result ) );
        Assert.False( TimeSpanParser.TryParse( "1h30m5", out result ) );
        Assert.False( TimeSpanParser.TryParse( "10秒", out result ) );
        Assert.False( TimeSpanParser.TryParse( "١٠s", out result ) );
        // 溢出:超出 TimeSpan 可表示范围
        Assert.False( TimeSpanParser.TryParse( "999999999999999999d", out result ) );
        Assert.False( TimeSpanParser.TryParse( "99999999999h", out result ) );
    }

    /// <summary>
    /// 测试 UTF-8 字节输入
    /// </summary>
    [Fact]
    public void TestTryParse_Byte() {
        Assert.True( TimeSpanParser.TryParse( Encoding.UTF8.GetBytes( "10s" ), out var result ) );
        Assert.Equal( TimeSpan.FromSeconds( 10 ), result );

        Assert.True( TimeSpanParser.TryParse( Encoding.UTF8.GetBytes( "1h30m" ), out result ) );
        Assert.Equal( new TimeSpan( 0, 1, 30, 0 ), result );

        Assert.True( TimeSpanParser.TryParse( Encoding.UTF8.GetBytes( "-30s" ), out result ) );
        Assert.Equal( TimeSpan.FromSeconds( -30 ), result );

        // 标准格式回退
        Assert.True( TimeSpanParser.TryParse( Encoding.UTF8.GetBytes( "1:30" ), out result ) );
        Assert.Equal( new TimeSpan( 0, 1, 30, 0 ), result );

        Assert.True( TimeSpanParser.TryParse( Encoding.UTF8.GetBytes( "10" ), out result ) );
        Assert.Equal( TimeSpan.FromDays( 10 ), result );

        // 非法输入
        Assert.False( TimeSpanParser.TryParse( Encoding.UTF8.GetBytes( "abc" ), out result ) );
        Assert.False( TimeSpanParser.TryParse( Encoding.UTF8.GetBytes( "10秒" ), out result ) );
        // 非法 UTF-8 序列,解码为替换字符后解析失败
        Assert.False( TimeSpanParser.TryParse( new byte[] { 0xFF, 0xFE }, out result ) );
        // 空字节输入
        Assert.False( TimeSpanParser.TryParse( Array.Empty<byte>(), out result ) );
    }

    /// <summary>
    /// 测试超长字节输入的解析与栈阈值边界
    /// </summary>
    [Fact]
    public void TestTryParse_ByteOverThreshold() {
        string longInput = "1h" + new string( ' ', 300 );
        Assert.True( TimeSpanParser.TryParse( Encoding.UTF8.GetBytes( longInput ), out TimeSpan result ) );
        Assert.Equal( TimeSpan.FromHours( 1 ), result );
        Assert.False( TimeSpanParser.TryParse( Encoding.UTF8.GetBytes( new string( 'x', 300 ) ), out TimeSpan asciiLong ) );
        Assert.Equal( TimeSpan.Zero, asciiLong );
        Assert.False( TimeSpanParser.TryParse( Encoding.UTF8.GetBytes( new string( 'ａ', 300 ) ), out TimeSpan wideLong ) );
        Assert.Equal( TimeSpan.Zero, wideLong );
        Assert.False( TimeSpanParser.TryParse( Encoding.UTF8.GetBytes( new string( 'x', 5000 ) ), out TimeSpan overLimit ) );
        Assert.Equal( TimeSpan.Zero, overLimit );
        Assert.False( TimeSpanParser.TryParse( Encoding.UTF8.GetBytes( new string( 'ａ', 5000 ) ), out TimeSpan wideOverLimit ) );
        Assert.Equal( TimeSpan.Zero, wideOverLimit );
    }

    /// <summary>
    /// 测试分量溢出与 UTF-8 纯空白输入
    /// </summary>
    [Fact]
    public void TestTryParse_ComponentOverflowAndBlankUtf8() {
        // 2e10 天先被 number > MaxValue/unitTicks 守卫拒绝
        Assert.False( TimeSpanParser.TryParse( "20000000000d".AsSpan(), out TimeSpan charResult ) );
        Assert.Equal( TimeSpan.Zero, charResult );
        Assert.False( TimeSpanParser.TryParse( Encoding.UTF8.GetBytes( "20000000000d" ), out TimeSpan byteResult ) );
        Assert.Equal( TimeSpan.Zero, byteResult );

        // UTF-8 纯空白:快速解析无分量,标准回退同样失败
        Assert.False( TimeSpanParser.TryParse( Encoding.UTF8.GetBytes( " " ), out TimeSpan blank ) );
        Assert.Equal( TimeSpan.Zero, blank );
    }

    #endregion
}
