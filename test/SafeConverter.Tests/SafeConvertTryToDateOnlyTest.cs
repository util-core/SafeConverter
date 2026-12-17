namespace SafeConverter;

/// <summary>
/// DateOnly 尝试转换测试
/// </summary>
[Collection( "TimeConvertGlobalSwitches" )]
public class SafeConvertTryToDateOnlyTest {

    #region 测试初始化

    /// <summary>
    /// 断言 DateTime 输入的各类入口均返回期望日期
    /// </summary>
    private static void AssertDateOnlyDateTimeEntries( DateTime input, DateOnly expected ) {
        Assert.True( SafeConvert.TryToDateOnly( (object)input, out DateOnly fromObject ) );
        Assert.Equal( expected, fromObject );
        Assert.True( SafeConvert.TryToDateOnly<DateTime>( input, out DateOnly fromGeneric ) );
        Assert.Equal( expected, fromGeneric );
        Assert.True( SafeConvert.TryToDateOnly<DateTime?>( (DateTime?)input, out DateOnly fromNullable ) );
        Assert.Equal( expected, fromNullable );
    }

    /// <summary>
    /// 断言 DateTimeOffset 输入的各类入口均返回期望日期
    /// </summary>
    private static void AssertDateOnlyOffsetEntries( DateTimeOffset input, DateOnly expected ) {
        Assert.True( SafeConvert.TryToDateOnly( (object)input, out DateOnly fromObject ) );
        Assert.Equal( expected, fromObject );
        Assert.True( SafeConvert.TryToDateOnly<DateTimeOffset>( input, out DateOnly fromGeneric ) );
        Assert.Equal( expected, fromGeneric );
        Assert.True( SafeConvert.TryToDateOnly<DateTimeOffset?>( (DateTimeOffset?)input, out DateOnly fromNullable ) );
        Assert.Equal( expected, fromNullable );
    }

    #endregion

    #region TryToDateOnly

    /// <summary>
    /// 测试尝试转换为 DateOnly - 字符串、泛型输入与装箱对象
    /// </summary>
    [Fact]
    public void TestTryToDateOnly_SuccessPaths() {
        SafeConvert.TryToDateOnly( "2023-01-01", out DateOnly expected );
        Assert.True( SafeConvert.TryToDateOnly( "2023-01-01", out DateOnly fromString ) );
        Assert.Equal( expected, fromString );
        Assert.True( SafeConvert.TryToDateOnly( expected, out DateOnly fromTyped ) );
        Assert.Equal( expected, fromTyped );
        Assert.True( SafeConvert.TryToDateOnly( (object)"2023-01-01", out DateOnly fromObject ) );
        Assert.Equal( expected, fromObject );
    }

    /// <summary>
    /// 测试尝试转换为 DateOnly - 失败返回 false 且结果为 default
    /// </summary>
    [Fact]
    public void TestTryToDateOnly_Failure() {
        Assert.False( SafeConvert.TryToDateOnly( string.Empty, out DateOnly emptyText ) );
        Assert.Equal( default( DateOnly ), emptyText );
        Assert.False( SafeConvert.TryToDateOnly( (object)null, out DateOnly nullObject ) );
        Assert.Equal( default( DateOnly ), nullObject );
    }

    /// <summary>
    /// 测试尝试转换为 DateOnly - 时间来源按全局开关归一化后取日期
    /// </summary>
    [Fact]
    public void TestTryToDateOnly_TimeSourcesFollowGlobalSwitch() {
        bool oldUseUtc = TimeConvert.IsUseUtc;
        bool oldUnspecifiedIsUtc = TimeConvert.UnspecifiedIsUtc;
        try {
            TimeConvert.UnspecifiedIsUtc = false;
            DateTimeOffset offset = new DateTimeOffset( 2023, 1, 16, 1, 0, 0, TimeSpan.FromHours( 8 ) );
            DateTime localInput = new DateTime( 2023, 1, 15, 23, 30, 0, DateTimeKind.Local );
            DateTime utcInput = new DateTime( 2023, 1, 15, 23, 30, 0, DateTimeKind.Utc );

            TimeConvert.IsUseUtc = true;
            AssertDateOnlyOffsetEntries( offset, new DateOnly( 2023, 1, 15 ) );
            AssertDateOnlyDateTimeEntries( localInput, DateOnly.FromDateTime( localInput.ToUniversalTime() ) );
            AssertDateOnlyDateTimeEntries( utcInput, new DateOnly( 2023, 1, 15 ) );

            TimeConvert.IsUseUtc = false;
            AssertDateOnlyOffsetEntries( offset, DateOnly.FromDateTime( offset.ToLocalTime().DateTime ) );
            AssertDateOnlyDateTimeEntries( utcInput, DateOnly.FromDateTime( utcInput.ToLocalTime() ) );

            DateTime unspecifiedInput = new DateTime( 2023, 1, 15, 23, 30, 0, DateTimeKind.Unspecified );
            TimeConvert.UnspecifiedIsUtc = true;
            TimeConvert.IsUseUtc = true;
            AssertDateOnlyDateTimeEntries( unspecifiedInput, DateOnly.FromDateTime( unspecifiedInput ) );
            TimeConvert.IsUseUtc = false;
            AssertDateOnlyDateTimeEntries( unspecifiedInput, DateOnly.FromDateTime( DateTime.SpecifyKind( unspecifiedInput, DateTimeKind.Utc ).ToLocalTime() ) );
        }
        finally {
            TimeConvert.IsUseUtc = oldUseUtc;
            TimeConvert.UnspecifiedIsUtc = oldUnspecifiedIsUtc;
        }
    }

    #endregion
}
