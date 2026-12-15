namespace SafeConverter;

/// <summary>
/// TimeSpan 快路径测试:与旧 double 语义差分、零分配与字节直解
/// </summary>
[Collection( "ZeroAllocation" )]
public class TimeSpanParserFastPathTest {

    #region 测试初始化

    /// <summary>
    /// 差分用例:成功、失败、边界与回退
    /// </summary>
    private static readonly string[] DifferentialCases = [
        "10s", "50ms", "1m", "1h", "2d", "0s",
        "1h30m", "1h30m10s", "1d 12h", "-1h30m10s",
        "1.5h", "0.5ms", "1.5d", "-.5s", ".5s", "1.h", "1.",
        "0.0000001s", "1.0000001s", "0.9999999s",
        "10S", "50MS", "1H30M", "-30S", "1H 30M",
        " 10 s ", "\t10s\n", "1h 30 m",
        "1:30", "1.5:30", "10", "-10", "01:30:00",
        "922337203685477ms", "922337203685478ms",
        "0000000000000000000005s",
        "999999999999999999d", "99999999999h", "10000000000000000000s",
        "abc", "10x", "1h30", "1.5.5s", "1h30m5", "10秒", "١٠s",
        "1h-30m", "--1s", "- 1s", "1h 30", "1e5s", "1,5s", "1h30m30x",
        "garbage", "",
    ];

    /// <summary>
    /// 旧实现参考:double 解析 + FromX 累加,失败回退标准格式
    /// </summary>
    private static bool TryParseReference( string text, out TimeSpan expected ) {
        if ( TryParseDurationReference( text, out expected ) )
            return true;
        return TimeSpan.TryParse( text.AsSpan(), CultureInfo.InvariantCulture, out expected );
    }

    /// <summary>
    /// 旧时长解析算法,用于差分对齐
    /// </summary>
    private static bool TryParseDurationReference( string text, out TimeSpan result ) {
        result = default;
        ReadOnlySpan<char> value = text.AsSpan();
        int length = value.Length;
        int position = 0;
        TimeSpan total = TimeSpan.Zero;
        bool hasComponent = false;
        bool isNegative = false;
        while ( position < length ) {
            while ( position < length && char.IsWhiteSpace( value[position] ) )
                position++;
            if ( position >= length )
                break;
            if ( value[position] == '-' || value[position] == '+' ) {
                if ( hasComponent )
                    return false;
                isNegative = value[position] == '-';
                position++;
            }
            int numberStart = position;
            while ( position < length && ( char.IsAsciiDigit( value[position] ) || value[position] == '.' ) )
                position++;
            if ( position == numberStart )
                return false;
            if ( double.TryParse( value.Slice( numberStart, position - numberStart ), NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out double number ) == false )
                return false;
            if ( double.IsNaN( number ) || double.IsInfinity( number ) )
                return false;
            while ( position < length && char.IsWhiteSpace( value[position] ) )
                position++;
            int unitStart = position;
            while ( position < length && char.IsAsciiLetter( value[position] ) )
                position++;
            if ( position == unitStart )
                return false;
            ReadOnlySpan<char> unit = value.Slice( unitStart, position - unitStart );
            try {
                if ( unit.Equals( "ms", StringComparison.OrdinalIgnoreCase ) )
                    total += TimeSpan.FromMilliseconds( number );
                else if ( unit.Equals( "s", StringComparison.OrdinalIgnoreCase ) )
                    total += TimeSpan.FromSeconds( number );
                else if ( unit.Equals( "m", StringComparison.OrdinalIgnoreCase ) )
                    total += TimeSpan.FromMinutes( number );
                else if ( unit.Equals( "h", StringComparison.OrdinalIgnoreCase ) )
                    total += TimeSpan.FromHours( number );
                else if ( unit.Equals( "d", StringComparison.OrdinalIgnoreCase ) )
                    total += TimeSpan.FromDays( number );
                else
                    return false;
            }
            catch ( OverflowException ) {
                return false;
            }
            hasComponent = true;
        }
        if ( hasComponent == false )
            return false;
        if ( isNegative ) {
            try {
                total = total.Negate();
            }
            catch ( OverflowException ) {
                return false;
            }
        }
        result = total;
        return true;
    }

    /// <summary>
    /// 断言字符与 UTF-8 入口均与旧实现语义一致
    /// </summary>
    private static void AssertMatchesReference( string text ) {
        byte[] utf8 = Encoding.UTF8.GetBytes( text );
        bool expectedOk = TryParseReference( text, out TimeSpan expected );
        bool charOk = TimeSpanParser.TryParse( text.AsSpan(), out TimeSpan charValue );
        bool byteOk = TimeSpanParser.TryParse( utf8, out TimeSpan byteValue );
        Assert.True( expectedOk == charOk, $"Char 结果不一致: '{text}'" );
        Assert.True( expectedOk == byteOk, $"Byte 结果不一致: '{text}'" );
        if ( expectedOk == false ) {
            Assert.Equal( default(TimeSpan), charValue );
            Assert.Equal( default(TimeSpan), byteValue );
            return;
        }
        Assert.Equal( expected, charValue );
        Assert.Equal( expected, byteValue );
    }

    #endregion

    #region TryParse

    /// <summary>
    /// 测试成功、失败与边界用例的差分一致性
    /// </summary>
    [Fact]
    public void TestTryParse_Differential() {
        foreach ( string text in DifferentialCases )
            AssertMatchesReference( text );
    }

    /// <summary>
    /// 测试随机输入与旧实现逐位一致
    /// </summary>
    [Fact]
    public void TestTryParse_RandomDifferential() {
        var random = new Random( 20261117 );
        char[] units = [ 'd', 'h', 'm', 's' ];
        for ( int i = 0; i < 20_000; i++ ) {
            int componentCount = random.Next( 1, 4 );
            var builder = new StringBuilder();
            if ( random.Next( 0, 4 ) == 0 )
                builder.Append( random.Next( 0, 2 ) == 0 ? '-' : '+' );
            for ( int c = 0; c < componentCount; c++ ) {
                if ( c > 0 && random.Next( 0, 4 ) == 0 )
                    builder.Append( random.Next( 0, 2 ) == 0 ? ' ' : '\t' );
                int digitCount = random.Next( 1, 20 );
                if ( random.Next( 0, 3 ) == 0 )
                    builder.Append( '0', random.Next( 0, 20 ) );
                for ( int d = 0; d < digitCount; d++ )
                    builder.Append( (char)( '0' + random.Next( 0, 10 ) ) );
                if ( random.Next( 0, 4 ) == 0 ) {
                    builder.Append( '.' );
                    int fractionCount = random.Next( 0, 9 );
                    for ( int d = 0; d < fractionCount; d++ )
                        builder.Append( (char)( '0' + random.Next( 0, 10 ) ) );
                }
                if ( random.Next( 0, 6 ) == 0 )
                    builder.Append( ' ' );
                char unit = units[random.Next( 0, units.Length )];
                builder.Append( unit );
                if ( random.Next( 0, 5 ) == 0 )
                    builder.Append( 's' );
                if ( random.Next( 0, 3 ) == 0 )
                    builder.Append( random.Next( 0, 2 ) == 0 ? char.ToUpperInvariant( unit ) : unit );
            }
            string text = builder.ToString();
            bool expectedOk = TryParseReference( text, out TimeSpan expected );
            bool charOk = TimeSpanParser.TryParse( text.AsSpan(), out TimeSpan charValue );
            bool byteOk = TimeSpanParser.TryParse( Encoding.UTF8.GetBytes( text ), out TimeSpan byteValue );
            Assert.True( expectedOk == charOk, $"Char 结果不一致: '{text}'" );
            Assert.True( expectedOk == byteOk, $"Byte 结果不一致: '{text}'" );
            if ( expectedOk == false ) {
                Assert.Equal( default(TimeSpan), charValue );
                Assert.Equal( default(TimeSpan), byteValue );
                continue;
            }
            Assert.Equal( expected, charValue );
            Assert.Equal( expected, byteValue );
        }
    }

    /// <summary>
    /// 测试非 ASCII 空白、非法 UTF-8 与超长输入
    /// </summary>
    [Fact]
    public void TestTryParse_ByteSpecialInput() {
        // U+00A0 属于 char.IsWhiteSpace,转码路径应保留该语义
        Assert.True( TimeSpanParser.TryParse( Encoding.UTF8.GetBytes( "10\u00A0s" ), out TimeSpan result ) );
        Assert.Equal( TimeSpan.FromSeconds( 10 ), result );
        // 非法 UTF-8 序列解码为替换字符后解析失败
        Assert.False( TimeSpanParser.TryParse( new byte[] { 0xFF, 0xFE }, out _ ) );
        // 超长 ASCII 时长输入走字节直解,不经转码
        string longInput = "1h" + new string( ' ', 300 );
        Assert.True( TimeSpanParser.TryParse( Encoding.UTF8.GetBytes( longInput ), out result ) );
        Assert.Equal( TimeSpan.FromHours( 1 ), result );
    }

    /// <summary>
    /// 测试长输入经转码路径与旧实现差分一致
    /// </summary>
    [Fact]
    public void TestTryParse_LongInputDifferential() {
        AssertMatchesReference( new string( 'x', 300 ) );
        AssertMatchesReference( new string( 'ａ', 300 ) );
        AssertMatchesReference( "1h" + new string( ' ', 300 ) );
        AssertMatchesReference( "1.5h" + new string( ' ', 300 ) );
    }

    /// <summary>
    /// 测试小数溢出与双语义回退溢出路径返回失败与默认值
    /// </summary>
    [Fact]
    public void TestTryParse_OverflowFraction_FailureAndDefault() {
        string[] cases = [
            "999999999999999999999999999999.5h",
            "922337203685478ms",
            "9223372036854775807h",
        ];
        foreach ( string text in cases ) {
            Assert.False( TimeSpanParser.TryParse( text.AsSpan(), out TimeSpan charValue ) );
            Assert.Equal( default(TimeSpan), charValue );
            Assert.False( TimeSpanParser.TryParse( Encoding.UTF8.GetBytes( text ), out TimeSpan byteValue ) );
            Assert.Equal( default(TimeSpan), byteValue );
        }
    }

    /// <summary>
    /// 测试标准格式与边界输入经各路径与旧实现差分一致
    /// </summary>
    [Fact]
    public void TestTryParse_StandardFormatDifferential() {
        string[] cases = [
            "01:30:00", "1:30", "1:2:3", "12:34", "0:0:0", "01:02:03",
            "10", "-10", "0", "000", "-0",
            "24:00:00", "25:00:00", "100:00:00", "1.5:30", "01.02:03:04",
            "1.02:03", "1.02:03:04.1234567", "01:30:00.5", "1:2:3.4",
            "1:2:3.12345678", "01:30:00.", "1:60:00", "1:00:60",
            " 01:30:00 ", "\t01:30:00\n", "\u00A001:30:00\u00A0", "01 :30:00",
            "not-a-duration", "abc", "-", "+10", "- 01:30:00",
            "10675199.02:48:05.4775807", "10675199.02:48:05.4775808", "10675200",
            "1.5", "1.", "1:2:3:",
        ];
        foreach ( string text in cases )
            AssertMatchesReference( text );
    }

    /// <summary>
    /// 测试标准格式字符集随机差分与旧实现一致
    /// </summary>
    [Fact]
    public void TestTryParse_StandardFormatRandomDifferential() {
        const string alphabet = "0123456789:-. ";
        var random = new Random( 20261215 );
        Span<char> buffer = stackalloc char[16];
        for ( int i = 0; i < 20_000; i++ ) {
            int length = random.Next( 1, buffer.Length + 1 );
            for ( int j = 0; j < length; j++ )
                buffer[j] = alphabet[random.Next( alphabet.Length )];
            string text = new string( buffer.Slice( 0, length ) );
            AssertMatchesReference( text );
        }
    }

    /// <summary>
    /// 测试快路径与回退路径不产生托管分配
    /// </summary>
    [Fact]
    public void TestTryParse_NoAllocation() {
        string[] cases = [
            "1h30m",
            "10s",
            "1.5h",
            "-1h30m10s",
            "01:30:00",
            "10",
            "not-a-duration",
        ];
        // 先吸收静态初始化与首次惰性分配
        foreach ( string text in cases ) {
            for ( int i = 0; i < 100; i++ ) {
                TimeSpanParser.TryParse( text.AsSpan(), out _ );
                TimeSpanParser.TryParse( Encoding.UTF8.GetBytes( text ), out _ );
            }
        }
        foreach ( string text in cases ) {
            byte[] utf8 = Encoding.UTF8.GetBytes( text );
            for ( int i = 0; i < 10_000; i++ ) {
                TimeSpanParser.TryParse( text.AsSpan(), out _ );
                TimeSpanParser.TryParse( utf8, out _ );
            }
            long before = GC.GetAllocatedBytesForCurrentThread();
            for ( int i = 0; i < 10_000; i++ ) {
                TimeSpanParser.TryParse( text.AsSpan(), out _ );
                TimeSpanParser.TryParse( utf8, out _ );
            }
            long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            Assert.True( allocated == 0, $"'{text}' 分配 {allocated} B" );
        }
    }

    #endregion
}
