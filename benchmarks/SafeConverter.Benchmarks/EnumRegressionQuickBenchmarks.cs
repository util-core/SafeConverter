using System;
using System.Text;
using BenchmarkDotNet.Attributes;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// 枚举既有快路径回归基准:实例、int、IsDefined、描述、Flags、可空与 object 入口
/// </summary>
[MemoryDiagnoser]
[ShortRunJob]
public class EnumRegressionQuickBenchmarks {
    private int _intFirst;
    private ProbeTwenty _instanceFirst;
    private string _nameFirst = string.Empty;
    private string _nameLast = string.Empty;
    private string _flagsName = string.Empty;
    private string _flagsNumeric = string.Empty;
    private byte[] _utf8NameLast = Array.Empty<byte>();
    private byte[] _utf8Flags = Array.Empty<byte>();
    private object _boxedInt = null;
    private object _boxedName = null;
    private object _boxedInstance = null;

    [GlobalSetup]
    public void Setup() {
        _intFirst = 1;
        _instanceFirst = ProbeTwenty.New;
        _nameFirst = "New";
        _nameLast = "Closed";
        _flagsName = "Read, Write";
        _flagsNumeric = "3";
        _utf8NameLast = Encoding.UTF8.GetBytes( _nameLast );
        _utf8Flags = Encoding.UTF8.GetBytes( _flagsName );
        _boxedInt = 1;
        _boxedName = _nameLast;
        _boxedInstance = ProbeTwenty.New;
    }

    [Benchmark]
    public bool TryParse_Int() {
        return EnumParser.TryParse<ProbeTwenty>( _intFirst, out _ );
    }

    [Benchmark]
    public bool TryParse_GenericInt() {
        return EnumParser.TryParse<int, ProbeTwenty>( _intFirst, out _ );
    }

    [Benchmark]
    public bool TryParseFromObject_BoxedInt() {
        return EnumParser.TryParseFromObject<ProbeTwenty>( _boxedInt, out _ );
    }

    [Benchmark]
    public bool TryParseFromObject_BoxedInstance() {
        return EnumParser.TryParseFromObject<ProbeTwenty>( _boxedInstance, out _ );
    }

    [Benchmark]
    public bool TryParseFromObject_BoxedName() {
        return EnumParser.TryParseFromObject<ProbeTwenty>( _boxedName, out _ );
    }

    [Benchmark]
    public Int128? TryGetNumericValue_Instance() {
        EnumParser.TryGetNumericValue( _instanceFirst, out Int128 value );
        return value;
    }

    [Benchmark]
    public bool TryGetNumericValue_String() {
        return EnumParser.TryGetNumericValue<ProbeTwenty>( _nameLast, out _ );
    }

    [Benchmark]
    public bool TryGetValue_Instance() {
        return EnumParser.TryGetValue( _instanceFirst, out _ );
    }

    [Benchmark]
    public bool IsDefined_Int() {
        return EnumParser.IsDefined<ProbeTwenty>( _intFirst );
    }

    [Benchmark]
    public bool IsDefined_Char_Last() {
        return EnumParser.IsDefined<ProbeTwenty>( _nameLast.AsSpan() );
    }

    [Benchmark]
    public bool IsDefined_Utf8_Last() {
        return EnumParser.IsDefined<ProbeTwenty>( _utf8NameLast );
    }

    [Benchmark]
    public bool TryGetDescription_Instance() {
        return EnumParser.TryGetDescription( _instanceFirst, out _ );
    }

    [Benchmark]
    public bool TryGetDescription_Int() {
        return EnumParser.TryGetDescription<ProbeTwenty>( _intFirst, out _ );
    }

    [Benchmark]
    public int GetItems() {
        return EnumParser.GetItems<ProbeTwenty>().Count;
    }

    [Benchmark]
    public bool TryParse_Flags_Name() {
        return EnumParser.TryParse<ProbeAccess>( _flagsName.AsSpan(), out _ );
    }

    [Benchmark]
    public bool TryParse_Flags_Numeric() {
        return EnumParser.TryParse<ProbeAccess>( _flagsNumeric.AsSpan(), out _ );
    }

    [Benchmark]
    public bool TryParse_Flags_Utf8() {
        return EnumParser.TryParse<ProbeAccess>( _utf8Flags, out _ );
    }

    [Benchmark]
    public bool TryParse_Nullable_NameLast() {
        return EnumParser.TryParse<ProbeTwenty?>( _nameLast.AsSpan(), out _ );
    }

    [Benchmark]
    public bool TryParse_Char_NameFirst() {
        return EnumParser.TryParse<ProbeTwenty>( _nameFirst.AsSpan(), out _ );
    }

    [Benchmark]
    public bool TryParse_Char_NameLast() {
        return EnumParser.TryParse<ProbeTwenty>( _nameLast.AsSpan(), out _ );
    }

    [Benchmark]
    public bool TryParse_Utf8_NameLast() {
        return EnumParser.TryParse<ProbeTwenty>( _utf8NameLast, out _ );
    }
}
