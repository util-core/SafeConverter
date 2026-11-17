namespace SafeConverter;

/// <summary>
/// string 目标解析测试
/// </summary>
public class StringParserTest {

    #region 测试初始化

    /// <summary>
    /// 是否会被 SpanCleaner 处理的边界字符
    /// </summary>
    private static bool IsCleanable( char c ) {
        return c == ' ' || c == '\t' || c == '\n' || c == '\r' || c == '\uFEFF' || c == '"' || c == '\'' || c == '`';
    }

    #endregion

    #region TryParse

    /// <summary>
    /// 测试字符跨度 string 解析:清洗、长文本与 Unicode
    /// </summary>
    [Fact]
    public void TestTryParse_CharSpanString() {
        Assert.False( CharSpanParser.TryParse<string>( ReadOnlySpan<char>.Empty, out string empty ) );
        Assert.Null( empty );
        Assert.False( CharSpanParser.TryParse<string>( "   ".AsSpan(), out string whitespace ) );
        Assert.Null( whitespace );

        Assert.True( CharSpanParser.TryParse<string>( "  abc  ".AsSpan(), out string cleaned ) );
        Assert.Equal( "abc", cleaned );
        Assert.True( CharSpanParser.TryParse<string>( "\"abc\"".AsSpan(), out string unquoted ) );
        Assert.Equal( "abc", unquoted );
        Assert.True( CharSpanParser.TryParse<string>( "  a b  ".AsSpan(), out string internalSpace ) );
        Assert.Equal( "a b", internalSpace );

        Assert.True( CharSpanParser.TryParse<string>( "  a b  ".AsSpan(), false, out string raw ) );
        Assert.Equal( "  a b  ", raw );

        string unicode = "你好，世界 😀";
        Assert.True( CharSpanParser.TryParse<string>( unicode.AsSpan(), out string unicodeResult ) );
        Assert.Equal( unicode, unicodeResult );

        string longText = new string( 'x', 300 ) + "你好";
        Assert.True( CharSpanParser.TryParse<string>( longText.AsSpan(), out string longResult ) );
        Assert.Equal( longText, longResult );
    }

    /// <summary>
    /// 测试 UTF-8 string 解析:ASCII、Unicode、长文本与清洗
    /// </summary>
    [Fact]
    public void TestTryParse_ByteSpanString() {
        Assert.False( ByteSpanParser.TryParse<string>( ReadOnlySpan<byte>.Empty, out string empty ) );
        Assert.Null( empty );
        Assert.False( ByteSpanParser.TryParse<string>( "   "u8, out string whitespace ) );
        Assert.Null( whitespace );

        Assert.True( ByteSpanParser.TryParse<string>( "  abc  "u8, out string cleaned ) );
        Assert.Equal( "abc", cleaned );
        Assert.True( ByteSpanParser.TryParse<string>( "\"abc\""u8, out string unquoted ) );
        Assert.Equal( "abc", unquoted );

        string unicode = "你好，世界 😀";
        byte[] utf8 = Encoding.UTF8.GetBytes( unicode );
        Assert.True( ByteSpanParser.TryParse<string>( utf8, out string unicodeResult ) );
        Assert.Equal( unicode, unicodeResult );

        string longText = new string( 'x', 300 ) + "你好";
        byte[] longUtf8 = Encoding.UTF8.GetBytes( longText );
        Assert.True( ByteSpanParser.TryParse<string>( longUtf8, out string longResult ) );
        Assert.Equal( longText, longResult );

        string hugeText = new string( 'y', 10_000 );
        Assert.True( ByteSpanParser.TryParse<string>( Encoding.UTF8.GetBytes( hugeText ), out string hugeResult ) );
        Assert.Equal( hugeText, hugeResult );
    }

    /// <summary>
    /// 测试 UTF-8 string 解析跳过清洗
    /// </summary>
    [Fact]
    public void TestTryParse_ByteSpanString_Unclean() {
        Assert.True( ByteSpanParser.TryParse<string>( "  a b  "u8, false, out string raw ) );
        Assert.Equal( "  a b  ", raw );
        Assert.True( ByteSpanParser.TryParse<string>( "\"abc\""u8, false, out string quoted ) );
        Assert.Equal( "\"abc\"", quoted );

        Assert.True( ByteSpanParser.TryParse<string>( "   "u8, false, out string whitespace ) );
        Assert.Equal( "   ", whitespace );
        Assert.False( ByteSpanParser.TryParse<string>( "   "u8, out string cleaned ) );
        Assert.Null( cleaned );
        Assert.False( ByteSpanParser.TryParse<string>( ReadOnlySpan<byte>.Empty, false, out string empty ) );
        Assert.Null( empty );
    }

    /// <summary>
    /// 测试 string 目标的引号变体与清洗顺序
    /// </summary>
    [Fact]
    public void TestTryParse_String_QuoteVariants() {
        ( string Input, string Expected )[] cases = [
            ( "'abc'", "abc" ),
            ( "`abc`", "abc" ),
            ( "  ' abc '  ", "abc" ),
            ( "\"'abc'\"", "'abc'" ),
            ( "\"abc", "\"abc" ),
            ( "abc\"", "abc\"" ),
            ( "'abc\"", "'abc\"" ),
        ];
        foreach ( var item in cases ) {
            Assert.True( CharSpanParser.TryParse<string>( item.Input.AsSpan(), out string charResult ) );
            Assert.Equal( item.Expected, charResult );
            Assert.True( ByteSpanParser.TryParse<string>( Encoding.UTF8.GetBytes( item.Input ), out string byteResult ) );
            Assert.Equal( item.Expected, byteResult );
        }

        Assert.False( CharSpanParser.TryParse<string>( "\"\"".AsSpan(), out string charEmpty ) );
        Assert.Null( charEmpty );
        Assert.False( ByteSpanParser.TryParse<string>( "\"\""u8, out string byteEmpty ) );
        Assert.Null( byteEmpty );
    }

    /// <summary>
    /// 测试 string 目标的 BOM 首尾清洗与直接入口差异
    /// </summary>
    [Fact]
    public void TestTryParse_String_Bom() {
        string[] cases = [ "\uFEFFabc", "abc\uFEFF", "\uFEFFabc\uFEFF", " \uFEFF abc \uFEFF " ];
        foreach ( string input in cases ) {
            Assert.True( CharSpanParser.TryParse<string>( input.AsSpan(), out string charResult ) );
            Assert.Equal( "abc", charResult );
            Assert.True( ByteSpanParser.TryParse<string>( Encoding.UTF8.GetBytes( input ), out string byteResult ) );
            Assert.Equal( "abc", byteResult );
        }

        string inner = "a\uFEFFb";
        Assert.True( CharSpanParser.TryParse<string>( inner.AsSpan(), out string innerChar ) );
        Assert.Equal( inner, innerChar );
        Assert.True( ByteSpanParser.TryParse<string>( Encoding.UTF8.GetBytes( inner ), out string innerByte ) );
        Assert.Equal( inner, innerByte );

        byte[] bomPrefixed = [ 0xEF, 0xBB, 0xBF, (byte)'a' ];
        Assert.True( ByteSpanParser.TryParseString<string>( bomPrefixed, out string direct ) );
        Assert.Equal( "\uFEFFa", direct );
        Assert.True( ByteSpanParser.TryParse<string>( bomPrefixed, out string cleaned ) );
        Assert.Equal( "a", cleaned );
    }

    /// <summary>
    /// 测试 string 目标的空白字符全集与超过两个的连续空白
    /// </summary>
    [Fact]
    public void TestTryParse_String_WhitespaceSet() {
        string[] cases = [
            "\t\n\r   abc   \r\n\t",
            "     abc     ",
            " \t ' abc ' \n ",
            "\uFEFF\t\n abc \r\n\uFEFF",
        ];
        foreach ( string input in cases ) {
            Assert.True( CharSpanParser.TryParse<string>( input.AsSpan(), out string charResult ) );
            Assert.Equal( "abc", charResult );
            Assert.True( ByteSpanParser.TryParse<string>( Encoding.UTF8.GetBytes( input ), out string byteResult ) );
            Assert.Equal( "abc", byteResult );
        }

        string padded = "      abc      ";
        Assert.True( CharSpanParser.TryParse<string>( padded.AsSpan(), out string paddedChar ) );
        Assert.Equal( "abc", paddedChar );
        Assert.True( ByteSpanParser.TryParse<string>( Encoding.UTF8.GetBytes( padded ), out string paddedByte ) );
        Assert.Equal( "abc", paddedByte );
    }

    /// <summary>
    /// 测试 string 目标的 256 字节分界与多字节输入
    /// </summary>
    [Fact]
    public void TestTryParse_String_LengthBoundaries() {
        int[] lengths = [ 1, 2, 255, 256, 257, 511, 512, 1_024 ];
        foreach ( int length in lengths ) {
            string text = new string( 'x', length );
            Assert.True( CharSpanParser.TryParse<string>( text.AsSpan(), out string charResult ) );
            Assert.Equal( text, charResult );
            Assert.True( ByteSpanParser.TryParse<string>( Encoding.UTF8.GetBytes( text ), out string byteResult ) );
            Assert.Equal( text, byteResult );
        }

        string padded = "  " + new string( 'x', 256 ) + "  ";
        Assert.True( ByteSpanParser.TryParse<string>( Encoding.UTF8.GetBytes( padded ), out string paddedResult ) );
        Assert.Equal( new string( 'x', 256 ), paddedResult );

        string cjk = new string( '中', 86 );
        Assert.Equal( 258, Encoding.UTF8.GetByteCount( cjk ) );
        Assert.True( CharSpanParser.TryParse<string>( cjk.AsSpan(), out string cjkChar ) );
        Assert.Equal( cjk, cjkChar );
        Assert.True( ByteSpanParser.TryParse<string>( Encoding.UTF8.GetBytes( cjk ), out string cjkByte ) );
        Assert.Equal( cjk, cjkByte );
    }

    /// <summary>
    /// 测试 object 分发最终兜底返回 string
    /// </summary>
    [Fact]
    public void TestTryParse_Object_StringFallback() {
        Assert.True( CharSpanParser.TryParse<object>( "hello world".AsSpan(), out object charResult ) );
        Assert.IsType<string>( charResult );
        Assert.Equal( "hello world", charResult );
        Assert.True( CharSpanParser.TryParse<object>( "  hello world  ".AsSpan(), out object charCleaned ) );
        Assert.Equal( "hello world", charCleaned );
        Assert.True( CharSpanParser.TryParse<object>( "  hello world  ".AsSpan(), false, out object charRaw ) );
        Assert.Equal( "  hello world  ", charRaw );

        byte[] utf8 = Encoding.UTF8.GetBytes( "  hello world  " );
        Assert.True( ByteSpanParser.TryParse<object>( utf8, out object byteCleaned ) );
        Assert.IsType<string>( byteCleaned );
        Assert.Equal( "hello world", byteCleaned );
        Assert.True( ByteSpanParser.TryParse<object>( utf8, false, out object byteRaw ) );
        Assert.Equal( "  hello world  ", byteRaw );
    }

    /// <summary>
    /// 随机 Unicode 文本的字符/UTF-8 往返一致
    /// </summary>
    [Fact]
    public void TestTryParse_UnicodeRoundTrip() {
        var random = new Random( 20261119 );
        Span<char> buffer = stackalloc char[128];
        for ( int i = 0; i < 2_000; i++ ) {
            int length = random.Next( 1, buffer.Length + 1 );
            for ( int j = 0; j < length; j++ ) {
                int codePoint = random.Next( 0x21, 0x10000 );
                if ( codePoint is >= 0xD800 and <= 0xDFFF )
                    codePoint = 0x4E00;
                char c = (char)codePoint;
                if ( ( j == 0 || j == length - 1 ) && IsCleanable( c ) )
                    c = (char)('A' + random.Next( 26 ));
                buffer[j] = c;
            }
            string text = new string( buffer.Slice( 0, length ) );
            Assert.True( CharSpanParser.TryParse<string>( text.AsSpan(), out string charResult ) );
            Assert.Equal( text, charResult );
            Assert.True( ByteSpanParser.TryParse<string>( Encoding.UTF8.GetBytes( text ), out string byteResult ) );
            Assert.Equal( text, byteResult );
        }
    }

    #endregion

    #region TryParseString

    /// <summary>
    /// 测试直接入口的空输入与类型守卫
    /// </summary>
    [Fact]
    public void TestTryParseString_Direct() {
        Assert.True( ByteSpanParser.TryParseString<string>( ReadOnlySpan<byte>.Empty, out string empty ) );
        Assert.Equal( string.Empty, empty );
        Assert.True( ByteSpanParser.TryParseString<string>( "abc"u8, out string value ) );
        Assert.Equal( "abc", value );
        Assert.False( ByteSpanParser.TryParseString<int>( "1"u8, out _ ) );
        Assert.False( ByteSpanParser.TryParseString<int?>( "1"u8, out _ ) );
        Assert.False( ByteSpanParser.TryParseString<object>( "1"u8, out _ ) );
        Assert.False( ByteSpanParser.TryParseString<byte[]>( "1"u8, out _ ) );
        Assert.False( ByteSpanParser.TryParseString<Guid>( "1"u8, out _ ) );
    }

    /// <summary>
    /// 随机字节的 UTF-8 解码与 BCL 一致(含非法序列替换)
    /// </summary>
    [Fact]
    public void TestTryParse_ByteStringMatchesBcl() {
        var random = new Random( 20261120 );
        for ( int i = 0; i < 5_000; i++ ) {
            byte[] bytes = new byte[random.Next( 1, 512 )];
            random.NextBytes( bytes );
            string expected = Encoding.UTF8.GetString( bytes );
            Assert.True( ByteSpanParser.TryParseString<string>( bytes, out string actual ) );
            Assert.Equal( expected, actual );
        }
    }

    #endregion
}
