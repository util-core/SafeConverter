namespace SafeConverter;

/// <summary>
/// Bool 尝试转换测试
/// </summary>
public class SafeConvertTryToBoolTest {

    #region TryToBool

    /// <summary>
    /// 测试尝试转换为 Bool - 字符串、泛型输入与装箱对象
    /// </summary>
    [Fact]
    public void TestTryToBool_SuccessPaths() {
        SafeConvert.TryToBool( "true", out bool expected );
        Assert.True( SafeConvert.TryToBool( "true", out bool fromString ) );
        Assert.Equal( expected, fromString );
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
        Assert.False( SafeConvert.TryToBool( (object)null, out bool nullObject ) );
        Assert.Equal( default( bool ), nullObject );
    }

    #endregion
}
