namespace SafeConverter;

/// <summary>
/// 类型转换测试
/// </summary>
public class SafeConvertTest {

    #region To

    /// <summary>
    /// 测试通用泛型转换 - byte[] 与 span 入口的 string 目标一致
    /// </summary>
    [Fact]
    public void TestTo_StringFromBytesMatchesSpan() {
        byte[] input = Encoding.UTF8.GetBytes( "ABC" );
        Assert.Equal( "ABC", SafeConvert.To<string>( input ) );
        Assert.Equal( "ABC", SafeConvert.To<string>( new ReadOnlySpan<byte>( input ) ) );
    }

    /// <summary>
    /// 测试通用泛型转换 - 非 ASCII 文本 byte[] 入口按 UTF-8 解码
    /// </summary>
    [Fact]
    public void TestTo_StringFromBytesDecodesUtf8() {
        byte[] input = Encoding.UTF8.GetBytes( "你好" );
        Assert.Equal( "你好", SafeConvert.To<string>( input ) );
    }

    /// <summary>
    /// 测试通用泛型转换 - 空 byte[] 返回空字符串
    /// </summary>
    [Fact]
    public void TestTo_StringFromEmptyBytes() {
        Assert.Equal( string.Empty, SafeConvert.To<string>( Array.Empty<byte>() ) );
        Assert.Null( SafeConvert.To<string>( (byte[])null ) );
    }

    /// <summary>
    /// 测试通用泛型转换 - byte[] 与 object 目标保持对象语义
    /// </summary>
    [Fact]
    public void TestTo_ByteArrayAndObjectTargetsUnchanged() {
        byte[] input = { 65, 66, 67 };
        Assert.Same( input, SafeConvert.To<byte[]>( input ) );
        Assert.Same( input, SafeConvert.To<object>( input ) );
    }

    #endregion
}
