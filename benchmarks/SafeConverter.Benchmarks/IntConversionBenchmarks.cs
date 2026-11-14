using System;
using System.Globalization;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// 核心整数转换热路径:成功路径、装箱入口、同型直返与窄化。
/// 每个 BenchmarkCategory 内以 BCL 或手写实现为基线计算 Ratio。
/// 廉价操作每次调用轮换 16 个样本,避免常量折叠与循环外提。
/// </summary>
[MemoryDiagnoser]
[GroupBenchmarksBy( BenchmarkLogicalGroupRule.ByCategory )]
[CategoriesColumn]
public class IntConversionBenchmarks {
    [BenchmarkCategory( "string->int" )]
    [Benchmark( Baseline = true )]
    public int Bcl_IntParse() {
        return int.Parse( BenchmarkInputs.Number, NumberStyles.Integer, CultureInfo.InvariantCulture );
    }

    [BenchmarkCategory( "string->int" )]
    [Benchmark]
    public int Bcl_IntTryParse() {
        return int.TryParse( BenchmarkInputs.Number, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value ) ? value : 0;
    }

    [BenchmarkCategory( "int->int" )]
    [Benchmark( Baseline = true, OperationsPerInvoke = BenchmarkInputs.SampleCount )]
    public int Direct_Return() {
        int sum = 0;
        for ( int i = 0; i < BenchmarkInputs.SampleCount; i++ )
            sum += BenchmarkInputs.IntValues[i];
        return sum;
    }

    [BenchmarkCategory( "long->byte" )]
    [Benchmark( Baseline = true, OperationsPerInvoke = BenchmarkInputs.SampleCount )]
    public int Manual_RangeCheck() {
        int sum = 0;
        for ( int i = 0; i < BenchmarkInputs.SampleCount; i++ ) {
            long value = BenchmarkInputs.ByteRangeLongs[i];
            sum += value >= byte.MinValue && value <= byte.MaxValue ? (byte)value : 0;
        }
        return sum;
    }

}
