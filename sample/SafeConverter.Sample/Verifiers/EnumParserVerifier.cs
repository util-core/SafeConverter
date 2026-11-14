namespace SafeConverter.Sample.Verifiers;

/// <summary>
/// EnumParser 全重载调用验证
/// </summary>
public static class EnumParserVerifier {

    #region 字段

    /// <summary>
    /// 二进制缓冲区
    /// </summary>
    private static readonly byte[] _bytes = new byte[64];

    #endregion

    #region Verify

    /// <summary>
    /// 调用 EnumParser 的全部公开重载
    /// </summary>
    public static void Verify() {
        Span<byte> writable = stackalloc byte[64];
        EnumParser.Parse<SampleColor>( _bytes );
        EnumParser.TryParse<SampleColor>( _bytes, out _ );
        EnumParser.Parse<SampleColor>( "42".AsSpan() );
        EnumParser.TryParse<SampleColor>( "42".AsSpan(), out _ );
    }

    #endregion
}
