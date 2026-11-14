namespace SafeConverter;

/// <summary>
/// Char 尝试转换测试
/// </summary>
public class SafeConvertTryToCharTest {

    #region TryToChar

    /// <summary>
    /// 测试尝试转换为 Char - 字符串、字符跨度、泛型输入与装箱对象
    /// </summary>
    [Fact]
    public void TestTryToChar_SuccessPaths() {
        SafeConvert.TryToChar( "A", out char expected );
        Assert.True( SafeConvert.TryToChar( "A", out char fromString ) );
        Assert.Equal( expected, fromString );
        Assert.True( SafeConvert.TryToChar( "A".AsSpan(), out char fromSpan ) );
        Assert.Equal( expected, fromSpan );
        Assert.True( SafeConvert.TryToChar( expected, out char fromTyped ) );
        Assert.Equal( expected, fromTyped );
        Assert.True( SafeConvert.TryToChar( (object)"A", out char fromObject ) );
        Assert.Equal( expected, fromObject );
    }

    /// <summary>
    /// 测试尝试转换为 Char - 失败返回 false 且结果为 default
    /// </summary>
    [Fact]
    public void TestTryToChar_Failure() {
        Assert.False( SafeConvert.TryToChar( string.Empty, out char emptyText ) );
        Assert.Equal( default( char ), emptyText );
        Assert.False( SafeConvert.TryToChar( ReadOnlySpan<char>.Empty, out char emptySpan ) );
        Assert.Equal( default( char ), emptySpan );
        Assert.False( SafeConvert.TryToChar( (object)null, out char nullObject ) );
        Assert.Equal( default( char ), nullObject );
    }

    /// <summary>
    /// 测试尝试转换为 Char - UTF-8 文本字节跨度与低层解析器一致
    /// </summary>
    [Fact]
    public void TestTryToCharFromUtf8_FromUtf8() {
        byte[] text = Encoding.UTF8.GetBytes( "A" );
        bool expectedOk = ByteSpanParser.TryParse<char>( text, out char expected );
        bool ok = SafeConvert.TryToCharFromUtf8( text, out char result );
        Assert.Equal( expectedOk, ok );
        Assert.Equal( expected, result );
        Assert.False( SafeConvert.TryToCharFromUtf8( ReadOnlySpan<byte>.Empty, out char empty ) );
        Assert.Equal( default( char ), empty );
    }

    #endregion
}
