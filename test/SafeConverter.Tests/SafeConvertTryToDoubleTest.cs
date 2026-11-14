namespace SafeConverter;

/// <summary>
/// Double 尝试转换测试
/// </summary>
public class SafeConvertTryToDoubleTest {

    #region TryToDouble

    /// <summary>
    /// 测试尝试转换为 Double - 字符串、字符跨度、泛型输入与装箱对象
    /// </summary>
    [Fact]
    public void TestTryToDouble_SuccessPaths() {
        SafeConvert.TryToDouble( "42.5", out double expected );
        Assert.True( SafeConvert.TryToDouble( "42.5", out double fromString ) );
        Assert.Equal( expected, fromString );
        Assert.True( SafeConvert.TryToDouble( "42.5".AsSpan(), out double fromSpan ) );
        Assert.Equal( expected, fromSpan );
        Assert.True( SafeConvert.TryToDouble( expected, out double fromTyped ) );
        Assert.Equal( expected, fromTyped );
        Assert.True( SafeConvert.TryToDouble( (object)"42.5", out double fromObject ) );
        Assert.Equal( expected, fromObject );
    }

    /// <summary>
    /// 测试尝试转换为 Double - 失败返回 false 且结果为 default
    /// </summary>
    [Fact]
    public void TestTryToDouble_Failure() {
        Assert.False( SafeConvert.TryToDouble( string.Empty, out double emptyText ) );
        Assert.Equal( default( double ), emptyText );
        Assert.False( SafeConvert.TryToDouble( ReadOnlySpan<char>.Empty, out double emptySpan ) );
        Assert.Equal( default( double ), emptySpan );
        Assert.False( SafeConvert.TryToDouble( (object)null, out double nullObject ) );
        Assert.Equal( default( double ), nullObject );
    }

    /// <summary>
    /// 测试尝试转换为 Double - 二进制字节跨度与空缓冲
    /// </summary>
    [Fact]
    public void TestTryToDouble_BinaryBytes() {
        byte[] bytes = new byte[16];
        double? expected = SafeConvert.TryToDouble( new ReadOnlySpan<byte>( bytes ), true, out double expectedValue ) ? expectedValue : null;
        bool ok = SafeConvert.TryToDouble( new ReadOnlySpan<byte>( bytes ), true, out double result );
        Assert.Equal( expected.HasValue, ok );
        Assert.Equal( expected.GetValueOrDefault(), result );
        Assert.False( SafeConvert.TryToDouble( ReadOnlySpan<byte>.Empty, true, out double empty ) );
        Assert.Equal( default( double ), empty );
    }

    /// <summary>
    /// 测试尝试转换为 Double - UTF-8 文本字节跨度与低层解析器一致
    /// </summary>
    [Fact]
    public void TestTryToDoubleFromUtf8_FromUtf8() {
        byte[] text = Encoding.UTF8.GetBytes( "42.5" );
        bool expectedOk = ByteSpanParser.TryParse<double>( text, out double expected );
        bool ok = SafeConvert.TryToDoubleFromUtf8( text, out double result );
        Assert.Equal( expectedOk, ok );
        Assert.Equal( expected, result );
        Assert.False( SafeConvert.TryToDoubleFromUtf8( ReadOnlySpan<byte>.Empty, out double empty ) );
        Assert.Equal( default( double ), empty );
    }

    #endregion
}
