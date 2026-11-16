using System;
using System.Text;
using System.Threading.Tasks;
using SafeConverter;
using SafeConverter.Enums;
using Xunit;

namespace SafeConverter.Tests;

/// <summary>
/// 标记了 Flags 的测试枚举
/// </summary>
[Flags]
public enum TestFlags {
    None = 0,
    A = 1,
    B = 2,
    C = 4
}

/// <summary>
/// uint 底层且超出 int 范围的测试枚举
/// </summary>
public enum TestUInt : uint {
    Small = 1,
    Big = 4000000000
}

/// <summary>
/// 评估报告回归测试:每一项对应报告中的一个缺陷
/// </summary>
public class EvaluationRegressionTest {

    #region P0

    /// <summary>
    /// P0:按名称取值不能再递归回自身
    /// </summary>
    [Fact]
    public void P0_EnumParser_TryGetValue_ByName_DoesNotRecurse() {
        Assert.True( EnumParser.TryGetValue<TestColor>( (object)"Green", out int value ) );
        Assert.Equal( 2, value );
        Assert.True( EnumParser.TryGetValue<TestColor>( (object)"green", out value ) );
        Assert.Equal( 2, value );
    }

    #endregion

    #region P1

    /// <summary>
    /// P1:Unix 时间转换越界返回默认值,不抛异常
    /// </summary>
    [Fact]
    public void P1_TimeConvert_OutOfRange_DoesNotThrow() {
        Assert.Equal( default, TimeConvert.GetTimeFromUnixTimeMilliseconds( long.MaxValue ) );
        Assert.Equal( default, TimeConvert.GetTimeFromUnixTimeMilliseconds( long.MinValue ) );
        Assert.Equal( default, TimeConvert.GetTimeFromUnixTimeSeconds( long.MaxValue ) );
        Assert.Equal( default, TimeConvert.GetTimeFromUnixTimeSeconds( long.MinValue ) );
    }

    /// <summary>
    /// P1:BufferConvert 负 startIndex 返回失败,不抛异常
    /// </summary>
    [Fact]
    public void P1_BufferConvert_NegativeStartIndex_DoesNotThrow() {
        byte[] buffer = new byte[16];
        Assert.Null( BufferConvert.ReadBoolOrNull( buffer, -1 ) );
        Assert.Null( BufferConvert.ReadByteOrNull( buffer, -1 ) );
        Assert.Null( BufferConvert.ReadSByteOrNull( buffer, -1 ) );
        Assert.Null( BufferConvert.ReadGuidOrNull( buffer, -1 ) );
        Assert.False( BufferConvert.TryWriteInt32( 1, buffer, -1 ) );
        Assert.False( BufferConvert.TryWriteInt64( 1, buffer, -1 ) );
        Assert.False( BufferConvert.TryWrite< int >( 1, buffer, -1 ) );
        Assert.False( BufferConvert.TryWriteString( "x", buffer, -1 ) );
        Assert.False( BufferConvert.TryWriteByteArray( Array.Empty<byte>(), buffer, -1 ) );
    }

    /// <summary>
    /// P1:空编码与空输入返回失败值,不抛 NullReferenceException
    /// </summary>
    [Fact]
    public void P1_BufferConvert_NullArguments_DoNotThrow() {
        Assert.Equal( Encoding.UTF8.GetBytes( "abc" ), BufferConvert.ToBytes( "abc", null ) );
        Assert.False( BufferConvert.TryWriteByteArray( null, new byte[8] ) );
        Assert.False( BufferConvert.TryWriteByteArray( null, new byte[8], 0 ) );
        Assert.True( BufferConvert.TryWriteString( null, new byte[8] ) );
    }

    /// <summary>
    /// P1:非法 decimal scale 返回 null,不抛异常
    /// </summary>
    [Fact]
    public void P1_ReadDecimal_InvalidScale_ReturnsNull() {
        byte[] buffer = new byte[16];
        buffer[14] = 0xFF;
        buffer[15] = 0x7F;
        Assert.Null( BufferConvert.ReadDecimalOrNull( buffer ) );
    }

    /// <summary>
    /// P1:大端 decimal 只反转前 16 字节,不破坏缓冲区尾部
    /// </summary>
    [Fact]
    public void P1_TryWriteDecimal_BigEndian_OnlyWritesSixteenBytes() {
        byte[] buffer = new byte[20];
        Array.Fill( buffer, (byte)0xAA );
        Assert.True( BufferConvert.TryWriteDecimal( 1m, buffer, 0, false ) );
        Assert.Equal( 1, buffer[15] );
        Assert.Equal( (byte)0xAA, buffer[16] );
        Assert.Equal( (byte)0xAA, buffer[19] );
    }

    /// <summary>
    /// P1:目标缓冲区不足时返回 false,不抛 ArgumentException
    /// </summary>
    [Fact]
    public void P1_TryWriteString_InsufficientBuffer_ReturnsFalse() {
        byte[] buffer = new byte[2];
        Assert.False( BufferConvert.TryWriteString( "aaaa", buffer ) );
        Assert.Equal( new byte[2], buffer );
    }

    /// <summary>
    /// P1:ByteSpanParser 公开泛型方法在错误类型参数下返回 false,不抛异常
    /// </summary>
    [Fact]
    public void P1_ByteSpanParser_WrongGenericArgument_ReturnsFalse() {
        ReadOnlySpan<byte> input = "1"u8;
        Assert.False( ByteSpanParser.TryParseBool<int>( input, out _ ) );
        Assert.False( ByteSpanParser.TryParseObject<int>( input, out _ ) );
        Assert.False( ByteSpanParser.TryParseString<int>( input, out _ ) );
        Assert.False( ByteSpanParser.TryParseDateTime<int>( input, out _ ) );
        Assert.False( ByteSpanParser.TryParseGuid<int>( input, out _ ) );
        Assert.False( ByteSpanParser.TryParseDateTimeOffset<int>( input, out _ ) );
        Assert.False( ByteSpanParser.TryParseDateOnly<int>( input, out _ ) );
        Assert.False( ByteSpanParser.TryParseTimeOnly<int>( input, out _ ) );
    }

    /// <summary>
    /// P1:Flags 合法组合值可解析
    /// </summary>
    [Fact]
    public void P1_FlagsCombination_Parses() {
        Assert.True( EnumParser.TryParse<TestFlags>( "3", out var combination ) );
        Assert.Equal( TestFlags.A | TestFlags.B, combination );
        Assert.True( EnumParser.TryParse<TestFlags>( "A, B", out var names ) );
        Assert.Equal( TestFlags.A | TestFlags.B, names );
        Assert.False( EnumParser.TryParse<TestFlags>( "8", out _ ) );
    }

    /// <summary>
    /// P1:Unsafe.As 重解释在布局不匹配时抛出明确异常,而不是破坏内存
    /// </summary>
    [Fact]
    public void P1_GenericTypeConverter_To_RejectsIncompatibleLayout() {
        Assert.Throws<NotSupportedException>( () => GenericTypeConverter.To<int, string>( 1 ) );
        Assert.Throws<NotSupportedException>( () => GenericTypeConverter.To<string, int>( "1" ) );
        Assert.Throws<NotSupportedException>( () => GenericTypeConverter.To<int, long>( 1 ) );
        Assert.Equal( 1.401298464324817e-45f, GenericTypeConverter.To<int, float>( 1 ) );
        Assert.Equal( "x", GenericTypeConverter.To<object, string>( (object)"x" ) );
    }

    #endregion

    #region P2

    /// <summary>
    /// P2:长缓冲区按偏移读取 Guid
    /// </summary>
    [Fact]
    public void P2_ReadGuidOrNull_LongBuffer_ReadsFirstSixteenBytes() {
        byte[] buffer = new byte[20];
        Guid expected = Guid.NewGuid();
        expected.TryWriteBytes( buffer );
        Assert.Equal( expected, BufferConvert.ReadGuidOrNull( buffer ) );
        Assert.Equal( expected, BufferConvert.ReadGuidOrNull( buffer, 0 ) );
        Assert.Null( BufferConvert.ReadGuidOrNull( buffer, 5 ) );
    }

    /// <summary>
    /// P2:纯分隔符不再被判定为合法十六进制
    /// </summary>
    [Fact]
    public void P2_HexString_RequiresAtLeastOneDigit() {
        Assert.Equal( Encoding.UTF8.GetBytes( "  " ), BufferConvert.ToBytes( "  " ) );
        Assert.Equal( Encoding.UTF8.GetBytes( "-" ), BufferConvert.ToBytes( "-" ) );
        // 默认 ToBytes 始终按文本处理,十六进制需显式调用 ToBytesFromHex
        Assert.Equal( Encoding.UTF8.GetBytes( "1234" ), BufferConvert.ToBytes( "1234" ) );
        Assert.Equal( new byte[] { 0x12, 0x34 }, BufferConvert.ToBytesFromHex( "1234" ) );
    }

    /// <summary>
    /// P2:注册表并发写入不抛异常(模拟多消费程序集模块初始化器注册同一外部枚举)
    /// </summary>
    [Fact]
    public void P2_EnumResolverCatalog_ConcurrentRegistration_DoesNotThrow() {
        IEnumResolver resolver = EnumResolvers<TestColor>.Resolver;
        Parallel.For( 0, 8, _ => {
            for( int i = 0; i < 500; i++ )
                EnumResolverCatalog.Add( typeof( TestColor ), resolver );
        } );
        Assert.NotNull( EnumResolverCatalog.GetResolver( typeof( TestColor ) ) );
    }

    #endregion

    /// <summary>
    /// 格式化时抛异常的自定义类型
    /// </summary>
    private sealed class ThrowingFormattable : IFormattable {
        public string ToString( string format, IFormatProvider formatProvider ) => throw new InvalidOperationException( "boom" );
    }

    /// <summary>
    /// 使用固定文化格式化的自定义类型
    /// </summary>
    private sealed class InvariantFormattable : IFormattable {
        public string ToString( string format, IFormatProvider formatProvider ) =>
            ( 1.5 ).ToString( formatProvider ?? System.Globalization.CultureInfo.InvariantCulture );
    }
}
