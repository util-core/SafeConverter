namespace SafeConverter.Sample.Verifiers;

/// <summary>
/// CharSpanParser 全重载调用验证
/// </summary>
public static class CharSpanParserVerifier {

    #region 字段

    /// <summary>
    /// 二进制缓冲区
    /// </summary>
    private static readonly byte[] _bytes = new byte[64];

    #endregion

    #region Verify

    /// <summary>
    /// 调用 CharSpanParser 的全部公开重载
    /// </summary>
    public static void Verify() {
        Span<byte> writable = stackalloc byte[64];
        CharSpanParser.TryParse<int>( "42".AsSpan(), out _ );
        CharSpanParser.TryParse<int>( "42".AsSpan(), true, out _ );
        CharSpanParser.TryParseObject<object>( "42".AsSpan(), out _ );
    }

    #endregion
}
