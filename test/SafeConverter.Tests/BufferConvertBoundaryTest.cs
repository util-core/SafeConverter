namespace SafeConverter.Tests;

/// <summary>
/// 字节流边界测试
/// </summary>
public class BufferConvertBoundaryTest {

    #region ReadString

    /// <summary>
    /// 测试读取字符串 - 起始索引与长度相加溢出
    /// </summary>
    [Fact]
    public void TestReadString_IndexCountOverflow() {
        byte[] buffer = new byte[] { 1, 2, 3 };
        Assert.Equal( string.Empty, BufferConvert.ReadString( buffer, int.MaxValue, 10 ) );
        Assert.Equal( string.Empty, BufferConvert.ReadString( buffer, 2, int.MaxValue ) );
    }

    #endregion

    #region TryWriteString

    /// <summary>
    /// 测试写入字符串 - 起始索引与长度相加溢出
    /// </summary>
    [Fact]
    public void TestTryWriteString_IndexCountOverflow() {
        byte[] buffer = new byte[4];
        Assert.False( BufferConvert.TryWriteString( "a", buffer, 1, int.MaxValue ) );
        Assert.False( BufferConvert.TryWriteString( "a", buffer, 0, int.MaxValue ) );
    }

    #endregion
}
