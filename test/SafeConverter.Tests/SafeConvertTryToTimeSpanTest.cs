namespace SafeConverter;

/// <summary>
/// TimeSpan 尝试转换测试
/// </summary>
public class SafeConvertTryToTimeSpanTest {

    #region TryToTimeSpan

    /// <summary>
    /// 测试尝试转换为 TimeSpan - 字符串、泛型输入与装箱对象
    /// </summary>
    [Fact]
    public void TestTryToTimeSpan_SuccessPaths() {
        SafeConvert.TryToTimeSpan( "1h30m", out TimeSpan expected );
        Assert.True( SafeConvert.TryToTimeSpan( "1h30m", out TimeSpan fromString ) );
        Assert.Equal( expected, fromString );
        Assert.True( SafeConvert.TryToTimeSpan( expected, out TimeSpan fromTyped ) );
        Assert.Equal( expected, fromTyped );
        Assert.True( SafeConvert.TryToTimeSpan( (object)"1h30m", out TimeSpan fromObject ) );
        Assert.Equal( expected, fromObject );
    }

    /// <summary>
    /// 测试尝试转换为 TimeSpan - 失败返回 false 且结果为 default
    /// </summary>
    [Fact]
    public void TestTryToTimeSpan_Failure() {
        Assert.False( SafeConvert.TryToTimeSpan( string.Empty, out TimeSpan emptyText ) );
        Assert.Equal( default( TimeSpan ), emptyText );
        Assert.False( SafeConvert.TryToTimeSpan( (object)null, out TimeSpan nullObject ) );
        Assert.Equal( default( TimeSpan ), nullObject );
    }

    #endregion
}
