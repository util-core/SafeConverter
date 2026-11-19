namespace SafeConverter;

/// <summary>
/// Double 尝试转换测试
/// </summary>
public class SafeConvertTryToDoubleTest {

    #region TryToDouble

    /// <summary>
    /// 测试尝试转换为 Double - 字符串、泛型输入与装箱对象
    /// </summary>
    [Fact]
    public void TestTryToDouble_SuccessPaths() {
        SafeConvert.TryToDouble( "42.5", out double expected );
        Assert.True( SafeConvert.TryToDouble( "42.5", out double fromString ) );
        Assert.Equal( expected, fromString );
        Assert.True( SafeConvert.TryToDouble( expected, out double fromTyped ) );
        Assert.Equal( expected, fromTyped );
        Assert.True( SafeConvert.TryToDouble( (object)"42.5", out double fromObject ) );
        Assert.Equal( expected, fromObject );
    }

    /// <summary>
    /// 测试尝试转换为 Double - 失败返回 false 且结果为 default
    /// </summary>
    [Fact]
    public void TestTryToDouble_Failure() {
        Assert.False( SafeConvert.TryToDouble( string.Empty, out double emptyText ) );
        Assert.Equal( default( double ), emptyText );
        Assert.False( SafeConvert.TryToDouble( (object)null, out double nullObject ) );
        Assert.Equal( default( double ), nullObject );
    }

    #endregion
}
