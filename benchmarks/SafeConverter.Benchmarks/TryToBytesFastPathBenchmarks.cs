using System;
using System.Runtime.CompilerServices;
using BenchmarkDotNet.Attributes;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// TryToBytes 快慢路径拆分对照:现有 入口→Core 两跳 vs 小入口内联高频类型。
/// </summary>
[MemoryDiagnoser]
[ShortRunJob]
public class TryToBytesFastPathBenchmarks {

    private readonly byte[][] _byteArrays = new byte[16][];
    private readonly int[] _ints = new int[16];
    private readonly long[] _longs = new long[16];
    private readonly bool[] _bools = new bool[16];
    private readonly byte[] _bytes = new byte[16];
    private readonly string[] _strings = new string[16];
    private readonly decimal[] _decimals = new decimal[16];
    private readonly Guid[] _guids = new Guid[16];

    private int _cursor;

    public TryToBytesFastPathBenchmarks() {
        for( int i = 0; i < 16; i++ ) {
            _byteArrays[i] = new byte[] { (byte)i, 0x01, 0x02, 0x03 };
            _ints[i] = 123456789 + i;
            _longs[i] = 123456789L + i;
            _bools[i] = i % 2 == 0;
            _bytes[i] = (byte)( 100 + i );
            _strings[i] = "sample" + i;
            _decimals[i] = 123456789.9m + i;
            _guids[i] = new Guid( "3F2504E0-4F89-11D3-9A0C-0305E82C330" + ( i % 10 ) );
        }
    }

    [GlobalSetup]
    public void Validate() {
        ValidateAll( _byteArrays, "byte[]" );
        ValidateAll( _ints, "int" );
        ValidateAll( _longs, "long" );
        ValidateAll( _bools, "bool" );
        ValidateAll( _bytes, "byte" );
        ValidateAll( _strings, "string" );
        ValidateAll( _decimals, "decimal" );
        ValidateAll( _guids, "Guid" );
    }

    private static void ValidateAll<T>( T[] values, string name ) {
        foreach( T value in values ) {
            bool current = SafeConvert.TryToBytes( value, true, out byte[] currentResult );
            bool fast = Fast( value, true, out byte[] fastResult );
            if( current != fast || ( current && !currentResult.AsSpan().SequenceEqual( fastResult ) ) )
                throw new InvalidOperationException( $"{name}: 结果不一致" );
        }
    }

    private T Sample<T>( T[] values ) {
        return values[_cursor++ & 15];
    }

    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private static bool Fast<T>( T input, bool isLittleEndian, out byte[] result ) {
        result = null;
        if( default( T ) is null && input is null )
            return false;
        if( typeof( T ) == typeof( byte[] ) ) {
            result = GenericTypeConverter.ToByteArray( input );
            return result != null;
        }
        if( typeof( T ) == typeof( int ) ) {
            result = BufferConvert.ToBytes( GenericTypeConverter.ToInt( input ), isLittleEndian );
            return true;
        }
        if( typeof( T ) == typeof( long ) ) {
            result = BufferConvert.ToBytes( GenericTypeConverter.ToLong( input ), isLittleEndian );
            return true;
        }
        if( typeof( T ) == typeof( bool ) ) {
            result = BufferConvert.ToBytes( GenericTypeConverter.ToBool( input ) );
            return true;
        }
        if( typeof( T ) == typeof( byte ) ) {
            result = BufferConvert.ToBytes( GenericTypeConverter.ToByte( input ) );
            return true;
        }
        if( typeof( T ) == typeof( string ) ) {
            result = BufferConvert.ToBytes( GenericTypeConverter.ToString( input ) );
            return result != null;
        }
        return SafeConvert.TryToBytes( input, isLittleEndian, out result );
    }

    #region byte[] / int

    [Benchmark( Baseline = true )]
    public int Current_Bytes() {
        return SafeConvert.TryToBytes( Sample( _byteArrays ), true, out byte[] value ) ? value.Length : 0;
    }

    [Benchmark]
    public int Fast_Bytes() {
        return Fast( Sample( _byteArrays ), true, out byte[] value ) ? value.Length : 0;
    }

    [Benchmark]
    public int Current_Int() {
        return SafeConvert.TryToBytes( Sample( _ints ), true, out byte[] value ) ? value.Length : 0;
    }

    [Benchmark]
    public int Fast_Int() {
        return Fast( Sample( _ints ), true, out byte[] value ) ? value.Length : 0;
    }

    #endregion

    #region long / bool

    [Benchmark]
    public int Current_Long() {
        return SafeConvert.TryToBytes( Sample( _longs ), true, out byte[] value ) ? value.Length : 0;
    }

    [Benchmark]
    public int Fast_Long() {
        return Fast( Sample( _longs ), true, out byte[] value ) ? value.Length : 0;
    }

    [Benchmark]
    public int Current_Bool() {
        return SafeConvert.TryToBytes( Sample( _bools ), true, out byte[] value ) ? value.Length : 0;
    }

    [Benchmark]
    public int Fast_Bool() {
        return Fast( Sample( _bools ), true, out byte[] value ) ? value.Length : 0;
    }

    #endregion

    #region byte / string

    [Benchmark]
    public int Current_Byte() {
        return SafeConvert.TryToBytes( Sample( _bytes ), true, out byte[] value ) ? value.Length : 0;
    }

    [Benchmark]
    public int Fast_Byte() {
        return Fast( Sample( _bytes ), true, out byte[] value ) ? value.Length : 0;
    }

    [Benchmark]
    public int Current_String() {
        return SafeConvert.TryToBytes( Sample( _strings ), true, out byte[] value ) ? value.Length : 0;
    }

    [Benchmark]
    public int Fast_String() {
        return Fast( Sample( _strings ), true, out byte[] value ) ? value.Length : 0;
    }

    #endregion

    #region 回退路径

    [Benchmark]
    public int Current_Decimal() {
        return SafeConvert.TryToBytes( Sample( _decimals ), true, out byte[] value ) ? value.Length : 0;
    }

    [Benchmark]
    public int Fast_Decimal() {
        return Fast( Sample( _decimals ), true, out byte[] value ) ? value.Length : 0;
    }

    [Benchmark]
    public int Current_Guid() {
        return SafeConvert.TryToBytes( Sample( _guids ), true, out byte[] value ) ? value.Length : 0;
    }

    [Benchmark]
    public int Fast_Guid() {
        return Fast( Sample( _guids ), true, out byte[] value ) ? value.Length : 0;
    }

    #endregion
}
