namespace SafeConverter;

/// <summary>
/// Int64 尝试转换测试
/// </summary>
public class SafeConvertTryToInt64Test {

    #region TryToInt64

    /// <summary>
    /// 测试尝试转换为 Int64 - 字符串、字符跨度、泛型输入与装箱对象
    /// </summary>
    [Fact]
    public void TestTryToInt64_SuccessPaths() {
        SafeConvert.TryToInt64( "42", out long expected );
        Assert.True( SafeConvert.TryToInt64( "42", out long fromString ) );
        Assert.Equal( expected, fromString );
        Assert.True( SafeConvert.TryToInt64( "42".AsSpan(), out long fromSpan ) );
        Assert.Equal( expected, fromSpan );
        Assert.True( SafeConvert.TryToInt64( expected, out long fromTyped ) );
        Assert.Equal( expected, fromTyped );
        Assert.True( SafeConvert.TryToInt64( (object)"42", out long fromObject ) );
        Assert.Equal( expected, fromObject );
    }

    /// <summary>
    /// 测试尝试转换为 Int64 - 失败返回 false 且结果为 default
    /// </summary>
    [Fact]
    public void TestTryToInt64_Failure() {
        Assert.False( SafeConvert.TryToInt64( string.Empty, out long emptyText ) );
        Assert.Equal( default( long ), emptyText );
        Assert.False( SafeConvert.TryToInt64( ReadOnlySpan<char>.Empty, out long emptySpan ) );
        Assert.Equal( default( long ), emptySpan );
        Assert.False( SafeConvert.TryToInt64( (object)null, out long nullObject ) );
        Assert.Equal( default( long ), nullObject );
    }

    /// <summary>
    /// 测试尝试转换为 Int64 - 二进制字节跨度与空缓冲
    /// </summary>
    [Fact]
    public void TestTryToInt64_BinaryBytes() {
        byte[] bytes = new byte[16];
        long? expected = SafeConvert.TryToInt64( new ReadOnlySpan<byte>( bytes ), true, out long expectedValue ) ? expectedValue : null;
        bool ok = SafeConvert.TryToInt64( new ReadOnlySpan<byte>( bytes ), true, out long result );
        Assert.Equal( expected.HasValue, ok );
        Assert.Equal( expected.GetValueOrDefault(), result );
        Assert.False( SafeConvert.TryToInt64( ReadOnlySpan<byte>.Empty, true, out long empty ) );
        Assert.Equal( default( long ), empty );
    }

    /// <summary>
    /// 测试尝试转换为 Int64 - UTF-8 文本字节跨度与低层解析器一致
    /// </summary>
    [Fact]
    public void TestTryToInt64FromUtf8_FromUtf8() {
        byte[] text = Encoding.UTF8.GetBytes( "42" );
        bool expectedOk = ByteSpanParser.TryParse<long>( text, out long expected );
        bool ok = SafeConvert.TryToInt64FromUtf8( text, out long result );
        Assert.Equal( expectedOk, ok );
        Assert.Equal( expected, result );
        Assert.False( SafeConvert.TryToInt64FromUtf8( ReadOnlySpan<byte>.Empty, out long empty ) );
        Assert.Equal( default( long ), empty );
    }

    #endregion

}
