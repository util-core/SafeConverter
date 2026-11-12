using System;
using System.Buffers.Binary;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// 二进制读取与枚举路径。
/// 廉价操作每次调用轮换 16 个样本,避免常量折叠与循环外提。
/// </summary>
[MemoryDiagnoser]
[GroupBenchmarksBy( BenchmarkLogicalGroupRule.ByCategory )]
[CategoriesColumn]
public class BinaryAndEnumBenchmarks {

    [BenchmarkCategory( "byte[8]->long" )]
    [Benchmark( Baseline = true, OperationsPerInvoke = BenchmarkInputs.SampleCount )]
    public long Bcl_BinaryPrimitives() {
        long sum = 0;
        for ( int i = 0; i < BenchmarkInputs.SampleCount; i++ )
            sum += BinaryPrimitives.ReadInt64LittleEndian( BenchmarkInputs.Buffers[i] );
        return sum;
    }

    [BenchmarkCategory( "byte[8]->long" )]
    [Benchmark( OperationsPerInvoke = BenchmarkInputs.SampleCount )]
    public long SafeConverter_ReadInt64() {
        long sum = 0;
        for ( int i = 0; i < BenchmarkInputs.SampleCount; i++ )
            sum += BufferConvert.ReadInt64( BenchmarkInputs.Buffers[i] );
        return sum;
    }

    [BenchmarkCategory( "enum->int" )]
    [Benchmark( Baseline = true, OperationsPerInvoke = BenchmarkInputs.SampleCount )]
    public int Direct_Cast() {
        int sum = 0;
        for ( int i = 0; i < BenchmarkInputs.SampleCount; i++ )
            sum += (int)BenchmarkInputs.EnumValues[i];
        return sum;
    }

    [BenchmarkCategory( "enum->int" )]
    [Benchmark( OperationsPerInvoke = BenchmarkInputs.SampleCount )]
    public int SafeConverter_EnumToInt() {
        int sum = 0;
        for ( int i = 0; i < BenchmarkInputs.SampleCount; i++ )
            sum += SafeConvert.ToInt( BenchmarkInputs.EnumValues[i] );
        return sum;
    }

    [BenchmarkCategory( "string->enum" )]
    [Benchmark( Baseline = true )]
    public ProbeColor Bcl_EnumParse() {
        return System.Enum.Parse<ProbeColor>( BenchmarkInputs.EnumName );
    }

    [BenchmarkCategory( "string->enum" )]
    [Benchmark]
    public ProbeColor Bcl_EnumTryParse() {
        return System.Enum.TryParse<ProbeColor>( BenchmarkInputs.EnumName, true, out var value ) ? value : default;
    }

    [BenchmarkCategory( "string->enum" )]
    [Benchmark]
    public ProbeColor Bcl_EnumTryParseSpan() {
        return System.Enum.TryParse<ProbeColor>( BenchmarkInputs.EnumName.AsSpan(), true, out var value ) ? value : default;
    }

    [BenchmarkCategory( "string->enum" )]
    [Benchmark]
    public ProbeColor SafeConverter_StringToEnum() {
        return SafeConvert.To<ProbeColor>( BenchmarkInputs.EnumName );
    }
}
