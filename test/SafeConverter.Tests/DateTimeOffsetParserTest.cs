using SafeConverter.Internal;

namespace SafeConverter;

/// <summary>
/// DateTimeOffset 文本解析测试
/// </summary>
[Collection( "TimeConvertGlobalSwitches" )]
public class DateTimeOffsetParserTest {

    #region 测试初始化

    /// <summary>
    /// 与解析器一致的补充日期模式
    /// </summary>
    private static readonly string[] DatePatterns = [
        "yyyyMMddHHmmss",
        "yyyyMMdd",
    ];

    /// <summary>
    /// 快路径与回退路径的差分用例
    /// </summary>
    private static readonly string[] DifferentialCases = [
        "2023-01-15 12:34:56",
        "2023-01-15T12:34:56",
        "2023-01-15t12:34:56",
        "2023/01/15 12:34:56",
        "2023-01-15T12:34:56+08:00",
        "2023-01-15T12:34:56-05:00",
        "2023-01-15T12:34:56Z",
        "2023-01-15T12:34:56z",
        "2023-01-15T12:34:56+14:00",
        "2023-01-15T12:34:56-14:00",
        "2023-01-15 12:34:56Z",
        "2023-01-15",
        "20230115",
        "20230115123456",
        "2023-01-15T12:34:56.123+08:00",
        "2023-01-15T12:34:56+0800",
        "2023-01-15T12:34",
        "2023-01-15 12:34:56 +08:00",
        "9999-12-31 23:59:59",
        "0001-01-01T00:00:00+08:00",
        "9999-12-31T23:59:59-05:00",
        "2023-99-99",
        "2023-02-30 12:34:56",
        "2023-01-15 24:00:00",
        "2023-01-15 12:60:00",
        "2023-01-15 12:34:60",
        "20230115123460",
        "2023-01-15T12:34:56+15:00",
        "2023-01-15T12:34:56+14:01",
        "2023-01-15T12:34:56+08:60",
        "00010101",
        "00010101123456",
        "99991231235959",
        // 常见 DST 边界日期,是否触发歧义取决于本地时区
        "2023-10-29 02:30:00",
        "2023-03-26 02:30:00",
        "1698314400",
        "1698314400000",
        "garbage",
        "",
        // 小写 t 与显式偏移组合、无冒号短偏移回退形状
        "2023-01-15t12:34:56+08:00",
        "2023-01-15T12:34:56+08",
        // 超过字节入口栈阈值的脏数据
        new string( 'z', 300 ),
    ];

    /// <summary>
    /// 按绝对时刻语义计算参考结果:时间戳分支从 UTC 瞬间构造,通用解析与 Normalize 依次执行
    /// </summary>
    private static bool TryParseReference( string text, out DateTimeOffset expected ) {
        if ( long.TryParse( text, NumberStyles.None, CultureInfo.InvariantCulture, out long timestamp )
            && TimestampHelper.TryConvert( timestamp, out _, out long utcTicks ) ) {
            expected = TimeConvert.Normalize( new DateTimeOffset( utcTicks, TimeSpan.Zero ) );
            return true;
        }
        if ( DateTimeOffset.TryParse( text.AsSpan(), CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out DateTimeOffset value )
            || DateTimeOffset.TryParseExact( text.AsSpan(), DatePatterns, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out value ) ) {
            expected = TimeConvert.Normalize( value );
            return true;
        }
        expected = default;
        return false;
    }

    /// <summary>
    /// 断言字符与 UTF-8 入口均与旧实现语义一致,失败时输出默认值
    /// </summary>
    private static void AssertMatchesReference( string text, string referenceText = null ) {
        byte[] utf8 = Encoding.UTF8.GetBytes( text );
        bool expectedOk = TryParseReference( referenceText ?? text, out DateTimeOffset expected );
        bool charOk = CharSpanParser.TryParse<DateTimeOffset>( text.AsSpan(), out DateTimeOffset charValue );
        bool byteOk = ByteSpanParser.TryParse<DateTimeOffset>( utf8, out DateTimeOffset byteValue );
        Assert.True( expectedOk == charOk, $"Char 结果不一致: '{text}'" );
        Assert.True( expectedOk == byteOk, $"Byte 结果不一致: '{text}'" );
        if ( expectedOk == false ) {
            Assert.Equal( default( DateTimeOffset ), charValue );
            Assert.Equal( default( DateTimeOffset ), byteValue );
            return;
        }
        Assert.True( expected.EqualsExact( charValue ), $"Char 值不一致: '{text}', 期望 {expected:O}, 实际 {charValue:O}" );
        Assert.True( expected.EqualsExact( byteValue ), $"Byte 值不一致: '{text}', 期望 {expected:O}, 实际 {byteValue:O}" );
    }

    /// <summary>
    /// 断言字符与 UTF-8 入口均解析为期望值
    /// </summary>
    private static void AssertBothParsers( string text, DateTimeOffset expected ) {
        Assert.True( CharSpanParser.TryParse<DateTimeOffset>( text.AsSpan(), out DateTimeOffset charValue ) );
        Assert.True( expected.EqualsExact( charValue ), $"Char 值不一致: '{text}', 期望 {expected:O}, 实际 {charValue:O}" );
        Assert.True( ByteSpanParser.TryParse<DateTimeOffset>( Encoding.UTF8.GetBytes( text ), out DateTimeOffset byteValue ) );
        Assert.True( expected.EqualsExact( byteValue ), $"Byte 值不一致: '{text}', 期望 {expected:O}, 实际 {byteValue:O}" );
    }

    /// <summary>
    /// 按 UTC 墙上时间语义计算归一化期望值
    /// </summary>
    private static DateTimeOffset BuildUtcWallExpected( DateTime wall, bool useUtc ) {
        if( useUtc )
            return new DateTimeOffset( wall.Ticks, TimeSpan.Zero );
        TimeSpan localOffset = TimeZoneInfo.Local.GetUtcOffset( new DateTime( wall.Ticks, DateTimeKind.Utc ) );
        return new DateTimeOffset( wall.Ticks + localOffset.Ticks, localOffset );
    }

    #endregion

    #region TryParse

    /// <summary>
    /// 测试常见格式、回退格式与非法输入在默认本地模式下与旧实现一致
    /// </summary>
    [Fact]
    public void TestTryParse_Differential_LocalMode() {
        foreach ( string text in DifferentialCases )
            AssertMatchesReference( text );
    }

    /// <summary>
    /// 测试 UTC 与本地两种归一化模式均与旧实现一致
    /// </summary>
    [Fact]
    public void TestTryParse_Differential_BothNormalizationModes() {
        bool oldUseUtc = TimeConvert.IsUseUtc;
        try {
            foreach ( bool useUtc in new[] { false, true } ) {
                TimeConvert.IsUseUtc = useUtc;
                foreach ( string text in DifferentialCases )
                    AssertMatchesReference( text );
            }
        }
        finally {
            TimeConvert.IsUseUtc = oldUseUtc;
        }
    }

    /// <summary>
    /// 测试前后空白与引号清洗后与参考语义一致
    /// </summary>
    [Fact]
    public void TestTryParse_WhitespaceAndQuotes() {
        string[] cases = [
            " 2023-01-15 12:34:56 ",
            "\t2023-01-15T12:34:56Z\n",
            "\"2023-01-15T12:34:56+08:00\"",
            "'20230115123456'",
            "2023-01-15 ",
            " 1698314400 ",
        ];
        foreach ( string text in cases ) {
            string cleaned = SpanCleaner.Clean( text.AsSpan() ).ToString();
            AssertMatchesReference( text, cleaned );
        }
    }

    /// <summary>
    /// 测试清洗开关对引号与空白包裹的语义边界
    /// </summary>
    [Fact]
    public void TestTryParse_IsCleanSemantics() {
        string quoted = "\"2023-01-15T12:34:56+08:00\"";
        Assert.True( CharSpanParser.TryParse<DateTimeOffset>( quoted.AsSpan(), true, out DateTimeOffset charCleaned ) );
        Assert.False( CharSpanParser.TryParse<DateTimeOffset>( quoted.AsSpan(), false, out DateTimeOffset charUncleaned ) );
        Assert.Equal( default( DateTimeOffset ), charUncleaned );
        Assert.True( ByteSpanParser.TryParse<DateTimeOffset>( Encoding.UTF8.GetBytes( quoted ), true, out DateTimeOffset byteCleaned ) );
        Assert.False( ByteSpanParser.TryParse<DateTimeOffset>( Encoding.UTF8.GetBytes( quoted ), false, out DateTimeOffset byteUncleaned ) );
        Assert.Equal( default( DateTimeOffset ), byteUncleaned );
        Assert.True( charCleaned.EqualsExact( byteCleaned ) );

        // 首尾空白由 BCL 回退的 AllowWhiteSpaces 接受,与清洗开关无关
        string padded = " 2023-01-15T12:34:56+08:00 ";
        Assert.True( CharSpanParser.TryParse<DateTimeOffset>( padded.AsSpan(), true, out DateTimeOffset charPaddedCleaned ) );
        Assert.True( CharSpanParser.TryParse<DateTimeOffset>( padded.AsSpan(), false, out DateTimeOffset charPaddedUncleaned ) );
        Assert.True( charPaddedCleaned.EqualsExact( charPaddedUncleaned ) );
        Assert.True( ByteSpanParser.TryParse<DateTimeOffset>( Encoding.UTF8.GetBytes( padded ), true, out DateTimeOffset bytePaddedCleaned ) );
        Assert.True( ByteSpanParser.TryParse<DateTimeOffset>( Encoding.UTF8.GetBytes( padded ), false, out DateTimeOffset bytePaddedUncleaned ) );
        Assert.True( bytePaddedCleaned.EqualsExact( bytePaddedUncleaned ) );
    }

    /// <summary>
    /// 测试超过字节栈阈值的脏数据与空白包裹合法文本
    /// </summary>
    [Fact]
    public void TestTryParse_LongInputBoundary() {
        string oversized = new string( 'z', 300 );
        Assert.False( CharSpanParser.TryParse<DateTimeOffset>( oversized.AsSpan(), out DateTimeOffset charInvalid ) );
        Assert.Equal( default( DateTimeOffset ), charInvalid );
        Assert.False( ByteSpanParser.TryParse<DateTimeOffset>( Encoding.UTF8.GetBytes( oversized ), out DateTimeOffset byteInvalid ) );
        Assert.Equal( default( DateTimeOffset ), byteInvalid );

        string padded = new string( ' ', 300 ) + "2023-01-15T12:34:56+08:00" + new string( ' ', 20 );
        Assert.True( CharSpanParser.TryParse<DateTimeOffset>( padded.AsSpan(), out DateTimeOffset charPadded ) );
        Assert.True( ByteSpanParser.TryParse<DateTimeOffset>( Encoding.UTF8.GetBytes( padded ), out DateTimeOffset bytePadded ) );
        Assert.True( charPadded.EqualsExact( bytePadded ) );
    }

    /// <summary>
    /// 测试无偏移文本与 DateTime 解析的绝对时刻一致
    /// </summary>
    [Fact]
    public void TestTryParse_Unspecified_MatchesDateTimePath() {
        const string text = "2024-01-02 03:04:05";
        byte[] utf8 = Encoding.UTF8.GetBytes( text );
        bool oldUseUtc = TimeConvert.IsUseUtc;
        try {
            foreach ( bool useUtc in new[] { false, true } ) {
                TimeConvert.IsUseUtc = useUtc;
                Assert.True( CharSpanParser.TryParse<DateTime>( text.AsSpan(), out DateTime charDate ) );
                Assert.True( CharSpanParser.TryParse<DateTimeOffset>( text.AsSpan(), out DateTimeOffset charOffset ) );
                Assert.Equal( new DateTimeOffset( charDate ), charOffset );
                Assert.True( ByteSpanParser.TryParse<DateTime>( utf8, out DateTime byteDate ) );
                Assert.True( ByteSpanParser.TryParse<DateTimeOffset>( utf8, out DateTimeOffset byteOffset ) );
                Assert.Equal( new DateTimeOffset( byteDate ), byteOffset );
            }
        }
        finally {
            TimeConvert.IsUseUtc = oldUseUtc;
        }
    }

    /// <summary>
    /// 测试 Unix 时间戳路径与 DateTime 解析保持一致
    /// </summary>
    [Fact]
    public void TestTryParse_Timestamp_MatchesDateTimePath() {
        foreach ( string text in new[] { "1698314400", "1698314400000" } ) {
            Assert.True( CharSpanParser.TryParse<DateTime>( text.AsSpan(), out DateTime charDate ) );
            Assert.True( CharSpanParser.TryParse<DateTimeOffset>( text.AsSpan(), out DateTimeOffset charOffset ) );
            Assert.Equal( new DateTimeOffset( charDate ), charOffset );

            Assert.True( ByteSpanParser.TryParse<DateTime>( Encoding.UTF8.GetBytes( text ), out DateTime byteDate ) );
            Assert.True( ByteSpanParser.TryParse<DateTimeOffset>( Encoding.UTF8.GetBytes( text ), out DateTimeOffset byteOffset ) );
            Assert.Equal( new DateTimeOffset( byteDate ), byteOffset );
        }
    }

    /// <summary>
    /// 测试可空目标类型
    /// </summary>
    [Fact]
    public void TestTryParse_Nullable() {
        Assert.True( CharSpanParser.TryParse<DateTimeOffset?>( "2023-01-15T12:34:56+08:00".AsSpan(), out DateTimeOffset? charValue ) );
        Assert.NotNull( charValue );
        Assert.True( ByteSpanParser.TryParse<DateTimeOffset?>( "2023-01-15T12:34:56+08:00"u8, out DateTimeOffset? byteValue ) );
        Assert.NotNull( byteValue );
        Assert.True( charValue.Value.EqualsExact( byteValue.Value ) );
    }

    /// <summary>
    /// 测试快路径与回退路径不产生托管分配
    /// </summary>
    [Fact]
    public void TestTryParse_NoAllocation() {
        string[] cases = [
            "2023-01-15 12:34:56",
            "2023-01-15T12:34:56+08:00",
            "2023-01-15T12:34:56Z",
            "20230115123456",
            "20230115",
            "2023-01-15",
            "1698314400",
            "2023-99-99",
            "2023-01-15T12:34:56.123+08:00",
        ];
        foreach ( string text in cases ) {
            byte[] utf8 = Encoding.UTF8.GetBytes( text );
            for ( int i = 0; i < 2_000; i++ ) {
                CharSpanParser.TryParse<DateTimeOffset>( text.AsSpan(), out _ );
                ByteSpanParser.TryParse<DateTimeOffset>( utf8, out _ );
            }
            long before = GC.GetAllocatedBytesForCurrentThread();
            for ( int i = 0; i < 1_000; i++ ) {
                CharSpanParser.TryParse<DateTimeOffset>( text.AsSpan(), out _ );
                ByteSpanParser.TryParse<DateTimeOffset>( utf8, out _ );
            }
            long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            Assert.True( allocated == 0, $"'{text}' 分配 {allocated} B" );
        }
    }

    /// <summary>
    /// 测试回退路径小数秒无时区文本遵循 UnspecifiedIsUtc
    /// </summary>
    [Fact]
    public void TestTryParse_FallbackNoZone_FractionalFollowsUnspecifiedIsUtc() {
        const string fractional = "2024-01-02T03:04:05.123";
        const string fastPath = "2024-01-02T03:04:05";
        bool oldUseUtc = TimeConvert.IsUseUtc;
        bool oldUnspecifiedIsUtc = TimeConvert.UnspecifiedIsUtc;
        try {
            DateTime wall = new DateTime( 2024, 1, 2, 3, 4, 5, 123 );
            DateTime fastWall = new DateTime( 2024, 1, 2, 3, 4, 5 );
            TimeConvert.UnspecifiedIsUtc = true;
            foreach( bool useUtc in new[] { false, true } ) {
                TimeConvert.IsUseUtc = useUtc;
                DateTimeOffset expected = BuildUtcWallExpected( wall, useUtc );
                AssertBothParsers( fractional, expected );
                AssertBothParsers( fastPath, BuildUtcWallExpected( fastWall, useUtc ) );
            }

            TimeConvert.UnspecifiedIsUtc = false;
            TimeSpan localOffset = TimeZoneInfo.Local.GetUtcOffset( wall );
            TimeConvert.IsUseUtc = false;
            AssertBothParsers( fractional, new DateTimeOffset( wall.Ticks, localOffset ) );
            TimeConvert.IsUseUtc = true;
            AssertBothParsers( fractional, new DateTimeOffset( wall.Ticks - localOffset.Ticks, TimeSpan.Zero ) );
        }
        finally {
            TimeConvert.IsUseUtc = oldUseUtc;
            TimeConvert.UnspecifiedIsUtc = oldUnspecifiedIsUtc;
        }
    }

    /// <summary>
    /// 测试回退路径非 ISO 无时区文本遵循 UnspecifiedIsUtc
    /// </summary>
    [Fact]
    public void TestTryParse_FallbackNoZone_NonIsoFollowsUnspecifiedIsUtc() {
        const string text = "01/05/2023 01:02:03";
        bool oldUseUtc = TimeConvert.IsUseUtc;
        bool oldUnspecifiedIsUtc = TimeConvert.UnspecifiedIsUtc;
        try {
            DateTime wall = new DateTime( 2023, 1, 5, 1, 2, 3 );
            TimeConvert.UnspecifiedIsUtc = true;
            TimeConvert.IsUseUtc = true;
            AssertBothParsers( text, new DateTimeOffset( wall.Ticks, TimeSpan.Zero ) );
            TimeConvert.IsUseUtc = false;
            TimeSpan localOffset = TimeZoneInfo.Local.GetUtcOffset( new DateTime( wall.Ticks, DateTimeKind.Utc ) );
            AssertBothParsers( text, new DateTimeOffset( wall.Ticks + localOffset.Ticks, localOffset ) );
        }
        finally {
            TimeConvert.IsUseUtc = oldUseUtc;
            TimeConvert.UnspecifiedIsUtc = oldUnspecifiedIsUtc;
        }
    }

    /// <summary>
    /// 测试回退路径显式偏移文本不受 UnspecifiedIsUtc 影响
    /// </summary>
    [Fact]
    public void TestTryParse_FallbackExplicitOffset_IgnoresUnspecifiedIsUtc() {
        bool oldUseUtc = TimeConvert.IsUseUtc;
        bool oldUnspecifiedIsUtc = TimeConvert.UnspecifiedIsUtc;
        try {
            DateTimeOffset offsetUtc = new DateTimeOffset( 2023, 1, 15, 4, 34, 56, 123, TimeSpan.Zero );
            DateTimeOffset zuluUtc = new DateTimeOffset( 2023, 1, 15, 12, 34, 56, 123, TimeSpan.Zero );
            foreach( bool unspecifiedIsUtc in new[] { false, true } ) {
                TimeConvert.UnspecifiedIsUtc = unspecifiedIsUtc;
                foreach( bool useUtc in new[] { false, true } ) {
                    TimeConvert.IsUseUtc = useUtc;
                    AssertBothParsers( "2023-01-15T12:34:56.123+08:00", useUtc ? offsetUtc : offsetUtc.ToLocalTime() );
                    AssertBothParsers( "2023-01-15T12:34:56.123Z", useUtc ? zuluUtc : zuluUtc.ToLocalTime() );
                }
            }
        }
        finally {
            TimeConvert.IsUseUtc = oldUseUtc;
            TimeConvert.UnspecifiedIsUtc = oldUnspecifiedIsUtc;
        }
    }

    #endregion

    #region TryParseDateTimeOffset

    /// <summary>
    /// 测试强类型 DateTimeOffset 直接入口
    /// </summary>
    [Fact]
    public void TestTryParseDateTimeOffset_Direct() {
        Assert.True( ByteSpanParser.TryParseDateTimeOffset( "2023-01-15T12:34:56+08:00"u8, out DateTimeOffset result ) );
        Assert.Equal( 2023, result.Year );
        Assert.False( ByteSpanParser.TryParseDateTimeOffset( "bad"u8, out DateTimeOffset invalid ) );
        Assert.Equal( default, invalid );
    }

    #endregion
}
