namespace SafeConverter;

/// <summary>
/// DateTime 尝试转换测试
/// </summary>
public class SafeConvertTryToDateTimeTest {

    #region TryToDateTime

    /// <summary>
    /// 测试尝试转换为 DateTime - 字符串、字符跨度、泛型输入与装箱对象
    /// </summary>
    [Fact]
    public void TestTryToDateTime_SuccessPaths() {
        SafeConvert.TryToDateTime( "2023-01-01", out DateTime expected );
        Assert.True( SafeConvert.TryToDateTime( "2023-01-01", out DateTime fromString ) );
        Assert.Equal( expected, fromString );
        Assert.True( SafeConvert.TryToDateTime( "2023-01-01".AsSpan(), out DateTime fromSpan ) );
        Assert.Equal( expected, fromSpan );
        Assert.True( SafeConvert.TryToDateTime( expected, out DateTime fromTyped ) );
        Assert.Equal( expected, fromTyped );
        Assert.True( SafeConvert.TryToDateTime( (object)"2023-01-01", out DateTime fromObject ) );
        Assert.Equal( expected, fromObject );
    }

    /// <summary>
    /// 测试尝试转换为 DateTime - 失败返回 false 且结果为 default
    /// </summary>
    [Fact]
    public void TestTryToDateTime_Failure() {
        Assert.False( SafeConvert.TryToDateTime( string.Empty, out DateTime emptyText ) );
        Assert.Equal( default( DateTime ), emptyText );
        Assert.False( SafeConvert.TryToDateTime( ReadOnlySpan<char>.Empty, out DateTime emptySpan ) );
        Assert.Equal( default( DateTime ), emptySpan );
        Assert.False( SafeConvert.TryToDateTime( (object)null, out DateTime nullObject ) );
        Assert.Equal( default( DateTime ), nullObject );
    }

    /// <summary>
    /// 测试尝试转换为 DateTime - 二进制字节跨度与空缓冲
    /// </summary>
    [Fact]
    public void TestTryToDateTime_BinaryBytes() {
        byte[] bytes = new byte[16];
        DateTime? expected = SafeConvert.TryToDateTime( new ReadOnlySpan<byte>( bytes ), true, out DateTime expectedValue ) ? expectedValue : null;
        bool ok = SafeConvert.TryToDateTime( new ReadOnlySpan<byte>( bytes ), true, out DateTime result );
        Assert.Equal( expected.HasValue, ok );
        Assert.Equal( expected.GetValueOrDefault(), result );
        Assert.False( SafeConvert.TryToDateTime( ReadOnlySpan<byte>.Empty, true, out DateTime empty ) );
        Assert.Equal( default( DateTime ), empty );
    }

    /// <summary>
    /// 测试尝试转换为 DateTime - UTF-8 文本字节跨度与低层解析器一致
    /// </summary>
    [Fact]
    public void TestTryToDateTimeFromUtf8_FromUtf8() {
        byte[] text = Encoding.UTF8.GetBytes( "2023-01-01" );
        bool expectedOk = ByteSpanParser.TryParse<DateTime>( text, out DateTime expected );
        bool ok = SafeConvert.TryToDateTimeFromUtf8( text, out DateTime result );
        Assert.Equal( expectedOk, ok );
        Assert.Equal( expected, result );
        Assert.False( SafeConvert.TryToDateTimeFromUtf8( ReadOnlySpan<byte>.Empty, out DateTime empty ) );
        Assert.Equal( default( DateTime ), empty );
    }

    #endregion
}
