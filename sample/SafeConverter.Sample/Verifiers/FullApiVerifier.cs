namespace SafeConverter.Sample.Verifiers;

/// <summary>
/// 全部公开 API 示例汇总
/// </summary>
public static class FullApiVerifier {
    /// <summary>
    /// 运行全部工具类的公开方法示例
    /// </summary>
    public static void Verify() {
        BufferConvertVerifier.Verify();
        ByteSpanParserVerifier.Verify();
        CharSpanParserVerifier.Verify();
        EnumParserApiVerifier.Verify();
        EnumResolverCatalogVerifier.Verify();
        EnumParserVerifier.Verify();
        EnumHelperVerifier.Verify();
        GenericTypeConverterVerifier.Verify();
        SafeConvertVerifier.Verify();
        SafeConvertEnumVerifier.Verify();
        TimeConvertVerifier.Verify();
        TimeSpanParserVerifier.Verify();
    }
}
