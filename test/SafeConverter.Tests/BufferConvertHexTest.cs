namespace SafeConverter.Tests;

/// <summary>
/// 字节流十六进制文本测试
/// </summary>
public class BufferConvertHexTest {

    #region 测试初始化

    /// <summary>
    /// 最近一次转换结果
    /// </summary>
    private static byte[] _lastResult;

    #endregion

    #region ToBytesFromHex

    /// <summary>
    /// 测试显式十六进制转换 - 格式保持等价
    /// </summary>
    [Fact]
    public void TestToBytesFromHex_HexFormat() {
        // 大小写与 0x 前缀
        Assert.Equal( new byte[] { 0xDE, 0xAD, 0xBE, 0xEF }, BufferConvert.ToBytesFromHex( "DEADBEEF" ) );
        Assert.Equal( new byte[] { 0xDE, 0xAD, 0xBE, 0xEF }, BufferConvert.ToBytesFromHex( "deadbeef" ) );
        Assert.Equal( new byte[] { 0x12 }, BufferConvert.ToBytesFromHex( "0x12" ) );
        Assert.Equal( new byte[] { 0x12 }, BufferConvert.ToBytesFromHex( "0X12" ) );

        // 分隔符、首尾空白与混合形式
        Assert.Equal( new byte[] { 0xDE, 0xAD, 0xBE, 0xEF }, BufferConvert.ToBytesFromHex( "DE-AD-BE-EF" ) );
        Assert.Equal( new byte[] { 0xDE, 0xAD, 0xBE, 0xEF }, BufferConvert.ToBytesFromHex( "DE:AD:BE:EF" ) );
        Assert.Equal( new byte[] { 0xDE, 0xAD, 0xBE, 0xEF }, BufferConvert.ToBytesFromHex( "DE AD BE EF" ) );
        Assert.Equal( new byte[] { 0xDE, 0xAD, 0xBE, 0xEF }, BufferConvert.ToBytesFromHex( " DE AD BE EF " ) );
        Assert.Equal( new byte[] { 0xDE, 0xAD, 0xBE, 0xEF }, BufferConvert.ToBytesFromHex( "0xDE AD BE EF" ) );
        Assert.Equal( new byte[] { 0x00, 0x0F, 0xFF }, BufferConvert.ToBytesFromHex( "000FFF" ) );

        // 非法/空输入
        Assert.Empty( BufferConvert.ToBytesFromHex( "hello" ) );
        Assert.Empty( BufferConvert.ToBytesFromHex( "xyz" ) );
        Assert.Empty( BufferConvert.ToBytesFromHex( "123" ) );
        Assert.Empty( BufferConvert.ToBytesFromHex( string.Empty ) );
    }

    /// <summary>
    /// 测试显式十六进制转换 - 无中间字符串分配
    /// </summary>
    [Fact]
    public void TestToBytesFromHex_NoIntermediateAllocation() {
        int iterations = 1_000;
        string hex = "DEADBEEFCAFEBABE0123456789ABCDEF";
        for( int i = 0; i < 2_000; i++ )
            _lastResult = BufferConvert.ToBytesFromHex( hex );
        long before = GC.GetAllocatedBytesForCurrentThread();
        for( int i = 0; i < iterations; i++ )
            _lastResult = BufferConvert.ToBytesFromHex( hex );
        long perCall = ( GC.GetAllocatedBytesForCurrentThread() - before ) / iterations;
        Assert.True( perCall <= 48, $"每次调用分配 {perCall} B,预期仅结果数组开销" );
    }

    #endregion

    #region ToBytes

    /// <summary>
    /// 默认 ToBytes 必须按文本编码,普通英文单词不能被误判为十六进制
    /// </summary>
    [Fact]
    public void TestToBytes_DefaultIsText() {
        Assert.Equal( new byte[] { 0x68, 0x65, 0x6C, 0x6C, 0x6F }, BufferConvert.ToBytes( "hello" ) );
        Assert.Equal( new byte[] { 0x41, 0x42, 0x43 }, BufferConvert.ToBytes( "ABC" ) );
        Assert.Equal( new byte[] { 0x64, 0x65, 0x61, 0x64 }, BufferConvert.ToBytes( "dead" ) );
        Assert.Equal( new byte[] { 0x63, 0x61, 0x66, 0x65 }, BufferConvert.ToBytes( "cafe" ) );
        Assert.Equal( new byte[] { 0x64, 0x65, 0x63, 0x61, 0x64, 0x65 }, BufferConvert.ToBytes( "decade" ) );
        Assert.Empty( BufferConvert.ToBytes( string.Empty ) );
    }

    /// <summary>
    /// 显式编码必须被尊重
    /// </summary>
    [Fact]
    public void TestToBytes_ExplicitEncodingIsRespected() {
        Assert.Equal( Encoding.Unicode.GetBytes( "dead" ), BufferConvert.ToBytes( "dead", Encoding.Unicode ) );
        Assert.Equal( Encoding.UTF8.GetBytes( "DEADBEEF" ), BufferConvert.ToBytes( "DEADBEEF", Encoding.UTF8 ) );
    }

    #endregion
}
