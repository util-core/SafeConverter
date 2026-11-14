namespace SafeConverter.Sample.Verifiers;

/// <summary>
/// TimeConvert 全重载调用验证
/// </summary>
public static class TimeConvertVerifier {

    #region 字段

    /// <summary>
    /// 二进制缓冲区
    /// </summary>
    private static readonly byte[] _bytes = new byte[64];

    #endregion

    #region Verify

    /// <summary>
    /// 调用 TimeConvert 的全部公开重载
    /// </summary>
    public static void Verify() {
        Span<byte> writable = stackalloc byte[64];
        TimeConvert.Normalize( default );
        TimeConvert.Normalize( default, null );
        TimeConvert.Normalize( default );
        TimeConvert.Normalize( default, null );
        TimeConvert.Normalize( default );
        TimeConvert.Normalize( default, null );
        TimeConvert.Normalize( default );
        TimeConvert.Normalize( default, null );
        TimeConvert.GetTimeFromUnixTimeMilliseconds( 42L );
        TimeConvert.GetTimeFromUnixTimeSeconds( 42L );
    }

    #endregion
}
