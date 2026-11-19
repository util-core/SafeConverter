using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using BenchmarkDotNet.Attributes;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// TryToInt32 快速路径拆分对照:现有单一大方法 vs 小入口 + 慢路径回退。
/// 只用于验证“拆分热路径是否能减少调用/分派开销”，不改变生产实现。
/// </summary>
[MemoryDiagnoser]
[ShortRunJob]
public class TryToInt32FastPathBenchmarks {

    private readonly int[] _ints = new int[16];
    private readonly int?[] _nullableInts = new int?[16];
    private readonly string[] _strings = new string[16];
    private readonly long[] _longs = new long[16];
    private readonly double[] _doubles = new double[16];
    private readonly decimal[] _decimals = new decimal[16];
    private readonly object[] _boxedInts;
    private readonly object[] _boxedStrings;

    private int _cursor;

    public TryToInt32FastPathBenchmarks() {
        for( int i = 0; i < 16; i++ ) {
            _ints[i] = 123456789 + i;
            _nullableInts[i] = 123456789 + i;
            _strings[i] = ( 123456789 + i ).ToString( CultureInfo.InvariantCulture );
            _longs[i] = 123456789L + i;
            _doubles[i] = 123456789.9d + i;
            _decimals[i] = 123456789.9m + i;
        }
        _boxedInts = CreateBoxed<int>( 123456789 );
        _boxedStrings = CreateBoxed<string>( "123456789" );
    }

    [GlobalSetup]
    public void Validate() {
        ValidateAll( _ints, "int" );
        ValidateAll( _nullableInts, "int?" );
        ValidateAll( _strings, "string" );
        ValidateAll( _longs, "long" );
        ValidateAll( _doubles, "double" );
        ValidateAll( _decimals, "decimal" );
        ValidateAll( _boxedInts, "object(int)" );
        ValidateAll( _boxedStrings, "object(string)" );
    }

    private static void ValidateAll<T>( T[] values, string name ) {
        foreach( T value in values ) {
            bool current = SafeConvert.TryToInt32( value, out int currentResult );
            bool fast = Fast( value, out int fastResult );
            if( current != fast || ( current && currentResult != fastResult ) )
                throw new InvalidOperationException( $"{name}: current=({current},{currentResult}) fast=({fast},{fastResult})" );
        }
    }

    private T Sample<T>( T[] values ) {
        return values[_cursor++ & 15];
    }

    private static object[] CreateBoxed<T>( T seed ) {
        var values = new object[16];
        for( int i = 0; i < values.Length; i++ )
            values[i] = seed;
        return values;
    }

    /// <summary>
    /// 拆分方案:常见类型走小分支,其余回退到现有实现
    /// </summary>
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private static bool Fast<T>( T input, out int result ) {
        if( typeof( T ) == typeof( int ) ) {
            result = GenericTypeConverter.ToInt( input );
            return true;
        }
        if( typeof( T ) == typeof( int? ) ) {
            if( input is null ) {
                result = default;
                return false;
            }
            result = GenericTypeConverter.ToNullableInt( input ).GetValueOrDefault();
            return true;
        }
        if( typeof( T ) == typeof( string ) ) {
            string text = (string)(object)input;
            return CharSpanParser.TryParseInt32( text.AsSpan(), out result );
        }
        if( typeof( T ) == typeof( object ) )
            return SafeConvert.TryToInt32ObjectDirect( (object)input, out result );
        if( typeof( T ) == typeof( long ) ) {
            long value = GenericTypeConverter.ToLong( input );
            if( value >= int.MinValue && value <= int.MaxValue ) {
                result = (int)value;
                return true;
            }
            result = default;
            return false;
        }
        return SafeConvert.TryToInt32( input, out result );
    }

    #region int

    [Benchmark( Baseline = true )]
    public int Current_Int() {
        return SafeConvert.TryToInt32( Sample( _ints ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int Fast_Int() {
        return Fast( Sample( _ints ), out int value ) ? value : 0;
    }

    #endregion

    #region int?

    [Benchmark]
    public int Current_NullableInt() {
        return SafeConvert.TryToInt32( Sample( _nullableInts ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int Fast_NullableInt() {
        return Fast( Sample( _nullableInts ), out int value ) ? value : 0;
    }

    #endregion

    #region string

    [Benchmark]
    public int Current_String() {
        return SafeConvert.TryToInt32( Sample( _strings ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int Fast_String() {
        return Fast( Sample( _strings ), out int value ) ? value : 0;
    }

    #endregion

    #region long

    [Benchmark]
    public int Current_Long() {
        return SafeConvert.TryToInt32( Sample( _longs ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int Fast_Long() {
        return Fast( Sample( _longs ), out int value ) ? value : 0;
    }

    #endregion

    #region double / decimal (回退路径)

    [Benchmark]
    public int Current_Double() {
        return SafeConvert.TryToInt32( Sample( _doubles ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int Fast_Double() {
        return Fast( Sample( _doubles ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int Current_Decimal() {
        return SafeConvert.TryToInt32( Sample( _decimals ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int Fast_Decimal() {
        return Fast( Sample( _decimals ), out int value ) ? value : 0;
    }

    #endregion

    #region object

    [Benchmark]
    public int Current_Object_Int() {
        return SafeConvert.TryToInt32( Sample( _boxedInts ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int Fast_Object_Int() {
        return Fast( Sample( _boxedInts ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int Current_Object_String() {
        return SafeConvert.TryToInt32( Sample( _boxedStrings ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int Fast_Object_String() {
        return Fast( Sample( _boxedStrings ), out int value ) ? value : 0;
    }

    #endregion
}
