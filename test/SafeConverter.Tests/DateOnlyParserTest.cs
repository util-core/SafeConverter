namespace SafeConverter;

/// <summary>
/// DateOnly 文本解析测试
/// </summary>
[Collection( "ZeroAllocation" )]
public class DateOnlyParserTest {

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
        "2023-01-15",
        "2023/01/15",
        "20230115",
        "20230115123456",
        "20230115123460",
        "20230115253456",
        "2023-01-15T12:34:56",
        "2023-01-15t12:34:56",
        "2023/01/15T12:34:56",
        "2023-01-15 12:34:56",
        "2023/01/15 12:34:56",
        "2023-01-15T12:34:56Z",
        "2023-01-15T12:34:56+08:00",
        "2023-01-15T12:34:56.123",
        "2023-01-15T01:02",
        "2023-01-15T01",
        "2023-1-5",
        "2023-1-15",
        "2023-01-5",
        "2023-01",
        "2023",
        "15 Jan 2023",
        "Jan 15, 2023",
        "01/15/2023",
        "0001-01-01",
        "9999-12-31",
        "00010101",
        "99991231",
        "2023-02-29",
        "2023-02-30",
        "20230229",
        "2023-99-99",
        "20231301",
        "1698314400",
        "garbage",
        "",
        // 全角数字与超过字节入口栈阈值的脏数据
        "２０２３-０１-１５",
        "２０２３０１１５",
        new string( 'z', 300 ),
    ];

    /// <summary>
    /// 按旧实现语义计算参考结果:通用解析失败后执行补充精确模式
    /// </summary>
    private static bool TryParseReference( string text, out DateOnly expected ) {
        if ( DateOnly.TryParse( text.AsSpan(), CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out expected ) )
            return true;
        if ( DateOnly.TryParseExact( text.AsSpan(), DatePatterns, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out expected ) )
            return true;
        expected = default;
        return false;
    }

    /// <summary>
    /// 断言字符与 UTF-8 入口均与旧实现语义一致,失败时输出默认值
    /// </summary>
    private static void AssertMatchesReference( string text, string referenceText = null ) {
        byte[] utf8 = Encoding.UTF8.GetBytes( text );
        bool expectedOk = TryParseReference( referenceText ?? text, out DateOnly expected );
        bool charOk = CharSpanParser.TryParse<DateOnly>( text.AsSpan(), out DateOnly charValue );
        bool byteOk = ByteSpanParser.TryParse<DateOnly>( utf8, out DateOnly byteValue );
        Assert.True( expectedOk == charOk, $"Char 结果不一致: '{text}'" );
        Assert.True( expectedOk == byteOk, $"Byte 结果不一致: '{text}'" );
        if ( expectedOk == false ) {
            Assert.Equal( default( DateOnly ), charValue );
            Assert.Equal( default( DateOnly ), byteValue );
            return;
        }
        Assert.Equal( expected, charValue );
        Assert.Equal( expected, byteValue );
    }

    /// <summary>
    /// 调用解析器并断言两侧返回值一致
    /// </summary>
    private static DateOnly TryParseOrDefault( string text ) {
        bool charOk = CharSpanParser.TryParse<DateOnly>( text.AsSpan(), out DateOnly charValue );
        bool byteOk = ByteSpanParser.TryParse<DateOnly>( Encoding.UTF8.GetBytes( text ), out DateOnly byteValue );
        Assert.Equal( charOk, byteOk );
        Assert.Equal( charValue, byteValue );
        return charValue;
    }

    #endregion

    #region TryParse

    /// <summary>
    /// 测试常见格式、回退格式与非法输入的差分一致性
    /// </summary>
    [Fact]
    public void TestTryParse_Differential() {
        foreach ( string text in DifferentialCases )
            AssertMatchesReference( text );
    }

    /// <summary>
    /// 测试前后空白与引号清洗后与参考语义一致
    /// </summary>
    [Fact]
    public void TestTryParse_WhitespaceAndQuotes() {
        string[] cases = [
            " 2023-01-15 ",
            "\t2023/01/15\n",
            "\"20230115\"",
            "'2023-01-15T12:34:56'",
            " 2023-1-5 ",
            " 2023-99-99 ",
        ];
        foreach ( string text in cases ) {
            string cleaned = SpanCleaner.Clean( text.AsSpan() ).ToString();
            AssertMatchesReference( text, cleaned );
        }
    }

    /// <summary>
    /// 测试紧凑日期时间与 T 日期时间只取日期部分
    /// </summary>
    [Fact]
    public void TestTryParse_DateTimeTextTakesDatePart() {
        DateOnly expected = new DateOnly( 2023, 1, 15 );
        Assert.Equal( expected, TryParseOrDefault( "20230115123456" ) );
        Assert.Equal( expected, TryParseOrDefault( "2023-01-15T12:34:56" ) );
        Assert.Equal( expected, TryParseOrDefault( "2023-01-15t12:34:56" ) );
        Assert.Equal( expected, TryParseOrDefault( "2023/01/15T12:34:56" ) );
        Assert.Equal( expected, TryParseOrDefault( "2023-01-15T12:34:56.123" ) );
    }

    /// <summary>
    /// 测试清洗开关对引号与空白包裹的语义边界
    /// </summary>
    [Fact]
    public void TestTryParse_IsCleanSemantics() {
        string quoted = "\"2023-01-15\"";
        Assert.True( CharSpanParser.TryParse<DateOnly>( quoted.AsSpan(), true, out DateOnly charCleaned ) );
        Assert.False( CharSpanParser.TryParse<DateOnly>( quoted.AsSpan(), false, out DateOnly charUncleaned ) );
        Assert.Equal( default( DateOnly ), charUncleaned );
        Assert.True( ByteSpanParser.TryParse<DateOnly>( Encoding.UTF8.GetBytes( quoted ), true, out DateOnly byteCleaned ) );
        Assert.False( ByteSpanParser.TryParse<DateOnly>( Encoding.UTF8.GetBytes( quoted ), false, out DateOnly byteUncleaned ) );
        Assert.Equal( default( DateOnly ), byteUncleaned );
        Assert.Equal( charCleaned, byteCleaned );

        // 首尾空白由 BCL 回退的 AllowWhiteSpaces 接受,与清洗开关无关
        string padded = " 2023-01-15 ";
        Assert.True( CharSpanParser.TryParse<DateOnly>( padded.AsSpan(), true, out DateOnly charPaddedCleaned ) );
        Assert.True( CharSpanParser.TryParse<DateOnly>( padded.AsSpan(), false, out DateOnly charPaddedUncleaned ) );
        Assert.Equal( charPaddedCleaned, charPaddedUncleaned );
        Assert.True( ByteSpanParser.TryParse<DateOnly>( Encoding.UTF8.GetBytes( padded ), true, out DateOnly bytePaddedCleaned ) );
        Assert.True( ByteSpanParser.TryParse<DateOnly>( Encoding.UTF8.GetBytes( padded ), false, out DateOnly bytePaddedUncleaned ) );
        Assert.Equal( bytePaddedCleaned, bytePaddedUncleaned );
    }

    /// <summary>
    /// 测试超过字节栈阈值的脏数据与空白包裹合法文本
    /// </summary>
    [Fact]
    public void TestTryParse_LongInputBoundary() {
        string oversized = new string( 'z', 300 );
        Assert.False( CharSpanParser.TryParse<DateOnly>( oversized.AsSpan(), out DateOnly charInvalid ) );
        Assert.Equal( default( DateOnly ), charInvalid );
        Assert.False( ByteSpanParser.TryParse<DateOnly>( Encoding.UTF8.GetBytes( oversized ), out DateOnly byteInvalid ) );
        Assert.Equal( default( DateOnly ), byteInvalid );

        string padded = new string( ' ', 300 ) + "2023-01-15" + new string( ' ', 20 );
        Assert.True( CharSpanParser.TryParse<DateOnly>( padded.AsSpan(), out DateOnly charPadded ) );
        Assert.True( ByteSpanParser.TryParse<DateOnly>( Encoding.UTF8.GetBytes( padded ), out DateOnly bytePadded ) );
        Assert.Equal( charPadded, bytePadded );
    }

    /// <summary>
    /// 测试可空目标类型与失败时的空值
    /// </summary>
    [Fact]
    public void TestTryParse_Nullable() {
        Assert.True( CharSpanParser.TryParse<DateOnly?>( "2023-01-15".AsSpan(), out DateOnly? charValue ) );
        Assert.Equal( new DateOnly( 2023, 1, 15 ), charValue );
        Assert.True( ByteSpanParser.TryParse<DateOnly?>( "20230115"u8, out DateOnly? byteValue ) );
        Assert.Equal( new DateOnly( 2023, 1, 15 ), byteValue );
        Assert.False( CharSpanParser.TryParse<DateOnly?>( "2023-99-99".AsSpan(), out DateOnly? charInvalid ) );
        Assert.Null( charInvalid );
        Assert.False( ByteSpanParser.TryParse<DateOnly?>( "2023-99-99"u8, out DateOnly? byteInvalid ) );
        Assert.Null( byteInvalid );
    }

    /// <summary>
    /// 测试快路径、回退路径与清洗开关两态均不产生托管分配
    /// </summary>
    [Fact]
    public void TestTryParse_NoAllocation() {
        string[] cases = [
            "2023-01-15",
            "2023/01/15",
            "20230115",
            "20230115123456",
            "2023-01-15T12:34:56",
            "Jan 15, 2023",
            "2023-1-5",
            "01/15/2023",
            "2023-99-99",
            "２０２３-０１-１５",
        ];
        byte[][] utf8Cases = new byte[cases.Length][];
        for ( int i = 0; i < cases.Length; i++ )
            utf8Cases[i] = Encoding.UTF8.GetBytes( cases[i] );
        // 先跑完所有用例,吸收静态初始化与日期格式的首次惰性分配
        for ( int c = 0; c < cases.Length; c++ ) {
            for ( int i = 0; i < 100; i++ ) {
                CharSpanParser.TryParse<DateOnly>( cases[c].AsSpan(), out _ );
                ByteSpanParser.TryParse<DateOnly>( utf8Cases[c], out _ );
                CharSpanParser.TryParse<DateOnly>( cases[c].AsSpan(), false, out _ );
                ByteSpanParser.TryParse<DateOnly>( utf8Cases[c], false, out _ );
            }
        }
        for ( int c = 0; c < cases.Length; c++ ) {
            string text = cases[c];
            byte[] utf8 = utf8Cases[c];
            for ( int i = 0; i < 10_000; i++ ) {
                CharSpanParser.TryParse<DateOnly>( text.AsSpan(), out _ );
                ByteSpanParser.TryParse<DateOnly>( utf8, out _ );
                CharSpanParser.TryParse<DateOnly>( text.AsSpan(), false, out _ );
                ByteSpanParser.TryParse<DateOnly>( utf8, false, out _ );
            }
            long before = GC.GetAllocatedBytesForCurrentThread();
            for ( int i = 0; i < 10_000; i++ ) {
                CharSpanParser.TryParse<DateOnly>( text.AsSpan(), out _ );
                ByteSpanParser.TryParse<DateOnly>( utf8, out _ );
                CharSpanParser.TryParse<DateOnly>( text.AsSpan(), false, out _ );
                ByteSpanParser.TryParse<DateOnly>( utf8, false, out _ );
            }
            long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            Assert.True( allocated == 0, $"'{text}' 分配 {allocated} B" );
        }
    }

    #endregion

    #region TryParseDateOnly

    /// <summary>
    /// 测试强类型 DateOnly 直接入口
    /// </summary>
    [Fact]
    public void TestTryParseDateOnly_Direct() {
        Assert.True( ByteSpanParser.TryParseDateOnly( "2023-01-15"u8, out DateOnly result ) );
        Assert.Equal( new DateOnly( 2023, 1, 15 ), result );
        Assert.False( ByteSpanParser.TryParseDateOnly( "bad"u8, out DateOnly invalid ) );
        Assert.Equal( default, invalid );
    }

    #endregion
}
