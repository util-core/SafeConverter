namespace SafeConverter.Sample.Verifiers;

/// <summary>
/// SpanCleaner 全重载调用验证
/// </summary>
public static class SpanCleanerVerifier {

    #region 字段

    /// <summary>
    /// 二进制缓冲区
    /// </summary>
    private static readonly byte[] _bytes = new byte[64];

    #endregion

    #region Verify

    /// <summary>
    /// 调用 SpanCleaner 的全部公开重载
    /// </summary>
    public static void Verify() {
        Span<byte> writable = stackalloc byte[64];
        SpanCleaner.Trim( "42".AsSpan(), true );
        SpanCleaner.Trim( _bytes, true );
        SpanCleaner.TrimAll( "42".AsSpan() );
        SpanCleaner.TrimAll( _bytes );
        SpanCleaner.Unquote( "42".AsSpan() );
        SpanCleaner.Unquote( _bytes );
        SpanCleaner.Clean( "42".AsSpan() );
        SpanCleaner.Clean( _bytes );
    }

    #endregion
}
