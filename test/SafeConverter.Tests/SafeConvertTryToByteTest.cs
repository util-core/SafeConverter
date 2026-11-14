namespace SafeConverter;

/// <summary>
/// Byte 尝试转换测试
/// </summary>
public class SafeConvertTryToByteTest {

    #region TryToByte

    /// <summary>
    /// 测试尝试转换为 Byte - 字符串、字符跨度、泛型输入与装箱对象
    /// </summary>
    [Fact]
    public void TestTryToByte_SuccessPaths() {
        SafeConvert.TryToByte( "42", out byte expected );
        Assert.True( SafeConvert.TryToByte( "42", out byte fromString ) );
        Assert.Equal( expected, fromString );
        Assert.True( SafeConvert.TryToByte( "42".AsSpan(), out byte fromSpan ) );
        Assert.Equal( expected, fromSpan );
        Assert.True( SafeConvert.TryToByte( expected, out byte fromTyped ) );
        Assert.Equal( expected, fromTyped );
        Assert.True( SafeConvert.TryToByte( (object)"42", out byte fromObject ) );
        Assert.Equal( expected, fromObject );
    }

    /// <summary>
    /// 测试尝试转换为 Byte - 失败返回 false 且结果为 default
    /// </summary>
    [Fact]
    public void TestTryToByte_Failure() {
        Assert.False( SafeConvert.TryToByte( string.Empty, out byte emptyText ) );
        Assert.Equal( default( byte ), emptyText );
        Assert.False( SafeConvert.TryToByte( ReadOnlySpan<char>.Empty, out byte emptySpan ) );
        Assert.Equal( default( byte ), emptySpan );
        Assert.False( SafeConvert.TryToByte( (object)null, out byte nullObject ) );
        Assert.Equal( default( byte ), nullObject );
    }

    /// <summary>
    /// 测试尝试转换为 Byte - 二进制字节跨度与空缓冲
    /// </summary>
    [Fact]
    public void TestTryToByte_BinaryBytes() {
        byte[] bytes = new byte[16];
        byte? expected = SafeConvert.TryToByte( new ReadOnlySpan<byte>( bytes ), out byte expectedValue ) ? expectedValue : null;
        bool ok = SafeConvert.TryToByte( new ReadOnlySpan<byte>( bytes ), out byte result );
        Assert.Equal( expected.HasValue, ok );
        Assert.Equal( expected.GetValueOrDefault(), result );
        Assert.False( SafeConvert.TryToByte( ReadOnlySpan<byte>.Empty, out byte empty ) );
        Assert.Equal( default( byte ), empty );
    }

    /// <summary>
    /// 测试尝试转换为 Byte - UTF-8 文本字节跨度与低层解析器一致
    /// </summary>
    [Fact]
    public void TestTryToByteFromUtf8_FromUtf8() {
        byte[] text = Encoding.UTF8.GetBytes( "42" );
        bool expectedOk = ByteSpanParser.TryParse<byte>( text, out byte expected );
        bool ok = SafeConvert.TryToByteFromUtf8( text, out byte result );
        Assert.Equal( expectedOk, ok );
        Assert.Equal( expected, result );
        Assert.False( SafeConvert.TryToByteFromUtf8( ReadOnlySpan<byte>.Empty, out byte empty ) );
        Assert.Equal( default( byte ), empty );
    }

    #endregion
}
