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
    public Guid ByteSpanParser_Guid() {
        return ByteSpanParser.Parse<Guid>( CoverageInputs.Utf8GuidText );
    }

    #endregion
}
