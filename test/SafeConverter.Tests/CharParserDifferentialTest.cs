namespace SafeConverter;

/// <summary>
/// char 文本解析差分测试:UTF-8 解码与旧 GetChars 语义逐位一致
/// </summary>
[Collection( "ZeroAllocation" )]
public class CharParserDifferentialTest {

    #region 测试初始化

    /// <summary>
    /// 旧字节实现参考语义:长度门、ASCII 直通、GetChars 后要求单个字符
    /// </summary>
    private static bool TryParseByteReference( ReadOnlySpan<byte> utf8, out char expected ) {
        expected = default;
        if ( utf8.Length > 3 )
            return false;
        if ( utf8.Length == 1 && utf8[0] <= 0x7F ) {
            expected = (char)utf8[0];
            return true;
        }
        Span<char> buffer = stackalloc char[utf8.Length];
        int written = Encoding.UTF8.GetChars( utf8, buffer );
        if ( written != 1 )
            return false;
        expected = buffer[0];
        return true;
    }

    /// <summary>
    /// 断言字节入口与旧 UTF-8 解码语义一致
    /// </summary>
    private static void AssertByteMatchesReference( ReadOnlySpan<byte> utf8 ) {
        bool expectedOk = TryParseByteReference( utf8, out char expected );
        bool actualOk = ByteSpanParser.TryParse<char>( utf8, false, out char actual );
        Assert.True( expectedOk == actualOk, $"结果不一致: {Convert.ToHexString( utf8 )}" );
        if ( expectedOk )
            Assert.Equal( expected, actual );
        else
            Assert.Equal( default, actual );
    }

    /// <summary>
    /// 断言字符入口与长度 1 语义一致
    /// </summary>
    private static void AssertCharMatchesReference( string text ) {
        string cleaned = SpanCleaner.Clean( text.AsSpan() ).ToString();
        bool expectedOk = cleaned.Length == 1;
        bool actualOk = CharSpanParser.TryParse<char>( text.AsSpan(), out char actual );
        Assert.True( expectedOk == actualOk, $"Char 结果不一致: '{text}'" );
        if ( expectedOk )
            Assert.Equal( cleaned[0], actual );
        else
            Assert.Equal( default, actual );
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
    /// 测试随机字节序列与旧 UTF-8 解码语义一致
    /// </summary>
    [Fact]
    public void TestTryParse_Char_RandomBytes() {
        var random = new Random( 20261201 );
        for ( int i = 0; i < 20_000; i++ ) {
            byte[] bytes = new byte[random.Next( 0, 7 )];
            random.NextBytes( bytes );
            AssertByteMatchesReference( bytes );
        }
    }

    /// <summary>
    /// 测试随机 Unicode 标量与代理项输入
    /// </summary>
    [Fact]
    public void TestTryParse_Char_RandomUnicode() {
        var random = new Random( 20261202 );
        for ( int i = 0; i < 20_000; i++ ) {
            int length = random.Next( 0, 3 );
            var chars = new char[length];
            for ( int j = 0; j < length; j++ )
                chars[j] = (char)random.Next( 0x10000 );
            string text = new string( chars );
            byte[] utf8 = ToUtf8( text );
            AssertByteMatchesReference( utf8 );
            AssertCharMatchesReference( text );
        }
    }

    /// <summary>
    /// 测试边界形状、截断与非法 UTF-8
    /// </summary>
    [Fact]
    public void TestTryParse_Char_Boundaries() {
        string[] charCases = [
            "A", "5", "!", "é", "中", "\uFFFD", "\u07FF", "\u0800", "\uFFFF",
            "\uD800", "\uDFFF", "ab", "  A ", "\"A\"", "", " ", "\t",
        ];
        foreach ( string text in charCases )
            AssertCharMatchesReference( text );

        byte[][] byteCases = [
            [],
            [ 0x41 ], [ 0x00 ], [ 0x7F ], [ 0x80 ], [ 0xC2 ], [ 0xFF ],
            [ 0xC3, 0xA9 ], [ 0xC2, 0x80 ], [ 0xC2, 0xBF ], [ 0xC0, 0x80 ],
            [ 0xC1, 0xBF ], [ 0xC3 ], [ 0xC3, 0x41 ],
            [ 0xE4, 0xB8, 0xAD ], [ 0xE0, 0xA0, 0x80 ], [ 0xE0, 0x80, 0x80 ],
            [ 0xED, 0xA0, 0x80 ], [ 0xED, 0x9F, 0xBF ], [ 0xEF, 0xBF, 0xBD ],
            [ 0xE4, 0xB8 ], [ 0xE4, 0xB8, 0x41 ], [ 0xF0, 0x9F, 0x98, 0x80 ],
            [ 0xF0, 0x9F, 0x98 ], [ 0xF0, 0x90, 0x80, 0x80 ], [ 0xF4, 0x8F, 0xBF, 0xBF ],
            [ 0x41, 0x42 ], [ 0x41, 0xC3, 0xA9 ], [ 0xEF, 0xBF, 0xBD, 0x41 ],
            [ 0x80, 0x80 ], [ 0xFF, 0xFF ], [ 0xE4, 0xB8, 0xAD, 0x41 ],
        ];
        foreach ( byte[] bytes in byteCases )
            AssertByteMatchesReference( bytes );
    }

    /// <summary>
    /// 测试不清洗入口的引号与空白两态
    /// </summary>
    [Fact]
    public void TestTryParse_Char_IsCleanSemantics() {
        Assert.True( CharSpanParser.TryParse<char>( "\"A\"".AsSpan(), true, out char quoted ) );
        Assert.Equal( 'A', quoted );
        Assert.False( CharSpanParser.TryParse<char>( "\"A\"".AsSpan(), false, out char uncleanQuoted ) );
        Assert.Equal( default, uncleanQuoted );
        Assert.True( CharSpanParser.TryParse<char>( "  A ".AsSpan(), true, out char spaced ) );
        Assert.Equal( 'A', spaced );
        Assert.False( CharSpanParser.TryParse<char>( "  A ".AsSpan(), false, out char uncleanSpaced ) );
        Assert.Equal( default, uncleanSpaced );
        Assert.True( ByteSpanParser.TryParse<char>( ToUtf8( " 中 " ), true, out char cjk ) );
        Assert.Equal( '中', cjk );
        Assert.False( ByteSpanParser.TryParse<char>( ToUtf8( " 中 " ), false, out char uncleanCjk ) );
        Assert.Equal( default, uncleanCjk );
    }

    #endregion
}
