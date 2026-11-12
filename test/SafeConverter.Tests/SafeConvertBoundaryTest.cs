namespace SafeConverter.Tests;

/// <summary>
/// 类型转换边界测试
/// </summary>
[Collection( "TimeConvertGlobalSwitches" )]
public class SafeConvertBoundaryTest {

    #region ToIntOrNull

    /// <summary>
    /// 测试转换为可空整数 - float 上界与非有限值
    /// </summary>
    [Fact]
    public void TestToIntOrNull_FloatUpperBound() {
        Assert.Null( SafeConvert.ToIntOrNull( 2147483648f ) );
        Assert.Null( SafeConvert.ToIntOrNull( float.PositiveInfinity ) );
        Assert.Null( SafeConvert.ToIntOrNull( float.NaN ) );
        Assert.Null( SafeConvert.ToIntOrNull( double.NaN ) );
    }

    /// <summary>
    /// 测试转换为可空整数 - float 上界以下的最大值
    /// </summary>
    [Fact]
    public void TestToIntOrNull_FloatBelowUpperBound() {
        Assert.Equal( 2147483520, SafeConvert.ToIntOrNull( 2147483520f ) );
        Assert.Equal( int.MaxValue, SafeConvert.ToIntOrNull( (double)int.MaxValue ) );
    }

    #endregion

    #region ToUIntOrNull

    /// <summary>
    /// 测试转换为可空无符号整数 - float 上界与非有限值
    /// </summary>
    [Fact]
    public void TestToUIntOrNull_FloatUpperBound() {
        Assert.Null( SafeConvert.ToUIntOrNull( 4294967296f ) );
        Assert.Null( SafeConvert.ToUIntOrNull( float.NegativeInfinity ) );
        Assert.Null( SafeConvert.ToUIntOrNull( float.NaN ) );
    }

    /// <summary>
    /// 测试转换为可空无符号整数 - float 上界以下的最大值
    /// </summary>
    [Fact]
    public void TestToUIntOrNull_FloatBelowUpperBound() {
        Assert.Equal( 4294967040u, SafeConvert.ToUIntOrNull( 4294967040f ) );
        Assert.Equal( uint.MaxValue, SafeConvert.ToUIntOrNull( (double)uint.MaxValue ) );
    }

    #endregion

    #region ToDateTime

    /// <summary>
    /// 测试转换为日期 - 全局 UTC 开关生效且可恢复
    /// </summary>
    [Fact]
    public void TestToDateTime_GlobalUtcSwitch() {
        bool originalIsUseUtc = TimeConvert.IsUseUtc;
        bool originalUnspecifiedIsUtc = TimeConvert.UnspecifiedIsUtc;
        try {
            TimeConvert.IsUseUtc = true;
            TimeConvert.UnspecifiedIsUtc = false;
            Assert.Equal( DateTimeKind.Utc, SafeConvert.ToDateTime( "2023-01-01" ).Kind );
            TimeConvert.IsUseUtc = false;
            Assert.Equal( DateTimeKind.Local, SafeConvert.ToDateTime( "2023-01-01" ).Kind );
        }
        finally {
            TimeConvert.IsUseUtc = originalIsUseUtc;
            TimeConvert.UnspecifiedIsUtc = originalUnspecifiedIsUtc;
        }
    }

    #endregion
}
