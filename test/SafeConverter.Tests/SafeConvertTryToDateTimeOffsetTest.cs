namespace SafeConverter;

/// <summary>
/// DateTimeOffset 尝试转换测试
/// </summary>
[Collection( "TimeConvertGlobalSwitches" )]
public class SafeConvertTryToDateTimeOffsetTest {

    #region TryToDateTimeOffset

    /// <summary>
    /// 测试尝试转换为 DateTimeOffset - 字符串、泛型输入与装箱对象
    /// </summary>
    [Fact]
    public void TestTryToDateTimeOffset_SuccessPaths() {
        SafeConvert.TryToDateTimeOffset( "2023-01-01T12:30:00+08:00", out DateTimeOffset expected );
        Assert.True( SafeConvert.TryToDateTimeOffset( "2023-01-01T12:30:00+08:00", out DateTimeOffset fromString ) );
        Assert.Equal( expected, fromString );
        Assert.True( SafeConvert.TryToDateTimeOffset( expected, out DateTimeOffset fromTyped ) );
        Assert.Equal( expected, fromTyped );
        Assert.True( SafeConvert.TryToDateTimeOffset( (object)"2023-01-01T12:30:00+08:00", out DateTimeOffset fromObject ) );
        Assert.Equal( expected, fromObject );
    }

    /// <summary>
    /// 测试尝试转换为 DateTimeOffset - 失败返回 false 且结果为 default
    /// </summary>
    [Fact]
    public void TestTryToDateTimeOffset_Failure() {
        Assert.False( SafeConvert.TryToDateTimeOffset( string.Empty, out DateTimeOffset emptyText ) );
        Assert.Equal( default( DateTimeOffset ), emptyText );
        Assert.False( SafeConvert.TryToDateTimeOffset( (object)null, out DateTimeOffset nullObject ) );
        Assert.Equal( default( DateTimeOffset ), nullObject );
    }

    #endregion

    #region 极值日期越界

    /// <summary>
    /// 测试尝试转换为 DateTimeOffset - 极值 DateTime 不抛异常,仅在本地时区换算越界时返回失败
    /// </summary>
    [Fact]
    public void TestTryToDateTimeOffset_ExtremeDateTime_DoesNotThrow() {
        AssertExtremeDateTime( DateTime.MinValue );
        AssertExtremeDateTime( DateTime.MaxValue );
        AssertExtremeDateTime( DateTime.SpecifyKind( DateTime.MinValue, DateTimeKind.Utc ) );
        AssertExtremeDateTime( DateTime.SpecifyKind( DateTime.MaxValue, DateTimeKind.Utc ) );
    }

    /// <summary>
    /// 测试尝试转换为 DateTimeOffset - 极值 DateOnly 不抛异常,仅在本地时区换算越界时返回失败
    /// </summary>
    [Fact]
    public void TestTryToDateTimeOffset_ExtremeDateOnly_DoesNotThrow() {
        AssertExtremeDateOnly( DateOnly.MinValue );
        AssertExtremeDateOnly( DateOnly.MaxValue );
    }

    /// <summary>
    /// 验证极值 DateTime 的装箱入口、泛型入口与 TryTo 入口
    /// </summary>
    private static void AssertExtremeDateTime( DateTime value ) {
        bool expected = CanRepresent( value );
        DateTimeOffset expectedOffset = expected ? new DateTimeOffset( value ) : default;

        bool objectResult = SafeConvert.TryToDateTimeOffset( (object)value, out DateTimeOffset fromObject );
        Assert.Equal( expected, objectResult );
        Assert.Equal( expectedOffset, fromObject );

        bool genericResult = SafeConvert.TryToDateTimeOffset( value, out DateTimeOffset fromGeneric );
        Assert.Equal( expected, genericResult );
        Assert.Equal( expectedOffset, fromGeneric );

        bool tryToResult = SafeConvert.TryTo<DateTimeOffset>( (object)value, out DateTimeOffset fromTryTo );
        Assert.Equal( expected, tryToResult );
        Assert.Equal( expectedOffset, fromTryTo );
    }

    /// <summary>
    /// 验证极值 DateOnly 的装箱入口与泛型入口
    /// </summary>
    private static void AssertExtremeDateOnly( DateOnly value ) {
        DateTime dateTime = value.ToDateTime( TimeOnly.MinValue );
        bool expected = CanRepresent( dateTime );
        DateTimeOffset expectedOffset = expected ? new DateTimeOffset( dateTime ) : default;

        bool objectResult = SafeConvert.TryToDateTimeOffset( (object)value, out DateTimeOffset fromObject );
        Assert.Equal( expected, objectResult );
        Assert.Equal( expectedOffset, fromObject );

        bool genericResult = SafeConvert.TryToDateTimeOffset( value, out DateTimeOffset fromGeneric );
        Assert.Equal( expected, genericResult );
        Assert.Equal( expectedOffset, fromGeneric );
    }

    /// <summary>
    /// 判断日期时间按本地时区偏移换算出 UTC 后是否仍在可表示范围内
    /// </summary>
    private static bool CanRepresent( DateTime value ) {
        if( value.Kind == DateTimeKind.Utc )
            return true;
        TimeSpan offset = TimeZoneInfo.Local.GetUtcOffset( value );
        long utcTicks = value.Ticks - offset.Ticks;
        return utcTicks >= DateTime.MinValue.Ticks && utcTicks <= DateTime.MaxValue.Ticks;
    }

    #endregion

    #region UnspecifiedIsUtc

    /// <summary>
    /// 测试转换为 DateTimeOffset - 全局开关将未指定类型按 Utc 解释
    /// </summary>
    [Fact]
    public void TestTryToDateTimeOffset_GlobalUnspecifiedIsUtc() {
        bool oldUnspecifiedIsUtc = TimeConvert.UnspecifiedIsUtc;
        try {
            DateTime input = new DateTime( 2024, 1, 2, 3, 4, 5, DateTimeKind.Unspecified );
            TimeConvert.UnspecifiedIsUtc = true;
            Assert.True( SafeConvert.TryToDateTimeOffset( input, out DateTimeOffset result ) );
            Assert.Equal( TimeSpan.Zero, result.Offset );
            Assert.Equal( input, result.UtcDateTime );
        }
        finally {
            TimeConvert.UnspecifiedIsUtc = oldUnspecifiedIsUtc;
        }
    }

    /// <summary>
    /// 测试转换为 DateTimeOffset - 全局开关作用于 DateOnly
    /// </summary>
    [Fact]
    public void TestTryToDateTimeOffset_GlobalUnspecifiedIsUtc_DateOnly() {
        bool oldUnspecifiedIsUtc = TimeConvert.UnspecifiedIsUtc;
        try {
            DateOnly input = new DateOnly( 2024, 1, 2 );
            TimeConvert.UnspecifiedIsUtc = true;
            Assert.True( SafeConvert.TryToDateTimeOffset( input, out DateTimeOffset result ) );
            Assert.Equal( TimeSpan.Zero, result.Offset );
            Assert.Equal( input.ToDateTime( TimeOnly.MinValue ), result.UtcDateTime );
        }
        finally {
            TimeConvert.UnspecifiedIsUtc = oldUnspecifiedIsUtc;
        }
    }

    /// <summary>
    /// 测试转换为 DateTimeOffset - 默认仍按本地时间解释
    /// </summary>
    [Fact]
    public void TestTryToDateTimeOffset_DefaultsToLocal() {
        bool oldUnspecifiedIsUtc = TimeConvert.UnspecifiedIsUtc;
        try {
            DateTime input = new DateTime( 2024, 1, 2, 3, 4, 5, DateTimeKind.Unspecified );
            TimeConvert.UnspecifiedIsUtc = false;
            Assert.True( SafeConvert.TryToDateTimeOffset( input, out DateTimeOffset result ) );
            Assert.Equal( TimeZoneInfo.Local.GetUtcOffset( input ), result.Offset );
        }
        finally {
            TimeConvert.UnspecifiedIsUtc = oldUnspecifiedIsUtc;
        }
    }

    /// <summary>
    /// 测试转换为 DateTimeOffset - 全局开关不影响已指定类型
    /// </summary>
    [Fact]
    public void TestTryToDateTimeOffset_GlobalUnspecifiedIsUtc_KeepsSpecifiedKind() {
        bool oldUnspecifiedIsUtc = TimeConvert.UnspecifiedIsUtc;
        try {
            TimeConvert.UnspecifiedIsUtc = true;
            DateTime utcInput = new DateTime( 2024, 1, 2, 3, 4, 5, DateTimeKind.Utc );
            Assert.True( SafeConvert.TryToDateTimeOffset( utcInput, out DateTimeOffset utcResult ) );
            Assert.Equal( TimeSpan.Zero, utcResult.Offset );
            DateTime localInput = new DateTime( 2024, 1, 2, 3, 4, 5, DateTimeKind.Local );
            Assert.True( SafeConvert.TryToDateTimeOffset( localInput, out DateTimeOffset localResult ) );
            Assert.Equal( TimeZoneInfo.Local.GetUtcOffset( localInput ), localResult.Offset );
        }
        finally {
            TimeConvert.UnspecifiedIsUtc = oldUnspecifiedIsUtc;
        }
    }

    #endregion
}
