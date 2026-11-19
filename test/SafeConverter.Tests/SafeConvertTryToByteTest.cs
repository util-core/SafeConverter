namespace SafeConverter;

/// <summary>
/// Byte 尝试转换测试
/// </summary>
public class SafeConvertTryToByteTest {

    #region TryToByte

    /// <summary>
    /// 测试尝试转换为 Byte - 字符串、泛型输入与装箱对象
    /// </summary>
    [Fact]
    public void TestTryToByte_SuccessPaths() {
        SafeConvert.TryToByte( "42", out byte expected );
        Assert.True( SafeConvert.TryToByte( "42", out byte fromString ) );
        Assert.Equal( expected, fromString );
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
        Assert.False( SafeConvert.TryToByte( (object)null, out byte nullObject ) );
        Assert.Equal( default( byte ), nullObject );
    }

    #endregion
}
