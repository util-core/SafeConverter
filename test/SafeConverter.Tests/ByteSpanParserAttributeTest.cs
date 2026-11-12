using SafeConverter;
namespace SafeConverter.Tests;

/// <summary>
/// 枚举解析入口特性测试 - 字节跨段解析器,每个探针枚举仅由一个重载调用点注册,移除该重载的EnumParse特性后对应用例必失败
/// </summary>
public class ByteSpanParserAttributeTest {

    #region Parse

    /// <summary>
    /// 测试解析 - 字节入口专用探针枚举仅经本重载调用点注册,移除该重载的EnumParse特性后本用例必失败
    /// </summary>
    [Fact]
    public void TestParse_Entry_RegistersProbeEnum() {
        var input = ToBytes( "Two" );
        Assert.Equal( ByteSpanParserParseProbeEnum.Two, ByteSpanParser.Parse<ByteSpanParserParseProbeEnum>( input.AsSpan() ) );
    }

    #endregion

    #region TryParse

    /// <summary>
    /// 测试TryParse - 省略清理参数的入口专用探针枚举仅经本重载调用点注册,移除该重载的EnumParse特性后本用例必失败
    /// </summary>
    [Fact]
    public void TestTryParse_Entry_RegistersProbeEnum() {
        var input = ToBytes( "Two" );
        Assert.True( ByteSpanParser.TryParse<ByteSpanParserTryParseProbeEnum>( input.AsSpan(), out var result ) );
        Assert.Equal( ByteSpanParserTryParseProbeEnum.Two, result );
    }

    /// <summary>
    /// 测试TryParse - 显式清理参数的入口专用探针枚举仅经本重载调用点注册,移除该重载的EnumParse特性后本用例必失败
    /// </summary>
    [Fact]
    public void TestTryParse_IsCleanEntry_RegistersProbeEnum() {
        var input = ToBytes( " Two " );
        Assert.True( ByteSpanParser.TryParse<ByteSpanParserTryParseCleanProbeEnum>( input.AsSpan(), true, out var result ) );
        Assert.Equal( ByteSpanParserTryParseCleanProbeEnum.Two, result );
    }

    #endregion

    #region 辅助操作

    /// <summary>
    /// 将字符串转换为字节数组
    /// </summary>
    private static byte[] ToBytes( string text ) {
        return Encoding.UTF8.GetBytes( text );
    }

    #endregion

}
