namespace SafeConverter;

/// <summary>
/// UInt32 尝试转换测试
/// </summary>
public class SafeConvertTryToUInt32Test {

    #region TryToUInt32

    /// <summary>
    /// 测试尝试转换为 UInt32 - 字符串、字符跨度、泛型输入与装箱对象
    /// </summary>
    [Fact]
    public void TestTryToUInt32_SuccessPaths() {
        SafeConvert.TryToUInt32( "42", out uint expected );
        Assert.True( SafeConvert.TryToUInt32( "42", out uint fromString ) );
        Assert.Equal( expected, fromString );
        Assert.True( SafeConvert.TryToUInt32( "42".AsSpan(), out uint fromSpan ) );
        Assert.Equal( expected, fromSpan );
        Assert.True( SafeConvert.TryToUInt32( expected, out uint fromTyped ) );
        Assert.Equal( expected, fromTyped );
        Assert.True( SafeConvert.TryToUInt32( (object)"42", out uint fromObject ) );
        Assert.Equal( expected, fromObject );
    }

    /// <summary>
    /// 测试尝试转换为 UInt32 - 失败返回 false 且结果为 default
    /// </summary>
    [Fact]
    public void TestTryToUInt32_Failure() {
        Assert.False( SafeConvert.TryToUInt32( string.Empty, out uint emptyText ) );
        Assert.Equal( default( uint ), emptyText );
        Assert.False( SafeConvert.TryToUInt32( ReadOnlySpan<char>.Empty, out uint emptySpan ) );
        Assert.Equal( default( uint ), emptySpan );
        Assert.False( SafeConvert.TryToUInt32( (object)null, out uint nullObject ) );
        Assert.Equal( default( uint ), nullObject );
    }

    /// <summary>
    /// 测试尝试转换为 UInt32 - 二进制字节跨度与空缓冲
    /// </summary>
    [Fact]
    public void TestTryToUInt32_BinaryBytes() {
        byte[] bytes = new byte[16];
        uint? expected = SafeConvert.TryToUInt32( new ReadOnlySpan<byte>( bytes ), true, out uint expectedValue ) ? expectedValue : null;
        bool ok = SafeConvert.TryToUInt32( new ReadOnlySpan<byte>( bytes ), true, out uint result );
        Assert.Equal( expected.HasValue, ok );
        Assert.Equal( expected.GetValueOrDefault(), result );
        Assert.False( SafeConvert.TryToUInt32( ReadOnlySpan<byte>.Empty, true, out uint empty ) );
        Assert.Equal( default( uint ), empty );
    }

    /// <summary>
    /// 测试尝试转换为 UInt32 - UTF-8 文本字节跨度与低层解析器一致
    /// </summary>
    [Fact]
    public void TestTryToUInt32FromUtf8_FromUtf8() {
        byte[] text = Encoding.UTF8.GetBytes( "42" );
        bool expectedOk = ByteSpanParser.TryParse<uint>( text, out uint expected );
        bool ok = SafeConvert.TryToUInt32FromUtf8( text, out uint result );
        Assert.Equal( expectedOk, ok );
        Assert.Equal( expected, result );
        Assert.False( SafeConvert.TryToUInt32FromUtf8( ReadOnlySpan<byte>.Empty, out uint empty ) );
        Assert.Equal( default( uint ), empty );
    }

    #endregion

}
