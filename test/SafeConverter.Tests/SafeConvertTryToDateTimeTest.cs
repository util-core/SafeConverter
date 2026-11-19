namespace SafeConverter;

/// <summary>
/// DateTime 尝试转换测试
/// </summary>
public class SafeConvertTryToDateTimeTest {

    #region TryToDateTime

    /// <summary>
    /// 测试尝试转换为 DateTime - 字符串、泛型输入与装箱对象
    /// </summary>
    [Fact]
    public void TestTryToDateTime_SuccessPaths() {
        SafeConvert.TryToDateTime( "2023-01-01", out DateTime expected );
        Assert.True( SafeConvert.TryToDateTime( "2023-01-01", out DateTime fromString ) );
        Assert.Equal( expected, fromString );
        Assert.True( SafeConvert.TryToDateTime( expected, out DateTime fromTyped ) );
        Assert.Equal( expected, fromTyped );
        Assert.True( SafeConvert.TryToDateTime( (object)"2023-01-01", out DateTime fromObject ) );
        Assert.Equal( expected, fromObject );
    }

    /// <summary>
    /// 测试尝试转换为 DateTime - 失败返回 false 且结果为 default
    /// </summary>
    [Fact]
    public void TestTryToDateTime_Failure() {
        Assert.False( SafeConvert.TryToDateTime( string.Empty, out DateTime emptyText ) );
        Assert.Equal( default( DateTime ), emptyText );
        Assert.False( SafeConvert.TryToDateTime( (object)null, out DateTime nullObject ) );
        Assert.Equal( default( DateTime ), nullObject );
    }

    #endregion
}
