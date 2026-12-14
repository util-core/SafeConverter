using System;
using SafeConverter;
using Xunit;

namespace SafeConverter.Tests;

/// <summary>
/// BufferConvert byte[] 读取偏移重载测试
/// </summary>
public class BufferConvertStartIndexTest {

    #region 辅助

    /// <summary>
    /// 在数据前后填充指定字节
    /// </summary>
    private static byte[] Pad( byte[] data, int prefix = 2, int suffix = 2 ) {
        byte[] buffer = new byte[prefix + data.Length + suffix];
        Array.Fill( buffer, (byte)0xCC );
        Array.Copy( data, 0, buffer, prefix, data.Length );
        return buffer;
    }

    #endregion

    #region 数值

    /// <summary>
    /// 测试全部整数与浮点类型的偏移读取
    /// </summary>
    [Fact]
    public void NumericReads_SupportStartIndex() {
        Assert.Equal( (short)-1234, BufferConvert.ReadInt16( Pad( BufferConvert.ToBytes( (short)-1234 ) ), 2 ) );
        Assert.Equal( (short)-1234, BufferConvert.ReadInt16OrNull( Pad( BufferConvert.ToBytes( (short)-1234 ) ), 2 ) );
        Assert.Equal( (short)-1234, BufferConvert.ReadInt16( Pad( BufferConvert.ToBytes( (short)-1234, false ) ), 2, false ) );

        Assert.Equal( (ushort)54321, BufferConvert.ReadUInt16( Pad( BufferConvert.ToBytes( (ushort)54321 ) ), 2 ) );
        Assert.Equal( (ushort)54321, BufferConvert.ReadUInt16OrNull( Pad( BufferConvert.ToBytes( (ushort)54321 ) ), 2 ) );
        Assert.Equal( (ushort)54321, BufferConvert.ReadUInt16( Pad( BufferConvert.ToBytes( (ushort)54321, false ) ), 2, false ) );

        Assert.Equal( -123456789, BufferConvert.ReadInt32( Pad( BufferConvert.ToBytes( -123456789 ) ), 2 ) );
        Assert.Equal( -123456789, BufferConvert.ReadInt32OrNull( Pad( BufferConvert.ToBytes( -123456789 ) ), 2 ) );
        Assert.Equal( -123456789, BufferConvert.ReadInt32( Pad( BufferConvert.ToBytes( -123456789, false ) ), 2, false ) );

        Assert.Equal( 3123456789U, BufferConvert.ReadUInt32( Pad( BufferConvert.ToBytes( 3123456789U ) ), 2 ) );
        Assert.Equal( 3123456789U, BufferConvert.ReadUInt32OrNull( Pad( BufferConvert.ToBytes( 3123456789U ) ), 2 ) );
        Assert.Equal( 3123456789U, BufferConvert.ReadUInt32( Pad( BufferConvert.ToBytes( 3123456789U, false ) ), 2, false ) );

        Assert.Equal( -1234567890123456789L, BufferConvert.ReadInt64( Pad( BufferConvert.ToBytes( -1234567890123456789L ) ), 2 ) );
        Assert.Equal( -1234567890123456789L, BufferConvert.ReadInt64OrNull( Pad( BufferConvert.ToBytes( -1234567890123456789L ) ), 2 ) );
        Assert.Equal( -1234567890123456789L, BufferConvert.ReadInt64( Pad( BufferConvert.ToBytes( -1234567890123456789L, false ) ), 2, false ) );

        Assert.Equal( 12345678901234567890UL, BufferConvert.ReadUInt64( Pad( BufferConvert.ToBytes( 12345678901234567890UL ) ), 2 ) );
        Assert.Equal( 12345678901234567890UL, BufferConvert.ReadUInt64OrNull( Pad( BufferConvert.ToBytes( 12345678901234567890UL ) ), 2 ) );
        Assert.Equal( 12345678901234567890UL, BufferConvert.ReadUInt64( Pad( BufferConvert.ToBytes( 12345678901234567890UL, false ) ), 2, false ) );

        Assert.Equal( 123.456f, BufferConvert.ReadSingle( Pad( BufferConvert.ToBytes( 123.456f ) ), 2 ) );
        Assert.Equal( 123.456f, BufferConvert.ReadSingleOrNull( Pad( BufferConvert.ToBytes( 123.456f ) ), 2 ) );
        Assert.Equal( 123.456f, BufferConvert.ReadSingle( Pad( BufferConvert.ToBytes( 123.456f, false ) ), 2, false ) );

        Assert.Equal( 123.456789d, BufferConvert.ReadDouble( Pad( BufferConvert.ToBytes( 123.456789d ) ), 2 ) );
        Assert.Equal( 123.456789d, BufferConvert.ReadDoubleOrNull( Pad( BufferConvert.ToBytes( 123.456789d ) ), 2 ) );
        Assert.Equal( 123.456789d, BufferConvert.ReadDouble( Pad( BufferConvert.ToBytes( 123.456789d, false ) ), 2, false ) );

        Assert.Equal( 123.456789m, BufferConvert.ReadDecimal( Pad( BufferConvert.ToBytes( 123.456789m ) ), 2 ) );
        Assert.Equal( 123.456789m, BufferConvert.ReadDecimalOrNull( Pad( BufferConvert.ToBytes( 123.456789m ) ), 2 ) );
        Assert.Equal( 123.456789m, BufferConvert.ReadDecimal( Pad( BufferConvert.ToBytes( 123.456789m, false ) ), 2, false ) );
    }

    #endregion

    #region 字符 / 日期 / Guid

    /// <summary>
    /// 测试 char/DateTime/Guid 的偏移读取
    /// </summary>
    [Fact]
    public void CharDateAndGuidReads_SupportStartIndex() {
        Assert.Equal( '中', BufferConvert.ReadChar( Pad( BufferConvert.ToBytes( '中' ) ), 2 ) );
        Assert.Equal( (char?)'中', BufferConvert.ReadCharOrNull( Pad( BufferConvert.ToBytes( '中' ) ), 2 ) );
        Assert.Equal( '中', BufferConvert.ReadChar( Pad( BufferConvert.ToBytes( '中', false ) ), 2, false ) );

        DateTime date = new DateTime( 2026, 11, 12, 10, 20, 30 );
        Assert.Equal( date, BufferConvert.ReadDateTime( Pad( BufferConvert.ToBytes( date ) ), 2 ) );
        Assert.Equal( date, BufferConvert.ReadDateTimeOrNull( Pad( BufferConvert.ToBytes( date ) ), 2 ) );
        Assert.Equal( date, BufferConvert.ReadDateTime( Pad( BufferConvert.ToBytes( date, false ) ), 2, false ) );

        Guid guid = Guid.NewGuid();
        Assert.Equal( guid, BufferConvert.ReadGuid( Pad( BufferConvert.ToBytes( guid ) ), 2 ) );
        Assert.Equal( guid, BufferConvert.ReadGuid( Pad( BufferConvert.ToBytes( guid, false ) ), 2, false ) );
    }

    #endregion

    #region TimeSpan

    /// <summary>
    /// 测试 TimeSpan 的偏移读取
    /// </summary>
    [Fact]
    public void TimeSpanReads_SupportStartIndex() {
        TimeSpan span = TimeSpan.FromSeconds( 90.5 );
        Assert.Equal( span, BufferConvert.ReadTimeSpan( Pad( BufferConvert.ToBytes( span ) ), 2 ) );
        Assert.Equal( span, BufferConvert.ReadTimeSpanOrNull( Pad( BufferConvert.ToBytes( span ) ), 2 ) );
        Assert.Equal( span, BufferConvert.ReadTimeSpan( Pad( BufferConvert.ToBytes( span, false ) ), 2, false ) );
        Assert.Equal( span, BufferConvert.ReadTimeSpanOrNull( Pad( BufferConvert.ToBytes( span, false ) ), 2, false ) );

        // 偏移越界返回失败值
        Assert.Equal( default( TimeSpan ), BufferConvert.ReadTimeSpan( new byte[4], 1 ) );
        Assert.Null( BufferConvert.ReadTimeSpanOrNull( new byte[4], 1 ) );
        Assert.Null( BufferConvert.ReadTimeSpanOrNull( null, 0 ) );
        Assert.Equal( default( TimeSpan ), BufferConvert.ReadTimeSpan( null, 0 ) );
    }

    #endregion

    #region 边界

    /// <summary>
    /// 负偏移、越界与空数组返回失败值
    /// </summary>
    [Fact]
    public void StartIndex_OutOfRange_ReturnsFailureValue() {
        byte[] buffer = new byte[4];
        Assert.Equal( 0, BufferConvert.ReadInt32( buffer, -1 ) );
        Assert.Null( BufferConvert.ReadInt32OrNull( buffer, -1 ) );
        Assert.Equal( 0, BufferConvert.ReadInt32( buffer, 1 ) );
        Assert.Null( BufferConvert.ReadInt32OrNull( buffer, 1 ) );
        Assert.Equal( 0, BufferConvert.ReadInt32( buffer, 4 ) );
        Assert.Equal( default( DateTime ), BufferConvert.ReadDateTime( buffer, 0 ) );
        Assert.Null( BufferConvert.ReadDateTimeOrNull( buffer, 0 ) );
        Assert.Equal( Guid.Empty, BufferConvert.ReadGuid( buffer, 0 ) );
        Assert.Null( BufferConvert.ReadGuidOrNull( buffer, 0 ) );
        Assert.Equal( 0m, BufferConvert.ReadDecimal( buffer, 0 ) );
        Assert.Null( BufferConvert.ReadDecimalOrNull( buffer, 0 ) );
        Assert.Equal( '\0', BufferConvert.ReadChar( new byte[1], 0 ) );
        Assert.Null( BufferConvert.ReadCharOrNull( new byte[1], 0 ) );
    }

    #endregion
}
