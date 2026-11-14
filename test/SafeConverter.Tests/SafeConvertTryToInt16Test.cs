namespace SafeConverter;

/// <summary>
/// Int16 尝试转换测试
/// </summary>
public class SafeConvertTryToInt16Test {

    #region TryToInt16

    /// <summary>
    /// 测试尝试转换为 Int16 - 字符串、字符跨度、泛型输入与装箱对象
    /// </summary>
    [Fact]
    public void TestTryToInt16_SuccessPaths() {
        SafeConvert.TryToInt16( "42", out short expected );
        Assert.True( SafeConvert.TryToInt16( "42", out short fromString ) );
        Assert.Equal( expected, fromString );
        Assert.True( SafeConvert.TryToInt16( "42".AsSpan(), out short fromSpan ) );
        Assert.Equal( expected, fromSpan );
        Assert.True( SafeConvert.TryToInt16( expected, out short fromTyped ) );
        Assert.Equal( expected, fromTyped );
        Assert.True( SafeConvert.TryToInt16( (object)"42", out short fromObject ) );
        Assert.Equal( expected, fromObject );
    }

    /// <summary>
    /// 测试尝试转换为 Int16 - 失败返回 false 且结果为 default
    /// </summary>
    [Fact]
    public void TestTryToInt16_Failure() {
        Assert.False( SafeConvert.TryToInt16( string.Empty, out short emptyText ) );
        Assert.Equal( default( short ), emptyText );
        Assert.False( SafeConvert.TryToInt16( ReadOnlySpan<char>.Empty, out short emptySpan ) );
        Assert.Equal( default( short ), emptySpan );
        Assert.False( SafeConvert.TryToInt16( (object)null, out short nullObject ) );
        Assert.Equal( default( short ), nullObject );
    }

    /// <summary>
    /// 测试尝试转换为 Int16 - 二进制字节跨度与空缓冲
    /// </summary>
    [Fact]
    public void TestTryToInt16_BinaryBytes() {
        byte[] bytes = new byte[16];
        short? expected = SafeConvert.TryToInt16( new ReadOnlySpan<byte>( bytes ), true, out short expectedValue ) ? expectedValue : null;
        bool ok = SafeConvert.TryToInt16( new ReadOnlySpan<byte>( bytes ), true, out short result );
        Assert.Equal( expected.HasValue, ok );
        Assert.Equal( expected.GetValueOrDefault(), result );
        Assert.False( SafeConvert.TryToInt16( ReadOnlySpan<byte>.Empty, true, out short empty ) );
        Assert.Equal( default( short ), empty );
    }

    /// <summary>
    /// 测试尝试转换为 Int16 - UTF-8 文本字节跨度与低层解析器一致
    /// </summary>
    [Fact]
    public void TestTryToInt16FromUtf8_FromUtf8() {
        byte[] text = Encoding.UTF8.GetBytes( "42" );
        bool expectedOk = ByteSpanParser.TryParse<short>( text, out short expected );
        bool ok = SafeConvert.TryToInt16FromUtf8( text, out short result );
        Assert.Equal( expectedOk, ok );
        Assert.Equal( expected, result );
        Assert.False( SafeConvert.TryToInt16FromUtf8( ReadOnlySpan<byte>.Empty, out short empty ) );
        Assert.Equal( default( short ), empty );
    }

    #endregion

}
