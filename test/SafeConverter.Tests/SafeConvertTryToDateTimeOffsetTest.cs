namespace SafeConverter;

/// <summary>
/// DateTimeOffset 尝试转换测试
/// </summary>
[Collection( "TimeConvertGlobalSwitches" )]
public class SafeConvertTryToDateTimeOffsetTest {

    #region 测试初始化

    /// <summary>
    /// 断言转换结果与期望值完全一致
    /// </summary>
    private static void AssertExactOffset( DateTimeOffset expected, DateTimeOffset actual ) {
        Assert.True( expected.EqualsExact( actual ), $"期望 {expected:O}, 实际 {actual:O}" );
    }

    /// <summary>
    /// 断言 DateTimeOffset 输入的各类入口均返回期望结果
    /// </summary>
    private static void AssertDateTimeOffsetInputs( DateTimeOffset input, DateTimeOffset expected ) {
        Assert.True( SafeConvert.TryToDateTimeOffset( input, out DateTimeOffset fromGeneric ) );
        AssertExactOffset( expected, fromGeneric );
        Assert.True( SafeConvert.TryToDateTimeOffset<DateTimeOffset>( input, out DateTimeOffset fromTyped ) );
        AssertExactOffset( expected, fromTyped );
        Assert.True( SafeConvert.TryToDateTimeOffset<DateTimeOffset?>( (DateTimeOffset?)input, out DateTimeOffset fromNullable ) );
        AssertExactOffset( expected, fromNullable );
        Assert.True( SafeConvert.TryToDateTimeOffset( (object)input, out DateTimeOffset fromObject ) );
        AssertExactOffset( expected, fromObject );
    }

    #endregion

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

    /// <summary>
    /// 测试尝试转换为 DateTimeOffset - 各类入口按全局开关归一化输出
    /// </summary>
    [Fact]
    public void TestTryToDateTimeOffset_InputsFollowIsUseUtc() {
        bool oldUseUtc = TimeConvert.IsUseUtc;
        bool oldUnspecifiedIsUtc = TimeConvert.UnspecifiedIsUtc;
        try {
            TimeConvert.UnspecifiedIsUtc = false;
            DateTimeOffset inputOffset = new DateTimeOffset( 2023, 1, 15, 12, 34, 56, TimeSpan.FromHours( 8 ) );
            DateTimeOffset instantUtc = new DateTimeOffset( 2023, 1, 15, 4, 34, 56, TimeSpan.Zero );

            TimeConvert.IsUseUtc = true;
            AssertDateTimeOffsetInputs( inputOffset, instantUtc );
            Assert.True( SafeConvert.TryToDateTimeOffset( "2023-01-15T12:34:56+08:00", out DateTimeOffset fromStringUtc ) );
            AssertExactOffset( instantUtc, fromStringUtc );

            TimeConvert.IsUseUtc = false;
            DateTimeOffset instantLocal = instantUtc.ToLocalTime();
            AssertDateTimeOffsetInputs( inputOffset, instantLocal );
            Assert.True( SafeConvert.TryToDateTimeOffset( "2023-01-15T12:34:56+08:00", out DateTimeOffset fromStringLocal ) );
            AssertExactOffset( instantLocal, fromStringLocal );

            DateTime localInput = new DateTime( 2023, 1, 15, 12, 34, 56, DateTimeKind.Local );
            DateTimeOffset localUtc = new DateTimeOffset( localInput ).ToUniversalTime();
            TimeConvert.IsUseUtc = true;
            Assert.True( SafeConvert.TryToDateTimeOffset( localInput, out DateTimeOffset fromLocalUtc ) );
            AssertExactOffset( localUtc, fromLocalUtc );
            Assert.True( SafeConvert.TryToDateTimeOffset<DateTime>( localInput, out DateTimeOffset fromLocalUtcGeneric ) );
            AssertExactOffset( localUtc, fromLocalUtcGeneric );
            Assert.True( SafeConvert.TryToDateTimeOffset<DateTime?>( (DateTime?)localInput, out DateTimeOffset fromLocalUtcNullable ) );
            AssertExactOffset( localUtc, fromLocalUtcNullable );

            TimeConvert.IsUseUtc = false;
            DateTimeOffset localExpected = new DateTimeOffset( localInput );
            Assert.True( SafeConvert.TryToDateTimeOffset( (object)localInput, out DateTimeOffset fromLocalObject ) );
            AssertExactOffset( localExpected, fromLocalObject );

            DateOnly dateOnly = new DateOnly( 2023, 1, 15 );
            DateTime wall = dateOnly.ToDateTime( TimeOnly.MinValue );
            TimeConvert.IsUseUtc = true;
            DateTimeOffset dateUtc = new DateTimeOffset( wall ).ToUniversalTime();
            Assert.True( SafeConvert.TryToDateTimeOffset( dateOnly, out DateTimeOffset fromDateUtc ) );
            AssertExactOffset( dateUtc, fromDateUtc );
            Assert.True( SafeConvert.TryToDateTimeOffset<DateOnly>( dateOnly, out DateTimeOffset fromDateUtcGeneric ) );
            AssertExactOffset( dateUtc, fromDateUtcGeneric );
            Assert.True( SafeConvert.TryToDateTimeOffset<DateOnly?>( (DateOnly?)dateOnly, out DateTimeOffset fromDateUtcNullable ) );
            AssertExactOffset( dateUtc, fromDateUtcNullable );
            Assert.True( SafeConvert.TryToDateTimeOffset( "2023-01-15", out DateTimeOffset fromDateStringUtc ) );
            AssertExactOffset( dateUtc, fromDateStringUtc );

            TimeConvert.IsUseUtc = false;
            DateTimeOffset dateLocal = new DateTimeOffset( wall );
            Assert.True( SafeConvert.TryToDateTimeOffset( (object)dateOnly, out DateTimeOffset fromDateLocal ) );
            AssertExactOffset( dateLocal, fromDateLocal );
            Assert.True( SafeConvert.TryToDateTimeOffset( "2023-01-15", out DateTimeOffset fromDateStringLocal ) );
            AssertExactOffset( dateLocal, fromDateStringLocal );
        }
        finally {
            TimeConvert.IsUseUtc = oldUseUtc;
            TimeConvert.UnspecifiedIsUtc = oldUnspecifiedIsUtc;
        }
    }

    #endregion

    #region 极值日期越界

    /// <summary>
    /// 测试尝试转换为 DateTimeOffset - 极值 DateTime 不抛异常,仅在本地时区换算越界时返回失败
    /// </summary>
    [Fact]
    public void TestTryToDateTimeOffset_ExtremeDateTime_DoesNotThrow() {
        bool oldUseUtc = TimeConvert.IsUseUtc;
        try {
            TimeConvert.IsUseUtc = false;
            AssertExtremeDateTime( DateTime.MinValue );
            AssertExtremeDateTime( DateTime.MaxValue );
            AssertExtremeDateTime( DateTime.SpecifyKind( DateTime.MinValue, DateTimeKind.Utc ) );
            AssertExtremeDateTime( DateTime.SpecifyKind( DateTime.MaxValue, DateTimeKind.Utc ) );
        }
        finally {
            TimeConvert.IsUseUtc = oldUseUtc;
        }
    }

    /// <summary>
    /// 测试尝试转换为 DateTimeOffset - 极值 DateOnly 不抛异常,仅在本地时区换算越界时返回失败
    /// </summary>
    [Fact]
    public void TestTryToDateTimeOffset_ExtremeDateOnly_DoesNotThrow() {
        bool oldUseUtc = TimeConvert.IsUseUtc;
        try {
            TimeConvert.IsUseUtc = false;
            AssertExtremeDateOnly( DateOnly.MinValue );
            AssertExtremeDateOnly( DateOnly.MaxValue );
        }
        finally {
            TimeConvert.IsUseUtc = oldUseUtc;
        }
    }

    /// <summary>
    /// 验证极值 DateTime 的装箱入口、泛型入口与 TryTo 入口
    /// </summary>
    private static void AssertExtremeDateTime( DateTime value ) {
        bool expected = CanRepresent( value );
        DateTimeOffset expectedOffset = expected ? new DateTimeOffset( value ).ToLocalTime() : default;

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
        DateTimeOffset expectedOffset = expected ? new DateTimeOffset( dateTime ).ToLocalTime() : default;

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
        bool oldUseUtc = TimeConvert.IsUseUtc;
        bool oldUnspecifiedIsUtc = TimeConvert.UnspecifiedIsUtc;
        try {
            DateTime input = new DateTime( 2024, 1, 2, 3, 4, 5, DateTimeKind.Unspecified );
            DateTimeOffset expectedUtc = new DateTimeOffset( input.Ticks, TimeSpan.Zero );
            TimeConvert.UnspecifiedIsUtc = true;
            TimeConvert.IsUseUtc = true;
            Assert.True( SafeConvert.TryToDateTimeOffset( input, out DateTimeOffset resultUtc ) );
            AssertExactOffset( expectedUtc, resultUtc );
            TimeConvert.IsUseUtc = false;
            Assert.True( SafeConvert.TryToDateTimeOffset( input, out DateTimeOffset resultLocal ) );
            AssertExactOffset( expectedUtc.ToLocalTime(), resultLocal );
        }
        finally {
            TimeConvert.IsUseUtc = oldUseUtc;
            TimeConvert.UnspecifiedIsUtc = oldUnspecifiedIsUtc;
        }
    }

    /// <summary>
    /// 测试转换为 DateTimeOffset - 全局开关作用于 DateOnly
    /// </summary>
    [Fact]
    public void TestTryToDateTimeOffset_GlobalUnspecifiedIsUtc_DateOnly() {
        bool oldUseUtc = TimeConvert.IsUseUtc;
        bool oldUnspecifiedIsUtc = TimeConvert.UnspecifiedIsUtc;
        try {
            DateOnly input = new DateOnly( 2024, 1, 2 );
            DateTimeOffset expectedUtc = new DateTimeOffset( input.ToDateTime( TimeOnly.MinValue ).Ticks, TimeSpan.Zero );
            TimeConvert.UnspecifiedIsUtc = true;
            TimeConvert.IsUseUtc = true;
            Assert.True( SafeConvert.TryToDateTimeOffset( input, out DateTimeOffset resultUtc ) );
            AssertExactOffset( expectedUtc, resultUtc );
            TimeConvert.IsUseUtc = false;
            Assert.True( SafeConvert.TryToDateTimeOffset( input, out DateTimeOffset resultLocal ) );
            AssertExactOffset( expectedUtc.ToLocalTime(), resultLocal );
        }
        finally {
            TimeConvert.IsUseUtc = oldUseUtc;
            TimeConvert.UnspecifiedIsUtc = oldUnspecifiedIsUtc;
        }
    }

    /// <summary>
    /// 测试转换为 DateTimeOffset - 默认仍按本地时间解释
    /// </summary>
    [Fact]
    public void TestTryToDateTimeOffset_DefaultsToLocal() {
        bool oldUseUtc = TimeConvert.IsUseUtc;
        bool oldUnspecifiedIsUtc = TimeConvert.UnspecifiedIsUtc;
        try {
            DateTime input = new DateTime( 2024, 1, 2, 3, 4, 5, DateTimeKind.Unspecified );
            TimeConvert.IsUseUtc = false;
            TimeConvert.UnspecifiedIsUtc = false;
            Assert.True( SafeConvert.TryToDateTimeOffset( input, out DateTimeOffset result ) );
            Assert.Equal( TimeZoneInfo.Local.GetUtcOffset( input ), result.Offset );
        }
        finally {
            TimeConvert.IsUseUtc = oldUseUtc;
            TimeConvert.UnspecifiedIsUtc = oldUnspecifiedIsUtc;
        }
    }

    /// <summary>
    /// 测试转换为 DateTimeOffset - 全局开关不影响已指定类型
    /// </summary>
    [Fact]
    public void TestTryToDateTimeOffset_GlobalUnspecifiedIsUtc_KeepsSpecifiedKind() {
        bool oldUseUtc = TimeConvert.IsUseUtc;
        bool oldUnspecifiedIsUtc = TimeConvert.UnspecifiedIsUtc;
        try {
            TimeConvert.UnspecifiedIsUtc = true;
            DateTime utcInput = new DateTime( 2024, 1, 2, 3, 4, 5, DateTimeKind.Utc );
            DateTime localInput = new DateTime( 2024, 1, 2, 3, 4, 5, DateTimeKind.Local );
            DateTimeOffset utcBase = new DateTimeOffset( utcInput );
            DateTimeOffset localBase = new DateTimeOffset( localInput );
            TimeConvert.IsUseUtc = true;
            Assert.True( SafeConvert.TryToDateTimeOffset( utcInput, out DateTimeOffset utcResultUtc ) );
            AssertExactOffset( utcBase, utcResultUtc );
            Assert.True( SafeConvert.TryToDateTimeOffset( localInput, out DateTimeOffset localResultUtc ) );
            AssertExactOffset( localBase.ToUniversalTime(), localResultUtc );
            TimeConvert.IsUseUtc = false;
            Assert.True( SafeConvert.TryToDateTimeOffset( utcInput, out DateTimeOffset utcResultLocal ) );
            AssertExactOffset( utcBase.ToLocalTime(), utcResultLocal );
            Assert.True( SafeConvert.TryToDateTimeOffset( localInput, out DateTimeOffset localResultLocal ) );
            AssertExactOffset( localBase, localResultLocal );
        }
        finally {
            TimeConvert.IsUseUtc = oldUseUtc;
            TimeConvert.UnspecifiedIsUtc = oldUnspecifiedIsUtc;
        }
    }

    #endregion
}
