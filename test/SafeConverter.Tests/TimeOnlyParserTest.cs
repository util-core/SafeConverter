namespace SafeConverter;

/// <summary>
/// TimeOnly 文本解析测试
/// </summary>
[Collection( "ZeroAllocation" )]
public class TimeOnlyParserTest {

    #region 测试初始化

    /// <summary>
    /// 快路径与回退路径的差分用例
    /// </summary>
    private static readonly string[] DifferentialCases = [
        "12:34:56",
        "12:34",
        "1:2:3",
        "1:02:03",
        "01:02:03",
        "0:0",
        "7:5",
        "00:00",
        "12:34:5",
        "12:3:45",
        "12:34:56.123",
        "12:34:56.1",
        "12:34:56.12",
        "12:34:56.1234567",
        "12:34:56.",
        "12:34.",
        "12:3.",
        "23:59:59.9999999",
        "00:00:00",
        "12:34:56.12345678",
        "12:34:56.99999999",
        "23:59:59.99999999",
        "12:34.5",
        "12:34:56 PM",
        "12:34 PM",
        "12:34:56PM",
        "12:34:56 am",
        "12:34:56 A.M.",
        "12:00 AM",
        "12:00 PM",
        "13:00 PM",
        "00:30 PM",
        "2023-01-15T12:34:56",
        "2023-01-15t12:34:56",
        "2023/01/15T12:34:56",
        "0001-01-01T00:00:00",
        "2023-01-15T12:34",
        "2023-01-15T12:34:56.123",
        "2023-01-15 12:34:56",
        "2023-01-15T12:34:56Z",
        "2023-01-15T12:34:56+08:00",
        "2023-99-99T12:34:56",
        "2023-02-30T12:34:56",
        "2023-01-15T24:00:00",
        "2023-01-15T12:60:00",
        "24:00:00",
        "24:00",
        "23:60:00",
        "23:59:60",
        "-1:00:00",
        "12",
        "12:",
        "1:",
        "000:00",
        "1:234:56",
        "12:345",
        "12:34:567",
        "12:34:56:78",
        "1.02:03:04",
        "123456",
        "T12:34:56",
        "12:34:56Z",
        "12:34:56+08:00",
        "garbage",
        "",
        // 全角数字与超过字节入口栈阈值的脏数据
        "１２:３４:５６",
        new string( 'z', 300 ),
    ];

    /// <summary>
    /// 按旧实现语义计算参考结果
    /// </summary>
    private static bool TryParseReference( string text, out TimeOnly expected ) {
        return TimeOnly.TryParse( text.AsSpan(), CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out expected );
    }

    /// <summary>
    /// 断言字符与 UTF-8 入口均与旧实现语义一致,失败时输出默认值
    /// </summary>
    private static void AssertMatchesReference( string text, string referenceText = null ) {
        byte[] utf8 = Encoding.UTF8.GetBytes( text );
        bool expectedOk = TryParseReference( referenceText ?? text, out TimeOnly expected );
        bool charOk = CharSpanParser.TryParse<TimeOnly>( text.AsSpan(), out TimeOnly charValue );
        bool byteOk = ByteSpanParser.TryParse<TimeOnly>( utf8, out TimeOnly byteValue );
        Assert.True( expectedOk == charOk, $"Char 结果不一致: '{text}'" );
        Assert.True( expectedOk == byteOk, $"Byte 结果不一致: '{text}'" );
        if ( expectedOk == false ) {
            Assert.Equal( default( TimeOnly ), charValue );
            Assert.Equal( default( TimeOnly ), byteValue );
            return;
        }
        Assert.Equal( expected, charValue );
        Assert.Equal( expected, byteValue );
    }

    /// <summary>
    /// 调用解析器并断言两侧返回值一致
    /// </summary>
    private static TimeOnly TryParseOrDefault( string text ) {
        bool charOk = CharSpanParser.TryParse<TimeOnly>( text.AsSpan(), out TimeOnly charValue );
        bool byteOk = ByteSpanParser.TryParse<TimeOnly>( Encoding.UTF8.GetBytes( text ), out TimeOnly byteValue );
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
            " 12:34:56 ",
            "\t12:34:56\n",
            "\"12:34:56\"",
            "'1:2:3'",
            " 24:00:00 ",
            " 2023-01-15T12:34:56 ",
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
        string quoted = "\"12:34:56\"";
        Assert.True( CharSpanParser.TryParse<TimeOnly>( quoted.AsSpan(), true, out TimeOnly charCleaned ) );
        Assert.False( CharSpanParser.TryParse<TimeOnly>( quoted.AsSpan(), false, out TimeOnly charUncleaned ) );
        Assert.Equal( default( TimeOnly ), charUncleaned );
        Assert.True( ByteSpanParser.TryParse<TimeOnly>( Encoding.UTF8.GetBytes( quoted ), true, out TimeOnly byteCleaned ) );
        Assert.False( ByteSpanParser.TryParse<TimeOnly>( Encoding.UTF8.GetBytes( quoted ), false, out TimeOnly byteUncleaned ) );
        Assert.Equal( default( TimeOnly ), byteUncleaned );
        Assert.Equal( charCleaned, byteCleaned );

        // 首尾空白由 BCL 回退的 AllowWhiteSpaces 接受,与清洗开关无关
        string padded = " 12:34:56 ";
        Assert.True( CharSpanParser.TryParse<TimeOnly>( padded.AsSpan(), true, out TimeOnly charPaddedCleaned ) );
        Assert.True( CharSpanParser.TryParse<TimeOnly>( padded.AsSpan(), false, out TimeOnly charPaddedUncleaned ) );
        Assert.Equal( charPaddedCleaned, charPaddedUncleaned );
        Assert.True( ByteSpanParser.TryParse<TimeOnly>( Encoding.UTF8.GetBytes( padded ), true, out TimeOnly bytePaddedCleaned ) );
        Assert.True( ByteSpanParser.TryParse<TimeOnly>( Encoding.UTF8.GetBytes( padded ), false, out TimeOnly bytePaddedUncleaned ) );
        Assert.Equal( bytePaddedCleaned, bytePaddedUncleaned );
    }

    /// <summary>
    /// 测试超过字节栈阈值的脏数据与空白包裹合法文本
    /// </summary>
    [Fact]
    public void TestTryParse_LongInputBoundary() {
        string oversized = new string( 'z', 300 );
        Assert.False( CharSpanParser.TryParse<TimeOnly>( oversized.AsSpan(), out TimeOnly charInvalid ) );
        Assert.Equal( default( TimeOnly ), charInvalid );
        Assert.False( ByteSpanParser.TryParse<TimeOnly>( Encoding.UTF8.GetBytes( oversized ), out TimeOnly byteInvalid ) );
        Assert.Equal( default( TimeOnly ), byteInvalid );

        string padded = new string( ' ', 300 ) + "12:34:56" + new string( ' ', 20 );
        Assert.True( CharSpanParser.TryParse<TimeOnly>( padded.AsSpan(), out TimeOnly charPadded ) );
        Assert.True( ByteSpanParser.TryParse<TimeOnly>( Encoding.UTF8.GetBytes( padded ), out TimeOnly bytePadded ) );
        Assert.Equal( charPadded, bytePadded );
    }

    /// <summary>
    /// 测试小数秒缩放位级正确
    /// </summary>
    [Fact]
    public void TestTryParse_FractionTicks() {
        Assert.Equal( new TimeOnly( 12, 34, 56 ).Add( TimeSpan.FromMilliseconds( 100 ) ), TryParseOrDefault( "12:34:56.1" ) );
        Assert.Equal( new TimeOnly( 12, 34, 56 ).Add( TimeSpan.FromMilliseconds( 120 ) ), TryParseOrDefault( "12:34:56.12" ) );
        Assert.Equal( new TimeOnly( 12, 34, 56 ).Add( TimeSpan.FromMilliseconds( 123 ) ), TryParseOrDefault( "12:34:56.123" ) );
        Assert.Equal( new TimeOnly( 12, 34, 56 ).Add( TimeSpan.FromTicks( 1 ) ), TryParseOrDefault( "12:34:56.0000001" ) );
        Assert.Equal( new TimeOnly( 12, 34, 56 ).Add( TimeSpan.FromTicks( 1_234_567 ) ), TryParseOrDefault( "12:34:56.1234567" ) );
        Assert.Equal( new TimeOnly( 12, 34, 56 ), TryParseOrDefault( "12:34:56." ) );
        Assert.Equal( new TimeOnly( 12, 34, 0 ), TryParseOrDefault( "12:34." ) );
    }

    /// <summary>
    /// 测试日期前缀路径会校验日期并提取时间
    /// </summary>
    [Fact]
    public void TestTryParse_DatePrefix() {
        Assert.Equal( new TimeOnly( 12, 34, 56 ), TryParseOrDefault( "2023-01-15T12:34:56" ) );
        Assert.Equal( new TimeOnly( 12, 34, 56 ), TryParseOrDefault( "2023-01-15t12:34:56" ) );
        Assert.Equal( new TimeOnly( 12, 34, 56 ), TryParseOrDefault( "2023/01/15T12:34:56" ) );
        Assert.Equal( new TimeOnly( 12, 34, 0 ), TryParseOrDefault( "2023-01-15T12:34" ) );
        Assert.Equal( default, TryParseOrDefault( "2023-01-15 12:34:56" ) );
        Assert.Equal( default, TryParseOrDefault( "2023-99-99T12:34:56" ) );
        Assert.Equal( default, TryParseOrDefault( "2023-02-30T12:34:56" ) );
    }

    /// <summary>
    /// 测试可空目标类型与失败时的空值
    /// </summary>
    [Fact]
    public void TestTryParse_Nullable() {
        Assert.True( CharSpanParser.TryParse<TimeOnly?>( "12:34:56".AsSpan(), out TimeOnly? charValue ) );
        Assert.Equal( new TimeOnly( 12, 34, 56 ), charValue );
        Assert.True( ByteSpanParser.TryParse<TimeOnly?>( "12:34"u8, out TimeOnly? byteValue ) );
        Assert.Equal( new TimeOnly( 12, 34 ), byteValue );
        Assert.False( CharSpanParser.TryParse<TimeOnly?>( "24:00:00".AsSpan(), out TimeOnly? charInvalid ) );
        Assert.Null( charInvalid );
        Assert.False( ByteSpanParser.TryParse<TimeOnly?>( "24:00:00"u8, out TimeOnly? byteInvalid ) );
        Assert.Null( byteInvalid );
    }

    /// <summary>
    /// 测试快路径、回退路径与清洗开关两态均不产生托管分配
    /// </summary>
    [Fact]
    public void TestTryParse_NoAllocation() {
        string[] cases = [
            "12:34:56",
            "12:34:56.1234567",
            "12:34",
            "1:2:3",
            "12:34:56 PM",
            "2023-01-15T12:34:56",
            "2023-01-15T12:34",
            "12:34:56.12345678",
            "24:00:00",
            "１２:３４:５６",
        ];
        byte[][] utf8Cases = new byte[cases.Length][];
        for ( int i = 0; i < cases.Length; i++ )
            utf8Cases[i] = Encoding.UTF8.GetBytes( cases[i] );
        // 先跑完所有用例,吸收静态初始化与日期格式的首次惰性分配
        for ( int c = 0; c < cases.Length; c++ ) {
            for ( int i = 0; i < 100; i++ ) {
                CharSpanParser.TryParse<TimeOnly>( cases[c].AsSpan(), out _ );
                ByteSpanParser.TryParse<TimeOnly>( utf8Cases[c], out _ );
                CharSpanParser.TryParse<TimeOnly>( cases[c].AsSpan(), false, out _ );
                ByteSpanParser.TryParse<TimeOnly>( utf8Cases[c], false, out _ );
            }
        }
        for ( int c = 0; c < cases.Length; c++ ) {
            string text = cases[c];
            byte[] utf8 = utf8Cases[c];
            for ( int i = 0; i < 10_000; i++ ) {
                CharSpanParser.TryParse<TimeOnly>( text.AsSpan(), out _ );
                ByteSpanParser.TryParse<TimeOnly>( utf8, out _ );
                CharSpanParser.TryParse<TimeOnly>( text.AsSpan(), false, out _ );
                ByteSpanParser.TryParse<TimeOnly>( utf8, false, out _ );
            }
            long before = GC.GetAllocatedBytesForCurrentThread();
            for ( int i = 0; i < 10_000; i++ ) {
                CharSpanParser.TryParse<TimeOnly>( text.AsSpan(), out _ );
                ByteSpanParser.TryParse<TimeOnly>( utf8, out _ );
                CharSpanParser.TryParse<TimeOnly>( text.AsSpan(), false, out _ );
                ByteSpanParser.TryParse<TimeOnly>( utf8, false, out _ );
            }
            long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            Assert.True( allocated == 0, $"'{text}' 分配 {allocated} B" );
        }
    }

    #endregion

    #region TryParseTimeOnly

    /// <summary>
    /// 测试强类型 TimeOnly 直接入口
    /// </summary>
    [Fact]
    public void TestTryParseTimeOnly_Direct() {
        Assert.True( ByteSpanParser.TryParseTimeOnly( "12:34:56"u8, out TimeOnly result ) );
        Assert.Equal( new TimeOnly( 12, 34, 56 ), result );
        Assert.False( ByteSpanParser.TryParseTimeOnly( "bad"u8, out TimeOnly invalid ) );
        Assert.Equal( default, invalid );
    }

    #endregion
}
