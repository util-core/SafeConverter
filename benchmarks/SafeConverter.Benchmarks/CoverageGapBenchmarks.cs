using System;
using System.Globalization;
using System.Text;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// 覆盖盲区基准:可空目标、object 分发与 Flags 数值组合
/// </summary>
[MemoryDiagnoser]
[GroupBenchmarksBy( BenchmarkLogicalGroupRule.ByCategory )]
[CategoriesColumn]
public class CoverageGapBenchmarks {
    private static readonly byte[] _binaryInt = [123, 0, 0, 0];

    [BenchmarkCategory( "nullable-targets" )]
    [Benchmark]
    public int? Nullable_FromObject() {
        return SafeConvert.To<int?>( BenchmarkInputs.BoxedNumber );
    }

    [BenchmarkCategory( "nullable-targets" )]
    [Benchmark]
    public int? Nullable_FromBinary() {
        return SafeConvert.To<int?>( _binaryInt.AsSpan() );
    }

    [BenchmarkCategory( "nullable-targets" )]
    [Benchmark]
    public decimal? Nullable_DecimalFromObject() {
        return SafeConvert.To<decimal?>( BenchmarkInputs.BoxedNumber );
    }

    [BenchmarkCategory( "nullable-targets" )]
    [Benchmark]
    public TimeSpan? Nullable_TimeSpanFromObject() {
        return SafeConvert.To<TimeSpan?>( BenchmarkInputs.BoxedTimeSpanText );
    }

    [BenchmarkCategory( "object-targets" )]
    [Benchmark]
    public long Bcl_Long() {
        return System.Convert.ToInt64( BenchmarkInputs.BoxedNumber, CultureInfo.InvariantCulture );
    }

    [BenchmarkCategory( "object-targets" )]
    [Benchmark]
    public long SafeConvert_Long() {
        return SafeConvert.To<long>( BenchmarkInputs.BoxedNumber );
    }

    [BenchmarkCategory( "object-targets" )]
    [Benchmark]
    public double Bcl_Double() {
        return System.Convert.ToDouble( BenchmarkInputs.BoxedNumber, CultureInfo.InvariantCulture );
    }

    [BenchmarkCategory( "object-targets" )]
    [Benchmark]
    public double SafeConvert_Double() {
        return SafeConvert.To<double>( BenchmarkInputs.BoxedNumber );
    }

    [BenchmarkCategory( "object-targets" )]
    [Benchmark]
    public bool SafeConvert_Bool() {
        return SafeConvert.To<bool>( BenchmarkInputs.BoxedTrue );
    }

    [BenchmarkCategory( "object-targets" )]
    [Benchmark]
    public DateTime SafeConvert_DateTime() {
        return SafeConvert.To<DateTime>( BenchmarkInputs.BoxedDateTime );
    }

    [BenchmarkCategory( "object-targets" )]
    [Benchmark]
    public Guid SafeConvert_Guid() {
        return SafeConvert.To<Guid>( BenchmarkInputs.BoxedGuid );
    }

    [BenchmarkCategory( "object-targets" )]
    [Benchmark]
    public TimeSpan SafeConvert_TimeSpan() {
        return SafeConvert.To<TimeSpan>( BenchmarkInputs.BoxedTimeSpanText );
    }

    [BenchmarkCategory( "flags-value" )]
    [Benchmark]
    public ProbeAccess Flags_NumericCombination() {
        return SafeConvert.To<ProbeAccess>( BenchmarkInputs.EnumFlagsNumeric.AsSpan() );
    }

    [BenchmarkCategory( "flags-value" )]
    [Benchmark]
    public ProbeAccess Flags_NameCombination() {
        return SafeConvert.To<ProbeAccess>( BenchmarkInputs.EnumFlags.AsSpan() );
    }

    [BenchmarkCategory( "utf8-enum" )]
    [Benchmark( Baseline = true )]
    public int Utf8Enum_BclGetChars() {
        Span<char> buffer = stackalloc char[64];
        return Encoding.UTF8.GetChars( BenchmarkInputs.Utf8EnumName, buffer );
    }

    [BenchmarkCategory( "utf8-enum" )]
    [Benchmark]
    public ProbeColor Utf8Enum_SafeConverter() {
        return EnumParser.TryParse<ProbeColor>( BenchmarkInputs.Utf8EnumName, out ProbeColor value ) ? value : default;
    }
}
