using System;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// Guid 轮换输入对照:每类 16 个不同输入,避免固定输入被 JIT/BDN 提前计算,
/// 用于核对固定输入基准中 BCL 数字是否偏乐观。
/// </summary>
[MemoryDiagnoser]
[GroupBenchmarksBy( BenchmarkLogicalGroupRule.ByCategory )]
[CategoriesColumn]
public class GuidRotatingBenchmarks {

    private static readonly string[] _guids = CreateGuids();

    private static string[] CreateGuids() {
        var values = new string[BenchmarkInputs.SampleCount];
        for ( int i = 0; i < values.Length; i++ )
            values[i] = new Guid( i + 1, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 ).ToString( "D" );
        return values;
    }

    [BenchmarkCategory( "guid-rotating" )]
    [Benchmark( OperationsPerInvoke = BenchmarkInputs.SampleCount )]
    public int Bcl_Parse_String() {
        Guid guid = default;
        for ( int i = 0; i < BenchmarkInputs.SampleCount; i++ )
            guid = Guid.Parse( _guids[i] );
        return guid.GetHashCode();
    }

    [BenchmarkCategory( "guid-rotating" )]
    [Benchmark( OperationsPerInvoke = BenchmarkInputs.SampleCount )]
    public int Bcl_TryParse_String() {
        Guid guid = default;
        for ( int i = 0; i < BenchmarkInputs.SampleCount; i++ )
            Guid.TryParse( _guids[i], out guid );
        return guid.GetHashCode();
    }

    [BenchmarkCategory( "guid-rotating" )]
    [Benchmark( OperationsPerInvoke = BenchmarkInputs.SampleCount )]
    public int Bcl_TryParse_Span() {
        Guid guid = default;
        for ( int i = 0; i < BenchmarkInputs.SampleCount; i++ )
            Guid.TryParse( _guids[i].AsSpan(), out guid );
        return guid.GetHashCode();
    }

    [BenchmarkCategory( "guid-rotating" )]
    [Benchmark( OperationsPerInvoke = BenchmarkInputs.SampleCount )]
    public int Bcl_TryParseExactD() {
        Guid guid = default;
        for ( int i = 0; i < BenchmarkInputs.SampleCount; i++ )
            Guid.TryParseExact( _guids[i], "D", out guid );
        return guid.GetHashCode();
    }

    [BenchmarkCategory( "guid-rotating" )]
    [Benchmark( OperationsPerInvoke = BenchmarkInputs.SampleCount )]
    public int SafeConvert_String() {
        Guid guid = default;
        for ( int i = 0; i < BenchmarkInputs.SampleCount; i++ )
            guid = SafeConvert.ToGuid( _guids[i] );
        return guid.GetHashCode();
    }

    [BenchmarkCategory( "guid-rotating" )]
    [Benchmark( OperationsPerInvoke = BenchmarkInputs.SampleCount )]
    public int SafeConvert_Span() {
        Guid guid = default;
        for ( int i = 0; i < BenchmarkInputs.SampleCount; i++ )
            guid = SafeConvert.ToGuid( _guids[i].AsSpan() );
        return guid.GetHashCode();
    }
}
