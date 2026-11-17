namespace SafeConverter.Internal;

/// <summary>
/// Guid 文本快速解析测试
/// </summary>
public class GuidTextParserTest {

    #region 测试初始化

    private const string D = "0f8fad5b-d9cb-469f-a165-70867728950e";
    private const string N = "0f8fad5bd9cb469fa16570867728950e";
    private const string B = "{0f8fad5b-d9cb-469f-a165-70867728950e}";
    private const string P = "(0f8fad5b-d9cb-469f-a165-70867728950e)";
    private const string X = "{0x0f8fad5b,0xd9cb,0x469f,{0xa1,0x65,0x70,0x86,0x77,0x28,0x95,0x0e}}";

    /// <summary>
    /// 把文本转为 UTF-8 字节
    /// </summary>
    private static byte[] ToUtf8( string value ) {
        return Encoding.UTF8.GetBytes( value );
    }

    /// <summary>
    /// 断言字符与 UTF-8 解析结果一致
    /// </summary>
    private static void AssertParse( string text, Guid expected, bool expectedOk = true ) {
        bool charOk = GuidTextParser.TryParse( text.AsSpan(), out Guid charResult );
        bool byteOk = GuidTextParser.TryParse( ToUtf8( text ), out Guid byteResult );
        Assert.Equal( expectedOk, charOk );
        Assert.Equal( expectedOk, byteOk );
        if ( expectedOk ) {
            Assert.Equal( expected, charResult );
            Assert.Equal( expected, byteResult );
        }
    }

    #endregion

    #region 标准格式

    /// <summary>
    /// 测试 D/N/B/P/X 标准格式及其大写形式
    /// </summary>
    [Fact]
    public void TestTryParse_StandardFormats() {
        Guid expected = Guid.Parse( D );
        string[] cases = [
            D, N, B, P, X,
            D.ToUpperInvariant(), N.ToUpperInvariant(), B.ToUpperInvariant(), P.ToUpperInvariant(), X.ToUpperInvariant(),
        ];
        foreach ( string text in cases )
            AssertParse( text, expected );
    }

    /// <summary>
    /// 测试 0x 前缀的 32 位十六进制
    /// </summary>
    [Fact]
    public void TestTryParse_HexPrefixed() {
        Guid expected = Guid.Parse( D );
        AssertParse( "0x" + N, expected );
        AssertParse( "0X" + N.ToUpperInvariant(), expected );
        AssertParse( "0x" + N.ToUpperInvariant(), expected );

        AssertParse( "0x" + N.Substring( 0, 31 ), Guid.Empty, false );
        AssertParse( "0x" + N + "0", Guid.Empty, false );
        AssertParse( "0x" + "zzzzzzzz-d9cb-469f-a165-70867728950e", Guid.Empty, false );
        AssertParse( "0y" + N, Guid.Empty, false );
        AssertParse( "0x" + "g" + N.Substring( 1 ), Guid.Empty, false );
    }

    #endregion

    #region 非法输入

    /// <summary>
    /// 测试空文本、残片、非法字符与尾部杂字符
    /// </summary>
    [Fact]
    public void TestTryParse_Invalid() {
        string[] cases = [
            "",
            " ",
            "\t",
            "abc",
            "123456",
            "6ba7b810-9581-11d1",
            "zzzzzzzz-9581-11d1-80b4-00c04fd430c8",
            D + "Z",
            N + "Z",
            B + "Z",
            P + "Z",
            X + "Z",
            "2023-10-26",
            "6ba7b810-9581-11d1-80b4-00c04fd430c8-",
        ];
        foreach ( string text in cases )
            AssertParse( text, Guid.Empty, false );
    }

    /// <summary>
    /// 测试前后空白与快捷解析语义一致
    /// </summary>
    [Fact]
    public void TestTryParse_WhitespaceMatchesBcl() {
        string[] cases = [ $" {D} ", $"\t{D}\n", $" {N} ", $"{D} ", $" {B} ", $" {X} " ];
        foreach ( string text in cases ) {
            bool expectedOk = Guid.TryParse( text.AsSpan(), out Guid expected );
            AssertParse( text, expected, expectedOk );
        }
    }

    /// <summary>
    /// 测试超长、非 ASCII 与 Unicode 空白输入与 BCL 结果一致
    /// </summary>
    [Fact]
    public void TestTryParse_LongAndNonAsciiMatchBcl() {
        string[] cases = [
            new string( 'z', 300 ),
            new string( '0', 68 ) + "Z",
            "\u00A0" + D + "\u00A0",
            new string( ' ', 300 ) + D + new string( ' ', 20 ),
        ];
        foreach ( string text in cases ) {
            bool expectedOk = Guid.TryParse( text.AsSpan(), out Guid expected );
            AssertParse( text, expected, expectedOk );
        }
        Assert.False( GuidTextParser.TryParse( new byte[] { 0xFF, 0xFE, 0x80, (byte)'0' }, out _ ) );
    }

    #endregion

    #region 随机差分

    /// <summary>
    /// 随机 Guid 的标准格式差分
    /// </summary>
    [Fact]
    public void TestTryParse_RandomFormats() {
        string[] formats = [ "D", "N", "B", "P", "X" ];
        var random = new Random( 20261117 );
        Span<byte> bytes = stackalloc byte[16];
        for ( int i = 0; i < 1_000; i++ ) {
            random.NextBytes( bytes );
            Guid expected = new Guid( bytes );
            foreach ( string format in formats ) {
                string text = expected.ToString( format );
                AssertParse( text, expected );
            }
            AssertParse( "0x" + expected.ToString( "N" ), expected );
        }
    }

    /// <summary>
    /// 随机字符替换后与 BCL 结果一致
    /// </summary>
    [Fact]
    public void TestTryParse_RandomMutations() {
        const string alphabet = "0123456789abcdefABCDEF-{}()xXZ ";
        var random = new Random( 20261118 );
        for ( int i = 0; i < 2_000; i++ ) {
            char[] chars = D.ToCharArray();
            int mutations = random.Next( 1, 4 );
            for ( int m = 0; m < mutations; m++ )
                chars[random.Next( chars.Length )] = alphabet[random.Next( alphabet.Length )];
            string text = new string( chars );
            bool expectedOk = Guid.TryParse( text.AsSpan(), out Guid expected );
            AssertParse( text, expected, expectedOk );
        }
    }

    #endregion
}
