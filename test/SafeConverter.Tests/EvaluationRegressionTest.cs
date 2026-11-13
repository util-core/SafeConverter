using System;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using SafeConverter;
using SafeConverter.Internal;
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
    public void P0_EnumHelper_GetValue_ByName_DoesNotRecurse() {
        Assert.Equal( 2, EnumHelper.GetValue<TestColor>( (object)"Green" ) );
        Assert.Equal( 2, EnumHelper.GetValue<TestColor>( (object)"green" ) );
    }

    /// <summary>
    /// P0:double/float 边界值超出 decimal 范围时返回 null,不抛异常
    /// </summary>
    [Fact]
    public void P0_ToDecimal_FloatingPointBoundary_DoesNotThrow() {
        Assert.Null( SafeConvert.ToDecimalOrNull( (double)decimal.MaxValue ) );
        Assert.Null( SafeConvert.ToDecimalOrNull( (double)decimal.MinValue ) );
        Assert.Null( SafeConvert.ToDecimalOrNull( (float)decimal.MaxValue ) );
        Assert.Equal( 0m, SafeConvert.ToDecimal( (double)decimal.MaxValue ) );
        Assert.Equal( 0m, SafeConvert.ToDecimal( (float)decimal.MaxValue ) );
        Assert.Equal( 0m, SafeConvert.To<decimal>( (object)1e30 ) );
        Assert.Null( SafeConvert.ToDecimalOrNull( (object)1e30 ) );
        Assert.Null( SafeConvert.ToDecimalOrNull( double.NaN ) );
        Assert.Null( SafeConvert.ToDecimalOrNull( double.PositiveInfinity ) );
    }

    #endregion

    #region P1

    /// <summary>
    /// P1:digits 超出 BCL 上限时钳制,不抛 ArgumentOutOfRangeException
    /// </summary>
    [Fact]
    public void P1_DigitsAboveBclLimit_IsClamped() {
        Assert.Equal( 1.234568f, SafeConvert.ToFloatOrNull( "1.23456789", 100 ) );
        Assert.Equal( 1.234567890123457d, SafeConvert.ToDoubleOrNull( "1.234567890123456789", 100 ) );
        Assert.Equal( 1.2345678901234567890123456789m, SafeConvert.ToDecimalOrNull( "1.2345678901234567890123456789", 100 ) );
        Assert.Equal( 1.5f, SafeConvert.ToFloat( "1.5".AsSpan(), 7 ) );
        Assert.Equal( 1.5d, SafeConvert.ToDouble( "1.5".AsSpan(), 16 ) );
        Assert.Equal( 1.5m, SafeConvert.ToDecimal( "1.5", 100 ) );
        Assert.Equal( 1.5m, SafeConvert.ToDecimalOrNull( "1.5", 29 ) );
    }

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
    /// P1:浮点边界不再饱和为 long/ulong 最大值
    /// </summary>
    [Fact]
    public void P1_FloatingPointBoundary_DoesNotSaturate() {
        Assert.Null( SafeConvert.ToLongOrNull( 9.223372036854776e18 ) );
        Assert.Null( SafeConvert.ToLongOrNull( -9.223372036854776e18 - 4096d ) );
        Assert.Null( SafeConvert.ToULongOrNull( 1.8446744073709552e19 ) );
        Assert.Equal( 9223372036854774784L, SafeConvert.ToLongOrNull( 9.2233720368547748e18 ) );
        Assert.Equal( 18446744073709549568UL, SafeConvert.ToULongOrNull( 1.844674407370955e19 ) );
    }

    /// <summary>
    /// P1:long ticks 路径同样经过 Normalize
    /// </summary>
    [Fact]
    public void P1_DateTime_TicksPath_UsesNormalize() {
        DateTime? result = SafeConvert.ToDateTimeOrNull( 637000000000000000L );
        Assert.NotNull( result );
        // 默认 IsUseUtc=false 时 Normalize 会把 Unspecified 标记为 Local
        Assert.Equal( DateTimeKind.Local, result.Value.Kind );
    }

    /// <summary>
    /// P1:非 int 底层枚举的大值成员按名与按值均可解析
    /// </summary>
    [Fact]
    public void P1_NonIntUnderlyingEnum_ParsesLargeValues() {
        Assert.True( EnumParser.TryParse<TestLong>( "Big", out var byName ) );
        Assert.Equal( TestLong.Big, byName );
        Assert.True( EnumParser.TryParse<TestLong>( "9223372036854775807", out var byValue ) );
        Assert.Equal( TestLong.Big, byValue );
        Assert.True( EnumParser.TryParse<HttpMethod>( "None", out var byteEnum ) );
        Assert.Equal( HttpMethod.None, byteEnum );
        Assert.Equal( (long)long.MaxValue, (long)EnumMeta<TestLong>.Meta.NameToValueMap["Big"] );
        Assert.Contains( EnumMeta<TestLong>.Meta.ValueToNameMap, pair => (long)pair.Key == long.MaxValue );
        Assert.Equal( long.MaxValue, SafeConvert.ToLong( TestLong.Big ) );
        Assert.Equal( TestLong.Big, EnumHelper.Parse<TestLong>( "Big" ) );
        Assert.True( EnumParser.TryParse<TestUInt>( "Big", out var uintEnum ) );
        Assert.Equal( TestUInt.Big, uintEnum );
        Assert.True( EnumParser.TryParse<TestUInt>( "4000000000", out uintEnum ) );
        Assert.Equal( TestUInt.Big, uintEnum );
        Assert.Equal( TestUInt.Big, EnumHelper.ParseFromObject<TestUInt>( (object)TestUInt.Big ) );
        Assert.Equal( 4000000000u, SafeConvert.ToUInt( TestUInt.Big ) );
        Assert.Equal( 4000000000m, SafeConvert.ToDecimal( TestUInt.Big ) );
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

    /// <summary>
    /// P1:双泛型入口标记 EnumParse,生成器可收集调用点枚举
    /// </summary>
    [Fact]
    public void P1_To_TwoGeneric_HasEnumParseAttribute() {
        MethodInfo method = typeof( SafeConvert ).GetMethods()
            .Single( m => m.Name == "To" && m.IsGenericMethodDefinition && m.GetGenericArguments().Length == 2 );
        Assert.Contains( method.GetCustomAttributes( typeof( EnumParseAttribute ), false ), a => a is EnumParseAttribute );
    }

    #endregion

    #region P2

    /// <summary>
    /// P2:枚举源到 bool/float/double/decimal/DateTime/Guid 的转换补齐
    /// </summary>
    [Fact]
    public void P2_EnumSource_SupportsAllTargets() {
        Assert.True( SafeConvert.ToBoolOrNull( TestColor.Green ) );
        Assert.False( SafeConvert.ToBoolOrNull( (TestColor)0 ) );
        Assert.Equal( 2f, SafeConvert.ToFloatOrNull( TestColor.Green ) );
        Assert.Equal( 2d, SafeConvert.ToDoubleOrNull( TestColor.Green ) );
        Assert.Equal( 2m, SafeConvert.ToDecimalOrNull( TestColor.Green ) );
        Assert.NotNull( SafeConvert.ToDateTimeOrNull( TestColor.Green ) );
        Guid? guid = SafeConvert.ToGuidOrNull( TestColor.Green );
        Assert.NotNull( guid );
        Assert.Equal( 2, BitConverter.ToInt32( guid.Value.ToByteArray(), 0 ) );
    }

    /// <summary>
    /// P2:char 源在泛型路径与装箱路径行为一致
    /// </summary>
    [Fact]
    public void P2_CharSource_IsConsistent() {
        Assert.Equal( 49, SafeConvert.ToInt( '1' ) );
        Assert.Equal( 49, SafeConvert.ToInt( (object)'1' ) );
        Assert.True( SafeConvert.ToBool( '1' ) );
        Assert.True( SafeConvert.ToBool( (object)'1' ) );
        Assert.Equal( 49m, SafeConvert.ToDecimal( '1' ) );
    }

    /// <summary>
    /// P2:string 与 span 日期入口行为一致,且支持 11/12 位毫秒时间戳
    /// </summary>
    [Fact]
    public void P2_DateTime_StringAndSpanAreConsistent() {
        Assert.Equal(
            SafeConvert.ToDateTimeOrNull( " '2023-01-01' ".AsSpan() ),
            SafeConvert.ToDateTimeOrNull( " '2023-01-01' " ) );
        Assert.NotNull( SafeConvert.ToDateTimeOrNull( " '2023-01-01' " ) );
        Assert.NotNull( SafeConvert.ToDateTimeOrNull( "10000000000" ) );
        Assert.NotNull( SafeConvert.ToDateTimeOrNull( "100000000000".AsSpan() ) );
        Assert.NotNull( SafeConvert.ToDateTimeOrNull( "9999999999999" ) );
    }

    /// <summary>
    /// P2:整数与浮点解析样式统一,十六进制覆盖全部整数类型,多点串不再静默截断
    /// </summary>
    [Fact]
    public void P2_NumberStyles_AreConsistent() {
        Assert.Equal( 1000, SafeConvert.ToInt( "1,000" ) );
        Assert.Equal( 1000d, SafeConvert.ToDouble( "1,000" ) );
        Assert.Equal( 1000m, SafeConvert.ToDecimal( "1,000" ) );
        Assert.Equal( 127, SafeConvert.ToSByte( "0x7F" ) );
        Assert.Equal( 32767, SafeConvert.ToShort( "0x7FFF" ) );
        Assert.Equal( 127, SafeConvert.ToSByte( "0x7F".AsSpan() ) );
        Assert.Equal( 0, SafeConvert.ToInt( "1.2.3" ) );
        Assert.Equal( 0d, SafeConvert.ToDouble( "1.2.3" ) );
        Assert.Equal( 0m, SafeConvert.ToDecimal( "1.2.3" ) );
        Assert.Equal( 12, SafeConvert.ToInt( "12.9" ) );
    }

    /// <summary>
    /// P2:引号内的空白同样被清洗
    /// </summary>
    [Fact]
    public void P2_SpanCleaner_TrimsInsideQuotes() {
        Assert.Equal( 42, SafeConvert.ToInt( "' 42 '" ) );
        Assert.True( SafeConvert.ToBool( "' true '" ) );
        Assert.Equal( 42, SafeConvert.ToInt( "\t42\n" ) );
    }

    /// <summary>
    /// P2:非泛型 string 重载补齐,null 字面量不再二义
    /// </summary>
    [Fact]
    public void P2_StringOverloads_AreComplete() {
        Assert.Equal( 1, SafeConvert.ToByte( "1" ) );
        Assert.Equal( -1, SafeConvert.ToSByte( "-1" ) );
        Assert.Equal( 2, SafeConvert.ToShort( "2" ) );
        Assert.Equal( 3, SafeConvert.ToUShort( "3" ) );
        Assert.Equal( 4u, SafeConvert.ToUInt( "4" ) );
        Assert.Equal( 5UL, SafeConvert.ToULong( "5" ) );
        Assert.Equal( 6f, SafeConvert.ToFloat( "6" ) );
        Assert.Equal( 7d, SafeConvert.ToDouble( "7" ) );
    }

    /// <summary>
    /// P2:To&lt;T&gt;(object) 目标矩阵补齐
    /// </summary>
    [Fact]
    public void P2_ToObject_TargetMatrix_IsComplete() {
        Assert.Equal( BufferConvert.ToBytes( "abc" ), SafeConvert.To<byte[]>( (object)"abc" ) );
        Assert.Equal( 'x', SafeConvert.To<char>( (object)'x' ) );
        Assert.Equal( TimeSpan.FromMinutes( 90 ), SafeConvert.To<TimeSpan>( (object)"1h30m" ) );
        Assert.Equal( TimeSpan.FromMinutes( 90 ), SafeConvert.To<TimeSpan?>( (object)"1h30m" ) );
        Assert.NotEqual( default( DateTimeOffset ), SafeConvert.To<DateTimeOffset>( (object)"2023-01-01" ) );
        Assert.Equal( new DateOnly( 2023, 1, 1 ), SafeConvert.To<DateOnly>( (object)"2023-01-01" ) );
        Assert.Equal( new TimeOnly( 12, 30 ), SafeConvert.To<TimeOnly>( (object)"12:30" ) );
    }

    /// <summary>
    /// P2:To&lt;T&gt; 的字节跨度入口按二进制读取,不再缺少重载
    /// </summary>
    [Fact]
    public void P2_To_SpanByte_UsesBinarySemantics() {
        Assert.Equal( 1, SafeConvert.To<int>( new byte[] { 1, 0, 0, 0 }.AsSpan() ) );
        Assert.Equal( 0, SafeConvert.To<int>( new byte[] { 1, 0 }.AsSpan() ) );
        Assert.True( SafeConvert.To<bool>( new byte[] { 1 }.AsSpan() ) );
        Assert.Equal( "ab", SafeConvert.To<string>( new byte[] { 97, 98 }.AsSpan() ) );
        Assert.Equal( 0L, SafeConvert.To<long>( "123"u8 ) );
        Assert.Equal( TimeSpan.FromTicks( 100 ), SafeConvert.To<TimeSpan>( BitConverter.GetBytes( 100L ).AsSpan() ) );
    }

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
    /// P2:自定义 IFormattable 抛异常时降级,不使用当前文化
    /// </summary>
    [Fact]
    public void P2_CustomFormattable_DoesNotThrow() {
        Assert.Equal( "", SafeConvert.To<string>( (object)new ThrowingFormattable() ) );
        Assert.Equal( "1.5", SafeConvert.To<string>( (object)new InvariantFormattable() ) );
    }

    /// <summary>
    /// P2:注册表并发写入不抛异常
    /// </summary>
    [Fact]
    public void P2_EnumMetaCatalog_ConcurrentRegistration_DoesNotThrow() {
        Parallel.For( 0, 8, _ => {
            for( int i = 0; i < 500; i++ )
                EnumMetaCatalog.Add( typeof( ManualColor ), new ManualColorMeta() );
        } );
        Assert.NotNull( EnumMetaCatalog.GetMeta( typeof( ManualColor ) ) );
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
