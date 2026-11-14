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
