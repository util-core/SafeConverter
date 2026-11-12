using System;
using System.Text;
using SafeConverter;
using Xunit;

namespace SafeConverter.Tests;

/// <summary>
/// 生产级评估缺陷回归测试
/// </summary>
[Collection( "TimeConvertGlobalSwitches" )]
public class ComprehensiveFixTest {

    #region P1: byte/sbyte 小数窄化

    /// <summary>
    /// 浮点与 decimal 转 byte/sbyte 必须先截断再检查范围,与文本及其它整数目标一致
    /// </summary>
    [Fact]
    public void ByteAndSByte_Narrowing_TruncatesBeforeRangeCheck() {
        Assert.Equal( (byte)255, SafeConvert.ToByteOrNull( 255.9f ) );
        Assert.Equal( (byte)255, SafeConvert.ToByteOrNull( 255.9d ) );
        Assert.Equal( (byte)255, SafeConvert.ToByteOrNull( 255.9m ) );
        Assert.Equal( (byte)255, SafeConvert.ToByte( 255.9f ) );
        Assert.Equal( (sbyte)127, SafeConvert.ToSByteOrNull( 127.9f ) );
        Assert.Equal( (sbyte)127, SafeConvert.ToSByteOrNull( 127.9m ) );
        Assert.Equal( (sbyte)-128, SafeConvert.ToSByteOrNull( -128.9f ) );
        Assert.Equal( (byte)0, SafeConvert.ToByteOrNull( -0.9f ) );
        Assert.Equal( (byte)255, SafeConvert.ToByteOrNull( "255.9" ) );
        Assert.Equal( (sbyte)127, SafeConvert.ToSByteOrNull( "127.9" ) );
    }

    #endregion

    #region P1: 枚举大值

    /// <summary>
    /// object 与单泛型入口的枚举大值必须与专用 ToX 方法一致
    /// </summary>
    [Fact]
    public void EnumLargeValues_ObjectAndGenericPaths_MatchTypedPaths() {
        Assert.Equal( 4_000_000_000U, SafeConvert.ToUInt( FixUIntEnum.Big ) );
        Assert.Equal( 4_000_000_000U, SafeConvert.ToUInt( (object)FixUIntEnum.Big ) );
        Assert.Equal( 4_000_000_000U, SafeConvert.To<uint>( FixUIntEnum.Big ) );

        Assert.Equal( long.MaxValue, SafeConvert.ToLong( FixLongEnum.Big ) );
        Assert.Equal( long.MaxValue, SafeConvert.ToLong( (object)FixLongEnum.Big ) );
        Assert.Equal( long.MaxValue, SafeConvert.To<long>( FixLongEnum.Big ) );

        Assert.Equal( ulong.MaxValue, SafeConvert.ToULong( FixULongEnum.Big ) );
        Assert.Equal( ulong.MaxValue, SafeConvert.ToULong( (object)FixULongEnum.Big ) );
        Assert.Equal( ulong.MaxValue, SafeConvert.To<ulong>( FixULongEnum.Big ) );

        Assert.Equal( (double)long.MaxValue, SafeConvert.ToDouble( (object)FixLongEnum.Big ) );
        Assert.Equal( (decimal)long.MaxValue, SafeConvert.ToDecimal( (object)FixLongEnum.Big ) );
        Assert.Equal( 4_000_000_000f, SafeConvert.ToFloat( (object)FixUIntEnum.Big ) );
        Assert.True( SafeConvert.ToBool( (object)FixLongEnum.Big ) );

        Guid expectedGuid = new Guid( 4_000_000_000U, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 );
        Assert.Equal( expectedGuid, SafeConvert.ToGuid( (object)FixUIntEnum.Big ) );
    }

    #endregion

    #region P1: byte[] 二进制入口

    /// <summary>
    /// To&lt;T&gt;(byte[]) 的 char 与 TimeSpan 必须与 span 入口一致
    /// </summary>
    [Fact]
    public void ByteArrayBinaryEntry_MatchesSpanEntry() {
        byte[] charBytes = { 0x41, 0x00 };
        Assert.Equal( 'A', SafeConvert.To<char>( charBytes ) );
        Assert.Equal( (char?)'A', SafeConvert.To<char?>( charBytes ) );
        Assert.Equal( 'A', SafeConvert.To<char>( charBytes.AsSpan() ) );
        Assert.Equal( '\0', SafeConvert.To<char>( Array.Empty<byte>() ) );
        Assert.Null( SafeConvert.To<char?>( Array.Empty<byte>() ) );

        long ticks = 123456789L;
        byte[] tickBytes = BitConverter.GetBytes( ticks );
        Assert.Equal( new TimeSpan( ticks ), SafeConvert.To<TimeSpan>( tickBytes ) );
        Assert.Equal( new TimeSpan( ticks ), SafeConvert.To<TimeSpan?>( tickBytes ) );
        Assert.Equal( new TimeSpan( ticks ), SafeConvert.To<TimeSpan>( tickBytes.AsSpan() ) );
        Assert.Equal( default( TimeSpan ), SafeConvert.To<TimeSpan>( Array.Empty<byte>() ) );
        Assert.Null( SafeConvert.To<TimeSpan?>( Array.Empty<byte>() ) );
    }

    #endregion

    #region P1: GenericTypeConverter

    /// <summary>
    /// 引用类型只允许安全向上转换或运行时类型确实匹配的向下转换
    /// </summary>
    [Fact]
    public void GenericTypeConverter_RejectsUnsafeReferenceDowncast() {
        Assert.Throws<NotSupportedException>( () => GenericTypeConverter.To<object, string>( new object() ) );
        Assert.Throws<NotSupportedException>( () => GenericTypeConverter.To<object, StringBuilder>( new object() ) );
        Assert.Equal( "x", GenericTypeConverter.To<object, string>( (object)"x" ) );
        Assert.Equal( "x", GenericTypeConverter.To<string, object>( "x" ) );
    }

    #endregion

    #region P2: object char 源

    /// <summary>
    /// object 路径的 char 源必须覆盖全部数值、日期与 Guid 目标
    /// </summary>
    [Fact]
    public void ObjectCharSource_MatchesGenericPath() {
        object input = 'A';
        Assert.Equal( SafeConvert.ToByte( 'A' ), SafeConvert.ToByte( input ) );
        Assert.Equal( SafeConvert.ToSByte( 'A' ), SafeConvert.ToSByte( input ) );
        Assert.Equal( SafeConvert.ToShort( 'A' ), SafeConvert.ToShort( input ) );
        Assert.Equal( SafeConvert.ToUShort( 'A' ), SafeConvert.ToUShort( input ) );
        Assert.Equal( SafeConvert.ToLong( 'A' ), SafeConvert.ToLong( input ) );
        Assert.Equal( SafeConvert.ToULong( 'A' ), SafeConvert.ToULong( input ) );
        Assert.Equal( SafeConvert.ToFloat( 'A' ), SafeConvert.ToFloat( input ) );
        Assert.Equal( SafeConvert.ToDouble( 'A' ), SafeConvert.ToDouble( input ) );
        Assert.Equal( SafeConvert.ToDecimal( 'A' ), SafeConvert.ToDecimal( input ) );
        Assert.Equal( SafeConvert.ToDateTime( 'A' ), SafeConvert.ToDateTime( input ) );
        Assert.Equal( SafeConvert.ToGuid( 'A' ), SafeConvert.ToGuid( input ) );
        Assert.Equal( (byte)65, SafeConvert.To<byte>( (object)'A' ) );
        Assert.Equal( (long)65, SafeConvert.To<long>( (object)'A' ) );
    }

    #endregion

    #region P2: 双泛型目标矩阵

    /// <summary>
    /// To&lt;TInput,TResult&gt; 的 char/时间/日期/byte[] 目标必须可用
    /// </summary>
    [Fact]
    public void TwoGenericEntry_TargetMatrix_IsComplete() {
        Assert.Equal( TimeSpan.FromHours( 1 ), SafeConvert.To<string, TimeSpan>( "1h" ) );
        Assert.Equal( 'a', SafeConvert.To<string, char>( "a" ) );
        Assert.Equal( new DateOnly( 2023, 1, 1 ), SafeConvert.To<string, DateOnly>( "2023-01-01" ) );
        Assert.Equal( new TimeOnly( 12, 30 ), SafeConvert.To<string, TimeOnly>( "12:30" ) );
        Assert.NotEqual( default( DateTimeOffset ), SafeConvert.To<string, DateTimeOffset>( "2023-01-01" ) );

        Assert.NotNull( SafeConvert.To<object, byte[]>( "abc" ) );
        Assert.Equal( TimeSpan.FromHours( 1 ), SafeConvert.To<object, TimeSpan>( "1h" ) );
        Assert.Equal( 'a', SafeConvert.To<object, char>( "a" ) );
        Assert.NotEqual( default( DateOnly ), SafeConvert.To<object, DateOnly>( "2023-01-01" ) );
        Assert.NotEqual( default( TimeOnly ), SafeConvert.To<object, TimeOnly>( "12:30" ) );
        Assert.NotEqual( default( DateTimeOffset ), SafeConvert.To<object, DateTimeOffset>( "2023-01-01" ) );

        Assert.Equal( 'A', SafeConvert.To<byte[], char>( new byte[] { 0x41, 0x00 } ) );
        Assert.Equal( new TimeSpan( 123 ), SafeConvert.To<byte[], TimeSpan>( BitConverter.GetBytes( 123L ) ) );
    }

    #endregion

    #region P2: uint 时间戳

    /// <summary>
    /// uint 时间戳输入必须与 long/ulong 一致
    /// </summary>
    [Fact]
    public void UIntTimestamp_IsSupported() {
        uint timestamp = 1784361600U;
        DateTime expected = TimeConvert.GetTimeFromUnixTimeSeconds( timestamp );
        Assert.Equal( expected, SafeConvert.ToDateTimeOrNull( timestamp ) );
        Assert.Equal( expected, SafeConvert.ToDateTimeOrNull( (object)timestamp ) );
        Assert.Equal( expected, SafeConvert.ToDateTimeOrNull( (uint?)timestamp ) );
        Assert.Equal( expected, SafeConvert.To<DateTime>( timestamp ) );
    }

    #endregion

    #region P2: 枚举解析一致性

    /// <summary>
    /// 非 Flags 枚举的逗号名称组合若得到未定义值必须失败
    /// </summary>
    [Fact]
    public void NonFlagsCommaCombination_UndefinedValue_IsRejected() {
        Assert.False( EnumParser.TryParse<FixNonFlags>( "A,B", out _ ) );
        Assert.False( EnumParser.TryParse<FixNonFlags>( "A,C", out _ ) );
        Assert.True( EnumParser.TryParse<FixNonFlags>( "A", out var a ) );
        Assert.Equal( FixNonFlags.A, a );
        Assert.True( EnumParser.TryParse<TestFlags>( "A,B", out var flags ) );
        Assert.Equal( TestFlags.A | TestFlags.B, flags );
    }

    /// <summary>
    /// EnumHelper 的名称判断应忽略首尾空白,字符串取值应校验已定义
    /// </summary>
    [Fact]
    public void EnumHelper_TrimsNames_AndRejectsUndefinedStringValue() {
        Assert.True( EnumHelper.IsDefined<FixNonFlags>( " A " ) );
        Assert.Null( EnumHelper.GetValue( typeof( FixNonFlags ), "3" ) );
        Assert.Equal( 1, EnumHelper.GetValue( typeof( FixNonFlags ), " A " ) );
    }

    /// <summary>
    /// object 路径的枚举文本同样应清洗
    /// </summary>
    [Fact]
    public void EnumObjectPath_CleansText() {
        Assert.Equal( FixNonFlags.A, SafeConvert.To<FixNonFlags>( (object)" 'A' " ) );
        Assert.Equal( FixNonFlags.A, SafeConvert.To<FixNonFlags>( (object)"\uFEFFA" ) );
    }

    #endregion

    #region P2: 文本校验与集合

    /// <summary>
    /// 整数截断只接受数字小数部分,拒绝垃圾后缀
    /// </summary>
    [Theory]
    [InlineData( "12.abc" )]
    [InlineData( "12.-3" )]
    [InlineData( "12. 5" )]
    [InlineData( "1.234,56" )]
    public void IntegerParsing_RejectsNonNumericFraction( string input ) {
        Assert.Null( SafeConvert.ToIntOrNull( input ) );
        Assert.Null( SafeConvert.ToLongOrNull( input ) );
        Assert.Null( SafeConvert.ToByteOrNull( input ) );
        Assert.Null( SafeConvert.ToUIntOrNull( input ) );
    }

    /// <summary>
    /// 合法小数仍按向零截断
    /// </summary>
    [Fact]
    public void IntegerParsing_StillTruncatesNumericFraction() {
        Assert.Equal( 12, SafeConvert.ToInt( "12." ) );
        Assert.Equal( 12, SafeConvert.ToInt( "12.9" ) );
        Assert.Equal( (byte)255, SafeConvert.ToByte( "255.9" ) );
        Assert.Equal( -1, SafeConvert.ToInt( "-1.9" ) );
    }

    /// <summary>
    /// ToList&lt;string&gt; 不保留清洗后为空的段
    /// </summary>
    [Fact]
    public void ToList_StringTarget_SkipsWhitespaceSegments() {
        Assert.Equal( new[] { "a", "b" }, SafeConvert.ToList<string>( "a, ,b" ) );
    }

    /// <summary>
    /// 空文本 span 转 string 应返回空字符串
    /// </summary>
    [Fact]
    public void EmptyCharSpan_ToString_ReturnsEmptyString() {
        Assert.Equal( string.Empty, SafeConvert.To<string>( ReadOnlySpan<char>.Empty ) );
        Assert.True( CharSpanParser.TryParse<string>( ReadOnlySpan<char>.Empty, out string value ) );
        Assert.Equal( string.Empty, value );
    }

    #endregion

    #region P2: BufferConvert

    /// <summary>
    /// TryWriteDecimal 不应为了取位段而分配
    /// </summary>
    [Fact]
    public void TryWriteDecimal_DoesNotAllocate() {
        Span<byte> buffer = stackalloc byte[16];
        BufferConvert.TryWriteDecimal( 123.45m, buffer );
        long before = GC.GetAllocatedBytesForCurrentThread();
        for( int index = 0; index < 1000; index++ )
            BufferConvert.TryWriteDecimal( 123.45m, buffer );
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.InRange( allocated, 0, 64 );
    }

    /// <summary>
    /// TryWriteString 成功时只写实际内容,不清除尾部
    /// </summary>
    [Fact]
    public void TryWriteString_DoesNotClearTail() {
        byte[] buffer = new byte[8];
        Array.Fill( buffer, (byte)0xAA );
        Assert.True( BufferConvert.TryWriteString( "ab", buffer ) );
        Assert.Equal( new byte[] { 0x61, 0x62, 0xAA, 0xAA, 0xAA, 0xAA, 0xAA, 0xAA }, buffer );

        byte[] nullBuffer = new byte[8];
        Array.Fill( nullBuffer, (byte)0xAA );
        Assert.True( BufferConvert.TryWriteString( null, nullBuffer ) );
        Assert.All( nullBuffer, value => Assert.Equal( 0xAA, value ) );
    }

    /// <summary>
    /// 自定义严格编码失败时 TryWriteString 返回 false 且不修改缓冲区
    /// </summary>
    [Fact]
    public void TryWriteString_StrictEncoding_ReturnsFalse() {
        var strictUtf8 = new UTF8Encoding( false, true );
        byte[] buffer = new byte[8];
        Array.Fill( buffer, (byte)0xAA );
        Assert.False( BufferConvert.TryWriteString( "\uD800", buffer, strictUtf8 ) );
        Assert.All( buffer, value => Assert.Equal( 0xAA, value ) );
    }

    /// <summary>
    /// 二进制 DateTime 是原始 Ticks,不应应用全局时区标准化
    /// </summary>
    [Fact]
    public void BinaryDateTime_KeepsRawTicks() {
        DateTime original = new DateTime( 637000000000000000L, DateTimeKind.Unspecified );
        byte[] bytes = BufferConvert.ToBytes( original );
        bool oldUtc = TimeConvert.IsUseUtc;
        try {
            TimeConvert.IsUseUtc = true;
            DateTime result = SafeConvert.ToDateTime( bytes );
            Assert.Equal( original.Ticks, result.Ticks );
            Assert.Equal( DateTimeKind.Unspecified, result.Kind );
        }
        finally {
            TimeConvert.IsUseUtc = oldUtc;
        }
    }

    #endregion
}

/// <summary>
/// uint 底层枚举
/// </summary>
public enum FixUIntEnum : uint {
    Small = 1,
    Big = 4_000_000_000
}

/// <summary>
/// long 底层枚举
/// </summary>
public enum FixLongEnum : long {
    Small = 1,
    Big = long.MaxValue
}

/// <summary>
/// ulong 底层枚举
/// </summary>
public enum FixULongEnum : ulong {
    Small = 1,
    Big = ulong.MaxValue
}

/// <summary>
/// 非 Flags 且存在值空洞的枚举
/// </summary>
public enum FixNonFlags {
    A = 1,
    B = 2,
    C = 8
}
