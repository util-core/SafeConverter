using SafeConverter;
namespace SafeConverter.Tests;

/// <summary>
/// 字符 Span 解析器测试
/// </summary>
public class CharSpanParserTest {
    /// <summary>
    /// 调用 TryParse 并返回解析值,失败时返回默认值
    /// </summary>
    private static T TryParseOrDefault<T>( ReadOnlySpan<char> input, bool isClean = true ) {
        CharSpanParser.TryParse<T>( input, isClean, out var result );
        return result;
    }

    /// <summary>
    /// 测试解析为 sbyte
    /// </summary>
    [Fact]
    public void TestTryParse_SByte() {
        // 空白类输入
        ReadOnlySpan<char> input = null;
        Assert.Equal( (sbyte)0, TryParseOrDefault<sbyte>( input ) );
        Assert.Equal( (sbyte)0, TryParseOrDefault<sbyte>( "" ) );
        Assert.Equal( (sbyte)0, TryParseOrDefault<sbyte>( " " ) );
        Assert.Equal( (sbyte)0, TryParseOrDefault<sbyte>( "\t" ) );
        Assert.Equal( (sbyte)0, TryParseOrDefault<sbyte>( "\n" ) );

        // 非法文本、乱码、不支持十六进制字符串
        Assert.Equal( (sbyte)0, TryParseOrDefault<sbyte>( "abc" ) );
        Assert.Equal( (sbyte)0, TryParseOrDefault<sbyte>( "12a3" ) );
        Assert.Equal( (sbyte)0, TryParseOrDefault<sbyte>( "xx0xFFyy" ) );
        Assert.Equal( (sbyte)16, TryParseOrDefault<sbyte>( "0x10" ) );
        Assert.Equal( (sbyte)127, TryParseOrDefault<sbyte>( "0X7F" ) );
        Assert.Equal( sbyte.MinValue, TryParseOrDefault<sbyte>( "0x80" ) );
        Assert.Equal( (sbyte)0, TryParseOrDefault<sbyte>( "0x" ) );
        Assert.Equal( (sbyte)0, TryParseOrDefault<sbyte>( "0X" ) );
        Assert.Equal( (sbyte)0, TryParseOrDefault<sbyte>( "0xgg" ) );

        // 数值越界
        Assert.Equal( (sbyte)0, TryParseOrDefault<sbyte>( "128" ) );
        Assert.Equal( (sbyte)0, TryParseOrDefault<sbyte>( "-129" ) );
        Assert.Equal( (sbyte)0, TryParseOrDefault<sbyte>( "9999" ) );

        // 带前后空格合法数字
        Assert.Equal( (sbyte)123, TryParseOrDefault<sbyte>( " 123 " ) );
        Assert.Equal( (sbyte)12, TryParseOrDefault<sbyte>( " 12.3 " ) );
        Assert.Equal( (sbyte)-60, TryParseOrDefault<sbyte>( " -60 " ) );

        // 合法十进制极值
        Assert.Equal( (sbyte)0, TryParseOrDefault<sbyte>( "0" ) );
        Assert.Equal( (sbyte)123, TryParseOrDefault<sbyte>( "123" ) );
        Assert.Equal( sbyte.MaxValue, TryParseOrDefault<sbyte>( "127" ) );
        Assert.Equal( sbyte.MinValue, TryParseOrDefault<sbyte>( "-128" ) );
        Assert.Equal( (sbyte)-50, TryParseOrDefault<sbyte>( "-50" ) );
    }

    /// <summary>
    /// 测试解析为 sbyte?
    /// </summary>
    [Fact]
    public void TestTryParse_NullableSByte() {
        // 空白类输入
        Assert.Null( TryParseOrDefault<sbyte?>( "" ) );
        Assert.Null( TryParseOrDefault<sbyte?>( "   " ) );
        Assert.Null( TryParseOrDefault<sbyte?>( "\t" ) );
        Assert.Null( TryParseOrDefault<sbyte?>( "\n" ) );

        // 非法文本、乱码、不支持十六进制字符串
        Assert.Null( TryParseOrDefault<sbyte?>( "abc" ) );
        Assert.Null( TryParseOrDefault<sbyte?>( "12a3" ) );
        Assert.Null( TryParseOrDefault<sbyte?>( "xx0xFFyy" ) );
        Assert.Equal( (sbyte?)16, TryParseOrDefault<sbyte?>( "0x10" ) );
        Assert.Equal( (sbyte?)127, TryParseOrDefault<sbyte?>( "0X7F" ) );
        Assert.Equal( (sbyte?)sbyte.MinValue, TryParseOrDefault<sbyte?>( "0x80" ) );
        Assert.Null( TryParseOrDefault<sbyte?>( "0x" ) );
        Assert.Null( TryParseOrDefault<sbyte?>( "0X" ) );
        Assert.Null( TryParseOrDefault<sbyte?>( "0xgg" ) );

        // 数值越界
        Assert.Null( TryParseOrDefault<sbyte?>( "128" ) );
        Assert.Null( TryParseOrDefault<sbyte?>( "-129" ) );
        Assert.Null( TryParseOrDefault<sbyte?>( "9999" ) );

        // 带前后空格合法数字
        Assert.Equal( (sbyte?)123, TryParseOrDefault<sbyte?>( " 123 " ) );
        Assert.Equal( (sbyte?)12, TryParseOrDefault<sbyte?>( " 12.3 " ) );
        Assert.Equal( (sbyte?)-60, TryParseOrDefault<sbyte?>( " -60 " ) );

        // 合法十进制极值
        Assert.Equal( (sbyte?)0, TryParseOrDefault<sbyte?>( "0" ) );
        Assert.Equal( (sbyte?)123, TryParseOrDefault<sbyte?>( "123" ) );
        Assert.Equal( sbyte.MaxValue, TryParseOrDefault<sbyte?>( "127" ) );
        Assert.Equal( sbyte.MinValue, TryParseOrDefault<sbyte?>( "-128" ) );
        Assert.Equal( (sbyte?)-50, TryParseOrDefault<sbyte?>( "-50" ) );
    }

    /// <summary>
    /// 测试 sbyte 解析返回值与失败默认值
    /// </summary>
    [Fact]
    public void TestTryParse_SByte_ReturnValueAndDefault() {
        Assert.True( CharSpanParser.TryParse<sbyte>( "0".AsSpan(), out sbyte zero ) );
        Assert.Equal( (sbyte)0, zero );
        string[] success = [ "+123", "-0", "-128", "-123.45", "0,127", "-0,128", "123.45", "0x7F", "0x80", "127" ];
        sbyte[] expected = [ 123, 0, sbyte.MinValue, -123, sbyte.MaxValue, sbyte.MinValue, 123, sbyte.MaxValue, sbyte.MinValue, sbyte.MaxValue ];
        for ( int i = 0; i < success.Length; i++ ) {
            Assert.True( CharSpanParser.TryParse<sbyte>( success[i].AsSpan(), out sbyte parsed ) );
            Assert.Equal( expected[i], parsed );
        }
        string[] failures = [ "", "   ", "abc", "123abc", "128", "-129", "1,234", "1.2.3", "0x100" ];
        foreach ( string text in failures ) {
            Assert.False( CharSpanParser.TryParse<sbyte>( text.AsSpan(), out sbyte failed ) );
            Assert.Equal( default(sbyte), failed );
        }
        Assert.True( CharSpanParser.TryParse<sbyte?>( "0".AsSpan(), out sbyte? nullableZero ) );
        Assert.Equal( (sbyte?)0, nullableZero );
        foreach ( string text in failures ) {
            Assert.False( CharSpanParser.TryParse<sbyte?>( text.AsSpan(), out sbyte? failedNullable ) );
            Assert.Null( failedNullable );
        }
        Assert.True( CharSpanParser.TryParse<sbyte>( "\"123\"".AsSpan(), true, out sbyte quoted ) );
        Assert.Equal( (sbyte)123, quoted );
        Assert.False( CharSpanParser.TryParse<sbyte>( "\"123\"".AsSpan(), false, out sbyte unclean ) );
        Assert.Equal( default(sbyte), unclean );
        Assert.True( CharSpanParser.TryParse<sbyte>( " -123 ".AsSpan(), false, out sbyte spacedRaw ) );
        Assert.Equal( (sbyte)-123, spacedRaw );
    }

    /// <summary>
    /// 测试解析为 byte
    /// </summary>
    [Fact]
    public void TestTryParse_Byte() {
        // 空白类输入
        Assert.Equal( (byte)0, TryParseOrDefault<byte>( "" ) );
        Assert.Equal( (byte)0, TryParseOrDefault<byte>( " " ) );
        Assert.Equal( (byte)0, TryParseOrDefault<byte>( "\t" ) );
        Assert.Equal( (byte)0, TryParseOrDefault<byte>( "\n" ) );

        // 非法文本、乱码
        Assert.Equal( (byte)0, TryParseOrDefault<byte>( "abc" ) );
        Assert.Equal( (byte)0, TryParseOrDefault<byte>( "12a3" ) );
        Assert.Equal( (byte)0, TryParseOrDefault<byte>( "xx0xFFyy" ) );

        // 数值越界
        Assert.Equal( (byte)0, TryParseOrDefault<byte>( "256" ) );
        Assert.Equal( (byte)0, TryParseOrDefault<byte>( "-1" ) );
        Assert.Equal( (byte)0, TryParseOrDefault<byte>( "9999" ) );
        Assert.Equal( (byte)0, TryParseOrDefault<byte>( "0x100" ) );

        // 不完整十六进制
        Assert.Equal( (byte)0, TryParseOrDefault<byte>( "0x" ) );
        Assert.Equal( (byte)0, TryParseOrDefault<byte>( "0X" ) );
        Assert.Equal( (byte)0, TryParseOrDefault<byte>( "0xgg" ) );

        // 带前后空格合法数字
        Assert.Equal( (byte)123, TryParseOrDefault<byte>( " 123 " ) );
        Assert.Equal( (byte)16, TryParseOrDefault<byte>( " 0x10 " ) );

        // 合法十进制极值
        Assert.Equal( (byte)0, TryParseOrDefault<byte>( "0" ) );
        Assert.Equal( (byte)123, TryParseOrDefault<byte>( "123" ) );
        Assert.Equal( (byte)12, TryParseOrDefault<byte>( "12.3" ) );
        Assert.Equal( (byte)255, TryParseOrDefault<byte>( "255" ) );

        // 合法十六进制大小写
        Assert.Equal( (byte)16, TryParseOrDefault<byte>( "0x10" ) );
        Assert.Equal( (byte)255, TryParseOrDefault<byte>( "0xFF" ) );
        Assert.Equal( (byte)10, TryParseOrDefault<byte>( "0xa" ) );
        Assert.Equal( (byte)15, TryParseOrDefault<byte>( "0X0F" ) );
        Assert.Equal( (byte)170, TryParseOrDefault<byte>( "0XAA" ) );
    }

    /// <summary>
    /// 测试解析为 byte?
    /// </summary>
    [Fact]
    public void TestTryParse_NullableByte() {
        // 空白类输入
        Assert.Null( TryParseOrDefault<byte?>( "" ) );
        Assert.Null( TryParseOrDefault<byte?>( "   " ) );
        Assert.Null( TryParseOrDefault<byte?>( "\t" ) );
        Assert.Null( TryParseOrDefault<byte?>( "\n" ) );

        // 非法文本、乱码
        Assert.Null( TryParseOrDefault<byte?>( "abc" ) );
        Assert.Null( TryParseOrDefault<byte?>( "12a3" ) );
        Assert.Null( TryParseOrDefault<byte?>( "xx0xFFyy" ) );

        // 数值越界
        Assert.Null( TryParseOrDefault<byte?>( "256" ) );
        Assert.Null( TryParseOrDefault<byte?>( "-1" ) );
        Assert.Null( TryParseOrDefault<byte?>( "9999" ) );
        Assert.Null( TryParseOrDefault<byte?>( "0x100" ) );

        // 不完整十六进制
        Assert.Null( TryParseOrDefault<byte?>( "0x" ) );
        Assert.Null( TryParseOrDefault<byte?>( "0X" ) );
        Assert.Null( TryParseOrDefault<byte?>( "0xgg" ) );

        // 带前后空格合法数字
        Assert.Equal( (byte?)123, TryParseOrDefault<byte?>( " 123 " ) );
        Assert.Equal( (byte?)16, TryParseOrDefault<byte?>( " 0x10 " ) );

        // 合法十进制极值
        Assert.Equal( (byte?)0, TryParseOrDefault<byte?>( "0" ) );
        Assert.Equal( (byte?)123, TryParseOrDefault<byte?>( "123" ) );
        Assert.Equal( (byte?)12, TryParseOrDefault<byte?>( "12.3" ) );
        Assert.Equal( (byte?)255, TryParseOrDefault<byte?>( "255" ) );

        // 合法十六进制大小写
        Assert.Equal( (byte?)16, TryParseOrDefault<byte?>( "0x10" ) );
        Assert.Equal( (byte?)255, TryParseOrDefault<byte?>( "0xFF" ) );
        Assert.Equal( (byte?)10, TryParseOrDefault<byte?>( "0xa" ) );
        Assert.Equal( (byte?)15, TryParseOrDefault<byte?>( "0X0F" ) );
        Assert.Equal( (byte?)170, TryParseOrDefault<byte?>( "0XAA" ) );
    }

    /// <summary>
    /// 测试 byte 返回值、默认值区分与本轮核心形状
    /// </summary>
    [Fact]
    public void TestTryParse_Byte_ReturnValueAndDefault() {
        Assert.True( CharSpanParser.TryParse<byte>( "0".AsSpan(), out byte zero ) );
        Assert.Equal( (byte)0, zero );
        string[] success = [ "+123", "-0", "0,255", "2,55", "123.45", "0xFF", "255" ];
        byte[] expected = [ 123, 0, byte.MaxValue, byte.MaxValue, 123, byte.MaxValue, byte.MaxValue ];
        for ( int i = 0; i < success.Length; i++ ) {
            Assert.True( CharSpanParser.TryParse<byte>( success[i].AsSpan(), out byte parsed ) );
            Assert.Equal( expected[i], parsed );
        }
        string[] failures = [ "", "   ", "abc", "123abc", "256", "-1", "1,234", "-1,23", "1.2.3", "0x100" ];
        foreach ( string text in failures ) {
            Assert.False( CharSpanParser.TryParse<byte>( text.AsSpan(), out byte failed ) );
            Assert.Equal( default(byte), failed );
        }
        Assert.True( CharSpanParser.TryParse<byte?>( "0".AsSpan(), out byte? nullableZero ) );
        Assert.Equal( (byte?)0, nullableZero );
        foreach ( string text in failures ) {
            Assert.False( CharSpanParser.TryParse<byte?>( text.AsSpan(), out byte? failedNullable ) );
            Assert.Null( failedNullable );
        }
        Assert.True( CharSpanParser.TryParse<byte>( "\"123\"".AsSpan(), true, out byte quoted ) );
        Assert.Equal( (byte)123, quoted );
        Assert.False( CharSpanParser.TryParse<byte>( "\"123\"".AsSpan(), false, out byte unclean ) );
        Assert.Equal( default(byte), unclean );
        Assert.True( CharSpanParser.TryParse<byte>( " 123 ".AsSpan(), false, out byte spacedRaw ) );
        Assert.Equal( (byte)123, spacedRaw );
    }

    /// <summary>
    /// 测试解析为 short
    /// </summary>
    [Fact]
    public void TestTryParse_Short() {
        // 空白类输入
        Assert.Equal( (short)0, TryParseOrDefault<short>( "" ) );
        Assert.Equal( (short)0, TryParseOrDefault<short>( " " ) );
        Assert.Equal( (short)0, TryParseOrDefault<short>( "\t" ) );
        Assert.Equal( (short)0, TryParseOrDefault<short>( "\n" ) );

        // 非法文本与乱码不支持,十六进制按 0x 前缀解析
        Assert.Equal( (short)0, TryParseOrDefault<short>( "abc" ) );
        Assert.Equal( (short)0, TryParseOrDefault<short>( "12a3" ) );
        Assert.Equal( (short)0, TryParseOrDefault<short>( "xx0xFFyy" ) );
        Assert.Equal( (short)16, TryParseOrDefault<short>( "0x10" ) );
        Assert.Equal( (short)32767, TryParseOrDefault<short>( "0X7FFF" ) );
        Assert.Equal( short.MinValue, TryParseOrDefault<short>( "0x8000" ) );
        Assert.Equal( (short)0, TryParseOrDefault<short>( "0x" ) );
        Assert.Equal( (short)0, TryParseOrDefault<short>( "0X" ) );
        Assert.Equal( (short)0, TryParseOrDefault<short>( "0xgg" ) );

        // 数值越界
        Assert.Equal( (short)0, TryParseOrDefault<short>( "32768" ) );
        Assert.Equal( (short)0, TryParseOrDefault<short>( "-32769" ) );
        Assert.Equal( (short)0, TryParseOrDefault<short>( "999999" ) );

        // 带前后空格合法数字
        Assert.Equal( (short)1234, TryParseOrDefault<short>( " 1234 " ) );
        Assert.Equal( (short)123, TryParseOrDefault<short>( " 123.4 " ) );
        Assert.Equal( (short)-600, TryParseOrDefault<short>( " -600 " ) );

        // 合法十进制极值
        Assert.Equal( (short)0, TryParseOrDefault<short>( "0" ) );
        Assert.Equal( (short)1234, TryParseOrDefault<short>( "1234" ) );
        Assert.Equal( (short)123, TryParseOrDefault<short>( "123.4" ) );
        Assert.Equal( short.MaxValue, TryParseOrDefault<short>( "32767" ) );
        Assert.Equal( short.MinValue, TryParseOrDefault<short>( "-32768" ) );
        Assert.Equal( (short)-500, TryParseOrDefault<short>( "-500" ) );
    }

    /// <summary>
    /// 测试解析为 short?
    /// </summary>
    [Fact]
    public void TestTryParse_NullableShort() {
        // 空白类输入
        Assert.Null( TryParseOrDefault<short?>( "" ) );
        Assert.Null( TryParseOrDefault<short?>( "   " ) );
        Assert.Null( TryParseOrDefault<short?>( "\t" ) );
        Assert.Null( TryParseOrDefault<short?>( "\n" ) );

        // 非法文本与乱码不支持,十六进制按 0x 前缀解析
        Assert.Null( TryParseOrDefault<short?>( "abc" ) );
        Assert.Null( TryParseOrDefault<short?>( "12a3" ) );
        Assert.Null( TryParseOrDefault<short?>( "xx0xFFyy" ) );
        Assert.Equal( (short?)16, TryParseOrDefault<short?>( "0x10" ) );
        Assert.Equal( (short?)32767, TryParseOrDefault<short?>( "0X7FFF" ) );
        Assert.Equal( (short?)short.MinValue, TryParseOrDefault<short?>( "0x8000" ) );
        Assert.Null( TryParseOrDefault<short?>( "0x" ) );
        Assert.Null( TryParseOrDefault<short?>( "0X" ) );
        Assert.Null( TryParseOrDefault<short?>( "0xgg" ) );

        // 数值越界
        Assert.Null( TryParseOrDefault<short?>( "32768" ) );
        Assert.Null( TryParseOrDefault<short?>( "-32769" ) );
        Assert.Null( TryParseOrDefault<short?>( "999999" ) );

        // 带前后空格合法数字
        Assert.Equal( (short?)1234, TryParseOrDefault<short?>( " 1234 " ) );
        Assert.Equal( (short?)123, TryParseOrDefault<short?>( " 123.4 " ) );
        Assert.Equal( (short?)-600, TryParseOrDefault<short?>( " -600 " ) );

        // 合法十进制极值
        Assert.Equal( (short?)0, TryParseOrDefault<short?>( "0" ) );
        Assert.Equal( (short?)1234, TryParseOrDefault<short?>( "1234" ) );
        Assert.Equal( short.MaxValue, TryParseOrDefault<short?>( "32767" ) );
        Assert.Equal( short.MinValue, TryParseOrDefault<short?>( "-32768" ) );
        Assert.Equal( (short?)-500, TryParseOrDefault<short?>( "-500" ) );
    }

    /// <summary>
    /// 测试 short 返回值、默认值区分与本轮核心形状
    /// </summary>
    [Fact]
    public void TestTryParse_Short_ReturnValueAndDefault() {
        Assert.True( CharSpanParser.TryParse<short>( "0".AsSpan(), out short zero ) );
        Assert.Equal( (short)0, zero );
        string[] success = [ "+1234", "1,234", "-1234.56", "0x7FFF", "-32768", "32767" ];
        short[] expected = [ 1234, 1234, -1234, short.MaxValue, short.MinValue, short.MaxValue ];
        for ( int i = 0; i < success.Length; i++ ) {
            Assert.True( CharSpanParser.TryParse<short>( success[i].AsSpan(), out short parsed ) );
            Assert.Equal( expected[i], parsed );
        }
        string[] failures = [ "", "   ", "abc", "1234abc", "32768", "-32769", "1.2.3" ];
        foreach ( string text in failures ) {
            Assert.False( CharSpanParser.TryParse<short>( text.AsSpan(), out short failed ) );
            Assert.Equal( default(short), failed );
        }
        Assert.True( CharSpanParser.TryParse<short?>( "0".AsSpan(), out short? nullableZero ) );
        Assert.Equal( (short?)0, nullableZero );
        foreach ( string text in failures ) {
            Assert.False( CharSpanParser.TryParse<short?>( text.AsSpan(), out short? failedNullable ) );
            Assert.Null( failedNullable );
        }
        Assert.True( CharSpanParser.TryParse<short>( "\"1234\"".AsSpan(), true, out short quoted ) );
        Assert.Equal( (short)1234, quoted );
        Assert.False( CharSpanParser.TryParse<short>( "\"1234\"".AsSpan(), false, out short unclean ) );
        Assert.Equal( default(short), unclean );
        Assert.True( CharSpanParser.TryParse<short>( " 1234 ".AsSpan(), false, out short spacedRaw ) );
        Assert.Equal( (short)1234, spacedRaw );
    }

    /// <summary>
    /// 测试解析为 ushort
    /// </summary>
    [Fact]
    public void TestTryParse_UShort() {
        // 空白类输入
        Assert.Equal( (ushort)0, TryParseOrDefault<ushort>( "" ) );
        Assert.Equal( (ushort)0, TryParseOrDefault<ushort>( " " ) );
        Assert.Equal( (ushort)0, TryParseOrDefault<ushort>( "\t" ) );
        Assert.Equal( (ushort)0, TryParseOrDefault<ushort>( "\n" ) );

        // 非法文本、乱码
        Assert.Equal( (ushort)0, TryParseOrDefault<ushort>( "abc" ) );
        Assert.Equal( (ushort)0, TryParseOrDefault<ushort>( "12a3" ) );
        Assert.Equal( (ushort)0, TryParseOrDefault<ushort>( "xx0xFFyy" ) );

        // 数值越界
        Assert.Equal( (ushort)0, TryParseOrDefault<ushort>( "65536" ) );
        Assert.Equal( (ushort)0, TryParseOrDefault<ushort>( "-1" ) );
        Assert.Equal( (ushort)0, TryParseOrDefault<ushort>( "999999" ) );
        Assert.Equal( (ushort)0, TryParseOrDefault<ushort>( "0x10000" ) );

        // 不完整/非法十六进制
        Assert.Equal( (ushort)0, TryParseOrDefault<ushort>( "0x" ) );
        Assert.Equal( (ushort)0, TryParseOrDefault<ushort>( "0X" ) );
        Assert.Equal( (ushort)0, TryParseOrDefault<ushort>( "0xgg" ) );

        // 带前后空格合法数字
        Assert.Equal( (ushort)1234, TryParseOrDefault<ushort>( " 1234 " ) );
        Assert.Equal( (ushort)16, TryParseOrDefault<ushort>( " 0x10 " ) );

        // 合法十进制极值
        Assert.Equal( (ushort)0, TryParseOrDefault<ushort>( "0" ) );
        Assert.Equal( (ushort)1234, TryParseOrDefault<ushort>( "1234" ) );
        Assert.Equal( (ushort)123, TryParseOrDefault<ushort>( "123.4" ) );
        Assert.Equal( ushort.MaxValue, TryParseOrDefault<ushort>( "65535" ) );

        // 合法十六进制大小写
        Assert.Equal( (ushort)16, TryParseOrDefault<ushort>( "0x10" ) );
        Assert.Equal( (ushort)65535, TryParseOrDefault<ushort>( "0xFFFF" ) );
        Assert.Equal( (ushort)10, TryParseOrDefault<ushort>( "0xa" ) );
        Assert.Equal( (ushort)15, TryParseOrDefault<ushort>( "0X0F" ) );
        Assert.Equal( (ushort)43690, TryParseOrDefault<ushort>( "0XAAAA" ) );
    }

    /// <summary>
    /// 测试解析为 ushort?
    /// </summary>
    [Fact]
    public void TestTryParse_NullableUShort() {
        // 空白类输入
        Assert.Null( TryParseOrDefault<ushort?>( "" ) );
        Assert.Null( TryParseOrDefault<ushort?>( "   " ) );
        Assert.Null( TryParseOrDefault<ushort?>( "\t" ) );
        Assert.Null( TryParseOrDefault<ushort?>( "\n" ) );

        // 非法文本、乱码
        Assert.Null( TryParseOrDefault<ushort?>( "abc" ) );
        Assert.Null( TryParseOrDefault<ushort?>( "12a3" ) );
        Assert.Null( TryParseOrDefault<ushort?>( "xx0xFFyy" ) );

        // 数值越界
        Assert.Null( TryParseOrDefault<ushort?>( "65536" ) );
        Assert.Null( TryParseOrDefault<ushort?>( "-1" ) );
        Assert.Null( TryParseOrDefault<ushort?>( "999999" ) );
        Assert.Null( TryParseOrDefault<ushort?>( "0x10000" ) );

        // 不完整/非法十六进制
        Assert.Null( TryParseOrDefault<ushort?>( "0x" ) );
        Assert.Null( TryParseOrDefault<ushort?>( "0X" ) );
        Assert.Null( TryParseOrDefault<ushort?>( "0xgg" ) );

        // 带前后空格合法数字
        Assert.Equal( (ushort?)1234, TryParseOrDefault<ushort?>( " 1234 " ) );
        Assert.Equal( (ushort?)16, TryParseOrDefault<ushort?>( " 0x10 " ) );

        // 合法十进制极值
        Assert.Equal( (ushort?)0, TryParseOrDefault<ushort?>( "0" ) );
        Assert.Equal( (ushort?)1234, TryParseOrDefault<ushort?>( "1234" ) );
        Assert.Equal( (ushort?)123, TryParseOrDefault<ushort?>( "123.4" ) );
        Assert.Equal( (ushort?)ushort.MaxValue, TryParseOrDefault<ushort?>( "65535" ) );

        // 合法十六进制大小写
        Assert.Equal( (ushort?)16, TryParseOrDefault<ushort?>( "0x10" ) );
        Assert.Equal( (ushort?)65535, TryParseOrDefault<ushort?>( "0xFFFF" ) );
        Assert.Equal( (ushort?)10, TryParseOrDefault<ushort?>( "0xa" ) );
        Assert.Equal( (ushort?)15, TryParseOrDefault<ushort?>( "0X0F" ) );
        Assert.Equal( (ushort?)43690, TryParseOrDefault<ushort?>( "0XAAAA" ) );
    }

    /// <summary>
    /// 测试 ushort 返回值、默认值区分与本轮核心形状
    /// </summary>
    [Fact]
    public void TestTryParse_UShort_ReturnValueAndDefault() {
        Assert.True( CharSpanParser.TryParse<ushort>( "0".AsSpan(), out ushort zero ) );
        Assert.Equal( (ushort)0, zero );
        string[] success = [ "+1234", "-0", "1,234", "65,535", "1234.56", "0xFFFF", "65535" ];
        ushort[] expected = [ 1234, 0, 1234, ushort.MaxValue, 1234, ushort.MaxValue, ushort.MaxValue ];
        for ( int i = 0; i < success.Length; i++ ) {
            Assert.True( CharSpanParser.TryParse<ushort>( success[i].AsSpan(), out ushort parsed ) );
            Assert.Equal( expected[i], parsed );
        }
        string[] failures = [ "", "   ", "abc", "1234abc", "65536", "-1", "-1,234", "1.2.3", "0x10000" ];
        foreach ( string text in failures ) {
            Assert.False( CharSpanParser.TryParse<ushort>( text.AsSpan(), out ushort failed ) );
            Assert.Equal( default(ushort), failed );
        }
        Assert.True( CharSpanParser.TryParse<ushort?>( "0".AsSpan(), out ushort? nullableZero ) );
        Assert.Equal( (ushort?)0, nullableZero );
        foreach ( string text in failures ) {
            Assert.False( CharSpanParser.TryParse<ushort?>( text.AsSpan(), out ushort? failedNullable ) );
            Assert.Null( failedNullable );
        }
        Assert.True( CharSpanParser.TryParse<ushort>( "\"1234\"".AsSpan(), true, out ushort quoted ) );
        Assert.Equal( (ushort)1234, quoted );
        Assert.False( CharSpanParser.TryParse<ushort>( "\"1234\"".AsSpan(), false, out ushort unclean ) );
        Assert.Equal( default(ushort), unclean );
        Assert.True( CharSpanParser.TryParse<ushort>( " 1234 ".AsSpan(), false, out ushort spacedRaw ) );
        Assert.Equal( (ushort)1234, spacedRaw );
    }

    /// <summary>
    /// 测试解析为 int
    /// </summary>
    [Fact]
    public void TestTryParse_Int() {
        // 空白类输入
        Assert.Equal( 0, TryParseOrDefault<int>( "" ) );
        Assert.Equal( 0, TryParseOrDefault<int>( " " ) );
        Assert.Equal( 0, TryParseOrDefault<int>( "\t" ) );
        Assert.Equal( 0, TryParseOrDefault<int>( "\n" ) );

        // 非法文本、乱码
        Assert.Equal( 0, TryParseOrDefault<int>( "abc" ) );
        Assert.Equal( 0, TryParseOrDefault<int>( "12a3" ) );
        Assert.Equal( 0, TryParseOrDefault<int>( "xx0xFFyy" ) );

        // 数值越界
        Assert.Equal( 0, TryParseOrDefault<int>( "2147483648" ) );
        Assert.Equal( 0, TryParseOrDefault<int>( "-2147483649" ) );
        Assert.Equal( 0, TryParseOrDefault<int>( "0x800000000" ) );

        // 不完整十六进制
        Assert.Equal( 0, TryParseOrDefault<int>( "0x" ) );
        Assert.Equal( 0, TryParseOrDefault<int>( "0X" ) );
        Assert.Equal( 0, TryParseOrDefault<int>( "0xgg" ) );

        // 带前后空格合法数字
        Assert.Equal( 123, TryParseOrDefault<int>( " 123 " ) );
        Assert.Equal( 16, TryParseOrDefault<int>( " 0x10 " ) );
        Assert.Equal( -50, TryParseOrDefault<int>( " -50 " ) );

        // 合法十进制极值
        Assert.Equal( 0, TryParseOrDefault<int>( "0" ) );
        Assert.Equal( 123, TryParseOrDefault<int>( "123" ) );
        Assert.Equal( 12, TryParseOrDefault<int>( "12.3" ) );
        Assert.Equal( 2147483647, TryParseOrDefault<int>( "2147483647" ) );
        Assert.Equal( -2147483648, TryParseOrDefault<int>( "-2147483648" ) );
        Assert.Equal( -100, TryParseOrDefault<int>( "-100" ) );

        // 合法十六进制大小写
        Assert.Equal( 16, TryParseOrDefault<int>( "0x10" ) );
        Assert.Equal( 255, TryParseOrDefault<int>( "0xFF" ) );
        Assert.Equal( 10, TryParseOrDefault<int>( "0xa" ) );
        Assert.Equal( 15, TryParseOrDefault<int>( "0X0F" ) );
        Assert.Equal( 170, TryParseOrDefault<int>( "0XAA" ) );
        Assert.Equal( int.MaxValue, TryParseOrDefault<int>( "0x7FFFFFFF" ) );

        Assert.Equal( 123, TryParseOrDefault<int>( "+123" ) );
        Assert.Equal( 12, TryParseOrDefault<int>( "+12.3" ) );
        Assert.Equal( int.MaxValue, TryParseOrDefault<int>( "+2147483647" ) );
        Assert.Equal( -12, TryParseOrDefault<int>( "-12.3" ) );
        Assert.Equal( int.MinValue, TryParseOrDefault<int>( "-2147483648.9" ) );
        Assert.Equal( 1, TryParseOrDefault<int>( "1." ) );
        Assert.Equal( 0, TryParseOrDefault<int>( ".5" ) );
        Assert.Equal( 0, TryParseOrDefault<int>( "-.5" ) );
        Assert.Equal( 0, TryParseOrDefault<int>( "2147483648.5" ) );
        Assert.Equal( 1234, TryParseOrDefault<int>( "+1,234" ) );
        Assert.Equal( -1234, TryParseOrDefault<int>( "-1,234" ) );
        Assert.Equal( 1234, TryParseOrDefault<int>( "1,234.5" ) );
        Assert.Equal( 0, TryParseOrDefault<int>( "1.2.3" ) );
        Assert.Equal( 1234, TryParseOrDefault<int>( "1,234" ) );
        Assert.Equal( 12, TryParseOrDefault<int>( "1,,2" ) );
        Assert.Equal( 12345, TryParseOrDefault<int>( "1,2345" ) );
        Assert.Equal( 123, TryParseOrDefault<int>( "123," ) );
        Assert.Equal( 1234567890, TryParseOrDefault<int>( "1,234,567,890" ) );
        Assert.Equal( int.MaxValue, TryParseOrDefault<int>( "2,147,483,647" ) );
        Assert.Equal( int.MinValue, TryParseOrDefault<int>( "-2,147,483,648" ) );
        Assert.Equal( 0, TryParseOrDefault<int>( "2,147,483,648" ) );
        Assert.Equal( 0, TryParseOrDefault<int>( "-2,147,483,649" ) );
        Assert.Equal( 0, TryParseOrDefault<int>( "1, 234" ) );
        Assert.Equal( 0, TryParseOrDefault<int>( "1.234,5" ) );
        Assert.Equal( 0, TryParseOrDefault<int>( "1.2a" ) );
        Assert.Equal( 0, TryParseOrDefault<int>( "0x1.5" ) );
        Assert.Equal( 1, TryParseOrDefault<int>( "1,,.5" ) );
        Assert.Equal( 1234, TryParseOrDefault<int>( "1,234," ) );
        Assert.Equal( 12345, TryParseOrDefault<int>( "1,234,,5" ) );
        Assert.Equal( 0, TryParseOrDefault<int>( "1,234.5.6" ) );
        Assert.Equal( 0, TryParseOrDefault<int>( "1,234.5a" ) );
        Assert.Equal( 0, TryParseOrDefault<int>( ",1" ) );
    }

    /// <summary>
    /// 测试解析为 int - 多个小数点
    /// </summary>
    [Fact]
    public void TestTryParse_Int_MultipleDots() {
        Assert.Equal( 0, TryParseOrDefault<int>( "1.2.3" ) );
        Assert.Equal( 0, TryParseOrDefault<int>( " 1.2.3", false ) );
        Assert.Equal( 0, TryParseOrDefault<int>( "1,234.5.6" ) );
        Assert.Equal( 0, TryParseOrDefault<int>( " 1,234.5.6", false ) );
        Assert.Equal( 0, TryParseOrDefault<int>( "1,234.5a" ) );
        Assert.Equal( 0, TryParseOrDefault<int>( "1.2a" ) );
    }

    /// <summary>
    /// 测试解析为 int - 未清洗空白与小数
    /// </summary>
    [Fact]
    public void TestTryParse_Int_WhitespaceFraction() {
        Assert.Equal( 123, TryParseOrDefault<int>( " 123.45", false ) );
        Assert.Equal( 1234, TryParseOrDefault<int>( " 1,234.5", false ) );
        Assert.Equal( 1234, TryParseOrDefault<int>( " 1,234", false ) );
    }

    /// <summary>
    /// 测试解析为 int?
    /// </summary>
    [Fact]
    public void TestTryParse_NullableInt() {
        // 空白类输入
        Assert.Null( TryParseOrDefault<int?>( "" ) );
        Assert.Null( TryParseOrDefault<int?>( "   " ) );
        Assert.Null( TryParseOrDefault<int?>( "\t" ) );
        Assert.Null( TryParseOrDefault<int?>( "\n" ) );

        // 非法文本、乱码
        Assert.Null( TryParseOrDefault<int?>( "abc" ) );
        Assert.Null( TryParseOrDefault<int?>( "12a3" ) );
        Assert.Null( TryParseOrDefault<int?>( "xx0xFFyy" ) );

        // 数值越界
        Assert.Null( TryParseOrDefault<int?>( "2147483648" ) );
        Assert.Null( TryParseOrDefault<int?>( "-2147483649" ) );
        Assert.Null( TryParseOrDefault<int?>( "0x800000000" ) );

        // 不完整十六进制
        Assert.Null( TryParseOrDefault<int?>( "0x" ) );
        Assert.Null( TryParseOrDefault<int?>( "0X" ) );
        Assert.Null( TryParseOrDefault<int?>( "0xgg" ) );

        // 带前后空格合法数字
        Assert.Equal( 123, TryParseOrDefault<int?>( " 123 " ) );
        Assert.Equal( 16, TryParseOrDefault<int?>( " 0x10 " ) );
        Assert.Equal( -50, TryParseOrDefault<int?>( " -50 " ) );

        // 合法十进制极值
        Assert.Equal( 0, TryParseOrDefault<int?>( "0" ) );
        Assert.Equal( 123, TryParseOrDefault<int?>( "123" ) );
        Assert.Equal( 12, TryParseOrDefault<int?>( "12.3" ) );
        Assert.Equal( 2147483647, TryParseOrDefault<int?>( "2147483647" ) );
        Assert.Equal( -2147483648, TryParseOrDefault<int?>( "-2147483648" ) );
        Assert.Equal( -100, TryParseOrDefault<int?>( "-100" ) );

        // 合法十六进制大小写
        Assert.Equal( 16, TryParseOrDefault<int?>( "0x10" ) );
        Assert.Equal( 255, TryParseOrDefault<int?>( "0xFF" ) );
        Assert.Equal( 10, TryParseOrDefault<int?>( "0xa" ) );
        Assert.Equal( 15, TryParseOrDefault<int?>( "0X0F" ) );
        Assert.Equal( 170, TryParseOrDefault<int?>( "0XAA" ) );
        Assert.Equal( int.MaxValue, TryParseOrDefault<int?>( "0x7FFFFFFF" ) );
    }

    /// <summary>
    /// 测试解析为 uint
    /// </summary>
    [Fact]
    public void TestTryParse_UInt() {
        // 空白类输入
        Assert.Equal( (uint)0, TryParseOrDefault<uint>( "" ) );
        Assert.Equal( (uint)0, TryParseOrDefault<uint>( " " ) );
        Assert.Equal( (uint)0, TryParseOrDefault<uint>( "\t" ) );
        Assert.Equal( (uint)0, TryParseOrDefault<uint>( "\n" ) );

        // 非法文本、乱码
        Assert.Equal( (uint)0, TryParseOrDefault<uint>( "abc" ) );
        Assert.Equal( (uint)0, TryParseOrDefault<uint>( "12a3" ) );
        Assert.Equal( (uint)0, TryParseOrDefault<uint>( "xx0xFFyy" ) );

        // 数值越界
        Assert.Equal( (uint)0, TryParseOrDefault<uint>( "4294967296" ) );
        Assert.Equal( (uint)0, TryParseOrDefault<uint>( "-1" ) );
        Assert.Equal( (uint)0, TryParseOrDefault<uint>( "9999999999" ) );
        Assert.Equal( (uint)0, TryParseOrDefault<uint>( "0x100000000" ) );

        // 不完整十六进制、非法十六进制字符
        Assert.Equal( (uint)0, TryParseOrDefault<uint>( "0x" ) );
        Assert.Equal( (uint)0, TryParseOrDefault<uint>( "0X" ) );
        Assert.Equal( (uint)0, TryParseOrDefault<uint>( "0xgg" ) );

        // 带前后空格合法数字
        Assert.Equal( (uint)12345, TryParseOrDefault<uint>( " 12345 " ) );
        Assert.Equal( (uint)123, TryParseOrDefault<uint>( " 123.45 " ) );
        Assert.Equal( (uint)16, TryParseOrDefault<uint>( " 0x10 " ) );

        // 合法十进制极值
        Assert.Equal( (uint)0, TryParseOrDefault<uint>( "0" ) );
        Assert.Equal( (uint)12345, TryParseOrDefault<uint>( "12345" ) );
        Assert.Equal( uint.MaxValue, TryParseOrDefault<uint>( "4294967295" ) );

        // 合法十六进制大小写
        Assert.Equal( (uint)16, TryParseOrDefault<uint>( "0x10" ) );
        Assert.Equal( uint.MaxValue, TryParseOrDefault<uint>( "0xFFFFFFFF" ) );
        Assert.Equal( (uint)10, TryParseOrDefault<uint>( "0xa" ) );
        Assert.Equal( (uint)15, TryParseOrDefault<uint>( "0X0F" ) );
        Assert.Equal( (uint)43690, TryParseOrDefault<uint>( "0XAAAA" ) );
    }

    /// <summary>
    /// 测试解析为 uint?
    /// </summary>
    [Fact]
    public void TestTryParse_NullableUInt() {
        // 空白类输入
        Assert.Null( TryParseOrDefault<uint?>( "" ) );
        Assert.Null( TryParseOrDefault<uint?>( "   " ) );
        Assert.Null( TryParseOrDefault<uint?>( "\t" ) );
        Assert.Null( TryParseOrDefault<uint?>( "\n" ) );

        // 非法文本、乱码
        Assert.Null( TryParseOrDefault<uint?>( "abc" ) );
        Assert.Null( TryParseOrDefault<uint?>( "12a3" ) );
        Assert.Null( TryParseOrDefault<uint?>( "xx0xFFyy" ) );

        // 数值越界
        Assert.Null( TryParseOrDefault<uint?>( "4294967296" ) );
        Assert.Null( TryParseOrDefault<uint?>( "-1" ) );
        Assert.Null( TryParseOrDefault<uint?>( "9999999999" ) );
        Assert.Null( TryParseOrDefault<uint?>( "0x100000000" ) );

        // 不完整十六进制、非法十六进制字符
        Assert.Null( TryParseOrDefault<uint?>( "0x" ) );
        Assert.Null( TryParseOrDefault<uint?>( "0X" ) );
        Assert.Null( TryParseOrDefault<uint?>( "0xgg" ) );

        // 带前后空格合法数字
        Assert.Equal( (uint?)12345, TryParseOrDefault<uint?>( " 12345 " ) );
        Assert.Equal( (uint?)16, TryParseOrDefault<uint?>( " 0x10 " ) );

        // 合法十进制极值
        Assert.Equal( (uint?)0, TryParseOrDefault<uint?>( "0" ) );
        Assert.Equal( (uint?)12345, TryParseOrDefault<uint?>( "12345" ) );
        Assert.Equal( (uint?)123, TryParseOrDefault<uint?>( "123.45" ) );
        Assert.Equal( uint.MaxValue, TryParseOrDefault<uint?>( "4294967295" ) );

        // 合法十六进制大小写
        Assert.Equal( (uint?)16, TryParseOrDefault<uint?>( "0x10" ) );
        Assert.Equal( uint.MaxValue, TryParseOrDefault<uint?>( "0xFFFFFFFF" ) );
        Assert.Equal( (uint?)10, TryParseOrDefault<uint?>( "0xa" ) );
        Assert.Equal( (uint?)15, TryParseOrDefault<uint?>( "0X0F" ) );
        Assert.Equal( (uint?)43690, TryParseOrDefault<uint?>( "0XAAAA" ) );
    }

    /// <summary>
    /// 测试 uint 解析返回值与失败默认值
    /// </summary>
    [Fact]
    public void TestTryParse_UInt_ReturnValueAndDefault() {
        Assert.True( CharSpanParser.TryParse<uint>( "0".AsSpan(), out uint zero ) );
        Assert.Equal( 0U, zero );
        string[] success = [ "+123", "-0", "4294967295", "4,294,967,295", "123456.45", "0x7FFFFFFF", "0xFFFFFFFF", "1,234,567", "123456" ];
        uint[] expected = [ 123U, 0U, uint.MaxValue, uint.MaxValue, 123456U, 2147483647U, uint.MaxValue, 1234567U, 123456U ];
        for ( int i = 0; i < success.Length; i++ ) {
            Assert.True( CharSpanParser.TryParse<uint>( success[i].AsSpan(), out uint parsed ) );
            Assert.Equal( expected[i], parsed );
        }
        string[] failures = [ "", "   ", "abc", "123456abc", "4294967296", "5,000,000,000", "-1", "-1,23", "-123.45", "1.2.3", "0x100000000" ];
        foreach ( string text in failures ) {
            Assert.False( CharSpanParser.TryParse<uint>( text.AsSpan(), out uint failed ) );
            Assert.Equal( default(uint), failed );
        }
        Assert.True( CharSpanParser.TryParse<uint?>( "0".AsSpan(), out uint? nullableZero ) );
        Assert.Equal( (uint?)0, nullableZero );
        foreach ( string text in failures ) {
            Assert.False( CharSpanParser.TryParse<uint?>( text.AsSpan(), out uint? failedNullable ) );
            Assert.Null( failedNullable );
        }
        Assert.True( CharSpanParser.TryParse<uint>( "\"123\"".AsSpan(), true, out uint quoted ) );
        Assert.Equal( 123U, quoted );
        Assert.False( CharSpanParser.TryParse<uint>( "\"123\"".AsSpan(), false, out uint unclean ) );
        Assert.Equal( default(uint), unclean );
        Assert.True( CharSpanParser.TryParse<uint>( " 123 ".AsSpan(), false, out uint spacedRaw ) );
        Assert.Equal( 123U, spacedRaw );
    }

    /// <summary>
    /// 测试解析为 long
    /// </summary>
    [Fact]
    public void TestTryParse_Long() {
        // 空白类输入
        Assert.Equal( 0L, TryParseOrDefault<long>( "" ) );
        Assert.Equal( 0L, TryParseOrDefault<long>( " " ) );
        Assert.Equal( 0L, TryParseOrDefault<long>( "\t" ) );
        Assert.Equal( 0L, TryParseOrDefault<long>( "\n" ) );

        // 非法文本、乱码
        Assert.Equal( 0L, TryParseOrDefault<long>( "abc" ) );
        Assert.Equal( 0L, TryParseOrDefault<long>( "12a3" ) );
        Assert.Equal( 0L, TryParseOrDefault<long>( "xx0xFFyy" ) );

        // 数值越界
        Assert.Equal( 0L, TryParseOrDefault<long>( "9223372036854775808" ) );
        Assert.Equal( 0L, TryParseOrDefault<long>( "-9223372036854775809" ) );
        Assert.Equal( 0L, TryParseOrDefault<long>( "0x80000000000000000" ) );

        // 不完整十六进制
        Assert.Equal( 0L, TryParseOrDefault<long>( "0x" ) );
        Assert.Equal( 0L, TryParseOrDefault<long>( "0X" ) );
        Assert.Equal( 0L, TryParseOrDefault<long>( "0xgg" ) );

        // 带前后空格合法数字
        Assert.Equal( 123L, TryParseOrDefault<long>( " 123 " ) );
        Assert.Equal( 16L, TryParseOrDefault<long>( " 0x10 " ) );
        Assert.Equal( -50L, TryParseOrDefault<long>( " -50 " ) );

        // 合法十进制极值
        Assert.Equal( 0L, TryParseOrDefault<long>( "0" ) );
        Assert.Equal( 123L, TryParseOrDefault<long>( "123" ) );
        Assert.Equal( 12L, TryParseOrDefault<long>( "12.3" ) );
        Assert.Equal( long.MaxValue, TryParseOrDefault<long>( "9223372036854775807" ) );
        Assert.Equal( long.MinValue, TryParseOrDefault<long>( "-9223372036854775808" ) );
        Assert.Equal( -100000L, TryParseOrDefault<long>( "-100000" ) );

        // 带符号、千分位与小数截断
        Assert.Equal( 1234567890123L, TryParseOrDefault<long>( "+1234567890123" ) );
        Assert.Equal( -1234567890123L, TryParseOrDefault<long>( "-1234567890123" ) );
        Assert.Equal( -12L, TryParseOrDefault<long>( "-12.9" ) );
        Assert.Equal( 1234567890123L, TryParseOrDefault<long>( "1,234,567,890,123" ) );
        Assert.Equal( -1234567890123L, TryParseOrDefault<long>( "-1,234,567,890,123" ) );
        Assert.Equal( long.MaxValue, TryParseOrDefault<long>( "9,223,372,036,854,775,807" ) );
        Assert.Equal( long.MinValue, TryParseOrDefault<long>( "-9,223,372,036,854,775,808" ) );

        // 合法十六进制大小写
        Assert.Equal( 16L, TryParseOrDefault<long>( "0x10" ) );
        Assert.Equal( 255L, TryParseOrDefault<long>( "0xFF" ) );
        Assert.Equal( 10L, TryParseOrDefault<long>( "0xa" ) );
        Assert.Equal( 15L, TryParseOrDefault<long>( "0X0F" ) );
        Assert.Equal( 170L, TryParseOrDefault<long>( "0XAA" ) );
        Assert.Equal( long.MaxValue, TryParseOrDefault<long>( "0x7FFFFFFFFFFFFFFF" ) );
    }

    /// <summary>
    /// 测试解析为 long - 多个小数点
    /// </summary>
    [Fact]
    public void TestTryParse_Long_MultipleDots() {
        Assert.Equal( 0L, TryParseOrDefault<long>( "1.2.3" ) );
        Assert.Equal( 0L, TryParseOrDefault<long>( " 1.2.3", false ) );
        Assert.Equal( 0L, TryParseOrDefault<long>( "1,234.5.6" ) );
        Assert.Equal( 0L, TryParseOrDefault<long>( " 1,234.5.6", false ) );
        Assert.Equal( 0L, TryParseOrDefault<long>( "1,234.5a" ) );
        Assert.Equal( 0L, TryParseOrDefault<long>( "1.2a" ) );
    }

    /// <summary>
    /// 测试解析为 long - 未清洗空白与小数
    /// </summary>
    [Fact]
    public void TestTryParse_Long_WhitespaceFraction() {
        Assert.Equal( 1234567890123L, TryParseOrDefault<long>( " 1234567890123.45", false ) );
        Assert.Equal( 1234L, TryParseOrDefault<long>( " 1,234.5", false ) );
        Assert.Equal( 1234L, TryParseOrDefault<long>( " 1,234", false ) );
    }

    /// <summary>
    /// 测试解析为 long - 快路径边界与回绕防护
    /// </summary>
    [Fact]
    public void TestTryParse_Long_Boundaries() {
        Assert.Equal( long.MaxValue, TryParseOrDefault<long>( "9223372036854775807" ) );
        Assert.Equal( long.MinValue, TryParseOrDefault<long>( "-9223372036854775808" ) );
        Assert.Equal( 1234567890123L, TryParseOrDefault<long>( "+1234567890123" ) );
        Assert.Equal( 1234567890123L, TryParseOrDefault<long>( "1,234,567,890,123" ) );
        Assert.Equal( long.MaxValue, TryParseOrDefault<long>( "9,223,372,036,854,775,807" ) );
        Assert.Equal( long.MinValue, TryParseOrDefault<long>( "-9,223,372,036,854,775,808" ) );
        Assert.Equal( long.MaxValue, TryParseOrDefault<long>( "0x7FFFFFFFFFFFFFFF" ) );
        Assert.Equal( 0L, TryParseOrDefault<long>( "20000000000000000000" ) );
        Assert.Equal( 0L, TryParseOrDefault<long>( "18446744073709551616" ) );
    }

    /// <summary>
    /// 测试解析为 long?
    /// </summary>
    [Fact]
    public void TestTryParse_NullableLong() {
        // 空白类输入
        Assert.Null( TryParseOrDefault<long?>( "" ) );
        Assert.Null( TryParseOrDefault<long?>( "   " ) );
        Assert.Null( TryParseOrDefault<long?>( "\t" ) );
        Assert.Null( TryParseOrDefault<long?>( "\n" ) );

        // 非法文本、乱码
        Assert.Null( TryParseOrDefault<long?>( "abc" ) );
        Assert.Null( TryParseOrDefault<long?>( "12a3" ) );
        Assert.Null( TryParseOrDefault<long?>( "xx0xFFyy" ) );

        // 数值越界
        Assert.Null( TryParseOrDefault<long?>( "9223372036854775808" ) );
        Assert.Null( TryParseOrDefault<long?>( "-9223372036854775809" ) );
        Assert.Null( TryParseOrDefault<long?>( "0x80000000000000000" ) );

        // 不完整十六进制
        Assert.Null( TryParseOrDefault<long?>( "0x" ) );
        Assert.Null( TryParseOrDefault<long?>( "0X" ) );
        Assert.Null( TryParseOrDefault<long?>( "0xgg" ) );

        // 带前后空格合法数字
        Assert.Equal( 123L, TryParseOrDefault<long?>( " 123 " ) );
        Assert.Equal( 16L, TryParseOrDefault<long?>( " 0x10 " ) );
        Assert.Equal( -50L, TryParseOrDefault<long?>( " -50 " ) );

        // 合法十进制极值
        Assert.Equal( 0L, TryParseOrDefault<long?>( "0" ) );
        Assert.Equal( 123L, TryParseOrDefault<long?>( "123" ) );
        Assert.Equal( 12L, TryParseOrDefault<long?>( "12.3" ) );
        Assert.Equal( long.MaxValue, TryParseOrDefault<long?>( "9223372036854775807" ) );
        Assert.Equal( long.MinValue, TryParseOrDefault<long?>( "-9223372036854775808" ) );
        Assert.Equal( -100000L, TryParseOrDefault<long?>( "-100000" ) );

        // 合法十六进制大小写
        Assert.Equal( 16L, TryParseOrDefault<long?>( "0x10" ) );
        Assert.Equal( 255L, TryParseOrDefault<long?>( "0xFF" ) );
        Assert.Equal( 10L, TryParseOrDefault<long?>( "0xa" ) );
        Assert.Equal( 15L, TryParseOrDefault<long?>( "0X0F" ) );
        Assert.Equal( 170L, TryParseOrDefault<long?>( "0XAA" ) );
        Assert.Equal( long.MaxValue, TryParseOrDefault<long?>( "0x7FFFFFFFFFFFFFFF" ) );
    }

    /// <summary>
    /// 测试解析为 ulong
    /// </summary>
    [Fact]
    public void TestTryParse_ULong() {
        // 空白类输入
        Assert.Equal( (ulong)0, TryParseOrDefault<ulong>( "" ) );
        Assert.Equal( (ulong)0, TryParseOrDefault<ulong>( " " ) );
        Assert.Equal( (ulong)0, TryParseOrDefault<ulong>( "\t" ) );
        Assert.Equal( (ulong)0, TryParseOrDefault<ulong>( "\n" ) );

        // 非法文本、乱码
        Assert.Equal( (ulong)0, TryParseOrDefault<ulong>( "abc" ) );
        Assert.Equal( (ulong)0, TryParseOrDefault<ulong>( "12a3" ) );
        Assert.Equal( (ulong)0, TryParseOrDefault<ulong>( "xx0xFFyy" ) );

        // 数值越界
        Assert.Equal( (ulong)0, TryParseOrDefault<ulong>( "18446744073709551616" ) );
        Assert.Equal( (ulong)0, TryParseOrDefault<ulong>( "-1" ) );
        Assert.Equal( (ulong)0, TryParseOrDefault<ulong>( "0x10000000000000000" ) );

        // 不完整十六进制、非法十六进制字符
        Assert.Equal( (ulong)0, TryParseOrDefault<ulong>( "0x" ) );
        Assert.Equal( (ulong)0, TryParseOrDefault<ulong>( "0X" ) );
        Assert.Equal( (ulong)0, TryParseOrDefault<ulong>( "0xgg" ) );

        // 带前后空格合法数字
        Assert.Equal( (ulong)123456, TryParseOrDefault<ulong>( " 123456 " ) );
        Assert.Equal( (ulong)16, TryParseOrDefault<ulong>( " 0x10 " ) );

        // 合法十进制极值
        Assert.Equal( (ulong)0, TryParseOrDefault<ulong>( "0" ) );
        Assert.Equal( (ulong)123456, TryParseOrDefault<ulong>( "123456" ) );
        Assert.Equal( (ulong)1234, TryParseOrDefault<ulong>( "1234.56" ) );
        Assert.Equal( ulong.MaxValue, TryParseOrDefault<ulong>( "18446744073709551615" ) );

        // 合法十六进制大小写
        Assert.Equal( (ulong)16, TryParseOrDefault<ulong>( "0x10" ) );
        Assert.Equal( ulong.MaxValue, TryParseOrDefault<ulong>( "0xFFFFFFFFFFFFFFFF" ) );
        Assert.Equal( (ulong)10, TryParseOrDefault<ulong>( "0xa" ) );
        Assert.Equal( (ulong)15, TryParseOrDefault<ulong>( "0X0F" ) );
        Assert.Equal( (ulong)43690, TryParseOrDefault<ulong>( "0XAAAA" ) );
    }

    /// <summary>
    /// 测试解析为 ulong?
    /// </summary>
    [Fact]
    public void TestTryParse_NullableULong() {
        // 空白类输入
        Assert.Null( TryParseOrDefault<ulong?>( "" ) );
        Assert.Null( TryParseOrDefault<ulong?>( "   " ) );
        Assert.Null( TryParseOrDefault<ulong?>( "\t" ) );
        Assert.Null( TryParseOrDefault<ulong?>( "\n" ) );

        // 非法文本、乱码
        Assert.Null( TryParseOrDefault<ulong?>( "abc" ) );
        Assert.Null( TryParseOrDefault<ulong?>( "12a3" ) );
        Assert.Null( TryParseOrDefault<ulong?>( "xx0xFFyy" ) );

        // 数值越界
        Assert.Null( TryParseOrDefault<ulong?>( "18446744073709551616" ) );
        Assert.Null( TryParseOrDefault<ulong?>( "-1" ) );
        Assert.Null( TryParseOrDefault<ulong?>( "0x10000000000000000" ) );

        // 不完整十六进制、非法十六进制字符
        Assert.Null( TryParseOrDefault<ulong?>( "0x" ) );
        Assert.Null( TryParseOrDefault<ulong?>( "0X" ) );
        Assert.Null( TryParseOrDefault<ulong?>( "0xgg" ) );

        // 带前后空格合法数字
        Assert.Equal( (ulong?)123456, TryParseOrDefault<ulong?>( " 123456 " ) );
        Assert.Equal( (ulong?)16, TryParseOrDefault<ulong?>( " 0x10 " ) );

        // 合法十进制极值
        Assert.Equal( (ulong?)0, TryParseOrDefault<ulong?>( "0" ) );
        Assert.Equal( (ulong?)123456, TryParseOrDefault<ulong?>( "123456" ) );
        Assert.Equal( (ulong?)1234, TryParseOrDefault<ulong?>( "1234.56" ) );
        Assert.Equal( ulong.MaxValue, TryParseOrDefault<ulong?>( "18446744073709551615" ) );

        // 合法十六进制大小写
        Assert.Equal( (ulong?)16, TryParseOrDefault<ulong?>( "0x10" ) );
        Assert.Equal( ulong.MaxValue, TryParseOrDefault<ulong?>( "0xFFFFFFFFFFFFFFFF" ) );
        Assert.Equal( (ulong?)10, TryParseOrDefault<ulong?>( "0xa" ) );
        Assert.Equal( (ulong?)15, TryParseOrDefault<ulong?>( "0X0F" ) );
        Assert.Equal( (ulong?)43690, TryParseOrDefault<ulong?>( "0XAAAA" ) );
    }

    /// <summary>
    /// 测试 ulong 解析返回值与失败默认值
    /// </summary>
    [Fact]
    public void TestTryParse_ULong_ReturnValueAndDefault() {
        Assert.True( CharSpanParser.TryParse<ulong>( "0".AsSpan(), out ulong zero ) );
        Assert.Equal( 0UL, zero );
        string[] success = [ "+123", "-0", "18446744073709551615", "18,446,744,073,709,551,615", "1234567890.45", "0x7FFFFFFFFFFFFFFF", "0xFFFFFFFFFFFFFFFF", "1,234,567,890", "1234567890" ];
        ulong[] expected = [ 123UL, 0UL, ulong.MaxValue, ulong.MaxValue, 1234567890UL, long.MaxValue, ulong.MaxValue, 1234567890UL, 1234567890UL ];
        for ( int i = 0; i < success.Length; i++ ) {
            Assert.True( CharSpanParser.TryParse<ulong>( success[i].AsSpan(), out ulong parsed ) );
            Assert.Equal( expected[i], parsed );
        }
        string[] failures = [ "", "   ", "abc", "1234567890abc", "18446744073709551616", "19,999,999,999,999,999,999", "-1", "-1,23", "-123.45", "1.2.3", "0x10000000000000000" ];
        foreach ( string text in failures ) {
            Assert.False( CharSpanParser.TryParse<ulong>( text.AsSpan(), out ulong failed ) );
            Assert.Equal( default(ulong), failed );
        }
        Assert.True( CharSpanParser.TryParse<ulong?>( "0".AsSpan(), out ulong? nullableZero ) );
        Assert.Equal( (ulong?)0, nullableZero );
        foreach ( string text in failures ) {
            Assert.False( CharSpanParser.TryParse<ulong?>( text.AsSpan(), out ulong? failedNullable ) );
            Assert.Null( failedNullable );
        }
        Assert.True( CharSpanParser.TryParse<ulong>( "\"123\"".AsSpan(), true, out ulong quoted ) );
        Assert.Equal( 123UL, quoted );
        Assert.False( CharSpanParser.TryParse<ulong>( "\"123\"".AsSpan(), false, out ulong unclean ) );
        Assert.Equal( default(ulong), unclean );
        Assert.True( CharSpanParser.TryParse<ulong>( " 123 ".AsSpan(), false, out ulong spacedRaw ) );
        Assert.Equal( 123UL, spacedRaw );
    }

    /// <summary>
    /// 测试解析为 float
    /// </summary>
    [Fact]
    public void TestTryParse_Float() {
        // 空白类输入
        Assert.Equal( 0f, TryParseOrDefault<float>( "" ) );
        Assert.Equal( 0f, TryParseOrDefault<float>( " " ) );
        Assert.Equal( 0f, TryParseOrDefault<float>( "\t" ) );
        Assert.Equal( 0f, TryParseOrDefault<float>( "\n" ) );

        // 非法文本、乱码
        Assert.Equal( 0f, TryParseOrDefault<float>( "abc" ) );
        Assert.Equal( 0f, TryParseOrDefault<float>( "12a3.45" ) );
        Assert.Equal( 0f, TryParseOrDefault<float>( "xx12.34yy" ) );
        Assert.Equal( 0f, TryParseOrDefault<float>( "0xFF" ) );
        Assert.Equal( 0f, TryParseOrDefault<float>( "0x10" ) );

        // 残缺数字、非法格式
        Assert.Equal( 0f, TryParseOrDefault<float>( "." ) );
        Assert.Equal( 0f, TryParseOrDefault<float>( "-.5x" ) );
        Assert.Equal( 0f, TryParseOrDefault<float>( "5.6.7" ) );

        // 带前后空格合法数字
        Assert.Equal( 123.45f, TryParseOrDefault<float>( " 123.45 " ) );
        Assert.Equal( -0.6f, TryParseOrDefault<float>( " -0.6 " ) );

        // 合法浮点数值
        Assert.Equal( 0f, TryParseOrDefault<float>( "0" ) );
        Assert.Equal( 0.0f, TryParseOrDefault<float>( "0.0" ) );
        Assert.Equal( 123.456f, TryParseOrDefault<float>( "123.456" ) );
        Assert.Equal( -99.99f, TryParseOrDefault<float>( "-99.99" ) );
        Assert.Equal( float.MaxValue, TryParseOrDefault<float>( "3.4028235E+38" ) );
        Assert.Equal( float.MinValue, TryParseOrDefault<float>( "-3.4028235E+38" ) );
        Assert.Equal( 0.0001f, TryParseOrDefault<float>( "0.0001" ) );
    }

    /// <summary>
    /// 测试解析为 float?
    /// </summary>
    [Fact]
    public void TestTryParse_NullableFloat() {
        // 空白类输入
        Assert.Null( TryParseOrDefault<float?>( "" ) );
        Assert.Null( TryParseOrDefault<float?>( "   " ) );
        Assert.Null( TryParseOrDefault<float?>( "\t" ) );
        Assert.Null( TryParseOrDefault<float?>( "\n" ) );

        // 非法文本、乱码
        Assert.Null( TryParseOrDefault<float?>( "abc" ) );
        Assert.Null( TryParseOrDefault<float?>( "12a3.45" ) );
        Assert.Null( TryParseOrDefault<float?>( "xx12.34yy" ) );

        // 残缺数字、非法格式
        Assert.Null( TryParseOrDefault<float?>( "." ) );
        Assert.Null( TryParseOrDefault<float?>( "-.5x" ) );
        Assert.Null( TryParseOrDefault<float?>( "5.6.7" ) );

        // 带前后空格合法数字
        Assert.Equal( 123.45f, TryParseOrDefault<float?>( " 123.45 " ) );
        Assert.Equal( -0.6f, TryParseOrDefault<float?>( " -0.6 " ) );

        // 合法浮点数值
        Assert.Equal( 0f, TryParseOrDefault<float?>( "0" ) );
        Assert.Equal( 0.0f, TryParseOrDefault<float?>( "0.0" ) );
        Assert.Equal( 123.456f, TryParseOrDefault<float?>( "123.456" ) );
        Assert.Equal( -99.99f, TryParseOrDefault<float?>( "-99.99" ) );
        Assert.Equal( float.MaxValue, TryParseOrDefault<float?>( "3.4028235E+38" ) );
        Assert.Equal( float.MinValue, TryParseOrDefault<float?>( "-3.4028235E+38" ) );
        Assert.Equal( 0.0001f, TryParseOrDefault<float?>( "0.0001" ) );
    }

    /// <summary>
    /// 测试 float 解析返回值、负零与失败默认值
    /// </summary>
    [Fact]
    public void TestTryParse_Float_ReturnValueAndDefault() {
        Assert.True( CharSpanParser.TryParse<float>( "0".AsSpan(), out float zero ) );
        Assert.Equal( 0f, zero );
        Assert.True( CharSpanParser.TryParse<float>( "-0".AsSpan(), out float negativeZero ) );
        Assert.Equal( BitConverter.SingleToInt32Bits( -0f ), BitConverter.SingleToInt32Bits( negativeZero ) );
        string[] success = [ "123.456", "-99.99", "0.0001", "12,345.678", "1.2345678E+10", "3.4028235E+38", "NaN", "Infinity" ];
        float[] expected = [ 123.456f, -99.99f, 0.0001f, 12345.678f, 1.2345678E+10f, float.MaxValue, float.NaN, float.PositiveInfinity ];
        for ( int i = 0; i < success.Length; i++ ) {
            Assert.True( CharSpanParser.TryParse<float>( success[i].AsSpan(), out float parsed ) );
            Assert.Equal( BitConverter.SingleToInt32Bits( expected[i] ), BitConverter.SingleToInt32Bits( parsed ) );
        }
        string[] failures = [ "", "   ", "abc", "1.2.3", "123.45abc", "0x10", "." ];
        foreach ( string text in failures ) {
            Assert.False( CharSpanParser.TryParse<float>( text.AsSpan(), out float failed ) );
            Assert.Equal( BitConverter.SingleToInt32Bits( 0f ), BitConverter.SingleToInt32Bits( failed ) );
        }
        Assert.True( CharSpanParser.TryParse<float?>( "0".AsSpan(), out float? nullableZero ) );
        Assert.Equal( 0f, nullableZero );
        foreach ( string text in failures ) {
            Assert.False( CharSpanParser.TryParse<float?>( text.AsSpan(), out float? failedNullable ) );
            Assert.Null( failedNullable );
        }
        Assert.True( CharSpanParser.TryParse<float>( "\"123.45\"".AsSpan(), true, out float quoted ) );
        Assert.Equal( 123.45f, quoted );
        Assert.False( CharSpanParser.TryParse<float>( "\"123.45\"".AsSpan(), false, out float unclean ) );
        Assert.Equal( 0, BitConverter.SingleToInt32Bits( unclean ) );
        Assert.True( CharSpanParser.TryParse<float>( " 123.45 ".AsSpan(), false, out float spacedRaw ) );
        Assert.Equal( 123.45f, spacedRaw );
    }

    /// <summary>
    /// 测试解析为 double
    /// </summary>
    [Fact]
    public void TestTryParse_Double() {
        // 空白类输入
        Assert.Equal( 0d, TryParseOrDefault<double>( "" ) );
        Assert.Equal( 0d, TryParseOrDefault<double>( " " ) );
        Assert.Equal( 0d, TryParseOrDefault<double>( "\t" ) );
        Assert.Equal( 0d, TryParseOrDefault<double>( "\n" ) );

        // 非法文本、乱码
        Assert.Equal( 0d, TryParseOrDefault<double>( "abc" ) );
        Assert.Equal( 0d, TryParseOrDefault<double>( "12a3.45" ) );
        Assert.Equal( 0d, TryParseOrDefault<double>( "xx12.34yy" ) );
        Assert.Equal( 0d, TryParseOrDefault<double>( "0x10" ) );

        // 残缺非法浮点格式
        Assert.Equal( 0d, TryParseOrDefault<double>( "." ) );
        Assert.Equal( 0d, TryParseOrDefault<double>( "-.5x" ) );
        Assert.Equal( 0d, TryParseOrDefault<double>( "5.6.7" ) );

        // 带前后空格合法数字
        Assert.Equal( 123.45d, TryParseOrDefault<double>( " 123.45 " ) );
        Assert.Equal( -0.6d, TryParseOrDefault<double>( " -0.6 " ) );

        // 合法浮点数值、极值
        Assert.Equal( 0d, TryParseOrDefault<double>( "0" ) );
        Assert.Equal( 0.0d, TryParseOrDefault<double>( "0.0" ) );
        Assert.Equal( 123.456789d, TryParseOrDefault<double>( "123.456789" ) );
        Assert.Equal( -999.999d, TryParseOrDefault<double>( "-999.999" ) );
        Assert.Equal( double.MaxValue, TryParseOrDefault<double>( "1.7976931348623157E+308" ) );
        Assert.Equal( double.MinValue, TryParseOrDefault<double>( "-1.7976931348623157E+308" ) );
        Assert.Equal( 0.0000001d, TryParseOrDefault<double>( "0.0000001" ) );
        Assert.Equal( 1.23E5d, TryParseOrDefault<double>( "1.23E5" ) );
        Assert.Equal( -4.56E-3d, TryParseOrDefault<double>( "-4.56E-3" ) );
    }

    /// <summary>
    /// 测试解析为 double?
    /// </summary>
    [Fact]
    public void TestTryParse_NullableDouble() {
        // 空白类输入
        Assert.Null( TryParseOrDefault<double?>( "" ) );
        Assert.Null( TryParseOrDefault<double?>( "   " ) );
        Assert.Null( TryParseOrDefault<double?>( "\t" ) );
        Assert.Null( TryParseOrDefault<double?>( "\n" ) );

        // 非法文本、乱码
        Assert.Null( TryParseOrDefault<double?>( "abc" ) );
        Assert.Null( TryParseOrDefault<double?>( "12a3.45" ) );
        Assert.Null( TryParseOrDefault<double?>( "xx12.34yy" ) );

        // 残缺非法浮点格式
        Assert.Null( TryParseOrDefault<double?>( "." ) );
        Assert.Null( TryParseOrDefault<double?>( "-.5x" ) );
        Assert.Null( TryParseOrDefault<double?>( "5.6.7" ) );

        // 带前后空格合法数字
        Assert.Equal( 123.45d, TryParseOrDefault<double?>( " 123.45 " ) );
        Assert.Equal( -0.6d, TryParseOrDefault<double?>( " -0.6 " ) );

        // 合法浮点数值、极值
        Assert.Equal( 0d, TryParseOrDefault<double?>( "0" ) );
        Assert.Equal( 0.0d, TryParseOrDefault<double?>( "0.0" ) );
        Assert.Equal( 123.456789d, TryParseOrDefault<double?>( "123.456789" ) );
        Assert.Equal( -999.999d, TryParseOrDefault<double?>( "-999.999" ) );
        Assert.Equal( double.MaxValue, TryParseOrDefault<double?>( "1.7976931348623157E+308" ) );
        Assert.Equal( double.MinValue, TryParseOrDefault<double?>( "-1.7976931348623157E+308" ) );
        Assert.Equal( 0.0000001d, TryParseOrDefault<double?>( "0.0000001" ) );
        Assert.Equal( 1.23E5d, TryParseOrDefault<double?>( "1.23E5" ) );
        Assert.Equal( -4.56E-3d, TryParseOrDefault<double?>( "-4.56E-3" ) );
    }

    /// <summary>
    /// 测试解析为 decimal
    /// </summary>
    [Fact]
    public void TestTryParse_Decimal() {
        // 空白类输入
        Assert.Equal( 0m, TryParseOrDefault<decimal>( "" ) );
        Assert.Equal( 0m, TryParseOrDefault<decimal>( " " ) );
        Assert.Equal( 0m, TryParseOrDefault<decimal>( "\t" ) );
        Assert.Equal( 0m, TryParseOrDefault<decimal>( "\n" ) );

        // 非法文本、乱码、十六进制不支持
        Assert.Equal( 0m, TryParseOrDefault<decimal>( "abc" ) );
        Assert.Equal( 0m, TryParseOrDefault<decimal>( "12a3.45" ) );
        Assert.Equal( 0m, TryParseOrDefault<decimal>( "xx12.34yy" ) );
        Assert.Equal( 0m, TryParseOrDefault<decimal>( "0xFF" ) );
        Assert.Equal( 0m, TryParseOrDefault<decimal>( "0x10" ) );
        Assert.Equal( 0m, TryParseOrDefault<decimal>( "." ) );
        Assert.Equal( 0m, TryParseOrDefault<decimal>( "-.5x" ) );
        Assert.Equal( 0m, TryParseOrDefault<decimal>( "5.6.7" ) );
        Assert.Equal( 0m, TryParseOrDefault<decimal>( "1.23E5" ) );

        // 带前后空格合法数字
        Assert.Equal( 123.45m, TryParseOrDefault<decimal>( " 123.45 " ) );
        Assert.Equal( -0.6m, TryParseOrDefault<decimal>( " -0.6 " ) );

        // 合法小数、正负常规数值
        Assert.Equal( 0m, TryParseOrDefault<decimal>( "0" ) );
        Assert.Equal( 0.0m, TryParseOrDefault<decimal>( "0.0" ) );
        Assert.Equal( 123.456789m, TryParseOrDefault<decimal>( "123.456789" ) );
        Assert.Equal( -999.999m, TryParseOrDefault<decimal>( "-999.999" ) );
        Assert.Equal( 1234.56m, TryParseOrDefault<decimal>( "1,234.56" ) );
        Assert.Equal( 0.0000001m, TryParseOrDefault<decimal>( "0.0000001" ) );
    }

    /// <summary>
    /// 测试解析为 decimal?
    /// </summary>
    [Fact]
    public void TestTryParse_NullableDecimal() {
        // 空白类输入
        Assert.Null( TryParseOrDefault<decimal?>( "" ) );
        Assert.Null( TryParseOrDefault<decimal?>( "   " ) );
        Assert.Null( TryParseOrDefault<decimal?>( "\t" ) );
        Assert.Null( TryParseOrDefault<decimal?>( "\n" ) );

        // 非法文本、乱码、十六进制不支持
        Assert.Null( TryParseOrDefault<decimal?>( "abc" ) );
        Assert.Null( TryParseOrDefault<decimal?>( "12a3.45" ) );
        Assert.Null( TryParseOrDefault<decimal?>( "xx12.34yy" ) );
        Assert.Null( TryParseOrDefault<decimal?>( "0xFF" ) );
        Assert.Null( TryParseOrDefault<decimal?>( "0x10" ) );
        Assert.Null( TryParseOrDefault<decimal?>( "." ) );
        Assert.Null( TryParseOrDefault<decimal?>( "-.5x" ) );
        Assert.Null( TryParseOrDefault<decimal?>( "5.6.7" ) );
        Assert.Null( TryParseOrDefault<decimal?>( "1.23E5" ) );

        // 带前后空格合法数字
        Assert.Equal( 123.45m, TryParseOrDefault<decimal?>( " 123.45 " ) );
        Assert.Equal( -0.6m, TryParseOrDefault<decimal?>( " -0.6 " ) );

        // 合法小数、正负常规数值
        Assert.Equal( 0m, TryParseOrDefault<decimal?>( "0" ) );
        Assert.Equal( 0.0m, TryParseOrDefault<decimal?>( "0.0" ) );
        Assert.Equal( 123.456789m, TryParseOrDefault<decimal?>( "123.456789" ) );
        Assert.Equal( -999.999m, TryParseOrDefault<decimal?>( "-999.999" ) );
        Assert.Equal( 0.0000001m, TryParseOrDefault<decimal?>( "0.0000001" ) );
        Assert.Equal( 1234.56m, TryParseOrDefault<decimal?>( "1,234.56" ) );
    }

    /// <summary>
    /// 测试解析为 char
    /// </summary>
    [Fact]
    public void TestTryParse_Char() {
        // 空白类输入
        Assert.Equal( default, TryParseOrDefault<char>( "" ) );
        Assert.Equal( default, TryParseOrDefault<char>( "   " ) );

        // 长度不等于1的文本解析失败
        Assert.Equal( default, TryParseOrDefault<char>( "ab" ) );
        Assert.Equal( default, TryParseOrDefault<char>( "123" ) );
        Assert.Equal( default, TryParseOrDefault<char>( "0x30" ) );

        // 单个合法字符
        Assert.Equal( '0', TryParseOrDefault<char>( "0" ) );
        Assert.Equal( 'A', TryParseOrDefault<char>( "A" ) );
        Assert.Equal( 'z', TryParseOrDefault<char>( "z" ) );
        Assert.Equal( '中', TryParseOrDefault<char>( "中" ) );
        Assert.Equal( '!', TryParseOrDefault<char>( "!" ) );
        Assert.Equal( '5', TryParseOrDefault<char>( " 5 " ) );
    }

    /// <summary>
    /// 测试 char 返回值、默认值区分与清洗两态
    /// </summary>
    [Fact]
    public void TestTryParse_Char_ReturnValueAndDefault() {
        Assert.True( CharSpanParser.TryParse<char>( "\0".AsSpan(), out char zero ) );
        Assert.Equal( default(char), zero );
        string[] success = [ "A", "5", "中", "\uFFFD", " 5 ", "\"A\"" ];
        char[] expected = [ 'A', '5', '中', '\uFFFD', '5', 'A' ];
        for ( int i = 0; i < success.Length; i++ ) {
            Assert.True( CharSpanParser.TryParse<char>( success[i].AsSpan(), out char parsed ) );
            Assert.Equal( expected[i], parsed );
        }
        string[] failures = [ "", "   ", "ab", "123", "0x30" ];
        foreach ( string text in failures ) {
            Assert.False( CharSpanParser.TryParse<char>( text.AsSpan(), out char failed ) );
            Assert.Equal( default(char), failed );
        }
        Assert.True( CharSpanParser.TryParse<char?>( "\0".AsSpan(), out char? nullableZero ) );
        Assert.Equal( (char?)default(char), nullableZero );
        foreach ( string text in failures ) {
            Assert.False( CharSpanParser.TryParse<char?>( text.AsSpan(), out char? failedNullable ) );
            Assert.Null( failedNullable );
        }
        Assert.True( CharSpanParser.TryParse<char>( "\"A\"".AsSpan(), true, out char quoted ) );
        Assert.Equal( 'A', quoted );
        Assert.False( CharSpanParser.TryParse<char>( "\"A\"".AsSpan(), false, out char unclean ) );
        Assert.Equal( default(char), unclean );
        Assert.False( CharSpanParser.TryParse<char>( " A ".AsSpan(), false, out char spacedRaw ) );
        Assert.Equal( default(char), spacedRaw );
    }

    /// <summary>
    /// 测试解析为 char?
    /// </summary>
    [Fact]
    public void TestTryParse_NullableChar() {
        // 空白类输入
        Assert.Null( TryParseOrDefault<char?>( "" ) );
        Assert.Null( TryParseOrDefault<char?>( "   " ) );

        // 长度不等于1的文本解析失败
        Assert.Null( TryParseOrDefault<char?>( "ab" ) );
        Assert.Null( TryParseOrDefault<char?>( "123" ) );
        Assert.Null( TryParseOrDefault<char?>( "0x30" ) );

        // 单个合法字符
        Assert.Equal( '0', TryParseOrDefault<char?>( "0" ) );
        Assert.Equal( 'A', TryParseOrDefault<char?>( "A" ) );
        Assert.Equal( 'z', TryParseOrDefault<char?>( "z" ) );
        Assert.Equal( '中', TryParseOrDefault<char?>( "中" ) );
        Assert.Equal( '!', TryParseOrDefault<char?>( "!" ) );
        Assert.Equal( '5', TryParseOrDefault<char?>( " 5 " ) );
    }

    /// <summary>
    /// 测试解析为 bool
    /// </summary>
    [Fact]
    public void TestTryParse_Bool() {
        // 空白类输入
        Assert.False( TryParseOrDefault<bool>( "" ) );
        Assert.False( TryParseOrDefault<bool>( "   " ) );
        Assert.False( TryParseOrDefault<bool>( "\t" ) );
        Assert.False( TryParseOrDefault<bool>( "\n" ) );

        // 非法文本、乱码
        Assert.False( TryParseOrDefault<bool>( "abc" ) );
        Assert.False( TryParseOrDefault<bool>( "123true" ) );
        Assert.False( TryParseOrDefault<bool>( "tru" ) );
        Assert.False( TryParseOrDefault<bool>( "fal" ) );
        Assert.False( TryParseOrDefault<bool>( "0x01" ) );

        // 带前后空格合法布尔文本
        Assert.True( TryParseOrDefault<bool>( " true " ) );
        Assert.True( TryParseOrDefault<bool>( " TRUE " ) );
        Assert.True( TryParseOrDefault<bool>( " TrUe " ) );
        Assert.False( TryParseOrDefault<bool>( " false " ) );
        Assert.False( TryParseOrDefault<bool>( " FALSE " ) );
        Assert.False( TryParseOrDefault<bool>( " FaLsE " ) );

        // 标准大小写 true/false
        Assert.True( TryParseOrDefault<bool>( "true" ) );
        Assert.True( TryParseOrDefault<bool>( "TRUE" ) );
        Assert.True( TryParseOrDefault<bool>( "TrUe" ) );
        Assert.False( TryParseOrDefault<bool>( "false" ) );
        Assert.False( TryParseOrDefault<bool>( "FALSE" ) );
        Assert.False( TryParseOrDefault<bool>( "FaLsE" ) );

        // 数字兼容（1=true，0=false，其他数字失败）
        Assert.True( TryParseOrDefault<bool>( "1" ) );
        Assert.False( TryParseOrDefault<bool>( "0" ) );
        Assert.False( TryParseOrDefault<bool>( "2" ) );
        Assert.False( TryParseOrDefault<bool>( "-1" ) );
        Assert.False( TryParseOrDefault<bool>( "100" ) );
    }

    /// <summary>
    /// 测试解析为 bool - 非 ASCII 同形字符不误判
    /// </summary>
    [Fact]
    public void TestTryParse_Bool_NonAsciiRejected() {
        Assert.False( TryParseOrDefault<bool>( "１" ) );
        Assert.False( TryParseOrDefault<bool>( "ＮＯ" ) );
        Assert.False( TryParseOrDefault<bool>( "ＹＥＳ" ) );
        Assert.False( TryParseOrDefault<bool>( "ＴＲＵＥ" ) );
        Assert.False( TryParseOrDefault<bool>( "ＦＡＬＳＥ" ) );
        Assert.False( TryParseOrDefault<bool>( "\u0130RUE" ) );
        Assert.False( TryParseOrDefault<bool>( "\u212AALSE" ) );
    }

    /// <summary>
    /// 测试解析为 bool - 未清洗空白的语义边界
    /// </summary>
    [Fact]
    public void TestTryParse_Bool_UncleanWhitespace() {
        Assert.False( TryParseOrDefault<bool>( " true ", false ) );
        Assert.False( TryParseOrDefault<bool>( " TRUE ", false ) );
        Assert.True( TryParseOrDefault<bool>( " true " ) );
        Assert.True( TryParseOrDefault<bool>( " TRUE " ) );
    }

    /// <summary>
    /// 测试解析为 bool?
    /// </summary>
    [Fact]
    public void TestTryParse_NullableBool() {
        // 空白类输入
        Assert.Null( TryParseOrDefault<bool?>( "" ) );
        Assert.Null( TryParseOrDefault<bool?>( "   " ) );
        Assert.Null( TryParseOrDefault<bool?>( "\t" ) );
        Assert.Null( TryParseOrDefault<bool?>( "\n" ) );

        // 非法文本、乱码
        Assert.Null( TryParseOrDefault<bool?>( "abc" ) );
        Assert.Null( TryParseOrDefault<bool?>( "123true" ) );
        Assert.Null( TryParseOrDefault<bool?>( "tru" ) );
        Assert.Null( TryParseOrDefault<bool?>( "fal" ) );
        Assert.Null( TryParseOrDefault<bool?>( "0x01" ) );

        // 带前后空格合法布尔文本
        Assert.True( TryParseOrDefault<bool?>( " true " ) );
        Assert.True( TryParseOrDefault<bool?>( " TRUE " ) );
        Assert.True( TryParseOrDefault<bool?>( " TrUe " ) );
        Assert.False( TryParseOrDefault<bool?>( " false " ) );
        Assert.False( TryParseOrDefault<bool?>( " FALSE " ) );
        Assert.False( TryParseOrDefault<bool?>( " FaLsE " ) );

        // 标准大小写 true/false
        Assert.True( TryParseOrDefault<bool?>( "true" ) );
        Assert.True( TryParseOrDefault<bool?>( "TRUE" ) );
        Assert.True( TryParseOrDefault<bool?>( "TrUe" ) );
        Assert.False( TryParseOrDefault<bool?>( "false" ) );
        Assert.False( TryParseOrDefault<bool?>( "FALSE" ) );
        Assert.False( TryParseOrDefault<bool?>( "FaLsE" ) );

        // 数字兼容（1=true，0=false，其他数字失败）
        Assert.True( TryParseOrDefault<bool?>( "1" ) );
        Assert.False( TryParseOrDefault<bool?>( "0" ) );
        Assert.Null( TryParseOrDefault<bool?>( "2" ) );
        Assert.Null( TryParseOrDefault<bool?>( "-1" ) );
        Assert.Null( TryParseOrDefault<bool?>( "100" ) );
    }

    /// <summary>
    /// 测试解析为 DateTime
    /// </summary>
    [Fact]
    public void TestTryParse_DateTime2() {
        Assert.Equal( new DateTime( 2023, 10, 26, 10, 0, 0 ), TryParseOrDefault<DateTime>( "20231026100000" ) );
        Assert.Equal( new DateTime( 2023, 10, 26 ), TryParseOrDefault<DateTime>( "20231026" ) );
        Assert.Equal( default, TryParseOrDefault<DateTime>( "20230230" ) );
    }

    /// <summary>
    /// 测试解析为 DateTime
    /// </summary>
    [Fact]
    public void TestTryParse_DateTime() {
        DateTime baseDt = new DateTime( 2023, 10, 26, 10, 0, 0 );
        DateTime baseDateOnly = new DateTime( 2023, 10, 26, 0, 0, 0 );
        DateTime dtMs = new DateTime( 2023, 10, 26, 10, 0, 0, 123 );
        DateTime utcSource = new DateTime( 2023, 10, 26, 10, 0, 0, DateTimeKind.Utc );
        DateTime localFromUtc = utcSource.ToLocalTime();

        // 1. 空白输入统一返回 default(DateTime)
        Assert.Equal( default, TryParseOrDefault<DateTime>( "" ) );
        Assert.Equal( default, TryParseOrDefault<DateTime>( "   " ) );
        Assert.Equal( default, TryParseOrDefault<DateTime>( "\t" ) );
        Assert.Equal( default, TryParseOrDefault<DateTime>( "\n" ) );

        // 2. 非法、乱码、错误日期、不合法文本
        Assert.Equal( default, TryParseOrDefault<DateTime>( "abc123" ) );
        Assert.Equal( default, TryParseOrDefault<DateTime>( "2023-13-01" ) );
        Assert.Equal( default, TryParseOrDefault<DateTime>( "2023-02-30" ) );
        Assert.Equal( default, TryParseOrDefault<DateTime>( "0x2023" ) );
        Assert.Equal( default, TryParseOrDefault<DateTime>( "一二三四年十月" ) );
        Assert.Equal( default, TryParseOrDefault<DateTime>( "2023/10/32" ) );

        // 3. 带首尾空格标准格式
        Assert.Equal( baseDt, TryParseOrDefault<DateTime>( " 2023-10-26 10:00:00 " ) );
        Assert.Equal( baseDateOnly, TryParseOrDefault<DateTime>( " 2023-10-26 " ) );
        Assert.Equal( dtMs, TryParseOrDefault<DateTime>( " 2023-10-26T10:00:00.123 " ) );

        // 4. 常规业务分隔符格式
        Assert.Equal( baseDt, TryParseOrDefault<DateTime>( "2023-10-26 10:00:00" ) );
        Assert.Equal( baseDt, TryParseOrDefault<DateTime>( "2023/10/26 10:00:00" ) );
        Assert.Equal( baseDt, TryParseOrDefault<DateTime>( "2023.10.26 10:00:00" ) );
        Assert.Equal( baseDt.Date, TryParseOrDefault<DateTime>( "2023-10-26" ) );
        Assert.Equal( baseDt.Date, TryParseOrDefault<DateTime>( "2023/10/26" ) );
        Assert.Equal( new DateTime( 2023, 10, 26, 10, 0, 0 ), TryParseOrDefault<DateTime>( "20231026100000" ) );
        Assert.Equal( baseDateOnly, TryParseOrDefault<DateTime>( "20231026" ) );
        Assert.Equal( new DateTime( 2023, 10, 26, 10, 0, 0 ), TryParseOrDefault<DateTime>( "2023-10-26 10:00" ) );

        // 5. ISO8601 系列（带T、毫秒、UTC Z、时区偏移）
        Assert.Equal( baseDt, TryParseOrDefault<DateTime>( "2023-10-26T10:00:00" ) );
        Assert.Equal( dtMs, TryParseOrDefault<DateTime>( "2023-10-26T10:00:00.123" ) );
        Assert.Equal( localFromUtc, TryParseOrDefault<DateTime>( "2023-10-26T10:00:00Z" ) );
        Assert.Equal( new DateTimeOffset( 2023, 10, 26, 10, 0, 0, TimeSpan.FromHours( 8 ) ).LocalDateTime, TryParseOrDefault<DateTime>( "2023-10-26T10:00:00+08:00" ) );

        // 6. 英文月份简写格式
        Assert.Equal( baseDateOnly, TryParseOrDefault<DateTime>( "Oct 26, 2023" ) );

        // 7. 带引号包裹字符串
        Assert.Equal( baseDt, TryParseOrDefault<DateTime>( "\"2023-10-26 10:00:00\"" ) );
        Assert.Equal( baseDt, TryParseOrDefault<DateTime>( "'2023-10-26 10:00:00'" ) );

        // 8. Unix 时间戳字符串（秒10位 / 毫秒13位）
        string tsSec = "1698314400";
        string tsMs = "1698314400000";
        Assert.Equal( localFromUtc, TryParseOrDefault<DateTime>( tsSec ) );
        Assert.Equal( localFromUtc, TryParseOrDefault<DateTime>( tsMs ) );
    }

    /// <summary>
    /// 测试解析为 DateTime?
    /// </summary>
    [Fact]
    public void TestTryParse_NullableDateTime() {
        DateTime baseDt = new DateTime( 2023, 10, 26, 10, 0, 0 );
        DateTime baseDateOnly = new DateTime( 2023, 10, 26, 0, 0, 0 );
        DateTime dtMs = new DateTime( 2023, 10, 26, 10, 0, 0, 123 );
        DateTime utcSource = new DateTime( 2023, 10, 26, 10, 0, 0, DateTimeKind.Utc );
        DateTime localFromUtc = utcSource.ToLocalTime();

        // 1. 空白输入返回 null
        Assert.Null( TryParseOrDefault<DateTime?>( "" ) );
        Assert.Null( TryParseOrDefault<DateTime?>( "   " ) );
        Assert.Null( TryParseOrDefault<DateTime?>( "\t" ) );
        Assert.Null( TryParseOrDefault<DateTime?>( "\n" ) );

        // 2. 非法文本返回 null
        Assert.Null( TryParseOrDefault<DateTime?>( "abc123" ) );
        Assert.Null( TryParseOrDefault<DateTime?>( "2023-13-01" ) );
        Assert.Null( TryParseOrDefault<DateTime?>( "2023-02-30" ) );
        Assert.Null( TryParseOrDefault<DateTime?>( "0x2023" ) );
        Assert.Null( TryParseOrDefault<DateTime?>( "一二三四年十月" ) );

        // 3. 带空格合法日期
        Assert.Equal( baseDt, TryParseOrDefault<DateTime?>( " 2023-10-26 10:00:00 " ) );
        Assert.Equal( baseDateOnly, TryParseOrDefault<DateTime?>( " 2023-10-26 " ) );

        // 4. 常规分隔符
        Assert.Equal( baseDt, TryParseOrDefault<DateTime?>( "2023-10-26 10:00:00" ) );
        Assert.Equal( baseDt, TryParseOrDefault<DateTime?>( "2023/10/26 10:00:00" ) );
        Assert.Equal( baseDt, TryParseOrDefault<DateTime?>( "2023.10.26 10:00:00" ) );
        Assert.Equal( baseDateOnly, TryParseOrDefault<DateTime?>( "2023-10-26" ) );
        Assert.Equal( new DateTime( 2023, 10, 26, 10, 0, 0 ), TryParseOrDefault<DateTime?>( "20231026100000" ) );

        // 5. ISO8601 带毫秒、时区、UTC
        Assert.Equal( baseDt, TryParseOrDefault<DateTime?>( "2023-10-26T10:00:00" ) );
        Assert.Equal( dtMs, TryParseOrDefault<DateTime?>( "2023-10-26T10:00:00.123" ) );
        Assert.Equal( localFromUtc, TryParseOrDefault<DateTime?>( "2023-10-26T10:00:00Z" ) );
        Assert.Equal( new DateTimeOffset( 2023, 10, 26, 10, 0, 0, TimeSpan.FromHours( 8 ) ).LocalDateTime, TryParseOrDefault<DateTime?>( "2023-10-26T10:00:00+08:00" ) );

        // 6. 英文月份
        Assert.Equal( baseDateOnly, TryParseOrDefault<DateTime?>( "Oct 26, 2023" ) );

        // 7. 引号包裹
        Assert.Equal( baseDt, TryParseOrDefault<DateTime?>( "\"2023-10-26 10:00:00\"" ) );
        Assert.Equal( baseDt, TryParseOrDefault<DateTime?>( "'2023-10-26 10:00:00'" ) );

        // 8. 时间戳字符串
        string tsSec = "1698314400";
        string tsMs = "1698314400000";
        Assert.Equal( localFromUtc, TryParseOrDefault<DateTime?>( tsSec ) );
        Assert.Equal( localFromUtc, TryParseOrDefault<DateTime?>( tsMs ) );
    }

    /// <summary>
    /// 测试解析为 DateTime - 时间戳范围门与溢出守卫
    /// </summary>
    [Fact]
    public void TestTryParse_DateTime_TimestampBoundaries() {
        // 14 位紧凑日期由范围门交给快路径,不能被时间戳分支误吞
        Assert.Equal( new DateTime( 2023, 10, 26, 10, 0, 0 ), TryParseOrDefault<DateTime>( "20231026100000" ) );
        // 首位 0 的超长前导零数字放行后,累加值 1 不在秒/毫秒量级,TryConvert 失败并回落
        Assert.Equal( default, TryParseOrDefault<DateTime>( "0000000001" ) );
        Assert.Equal( default, TryParseOrDefault<DateTime>( "0000000000000000000001" ) );
        // 累加超过 long.MaxValue/10 触发守卫,恰好超过 long.MaxValue 触发终检
        Assert.Equal( default, TryParseOrDefault<DateTime>( "00009999999999999999999" ) );
        Assert.Equal( default, TryParseOrDefault<DateTime>( "00009223372036854775808" ) );
        // 非 ASCII 数字不再被旧 char.IsDigit 放行
        Assert.Equal( default, TryParseOrDefault<DateTime>( "１６９８３１４４００" ) );
    }

    /// <summary>
    /// 测试解析为 DateTime - 19 位结构匹配但分量非法时早退
    /// </summary>
    [Fact]
    public void TestTryParse_DateTime_InvalidIsoStructureEarlyExit() {
        Assert.Equal( default, TryParseOrDefault<DateTime>( "2023-99-99 99:99:99" ) );
        Assert.Equal( default, TryParseOrDefault<DateTime>( "2023/13/45T25:61:61" ) );
    }

    /// <summary>
    /// 测试解析为 DateTime - 未清洗空白的等价性
    /// </summary>
    [Fact]
    public void TestTryParse_DateTime_UncleanWhitespace() {
        DateTime dateTime = new DateTime( 2023, 1, 15, 12, 34, 56 );
        DateTime dateOnly = new DateTime( 2023, 1, 15 );
        Assert.Equal( dateTime, TryParseOrDefault<DateTime>( " 2023-01-15 12:34:56 ", false ) );
        Assert.Equal( dateOnly, TryParseOrDefault<DateTime>( " 2023-01-15 ", false ) );
        Assert.Equal( TryParseOrDefault<DateTime>( " 2023-01-15 12:34:56 " ), TryParseOrDefault<DateTime>( " 2023-01-15 12:34:56 ", false ) );
    }

    /// <summary>
    /// 测试解析为 DateTime - 8/14 位非全数字输入
    /// </summary>
    [Fact]
    public void TestTryParse_DateTime_NonNumericCompactLength() {
        string[] cases = [ "abcdefgh", "2023-1-a", "2023-1-a1", " 2023011", "2023011512345a" ];
        foreach ( string text in cases ) {
            Assert.Equal( default, TryParseOrDefault<DateTime>( text ) );
            Assert.Equal( default, TryParseOrDefault<DateTime>( text, false ) );
        }
    }

    /// <summary>
    /// 测试解析为 Guid
    /// </summary>
    [Fact]
    public void TestTryParse_Guid() {
        Guid testGuid = new Guid( "6ba7b810-9581-11d1-80b4-00c04fd430c8" );
        string raw = "6ba7b810-9581-11d1-80b4-00c04fd430c8";

        // 空白类输入
        Assert.Equal( Guid.Empty, TryParseOrDefault<Guid>( "" ) );
        Assert.Equal( Guid.Empty, TryParseOrDefault<Guid>( " " ) );
        Assert.Equal( Guid.Empty, TryParseOrDefault<Guid>( "\t" ) );
        Assert.Equal( Guid.Empty, TryParseOrDefault<Guid>( "\n" ) );

        // 非法文本、乱码、不完整guid
        Assert.Equal( Guid.Empty, TryParseOrDefault<Guid>( "abc" ) );
        Assert.Equal( Guid.Empty, TryParseOrDefault<Guid>( "123456" ) );
        Assert.Equal( Guid.Empty, TryParseOrDefault<Guid>( "6ba7b810-9581-11d1" ) );
        Assert.Equal( Guid.Empty, TryParseOrDefault<Guid>( "zzzzzzzz-9581-11d1-80b4-00c04fd430c8" ) );
        Assert.Equal( Guid.Empty, TryParseOrDefault<Guid>( "0x123456" ) );
        Assert.Equal( Guid.Empty, TryParseOrDefault<Guid>( "2023-10-26" ) );

        // 带前后空格标准格式
        Assert.Equal( testGuid, TryParseOrDefault<Guid>( $" {raw} " ) );

        // 单/双引号包裹清洗后正常解析
        Assert.Equal( testGuid, TryParseOrDefault<Guid>( $"\"{raw}\"" ) );
        Assert.Equal( testGuid, TryParseOrDefault<Guid>( $"'{raw}'" ) );

        // 带大括号格式 {xxx}
        Assert.Equal( testGuid, TryParseOrDefault<Guid>( "{6ba7b810-9581-11d1-80b4-00c04fd430c8}" ) );
        Assert.Equal( testGuid, TryParseOrDefault<Guid>( " {6ba7b810-9581-11d1-80b4-00c04fd430c8} " ) );
        Assert.Equal( testGuid, TryParseOrDefault<Guid>( "\"{6ba7b810-9581-11d1-80b4-00c04fd430c8}\"" ) );

        // 无横杠纯32位十六进制
        Assert.Equal( testGuid, TryParseOrDefault<Guid>( "6ba7b810958111d180b400c04fd430c8" ) );

        // 全大写 Guid
        Assert.Equal( testGuid, TryParseOrDefault<Guid>( "6BA7B810-9581-11D1-80B4-00C04FD430C8" ) );

        // 空Guid字符串
        Assert.Equal( Guid.Empty, TryParseOrDefault<Guid>( "00000000-0000-0000-0000-000000000000" ) );
        Assert.Equal( Guid.Empty, TryParseOrDefault<Guid>( "{00000000-0000-0000-0000-000000000000}" ) );
    }

    /// <summary>
    /// 测试解析为 Guid? 
    /// </summary>
    [Fact]
    public void TestTryParse_NullableGuid() {
        Guid testGuid = new Guid( "6ba7b810-9581-11d1-80b4-00c04fd430c8" );
        string rawD = "6ba7b810-9581-11d1-80b4-00c04fd430c8";
        string rawN = "6ba7b810958111d180b400c04fd430c8";
        string rawB = "{6ba7b810-9581-11d1-80b4-00c04fd430c8}";
        string rawP = "(6ba7b810-9581-11d1-80b4-00c04fd430c8)";
        string raw0x = "0x6ba7b810958111d180b400c04fd430c8";
        string raw0xUpper = "0X6BA7B810958111D180B400C04FD430C8";

        // 1. 空白、空输入统一返回 null
        Assert.Null( TryParseOrDefault<Guid?>( "" ) );
        Assert.Null( TryParseOrDefault<Guid?>( "   " ) );
        Assert.Null( TryParseOrDefault<Guid?>( "\t" ) );
        Assert.Null( TryParseOrDefault<Guid?>( "\n" ) );
        Assert.Null( TryParseOrDefault<Guid?>( "\r\n" ) );

        // 2. 非法、残缺、乱码、长度不匹配返回 null
        Assert.Null( TryParseOrDefault<Guid?>( "abc" ) );
        Assert.Null( TryParseOrDefault<Guid?>( "123456" ) );
        Assert.Null( TryParseOrDefault<Guid?>( "6ba7b810-9581-11d1" ) );
        Assert.Null( TryParseOrDefault<Guid?>( "zzzzzzzz-9581-11d1-80b4-00c04fd430c8" ) );
        Assert.Null( TryParseOrDefault<Guid?>( "0x123456" ) );
        Assert.Null( TryParseOrDefault<Guid?>( "0x6ba7b810958111d180b400c04fd430c" ) );
        Assert.Null( TryParseOrDefault<Guid?>( "6ba7b810-9581-11d1-80b4" ) );
        Assert.Null( TryParseOrDefault<Guid?>( "{{6ba7b810-9581-11d1-80b4-00c04fd430c8}}" ) );
        Assert.Null( TryParseOrDefault<Guid?>( "(6ba7b810-9581-11d1-80b4-00c04fd430c8}" ) );

        // 3. 标准 D 格式
        Assert.Equal( testGuid, TryParseOrDefault<Guid?>( rawD ) );
        Assert.Equal( testGuid, TryParseOrDefault<Guid?>( $" {rawD} " ) );
        Assert.Equal( testGuid, TryParseOrDefault<Guid?>( $"\t{rawD}\n" ) );
        Assert.Equal( testGuid, TryParseOrDefault<Guid?>( $"\"{rawD}\"" ) );
        Assert.Equal( testGuid, TryParseOrDefault<Guid?>( $"'{rawD}'" ) );
        Assert.Equal( testGuid, TryParseOrDefault<Guid?>( "6BA7B810-9581-11D1-80B4-00C04FD430C8" ) );

        // 4. 0x / 0X 32位十六进制
        Assert.Equal( testGuid, TryParseOrDefault<Guid?>( raw0x ) );
        Assert.Equal( testGuid, TryParseOrDefault<Guid?>( raw0xUpper ) );
        Assert.Equal( testGuid, TryParseOrDefault<Guid?>( $" {raw0x} " ) );

        // 5. N 无分隔32位纯十六进制
        Assert.Equal( testGuid, TryParseOrDefault<Guid?>( rawN ) );
        Assert.Equal( testGuid, TryParseOrDefault<Guid?>( rawN.ToUpper() ) );
        Assert.Equal( testGuid, TryParseOrDefault<Guid?>( $" {rawN} " ) );

        // 6. B 大括号格式 {xxx}
        Assert.Equal( testGuid, TryParseOrDefault<Guid?>( rawB ) );
        Assert.Equal( testGuid, TryParseOrDefault<Guid?>( $" {rawB} " ) );
        Assert.Equal( testGuid, TryParseOrDefault<Guid?>( $"'{rawB}'" ) );

        // 7. P 圆括号格式 (xxx)
        Assert.Equal( testGuid, TryParseOrDefault<Guid?>( rawP ) );
        Assert.Equal( testGuid, TryParseOrDefault<Guid?>( $" {rawP} " ) );

        // 8. 空 Guid 全套格式
        Guid empty = Guid.Empty;
        string emptyD = "00000000-0000-0000-0000-000000000000";
        string emptyB = "{00000000-0000-0000-0000-000000000000}";
        string emptyP = "(00000000-0000-0000-0000-000000000000)";
        string emptyN = "00000000000000000000000000000000";
        string empty0x = "0x00000000000000000000000000000000";

        Assert.Equal( empty, TryParseOrDefault<Guid?>( emptyD ) );
        Assert.Equal( empty, TryParseOrDefault<Guid?>( empty0x ) );

        // 空Guid N/B/P 格式
        Assert.Equal( empty, TryParseOrDefault<Guid?>( emptyN ) );
        Assert.Equal( empty, TryParseOrDefault<Guid?>( emptyB ) );
        Assert.Equal( empty, TryParseOrDefault<Guid?>( emptyP ) );
        Assert.Equal( empty, TryParseOrDefault<Guid?>( $" {emptyN} " ) );
    }

    /// <summary>
    /// 测试解析为 Guid - 跳过清洗后引号与 0x 包裹输入应失败
    /// </summary>
    [Fact]
    public void TestTryParse_Guid_UncleanQuotes() {
        Guid expected = new Guid( "6ba7b810-9581-11d1-80b4-00c04fd430c8" );
        string d = "6ba7b810-9581-11d1-80b4-00c04fd430c8";
        string n = "6ba7b810958111d180b400c04fd430c8";
        string[] cases = [ $"\"{d}\"", $"'{d}'", $"`{d}`", $" \"{d}\" ", $"\"0x{n}\"", $" 0x{n} " ];
        foreach ( string text in cases ) {
            Assert.True( CharSpanParser.TryParse<Guid>( text.AsSpan(), true, out Guid cleaned ) );
            Assert.Equal( expected, cleaned );
            Assert.False( CharSpanParser.TryParse<Guid>( text.AsSpan(), false, out Guid uncleaned ) );
            Assert.Equal( Guid.Empty, uncleaned );
            Assert.False( CharSpanParser.TryParse<Guid?>( text.AsSpan(), false, out Guid? uncleanedNullable ) );
            Assert.Null( uncleanedNullable );
        }
    }

    /// <summary>
    /// 测试 object 分发命中 Guid 分支
    /// </summary>
    [Fact]
    public void TestTryParse_Guid_Object() {
        Guid expected = new Guid( "6ba7b810-9581-11d1-80b4-00c04fd430c8" );
        string d = "6ba7b810-9581-11d1-80b4-00c04fd430c8";
        string n = "6ba7b810958111d180b400c04fd430c8";
        string[] cases = [ d, n, "{" + d + "}", "(" + d + ")", "0x" + n, expected.ToString( "X" ), $"\"{d}\"" ];
        foreach ( string text in cases ) {
            Assert.True( CharSpanParser.TryParse<object>( text.AsSpan(), out object parsed ) );
            Guid value = Assert.IsType<Guid>( parsed );
            Assert.Equal( expected, value );
        }
        Assert.True( CharSpanParser.TryParse<object>( $"\"{d}\"".AsSpan(), false, out object uncleaned ) );
        Assert.False( uncleaned is Guid );
    }

    /// <summary>
    /// 测试 X 格式经清洗与泛型链解析
    /// </summary>
    [Fact]
    public void TestTryParse_Guid_XFormat() {
        Guid expected = new Guid( "6ba7b810-9581-11d1-80b4-00c04fd430c8" );
        string x = expected.ToString( "X" );
        string[] cases = [ x, x.ToUpperInvariant(), $" {x} ", $"\"{x}\"" ];
        foreach ( string text in cases ) {
            Assert.True( CharSpanParser.TryParse<Guid>( text.AsSpan(), out Guid value ) );
            Assert.Equal( expected, value );
            Assert.True( CharSpanParser.TryParse<Guid?>( text.AsSpan(), out Guid? nullable ) );
            Assert.Equal( (Guid?)expected, nullable );
        }
        Assert.False( CharSpanParser.TryParse<Guid>( ( x + "Z" ).AsSpan(), out Guid invalid ) );
        Assert.Equal( Guid.Empty, invalid );
    }

    /// <summary>
    /// 测试 Guid 返回值与全零 Guid 成功路径
    /// </summary>
    [Fact]
    public void TestTryParse_Guid_ReturnValueAndEmptyGuid() {
        Guid empty = Guid.Empty;
        string d = "00000000-0000-0000-0000-000000000000";
        string n = "00000000000000000000000000000000";
        string[] success = [ d, n, "{" + d + "}", "(" + d + ")", "0x" + n, empty.ToString( "X" ) ];
        foreach ( string text in success ) {
            Assert.True( CharSpanParser.TryParse<Guid>( text.AsSpan(), out Guid value ) );
            Assert.Equal( empty, value );
            Assert.True( CharSpanParser.TryParse<Guid?>( text.AsSpan(), out Guid? nullable ) );
            Assert.Equal( (Guid?)empty, nullable );
        }
        string[] failure = [ "", " ", "abc", d + "Z", "0x" + n.Substring( 0, 31 ) ];
        foreach ( string text in failure ) {
            Assert.False( CharSpanParser.TryParse<Guid>( text.AsSpan(), out Guid value ) );
            Assert.Equal( Guid.Empty, value );
            Assert.False( CharSpanParser.TryParse<Guid?>( text.AsSpan(), out Guid? nullable ) );
            Assert.Null( nullable );
        }
    }

    /// <summary>
    /// 测试解析枚举
    /// </summary>
    [Fact]
    public void TestTryParse_Enum() {
        // 空白输入返回默认值0
        Assert.Equal( TestStatus.None, TryParseOrDefault<TestStatus>( "" ) );
        Assert.Equal( TestStatus.None, TryParseOrDefault<TestStatus>( "   " ) );
        Assert.Equal( TestStatus.None, TryParseOrDefault<TestStatus>( "\t" ) );
        Assert.Equal( TestStatus.None, TryParseOrDefault<TestStatus>( "\n" ) );

        // 不支持十六进制 0x 前缀
        Assert.Equal( TestStatus.None, TryParseOrDefault<TestStatus>( "0x1" ) );
        Assert.Equal( TestStatus.None, TryParseOrDefault<TestStatus>( "0X2" ) );
        Assert.Equal( TestStatus.None, TryParseOrDefault<TestStatus>( " 0x03 " ) );

        // 非法文本、乱码
        Assert.Equal( TestStatus.None, TryParseOrDefault<TestStatus>( "abc123" ) );
        Assert.Equal( TestStatus.None, TryParseOrDefault<TestStatus>( "TestRun" ) );

        // 枚举名称 大小写不敏感
        Assert.Equal( TestStatus.Running, TryParseOrDefault<TestStatus>( "Running" ) );
        Assert.Equal( TestStatus.Running, TryParseOrDefault<TestStatus>( "running" ) );
        Assert.Equal( TestStatus.Success, TryParseOrDefault<TestStatus>( "SUCCESS" ) );
        Assert.Equal( TestStatus.Fail, TryParseOrDefault<TestStatus>( "fAiL" ) );

        // 带空格、引号包裹
        Assert.Equal( TestStatus.Success, TryParseOrDefault<TestStatus>( " Success " ) );
        Assert.Equal( TestStatus.Fail, TryParseOrDefault<TestStatus>( "\"Fail\"" ) );
        Assert.Equal( TestStatus.Running, TryParseOrDefault<TestStatus>( "'running'" ) );

        // 十进制数字
        Assert.Equal( TestStatus.None, TryParseOrDefault<TestStatus>( "0" ) );
        Assert.Equal( TestStatus.Running, TryParseOrDefault<TestStatus>( "1" ) );
        Assert.Equal( TestStatus.Success, TryParseOrDefault<TestStatus>( "2" ) );
        Assert.Equal( TestStatus.Fail, TryParseOrDefault<TestStatus>( "3" ) );
        Assert.Equal( TestStatus.Fail, TryParseOrDefault<TestStatus>( " 3 " ) );

        //未处理无效值
        Assert.Null( TryParseOrDefault<TestStatus?>( "44444" ) );
    }

    /// <summary>
    /// 测试解析可空枚举 Enum?
    /// </summary>
    [Fact]
    public void TestTryParse_NullableEnum() {
        // 空白输入返回 null
        Assert.Null( TryParseOrDefault<TestStatus?>( "" ) );
        Assert.Null( TryParseOrDefault<TestStatus?>( "   " ) );
        Assert.Null( TryParseOrDefault<TestStatus?>( "\t" ) );
        Assert.Null( TryParseOrDefault<TestStatus?>( "\n" ) );

        // 不支持十六进制 0x 前缀
        Assert.Null( TryParseOrDefault<TestStatus?>( "0x1" ) );
        Assert.Null( TryParseOrDefault<TestStatus?>( "0X02" ) );

        // 非法文本、乱码返回 null
        Assert.Null( TryParseOrDefault<TestStatus?>( "abc123" ) );
        Assert.Null( TryParseOrDefault<TestStatus?>( "TestRun" ) );
        
        // 枚举名称大小写兼容
        Assert.Equal( TestStatus.Running, TryParseOrDefault<TestStatus?>( "Running" ) );
        Assert.Equal( TestStatus.Success, TryParseOrDefault<TestStatus?>( "success" ) );
        Assert.Equal( TestStatus.Fail, TryParseOrDefault<TestStatus?>( "FAIL" ) );

        // 空格、引号包裹
        Assert.Equal( TestStatus.Fail, TryParseOrDefault<TestStatus?>( " Fail " ) );
        Assert.Equal( TestStatus.Running, TryParseOrDefault<TestStatus?>( "\"running\"" ) );
        Assert.Equal( TestStatus.Success, TryParseOrDefault<TestStatus?>( "'SUCCESS'" ) );

        // 十进制数字
        Assert.Equal( TestStatus.None, TryParseOrDefault<TestStatus?>( "0" ) );
        Assert.Equal( TestStatus.Running, TryParseOrDefault<TestStatus?>( "1" ) );
        Assert.Equal( TestStatus.Success, TryParseOrDefault<TestStatus?>( "2" ) );
        Assert.Equal( TestStatus.Fail, TryParseOrDefault<TestStatus?>( " 3 " ) );

        //未处理无效值
        Assert.Null( TryParseOrDefault<TestStatus?>( "999" ) );
    }

    /// <summary>
    /// 测试解析枚举 - 跳过清洗时带包裹的输入应失败
    /// </summary>
    [Fact]
    public void TestTryParse_Enum_UncleanWhitespace() {
        Assert.False( CharSpanParser.TryParse<TestStatus>( " Success ".AsSpan(), false, out TestStatus uncleaned ) );
        Assert.Equal( TestStatus.None, uncleaned );
        Assert.False( CharSpanParser.TryParse<TestStatus>( "\"Fail\"".AsSpan(), false, out uncleaned ) );
        Assert.Equal( TestStatus.None, uncleaned );
        Assert.False( CharSpanParser.TryParse<TestStatus?>( " Running ".AsSpan(), false, out TestStatus? uncleanedNullable ) );
        Assert.Null( uncleanedNullable );
        Assert.True( CharSpanParser.TryParse<TestStatus>( " Success ".AsSpan(), true, out TestStatus cleaned ) );
        Assert.Equal( TestStatus.Success, cleaned );
    }

    /// <summary>
    /// 测试解析枚举 - 嵌套引号只剥一层
    /// </summary>
    [Fact]
    public void TestTryParse_Enum_NestedQuotes() {
        Assert.False( CharSpanParser.TryParse<TestStatus>( "\"\"Running\"\"".AsSpan(), out TestStatus nested ) );
        Assert.Equal( TestStatus.None, nested );
        Assert.False( CharSpanParser.TryParse<TestStatus>( "\" 'Running' \"".AsSpan(), out nested ) );
        Assert.Equal( TestStatus.None, nested );
        Assert.True( CharSpanParser.TryParse<TestStatus>( "\"Running\"".AsSpan(), out TestStatus single ) );
        Assert.Equal( TestStatus.Running, single );
    }

    /// <summary>
    /// 测试解析枚举 - 成功得零值与失败得默认值的返回值区分
    /// </summary>
    [Fact]
    public void TestTryParse_Enum_ReturnValueAndDefault() {
        Assert.True( CharSpanParser.TryParse<TestStatus>( "0".AsSpan(), out TestStatus zero ) );
        Assert.Equal( TestStatus.None, zero );
        Assert.True( CharSpanParser.TryParse<TestStatus>( "None".AsSpan(), out TestStatus named ) );
        Assert.Equal( TestStatus.None, named );
        string[] failures = [ "", "   ", "abc123", "0x1", "44444", "999" ];
        foreach ( string text in failures ) {
            Assert.False( CharSpanParser.TryParse<TestStatus>( text.AsSpan(), out TestStatus failed ) );
            Assert.Equal( TestStatus.None, failed );
        }
        Assert.True( CharSpanParser.TryParse<TestStatus?>( "0".AsSpan(), out TestStatus? nullableZero ) );
        Assert.Equal( TestStatus.None, nullableZero );
        foreach ( string text in failures ) {
            Assert.False( CharSpanParser.TryParse<TestStatus?>( text.AsSpan(), out TestStatus? failedNullable ) );
            Assert.Null( failedNullable );
        }
    }

    /// <summary>
    /// 测试解析枚举 - 数值快路径与八种底层类型经链路入口与 BCL 差分
    /// </summary>
    [Fact]
    public void TestTryParse_Enum_NumericFastPathAndUnderlyingTypes() {
        static void AssertMatchesBcl<T>( string text ) where T : struct, Enum {
            bool expectedOk = Enum.TryParse<T>( text, true, out T expected ) && Enum.IsDefined( typeof( T ), expected );
            Assert.Equal( expectedOk, CharSpanParser.TryParse<T>( text.AsSpan(), out T parsed ) );
            if ( expectedOk )
                Assert.Equal( expected, parsed );
        }
        string[] texts = [
            "0", "1", "+1", "-1", "0001", "1,0", "0x1", "1.5", "", "-", "+", "abc",
            "127", "128", "-128", "-129", "255", "256", "65535", "65536",
            "2147483647", "2147483648", "-2147483648", "-2147483649",
            "4294967295", "4294967296",
            "9223372036854775807", "9223372036854775808",
            "-9223372036854775808", "-9223372036854775809",
            "18446744073709551615", "18446744073709551616",
            "99999999999999999999999999999999999999",
        ];
        foreach ( string text in texts ) {
            AssertMatchesBcl<ByteRangeEnum>( text );
            AssertMatchesBcl<SByteRangeEnum>( text );
            AssertMatchesBcl<Int16RangeEnum>( text );
            AssertMatchesBcl<UInt16RangeEnum>( text );
            AssertMatchesBcl<Int32RangeEnum>( text );
            AssertMatchesBcl<UInt32RangeEnum>( text );
            AssertMatchesBcl<Int64RangeEnum>( text );
            AssertMatchesBcl<UInt64RangeEnum>( text );
        }
    }

    /// <summary>
    /// 测试解析枚举 - 大名称桶、大小写冲突、非 ASCII、Flags 组合与未注册枚举
    /// </summary>
    [Fact]
    public void TestTryParse_Enum_NameBucketAndEdgeCases() {
        for ( int i = 1; i <= 16; i++ ) {
            string name = "Member" + i.ToString( "00" );
            Assert.True( CharSpanParser.TryParse<EnumBucketLookupTest.LargeLookupEnum>( name.AsSpan(), out var value ) );
            Assert.Equal( (EnumBucketLookupTest.LargeLookupEnum)i, value );
            Assert.True( CharSpanParser.TryParse<EnumBucketLookupTest.LargeLookupEnum>( name.ToLowerInvariant().AsSpan(), out value ) );
            Assert.Equal( (EnumBucketLookupTest.LargeLookupEnum)i, value );
        }
        Assert.False( CharSpanParser.TryParse<EnumBucketLookupTest.LargeLookupEnum>( "Member17".AsSpan(), out _ ) );
        Assert.True( CharSpanParser.TryParse<EnumBucketLookupTest.LargeCaseConflictEnum>( "ALPHA".AsSpan(), out var conflict ) );
        Assert.Equal( EnumBucketLookupTest.LargeCaseConflictEnum.Alpha, conflict );
        Assert.False( CharSpanParser.TryParse<EnumBucketLookupTest.LargeLookupEnum>( "Ｍember01".AsSpan(), out _ ) );
        Assert.True( CharSpanParser.TryParse<TestFlags>( "A, B".AsSpan(), out var flags ) );
        Assert.Equal( TestFlags.A | TestFlags.B, flags );
        Assert.False( CharSpanParser.TryParse<IgnoredColor>( "Yellow".AsSpan(), out var ignored ) );
        Assert.Equal( default( IgnoredColor ), ignored );
        string longText = new string( 'z', 70_000 );
        Assert.False( CharSpanParser.TryParse<TestStatus>( longText.AsSpan(), out var longValue ) );
        Assert.Equal( TestStatus.None, longValue );
        string longCombination = string.Concat( Enumerable.Repeat( "A, ", 100 ) ) + "B";
        Assert.True( CharSpanParser.TryParse<TestFlags>( longCombination.AsSpan(), out var longFlags ) );
        Assert.Equal( TestFlags.A | TestFlags.B, longFlags );
    }

    /// <summary>
    /// 测试解析为 TimeSpan
    /// </summary>
    [Fact]
    public void TestTryParse_TimeSpan() {
        // 空白类输入返回 TimeSpan.Zero
        Assert.Equal( TimeSpan.Zero, TryParseOrDefault<TimeSpan>( "" ) );
        Assert.Equal( TimeSpan.Zero, TryParseOrDefault<TimeSpan>( " " ) );
        Assert.Equal( TimeSpan.Zero, TryParseOrDefault<TimeSpan>( "\t" ) );
        Assert.Equal( TimeSpan.Zero, TryParseOrDefault<TimeSpan>( "\n" ) );
        // 非法文本、未知单位、缺单位、溢出
        Assert.Equal( TimeSpan.Zero, TryParseOrDefault<TimeSpan>( "abc" ) );
        Assert.Equal( TimeSpan.Zero, TryParseOrDefault<TimeSpan>( "10x" ) );
        Assert.Equal( TimeSpan.Zero, TryParseOrDefault<TimeSpan>( "1h30" ) );
        Assert.Equal( TimeSpan.Zero, TryParseOrDefault<TimeSpan>( "999999999999999999d" ) );
        // 简易格式单个单位
        Assert.Equal( TimeSpan.FromSeconds( 10 ), TryParseOrDefault<TimeSpan>( "10s" ) );
        Assert.Equal( TimeSpan.FromMilliseconds( 50 ), TryParseOrDefault<TimeSpan>( "50ms" ) );
        Assert.Equal( TimeSpan.FromMinutes( 1 ), TryParseOrDefault<TimeSpan>( "1m" ) );
        Assert.Equal( TimeSpan.FromHours( 1 ), TryParseOrDefault<TimeSpan>( "1h" ) );
        Assert.Equal( TimeSpan.FromDays( 2 ), TryParseOrDefault<TimeSpan>( "2d" ) );
        // 组合、小数、正负号、大小写
        Assert.Equal( new TimeSpan( 0, 1, 30, 0 ), TryParseOrDefault<TimeSpan>( "1h30m" ) );
        Assert.Equal( TimeSpan.FromHours( 1.5 ), TryParseOrDefault<TimeSpan>( "1.5h" ) );
        Assert.Equal( TimeSpan.FromSeconds( -30 ), TryParseOrDefault<TimeSpan>( "-30s" ) );
        Assert.Equal( new TimeSpan( 0, -1, -30, 0 ), TryParseOrDefault<TimeSpan>( "-1h30m" ) );
        Assert.Equal( TimeSpan.FromSeconds( 10 ), TryParseOrDefault<TimeSpan>( "10S" ) );
        Assert.Equal( new TimeSpan( 0, 1, 30, 0 ), TryParseOrDefault<TimeSpan>( "1H30M" ) );
        // 空格、引号包裹
        Assert.Equal( TimeSpan.FromSeconds( 10 ), TryParseOrDefault<TimeSpan>( " 10s " ) );
        Assert.Equal( TimeSpan.FromSeconds( 10 ), TryParseOrDefault<TimeSpan>( "\"10s\"" ) );
        // 标准格式回退
        Assert.Equal( new TimeSpan( 0, 1, 30, 0 ), TryParseOrDefault<TimeSpan>( "1:30" ) );
        Assert.Equal( TimeSpan.FromDays( 10 ), TryParseOrDefault<TimeSpan>( "10" ) );
    }

    /// <summary>
    /// 测试解析为 TimeSpan?
    /// </summary>
    [Fact]
    public void TestTryParse_NullableTimeSpan() {
        // 空白输入返回 null
        Assert.Null( TryParseOrDefault<TimeSpan?>( "" ) );
        Assert.Null( TryParseOrDefault<TimeSpan?>( "   " ) );
        Assert.Null( TryParseOrDefault<TimeSpan?>( "\t" ) );
        Assert.Null( TryParseOrDefault<TimeSpan?>( "\n" ) );
        // 非法输入返回 null
        Assert.Null( TryParseOrDefault<TimeSpan?>( "abc" ) );
        Assert.Null( TryParseOrDefault<TimeSpan?>( "10x" ) );
        Assert.Null( TryParseOrDefault<TimeSpan?>( "1h30" ) );
        Assert.Null( TryParseOrDefault<TimeSpan?>( "999999999999999999d" ) );
        // 简易格式
        Assert.Equal( TimeSpan.FromSeconds( 10 ), TryParseOrDefault<TimeSpan?>( "10s" ) );
        Assert.Equal( TimeSpan.FromMilliseconds( 50 ), TryParseOrDefault<TimeSpan?>( "50ms" ) );
        Assert.Equal( new TimeSpan( 0, 1, 30, 0 ), TryParseOrDefault<TimeSpan?>( "1h30m" ) );
        Assert.Equal( TimeSpan.FromHours( 1.5 ), TryParseOrDefault<TimeSpan?>( "1.5h" ) );
        Assert.Equal( new TimeSpan( 0, -1, -30, 0 ), TryParseOrDefault<TimeSpan?>( "-1h30m" ) );
        // 空格、引号包裹
        Assert.Equal( TimeSpan.FromSeconds( 10 ), TryParseOrDefault<TimeSpan?>( " 10s " ) );
        Assert.Equal( TimeSpan.FromSeconds( 10 ), TryParseOrDefault<TimeSpan?>( "'10s'" ) );
        // 标准格式回退
        Assert.Equal( new TimeSpan( 0, 1, 30, 0 ), TryParseOrDefault<TimeSpan?>( "1:30" ) );
        Assert.Equal( TimeSpan.FromDays( 10 ), TryParseOrDefault<TimeSpan?>( "10" ) );
    }

    /// <summary>
    /// 测试 TimeSpan 返回值、默认值区分与清洗两态
    /// </summary>
    [Fact]
    public void TestTryParse_TimeSpan_ReturnValueAndDefault() {
        Assert.True( CharSpanParser.TryParse<TimeSpan>( "0s".AsSpan(), out TimeSpan zero ) );
        Assert.Equal( TimeSpan.Zero, zero );
        Assert.True( CharSpanParser.TryParse<TimeSpan>( "10s".AsSpan(), out TimeSpan parsed ) );
        Assert.Equal( TimeSpan.FromSeconds( 10 ), parsed );
        string[] failures = [ "", "   ", "abc", "10x", "999999999999999999d" ];
        foreach ( string text in failures ) {
            Assert.False( CharSpanParser.TryParse<TimeSpan>( text.AsSpan(), out TimeSpan failed ) );
            Assert.Equal( TimeSpan.Zero, failed );
        }
        Assert.True( CharSpanParser.TryParse<TimeSpan?>( "0s".AsSpan(), out TimeSpan? nullableZero ) );
        Assert.Equal( TimeSpan.Zero, nullableZero );
        foreach ( string text in failures ) {
            Assert.False( CharSpanParser.TryParse<TimeSpan?>( text.AsSpan(), out TimeSpan? failedNullable ) );
            Assert.Null( failedNullable );
        }
        Assert.True( CharSpanParser.TryParse<TimeSpan>( "\"10s\"".AsSpan(), true, out TimeSpan quoted ) );
        Assert.Equal( TimeSpan.FromSeconds( 10 ), quoted );
        Assert.False( CharSpanParser.TryParse<TimeSpan>( "\"10s\"".AsSpan(), false, out TimeSpan unclean ) );
        Assert.Equal( TimeSpan.Zero, unclean );
        Assert.True( CharSpanParser.TryParse<TimeSpan>( " 10s ".AsSpan(), true, out TimeSpan spacedClean ) );
        Assert.Equal( TimeSpan.FromSeconds( 10 ), spacedClean );
        Assert.True( CharSpanParser.TryParse<TimeSpan>( " 10s ".AsSpan(), false, out TimeSpan spacedRaw ) );
        Assert.Equal( TimeSpan.FromSeconds( 10 ), spacedRaw );
    }


    /// <summary>
    /// 测试解析为 byte[] - 空输入和纯空白失败,非空输入返回清洗后的字节副本
    /// </summary>
    [Fact]
    public void TestTryParse_ByteArray() {
        Assert.False( CharSpanParser.TryParse<byte[]>( ReadOnlySpan<char>.Empty, out var empty ) );
        Assert.Null( empty );

        Assert.False( CharSpanParser.TryParse<byte[]>( "   ".AsSpan(), out var whitespace ) );
        Assert.Null( whitespace );

        Assert.True( CharSpanParser.TryParse<byte[]>( "  abc  ".AsSpan(), out var cleaned ) );
        Assert.Equal( Encoding.UTF8.GetBytes( "abc" ), cleaned );

        Assert.True( CharSpanParser.TryParse<byte[]>( "  abc  ".AsSpan(), false, out var raw ) );
        Assert.Equal( Encoding.UTF8.GetBytes( "  abc  " ), raw );
    }

    /// <summary>
    /// 测试解析为 string - 空输入和纯空白失败,非空输入清洗边界字符
    /// </summary>
    [Fact]
    public void TestTryParse_String() {
        Assert.False( CharSpanParser.TryParse<string>( ReadOnlySpan<char>.Empty, out var empty ) );
        Assert.Null( empty );

        Assert.False( CharSpanParser.TryParse<string>( "   ".AsSpan(), out var whitespace ) );
        Assert.Null( whitespace );

        Assert.True( CharSpanParser.TryParse<string>( "  abc  ".AsSpan(), out var cleaned ) );
        Assert.Equal( "abc", cleaned );
    }

    /// <summary>
    /// 测试解析 - object
    /// </summary>
    [Fact]
    public void TestTryParse_Object() {
        object parsed = TryParseOrDefault<object>( "123" );
        Assert.IsType<int>( parsed );
        Assert.Equal( 123, parsed );
        Assert.IsType<double>( TryParseOrDefault<object>( "1.5" ) );
        Assert.IsType<DateTime>( TryParseOrDefault<object>( "2023-01-15" ) );
        Assert.IsType<DateTime>( TryParseOrDefault<object>( "2023-01-15T12:34:56" ) );
        Assert.IsType<int>( TryParseOrDefault<object>( "20230115" ) );
    }

    /// <summary>
    /// 测试解析为 DateTimeOffset - 时间戳与 DateTime 路径一致
    /// </summary>
    [Fact]
    public void TestTryParse_DateTimeOffset_Timestamp() {
        Assert.True( CharSpanParser.TryParse<DateTime>( "1698314400".AsSpan(), out DateTime date ) );
        Assert.True( CharSpanParser.TryParse<DateTimeOffset>( "1698314400".AsSpan(), out DateTimeOffset offset ) );
        Assert.Equal( date, offset.DateTime );
        Assert.True( CharSpanParser.TryParse<DateTimeOffset>( "1698314400000".AsSpan(), out DateTimeOffset millisecondOffset ) );
        Assert.Equal( date, millisecondOffset.DateTime );
    }

    #region 补充缺口

    /// <summary>
    /// 测试解析 - 不支持的泛型目标类型一律拒绝
    /// </summary>
    [Fact]
    public void TestTryParse_UnsupportedType_Rejected() {
        Assert.False( CharSpanParser.TryParse<int[]>( "1".AsSpan(), out _ ) );
        Assert.False( CharSpanParser.TryParse<Version>( "1.2".AsSpan(), out _ ) );
        Assert.False( CharSpanParser.TryParse<int[]>( default, out _ ) );
    }

    /// <summary>
    /// 测试解析整数 - 多小数点与小数点开头输入五个小整型一律拒绝
    /// </summary>
    [Fact]
    public void TestTryParse_SmallIntegerFractionShapes_Rejected() {
        Assert.False( CharSpanParser.TryParse<sbyte>( "1.2.3".AsSpan(), out _ ) );
        Assert.False( CharSpanParser.TryParse<byte>( "1.2.3".AsSpan(), out _ ) );
        Assert.False( CharSpanParser.TryParse<short>( "1.2.3".AsSpan(), out _ ) );
        Assert.False( CharSpanParser.TryParse<ushort>( "1.2.3".AsSpan(), out _ ) );
        Assert.False( CharSpanParser.TryParse<uint>( "1.2.3".AsSpan(), out _ ) );

        // 纯小数无整数部分,截断后为空串同样拒绝
        Assert.False( CharSpanParser.TryParse<sbyte>( ".5".AsSpan(), out _ ) );
        Assert.False( CharSpanParser.TryParse<byte>( ".5".AsSpan(), out _ ) );
    }

    /// <summary>
    /// 测试解析 DateTime - 紧凑数字带空白经 BCL 模式回退命中
    /// </summary>
    [Fact]
    public void TestTryParse_DateTime_CompactWithWhitespace_BclFallback() {
        Assert.True( CharSpanParser.TryParse( " 20261112 ".AsSpan(), false, out DateTime date ) );
        Assert.Equal( new DateTime( 2026, 11, 12 ), date.Date );
    }

    /// <summary>
    /// 测试解析 DateTimeOffset/DateOnly - 紧凑数字带空白经 BCL 模式回退命中
    /// </summary>
    [Fact]
    public void TestTryParse_CompactWithWhitespace_BclFallbackForDateTypes() {
        // BCL 模式无偏移占位时按本机时区偏移补全,期望值按本机偏移构造
        DateTimeOffset expected = new( 2026, 11, 12, 0, 0, 0, TimeZoneInfo.Local.GetUtcOffset( new DateTime( 2026, 11, 12 ) ) );

        Assert.True( CharSpanParser.TryParse( " 20261112 ".AsSpan(), false, out DateTimeOffset offset ) );
        Assert.Equal( expected.UtcDateTime, offset.UtcDateTime );

        Assert.True( CharSpanParser.TryParse<DateOnly>( " 20261112 ".AsSpan(), false, out DateOnly date ) );
        Assert.Equal( new DateOnly( 2026, 11, 12 ), date );
    }

    /// <summary>
    /// 测试解析 DateTimeOffset - 斜杠分隔与英文月份文本经 BCL 回退命中,时刻保持不变
    /// </summary>
    [Fact]
    public void TestTryParse_DateTimeOffset_BclFallback() {
        Assert.True( CharSpanParser.TryParse<DateTimeOffset>( "2026/11/12 10:20:30 +08:00".AsSpan(), out DateTimeOffset offset ) );
        Assert.Equal( new DateTime( 2026, 11, 12, 2, 20, 30 ), offset.UtcDateTime );

        Assert.True( CharSpanParser.TryParse<DateTimeOffset>( "November 12, 2026 10:20:30 +08:00".AsSpan(), out DateTimeOffset textOffset ) );
        Assert.Equal( new DateTime( 2026, 11, 12, 2, 20, 30 ), textOffset.UtcDateTime );
    }

    /// <summary>
    /// 测试解析 DateOnly - 英文月份文本经 BCL 回退命中
    /// </summary>
    [Fact]
    public void TestTryParse_DateOnly_TextMonth_BclFallback() {
        Assert.True( CharSpanParser.TryParse<DateOnly>( "November 12, 2026".AsSpan(), out DateOnly date ) );
        Assert.Equal( new DateOnly( 2026, 11, 12 ), date );
    }

    /// <summary>
    /// 测试解析为 object - 特殊形状:超 24 小时时长、带偏移时间、未清洗空白
    /// </summary>
    [Fact]
    public void TestTryParse_Object_SpecialShapes() {
        // 冒号格式走 BCL 回退,BCL 对 "25:00:00" 解析为 25 天
        Assert.True( CharSpanParser.TryParse<object>( "25:00:00".AsSpan(), out object timeSpanValue ) );
        Assert.IsType<TimeSpan>( timeSpanValue );
        Assert.Equal( TimeSpan.FromDays( 25 ), timeSpanValue );

        // object 入口 DateTime 分支优先,带偏移 ISO 文本解析为 DateTime,时刻不变
        Assert.True( CharSpanParser.TryParse<object>( "2026-11-12T10:20:30+08:00".AsSpan(), out object offsetValue ) );
        Assert.IsType<DateTime>( offsetValue );
        Assert.Equal( new DateTime( 2026, 11, 12, 2, 20, 30 ), ( (DateTime)offsetValue ).ToUniversalTime() );

        // 未清洗的纯空白保持字符串
        Assert.True( CharSpanParser.TryParse( "   ".AsSpan(), false, out object whitespace ) );
        Assert.Equal( "   ", whitespace );
    }

    #endregion
}