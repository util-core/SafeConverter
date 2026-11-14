namespace SafeConverter;

/// <summary>
/// DateOnly 尝试转换测试
/// </summary>
public class SafeConvertTryToDateOnlyTest {

    #region TryToDateOnly

    /// <summary>
    /// 测试尝试转换为 DateOnly - 字符串、字符跨度、泛型输入与装箱对象
    /// </summary>
    [Fact]
    public void TestTryToDateOnly_SuccessPaths() {
        SafeConvert.TryToDateOnly( "2023-01-01", out DateOnly expected );
        Assert.True( SafeConvert.TryToDateOnly( "2023-01-01", out DateOnly fromString ) );
        Assert.Equal( expected, fromString );
        Assert.True( SafeConvert.TryToDateOnly( "2023-01-01".AsSpan(), out DateOnly fromSpan ) );
        Assert.Equal( expected, fromSpan );
        Assert.True( SafeConvert.TryToDateOnly( expected, out DateOnly fromTyped ) );
        Assert.Equal( expected, fromTyped );
        Assert.True( SafeConvert.TryToDateOnly( (object)"2023-01-01", out DateOnly fromObject ) );
        Assert.Equal( expected, fromObject );
    }

    /// <summary>
    /// 测试尝试转换为 DateOnly - 失败返回 false 且结果为 default
    /// </summary>
    [Fact]
    public void TestTryToDateOnly_Failure() {
        Assert.False( SafeConvert.TryToDateOnly( string.Empty, out DateOnly emptyText ) );
        Assert.Equal( default( DateOnly ), emptyText );
        Assert.False( SafeConvert.TryToDateOnly( ReadOnlySpan<char>.Empty, out DateOnly emptySpan ) );
        Assert.Equal( default( DateOnly ), emptySpan );
        Assert.False( SafeConvert.TryToDateOnly( (object)null, out DateOnly nullObject ) );
        Assert.Equal( default( DateOnly ), nullObject );
    }

    /// <summary>
    /// 测试尝试转换为 DateOnly - UTF-8 文本字节跨度与低层解析器一致
    /// </summary>
    [Fact]
    public void TestTryToDateOnlyFromUtf8_FromUtf8() {
        byte[] text = Encoding.UTF8.GetBytes( "2023-01-01" );
        bool expectedOk = ByteSpanParser.TryParse<DateOnly>( text, out DateOnly expected );
        bool ok = SafeConvert.TryToDateOnlyFromUtf8( text, out DateOnly result );
        Assert.Equal( expectedOk, ok );
        Assert.Equal( expected, result );
        Assert.False( SafeConvert.TryToDateOnlyFromUtf8( ReadOnlySpan<byte>.Empty, out DateOnly empty ) );
        Assert.Equal( default( DateOnly ), empty );
    }

    #endregion
}
