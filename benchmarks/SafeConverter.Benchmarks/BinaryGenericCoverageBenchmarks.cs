using System;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// SafeConvert.To&lt;T&gt;(ReadOnlySpan&lt;byte&gt;) 泛型二进制分发全类型矩阵,
/// 同时覆盖可空目标,用于量化泛型类型链的成本。
/// </summary>
[MemoryDiagnoser]
[GroupBenchmarksBy( BenchmarkLogicalGroupRule.ByCategory )]
[CategoriesColumn]
public class BinaryGenericCoverageBenchmarks {

    [BenchmarkCategory( "binary-generic" )]
    [Benchmark]
    public bool To_Bool_Binary() {
        return SafeConvert.To<bool>( CoverageInputs.Buffers[0].AsSpan() );
    }

    [BenchmarkCategory( "binary-generic" )]
    [Benchmark]
    public byte To_Byte_Binary() {
        return SafeConvert.To<byte>( CoverageInputs.Buffers[0].AsSpan() );
    }

    [BenchmarkCategory( "binary-generic" )]
    [Benchmark]
    public sbyte To_SByte_Binary() {
        return SafeConvert.To<sbyte>( CoverageInputs.Buffers[0].AsSpan() );
    }

    [BenchmarkCategory( "binary-generic" )]
    [Benchmark]
    public short To_Short_Binary() {
        return SafeConvert.To<short>( CoverageInputs.Buffers[0].AsSpan() );
    }

    [BenchmarkCategory( "binary-generic" )]
    [Benchmark]
    public ushort To_UShort_Binary() {
        return SafeConvert.To<ushort>( CoverageInputs.Buffers[0].AsSpan() );
    }

    [BenchmarkCategory( "binary-generic" )]
    [Benchmark]
    public int To_Int_Binary() {
        return SafeConvert.To<int>( CoverageInputs.Buffers[0].AsSpan() );
    }

    [BenchmarkCategory( "binary-generic" )]
    [Benchmark]
    public uint To_UInt_Binary() {
        return SafeConvert.To<uint>( CoverageInputs.Buffers[0].AsSpan() );
    }

    [BenchmarkCategory( "binary-generic" )]
    [Benchmark]
    public long To_Long_Binary() {
        return SafeConvert.To<long>( CoverageInputs.Buffers[0].AsSpan() );
    }

    [BenchmarkCategory( "binary-generic" )]
    [Benchmark]
    public ulong To_ULong_Binary() {
        return SafeConvert.To<ulong>( CoverageInputs.Buffers[0].AsSpan() );
    }

    [BenchmarkCategory( "binary-generic" )]
    [Benchmark]
    public float To_Float_Binary() {
        return SafeConvert.To<float>( CoverageInputs.Buffers[0].AsSpan() );
    }

    [BenchmarkCategory( "binary-generic" )]
    [Benchmark]
    public double To_Double_Binary() {
        return SafeConvert.To<double>( CoverageInputs.Buffers[0].AsSpan() );
    }

    [BenchmarkCategory( "binary-generic" )]
    [Benchmark]
    public decimal To_Decimal_Binary() {
        return SafeConvert.To<decimal>( CoverageInputs.Buffers[0].AsSpan() );
    }

    [BenchmarkCategory( "binary-generic" )]
    [Benchmark]
    public char To_Char_Binary() {
        return SafeConvert.To<char>( CoverageInputs.Buffers[0].AsSpan() );
    }

    [BenchmarkCategory( "binary-generic" )]
    [Benchmark]
    public DateTime To_DateTime_Binary() {
        return SafeConvert.To<DateTime>( CoverageInputs.Buffers[0].AsSpan() );
    }

    [BenchmarkCategory( "binary-generic" )]
    [Benchmark]
    public TimeSpan To_TimeSpan_Binary() {
        return SafeConvert.To<TimeSpan>( CoverageInputs.Buffers[0].AsSpan() );
    }

    [BenchmarkCategory( "binary-generic" )]
    [Benchmark]
    public Guid To_Guid_Binary() {
        return SafeConvert.To<Guid>( CoverageInputs.Buffers[0].AsSpan() );
    }

    [BenchmarkCategory( "binary-generic" )]
    [Benchmark]
    public string To_String_Binary() {
        return SafeConvert.To<string>( CoverageInputs.BinaryString.AsSpan() );
    }

    [BenchmarkCategory( "binary-generic" )]
    [Benchmark]
    public byte[] To_Bytes_Binary() {
        return SafeConvert.To<byte[]>( CoverageInputs.Buffers[0].AsSpan() );
    }

    [BenchmarkCategory( "binary-generic" )]
    [Benchmark]
    public bool? To_Bool_Nullable_Binary() {
        return SafeConvert.To<bool?>( CoverageInputs.Buffers[0].AsSpan() );
    }

    [BenchmarkCategory( "binary-generic" )]
    [Benchmark]
    public byte? To_Byte_Nullable_Binary() {
        return SafeConvert.To<byte?>( CoverageInputs.Buffers[0].AsSpan() );
    }

    [BenchmarkCategory( "binary-generic" )]
    [Benchmark]
    public sbyte? To_SByte_Nullable_Binary() {
        return SafeConvert.To<sbyte?>( CoverageInputs.Buffers[0].AsSpan() );
    }

    [BenchmarkCategory( "binary-generic" )]
    [Benchmark]
    public short? To_Short_Nullable_Binary() {
        return SafeConvert.To<short?>( CoverageInputs.Buffers[0].AsSpan() );
    }

    [BenchmarkCategory( "binary-generic" )]
    [Benchmark]
    public ushort? To_UShort_Nullable_Binary() {
        return SafeConvert.To<ushort?>( CoverageInputs.Buffers[0].AsSpan() );
    }

    [BenchmarkCategory( "binary-generic" )]
    [Benchmark]
    public int? To_Int_Nullable_Binary() {
        return SafeConvert.To<int?>( CoverageInputs.Buffers[0].AsSpan() );
    }

    [BenchmarkCategory( "binary-generic" )]
    [Benchmark]
    public uint? To_UInt_Nullable_Binary() {
        return SafeConvert.To<uint?>( CoverageInputs.Buffers[0].AsSpan() );
    }

    [BenchmarkCategory( "binary-generic" )]
    [Benchmark]
    public long? To_Long_Nullable_Binary() {
        return SafeConvert.To<long?>( CoverageInputs.Buffers[0].AsSpan() );
    }

    [BenchmarkCategory( "binary-generic" )]
    [Benchmark]
    public ulong? To_ULong_Nullable_Binary() {
        return SafeConvert.To<ulong?>( CoverageInputs.Buffers[0].AsSpan() );
    }

    [BenchmarkCategory( "binary-generic" )]
    [Benchmark]
    public float? To_Float_Nullable_Binary() {
        return SafeConvert.To<float?>( CoverageInputs.Buffers[0].AsSpan() );
    }

    [BenchmarkCategory( "binary-generic" )]
    [Benchmark]
    public double? To_Double_Nullable_Binary() {
        return SafeConvert.To<double?>( CoverageInputs.Buffers[0].AsSpan() );
    }

    [BenchmarkCategory( "binary-generic" )]
    [Benchmark]
    public decimal? To_Decimal_Nullable_Binary() {
        return SafeConvert.To<decimal?>( CoverageInputs.Buffers[0].AsSpan() );
    }

    [BenchmarkCategory( "binary-generic" )]
    [Benchmark]
    public char? To_Char_Nullable_Binary() {
        return SafeConvert.To<char?>( CoverageInputs.Buffers[0].AsSpan() );
    }

    [BenchmarkCategory( "binary-generic" )]
    [Benchmark]
    public DateTime? To_DateTime_Nullable_Binary() {
        return SafeConvert.To<DateTime?>( CoverageInputs.Buffers[0].AsSpan() );
    }

    [BenchmarkCategory( "binary-generic" )]
    [Benchmark]
    public TimeSpan? To_TimeSpan_Nullable_Binary() {
        return SafeConvert.To<TimeSpan?>( CoverageInputs.Buffers[0].AsSpan() );
    }

    [BenchmarkCategory( "binary-generic" )]
    [Benchmark]
    public Guid? To_Guid_Nullable_Binary() {
        return SafeConvert.To<Guid?>( CoverageInputs.Buffers[0].AsSpan() );
    }
}
