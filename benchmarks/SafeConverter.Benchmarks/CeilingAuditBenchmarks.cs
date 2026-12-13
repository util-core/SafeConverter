using System;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// 天花板复核:泛型入口的装箱路径与无装箱替代路径对照
/// </summary>
[ShortRunJob]
[MemoryDiagnoser]
public class CeilingAuditBenchmarks {

    #region 字段

    private static readonly long[] _longs = [ 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16 ];
    private static readonly int[] _ints = [ 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16 ];
    private int _index;
    private static string _stringSink;
    private static ProbeColor _enumSink;

    #endregion

    #region 枚举目标:值类型入参

    [Benchmark( Baseline = true )]
    public bool TryTo_Long_To_Enum() {
        long value = _longs[_index++ & 15];
        return SafeConvert.TryTo<long, ProbeColor>( value, out _ );
    }

    [Benchmark]
    public bool EnumParser_Long_To_Enum() {
        long value = _longs[_index++ & 15];
        return EnumParser.TryParse<long, ProbeColor>( value, out _ );
    }

    [Benchmark]
    public bool TryTo_Int_To_Enum() {
        int value = _ints[_index++ & 15];
        return SafeConvert.TryTo<int, ProbeColor>( value, out _ );
    }

    [Benchmark]
    public bool EnumParser_Int_To_Enum() {
        int value = _ints[_index++ & 15];
        return EnumParser.TryParse<int, ProbeColor>( value, out _ );
    }

    [Benchmark]
    public bool EnumParser_Int_To_Enum_Sunk() {
        int value = _ints[_index++ & 15];
        bool ok = EnumParser.TryParse<int, ProbeColor>( value, out ProbeColor color );
        _enumSink = color;
        return ok;
    }

    #endregion

    #region 字符串目标:值类型入参

    [Benchmark]
    public bool TryTo_Int_To_String() {
        int value = _ints[_index++ & 15];
        return SafeConvert.TryTo<int, string>( value, out _ );
    }

    [Benchmark]
    public bool TryTo_Int_To_String_Sunk() {
        int value = _ints[_index++ & 15];
        bool ok = SafeConvert.TryTo<int, string>( value, out string text );
        _stringSink = text;
        return ok;
    }

    [Benchmark]
    public bool TryTo_Int_To_Enum_Sunk() {
        int value = _ints[_index++ & 15];
        bool ok = SafeConvert.TryTo<int, ProbeColor>( value, out ProbeColor color );
        _enumSink = color;
        return ok;
    }

    #endregion

    #region 其它两泛型路径

    [Benchmark]
    public bool TryTo_Int_To_NullableInt() {
        int value = _ints[_index++ & 15];
        return SafeConvert.TryTo<int, int?>( value, out _ );
    }

    [Benchmark]
    public bool TryTo_Int_To_NullableEnum() {
        int value = _ints[_index++ & 15];
        return SafeConvert.TryTo<int, ProbeColor?>( value, out _ );
    }

    [Benchmark]
    public bool TryTo_Enum_To_Int() {
        ProbeColor value = (ProbeColor)( _index++ & 3 ) + 1;
        return SafeConvert.TryTo<ProbeColor, int>( value, out _ );
    }

    [Benchmark]
    public bool TryTo_String_To_Enum() {
        string value = _index++ % 2 == 0 ? "Red" : "Blue";
        return SafeConvert.TryTo<string, ProbeColor>( value, out _ );
    }

    #endregion
}
