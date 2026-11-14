namespace SafeConverter;

/// <summary>
/// DateTimeOffset 尝试转换测试
/// </summary>
public class SafeConvertTryToDateTimeOffsetTest {

    #region TryToDateTimeOffset

    /// <summary>
    /// 测试尝试转换为 DateTimeOffset - 字符串、字符跨度、泛型输入与装箱对象
    /// </summary>
    [Fact]
    public void TestTryToDateTimeOffset_SuccessPaths() {
        SafeConvert.TryToDateTimeOffset( "2023-01-01T12:30:00+08:00", out DateTimeOffset expected );
        Assert.True( SafeConvert.TryToDateTimeOffset( "2023-01-01T12:30:00+08:00", out DateTimeOffset fromString ) );
        Assert.Equal( expected, fromString );
        Assert.True( SafeConvert.TryToDateTimeOffset( "2023-01-01T12:30:00+08:00".AsSpan(), out DateTimeOffset fromSpan ) );
        Assert.Equal( expected, fromSpan );
        Assert.True( SafeConvert.TryToDateTimeOffset( expected, out DateTimeOffset fromTyped ) );
        Assert.Equal( expected, fromTyped );
        Assert.True( SafeConvert.TryToDateTimeOffset( (object)"2023-01-01T12:30:00+08:00", out DateTimeOffset fromObject ) );
        Assert.Equal( expected, fromObject );
    }

    /// <summary>
    /// 测试尝试转换为 DateTimeOffset - 失败返回 false 且结果为 default
    /// </summary>
    [Fact]
    public void TestTryToDateTimeOffset_Failure() {
        Assert.False( SafeConvert.TryToDateTimeOffset( string.Empty, out DateTimeOffset emptyText ) );
        Assert.Equal( default( DateTimeOffset ), emptyText );
        Assert.False( SafeConvert.TryToDateTimeOffset( ReadOnlySpan<char>.Empty, out DateTimeOffset emptySpan ) );
        Assert.Equal( default( DateTimeOffset ), emptySpan );
        Assert.False( SafeConvert.TryToDateTimeOffset( (object)null, out DateTimeOffset nullObject ) );
        Assert.Equal( default( DateTimeOffset ), nullObject );
    }

    /// <summary>
    /// 测试尝试转换为 DateTimeOffset - UTF-8 文本字节跨度与低层解析器一致
    /// </summary>
    [Fact]
    public void TestTryToDateTimeOffsetFromUtf8_FromUtf8() {
        byte[] text = Encoding.UTF8.GetBytes( "2023-01-01T12:30:00+08:00" );
        bool expectedOk = ByteSpanParser.TryParse<DateTimeOffset>( text, out DateTimeOffset expected );
        bool ok = SafeConvert.TryToDateTimeOffsetFromUtf8( text, out DateTimeOffset result );
        Assert.Equal( expectedOk, ok );
        Assert.Equal( expected, result );
        Assert.False( SafeConvert.TryToDateTimeOffsetFromUtf8( ReadOnlySpan<byte>.Empty, out DateTimeOffset empty ) );
        Assert.Equal( default( DateTimeOffset ), empty );
    }

    #endregion
}
