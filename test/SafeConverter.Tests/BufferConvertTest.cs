namespace SafeConverter;

/// <summary>
/// 字节流转换测试
/// </summary>
public class BufferConvertTest {

    #region ReadString

    /// <summary>
    /// 测试读取字符串 - 严格解码回退不抛错
    /// </summary>
    [Fact]
    public void TestReadString_StrictFallbackDoesNotThrow() {
        Encoding strict = Encoding.GetEncoding( "utf-8", EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback );
        byte[] invalid = { 0xFF, 0xFE };
        Assert.Equal( string.Empty, BufferConvert.ReadString( invalid, strict ) );
        Assert.Equal( string.Empty, BufferConvert.ReadString( new ReadOnlySpan<byte>( invalid ), strict ) );
        Assert.Equal( string.Empty, BufferConvert.ReadString( invalid, 0, strict ) );
        Assert.Equal( string.Empty, BufferConvert.ReadString( invalid, 0, 2, strict ) );
    }

    /// <summary>
    /// 测试读取字符串 - 默认编码按替换回退解码
    /// </summary>
    [Fact]
    public void TestReadString_DefaultEncodingUsesReplacement() {
        byte[] invalid = { 0xFF };
        Assert.Equal( "\uFFFD", BufferConvert.ReadString( invalid ) );
    }

    /// <summary>
    /// 测试读取字符串 - 合法输入与偏移不受影响
    /// </summary>
    [Fact]
    public void TestReadString_ValidInputUnchanged() {
        byte[] valid = Encoding.UTF8.GetBytes( "hello" );
        Assert.Equal( "hello", BufferConvert.ReadString( valid, Encoding.UTF8 ) );
        Assert.Equal( "ell", BufferConvert.ReadString( valid, 1, 3, Encoding.UTF8 ) );
    }

    /// <summary>
    /// 测试读取字符串 - null 缓冲区返回空字符串,偏移重载默认 UTF8 解码
    /// </summary>
    [Fact]
    public void TestReadString_NullBufferAndDefaultEncoding() {
        Assert.Equal( string.Empty, BufferConvert.ReadString( null, 0 ) );
        Assert.Equal( string.Empty, BufferConvert.ReadString( null, (Encoding)null ) );

        byte[] valid = Encoding.UTF8.GetBytes( "hello" );
        Assert.Equal( "ello", BufferConvert.ReadString( valid, 1 ) );
        Assert.Equal( "hello", BufferConvert.ReadString( valid, 0 ) );
        Assert.Equal( string.Empty, BufferConvert.ReadString( valid, 5 ) );
    }

    #endregion
}
