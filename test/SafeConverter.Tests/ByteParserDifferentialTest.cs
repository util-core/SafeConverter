namespace SafeConverter;

/// <summary>
/// byte 文本解析随机差分测试:与旧回退链语义逐位一致
/// </summary>
[Collection( "ZeroAllocation" )]
public class ByteParserDifferentialTest {

    #region 测试初始化

    /// <summary>
    /// 旧实现参考语义:BCL 样式解析、0x 前缀十六进制与唯一小数点截断
    /// </summary>
    private static bool TryParseReference( string text, out byte expected ) {
        if ( byte.TryParse( text, NumberStyles.Integer | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out expected ) )
            return true;
        if ( text.StartsWith( "0x", StringComparison.OrdinalIgnoreCase )
            && byte.TryParse( text.AsSpan( 2 ), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out expected ) )
            return true;
        if ( SafeConverter.Internal.AsciiNumberParser.TryGetIntegerPart( text.AsSpan(), out ReadOnlySpan<char> integerPart )
            && byte.TryParse( integerPart, NumberStyles.Integer | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out expected ) )
            return true;
        expected = 0;
        return false;
    }

    /// <summary>
    /// 断言清洗后的字符与 UTF-8 入口与旧回退链一致
    /// </summary>
    private static void AssertMatchesBcl( string text ) {
        string cleaned = SpanCleaner.Clean( text.AsSpan() ).ToString();
        bool expectedOk = TryParseReference( cleaned, out byte expected );
        bool charOk = CharSpanParser.TryParse<byte>( text.AsSpan(), out byte charValue );
        bool byteOk = ByteSpanParser.TryParse<byte>( Encoding.UTF8.GetBytes( text ), out byte byteValue );
        Assert.True( expectedOk == charOk, $"Char 结果不一致: '{text}'" );
        Assert.True( expectedOk == byteOk, $"Byte 结果不一致: '{text}'" );
        if ( expectedOk == false ) {
            Assert.Equal( default(byte), charValue );
            Assert.Equal( default(byte), byteValue );
            return;
        }
        Assert.Equal( expected, charValue );
        Assert.Equal( expected, byteValue );
    }

    /// <summary>
    /// 断言不清洗入口与原始文本的 BCL 语义一致,参考实现不经 SpanCleaner
    /// </summary>
    private static void AssertMatchesRaw( string text ) {
        bool expectedOk = TryParseReference( text, out byte expected );
        bool charOk = CharSpanParser.TryParse<byte>( text.AsSpan(), false, out byte charValue );
        bool byteOk = ByteSpanParser.TryParse<byte>( Encoding.UTF8.GetBytes( text ), false, out byte byteValue );
        Assert.True( expectedOk == charOk, $"Char 不清洗结果不一致: '{text}'" );
        Assert.True( expectedOk == byteOk, $"Byte 不清洗结果不一致: '{text}'" );
        if ( expectedOk == false ) {
            Assert.Equal( default(byte), charValue );
            Assert.Equal( default(byte), byteValue );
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
    public void TestTryParse_Byte_RandomText() {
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
    /// 测试随机合法 byte 文本差分用例
    /// </summary>
    [Fact]
    public void TestTryParse_Byte_RandomValid() {
        var random = new Random( 20261121 );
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
    public void TestTryParse_Byte_IsCleanSemantics() {
        string[] rawCases = [
            "123", "+123", "-0", "-1", "0,255", "2,55", "1,234", "-1,23",
            "123.45", "0xFF", "0x100", " 123 ", "\t123\n", "",
            "abc", "256", "1.2.3", "123abc", "255",
        ];
        foreach ( string text in rawCases )
            AssertMatchesRaw( text );
        Assert.True( CharSpanParser.TryParse<byte>( "\"123\"".AsSpan(), true, out byte quoted ) );
        Assert.Equal( (byte)123, quoted );
        Assert.False( CharSpanParser.TryParse<byte>( "\"123\"".AsSpan(), false, out byte unclean ) );
        Assert.Equal( default(byte), unclean );
        Assert.True( ByteSpanParser.TryParse<byte>( ToUtf8( "\"123\"" ), true, out byte quotedByte ) );
        Assert.Equal( (byte)123, quotedByte );
        Assert.False( ByteSpanParser.TryParse<byte>( ToUtf8( "\"123\"" ), false, out byte uncleanByte ) );
        Assert.Equal( default(byte), uncleanByte );
    }

    #endregion
}
