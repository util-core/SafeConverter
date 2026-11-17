using System;
using System.Globalization;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// 日期时间文本解析:紧凑日期、常规格式、Unix 时间戳与日期族类型。
/// UTF-8 入口与 UTF-16 入口同输入对照,用于验证紧凑日期快速路径是否对齐。
/// </summary>
[MemoryDiagnoser]
[GroupBenchmarksBy( BenchmarkLogicalGroupRule.ByCategory )]
[CategoriesColumn]
public class DateTextBenchmarks {
    private static readonly string[] _compactDateFormats = { "yyyyMMddHHmmss", "yyyyMMdd" };

    [BenchmarkCategory( "compact-date-8" )]
    [Benchmark( Baseline = true )]
    public DateTime CompactDate8_Bcl() {
        return DateTime.TryParseExact( BenchmarkInputs.CompactDate, _compactDateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var value ) ? value : default;
    }

    [BenchmarkCategory( "compact-date-8" )]
    [Benchmark]
    public DateTime CompactDate8_Generic() {
        return CharSpanParser.TryParse<DateTime>( BenchmarkInputs.CompactDate, out var parsed ) ? parsed : default;
    }

    [BenchmarkCategory( "compact-date-8" )]
    [Benchmark]
    public DateTime CompactDate8_Utf8() {
        return ByteSpanParser.TryParse<DateTime>( BenchmarkInputs.Utf8CompactDate, out var parsed ) ? parsed : default;
    }

    [BenchmarkCategory( "compact-datetime-14" )]
    [Benchmark( Baseline = true )]
    public DateTime CompactDateTime14_Bcl() {
        return DateTime.TryParseExact( BenchmarkInputs.CompactDateTime, _compactDateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var value ) ? value : default;
    }

    [BenchmarkCategory( "compact-datetime-14" )]
    [Benchmark]
    public DateTime CompactDateTime14_Utf8() {
        return ByteSpanParser.TryParse<DateTime>( BenchmarkInputs.Utf8CompactDateTime, out var parsed ) ? parsed : default;
    }

    [BenchmarkCategory( "iso-datetime" )]
    [Benchmark( Baseline = true )]
    public DateTime Iso_Bcl() {
        return DateTime.Parse( BenchmarkInputs.DateTimeText, CultureInfo.InvariantCulture );
    }

    [BenchmarkCategory( "iso-datetime" )]
    [Benchmark]
    public DateTime Iso_Utf8() {
        return ByteSpanParser.TryParse<DateTime>( BenchmarkInputs.Utf8DateTimeText, out var parsed ) ? parsed : default;
    }

    [BenchmarkCategory( "unix-timestamp" )]
    [Benchmark]
    public DateTime Unix_Utf8Seconds() {
        return ByteSpanParser.TryParse<DateTime>( BenchmarkInputs.Utf8UnixSeconds, out var parsed ) ? parsed : default;
    }

    [BenchmarkCategory( "unix-timestamp" )]
    [Benchmark]
    public DateTime Unix_Utf8Milliseconds() {
        return ByteSpanParser.TryParse<DateTime>( BenchmarkInputs.Utf8UnixMilliseconds, out var parsed ) ? parsed : default;
    }

    [BenchmarkCategory( "dateonly" )]
    [Benchmark( Baseline = true )]
    public DateOnly DateOnly_Bcl() {
        return DateOnly.TryParse( BenchmarkInputs.DateOnlyText, CultureInfo.InvariantCulture, DateTimeStyles.None, out var value ) ? value : default;
    }

    [BenchmarkCategory( "dateonly" )]
    [Benchmark]
    public DateOnly DateOnly_Utf8() {
        return ByteSpanParser.TryParse<DateOnly>( BenchmarkInputs.Utf8DateOnlyText, out var parsed ) ? parsed : default;
    }

    [BenchmarkCategory( "timeonly" )]
    [Benchmark( Baseline = true )]
    public TimeOnly TimeOnly_Bcl() {
        return TimeOnly.TryParse( BenchmarkInputs.TimeOnlyText, CultureInfo.InvariantCulture, DateTimeStyles.None, out var value ) ? value : default;
    }

    [BenchmarkCategory( "timeonly" )]
    [Benchmark]
    public TimeOnly TimeOnly_Utf8() {
        return ByteSpanParser.TryParse<TimeOnly>( BenchmarkInputs.Utf8TimeOnlyText, out var parsed ) ? parsed : default;
    }

    [BenchmarkCategory( "timespan" )]
    [Benchmark( Baseline = true )]
    public TimeSpan TimeSpan_Bcl() {
        return TimeSpan.TryParse( BenchmarkInputs.StandardTimeSpanText, CultureInfo.InvariantCulture, out var value ) ? value : default;
    }

    [BenchmarkCategory( "duration-text" )]
    [Benchmark]
    public TimeSpan Duration_Parser() {
        return TimeSpanParser.TryParse( BenchmarkInputs.TimeSpanText.AsSpan(), out var value ) ? value : default;
    }

    [BenchmarkCategory( "duration-text" )]
    [Benchmark]
    public TimeSpan Duration_Utf8() {
        return ByteSpanParser.TryParse<TimeSpan>( BenchmarkInputs.Utf8TimeSpanText, out var parsed ) ? parsed : default;
    }

    [BenchmarkCategory( "datetimeoffset" )]
    [Benchmark( Baseline = true )]
    public DateTimeOffset Offset_Bcl() {
        return DateTimeOffset.Parse( BenchmarkInputs.DateTimeText, CultureInfo.InvariantCulture );
    }

    [BenchmarkCategory( "datetimeoffset" )]
    [Benchmark]
    public DateTimeOffset Offset_Utf8() {
        return ByteSpanParser.TryParse<DateTimeOffset>( BenchmarkInputs.Utf8DateTimeText, out var parsed ) ? parsed : default;
    }
}
