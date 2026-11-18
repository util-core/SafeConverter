using System;
using System.Text;
using BenchmarkDotNet.Attributes;

namespace SafeConverterBenchmarks;

/// <summary>
/// byte[] 结果数组分配策略专项基准:清零分配与未初始化分配
/// </summary>
[MemoryDiagnoser]
[ShortRunJob]
public class ByteArrayAllocationBenchmarks {
    [Params( 6, 300, 4096, 16384 )]
    public int Length { get; set; }

    private string _text = string.Empty;
    private byte[] _utf8 = Array.Empty<byte>();

    [GlobalSetup]
    public void Setup() {
        _text = new string( 'a', Length );
        _utf8 = Encoding.UTF8.GetBytes( _text );
    }

    [Benchmark]
    public int Old_Utf8Encode() {
        int byteCount = Encoding.UTF8.GetByteCount( _text.AsSpan() );
        byte[] bytes = new byte[byteCount];
        Encoding.UTF8.GetBytes( _text.AsSpan(), bytes );
        return bytes.Length;
    }

    [Benchmark]
    public int New_Utf8Encode() {
        int byteCount = Encoding.UTF8.GetByteCount( _text.AsSpan() );
        byte[] bytes = GC.AllocateUninitializedArray<byte>( byteCount );
        Encoding.UTF8.GetBytes( _text.AsSpan(), bytes );
        return bytes.Length;
    }

    [Benchmark]
    public int Old_Clone() {
        byte[] copy = _utf8.AsSpan().ToArray();
        return copy.Length;
    }

    [Benchmark]
    public int New_Clone() {
        byte[] copy = GC.AllocateUninitializedArray<byte>( _utf8.Length );
        _utf8.AsSpan().CopyTo( copy );
        return copy.Length;
    }
}
