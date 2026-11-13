using System;
using System.Globalization;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// 全时间类型文本入口矩阵。DateTimeOffset 使用带真实偏移量的输入,
/// 避免只测到"无偏移日期串"而漏掉偏移解析分支。
/// </summary>
[MemoryDiagnoser]
[GroupBenchmarksBy( BenchmarkLogicalGroupRule.ByCategory )]
[CategoriesColumn]
public class TemporalTextCoverageBenchmarks {

    #region DateTime

    [BenchmarkCategory( "datetime-text" )]
    [Benchmark( Baseline = true )]
    public DateTime Bcl_DateTime_Parse() {
        return DateTime.Parse( CoverageInputs.DateTimeText, CultureInfo.InvariantCulture );
    }

    [BenchmarkCategory( "datetime-text" )]
    [Benchmark]
    public DateTime SafeConvert_DateTime_String() {
        return SafeConvert.ToDateTime( CoverageInputs.DateTimeText );
    }

    [BenchmarkCategory( "datetime-text" )]
    [Benchmark]
    public DateTime SafeConvert_DateTime_Span() {
        return SafeConvert.ToDateTime( CoverageInputs.DateTimeText.AsSpan() );
    }

    [BenchmarkCategory( "datetime-text" )]
    [Benchmark]
    public DateTime SafeConvert_DateTime_Generic_Span() {
        return SafeConvert.To<DateTime>( CoverageInputs.DateTimeText.AsSpan() );
    }

    [BenchmarkCategory( "datetime-text" )]
    [Benchmark]
    public DateTime ByteSpanParser_DateTime() {
        return ByteSpanParser.Parse<DateTime>( CoverageInputs.Utf8DateTimeText );
    }

    #endregion

    #region DateTimeOffset

    [BenchmarkCategory( "datetimeoffset-text" )]
    [Benchmark( Baseline = true )]
    public DateTimeOffset Bcl_DateTimeOffset_Parse() {
        return DateTimeOffset.Parse( CoverageInputs.DateTimeOffsetText, CultureInfo.InvariantCulture );
    }

    [BenchmarkCategory( "datetimeoffset-text" )]
    [Benchmark]
    public DateTimeOffset SafeConvert_DateTimeOffset_String() {
        return SafeConvert.ToDateTimeOffset( CoverageInputs.DateTimeOffsetText );
    }

    [BenchmarkCategory( "datetimeoffset-text" )]
    [Benchmark]
    public DateTimeOffset SafeConvert_DateTimeOffset_Span() {
        return SafeConvert.ToDateTimeOffset( CoverageInputs.DateTimeOffsetText.AsSpan() );
    }

    [BenchmarkCategory( "datetimeoffset-text" )]
    [Benchmark]
    public DateTimeOffset SafeConvert_DateTimeOffset_Generic_Span() {
        return SafeConvert.To<DateTimeOffset>( CoverageInputs.DateTimeOffsetText.AsSpan() );
    }

    [BenchmarkCategory( "datetimeoffset-text" )]
    [Benchmark]
    public DateTimeOffset ByteSpanParser_DateTimeOffset() {
        return ByteSpanParser.Parse<DateTimeOffset>( CoverageInputs.Utf8DateTimeOffsetText );
    }

    #endregion

    #region DateOnly

    [BenchmarkCategory( "dateonly-text" )]
    [Benchmark( Baseline = true )]
    public DateOnly Bcl_DateOnly_Parse() {
        return DateOnly.Parse( CoverageInputs.DateOnlyText, CultureInfo.InvariantCulture );
    }

    [BenchmarkCategory( "dateonly-text" )]
    [Benchmark]
    public DateOnly SafeConvert_DateOnly_String() {
        return SafeConvert.ToDateOnly( CoverageInputs.DateOnlyText );
    }

    [BenchmarkCategory( "dateonly-text" )]
    [Benchmark]
    public DateOnly SafeConvert_DateOnly_Span() {
        return SafeConvert.ToDateOnly( CoverageInputs.DateOnlyText.AsSpan() );
    }

    [BenchmarkCategory( "dateonly-text" )]
    [Benchmark]
    public DateOnly SafeConvert_DateOnly_Generic_Span() {
        return SafeConvert.To<DateOnly>( CoverageInputs.DateOnlyText.AsSpan() );
    }

    [BenchmarkCategory( "dateonly-text" )]
    [Benchmark]
    public DateOnly ByteSpanParser_DateOnly() {
        return ByteSpanParser.Parse<DateOnly>( CoverageInputs.Utf8DateOnlyText );
    }

    #endregion

    #region TimeOnly

    [BenchmarkCategory( "timeonly-text" )]
    [Benchmark( Baseline = true )]
    public TimeOnly Bcl_TimeOnly_Parse() {
        return TimeOnly.Parse( CoverageInputs.TimeOnlyText, CultureInfo.InvariantCulture );
    }

    [BenchmarkCategory( "timeonly-text" )]
    [Benchmark]
    public TimeOnly SafeConvert_TimeOnly_String() {
        return SafeConvert.ToTimeOnly( CoverageInputs.TimeOnlyText );
    }

    [BenchmarkCategory( "timeonly-text" )]
    [Benchmark]
    public TimeOnly SafeConvert_TimeOnly_Span() {
        return SafeConvert.ToTimeOnly( CoverageInputs.TimeOnlyText.AsSpan() );
    }

    [BenchmarkCategory( "timeonly-text" )]
    [Benchmark]
    public TimeOnly SafeConvert_TimeOnly_Generic_Span() {
        return SafeConvert.To<TimeOnly>( CoverageInputs.TimeOnlyText.AsSpan() );
    }

    [BenchmarkCategory( "timeonly-text" )]
    [Benchmark]
    public TimeOnly ByteSpanParser_TimeOnly() {
        return ByteSpanParser.Parse<TimeOnly>( CoverageInputs.Utf8TimeOnlyText );
    }

    #endregion

    #region TimeSpan

    [BenchmarkCategory( "timespan-text" )]
    [Benchmark( Baseline = true )]
    public TimeSpan Bcl_TimeSpan_Parse() {
        return TimeSpan.Parse( CoverageInputs.TimeSpanText, CultureInfo.InvariantCulture );
    }

    [BenchmarkCategory( "timespan-text" )]
    [Benchmark]
    public TimeSpan SafeConvert_TimeSpan_String() {
        return SafeConvert.ToTimeSpan( CoverageInputs.TimeSpanText );
    }

    [BenchmarkCategory( "timespan-text" )]
    [Benchmark]
    public TimeSpan SafeConvert_TimeSpan_Span() {
        return SafeConvert.ToTimeSpan( CoverageInputs.TimeSpanText.AsSpan() );
    }

    [BenchmarkCategory( "timespan-text" )]
    [Benchmark]
    public TimeSpan SafeConvert_TimeSpan_Generic_Span() {
        return SafeConvert.To<TimeSpan>( CoverageInputs.TimeSpanText.AsSpan() );
    }

    [BenchmarkCategory( "timespan-text" )]
    [Benchmark]
    public TimeSpan ByteSpanParser_TimeSpan() {
        return ByteSpanParser.Parse<TimeSpan>( CoverageInputs.Utf8TimeSpanText );
    }

    #endregion

    #region Guid

    [BenchmarkCategory( "guid-text" )]
    [Benchmark( Baseline = true )]
    public Guid Bcl_Guid_Parse() {
        return Guid.Parse( CoverageInputs.GuidText );
    }

    [BenchmarkCategory( "guid-text" )]
    [Benchmark]
    public Guid SafeConvert_Guid_String() {
        return SafeConvert.ToGuid( CoverageInputs.GuidText );
    }

    [BenchmarkCategory( "guid-text" )]
    [Benchmark]
    public Guid SafeConvert_Guid_Span() {
        return SafeConvert.ToGuid( CoverageInputs.GuidText.AsSpan() );
    }

    [BenchmarkCategory( "guid-text" )]
    [Benchmark]
    public Guid SafeConvert_Guid_Generic_Span() {
        return SafeConvert.To<Guid>( CoverageInputs.GuidText.AsSpan() );
    }

    [BenchmarkCategory( "guid-text" )]
    [Benchmark]
    public Guid ByteSpanParser_Guid() {
        return ByteSpanParser.Parse<Guid>( CoverageInputs.Utf8GuidText );
    }

    #endregion
}
