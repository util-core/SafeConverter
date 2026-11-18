namespace SafeConverter;

/// <summary>
/// float 文本解析位级差分测试:与 BCL 解析结果逐位一致
/// </summary>
[Collection( "ZeroAllocation" )]
public class FloatParserDifferentialTest {

    #region 测试初始化

    /// <summary>
    /// BCL 参考解析
    /// </summary>
    private static bool TryParseReference( string text, out float expected ) {
        return float.TryParse( text, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out expected );
    }

    /// <summary>
    /// 断言清洗后的字符与 UTF-8 入口与 BCL 位级一致
    /// </summary>
    private static void AssertMatchesBcl( string text ) {
        string cleaned = SpanCleaner.Clean( text.AsSpan() ).ToString();
        bool expectedOk = TryParseReference( cleaned, out float expected );
        bool charOk = CharSpanParser.TryParse<float>( text.AsSpan(), out float charValue );
        bool byteOk = ByteSpanParser.TryParse<float>( ToUtf8( text ), out float byteValue );
        Assert.True( expectedOk == charOk, $"Char 结果不一致: '{text}'" );
        Assert.True( expectedOk == byteOk, $"Byte 结果不一致: '{text}'" );
        if ( expectedOk == false ) {
            Assert.Equal( 0, BitConverter.SingleToInt32Bits( charValue ) );
            Assert.Equal( 0, BitConverter.SingleToInt32Bits( byteValue ) );
            return;
        }
        Assert.Equal( BitConverter.SingleToInt32Bits( expected ), BitConverter.SingleToInt32Bits( charValue ) );
        Assert.Equal( BitConverter.SingleToInt32Bits( expected ), BitConverter.SingleToInt32Bits( byteValue ) );
    }

    /// <summary>
    /// 断言不清洗入口与原始文本的 BCL 语义一致,参考实现不经 SpanCleaner
    /// </summary>
    private static void AssertMatchesRaw( string text ) {
        bool expectedOk = TryParseReference( text, out float expected );
        bool charOk = CharSpanParser.TryParse<float>( text.AsSpan(), false, out float charValue );
        bool byteOk = ByteSpanParser.TryParse<float>( ToUtf8( text ), false, out float byteValue );
        Assert.True( expectedOk == charOk, $"Char 不清洗结果不一致: '{text}'" );
        Assert.True( expectedOk == byteOk, $"Byte 不清洗结果不一致: '{text}'" );
        if ( expectedOk == false ) {
            Assert.Equal( 0, BitConverter.SingleToInt32Bits( charValue ) );
            Assert.Equal( 0, BitConverter.SingleToInt32Bits( byteValue ) );
            return;
        }
        Assert.Equal( BitConverter.SingleToInt32Bits( expected ), BitConverter.SingleToInt32Bits( charValue ) );
        Assert.Equal( BitConverter.SingleToInt32Bits( expected ), BitConverter.SingleToInt32Bits( byteValue ) );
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
    public void TestTryParse_Float_RandomText() {
        const string alphabet = "0123456789.,+-eEabc \t";
        var random = new Random( 20261128 );
        Span<char> buffer = stackalloc char[24];
        for ( int i = 0; i < 20_000; i++ ) {
            int length = random.Next( 1, buffer.Length + 1 );
            for ( int j = 0; j < length; j++ )
                buffer[j] = alphabet[random.Next( alphabet.Length )];
            AssertMatchesBcl( new string( buffer.Slice( 0, length ) ) );
        }
    }

    /// <summary>
    /// 测试随机简单十进制差分用例
    /// </summary>
    [Fact]
    public void TestTryParse_Float_RandomSimple() {
        var random = new Random( 20261129 );
        Span<char> buffer = stackalloc char[32];
        for ( int i = 0; i < 20_000; i++ ) {
            int length = 0;
            if ( random.Next( 3 ) == 0 )
                buffer[length++] = random.Next( 2 ) == 0 ? '+' : '-';
            int digitCount = random.Next( 1, 9 );
            for ( int j = 0; j < digitCount; j++ ) {
                buffer[length++] = (char)( '0' + random.Next( 10 ) );
                if ( random.Next( 5 ) == 0 && j < digitCount - 1 )
                    buffer[length++] = ',';
            }
            if ( random.Next( 2 ) == 0 ) {
                buffer[length++] = '.';
                int fractionDigits = random.Next( 0, 11 );
                for ( int j = 0; j < fractionDigits; j++ )
                    buffer[length++] = (char)( '0' + random.Next( 10 ) );
            }
            AssertMatchesBcl( new string( buffer.Slice( 0, length ) ) );
        }
    }

    /// <summary>
    /// 测试随机长尾十进制差分用例
    /// </summary>
    [Fact]
    public void TestTryParse_Float_RandomWide() {
        var random = new Random( 20261130 );
        Span<char> buffer = stackalloc char[48];
        for ( int i = 0; i < 20_000; i++ ) {
            int length = 0;
            if ( random.Next( 2 ) == 0 )
                buffer[length++] = random.Next( 2 ) == 0 ? '+' : '-';
            int digitCount = random.Next( 1, 21 );
            for ( int j = 0; j < digitCount; j++ ) {
                buffer[length++] = (char)( '0' + random.Next( 10 ) );
                if ( random.Next( 5 ) == 0 && j < digitCount - 1 )
                    buffer[length++] = ',';
            }
            if ( random.Next( 3 ) == 0 ) {
                buffer[length++] = '.';
                int fractionDigits = random.Next( 0, 16 );
                for ( int j = 0; j < fractionDigits; j++ )
                    buffer[length++] = (char)( '0' + random.Next( 10 ) );
            }
            AssertMatchesBcl( new string( buffer.Slice( 0, length ) ) );
        }
    }

    /// <summary>
    /// 测试边界与非法形状的位级一致性与清洗两态
    /// </summary>
    [Fact]
    public void TestTryParse_Float_Boundaries() {
        string[] cases = [
            "0", "-0", "+0", "0.0", "-0.0", "0.0000000000", "-0.0000000000",
            "0.1", "-0.1", "1.5", "123.456", "-99.99", "0.0001", "0.0000000001",
            "0.00000000001", "16777215", "16777216", "16777217", "16777215.5",
            "16777215.9", "16777216.1", "1234567.8", "12345678.9",
            "1,234.5", "12,345.678", "1,,2", "123,", "0,000.5",
            "3.4028235E+38", "-3.4028235E+38", "3.4028236E+38",
            "1.17549435E-38", "1e-45", "1e-46", "NaN", "Infinity", "-Infinity",
            "1.2.3", "abc", "", " ", "1.", ".5", "-.5", "+.5", "1,2,3.4",
            "\"123.45\"", " 123.45 ", "\t123.45\n",
        ];
        foreach ( string text in cases ) {
            AssertMatchesBcl( text );
            AssertMatchesRaw( text );
        }
        Assert.True( CharSpanParser.TryParse<float>( "\"123.45\"".AsSpan(), true, out float quoted ) );
        Assert.Equal( 123.45f, quoted );
        Assert.False( CharSpanParser.TryParse<float>( "\"123.45\"".AsSpan(), false, out float unclean ) );
        Assert.Equal( 0, BitConverter.SingleToInt32Bits( unclean ) );
    }

    /// <summary>
    /// 测试随机文本与简单十进制不清洗入口的原始文本位级一致
    /// </summary>
    [Fact]
    public void TestTryParse_Float_RandomRaw() {
        const string alphabet = "0123456789.,+-eEabc \t";
        var random = new Random( 20261205 );
        Span<char> buffer = stackalloc char[24];
        for ( int i = 0; i < 20_000; i++ ) {
            int length = random.Next( 1, buffer.Length + 1 );
            for ( int j = 0; j < length; j++ )
                buffer[j] = alphabet[random.Next( alphabet.Length )];
            AssertMatchesRaw( new string( buffer.Slice( 0, length ) ) );
        }
        Span<char> simple = stackalloc char[24];
        for ( int i = 0; i < 20_000; i++ ) {
            int length = random.Next( 1, 9 );
            for ( int j = 0; j < length; j++ )
                simple[j] = (char)( '0' + random.Next( 10 ) );
            if ( random.Next( 2 ) == 0 )
                simple[random.Next( length )] = '.';
            AssertMatchesRaw( new string( simple.Slice( 0, length ) ) );
        }
    }

    #endregion
}
