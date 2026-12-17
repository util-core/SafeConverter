namespace SafeConverter;

/// <summary>
/// TimeOnly 尝试转换测试
/// </summary>
[Collection( "TimeConvertGlobalSwitches" )]
public class SafeConvertTryToTimeOnlyTest {

    #region 测试初始化

    /// <summary>
    /// 断言 DateTime 输入的各类入口均返回期望时间
    /// </summary>
    private static void AssertTimeOnlyDateTimeEntries( DateTime input, TimeOnly expected ) {
        Assert.True( SafeConvert.TryToTimeOnly( (object)input, out TimeOnly fromObject ) );
        Assert.Equal( expected, fromObject );
        Assert.True( SafeConvert.TryToTimeOnly<DateTime>( input, out TimeOnly fromGeneric ) );
        Assert.Equal( expected, fromGeneric );
        Assert.True( SafeConvert.TryToTimeOnly<DateTime?>( (DateTime?)input, out TimeOnly fromNullable ) );
        Assert.Equal( expected, fromNullable );
    }

    /// <summary>
    /// 断言 DateTimeOffset 输入的各类入口均返回期望时间
    /// </summary>
    private static void AssertTimeOnlyOffsetEntries( DateTimeOffset input, TimeOnly expected ) {
        Assert.True( SafeConvert.TryToTimeOnly( (object)input, out TimeOnly fromObject ) );
        Assert.Equal( expected, fromObject );
        Assert.True( SafeConvert.TryToTimeOnly<DateTimeOffset>( input, out TimeOnly fromGeneric ) );
        Assert.Equal( expected, fromGeneric );
        Assert.True( SafeConvert.TryToTimeOnly<DateTimeOffset?>( (DateTimeOffset?)input, out TimeOnly fromNullable ) );
        Assert.Equal( expected, fromNullable );
    }

    #endregion

    #region TryToTimeOnly

    /// <summary>
    /// 测试尝试转换为 TimeOnly - 字符串、泛型输入与装箱对象
    /// </summary>
    [Fact]
    public void TestTryToTimeOnly_SuccessPaths() {
        SafeConvert.TryToTimeOnly( "12:30", out TimeOnly expected );
        Assert.True( SafeConvert.TryToTimeOnly( "12:30", out TimeOnly fromString ) );
        Assert.Equal( expected, fromString );
        Assert.True( SafeConvert.TryToTimeOnly( expected, out TimeOnly fromTyped ) );
        Assert.Equal( expected, fromTyped );
        Assert.True( SafeConvert.TryToTimeOnly( (object)"12:30", out TimeOnly fromObject ) );
        Assert.Equal( expected, fromObject );
    }

    /// <summary>
    /// 测试尝试转换为 TimeOnly - 失败返回 false 且结果为 default
    /// </summary>
    [Fact]
    public void TestTryToTimeOnly_Failure() {
        Assert.False( SafeConvert.TryToTimeOnly( string.Empty, out TimeOnly emptyText ) );
        Assert.Equal( default( TimeOnly ), emptyText );
        Assert.False( SafeConvert.TryToTimeOnly( (object)null, out TimeOnly nullObject ) );
        Assert.Equal( default( TimeOnly ), nullObject );
    }

    /// <summary>
    /// 测试尝试转换为 TimeOnly - 时间来源按全局开关归一化后取时间
    /// </summary>
    [Fact]
    public void TestTryToTimeOnly_TimeSourcesFollowGlobalSwitch() {
        bool oldUseUtc = TimeConvert.IsUseUtc;
        bool oldUnspecifiedIsUtc = TimeConvert.UnspecifiedIsUtc;
        try {
            TimeConvert.UnspecifiedIsUtc = false;
            DateTimeOffset offset = new DateTimeOffset( 2023, 1, 16, 1, 0, 0, TimeSpan.FromHours( 8 ) );
            DateTime localInput = new DateTime( 2023, 1, 15, 23, 30, 0, DateTimeKind.Local );
            DateTime utcInput = new DateTime( 2023, 1, 15, 23, 30, 0, DateTimeKind.Utc );

            TimeConvert.IsUseUtc = true;
            AssertTimeOnlyOffsetEntries( offset, new TimeOnly( 17, 0 ) );
            AssertTimeOnlyDateTimeEntries( localInput, TimeOnly.FromDateTime( localInput.ToUniversalTime() ) );
            AssertTimeOnlyDateTimeEntries( utcInput, new TimeOnly( 23, 30 ) );

            TimeConvert.IsUseUtc = false;
            AssertTimeOnlyOffsetEntries( offset, TimeOnly.FromDateTime( offset.ToLocalTime().DateTime ) );
            AssertTimeOnlyDateTimeEntries( utcInput, TimeOnly.FromDateTime( utcInput.ToLocalTime() ) );

            DateTime unspecifiedInput = new DateTime( 2023, 1, 15, 23, 30, 0, DateTimeKind.Unspecified );
            TimeConvert.UnspecifiedIsUtc = true;
            TimeConvert.IsUseUtc = true;
            AssertTimeOnlyDateTimeEntries( unspecifiedInput, TimeOnly.FromDateTime( unspecifiedInput ) );
            TimeConvert.IsUseUtc = false;
            AssertTimeOnlyDateTimeEntries( unspecifiedInput, TimeOnly.FromDateTime( DateTime.SpecifyKind( unspecifiedInput, DateTimeKind.Utc ).ToLocalTime() ) );
        }
        finally {
            TimeConvert.IsUseUtc = oldUseUtc;
            TimeConvert.UnspecifiedIsUtc = oldUnspecifiedIsUtc;
        }
    }

    #endregion
}
