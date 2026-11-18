namespace SafeConverter;

/// <summary>
/// 时间转换工具测试
/// </summary>
[Collection( "TimeConvertGlobalSwitches" )]
public class TimeConvertTest {

    #region Normalize

    /// <summary>
    /// 测试标准化日期 - 最小值保留 Utc 类型
    /// </summary>
    [Fact]
    public void TestNormalize_MinValuePreservesUtcKind() {
        DateTime input = new DateTime( 1, 1, 1, 0, 0, 0, DateTimeKind.Utc );
        DateTime result = TimeConvert.Normalize( input, new TimeConvertOptions { IsUseUtc = true } );
        Assert.Equal( DateTimeKind.Utc, result.Kind );
        Assert.Equal( DateTime.MinValue.Ticks, result.Ticks );
    }

    /// <summary>
    /// 测试标准化日期 - 最小值保留 Local 类型
    /// </summary>
    [Fact]
    public void TestNormalize_MinValuePreservesLocalKind() {
        DateTime input = new DateTime( 1, 1, 1, 0, 0, 0, DateTimeKind.Local );
        DateTime result = TimeConvert.Normalize( input, new TimeConvertOptions { IsUseUtc = false } );
        Assert.Equal( DateTimeKind.Local, result.Kind );
        Assert.Equal( DateTime.MinValue.Ticks, result.Ticks );
    }

    /// <summary>
    /// 测试标准化日期 - 最小值未指定类型保持不变
    /// </summary>
    [Fact]
    public void TestNormalize_MinValueKeepsUnspecifiedKind() {
        DateTime result = TimeConvert.Normalize( DateTime.MinValue, new TimeConvertOptions { IsUseUtc = true } );
        Assert.Equal( DateTimeKind.Unspecified, result.Kind );
    }

    /// <summary>
    /// 测试标准化日期 - 可空重载与边界配置不抛错
    /// </summary>
    [Fact]
    public void TestNormalize_NullableAndBoundaryDoNotThrow() {
        Assert.Null( TimeConvert.Normalize( (DateTime?)null, new TimeConvertOptions { IsUseUtc = true } ) );
        DateTime max = new DateTime( 9999, 12, 31, 23, 59, 59, DateTimeKind.Utc );
        Assert.Equal( DateTimeKind.Utc, TimeConvert.Normalize( max, new TimeConvertOptions { IsUseUtc = true } ).Kind );
    }

    /// <summary>
    /// 测试标准化日期 - 未指定类型默认按本地时间解释
    /// </summary>
    [Fact]
    public void TestNormalize_UnspecifiedDefaultsToLocal() {
        bool oldUseUtc = TimeConvert.IsUseUtc;
        try {
            DateTime input = new DateTime( 2024, 1, 2, 3, 4, 5, DateTimeKind.Unspecified );
            DateTime localInput = DateTime.SpecifyKind( input, DateTimeKind.Local );
            TimeConvert.IsUseUtc = false;
            DateTime localResult = TimeConvert.Normalize( input );
            Assert.Equal( localInput, localResult );
            Assert.Equal( DateTimeKind.Local, localResult.Kind );
            TimeConvert.IsUseUtc = true;
            DateTime utcResult = TimeConvert.Normalize( input );
            Assert.Equal( localInput.ToUniversalTime(), utcResult );
            Assert.Equal( DateTimeKind.Utc, utcResult.Kind );
        }
        finally {
            TimeConvert.IsUseUtc = oldUseUtc;
        }
    }

    /// <summary>
    /// 测试标准化日期 - 调用方选项将未指定类型按 Utc 解释
    /// </summary>
    [Fact]
    public void TestNormalize_UnspecifiedOptionUsesUtc() {
        DateTime input = new DateTime( 2024, 1, 2, 3, 4, 5, DateTimeKind.Unspecified );
        DateTime utcInput = DateTime.SpecifyKind( input, DateTimeKind.Utc );
        DateTime utcResult = TimeConvert.Normalize( input, new TimeConvertOptions { IsUseUtc = true, UnspecifiedIsUtc = true } );
        DateTime localResult = TimeConvert.Normalize( input, new TimeConvertOptions { IsUseUtc = false, UnspecifiedIsUtc = true } );
        Assert.Equal( utcInput, utcResult );
        Assert.Equal( DateTimeKind.Utc, utcResult.Kind );
        Assert.Equal( utcInput.ToLocalTime(), localResult );
        Assert.Equal( DateTimeKind.Local, localResult.Kind );
    }

    #endregion
}
