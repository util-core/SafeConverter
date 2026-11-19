using System;
using System.Globalization;
using BenchmarkDotNet.Attributes;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// 通用 TryTo 基线:各目标类型 × 各源类型的耗时分布,用于判断是否有优化空间。
/// </summary>
[MemoryDiagnoser]
[ShortRunJob]
public class TryToGeneralBenchmarks {

    private readonly object[] _boxedInts;
    private readonly object[] _boxedBools;
    private readonly object[] _boxedDoubles;
    private readonly string[] _numberStrings;
    private readonly string[] _boolStrings;
    private readonly string[] _doubleStrings;
    private readonly string[] _dateStrings;
    private readonly string[] _guidStrings;
    private readonly string[] _spanStrings;

    private int _cursor;

    public TryToGeneralBenchmarks() {
        _boxedInts = CreateBoxed<int>( 123456789 );
        _boxedBools = CreateBoxed<bool>( true );
        _boxedDoubles = CreateBoxed<double>( 1.5d );
        _numberStrings = new string[16];
        _boolStrings = new string[16];
        _doubleStrings = new string[16];
        _dateStrings = new string[16];
        _guidStrings = new string[16];
        _spanStrings = new string[16];
        for( int i = 0; i < 16; i++ ) {
            _numberStrings[i] = ( 123456789 + i ).ToString( CultureInfo.InvariantCulture );
            _boolStrings[i] = i % 2 == 0 ? "true" : "false";
            _doubleStrings[i] = ( 1.5d + i ).ToString( CultureInfo.InvariantCulture );
            _dateStrings[i] = new DateTime( 2020, 1, 1 ).AddDays( i ).ToString( "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture );
            _guidStrings[i] = new Guid( "3F2504E0-4F89-11D3-9A0C-0305E82C330" + ( i % 10 ) ).ToString( "D" );
            _spanStrings[i] = TimeSpan.FromSeconds( i * 10 + 1 ).ToString( @"hh\:mm\:ss" );
        }
    }

    private object SampleObject( object[] values ) {
        return values[_cursor++ & 15];
    }

    private string SampleString( string[] values ) {
        return values[_cursor++ & 15];
    }

    private static object[] CreateBoxed<T>( T seed ) {
        var values = new object[16];
        for( int i = 0; i < values.Length; i++ )
            values[i] = seed;
        return values;
    }

    #region T = int

    [Benchmark( Baseline = true )]
    public int TryTo_Int_FromBoxedInt() {
        return SafeConvert.TryTo<int>( SampleObject( _boxedInts ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryTo_Int_FromString() {
        return SafeConvert.TryTo<int>( SampleString( _numberStrings ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryTo_Int_FromDouble() {
        return SafeConvert.TryTo<int>( SampleObject( _boxedDoubles ), out int value ) ? value : 0;
    }

    #endregion

    #region T = long / bool

    [Benchmark]
    public long TryTo_Long_FromString() {
        return SafeConvert.TryTo<long>( SampleString( _numberStrings ), out long value ) ? value : 0;
    }

    [Benchmark]
    public bool TryTo_Bool_FromString() {
        return SafeConvert.TryTo<bool>( SampleString( _boolStrings ), out bool value ) && value;
    }

    [Benchmark]
    public bool TryTo_Bool_FromBoxedInt() {
        return SafeConvert.TryTo<bool>( SampleObject( _boxedInts ), out bool value ) && value;
    }

    #endregion

    #region T = double / decimal

    [Benchmark]
    public double TryTo_Double_FromString() {
        return SafeConvert.TryTo<double>( SampleString( _doubleStrings ), out double value ) ? value : 0;
    }

    [Benchmark]
    public decimal TryTo_Decimal_FromString() {
        return SafeConvert.TryTo<decimal>( SampleString( _doubleStrings ), out decimal value ) ? value : 0;
    }

    #endregion

    #region T = string

    [Benchmark]
    public string TryTo_String_FromBoxedInt() {
        return SafeConvert.TryTo<string>( SampleObject( _boxedInts ), out string value ) ? value : string.Empty;
    }

    [Benchmark]
    public string TryTo_String_FromBoxedDouble() {
        return SafeConvert.TryTo<string>( SampleObject( _boxedDoubles ), out string value ) ? value : string.Empty;
    }

    #endregion

    #region T = 日期族(晚分支值类型)

    [Benchmark]
    public DateTime TryTo_DateTime_FromString() {
        return SafeConvert.TryTo<DateTime>( SampleString( _dateStrings ), out DateTime value ) ? value : DateTime.MinValue;
    }

    [Benchmark]
    public Guid TryTo_Guid_FromString() {
        return SafeConvert.TryTo<Guid>( SampleString( _guidStrings ), out Guid value ) ? value : Guid.Empty;
    }

    [Benchmark]
    public TimeSpan TryTo_TimeSpan_FromString() {
        return SafeConvert.TryTo<TimeSpan>( SampleString( _spanStrings ), out TimeSpan value ) ? value : TimeSpan.Zero;
    }

    [Benchmark]
    public TimeSpan TryToTimeSpan_Generic_String() {
        return SafeConvert.TryToTimeSpan( SampleString( _spanStrings ), out TimeSpan value ) ? value : TimeSpan.Zero;
    }

    [Benchmark]
    public TimeSpan TryToTimeSpan_Object_String() {
        return SafeConvert.TryToTimeSpan( (object)SampleString( _spanStrings ), out TimeSpan value ) ? value : TimeSpan.Zero;
    }

    #endregion

    #region T = byte[]

    [Benchmark]
    public int TryTo_Bytes_FromString() {
        return SafeConvert.TryTo<byte[]>( SampleString( _numberStrings ), out byte[] value ) ? value.Length : 0;
    }

    #endregion
}
