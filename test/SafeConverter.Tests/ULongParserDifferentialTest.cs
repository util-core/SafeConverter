namespace SafeConverter;

/// <summary>
/// ulong 文本解析随机差分测试:与旧回退链语义逐位一致
/// </summary>
[Collection( "ZeroAllocation" )]
public class ULongParserDifferentialTest {

    #region 测试初始化

    /// <summary>
    /// 旧实现参考语义:BCL 样式解析、0x 前缀十六进制与唯一小数点截断
    /// </summary>
    private static bool TryParseReference( string text, out ulong expected ) {
        if ( ulong.TryParse( text, NumberStyles.Integer | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out expected ) )
            return true;
        if ( text.StartsWith( "0x", StringComparison.OrdinalIgnoreCase )
            && ulong.TryParse( text.AsSpan( 2 ), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out expected ) )
            return true;
        if ( SafeConverter.Internal.AsciiNumberParser.TryGetIntegerPart( text.AsSpan(), out ReadOnlySpan<char> integerPart )
            && ulong.TryParse( integerPart, NumberStyles.Integer | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out expected ) )
            return true;
        expected = 0;
        return false;
    }

    /// <summary>
    /// 断言清洗后的字符与 UTF-8 入口与旧回退链一致
    /// </summary>
    private static void AssertMatchesBcl( string text ) {
        string cleaned = SpanCleaner.Clean( text.AsSpan() ).ToString();
        bool expectedOk = TryParseReference( cleaned, out ulong expected );
        bool charOk = CharSpanParser.TryParse<ulong>( text.AsSpan(), out ulong charValue );
        bool byteOk = ByteSpanParser.TryParse<ulong>( Encoding.UTF8.GetBytes( text ), out ulong byteValue );
        Assert.True( expectedOk == charOk, $"Char 结果不一致: '{text}'" );
        Assert.True( expectedOk == byteOk, $"Byte 结果不一致: '{text}'" );
        if ( expectedOk == false ) {
            Assert.Equal( default(ulong), charValue );
            Assert.Equal( default(ulong), byteValue );
            return;
        }
        Assert.Equal( expected, charValue );
        Assert.Equal( expected, byteValue );
    }

    /// <summary>
    /// 断言不清洗入口与原始文本的 BCL 语义一致,参考实现不经 SpanCleaner
    /// </summary>
    private static void AssertMatchesRaw( string text ) {
        bool expectedOk = TryParseReference( text, out ulong expected );
        bool charOk = CharSpanParser.TryParse<ulong>( text.AsSpan(), false, out ulong charValue );
        bool byteOk = ByteSpanParser.TryParse<ulong>( Encoding.UTF8.GetBytes( text ), false, out ulong byteValue );
        Assert.True( expectedOk == charOk, $"Char 不清洗结果不一致: '{text}'" );
        Assert.True( expectedOk == byteOk, $"Byte 不清洗结果不一致: '{text}'" );
        if ( expectedOk == false ) {
            Assert.Equal( default(ulong), charValue );
            Assert.Equal( default(ulong), byteValue );
            return;
        }
        Assert.Equal( expected, charValue );
        Assert.Equal( expected, byteValue );
    }

    /// <summary>
    /// 字符串转 UTF-8 字节
    /// </summary>
    private static byte[] ToUtf8( string text ) {
        return Encoding.UTF8.GetBytes( text );
    }

    #endregion

    #region TryParse

    /// <summary>
    /// 测试随机文本差分用例
    /// </summary>
    [Fact]
    public void TestTryParse_ULong_RandomText() {
        const string alphabet = "0123456789.,+-xXabc \t";
        var random = new Random( 20261126 );
        Span<char> buffer = stackalloc char[28];
        for ( int i = 0; i < 20_000; i++ ) {
            int length = random.Next( 1, buffer.Length + 1 );
            for ( int j = 0; j < length; j++ )
                buffer[j] = alphabet[random.Next( alphabet.Length )];
            AssertMatchesBcl( new string( buffer.Slice( 0, length ) ) );
        }
    }

    /// <summary>
    /// 测试随机合法 ulong 文本差分用例
    /// </summary>
    [Fact]
    public void TestTryParse_ULong_RandomValid() {
        var random = new Random( 20261127 );
        Span<char> buffer = stackalloc char[48];
        for ( int i = 0; i < 20_000; i++ ) {
            int length = 0;
            if ( random.Next( 3 ) == 0 )
                buffer[length++] = random.Next( 2 ) == 0 ? '+' : '-';
            int digitCount = random.Next( 1, 22 );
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
    public void TestTryParse_ULong_IsCleanSemantics() {
        string[] rawCases = [
            "1234567890", "+1234567890", "-0", "-1", "18446744073709551615",
            "18,446,744,073,709,551,615", "19,999,999,999,999,999,999", "18446744073709551616", "-1,23",
            "1234567890.45", "-123.45", "0x7FFFFFFFFFFFFFFF", "0xFFFFFFFFFFFFFFFF",
            "0x10000000000000000", " 1234567890 ", "\t1234567890\n", "",
            "abc", "1.2.3", "1234567890abc", "0",
        ];
        foreach ( string text in rawCases )
            AssertMatchesRaw( text );
        Assert.True( CharSpanParser.TryParse<ulong>( "\"123\"".AsSpan(), true, out ulong quoted ) );
        Assert.Equal( 123UL, quoted );
        Assert.False( CharSpanParser.TryParse<ulong>( "\"123\"".AsSpan(), false, out ulong unclean ) );
        Assert.Equal( default(ulong), unclean );
        Assert.True( ByteSpanParser.TryParse<ulong>( ToUtf8( "\"123\"" ), true, out ulong quotedByte ) );
        Assert.Equal( 123UL, quotedByte );
        Assert.False( ByteSpanParser.TryParse<ulong>( ToUtf8( "\"123\"" ), false, out ulong uncleanByte ) );
        Assert.Equal( default(ulong), uncleanByte );
    }

    #endregion
}
