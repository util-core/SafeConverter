using SafeConverter;
namespace SafeConverter.Tests;

/// <summary>
/// 字符 Span 解析器测试
/// </summary>
public class CharSpanParserTest {
    /// <summary>
    /// 测试解析为 sbyte
    /// </summary>
    [Fact]
    public void TestParse_SByte() {
        // 空白类输入
        ReadOnlySpan<char> input = null;
        Assert.Equal( (sbyte)0, CharSpanParser.Parse<sbyte>( input ) );
        Assert.Equal( (sbyte)0, CharSpanParser.Parse<sbyte>( "" ) );
        Assert.Equal( (sbyte)0, CharSpanParser.Parse<sbyte>( " " ) );
        Assert.Equal( (sbyte)0, CharSpanParser.Parse<sbyte>( "\t" ) );
        Assert.Equal( (sbyte)0, CharSpanParser.Parse<sbyte>( "\n" ) );

        // 非法文本、乱码、不支持十六进制字符串
        Assert.Equal( (sbyte)0, CharSpanParser.Parse<sbyte>( "abc" ) );
        Assert.Equal( (sbyte)0, CharSpanParser.Parse<sbyte>( "12a3" ) );
        Assert.Equal( (sbyte)0, CharSpanParser.Parse<sbyte>( "xx0xFFyy" ) );
        Assert.Equal( (sbyte)16, CharSpanParser.Parse<sbyte>( "0x10" ) );
        Assert.Equal( (sbyte)127, CharSpanParser.Parse<sbyte>( "0X7F" ) );
        Assert.Equal( sbyte.MinValue, CharSpanParser.Parse<sbyte>( "0x80" ) );
        Assert.Equal( (sbyte)0, CharSpanParser.Parse<sbyte>( "0x" ) );
        Assert.Equal( (sbyte)0, CharSpanParser.Parse<sbyte>( "0X" ) );
        Assert.Equal( (sbyte)0, CharSpanParser.Parse<sbyte>( "0xgg" ) );

        // 数值越界
        Assert.Equal( (sbyte)0, CharSpanParser.Parse<sbyte>( "128" ) );
        Assert.Equal( (sbyte)0, CharSpanParser.Parse<sbyte>( "-129" ) );
        Assert.Equal( (sbyte)0, CharSpanParser.Parse<sbyte>( "9999" ) );

        // 带前后空格合法数字
        Assert.Equal( (sbyte)123, CharSpanParser.Parse<sbyte>( " 123 " ) );
        Assert.Equal( (sbyte)12, CharSpanParser.Parse<sbyte>( " 12.3 " ) );
        Assert.Equal( (sbyte)-60, CharSpanParser.Parse<sbyte>( " -60 " ) );

        // 合法十进制极值
        Assert.Equal( (sbyte)0, CharSpanParser.Parse<sbyte>( "0" ) );
        Assert.Equal( (sbyte)123, CharSpanParser.Parse<sbyte>( "123" ) );
        Assert.Equal( sbyte.MaxValue, CharSpanParser.Parse<sbyte>( "127" ) );
        Assert.Equal( sbyte.MinValue, CharSpanParser.Parse<sbyte>( "-128" ) );
        Assert.Equal( (sbyte)-50, CharSpanParser.Parse<sbyte>( "-50" ) );
    }

    /// <summary>
    /// 测试解析为 sbyte?
    /// </summary>
    [Fact]
    public void TestParse_NullableSByte() {
        // 空白类输入
        Assert.Null( CharSpanParser.Parse<sbyte?>( "" ) );
        Assert.Null( CharSpanParser.Parse<sbyte?>( "   " ) );
        Assert.Null( CharSpanParser.Parse<sbyte?>( "\t" ) );
        Assert.Null( CharSpanParser.Parse<sbyte?>( "\n" ) );

        // 非法文本、乱码、不支持十六进制字符串
        Assert.Null( CharSpanParser.Parse<sbyte?>( "abc" ) );
        Assert.Null( CharSpanParser.Parse<sbyte?>( "12a3" ) );
        Assert.Null( CharSpanParser.Parse<sbyte?>( "xx0xFFyy" ) );
        Assert.Equal( (sbyte?)16, CharSpanParser.Parse<sbyte?>( "0x10" ) );
        Assert.Equal( (sbyte?)127, CharSpanParser.Parse<sbyte?>( "0X7F" ) );
        Assert.Equal( (sbyte?)sbyte.MinValue, CharSpanParser.Parse<sbyte?>( "0x80" ) );
        Assert.Null( CharSpanParser.Parse<sbyte?>( "0x" ) );
        Assert.Null( CharSpanParser.Parse<sbyte?>( "0X" ) );
        Assert.Null( CharSpanParser.Parse<sbyte?>( "0xgg" ) );

        // 数值越界
        Assert.Null( CharSpanParser.Parse<sbyte?>( "128" ) );
        Assert.Null( CharSpanParser.Parse<sbyte?>( "-129" ) );
        Assert.Null( CharSpanParser.Parse<sbyte?>( "9999" ) );

        // 带前后空格合法数字
        Assert.Equal( (sbyte?)123, CharSpanParser.Parse<sbyte?>( " 123 " ) );
        Assert.Equal( (sbyte?)12, CharSpanParser.Parse<sbyte?>( " 12.3 " ) );
        Assert.Equal( (sbyte?)-60, CharSpanParser.Parse<sbyte?>( " -60 " ) );

        // 合法十进制极值
        Assert.Equal( (sbyte?)0, CharSpanParser.Parse<sbyte?>( "0" ) );
        Assert.Equal( (sbyte?)123, CharSpanParser.Parse<sbyte?>( "123" ) );
        Assert.Equal( sbyte.MaxValue, CharSpanParser.Parse<sbyte?>( "127" ) );
        Assert.Equal( sbyte.MinValue, CharSpanParser.Parse<sbyte?>( "-128" ) );
        Assert.Equal( (sbyte?)-50, CharSpanParser.Parse<sbyte?>( "-50" ) );
    }

    /// <summary>
    /// 测试解析为 byte
    /// </summary>
    [Fact]
    public void TestParse_Byte() {
        // 空白类输入
        Assert.Equal( (byte)0, CharSpanParser.Parse<byte>( "" ) );
        Assert.Equal( (byte)0, CharSpanParser.Parse<byte>( " " ) );
        Assert.Equal( (byte)0, CharSpanParser.Parse<byte>( "\t" ) );
        Assert.Equal( (byte)0, CharSpanParser.Parse<byte>( "\n" ) );

        // 非法文本、乱码
        Assert.Equal( (byte)0, CharSpanParser.Parse<byte>( "abc" ) );
        Assert.Equal( (byte)0, CharSpanParser.Parse<byte>( "12a3" ) );
        Assert.Equal( (byte)0, CharSpanParser.Parse<byte>( "xx0xFFyy" ) );

        // 数值越界
        Assert.Equal( (byte)0, CharSpanParser.Parse<byte>( "256" ) );
        Assert.Equal( (byte)0, CharSpanParser.Parse<byte>( "-1" ) );
        Assert.Equal( (byte)0, CharSpanParser.Parse<byte>( "9999" ) );
        Assert.Equal( (byte)0, CharSpanParser.Parse<byte>( "0x100" ) );

        // 不完整十六进制
        Assert.Equal( (byte)0, CharSpanParser.Parse<byte>( "0x" ) );
        Assert.Equal( (byte)0, CharSpanParser.Parse<byte>( "0X" ) );
        Assert.Equal( (byte)0, CharSpanParser.Parse<byte>( "0xgg" ) );

        // 带前后空格合法数字
        Assert.Equal( (byte)123, CharSpanParser.Parse<byte>( " 123 " ) );
        Assert.Equal( (byte)16, CharSpanParser.Parse<byte>( " 0x10 " ) );

        // 合法十进制极值
        Assert.Equal( (byte)0, CharSpanParser.Parse<byte>( "0" ) );
        Assert.Equal( (byte)123, CharSpanParser.Parse<byte>( "123" ) );
        Assert.Equal( (byte)12, CharSpanParser.Parse<byte>( "12.3" ) );
        Assert.Equal( (byte)255, CharSpanParser.Parse<byte>( "255" ) );

        // 合法十六进制大小写
        Assert.Equal( (byte)16, CharSpanParser.Parse<byte>( "0x10" ) );
        Assert.Equal( (byte)255, CharSpanParser.Parse<byte>( "0xFF" ) );
        Assert.Equal( (byte)10, CharSpanParser.Parse<byte>( "0xa" ) );
        Assert.Equal( (byte)15, CharSpanParser.Parse<byte>( "0X0F" ) );
        Assert.Equal( (byte)170, CharSpanParser.Parse<byte>( "0XAA" ) );
    }

    /// <summary>
    /// 测试解析为 byte?
    /// </summary>
    [Fact]
    public void TestParse_NullableByte() {
        // 空白类输入
        Assert.Null( CharSpanParser.Parse<byte?>( "" ) );
        Assert.Null( CharSpanParser.Parse<byte?>( "   " ) );
        Assert.Null( CharSpanParser.Parse<byte?>( "\t" ) );
        Assert.Null( CharSpanParser.Parse<byte?>( "\n" ) );

        // 非法文本、乱码
        Assert.Null( CharSpanParser.Parse<byte?>( "abc" ) );
        Assert.Null( CharSpanParser.Parse<byte?>( "12a3" ) );
        Assert.Null( CharSpanParser.Parse<byte?>( "xx0xFFyy" ) );

        // 数值越界
        Assert.Null( CharSpanParser.Parse<byte?>( "256" ) );
        Assert.Null( CharSpanParser.Parse<byte?>( "-1" ) );
        Assert.Null( CharSpanParser.Parse<byte?>( "9999" ) );
        Assert.Null( CharSpanParser.Parse<byte?>( "0x100" ) );

        // 不完整十六进制
        Assert.Null( CharSpanParser.Parse<byte?>( "0x" ) );
        Assert.Null( CharSpanParser.Parse<byte?>( "0X" ) );
        Assert.Null( CharSpanParser.Parse<byte?>( "0xgg" ) );

        // 带前后空格合法数字
        Assert.Equal( (byte?)123, CharSpanParser.Parse<byte?>( " 123 " ) );
        Assert.Equal( (byte?)16, CharSpanParser.Parse<byte?>( " 0x10 " ) );

        // 合法十进制极值
        Assert.Equal( (byte?)0, CharSpanParser.Parse<byte?>( "0" ) );
        Assert.Equal( (byte?)123, CharSpanParser.Parse<byte?>( "123" ) );
        Assert.Equal( (byte?)12, CharSpanParser.Parse<byte?>( "12.3" ) );
        Assert.Equal( (byte?)255, CharSpanParser.Parse<byte?>( "255" ) );

        // 合法十六进制大小写
        Assert.Equal( (byte?)16, CharSpanParser.Parse<byte?>( "0x10" ) );
        Assert.Equal( (byte?)255, CharSpanParser.Parse<byte?>( "0xFF" ) );
        Assert.Equal( (byte?)10, CharSpanParser.Parse<byte?>( "0xa" ) );
        Assert.Equal( (byte?)15, CharSpanParser.Parse<byte?>( "0X0F" ) );
        Assert.Equal( (byte?)170, CharSpanParser.Parse<byte?>( "0XAA" ) );
    }

    /// <summary>
    /// 测试解析为 short
    /// </summary>
    [Fact]
    public void TestParse_Short() {
        // 空白类输入
        Assert.Equal( (short)0, CharSpanParser.Parse<short>( "" ) );
        Assert.Equal( (short)0, CharSpanParser.Parse<short>( " " ) );
        Assert.Equal( (short)0, CharSpanParser.Parse<short>( "\t" ) );
        Assert.Equal( (short)0, CharSpanParser.Parse<short>( "\n" ) );

        // 非法文本、乱码、十六进制全部不支持
        Assert.Equal( (short)0, CharSpanParser.Parse<short>( "abc" ) );
        Assert.Equal( (short)0, CharSpanParser.Parse<short>( "12a3" ) );
        Assert.Equal( (short)0, CharSpanParser.Parse<short>( "xx0xFFyy" ) );
        Assert.Equal( (short)16, CharSpanParser.Parse<short>( "0x10" ) );
        Assert.Equal( (short)32767, CharSpanParser.Parse<short>( "0X7FFF" ) );
        Assert.Equal( short.MinValue, CharSpanParser.Parse<short>( "0x8000" ) );
        Assert.Equal( (short)0, CharSpanParser.Parse<short>( "0x" ) );
        Assert.Equal( (short)0, CharSpanParser.Parse<short>( "0X" ) );
        Assert.Equal( (short)0, CharSpanParser.Parse<short>( "0xgg" ) );

        // 数值越界
        Assert.Equal( (short)0, CharSpanParser.Parse<short>( "32768" ) );
        Assert.Equal( (short)0, CharSpanParser.Parse<short>( "-32769" ) );
        Assert.Equal( (short)0, CharSpanParser.Parse<short>( "999999" ) );

        // 带前后空格合法数字
        Assert.Equal( (short)1234, CharSpanParser.Parse<short>( " 1234 " ) );
        Assert.Equal( (short)123, CharSpanParser.Parse<short>( " 123.4 " ) );
        Assert.Equal( (short)-600, CharSpanParser.Parse<short>( " -600 " ) );

        // 合法十进制极值
        Assert.Equal( (short)0, CharSpanParser.Parse<short>( "0" ) );
        Assert.Equal( (short)1234, CharSpanParser.Parse<short>( "1234" ) );
        Assert.Equal( (short)123, CharSpanParser.Parse<short>( "123.4" ) );
        Assert.Equal( short.MaxValue, CharSpanParser.Parse<short>( "32767" ) );
        Assert.Equal( short.MinValue, CharSpanParser.Parse<short>( "-32768" ) );
        Assert.Equal( (short)-500, CharSpanParser.Parse<short>( "-500" ) );
    }

    /// <summary>
    /// 测试解析为 short?
    /// </summary>
    [Fact]
    public void TestParse_NullableShort() {
        // 空白类输入
        Assert.Null( CharSpanParser.Parse<short?>( "" ) );
        Assert.Null( CharSpanParser.Parse<short?>( "   " ) );
        Assert.Null( CharSpanParser.Parse<short?>( "\t" ) );
        Assert.Null( CharSpanParser.Parse<short?>( "\n" ) );

        // 非法文本、乱码、十六进制全部不支持
        Assert.Null( CharSpanParser.Parse<short?>( "abc" ) );
        Assert.Null( CharSpanParser.Parse<short?>( "12a3" ) );
        Assert.Null( CharSpanParser.Parse<short?>( "xx0xFFyy" ) );
        Assert.Equal( (short?)16, CharSpanParser.Parse<short?>( "0x10" ) );
        Assert.Equal( (short?)32767, CharSpanParser.Parse<short?>( "0X7FFF" ) );
        Assert.Equal( (short?)short.MinValue, CharSpanParser.Parse<short?>( "0x8000" ) );
        Assert.Null( CharSpanParser.Parse<short?>( "0x" ) );
        Assert.Null( CharSpanParser.Parse<short?>( "0X" ) );
        Assert.Null( CharSpanParser.Parse<short?>( "0xgg" ) );

        // 数值越界
        Assert.Null( CharSpanParser.Parse<short?>( "32768" ) );
        Assert.Null( CharSpanParser.Parse<short?>( "-32769" ) );
        Assert.Null( CharSpanParser.Parse<short?>( "999999" ) );

        // 带前后空格合法数字
        Assert.Equal( (short?)1234, CharSpanParser.Parse<short?>( " 1234 " ) );
        Assert.Equal( (short?)123, CharSpanParser.Parse<short?>( " 123.4 " ) );
        Assert.Equal( (short?)-600, CharSpanParser.Parse<short?>( " -600 " ) );

        // 合法十进制极值
        Assert.Equal( (short?)0, CharSpanParser.Parse<short?>( "0" ) );
        Assert.Equal( (short?)1234, CharSpanParser.Parse<short?>( "1234" ) );
        Assert.Equal( short.MaxValue, CharSpanParser.Parse<short?>( "32767" ) );
        Assert.Equal( short.MinValue, CharSpanParser.Parse<short?>( "-32768" ) );
        Assert.Equal( (short?)-500, CharSpanParser.Parse<short?>( "-500" ) );
    }

    /// <summary>
    /// 测试解析为 ushort
    /// </summary>
    [Fact]
    public void TestParse_UShort() {
        // 空白类输入
        Assert.Equal( (ushort)0, CharSpanParser.Parse<ushort>( "" ) );
        Assert.Equal( (ushort)0, CharSpanParser.Parse<ushort>( " " ) );
        Assert.Equal( (ushort)0, CharSpanParser.Parse<ushort>( "\t" ) );
        Assert.Equal( (ushort)0, CharSpanParser.Parse<ushort>( "\n" ) );

        // 非法文本、乱码
        Assert.Equal( (ushort)0, CharSpanParser.Parse<ushort>( "abc" ) );
        Assert.Equal( (ushort)0, CharSpanParser.Parse<ushort>( "12a3" ) );
        Assert.Equal( (ushort)0, CharSpanParser.Parse<ushort>( "xx0xFFyy" ) );

        // 数值越界
        Assert.Equal( (ushort)0, CharSpanParser.Parse<ushort>( "65536" ) );
        Assert.Equal( (ushort)0, CharSpanParser.Parse<ushort>( "-1" ) );
        Assert.Equal( (ushort)0, CharSpanParser.Parse<ushort>( "999999" ) );
        Assert.Equal( (ushort)0, CharSpanParser.Parse<ushort>( "0x10000" ) );

        // 不完整/非法十六进制
        Assert.Equal( (ushort)0, CharSpanParser.Parse<ushort>( "0x" ) );
        Assert.Equal( (ushort)0, CharSpanParser.Parse<ushort>( "0X" ) );
        Assert.Equal( (ushort)0, CharSpanParser.Parse<ushort>( "0xgg" ) );

        // 带前后空格合法数字
        Assert.Equal( (ushort)1234, CharSpanParser.Parse<ushort>( " 1234 " ) );
        Assert.Equal( (ushort)16, CharSpanParser.Parse<ushort>( " 0x10 " ) );

        // 合法十进制极值
        Assert.Equal( (ushort)0, CharSpanParser.Parse<ushort>( "0" ) );
        Assert.Equal( (ushort)1234, CharSpanParser.Parse<ushort>( "1234" ) );
        Assert.Equal( (ushort)123, CharSpanParser.Parse<ushort>( "123.4" ) );
        Assert.Equal( ushort.MaxValue, CharSpanParser.Parse<ushort>( "65535" ) );

        // 合法十六进制大小写
        Assert.Equal( (ushort)16, CharSpanParser.Parse<ushort>( "0x10" ) );
        Assert.Equal( (ushort)65535, CharSpanParser.Parse<ushort>( "0xFFFF" ) );
        Assert.Equal( (ushort)10, CharSpanParser.Parse<ushort>( "0xa" ) );
        Assert.Equal( (ushort)15, CharSpanParser.Parse<ushort>( "0X0F" ) );
        Assert.Equal( (ushort)43690, CharSpanParser.Parse<ushort>( "0XAAAA" ) );
    }

    /// <summary>
    /// 测试解析为 ushort?
    /// </summary>
    [Fact]
    public void TestParse_NullableUShort() {
        // 空白类输入
        Assert.Null( CharSpanParser.Parse<ushort?>( "" ) );
        Assert.Null( CharSpanParser.Parse<ushort?>( "   " ) );
        Assert.Null( CharSpanParser.Parse<ushort?>( "\t" ) );
        Assert.Null( CharSpanParser.Parse<ushort?>( "\n" ) );

        // 非法文本、乱码
        Assert.Null( CharSpanParser.Parse<ushort?>( "abc" ) );
        Assert.Null( CharSpanParser.Parse<ushort?>( "12a3" ) );
        Assert.Null( CharSpanParser.Parse<ushort?>( "xx0xFFyy" ) );

        // 数值越界
        Assert.Null( CharSpanParser.Parse<ushort?>( "65536" ) );
        Assert.Null( CharSpanParser.Parse<ushort?>( "-1" ) );
        Assert.Null( CharSpanParser.Parse<ushort?>( "999999" ) );
        Assert.Null( CharSpanParser.Parse<ushort?>( "0x10000" ) );

        // 不完整/非法十六进制
        Assert.Null( CharSpanParser.Parse<ushort?>( "0x" ) );
        Assert.Null( CharSpanParser.Parse<ushort?>( "0X" ) );
        Assert.Null( CharSpanParser.Parse<ushort?>( "0xgg" ) );

        // 带前后空格合法数字
        Assert.Equal( (ushort?)1234, CharSpanParser.Parse<ushort?>( " 1234 " ) );
        Assert.Equal( (ushort?)16, CharSpanParser.Parse<ushort?>( " 0x10 " ) );

        // 合法十进制极值
        Assert.Equal( (ushort?)0, CharSpanParser.Parse<ushort?>( "0" ) );
        Assert.Equal( (ushort?)1234, CharSpanParser.Parse<ushort?>( "1234" ) );
        Assert.Equal( (ushort?)123, CharSpanParser.Parse<ushort?>( "123.4" ) );
        Assert.Equal( (ushort?)ushort.MaxValue, CharSpanParser.Parse<ushort?>( "65535" ) );

        // 合法十六进制大小写
        Assert.Equal( (ushort?)16, CharSpanParser.Parse<ushort?>( "0x10" ) );
        Assert.Equal( (ushort?)65535, CharSpanParser.Parse<ushort?>( "0xFFFF" ) );
        Assert.Equal( (ushort?)10, CharSpanParser.Parse<ushort?>( "0xa" ) );
        Assert.Equal( (ushort?)15, CharSpanParser.Parse<ushort?>( "0X0F" ) );
        Assert.Equal( (ushort?)43690, CharSpanParser.Parse<ushort?>( "0XAAAA" ) );
    }

    /// <summary>
    /// 测试解析为 int
    /// </summary>
    [Fact]
    public void TestParse_Int() {
        // 空白类输入
        Assert.Equal( 0, CharSpanParser.Parse<int>( "" ) );
        Assert.Equal( 0, CharSpanParser.Parse<int>( " " ) );
        Assert.Equal( 0, CharSpanParser.Parse<int>( "\t" ) );
        Assert.Equal( 0, CharSpanParser.Parse<int>( "\n" ) );

        // 非法文本、乱码
        Assert.Equal( 0, CharSpanParser.Parse<int>( "abc" ) );
        Assert.Equal( 0, CharSpanParser.Parse<int>( "12a3" ) );
        Assert.Equal( 0, CharSpanParser.Parse<int>( "xx0xFFyy" ) );

        // 数值越界
        Assert.Equal( 0, CharSpanParser.Parse<int>( "2147483648" ) );
        Assert.Equal( 0, CharSpanParser.Parse<int>( "-2147483649" ) );
        Assert.Equal( 0, CharSpanParser.Parse<int>( "0x800000000" ) );

        // 不完整十六进制
        Assert.Equal( 0, CharSpanParser.Parse<int>( "0x" ) );
        Assert.Equal( 0, CharSpanParser.Parse<int>( "0X" ) );
        Assert.Equal( 0, CharSpanParser.Parse<int>( "0xgg" ) );

        // 带前后空格合法数字
        Assert.Equal( 123, CharSpanParser.Parse<int>( " 123 " ) );
        Assert.Equal( 16, CharSpanParser.Parse<int>( " 0x10 " ) );
        Assert.Equal( -50, CharSpanParser.Parse<int>( " -50 " ) );

        // 合法十进制极值
        Assert.Equal( 0, CharSpanParser.Parse<int>( "0" ) );
        Assert.Equal( 123, CharSpanParser.Parse<int>( "123" ) );
        Assert.Equal( 12, CharSpanParser.Parse<int>( "12.3" ) );
        Assert.Equal( 2147483647, CharSpanParser.Parse<int>( "2147483647" ) );
        Assert.Equal( -2147483648, CharSpanParser.Parse<int>( "-2147483648" ) );
        Assert.Equal( -100, CharSpanParser.Parse<int>( "-100" ) );

        // 合法十六进制大小写
        Assert.Equal( 16, CharSpanParser.Parse<int>( "0x10" ) );
        Assert.Equal( 255, CharSpanParser.Parse<int>( "0xFF" ) );
        Assert.Equal( 10, CharSpanParser.Parse<int>( "0xa" ) );
        Assert.Equal( 15, CharSpanParser.Parse<int>( "0X0F" ) );
        Assert.Equal( 170, CharSpanParser.Parse<int>( "0XAA" ) );
        Assert.Equal( int.MaxValue, CharSpanParser.Parse<int>( "0x7FFFFFFF" ) );
    }

    /// <summary>
    /// 测试解析为 int?
    /// </summary>
    [Fact]
    public void TestParse_NullableInt() {
        // 空白类输入
        Assert.Null( CharSpanParser.Parse<int?>( "" ) );
        Assert.Null( CharSpanParser.Parse<int?>( "   " ) );
        Assert.Null( CharSpanParser.Parse<int?>( "\t" ) );
        Assert.Null( CharSpanParser.Parse<int?>( "\n" ) );

        // 非法文本、乱码
        Assert.Null( CharSpanParser.Parse<int?>( "abc" ) );
        Assert.Null( CharSpanParser.Parse<int?>( "12a3" ) );
        Assert.Null( CharSpanParser.Parse<int?>( "xx0xFFyy" ) );

        // 数值越界
        Assert.Null( CharSpanParser.Parse<int?>( "2147483648" ) );
        Assert.Null( CharSpanParser.Parse<int?>( "-2147483649" ) );
        Assert.Null( CharSpanParser.Parse<int?>( "0x800000000" ) );

        // 不完整十六进制
        Assert.Null( CharSpanParser.Parse<int?>( "0x" ) );
        Assert.Null( CharSpanParser.Parse<int?>( "0X" ) );
        Assert.Null( CharSpanParser.Parse<int?>( "0xgg" ) );

        // 带前后空格合法数字
        Assert.Equal( 123, CharSpanParser.Parse<int?>( " 123 " ) );
        Assert.Equal( 16, CharSpanParser.Parse<int?>( " 0x10 " ) );
        Assert.Equal( -50, CharSpanParser.Parse<int?>( " -50 " ) );

        // 合法十进制极值
        Assert.Equal( 0, CharSpanParser.Parse<int?>( "0" ) );
        Assert.Equal( 123, CharSpanParser.Parse<int?>( "123" ) );
        Assert.Equal( 12, CharSpanParser.Parse<int?>( "12.3" ) );
        Assert.Equal( 2147483647, CharSpanParser.Parse<int?>( "2147483647" ) );
        Assert.Equal( -2147483648, CharSpanParser.Parse<int?>( "-2147483648" ) );
        Assert.Equal( -100, CharSpanParser.Parse<int?>( "-100" ) );

        // 合法十六进制大小写
        Assert.Equal( 16, CharSpanParser.Parse<int?>( "0x10" ) );
        Assert.Equal( 255, CharSpanParser.Parse<int?>( "0xFF" ) );
        Assert.Equal( 10, CharSpanParser.Parse<int?>( "0xa" ) );
        Assert.Equal( 15, CharSpanParser.Parse<int?>( "0X0F" ) );
        Assert.Equal( 170, CharSpanParser.Parse<int?>( "0XAA" ) );
        Assert.Equal( int.MaxValue, CharSpanParser.Parse<int?>( "0x7FFFFFFF" ) );
    }

    /// <summary>
    /// 测试解析为 uint
    /// </summary>
    [Fact]
    public void TestParse_UInt() {
        // 空白类输入
        Assert.Equal( (uint)0, CharSpanParser.Parse<uint>( "" ) );
        Assert.Equal( (uint)0, CharSpanParser.Parse<uint>( " " ) );
        Assert.Equal( (uint)0, CharSpanParser.Parse<uint>( "\t" ) );
        Assert.Equal( (uint)0, CharSpanParser.Parse<uint>( "\n" ) );

        // 非法文本、乱码
        Assert.Equal( (uint)0, CharSpanParser.Parse<uint>( "abc" ) );
        Assert.Equal( (uint)0, CharSpanParser.Parse<uint>( "12a3" ) );
        Assert.Equal( (uint)0, CharSpanParser.Parse<uint>( "xx0xFFyy" ) );

        // 数值越界
        Assert.Equal( (uint)0, CharSpanParser.Parse<uint>( "4294967296" ) );
        Assert.Equal( (uint)0, CharSpanParser.Parse<uint>( "-1" ) );
        Assert.Equal( (uint)0, CharSpanParser.Parse<uint>( "9999999999" ) );
        Assert.Equal( (uint)0, CharSpanParser.Parse<uint>( "0x100000000" ) );

        // 不完整十六进制、非法十六进制字符
        Assert.Equal( (uint)0, CharSpanParser.Parse<uint>( "0x" ) );
        Assert.Equal( (uint)0, CharSpanParser.Parse<uint>( "0X" ) );
        Assert.Equal( (uint)0, CharSpanParser.Parse<uint>( "0xgg" ) );

        // 带前后空格合法数字
        Assert.Equal( (uint)12345, CharSpanParser.Parse<uint>( " 12345 " ) );
        Assert.Equal( (uint)123, CharSpanParser.Parse<uint>( " 123.45 " ) );
        Assert.Equal( (uint)16, CharSpanParser.Parse<uint>( " 0x10 " ) );

        // 合法十进制极值
        Assert.Equal( (uint)0, CharSpanParser.Parse<uint>( "0" ) );
        Assert.Equal( (uint)12345, CharSpanParser.Parse<uint>( "12345" ) );
        Assert.Equal( uint.MaxValue, CharSpanParser.Parse<uint>( "4294967295" ) );

        // 合法十六进制大小写
        Assert.Equal( (uint)16, CharSpanParser.Parse<uint>( "0x10" ) );
        Assert.Equal( uint.MaxValue, CharSpanParser.Parse<uint>( "0xFFFFFFFF" ) );
        Assert.Equal( (uint)10, CharSpanParser.Parse<uint>( "0xa" ) );
        Assert.Equal( (uint)15, CharSpanParser.Parse<uint>( "0X0F" ) );
        Assert.Equal( (uint)43690, CharSpanParser.Parse<uint>( "0XAAAA" ) );
    }

    /// <summary>
    /// 测试解析为 uint?
    /// </summary>
    [Fact]
    public void TestParse_NullableUInt() {
        // 空白类输入
        Assert.Null( CharSpanParser.Parse<uint?>( "" ) );
        Assert.Null( CharSpanParser.Parse<uint?>( "   " ) );
        Assert.Null( CharSpanParser.Parse<uint?>( "\t" ) );
        Assert.Null( CharSpanParser.Parse<uint?>( "\n" ) );

        // 非法文本、乱码
        Assert.Null( CharSpanParser.Parse<uint?>( "abc" ) );
        Assert.Null( CharSpanParser.Parse<uint?>( "12a3" ) );
        Assert.Null( CharSpanParser.Parse<uint?>( "xx0xFFyy" ) );

        // 数值越界
        Assert.Null( CharSpanParser.Parse<uint?>( "4294967296" ) );
        Assert.Null( CharSpanParser.Parse<uint?>( "-1" ) );
        Assert.Null( CharSpanParser.Parse<uint?>( "9999999999" ) );
        Assert.Null( CharSpanParser.Parse<uint?>( "0x100000000" ) );

        // 不完整十六进制、非法十六进制字符
        Assert.Null( CharSpanParser.Parse<uint?>( "0x" ) );
        Assert.Null( CharSpanParser.Parse<uint?>( "0X" ) );
        Assert.Null( CharSpanParser.Parse<uint?>( "0xgg" ) );

        // 带前后空格合法数字
        Assert.Equal( (uint?)12345, CharSpanParser.Parse<uint?>( " 12345 " ) );
        Assert.Equal( (uint?)16, CharSpanParser.Parse<uint?>( " 0x10 " ) );

        // 合法十进制极值
        Assert.Equal( (uint?)0, CharSpanParser.Parse<uint?>( "0" ) );
        Assert.Equal( (uint?)12345, CharSpanParser.Parse<uint?>( "12345" ) );
        Assert.Equal( (uint?)123, CharSpanParser.Parse<uint?>( "123.45" ) );
        Assert.Equal( uint.MaxValue, CharSpanParser.Parse<uint?>( "4294967295" ) );

        // 合法十六进制大小写
        Assert.Equal( (uint?)16, CharSpanParser.Parse<uint?>( "0x10" ) );
        Assert.Equal( uint.MaxValue, CharSpanParser.Parse<uint?>( "0xFFFFFFFF" ) );
        Assert.Equal( (uint?)10, CharSpanParser.Parse<uint?>( "0xa" ) );
        Assert.Equal( (uint?)15, CharSpanParser.Parse<uint?>( "0X0F" ) );
        Assert.Equal( (uint?)43690, CharSpanParser.Parse<uint?>( "0XAAAA" ) );
    }

    /// <summary>
    /// 测试解析为 long
    /// </summary>
    [Fact]
    public void TestParse_Long() {
        // 空白类输入
        Assert.Equal( 0L, CharSpanParser.Parse<long>( "" ) );
        Assert.Equal( 0L, CharSpanParser.Parse<long>( " " ) );
        Assert.Equal( 0L, CharSpanParser.Parse<long>( "\t" ) );
        Assert.Equal( 0L, CharSpanParser.Parse<long>( "\n" ) );

        // 非法文本、乱码
        Assert.Equal( 0L, CharSpanParser.Parse<long>( "abc" ) );
        Assert.Equal( 0L, CharSpanParser.Parse<long>( "12a3" ) );
        Assert.Equal( 0L, CharSpanParser.Parse<long>( "xx0xFFyy" ) );

        // 数值越界
        Assert.Equal( 0L, CharSpanParser.Parse<long>( "9223372036854775808" ) );
        Assert.Equal( 0L, CharSpanParser.Parse<long>( "-9223372036854775809" ) );
        Assert.Equal( 0L, CharSpanParser.Parse<long>( "0x80000000000000000" ) );

        // 不完整十六进制
        Assert.Equal( 0L, CharSpanParser.Parse<long>( "0x" ) );
        Assert.Equal( 0L, CharSpanParser.Parse<long>( "0X" ) );
        Assert.Equal( 0L, CharSpanParser.Parse<long>( "0xgg" ) );

        // 带前后空格合法数字
        Assert.Equal( 123L, CharSpanParser.Parse<long>( " 123 " ) );
        Assert.Equal( 16L, CharSpanParser.Parse<long>( " 0x10 " ) );
        Assert.Equal( -50L, CharSpanParser.Parse<long>( " -50 " ) );

        // 合法十进制极值
        Assert.Equal( 0L, CharSpanParser.Parse<long>( "0" ) );
        Assert.Equal( 123L, CharSpanParser.Parse<long>( "123" ) );
        Assert.Equal( 12L, CharSpanParser.Parse<long>( "12.3" ) );
        Assert.Equal( long.MaxValue, CharSpanParser.Parse<long>( "9223372036854775807" ) );
        Assert.Equal( long.MinValue, CharSpanParser.Parse<long>( "-9223372036854775808" ) );
        Assert.Equal( -100000L, CharSpanParser.Parse<long>( "-100000" ) );

        // 合法十六进制大小写
        Assert.Equal( 16L, CharSpanParser.Parse<long>( "0x10" ) );
        Assert.Equal( 255L, CharSpanParser.Parse<long>( "0xFF" ) );
        Assert.Equal( 10L, CharSpanParser.Parse<long>( "0xa" ) );
        Assert.Equal( 15L, CharSpanParser.Parse<long>( "0X0F" ) );
        Assert.Equal( 170L, CharSpanParser.Parse<long>( "0XAA" ) );
        Assert.Equal( long.MaxValue, CharSpanParser.Parse<long>( "0x7FFFFFFFFFFFFFFF" ) );
    }

    /// <summary>
    /// 测试解析为 long?
    /// </summary>
    [Fact]
    public void TestParse_NullableLong() {
        // 空白类输入
        Assert.Null( CharSpanParser.Parse<long?>( "" ) );
        Assert.Null( CharSpanParser.Parse<long?>( "   " ) );
        Assert.Null( CharSpanParser.Parse<long?>( "\t" ) );
        Assert.Null( CharSpanParser.Parse<long?>( "\n" ) );

        // 非法文本、乱码
        Assert.Null( CharSpanParser.Parse<long?>( "abc" ) );
        Assert.Null( CharSpanParser.Parse<long?>( "12a3" ) );
        Assert.Null( CharSpanParser.Parse<long?>( "xx0xFFyy" ) );

        // 数值越界
        Assert.Null( CharSpanParser.Parse<long?>( "9223372036854775808" ) );
        Assert.Null( CharSpanParser.Parse<long?>( "-9223372036854775809" ) );
        Assert.Null( CharSpanParser.Parse<long?>( "0x80000000000000000" ) );

        // 不完整十六进制
        Assert.Null( CharSpanParser.Parse<long?>( "0x" ) );
        Assert.Null( CharSpanParser.Parse<long?>( "0X" ) );
        Assert.Null( CharSpanParser.Parse<long?>( "0xgg" ) );

        // 带前后空格合法数字
        Assert.Equal( 123L, CharSpanParser.Parse<long?>( " 123 " ) );
        Assert.Equal( 16L, CharSpanParser.Parse<long?>( " 0x10 " ) );
        Assert.Equal( -50L, CharSpanParser.Parse<long?>( " -50 " ) );

        // 合法十进制极值
        Assert.Equal( 0L, CharSpanParser.Parse<long?>( "0" ) );
        Assert.Equal( 123L, CharSpanParser.Parse<long?>( "123" ) );
        Assert.Equal( 12L, CharSpanParser.Parse<long?>( "12.3" ) );
        Assert.Equal( long.MaxValue, CharSpanParser.Parse<long?>( "9223372036854775807" ) );
        Assert.Equal( long.MinValue, CharSpanParser.Parse<long?>( "-9223372036854775808" ) );
        Assert.Equal( -100000L, CharSpanParser.Parse<long?>( "-100000" ) );

        // 合法十六进制大小写
        Assert.Equal( 16L, CharSpanParser.Parse<long?>( "0x10" ) );
        Assert.Equal( 255L, CharSpanParser.Parse<long?>( "0xFF" ) );
        Assert.Equal( 10L, CharSpanParser.Parse<long?>( "0xa" ) );
        Assert.Equal( 15L, CharSpanParser.Parse<long?>( "0X0F" ) );
        Assert.Equal( 170L, CharSpanParser.Parse<long?>( "0XAA" ) );
        Assert.Equal( long.MaxValue, CharSpanParser.Parse<long?>( "0x7FFFFFFFFFFFFFFF" ) );
    }

    /// <summary>
    /// 测试解析为 ulong
    /// </summary>
    [Fact]
    public void TestParse_ULong() {
        // 空白类输入
        Assert.Equal( (ulong)0, CharSpanParser.Parse<ulong>( "" ) );
        Assert.Equal( (ulong)0, CharSpanParser.Parse<ulong>( " " ) );
        Assert.Equal( (ulong)0, CharSpanParser.Parse<ulong>( "\t" ) );
        Assert.Equal( (ulong)0, CharSpanParser.Parse<ulong>( "\n" ) );

        // 非法文本、乱码
        Assert.Equal( (ulong)0, CharSpanParser.Parse<ulong>( "abc" ) );
        Assert.Equal( (ulong)0, CharSpanParser.Parse<ulong>( "12a3" ) );
        Assert.Equal( (ulong)0, CharSpanParser.Parse<ulong>( "xx0xFFyy" ) );

        // 数值越界
        Assert.Equal( (ulong)0, CharSpanParser.Parse<ulong>( "18446744073709551616" ) );
        Assert.Equal( (ulong)0, CharSpanParser.Parse<ulong>( "-1" ) );
        Assert.Equal( (ulong)0, CharSpanParser.Parse<ulong>( "0x10000000000000000" ) );

        // 不完整十六进制、非法十六进制字符
        Assert.Equal( (ulong)0, CharSpanParser.Parse<ulong>( "0x" ) );
        Assert.Equal( (ulong)0, CharSpanParser.Parse<ulong>( "0X" ) );
        Assert.Equal( (ulong)0, CharSpanParser.Parse<ulong>( "0xgg" ) );

        // 带前后空格合法数字
        Assert.Equal( (ulong)123456, CharSpanParser.Parse<ulong>( " 123456 " ) );
        Assert.Equal( (ulong)16, CharSpanParser.Parse<ulong>( " 0x10 " ) );

        // 合法十进制极值
        Assert.Equal( (ulong)0, CharSpanParser.Parse<ulong>( "0" ) );
        Assert.Equal( (ulong)123456, CharSpanParser.Parse<ulong>( "123456" ) );
        Assert.Equal( (ulong)1234, CharSpanParser.Parse<ulong>( "1234.56" ) );
        Assert.Equal( ulong.MaxValue, CharSpanParser.Parse<ulong>( "18446744073709551615" ) );

        // 合法十六进制大小写
        Assert.Equal( (ulong)16, CharSpanParser.Parse<ulong>( "0x10" ) );
        Assert.Equal( ulong.MaxValue, CharSpanParser.Parse<ulong>( "0xFFFFFFFFFFFFFFFF" ) );
        Assert.Equal( (ulong)10, CharSpanParser.Parse<ulong>( "0xa" ) );
        Assert.Equal( (ulong)15, CharSpanParser.Parse<ulong>( "0X0F" ) );
        Assert.Equal( (ulong)43690, CharSpanParser.Parse<ulong>( "0XAAAA" ) );
    }

    /// <summary>
    /// 测试解析为 ulong?
    /// </summary>
    [Fact]
    public void TestParse_NullableULong() {
        // 空白类输入
        Assert.Null( CharSpanParser.Parse<ulong?>( "" ) );
        Assert.Null( CharSpanParser.Parse<ulong?>( "   " ) );
        Assert.Null( CharSpanParser.Parse<ulong?>( "\t" ) );
        Assert.Null( CharSpanParser.Parse<ulong?>( "\n" ) );

        // 非法文本、乱码
        Assert.Null( CharSpanParser.Parse<ulong?>( "abc" ) );
        Assert.Null( CharSpanParser.Parse<ulong?>( "12a3" ) );
        Assert.Null( CharSpanParser.Parse<ulong?>( "xx0xFFyy" ) );

        // 数值越界
        Assert.Null( CharSpanParser.Parse<ulong?>( "18446744073709551616" ) );
        Assert.Null( CharSpanParser.Parse<ulong?>( "-1" ) );
        Assert.Null( CharSpanParser.Parse<ulong?>( "0x10000000000000000" ) );

        // 不完整十六进制、非法十六进制字符
        Assert.Null( CharSpanParser.Parse<ulong?>( "0x" ) );
        Assert.Null( CharSpanParser.Parse<ulong?>( "0X" ) );
        Assert.Null( CharSpanParser.Parse<ulong?>( "0xgg" ) );

        // 带前后空格合法数字
        Assert.Equal( (ulong?)123456, CharSpanParser.Parse<ulong?>( " 123456 " ) );
        Assert.Equal( (ulong?)16, CharSpanParser.Parse<ulong?>( " 0x10 " ) );

        // 合法十进制极值
        Assert.Equal( (ulong?)0, CharSpanParser.Parse<ulong?>( "0" ) );
        Assert.Equal( (ulong?)123456, CharSpanParser.Parse<ulong?>( "123456" ) );
        Assert.Equal( (ulong?)1234, CharSpanParser.Parse<ulong?>( "1234.56" ) );
        Assert.Equal( ulong.MaxValue, CharSpanParser.Parse<ulong?>( "18446744073709551615" ) );

        // 合法十六进制大小写
        Assert.Equal( (ulong?)16, CharSpanParser.Parse<ulong?>( "0x10" ) );
        Assert.Equal( ulong.MaxValue, CharSpanParser.Parse<ulong?>( "0xFFFFFFFFFFFFFFFF" ) );
        Assert.Equal( (ulong?)10, CharSpanParser.Parse<ulong?>( "0xa" ) );
        Assert.Equal( (ulong?)15, CharSpanParser.Parse<ulong?>( "0X0F" ) );
        Assert.Equal( (ulong?)43690, CharSpanParser.Parse<ulong?>( "0XAAAA" ) );
    }

    /// <summary>
    /// 测试解析为 float
    /// </summary>
    [Fact]
    public void TestParse_Float() {
        // 空白类输入
        Assert.Equal( 0f, CharSpanParser.Parse<float>( "" ) );
        Assert.Equal( 0f, CharSpanParser.Parse<float>( " " ) );
        Assert.Equal( 0f, CharSpanParser.Parse<float>( "\t" ) );
        Assert.Equal( 0f, CharSpanParser.Parse<float>( "\n" ) );

        // 非法文本、乱码
        Assert.Equal( 0f, CharSpanParser.Parse<float>( "abc" ) );
        Assert.Equal( 0f, CharSpanParser.Parse<float>( "12a3.45" ) );
        Assert.Equal( 0f, CharSpanParser.Parse<float>( "xx12.34yy" ) );
        Assert.Equal( 0f, CharSpanParser.Parse<float>( "0xFF" ) );
        Assert.Equal( 0f, CharSpanParser.Parse<float>( "0x10" ) );

        // 残缺数字、非法格式
        Assert.Equal( 0f, CharSpanParser.Parse<float>( "." ) );
        Assert.Equal( 0f, CharSpanParser.Parse<float>( "-.5x" ) );
        Assert.Equal( 0f, CharSpanParser.Parse<float>( "5.6.7" ) );

        // 带前后空格合法数字
        Assert.Equal( 123.45f, CharSpanParser.Parse<float>( " 123.45 " ) );
        Assert.Equal( -0.6f, CharSpanParser.Parse<float>( " -0.6 " ) );

        // 合法浮点数值
        Assert.Equal( 0f, CharSpanParser.Parse<float>( "0" ) );
        Assert.Equal( 0.0f, CharSpanParser.Parse<float>( "0.0" ) );
        Assert.Equal( 123.456f, CharSpanParser.Parse<float>( "123.456" ) );
        Assert.Equal( -99.99f, CharSpanParser.Parse<float>( "-99.99" ) );
        Assert.Equal( float.MaxValue, CharSpanParser.Parse<float>( "3.4028235E+38" ) );
        Assert.Equal( float.MinValue, CharSpanParser.Parse<float>( "-3.4028235E+38" ) );
        Assert.Equal( 0.0001f, CharSpanParser.Parse<float>( "0.0001" ) );
    }

    /// <summary>
    /// 测试解析为 float?
    /// </summary>
    [Fact]
    public void TestParse_NullableFloat() {
        // 空白类输入
        Assert.Null( CharSpanParser.Parse<float?>( "" ) );
        Assert.Null( CharSpanParser.Parse<float?>( "   " ) );
        Assert.Null( CharSpanParser.Parse<float?>( "\t" ) );
        Assert.Null( CharSpanParser.Parse<float?>( "\n" ) );

        // 非法文本、乱码
        Assert.Null( CharSpanParser.Parse<float?>( "abc" ) );
        Assert.Null( CharSpanParser.Parse<float?>( "12a3.45" ) );
        Assert.Null( CharSpanParser.Parse<float?>( "xx12.34yy" ) );

        // 残缺数字、非法格式
        Assert.Null( CharSpanParser.Parse<float?>( "." ) );
        Assert.Null( CharSpanParser.Parse<float?>( "-.5x" ) );
        Assert.Null( CharSpanParser.Parse<float?>( "5.6.7" ) );

        // 带前后空格合法数字
        Assert.Equal( 123.45f, CharSpanParser.Parse<float?>( " 123.45 " ) );
        Assert.Equal( -0.6f, CharSpanParser.Parse<float?>( " -0.6 " ) );

        // 合法浮点数值
        Assert.Equal( 0f, CharSpanParser.Parse<float?>( "0" ) );
        Assert.Equal( 0.0f, CharSpanParser.Parse<float?>( "0.0" ) );
        Assert.Equal( 123.456f, CharSpanParser.Parse<float?>( "123.456" ) );
        Assert.Equal( -99.99f, CharSpanParser.Parse<float?>( "-99.99" ) );
        Assert.Equal( float.MaxValue, CharSpanParser.Parse<float?>( "3.4028235E+38" ) );
        Assert.Equal( float.MinValue, CharSpanParser.Parse<float?>( "-3.4028235E+38" ) );
        Assert.Equal( 0.0001f, CharSpanParser.Parse<float?>( "0.0001" ) );
    }

    /// <summary>
    /// 测试解析为 double
    /// </summary>
    [Fact]
    public void TestParse_Double() {
        // 空白类输入
        Assert.Equal( 0d, CharSpanParser.Parse<double>( "" ) );
        Assert.Equal( 0d, CharSpanParser.Parse<double>( " " ) );
        Assert.Equal( 0d, CharSpanParser.Parse<double>( "\t" ) );
        Assert.Equal( 0d, CharSpanParser.Parse<double>( "\n" ) );

        // 非法文本、乱码
        Assert.Equal( 0d, CharSpanParser.Parse<double>( "abc" ) );
        Assert.Equal( 0d, CharSpanParser.Parse<double>( "12a3.45" ) );
        Assert.Equal( 0d, CharSpanParser.Parse<double>( "xx12.34yy" ) );
        Assert.Equal( 0d, CharSpanParser.Parse<double>( "0x10" ) );

        // 残缺非法浮点格式
        Assert.Equal( 0d, CharSpanParser.Parse<double>( "." ) );
        Assert.Equal( 0d, CharSpanParser.Parse<double>( "-.5x" ) );
        Assert.Equal( 0d, CharSpanParser.Parse<double>( "5.6.7" ) );

        // 带前后空格合法数字
        Assert.Equal( 123.45d, CharSpanParser.Parse<double>( " 123.45 " ) );
        Assert.Equal( -0.6d, CharSpanParser.Parse<double>( " -0.6 " ) );

        // 合法浮点数值、极值
        Assert.Equal( 0d, CharSpanParser.Parse<double>( "0" ) );
        Assert.Equal( 0.0d, CharSpanParser.Parse<double>( "0.0" ) );
        Assert.Equal( 123.456789d, CharSpanParser.Parse<double>( "123.456789" ) );
        Assert.Equal( -999.999d, CharSpanParser.Parse<double>( "-999.999" ) );
        Assert.Equal( double.MaxValue, CharSpanParser.Parse<double>( "1.7976931348623157E+308" ) );
        Assert.Equal( double.MinValue, CharSpanParser.Parse<double>( "-1.7976931348623157E+308" ) );
        Assert.Equal( 0.0000001d, CharSpanParser.Parse<double>( "0.0000001" ) );
        Assert.Equal( 1.23E5d, CharSpanParser.Parse<double>( "1.23E5" ) );
        Assert.Equal( -4.56E-3d, CharSpanParser.Parse<double>( "-4.56E-3" ) );
    }

    /// <summary>
    /// 测试解析为 double?
    /// </summary>
    [Fact]
    public void TestParse_NullableDouble() {
        // 空白类输入
        Assert.Null( CharSpanParser.Parse<double?>( "" ) );
        Assert.Null( CharSpanParser.Parse<double?>( "   " ) );
        Assert.Null( CharSpanParser.Parse<double?>( "\t" ) );
        Assert.Null( CharSpanParser.Parse<double?>( "\n" ) );

        // 非法文本、乱码
        Assert.Null( CharSpanParser.Parse<double?>( "abc" ) );
        Assert.Null( CharSpanParser.Parse<double?>( "12a3.45" ) );
        Assert.Null( CharSpanParser.Parse<double?>( "xx12.34yy" ) );

        // 残缺非法浮点格式
        Assert.Null( CharSpanParser.Parse<double?>( "." ) );
        Assert.Null( CharSpanParser.Parse<double?>( "-.5x" ) );
        Assert.Null( CharSpanParser.Parse<double?>( "5.6.7" ) );

        // 带前后空格合法数字
        Assert.Equal( 123.45d, CharSpanParser.Parse<double?>( " 123.45 " ) );
        Assert.Equal( -0.6d, CharSpanParser.Parse<double?>( " -0.6 " ) );

        // 合法浮点数值、极值
        Assert.Equal( 0d, CharSpanParser.Parse<double?>( "0" ) );
        Assert.Equal( 0.0d, CharSpanParser.Parse<double?>( "0.0" ) );
        Assert.Equal( 123.456789d, CharSpanParser.Parse<double?>( "123.456789" ) );
        Assert.Equal( -999.999d, CharSpanParser.Parse<double?>( "-999.999" ) );
        Assert.Equal( double.MaxValue, CharSpanParser.Parse<double?>( "1.7976931348623157E+308" ) );
        Assert.Equal( double.MinValue, CharSpanParser.Parse<double?>( "-1.7976931348623157E+308" ) );
        Assert.Equal( 0.0000001d, CharSpanParser.Parse<double?>( "0.0000001" ) );
        Assert.Equal( 1.23E5d, CharSpanParser.Parse<double?>( "1.23E5" ) );
        Assert.Equal( -4.56E-3d, CharSpanParser.Parse<double?>( "-4.56E-3" ) );
    }

    /// <summary>
    /// 测试解析为 decimal
    /// </summary>
    [Fact]
    public void TestParse_Decimal() {
        // 空白类输入
        Assert.Equal( 0m, CharSpanParser.Parse<decimal>( "" ) );
        Assert.Equal( 0m, CharSpanParser.Parse<decimal>( " " ) );
        Assert.Equal( 0m, CharSpanParser.Parse<decimal>( "\t" ) );
        Assert.Equal( 0m, CharSpanParser.Parse<decimal>( "\n" ) );

        // 非法文本、乱码、十六进制不支持
        Assert.Equal( 0m, CharSpanParser.Parse<decimal>( "abc" ) );
        Assert.Equal( 0m, CharSpanParser.Parse<decimal>( "12a3.45" ) );
        Assert.Equal( 0m, CharSpanParser.Parse<decimal>( "xx12.34yy" ) );
        Assert.Equal( 0m, CharSpanParser.Parse<decimal>( "0xFF" ) );
        Assert.Equal( 0m, CharSpanParser.Parse<decimal>( "0x10" ) );
        Assert.Equal( 0m, CharSpanParser.Parse<decimal>( "." ) );
        Assert.Equal( 0m, CharSpanParser.Parse<decimal>( "-.5x" ) );
        Assert.Equal( 0m, CharSpanParser.Parse<decimal>( "5.6.7" ) );
        Assert.Equal( 0m, CharSpanParser.Parse<decimal>( "1.23E5" ) );        

        // 带前后空格合法数字
        Assert.Equal( 123.45m, CharSpanParser.Parse<decimal>( " 123.45 " ) );
        Assert.Equal( -0.6m, CharSpanParser.Parse<decimal>( " -0.6 " ) );

        // 合法小数、正负常规数值
        Assert.Equal( 0m, CharSpanParser.Parse<decimal>( "0" ) );
        Assert.Equal( 0.0m, CharSpanParser.Parse<decimal>( "0.0" ) );
        Assert.Equal( 123.456789m, CharSpanParser.Parse<decimal>( "123.456789" ) );
        Assert.Equal( -999.999m, CharSpanParser.Parse<decimal>( "-999.999" ) );
        Assert.Equal( 1234.56m, CharSpanParser.Parse<decimal>( "1,234.56" ) );
        Assert.Equal( 0.0000001m, CharSpanParser.Parse<decimal>( "0.0000001" ) );
    }

    /// <summary>
    /// 测试解析为 decimal?
    /// </summary>
    [Fact]
    public void TestParse_NullableDecimal() {
        // 空白类输入
        Assert.Null( CharSpanParser.Parse<decimal?>( "" ) );
        Assert.Null( CharSpanParser.Parse<decimal?>( "   " ) );
        Assert.Null( CharSpanParser.Parse<decimal?>( "\t" ) );
        Assert.Null( CharSpanParser.Parse<decimal?>( "\n" ) );

        // 非法文本、乱码、十六进制不支持
        Assert.Null( CharSpanParser.Parse<decimal?>( "abc" ) );
        Assert.Null( CharSpanParser.Parse<decimal?>( "12a3.45" ) );
        Assert.Null( CharSpanParser.Parse<decimal?>( "xx12.34yy" ) );
        Assert.Null( CharSpanParser.Parse<decimal?>( "0xFF" ) );
        Assert.Null( CharSpanParser.Parse<decimal?>( "0x10" ) );
        Assert.Null( CharSpanParser.Parse<decimal?>( "." ) );
        Assert.Null( CharSpanParser.Parse<decimal?>( "-.5x" ) );
        Assert.Null( CharSpanParser.Parse<decimal?>( "5.6.7" ) );
        Assert.Null( CharSpanParser.Parse<decimal?>( "1.23E5" ) );        

        // 带前后空格合法数字
        Assert.Equal( 123.45m, CharSpanParser.Parse<decimal?>( " 123.45 " ) );
        Assert.Equal( -0.6m, CharSpanParser.Parse<decimal?>( " -0.6 " ) );

        // 合法小数、正负常规数值
        Assert.Equal( 0m, CharSpanParser.Parse<decimal?>( "0" ) );
        Assert.Equal( 0.0m, CharSpanParser.Parse<decimal?>( "0.0" ) );
        Assert.Equal( 123.456789m, CharSpanParser.Parse<decimal?>( "123.456789" ) );
        Assert.Equal( -999.999m, CharSpanParser.Parse<decimal?>( "-999.999" ) );
        Assert.Equal( 0.0000001m, CharSpanParser.Parse<decimal?>( "0.0000001" ) );
        Assert.Equal( 1234.56m, CharSpanParser.Parse<decimal?>( "1,234.56" ) );
    }

    /// <summary>
    /// 测试解析为 char
    /// </summary>
    [Fact]
    public void TestParse_Char() {
        // 空白类输入
        Assert.Equal( default, CharSpanParser.Parse<char>( "" ) );
        Assert.Equal( default, CharSpanParser.Parse<char>( "   " ) );

        // 长度不等于1的文本解析失败
        Assert.Equal( default, CharSpanParser.Parse<char>( "ab" ) );
        Assert.Equal( default, CharSpanParser.Parse<char>( "123" ) );
        Assert.Equal( default, CharSpanParser.Parse<char>( "0x30" ) );

        // 单个合法字符
        Assert.Equal( '0', CharSpanParser.Parse<char>( "0" ) );
        Assert.Equal( 'A', CharSpanParser.Parse<char>( "A" ) );
        Assert.Equal( 'z', CharSpanParser.Parse<char>( "z" ) );
        Assert.Equal( '中', CharSpanParser.Parse<char>( "中" ) );
        Assert.Equal( '!', CharSpanParser.Parse<char>( "!" ) );
        Assert.Equal( '5', CharSpanParser.Parse<char>( " 5 " ) );
    }

    /// <summary>
    /// 测试解析为 char?
    /// </summary>
    [Fact]
    public void TestParse_NullableChar() {
        // 空白类输入
        Assert.Null( CharSpanParser.Parse<char?>( "" ) );
        Assert.Null( CharSpanParser.Parse<char?>( "   " ) );

        // 长度不等于1的文本解析失败
        Assert.Null( CharSpanParser.Parse<char?>( "ab" ) );
        Assert.Null( CharSpanParser.Parse<char?>( "123" ) );
        Assert.Null( CharSpanParser.Parse<char?>( "0x30" ) );

        // 单个合法字符
        Assert.Equal( '0', CharSpanParser.Parse<char?>( "0" ) );
        Assert.Equal( 'A', CharSpanParser.Parse<char?>( "A" ) );
        Assert.Equal( 'z', CharSpanParser.Parse<char?>( "z" ) );
        Assert.Equal( '中', CharSpanParser.Parse<char?>( "中" ) );
        Assert.Equal( '!', CharSpanParser.Parse<char?>( "!" ) );
        Assert.Equal( '5', CharSpanParser.Parse<char?>( " 5 " ) );
    }

    /// <summary>
    /// 测试解析为 bool
    /// </summary>
    [Fact]
    public void TestParse_Bool() {
        // 空白类输入
        Assert.False( CharSpanParser.Parse<bool>( "" ) );
        Assert.False( CharSpanParser.Parse<bool>( "   " ) );
        Assert.False( CharSpanParser.Parse<bool>( "\t" ) );
        Assert.False( CharSpanParser.Parse<bool>( "\n" ) );

        // 非法文本、乱码
        Assert.False( CharSpanParser.Parse<bool>( "abc" ) );
        Assert.False( CharSpanParser.Parse<bool>( "123true" ) );
        Assert.False( CharSpanParser.Parse<bool>( "tru" ) );
        Assert.False( CharSpanParser.Parse<bool>( "fal" ) );
        Assert.False( CharSpanParser.Parse<bool>( "0x01" ) );

        // 带前后空格合法布尔文本
        Assert.True( CharSpanParser.Parse<bool>( " true " ) );
        Assert.True( CharSpanParser.Parse<bool>( " TRUE " ) );
        Assert.True( CharSpanParser.Parse<bool>( " TrUe " ) );
        Assert.False( CharSpanParser.Parse<bool>( " false " ) );
        Assert.False( CharSpanParser.Parse<bool>( " FALSE " ) );
        Assert.False( CharSpanParser.Parse<bool>( " FaLsE " ) );

        // 标准大小写 true/false
        Assert.True( CharSpanParser.Parse<bool>( "true" ) );
        Assert.True( CharSpanParser.Parse<bool>( "TRUE" ) );
        Assert.True( CharSpanParser.Parse<bool>( "TrUe" ) );
        Assert.False( CharSpanParser.Parse<bool>( "false" ) );
        Assert.False( CharSpanParser.Parse<bool>( "FALSE" ) );
        Assert.False( CharSpanParser.Parse<bool>( "FaLsE" ) );

        // 数字兼容（1=true，0=false，其他数字失败）
        Assert.True( CharSpanParser.Parse<bool>( "1" ) );
        Assert.False( CharSpanParser.Parse<bool>( "0" ) );
        Assert.False( CharSpanParser.Parse<bool>( "2" ) );
        Assert.False( CharSpanParser.Parse<bool>( "-1" ) );
        Assert.False( CharSpanParser.Parse<bool>( "100" ) );
    }

    /// <summary>
    /// 测试解析为 bool?
    /// </summary>
    [Fact]
    public void TestParse_NullableBool() {
        // 空白类输入
        Assert.Null( CharSpanParser.Parse<bool?>( "" ) );
        Assert.Null( CharSpanParser.Parse<bool?>( "   " ) );
        Assert.Null( CharSpanParser.Parse<bool?>( "\t" ) );
        Assert.Null( CharSpanParser.Parse<bool?>( "\n" ) );

        // 非法文本、乱码
        Assert.Null( CharSpanParser.Parse<bool?>( "abc" ) );
        Assert.Null( CharSpanParser.Parse<bool?>( "123true" ) );
        Assert.Null( CharSpanParser.Parse<bool?>( "tru" ) );
        Assert.Null( CharSpanParser.Parse<bool?>( "fal" ) );
        Assert.Null( CharSpanParser.Parse<bool?>( "0x01" ) );

        // 带前后空格合法布尔文本
        Assert.True( CharSpanParser.Parse<bool?>( " true " ) );
        Assert.True( CharSpanParser.Parse<bool?>( " TRUE " ) );
        Assert.True( CharSpanParser.Parse<bool?>( " TrUe " ) );
        Assert.False( CharSpanParser.Parse<bool?>( " false " ) );
        Assert.False( CharSpanParser.Parse<bool?>( " FALSE " ) );
        Assert.False( CharSpanParser.Parse<bool?>( " FaLsE " ) );

        // 标准大小写 true/false
        Assert.True( CharSpanParser.Parse<bool?>( "true" ) );
        Assert.True( CharSpanParser.Parse<bool?>( "TRUE" ) );
        Assert.True( CharSpanParser.Parse<bool?>( "TrUe" ) );
        Assert.False( CharSpanParser.Parse<bool?>( "false" ) );
        Assert.False( CharSpanParser.Parse<bool?>( "FALSE" ) );
        Assert.False( CharSpanParser.Parse<bool?>( "FaLsE" ) );

        // 数字兼容（1=true，0=false，其他数字失败）
        Assert.True( CharSpanParser.Parse<bool?>( "1" ) );
        Assert.False( CharSpanParser.Parse<bool?>( "0" ) );
        Assert.Null( CharSpanParser.Parse<bool?>( "2" ) );
        Assert.Null( CharSpanParser.Parse<bool?>( "-1" ) );
        Assert.Null( CharSpanParser.Parse<bool?>( "100" ) );
    }

    /// <summary>
    /// 测试解析为 DateTime
    /// </summary>
    [Fact]
    public void TestParse_DateTime2() {
        Assert.Equal( new DateTime( 2023, 10, 26, 10, 0, 0 ), CharSpanParser.Parse<DateTime>( "20231026100000" ) );
        Assert.Equal( new DateTime( 2023, 10, 26 ), CharSpanParser.Parse<DateTime>( "20231026" ) );
        Assert.Equal( default, CharSpanParser.Parse<DateTime>( "20230230" ) );
    }

    /// <summary>
    /// 测试解析为 DateTime
    /// </summary>
    [Fact]
    public void TestParse_DateTime() {
        DateTime baseDt = new DateTime( 2023, 10, 26, 10, 0, 0 );
        DateTime baseDateOnly = new DateTime( 2023, 10, 26, 0, 0, 0 );
        DateTime dtMs = new DateTime( 2023, 10, 26, 10, 0, 0, 123 );
        DateTime utcSource = new DateTime( 2023, 10, 26, 10, 0, 0, DateTimeKind.Utc );
        DateTime localFromUtc = utcSource.ToLocalTime();

        // 1. 空白输入统一返回 default(DateTime)
        Assert.Equal( default, CharSpanParser.Parse<DateTime>( "" ) );
        Assert.Equal( default, CharSpanParser.Parse<DateTime>( "   " ) );
        Assert.Equal( default, CharSpanParser.Parse<DateTime>( "\t" ) );
        Assert.Equal( default, CharSpanParser.Parse<DateTime>( "\n" ) );

        // 2. 非法、乱码、错误日期、不合法文本
        Assert.Equal( default, CharSpanParser.Parse<DateTime>( "abc123" ) );
        Assert.Equal( default, CharSpanParser.Parse<DateTime>( "2023-13-01" ) );
        Assert.Equal( default, CharSpanParser.Parse<DateTime>( "2023-02-30" ) );
        Assert.Equal( default, CharSpanParser.Parse<DateTime>( "0x2023" ) );
        Assert.Equal( default, CharSpanParser.Parse<DateTime>( "一二三四年十月" ) );
        Assert.Equal( default, CharSpanParser.Parse<DateTime>( "2023/10/32" ) );

        // 3. 带首尾空格标准格式
        Assert.Equal( baseDt, CharSpanParser.Parse<DateTime>( " 2023-10-26 10:00:00 " ) );
        Assert.Equal( baseDateOnly, CharSpanParser.Parse<DateTime>( " 2023-10-26 " ) );
        Assert.Equal( dtMs, CharSpanParser.Parse<DateTime>( " 2023-10-26T10:00:00.123 " ) );

        // 4. 常规业务分隔符格式
        Assert.Equal( baseDt, CharSpanParser.Parse<DateTime>( "2023-10-26 10:00:00" ) );
        Assert.Equal( baseDt, CharSpanParser.Parse<DateTime>( "2023/10/26 10:00:00" ) );
        Assert.Equal( baseDt, CharSpanParser.Parse<DateTime>( "2023.10.26 10:00:00" ) );
        Assert.Equal( baseDt.Date, CharSpanParser.Parse<DateTime>( "2023-10-26" ) );
        Assert.Equal( baseDt.Date, CharSpanParser.Parse<DateTime>( "2023/10/26" ) );
        Assert.Equal( new DateTime( 2023, 10, 26, 10, 0, 0 ), CharSpanParser.Parse<DateTime>( "20231026100000" ) );
        Assert.Equal( baseDateOnly, CharSpanParser.Parse<DateTime>( "20231026" ) );
        Assert.Equal( new DateTime( 2023, 10, 26, 10, 0, 0 ), CharSpanParser.Parse<DateTime>( "2023-10-26 10:00" ) );

        // 5. ISO8601 系列（带T、毫秒、UTC Z、时区偏移）
        Assert.Equal( baseDt, CharSpanParser.Parse<DateTime>( "2023-10-26T10:00:00" ) );
        Assert.Equal( dtMs, CharSpanParser.Parse<DateTime>( "2023-10-26T10:00:00.123" ) );
        Assert.Equal( localFromUtc, CharSpanParser.Parse<DateTime>( "2023-10-26T10:00:00Z" ) );
        Assert.Equal( new DateTimeOffset( 2023, 10, 26, 10, 0, 0, TimeSpan.FromHours( 8 ) ).LocalDateTime, CharSpanParser.Parse<DateTime>( "2023-10-26T10:00:00+08:00" ) );

        // 6. 英文月份简写格式
        Assert.Equal( baseDateOnly, CharSpanParser.Parse<DateTime>( "Oct 26, 2023" ) );

        // 7. 带引号包裹字符串
        Assert.Equal( baseDt, CharSpanParser.Parse<DateTime>( "\"2023-10-26 10:00:00\"" ) );
        Assert.Equal( baseDt, CharSpanParser.Parse<DateTime>( "'2023-10-26 10:00:00'" ) );

        // 8. Unix 时间戳字符串（秒10位 / 毫秒13位）
        string tsSec = "1698314400";
        string tsMs = "1698314400000";
        Assert.Equal( localFromUtc, CharSpanParser.Parse<DateTime>( tsSec ) );
        Assert.Equal( localFromUtc, CharSpanParser.Parse<DateTime>( tsMs ) );
    }

    /// <summary>
    /// 测试解析为 DateTime?
    /// </summary>
    [Fact]
    public void TestParse_NullableDateTime() {
        DateTime baseDt = new DateTime( 2023, 10, 26, 10, 0, 0 );
        DateTime baseDateOnly = new DateTime( 2023, 10, 26, 0, 0, 0 );
        DateTime dtMs = new DateTime( 2023, 10, 26, 10, 0, 0, 123 );
        DateTime utcSource = new DateTime( 2023, 10, 26, 10, 0, 0, DateTimeKind.Utc );
        DateTime localFromUtc = utcSource.ToLocalTime();

        // 1. 空白输入返回 null
        Assert.Null( CharSpanParser.Parse<DateTime?>( "" ) );
        Assert.Null( CharSpanParser.Parse<DateTime?>( "   " ) );
        Assert.Null( CharSpanParser.Parse<DateTime?>( "\t" ) );
        Assert.Null( CharSpanParser.Parse<DateTime?>( "\n" ) );

        // 2. 非法文本返回 null
        Assert.Null( CharSpanParser.Parse<DateTime?>( "abc123" ) );
        Assert.Null( CharSpanParser.Parse<DateTime?>( "2023-13-01" ) );
        Assert.Null( CharSpanParser.Parse<DateTime?>( "2023-02-30" ) );
        Assert.Null( CharSpanParser.Parse<DateTime?>( "0x2023" ) );
        Assert.Null( CharSpanParser.Parse<DateTime?>( "一二三四年十月" ) );

        // 3. 带空格合法日期
        Assert.Equal( baseDt, CharSpanParser.Parse<DateTime?>( " 2023-10-26 10:00:00 " ) );
        Assert.Equal( baseDateOnly, CharSpanParser.Parse<DateTime?>( " 2023-10-26 " ) );

        // 4. 常规分隔符
        Assert.Equal( baseDt, CharSpanParser.Parse<DateTime?>( "2023-10-26 10:00:00" ) );
        Assert.Equal( baseDt, CharSpanParser.Parse<DateTime?>( "2023/10/26 10:00:00" ) );
        Assert.Equal( baseDt, CharSpanParser.Parse<DateTime?>( "2023.10.26 10:00:00" ) );
        Assert.Equal( baseDateOnly, CharSpanParser.Parse<DateTime?>( "2023-10-26" ) );
        Assert.Equal( new DateTime( 2023, 10, 26, 10, 0, 0 ), CharSpanParser.Parse<DateTime?>( "20231026100000" ) );

        // 5. ISO8601 带毫秒、时区、UTC
        Assert.Equal( baseDt, CharSpanParser.Parse<DateTime?>( "2023-10-26T10:00:00" ) );
        Assert.Equal( dtMs, CharSpanParser.Parse<DateTime?>( "2023-10-26T10:00:00.123" ) );
        Assert.Equal( localFromUtc, CharSpanParser.Parse<DateTime?>( "2023-10-26T10:00:00Z" ) );
        Assert.Equal( new DateTimeOffset( 2023, 10, 26, 10, 0, 0, TimeSpan.FromHours( 8 ) ).LocalDateTime, CharSpanParser.Parse<DateTime?>( "2023-10-26T10:00:00+08:00" ) );

        // 6. 英文月份
        Assert.Equal( baseDateOnly, CharSpanParser.Parse<DateTime?>( "Oct 26, 2023" ) );

        // 7. 引号包裹
        Assert.Equal( baseDt, CharSpanParser.Parse<DateTime?>( "\"2023-10-26 10:00:00\"" ) );
        Assert.Equal( baseDt, CharSpanParser.Parse<DateTime?>( "'2023-10-26 10:00:00'" ) );

        // 8. 时间戳字符串
        string tsSec = "1698314400";
        string tsMs = "1698314400000";
        Assert.Equal( localFromUtc, CharSpanParser.Parse<DateTime?>( tsSec ) );
        Assert.Equal( localFromUtc, CharSpanParser.Parse<DateTime?>( tsMs ) );
    }

    /// <summary>
    /// 测试解析为 Guid
    /// </summary>
    [Fact]
    public void TestParse_Guid() {
        Guid testGuid = new Guid( "6ba7b810-9581-11d1-80b4-00c04fd430c8" );
        string raw = "6ba7b810-9581-11d1-80b4-00c04fd430c8";

        // 空白类输入
        Assert.Equal( Guid.Empty, CharSpanParser.Parse<Guid>( "" ) );
        Assert.Equal( Guid.Empty, CharSpanParser.Parse<Guid>( " " ) );
        Assert.Equal( Guid.Empty, CharSpanParser.Parse<Guid>( "\t" ) );
        Assert.Equal( Guid.Empty, CharSpanParser.Parse<Guid>( "\n" ) );

        // 非法文本、乱码、不完整guid
        Assert.Equal( Guid.Empty, CharSpanParser.Parse<Guid>( "abc" ) );
        Assert.Equal( Guid.Empty, CharSpanParser.Parse<Guid>( "123456" ) );
        Assert.Equal( Guid.Empty, CharSpanParser.Parse<Guid>( "6ba7b810-9581-11d1" ) );
        Assert.Equal( Guid.Empty, CharSpanParser.Parse<Guid>( "zzzzzzzz-9581-11d1-80b4-00c04fd430c8" ) );
        Assert.Equal( Guid.Empty, CharSpanParser.Parse<Guid>( "0x123456" ) );
        Assert.Equal( Guid.Empty, CharSpanParser.Parse<Guid>( "2023-10-26" ) );

        // 带前后空格标准格式
        Assert.Equal( testGuid, CharSpanParser.Parse<Guid>( $" {raw} " ) );

        // 单/双引号包裹清洗后正常解析
        Assert.Equal( testGuid, CharSpanParser.Parse<Guid>( $"\"{raw}\"" ) );
        Assert.Equal( testGuid, CharSpanParser.Parse<Guid>( $"'{raw}'" ) );

        // 带大括号格式 {xxx}
        Assert.Equal( testGuid, CharSpanParser.Parse<Guid>( "{6ba7b810-9581-11d1-80b4-00c04fd430c8}" ) );
        Assert.Equal( testGuid, CharSpanParser.Parse<Guid>( " {6ba7b810-9581-11d1-80b4-00c04fd430c8} " ) );
        Assert.Equal( testGuid, CharSpanParser.Parse<Guid>( "\"{6ba7b810-9581-11d1-80b4-00c04fd430c8}\"" ) );

        // 无横杠纯32位十六进制
        Assert.Equal( testGuid, CharSpanParser.Parse<Guid>( "6ba7b810958111d180b400c04fd430c8" ) );

        // 全大写 Guid
        Assert.Equal( testGuid, CharSpanParser.Parse<Guid>( "6BA7B810-9581-11D1-80B4-00C04FD430C8" ) );

        // 空Guid字符串
        Assert.Equal( Guid.Empty, CharSpanParser.Parse<Guid>( "00000000-0000-0000-0000-000000000000" ) );
        Assert.Equal( Guid.Empty, CharSpanParser.Parse<Guid>( "{00000000-0000-0000-0000-000000000000}" ) );
    }

    /// <summary>
    /// 测试解析为 Guid? 
    /// </summary>
    [Fact]
    public void TestParse_NullableGuid() {
        Guid testGuid = new Guid( "6ba7b810-9581-11d1-80b4-00c04fd430c8" );
        string rawD = "6ba7b810-9581-11d1-80b4-00c04fd430c8";
        string rawN = "6ba7b810958111d180b400c04fd430c8";
        string rawB = "{6ba7b810-9581-11d1-80b4-00c04fd430c8}";
        string rawP = "(6ba7b810-9581-11d1-80b4-00c04fd430c8)";
        string raw0x = "0x6ba7b810958111d180b400c04fd430c8";
        string raw0xUpper = "0X6BA7B810958111D180B400C04FD430C8";

        // 1. 空白、空输入统一返回 null
        Assert.Null( CharSpanParser.Parse<Guid?>( "" ) );
        Assert.Null( CharSpanParser.Parse<Guid?>( "   " ) );
        Assert.Null( CharSpanParser.Parse<Guid?>( "\t" ) );
        Assert.Null( CharSpanParser.Parse<Guid?>( "\n" ) );
        Assert.Null( CharSpanParser.Parse<Guid?>( "\r\n" ) );

        // 2. 非法、残缺、乱码、长度不匹配返回 null
        Assert.Null( CharSpanParser.Parse<Guid?>( "abc" ) );
        Assert.Null( CharSpanParser.Parse<Guid?>( "123456" ) );
        Assert.Null( CharSpanParser.Parse<Guid?>( "6ba7b810-9581-11d1" ) );
        Assert.Null( CharSpanParser.Parse<Guid?>( "zzzzzzzz-9581-11d1-80b4-00c04fd430c8" ) );
        Assert.Null( CharSpanParser.Parse<Guid?>( "0x123456" ) );
        Assert.Null( CharSpanParser.Parse<Guid?>( "0x6ba7b810958111d180b400c04fd430c" ) );
        Assert.Null( CharSpanParser.Parse<Guid?>( "6ba7b810-9581-11d1-80b4" ) );
        Assert.Null( CharSpanParser.Parse<Guid?>( "{{6ba7b810-9581-11d1-80b4-00c04fd430c8}}" ) );
        Assert.Null( CharSpanParser.Parse<Guid?>( "(6ba7b810-9581-11d1-80b4-00c04fd430c8}" ) );

        // 3. 标准 D 格式（当前代码可通过）
        Assert.Equal( testGuid, CharSpanParser.Parse<Guid?>( rawD ) );
        Assert.Equal( testGuid, CharSpanParser.Parse<Guid?>( $" {rawD} " ) );
        Assert.Equal( testGuid, CharSpanParser.Parse<Guid?>( $"\t{rawD}\n" ) );
        Assert.Equal( testGuid, CharSpanParser.Parse<Guid?>( $"\"{rawD}\"" ) );
        Assert.Equal( testGuid, CharSpanParser.Parse<Guid?>( $"'{rawD}'" ) );
        Assert.Equal( testGuid, CharSpanParser.Parse<Guid?>( "6BA7B810-9581-11D1-80B4-00C04FD430C8" ) );

        // 4. 0x / 0X 32位十六进制（当前代码可通过）
        Assert.Equal( testGuid, CharSpanParser.Parse<Guid?>( raw0x ) );
        Assert.Equal( testGuid, CharSpanParser.Parse<Guid?>( raw0xUpper ) );
        Assert.Equal( testGuid, CharSpanParser.Parse<Guid?>( $" {raw0x} " ) );

        // 5. N 无分隔32位纯十六进制（当前代码失败，预期null≠目标Guid）
        Assert.Equal( testGuid, CharSpanParser.Parse<Guid?>( rawN ) );
        Assert.Equal( testGuid, CharSpanParser.Parse<Guid?>( rawN.ToUpper() ) );
        Assert.Equal( testGuid, CharSpanParser.Parse<Guid?>( $" {rawN} " ) );

        // 6. B 大括号格式 {xxx}（当前代码失败）
        Assert.Equal( testGuid, CharSpanParser.Parse<Guid?>( rawB ) );
        Assert.Equal( testGuid, CharSpanParser.Parse<Guid?>( $" {rawB} " ) );
        Assert.Equal( testGuid, CharSpanParser.Parse<Guid?>( $"'{rawB}'" ) );

        // 7. P 圆括号格式 (xxx)（当前代码失败）
        Assert.Equal( testGuid, CharSpanParser.Parse<Guid?>( rawP ) );
        Assert.Equal( testGuid, CharSpanParser.Parse<Guid?>( $" {rawP} " ) );

        // 8. 空 Guid 全套格式
        Guid empty = Guid.Empty;
        string emptyD = "00000000-0000-0000-0000-000000000000";
        string emptyB = "{00000000-0000-0000-0000-000000000000}";
        string emptyP = "(00000000-0000-0000-0000-000000000000)";
        string emptyN = "00000000000000000000000000000000";
        string empty0x = "0x00000000000000000000000000000000";

        Assert.Equal( empty, CharSpanParser.Parse<Guid?>( emptyD ) );
        Assert.Equal( empty, CharSpanParser.Parse<Guid?>( empty0x ) );

        // 空Guid N/B/P 格式（当前代码失败）
        Assert.Equal( empty, CharSpanParser.Parse<Guid?>( emptyN ) );
        Assert.Equal( empty, CharSpanParser.Parse<Guid?>( emptyB ) );
        Assert.Equal( empty, CharSpanParser.Parse<Guid?>( emptyP ) );
        Assert.Equal( empty, CharSpanParser.Parse<Guid?>( $" {emptyN} " ) );
    }

    /// <summary>
    /// 测试解析枚举
    /// </summary>
    [Fact]
    public void TestParse_Enum() {
        // 空白输入返回默认值0
        Assert.Equal( TestStatus.None, CharSpanParser.Parse<TestStatus>( "" ) );
        Assert.Equal( TestStatus.None, CharSpanParser.Parse<TestStatus>( "   " ) );
        Assert.Equal( TestStatus.None, CharSpanParser.Parse<TestStatus>( "\t" ) );
        Assert.Equal( TestStatus.None, CharSpanParser.Parse<TestStatus>( "\n" ) );

        // 不支持十六进制 0x 前缀
        Assert.Equal( TestStatus.None, CharSpanParser.Parse<TestStatus>( "0x1" ) );
        Assert.Equal( TestStatus.None, CharSpanParser.Parse<TestStatus>( "0X2" ) );
        Assert.Equal( TestStatus.None, CharSpanParser.Parse<TestStatus>( " 0x03 " ) );

        // 非法文本、乱码
        Assert.Equal( TestStatus.None, CharSpanParser.Parse<TestStatus>( "abc123" ) );
        Assert.Equal( TestStatus.None, CharSpanParser.Parse<TestStatus>( "TestRun" ) );        

        // 枚举名称 大小写不敏感
        Assert.Equal( TestStatus.Running, CharSpanParser.Parse<TestStatus>( "Running" ) );
        Assert.Equal( TestStatus.Running, CharSpanParser.Parse<TestStatus>( "running" ) );
        Assert.Equal( TestStatus.Success, CharSpanParser.Parse<TestStatus>( "SUCCESS" ) );
        Assert.Equal( TestStatus.Fail, CharSpanParser.Parse<TestStatus>( "fAiL" ) );

        // 带空格、引号包裹
        Assert.Equal( TestStatus.Success, CharSpanParser.Parse<TestStatus>( " Success " ) );
        Assert.Equal( TestStatus.Fail, CharSpanParser.Parse<TestStatus>( "\"Fail\"" ) );
        Assert.Equal( TestStatus.Running, CharSpanParser.Parse<TestStatus>( "'running'" ) );

        // 十进制数字
        Assert.Equal( TestStatus.None, CharSpanParser.Parse<TestStatus>( "0" ) );
        Assert.Equal( TestStatus.Running, CharSpanParser.Parse<TestStatus>( "1" ) );
        Assert.Equal( TestStatus.Success, CharSpanParser.Parse<TestStatus>( "2" ) );
        Assert.Equal( TestStatus.Fail, CharSpanParser.Parse<TestStatus>( "3" ) );
        Assert.Equal( TestStatus.Fail, CharSpanParser.Parse<TestStatus>( " 3 " ) );

        //未处理无效值
        Assert.Null( CharSpanParser.Parse<TestStatus?>( "44444" ) );
    }

    /// <summary>
    /// 测试解析可空枚举 Enum?
    /// </summary>
    [Fact]
    public void TestParse_NullableEnum() {
        // 空白输入返回 null
        Assert.Null( CharSpanParser.Parse<TestStatus?>( "" ) );
        Assert.Null( CharSpanParser.Parse<TestStatus?>( "   " ) );
        Assert.Null( CharSpanParser.Parse<TestStatus?>( "\t" ) );
        Assert.Null( CharSpanParser.Parse<TestStatus?>( "\n" ) );

        // 不支持十六进制 0x 前缀
        Assert.Null( CharSpanParser.Parse<TestStatus?>( "0x1" ) );
        Assert.Null( CharSpanParser.Parse<TestStatus?>( "0X02" ) );

        // 非法文本、乱码返回 null
        Assert.Null( CharSpanParser.Parse<TestStatus?>( "abc123" ) );
        Assert.Null( CharSpanParser.Parse<TestStatus?>( "TestRun" ) );
        
        // 枚举名称大小写兼容
        Assert.Equal( TestStatus.Running, CharSpanParser.Parse<TestStatus?>( "Running" ) );
        Assert.Equal( TestStatus.Success, CharSpanParser.Parse<TestStatus?>( "success" ) );
        Assert.Equal( TestStatus.Fail, CharSpanParser.Parse<TestStatus?>( "FAIL" ) );

        // 空格、引号包裹
        Assert.Equal( TestStatus.Fail, CharSpanParser.Parse<TestStatus?>( " Fail " ) );
        Assert.Equal( TestStatus.Running, CharSpanParser.Parse<TestStatus?>( "\"running\"" ) );
        Assert.Equal( TestStatus.Success, CharSpanParser.Parse<TestStatus?>( "'SUCCESS'" ) );

        // 十进制数字
        Assert.Equal( TestStatus.None, CharSpanParser.Parse<TestStatus?>( "0" ) );
        Assert.Equal( TestStatus.Running, CharSpanParser.Parse<TestStatus?>( "1" ) );
        Assert.Equal( TestStatus.Success, CharSpanParser.Parse<TestStatus?>( "2" ) );
        Assert.Equal( TestStatus.Fail, CharSpanParser.Parse<TestStatus?>( " 3 " ) );

        //未处理无效值
        Assert.Null( CharSpanParser.Parse<TestStatus?>( "999" ) );
    }

    /// <summary>
    /// 测试解析为 TimeSpan
    /// </summary>
    [Fact]
    public void TestParse_TimeSpan() {
        // 空白类输入返回 TimeSpan.Zero
        Assert.Equal( TimeSpan.Zero, CharSpanParser.Parse<TimeSpan>( "" ) );
        Assert.Equal( TimeSpan.Zero, CharSpanParser.Parse<TimeSpan>( " " ) );
        Assert.Equal( TimeSpan.Zero, CharSpanParser.Parse<TimeSpan>( "\t" ) );
        Assert.Equal( TimeSpan.Zero, CharSpanParser.Parse<TimeSpan>( "\n" ) );
        // 非法文本、未知单位、缺单位、溢出
        Assert.Equal( TimeSpan.Zero, CharSpanParser.Parse<TimeSpan>( "abc" ) );
        Assert.Equal( TimeSpan.Zero, CharSpanParser.Parse<TimeSpan>( "10x" ) );
        Assert.Equal( TimeSpan.Zero, CharSpanParser.Parse<TimeSpan>( "1h30" ) );
        Assert.Equal( TimeSpan.Zero, CharSpanParser.Parse<TimeSpan>( "999999999999999999d" ) );
        // 简易格式单个单位
        Assert.Equal( TimeSpan.FromSeconds( 10 ), CharSpanParser.Parse<TimeSpan>( "10s" ) );
        Assert.Equal( TimeSpan.FromMilliseconds( 50 ), CharSpanParser.Parse<TimeSpan>( "50ms" ) );
        Assert.Equal( TimeSpan.FromMinutes( 1 ), CharSpanParser.Parse<TimeSpan>( "1m" ) );
        Assert.Equal( TimeSpan.FromHours( 1 ), CharSpanParser.Parse<TimeSpan>( "1h" ) );
        Assert.Equal( TimeSpan.FromDays( 2 ), CharSpanParser.Parse<TimeSpan>( "2d" ) );
        // 组合、小数、正负号、大小写
        Assert.Equal( new TimeSpan( 0, 1, 30, 0 ), CharSpanParser.Parse<TimeSpan>( "1h30m" ) );
        Assert.Equal( TimeSpan.FromHours( 1.5 ), CharSpanParser.Parse<TimeSpan>( "1.5h" ) );
        Assert.Equal( TimeSpan.FromSeconds( -30 ), CharSpanParser.Parse<TimeSpan>( "-30s" ) );
        Assert.Equal( new TimeSpan( 0, -1, -30, 0 ), CharSpanParser.Parse<TimeSpan>( "-1h30m" ) );
        Assert.Equal( TimeSpan.FromSeconds( 10 ), CharSpanParser.Parse<TimeSpan>( "10S" ) );
        Assert.Equal( new TimeSpan( 0, 1, 30, 0 ), CharSpanParser.Parse<TimeSpan>( "1H30M" ) );
        // 空格、引号包裹
        Assert.Equal( TimeSpan.FromSeconds( 10 ), CharSpanParser.Parse<TimeSpan>( " 10s " ) );
        Assert.Equal( TimeSpan.FromSeconds( 10 ), CharSpanParser.Parse<TimeSpan>( "\"10s\"" ) );
        // 标准格式回退
        Assert.Equal( new TimeSpan( 0, 1, 30, 0 ), CharSpanParser.Parse<TimeSpan>( "1:30" ) );
        Assert.Equal( TimeSpan.FromDays( 10 ), CharSpanParser.Parse<TimeSpan>( "10" ) );
    }

    /// <summary>
    /// 测试解析为 TimeSpan?
    /// </summary>
    [Fact]
    public void TestParse_NullableTimeSpan() {
        // 空白输入返回 null
        Assert.Null( CharSpanParser.Parse<TimeSpan?>( "" ) );
        Assert.Null( CharSpanParser.Parse<TimeSpan?>( "   " ) );
        Assert.Null( CharSpanParser.Parse<TimeSpan?>( "\t" ) );
        Assert.Null( CharSpanParser.Parse<TimeSpan?>( "\n" ) );
        // 非法输入返回 null
        Assert.Null( CharSpanParser.Parse<TimeSpan?>( "abc" ) );
        Assert.Null( CharSpanParser.Parse<TimeSpan?>( "10x" ) );
        Assert.Null( CharSpanParser.Parse<TimeSpan?>( "1h30" ) );
        Assert.Null( CharSpanParser.Parse<TimeSpan?>( "999999999999999999d" ) );
        // 简易格式
        Assert.Equal( TimeSpan.FromSeconds( 10 ), CharSpanParser.Parse<TimeSpan?>( "10s" ) );
        Assert.Equal( TimeSpan.FromMilliseconds( 50 ), CharSpanParser.Parse<TimeSpan?>( "50ms" ) );
        Assert.Equal( new TimeSpan( 0, 1, 30, 0 ), CharSpanParser.Parse<TimeSpan?>( "1h30m" ) );
        Assert.Equal( TimeSpan.FromHours( 1.5 ), CharSpanParser.Parse<TimeSpan?>( "1.5h" ) );
        Assert.Equal( new TimeSpan( 0, -1, -30, 0 ), CharSpanParser.Parse<TimeSpan?>( "-1h30m" ) );
        // 空格、引号包裹
        Assert.Equal( TimeSpan.FromSeconds( 10 ), CharSpanParser.Parse<TimeSpan?>( " 10s " ) );
        Assert.Equal( TimeSpan.FromSeconds( 10 ), CharSpanParser.Parse<TimeSpan?>( "'10s'" ) );
        // 标准格式回退
        Assert.Equal( new TimeSpan( 0, 1, 30, 0 ), CharSpanParser.Parse<TimeSpan?>( "1:30" ) );
        Assert.Equal( TimeSpan.FromDays( 10 ), CharSpanParser.Parse<TimeSpan?>( "10" ) );
    }


    /// <summary>
    /// 测试解析 - object
    /// </summary>
    [Fact]
    public void TestParse_Object() {
        object parsed = CharSpanParser.Parse<object>( "123" );
        Assert.IsType<int>( parsed );
        Assert.Equal( 123, parsed );
        Assert.IsType<double>( CharSpanParser.Parse<object>( "1.5" ) );
    }
}