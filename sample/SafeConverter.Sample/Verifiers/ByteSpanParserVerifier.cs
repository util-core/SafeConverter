namespace SafeConverter.Sample.Verifiers;

/// <summary>
/// ByteSpanParser 全重载调用验证
/// </summary>
public static class ByteSpanParserVerifier {

    #region 字段

    /// <summary>
    /// 二进制缓冲区
    /// </summary>
    private static readonly byte[] _bytes = new byte[64];

    #endregion

    #region Verify

    /// <summary>
    /// 调用 ByteSpanParser 的全部公开重载
    /// </summary>
    public static void Verify() {
        Span<byte> writable = stackalloc byte[64];
        ByteSpanParser.Parse<int>( _bytes, true );
        ByteSpanParser.TryParse<int>( _bytes, out _ );
        ByteSpanParser.TryParse<int>( _bytes, true, out _ );
        ByteSpanParser.TryParseBool<bool>( _bytes, out _ );
        ByteSpanParser.TryParseDateTime<DateTime>( _bytes, out _ );
        ByteSpanParser.TryParseDateTimeOffset<DateTimeOffset>( _bytes, out _ );
        ByteSpanParser.TryParseDateOnly<DateOnly>( _bytes, out _ );
        ByteSpanParser.TryParseTimeOnly<TimeOnly>( _bytes, out _ );
        ByteSpanParser.TryParseGuid<Guid>( _bytes, out _ );
        ByteSpanParser.TryParseString<string>( _bytes, out _ );
        ByteSpanParser.TryParseObject<object>( _bytes, out _ );
    }

    #endregion
}
