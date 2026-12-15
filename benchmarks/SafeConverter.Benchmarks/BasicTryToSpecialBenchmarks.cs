using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using BenchmarkDotNet.Attributes;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// 基础类型转换表 TryTo 小节:目标类型各异,均与对应 BCL Convert.ToXXX 对照。
/// </summary>
[MemoryDiagnoser]
[WarmupCount(1)]
[IterationCount(3)]
[IterationTime(100)]
public class BasicTryToBenchmarks {
    private readonly int[] _ints;
    private readonly string[] _intStrings;
    private readonly double[] _doubles;
    private readonly object[] _boxedInts;
    private readonly object[] _boxedDoubles;
    private readonly string[] _boolStrings;
    private readonly string[] _longStrings;
    private readonly string[] _doubleStrings;
    private readonly string[] _decimalStrings;
    private readonly string[] _dateStrings;
    private readonly string[] _guidStrings;
    private readonly string[] _timeSpanStrings;
    private int _cursor;

    public BasicTryToBenchmarks() {
        _ints = new int[16];
        _intStrings = new string[16];
        _doubles = new double[16];
        _boxedInts = new object[16];
        _boxedDoubles = new object[16];
        _boolStrings = new string[16];
        _longStrings = new string[16];
        _doubleStrings = new string[16];
        _decimalStrings = new string[16];
        _dateStrings = new string[16];
        _guidStrings = new string[16];
        _timeSpanStrings = new string[16];
        for ( int i = 0; i < 16; i++ ) {
            _ints[i] = 123456789 + i;
            _intStrings[i] = ( 123456789 + i ).ToString( CultureInfo.InvariantCulture );
            _doubles[i] = 1.5d + i;
            _boxedInts[i] = 123456789 + i;
            _boxedDoubles[i] = 1.5d + i;
            _boolStrings[i] = i % 2 == 0 ? "true" : "false";
            _longStrings[i] = ( 123456789L + i ).ToString( CultureInfo.InvariantCulture );
            _doubleStrings[i] = ( 1.5d + i ).ToString( CultureInfo.InvariantCulture );
            _decimalStrings[i] = ( 1.5m + i ).ToString( CultureInfo.InvariantCulture );
            _dateStrings[i] = new DateTime( 2020, 1, 1 ).AddDays( i ).ToString( "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture );
            _guidStrings[i] = new Guid( "3F2504E0-4F89-11D3-9A0C-0305E82C330" + i % 10 ).ToString( "D" );
            _timeSpanStrings[i] = TimeSpan.FromSeconds( 1 + i ).ToString( @"hh\:mm\:ss" );
        }
    }

    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private int SampleInt() => _ints[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedInt() => _boxedInts[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedDouble() => _boxedDoubles[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private string SampleIntString() => _intStrings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private double SampleDouble() => _doubles[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private string SampleBoolString() => _boolStrings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private string SampleLongString() => _longStrings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private string SampleDoubleString() => _doubleStrings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private string SampleDecimalString() => _decimalStrings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private string SampleDateString() => _dateStrings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private string SampleGuidString() => _guidStrings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private string SampleTimeSpanString() => _timeSpanStrings[_cursor++ & 15];

    #region int

    [Benchmark]
    public int Convert_Int_FromInt() {
        return Convert.ToInt32( SampleBoxedInt(), CultureInfo.InvariantCulture );
    }

    [Benchmark]
    public int SafeConvert_Int_FromInt() {
        return SafeConvert.TryTo<int>( SampleBoxedInt(), out int value ) ? value : 0;
    }

    [Benchmark]
    public int Convert_Int_FromString() {
        return Convert.ToInt32( SampleIntString(), CultureInfo.InvariantCulture );
    }

    [Benchmark]
    public int SafeConvert_Int_FromString() {
        return SafeConvert.TryTo<int>( SampleIntString(), out int value ) ? value : 0;
    }

    [Benchmark]
    public int Convert_Int_FromDouble() {
        return Convert.ToInt32( SampleBoxedDouble(), CultureInfo.InvariantCulture );
    }

    [Benchmark]
    public int SafeConvert_Int_FromDouble() {
        return SafeConvert.TryTo<int>( SampleBoxedDouble(), out int value ) ? value : 0;
    }

    #endregion

    #region bool / long / double / decimal

    [Benchmark]
    public bool Convert_Bool_FromString() {
        return Convert.ToBoolean( SampleBoolString(), CultureInfo.InvariantCulture );
    }

    [Benchmark]
    public bool SafeConvert_Bool_FromString() {
        return SafeConvert.TryTo<bool>( SampleBoolString(), out bool value ) && value;
    }

    [Benchmark]
    public long Convert_Long_FromString() {
        return Convert.ToInt64( SampleLongString(), CultureInfo.InvariantCulture );
    }

    [Benchmark]
    public long SafeConvert_Long_FromString() {
        return SafeConvert.TryTo<long>( SampleLongString(), out long value ) ? value : 0;
    }

    [Benchmark]
    public double Convert_Double_FromString() {
        return Convert.ToDouble( SampleDoubleString(), CultureInfo.InvariantCulture );
    }

    [Benchmark]
    public double SafeConvert_Double_FromString() {
        return SafeConvert.TryTo<double>( SampleDoubleString(), out double value ) ? value : 0;
    }

    [Benchmark]
    public decimal Convert_Decimal_FromString() {
        return Convert.ToDecimal( SampleDecimalString(), CultureInfo.InvariantCulture );
    }

    [Benchmark]
    public decimal SafeConvert_Decimal_FromString() {
        return SafeConvert.TryTo<decimal>( SampleDecimalString(), out decimal value ) ? value : 0;
    }

    #endregion

    #region DateTime / Guid / TimeSpan

    [Benchmark]
    public DateTime Convert_DateTime_FromString() {
        return Convert.ToDateTime( SampleDateString(), CultureInfo.InvariantCulture );
    }

    [Benchmark]
    public DateTime SafeConvert_DateTime_FromString() {
        return SafeConvert.TryTo<DateTime>( SampleDateString(), out DateTime value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_Guid_FromString() {
        return BasicBclBaselines.TryGuid( SampleGuidString() );
    }

    [Benchmark]
    public Guid SafeConvert_Guid_FromString() {
        return SafeConvert.TryTo<Guid>( SampleGuidString(), out Guid value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_TimeSpan_FromString() {
        return BasicBclBaselines.TryTimeSpan( SampleTimeSpanString() );
    }

    [Benchmark]
    public TimeSpan SafeConvert_TimeSpan_FromString() {
        return SafeConvert.TryTo<TimeSpan>( SampleTimeSpanString(), out TimeSpan value ) ? value : default;
    }

    #endregion

    #region string

    [Benchmark]
    public string Convert_String_FromInt() {
        return Convert.ToString( SampleBoxedInt(), CultureInfo.InvariantCulture );
    }

    [Benchmark]
    public string SafeConvert_String_FromInt() {
        return SafeConvert.TryTo<string>( SampleBoxedInt(), out string value ) ? value : default;
    }

    [Benchmark]
    public string Convert_String_FromDouble() {
        return Convert.ToString( SampleBoxedDouble(), CultureInfo.InvariantCulture );
    }

    [Benchmark]
    public string SafeConvert_String_FromDouble() {
        return SafeConvert.TryTo<string>( SampleBoxedDouble(), out string value ) ? value : default;
    }

    #endregion
}

/// <summary>
/// 基础类型转换表 TryToList 小节:仅支持 ReadOnlySpan&lt;char&gt;,BCL 基线为 Split + int.TryParse。
/// </summary>
[MemoryDiagnoser]
[WarmupCount(1)]
[IterationCount(3)]
[IterationTime(100)]
public class BasicTryToListBenchmarks {
    private readonly string[] _lists;
    private readonly string[] _mixedLists;
    private readonly string[] _spacedLists;
    private int _cursor;

    public BasicTryToListBenchmarks() {
        _lists = new string[16];
        _mixedLists = new string[16];
        _spacedLists = new string[16];
        for( int i = 0; i < 16; i++ ) {
            _lists[i] = "1,2," + ( 3 + i );
            _mixedLists[i] = "1, abc, " + ( 3 + i );
            _spacedLists[i] = " 1, 2, 3, " + ( 4 + i );
        }
    }

    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private string SampleString() => BasicConvertInputs.Strings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private string SampleInvalidString() => BasicConvertInputs.InvalidStrings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private string SampleList() => _lists[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private string SampleMixedList() => _mixedLists[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private string SampleSpacedList() => _spacedLists[_cursor++ & 15];

    [Benchmark]
    public int Convert_String() {
        return BasicBclBaselines.SplitToList( SampleString() )?.Count ?? 0;
    }

    [Benchmark]
    public int SafeConvert_String() {
        return SafeConvert.TryToList<int>( SampleString().AsSpan(), out List<int> value ) ? value.Count : 0;
    }

    [Benchmark]
    public int Convert_String_Invalid() {
        return BasicBclBaselines.SplitToList( SampleInvalidString() )?.Count ?? 0;
    }

    [Benchmark]
    public int SafeConvert_String_Invalid() {
        return SafeConvert.TryToList<int>( SampleInvalidString().AsSpan(), out List<int> value ) ? value.Count : 0;
    }

    [Benchmark]
    public int Convert_String_List() {
        return BasicBclBaselines.SplitToList( SampleList() )?.Count ?? 0;
    }

    [Benchmark]
    public int SafeConvert_String_List() {
        return SafeConvert.TryToList<int>( SampleList().AsSpan(), out List<int> value ) ? value.Count : 0;
    }

    [Benchmark]
    public int Convert_String_Mixed() {
        return BasicBclBaselines.SplitToList( SampleMixedList() )?.Count ?? 0;
    }

    [Benchmark]
    public int SafeConvert_String_Mixed() {
        return SafeConvert.TryToList<int>( SampleMixedList().AsSpan(), out List<int> value ) ? value.Count : 0;
    }

    [Benchmark]
    public int Convert_String_Spaced() {
        return BasicBclBaselines.SplitToList( SampleSpacedList() )?.Count ?? 0;
    }

    [Benchmark]
    public int SafeConvert_String_Spaced() {
        return SafeConvert.TryToList<int>( SampleSpacedList().AsSpan(), out List<int> value ) ? value.Count : 0;
    }
}
