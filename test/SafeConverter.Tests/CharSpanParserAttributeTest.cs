using SafeConverter;
namespace SafeConverter.Tests;

/// <summary>
/// 枚举解析入口特性测试 - 字符跨段解析器,每个探针枚举仅由一个重载调用点注册,移除该重载的EnumParse特性后对应用例必失败
/// </summary>
public class CharSpanParserAttributeTest {

    #region Parse

    /// <summary>
    /// 测试解析 - 字符入口专用探针枚举仅经本重载调用点注册,移除该重载的EnumParse特性后本用例必失败
    /// </summary>
    [Fact]
    public void TestParse_Entry_RegistersProbeEnum() {
        Assert.Equal( CharSpanParserParseProbeEnum.Two, CharSpanParser.Parse<CharSpanParserParseProbeEnum>( "Two".AsSpan() ) );
    }

    #endregion

    #region TryParse

    /// <summary>
    /// 测试TryParse - 省略清理参数的入口专用探针枚举仅经本重载调用点注册,移除该重载的EnumParse特性后本用例必失败
    /// </summary>
    [Fact]
    public void TestTryParse_Entry_RegistersProbeEnum() {
        Assert.True( CharSpanParser.TryParse<CharSpanParserTryParseProbeEnum>( "Two".AsSpan(), out var result ) );
        Assert.Equal( CharSpanParserTryParseProbeEnum.Two, result );
    }

    /// <summary>
    /// 测试TryParse - 显式清理参数的入口专用探针枚举仅经本重载调用点注册,移除该重载的EnumParse特性后本用例必失败
    /// </summary>
    [Fact]
    public void TestTryParse_IsCleanEntry_RegistersProbeEnum() {
        Assert.True( CharSpanParser.TryParse<CharSpanParserTryParseCleanProbeEnum>( " Two ".AsSpan(), true, out var result ) );
        Assert.Equal( CharSpanParserTryParseCleanProbeEnum.Two, result );
    }

    #endregion

}
