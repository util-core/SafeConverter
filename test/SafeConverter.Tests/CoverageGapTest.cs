using System;
using System.Text;
using SafeConverter;
using Xunit;

namespace SafeConverter.Tests;

/// <summary>
/// 低覆盖公开路径补充测试
/// </summary>
public class CoverageGapTest {

    #region BufferConvert TryWrite 泛型

    /// <summary>
    /// 测试 TryWrite&lt;T&gt; 的常用类型分派与边界
    /// </summary>
    [Fact]
    public void TryWriteGeneric_CoversSupportedTypes() {
        byte[] buffer = new byte[32];
        Assert.True( BufferConvert.TryWrite( true, buffer ) );
        Assert.True( BufferConvert.TryWrite( (byte)1, buffer ) );
        Assert.True( BufferConvert.TryWrite( (sbyte)-1, buffer ) );
        Assert.True( BufferConvert.TryWrite( (short)-2, buffer ) );
        Assert.True( BufferConvert.TryWrite( (ushort)2, buffer ) );
        Assert.True( BufferConvert.TryWrite( 3, buffer ) );
        Assert.True( BufferConvert.TryWrite( 4U, buffer ) );
        Assert.True( BufferConvert.TryWrite( 5L, buffer ) );
        Assert.True( BufferConvert.TryWrite( 6UL, buffer ) );
        Assert.True( BufferConvert.TryWrite( 7f, buffer ) );
        Assert.True( BufferConvert.TryWrite( 8d, buffer ) );
        Assert.True( BufferConvert.TryWrite( 9m, buffer ) );
        Assert.True( BufferConvert.TryWrite( 'A', buffer ) );
        Assert.True( BufferConvert.TryWrite( new DateTime( 2023, 1, 1 ), buffer ) );
        Assert.True( BufferConvert.TryWrite( TimeSpan.FromSeconds( 1 ), buffer ) );
        Assert.True( BufferConvert.TryWrite( Guid.NewGuid(), buffer ) );
        Assert.True( BufferConvert.TryWrite( "ab", buffer ) );
        Assert.True( BufferConvert.TryWrite( new byte[] { 1, 2, 3 }, buffer ) );

        Assert.False( BufferConvert.TryWrite( 1, new byte[2] ) );
        Assert.False( BufferConvert.TryWrite( (string)null, buffer ) );
        Assert.False( BufferConvert.TryWrite( new object(), buffer ) );
    }

    #endregion

    #region EnumParser 低覆盖分支

    /// <summary>
    /// 测试非 int 底层枚举的 int 解析与泛型数值解析
    /// </summary>
    [Fact]
    public void EnumParser_TryParseNumericPaths_Work() {
        Assert.True( EnumParser.TryParse<FixLongEnum>( 1, out var intValue ) && intValue == FixLongEnum.Small );
        Assert.True( EnumParser.TryParse<long, FixLongEnum>( long.MaxValue, out var longValue ) && longValue == FixLongEnum.Big );
        Assert.True( EnumParser.TryParse<object, FixLongEnum>( long.MaxValue, out var objectValue ) && objectValue == FixLongEnum.Big );
        Assert.True( EnumParser.TryParse<ulong, FixULongEnum>( ulong.MaxValue, out var ulongValue ) && ulongValue == FixULongEnum.Big );
        Assert.True( EnumParser.TryParse<uint, FixUIntEnum>( 4_000_000_000U, out var uintValue ) && uintValue == FixUIntEnum.Big );
        Assert.True( EnumParser.TryParse<TestColor?, TestColor>( (TestColor?)TestColor.Red, out var nullableDefined ) && nullableDefined == TestColor.Red );
        Assert.False( EnumParser.TryParse<TestColor?, TestColor>( (TestColor?)999, out _ ) );
    }

    /// <summary>
    /// 测试泛型入口的字符串与 null 输入
    /// </summary>
    [Fact]
    public void EnumParser_TryParseGeneric_StringAndNull_Work() {
        Assert.True( EnumParser.TryParse<string, TestColor>( "Green", out var name ) && name == TestColor.Green );
        Assert.True( EnumParser.TryParse<string, TestColor>( "2", out var textValue ) && textValue == TestColor.Green );
        Assert.False( EnumParser.TryParse<string, TestColor>( null, out _ ) );
        Assert.False( EnumParser.TryParse<object, TestColor>( null, out _ ) );
        Assert.False( EnumParser.TryParse<int?, TestColor>( null, out _ ) );
        Assert.False( EnumParser.TryParse<byte?, TestColor>( null, out _ ) );
        Assert.False( EnumParser.TryParse<TestColor?, TestColor>( null, out _ ) );
        Assert.False( EnumParser.TryParse<TestColor?, TestColor?>( null, out _ ) );
        Assert.True( EnumParser.TryParse<TestColor?, TestColor?>( (TestColor?)TestColor.Blue, out var identity ) && identity == TestColor.Blue );
    }

    /// <summary>
    /// 测试文本数值解析:宽值/负值/前导零命中,非纯数字拒绝,
    /// 名称与数值混合组合按位或后校验最终值
    /// </summary>
    [Fact]
    public void EnumParser_TryParse_TextNumeric_Work() {
        Assert.True( EnumParser.TryParse<TestULong>( "18446744073709551615", out var big ) && big == TestULong.Big );
        Assert.True( EnumParser.TryParse<TestSigned>( "-3", out var negative ) && negative == TestSigned.Negative );
        Assert.True( EnumParser.TryParse<TestColor>( "003", out var zeros ) && zeros == TestColor.Blue );
        Assert.False( EnumParser.TryParse<TestColor>( "2abc", out _ ) );
        // 混合组合是相对 BCL 的扩展:名称与数值都可参与位或,最终值仍由定义校验把关
        Assert.True( EnumParser.TryParse<TestFlags>( "1, B", out var mixed ) && mixed == ( TestFlags.A | TestFlags.B ) );
        Assert.False( EnumParser.TryParse<TestColor>( "99", out _ ) );
    }

    /// <summary>
    /// 测试文本数值解析位宽边界:int/long/ulong 逐级提升,超出 64 位拒绝
    /// </summary>
    [Fact]
    public void EnumParser_TryParse_TextNumeric_Boundaries() {
        Assert.True( EnumParser.TryParse<TestColor>( "+3", out var plus ) && plus == TestColor.Blue );
        Assert.True( EnumParser.TryParse<TestSigned>( "-5000000000", out var farNegative ) && farNegative == TestSigned.FarNegative );
        Assert.True( EnumParser.TryParse<TestULong>( "18446744073709551615", out var max ) && max == TestULong.Big );
        Assert.False( EnumParser.TryParse<TestULong>( "18446744073709551616", out _ ) );
        Assert.False( EnumParser.TryParse<TestLong>( "-9223372036854775809", out _ ) );
    }

    #endregion

    #region IgnoreEnumResolverAttribute

    /// <summary>
    /// 测试忽略特性的构造与属性
    /// </summary>
    [Fact]
    public void IgnoreEnumResolverAttribute_Properties_Work() {
        var attribute = new IgnoreEnumResolverAttribute( typeof( FixNonFlags ) ) {
            FullName = "My.Namespace.*",
            AssemblyName = "ThirdParty.*"
        };
        Assert.Equal( typeof( FixNonFlags ), attribute.EnumType );
        Assert.Equal( "My.Namespace.*", attribute.FullName );
        Assert.Equal( "ThirdParty.*", attribute.AssemblyName );
    }

    #endregion

    #region BufferConvert ReadString

    /// <summary>
    /// 测试 ReadString 的编码、索引与计数重载
    /// </summary>
    [Fact]
    public void ReadString_Overloads_Work() {
        byte[] text = Encoding.UTF8.GetBytes( "hello" );
        Assert.Equal( "hello", BufferConvert.ReadString( text ) );
        Assert.Equal( "hello", BufferConvert.ReadString( text, Encoding.UTF8 ) );
        Assert.Equal( "ell", BufferConvert.ReadString( text, 1, 3 ) );
        Assert.Equal( "ell", BufferConvert.ReadString( text, 1, 3, Encoding.UTF8 ) );
        Assert.Equal( string.Empty, BufferConvert.ReadString( text, -1 ) );
        Assert.Equal( string.Empty, BufferConvert.ReadString( text, 99 ) );
        Assert.Equal( string.Empty, BufferConvert.ReadString( text, 1, -1 ) );
        Assert.Equal( string.Empty, BufferConvert.ReadString( (byte[])null ) );
    }

    #endregion

    #region ByteSpanParser 文本类型

    /// <summary>
    /// 测试 UTF-8 的 DateOnly/TimeOnly/DateTimeOffset/String/Object 解析
    /// </summary>
    [Fact]
    public void ByteSpanParser_TextTypes_Work() {
        Assert.True( ByteSpanParser.TryParse<DateOnly>( "2023-01-01"u8, out var dateOnly ) );
        Assert.Equal( new DateOnly( 2023, 1, 1 ), dateOnly );
        Assert.True( ByteSpanParser.TryParse<TimeOnly>( "12:30"u8, out var timeOnly ) );
        Assert.Equal( new TimeOnly( 12, 30 ), timeOnly );
        Assert.True( ByteSpanParser.TryParse<DateTimeOffset>( "2023-01-01T12:30:00+08:00"u8, out var offset ) );
        Assert.Equal( new DateTime( 2023, 1, 1, 4, 30, 0, DateTimeKind.Utc ), offset.UtcDateTime );
        Assert.True( ByteSpanParser.TryParse<string>( "hello"u8, out var text ) );
        Assert.Equal( "hello", text );
        Assert.True( ByteSpanParser.TryParse<object>( "1.5"u8, out var obj ) );
        Assert.IsType<double>( obj );
    }

    #endregion
}
