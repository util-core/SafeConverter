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
    /// EnumParser 的名称判断应忽略首尾空白,字符串取值应校验已定义
    /// </summary>
    [Fact]
    public void EnumParser_TrimsNames_AndRejectsUndefinedStringValue() {
        Assert.True( EnumParser.IsDefined<FixNonFlags>( " A " ) );
        Assert.False( EnumParser.TryGetValue( typeof( FixNonFlags ), "3", out _ ) );
        Assert.True( EnumParser.TryGetValue( typeof( FixNonFlags ), " A ", out int value ) );
        Assert.Equal( 1, value );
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
