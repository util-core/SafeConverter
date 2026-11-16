using System;
using BenchmarkDotNet.Attributes;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// UTF-8 与 UTF-16 两个 TryParse 重载对比:20 成员业务状态枚举,首尾成员与名称/值文本全组合
/// </summary>
[MemoryDiagnoser]
[BenchmarkCategory( "utf8-vs-char" )]
public class Utf8VsCharBenchmarks {
    private static string NameFirst = "New";
    private static string NameLast = "Closed";
    private static string ValueFirst = "1";
    private static string ValueLast = "20";
    private static byte[] Utf8NameFirst = "New"u8.ToArray();
    private static byte[] Utf8NameLast = "Closed"u8.ToArray();
    private static byte[] Utf8ValueFirst = "1"u8.ToArray();
    private static byte[] Utf8ValueLast = "20"u8.ToArray();

    #region UTF-16

    [Benchmark]
    public bool Char_Name_First() {
        return EnumParser.TryParse<ProbeTwenty>( NameFirst.AsSpan(), out _ );
    }

    [Benchmark]
    public bool Char_Name_Last() {
        return EnumParser.TryParse<ProbeTwenty>( NameLast.AsSpan(), out _ );
    }

    [Benchmark]
    public bool Char_Value_First() {
        return EnumParser.TryParse<ProbeTwenty>( ValueFirst.AsSpan(), out _ );
    }

    [Benchmark]
    public bool Char_Value_Last() {
        return EnumParser.TryParse<ProbeTwenty>( ValueLast.AsSpan(), out _ );
    }

    #endregion

    #region UTF-8

    [Benchmark]
    public bool Utf8_Name_First() {
        return EnumParser.TryParse<ProbeTwenty>( Utf8NameFirst, out _ );
    }

    [Benchmark]
    public bool Utf8_Name_Last() {
        return EnumParser.TryParse<ProbeTwenty>( Utf8NameLast, out _ );
    }

    [Benchmark]
    public bool Utf8_Value_First() {
        return EnumParser.TryParse<ProbeTwenty>( Utf8ValueFirst, out _ );
    }

    [Benchmark]
    public bool Utf8_Value_Last() {
        return EnumParser.TryParse<ProbeTwenty>( Utf8ValueLast, out _ );
    }

    #endregion
}
