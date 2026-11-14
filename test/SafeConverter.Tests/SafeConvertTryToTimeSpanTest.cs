namespace SafeConverter;

/// <summary>
/// TimeSpan 尝试转换测试
/// </summary>
public class SafeConvertTryToTimeSpanTest {

    #region TryToTimeSpan

    /// <summary>
    /// 测试尝试转换为 TimeSpan - 字符串、字符跨度、泛型输入与装箱对象
    /// </summary>
    [Fact]
    public void TestTryToTimeSpan_SuccessPaths() {
        SafeConvert.TryToTimeSpan( "1h30m", out TimeSpan expected );
        Assert.True( SafeConvert.TryToTimeSpan( "1h30m", out TimeSpan fromString ) );
        Assert.Equal( expected, fromString );
        Assert.True( SafeConvert.TryToTimeSpan( "1h30m".AsSpan(), out TimeSpan fromSpan ) );
        Assert.Equal( expected, fromSpan );
        Assert.True( SafeConvert.TryToTimeSpan( expected, out TimeSpan fromTyped ) );
        Assert.Equal( expected, fromTyped );
        Assert.True( SafeConvert.TryToTimeSpan( (object)"1h30m", out TimeSpan fromObject ) );
        Assert.Equal( expected, fromObject );
    }

    /// <summary>
    /// 测试尝试转换为 TimeSpan - 失败返回 false 且结果为 default
    /// </summary>
    [Fact]
    public void TestTryToTimeSpan_Failure() {
        Assert.False( SafeConvert.TryToTimeSpan( string.Empty, out TimeSpan emptyText ) );
        Assert.Equal( default( TimeSpan ), emptyText );
        Assert.False( SafeConvert.TryToTimeSpan( ReadOnlySpan<char>.Empty, out TimeSpan emptySpan ) );
        Assert.Equal( default( TimeSpan ), emptySpan );
        Assert.False( SafeConvert.TryToTimeSpan( (object)null, out TimeSpan nullObject ) );
        Assert.Equal( default( TimeSpan ), nullObject );
    }

    /// <summary>
    /// 测试尝试转换为 TimeSpan - 二进制字节跨度与空缓冲
    /// </summary>
    [Fact]
    public void TestTryToTimeSpan_BinaryBytes() {
        byte[] bytes = new byte[16];
        TimeSpan? expected = SafeConvert.TryToTimeSpan( new ReadOnlySpan<byte>( bytes ), true, out TimeSpan expectedValue ) ? expectedValue : null;
        bool ok = SafeConvert.TryToTimeSpan( new ReadOnlySpan<byte>( bytes ), true, out TimeSpan result );
        Assert.Equal( expected.HasValue, ok );
        Assert.Equal( expected.GetValueOrDefault(), result );
        Assert.False( SafeConvert.TryToTimeSpan( ReadOnlySpan<byte>.Empty, true, out TimeSpan empty ) );
        Assert.Equal( default( TimeSpan ), empty );
    }

    /// <summary>
    /// 测试尝试转换为 TimeSpan - UTF-8 文本字节跨度与低层解析器一致
    /// </summary>
    [Fact]
    public void TestTryToTimeSpanFromUtf8_FromUtf8() {
        byte[] text = Encoding.UTF8.GetBytes( "1h30m" );
        bool expectedOk = ByteSpanParser.TryParse<TimeSpan>( text, out TimeSpan expected );
        bool ok = SafeConvert.TryToTimeSpanFromUtf8( text, out TimeSpan result );
        Assert.Equal( expectedOk, ok );
        Assert.Equal( expected, result );
        Assert.False( SafeConvert.TryToTimeSpanFromUtf8( ReadOnlySpan<byte>.Empty, out TimeSpan empty ) );
        Assert.Equal( default( TimeSpan ), empty );
    }

    #endregion
}
