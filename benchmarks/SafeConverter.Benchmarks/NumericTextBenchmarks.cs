using System;
using System.Globalization;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// 数值文本与枚举解析:纯数字、容错格式、多点失败路径与枚举变体。
/// 同时覆盖 UTF-16 与 UTF-8 入口,用于量化数字快路径和入口固定成本。
/// </summary>
[MemoryDiagnoser]
[GroupBenchmarksBy( BenchmarkLogicalGroupRule.ByCategory )]
[CategoriesColumn]
public class NumericTextBenchmarks {
    [BenchmarkCategory( "digits->int" )]
    [Benchmark( Baseline = true )]
    public int Bcl_IntParse() {
        return int.Parse( BenchmarkInputs.Number, NumberStyles.Integer, CultureInfo.InvariantCulture );
    }

    [BenchmarkCategory( "digits->int" )]
    [Benchmark]
    public int CharSpanParser_Generic() {
        return CharSpanParser.TryParse<int>( BenchmarkInputs.Number, out var parsed ) ? parsed : default;
    }

    [BenchmarkCategory( "digits->int" )]
    [Benchmark]
    public int ByteSpanParser_Utf8() {
        return ByteSpanParser.TryParse<int>( BenchmarkInputs.Utf8Number, out var parsed ) ? parsed : default;
    }

    [BenchmarkCategory( "digits->int" )]
    [Benchmark]
    public int Bcl_Utf8TryParse() {
        return int.TryParse( BenchmarkInputs.Utf8Number, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value ) ? value : 0;
    }

    [BenchmarkCategory( "digits->long" )]
    [Benchmark( Baseline = true )]
    public long Bcl_LongParse() {
        return long.Parse( BenchmarkInputs.Number, NumberStyles.Integer, CultureInfo.InvariantCulture );
    }

    [BenchmarkCategory( "digits->long" )]
    [Benchmark]
    public long ByteSpanParser_Utf8Long() {
        return ByteSpanParser.TryParse<long>( BenchmarkInputs.Utf8Number, out var parsed ) ? parsed : default;
    }

    [BenchmarkCategory( "multiple-dots" )]
    [Benchmark]
    public int MultipleDots_CharGeneric() {
        return CharSpanParser.TryParse<int>( BenchmarkInputs.MultipleDotsNumber, out var parsed ) ? parsed : default;
    }

    [BenchmarkCategory( "multiple-dots" )]
    [Benchmark]
    public int MultipleDots_Utf8() {
        return ByteSpanParser.TryParse<int>( BenchmarkInputs.Utf8MultipleDots, out var parsed ) ? parsed : default;
    }

    [BenchmarkCategory( "enum-variants" )]
    [Benchmark( Baseline = true )]
    public ProbeColor Bcl_EnumTryParse() {
        return Enum.TryParse<ProbeColor>( BenchmarkInputs.EnumName, true, out var value ) ? value : default;
    }

    [BenchmarkCategory( "enum-variants" )]
    [Benchmark]
    public ProbeColor ByteSpanParser_Utf8Name() {
        return ByteSpanParser.TryParse<ProbeColor>( BenchmarkInputs.Utf8EnumName, out var parsed ) ? parsed : default;
    }
}
