using System;
using System.Text;
using SafeConverter;
using Xunit;

namespace SafeConverter.Tests;

/// <summary>
/// object 类型推断测试:类型优先级、整数拓宽链与文本回退
/// </summary>
public class ObjectParserTest {

    #region 类型推断矩阵

    /// <summary>
    /// 测试 object 推断结果类型 - bool 优先于整数
    /// </summary>
    [Theory]
    [InlineData( "true", typeof( bool ) )]
    [InlineData( "false", typeof( bool ) )]
    [InlineData( "yes", typeof( bool ) )]
    [InlineData( "no", typeof( bool ) )]
    [InlineData( "1", typeof( bool ) )]
    [InlineData( "0", typeof( bool ) )]
    public void TestInfer_Bool( string text, Type expectedType ) {
        AssertInferred( ParseChar( text ), expectedType );
        AssertInferred( ParseByte( text ), expectedType );
    }

    /// <summary>
    /// 测试 object 推断结果类型 - 整数拓宽链 int → long → ulong → double
    /// </summary>
    [Theory]
    [InlineData( "123", typeof( int ) )]
    [InlineData( "-123", typeof( int ) )]
    [InlineData( "+123", typeof( int ) )]
    [InlineData( "1,234,567", typeof( int ) )]
    [InlineData( "2147483647", typeof( int ) )]
    [InlineData( "2147483648", typeof( long ) )]
    [InlineData( "-2147483649", typeof( long ) )]
    [InlineData( "9223372036854775807", typeof( long ) )]
    [InlineData( "9223372036854775808", typeof( ulong ) )]
    [InlineData( "18446744073709551615", typeof( ulong ) )]
    [InlineData( "18,446,744,073,709,551,615", typeof( ulong ) )]
    [InlineData( "18446744073709551616", typeof( double ) )]
    [InlineData( "-9223372036854775809", typeof( double ) )]
    public void TestInfer_IntegerWidening( string text, Type expectedType ) {
        AssertInferred( ParseChar( text ), expectedType );
        AssertInferred( ParseByte( text ), expectedType );
    }

    /// <summary>
    /// 测试 object 推断结果类型 - 浮点与特殊值
    /// </summary>
    [Theory]
    [InlineData( "1.5", typeof( double ) )]
    [InlineData( ".5", typeof( double ) )]
    [InlineData( "1.5e3", typeof( double ) )]
    [InlineData( "1,234.56", typeof( double ) )]
    [InlineData( "NaN", typeof( double ) )]
    [InlineData( "nan", typeof( double ) )]
    [InlineData( "Infinity", typeof( double ) )]
    [InlineData( "-infinity", typeof( double ) )]
    public void TestInfer_Float( string text, Type expectedType ) {
        AssertInferred( ParseChar( text ), expectedType );
        AssertInferred( ParseByte( text ), expectedType );
    }

    /// <summary>
    /// 测试 object 推断结果类型 - Guid 常见形状
    /// </summary>
    [Theory]
    [InlineData( "d3b07384-d9a0-4c9e-8a2b-9f9f6a1e2b3c" )]
    [InlineData( "abcdef0123456789abcdef0123456789" )]
    [InlineData( "(d3b07384-d9a0-4c9e-8a2b-9f9f6a1e2b3c)" )]
    [InlineData( "{0xd3b07384,0xd9a0,0x4c9e,{0x8a,0x2b,0x9f,0x9f,0x6a,0x1e,0x2b,0x3c}}" )]
    public void TestInfer_Guid( string text ) {
        object charValue = ParseChar( text );
        object byteValue = ParseByte( text );
        Assert.IsType<Guid>( charValue );
        Assert.IsType<Guid>( byteValue );
        Assert.Equal( (Guid)charValue, (Guid)byteValue );
    }

    /// <summary>
    /// 测试 object 推断结果类型 - 日期时间与时长
    /// </summary>
    [Theory]
    [InlineData( "2023-01-15", typeof( DateTime ) )]
    [InlineData( "2023-01-15T12:34:56", typeof( DateTime ) )]
    [InlineData( "2023-01-15 12:34:56", typeof( DateTime ) )]
    [InlineData( "2023-01-15T12:34:56+08:00", typeof( DateTime ) )]
    [InlineData( "Jan 15, 2023", typeof( DateTime ) )]
    [InlineData( "15Jan2023", typeof( DateTime ) )]
    [InlineData( "12:34:56", typeof( DateTime ) )]
    [InlineData( "1.2.3", typeof( DateTime ) )]
    [InlineData( "1h30m", typeof( TimeSpan ) )]
    [InlineData( "1.5h", typeof( TimeSpan ) )]
    [InlineData( "-1h30m", typeof( TimeSpan ) )]
    [InlineData( "1d", typeof( TimeSpan ) )]
    [InlineData( "1M", typeof( TimeSpan ) )]
    [InlineData( "1MS", typeof( TimeSpan ) )]
    public void TestInfer_DateAndDuration( string text, Type expectedType ) {
        AssertInferred( ParseChar( text ), expectedType );
        AssertInferred( ParseByte( text ), expectedType );
    }

    /// <summary>
    /// 测试 object 推断结果类型 - 文本回退
    /// </summary>
    [Theory]
    [InlineData( "hello" )]
    [InlineData( "hello123" )]
    [InlineData( "abc123" )]
    [InlineData( "2023-99-99" )]
    [InlineData( "你好，世界" )]
    [InlineData( "a" )]
    public void TestInfer_StringFallback( string text ) {
        object charValue = ParseChar( text );
        object byteValue = ParseByte( text );
        Assert.IsType<string>( charValue );
        Assert.IsType<string>( byteValue );
        Assert.Equal( text, charValue );
        Assert.Equal( text, byteValue );
    }

    /// <summary>
    /// 测试 object 推断 - 清洗后按内容推断
    /// </summary>
    [Fact]
    public void TestInfer_CleanedInput() {
        Assert.Equal( 123, ParseChar( "  \"123\"  " ) );
        Assert.Equal( 123, ParseByte( "  \"123\"  " ) );
        Assert.Equal( "hello", ParseChar( "  hello  " ) );
        Assert.Equal( "hello", ParseByte( "  hello  " ) );
    }

    #endregion

    #region 边界

    /// <summary>
    /// 测试 object 推断 - ulong 边界值
    /// </summary>
    [Fact]
    public void TestInfer_UInt64Boundary() {
        Assert.Equal( ulong.MaxValue, ParseChar( "18446744073709551615" ) );
        Assert.Equal( ulong.MaxValue, ParseByte( "18446744073709551615" ) );
        Assert.Equal( (ulong)long.MaxValue + 1, ParseChar( "9223372036854775808" ) );
        Assert.Equal( (ulong)long.MaxValue + 1, ParseByte( "9223372036854775808" ) );
        Assert.IsType<double>( ParseChar( "18446744073709551616" ) );
        Assert.IsType<double>( ParseByte( "18446744073709551616" ) );
    }

    /// <summary>
    /// 测试 object 推断 - 空输入走顶层判定
    /// </summary>
    [Fact]
    public void TestInfer_Empty() {
        Assert.False( CharSpanParser.TryParse<object>( ReadOnlySpan<char>.Empty, out _ ) );
        Assert.False( ByteSpanParser.TryParse<object>( ReadOnlySpan<byte>.Empty, out _ ) );
        Assert.False( CharSpanParser.TryParse<object>( "   ".AsSpan(), out _ ) );
        Assert.False( ByteSpanParser.TryParse<object>( "   "u8, out _ ) );
    }

    /// <summary>
    /// 测试 object 推断 - Unicode 空白语义按入口元素类型保持
    /// </summary>
    [Fact]
    public void TestInfer_UnicodeWhitespaceSemanticsPreserved() {
        Assert.Equal( TimeSpan.FromHours( 1 ), ParseChar( "1h\u00A0" ) );
        object byteValue = ParseByte( "1h\u00A0" );
        Assert.IsType<string>( byteValue );
        Assert.Equal( "1h\u00A0", byteValue );
    }

    /// <summary>
    /// 测试 TryParseObject 错误泛型参数返回 false
    /// </summary>
    [Fact]
    public void TestTryParseObject_WrongGenericArgument() {
        Assert.False( CharSpanParser.TryParseObject<int>( "1".AsSpan(), out _ ) );
        Assert.False( ByteSpanParser.TryParseObject<int>( "1"u8, out _ ) );
    }

    /// <summary>
    /// 测试 TryParseObject 空输入与顶层入口一致返回空字符串
    /// </summary>
    [Fact]
    public void TestTryParseObject_EmptySpan() {
        Assert.True( CharSpanParser.TryParseObject<object>( ReadOnlySpan<char>.Empty, out object charValue ) );
        Assert.True( ByteSpanParser.TryParseObject<object>( ReadOnlySpan<byte>.Empty, out object byteValue ) );
        Assert.Equal( string.Empty, charValue );
        Assert.Equal( string.Empty, byteValue );
    }

    #endregion

    #region 差分

    /// <summary>
    /// 测试 Char 与 Byte 两个入口在随机语料上推断结果一致
    /// </summary>
    [Fact]
    public void TestInfer_CharAndByte_Consistent() {
        var random = new Random( 20261118 );
        string[] tokens = [
            "true", "false", "yes", "no", "NaN", "NaN", "Infinity", "-Infinity",
            "2023-01-15", "2023-01-15T12:34:56", "2023-01-15T12:34:56+08:00",
            "1h30m", "1.5h", "12:34:56", "Jan 15, 2023", "1.2.3",
            "d3b07384-d9a0-4c9e-8a2b-9f9f6a1e2b3c", "abcdef0123456789abcdef0123456789",
            "0x10", "1,234,567", "1,234.56", "18446744073709551615", "9223372036854775808",
            "hello", "abc123", "2023-99-99", "\"123\"", "  42  ",
        ];
        for ( int i = 0; i < 20000; i++ ) {
            string text = Generate( random, tokens );
            if ( text.Length == 0 || string.IsNullOrWhiteSpace( text ) )
                continue;
            bool charOk = CharSpanParser.TryParse<object>( text.AsSpan(), out object charValue );
            bool byteOk = ByteSpanParser.TryParse<object>( Encoding.UTF8.GetBytes( text ), out object byteValue );
            Assert.Equal( charOk, byteOk );
            if ( charOk == false )
                continue;
            Assert.Equal( charValue?.GetType(), byteValue?.GetType() );
            Assert.True( object.Equals( charValue, byteValue ), $"输入: {text} Char={charValue} Byte={byteValue}" );
        }
    }

    /// <summary>
    /// 生成随机输入
    /// </summary>
    private static string Generate( Random random, string[] tokens ) {
        int kind = random.Next( 6 );
        if ( kind == 0 )
            return tokens[random.Next( tokens.Length )];
        if ( kind == 1 )
            return RandomAscii( random, random.Next( 0, 24 ) );
        if ( kind == 2 )
            return RandomDigits( random, random.Next( 1, 25 ) );
        if ( kind == 3 ) {
            int integerDigits = random.Next( 1, 20 );
            int fractionDigits = random.Next( 0, 8 );
            string sign = random.Next( 4 ) == 0 ? "-" : "";
            string fraction = fractionDigits == 0 ? "" : "." + RandomDigits( random, fractionDigits );
            string exponent = random.Next( 3 ) == 0 ? "e" + ( random.Next( 2 ) == 0 ? "+" : "-" ) + random.Next( 0, 300 ) : "";
            return sign + RandomDigits( random, integerDigits ) + fraction + exponent;
        }
        if ( kind == 4 ) {
            const string alphabet = "0123456789abcdef-:.{},() +,eE";
            int length = random.Next( 1, 40 );
            var buffer = new char[length];
            for ( int i = 0; i < length; i++ )
                buffer[i] = alphabet[random.Next( alphabet.Length )];
            return new string( buffer );
        }
        return RandomAscii( random, random.Next( 0, 8 ) ) + RandomDigits( random, random.Next( 1, 12 ) );
    }

    /// <summary>
    /// 生成随机 ASCII 字母文本
    /// </summary>
    private static string RandomAscii( Random random, int length ) {
        const string alphabet = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";
        var buffer = new char[length];
        for ( int i = 0; i < length; i++ )
            buffer[i] = alphabet[random.Next( alphabet.Length )];
        return new string( buffer );
    }

    /// <summary>
    /// 生成随机数字文本
    /// </summary>
    private static string RandomDigits( Random random, int length ) {
        var buffer = new char[length];
        for ( int i = 0; i < length; i++ )
            buffer[i] = (char)( '0' + random.Next( 10 ) );
        return new string( buffer );
    }

    #endregion

    #region 辅助

    /// <summary>
    /// 通过 char 入口解析为 object
    /// </summary>
    private static object ParseChar( string text ) {
        return CharSpanParser.TryParse<object>( text.AsSpan(), out object result ) ? result : null;
    }

    /// <summary>
    /// 通过 UTF-8 入口解析为 object
    /// </summary>
    private static object ParseByte( string text ) {
        return ByteSpanParser.TryParse<object>( Encoding.UTF8.GetBytes( text ), out object result ) ? result : null;
    }

    /// <summary>
    /// 断言推断结果类型
    /// </summary>
    private static void AssertInferred( object value, Type expectedType ) {
        Assert.NotNull( value );
        Assert.IsType( expectedType, value );
    }

    #endregion
}
