using System;
using System.Globalization;
using BenchmarkDotNet.Attributes;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// TryTo&lt;TInput,TResult&gt; 双泛型入口基准:覆盖值类型/可空/字符串/object/枚举
/// 作为输入,数值、字符串、日期、枚举作为目标,并与直调类型化入口及单泛型
/// object 入口对照,用于分离分派开销与解析内核成本。
/// 输入按调用轮换 16 个样本,避免常量折叠与循环外提。
/// </summary>
[MemoryDiagnoser]
[ShortRunJob]
public class TryToTwoGenericBenchmarks {

    private readonly long[] _longs;
    private readonly long[] _longOverflows;
    private readonly int[] _ints;
    private readonly int?[] _nullableInts;
    private readonly int? _nullableIntNone = null;
    private readonly double[] _doubles;
    private readonly string[] _numberTexts;
    private readonly string[] _invalidTexts;
    private readonly string[] _dateTexts;
    private readonly string[] _enumNames;
    private readonly object[] _boxedInts;
    private readonly ProbeColor[] _enums;

    private int _cursor;

    public TryToTwoGenericBenchmarks() {
        _longs = new long[16];
        _longOverflows = new long[16];
        _ints = new int[16];
        _nullableInts = new int?[16];
        _doubles = new double[16];
        _numberTexts = new string[16];
        _invalidTexts = new string[16];
        _dateTexts = new string[16];
        _enumNames = new string[16];
        _boxedInts = new object[16];
        _enums = new ProbeColor[16];

        for ( int i = 0; i < 16; i++ ) {
            _longs[i] = 123456789L + i;
            _longOverflows[i] = 2147483648L + i;
            _ints[i] = 123456789 + i;
            _nullableInts[i] = 123456789 + i;
            _doubles[i] = 123456789.9d + i;
            _numberTexts[i] = ( 123456789 + i ).ToString( CultureInfo.InvariantCulture );
            _invalidTexts[i] = i == 0 ? "abc" : "abc" + (char)( 'a' + i );
            _dateTexts[i] = new DateTime( 2023, 1, 15 ).AddDays( i ).ToString( "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture );
            _enumNames[i] = ( i % 3 + 1 ) switch {
                1 => "Red",
                2 => "Green",
                _ => "Blue",
            };
            _boxedInts[i] = 123456789 + i;
            _enums[i] = (ProbeColor)( i % 3 + 1 );
        }
    }

    [GlobalSetup]
    public void Validate() {
        Ensure( SafeConvert.TryTo<long, int>( _longs[0], out int fromLong ) && fromLong == 123456789, "long -> int" );
        Ensure( SafeConvert.TryTo<long, int>( _longOverflows[0], out _ ) == false, "long -> int overflow" );
        Ensure( SafeConvert.TryTo<int, long>( _ints[0], out long fromInt ) && fromInt == 123456789, "int -> long" );
        Ensure( SafeConvert.TryTo<double, int>( _doubles[0], out int fromDouble ) && fromDouble == 123456789, "double -> int" );
        Ensure( SafeConvert.TryTo<string, int>( _numberTexts[0], out int fromText ) && fromText == 123456789, "string -> int" );
        Ensure( SafeConvert.TryTo<string, int>( _invalidTexts[0], out _ ) == false, "string -> int invalid" );
        Ensure( SafeConvert.TryTo<object, int>( _boxedInts[0], out int fromObject ) && fromObject == 123456789, "object -> int" );
        Ensure( SafeConvert.TryTo<int?, int>( _nullableInts[0], out int fromNullable ) && fromNullable == 123456789, "int? -> int" );
        Ensure( SafeConvert.TryTo<int?, int>( _nullableIntNone, out _ ) == false, "int? none -> int" );
        Ensure( SafeConvert.TryTo<string, DateTime>( _dateTexts[0], out DateTime fromDate ) && fromDate == new DateTime( 2023, 1, 15 ), "string -> DateTime" );
        Ensure( SafeConvert.TryTo<string, ProbeColor>( _enumNames[1], out ProbeColor fromEnumName ) && fromEnumName == ProbeColor.Green, "string -> enum" );
        Ensure( SafeConvert.TryTo<ProbeColor, string>( _enums[1], out string enumText ) && enumText == "Green", "enum -> string" );
        Ensure( SafeConvert.TryTo<int, object>( _ints[0], out object boxed ) && (int)boxed == 123456789, "int -> object" );
    }

    private T Sample<T>( T[] values ) {
        return values[_cursor++ & 15];
    }

    private object SampleObject( object[] values ) {
        return values[_cursor++ & 15];
    }

    #region 值类型输入

    [Benchmark]
    public int Direct_TryToInt32_Long() {
        return SafeConvert.TryToInt32( Sample( _longs ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TwoGeneric_Long_Int() {
        return SafeConvert.TryTo<long, int>( Sample( _longs ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TwoGeneric_Long_Int_Overflow() {
        return SafeConvert.TryTo<long, int>( Sample( _longOverflows ), out int value ) ? value : 0;
    }

    [Benchmark]
    public long TwoGeneric_Int_Long() {
        return SafeConvert.TryTo<int, long>( Sample( _ints ), out long value ) ? value : 0;
    }

    [Benchmark]
    public int TwoGeneric_Double_Int() {
        return SafeConvert.TryTo<double, int>( Sample( _doubles ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TwoGeneric_NullableInt_Int() {
        return SafeConvert.TryTo<int?, int>( Sample( _nullableInts ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TwoGeneric_NullableInt_Int_None() {
        return SafeConvert.TryTo<int?, int>( _nullableIntNone, out int value ) ? value : 0;
    }

    [Benchmark]
    public object TwoGeneric_Int_Object() {
        return SafeConvert.TryTo<int, object>( Sample( _ints ), out object value ) ? value : null;
    }

    #endregion

    #region 引用类型输入

    [Benchmark]
    public int Direct_TryToInt32_String() {
        return SafeConvert.TryToInt32( Sample( _numberTexts ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TwoGeneric_String_Int() {
        return SafeConvert.TryTo<string, int>( Sample( _numberTexts ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TwoGeneric_String_Int_Invalid() {
        return SafeConvert.TryTo<string, int>( Sample( _invalidTexts ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TwoGeneric_Object_Int() {
        return SafeConvert.TryTo<object, int>( SampleObject( _boxedInts ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int OldApi_Boxed_Long_Int() {
        return SafeConvert.TryTo<int>( (object)Sample( _longs ), out int value ) ? value : 0;
    }

    [Benchmark]
    public DateTime TwoGeneric_String_DateTime() {
        return SafeConvert.TryTo<string, DateTime>( Sample( _dateTexts ), out DateTime value ) ? value : DateTime.MinValue;
    }

    [Benchmark]
    public ProbeColor TwoGeneric_String_Enum() {
        return SafeConvert.TryTo<string, ProbeColor>( Sample( _enumNames ), out ProbeColor value ) ? value : ProbeColor.Red;
    }

    [Benchmark]
    public string TwoGeneric_Enum_String() {
        return SafeConvert.TryTo<ProbeColor, string>( Sample( _enums ), out string value ) ? value : string.Empty;
    }

    #endregion

    private static void Ensure( bool success, string caseName ) {
        if ( success == false )
            throw new InvalidOperationException( $"{caseName}: 期望成功,实际失败" );
    }

    private static void Ensure( bool success, int value, int expected, string caseName ) {
        if ( success == false || value != expected )
            throw new InvalidOperationException( $"{caseName}: 期望 {expected},实际 {value}({success})" );
    }
}
