using SafeConverter;
namespace SafeConverter.Tests;

/// <summary>
/// 字节Span解析器测试
/// </summary>
public class ByteSpanParserTest {
    /// <summary>
    /// 将字符串转为 ReadOnlySpan&lt;byte&gt;
    /// </summary>
    private static ReadOnlySpan<byte> ToByteSpan( string text ) {
        return Encoding.UTF8.GetBytes( text ).AsSpan();
    }

    /// <summary>
    /// 测试解析为 sbyte
    /// </summary>
    [Fact]
    public void TestParse_SByte() {
        // 空白类输入
        ReadOnlySpan<byte> input = ReadOnlySpan<byte>.Empty;
        Assert.Equal( (sbyte)0, ByteSpanParser.Parse<sbyte>( input ) );
        Assert.Equal( (sbyte)0, ByteSpanParser.Parse<sbyte>( ToByteSpan( "" ) ) );
        Assert.Equal( (sbyte)0, ByteSpanParser.Parse<sbyte>( ToByteSpan( " " ) ) );
        Assert.Equal( (sbyte)0, ByteSpanParser.Parse<sbyte>( ToByteSpan( "\t" ) ) );
        Assert.Equal( (sbyte)0, ByteSpanParser.Parse<sbyte>( ToByteSpan( "\n" ) ) );

        // 非法文本、乱码、不支持十六进制字符串
        Assert.Equal( (sbyte)0, ByteSpanParser.Parse<sbyte>( ToByteSpan( "abc" ) ) );
        Assert.Equal( (sbyte)0, ByteSpanParser.Parse<sbyte>( ToByteSpan( "12a3" ) ) );
        Assert.Equal( (sbyte)0, ByteSpanParser.Parse<sbyte>( ToByteSpan( "xx0xFFyy" ) ) );
        Assert.Equal( (sbyte)16, ByteSpanParser.Parse<sbyte>( ToByteSpan( "0x10" ) ) );
        Assert.Equal( (sbyte)127, ByteSpanParser.Parse<sbyte>( ToByteSpan( "0X7F" ) ) );
        Assert.Equal( sbyte.MinValue, ByteSpanParser.Parse<sbyte>( ToByteSpan( "0x80" ) ) );
        Assert.Equal( (sbyte)0, ByteSpanParser.Parse<sbyte>( ToByteSpan( "0x" ) ) );
        Assert.Equal( (sbyte)0, ByteSpanParser.Parse<sbyte>( ToByteSpan( "0X" ) ) );
        Assert.Equal( (sbyte)0, ByteSpanParser.Parse<sbyte>( ToByteSpan( "0xgg" ) ) );

        // 数值越界
        Assert.Equal( (sbyte)0, ByteSpanParser.Parse<sbyte>( ToByteSpan( "128" ) ) );
        Assert.Equal( (sbyte)0, ByteSpanParser.Parse<sbyte>( ToByteSpan( "-129" ) ) );
        Assert.Equal( (sbyte)0, ByteSpanParser.Parse<sbyte>( ToByteSpan( "9999" ) ) );

        // 带前后空格合法数字
        Assert.Equal( (sbyte)123, ByteSpanParser.Parse<sbyte>( ToByteSpan( " 123 " ) ) );
        Assert.Equal( (sbyte)12, ByteSpanParser.Parse<sbyte>( ToByteSpan( " 12.3 " ) ) );
        Assert.Equal( (sbyte)-60, ByteSpanParser.Parse<sbyte>( ToByteSpan( " -60 " ) ) );

        // 合法十进制极值
        Assert.Equal( (sbyte)0, ByteSpanParser.Parse<sbyte>( ToByteSpan( "0" ) ) );
        Assert.Equal( (sbyte)123, ByteSpanParser.Parse<sbyte>( ToByteSpan( "123" ) ) );
        Assert.Equal( sbyte.MaxValue, ByteSpanParser.Parse<sbyte>( ToByteSpan( "127" ) ) );
        Assert.Equal( sbyte.MinValue, ByteSpanParser.Parse<sbyte>( ToByteSpan( "-128" ) ) );
        Assert.Equal( (sbyte)-50, ByteSpanParser.Parse<sbyte>( ToByteSpan( "-50" ) ) );
    }

    /// <summary>
    /// 测试解析为 sbyte?
    /// </summary>
    [Fact]
    public void TestParse_NullableSByte() {
        // 空白类输入
        Assert.Null( ByteSpanParser.Parse<sbyte?>( ToByteSpan( "" ) ) );
        Assert.Null( ByteSpanParser.Parse<sbyte?>( ToByteSpan( "   " ) ) );
        Assert.Null( ByteSpanParser.Parse<sbyte?>( ToByteSpan( "\t" ) ) );
        Assert.Null( ByteSpanParser.Parse<sbyte?>( ToByteSpan( "\n" ) ) );

        // 非法文本、乱码、不支持十六进制字符串
        Assert.Null( ByteSpanParser.Parse<sbyte?>( ToByteSpan( "abc" ) ) );
        Assert.Null( ByteSpanParser.Parse<sbyte?>( ToByteSpan( "12a3" ) ) );
        Assert.Null( ByteSpanParser.Parse<sbyte?>( ToByteSpan( "xx0xFFyy" ) ) );
        Assert.Equal( (sbyte?)16, ByteSpanParser.Parse<sbyte?>( ToByteSpan( "0x10" ) ) );
        Assert.Equal( (sbyte?)127, ByteSpanParser.Parse<sbyte?>( ToByteSpan( "0X7F" ) ) );
        Assert.Equal( (sbyte?)sbyte.MinValue, ByteSpanParser.Parse<sbyte?>( ToByteSpan( "0x80" ) ) );
        Assert.Null( ByteSpanParser.Parse<sbyte?>( ToByteSpan( "0x" ) ) );
        Assert.Null( ByteSpanParser.Parse<sbyte?>( ToByteSpan( "0X" ) ) );
        Assert.Null( ByteSpanParser.Parse<sbyte?>( ToByteSpan( "0xgg" ) ) );

        // 数值越界
        Assert.Null( ByteSpanParser.Parse<sbyte?>( ToByteSpan( "128" ) ) );
        Assert.Null( ByteSpanParser.Parse<sbyte?>( ToByteSpan( "-129" ) ) );
        Assert.Null( ByteSpanParser.Parse<sbyte?>( ToByteSpan( "9999" ) ) );

        // 带前后空格合法数字
        Assert.Equal( (sbyte?)123, ByteSpanParser.Parse<sbyte?>( ToByteSpan( " 123 " ) ) );
        Assert.Equal( (sbyte?)12, ByteSpanParser.Parse<sbyte?>( ToByteSpan( " 12.3 " ) ) );
        Assert.Equal( (sbyte?)-60, ByteSpanParser.Parse<sbyte?>( ToByteSpan( " -60 " ) ) );

        // 合法十进制极值
        Assert.Equal( (sbyte?)0, ByteSpanParser.Parse<sbyte?>( ToByteSpan( "0" ) ) );
        Assert.Equal( (sbyte?)123, ByteSpanParser.Parse<sbyte?>( ToByteSpan( "123" ) ) );
        Assert.Equal( sbyte.MaxValue, ByteSpanParser.Parse<sbyte?>( ToByteSpan( "127" ) ) );
        Assert.Equal( sbyte.MinValue, ByteSpanParser.Parse<sbyte?>( ToByteSpan( "-128" ) ) );
        Assert.Equal( (sbyte?)-50, ByteSpanParser.Parse<sbyte?>( ToByteSpan( "-50" ) ) );
    }

    /// <summary>
    /// 测试解析为 byte
    /// </summary>
    [Fact]
    public void TestParse_Byte() {
        // 空白类输入
        Assert.Equal( (byte)0, ByteSpanParser.Parse<byte>( ToByteSpan( "" ) ) );
        Assert.Equal( (byte)0, ByteSpanParser.Parse<byte>( ToByteSpan( " " ) ) );
        Assert.Equal( (byte)0, ByteSpanParser.Parse<byte>( ToByteSpan( "\t" ) ) );
        Assert.Equal( (byte)0, ByteSpanParser.Parse<byte>( ToByteSpan( "\n" ) ) );

        // 非法文本、乱码
        Assert.Equal( (byte)0, ByteSpanParser.Parse<byte>( ToByteSpan( "abc" ) ) );
        Assert.Equal( (byte)0, ByteSpanParser.Parse<byte>( ToByteSpan( "12a3" ) ) );
        Assert.Equal( (byte)0, ByteSpanParser.Parse<byte>( ToByteSpan( "xx0xFFyy" ) ) );

        // 数值越界
        Assert.Equal( (byte)0, ByteSpanParser.Parse<byte>( ToByteSpan( "256" ) ) );
        Assert.Equal( (byte)0, ByteSpanParser.Parse<byte>( ToByteSpan( "-1" ) ) );
        Assert.Equal( (byte)0, ByteSpanParser.Parse<byte>( ToByteSpan( "9999" ) ) );
        Assert.Equal( (byte)0, ByteSpanParser.Parse<byte>( ToByteSpan( "0x100" ) ) );

        // 不完整十六进制
        Assert.Equal( (byte)0, ByteSpanParser.Parse<byte>( ToByteSpan( "0x" ) ) );
        Assert.Equal( (byte)0, ByteSpanParser.Parse<byte>( ToByteSpan( "0X" ) ) );
        Assert.Equal( (byte)0, ByteSpanParser.Parse<byte>( ToByteSpan( "0xgg" ) ) );

        // 带前后空格合法数字
        Assert.Equal( (byte)123, ByteSpanParser.Parse<byte>( ToByteSpan( " 123 " ) ) );
        Assert.Equal( (byte)16, ByteSpanParser.Parse<byte>( ToByteSpan( " 0x10 " ) ) );

        // 合法十进制极值
        Assert.Equal( (byte)0, ByteSpanParser.Parse<byte>( ToByteSpan( "0" ) ) );
        Assert.Equal( (byte)123, ByteSpanParser.Parse<byte>( ToByteSpan( "123" ) ) );
        Assert.Equal( (byte)12, ByteSpanParser.Parse<byte>( ToByteSpan( "12.3" ) ) );
        Assert.Equal( (byte)255, ByteSpanParser.Parse<byte>( ToByteSpan( "255" ) ) );

        // 合法十六进制大小写
        Assert.Equal( (byte)16, ByteSpanParser.Parse<byte>( ToByteSpan( "0x10" ) ) );
        Assert.Equal( (byte)255, ByteSpanParser.Parse<byte>( ToByteSpan( "0xFF" ) ) );
        Assert.Equal( (byte)10, ByteSpanParser.Parse<byte>( ToByteSpan( "0xa" ) ) );
        Assert.Equal( (byte)15, ByteSpanParser.Parse<byte>( ToByteSpan( "0X0F" ) ) );
        Assert.Equal( (byte)170, ByteSpanParser.Parse<byte>( ToByteSpan( "0XAA" ) ) );
    }

    /// <summary>
    /// 测试解析为 byte?
    /// </summary>
    [Fact]
    public void TestParse_NullableByte() {
        // 空白类输入
        Assert.Null( ByteSpanParser.Parse<byte?>( ToByteSpan( "" ) ) );
        Assert.Null( ByteSpanParser.Parse<byte?>( ToByteSpan( "   " ) ) );
        Assert.Null( ByteSpanParser.Parse<byte?>( ToByteSpan( "\t" ) ) );
        Assert.Null( ByteSpanParser.Parse<byte?>( ToByteSpan( "\n" ) ) );

        // 非法文本、乱码
        Assert.Null( ByteSpanParser.Parse<byte?>( ToByteSpan( "abc" ) ) );
        Assert.Null( ByteSpanParser.Parse<byte?>( ToByteSpan( "12a3" ) ) );
        Assert.Null( ByteSpanParser.Parse<byte?>( ToByteSpan( "xx0xFFyy" ) ) );

        // 数值越界
        Assert.Null( ByteSpanParser.Parse<byte?>( ToByteSpan( "256" ) ) );
        Assert.Null( ByteSpanParser.Parse<byte?>( ToByteSpan( "-1" ) ) );
        Assert.Null( ByteSpanParser.Parse<byte?>( ToByteSpan( "9999" ) ) );
        Assert.Null( ByteSpanParser.Parse<byte?>( ToByteSpan( "0x100" ) ) );

        // 不完整十六进制
        Assert.Null( ByteSpanParser.Parse<byte?>( ToByteSpan( "0x" ) ) );
        Assert.Null( ByteSpanParser.Parse<byte?>( ToByteSpan( "0X" ) ) );
        Assert.Null( ByteSpanParser.Parse<byte?>( ToByteSpan( "0xgg" ) ) );

        // 带前后空格合法数字
        Assert.Equal( (byte?)123, ByteSpanParser.Parse<byte?>( ToByteSpan( " 123 " ) ) );
        Assert.Equal( (byte?)16, ByteSpanParser.Parse<byte?>( ToByteSpan( " 0x10 " ) ) );

        // 合法十进制极值
        Assert.Equal( (byte?)0, ByteSpanParser.Parse<byte?>( ToByteSpan( "0" ) ) );
        Assert.Equal( (byte?)123, ByteSpanParser.Parse<byte?>( ToByteSpan( "123" ) ) );
        Assert.Equal( (byte?)12, ByteSpanParser.Parse<byte?>( ToByteSpan( "12.3" ) ) );
        Assert.Equal( (byte?)255, ByteSpanParser.Parse<byte?>( ToByteSpan( "255" ) ) );

        // 合法十六进制大小写
        Assert.Equal( (byte?)16, ByteSpanParser.Parse<byte?>( ToByteSpan( "0x10" ) ) );
        Assert.Equal( (byte?)255, ByteSpanParser.Parse<byte?>( ToByteSpan( "0xFF" ) ) );
        Assert.Equal( (byte?)10, ByteSpanParser.Parse<byte?>( ToByteSpan( "0xa" ) ) );
        Assert.Equal( (byte?)15, ByteSpanParser.Parse<byte?>( ToByteSpan( "0X0F" ) ) );
        Assert.Equal( (byte?)170, ByteSpanParser.Parse<byte?>( ToByteSpan( "0XAA" ) ) );
    }

    /// <summary>
    /// 测试解析为 short
    /// </summary>
    [Fact]
    public void TestParse_Short() {
        // 空白类输入
        Assert.Equal( (short)0, ByteSpanParser.Parse<short>( ToByteSpan( "" ) ) );
        Assert.Equal( (short)0, ByteSpanParser.Parse<short>( ToByteSpan( " " ) ) );
        Assert.Equal( (short)0, ByteSpanParser.Parse<short>( ToByteSpan( "\t" ) ) );
        Assert.Equal( (short)0, ByteSpanParser.Parse<short>( ToByteSpan( "\n" ) ) );

        // 非法文本、乱码、十六进制全部不支持
        Assert.Equal( (short)0, ByteSpanParser.Parse<short>( ToByteSpan( "abc" ) ) );
        Assert.Equal( (short)0, ByteSpanParser.Parse<short>( ToByteSpan( "12a3" ) ) );
        Assert.Equal( (short)0, ByteSpanParser.Parse<short>( ToByteSpan( "xx0xFFyy" ) ) );
        Assert.Equal( (short)16, ByteSpanParser.Parse<short>( ToByteSpan( "0x10" ) ) );
        Assert.Equal( (short)32767, ByteSpanParser.Parse<short>( ToByteSpan( "0X7FFF" ) ) );
        Assert.Equal( short.MinValue, ByteSpanParser.Parse<short>( ToByteSpan( "0x8000" ) ) );
        Assert.Equal( (short)0, ByteSpanParser.Parse<short>( ToByteSpan( "0x" ) ) );
        Assert.Equal( (short)0, ByteSpanParser.Parse<short>( ToByteSpan( "0X" ) ) );
        Assert.Equal( (short)0, ByteSpanParser.Parse<short>( ToByteSpan( "0xgg" ) ) );

        // 数值越界
        Assert.Equal( (short)0, ByteSpanParser.Parse<short>( ToByteSpan( "32768" ) ) );
        Assert.Equal( (short)0, ByteSpanParser.Parse<short>( ToByteSpan( "-32769" ) ) );
        Assert.Equal( (short)0, ByteSpanParser.Parse<short>( ToByteSpan( "999999" ) ) );

        // 带前后空格合法数字
        Assert.Equal( (short)1234, ByteSpanParser.Parse<short>( ToByteSpan( " 1234 " ) ) );
        Assert.Equal( (short)123, ByteSpanParser.Parse<short>( ToByteSpan( " 123.4 " ) ) );
        Assert.Equal( (short)-600, ByteSpanParser.Parse<short>( ToByteSpan( " -600 " ) ) );

        // 合法十进制极值
        Assert.Equal( (short)0, ByteSpanParser.Parse<short>( ToByteSpan( "0" ) ) );
        Assert.Equal( (short)1234, ByteSpanParser.Parse<short>( ToByteSpan( "1234" ) ) );
        Assert.Equal( (short)123, ByteSpanParser.Parse<short>( ToByteSpan( "123.4" ) ) );
        Assert.Equal( short.MaxValue, ByteSpanParser.Parse<short>( ToByteSpan( "32767" ) ) );
        Assert.Equal( short.MinValue, ByteSpanParser.Parse<short>( ToByteSpan( "-32768" ) ) );
        Assert.Equal( (short)-500, ByteSpanParser.Parse<short>( ToByteSpan( "-500" ) ) );
    }

    /// <summary>
    /// 测试解析为 short?
    /// </summary>
    [Fact]
    public void TestParse_NullableShort() {
        // 空白类输入
        Assert.Null( ByteSpanParser.Parse<short?>( ToByteSpan( "" ) ) );
        Assert.Null( ByteSpanParser.Parse<short?>( ToByteSpan( "   " ) ) );
        Assert.Null( ByteSpanParser.Parse<short?>( ToByteSpan( "\t" ) ) );
        Assert.Null( ByteSpanParser.Parse<short?>( ToByteSpan( "\n" ) ) );

        // 非法文本、乱码、十六进制全部不支持
        Assert.Null( ByteSpanParser.Parse<short?>( ToByteSpan( "abc" ) ) );
        Assert.Null( ByteSpanParser.Parse<short?>( ToByteSpan( "12a3" ) ) );
        Assert.Null( ByteSpanParser.Parse<short?>( ToByteSpan( "xx0xFFyy" ) ) );
        Assert.Equal( (short?)16, ByteSpanParser.Parse<short?>( ToByteSpan( "0x10" ) ) );
        Assert.Equal( (short?)32767, ByteSpanParser.Parse<short?>( ToByteSpan( "0X7FFF" ) ) );
        Assert.Equal( (short?)short.MinValue, ByteSpanParser.Parse<short?>( ToByteSpan( "0x8000" ) ) );
        Assert.Null( ByteSpanParser.Parse<short?>( ToByteSpan( "0x" ) ) );
        Assert.Null( ByteSpanParser.Parse<short?>( ToByteSpan( "0X" ) ) );
        Assert.Null( ByteSpanParser.Parse<short?>( ToByteSpan( "0xgg" ) ) );

        // 数值越界
        Assert.Null( ByteSpanParser.Parse<short?>( ToByteSpan( "32768" ) ) );
        Assert.Null( ByteSpanParser.Parse<short?>( ToByteSpan( "-32769" ) ) );
        Assert.Null( ByteSpanParser.Parse<short?>( ToByteSpan( "999999" ) ) );

        // 带前后空格合法数字
        Assert.Equal( (short?)1234, ByteSpanParser.Parse<short?>( ToByteSpan( " 1234 " ) ) );
        Assert.Equal( (short?)123, ByteSpanParser.Parse<short?>( ToByteSpan( " 123.4 " ) ) );
        Assert.Equal( (short?)-600, ByteSpanParser.Parse<short?>( ToByteSpan( " -600 " ) ) );

        // 合法十进制极值
        Assert.Equal( (short?)0, ByteSpanParser.Parse<short?>( ToByteSpan( "0" ) ) );
        Assert.Equal( (short?)1234, ByteSpanParser.Parse<short?>( ToByteSpan( "1234" ) ) );
        Assert.Equal( short.MaxValue, ByteSpanParser.Parse<short?>( ToByteSpan( "32767" ) ) );
        Assert.Equal( short.MinValue, ByteSpanParser.Parse<short?>( ToByteSpan( "-32768" ) ) );
        Assert.Equal( (short?)-500, ByteSpanParser.Parse<short?>( ToByteSpan( "-500" ) ) );
    }

    /// <summary>
    /// 测试解析为 ushort
    /// </summary>
    [Fact]
    public void TestParse_UShort() {
        // 空白类输入
        Assert.Equal( (ushort)0, ByteSpanParser.Parse<ushort>( ToByteSpan( "" ) ) );
        Assert.Equal( (ushort)0, ByteSpanParser.Parse<ushort>( ToByteSpan( " " ) ) );
        Assert.Equal( (ushort)0, ByteSpanParser.Parse<ushort>( ToByteSpan( "\t" ) ) );
        Assert.Equal( (ushort)0, ByteSpanParser.Parse<ushort>( ToByteSpan( "\n" ) ) );

        // 非法文本、乱码
        Assert.Equal( (ushort)0, ByteSpanParser.Parse<ushort>( ToByteSpan( "abc" ) ) );
        Assert.Equal( (ushort)0, ByteSpanParser.Parse<ushort>( ToByteSpan( "12a3" ) ) );
        Assert.Equal( (ushort)0, ByteSpanParser.Parse<ushort>( ToByteSpan( "xx0xFFyy" ) ) );

        // 数值越界
        Assert.Equal( (ushort)0, ByteSpanParser.Parse<ushort>( ToByteSpan( "65536" ) ) );
        Assert.Equal( (ushort)0, ByteSpanParser.Parse<ushort>( ToByteSpan( "-1" ) ) );
        Assert.Equal( (ushort)0, ByteSpanParser.Parse<ushort>( ToByteSpan( "999999" ) ) );
        Assert.Equal( (ushort)0, ByteSpanParser.Parse<ushort>( ToByteSpan( "0x10000" ) ) );

        // 不完整/非法十六进制
        Assert.Equal( (ushort)0, ByteSpanParser.Parse<ushort>( ToByteSpan( "0x" ) ) );
        Assert.Equal( (ushort)0, ByteSpanParser.Parse<ushort>( ToByteSpan( "0X" ) ) );
        Assert.Equal( (ushort)0, ByteSpanParser.Parse<ushort>( ToByteSpan( "0xgg" ) ) );

        // 带前后空格合法数字
        Assert.Equal( (ushort)1234, ByteSpanParser.Parse<ushort>( ToByteSpan( " 1234 " ) ) );
        Assert.Equal( (ushort)16, ByteSpanParser.Parse<ushort>( ToByteSpan( " 0x10 " ) ) );

        // 合法十进制极值
        Assert.Equal( (ushort)0, ByteSpanParser.Parse<ushort>( ToByteSpan( "0" ) ) );
        Assert.Equal( (ushort)1234, ByteSpanParser.Parse<ushort>( ToByteSpan( "1234" ) ) );
        Assert.Equal( (ushort)123, ByteSpanParser.Parse<ushort>( ToByteSpan( "123.4" ) ) );
        Assert.Equal( ushort.MaxValue, ByteSpanParser.Parse<ushort>( ToByteSpan( "65535" ) ) );

        // 合法十六进制大小写
        Assert.Equal( (ushort)16, ByteSpanParser.Parse<ushort>( ToByteSpan( "0x10" ) ) );
        Assert.Equal( (ushort)65535, ByteSpanParser.Parse<ushort>( ToByteSpan( "0xFFFF" ) ) );
        Assert.Equal( (ushort)10, ByteSpanParser.Parse<ushort>( ToByteSpan( "0xa" ) ) );
        Assert.Equal( (ushort)15, ByteSpanParser.Parse<ushort>( ToByteSpan( "0X0F" ) ) );
        Assert.Equal( (ushort)43690, ByteSpanParser.Parse<ushort>( ToByteSpan( "0XAAAA" ) ) );
    }

    /// <summary>
    /// 测试解析为 ushort?
    /// </summary>
    [Fact]
    public void TestParse_NullableUShort() {
        // 空白类输入
        Assert.Null( ByteSpanParser.Parse<ushort?>( ToByteSpan( "" ) ) );
        Assert.Null( ByteSpanParser.Parse<ushort?>( ToByteSpan( "   " ) ) );
        Assert.Null( ByteSpanParser.Parse<ushort?>( ToByteSpan( "\t" ) ) );
        Assert.Null( ByteSpanParser.Parse<ushort?>( ToByteSpan( "\n" ) ) );

        // 非法文本、乱码
        Assert.Null( ByteSpanParser.Parse<ushort?>( ToByteSpan( "abc" ) ) );
        Assert.Null( ByteSpanParser.Parse<ushort?>( ToByteSpan( "12a3" ) ) );
        Assert.Null( ByteSpanParser.Parse<ushort?>( ToByteSpan( "xx0xFFyy" ) ) );

        // 数值越界
        Assert.Null( ByteSpanParser.Parse<ushort?>( ToByteSpan( "65536" ) ) );
        Assert.Null( ByteSpanParser.Parse<ushort?>( ToByteSpan( "-1" ) ) );
        Assert.Null( ByteSpanParser.Parse<ushort?>( ToByteSpan( "999999" ) ) );
        Assert.Null( ByteSpanParser.Parse<ushort?>( ToByteSpan( "0x10000" ) ) );

        // 不完整/非法十六进制
        Assert.Null( ByteSpanParser.Parse<ushort?>( ToByteSpan( "0x" ) ) );
        Assert.Null( ByteSpanParser.Parse<ushort?>( ToByteSpan( "0X" ) ) );
        Assert.Null( ByteSpanParser.Parse<ushort?>( ToByteSpan( "0xgg" ) ) );

        // 带前后空格合法数字
        Assert.Equal( (ushort?)1234, ByteSpanParser.Parse<ushort?>( ToByteSpan( " 1234 " ) ) );
        Assert.Equal( (ushort?)123, ByteSpanParser.Parse<ushort?>( ToByteSpan( " 123.4 " ) ) );
        Assert.Equal( (ushort?)16, ByteSpanParser.Parse<ushort?>( ToByteSpan( " 0x10 " ) ) );

        // 合法十进制极值
        Assert.Equal( (ushort?)0, ByteSpanParser.Parse<ushort?>( ToByteSpan( "0" ) ) );
        Assert.Equal( (ushort?)1234, ByteSpanParser.Parse<ushort?>( ToByteSpan( "1234" ) ) );
        Assert.Equal( ushort.MaxValue, ByteSpanParser.Parse<ushort?>( ToByteSpan( "65535" ) ) );

        // 合法十六进制大小写
        Assert.Equal( (ushort?)16, ByteSpanParser.Parse<ushort?>( ToByteSpan( "0x10" ) ) );
        Assert.Equal( (ushort?)65535, ByteSpanParser.Parse<ushort?>( ToByteSpan( "0xFFFF" ) ) );
        Assert.Equal( (ushort?)10, ByteSpanParser.Parse<ushort?>( ToByteSpan( "0xa" ) ) );
        Assert.Equal( (ushort?)15, ByteSpanParser.Parse<ushort?>( ToByteSpan( "0X0F" ) ) );
        Assert.Equal( (ushort?)43690, ByteSpanParser.Parse<ushort?>( ToByteSpan( "0XAAAA" ) ) );
    }

    /// <summary>
    /// 测试解析为 int
    /// </summary>
    [Fact]
    public void TestParse_Int() {
        // 空白类输入
        Assert.Equal( 0, ByteSpanParser.Parse<int>( ToByteSpan( "" ) ) );
        Assert.Equal( 0, ByteSpanParser.Parse<int>( ToByteSpan( " " ) ) );
        Assert.Equal( 0, ByteSpanParser.Parse<int>( ToByteSpan( "\t" ) ) );
        Assert.Equal( 0, ByteSpanParser.Parse<int>( ToByteSpan( "\n" ) ) );

        // 非法文本、乱码
        Assert.Equal( 0, ByteSpanParser.Parse<int>( ToByteSpan( "abc" ) ) );
        Assert.Equal( 0, ByteSpanParser.Parse<int>( ToByteSpan( "12a3" ) ) );
        Assert.Equal( 0, ByteSpanParser.Parse<int>( ToByteSpan( "xx0xFFyy" ) ) );

        // 数值越界
        Assert.Equal( 0, ByteSpanParser.Parse<int>( ToByteSpan( "2147483648" ) ) );
        Assert.Equal( 0, ByteSpanParser.Parse<int>( ToByteSpan( "-2147483649" ) ) );
        Assert.Equal( 0, ByteSpanParser.Parse<int>( ToByteSpan( "0x800000000" ) ) );

        // 不完整十六进制
        Assert.Equal( 0, ByteSpanParser.Parse<int>( ToByteSpan( "0x" ) ) );
        Assert.Equal( 0, ByteSpanParser.Parse<int>( ToByteSpan( "0X" ) ) );
        Assert.Equal( 0, ByteSpanParser.Parse<int>( ToByteSpan( "0xgg" ) ) );

        // 带前后空格合法数字
        Assert.Equal( 123, ByteSpanParser.Parse<int>( ToByteSpan( " 123 " ) ) );
        Assert.Equal( 16, ByteSpanParser.Parse<int>( ToByteSpan( " 0x10 " ) ) );
        Assert.Equal( -50, ByteSpanParser.Parse<int>( ToByteSpan( " -50 " ) ) );

        // 合法十进制极值
        Assert.Equal( 0, ByteSpanParser.Parse<int>( ToByteSpan( "0" ) ) );
        Assert.Equal( 123, ByteSpanParser.Parse<int>( ToByteSpan( "123" ) ) );
        Assert.Equal( 12, ByteSpanParser.Parse<int>( ToByteSpan( "12.3" ) ) );
        Assert.Equal( 2147483647, ByteSpanParser.Parse<int>( ToByteSpan( "2147483647" ) ) );
        Assert.Equal( -2147483648, ByteSpanParser.Parse<int>( ToByteSpan( "-2147483648" ) ) );
        Assert.Equal( -100, ByteSpanParser.Parse<int>( ToByteSpan( "-100" ) ) );

        // 合法十六进制大小写
        Assert.Equal( 16, ByteSpanParser.Parse<int>( ToByteSpan( "0x10" ) ) );
        Assert.Equal( 255, ByteSpanParser.Parse<int>( ToByteSpan( "0xFF" ) ) );
        Assert.Equal( 10, ByteSpanParser.Parse<int>( ToByteSpan( "0xa" ) ) );
        Assert.Equal( 15, ByteSpanParser.Parse<int>( ToByteSpan( "0X0F" ) ) );
        Assert.Equal( 170, ByteSpanParser.Parse<int>( ToByteSpan( "0XAA" ) ) );
        Assert.Equal( int.MaxValue, ByteSpanParser.Parse<int>( ToByteSpan( "0x7FFFFFFF" ) ) );
    }

    /// <summary>
    /// 测试解析为 int?
    /// </summary>
    [Fact]
    public void TestParse_NullableInt() {
        // 空白类输入
        Assert.Null( ByteSpanParser.Parse<int?>( ToByteSpan( "" ) ) );
        Assert.Null( ByteSpanParser.Parse<int?>( ToByteSpan( "   " ) ) );
        Assert.Null( ByteSpanParser.Parse<int?>( ToByteSpan( "\t" ) ) );
        Assert.Null( ByteSpanParser.Parse<int?>( ToByteSpan( "\n" ) ) );

        // 非法文本、乱码
        Assert.Null( ByteSpanParser.Parse<int?>( ToByteSpan( "abc" ) ) );
        Assert.Null( ByteSpanParser.Parse<int?>( ToByteSpan( "12a3" ) ) );
        Assert.Null( ByteSpanParser.Parse<int?>( ToByteSpan( "xx0xFFyy" ) ) );

        // 数值越界
        Assert.Null( ByteSpanParser.Parse<int?>( ToByteSpan( "2147483648" ) ) );
        Assert.Null( ByteSpanParser.Parse<int?>( ToByteSpan( "-2147483649" ) ) );
        Assert.Null( ByteSpanParser.Parse<int?>( ToByteSpan( "0x800000000" ) ) );

        // 不完整十六进制
        Assert.Null( ByteSpanParser.Parse<int?>( ToByteSpan( "0x" ) ) );
        Assert.Null( ByteSpanParser.Parse<int?>( ToByteSpan( "0X" ) ) );
        Assert.Null( ByteSpanParser.Parse<int?>( ToByteSpan( "0xgg" ) ) );

        // 带前后空格合法数字
        Assert.Equal( 123, ByteSpanParser.Parse<int?>( ToByteSpan( " 123 " ) ) );
        Assert.Equal( 16, ByteSpanParser.Parse<int?>( ToByteSpan( " 0x10 " ) ) );
        Assert.Equal( -50, ByteSpanParser.Parse<int?>( ToByteSpan( " -50 " ) ) );

        // 合法十进制极值
        Assert.Equal( 0, ByteSpanParser.Parse<int?>( ToByteSpan( "0" ) ) );
        Assert.Equal( 123, ByteSpanParser.Parse<int?>( ToByteSpan( "123" ) ) );
        Assert.Equal( 12, ByteSpanParser.Parse<int?>( ToByteSpan( "12.3" ) ) );
        Assert.Equal( 2147483647, ByteSpanParser.Parse<int?>( ToByteSpan( "2147483647" ) ) );
        Assert.Equal( -2147483648, ByteSpanParser.Parse<int?>( ToByteSpan( "-2147483648" ) ) );
        Assert.Equal( -100, ByteSpanParser.Parse<int?>( ToByteSpan( "-100" ) ) );

        // 合法十六进制大小写
        Assert.Equal( 16, ByteSpanParser.Parse<int?>( ToByteSpan( "0x10" ) ) );
        Assert.Equal( 255, ByteSpanParser.Parse<int?>( ToByteSpan( "0xFF" ) ) );
        Assert.Equal( 10, ByteSpanParser.Parse<int?>( ToByteSpan( "0xa" ) ) );
        Assert.Equal( 15, ByteSpanParser.Parse<int?>( ToByteSpan( "0X0F" ) ) );
        Assert.Equal( 170, ByteSpanParser.Parse<int?>( ToByteSpan( "0XAA" ) ) );
        Assert.Equal( int.MaxValue, ByteSpanParser.Parse<int?>( ToByteSpan( "0x7FFFFFFF" ) ) );
    }

    /// <summary>
    /// 测试解析为 uint
    /// </summary>
    [Fact]
    public void TestParse_UInt() {
        // 空白类输入
        Assert.Equal( (uint)0, ByteSpanParser.Parse<uint>( ToByteSpan( "" ) ) );
        Assert.Equal( (uint)0, ByteSpanParser.Parse<uint>( ToByteSpan( " " ) ) );
        Assert.Equal( (uint)0, ByteSpanParser.Parse<uint>( ToByteSpan( "\t" ) ) );
        Assert.Equal( (uint)0, ByteSpanParser.Parse<uint>( ToByteSpan( "\n" ) ) );

        // 非法文本、乱码
        Assert.Equal( (uint)0, ByteSpanParser.Parse<uint>( ToByteSpan( "abc" ) ) );
        Assert.Equal( (uint)0, ByteSpanParser.Parse<uint>( ToByteSpan( "12a3" ) ) );
        Assert.Equal( (uint)0, ByteSpanParser.Parse<uint>( ToByteSpan( "xx0xFFyy" ) ) );

        // 数值越界
        Assert.Equal( (uint)0, ByteSpanParser.Parse<uint>( ToByteSpan( "4294967296" ) ) );
        Assert.Equal( (uint)0, ByteSpanParser.Parse<uint>( ToByteSpan( "-1" ) ) );
        Assert.Equal( (uint)0, ByteSpanParser.Parse<uint>( ToByteSpan( "9999999999" ) ) );
        Assert.Equal( (uint)0, ByteSpanParser.Parse<uint>( ToByteSpan( "0x100000000" ) ) );

        // 不完整十六进制、非法十六进制字符
        Assert.Equal( (uint)0, ByteSpanParser.Parse<uint>( ToByteSpan( "0x" ) ) );
        Assert.Equal( (uint)0, ByteSpanParser.Parse<uint>( ToByteSpan( "0X" ) ) );
        Assert.Equal( (uint)0, ByteSpanParser.Parse<uint>( ToByteSpan( "0xgg" ) ) );

        // 带前后空格合法数字
        Assert.Equal( (uint)12345, ByteSpanParser.Parse<uint>( ToByteSpan( " 12345 " ) ) );
        Assert.Equal( (uint)16, ByteSpanParser.Parse<uint>( ToByteSpan( " 0x10 " ) ) );

        // 合法十进制极值
        Assert.Equal( (uint)0, ByteSpanParser.Parse<uint>( ToByteSpan( "0" ) ) );
        Assert.Equal( (uint)12345, ByteSpanParser.Parse<uint>( ToByteSpan( "12345" ) ) );
        Assert.Equal( (uint)123, ByteSpanParser.Parse<uint>( ToByteSpan( "123.45" ) ) );
        Assert.Equal( uint.MaxValue, ByteSpanParser.Parse<uint>( ToByteSpan( "4294967295" ) ) );

        // 合法十六进制大小写
        Assert.Equal( (uint)16, ByteSpanParser.Parse<uint>( ToByteSpan( "0x10" ) ) );
        Assert.Equal( uint.MaxValue, ByteSpanParser.Parse<uint>( ToByteSpan( "0xFFFFFFFF" ) ) );
        Assert.Equal( (uint)10, ByteSpanParser.Parse<uint>( ToByteSpan( "0xa" ) ) );
        Assert.Equal( (uint)15, ByteSpanParser.Parse<uint>( ToByteSpan( "0X0F" ) ) );
        Assert.Equal( (uint)43690, ByteSpanParser.Parse<uint>( ToByteSpan( "0XAAAA" ) ) );
    }

    /// <summary>
    /// 测试解析为 uint?
    /// </summary>
    [Fact]
    public void TestParse_NullableUInt() {
        // 空白类输入
        Assert.Null( ByteSpanParser.Parse<uint?>( ToByteSpan( "" ) ) );
        Assert.Null( ByteSpanParser.Parse<uint?>( ToByteSpan( "   " ) ) );
        Assert.Null( ByteSpanParser.Parse<uint?>( ToByteSpan( "\t" ) ) );
        Assert.Null( ByteSpanParser.Parse<uint?>( ToByteSpan( "\n" ) ) );

        // 非法文本、乱码
        Assert.Null( ByteSpanParser.Parse<uint?>( ToByteSpan( "abc" ) ) );
        Assert.Null( ByteSpanParser.Parse<uint?>( ToByteSpan( "12a3" ) ) );
        Assert.Null( ByteSpanParser.Parse<uint?>( ToByteSpan( "xx0xFFyy" ) ) );

        // 数值越界
        Assert.Null( ByteSpanParser.Parse<uint?>( ToByteSpan( "4294967296" ) ) );
        Assert.Null( ByteSpanParser.Parse<uint?>( ToByteSpan( "-1" ) ) );
        Assert.Null( ByteSpanParser.Parse<uint?>( ToByteSpan( "9999999999" ) ) );
        Assert.Null( ByteSpanParser.Parse<uint?>( ToByteSpan( "0x100000000" ) ) );

        // 不完整十六进制、非法十六进制字符
        Assert.Null( ByteSpanParser.Parse<uint?>( ToByteSpan( "0x" ) ) );
        Assert.Null( ByteSpanParser.Parse<uint?>( ToByteSpan( "0X" ) ) );
        Assert.Null( ByteSpanParser.Parse<uint?>( ToByteSpan( "0xgg" ) ) );

        // 带前后空格合法数字
        Assert.Equal( (uint?)12345, ByteSpanParser.Parse<uint?>( ToByteSpan( " 12345 " ) ) );
        Assert.Equal( (uint?)16, ByteSpanParser.Parse<uint?>( ToByteSpan( " 0x10 " ) ) );

        // 合法十进制
        Assert.Equal( (uint?)0, ByteSpanParser.Parse<uint?>( ToByteSpan( "0" ) ) );
        Assert.Equal( (uint?)12345, ByteSpanParser.Parse<uint?>( ToByteSpan( "12345" ) ) );
        Assert.Equal( (uint?)123, ByteSpanParser.Parse<uint?>( ToByteSpan( "123.45" ) ) );
        Assert.Equal( uint.MaxValue, ByteSpanParser.Parse<uint?>( ToByteSpan( "4294967295" ) ) );

        // 合法十六进制大小写
        Assert.Equal( (uint?)16, ByteSpanParser.Parse<uint?>( ToByteSpan( "0x10" ) ) );
        Assert.Equal( uint.MaxValue, ByteSpanParser.Parse<uint?>( ToByteSpan( "0xFFFFFFFF" ) ) );
        Assert.Equal( (uint?)10, ByteSpanParser.Parse<uint?>( ToByteSpan( "0xa" ) ) );
        Assert.Equal( (uint?)15, ByteSpanParser.Parse<uint?>( ToByteSpan( "0X0F" ) ) );
        Assert.Equal( (uint?)43690, ByteSpanParser.Parse<uint?>( ToByteSpan( "0XAAAA" ) ) );
    }

    /// <summary>
    /// 测试解析为 long
    /// </summary>
    [Fact]
    public void TestParse_Long() {
        // 空白类输入
        Assert.Equal( 0L, ByteSpanParser.Parse<long>( ToByteSpan( "" ) ) );
        Assert.Equal( 0L, ByteSpanParser.Parse<long>( ToByteSpan( " " ) ) );
        Assert.Equal( 0L, ByteSpanParser.Parse<long>( ToByteSpan( "\t" ) ) );
        Assert.Equal( 0L, ByteSpanParser.Parse<long>( ToByteSpan( "\n" ) ) );

        // 非法文本、乱码
        Assert.Equal( 0L, ByteSpanParser.Parse<long>( ToByteSpan( "abc" ) ) );
        Assert.Equal( 0L, ByteSpanParser.Parse<long>( ToByteSpan( "12a3" ) ) );
        Assert.Equal( 0L, ByteSpanParser.Parse<long>( ToByteSpan( "xx0xFFyy" ) ) );

        // 数值越界
        Assert.Equal( 0L, ByteSpanParser.Parse<long>( ToByteSpan( "9223372036854775808" ) ) );
        Assert.Equal( 0L, ByteSpanParser.Parse<long>( ToByteSpan( "-9223372036854775809" ) ) );
        Assert.Equal( 0L, ByteSpanParser.Parse<long>( ToByteSpan( "0x80000000000000000" ) ) );

        // 不完整十六进制
        Assert.Equal( 0L, ByteSpanParser.Parse<long>( ToByteSpan( "0x" ) ) );
        Assert.Equal( 0L, ByteSpanParser.Parse<long>( ToByteSpan( "0X" ) ) );
        Assert.Equal( 0L, ByteSpanParser.Parse<long>( ToByteSpan( "0xgg" ) ) );

        // 带前后空格合法数字
        Assert.Equal( 123L, ByteSpanParser.Parse<long>( ToByteSpan( " 123 " ) ) );
        Assert.Equal( 16L, ByteSpanParser.Parse<long>( ToByteSpan( " 0x10 " ) ) );
        Assert.Equal( -50L, ByteSpanParser.Parse<long>( ToByteSpan( " -50 " ) ) );

        // 合法十进制
        Assert.Equal( 0L, ByteSpanParser.Parse<long>( ToByteSpan( "0" ) ) );
        Assert.Equal( 123L, ByteSpanParser.Parse<long>( ToByteSpan( "123" ) ) );
        Assert.Equal( 12L, ByteSpanParser.Parse<long>( ToByteSpan( "12.3" ) ) );
        Assert.Equal( long.MaxValue, ByteSpanParser.Parse<long>( ToByteSpan( "9223372036854775807" ) ) );
        Assert.Equal( long.MinValue, ByteSpanParser.Parse<long>( ToByteSpan( "-9223372036854775808" ) ) );
        Assert.Equal( -100000L, ByteSpanParser.Parse<long>( ToByteSpan( "-100000" ) ) );

        // 合法十六进制大小写
        Assert.Equal( 16L, ByteSpanParser.Parse<long>( ToByteSpan( "0x10" ) ) );
        Assert.Equal( 255L, ByteSpanParser.Parse<long>( ToByteSpan( "0xFF" ) ) );
        Assert.Equal( 10L, ByteSpanParser.Parse<long>( ToByteSpan( "0xa" ) ) );
        Assert.Equal( 15L, ByteSpanParser.Parse<long>( ToByteSpan( "0X0F" ) ) );
        Assert.Equal( 170L, ByteSpanParser.Parse<long>( ToByteSpan( "0XAA" ) ) );
        Assert.Equal( long.MaxValue, ByteSpanParser.Parse<long>( ToByteSpan( "0x7FFFFFFFFFFFFFFF" ) ) );
    }

    /// <summary>
    /// 测试解析为 long?
    /// </summary>
    [Fact]
    public void TestParse_NullableLong() {
        // 空白类输入
        Assert.Null( ByteSpanParser.Parse<long?>( ToByteSpan( "" ) ) );
        Assert.Null( ByteSpanParser.Parse<long?>( ToByteSpan( "   " ) ) );
        Assert.Null( ByteSpanParser.Parse<long?>( ToByteSpan( "\t" ) ) );
        Assert.Null( ByteSpanParser.Parse<long?>( ToByteSpan( "\n" ) ) );

        // 非法文本、乱码
        Assert.Null( ByteSpanParser.Parse<long?>( ToByteSpan( "abc" ) ) );
        Assert.Null( ByteSpanParser.Parse<long?>( ToByteSpan( "12a3" ) ) );
        Assert.Null( ByteSpanParser.Parse<long?>( ToByteSpan( "xx0xFFyy" ) ) );

        // 数值越界
        Assert.Null( ByteSpanParser.Parse<long?>( ToByteSpan( "9223372036854775808" ) ) );
        Assert.Null( ByteSpanParser.Parse<long?>( ToByteSpan( "-9223372036854775809" ) ) );
        Assert.Null( ByteSpanParser.Parse<long?>( ToByteSpan( "0x80000000000000000" ) ) );

        // 不完整十六进制
        Assert.Null( ByteSpanParser.Parse<long?>( ToByteSpan( "0x" ) ) );
        Assert.Null( ByteSpanParser.Parse<long?>( ToByteSpan( "0X" ) ) );
        Assert.Null( ByteSpanParser.Parse<long?>( ToByteSpan( "0xgg" ) ) );

        // 带前后空格合法数字
        Assert.Equal( 123L, ByteSpanParser.Parse<long?>( ToByteSpan( " 123 " ) ) );
        Assert.Equal( 16L, ByteSpanParser.Parse<long?>( ToByteSpan( " 0x10 " ) ) );
        Assert.Equal( -50L, ByteSpanParser.Parse<long?>( ToByteSpan( " -50 " ) ) );

        // 合法十进制极值
        Assert.Equal( 0L, ByteSpanParser.Parse<long?>( ToByteSpan( "0" ) ) );
        Assert.Equal( 123L, ByteSpanParser.Parse<long?>( ToByteSpan( "123" ) ) );
        Assert.Equal( 12L, ByteSpanParser.Parse<long?>( ToByteSpan( "12.3" ) ) );
        Assert.Equal( long.MaxValue, ByteSpanParser.Parse<long?>( ToByteSpan( "9223372036854775807" ) ) );
        Assert.Equal( long.MinValue, ByteSpanParser.Parse<long?>( ToByteSpan( "-9223372036854775808" ) ) );
        Assert.Equal( -100000L, ByteSpanParser.Parse<long?>( ToByteSpan( "-100000" ) ) );

        // 合法十六进制大小写
        Assert.Equal( 16L, ByteSpanParser.Parse<long?>( ToByteSpan( "0x10" ) ) );
        Assert.Equal( 255L, ByteSpanParser.Parse<long?>( ToByteSpan( "0xFF" ) ) );
        Assert.Equal( 10L, ByteSpanParser.Parse<long?>( ToByteSpan( "0xa" ) ) );
        Assert.Equal( 15L, ByteSpanParser.Parse<long?>( ToByteSpan( "0X0F" ) ) );
        Assert.Equal( 170L, ByteSpanParser.Parse<long?>( ToByteSpan( "0XAA" ) ) );
        Assert.Equal( long.MaxValue, ByteSpanParser.Parse<long?>( ToByteSpan( "0x7FFFFFFFFFFFFFFF" ) ) );
    }

    /// <summary>
    /// 测试解析为 ulong
    /// </summary>
    [Fact]
    public void TestParse_ULong() {
        // 空白类输入
        Assert.Equal( (ulong)0, ByteSpanParser.Parse<ulong>( ToByteSpan( "" ) ) );
        Assert.Equal( (ulong)0, ByteSpanParser.Parse<ulong>( ToByteSpan( " " ) ) );
        Assert.Equal( (ulong)0, ByteSpanParser.Parse<ulong>( ToByteSpan( "\t" ) ) );
        Assert.Equal( (ulong)0, ByteSpanParser.Parse<ulong>( ToByteSpan( "\n" ) ) );

        // 非法文本、乱码
        Assert.Equal( (ulong)0, ByteSpanParser.Parse<ulong>( ToByteSpan( "abc" ) ) );
        Assert.Equal( (ulong)0, ByteSpanParser.Parse<ulong>( ToByteSpan( "12a3" ) ) );
        Assert.Equal( (ulong)0, ByteSpanParser.Parse<ulong>( ToByteSpan( "xx0xFFyy" ) ) );

        // 数值越界
        Assert.Equal( (ulong)0, ByteSpanParser.Parse<ulong>( ToByteSpan( "18446744073709551616" ) ) );
        Assert.Equal( (ulong)0, ByteSpanParser.Parse<ulong>( ToByteSpan( "-1" ) ) );
        Assert.Equal( (ulong)0, ByteSpanParser.Parse<ulong>( ToByteSpan( "0x10000000000000000" ) ) );

        // 不完整十六进制、非法十六进制字符
        Assert.Equal( (ulong)0, ByteSpanParser.Parse<ulong>( ToByteSpan( "0x" ) ) );
        Assert.Equal( (ulong)0, ByteSpanParser.Parse<ulong>( ToByteSpan( "0X" ) ) );
        Assert.Equal( (ulong)0, ByteSpanParser.Parse<ulong>( ToByteSpan( "0xgg" ) ) );

        // 带前后空格合法数字
        Assert.Equal( (ulong)123456, ByteSpanParser.Parse<ulong>( ToByteSpan( " 123456 " ) ) );
        Assert.Equal( (ulong)16, ByteSpanParser.Parse<ulong>( ToByteSpan( " 0x10 " ) ) );

        // 合法十进制极值
        Assert.Equal( (ulong)0, ByteSpanParser.Parse<ulong>( ToByteSpan( "0" ) ) );
        Assert.Equal( (ulong)123456, ByteSpanParser.Parse<ulong>( ToByteSpan( "123456" ) ) );
        Assert.Equal( (ulong)1234, ByteSpanParser.Parse<ulong>( ToByteSpan( "1234.56" ) ) );
        Assert.Equal( ulong.MaxValue, ByteSpanParser.Parse<ulong>( ToByteSpan( "18446744073709551615" ) ) );

        // 合法十六进制大小写
        Assert.Equal( (ulong)16, ByteSpanParser.Parse<ulong>( ToByteSpan( "0x10" ) ) );
        Assert.Equal( ulong.MaxValue, ByteSpanParser.Parse<ulong>( ToByteSpan( "0xFFFFFFFFFFFFFFFF" ) ) );
        Assert.Equal( (ulong)10, ByteSpanParser.Parse<ulong>( ToByteSpan( "0xa" ) ) );
        Assert.Equal( (ulong)15, ByteSpanParser.Parse<ulong>( ToByteSpan( "0X0F" ) ) );
        Assert.Equal( (ulong)43690, ByteSpanParser.Parse<ulong>( ToByteSpan( "0XAAAA" ) ) );
    }

    /// <summary>
    /// 测试解析为 ulong?
    /// </summary>
    [Fact]
    public void TestParse_NullableULong() {
        // 空白类输入
        Assert.Null( ByteSpanParser.Parse<ulong?>( ToByteSpan( "" ) ) );
        Assert.Null( ByteSpanParser.Parse<ulong?>( ToByteSpan( "   " ) ) );
        Assert.Null( ByteSpanParser.Parse<ulong?>( ToByteSpan( "\t" ) ) );
        Assert.Null( ByteSpanParser.Parse<ulong?>( ToByteSpan( "\n" ) ) );

        // 非法文本、乱码
        Assert.Null( ByteSpanParser.Parse<ulong?>( ToByteSpan( "abc" ) ) );
        Assert.Null( ByteSpanParser.Parse<ulong?>( ToByteSpan( "12a3" ) ) );
        Assert.Null( ByteSpanParser.Parse<ulong?>( ToByteSpan( "xx0xFFyy" ) ) );

        // 数值越界
        Assert.Null( ByteSpanParser.Parse<ulong?>( ToByteSpan( "18446744073709551616" ) ) );
        Assert.Null( ByteSpanParser.Parse<ulong?>( ToByteSpan( "-1" ) ) );
        Assert.Null( ByteSpanParser.Parse<ulong?>( ToByteSpan( "0x10000000000000000" ) ) );

        // 不完整十六进制、非法十六进制字符
        Assert.Null( ByteSpanParser.Parse<ulong?>( ToByteSpan( "0x" ) ) );
        Assert.Null( ByteSpanParser.Parse<ulong?>( ToByteSpan( "0X" ) ) );
        Assert.Null( ByteSpanParser.Parse<ulong?>( ToByteSpan( "0xgg" ) ) );

        // 带前后空格合法数字
        Assert.Equal( (ulong?)123456, ByteSpanParser.Parse<ulong?>( ToByteSpan( " 123456 " ) ) );
        Assert.Equal( (ulong?)16, ByteSpanParser.Parse<ulong?>( ToByteSpan( " 0x10 " ) ) );

        // 合法十进制极值
        Assert.Equal( (ulong?)0, ByteSpanParser.Parse<ulong?>( ToByteSpan( "0" ) ) );
        Assert.Equal( (ulong?)123456, ByteSpanParser.Parse<ulong?>( ToByteSpan( "123456" ) ) );
        Assert.Equal( (ulong?)1234, ByteSpanParser.Parse<ulong?>( ToByteSpan( "1234.56" ) ) );
        Assert.Equal( ulong.MaxValue, ByteSpanParser.Parse<ulong?>( ToByteSpan( "18446744073709551615" ) ) );

        // 合法十六进制大小写
        Assert.Equal( (ulong?)16, ByteSpanParser.Parse<ulong?>( ToByteSpan( "0x10" ) ) );
        Assert.Equal( ulong.MaxValue, ByteSpanParser.Parse<ulong?>( ToByteSpan( "0xFFFFFFFFFFFFFFFF" ) ) );
        Assert.Equal( (ulong?)10, ByteSpanParser.Parse<ulong?>( ToByteSpan( "0xa" ) ) );
        Assert.Equal( (ulong?)15, ByteSpanParser.Parse<ulong?>( ToByteSpan( "0X0F" ) ) );
        Assert.Equal( (ulong?)43690, ByteSpanParser.Parse<ulong?>( ToByteSpan( "0XAAAA" ) ) );
    }

    /// <summary>
    /// 测试解析为 float
    /// </summary>
    [Fact]
    public void TestParse_Float() {
        // 空白类输入
        Assert.Equal( 0f, ByteSpanParser.Parse<float>( ToByteSpan( "" ) ) );
        Assert.Equal( 0f, ByteSpanParser.Parse<float>( ToByteSpan( " " ) ) );
        Assert.Equal( 0f, ByteSpanParser.Parse<float>( ToByteSpan( "\t" ) ) );
        Assert.Equal( 0f, ByteSpanParser.Parse<float>( ToByteSpan( "\n" ) ) );

        // 非法文本、乱码
        Assert.Equal( 0f, ByteSpanParser.Parse<float>( ToByteSpan( "abc" ) ) );
        Assert.Equal( 0f, ByteSpanParser.Parse<float>( ToByteSpan( "12a3.45" ) ) );
        Assert.Equal( 0f, ByteSpanParser.Parse<float>( ToByteSpan( "xx12.34yy" ) ) );
        Assert.Equal( 0f, ByteSpanParser.Parse<float>( ToByteSpan( "0xFF" ) ) );
        Assert.Equal( 0f, ByteSpanParser.Parse<float>( ToByteSpan( "0x10" ) ) );

        // 残缺数字、非法格式
        Assert.Equal( 0f, ByteSpanParser.Parse<float>( ToByteSpan( "." ) ) );
        Assert.Equal( 0f, ByteSpanParser.Parse<float>( ToByteSpan( "-.5x" ) ) );
        Assert.Equal( 0f, ByteSpanParser.Parse<float>( ToByteSpan( "5.6.7" ) ) );

        // 带前后空格合法数字
        Assert.Equal( 123.45f, ByteSpanParser.Parse<float>( ToByteSpan( " 123.45 " ) ) );
        Assert.Equal( -0.6f, ByteSpanParser.Parse<float>( ToByteSpan( " -0.6 " ) ) );

        // 合法浮点数值
        Assert.Equal( 0f, ByteSpanParser.Parse<float>( ToByteSpan( "0" ) ) );
        Assert.Equal( 0.0f, ByteSpanParser.Parse<float>( ToByteSpan( "0.0" ) ) );
        Assert.Equal( 123.456f, ByteSpanParser.Parse<float>( ToByteSpan( "123.456" ) ) );
        Assert.Equal( -99.99f, ByteSpanParser.Parse<float>( ToByteSpan( "-99.99" ) ) );
        Assert.Equal( float.MaxValue, ByteSpanParser.Parse<float>( ToByteSpan( "3.4028235E+38" ) ) );
        Assert.Equal( float.MinValue, ByteSpanParser.Parse<float>( ToByteSpan( "-3.4028235E+38" ) ) );
        Assert.Equal( 0.0001f, ByteSpanParser.Parse<float>( ToByteSpan( "0.0001" ) ) );
    }

    /// <summary>
    /// 测试解析为 float?
    /// </summary>
    [Fact]
    public void TestParse_NullableFloat() {
        // 空白类输入
        Assert.Null( ByteSpanParser.Parse<float?>( ToByteSpan( "" ) ) );
        Assert.Null( ByteSpanParser.Parse<float?>( ToByteSpan( "   " ) ) );
        Assert.Null( ByteSpanParser.Parse<float?>( ToByteSpan( "\t" ) ) );
        Assert.Null( ByteSpanParser.Parse<float?>( ToByteSpan( "\n" ) ) );

        // 非法文本、乱码
        Assert.Null( ByteSpanParser.Parse<float?>( ToByteSpan( "abc" ) ) );
        Assert.Null( ByteSpanParser.Parse<float?>( ToByteSpan( "12a3.45" ) ) );
        Assert.Null( ByteSpanParser.Parse<float?>( ToByteSpan( "xx12.34yy" ) ) );

        // 残缺数字、非法格式
        Assert.Null( ByteSpanParser.Parse<float?>( ToByteSpan( "." ) ) );
        Assert.Null( ByteSpanParser.Parse<float?>( ToByteSpan( "-.5x" ) ) );
        Assert.Null( ByteSpanParser.Parse<float?>( ToByteSpan( "5.6.7" ) ) );

        // 带前后空格合法数字
        Assert.Equal( 123.45f, ByteSpanParser.Parse<float?>( ToByteSpan( " 123.45 " ) ) );
        Assert.Equal( -0.6f, ByteSpanParser.Parse<float?>( ToByteSpan( " -0.6 " ) ) );

        // 合法浮点数值
        Assert.Equal( 0f, ByteSpanParser.Parse<float?>( ToByteSpan( "0" ) ) );
        Assert.Equal( 0.0f, ByteSpanParser.Parse<float?>( ToByteSpan( "0.0" ) ) );
        Assert.Equal( 123.456f, ByteSpanParser.Parse<float?>( ToByteSpan( "123.456" ) ) );
        Assert.Equal( -99.99f, ByteSpanParser.Parse<float?>( ToByteSpan( "-99.99" ) ) );
        Assert.Equal( float.MaxValue, ByteSpanParser.Parse<float?>( ToByteSpan( "3.4028235E+38" ) ) );
        Assert.Equal( float.MinValue, ByteSpanParser.Parse<float?>( ToByteSpan( "-3.4028235E+38" ) ) );
        Assert.Equal( 0.0001f, ByteSpanParser.Parse<float?>( ToByteSpan( "0.0001" ) ) );
    }

    /// <summary>
    /// 测试解析为 double
    /// </summary>
    [Fact]
    public void TestParse_Double() {
        // 空白类输入
        Assert.Equal( 0d, ByteSpanParser.Parse<double>( ToByteSpan( "" ) ) );
        Assert.Equal( 0d, ByteSpanParser.Parse<double>( ToByteSpan( " " ) ) );
        Assert.Equal( 0d, ByteSpanParser.Parse<double>( ToByteSpan( "\t" ) ) );
        Assert.Equal( 0d, ByteSpanParser.Parse<double>( ToByteSpan( "\n" ) ) );

        // 非法文本、乱码
        Assert.Equal( 0d, ByteSpanParser.Parse<double>( ToByteSpan( "abc" ) ) );
        Assert.Equal( 0d, ByteSpanParser.Parse<double>( ToByteSpan( "12a3.45" ) ) );
        Assert.Equal( 0d, ByteSpanParser.Parse<double>( ToByteSpan( "xx12.34yy" ) ) );
        Assert.Equal( 0d, ByteSpanParser.Parse<double>( ToByteSpan( "0x10" ) ) );

        // 残缺非法浮点格式
        Assert.Equal( 0d, ByteSpanParser.Parse<double>( ToByteSpan( "." ) ) );
        Assert.Equal( 0d, ByteSpanParser.Parse<double>( ToByteSpan( "-.5x" ) ) );
        Assert.Equal( 0d, ByteSpanParser.Parse<double>( ToByteSpan( "5.6.7" ) ) );

        // 带前后空格合法数字
        Assert.Equal( 123.45d, ByteSpanParser.Parse<double>( ToByteSpan( " 123.45 " ) ) );
        Assert.Equal( -0.6d, ByteSpanParser.Parse<double>( ToByteSpan( " -0.6 " ) ) );

        // 合法浮点数值、极值
        Assert.Equal( 0d, ByteSpanParser.Parse<double>( ToByteSpan( "0" ) ) );
        Assert.Equal( 0.0d, ByteSpanParser.Parse<double>( ToByteSpan( "0.0" ) ) );
        Assert.Equal( 123.456789d, ByteSpanParser.Parse<double>( ToByteSpan( "123.456789" ) ) );
        Assert.Equal( -999.999d, ByteSpanParser.Parse<double>( ToByteSpan( "-999.999" ) ) );
        Assert.Equal( double.MaxValue, ByteSpanParser.Parse<double>( ToByteSpan( "1.7976931348623157E+308" ) ) );
        Assert.Equal( double.MinValue, ByteSpanParser.Parse<double>( ToByteSpan( "-1.7976931348623157E+308" ) ) );
        Assert.Equal( 0.0000001d, ByteSpanParser.Parse<double>( ToByteSpan( "0.0000001" ) ) );
        Assert.Equal( 1.23E5d, ByteSpanParser.Parse<double>( ToByteSpan( "1.23E5" ) ) );
        Assert.Equal( -4.56E-3d, ByteSpanParser.Parse<double>( ToByteSpan( "-4.56E-3" ) ) );
    }

    /// <summary>
    /// 测试解析为 double?
    /// </summary>
    [Fact]
    public void TestParse_NullableDouble() {
        // 空白类输入
        Assert.Null( ByteSpanParser.Parse<double?>( ToByteSpan( "" ) ) );
        Assert.Null( ByteSpanParser.Parse<double?>( ToByteSpan( "   " ) ) );
        Assert.Null( ByteSpanParser.Parse<double?>( ToByteSpan( "\t" ) ) );
        Assert.Null( ByteSpanParser.Parse<double?>( ToByteSpan( "\n" ) ) );

        // 非法文本、乱码
        Assert.Null( ByteSpanParser.Parse<double?>( ToByteSpan( "abc" ) ) );
        Assert.Null( ByteSpanParser.Parse<double?>( ToByteSpan( "12a3.45" ) ) );
        Assert.Null( ByteSpanParser.Parse<double?>( ToByteSpan( "xx12.34yy" ) ) );

        // 残缺非法浮点格式
        Assert.Null( ByteSpanParser.Parse<double?>( ToByteSpan( "." ) ) );
        Assert.Null( ByteSpanParser.Parse<double?>( ToByteSpan( "-.5x" ) ) );
        Assert.Null( ByteSpanParser.Parse<double?>( ToByteSpan( "5.6.7" ) ) );

        // 带前后空格合法数字
        Assert.Equal( 123.45d, ByteSpanParser.Parse<double?>( ToByteSpan( " 123.45 " ) ) );
        Assert.Equal( -0.6d, ByteSpanParser.Parse<double?>( ToByteSpan( " -0.6 " ) ) );

        // 合法浮点数值、极值
        Assert.Equal( 0d, ByteSpanParser.Parse<double?>( ToByteSpan( "0" ) ) );
        Assert.Equal( 0.0d, ByteSpanParser.Parse<double?>( ToByteSpan( "0.0" ) ) );
        Assert.Equal( 123.456789d, ByteSpanParser.Parse<double?>( ToByteSpan( "123.456789" ) ) );
        Assert.Equal( -999.999d, ByteSpanParser.Parse<double?>( ToByteSpan( "-999.999" ) ) );
        Assert.Equal( double.MaxValue, ByteSpanParser.Parse<double?>( ToByteSpan( "1.7976931348623157E+308" ) ) );
        Assert.Equal( double.MinValue, ByteSpanParser.Parse<double?>( ToByteSpan( "-1.7976931348623157E+308" ) ) );
        Assert.Equal( 0.0000001d, ByteSpanParser.Parse<double?>( ToByteSpan( "0.0000001" ) ) );
        Assert.Equal( 1.23E5d, ByteSpanParser.Parse<double?>( ToByteSpan( "1.23E5" ) ) );
        Assert.Equal( -4.56E-3d, ByteSpanParser.Parse<double?>( ToByteSpan( "-4.56E-3" ) ) );
    }

    /// <summary>
    /// 测试解析为 decimal
    /// </summary>
    [Fact]
    public void TestParse_Decimal() {
        // 空白类输入
        Assert.Equal( 0m, ByteSpanParser.Parse<decimal>( ToByteSpan( "" ) ) );
        Assert.Equal( 0m, ByteSpanParser.Parse<decimal>( ToByteSpan( " " ) ) );
        Assert.Equal( 0m, ByteSpanParser.Parse<decimal>( ToByteSpan( "\t" ) ) );
        Assert.Equal( 0m, ByteSpanParser.Parse<decimal>( ToByteSpan( "\n" ) ) );

        // 非法文本、乱码、十六进制不支持
        Assert.Equal( 0m, ByteSpanParser.Parse<decimal>( ToByteSpan( "abc" ) ) );
        Assert.Equal( 0m, ByteSpanParser.Parse<decimal>( ToByteSpan( "12a3.45" ) ) );
        Assert.Equal( 0m, ByteSpanParser.Parse<decimal>( ToByteSpan( "xx12.34yy" ) ) );
        Assert.Equal( 0m, ByteSpanParser.Parse<decimal>( ToByteSpan( "0xFF" ) ) );
        Assert.Equal( 0m, ByteSpanParser.Parse<decimal>( ToByteSpan( "0x10" ) ) );
        Assert.Equal( 0m, ByteSpanParser.Parse<decimal>( ToByteSpan( "." ) ) );
        Assert.Equal( 0m, ByteSpanParser.Parse<decimal>( ToByteSpan( "-.5x" ) ) );
        Assert.Equal( 0m, ByteSpanParser.Parse<decimal>( ToByteSpan( "5.6.7" ) ) );
        Assert.Equal( 0m, ByteSpanParser.Parse<decimal>( ToByteSpan( "1.23E5" ) ) );

        // 带前后空格合法数字
        Assert.Equal( 123.45m, ByteSpanParser.Parse<decimal>( ToByteSpan( " 123.45 " ) ) );
        Assert.Equal( -0.6m, ByteSpanParser.Parse<decimal>( ToByteSpan( " -0.6 " ) ) );

        // 合法小数、正负常规数值
        Assert.Equal( 0m, ByteSpanParser.Parse<decimal>( ToByteSpan( "0" ) ) );
        Assert.Equal( 0.0m, ByteSpanParser.Parse<decimal>( ToByteSpan( "0.0" ) ) );
        Assert.Equal( 123.456789m, ByteSpanParser.Parse<decimal>( ToByteSpan( "123.456789" ) ) );
        Assert.Equal( -999.999m, ByteSpanParser.Parse<decimal>( ToByteSpan( "-999.999" ) ) );
        Assert.Equal( 1234.56m, ByteSpanParser.Parse<decimal>( ToByteSpan( "1,234.56" ) ) );
        Assert.Equal( 0.0000001m, ByteSpanParser.Parse<decimal>( ToByteSpan( "0.0000001" ) ) );
    }

    /// <summary>
    /// 测试解析为 decimal?
    /// </summary>
    [Fact]
    public void TestParse_NullableDecimal() {
        // 空白类输入
        Assert.Null( ByteSpanParser.Parse<decimal?>( ToByteSpan( "" ) ) );
        Assert.Null( ByteSpanParser.Parse<decimal?>( ToByteSpan( "   " ) ) );
        Assert.Null( ByteSpanParser.Parse<decimal?>( ToByteSpan( "\t" ) ) );
        Assert.Null( ByteSpanParser.Parse<decimal?>( ToByteSpan( "\n" ) ) );

        // 非法文本、乱码、十六进制不支持
        Assert.Null( ByteSpanParser.Parse<decimal?>( ToByteSpan( "abc" ) ) );
        Assert.Null( ByteSpanParser.Parse<decimal?>( ToByteSpan( "12a3.45" ) ) );
        Assert.Null( ByteSpanParser.Parse<decimal?>( ToByteSpan( "xx12.34yy" ) ) );
        Assert.Null( ByteSpanParser.Parse<decimal?>( ToByteSpan( "0xFF" ) ) );
        Assert.Null( ByteSpanParser.Parse<decimal?>( ToByteSpan( "0x10" ) ) );
        Assert.Null( ByteSpanParser.Parse<decimal?>( ToByteSpan( "." ) ) );
        Assert.Null( ByteSpanParser.Parse<decimal?>( ToByteSpan( "-.5x" ) ) );
        Assert.Null( ByteSpanParser.Parse<decimal?>( ToByteSpan( "5.6.7" ) ) );
        Assert.Null( ByteSpanParser.Parse<decimal?>( ToByteSpan( "1.23E5" ) ) );

        // 带前后空格合法数字
        Assert.Equal( 123.45m, ByteSpanParser.Parse<decimal?>( ToByteSpan( " 123.45 " ) ) );
        Assert.Equal( -0.6m, ByteSpanParser.Parse<decimal?>( ToByteSpan( " -0.6 " ) ) );

        // 合法小数、正负常规数值
        Assert.Equal( 0m, ByteSpanParser.Parse<decimal?>( ToByteSpan( "0" ) ) );
        Assert.Equal( 0.0m, ByteSpanParser.Parse<decimal?>( ToByteSpan( "0.0" ) ) );
        Assert.Equal( 123.456789m, ByteSpanParser.Parse<decimal?>( ToByteSpan( "123.456789" ) ) );
        Assert.Equal( -999.999m, ByteSpanParser.Parse<decimal?>( ToByteSpan( "-999.999" ) ) );
        Assert.Equal( 0.0000001m, ByteSpanParser.Parse<decimal?>( ToByteSpan( "0.0000001" ) ) );
        Assert.Equal( 1234.56m, ByteSpanParser.Parse<decimal?>( ToByteSpan( "1,234.56" ) ) );
    }

    /// <summary>
    /// 测试解析为 char
    /// </summary>
    [Fact]
    public void TestParse_Char() {
        // 空白类输入
        Assert.Equal( default, ByteSpanParser.Parse<char>( ToByteSpan( "" ) ) );
        Assert.Equal( default, ByteSpanParser.Parse<char>( ToByteSpan( "   " ) ) );

        // 长度不等于1的文本解析失败
        Assert.Equal( default, ByteSpanParser.Parse<char>( ToByteSpan( "ab" ) ) );
        Assert.Equal( default, ByteSpanParser.Parse<char>( ToByteSpan( "123" ) ) );
        Assert.Equal( default, ByteSpanParser.Parse<char>( ToByteSpan( "0x30" ) ) );

        // 单个合法字符
        Assert.Equal( '0', ByteSpanParser.Parse<char>( ToByteSpan( "0" ) ) );
        Assert.Equal( 'A', ByteSpanParser.Parse<char>( ToByteSpan( "A" ) ) );
        Assert.Equal( 'z', ByteSpanParser.Parse<char>( ToByteSpan( "z" ) ) );
        Assert.Equal( '中', ByteSpanParser.Parse<char>( ToByteSpan( "中" ) ) );
        Assert.Equal( '!', ByteSpanParser.Parse<char>( ToByteSpan( "!" ) ) );
        Assert.Equal( '5', ByteSpanParser.Parse<char>( ToByteSpan( " 5 " ) ) );
    }

    /// <summary>
    /// 测试解析为 char?
    /// </summary>
    [Fact]
    public void TestParse_NullableChar() {
        // 空白类输入
        Assert.Null( ByteSpanParser.Parse<char?>( ToByteSpan( "" ) ) );
        Assert.Null( ByteSpanParser.Parse<char?>( ToByteSpan( "   " ) ) );

        // 长度不等于1的文本解析失败
        Assert.Null( ByteSpanParser.Parse<char?>( ToByteSpan( "ab" ) ) );
        Assert.Null( ByteSpanParser.Parse<char?>( ToByteSpan( "123" ) ) );
        Assert.Null( ByteSpanParser.Parse<char?>( ToByteSpan( "0x30" ) ) );

        // 单个合法字符
        Assert.Equal( '0', ByteSpanParser.Parse<char?>( ToByteSpan( "0" ) ) );
        Assert.Equal( 'A', ByteSpanParser.Parse<char?>( ToByteSpan( "A" ) ) );
        Assert.Equal( 'z', ByteSpanParser.Parse<char?>( ToByteSpan( "z" ) ) );
        Assert.Equal( '中', ByteSpanParser.Parse<char?>( ToByteSpan( "中" ) ) );
        Assert.Equal( '!', ByteSpanParser.Parse<char?>( ToByteSpan( "!" ) ) );
        Assert.Equal( '5', ByteSpanParser.Parse<char?>( ToByteSpan( " 5 " ) ) );
    }

    /// <summary>
    /// 测试解析为 bool
    /// </summary>
    [Fact]
    public void TestParse_Bool() {
        // 空白类输入
        Assert.False( ByteSpanParser.Parse<bool>( ToByteSpan( "" ) ) );
        Assert.False( ByteSpanParser.Parse<bool>( ToByteSpan( "   " ) ) );
        Assert.False( ByteSpanParser.Parse<bool>( ToByteSpan( "\t" ) ) );
        Assert.False( ByteSpanParser.Parse<bool>( ToByteSpan( "\n" ) ) );

        // 非法文本、乱码
        Assert.False( ByteSpanParser.Parse<bool>( ToByteSpan( "abc" ) ) );
        Assert.False( ByteSpanParser.Parse<bool>( ToByteSpan( "123true" ) ) );
        Assert.False( ByteSpanParser.Parse<bool>( ToByteSpan( "tru" ) ) );
        Assert.False( ByteSpanParser.Parse<bool>( ToByteSpan( "fal" ) ) );
        Assert.False( ByteSpanParser.Parse<bool>( ToByteSpan( "0x01" ) ) );

        // 带前后空格合法布尔文本
        Assert.True( ByteSpanParser.Parse<bool>( ToByteSpan( " true " ) ) );
        Assert.True( ByteSpanParser.Parse<bool>( ToByteSpan( " TRUE " ) ) );
        Assert.True( ByteSpanParser.Parse<bool>( ToByteSpan( " TrUe " ) ) );
        Assert.False( ByteSpanParser.Parse<bool>( ToByteSpan( " false " ) ) );
        Assert.False( ByteSpanParser.Parse<bool>( ToByteSpan( " FALSE " ) ) );
        Assert.False( ByteSpanParser.Parse<bool>( ToByteSpan( " FaLsE " ) ) );

        // 标准大小写 true/false
        Assert.True( ByteSpanParser.Parse<bool>( ToByteSpan( "true" ) ) );
        Assert.True( ByteSpanParser.Parse<bool>( ToByteSpan( "TRUE" ) ) );
        Assert.True( ByteSpanParser.Parse<bool>( ToByteSpan( "TrUe" ) ) );
        Assert.False( ByteSpanParser.Parse<bool>( ToByteSpan( "false" ) ) );
        Assert.False( ByteSpanParser.Parse<bool>( ToByteSpan( "FALSE" ) ) );
        Assert.False( ByteSpanParser.Parse<bool>( ToByteSpan( "FaLsE" ) ) );

        // 数字兼容（1=true，0=false，其他数字失败）
        Assert.True( ByteSpanParser.Parse<bool>( ToByteSpan( "1" ) ) );
        Assert.False( ByteSpanParser.Parse<bool>( ToByteSpan( "0" ) ) );
        Assert.False( ByteSpanParser.Parse<bool>( ToByteSpan( "2" ) ) );
        Assert.False( ByteSpanParser.Parse<bool>( ToByteSpan( "-1" ) ) );
        Assert.False( ByteSpanParser.Parse<bool>( ToByteSpan( "100" ) ) );
    }

    /// <summary>
    /// 测试解析为 bool?
    /// </summary>
    [Fact]
    public void TestParse_NullableBool() {
        // 空白类输入
        Assert.Null( ByteSpanParser.Parse<bool?>( ToByteSpan( "" ) ) );
        Assert.Null( ByteSpanParser.Parse<bool?>( ToByteSpan( "   " ) ) );
        Assert.Null( ByteSpanParser.Parse<bool?>( ToByteSpan( "\t" ) ) );
        Assert.Null( ByteSpanParser.Parse<bool?>( ToByteSpan( "\n" ) ) );

        // 非法文本、乱码
        Assert.Null( ByteSpanParser.Parse<bool?>( ToByteSpan( "abc" ) ) );
        Assert.Null( ByteSpanParser.Parse<bool?>( ToByteSpan( "123true" ) ) );
        Assert.Null( ByteSpanParser.Parse<bool?>( ToByteSpan( "tru" ) ) );
        Assert.Null( ByteSpanParser.Parse<bool?>( ToByteSpan( "fal" ) ) );
        Assert.Null( ByteSpanParser.Parse<bool?>( ToByteSpan( "0x01" ) ) );

        // 带前后空格合法布尔文本
        Assert.True( ByteSpanParser.Parse<bool?>( ToByteSpan( " true " ) ) );
        Assert.True( ByteSpanParser.Parse<bool?>( ToByteSpan( " TRUE " ) ) );
        Assert.True( ByteSpanParser.Parse<bool?>( ToByteSpan( " TrUe " ) ) );
        Assert.False( ByteSpanParser.Parse<bool?>( ToByteSpan( " false " ) ) );
        Assert.False( ByteSpanParser.Parse<bool?>( ToByteSpan( " FALSE " ) ) );
        Assert.False( ByteSpanParser.Parse<bool?>( ToByteSpan( " FaLsE " ) ) );

        // 标准大小写 true/false
        Assert.True( ByteSpanParser.Parse<bool?>( ToByteSpan( "true" ) ) );
        Assert.True( ByteSpanParser.Parse<bool?>( ToByteSpan( "TRUE" ) ) );
        Assert.True( ByteSpanParser.Parse<bool?>( ToByteSpan( "TrUe" ) ) );
        Assert.False( ByteSpanParser.Parse<bool?>( ToByteSpan( "false" ) ) );
        Assert.False( ByteSpanParser.Parse<bool?>( ToByteSpan( "FALSE" ) ) );
        Assert.False( ByteSpanParser.Parse<bool?>( ToByteSpan( "FaLsE" ) ) );

        // 数字兼容（1=true，0=false，其他数字失败）
        Assert.True( ByteSpanParser.Parse<bool?>( ToByteSpan( "1" ) ) );
        Assert.False( ByteSpanParser.Parse<bool?>( ToByteSpan( "0" ) ) );
        Assert.Null( ByteSpanParser.Parse<bool?>( ToByteSpan( "2" ) ) );
        Assert.Null( ByteSpanParser.Parse<bool?>( ToByteSpan( "-1" ) ) );
        Assert.Null( ByteSpanParser.Parse<bool?>( ToByteSpan( "100" ) ) );
    }

    /// <summary>
    /// 测试解析为 DateTime
    /// </summary>
    [Fact]
    public void TestParse_DateTime2() {
        Assert.Equal( new DateTime( 2023, 10, 26, 10, 0, 0 ), ByteSpanParser.Parse<DateTime>( ToByteSpan( "20231026100000" ) ) );
        Assert.Equal( new DateTime( 2023, 10, 26 ), ByteSpanParser.Parse<DateTime>( ToByteSpan( "20231026" ) ) );
        Assert.Equal( default, ByteSpanParser.Parse<DateTime>( ToByteSpan( "20230230" ) ) );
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
        Assert.Equal( default, ByteSpanParser.Parse<DateTime>( ToByteSpan( "" ) ) );
        Assert.Equal( default, ByteSpanParser.Parse<DateTime>( ToByteSpan( "   " ) ) );
        Assert.Equal( default, ByteSpanParser.Parse<DateTime>( ToByteSpan( "\t" ) ) );
        Assert.Equal( default, ByteSpanParser.Parse<DateTime>( ToByteSpan( "\n" ) ) );

        // 2. 非法、乱码、错误日期、不合法文本
        Assert.Equal( default, ByteSpanParser.Parse<DateTime>( ToByteSpan( "abc123" ) ) );
        Assert.Equal( default, ByteSpanParser.Parse<DateTime>( ToByteSpan( "2023-13-01" ) ) );
        Assert.Equal( default, ByteSpanParser.Parse<DateTime>( ToByteSpan( "2023-02-30" ) ) );
        Assert.Equal( default, ByteSpanParser.Parse<DateTime>( ToByteSpan( "0x2023" ) ) );
        Assert.Equal( default, ByteSpanParser.Parse<DateTime>( ToByteSpan( "一二三四年十月" ) ) );
        Assert.Equal( default, ByteSpanParser.Parse<DateTime>( ToByteSpan( "2023/10/32" ) ) );

        // 3. 带首尾空格标准格式
        Assert.Equal( baseDt, ByteSpanParser.Parse<DateTime>( ToByteSpan( " 2023-10-26 10:00:00 " ) ) );
        Assert.Equal( baseDateOnly, ByteSpanParser.Parse<DateTime>( ToByteSpan( " 2023-10-26 " ) ) );
        Assert.Equal( dtMs, ByteSpanParser.Parse<DateTime>( ToByteSpan( " 2023-10-26T10:00:00.123 " ) ) );

        // 4. 常规业务分隔符格式
        Assert.Equal( baseDt, ByteSpanParser.Parse<DateTime>( ToByteSpan( "2023-10-26 10:00:00" ) ) );
        Assert.Equal( baseDt, ByteSpanParser.Parse<DateTime>( ToByteSpan( "2023/10/26 10:00:00" ) ) );
        Assert.Equal( baseDt, ByteSpanParser.Parse<DateTime>( ToByteSpan( "2023.10.26 10:00:00" ) ) );
        Assert.Equal( baseDt.Date, ByteSpanParser.Parse<DateTime>( ToByteSpan( "2023-10-26" ) ) );
        Assert.Equal( baseDt.Date, ByteSpanParser.Parse<DateTime>( ToByteSpan( "2023/10/26" ) ) );
        Assert.Equal( new DateTime( 2023, 10, 26, 10, 0, 0 ), ByteSpanParser.Parse<DateTime>( ToByteSpan( "20231026100000" ) ) );
        Assert.Equal( baseDateOnly, ByteSpanParser.Parse<DateTime>( ToByteSpan( "20231026" ) ) );
        Assert.Equal( new DateTime( 2023, 10, 26, 10, 0, 0 ), ByteSpanParser.Parse<DateTime>( ToByteSpan( "2023-10-26 10:00" ) ) );

        // 5. ISO8601 系列（带T、毫秒、UTC Z、时区偏移）
        Assert.Equal( baseDt, ByteSpanParser.Parse<DateTime>( ToByteSpan( "2023-10-26T10:00:00" ) ) );
        Assert.Equal( dtMs, ByteSpanParser.Parse<DateTime>( ToByteSpan( "2023-10-26T10:00:00.123" ) ) );
        Assert.Equal( localFromUtc, ByteSpanParser.Parse<DateTime>( ToByteSpan( "2023-10-26T10:00:00Z" ) ) );
        Assert.Equal( new DateTimeOffset( 2023, 10, 26, 10, 0, 0, TimeSpan.FromHours( 8 ) ).LocalDateTime, ByteSpanParser.Parse<DateTime>( ToByteSpan( "2023-10-26T10:00:00+08:00" ) ) );

        // 6. 英文月份简写格式
        Assert.Equal( baseDateOnly, ByteSpanParser.Parse<DateTime>( ToByteSpan( "Oct 26, 2023" ) ) );

        // 7. 带引号包裹字符串
        Assert.Equal( baseDt, ByteSpanParser.Parse<DateTime>( ToByteSpan( "\"2023-10-26 10:00:00\"" ) ) );
        Assert.Equal( baseDt, ByteSpanParser.Parse<DateTime>( ToByteSpan( "'2023-10-26 10:00:00'" ) ) );

        // 8. Unix 时间戳字符串（秒10位 / 毫秒13位）
        string tsSec = "1698314400";
        string tsMs = "1698314400000";
        Assert.Equal( localFromUtc, ByteSpanParser.Parse<DateTime>( ToByteSpan( tsSec ) ) );
        Assert.Equal( localFromUtc, ByteSpanParser.Parse<DateTime>( ToByteSpan( tsMs ) ) );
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
        Assert.Null( ByteSpanParser.Parse<DateTime?>( ToByteSpan( "" ) ) );
        Assert.Null( ByteSpanParser.Parse<DateTime?>( ToByteSpan( "   " ) ) );
        Assert.Null( ByteSpanParser.Parse<DateTime?>( ToByteSpan( "\t" ) ) );
        Assert.Null( ByteSpanParser.Parse<DateTime?>( ToByteSpan( "\n" ) ) );

        // 2. 非法文本返回 null
        Assert.Null( ByteSpanParser.Parse<DateTime?>( ToByteSpan( "abc123" ) ) );
        Assert.Null( ByteSpanParser.Parse<DateTime?>( ToByteSpan( "2023-13-01" ) ) );
        Assert.Null( ByteSpanParser.Parse<DateTime?>( ToByteSpan( "2023-02-30" ) ) );
        Assert.Null( ByteSpanParser.Parse<DateTime?>( ToByteSpan( "0x2023" ) ) );
        Assert.Null( ByteSpanParser.Parse<DateTime?>( ToByteSpan( "一二三四年十月" ) ) );

        // 3. 带空格合法日期
        Assert.Equal( baseDt, ByteSpanParser.Parse<DateTime?>( ToByteSpan( " 2023-10-26 10:00:00 " ) ) );
        Assert.Equal( baseDateOnly, ByteSpanParser.Parse<DateTime?>( ToByteSpan( " 2023-10-26 " ) ) );

        // 4. 常规分隔符
        Assert.Equal( baseDt, ByteSpanParser.Parse<DateTime?>( ToByteSpan( "2023-10-26 10:00:00" ) ) );
        Assert.Equal( baseDt, ByteSpanParser.Parse<DateTime?>( ToByteSpan( "2023/10/26 10:00:00" ) ) );
        Assert.Equal( baseDt, ByteSpanParser.Parse<DateTime?>( ToByteSpan( "2023.10.26 10:00:00" ) ) );
        Assert.Equal( baseDateOnly, ByteSpanParser.Parse<DateTime?>( ToByteSpan( "2023-10-26" ) ) );
        Assert.Equal( new DateTime( 2023, 10, 26, 10, 0, 0 ), ByteSpanParser.Parse<DateTime?>( ToByteSpan( "20231026100000" ) ) );

        // 5. ISO8601 带毫秒、时区、UTC
        Assert.Equal( baseDt, ByteSpanParser.Parse<DateTime?>( ToByteSpan( "2023-10-26T10:00:00" ) ) );
        Assert.Equal( dtMs, ByteSpanParser.Parse<DateTime?>( ToByteSpan( "2023-10-26T10:00:00.123" ) ) );
        Assert.Equal( localFromUtc, ByteSpanParser.Parse<DateTime?>( ToByteSpan( "2023-10-26T10:00:00Z" ) ) );
        Assert.Equal( new DateTimeOffset( 2023, 10, 26, 10, 0, 0, TimeSpan.FromHours( 8 ) ).LocalDateTime, ByteSpanParser.Parse<DateTime?>( ToByteSpan( "2023-10-26T10:00:00+08:00" ) ) );

        // 6. 英文月份
        Assert.Equal( baseDateOnly, ByteSpanParser.Parse<DateTime?>( ToByteSpan( "Oct 26, 2023" ) ) );

        // 7. 引号包裹
        Assert.Equal( baseDt, ByteSpanParser.Parse<DateTime?>( ToByteSpan( "\"2023-10-26 10:00:00\"" ) ) );
        Assert.Equal( baseDt, ByteSpanParser.Parse<DateTime?>( ToByteSpan( "'2023-10-26 10:00:00'" ) ) );

        // 8. 时间戳字符串
        string tsSec = "1698314400";
        string tsMs = "1698314400000";
        Assert.Equal( localFromUtc, ByteSpanParser.Parse<DateTime?>( ToByteSpan( tsSec ) ) );
        Assert.Equal( localFromUtc, ByteSpanParser.Parse<DateTime?>( ToByteSpan( tsMs ) ) );
    }

    /// <summary>
    /// 测试解析为 Guid
    /// </summary>
    [Fact]
    public void TestParse_Guid() {
        Guid testGuid = new Guid( "6ba7b810-9581-11d1-80b4-00c04fd430c8" );
        string raw = "6ba7b810-9581-11d1-80b4-00c04fd430c8";

        // 空白类输入
        Assert.Equal( Guid.Empty, ByteSpanParser.Parse<Guid>( ToByteSpan( "" ) ) );
        Assert.Equal( Guid.Empty, ByteSpanParser.Parse<Guid>( ToByteSpan( " " ) ) );
        Assert.Equal( Guid.Empty, ByteSpanParser.Parse<Guid>( ToByteSpan( "\t" ) ) );
        Assert.Equal( Guid.Empty, ByteSpanParser.Parse<Guid>( ToByteSpan( "\n" ) ) );

        // 非法文本、乱码、不完整guid
        Assert.Equal( Guid.Empty, ByteSpanParser.Parse<Guid>( ToByteSpan( "abc" ) ) );
        Assert.Equal( Guid.Empty, ByteSpanParser.Parse<Guid>( ToByteSpan( "123456" ) ) );
        Assert.Equal( Guid.Empty, ByteSpanParser.Parse<Guid>( ToByteSpan( "6ba7b810-9581-11d1" ) ) );
        Assert.Equal( Guid.Empty, ByteSpanParser.Parse<Guid>( ToByteSpan( "zzzzzzzz-9581-11d1-80b4-00c04fd430c8" ) ) );
        Assert.Equal( Guid.Empty, ByteSpanParser.Parse<Guid>( ToByteSpan( "0x123456" ) ) );
        Assert.Equal( Guid.Empty, ByteSpanParser.Parse<Guid>( ToByteSpan( "2023-10-26" ) ) );

        // 带前后空格标准格式
        Assert.Equal( testGuid, ByteSpanParser.Parse<Guid>( ToByteSpan( $" {raw} " ) ) );

        // 单/双引号包裹清洗后正常解析
        Assert.Equal( testGuid, ByteSpanParser.Parse<Guid>( ToByteSpan( $"\"{raw}\"" ) ) );
        Assert.Equal( testGuid, ByteSpanParser.Parse<Guid>( ToByteSpan( $"'{raw}'" ) ) );

        // 带大括号格式 {xxx}
        Assert.Equal( testGuid, ByteSpanParser.Parse<Guid>( ToByteSpan( "{6ba7b810-9581-11d1-80b4-00c04fd430c8}" ) ) );
        Assert.Equal( testGuid, ByteSpanParser.Parse<Guid>( ToByteSpan( " {6ba7b810-9581-11d1-80b4-00c04fd430c8} " ) ) );
        Assert.Equal( testGuid, ByteSpanParser.Parse<Guid>( ToByteSpan( "\"{6ba7b810-9581-11d1-80b4-00c04fd430c8}\"" ) ) );

        // 无横杠纯32位十六进制
        Assert.Equal( testGuid, ByteSpanParser.Parse<Guid>( ToByteSpan( "6ba7b810958111d180b400c04fd430c8" ) ) );

        // 全大写 Guid
        Assert.Equal( testGuid, ByteSpanParser.Parse<Guid>( ToByteSpan( "6BA7B810-9581-11D1-80B4-00C04FD430C8" ) ) );

        // 空Guid字符串
        Assert.Equal( Guid.Empty, ByteSpanParser.Parse<Guid>( ToByteSpan( "00000000-0000-0000-0000-000000000000" ) ) );
        Assert.Equal( Guid.Empty, ByteSpanParser.Parse<Guid>( ToByteSpan( "{00000000-0000-0000-0000-000000000000}" ) ) );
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
        Assert.Null( ByteSpanParser.Parse<Guid?>( ToByteSpan( "" ) ) );
        Assert.Null( ByteSpanParser.Parse<Guid?>( ToByteSpan( "   " ) ) );
        Assert.Null( ByteSpanParser.Parse<Guid?>( ToByteSpan( "\t" ) ) );
        Assert.Null( ByteSpanParser.Parse<Guid?>( ToByteSpan( "\n" ) ) );
        Assert.Null( ByteSpanParser.Parse<Guid?>( ToByteSpan( "\r\n" ) ) );

        // 2. 非法、残缺、乱码、长度不匹配返回 null
        Assert.Null( ByteSpanParser.Parse<Guid?>( ToByteSpan( "abc" ) ) );
        Assert.Null( ByteSpanParser.Parse<Guid?>( ToByteSpan( "123456" ) ) );
        Assert.Null( ByteSpanParser.Parse<Guid?>( ToByteSpan( "6ba7b810-9581-11d1" ) ) );
        Assert.Null( ByteSpanParser.Parse<Guid?>( ToByteSpan( "zzzzzzzz-9581-11d1-80b4-00c04fd430c8" ) ) );
        Assert.Null( ByteSpanParser.Parse<Guid?>( ToByteSpan( "0x123456" ) ) );
        Assert.Null( ByteSpanParser.Parse<Guid?>( ToByteSpan( "0x6ba7b810958111d180b400c04fd430c" ) ) );
        Assert.Null( ByteSpanParser.Parse<Guid?>( ToByteSpan( "6ba7b810-9581-11d1-80b4" ) ) );
        Assert.Null( ByteSpanParser.Parse<Guid?>( ToByteSpan( "{{6ba7b810-9581-11d1-80b4-00c04fd430c8}}" ) ) );
        Assert.Null( ByteSpanParser.Parse<Guid?>( ToByteSpan( "(6ba7b810-9581-11d1-80b4-00c04fd430c8}" ) ) );

        // 3. 标准 D 格式（当前代码可通过）
        Assert.Equal( testGuid, ByteSpanParser.Parse<Guid?>( ToByteSpan( rawD ) ) );
        Assert.Equal( testGuid, ByteSpanParser.Parse<Guid?>( ToByteSpan( $" {rawD} " ) ) );
        Assert.Equal( testGuid, ByteSpanParser.Parse<Guid?>( ToByteSpan( $"\t{rawD}\n" ) ) );
        Assert.Equal( testGuid, ByteSpanParser.Parse<Guid?>( ToByteSpan( $"\"{rawD}\"" ) ) );
        Assert.Equal( testGuid, ByteSpanParser.Parse<Guid?>( ToByteSpan( $"'{rawD}'" ) ) );
        Assert.Equal( testGuid, ByteSpanParser.Parse<Guid?>( ToByteSpan( "6BA7B810-9581-11D1-80B4-00C04FD430C8" ) ) );

        // 4. 0x / 0X 32位十六进制（当前代码可通过）
        Assert.Equal( testGuid, ByteSpanParser.Parse<Guid?>( ToByteSpan( raw0x ) ) );
        Assert.Equal( testGuid, ByteSpanParser.Parse<Guid?>( ToByteSpan( raw0xUpper ) ) );
        Assert.Equal( testGuid, ByteSpanParser.Parse<Guid?>( ToByteSpan( $" {raw0x} " ) ) );

        // 5. N 无分隔32位纯十六进制（当前代码失败，预期null≠目标Guid）
        Assert.Equal( testGuid, ByteSpanParser.Parse<Guid?>( ToByteSpan( rawN ) ) );
        Assert.Equal( testGuid, ByteSpanParser.Parse<Guid?>( ToByteSpan( rawN.ToUpper() ) ) );
        Assert.Equal( testGuid, ByteSpanParser.Parse<Guid?>( ToByteSpan( $" {rawN} " ) ) );

        // 6. B 大括号格式 {xxx}（当前代码失败）
        Assert.Equal( testGuid, ByteSpanParser.Parse<Guid?>( ToByteSpan( rawB ) ) );
        Assert.Equal( testGuid, ByteSpanParser.Parse<Guid?>( ToByteSpan( $" {rawB} " ) ) );
        Assert.Equal( testGuid, ByteSpanParser.Parse<Guid?>( ToByteSpan( $"'{rawB}'" ) ) );

        // 7. P 圆括号格式 (xxx)（当前代码失败）
        Assert.Equal( testGuid, ByteSpanParser.Parse<Guid?>( ToByteSpan( rawP ) ) );
        Assert.Equal( testGuid, ByteSpanParser.Parse<Guid?>( ToByteSpan( $" {rawP} " ) ) );

        // 8. 空 Guid 全套格式
        Guid empty = Guid.Empty;
        string emptyD = "00000000-0000-0000-0000-000000000000";
        string emptyB = "{00000000-0000-0000-0000-000000000000}";
        string emptyP = "(00000000-0000-0000-0000-000000000000)";
        string emptyN = "00000000000000000000000000000000";
        string empty0x = "0x00000000000000000000000000000000";

        Assert.Equal( empty, ByteSpanParser.Parse<Guid?>( ToByteSpan( emptyD ) ) );
        Assert.Equal( empty, ByteSpanParser.Parse<Guid?>( ToByteSpan( empty0x ) ) );

        // 空Guid N/B/P 格式（当前代码失败）
        Assert.Equal( empty, ByteSpanParser.Parse<Guid?>( ToByteSpan( emptyN ) ) );
        Assert.Equal( empty, ByteSpanParser.Parse<Guid?>( ToByteSpan( emptyB ) ) );
        Assert.Equal( empty, ByteSpanParser.Parse<Guid?>( ToByteSpan( emptyP ) ) );
        Assert.Equal( empty, ByteSpanParser.Parse<Guid?>( ToByteSpan( $" {emptyN} " ) ) );
    }

    /// <summary>
    /// 测试解析枚举
    /// </summary>
    [Fact]
    public void TestParse_Enum() {
        // 空白输入返回默认值0
        Assert.Equal( TestStatus.None, ByteSpanParser.Parse<TestStatus>( ToByteSpan( "" ) ) );
        Assert.Equal( TestStatus.None, ByteSpanParser.Parse<TestStatus>( ToByteSpan( "   " ) ) );
        Assert.Equal( TestStatus.None, ByteSpanParser.Parse<TestStatus>( ToByteSpan( "\t" ) ) );
        Assert.Equal( TestStatus.None, ByteSpanParser.Parse<TestStatus>( ToByteSpan( "\n" ) ) );

        // 不支持十六进制 0x 前缀
        Assert.Equal( TestStatus.None, ByteSpanParser.Parse<TestStatus>( ToByteSpan( "0x1" ) ) );
        Assert.Equal( TestStatus.None, ByteSpanParser.Parse<TestStatus>( ToByteSpan( "0X2" ) ) );
        Assert.Equal( TestStatus.None, ByteSpanParser.Parse<TestStatus>( ToByteSpan( " 0x03 " ) ) );

        // 非法文本、乱码
        Assert.Equal( TestStatus.None, ByteSpanParser.Parse<TestStatus>( ToByteSpan( "abc123" ) ) );
        Assert.Equal( TestStatus.None, ByteSpanParser.Parse<TestStatus>( ToByteSpan( "TestRun" ) ) );

        // 枚举名称 大小写不敏感
        Assert.Equal( TestStatus.Running, ByteSpanParser.Parse<TestStatus>( ToByteSpan( "Running" ) ) );
        Assert.Equal( TestStatus.Running, ByteSpanParser.Parse<TestStatus>( ToByteSpan( "running" ) ) );
        Assert.Equal( TestStatus.Success, ByteSpanParser.Parse<TestStatus>( ToByteSpan( "SUCCESS" ) ) );
        Assert.Equal( TestStatus.Fail, ByteSpanParser.Parse<TestStatus>( ToByteSpan( "fAiL" ) ) );

        // 带空格、引号包裹
        Assert.Equal( TestStatus.Success, ByteSpanParser.Parse<TestStatus>( ToByteSpan( " Success " ) ) );
        Assert.Equal( TestStatus.Fail, ByteSpanParser.Parse<TestStatus>( ToByteSpan( "\"Fail\"" ) ) );
        Assert.Equal( TestStatus.Running, ByteSpanParser.Parse<TestStatus>( ToByteSpan( "'running'" ) ) );

        // 十进制数字
        Assert.Equal( TestStatus.None, ByteSpanParser.Parse<TestStatus>( ToByteSpan( "0" ) ) );
        Assert.Equal( TestStatus.Running, ByteSpanParser.Parse<TestStatus>( ToByteSpan( "1" ) ) );
        Assert.Equal( TestStatus.Success, ByteSpanParser.Parse<TestStatus>( ToByteSpan( "2" ) ) );
        Assert.Equal( TestStatus.Fail, ByteSpanParser.Parse<TestStatus>( ToByteSpan( "3" ) ) );
        Assert.Equal( TestStatus.Fail, ByteSpanParser.Parse<TestStatus>( ToByteSpan( " 3 " ) ) );

        //未处理无效值
        Assert.Null( ByteSpanParser.Parse<TestStatus?>( ToByteSpan( "44444" ) ) );
    }

    /// <summary>
    /// 测试解析可空枚举 Enum?
    /// </summary>
    [Fact]
    public void TestParse_NullableEnum() {
        // 空白输入返回 null
        Assert.Null( ByteSpanParser.Parse<TestStatus?>( ToByteSpan( "" ) ) );
        Assert.Null( ByteSpanParser.Parse<TestStatus?>( ToByteSpan( "   " ) ) );
        Assert.Null( ByteSpanParser.Parse<TestStatus?>( ToByteSpan( "\t" ) ) );
        Assert.Null( ByteSpanParser.Parse<TestStatus?>( ToByteSpan( "\n" ) ) );

        // 不支持十六进制 0x 前缀
        Assert.Null( ByteSpanParser.Parse<TestStatus?>( ToByteSpan( "0x1" ) ) );
        Assert.Null( ByteSpanParser.Parse<TestStatus?>( ToByteSpan( "0X02" ) ) );

        // 非法文本、乱码返回 null
        Assert.Null( ByteSpanParser.Parse<TestStatus?>( ToByteSpan( "abc123" ) ) );
        Assert.Null( ByteSpanParser.Parse<TestStatus?>( ToByteSpan( "TestRun" ) ) );

        // 枚举名称大小写兼容
        Assert.Equal( TestStatus.Running, ByteSpanParser.Parse<TestStatus?>( ToByteSpan( "Running" ) ) );
        Assert.Equal( TestStatus.Success, ByteSpanParser.Parse<TestStatus?>( ToByteSpan( "success" ) ) );
        Assert.Equal( TestStatus.Fail, ByteSpanParser.Parse<TestStatus?>( ToByteSpan( "FAIL" ) ) );

        // 空格、引号包裹
        Assert.Equal( TestStatus.Fail, ByteSpanParser.Parse<TestStatus?>( ToByteSpan( " Fail " ) ) );
        Assert.Equal( TestStatus.Running, ByteSpanParser.Parse<TestStatus?>( ToByteSpan( "\"running\"" ) ) );
        Assert.Equal( TestStatus.Success, ByteSpanParser.Parse<TestStatus?>( ToByteSpan( "'SUCCESS'" ) ) );

        // 十进制数字
        Assert.Equal( TestStatus.None, ByteSpanParser.Parse<TestStatus?>( ToByteSpan( "0" ) ) );
        Assert.Equal( TestStatus.Running, ByteSpanParser.Parse<TestStatus?>( ToByteSpan( "1" ) ) );
        Assert.Equal( TestStatus.Success, ByteSpanParser.Parse<TestStatus?>( ToByteSpan( "2" ) ) );
        Assert.Equal( TestStatus.Fail, ByteSpanParser.Parse<TestStatus?>( ToByteSpan( " 3 " ) ) );

        //未处理无效值
        Assert.Null( ByteSpanParser.Parse<TestStatus?>( ToByteSpan( "999" ) ) );
    }

    /// <summary>
    /// 测试解析为 TimeSpan
    /// </summary>
    [Fact]
    public void TestParse_TimeSpan() {
        // 空白类输入返回 TimeSpan.Zero
        Assert.Equal( TimeSpan.Zero, ByteSpanParser.Parse<TimeSpan>( ToByteSpan( "" ) ) );
        Assert.Equal( TimeSpan.Zero, ByteSpanParser.Parse<TimeSpan>( ToByteSpan( " " ) ) );
        Assert.Equal( TimeSpan.Zero, ByteSpanParser.Parse<TimeSpan>( ToByteSpan( "\t" ) ) );
        Assert.Equal( TimeSpan.Zero, ByteSpanParser.Parse<TimeSpan>( ToByteSpan( "\n" ) ) );
        // 非法文本、未知单位、缺单位、溢出
        Assert.Equal( TimeSpan.Zero, ByteSpanParser.Parse<TimeSpan>( ToByteSpan( "abc" ) ) );
        Assert.Equal( TimeSpan.Zero, ByteSpanParser.Parse<TimeSpan>( ToByteSpan( "10x" ) ) );
        Assert.Equal( TimeSpan.Zero, ByteSpanParser.Parse<TimeSpan>( ToByteSpan( "1h30" ) ) );
        Assert.Equal( TimeSpan.Zero, ByteSpanParser.Parse<TimeSpan>( ToByteSpan( "999999999999999999d" ) ) );
        // 简易格式单个单位
        Assert.Equal( TimeSpan.FromSeconds( 10 ), ByteSpanParser.Parse<TimeSpan>( ToByteSpan( "10s" ) ) );
        Assert.Equal( TimeSpan.FromMilliseconds( 50 ), ByteSpanParser.Parse<TimeSpan>( ToByteSpan( "50ms" ) ) );
        Assert.Equal( TimeSpan.FromMinutes( 1 ), ByteSpanParser.Parse<TimeSpan>( ToByteSpan( "1m" ) ) );
        Assert.Equal( TimeSpan.FromHours( 1 ), ByteSpanParser.Parse<TimeSpan>( ToByteSpan( "1h" ) ) );
        Assert.Equal( TimeSpan.FromDays( 2 ), ByteSpanParser.Parse<TimeSpan>( ToByteSpan( "2d" ) ) );
        // 组合、小数、正负号、大小写
        Assert.Equal( new TimeSpan( 0, 1, 30, 0 ), ByteSpanParser.Parse<TimeSpan>( ToByteSpan( "1h30m" ) ) );
        Assert.Equal( TimeSpan.FromHours( 1.5 ), ByteSpanParser.Parse<TimeSpan>( ToByteSpan( "1.5h" ) ) );
        Assert.Equal( TimeSpan.FromSeconds( -30 ), ByteSpanParser.Parse<TimeSpan>( ToByteSpan( "-30s" ) ) );
        Assert.Equal( new TimeSpan( 0, -1, -30, 0 ), ByteSpanParser.Parse<TimeSpan>( ToByteSpan( "-1h30m" ) ) );
        Assert.Equal( TimeSpan.FromSeconds( 10 ), ByteSpanParser.Parse<TimeSpan>( ToByteSpan( "10S" ) ) );
        Assert.Equal( new TimeSpan( 0, 1, 30, 0 ), ByteSpanParser.Parse<TimeSpan>( ToByteSpan( "1H30M" ) ) );
        // 空格、引号包裹
        Assert.Equal( TimeSpan.FromSeconds( 10 ), ByteSpanParser.Parse<TimeSpan>( ToByteSpan( " 10s " ) ) );
        Assert.Equal( TimeSpan.FromSeconds( 10 ), ByteSpanParser.Parse<TimeSpan>( ToByteSpan( "\"10s\"" ) ) );
        // 标准格式回退
        Assert.Equal( new TimeSpan( 0, 1, 30, 0 ), ByteSpanParser.Parse<TimeSpan>( ToByteSpan( "1:30" ) ) );
        Assert.Equal( TimeSpan.FromDays( 10 ), ByteSpanParser.Parse<TimeSpan>( ToByteSpan( "10" ) ) );
    }

    /// <summary>
    /// 测试解析为 TimeSpan?
    /// </summary>
    [Fact]
    public void TestParse_NullableTimeSpan() {
        // 空白输入返回 null
        Assert.Null( ByteSpanParser.Parse<TimeSpan?>( ToByteSpan( "" ) ) );
        Assert.Null( ByteSpanParser.Parse<TimeSpan?>( ToByteSpan( "   " ) ) );
        Assert.Null( ByteSpanParser.Parse<TimeSpan?>( ToByteSpan( "\t" ) ) );
        Assert.Null( ByteSpanParser.Parse<TimeSpan?>( ToByteSpan( "\n" ) ) );
        // 非法输入返回 null
        Assert.Null( ByteSpanParser.Parse<TimeSpan?>( ToByteSpan( "abc" ) ) );
        Assert.Null( ByteSpanParser.Parse<TimeSpan?>( ToByteSpan( "10x" ) ) );
        Assert.Null( ByteSpanParser.Parse<TimeSpan?>( ToByteSpan( "1h30" ) ) );
        Assert.Null( ByteSpanParser.Parse<TimeSpan?>( ToByteSpan( "999999999999999999d" ) ) );
        // 简易格式
        Assert.Equal( TimeSpan.FromSeconds( 10 ), ByteSpanParser.Parse<TimeSpan?>( ToByteSpan( "10s" ) ) );
        Assert.Equal( TimeSpan.FromMilliseconds( 50 ), ByteSpanParser.Parse<TimeSpan?>( ToByteSpan( "50ms" ) ) );
        Assert.Equal( new TimeSpan( 0, 1, 30, 0 ), ByteSpanParser.Parse<TimeSpan?>( ToByteSpan( "1h30m" ) ) );
        Assert.Equal( TimeSpan.FromHours( 1.5 ), ByteSpanParser.Parse<TimeSpan?>( ToByteSpan( "1.5h" ) ) );
        Assert.Equal( new TimeSpan( 0, -1, -30, 0 ), ByteSpanParser.Parse<TimeSpan?>( ToByteSpan( "-1h30m" ) ) );
        // 空格、引号包裹
        Assert.Equal( TimeSpan.FromSeconds( 10 ), ByteSpanParser.Parse<TimeSpan?>( ToByteSpan( " 10s " ) ) );
        Assert.Equal( TimeSpan.FromSeconds( 10 ), ByteSpanParser.Parse<TimeSpan?>( ToByteSpan( "'10s'" ) ) );
        // 标准格式回退
        Assert.Equal( new TimeSpan( 0, 1, 30, 0 ), ByteSpanParser.Parse<TimeSpan?>( ToByteSpan( "1:30" ) ) );
        Assert.Equal( TimeSpan.FromDays( 10 ), ByteSpanParser.Parse<TimeSpan?>( ToByteSpan( "10" ) ) );
    }


    /// <summary>
    /// 测试解析 - object
    /// </summary>
    [Fact]
    public void TestParse_Object() {
        object parsed = ByteSpanParser.Parse<object>( ToByteSpan( "123" ) );
        Assert.IsType<int>( parsed );
        Assert.Equal( 123, parsed );
        Assert.IsType<double>( ByteSpanParser.Parse<object>( ToByteSpan( "1.5" ) ) );
    }
}