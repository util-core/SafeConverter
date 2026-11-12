using SafeConverter;
using System;
using System.Globalization;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;

namespace SafeConverterBenchmarks;

/// <summary>
/// 失败路径:脏数据与窄化溢出。
/// 对照实现用 try/catch 承担异常成本,这是 SafeConverter 零抛错设计的核心收益场景。
/// </summary>
[MemoryDiagnoser]
[GroupBenchmarksBy( BenchmarkLogicalGroupRule.ByCategory )]
[CategoriesColumn]
public class FailurePathBenchmarks {

    [BenchmarkCategory( "dirty-string" )]
    [Benchmark( Baseline = true )]
    public int Bcl_String_TryCatch() {
        try {
            return Convert.ToInt32( BenchmarkInputs.Dirty, CultureInfo.InvariantCulture );
        }
        catch ( FormatException ) {
            return 0;
        }
    }

    [BenchmarkCategory( "dirty-string" )]
    [Benchmark]
    public int SafeConvert_Dirty_Default() {
        return SafeConvert.ToInt( BenchmarkInputs.Dirty );
    }

    [BenchmarkCategory( "dirty-string" )]
    [Benchmark]
    public int? SafeConvert_Dirty_OrNull() {
        return SafeConvert.ToIntOrNull( BenchmarkInputs.Dirty );
    }

    [BenchmarkCategory( "narrowing-overflow" )]
    [Benchmark( Baseline = true )]
    public byte Bcl_Narrowing_TryCatch() {
        try {
            return Convert.ToByte( BenchmarkInputs.OverflowLongs[0] );
        }
        catch ( OverflowException ) {
            return 0;
        }
    }

    [BenchmarkCategory( "narrowing-overflow" )]
    [Benchmark]
    public byte SafeConvert_Narrowing_Default() {
        return SafeConvert.ToByte( BenchmarkInputs.OverflowLongs[0] );
    }

    [BenchmarkCategory( "narrowing-overflow" )]
    [Benchmark]
    public byte? SafeConvert_Narrowing_OrNull() {
        return SafeConvert.ToByteOrNull( BenchmarkInputs.OverflowLongs[0] );
    }
}
