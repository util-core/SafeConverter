using System;
using SafeConverter;
using Xunit;

namespace SafeConverter.Tests;

/// <summary>
/// 专用 API 与通用二进制字节序测试
/// </summary>
public class ApiCompletenessTest {

    #region 专用入口

    /// <summary>
    /// 测试时间跨度、带偏移时间、日期、时间与字符的专用入口
    /// </summary>
    [Fact]
    public void DedicatedTimeAndCharEntries_Work() {
        Assert.Equal( TimeSpan.FromMinutes( 90 ), SafeConvert.ToTimeSpan( "1h30m" ) );
        Assert.Equal( TimeSpan.FromMinutes( 90 ), SafeConvert.ToTimeSpan( "1h30m".AsSpan() ) );
        Assert.Equal( TimeSpan.FromTicks( 123 ), SafeConvert.ToTimeSpan( BitConverter.GetBytes( 123L ) ) );
        Assert.Null( SafeConvert.ToTimeSpanOrNull( "abc" ) );

        Assert.Equal( new DateOnly( 2023, 1, 1 ), SafeConvert.ToDateOnly( "2023-01-01" ) );
        Assert.Equal( new DateOnly( 2023, 1, 1 ), SafeConvert.ToDateOnly( "2023-01-01".AsSpan() ) );
        Assert.Null( SafeConvert.ToDateOnlyOrNull( "abc" ) );

        Assert.Equal( new TimeOnly( 12, 30 ), SafeConvert.ToTimeOnly( "12:30" ) );
        Assert.Equal( new TimeOnly( 12, 30 ), SafeConvert.ToTimeOnly( "12:30".AsSpan() ) );
        Assert.Null( SafeConvert.ToTimeOnlyOrNull( "abc" ) );

        DateTimeOffset offset = SafeConvert.ToDateTimeOffset( "2023-01-01T12:30:00+08:00" );
        Assert.Equal( new DateTime( 2023, 1, 1, 12, 30, 0 ), offset.DateTime );
        Assert.Equal( offset, SafeConvert.ToDateTimeOffset( "2023-01-01T12:30:00+08:00".AsSpan() ) );
        Assert.Null( SafeConvert.ToDateTimeOffsetOrNull( "abc" ) );

        Assert.Equal( '中', SafeConvert.ToChar( "中" ) );
        Assert.Equal( '中', SafeConvert.ToChar( "中".AsSpan() ) );
        Assert.Null( SafeConvert.ToCharOrNull( "abc" ) );
    }

    #endregion

    #region 通用二进制字节序

    /// <summary>
    /// 测试 To&lt;T&gt; 的字节跨度/数组字节序参数
    /// </summary>
    [Fact]
    public void GenericBinaryEntries_SupportEndianness() {
        byte[] intBytes = BufferConvert.ToBytes( 0x12345678, false );
        Assert.Equal( 0x12345678, SafeConvert.To<int>( intBytes.AsSpan(), false ) );
        Assert.Equal( 0x12345678, SafeConvert.To<int>( intBytes, false ) );
        Assert.Equal( 0x78563412, SafeConvert.To<int>( intBytes ) );

        byte[] longBytes = BufferConvert.ToBytes( 1234567890123456789L, false );
        Assert.Equal( 1234567890123456789L, SafeConvert.To<long>( longBytes, false ) );

        byte[] tickBytes = BufferConvert.ToBytes( 123456789L, false );
        Assert.Equal( new TimeSpan( 123456789L ), SafeConvert.To<TimeSpan>( tickBytes, false ) );

        Guid guid = Guid.NewGuid();
        byte[] guidBytes = BufferConvert.ToBytes( guid, false );
        Assert.Equal( guid, SafeConvert.To<Guid>( guidBytes, false ) );
        Assert.Equal( guid, SafeConvert.ToGuid( guidBytes.AsSpan(), false ) );
        Assert.Equal( guid, SafeConvert.ToGuidOrNull( guidBytes.AsSpan(), false ) );

        DateTime date = new DateTime( 2026, 11, 12, 10, 20, 30 );
        byte[] dateBytes = BufferConvert.ToBytes( date, false );
        Assert.Equal( date, SafeConvert.To<DateTime>( dateBytes, false ) );
        Assert.Equal( date, SafeConvert.ToDateTime( dateBytes.AsSpan(), false ) );
        Assert.Equal( date, SafeConvert.ToDateTimeOrNull( dateBytes.AsSpan(), false ) );

        byte[] charBytes = BufferConvert.ToBytes( '中', false );
        Assert.Equal( '中', SafeConvert.To<char>( charBytes, false ) );
    }

    /// <summary>
    /// 测试 TimeSpan 的二进制读写对称性
    /// </summary>
    [Fact]
    public void TimeSpan_BinaryReadWrite_IsSymmetric() {
        TimeSpan value = TimeSpan.FromTicks( 1234567890123L );
        byte[] bytes = BufferConvert.ToBytes( value );
        Assert.Equal( value, BufferConvert.ReadTimeSpan( bytes ) );
        Assert.Equal( value, BufferConvert.ReadTimeSpan( bytes, 0 ) );
        Assert.Equal( value, BufferConvert.ReadTimeSpanOrNull( bytes ) );
        Assert.Equal( value, SafeConvert.ToTimeSpan( bytes ) );
        Assert.Equal( value, SafeConvert.To<TimeSpan>( bytes ) );
        Assert.Equal( bytes, SafeConvert.ToBytes( value ) );

        byte[] buffer = new byte[12];
        Assert.True( BufferConvert.TryWriteTimeSpan( value, buffer, 2 ) );
        Assert.Equal( value, BufferConvert.ReadTimeSpan( buffer, 2 ) );
        Assert.True( BufferConvert.TryWrite<TimeSpan>( value, buffer.AsSpan() ) );
        Assert.Equal( value, BufferConvert.ReadTimeSpan( buffer ) );

        byte[] bigEndian = BufferConvert.ToBytes( value, false );
        Assert.Equal( value, BufferConvert.ReadTimeSpan( bigEndian, false ) );
    }

    #endregion
}
