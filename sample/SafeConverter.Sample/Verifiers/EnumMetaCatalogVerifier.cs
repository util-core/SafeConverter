using SafeConverter.Enums;

namespace SafeConverter.Sample.Verifiers;

/// <summary>
/// EnumMetaCatalog 全重载调用验证
/// </summary>
public static class EnumMetaCatalogVerifier {

    #region 字段

    /// <summary>
    /// 二进制缓冲区
    /// </summary>
    private static readonly byte[] _bytes = new byte[64];

    #endregion

    #region Verify

    /// <summary>
    /// 调用 EnumMetaCatalog 的全部公开重载
    /// </summary>
    public static void Verify() {
        Span<byte> writable = stackalloc byte[64];
        EnumMetaCatalog.GetMeta( typeof( SampleColor ) );
        EnumMetaCatalog.Add( typeof( SampleColor ), new SampleColorMeta() );
        EnumMetaCatalog.TryAdd( typeof( SampleColor ), new SampleColorMeta() );
    }

    #endregion
}
