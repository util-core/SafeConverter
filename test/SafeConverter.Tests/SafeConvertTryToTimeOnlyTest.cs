namespace SafeConverter;

/// <summary>
/// TimeOnly 尝试转换测试
/// </summary>
public class SafeConvertTryToTimeOnlyTest {

    #region TryToTimeOnly

    /// <summary>
    /// 测试尝试转换为 TimeOnly - 字符串、字符跨度、泛型输入与装箱对象
    /// </summary>
    [Fact]
    public void TestTryToTimeOnly_SuccessPaths() {
        SafeConvert.TryToTimeOnly( "12:30", out TimeOnly expected );
        Assert.True( SafeConvert.TryToTimeOnly( "12:30", out TimeOnly fromString ) );
        Assert.Equal( expected, fromString );
        Assert.True( SafeConvert.TryToTimeOnly( "12:30".AsSpan(), out TimeOnly fromSpan ) );
        Assert.Equal( expected, fromSpan );
        Assert.True( SafeConvert.TryToTimeOnly( expected, out TimeOnly fromTyped ) );
        Assert.Equal( expected, fromTyped );
        Assert.True( SafeConvert.TryToTimeOnly( (object)"12:30", out TimeOnly fromObject ) );
        Assert.Equal( expected, fromObject );
    }

    /// <summary>
    /// 测试尝试转换为 TimeOnly - 失败返回 false 且结果为 default
    /// </summary>
    [Fact]
    public void TestTryToTimeOnly_Failure() {
        Assert.False( SafeConvert.TryToTimeOnly( string.Empty, out TimeOnly emptyText ) );
        Assert.Equal( default( TimeOnly ), emptyText );
        Assert.False( SafeConvert.TryToTimeOnly( ReadOnlySpan<char>.Empty, out TimeOnly emptySpan ) );
        Assert.Equal( default( TimeOnly ), emptySpan );
        Assert.False( SafeConvert.TryToTimeOnly( (object)null, out TimeOnly nullObject ) );
        Assert.Equal( default( TimeOnly ), nullObject );
    }

    /// <summary>
    /// 测试尝试转换为 TimeOnly - UTF-8 文本字节跨度与低层解析器一致
    /// </summary>
    [Fact]
    public void TestTryToTimeOnlyFromUtf8_FromUtf8() {
        byte[] text = Encoding.UTF8.GetBytes( "12:30" );
        bool expectedOk = ByteSpanParser.TryParse<TimeOnly>( text, out TimeOnly expected );
        bool ok = SafeConvert.TryToTimeOnlyFromUtf8( text, out TimeOnly result );
        Assert.Equal( expectedOk, ok );
        Assert.Equal( expected, result );
        Assert.False( SafeConvert.TryToTimeOnlyFromUtf8( ReadOnlySpan<byte>.Empty, out TimeOnly empty ) );
        Assert.Equal( default( TimeOnly ), empty );
    }

    #endregion
}
