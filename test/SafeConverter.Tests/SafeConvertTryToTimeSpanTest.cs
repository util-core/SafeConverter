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

    #region 溢出边界

    /// <summary>
    /// 测试尝试转换为 TimeSpan - 小数分量超出范围返回 false
    /// </summary>
    [Fact]
    public void TestTryToTimeSpan_FractionOverflow() {
        Assert.False( SafeConvert.TryToTimeSpan( "999999999999999999999.5d", out TimeSpan days ) );
        Assert.Equal( default( TimeSpan ), days );
        Assert.False( SafeConvert.TryToTimeSpan( "999999999999999999999.5h", out TimeSpan hours ) );
        Assert.Equal( default( TimeSpan ), hours );
        Assert.False( SafeConvert.TryToTimeSpan( "999999999999999999999.5ms", out TimeSpan milliseconds ) );
        Assert.Equal( default( TimeSpan ), milliseconds );
    }

    /// <summary>
    /// 测试尝试转换为 TimeSpan - 小数分量范围内正常转换
    /// </summary>
    [Fact]
    public void TestTryToTimeSpan_FractionWithinRange() {
        Assert.True( SafeConvert.TryToTimeSpan( "1.5h", out TimeSpan hours ) );
        Assert.Equal( TimeSpan.FromMinutes( 90 ), hours );
        Assert.True( SafeConvert.TryToTimeSpan( "0.5d", out TimeSpan days ) );
        Assert.Equal( TimeSpan.FromHours( 12 ), days );
        Assert.True( SafeConvert.TryToTimeSpan( "1.5ms", out TimeSpan milliseconds ) );
        Assert.Equal( TimeSpan.FromTicks( 15000 ), milliseconds );
    }

    #endregion
}
