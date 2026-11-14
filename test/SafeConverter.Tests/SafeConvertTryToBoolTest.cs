namespace SafeConverter;

/// <summary>
/// Bool 尝试转换测试
/// </summary>
public class SafeConvertTryToBoolTest {

    #region TryToBool

    /// <summary>
    /// 测试尝试转换为 Bool - 字符串、字符跨度、泛型输入与装箱对象
    /// </summary>
    [Fact]
    public void TestTryToBool_SuccessPaths() {
        SafeConvert.TryToBool( "true", out bool expected );
        Assert.True( SafeConvert.TryToBool( "true", out bool fromString ) );
        Assert.Equal( expected, fromString );
        Assert.True( SafeConvert.TryToBool( "true".AsSpan(), out bool fromSpan ) );
        Assert.Equal( expected, fromSpan );
        Assert.True( SafeConvert.TryToBool( expected, out bool fromTyped ) );
        Assert.Equal( expected, fromTyped );
        Assert.True( SafeConvert.TryToBool( (object)"true", out bool fromObject ) );
        Assert.Equal( expected, fromObject );
    }

    /// <summary>
    /// 测试尝试转换为 Bool - 失败返回 false 且结果为 default
    /// </summary>
    [Fact]
    public void TestTryToBool_Failure() {
        Assert.False( SafeConvert.TryToBool( string.Empty, out bool emptyText ) );
        Assert.Equal( default( bool ), emptyText );
        Assert.False( SafeConvert.TryToBool( ReadOnlySpan<char>.Empty, out bool emptySpan ) );
        Assert.Equal( default( bool ), emptySpan );
        Assert.False( SafeConvert.TryToBool( (object)null, out bool nullObject ) );
        Assert.Equal( default( bool ), nullObject );
    }

    /// <summary>
    /// 测试尝试转换为 Bool - 二进制字节跨度与空缓冲
    /// </summary>
    [Fact]
    public void TestTryToBool_BinaryBytes() {
        byte[] bytes = new byte[16];
        bool? expected = SafeConvert.TryToBool( new ReadOnlySpan<byte>( bytes ), out bool expectedValue ) ? expectedValue : null;
        bool ok = SafeConvert.TryToBool( new ReadOnlySpan<byte>( bytes ), out bool result );
        Assert.Equal( expected.HasValue, ok );
        Assert.Equal( expected.GetValueOrDefault(), result );
        Assert.False( SafeConvert.TryToBool( ReadOnlySpan<byte>.Empty, out bool empty ) );
        Assert.Equal( default( bool ), empty );
    }

    /// <summary>
    /// 测试尝试转换为 Bool - UTF-8 文本字节跨度与低层解析器一致
    /// </summary>
    [Fact]
    public void TestTryToBoolFromUtf8_FromUtf8() {
        byte[] text = Encoding.UTF8.GetBytes( "true" );
        bool expectedOk = ByteSpanParser.TryParse<bool>( text, out bool expected );
        bool ok = SafeConvert.TryToBoolFromUtf8( text, out bool result );
        Assert.Equal( expectedOk, ok );
        Assert.Equal( expected, result );
        Assert.False( SafeConvert.TryToBoolFromUtf8( ReadOnlySpan<byte>.Empty, out bool empty ) );
        Assert.Equal( default( bool ), empty );
    }

    #endregion
}
