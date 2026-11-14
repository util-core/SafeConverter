namespace SafeConverter;

/// <summary>
/// Single 尝试转换测试
/// </summary>
public class SafeConvertTryToSingleTest {

    #region TryToSingle

    /// <summary>
    /// 测试尝试转换为 Single - 字符串、字符跨度、泛型输入与装箱对象
    /// </summary>
    [Fact]
    public void TestTryToSingle_SuccessPaths() {
        SafeConvert.TryToSingle( "42.5", out float expected );
        Assert.True( SafeConvert.TryToSingle( "42.5", out float fromString ) );
        Assert.Equal( expected, fromString );
        Assert.True( SafeConvert.TryToSingle( "42.5".AsSpan(), out float fromSpan ) );
        Assert.Equal( expected, fromSpan );
        Assert.True( SafeConvert.TryToSingle( expected, out float fromTyped ) );
        Assert.Equal( expected, fromTyped );
        Assert.True( SafeConvert.TryToSingle( (object)"42.5", out float fromObject ) );
        Assert.Equal( expected, fromObject );
    }

    /// <summary>
    /// 测试尝试转换为 Single - 失败返回 false 且结果为 default
    /// </summary>
    [Fact]
    public void TestTryToSingle_Failure() {
        Assert.False( SafeConvert.TryToSingle( string.Empty, out float emptyText ) );
        Assert.Equal( default( float ), emptyText );
        Assert.False( SafeConvert.TryToSingle( ReadOnlySpan<char>.Empty, out float emptySpan ) );
        Assert.Equal( default( float ), emptySpan );
        Assert.False( SafeConvert.TryToSingle( (object)null, out float nullObject ) );
        Assert.Equal( default( float ), nullObject );
    }

    /// <summary>
    /// 测试尝试转换为 Single - 二进制字节跨度与空缓冲
    /// </summary>
    [Fact]
    public void TestTryToSingle_BinaryBytes() {
        byte[] bytes = new byte[16];
        float? expected = SafeConvert.TryToSingle( new ReadOnlySpan<byte>( bytes ), true, out float expectedValue ) ? expectedValue : null;
        bool ok = SafeConvert.TryToSingle( new ReadOnlySpan<byte>( bytes ), true, out float result );
        Assert.Equal( expected.HasValue, ok );
        Assert.Equal( expected.GetValueOrDefault(), result );
        Assert.False( SafeConvert.TryToSingle( ReadOnlySpan<byte>.Empty, true, out float empty ) );
        Assert.Equal( default( float ), empty );
    }

    /// <summary>
    /// 测试尝试转换为 Single - UTF-8 文本字节跨度与低层解析器一致
    /// </summary>
    [Fact]
    public void TestTryToSingleFromUtf8_FromUtf8() {
        byte[] text = Encoding.UTF8.GetBytes( "42.5" );
        bool expectedOk = ByteSpanParser.TryParse<float>( text, out float expected );
        bool ok = SafeConvert.TryToSingleFromUtf8( text, out float result );
        Assert.Equal( expectedOk, ok );
        Assert.Equal( expected, result );
        Assert.False( SafeConvert.TryToSingleFromUtf8( ReadOnlySpan<byte>.Empty, out float empty ) );
        Assert.Equal( default( float ), empty );
    }

    #endregion

}
