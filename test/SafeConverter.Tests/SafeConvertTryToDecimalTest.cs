namespace SafeConverter;

/// <summary>
/// Decimal 尝试转换测试
/// </summary>
public class SafeConvertTryToDecimalTest {

    #region TryToDecimal

    /// <summary>
    /// 测试尝试转换为 Decimal - 字符串、字符跨度、泛型输入与装箱对象
    /// </summary>
    [Fact]
    public void TestTryToDecimal_SuccessPaths() {
        SafeConvert.TryToDecimal( "42.5", out decimal expected );
        Assert.True( SafeConvert.TryToDecimal( "42.5", out decimal fromString ) );
        Assert.Equal( expected, fromString );
        Assert.True( SafeConvert.TryToDecimal( "42.5".AsSpan(), out decimal fromSpan ) );
        Assert.Equal( expected, fromSpan );
        Assert.True( SafeConvert.TryToDecimal( expected, out decimal fromTyped ) );
        Assert.Equal( expected, fromTyped );
        Assert.True( SafeConvert.TryToDecimal( (object)"42.5", out decimal fromObject ) );
        Assert.Equal( expected, fromObject );
    }

    /// <summary>
    /// 测试尝试转换为 Decimal - 失败返回 false 且结果为 default
    /// </summary>
    [Fact]
    public void TestTryToDecimal_Failure() {
        Assert.False( SafeConvert.TryToDecimal( string.Empty, out decimal emptyText ) );
        Assert.Equal( default( decimal ), emptyText );
        Assert.False( SafeConvert.TryToDecimal( ReadOnlySpan<char>.Empty, out decimal emptySpan ) );
        Assert.Equal( default( decimal ), emptySpan );
        Assert.False( SafeConvert.TryToDecimal( (object)null, out decimal nullObject ) );
        Assert.Equal( default( decimal ), nullObject );
    }

    /// <summary>
    /// 测试尝试转换为 Decimal - 二进制字节跨度与空缓冲
    /// </summary>
    [Fact]
    public void TestTryToDecimal_BinaryBytes() {
        byte[] bytes = new byte[16];
        decimal? expected = SafeConvert.TryToDecimal( new ReadOnlySpan<byte>( bytes ), true, out decimal expectedValue ) ? expectedValue : null;
        bool ok = SafeConvert.TryToDecimal( new ReadOnlySpan<byte>( bytes ), true, out decimal result );
        Assert.Equal( expected.HasValue, ok );
        Assert.Equal( expected.GetValueOrDefault(), result );
        Assert.False( SafeConvert.TryToDecimal( ReadOnlySpan<byte>.Empty, true, out decimal empty ) );
        Assert.Equal( default( decimal ), empty );
    }

    /// <summary>
    /// 测试尝试转换为 Decimal - UTF-8 文本字节跨度与低层解析器一致
    /// </summary>
    [Fact]
    public void TestTryToDecimalFromUtf8_FromUtf8() {
        byte[] text = Encoding.UTF8.GetBytes( "42.5" );
        bool expectedOk = ByteSpanParser.TryParse<decimal>( text, out decimal expected );
        bool ok = SafeConvert.TryToDecimalFromUtf8( text, out decimal result );
        Assert.Equal( expectedOk, ok );
        Assert.Equal( expected, result );
        Assert.False( SafeConvert.TryToDecimalFromUtf8( ReadOnlySpan<byte>.Empty, out decimal empty ) );
        Assert.Equal( default( decimal ), empty );
    }

    #endregion
}
