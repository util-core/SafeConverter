namespace SafeConverter.Sample.Verifiers;

/// <summary>
/// TimestampHelper 全重载调用验证
/// </summary>
public static class TimestampHelperVerifier {

    #region 字段

    /// <summary>
    /// 二进制缓冲区
    /// </summary>
    private static readonly byte[] _bytes = new byte[64];

    #endregion

    #region Verify

    /// <summary>
    /// 调用 TimestampHelper 的全部公开重载
    /// </summary>
    public static void Verify() {
        Span<byte> writable = stackalloc byte[64];
        TimestampHelper.TryConvert( 42L, out _ );
        TimestampHelper.ToDateTimeOrNull( 42L );
    }

    #endregion
}
