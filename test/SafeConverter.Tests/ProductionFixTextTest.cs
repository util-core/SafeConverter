namespace SafeConverter.Tests;

/// <summary>
/// 第三次评估 P1-4/P1-5 文本与字节入口回归测试
/// </summary>
public class ProductionFixTextTest {

    #region P1-4 十六进制与文本编码

    /// <summary>
    /// 默认 ToBytes 必须始终按 UTF-8 文本编码,普通英文单词不能被当作十六进制
    /// </summary>
    [Fact]
    public void P1_4_ToBytes_DefaultIsAlwaysText() {
        Assert.Equal( Encoding.UTF8.GetBytes( "dead" ), BufferConvert.ToBytes( "dead" ) );
        Assert.Equal( Encoding.UTF8.GetBytes( "cafe" ), BufferConvert.ToBytes( "cafe" ) );
        Assert.Equal( Encoding.UTF8.GetBytes( "decade" ), BufferConvert.ToBytes( "decade" ) );
        Assert.Equal( Encoding.UTF8.GetBytes( "DEADBEEF" ), BufferConvert.ToBytes( "DEADBEEF" ) );
        Assert.Equal( Encoding.UTF8.GetBytes( "1234" ), BufferConvert.ToBytes( "1234" ) );
        Assert.Empty( BufferConvert.ToBytes( (string)null ) );
        Assert.Empty( BufferConvert.ToBytes( string.Empty ) );
    }

    /// <summary>
    /// 显式编码必须被尊重,不能被十六进制嗅探覆盖
    /// </summary>
    [Fact]
    public void P1_4_ToBytes_ExplicitEncodingIsRespected() {
        Assert.Equal( Encoding.UTF8.GetBytes( "dead" ), BufferConvert.ToBytes( "dead", Encoding.UTF8 ) );
        Assert.Equal( Encoding.Unicode.GetBytes( "dead" ), BufferConvert.ToBytes( "dead", Encoding.Unicode ) );
        Assert.Equal( Encoding.UTF8.GetBytes( "DEADBEEF" ), BufferConvert.ToBytes( "DEADBEEF", Encoding.UTF8 ) );
    }

    /// <summary>
    /// 显式十六进制 API 保持完整格式支持,非法输入零抛错
    /// </summary>
    [Fact]
    public void P1_4_ToBytesFromHex_IsExplicitAndZeroThrow() {
        Assert.Equal( new byte[] { 0xDE, 0xAD, 0xBE, 0xEF }, BufferConvert.ToBytesFromHex( "DEADBEEF" ) );
        Assert.Equal( new byte[] { 0xDE, 0xAD, 0xBE, 0xEF }, BufferConvert.ToBytesFromHex( "deadbeef" ) );
        Assert.Equal( new byte[] { 0xDE, 0xAD, 0xBE, 0xEF }, BufferConvert.ToBytesFromHex( "DE-AD-BE-EF" ) );
        Assert.Equal( new byte[] { 0xDE, 0xAD, 0xBE, 0xEF }, BufferConvert.ToBytesFromHex( "DE:AD:BE:EF" ) );
        Assert.Equal( new byte[] { 0xDE, 0xAD, 0xBE, 0xEF }, BufferConvert.ToBytesFromHex( "0xDE AD BE EF" ) );
        Assert.Equal( new byte[] { 0x12 }, BufferConvert.ToBytesFromHex( "0x12" ) );
        Assert.Empty( BufferConvert.ToBytesFromHex( "xyz" ) );
        Assert.Empty( BufferConvert.ToBytesFromHex( "123" ) );
        Assert.Empty( BufferConvert.ToBytesFromHex( null ) );
        Assert.Empty( BufferConvert.ToBytesFromHex( string.Empty ) );
    }

    /// <summary>
    /// Try 版本必须能区分非法十六进制
    /// </summary>
    [Fact]
    public void P1_4_TryToBytesFromHex_ReportsInvalidInput() {
        Assert.True( BufferConvert.TryToBytesFromHex( "0x12", out byte[] valid ) );
        Assert.Equal( new byte[] { 0x12 }, valid );
        Assert.True( BufferConvert.TryToBytesFromHex( null, out byte[] empty ) );
        Assert.Empty( empty );
        Assert.False( BufferConvert.TryToBytesFromHex( "xyz", out byte[] invalid ) );
        Assert.Empty( invalid );
        Assert.False( BufferConvert.TryToBytesFromHex( "123", out _ ) );
    }

    /// <summary>
    /// 自动嗅探入口保留旧行为,但必须由调用方显式选择
    /// </summary>
    [Fact]
    public void P1_4_ToBytesAuto_PreservesLegacyHexSniffing() {
        Assert.Equal( new byte[] { 0xDE, 0xAD, 0xBE, 0xEF }, BufferConvert.ToBytesAuto( "DEADBEEF" ) );
        Assert.Equal( new byte[] { 0xDE, 0xAD }, BufferConvert.ToBytesAuto( "dead" ) );
        Assert.Equal( Encoding.UTF8.GetBytes( "hello" ), BufferConvert.ToBytesAuto( "hello" ) );
        Assert.Equal( new byte[] { 0xDE, 0xAD }, BufferConvert.ToBytesAuto( "dead", Encoding.Unicode ) );
    }

    /// <summary>
    /// 文本与字节往返必须可逆
    /// </summary>
    [Fact]
    public void P1_4_TextByteRoundTrip_IsReversible() {
        foreach( string text in new[] { "dead", "cafe", "decade", "DEADBEEF", "hello", "你好" } ) {
            Assert.Equal( text, BufferConvert.ReadString( BufferConvert.ToBytes( text ) ) );
            Assert.Equal( text, BufferConvert.ReadString( BufferConvert.ToBytes( text, Encoding.UTF8 ) ) );
        }
    }

    /// <summary>
    /// 空字符串写入空缓冲区应成功且写入 0 字节
    /// </summary>
    [Fact]
    public void P1_4_TryWriteString_EmptyTextOnEmptyBuffer_Succeeds() {
        Assert.True( BufferConvert.TryWriteString( string.Empty, Span<byte>.Empty ) );
        Assert.True( BufferConvert.TryWriteString( null, Span<byte>.Empty ) );
        Assert.True( BufferConvert.TryWriteString( string.Empty, new byte[4] ) );
        Assert.False( BufferConvert.TryWriteString( "x", Span<byte>.Empty ) );
        Assert.False( BufferConvert.TryWriteString( "x", new byte[0] ) );
    }

    #endregion

}
