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
    /// 测试显式十六进制转换 - 非法形状的 Try 入口逐一返回 false
    /// </summary>
    [Fact]
    public void TestTryToBytesFromHex_InvalidShapes_ReturnFalse() {
        // 奇数个数字
        Assert.False( BufferConvert.TryToBytesFromHex( "123", out _ ) );
        // 仅前缀
        Assert.False( BufferConvert.TryToBytesFromHex( "0x", out _ ) );
        Assert.False( BufferConvert.TryToBytesFromHex( "0X", out _ ) );
        // 仅分隔符
        Assert.False( BufferConvert.TryToBytesFromHex( "--", out _ ) );
        // 分隔符拆开半字节
        Assert.False( BufferConvert.TryToBytesFromHex( "F-F", out _ ) );
        Assert.False( BufferConvert.TryToBytesFromHex( "D:E", out _ ) );
        // 混入非法字符
        Assert.False( BufferConvert.TryToBytesFromHex( "GG", out _ ) );
        Assert.False( BufferConvert.TryToBytesFromHex( "12 3", out _ ) );

        // null 属于空输入,合法返回空数组
        Assert.True( BufferConvert.TryToBytesFromHex( null, out byte[] nullResult ) );
        Assert.Empty( nullResult );
        Assert.True( BufferConvert.TryToBytesFromHex( string.Empty, out byte[] empty ) );
        Assert.Empty( empty );
    }

    /// <summary>
    /// 测试显式十六进制转换 - 预校验允许的字节边界分隔符与混合大小写正确解码,非法形状在预校验拒绝
    /// </summary>
    [Fact]
    public void TestToBytesFromHex_PreValidatedShapes() {
        Assert.Equal( new byte[] { 0xDE, 0xAD }, BufferConvert.ToBytesFromHex( "0xDE--AD" ) );
        Assert.Equal( new byte[] { 0xDE, 0xAD }, BufferConvert.ToBytesFromHex( ":-DE:AD-:" ) );
        Assert.Equal( new byte[] { 0xAB, 0xCD }, BufferConvert.ToBytesFromHex( "0xAbCd" ) );

        Assert.False( BufferConvert.TryToBytesFromHex( "0xDE-GG", out byte[] invalidChar ) );
        Assert.Empty( invalidChar );
        Assert.False( BufferConvert.TryToBytesFromHex( "0xDE:A", out _ ) );
        Assert.False( BufferConvert.TryToBytesFromHex( "DE AD E", out _ ) );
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

    #region ToBytesAuto

    /// <summary>
    /// 测试自动识别入口 - 十六进制形状按十六进制解码,普通文本按指定编码转换
    /// </summary>
    [Fact]
    public void TestToBytesAuto_HexAndText() {
        Assert.Equal( new byte[] { 0xDE, 0xAD }, BufferConvert.ToBytesAuto( "DE-AD" ) );
        Assert.Equal( new byte[] { 0xAB, 0xCD }, BufferConvert.ToBytesAuto( "0xABCD" ) );
        Assert.Equal( Encoding.UTF8.GetBytes( "hello" ), BufferConvert.ToBytesAuto( "hello" ) );
        Assert.Equal( Encoding.Unicode.GetBytes( "hi" ), BufferConvert.ToBytesAuto( "hi", Encoding.Unicode ) );
        Assert.Empty( BufferConvert.ToBytesAuto( string.Empty ) );
    }

    /// <summary>
    /// 测试自动识别入口 - 非法十六进制形状按文本编码回退
    /// </summary>
    [Fact]
    public void TestToBytesAuto_InvalidHexShapesFallBackToText() {
        Assert.Equal( Encoding.UTF8.GetBytes( "123" ), BufferConvert.ToBytesAuto( "123" ) );
        Assert.Equal( Encoding.UTF8.GetBytes( "F-F" ), BufferConvert.ToBytesAuto( "F-F" ) );
        Assert.Equal( Encoding.UTF8.GetBytes( "0xZZ" ), BufferConvert.ToBytesAuto( "0xZZ" ) );
    }

    #endregion
}
