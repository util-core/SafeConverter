namespace SafeConverter.Sample.Verifiers;

/// <summary>
/// CharSpanParser 示例:解析字符跨度并按需清洗引号与空白
/// </summary>
public static class CharSpanParserVerifier {

    #region Verify

    /// <summary>
    /// 演示泛型入口、清洗开关与 object 推断
    /// </summary>
    public static void Verify() {
        Require( CharSpanParser.TryParse<int>( "  \"1,234\"  ".AsSpan(), out int cleaned ) && cleaned == 1234, "TryParse<int> 默认清洗" );
        Require( CharSpanParser.TryParse<int>( "\"42\"".AsSpan(), false, out _ ) == false, "TryParse<int> isClean:false 保留引号" );
        Require( CharSpanParser.TryParse<int>( "42".AsSpan(), false, out int raw ) && raw == 42, "TryParse<int> isClean:false 干净输入" );
        Require( CharSpanParser.TryParse<SampleColor>( " green ".AsSpan(), out SampleColor color ) && color == SampleColor.Green, "TryParse 枚举目标" );
        Require( CharSpanParser.TryParseObject<object>( "42".AsSpan(), out object number ) && number is int value && value == 42, "TryParseObject 数值" );
        Require( CharSpanParser.TryParseObject<object>( "hello".AsSpan(), out object text ) && text is string and "hello", "TryParseObject 文本" );
    }

    #endregion
}
