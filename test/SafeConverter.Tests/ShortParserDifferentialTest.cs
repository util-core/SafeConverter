namespace SafeConverter;

/// <summary>
/// short 文本解析随机差分测试:与 BCL short.TryParse 同样式语义逐位一致
/// </summary>
[Collection( "ZeroAllocation" )]
public class ShortParserDifferentialTest {

    #region 测试初始化

    /// <summary>
    /// 旧实现参考语义:BCL 样式解析、0x 前缀十六进制与唯一小数点截断
    /// </summary>
    private static bool TryParseReference( string text, out short expected ) {
        if ( short.TryParse( text, NumberStyles.Integer | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out expected ) )
            return true;
        if ( text.StartsWith( "0x", StringComparison.OrdinalIgnoreCase )
            && short.TryParse( text.AsSpan( 2 ), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out expected ) )
            return true;
        if ( SafeConverter.Internal.AsciiNumberParser.TryGetIntegerPart( text.AsSpan(), out ReadOnlySpan<char> integerPart )
            && short.TryParse( integerPart, NumberStyles.Integer | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out expected ) )
            return true;
        expected = 0;
        return false;
    }

    /// <summary>
    /// 断言清洗后的字符与 UTF-8 入口与旧回退链一致
    /// </summary>
    private static void AssertMatchesBcl( string text ) {
        string cleaned = SpanCleaner.Clean( text.AsSpan() ).ToString();
        bool expectedOk = TryParseReference( cleaned, out short expected );
        bool charOk = CharSpanParser.TryParse<short>( text.AsSpan(), out short charValue );
        bool byteOk = ByteSpanParser.TryParse<short>( Encoding.UTF8.GetBytes( text ), out short byteValue );
        Assert.True( expectedOk == charOk, $"Char 结果不一致: '{text}'" );
        Assert.True( expectedOk == byteOk, $"Byte 结果不一致: '{text}'" );
        if ( expectedOk == false ) {
            Assert.Equal( default(short), charValue );
            Assert.Equal( default(short), byteValue );
            return;
        }
        Assert.Equal( expected, charValue );
        Assert.Equal( expected, byteValue );
    }

    /// <summary>
    /// 断言不清洗入口与原始文本的 BCL 语义一致,参考实现不经 SpanCleaner
    /// </summary>
    private static void AssertMatchesRaw( string text ) {
        bool expectedOk = TryParseReference( text, out short expected );
        bool charOk = CharSpanParser.TryParse<short>( text.AsSpan(), false, out short charValue );
        bool byteOk = ByteSpanParser.TryParse<short>( Encoding.UTF8.GetBytes( text ), false, out short byteValue );
        Assert.True( expectedOk == charOk, $"Char 不清洗结果不一致: '{text}'" );
        Assert.True( expectedOk == byteOk, $"Byte 不清洗结果不一致: '{text}'" );
        if ( expectedOk == false ) {
            Assert.Equal( default(short), charValue );
            Assert.Equal( default(short), byteValue );
            return;
        }
        Assert.Equal( expected, charValue );
        Assert.Equal( expected, byteValue );
    }

    #endregion

    #region TryParse

    /// <summary>
    /// 测试随机数字文本与 BCL 的完整语义差分
    /// </summary>
    [Fact]
    public void TestTryParse_Short_RandomText() {
        const string alphabet = "0123456789.,+-xXabc \t";
        var random = new Random( 20261118 );
        Span<char> buffer = stackalloc char[24];
        for ( int i = 0; i < 20_000; i++ ) {
            int length = random.Next( 1, buffer.Length + 1 );
            for ( int j = 0; j < length; j++ )
                buffer[j] = alphabet[random.Next( alphabet.Length )];
            AssertMatchesBcl( new string( buffer.Slice( 0, length ) ) );
        }
    }

    /// <summary>
    /// 测试随机合法 short 文本与 BCL 位级差分
    /// </summary>
    [Fact]
    public void TestTryParse_Short_RandomValid() {
        var random = new Random( 20261119 );
        Span<char> buffer = stackalloc char[32];
        for ( int i = 0; i < 20_000; i++ ) {
            int length = 0;
            if ( random.Next( 3 ) == 0 )
                buffer[length++] = random.Next( 2 ) == 0 ? '-' : '+';
            int digitCount = random.Next( 1, 8 );
            for ( int j = 0; j < digitCount; j++ ) {
                buffer[length++] = (char)( '0' + random.Next( 10 ) );
                if ( random.Next( 5 ) == 0 && j < digitCount - 1 )
                    buffer[length++] = ',';
            }
            if ( random.Next( 3 ) == 0 ) {
                buffer[length++] = '.';
                int fractionDigits = random.Next( 0, 4 );
                for ( int j = 0; j < fractionDigits; j++ )
                    buffer[length++] = (char)( '0' + random.Next( 10 ) );
            }
            AssertMatchesBcl( new string( buffer.Slice( 0, length ) ) );
        }
    }

    /// <summary>
    /// 测试不清洗入口的差分与引号包裹的清洗两态
    /// </summary>
    [Fact]
    public void TestTryParse_Short_IsCleanSemantics() {
        string[] rawCases = [
            "1234", "-1234", "+1234", "1,234", "-1234.56", "1234abc",
            "0x7FFF", "0x8000", " 1234 ", "\t1234\n", "", "abc",
            "32768", "-32769", "1.2.3", "32767", "-32768",
        ];
        foreach ( string text in rawCases )
            AssertMatchesRaw( text );
        Assert.True( CharSpanParser.TryParse<short>( "\"1234\"".AsSpan(), true, out short quoted ) );
        Assert.Equal( 1234, quoted );
        Assert.False( CharSpanParser.TryParse<short>( "\"1234\"".AsSpan(), false, out short unclean ) );
        Assert.Equal( default(short), unclean );
        Assert.True( ByteSpanParser.TryParse<short>( ToUtf8( "\"1234\"" ), true, out short quotedByte ) );
        Assert.Equal( 1234, quotedByte );
        Assert.False( ByteSpanParser.TryParse<short>( ToUtf8( "\"1234\"" ), false, out short uncleanByte ) );
        Assert.Equal( default(short), uncleanByte );
    }

    /// <summary>
    /// 字符串转 UTF-8 字节
    /// </summary>
    private static byte[] ToUtf8( string text ) {
        return Encoding.UTF8.GetBytes( text );
    }

    #endregion
}
