using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using BenchmarkDotNet.Attributes;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// TryToUInt16 快慢路径拆分对照:现有单一大方法 vs 小入口 + 慢路径回退。
/// </summary>
[MemoryDiagnoser]
[ShortRunJob]
public class TryToUInt16FastPathBenchmarks {

    private readonly ushort[] _values = new ushort[16];
    private readonly ushort?[] _nullableValues = new ushort?[16];
    private readonly int[] _ints = new int[16];
    private readonly int?[] _nullableInts = new int?[16];
    private readonly string[] _strings = new string[16];
    private readonly long[] _longs = new long[16];
    private readonly decimal[] _decimals = new decimal[16];
    private readonly DateTime[] _dateTimes = new DateTime[16];
    private readonly object[] _boxedInts;

    private int _cursor;

    public TryToUInt16FastPathBenchmarks() {
        for( int i = 0; i < 16; i++ ) {
            _values[i] = (ushort)( 100 + i );
            _nullableValues[i] = (ushort)( 100 + i );
            _ints[i] = 100 + i;
            _nullableInts[i] = 100 + i;
            _strings[i] = ( 100 + i ).ToString( CultureInfo.InvariantCulture );
            _longs[i] = 100L + i;
            _decimals[i] = 100.9m + i;
            _dateTimes[i] = new DateTime( 2020, 1, 1 ).AddDays( i );
        }
        _boxedInts = CreateBoxed<int>( 100 );
    }

    [GlobalSetup]
    public void Validate() {
        ValidateAll( _values, "ushort" );
        ValidateAll( _nullableValues, "ushort?" );
        ValidateAll( _ints, "int" );
        ValidateAll( _nullableInts, "int?" );
        ValidateAll( _strings, "string" );
        ValidateAll( _longs, "long" );
        ValidateAll( _decimals, "decimal" );
        ValidateAll( _dateTimes, "DateTime" );
        ValidateAll( _boxedInts, "object(int)" );
    }

    private static void ValidateAll<T>( T[] values, string name ) {
        foreach( T value in values ) {
            bool current = SafeConvert.TryToUInt16( value, out ushort currentResult );
            bool fast = Fast( value, out ushort fastResult );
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

    private static bool ConvertIntToUShort( int value, out ushort result ) {
        if( value >= ushort.MinValue && value <= ushort.MaxValue ) {
            result = (ushort)value;
            return true;
        }
        result = default;
        return false;
    }

    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private static bool Fast<T>( T input, out ushort result ) {
        if( typeof( T ) == typeof( object ) )
            return SafeConvert.TryToUInt16( (object)input, out result );
        if( typeof( T ) == typeof( ushort ) ) {
            result = GenericTypeConverter.ToUShort( input );
            return true;
        }
        if( typeof( T ) == typeof( ushort? ) ) {
            if( input is null ) {
                result = default;
                return false;
            }
            result = GenericTypeConverter.ToNullableUShort( input ).GetValueOrDefault();
            return true;
        }
        if( typeof( T ) == typeof( int ) )
            return ConvertIntToUShort( GenericTypeConverter.ToInt( input ), out result );
        if( typeof( T ) == typeof( int? ) ) {
            if( input is null ) {
                result = default;
                return false;
            }
            return ConvertIntToUShort( GenericTypeConverter.ToNullableInt( input ).GetValueOrDefault(), out result );
        }
        if( typeof( T ) == typeof( string ) )
            return SafeConvert.TryToUInt16( (string)(object)input, out result );
        return SafeConvert.TryToUInt16( input, out result );
    }

    #region object / int

    [Benchmark( Baseline = true )]
    public ushort Current_Object_Int() {
        return SafeConvert.TryToUInt16( Sample( _boxedInts ), out ushort value ) ? value : (ushort)0;
    }

    [Benchmark]
    public ushort Fast_Object_Int() {
        return Fast( Sample( _boxedInts ), out ushort value ) ? value : (ushort)0;
    }

    [Benchmark]
    public ushort Current_Int() {
        return SafeConvert.TryToUInt16( Sample( _ints ), out ushort value ) ? value : (ushort)0;
    }

    [Benchmark]
    public ushort Fast_Int() {
        return Fast( Sample( _ints ), out ushort value ) ? value : (ushort)0;
    }

    [Benchmark]
    public ushort Current_NullableInt() {
        return SafeConvert.TryToUInt16( Sample( _nullableInts ), out ushort value ) ? value : (ushort)0;
    }

    [Benchmark]
    public ushort Fast_NullableInt() {
        return Fast( Sample( _nullableInts ), out ushort value ) ? value : (ushort)0;
    }

    #endregion

    #region ushort / string

    [Benchmark]
    public ushort Current_UShort() {
        return SafeConvert.TryToUInt16( Sample( _values ), out ushort value ) ? value : (ushort)0;
    }

    [Benchmark]
    public ushort Fast_UShort() {
        return Fast( Sample( _values ), out ushort value ) ? value : (ushort)0;
    }

    [Benchmark]
    public ushort Current_String() {
        return SafeConvert.TryToUInt16( Sample( _strings ), out ushort value ) ? value : (ushort)0;
    }

    [Benchmark]
    public ushort Fast_String() {
        return Fast( Sample( _strings ), out ushort value ) ? value : (ushort)0;
    }

    #endregion

    #region 回退路径

    [Benchmark]
    public ushort Current_Long() {
        return SafeConvert.TryToUInt16( Sample( _longs ), out ushort value ) ? value : (ushort)0;
    }

    [Benchmark]
    public ushort Fast_Long() {
        return Fast( Sample( _longs ), out ushort value ) ? value : (ushort)0;
    }

    [Benchmark]
    public ushort Current_Decimal() {
        return SafeConvert.TryToUInt16( Sample( _decimals ), out ushort value ) ? value : (ushort)0;
    }

    [Benchmark]
    public ushort Fast_Decimal() {
        return Fast( Sample( _decimals ), out ushort value ) ? value : (ushort)0;
    }

    [Benchmark]
    public ushort Current_DateTime() {
        return SafeConvert.TryToUInt16( Sample( _dateTimes ), out ushort value ) ? value : (ushort)0;
    }

    [Benchmark]
    public ushort Fast_DateTime() {
        return Fast( Sample( _dateTimes ), out ushort value ) ? value : (ushort)0;
    }

    #endregion
}
