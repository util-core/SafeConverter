namespace SafeConverter.Sample.Verifiers;

/// <summary>
/// 全工具类入口汇总
/// </summary>
public static class FullApiVerifier {
    /// <summary>
    /// 调用全部工具类的全部公开重载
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
        SpanCleanerVerifier.Verify();
        TimeConvertVerifier.Verify();
        TimeSpanParserVerifier.Verify();
        TimestampHelperVerifier.Verify();
    }
}
