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
    public DateTime ByteSpanParser_DateTime() {
        return ByteSpanParser.TryParse<DateTime>( CoverageInputs.Utf8DateTimeText, out var parsed ) ? parsed : default;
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
    public DateTimeOffset ByteSpanParser_DateTimeOffset() {
        return ByteSpanParser.TryParse<DateTimeOffset>( CoverageInputs.Utf8DateTimeOffsetText, out var parsed ) ? parsed : default;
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
    public DateOnly ByteSpanParser_DateOnly() {
        return ByteSpanParser.TryParse<DateOnly>( CoverageInputs.Utf8DateOnlyText, out var parsed ) ? parsed : default;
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
    public TimeOnly ByteSpanParser_TimeOnly() {
        return ByteSpanParser.TryParse<TimeOnly>( CoverageInputs.Utf8TimeOnlyText, out var parsed ) ? parsed : default;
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
    public TimeSpan ByteSpanParser_TimeSpan() {
        return ByteSpanParser.TryParse<TimeSpan>( CoverageInputs.Utf8TimeSpanText, out var parsed ) ? parsed : default;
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
    public Guid ByteSpanParser_Guid() {
        return ByteSpanParser.TryParse<Guid>( CoverageInputs.Utf8GuidText, out var parsed ) ? parsed : default;
    }

    #endregion
}
