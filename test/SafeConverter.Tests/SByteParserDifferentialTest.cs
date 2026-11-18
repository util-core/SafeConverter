namespace SafeConverter;

/// <summary>
/// sbyte 文本解析随机差分测试:与旧回退链语义逐位一致
/// </summary>
[Collection( "ZeroAllocation" )]
public class SByteParserDifferentialTest {

    #region 测试初始化

    /// <summary>
    /// 旧实现参考语义:BCL 样式解析、0x 前缀十六进制与唯一小数点截断
    /// </summary>
    private static bool TryParseReference( string text, out sbyte expected ) {
        if ( sbyte.TryParse( text, NumberStyles.Integer | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out expected ) )
            return true;
        if ( text.StartsWith( "0x", StringComparison.OrdinalIgnoreCase )
            && sbyte.TryParse( text.AsSpan( 2 ), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out expected ) )
            return true;
        if ( SafeConverter.Internal.AsciiNumberParser.TryGetIntegerPart( text.AsSpan(), out ReadOnlySpan<char> integerPart )
            && sbyte.TryParse( integerPart, NumberStyles.Integer | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out expected ) )
            return true;
        expected = 0;
        return false;
    }

    /// <summary>
    /// 断言清洗后的字符与 UTF-8 入口与旧回退链一致
    /// </summary>
    private static void AssertMatchesBcl( string text ) {
        string cleaned = SpanCleaner.Clean( text.AsSpan() ).ToString();
        bool expectedOk = TryParseReference( cleaned, out sbyte expected );
        bool charOk = CharSpanParser.TryParse<sbyte>( text.AsSpan(), out sbyte charValue );
        bool byteOk = ByteSpanParser.TryParse<sbyte>( Encoding.UTF8.GetBytes( text ), out sbyte byteValue );
        Assert.True( expectedOk == charOk, $"Char 结果不一致: '{text}'" );
        Assert.True( expectedOk == byteOk, $"Byte 结果不一致: '{text}'" );
        if ( expectedOk == false ) {
            Assert.Equal( default(sbyte), charValue );
            Assert.Equal( default(sbyte), byteValue );
            return;
        }
        Assert.Equal( expected, charValue );
        Assert.Equal( expected, byteValue );
    }

    /// <summary>
    /// 断言不清洗入口与原始文本的 BCL 语义一致,参考实现不经 SpanCleaner
    /// </summary>
    private static void AssertMatchesRaw( string text ) {
        bool expectedOk = TryParseReference( text, out sbyte expected );
        bool charOk = CharSpanParser.TryParse<sbyte>( text.AsSpan(), false, out sbyte charValue );
        bool byteOk = ByteSpanParser.TryParse<sbyte>( Encoding.UTF8.GetBytes( text ), false, out sbyte byteValue );
        Assert.True( expectedOk == charOk, $"Char 不清洗结果不一致: '{text}'" );
        Assert.True( expectedOk == byteOk, $"Byte 不清洗结果不一致: '{text}'" );
        if ( expectedOk == false ) {
            Assert.Equal( default(sbyte), charValue );
            Assert.Equal( default(sbyte), byteValue );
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
    public void TestTryParse_SByte_RandomText() {
        const string alphabet = "0123456789.,+-xXabc \t";
        var random = new Random( 20261122 );
        Span<char> buffer = stackalloc char[24];
        for ( int i = 0; i < 20_000; i++ ) {
            int length = random.Next( 1, buffer.Length + 1 );
            for ( int j = 0; j < length; j++ )
                buffer[j] = alphabet[random.Next( alphabet.Length )];
            AssertMatchesBcl( new string( buffer.Slice( 0, length ) ) );
        }
    }

    /// <summary>
    /// 测试随机合法 sbyte 文本差分用例
    /// </summary>
    [Fact]
    public void TestTryParse_SByte_RandomValid() {
        var random = new Random( 20261123 );
        Span<char> buffer = stackalloc char[32];
        for ( int i = 0; i < 20_000; i++ ) {
            int length = 0;
            if ( random.Next( 3 ) == 0 )
                buffer[length++] = random.Next( 2 ) == 0 ? '+' : '-';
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
    public void TestTryParse_SByte_IsCleanSemantics() {
        string[] rawCases = [
            "123", "+123", "-0", "-128", "-123", "0,127", "0,128", "-0,128",
            "1,234", "-1,23", "123.45", "-123.45", "0x7F", "0x80", "0x100",
            " 123 ", "\t123\n", "", "abc", "128", "-129", "1.2.3", "123abc", "127",
        ];
        foreach ( string text in rawCases )
            AssertMatchesRaw( text );
        Assert.True( CharSpanParser.TryParse<sbyte>( "\"123\"".AsSpan(), true, out sbyte quoted ) );
        Assert.Equal( (sbyte)123, quoted );
        Assert.False( CharSpanParser.TryParse<sbyte>( "\"123\"".AsSpan(), false, out sbyte unclean ) );
        Assert.Equal( default(sbyte), unclean );
        Assert.True( ByteSpanParser.TryParse<sbyte>( ToUtf8( "\"123\"" ), true, out sbyte quotedByte ) );
        Assert.Equal( (sbyte)123, quotedByte );
        Assert.False( ByteSpanParser.TryParse<sbyte>( ToUtf8( "\"123\"" ), false, out sbyte uncleanByte ) );
        Assert.Equal( default(sbyte), uncleanByte );
    }

    #endregion
}
