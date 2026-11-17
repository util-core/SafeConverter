namespace SafeConverter.Internal;

/// <summary>
/// 固定格式日期文本快速解析测试
/// </summary>
public class DateTextParserTest {

    #region 测试初始化

    /// <summary>
    /// 把文本转为 UTF-8 字节
    /// </summary>
    private static byte[] ToUtf8( string value ) {
        return Encoding.UTF8.GetBytes( value );
    }

    #endregion

    #region TryParseCompact

    /// <summary>
    /// 测试解析 8 位与 14 位紧凑日期
    /// </summary>
    [Fact]
    public void TestTryParseCompact_Valid() {
        Assert.True( DateTextParser.TryParseCompact( "20231231".AsSpan(), out DateTime result ) );
        Assert.Equal( new DateTime( 2023, 12, 31 ), result );
        Assert.Equal( DateTimeKind.Unspecified, result.Kind );
        Assert.True( DateTextParser.TryParseCompact( "20230115123456".AsSpan(), out result ) );
        Assert.Equal( new DateTime( 2023, 1, 15, 12, 34, 56 ), result );

        Assert.True( DateTextParser.TryParseCompact( ToUtf8( "20231231" ), out result ) );
        Assert.Equal( new DateTime( 2023, 12, 31 ), result );
        Assert.True( DateTextParser.TryParseCompact( ToUtf8( "20230115123456" ), out result ) );
        Assert.Equal( new DateTime( 2023, 1, 15, 12, 34, 56 ), result );
    }

    /// <summary>
    /// 测试非法紧凑日期交回通用解析
    /// </summary>
    [Fact]
    public void TestTryParseCompact_Invalid() {
        string[] cases = [ "", "2023123", "202312311", "2023123a", "00000000", "20230230", "20231301", "20230115123460", "20230115253456" ];
        foreach ( string text in cases ) {
            Assert.False( DateTextParser.TryParseCompact( text.AsSpan(), out _ ) );
            Assert.False( DateTextParser.TryParseCompact( ToUtf8( text ), out _ ) );
        }
    }

    #endregion

    #region TryParseIso

    /// <summary>
    /// 测试解析常见分隔符的 19 位日期时间
    /// </summary>
    [Fact]
    public void TestTryParseIso_Separators() {
        DateTime expected = new DateTime( 2023, 1, 15, 12, 34, 56 );
        string[] cases = [ "2023-01-15 12:34:56", "2023/01/15 12:34:56", "2023-01-15T12:34:56" ];
        foreach ( string text in cases ) {
            Assert.True( DateTextParser.TryParseIso( text.AsSpan(), out DateTime result ) );
            Assert.Equal( expected, result );
            Assert.Equal( DateTimeKind.Unspecified, result.Kind );
            Assert.True( DateTextParser.TryParseIso( ToUtf8( text ), out result ) );
            Assert.Equal( expected, result );
        }
    }

    /// <summary>
    /// 测试非法 19 位日期时间交回通用解析
    /// </summary>
    [Fact]
    public void TestTryParseIso_Invalid() {
        string[] cases = [ "", "2023-01-15", "2023-01-15 12:34:56Z", "2023-02-30 12:34:56", "2023-01-15 25:34:56", "2023-01-15 12:60:56", "2023-01-1a 12:34:56", "2023.01.15 12:34:56" ];
        foreach ( string text in cases ) {
            Assert.False( DateTextParser.TryParseIso( text.AsSpan(), out _ ) );
            Assert.False( DateTextParser.TryParseIso( ToUtf8( text ), out _ ) );
        }
    }

    /// <summary>
    /// 测试快速路径结果与通用日期解析一致
    /// </summary>
    [Fact]
    public void TestTryParseIso_MatchesBcl() {
        string[] cases = [ "2023-01-15 12:34:56", "2023-02-28 00:00:00", "2023-12-31 23:59:59" ];
        foreach ( string text in cases ) {
            Assert.True( DateTime.TryParse( text, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out DateTime bclResult ) );
            Assert.True( DateTextParser.TryParseIso( text.AsSpan(), out DateTime fastResult ) );
            Assert.Equal( bclResult.Ticks, fastResult.Ticks );
            Assert.Equal( bclResult.Kind, fastResult.Kind );
        }
    }

    #endregion

    #region TryParseIsoDate

    /// <summary>
    /// 测试解析 10 位日期文本并与通用解析一致
    /// </summary>
    [Fact]
    public void TestTryParseIsoDate_Valid() {
        string[] cases = [ "2023-01-15", "2023/01/15", "0001-01-01", "9999-12-31" ];
        foreach ( string text in cases ) {
            Assert.True( DateTextParser.TryParseIsoDate( text.AsSpan(), out DateTime result ), text );
            Assert.True( DateTime.TryParse( text, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out DateTime expected ), text );
            Assert.Equal( expected.Ticks, result.Ticks );
            Assert.Equal( DateTimeKind.Unspecified, result.Kind );

            Assert.True( DateTextParser.TryParseIsoDate( ToUtf8( text ), out DateTime utf8Result ), text );
            Assert.Equal( result.Ticks, utf8Result.Ticks );
        }
    }

    /// <summary>
    /// 测试非法 10 位日期文本交回通用解析
    /// </summary>
    [Fact]
    public void TestTryParseIsoDate_Invalid() {
        string[] cases = [ "", "2023-01-15 12:34:56", "2023-1-15", "2023-13-01", "2023-00-01", "2023-02-30", "2023-01-32", "01-02-2023", "2023.01.15", "2023-01-1a" ];
        foreach ( string text in cases ) {
            Assert.False( DateTextParser.TryParseIsoDate( text.AsSpan(), out _ ), text );
            Assert.False( DateTextParser.TryParseIsoDate( ToUtf8( text ), out _ ), text );
        }
    }

    /// <summary>
    /// 测试 ISO 日期/日期时间结构判定
    /// </summary>
    [Fact]
    public void TestIsoStructures() {
        Assert.True( DateTextParser.IsIsoDateStructure( "2023-99-99".AsSpan() ) );
        Assert.True( DateTextParser.IsIsoDateStructure( "2023/99/99".AsSpan() ) );
        Assert.False( DateTextParser.IsIsoDateStructure( "2023-99-99 ".AsSpan() ) );
        Assert.False( DateTextParser.IsIsoDateStructure( "2023-99-9a".AsSpan() ) );
        Assert.True( DateTextParser.IsIsoDateStructure( ToUtf8( "2023-99-99" ) ) );

        Assert.True( DateTextParser.IsIsoDateTimeStructure( "2023-99-99 99:99:99".AsSpan() ) );
        Assert.True( DateTextParser.IsIsoDateTimeStructure( "2023/99/99T99:99:99".AsSpan() ) );
        Assert.False( DateTextParser.IsIsoDateTimeStructure( "2023-99-99 99:99:9a".AsSpan() ) );
        Assert.True( DateTextParser.IsIsoDateTimeStructure( ToUtf8( "2023-99-99 99:99:99" ) ) );
    }

    #endregion

    #region TryParseIsoOffset

    /// <summary>
    /// 测试解析带偏移 ISO 文本 - Z/z 与正负偏移及小写 t 前缀
    /// </summary>
    [Fact]
    public void TestTryParseIsoOffset_Valid() {
        DateTime expected = new DateTime( 2023, 1, 15, 12, 34, 56 );
        ( string Text, TimeSpan Offset )[] cases = [
            ( "2023-01-15T12:34:56Z", TimeSpan.Zero ),
            ( "2023-01-15T12:34:56z", TimeSpan.Zero ),
            ( "2023-01-15t12:34:56+08:00", TimeSpan.FromHours( 8 ) ),
            ( "2023-01-15 12:34:56-05:30", TimeSpan.FromMinutes( -330 ) ),
            ( "2023/01/15T12:34:56+14:00", TimeSpan.FromHours( 14 ) ),
        ];
        foreach ( var item in cases ) {
            Assert.True( DateTextParser.TryParseIsoOffset( item.Text.AsSpan(), out DateTime result, out TimeSpan offset ), item.Text );
            Assert.Equal( expected.Ticks, result.Ticks );
            Assert.Equal( item.Offset, offset );
            Assert.True( DateTextParser.TryParseIsoOffset( ToUtf8( item.Text ), out DateTime utf8Result, out TimeSpan utf8Offset ), item.Text );
            Assert.Equal( expected.Ticks, utf8Result.Ticks );
            Assert.Equal( item.Offset, utf8Offset );
        }
    }

    /// <summary>
    /// 测试解析带偏移 ISO 文本 - 非法长度、分量与越界偏移
    /// </summary>
    [Fact]
    public void TestTryParseIsoOffset_Invalid() {
        string[] cases = [
            "",
            "2023-01-15T12:34:56",
            "2023-01-15T12:34:56+08",
            "2023-01-15T12:34:56+0800",
            "2023-01-15T12:34:56+15:00",
            "2023-01-15T12:34:56+14:01",
            "2023-01-15T12:34:56+08:60",
            "2023-99-99T12:34:56+08:00",
            "2023-01-15T12:34:56.123+08:00",
            "2023-01-15T12:34:56X",
        ];
        foreach ( string text in cases ) {
            Assert.False( DateTextParser.TryParseIsoOffset( text.AsSpan(), out _, out _ ), text );
            Assert.False( DateTextParser.TryParseIsoOffset( ToUtf8( text ), out _, out _ ), text );
        }
    }

    #endregion

    #region IsIsoOffsetStructure

    /// <summary>
    /// 测试带偏移 ISO 结构判定 - 不校验分量与偏移范围
    /// </summary>
    [Fact]
    public void TestIsIsoOffsetStructure() {
        Assert.True( DateTextParser.IsIsoOffsetStructure( "2023-99-99T99:99:99Z".AsSpan() ) );
        Assert.True( DateTextParser.IsIsoOffsetStructure( "2023-99-99 99:99:99+15:00".AsSpan() ) );
        Assert.True( DateTextParser.IsIsoOffsetStructure( ToUtf8( "2023-99-99t99:99:99+14:01" ) ) );
        Assert.False( DateTextParser.IsIsoOffsetStructure( "2023-01-15T12:34:56".AsSpan() ) );
        Assert.False( DateTextParser.IsIsoOffsetStructure( "2023-01-15T12:34:56+08:0a".AsSpan() ) );
        Assert.False( DateTextParser.IsIsoOffsetStructure( ToUtf8( "2023-01-15T12:34:56+0800" ) ) );
    }

    #endregion

    #region TryParseCompactDateOnly

    /// <summary>
    /// 测试解析紧凑日期为 DateOnly - 8/14 位取日期部分
    /// </summary>
    [Fact]
    public void TestTryParseCompactDateOnly_Valid() {
        DateOnly expected = new DateOnly( 2023, 1, 15 );
        Assert.True( DateTextParser.TryParseCompactDateOnly( "20230115".AsSpan(), out DateOnly result ) );
        Assert.Equal( expected, result );
        Assert.True( DateTextParser.TryParseCompactDateOnly( "20230115123456".AsSpan(), out result ) );
        Assert.Equal( expected, result );
        Assert.True( DateTextParser.TryParseCompactDateOnly( ToUtf8( "20230115" ), out DateOnly utf8Result ) );
        Assert.Equal( expected, utf8Result );
        Assert.True( DateTextParser.TryParseCompactDateOnly( ToUtf8( "20230115123456" ), out utf8Result ) );
        Assert.Equal( expected, utf8Result );
    }

    /// <summary>
    /// 测试解析紧凑日期为 DateOnly - 非法长度、分量与时间
    /// </summary>
    [Fact]
    public void TestTryParseCompactDateOnly_Invalid() {
        string[] cases = [
            "",
            "2023011",
            "2023011512345",
            "20230115123460",
            "20230115253456",
            "20230229",
            "20231301",
        ];
        foreach ( string text in cases ) {
            Assert.False( DateTextParser.TryParseCompactDateOnly( text.AsSpan(), out DateOnly result ), text );
            Assert.Equal( default( DateOnly ), result );
            Assert.False( DateTextParser.TryParseCompactDateOnly( ToUtf8( text ), out DateOnly utf8Result ), text );
            Assert.Equal( default( DateOnly ), utf8Result );
        }
    }

    #endregion

    #region TryParseIsoDateOnly

    /// <summary>
    /// 测试解析 10 位 ISO 日期为 DateOnly
    /// </summary>
    [Fact]
    public void TestTryParseIsoDateOnly_Valid() {
        DateOnly expected = new DateOnly( 2023, 1, 15 );
        Assert.True( DateTextParser.TryParseIsoDateOnly( "2023-01-15".AsSpan(), out DateOnly result ) );
        Assert.Equal( expected, result );
        Assert.True( DateTextParser.TryParseIsoDateOnly( "2023/01/15".AsSpan(), out result ) );
        Assert.Equal( expected, result );
        Assert.True( DateTextParser.TryParseIsoDateOnly( ToUtf8( "2023-01-15" ), out DateOnly utf8Result ) );
        Assert.Equal( expected, utf8Result );
        Assert.True( DateTextParser.TryParseIsoDateOnly( ToUtf8( "2023/01/15" ), out utf8Result ) );
        Assert.Equal( expected, utf8Result );
    }

    /// <summary>
    /// 测试解析 10 位 ISO 日期为 DateOnly - 非法长度与分量
    /// </summary>
    [Fact]
    public void TestTryParseIsoDateOnly_Invalid() {
        string[] cases = [
            "",
            "2023-1-5",
            "2023-99-99",
            "2023-02-30",
            "2023-01-15T12:34:56",
            "20230115",
        ];
        foreach ( string text in cases ) {
            Assert.False( DateTextParser.TryParseIsoDateOnly( text.AsSpan(), out DateOnly result ), text );
            Assert.Equal( default( DateOnly ), result );
            Assert.False( DateTextParser.TryParseIsoDateOnly( ToUtf8( text ), out DateOnly utf8Result ), text );
            Assert.Equal( default( DateOnly ), utf8Result );
        }
    }

    #endregion

    #region 差分与边界

    /// <summary>
    /// 测试 19 位日期时间分量上界
    /// </summary>
    [Fact]
    public void TestTryParseIso_UpperBounds() {
        Assert.True( DateTextParser.TryParseIso( "9999-12-31 23:59:59".AsSpan(), out DateTime upper ) );
        Assert.Equal( new DateTime( 9999, 12, 31, 23, 59, 59 ), upper );
        Assert.True( DateTextParser.TryParseIso( ToUtf8( "9999-12-31 23:59:59" ), out upper ) );
        Assert.Equal( new DateTime( 9999, 12, 31, 23, 59, 59 ), upper );

        string[] invalid = [ "0000-01-15 00:00:00", "2023-01-15 24:00:00", "2023-01-15 23:60:00", "2023-01-15 23:59:60" ];
        foreach ( string text in invalid ) {
            Assert.False( DateTextParser.TryParseIso( text.AsSpan(), out _ ), text );
            Assert.False( DateTextParser.TryParseIso( ToUtf8( text ), out _ ), text );
        }
    }

    /// <summary>
    /// 测试闰年二月与世纪年边界
    /// </summary>
    [Fact]
    public void TestTryParse_LeapYearBoundaries() {
        Assert.True( DateTextParser.TryParseCompact( "20240229".AsSpan(), out DateTime leap ) );
        Assert.Equal( new DateTime( 2024, 2, 29 ), leap );
        Assert.True( DateTextParser.TryParseIsoDate( "2024-02-29".AsSpan(), out DateTime isoLeap ) );
        Assert.Equal( new DateTime( 2024, 2, 29 ), isoLeap );
        Assert.True( DateTextParser.TryParseCompact( "20000229".AsSpan(), out DateTime centuryLeap ) );
        Assert.Equal( new DateTime( 2000, 2, 29 ), centuryLeap );
        Assert.True( DateTextParser.TryParseCompact( "20240229235959".AsSpan(), out DateTime leapTime ) );
        Assert.Equal( new DateTime( 2024, 2, 29, 23, 59, 59 ), leapTime );

        string[] validUtf8 = [ "20240229", "20000229", "20240229235959" ];
        foreach ( string text in validUtf8 ) {
            Assert.True( DateTextParser.TryParseCompact( ToUtf8( text ), out DateTime utf8 ), text );
            Assert.True( DateTextParser.TryParseCompact( text.AsSpan(), out DateTime chars ), text );
            Assert.Equal( chars.Ticks, utf8.Ticks );
        }
        string[] invalidCompact = [ "20230229", "21000229", "19000229", "20240230" ];
        foreach ( string text in invalidCompact ) {
            Assert.False( DateTextParser.TryParseCompact( text.AsSpan(), out _ ), text );
            Assert.False( DateTextParser.TryParseCompact( ToUtf8( text ), out _ ), text );
        }
        string[] invalidIsoDate = [ "2023-02-29", "2100-02-29", "1900-02-29", "2024-02-30" ];
        foreach ( string text in invalidIsoDate ) {
            Assert.False( DateTextParser.TryParseIsoDate( text.AsSpan(), out _ ), text );
            Assert.False( DateTextParser.TryParseIsoDate( ToUtf8( text ), out _ ), text );
        }
    }

    /// <summary>
    /// 测试随机合法日期在三种快路径与 BCL 之间位级一致
    /// </summary>
    [Fact]
    public void TestTryParse_RandomDatesMatchBcl() {
        var random = new Random( 20261117 );
        for ( int i = 0; i < 10_000; i++ ) {
            int year = random.Next( 1, 10000 );
            int month = random.Next( 1, 13 );
            int day = random.Next( 1, DateTime.DaysInMonth( year, month ) + 1 );
            int hour = random.Next( 0, 24 );
            int minute = random.Next( 0, 60 );
            int second = random.Next( 0, 60 );
            DateTime expected = new DateTime( year, month, day, hour, minute, second );
            string dateText = $"{year:0000}-{month:00}-{day:00}";
            string dateTimeText = $"{dateText} {hour:00}:{minute:00}:{second:00}";
            string compactDate = $"{year:0000}{month:00}{day:00}";
            string compactDateTime = $"{compactDate}{hour:00}{minute:00}{second:00}";

            Assert.True( DateTextParser.TryParseIso( dateTimeText.AsSpan(), out DateTime iso ), dateTimeText );
            Assert.Equal( expected.Ticks, iso.Ticks );
            Assert.True( DateTime.TryParseExact( dateTimeText, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime bcl ), dateTimeText );
            Assert.Equal( bcl.Ticks, iso.Ticks );
            Assert.True( DateTextParser.TryParseIso( ToUtf8( dateTimeText ), out DateTime isoUtf8 ), dateTimeText );
            Assert.Equal( expected.Ticks, isoUtf8.Ticks );

            Assert.True( DateTextParser.TryParseIsoDate( dateText.AsSpan(), out DateTime date ), dateText );
            Assert.Equal( expected.Date.Ticks, date.Ticks );
            Assert.True( DateTextParser.TryParseIsoDate( ToUtf8( dateText ), out DateTime dateUtf8 ), dateText );
            Assert.Equal( expected.Date.Ticks, dateUtf8.Ticks );

            Assert.True( DateTextParser.TryParseCompact( compactDate.AsSpan(), out DateTime compact ), compactDate );
            Assert.Equal( expected.Date.Ticks, compact.Ticks );
            Assert.True( DateTextParser.TryParseCompact( ToUtf8( compactDate ), out DateTime compactUtf8 ), compactDate );
            Assert.Equal( expected.Date.Ticks, compactUtf8.Ticks );
            Assert.True( DateTextParser.TryParseCompact( compactDateTime.AsSpan(), out DateTime compactTime ), compactDateTime );
            Assert.Equal( expected.Ticks, compactTime.Ticks );
            Assert.True( DateTextParser.TryParseCompact( ToUtf8( compactDateTime ), out DateTime compactTimeUtf8 ), compactDateTime );
            Assert.Equal( expected.Ticks, compactTimeUtf8.Ticks );
        }
    }

    #endregion
}
