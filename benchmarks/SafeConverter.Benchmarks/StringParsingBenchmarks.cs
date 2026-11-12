using SafeConverter;
using System;
using System.Globalization;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;

namespace SafeConverterBenchmarks;

/// <summary>
/// 字符串解析:decimal、DateTime(标准与紧凑)、bool、Guid。
/// 对照 BCL 专用 API,呈现容错语义换来的成功路径成本。
/// </summary>
[MemoryDiagnoser]
[GroupBenchmarksBy( BenchmarkLogicalGroupRule.ByCategory )]
[CategoriesColumn]
public class StringParsingBenchmarks {

    private static readonly string[] _compactDateFormats = { "yyyyMMddHHmmss", "yyyyMMdd" };

    [BenchmarkCategory( "string->decimal" )]
    [Benchmark( Baseline = true )]
    public decimal Bcl_DecimalParse() {
        return decimal.Parse( BenchmarkInputs.Decimal, NumberStyles.Number, CultureInfo.InvariantCulture );
    }

    [BenchmarkCategory( "string->decimal" )]
    [Benchmark]
    public decimal SafeConvert_Decimal() {
        return SafeConvert.ToDecimal( BenchmarkInputs.Decimal );
    }

    [BenchmarkCategory( "string->datetime" )]
    [Benchmark( Baseline = true )]
    public DateTime Bcl_DateTimeParse() {
        return DateTime.Parse( BenchmarkInputs.DateTimeText, CultureInfo.InvariantCulture );
    }

    [BenchmarkCategory( "string->datetime" )]
    [Benchmark]
    public DateTime SafeConvert_DateTime() {
        return SafeConvert.ToDateTime( BenchmarkInputs.DateTimeText );
    }

    [BenchmarkCategory( "compact-datetime" )]
    [Benchmark( Baseline = true )]
    public DateTime Bcl_TryParseExact() {
        return DateTime.TryParseExact( BenchmarkInputs.CompactDateTime, _compactDateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var value ) ? value : default;
    }

    [BenchmarkCategory( "compact-datetime" )]
    [Benchmark]
    public DateTime SafeConvert_CompactDateTime() {
        return SafeConvert.ToDateTime( BenchmarkInputs.CompactDateTime );
    }

    [BenchmarkCategory( "string->bool" )]
    [Benchmark( Baseline = true )]
    public bool Bcl_BoolParse() {
        return bool.Parse( BenchmarkInputs.TrueString );
    }

    [BenchmarkCategory( "string->bool" )]
    [Benchmark]
    public bool SafeConvert_Bool() {
        return SafeConvert.ToBool( BenchmarkInputs.TrueString );
    }

    [BenchmarkCategory( "string->guid" )]
    [Benchmark( Baseline = true )]
    public Guid Bcl_GuidParse() {
        return Guid.Parse( BenchmarkInputs.Guid );
    }

    [BenchmarkCategory( "string->guid" )]
    [Benchmark]
    public Guid Bcl_GuidTryParse() {
        return Guid.TryParse( BenchmarkInputs.Guid, out var value ) ? value : Guid.Empty;
    }

    [BenchmarkCategory( "string->guid" )]
    [Benchmark]
    public Guid Bcl_GuidTryParseSpan() {
        return Guid.TryParse( BenchmarkInputs.Guid.AsSpan(), out var value ) ? value : Guid.Empty;
    }

    [BenchmarkCategory( "string->guid" )]
    [Benchmark]
    public Guid Bcl_GuidTryParseExactD() {
        return Guid.TryParseExact( BenchmarkInputs.Guid, "D", out var value ) ? value : Guid.Empty;
    }

    [BenchmarkCategory( "string->guid" )]
    [Benchmark]
    public Guid SafeConvert_Guid() {
        return SafeConvert.ToGuid( BenchmarkInputs.Guid );
    }
}
