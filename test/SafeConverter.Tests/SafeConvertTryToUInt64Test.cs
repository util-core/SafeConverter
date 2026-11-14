namespace SafeConverter;

/// <summary>
/// UInt64 尝试转换测试
/// </summary>
public class SafeConvertTryToUInt64Test {

    #region TryToUInt64

    /// <summary>
    /// 测试尝试转换为 UInt64 - 字符串、字符跨度、泛型输入与装箱对象
    /// </summary>
    [Fact]
    public void TestTryToUInt64_SuccessPaths() {
        SafeConvert.TryToUInt64( "42", out ulong expected );
        Assert.True( SafeConvert.TryToUInt64( "42", out ulong fromString ) );
        Assert.Equal( expected, fromString );
        Assert.True( SafeConvert.TryToUInt64( "42".AsSpan(), out ulong fromSpan ) );
        Assert.Equal( expected, fromSpan );
        Assert.True( SafeConvert.TryToUInt64( expected, out ulong fromTyped ) );
        Assert.Equal( expected, fromTyped );
        Assert.True( SafeConvert.TryToUInt64( (object)"42", out ulong fromObject ) );
        Assert.Equal( expected, fromObject );
    }

    /// <summary>
    /// 测试尝试转换为 UInt64 - 失败返回 false 且结果为 default
    /// </summary>
    [Fact]
    public void TestTryToUInt64_Failure() {
        Assert.False( SafeConvert.TryToUInt64( string.Empty, out ulong emptyText ) );
        Assert.Equal( default( ulong ), emptyText );
        Assert.False( SafeConvert.TryToUInt64( ReadOnlySpan<char>.Empty, out ulong emptySpan ) );
        Assert.Equal( default( ulong ), emptySpan );
        Assert.False( SafeConvert.TryToUInt64( (object)null, out ulong nullObject ) );
        Assert.Equal( default( ulong ), nullObject );
    }

    /// <summary>
    /// 测试尝试转换为 UInt64 - 二进制字节跨度与空缓冲
    /// </summary>
    [Fact]
    public void TestTryToUInt64_BinaryBytes() {
        byte[] bytes = new byte[16];
        ulong? expected = SafeConvert.TryToUInt64( new ReadOnlySpan<byte>( bytes ), true, out ulong expectedValue ) ? expectedValue : null;
        bool ok = SafeConvert.TryToUInt64( new ReadOnlySpan<byte>( bytes ), true, out ulong result );
        Assert.Equal( expected.HasValue, ok );
        Assert.Equal( expected.GetValueOrDefault(), result );
        Assert.False( SafeConvert.TryToUInt64( ReadOnlySpan<byte>.Empty, true, out ulong empty ) );
        Assert.Equal( default( ulong ), empty );
    }

    /// <summary>
    /// 测试尝试转换为 UInt64 - UTF-8 文本字节跨度与低层解析器一致
    /// </summary>
    [Fact]
    public void TestTryToUInt64FromUtf8_FromUtf8() {
        byte[] text = Encoding.UTF8.GetBytes( "42" );
        bool expectedOk = ByteSpanParser.TryParse<ulong>( text, out ulong expected );
        bool ok = SafeConvert.TryToUInt64FromUtf8( text, out ulong result );
        Assert.Equal( expectedOk, ok );
        Assert.Equal( expected, result );
        Assert.False( SafeConvert.TryToUInt64FromUtf8( ReadOnlySpan<byte>.Empty, out ulong empty ) );
        Assert.Equal( default( ulong ), empty );
    }

    #endregion

}
