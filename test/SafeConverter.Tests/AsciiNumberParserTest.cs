namespace SafeConverter.Internal;

/// <summary>
/// 纯 ASCII 数字文本快速解析测试
/// </summary>
public class AsciiNumberParserTest {

    #region 测试初始化

    /// <summary>
    /// 把文本转为 UTF-8 字节
    /// </summary>
    private static byte[] ToUtf8( string value ) {
        return Encoding.UTF8.GetBytes( value );
    }

    #endregion

    #region TryParse

    /// <summary>
    /// 测试解析纯数字文本
    /// </summary>
    [Fact]
    public void TestTryParse_Digits() {
        Assert.True( AsciiNumberParser.TryParse( "0".AsSpan(), int.MaxValue, out ulong value ) );
        Assert.Equal( 0UL, value );
        Assert.True( AsciiNumberParser.TryParse( "000123".AsSpan(), int.MaxValue, out value ) );
        Assert.Equal( 123UL, value );
        Assert.True( AsciiNumberParser.TryParse( "123456789".AsSpan(), int.MaxValue, out value ) );
        Assert.Equal( 123456789UL, value );
        Assert.True( AsciiNumberParser.TryParse( "2147483647".AsSpan(), int.MaxValue, out value ) );
        Assert.Equal( 2147483647UL, value );

        Assert.True( AsciiNumberParser.TryParse( ToUtf8( "123456789" ), int.MaxValue, out value ) );
        Assert.Equal( 123456789UL, value );
        Assert.True( AsciiNumberParser.TryParse( ToUtf8( "000123" ), int.MaxValue, out value ) );
        Assert.Equal( 123UL, value );
    }

    /// <summary>
    /// 测试超出上限与无符号整数溢出
    /// </summary>
    [Fact]
    public void TestTryParse_Overflow() {
        Assert.False( AsciiNumberParser.TryParse( "2147483648".AsSpan(), int.MaxValue, out _ ) );
        Assert.False( AsciiNumberParser.TryParse( "256".AsSpan(), byte.MaxValue, out _ ) );
        Assert.True( AsciiNumberParser.TryParse( "18446744073709551615".AsSpan(), ulong.MaxValue, out ulong value ) );
        Assert.Equal( ulong.MaxValue, value );
        Assert.False( AsciiNumberParser.TryParse( "18446744073709551616".AsSpan(), ulong.MaxValue, out _ ) );
        Assert.False( AsciiNumberParser.TryParse( "99999999999999999999999".AsSpan(), ulong.MaxValue, out _ ) );

        Assert.False( AsciiNumberParser.TryParse( ToUtf8( "2147483648" ), int.MaxValue, out _ ) );
        Assert.True( AsciiNumberParser.TryParse( ToUtf8( "18446744073709551615" ), ulong.MaxValue, out value ) );
        Assert.Equal( ulong.MaxValue, value );
        Assert.False( AsciiNumberParser.TryParse( ToUtf8( "18446744073709551616" ), ulong.MaxValue, out _ ) );
    }

    /// <summary>
    /// 测试非纯数字输入交回通用解析
    /// </summary>
    [Fact]
    public void TestTryParse_NonDigits() {
        string[] cases = [ "", "-1", "+1", " 1", "1 ", "1,000", "12.9", "0x10", "abc", "１２３", "1_2" ];
        foreach ( string text in cases ) {
            Assert.False( AsciiNumberParser.TryParse( text.AsSpan(), ulong.MaxValue, out _ ) );
            Assert.False( AsciiNumberParser.TryParse( ToUtf8( text ), ulong.MaxValue, out _ ) );
        }
    }

    #endregion

    #region TryParseInt32

    /// <summary>
    /// 测试 int 快速解析成功路径与小数截断
    /// </summary>
    [Fact]
    public void TestTryParseInt32_Success() {
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt32( "123456789".AsSpan(), true, out int value ) );
        Assert.Equal( 123456789, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt32( "-123".AsSpan(), true, out value ) );
        Assert.Equal( -123, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt32( "+123".AsSpan(), true, out value ) );
        Assert.Equal( 123, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt32( "12.9".AsSpan(), true, out value ) );
        Assert.Equal( 12, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt32( "12.".AsSpan(), true, out value ) );
        Assert.Equal( 12, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt32( "2147483647".AsSpan(), true, out value ) );
        Assert.Equal( int.MaxValue, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt32( "-2147483648".AsSpan(), true, out value ) );
        Assert.Equal( int.MinValue, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt32( ToUtf8( "-2147483648.9" ), true, out value ) );
        Assert.Equal( int.MinValue, value );
    }

    /// <summary>
    /// 测试 int 快速解析越界、千分位分流与非法结构
    /// </summary>
    [Fact]
    public void TestTryParseInt32_OverflowAndFallback() {
        Assert.Equal( IntParseStatus.Overflow, AsciiNumberParser.TryParseInt32( "2147483648".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Overflow, AsciiNumberParser.TryParseInt32( "-2147483649".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Overflow, AsciiNumberParser.TryParseInt32( "2147483648.5".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Overflow, AsciiNumberParser.TryParseInt32( ToUtf8( "2147483648" ), true, out _ ) );
        Assert.Equal( IntParseStatus.Grouped, AsciiNumberParser.TryParseInt32( "1,234".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Grouped, AsciiNumberParser.TryParseInt32( ToUtf8( "1,234" ), true, out _ ) );
        Assert.Equal( IntParseStatus.NotNumeric, AsciiNumberParser.TryParseInt32( "0x10".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.NotNumeric, AsciiNumberParser.TryParseInt32( " 123 ".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.NotNumeric, AsciiNumberParser.TryParseInt32( "123 ".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.NotNumeric, AsciiNumberParser.TryParseInt32( "12.9".AsSpan(), false, out _ ) );
        Assert.Equal( IntParseStatus.Invalid, AsciiNumberParser.TryParseInt32( "abc".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Invalid, AsciiNumberParser.TryParseInt32( "12a3".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Invalid, AsciiNumberParser.TryParseInt32( ".5".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Invalid, AsciiNumberParser.TryParseInt32( "1.2.3".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Invalid, AsciiNumberParser.TryParseInt32( "1.2a".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Invalid, AsciiNumberParser.TryParseInt32( "-.5".AsSpan(), true, out _ ) );
    }

    /// <summary>
    /// 测试带千分位分隔符的 int 快速解析
    /// </summary>
    [Fact]
    public void TestTryParseInt32Grouped() {
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt32Grouped( "1,234".AsSpan(), true, out int value ) );
        Assert.Equal( 1234, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt32Grouped( "+1,234".AsSpan(), true, out value ) );
        Assert.Equal( 1234, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt32Grouped( "-1,234".AsSpan(), true, out value ) );
        Assert.Equal( -1234, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt32Grouped( "1,,2".AsSpan(), true, out value ) );
        Assert.Equal( 12, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt32Grouped( "1,2345".AsSpan(), true, out value ) );
        Assert.Equal( 12345, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt32Grouped( "123,".AsSpan(), true, out value ) );
        Assert.Equal( 123, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt32Grouped( "1,234.5".AsSpan(), true, out value ) );
        Assert.Equal( 1234, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt32Grouped( "1,234,567,890".AsSpan(), true, out value ) );
        Assert.Equal( 1234567890, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt32Grouped( "2,147,483,647".AsSpan(), true, out value ) );
        Assert.Equal( int.MaxValue, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt32Grouped( "-2,147,483,648".AsSpan(), true, out value ) );
        Assert.Equal( int.MinValue, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt32Grouped( ToUtf8( "1,234.5" ), true, out value ) );
        Assert.Equal( 1234, value );

        Assert.Equal( IntParseStatus.Overflow, AsciiNumberParser.TryParseInt32Grouped( "2,147,483,648".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Overflow, AsciiNumberParser.TryParseInt32Grouped( "-2,147,483,649".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Overflow, AsciiNumberParser.TryParseInt32Grouped( "21,474,836,48".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.NotNumeric, AsciiNumberParser.TryParseInt32Grouped( ",123".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.NotNumeric, AsciiNumberParser.TryParseInt32Grouped( "1,23a".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.NotNumeric, AsciiNumberParser.TryParseInt32Grouped( "1, 234".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.NotNumeric, AsciiNumberParser.TryParseInt32Grouped( "1,234.5a".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.NotNumeric, AsciiNumberParser.TryParseInt32Grouped( "1,234.5.6".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.NotNumeric, AsciiNumberParser.TryParseInt32Grouped( "12.9".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.NotNumeric, AsciiNumberParser.TryParseInt32Grouped( "1,234.5".AsSpan(), false, out _ ) );
    }

    /// <summary>
    /// 测试千分位快路径不返回非法结构
    /// </summary>
    [Fact]
    public void TestTryParseInt32Grouped_NeverInvalid() {
        string[] cases = [ "", ",123", "1,23a", "1, 234", "1,234.5a", "1,234.5.6", "12.9", "2147483648", "2,147,483,648" ];
        foreach ( string text in cases ) {
            IntParseStatus charStatus = AsciiNumberParser.TryParseInt32Grouped( text.AsSpan(), true, out _ );
            Assert.NotEqual( IntParseStatus.Invalid, charStatus );
            IntParseStatus byteStatus = AsciiNumberParser.TryParseInt32Grouped( ToUtf8( text ), true, out _ );
            Assert.NotEqual( IntParseStatus.Invalid, byteStatus );
        }
        Assert.NotEqual( IntParseStatus.Invalid, AsciiNumberParser.TryParseInt32Grouped( "1,234.5".AsSpan(), false, out _ ) );
        Assert.NotEqual( IntParseStatus.Invalid, AsciiNumberParser.TryParseInt32Grouped( ToUtf8( "1,234.5" ), false, out _ ) );
    }

    #endregion

    #region TryParseInt64

    /// <summary>
    /// 测试 long 快速解析成功路径与边界
    /// </summary>
    [Fact]
    public void TestTryParseInt64_Success() {
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt64( "1234567890123".AsSpan(), true, out long value ) );
        Assert.Equal( 1234567890123L, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt64( "-1234567890123".AsSpan(), true, out value ) );
        Assert.Equal( -1234567890123L, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt64( "+1234567890123".AsSpan(), true, out value ) );
        Assert.Equal( 1234567890123L, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt64( "1234567890123.45".AsSpan(), true, out value ) );
        Assert.Equal( 1234567890123L, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt64( "-1234567890123.45".AsSpan(), true, out value ) );
        Assert.Equal( -1234567890123L, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt64( "9000000000000000000".AsSpan(), true, out value ) );
        Assert.Equal( 9000000000000000000L, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt64( "9223372036854775807".AsSpan(), true, out value ) );
        Assert.Equal( long.MaxValue, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt64( "-9223372036854775808".AsSpan(), true, out value ) );
        Assert.Equal( long.MinValue, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt64( ToUtf8( "-9223372036854775808.9" ), true, out value ) );
        Assert.Equal( long.MinValue, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt64( ToUtf8( "00000000000000000000123" ), true, out value ) );
        Assert.Equal( 123L, value );
    }

    /// <summary>
    /// 测试 long 快速解析越界与无符号回绕防护
    /// </summary>
    [Fact]
    public void TestTryParseInt64_Overflow() {
        Assert.Equal( IntParseStatus.Overflow, AsciiNumberParser.TryParseInt64( "9223372036854775808".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Overflow, AsciiNumberParser.TryParseInt64( "-9223372036854775809".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Overflow, AsciiNumberParser.TryParseInt64( "9223372036854775808.5".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Overflow, AsciiNumberParser.TryParseInt64( "18446744073709551616".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Overflow, AsciiNumberParser.TryParseInt64( "20000000000000000000".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Overflow, AsciiNumberParser.TryParseInt64( "-20000000000000000000".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Overflow, AsciiNumberParser.TryParseInt64( "999999999999999999999".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Overflow, AsciiNumberParser.TryParseInt64( ToUtf8( "18446744073709551616" ), true, out _ ) );
        Assert.Equal( IntParseStatus.Overflow, AsciiNumberParser.TryParseInt64( ToUtf8( "20000000000000000000" ), true, out _ ) );
    }

    /// <summary>
    /// 测试 long 快速解析千分位分流与非法结构
    /// </summary>
    [Fact]
    public void TestTryParseInt64_Fallback() {
        Assert.Equal( IntParseStatus.Grouped, AsciiNumberParser.TryParseInt64( "1,234,567,890,123".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Grouped, AsciiNumberParser.TryParseInt64( ToUtf8( "1,234,567,890,123" ), true, out _ ) );
        Assert.Equal( IntParseStatus.NotNumeric, AsciiNumberParser.TryParseInt64( "0x10".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.NotNumeric, AsciiNumberParser.TryParseInt64( " 123 ".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.NotNumeric, AsciiNumberParser.TryParseInt64( "123 ".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.NotNumeric, AsciiNumberParser.TryParseInt64( "12.9".AsSpan(), false, out _ ) );
        Assert.Equal( IntParseStatus.Invalid, AsciiNumberParser.TryParseInt64( "abc".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Invalid, AsciiNumberParser.TryParseInt64( "1.2.3".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Invalid, AsciiNumberParser.TryParseInt64( "1.2a".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Invalid, AsciiNumberParser.TryParseInt64( ".5".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Invalid, AsciiNumberParser.TryParseInt64( "-.5".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Invalid, AsciiNumberParser.TryParseInt64( ToUtf8( "abc" ), true, out _ ) );
        Assert.Equal( IntParseStatus.Invalid, AsciiNumberParser.TryParseInt64( ToUtf8( "1234567890123abc" ), true, out _ ) );
    }

    /// <summary>
    /// 测试带千分位分隔符的 long 快速解析
    /// </summary>
    [Fact]
    public void TestTryParseInt64Grouped() {
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt64Grouped( "1,234,567,890,123".AsSpan(), true, out long value ) );
        Assert.Equal( 1234567890123L, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt64Grouped( "-1,234,567,890,123.45".AsSpan(), true, out value ) );
        Assert.Equal( -1234567890123L, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt64Grouped( "9,223,372,036,854,775,807".AsSpan(), true, out value ) );
        Assert.Equal( long.MaxValue, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt64Grouped( "-9,223,372,036,854,775,808".AsSpan(), true, out value ) );
        Assert.Equal( long.MinValue, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt64Grouped( ToUtf8( "1,234.5" ), true, out value ) );
        Assert.Equal( 1234L, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt64Grouped( "+1,234".AsSpan(), true, out value ) );
        Assert.Equal( 1234L, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt64Grouped( "-1,234".AsSpan(), true, out value ) );
        Assert.Equal( -1234L, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt64Grouped( "1,234.5".AsSpan(), true, out value ) );
        Assert.Equal( 1234L, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt64Grouped( "1,,2".AsSpan(), true, out value ) );
        Assert.Equal( 12L, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt64Grouped( "1,2345".AsSpan(), true, out value ) );
        Assert.Equal( 12345L, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt64Grouped( "123,".AsSpan(), true, out value ) );
        Assert.Equal( 123L, value );

        Assert.Equal( IntParseStatus.Overflow, AsciiNumberParser.TryParseInt64Grouped( "9,223,372,036,854,775,808".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Overflow, AsciiNumberParser.TryParseInt64Grouped( "-9,223,372,036,854,775,809".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Overflow, AsciiNumberParser.TryParseInt64Grouped( "20,000,000,000,000,000,000".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.NotNumeric, AsciiNumberParser.TryParseInt64Grouped( ",123".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.NotNumeric, AsciiNumberParser.TryParseInt64Grouped( "1,23a".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.NotNumeric, AsciiNumberParser.TryParseInt64Grouped( "1, 234".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.NotNumeric, AsciiNumberParser.TryParseInt64Grouped( "1,234.5a".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.NotNumeric, AsciiNumberParser.TryParseInt64Grouped( "1,234.5.6".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.NotNumeric, AsciiNumberParser.TryParseInt64Grouped( "12.9".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.NotNumeric, AsciiNumberParser.TryParseInt64Grouped( "1,234.5".AsSpan(), false, out _ ) );
    }

    /// <summary>
    /// 测试 long 千分位快路径不返回非法结构
    /// </summary>
    [Fact]
    public void TestTryParseInt64Grouped_NeverInvalid() {
        string[] cases = [ "", ",123", "1,23a", "1, 234", "1,234.5a", "1,234.5.6", "12.9", "9223372036854775808", "9,223,372,036,854,775,808" ];
        foreach ( string text in cases ) {
            IntParseStatus charStatus = AsciiNumberParser.TryParseInt64Grouped( text.AsSpan(), true, out _ );
            Assert.NotEqual( IntParseStatus.Invalid, charStatus );
            IntParseStatus byteStatus = AsciiNumberParser.TryParseInt64Grouped( ToUtf8( text ), true, out _ );
            Assert.NotEqual( IntParseStatus.Invalid, byteStatus );
        }
        Assert.NotEqual( IntParseStatus.Invalid, AsciiNumberParser.TryParseInt64Grouped( "1,234.5".AsSpan(), false, out _ ) );
        Assert.NotEqual( IntParseStatus.Invalid, AsciiNumberParser.TryParseInt64Grouped( ToUtf8( "1,234.5" ), false, out _ ) );
    }

    #endregion

    #region TryParseInt16

    /// <summary>
    /// 测试 short 快速解析成功路径与边界
    /// </summary>
    [Fact]
    public void TestTryParseInt16_Success() {
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt16( "1234".AsSpan(), true, out short value ) );
        Assert.Equal( 1234, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt16( "-1234".AsSpan(), true, out value ) );
        Assert.Equal( -1234, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt16( "+1234".AsSpan(), true, out value ) );
        Assert.Equal( 1234, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt16( "1234.56".AsSpan(), true, out value ) );
        Assert.Equal( 1234, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt16( "-1234.56".AsSpan(), true, out value ) );
        Assert.Equal( -1234, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt16( "32767".AsSpan(), true, out value ) );
        Assert.Equal( short.MaxValue, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt16( "-32768".AsSpan(), true, out value ) );
        Assert.Equal( short.MinValue, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt16( ToUtf8( "-32768.9" ), true, out value ) );
        Assert.Equal( short.MinValue, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt16( ToUtf8( "000000123" ), true, out value ) );
        Assert.Equal( 123, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt16( "1234.".AsSpan(), true, out value ) );
        Assert.Equal( 1234, value );
    }

    /// <summary>
    /// 测试 short 快速解析越界与无符号回绕防护
    /// </summary>
    [Fact]
    public void TestTryParseInt16_Overflow() {
        Assert.Equal( IntParseStatus.Overflow, AsciiNumberParser.TryParseInt16( "32768".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Overflow, AsciiNumberParser.TryParseInt16( "-32769".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Overflow, AsciiNumberParser.TryParseInt16( "32768.5".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Overflow, AsciiNumberParser.TryParseInt16( "65536".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Overflow, AsciiNumberParser.TryParseInt16( "100000".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Overflow, AsciiNumberParser.TryParseInt16( "-100000".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Overflow, AsciiNumberParser.TryParseInt16( "99999999999999999999".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Overflow, AsciiNumberParser.TryParseInt16( ToUtf8( "65536" ), true, out _ ) );
        Assert.Equal( IntParseStatus.Overflow, AsciiNumberParser.TryParseInt16( ToUtf8( "100000" ), true, out _ ) );
    }

    /// <summary>
    /// 测试 short 快速解析千分位分流与非法结构
    /// </summary>
    [Fact]
    public void TestTryParseInt16_Fallback() {
        Assert.Equal( IntParseStatus.Grouped, AsciiNumberParser.TryParseInt16( "1,234".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Grouped, AsciiNumberParser.TryParseInt16( ToUtf8( "1,234" ), true, out _ ) );
        Assert.Equal( IntParseStatus.NotNumeric, AsciiNumberParser.TryParseInt16( "0x10".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.NotNumeric, AsciiNumberParser.TryParseInt16( " 123 ".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.NotNumeric, AsciiNumberParser.TryParseInt16( "123 ".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.NotNumeric, AsciiNumberParser.TryParseInt16( "12.9".AsSpan(), false, out _ ) );
        Assert.Equal( IntParseStatus.Invalid, AsciiNumberParser.TryParseInt16( "abc".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Invalid, AsciiNumberParser.TryParseInt16( "1.2.3".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Invalid, AsciiNumberParser.TryParseInt16( "1.2a".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Invalid, AsciiNumberParser.TryParseInt16( ".5".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Invalid, AsciiNumberParser.TryParseInt16( "-.5".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.NotNumeric, AsciiNumberParser.TryParseInt16( string.Empty.AsSpan(), true, out _ ) );
    }

    /// <summary>
    /// 测试 short 千分位快速解析
    /// </summary>
    [Fact]
    public void TestTryParseInt16Grouped() {
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt16Grouped( "1,234".AsSpan(), true, out short value ) );
        Assert.Equal( 1234, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt16Grouped( "-1,234".AsSpan(), true, out value ) );
        Assert.Equal( -1234, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt16Grouped( "+1,234".AsSpan(), true, out value ) );
        Assert.Equal( 1234, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt16Grouped( "32,767".AsSpan(), true, out value ) );
        Assert.Equal( short.MaxValue, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt16Grouped( "-32,768".AsSpan(), true, out value ) );
        Assert.Equal( short.MinValue, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt16Grouped( "1,234.56".AsSpan(), true, out value ) );
        Assert.Equal( 1234, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt16Grouped( ToUtf8( "-1,234.56" ), true, out value ) );
        Assert.Equal( -1234, value );
        Assert.Equal( IntParseStatus.NotNumeric, AsciiNumberParser.TryParseInt16Grouped( "1234".AsSpan(), true, out _ ) );

        Assert.Equal( IntParseStatus.NotNumeric, AsciiNumberParser.TryParseInt16Grouped( ",1234".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt16Grouped( "1234,".AsSpan(), true, out value ) );
        Assert.Equal( 1234, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseInt16Grouped( "1,,234".AsSpan(), true, out value ) );
        Assert.Equal( 1234, value );
        Assert.Equal( IntParseStatus.NotNumeric, AsciiNumberParser.TryParseInt16Grouped( "abc".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.NotNumeric, AsciiNumberParser.TryParseInt16Grouped( ToUtf8( ",1234" ), true, out _ ) );
        Assert.Equal( IntParseStatus.Overflow, AsciiNumberParser.TryParseInt16Grouped( "32,768".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Overflow, AsciiNumberParser.TryParseInt16Grouped( "-32,769".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Overflow, AsciiNumberParser.TryParseInt16Grouped( ToUtf8( "32,768" ), true, out _ ) );
    }

    /// <summary>
    /// 测试 short 千分位快速解析永不返回 Invalid
    /// </summary>
    [Fact]
    public void TestTryParseInt16Grouped_NeverInvalid() {
        string[] cases = [ "abc", "1.2.3", "1.2a", ".5", "-.5", "0x10", "1,2,3", "" ];
        foreach ( string text in cases ) {
            IntParseStatus charStatus = AsciiNumberParser.TryParseInt16Grouped( text.AsSpan(), true, out _ );
            Assert.NotEqual( IntParseStatus.Invalid, charStatus );
            IntParseStatus byteStatus = AsciiNumberParser.TryParseInt16Grouped( ToUtf8( text ), true, out _ );
            Assert.NotEqual( IntParseStatus.Invalid, byteStatus );
        }
        Assert.NotEqual( IntParseStatus.Invalid, AsciiNumberParser.TryParseInt16Grouped( "1,234.5".AsSpan(), false, out _ ) );
        Assert.NotEqual( IntParseStatus.Invalid, AsciiNumberParser.TryParseInt16Grouped( ToUtf8( "1,234.5" ), false, out _ ) );
    }

    #endregion

    #region TryParseUInt16

    /// <summary>
    /// 测试 ushort 快速解析成功路径与边界
    /// </summary>
    [Fact]
    public void TestTryParseUInt16_Success() {
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseUInt16( "1234".AsSpan(), true, out ushort value ) );
        Assert.Equal( 1234, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseUInt16( "+1234".AsSpan(), true, out value ) );
        Assert.Equal( 1234, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseUInt16( "-0".AsSpan(), true, out value ) );
        Assert.Equal( 0, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseUInt16( "1234.56".AsSpan(), true, out value ) );
        Assert.Equal( 1234, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseUInt16( "65535".AsSpan(), true, out value ) );
        Assert.Equal( ushort.MaxValue, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseUInt16( "007".AsSpan(), true, out value ) );
        Assert.Equal( 7, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseUInt16( ToUtf8( "65535.9" ), true, out value ) );
        Assert.Equal( ushort.MaxValue, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseUInt16( ToUtf8( "000000123" ), true, out value ) );
        Assert.Equal( 123, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseUInt16( "1234.".AsSpan(), true, out value ) );
        Assert.Equal( 1234, value );
    }

    /// <summary>
    /// 测试 ushort 快速解析越界与负数拒绝
    /// </summary>
    [Fact]
    public void TestTryParseUInt16_Overflow() {
        Assert.Equal( IntParseStatus.Overflow, AsciiNumberParser.TryParseUInt16( "65536".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Overflow, AsciiNumberParser.TryParseUInt16( "65536.5".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Overflow, AsciiNumberParser.TryParseUInt16( "100000".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Overflow, AsciiNumberParser.TryParseUInt16( "-65536".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Overflow, AsciiNumberParser.TryParseUInt16( "99999999999999999999".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Invalid, AsciiNumberParser.TryParseUInt16( "-1234".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Invalid, AsciiNumberParser.TryParseUInt16( "-1234.56".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Invalid, AsciiNumberParser.TryParseUInt16( "-1".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Invalid, AsciiNumberParser.TryParseUInt16( ToUtf8( "-1234" ), true, out _ ) );
        Assert.Equal( IntParseStatus.Overflow, AsciiNumberParser.TryParseUInt16( ToUtf8( "100000" ), true, out _ ) );
    }

    /// <summary>
    /// 测试 ushort 快速解析千分位分流与非法结构
    /// </summary>
    [Fact]
    public void TestTryParseUInt16_Fallback() {
        Assert.Equal( IntParseStatus.Grouped, AsciiNumberParser.TryParseUInt16( "1,234".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Grouped, AsciiNumberParser.TryParseUInt16( ToUtf8( "1,234" ), true, out _ ) );
        Assert.Equal( IntParseStatus.NotNumeric, AsciiNumberParser.TryParseUInt16( "0x10".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.NotNumeric, AsciiNumberParser.TryParseUInt16( " 123 ".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.NotNumeric, AsciiNumberParser.TryParseUInt16( "123 ".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.NotNumeric, AsciiNumberParser.TryParseUInt16( "12.9".AsSpan(), false, out _ ) );
        Assert.Equal( IntParseStatus.Invalid, AsciiNumberParser.TryParseUInt16( "abc".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Invalid, AsciiNumberParser.TryParseUInt16( "1.2.3".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Invalid, AsciiNumberParser.TryParseUInt16( "1.2a".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Invalid, AsciiNumberParser.TryParseUInt16( ".5".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Invalid, AsciiNumberParser.TryParseUInt16( "-.5".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.NotNumeric, AsciiNumberParser.TryParseUInt16( string.Empty.AsSpan(), true, out _ ) );
    }

    /// <summary>
    /// 测试 ushort 千分位快速解析
    /// </summary>
    [Fact]
    public void TestTryParseUInt16Grouped() {
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseUInt16Grouped( "1,234".AsSpan(), true, out ushort value ) );
        Assert.Equal( 1234, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseUInt16Grouped( "+1,234".AsSpan(), true, out value ) );
        Assert.Equal( 1234, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseUInt16Grouped( "65,535".AsSpan(), true, out value ) );
        Assert.Equal( ushort.MaxValue, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseUInt16Grouped( "1,234.56".AsSpan(), true, out value ) );
        Assert.Equal( 1234, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseUInt16Grouped( ToUtf8( "65,535.9" ), true, out value ) );
        Assert.Equal( ushort.MaxValue, value );
        Assert.Equal( IntParseStatus.NotNumeric, AsciiNumberParser.TryParseUInt16Grouped( "1234".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.NotNumeric, AsciiNumberParser.TryParseUInt16Grouped( ",1234".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseUInt16Grouped( "1234,".AsSpan(), true, out value ) );
        Assert.Equal( 1234, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseUInt16Grouped( "1,,234".AsSpan(), true, out value ) );
        Assert.Equal( 1234, value );
        Assert.Equal( IntParseStatus.NotNumeric, AsciiNumberParser.TryParseUInt16Grouped( "abc".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Overflow, AsciiNumberParser.TryParseUInt16Grouped( "65,536".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Invalid, AsciiNumberParser.TryParseUInt16Grouped( "-1,234".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Overflow, AsciiNumberParser.TryParseUInt16Grouped( ToUtf8( "65,536" ), true, out _ ) );
    }

    /// <summary>
    /// 测试 ushort 千分位快路径仅对非法负号返回 Invalid
    /// </summary>
    [Fact]
    public void TestTryParseUInt16Grouped_InvalidOnlyForNegative() {
        string[] cases = [ "abc", "1.2.3", "1.2a", ".5", "-.5", "0x10", "1,2,3", "", "-0" ];
        foreach ( string text in cases ) {
            IntParseStatus charStatus = AsciiNumberParser.TryParseUInt16Grouped( text.AsSpan(), true, out _ );
            Assert.NotEqual( IntParseStatus.Invalid, charStatus );
            IntParseStatus byteStatus = AsciiNumberParser.TryParseUInt16Grouped( ToUtf8( text ), true, out _ );
            Assert.NotEqual( IntParseStatus.Invalid, byteStatus );
        }
        Assert.NotEqual( IntParseStatus.Invalid, AsciiNumberParser.TryParseUInt16Grouped( "1,234.5".AsSpan(), false, out _ ) );
        Assert.NotEqual( IntParseStatus.Invalid, AsciiNumberParser.TryParseUInt16Grouped( ToUtf8( "1,234.5" ), false, out _ ) );
        Assert.Equal( IntParseStatus.Invalid, AsciiNumberParser.TryParseUInt16Grouped( "-1,234".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Invalid, AsciiNumberParser.TryParseUInt16Grouped( ToUtf8( "-1,234" ), true, out _ ) );
    }

    #endregion

    #region TryParseByte

    /// <summary>
    /// 测试 byte 快速解析成功路径与边界
    /// </summary>
    [Fact]
    public void TestTryParseByte_Success() {
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseByte( "123".AsSpan(), true, out byte value ) );
        Assert.Equal( 123, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseByte( "+123".AsSpan(), true, out value ) );
        Assert.Equal( 123, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseByte( "-0".AsSpan(), true, out value ) );
        Assert.Equal( 0, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseByte( "123.45".AsSpan(), true, out value ) );
        Assert.Equal( 123, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseByte( "255".AsSpan(), true, out value ) );
        Assert.Equal( byte.MaxValue, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseByte( "007".AsSpan(), true, out value ) );
        Assert.Equal( 7, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseByte( ToUtf8( "255.9" ), true, out value ) );
        Assert.Equal( byte.MaxValue, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseByte( ToUtf8( "000000123" ), true, out value ) );
        Assert.Equal( 123, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseByte( "123.".AsSpan(), true, out value ) );
        Assert.Equal( 123, value );
    }

    /// <summary>
    /// 测试 byte 快速解析越界与负数拒绝
    /// </summary>
    [Fact]
    public void TestTryParseByte_Overflow() {
        Assert.Equal( IntParseStatus.Overflow, AsciiNumberParser.TryParseByte( "256".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Overflow, AsciiNumberParser.TryParseByte( "256.5".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Overflow, AsciiNumberParser.TryParseByte( "1000".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Overflow, AsciiNumberParser.TryParseByte( "-256".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Overflow, AsciiNumberParser.TryParseByte( "99999999999999999999".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Invalid, AsciiNumberParser.TryParseByte( "-123".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Invalid, AsciiNumberParser.TryParseByte( "-123.45".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Invalid, AsciiNumberParser.TryParseByte( "-1".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Invalid, AsciiNumberParser.TryParseByte( ToUtf8( "-123" ), true, out _ ) );
        Assert.Equal( IntParseStatus.Overflow, AsciiNumberParser.TryParseByte( ToUtf8( "1000" ), true, out _ ) );
    }

    /// <summary>
    /// 测试 byte 快速解析千分位分流与非法结构
    /// </summary>
    [Fact]
    public void TestTryParseByte_Fallback() {
        Assert.Equal( IntParseStatus.Grouped, AsciiNumberParser.TryParseByte( "1,234".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Grouped, AsciiNumberParser.TryParseByte( ToUtf8( "1,234" ), true, out _ ) );
        Assert.Equal( IntParseStatus.NotNumeric, AsciiNumberParser.TryParseByte( "0x10".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.NotNumeric, AsciiNumberParser.TryParseByte( " 123 ".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.NotNumeric, AsciiNumberParser.TryParseByte( "123 ".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.NotNumeric, AsciiNumberParser.TryParseByte( "12.9".AsSpan(), false, out _ ) );
        Assert.Equal( IntParseStatus.Invalid, AsciiNumberParser.TryParseByte( "abc".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Invalid, AsciiNumberParser.TryParseByte( "1.2.3".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Invalid, AsciiNumberParser.TryParseByte( "1.2a".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Invalid, AsciiNumberParser.TryParseByte( ".5".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Invalid, AsciiNumberParser.TryParseByte( "-.5".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.NotNumeric, AsciiNumberParser.TryParseByte( string.Empty.AsSpan(), true, out _ ) );
    }

    /// <summary>
    /// 测试 byte 千分位快速解析
    /// </summary>
    [Fact]
    public void TestTryParseByteGrouped() {
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseByteGrouped( "0,255".AsSpan(), true, out byte value ) );
        Assert.Equal( 255, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseByteGrouped( "+2,55".AsSpan(), true, out value ) );
        Assert.Equal( 255, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseByteGrouped( "2,55".AsSpan(), true, out value ) );
        Assert.Equal( 255, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseByteGrouped( "1,23.45".AsSpan(), true, out value ) );
        Assert.Equal( 123, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseByteGrouped( ToUtf8( "0,255.9" ), true, out value ) );
        Assert.Equal( byte.MaxValue, value );
        Assert.Equal( IntParseStatus.NotNumeric, AsciiNumberParser.TryParseByteGrouped( "123".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.NotNumeric, AsciiNumberParser.TryParseByteGrouped( ",123".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseByteGrouped( "123,".AsSpan(), true, out value ) );
        Assert.Equal( 123, value );
        Assert.Equal( IntParseStatus.Success, AsciiNumberParser.TryParseByteGrouped( "1,,23".AsSpan(), true, out value ) );
        Assert.Equal( 123, value );
        Assert.Equal( IntParseStatus.NotNumeric, AsciiNumberParser.TryParseByteGrouped( "abc".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Overflow, AsciiNumberParser.TryParseByteGrouped( "1,234".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Overflow, AsciiNumberParser.TryParseByteGrouped( "2,56".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Overflow, AsciiNumberParser.TryParseByteGrouped( ToUtf8( "1,234" ), true, out _ ) );
    }

    /// <summary>
    /// 测试 byte 千分位快路径仅对非法负号返回 Invalid
    /// </summary>
    [Fact]
    public void TestTryParseByteGrouped_InvalidOnlyForNegative() {
        string[] cases = [ "abc", "1.2.3", "1.2a", ".5", "-.5", "0x10", "1,2,3", "", "-0" ];
        foreach ( string text in cases ) {
            IntParseStatus charStatus = AsciiNumberParser.TryParseByteGrouped( text.AsSpan(), true, out _ );
            Assert.NotEqual( IntParseStatus.Invalid, charStatus );
            IntParseStatus byteStatus = AsciiNumberParser.TryParseByteGrouped( ToUtf8( text ), true, out _ );
            Assert.NotEqual( IntParseStatus.Invalid, byteStatus );
        }
        Assert.NotEqual( IntParseStatus.Invalid, AsciiNumberParser.TryParseByteGrouped( "1,23.4".AsSpan(), false, out _ ) );
        Assert.NotEqual( IntParseStatus.Invalid, AsciiNumberParser.TryParseByteGrouped( ToUtf8( "1,23.4" ), false, out _ ) );
        Assert.Equal( IntParseStatus.Invalid, AsciiNumberParser.TryParseByteGrouped( "-1,23".AsSpan(), true, out _ ) );
        Assert.Equal( IntParseStatus.Invalid, AsciiNumberParser.TryParseByteGrouped( ToUtf8( "-1,23" ), true, out _ ) );
    }

    #endregion

    #region TryParseDoubleSimple

    /// <summary>
    /// 测试 double 简单十进制快路径与 BCL 位级一致
    /// </summary>
    [Fact]
    public void TestTryParseDoubleSimple_MatchesBcl() {
        string[] cases = [ "0", "1", "-1", "+1", "123456789", "12345.678", "-12345.678", "0.0000001", "1.", ".5", "-.5", "-0", "-0.0", "9007199254740", "9007199254740992", "1234567890123456", "1,234.5", "12,345.678", "1,2,3.4", "1,,2", "123,", "0,000.5", "-1,234.5", "+1,234.5" ];
        foreach ( string text in cases ) {
            Assert.True( AsciiNumberParser.TryParseDoubleSimple( text.AsSpan(), out double value ), text );
            Assert.True( double.TryParse( text.AsSpan(), NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out double expected ), text );
            Assert.Equal( BitConverter.DoubleToInt64Bits( expected ), BitConverter.DoubleToInt64Bits( value ) );

            Assert.True( AsciiNumberParser.TryParseDoubleSimple( ToUtf8( text ), out double utf8Value ), text );
            Assert.Equal( BitConverter.DoubleToInt64Bits( value ), BitConverter.DoubleToInt64Bits( utf8Value ) );
        }
    }

    /// <summary>
    /// 测试 double 简单十进制快路径对复杂结构回退
    /// </summary>
    [Fact]
    public void TestTryParseDoubleSimple_Declines() {
        string[] cases = [ "", "-", "+", ".", "-.", "1e5", "1E5", "1,234e5", ",123", "1, 234", "1.2,3", "0x10", "abc", "1.2.3", "NaN", "Infinity", "9007199254740993", "9999999999999999", "0.00000000000000000000001" ];
        foreach ( string text in cases ) {
            Assert.False( AsciiNumberParser.TryParseDoubleSimple( text.AsSpan(), out _ ), text );
            Assert.False( AsciiNumberParser.TryParseDoubleSimple( ToUtf8( text ), out _ ), text );
        }
    }

    /// <summary>
    /// 测试 double 简单十进制快路径随机输入与 BCL 位级一致
    /// </summary>
    [Fact]
    public void TestTryParseDoubleSimple_RandomMatchesBcl() {
        var random = new Random( 12345 );
        for ( int i = 0; i < 20_000; i++ ) {
            var builder = new StringBuilder();
            if ( random.Next( 2 ) == 1 )
                builder.Append( random.Next( 2 ) == 0 ? '-' : '+' );
            int integerDigits = random.Next( 0, 18 );
            for ( int j = 0; j < integerDigits; j++ )
                builder.Append( (char)( '0' + random.Next( 10 ) ) );
            if ( random.Next( 2 ) == 1 || integerDigits == 0 ) {
                builder.Append( '.' );
                int fractionDigits = random.Next( 0, 25 );
                for ( int j = 0; j < fractionDigits; j++ )
                    builder.Append( (char)( '0' + random.Next( 10 ) ) );
            }
            string text = builder.ToString();
            if ( AsciiNumberParser.TryParseDoubleSimple( text.AsSpan(), out double value ) == false )
                continue;
            Assert.True( double.TryParse( text.AsSpan(), NumberStyles.Float, CultureInfo.InvariantCulture, out double expected ), text );
            Assert.Equal( BitConverter.DoubleToInt64Bits( expected ), BitConverter.DoubleToInt64Bits( value ) );
        }
    }

    /// <summary>
    /// 测试 double 千分位随机输入与 BCL 位级一致
    /// </summary>
    [Fact]
    public void TestTryParseDoubleSimple_CommaRandomMatchesBcl() {
        var random = new Random( 67890 );
        for ( int i = 0; i < 20_000; i++ ) {
            var builder = new StringBuilder();
            if ( random.Next( 2 ) == 1 )
                builder.Append( random.Next( 2 ) == 0 ? '-' : '+' );
            int integerDigits = random.Next( 1, 18 );
            for ( int j = 0; j < integerDigits; j++ ) {
                if ( j > 0 && random.Next( 3 ) == 0 )
                    builder.Append( ',' );
                builder.Append( (char)( '0' + random.Next( 10 ) ) );
            }
            if ( random.Next( 3 ) == 0 )
                builder.Append( ',' );
            if ( random.Next( 2 ) == 1 ) {
                builder.Append( '.' );
                int fractionDigits = random.Next( 0, 25 );
                for ( int j = 0; j < fractionDigits; j++ )
                    builder.Append( (char)( '0' + random.Next( 10 ) ) );
            }
            string text = builder.ToString();
            if ( AsciiNumberParser.TryParseDoubleSimple( text.AsSpan(), out double value ) == false )
                continue;
            Assert.True( double.TryParse( text.AsSpan(), NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out double expected ), text );
            Assert.Equal( BitConverter.DoubleToInt64Bits( expected ), BitConverter.DoubleToInt64Bits( value ) );

            Assert.True( AsciiNumberParser.TryParseDoubleSimple( ToUtf8( text ), out double utf8Value ), text );
            Assert.Equal( BitConverter.DoubleToInt64Bits( value ), BitConverter.DoubleToInt64Bits( utf8Value ) );
        }
    }

    #endregion

    #region TryGetIntegerPart

    /// <summary>
    /// 测试取唯一小数点之前的整数部分
    /// </summary>
    [Fact]
    public void TestTryGetIntegerPart_SingleDot() {
        Assert.True( AsciiNumberParser.TryGetIntegerPart( "12.9".AsSpan(), out ReadOnlySpan<char> integer ) );
        Assert.Equal( "12", integer.ToString() );
        Assert.True( AsciiNumberParser.TryGetIntegerPart( "12.".AsSpan(), out integer ) );
        Assert.Equal( "12", integer.ToString() );
        Assert.True( AsciiNumberParser.TryGetIntegerPart( ".5".AsSpan(), out integer ) );
        Assert.True( integer.IsEmpty );

        Assert.True( AsciiNumberParser.TryGetIntegerPart( ToUtf8( "12.9" ), out ReadOnlySpan<byte> integerBytes ) );
        Assert.Equal( "12", Encoding.UTF8.GetString( integerBytes ) );
    }

    /// <summary>
    /// 测试无小数点与多个小数点
    /// </summary>
    [Fact]
    public void TestTryGetIntegerPart_NoDotOrMultipleDots() {
        Assert.False( AsciiNumberParser.TryGetIntegerPart( "12".AsSpan(), out _ ) );
        Assert.False( AsciiNumberParser.TryGetIntegerPart( "1.2.3".AsSpan(), out _ ) );
        Assert.False( AsciiNumberParser.TryGetIntegerPart( ToUtf8( "12" ), out _ ) );
        Assert.False( AsciiNumberParser.TryGetIntegerPart( ToUtf8( "1.2.3" ), out _ ) );
    }

    #endregion

    #region TryParseDecimalSimple

    /// <summary>
    /// decimal 快路径接受的文本必须与 BCL 位级一致
    /// </summary>
    [Fact]
    public void TestTryParseDecimalSimple_MatchesBcl() {
        const NumberStyles style = NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign | NumberStyles.AllowThousands;
        string[] cases = [
            "0", "12345", "12345.678", "-12345.678", "+0.5", ".5", "-.5", "5.",
            "1.2300", "0.0000", "-0.0", "1,234.56", "123,", "1,,2", "1,2,3",
            " 123", "123 ", "\"123\"",
            "0000000000000000000000000000000000001",
            "79228162514264337593543950335",
            "0.1234567890123456789012345678",
            "79228162514264337593543950336",
            "0.12345678901234567890123456789",
            "1.23E5", ",123", "-", "+", ".", "", "abc", "1.2.3", "1.2,3", "1 2", "１",
        ];
        foreach ( string text in cases ) {
            bool expectedOk = decimal.TryParse( text, style, CultureInfo.InvariantCulture, out decimal expected );
            DecimalParseStatus charStatus = AsciiNumberParser.TryParseDecimalSimple( text.AsSpan(), out decimal charResult );
            DecimalParseStatus byteStatus = AsciiNumberParser.TryParseDecimalSimple( ToUtf8( text ), out decimal byteResult );
            Assert.Equal( charStatus, byteStatus );
            if ( charStatus == DecimalParseStatus.Success ) {
                Assert.True( expectedOk, text );
                Assert.Equal( decimal.GetBits( expected ), decimal.GetBits( charResult ) );
                Assert.Equal( decimal.GetBits( expected ), decimal.GetBits( byteResult ) );
            }
            else if ( charStatus == DecimalParseStatus.Invalid )
                Assert.False( expectedOk, text );
        }

        Assert.Equal( DecimalParseStatus.Fallback, AsciiNumberParser.TryParseDecimalSimple( "0.12345678901234567890123456789".AsSpan(), out _ ) );
        Assert.Equal( DecimalParseStatus.Fallback, AsciiNumberParser.TryParseDecimalSimple( "79228162514264337593543950335.0".AsSpan(), out _ ) );
        Assert.Equal( DecimalParseStatus.Invalid, AsciiNumberParser.TryParseDecimalSimple( "79228162514264337593543950336".AsSpan(), out _ ) );
        Assert.Equal( DecimalParseStatus.Invalid, AsciiNumberParser.TryParseDecimalSimple( "79228162514264337593543950336.".AsSpan(), out _ ) );
        Assert.Equal( DecimalParseStatus.Success, AsciiNumberParser.TryParseDecimalSimple( "5,.".AsSpan(), out _ ) );
        Assert.Equal( DecimalParseStatus.Invalid, AsciiNumberParser.TryParseDecimalSimple( "5.,".AsSpan(), out _ ) );
    }

    #endregion
}
