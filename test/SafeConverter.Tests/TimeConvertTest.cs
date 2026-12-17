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
    /// 测试标准化日期 - 最小值未指定类型按目标时区归一化
    /// </summary>
    [Fact]
    public void TestNormalize_MinValueNormalizesUnspecifiedKind() {
        DateTime expectedUtc = DateTime.SpecifyKind( DateTime.MinValue, DateTimeKind.Local ).ToUniversalTime();
        DateTime utcResult = TimeConvert.Normalize( DateTime.MinValue, new TimeConvertOptions { IsUseUtc = true } );
        Assert.Equal( DateTimeKind.Utc, utcResult.Kind );
        Assert.Equal( expectedUtc.Ticks, utcResult.Ticks );
        DateTime localResult = TimeConvert.Normalize( DateTime.MinValue, new TimeConvertOptions { IsUseUtc = false } );
        Assert.Equal( DateTimeKind.Local, localResult.Kind );
        Assert.Equal( DateTime.MinValue.Ticks, localResult.Ticks );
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

    /// <summary>
    /// 测试标准化日期 - 全局开关将未指定类型按 Utc 解释
    /// </summary>
    [Fact]
    public void TestNormalize_GlobalUnspecifiedIsUtc() {
        bool oldUseUtc = TimeConvert.IsUseUtc;
        bool oldUnspecifiedIsUtc = TimeConvert.UnspecifiedIsUtc;
        try {
            DateTime input = new DateTime( 2024, 1, 2, 3, 4, 5, DateTimeKind.Unspecified );
            DateTime utcInput = DateTime.SpecifyKind( input, DateTimeKind.Utc );
            TimeConvert.IsUseUtc = true;
            TimeConvert.UnspecifiedIsUtc = true;
            DateTime result = TimeConvert.Normalize( input );
            Assert.Equal( utcInput, result );
            Assert.Equal( DateTimeKind.Utc, result.Kind );
        }
        finally {
            TimeConvert.IsUseUtc = oldUseUtc;
            TimeConvert.UnspecifiedIsUtc = oldUnspecifiedIsUtc;
        }
    }

    /// <summary>
    /// 测试标准化日期 - 调用方选项整体覆盖全局开关
    /// </summary>
    [Fact]
    public void TestNormalize_OptionsOverrideGlobalUnspecifiedIsUtc() {
        bool oldUseUtc = TimeConvert.IsUseUtc;
        bool oldUnspecifiedIsUtc = TimeConvert.UnspecifiedIsUtc;
        try {
            DateTime input = new DateTime( 2024, 1, 2, 3, 4, 5, DateTimeKind.Unspecified );
            DateTime localInput = DateTime.SpecifyKind( input, DateTimeKind.Local );
            TimeConvert.IsUseUtc = true;
            TimeConvert.UnspecifiedIsUtc = true;
            DateTime result = TimeConvert.Normalize( input, new TimeConvertOptions { IsUseUtc = true, UnspecifiedIsUtc = false } );
            Assert.Equal( localInput.ToUniversalTime(), result );
            Assert.Equal( DateTimeKind.Utc, result.Kind );
        }
        finally {
            TimeConvert.IsUseUtc = oldUseUtc;
            TimeConvert.UnspecifiedIsUtc = oldUnspecifiedIsUtc;
        }
    }

    /// <summary>
    /// 测试标准化日期 - 全局开关默认为 false
    /// </summary>
    [Fact]
    public void TestNormalize_GlobalUnspecifiedIsUtcDefaultsToFalse() {
        Assert.False( TimeConvert.UnspecifiedIsUtc );
    }

    #endregion

    #region TryNormalizeLocal

    /// <summary>
    /// 测试本地时间语义标准化 - 全局开关将未指定类型按 Utc 解释
    /// </summary>
    [Fact]
    public void TestTryNormalizeLocal_GlobalUnspecifiedIsUtc() {
        bool oldUseUtc = TimeConvert.IsUseUtc;
        bool oldUnspecifiedIsUtc = TimeConvert.UnspecifiedIsUtc;
        try {
            DateTime input = new DateTime( 2024, 1, 2, 3, 4, 5, DateTimeKind.Unspecified );
            TimeConvert.IsUseUtc = true;
            TimeConvert.UnspecifiedIsUtc = true;
            Assert.True( TimeConvert.TryNormalizeLocal( input, out DateTimeOffset utcResult ) );
            Assert.Equal( new DateTimeOffset( input.Ticks, TimeSpan.Zero ), utcResult );
            TimeConvert.IsUseUtc = false;
            Assert.True( TimeConvert.TryNormalizeLocal( input, out DateTimeOffset localResult ) );
            Assert.Equal( input.Ticks, localResult.UtcTicks );
        }
        finally {
            TimeConvert.IsUseUtc = oldUseUtc;
            TimeConvert.UnspecifiedIsUtc = oldUnspecifiedIsUtc;
        }
    }

    /// <summary>
    /// 测试本地时间语义标准化 - 默认仍按本地时间解释
    /// </summary>
    [Fact]
    public void TestTryNormalizeLocal_DefaultsToLocal() {
        bool oldUseUtc = TimeConvert.IsUseUtc;
        bool oldUnspecifiedIsUtc = TimeConvert.UnspecifiedIsUtc;
        try {
            DateTime input = new DateTime( 2024, 1, 2, 3, 4, 5, DateTimeKind.Unspecified );
            TimeConvert.IsUseUtc = true;
            TimeConvert.UnspecifiedIsUtc = false;
            Assert.True( TimeConvert.TryNormalizeLocal( input, out DateTimeOffset result ) );
            TimeSpan localOffset = TimeZoneInfo.Local.GetUtcOffset( input );
            Assert.Equal( input.Ticks - localOffset.Ticks, result.UtcTicks );
        }
        finally {
            TimeConvert.IsUseUtc = oldUseUtc;
            TimeConvert.UnspecifiedIsUtc = oldUnspecifiedIsUtc;
        }
    }

    /// <summary>
    /// 测试解析带偏移时间 - 全局开关作用于无时区文本
    /// </summary>
    [Fact]
    public void TestTryNormalizeLocal_ParseChainFollowsGlobalSwitch() {
        bool oldUseUtc = TimeConvert.IsUseUtc;
        bool oldUnspecifiedIsUtc = TimeConvert.UnspecifiedIsUtc;
        try {
            TimeConvert.IsUseUtc = true;
            TimeConvert.UnspecifiedIsUtc = true;
            Assert.True( CharSpanParser.TryParseDateTimeOffset( "2023-01-15 12:34:56", out DateTimeOffset parsed ) );
            Assert.Equal( TimeSpan.Zero, parsed.Offset );
            Assert.Equal( new DateTime( 2023, 1, 15, 12, 34, 56 ), parsed.UtcDateTime );
        }
        finally {
            TimeConvert.IsUseUtc = oldUseUtc;
            TimeConvert.UnspecifiedIsUtc = oldUnspecifiedIsUtc;
        }
    }

    #endregion
}

/// <summary>
/// TryNormalizeOffset 本地化钳制测试
/// </summary>
[Collection( "TimeConvertGlobalSwitches" )]
public class TimeConvertNormalizeOffsetTest {

    /// <summary>
    /// 测试本地化越界钳制 - UTC 刻度贴边界时本地刻度钳制到 Min/Max,期望值按实现同式计算
    /// </summary>
    [Fact]
    public void TestTryNormalizeOffset_ClampsToLocalBounds() {
        bool oldUseUtc = TimeConvert.IsUseUtc;
        try {
            TimeConvert.IsUseUtc = false;

            // Max 侧:UTC 刻度距 Max 不足本地偏移,本地化越界钳制到 Max
            var maxDate = new DateTime( 9999, 12, 31, 23, 59, 59, DateTimeKind.Unspecified );
            TimeSpan maxOffset = TimeSpan.FromHours( 1 );
            Assert.True( TimeConvert.TryNormalizeOffset( maxDate, maxOffset, out DateTimeOffset maxResult ) );
            long maxUtcTicks = maxDate.Ticks - maxOffset.Ticks;
            TimeSpan maxLocalOffset = TimeZoneInfo.Local.GetUtcOffset( new DateTime( maxUtcTicks, DateTimeKind.Utc ) );
            long maxLocalTicks = Math.Min( maxUtcTicks + maxLocalOffset.Ticks, DateTime.MaxValue.Ticks );
            Assert.Equal( new DateTimeOffset( maxLocalTicks, maxLocalOffset ), maxResult );

            // Min 侧:仅本地偏移为负的时区会触发钳制,断言与实现同式一致
            var minDate = new DateTime( 1, 1, 2, 0, 0, 0, DateTimeKind.Unspecified );
            TimeSpan minOffset = TimeSpan.FromHours( 23 );
            if ( TimeConvert.TryNormalizeOffset( minDate, minOffset, out DateTimeOffset minResult ) ) {
                long minUtcTicks = minDate.Ticks - minOffset.Ticks;
                TimeSpan minLocalOffset = TimeZoneInfo.Local.GetUtcOffset( new DateTime( minUtcTicks, DateTimeKind.Utc ) );
                long minLocalTicks = Math.Max( minUtcTicks + minLocalOffset.Ticks, DateTime.MinValue.Ticks );
                Assert.Equal( new DateTimeOffset( minLocalTicks, minLocalOffset ), minResult );
            }
        }
        finally {
            TimeConvert.IsUseUtc = oldUseUtc;
        }
    }
}
