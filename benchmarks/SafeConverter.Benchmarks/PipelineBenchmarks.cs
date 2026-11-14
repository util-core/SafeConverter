using System;
using System.Collections.Generic;
using System.Text;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// 管线与分配路径:文本清洗、UTF-8 基元、泛型入口与返回集合/数组的 API。
/// MemoryDiagnoser 用于核对分配断言,TryWrite 复用缓冲区应保持 0 B。
/// </summary>
[MemoryDiagnoser]
[GroupBenchmarksBy( BenchmarkLogicalGroupRule.ByCategory )]
[CategoriesColumn]
public class PipelineBenchmarks {
    private static readonly byte[] _utf8True = Encoding.UTF8.GetBytes( "true" );
    private static readonly byte[] _writeBuffer = new byte[16];

    [BenchmarkCategory( "clean-char" )]
    [Benchmark]
    public int CleanChar_Plain() {
        return SpanCleaner.Clean( BenchmarkInputs.Number.AsSpan() ).Length;
    }

    [BenchmarkCategory( "clean-char" )]
    [Benchmark]
    public int CleanChar_Quoted() {
        return SpanCleaner.Clean( BenchmarkInputs.CleanText.AsSpan() ).Length;
    }

    [BenchmarkCategory( "clean-char" )]
    [Benchmark]
    public int CleanChar_TrimAll() {
        return SpanCleaner.TrimAll( BenchmarkInputs.CleanText.AsSpan() ).Length;
    }

    [BenchmarkCategory( "clean-byte" )]
    [Benchmark]
    public int CleanByte_Plain() {
        return SpanCleaner.Clean( BenchmarkInputs.Utf8Number ).Length;
    }

    [BenchmarkCategory( "clean-byte" )]
    [Benchmark]
    public int CleanByte_Quoted() {
        return SpanCleaner.Clean( BenchmarkInputs.Utf8CleanText ).Length;
    }

    [BenchmarkCategory( "utf8-primitives" )]
    [Benchmark]
    public bool Utf8_Bool() {
        return ByteSpanParser.Parse<bool>( _utf8True );
    }

    [BenchmarkCategory( "utf8-primitives" )]
    [Benchmark]
    public decimal Utf8_Decimal() {
        return ByteSpanParser.Parse<decimal>( BenchmarkInputs.Utf8Decimal );
    }

    [BenchmarkCategory( "utf8-primitives" )]
    [Benchmark]
    public Guid Utf8_Guid() {
        return ByteSpanParser.Parse<Guid>( BenchmarkInputs.Utf8Guid );
    }

    [BenchmarkCategory( "utf8-primitives" )]
    [Benchmark]
    public ProbeColor Utf8_Enum() {
        return ByteSpanParser.Parse<ProbeColor>( BenchmarkInputs.Utf8EnumName );
    }

    [BenchmarkCategory( "allocating-apis" )]
    [Benchmark]
    public byte[] Alloc_ToBytesHex() {
        return BufferConvert.ToBytes( BenchmarkInputs.HexText );
    }

    [BenchmarkCategory( "allocating-apis" )]
    [Benchmark]
    public bool Alloc_TryWrite() {
        return BufferConvert.TryWriteInt32( 123456789, _writeBuffer.AsSpan() );
    }
}
