namespace SafeConverter;

/// <summary>
/// DateTime 尝试转换测试
/// </summary>
[Collection( "TimeConvertGlobalSwitches" )]
public class SafeConvertTryToDateTimeTest {

    #region 测试初始化

    /// <summary>
    /// 断言 DateTime 输入的各类入口均返回期望结果
    /// </summary>
    private static void AssertDateTimeEntries( DateTime input, DateTime expected ) {
        Assert.True( SafeConvert.TryToDateTime( (object)input, out DateTime fromObject ) );
        Assert.Equal( expected.Kind, fromObject.Kind );
        Assert.Equal( expected.Ticks, fromObject.Ticks );
        Assert.True( SafeConvert.TryToDateTime<DateTime>( input, out DateTime fromGeneric ) );
        Assert.Equal( expected.Kind, fromGeneric.Kind );
        Assert.Equal( expected.Ticks, fromGeneric.Ticks );
        Assert.True( SafeConvert.TryToDateTime<DateTime?>( (DateTime?)input, out DateTime fromNullable ) );
        Assert.Equal( expected.Kind, fromNullable.Kind );
        Assert.Equal( expected.Ticks, fromNullable.Ticks );
    }

    #endregion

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

    /// <summary>
    /// 测试尝试转换为 DateTime - DateTimeOffset 输入按全局开关归一化
    /// </summary>
    [Fact]
    public void TestTryToDateTime_DateTimeOffset_NormalizesByGlobalSwitch() {
        bool oldUseUtc = TimeConvert.IsUseUtc;
        try {
            DateTimeOffset input = new DateTimeOffset( 2023, 1, 15, 12, 34, 56, TimeSpan.FromHours( 8 ) );
            DateTime expectedUtc = new DateTime( 2023, 1, 15, 4, 34, 56, DateTimeKind.Utc );
            DateTime expectedLocal = input.LocalDateTime;

            TimeConvert.IsUseUtc = true;
            Assert.True( SafeConvert.TryToDateTime( input, out DateTime fromUtcObject ) );
            Assert.Equal( DateTimeKind.Utc, fromUtcObject.Kind );
            Assert.Equal( expectedUtc, fromUtcObject );
            Assert.True( SafeConvert.TryToDateTime<DateTimeOffset>( input, out DateTime fromUtcGeneric ) );
            Assert.Equal( DateTimeKind.Utc, fromUtcGeneric.Kind );
            Assert.Equal( expectedUtc, fromUtcGeneric );
            Assert.True( SafeConvert.TryToDateTime<DateTimeOffset?>( (DateTimeOffset?)input, out DateTime fromUtcNullable ) );
            Assert.Equal( DateTimeKind.Utc, fromUtcNullable.Kind );
            Assert.Equal( expectedUtc, fromUtcNullable );
            Assert.True( SafeConvert.TryToDateTime( "2023-01-15T12:34:56+08:00", out DateTime fromUtcString ) );
            Assert.Equal( DateTimeKind.Utc, fromUtcString.Kind );
            Assert.Equal( expectedUtc, fromUtcString );

            TimeConvert.IsUseUtc = false;
            Assert.True( SafeConvert.TryToDateTime( input, out DateTime fromLocalObject ) );
            Assert.Equal( DateTimeKind.Local, fromLocalObject.Kind );
            Assert.Equal( expectedLocal, fromLocalObject );
            Assert.True( SafeConvert.TryToDateTime<DateTimeOffset>( input, out DateTime fromLocalGeneric ) );
            Assert.Equal( DateTimeKind.Local, fromLocalGeneric.Kind );
            Assert.Equal( expectedLocal, fromLocalGeneric );
            Assert.True( SafeConvert.TryToDateTime<DateTimeOffset?>( (DateTimeOffset?)input, out DateTime fromLocalNullable ) );
            Assert.Equal( DateTimeKind.Local, fromLocalNullable.Kind );
            Assert.Equal( expectedLocal, fromLocalNullable );
            Assert.True( SafeConvert.TryToDateTime( "2023-01-15T12:34:56+08:00", out DateTime fromLocalString ) );
            Assert.Equal( DateTimeKind.Local, fromLocalString.Kind );
            Assert.Equal( expectedLocal, fromLocalString );
        }
        finally {
            TimeConvert.IsUseUtc = oldUseUtc;
        }
    }

    /// <summary>
    /// 测试尝试转换为 DateTime - DateOnly 输入与文本路径归一化一致
    /// </summary>
    [Fact]
    public void TestTryToDateTime_DateOnly_MatchesStringPath() {
        bool oldUseUtc = TimeConvert.IsUseUtc;
        bool oldUnspecifiedIsUtc = TimeConvert.UnspecifiedIsUtc;
        try {
            DateOnly input = new DateOnly( 2023, 1, 15 );
            foreach( bool useUtc in new[] { false, true } ) {
                foreach( bool unspecifiedIsUtc in new[] { false, true } ) {
                    TimeConvert.IsUseUtc = useUtc;
                    TimeConvert.UnspecifiedIsUtc = unspecifiedIsUtc;
                    Assert.True( SafeConvert.TryToDateTime( "2023-01-15", out DateTime fromString ) );
                    Assert.Equal( useUtc ? DateTimeKind.Utc : DateTimeKind.Local, fromString.Kind );
                    Assert.True( SafeConvert.TryToDateTime( (object)input, out DateTime fromObject ) );
                    Assert.Equal( fromString.Kind, fromObject.Kind );
                    Assert.Equal( fromString.Ticks, fromObject.Ticks );
                    Assert.True( SafeConvert.TryToDateTime<DateOnly>( input, out DateTime fromGeneric ) );
                    Assert.Equal( fromString.Kind, fromGeneric.Kind );
                    Assert.Equal( fromString.Ticks, fromGeneric.Ticks );
                    Assert.True( SafeConvert.TryToDateTime<DateOnly?>( (DateOnly?)input, out DateTime fromNullable ) );
                    Assert.Equal( fromString.Kind, fromNullable.Kind );
                    Assert.Equal( fromString.Ticks, fromNullable.Ticks );
                }
            }

            TimeConvert.IsUseUtc = true;
            TimeConvert.UnspecifiedIsUtc = false;
            Assert.True( SafeConvert.TryToDateTime( "0001-01-01", out DateTime minFromString ) );
            Assert.True( SafeConvert.TryToDateTime( (object)DateOnly.MinValue, out DateTime minFromObject ) );
            Assert.Equal( minFromString.Kind, minFromObject.Kind );
            Assert.Equal( minFromString.Ticks, minFromObject.Ticks );
        }
        finally {
            TimeConvert.IsUseUtc = oldUseUtc;
            TimeConvert.UnspecifiedIsUtc = oldUnspecifiedIsUtc;
        }
    }

    /// <summary>
    /// 测试尝试转换为 DateTime - DateTime 输入按全局开关归一化
    /// </summary>
    [Fact]
    public void TestTryToDateTime_DateTime_NormalizesByGlobalSwitch() {
        bool oldUseUtc = TimeConvert.IsUseUtc;
        bool oldUnspecifiedIsUtc = TimeConvert.UnspecifiedIsUtc;
        try {
            TimeConvert.UnspecifiedIsUtc = false;
            DateTime localInput = new DateTime( 2023, 1, 15, 12, 34, 56, DateTimeKind.Local );
            DateTime utcInput = new DateTime( 2023, 1, 15, 4, 34, 56, DateTimeKind.Utc );
            TimeConvert.IsUseUtc = true;
            AssertDateTimeEntries( localInput, localInput.ToUniversalTime() );
            AssertDateTimeEntries( utcInput, utcInput );
            TimeConvert.IsUseUtc = false;
            AssertDateTimeEntries( localInput, localInput );
            AssertDateTimeEntries( utcInput, utcInput.ToLocalTime() );

            DateTime unspecifiedInput = new DateTime( 2023, 1, 15, 12, 34, 56, DateTimeKind.Unspecified );
            TimeConvert.UnspecifiedIsUtc = true;
            TimeConvert.IsUseUtc = true;
            AssertDateTimeEntries( unspecifiedInput, DateTime.SpecifyKind( unspecifiedInput, DateTimeKind.Utc ) );
            TimeConvert.IsUseUtc = false;
            AssertDateTimeEntries( unspecifiedInput, DateTime.SpecifyKind( unspecifiedInput, DateTimeKind.Utc ).ToLocalTime() );
        }
        finally {
            TimeConvert.IsUseUtc = oldUseUtc;
            TimeConvert.UnspecifiedIsUtc = oldUnspecifiedIsUtc;
        }
    }

    /// <summary>
    /// 测试尝试转换为 DateTime - 字节数组输入按全局开关归一化
    /// </summary>
    [Fact]
    public void TestTryToDateTime_Bytes_NormalizesByGlobalSwitch() {
        bool oldUseUtc = TimeConvert.IsUseUtc;
        bool oldUnspecifiedIsUtc = TimeConvert.UnspecifiedIsUtc;
        try {
            TimeConvert.UnspecifiedIsUtc = false;
            DateTime raw = new DateTime( 2024, 1, 2, 3, 4, 5 );
            byte[] bytes = BufferConvert.ToBytes( raw.Ticks );
            TimeConvert.IsUseUtc = true;
            Assert.True( SafeConvert.TryToDateTime( (object)bytes, out DateTime fromUtcObject ) );
            Assert.Equal( DateTimeKind.Utc, fromUtcObject.Kind );
            Assert.Equal( raw.Ticks, fromUtcObject.Ticks );
            Assert.True( SafeConvert.TryToDateTime( bytes, out DateTime fromUtcGeneric ) );
            Assert.Equal( DateTimeKind.Utc, fromUtcGeneric.Kind );
            Assert.Equal( raw.Ticks, fromUtcGeneric.Ticks );
            TimeConvert.IsUseUtc = false;
            Assert.True( SafeConvert.TryToDateTime( (object)bytes, out DateTime fromLocalObject ) );
            Assert.Equal( DateTimeKind.Local, fromLocalObject.Kind );
            Assert.Equal( raw.Ticks, fromLocalObject.Ticks );
        }
        finally {
            TimeConvert.IsUseUtc = oldUseUtc;
            TimeConvert.UnspecifiedIsUtc = oldUnspecifiedIsUtc;
        }
    }

    #endregion
}
