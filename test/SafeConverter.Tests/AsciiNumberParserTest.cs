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
}
