namespace SafeConverter;

/// <summary>
/// UInt16 尝试转换测试
/// </summary>
public class SafeConvertTryToUInt16Test {

    #region TryToUInt16

    /// <summary>
    /// 测试尝试转换为 UInt16 - 字符串、字符跨度、泛型输入与装箱对象
    /// </summary>
    [Fact]
    public void TestTryToUInt16_SuccessPaths() {
        SafeConvert.TryToUInt16( "42", out ushort expected );
        Assert.True( SafeConvert.TryToUInt16( "42", out ushort fromString ) );
        Assert.Equal( expected, fromString );
        Assert.True( SafeConvert.TryToUInt16( "42".AsSpan(), out ushort fromSpan ) );
        Assert.Equal( expected, fromSpan );
        Assert.True( SafeConvert.TryToUInt16( expected, out ushort fromTyped ) );
        Assert.Equal( expected, fromTyped );
        Assert.True( SafeConvert.TryToUInt16( (object)"42", out ushort fromObject ) );
        Assert.Equal( expected, fromObject );
    }

    /// <summary>
    /// 测试尝试转换为 UInt16 - 失败返回 false 且结果为 default
    /// </summary>
    [Fact]
    public void TestTryToUInt16_Failure() {
        Assert.False( SafeConvert.TryToUInt16( string.Empty, out ushort emptyText ) );
        Assert.Equal( default( ushort ), emptyText );
        Assert.False( SafeConvert.TryToUInt16( ReadOnlySpan<char>.Empty, out ushort emptySpan ) );
        Assert.Equal( default( ushort ), emptySpan );
        Assert.False( SafeConvert.TryToUInt16( (object)null, out ushort nullObject ) );
        Assert.Equal( default( ushort ), nullObject );
    }

    /// <summary>
    /// 测试尝试转换为 UInt16 - 二进制字节跨度与空缓冲
    /// </summary>
    [Fact]
    public void TestTryToUInt16_BinaryBytes() {
        byte[] bytes = new byte[16];
        ushort? expected = SafeConvert.TryToUInt16( new ReadOnlySpan<byte>( bytes ), true, out ushort expectedValue ) ? expectedValue : null;
        bool ok = SafeConvert.TryToUInt16( new ReadOnlySpan<byte>( bytes ), true, out ushort result );
        Assert.Equal( expected.HasValue, ok );
        Assert.Equal( expected.GetValueOrDefault(), result );
        Assert.False( SafeConvert.TryToUInt16( ReadOnlySpan<byte>.Empty, true, out ushort empty ) );
        Assert.Equal( default( ushort ), empty );
    }

    /// <summary>
    /// 测试尝试转换为 UInt16 - UTF-8 文本字节跨度与低层解析器一致
    /// </summary>
    [Fact]
    public void TestTryToUInt16FromUtf8_FromUtf8() {
        byte[] text = Encoding.UTF8.GetBytes( "42" );
        bool expectedOk = ByteSpanParser.TryParse<ushort>( text, out ushort expected );
        bool ok = SafeConvert.TryToUInt16FromUtf8( text, out ushort result );
        Assert.Equal( expectedOk, ok );
        Assert.Equal( expected, result );
        Assert.False( SafeConvert.TryToUInt16FromUtf8( ReadOnlySpan<byte>.Empty, out ushort empty ) );
        Assert.Equal( default( ushort ), empty );
    }

    #endregion

}
