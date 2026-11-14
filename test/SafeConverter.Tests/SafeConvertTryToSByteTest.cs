namespace SafeConverter;

/// <summary>
/// SByte 尝试转换测试
/// </summary>
public class SafeConvertTryToSByteTest {

    #region TryToSByte

    /// <summary>
    /// 测试尝试转换为 SByte - 字符串、字符跨度、泛型输入与装箱对象
    /// </summary>
    [Fact]
    public void TestTryToSByte_SuccessPaths() {
        SafeConvert.TryToSByte( "42", out sbyte expected );
        Assert.True( SafeConvert.TryToSByte( "42", out sbyte fromString ) );
        Assert.Equal( expected, fromString );
        Assert.True( SafeConvert.TryToSByte( "42".AsSpan(), out sbyte fromSpan ) );
        Assert.Equal( expected, fromSpan );
        Assert.True( SafeConvert.TryToSByte( expected, out sbyte fromTyped ) );
        Assert.Equal( expected, fromTyped );
        Assert.True( SafeConvert.TryToSByte( (object)"42", out sbyte fromObject ) );
        Assert.Equal( expected, fromObject );
    }

    /// <summary>
    /// 测试尝试转换为 SByte - 失败返回 false 且结果为 default
    /// </summary>
    [Fact]
    public void TestTryToSByte_Failure() {
        Assert.False( SafeConvert.TryToSByte( string.Empty, out sbyte emptyText ) );
        Assert.Equal( default( sbyte ), emptyText );
        Assert.False( SafeConvert.TryToSByte( ReadOnlySpan<char>.Empty, out sbyte emptySpan ) );
        Assert.Equal( default( sbyte ), emptySpan );
        Assert.False( SafeConvert.TryToSByte( (object)null, out sbyte nullObject ) );
        Assert.Equal( default( sbyte ), nullObject );
    }

    /// <summary>
    /// 测试尝试转换为 SByte - 二进制字节跨度与空缓冲
    /// </summary>
    [Fact]
    public void TestTryToSByte_BinaryBytes() {
        byte[] bytes = new byte[16];
        sbyte? expected = SafeConvert.TryToSByte( new ReadOnlySpan<byte>( bytes ), out sbyte expectedValue ) ? expectedValue : null;
        bool ok = SafeConvert.TryToSByte( new ReadOnlySpan<byte>( bytes ), out sbyte result );
        Assert.Equal( expected.HasValue, ok );
        Assert.Equal( expected.GetValueOrDefault(), result );
        Assert.False( SafeConvert.TryToSByte( ReadOnlySpan<byte>.Empty, out sbyte empty ) );
        Assert.Equal( default( sbyte ), empty );
    }

    /// <summary>
    /// 测试尝试转换为 SByte - UTF-8 文本字节跨度与低层解析器一致
    /// </summary>
    [Fact]
    public void TestTryToSByteFromUtf8_FromUtf8() {
        byte[] text = Encoding.UTF8.GetBytes( "42" );
        bool expectedOk = ByteSpanParser.TryParse<sbyte>( text, out sbyte expected );
        bool ok = SafeConvert.TryToSByteFromUtf8( text, out sbyte result );
        Assert.Equal( expectedOk, ok );
        Assert.Equal( expected, result );
        Assert.False( SafeConvert.TryToSByteFromUtf8( ReadOnlySpan<byte>.Empty, out sbyte empty ) );
        Assert.Equal( default( sbyte ), empty );
    }

    #endregion
}
