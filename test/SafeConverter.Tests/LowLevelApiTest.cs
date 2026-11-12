using System;
using SafeConverter;
using Xunit;

namespace SafeConverter.Tests;

/// <summary>
/// 低层公开 API 覆盖测试
/// </summary>
[Collection( "TimeConvertGlobalSwitches" )]
public class LowLevelApiTest {

    #region SpanCleaner

    /// <summary>
    /// 测试 Trim/TrimAll/Unquote/Clean 的字符与字节重载
    /// </summary>
    [Fact]
    public void SpanCleaner_PublicMethods_Work() {
        Assert.Equal( "ab", SpanCleaner.Trim( "  ab  " ).ToString() );
        Assert.Equal( " ab ", SpanCleaner.Trim( "   ab   " ).ToString() );
        Assert.Equal( "ab", SpanCleaner.Trim( "   ab   ", true ).ToString() );
        Assert.Equal( "ab", SpanCleaner.TrimAll( " \t\nab\r " ).ToString() );
        Assert.Equal( "ab", SpanCleaner.Unquote( "'ab'" ).ToString() );
        Assert.Equal( "ab", SpanCleaner.Unquote( "\"ab\"" ).ToString() );
        Assert.Equal( "ab", SpanCleaner.Clean( "  ' ab '  " ).ToString() );

        byte[] B( string text ) => System.Text.Encoding.UTF8.GetBytes( text );
        Assert.Equal( "ab", System.Text.Encoding.UTF8.GetString( SpanCleaner.Trim( B( "  ab  " ) ) ) );
        Assert.Equal( "ab", System.Text.Encoding.UTF8.GetString( SpanCleaner.TrimAll( B( " \t\nab\r " ) ) ) );
        Assert.Equal( "ab", System.Text.Encoding.UTF8.GetString( SpanCleaner.Unquote( B( "'ab'" ) ) ) );
        Assert.Equal( "ab", System.Text.Encoding.UTF8.GetString( SpanCleaner.Clean( B( "  ' ab '  " ) ) ) );
    }

    #endregion

    #region TimeConvert

    /// <summary>
    /// 测试可空 Normalize 重载
    /// </summary>
    [Fact]
    public void TimeConvert_NullableNormalize_Works() {
        Assert.Null( TimeConvert.Normalize( (DateTime?)null ) );
        Assert.Null( TimeConvert.Normalize( (DateTimeOffset?)null ) );

        DateTime date = new DateTime( 2023, 1, 1, 0, 0, 0, DateTimeKind.Unspecified );
        DateTime? normalizedDate = TimeConvert.Normalize( (DateTime?)date );
        Assert.NotNull( normalizedDate );
        Assert.Equal( DateTimeKind.Local, normalizedDate.Value.Kind );

        DateTimeOffset offset = new DateTimeOffset( 2023, 1, 1, 0, 0, 0, TimeSpan.FromHours( 8 ) );
        DateTimeOffset? normalizedOffset = TimeConvert.Normalize( (DateTimeOffset?)offset );
        Assert.NotNull( normalizedOffset );
        Assert.Equal( offset, normalizedOffset.Value );
    }

    #endregion

    #region GenericTypeConverter

    /// <summary>
    /// 测试 DateTimeOffset/DateOnly/TimeOnly/TimeSpan 的正向与反向桥
    /// </summary>
    [Fact]
    public void GenericTypeConverter_DateBridges_Work() {
        DateTimeOffset offset = new DateTimeOffset( 2023, 1, 1, 12, 30, 0, TimeSpan.FromHours( 8 ) );
        Assert.Equal( offset, GenericTypeConverter.FromDateTimeOffset<DateTimeOffset>( offset ) );
        Assert.Equal( offset, GenericTypeConverter.ToDateTimeOffset( offset ) );
        Assert.Equal( offset, GenericTypeConverter.ToNullableDateTimeOffset( (DateTimeOffset?)offset ).Value );

        DateOnly dateOnly = new DateOnly( 2023, 1, 1 );
        Assert.Equal( dateOnly, GenericTypeConverter.FromDateOnly<DateOnly>( dateOnly ) );
        Assert.Equal( dateOnly, GenericTypeConverter.ToDateOnly( dateOnly ) );
        Assert.Equal( dateOnly, GenericTypeConverter.ToNullableDateOnly( (DateOnly?)dateOnly ).Value );

        TimeOnly timeOnly = new TimeOnly( 12, 30 );
        Assert.Equal( timeOnly, GenericTypeConverter.FromTimeOnly<TimeOnly>( timeOnly ) );
        Assert.Equal( timeOnly, GenericTypeConverter.ToTimeOnly( timeOnly ) );
        Assert.Equal( timeOnly, GenericTypeConverter.ToNullableTimeOnly( (TimeOnly?)timeOnly ).Value );

        TimeSpan timeSpan = TimeSpan.FromMinutes( 90 );
        Assert.Equal( timeSpan, GenericTypeConverter.FromTimeSpan<TimeSpan>( timeSpan ) );
        Assert.Equal( timeSpan, GenericTypeConverter.ToTimeSpan( timeSpan ) );
        Assert.Equal( timeSpan, GenericTypeConverter.ToNullableTimeSpan( (TimeSpan?)timeSpan ).Value );
    }

    #endregion

    #region BufferConvert 非 OrNull 读取

    /// <summary>
    /// 测试长度不足时非 OrNull 读取返回默认值
    /// </summary>
    [Fact]
    public void BufferConvert_NonOrNullReads_ReturnDefaultOnShortBuffer() {
        byte[] empty = Array.Empty<byte>();
        Assert.False( BufferConvert.ReadBool( empty ) );
        Assert.Equal( (byte)0, BufferConvert.ReadByte( empty ) );
        Assert.Equal( (sbyte)0, BufferConvert.ReadSByte( empty ) );
        Assert.Equal( (short)0, BufferConvert.ReadInt16( empty ) );
        Assert.Equal( (ushort)0, BufferConvert.ReadUInt16( empty ) );
        Assert.Equal( 0, BufferConvert.ReadInt32( empty ) );
        Assert.Equal( 0U, BufferConvert.ReadUInt32( empty ) );
        Assert.Equal( 0L, BufferConvert.ReadInt64( empty ) );
        Assert.Equal( 0UL, BufferConvert.ReadUInt64( empty ) );
        Assert.Equal( 0f, BufferConvert.ReadSingle( empty ) );
        Assert.Equal( 0d, BufferConvert.ReadDouble( empty ) );
        Assert.Equal( 0m, BufferConvert.ReadDecimal( empty ) );
        Assert.Equal( '\0', BufferConvert.ReadChar( empty ) );
        Assert.Equal( default( DateTime ), BufferConvert.ReadDateTime( empty ) );
        Assert.Equal( Guid.Empty, BufferConvert.ReadGuid( empty ) );
        Assert.Equal( default( TimeSpan ), BufferConvert.ReadTimeSpan( empty ) );
    }

    #endregion
}
