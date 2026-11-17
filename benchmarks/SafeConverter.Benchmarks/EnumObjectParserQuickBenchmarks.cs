using System;
using BenchmarkDotNet.Attributes;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// 装箱枚举取值快速基准
/// </summary>
[MemoryDiagnoser]
[ShortRunJob]
public class EnumObjectParserQuickBenchmarks {
    private object _boxed = ProbeTwenty.Closed;

    [Benchmark]
    public Int128? TryGetNumericValue_Object() {
        return EnumParser.TryGetNumericValue<ProbeTwenty>( _boxed, out Int128 value ) ? value : null;
    }

    [Benchmark]
    public bool TryGetValue_Object() {
        return EnumParser.TryGetValue<ProbeTwenty>( _boxed, out _ );
    }

    [Benchmark]
    public bool TryGetDescription_Object() {
        return EnumParser.TryGetDescription<ProbeTwenty>( _boxed, out _ );
    }
}
