namespace SafeConverter.Sample.Verifiers;

/// <summary>
/// TimeSpanParser 全重载调用验证
/// </summary>
public static class TimeSpanParserVerifier {

    #region 字段

    /// <summary>
    /// 二进制缓冲区
    /// </summary>
    private static readonly byte[] _bytes = new byte[64];

    #endregion

    #region Verify

    /// <summary>
    /// 调用 TimeSpanParser 的全部公开重载
    /// </summary>
    public static void Verify() {
        Span<byte> writable = stackalloc byte[64];
        TimeSpanParser.TryParse( _bytes, out _ );
        TimeSpanParser.TryParse( "42".AsSpan(), out _ );
    }

    #endregion
}
