using System;
using System.Runtime.CompilerServices;
using System.Text;
using BenchmarkDotNet.Attributes;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// 基础类型转换表 TryToBytes 小节:BCL 基线按源类型分别使用原引用、BitConverter、UTF8、GetBits 与 Guid.ToByteArray。
/// </summary>
[MemoryDiagnoser]
[WarmupCount(1)]
[IterationCount(3)]
[IterationTime(100)]
public class BasicTryToBytesBenchmarks {
    private readonly byte[][] _byteArrays;
    private readonly int[] _ints;
    private readonly long[] _longs;
    private readonly bool[] _bools;
    private readonly string[] _strings;
    private readonly decimal[] _decimals;
    private readonly Guid[] _guids;
    private int _cursor;

    public BasicTryToBytesBenchmarks() {
        _byteArrays = new byte[16][];
        _ints = new int[16];
        _longs = new long[16];
        _bools = new bool[16];
        _strings = new string[16];
        _decimals = new decimal[16];
        _guids = new Guid[16];
        for( int i = 0; i < 16; i++ ) {
            _byteArrays[i] = new byte[] { (byte)i, 0x01, 0x02, 0x03 };
            _ints[i] = 123456789 + i;
            _longs[i] = 123456789L + i;
            _bools[i] = i % 2 == 1;
            _strings[i] = "sample" + i;
            _decimals[i] = 123456789.9m + i;
            _guids[i] = new Guid( "3F2504E0-4F89-11D3-9A0C-0305E82C330" + i % 10 );
        }
    }

    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private byte[] SampleBytes() => _byteArrays[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private int SampleInt() => _ints[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private long SampleLong() => _longs[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private bool SampleBool() => _bools[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private string SampleString() => _strings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private decimal SampleDecimal() => _decimals[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private Guid SampleGuid() => _guids[_cursor++ & 15];

    [Benchmark]
    public byte[] Convert_Bytes() {
        return SampleBytes();
    }

    [Benchmark]
    public byte[] SafeConvert_Bytes() {
        return SafeConvert.TryToBytes( SampleBytes(), true, out byte[] value ) ? value : null;
    }

    [Benchmark]
    public byte[] Convert_Int() {
        return BitConverter.GetBytes( SampleInt() );
    }

    [Benchmark]
    public byte[] SafeConvert_Int() {
        return SafeConvert.TryToBytes( SampleInt(), true, out byte[] value ) ? value : null;
    }

    [Benchmark]
    public byte[] Convert_Long() {
        return BitConverter.GetBytes( SampleLong() );
    }

    [Benchmark]
    public byte[] SafeConvert_Long() {
        return SafeConvert.TryToBytes( SampleLong(), true, out byte[] value ) ? value : null;
    }

    [Benchmark]
    public byte[] Convert_Bool() {
        return BitConverter.GetBytes( SampleBool() );
    }

    [Benchmark]
    public byte[] SafeConvert_Bool() {
        return SafeConvert.TryToBytes( SampleBool(), true, out byte[] value ) ? value : null;
    }

    [Benchmark]
    public byte[] Convert_String() {
        return Encoding.UTF8.GetBytes( SampleString() );
    }

    [Benchmark]
    public byte[] SafeConvert_String() {
        return SafeConvert.TryToBytes( SampleString(), true, out byte[] value ) ? value : null;
    }

    [Benchmark]
    public int[] Convert_Decimal() {
        return decimal.GetBits( SampleDecimal() );
    }

    [Benchmark]
    public byte[] SafeConvert_Decimal() {
        return SafeConvert.TryToBytes( SampleDecimal(), true, out byte[] value ) ? value : null;
    }

    [Benchmark]
    public byte[] Convert_Guid() {
        return SampleGuid().ToByteArray();
    }

    [Benchmark]
    public byte[] SafeConvert_Guid() {
        return SafeConvert.TryToBytes( SampleGuid(), true, out byte[] value ) ? value : null;
    }
}
