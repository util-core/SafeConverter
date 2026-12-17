namespace SafeConverter;

/// <summary>
/// decimal 文本解析集成与差分测试
/// </summary>
public class DecimalParserTest {

    #region 测试初始化

    /// <summary>
    /// 与生产代码一致的解析样式
    /// </summary>
    private const NumberStyles Style = NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign | NumberStyles.AllowThousands;

    /// <summary>
    /// 与 BCL 位级比较字符与 UTF-8 入口
    /// </summary>
    private static void AssertMatchesBcl( string text ) {
        ReadOnlySpan<char> clean = SpanCleaner.Clean( text.AsSpan() );
        bool expectedOk = decimal.TryParse( clean, Style, CultureInfo.InvariantCulture, out decimal expected );
        bool charOk = CharSpanParser.TryParse<decimal>( text.AsSpan(), out decimal charResult );
        bool byteOk = ByteSpanParser.TryParse<decimal>( Encoding.UTF8.GetBytes( text ), out decimal byteResult );
        Assert.Equal( expectedOk, charOk );
        Assert.Equal( expectedOk, byteOk );
        if ( expectedOk ) {
            Assert.Equal( decimal.GetBits( expected ), decimal.GetBits( charResult ) );
            Assert.Equal( decimal.GetBits( expected ), decimal.GetBits( byteResult ) );
        }
    }

    #endregion

    #region TryParseDecimal

    /// <summary>
    /// 测试 decimal 直调入口的空输入、不清洗与三态路由
    /// </summary>
    [Fact]
    public void TestTryParseDecimal_DirectEntries() {
        Assert.False( CharSpanParser.TryParseDecimal( (string)null, out decimal nullResult ) );
        Assert.Equal( 0m, nullResult );
        Assert.False( CharSpanParser.TryParseDecimal( string.Empty, out decimal emptyResult ) );
        Assert.Equal( 0m, emptyResult );
        Assert.False( CharSpanParser.TryParseDecimal( "   ", out decimal whitespaceResult ) );
        Assert.Equal( 0m, whitespaceResult );
        Assert.False( CharSpanParser.TryParseDecimal( "abc", out decimal invalidResult ) );
        Assert.Equal( 0m, invalidResult );
        Assert.False( CharSpanParser.TryParseDecimal( "79228162514264337593543950336", out decimal overflowResult ) );
        Assert.Equal( 0m, overflowResult );

        Assert.False( CharSpanParser.TryParseDecimal( " 123.45 ", out decimal unclean ) );
        Assert.Equal( 0m, unclean );
        Assert.False( CharSpanParser.TryParseDecimal( "\"123.45\"", out decimal quoted ) );
        Assert.Equal( 0m, quoted );
        Assert.True( CharSpanParser.TryParseDecimal( "123.45", out decimal direct ) );
        Assert.Equal( 123.45m, direct );

        Assert.True( CharSpanParser.TryParse<decimal>( " 123.45 ", out decimal cleaned ) );
        Assert.Equal( 123.45m, cleaned );
        Assert.True( CharSpanParser.TryParse<decimal>( "\"123.45\"", out decimal unquoted ) );
        Assert.Equal( 123.45m, unquoted );
        Assert.True( CharSpanParser.TryParseDecimal( "-0.0", out decimal negativeZero ) );
        Assert.Equal( 0m, negativeZero );
        Assert.True( decimal.IsNegative( negativeZero ) );

        // 29 位小数经 Fallback 舍入,必须与 BCL 位级一致
        const string roundText = "0.12345678901234567890123456789";
        Assert.True( CharSpanParser.TryParseDecimal( roundText, out decimal rounded ) );
        Assert.True( decimal.TryParse( roundText, Style, CultureInfo.InvariantCulture, out decimal expectedRound ) );
        Assert.Equal( decimal.GetBits( expectedRound ), decimal.GetBits( rounded ) );

        // span 重载与 string 重载同语义
        Assert.False( CharSpanParser.TryParseDecimal( ReadOnlySpan<char>.Empty, out decimal spanEmpty ) );
        Assert.Equal( 0m, spanEmpty );
        Assert.False( CharSpanParser.TryParseDecimal( " 123.45 ".AsSpan(), out decimal spanUnclean ) );
        Assert.Equal( 0m, spanUnclean );
        Assert.True( CharSpanParser.TryParse<decimal>( " 123.45 ".AsSpan(), out decimal spanCleaned ) );
        Assert.Equal( cleaned, spanCleaned );
        Assert.False( CharSpanParser.TryParseDecimal( "   ".AsSpan(), out decimal spanWhitespace ) );
        Assert.Equal( 0m, spanWhitespace );
        Assert.False( CharSpanParser.TryParseDecimal( "79228162514264337593543950336".AsSpan(), out decimal spanOverflow ) );
        Assert.Equal( 0m, spanOverflow );

        // 直调入口与泛型入口清洗结果一致
        Assert.True( CharSpanParser.TryParse<decimal>( " 123.45 ".AsSpan(), out decimal generic ) );
        Assert.Equal( cleaned, generic );
    }

    #endregion

    #region TryParse

    /// <summary>
    /// 测试 scale、符号零与边界值位级一致
    /// </summary>
    [Fact]
    public void TestTryParse_Decimal_BitExact() {
        string[] cases = [
            "0", "0.0", "0.0000", "1.2300", "-0.0", "-0.0000", "+5.", ".5", "-.5",
            "12345.678", "-12345.678", "1,234.56", "123,", "1,,2", "1,2,3",
            "0000000000000000000000000000000000001",
            "79228162514264337593543950335",
            "-79228162514264337593543950335",
            "00079228162514264337593543950335",
            "7.9228162514264337593543950335",
            "999999999999999999",
            "9999999999999999999",
            "18446744073709551615",
            "18446744073709551616",
            "1000000000000000000",
            "99999999999999999999",
            "0.1234567890123456789012345678",
            "0.12345678901234567890123456789",
            "79228162514264337593543950335.0",
            "79228162514264337593543950336",
            "-79228162514264337593543950336",
            "1.23E5", ",123", "1.2.3", "1.2,3", "abc", "", " ", "\"123.45\"",
        ];
        foreach ( string text in cases )
            AssertMatchesBcl( text );
    }

    /// <summary>
    /// 测试 decimal 跳过清洗时按原文解析
    /// </summary>
    [Fact]
    public void TestTryParse_Decimal_Unclean() {
        string[] dirtyCases = [ " 123.45 ", "\"123.45\"", "\t-0.6\n", " 1,234.56 " ];
        foreach ( string text in dirtyCases ) {
            ReadOnlySpan<char> clean = SpanCleaner.Clean( text.AsSpan() );
            Assert.True( decimal.TryParse( clean, Style, CultureInfo.InvariantCulture, out decimal expected ) );
            Assert.True( CharSpanParser.TryParse<decimal>( text.AsSpan(), out decimal charCleaned ) );
            Assert.Equal( decimal.GetBits( expected ), decimal.GetBits( charCleaned ) );
            Assert.True( ByteSpanParser.TryParse<decimal>( Encoding.UTF8.GetBytes( text ), out decimal byteCleaned ) );
            Assert.Equal( decimal.GetBits( expected ), decimal.GetBits( byteCleaned ) );

            // 跳过清洗后原文含空白或引号,快路径判 Invalid 且与 BCL 原文一致
            Assert.False( CharSpanParser.TryParse<decimal>( text.AsSpan(), false, out decimal charRaw ) );
            Assert.Equal( 0m, charRaw );
            Assert.False( ByteSpanParser.TryParse<decimal>( Encoding.UTF8.GetBytes( text ), false, out decimal byteRaw ) );
            Assert.Equal( 0m, byteRaw );
            Assert.False( decimal.TryParse( text.AsSpan(), Style, CultureInfo.InvariantCulture, out _ ) );
        }

        // 干净输入跳过清洗仍成功
        Assert.True( CharSpanParser.TryParse<decimal>( "123.45".AsSpan(), false, out decimal charPlain ) );
        Assert.Equal( 123.45m, charPlain );
        Assert.True( ByteSpanParser.TryParse<decimal>( "123.45"u8, false, out decimal bytePlain ) );
        Assert.Equal( 123.45m, bytePlain );

        // 可空目标同样受 isClean 影响
        Assert.True( CharSpanParser.TryParse<decimal?>( " 123.45 ".AsSpan(), out decimal? charNullable ) );
        Assert.Equal( 123.45m, charNullable );
        Assert.False( CharSpanParser.TryParse<decimal?>( " 123.45 ".AsSpan(), false, out decimal? charNullableRaw ) );
        Assert.Null( charNullableRaw );
        Assert.False( ByteSpanParser.TryParse<decimal?>( " 123.45 "u8, false, out decimal? byteNullableRaw ) );
        Assert.Null( byteNullableRaw );
    }

    /// <summary>
    /// 随机数字文本与 BCL 的完整语义差分
    /// </summary>
    [Fact]
    public void TestTryParse_Decimal_RandomText() {
        const string alphabet = "0123456789.,+-eEabcX\"' \t\uFEFF";
        var random = new Random( 20261121 );
        Span<char> buffer = stackalloc char[48];
        for ( int i = 0; i < 20_000; i++ ) {
            int length = random.Next( 1, buffer.Length + 1 );
            for ( int j = 0; j < length; j++ )
                buffer[j] = alphabet[random.Next( alphabet.Length )];
            AssertMatchesBcl( new string( buffer.Slice( 0, length ) ) );
        }
    }

    /// <summary>
    /// 随机合法 decimal 文本与 BCL 位级差分
    /// </summary>
    [Fact]
    public void TestTryParse_Decimal_RandomValid() {
        var random = new Random( 20261122 );
        Span<char> buffer = stackalloc char[96];
        for ( int i = 0; i < 20_000; i++ ) {
            int length = 0;
            if ( random.Next( 2 ) == 0 )
                buffer[length++] = random.Next( 2 ) == 0 ? '-' : '+';
            int integerDigits = random.Next( 0, 30 );
            for ( int j = 0; j < integerDigits; j++ ) {
                buffer[length++] = (char)('0' + random.Next( 10 ));
                if ( random.Next( 5 ) == 0 )
                    buffer[length++] = ',';
            }
            int fractionDigits = random.Next( 0, 30 );
            if ( fractionDigits > 0 || random.Next( 4 ) == 0 )
                buffer[length++] = '.';
            for ( int j = 0; j < fractionDigits; j++ )
                buffer[length++] = (char)('0' + random.Next( 10 ));
            AssertMatchesBcl( new string( buffer.Slice( 0, length ) ) );
        }
    }

    #endregion
}
