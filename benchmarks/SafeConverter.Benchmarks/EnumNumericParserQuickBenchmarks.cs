using System;
using System.Text;
using BenchmarkDotNet.Attributes;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// 枚举数值文本解析快速基准:首成员值与末成员值
/// </summary>
[MemoryDiagnoser]
[ShortRunJob]
public class EnumNumericParserQuickBenchmarks {
    [Params( "first", "last" )]
    public string Position { get; set; }

    private string _text = string.Empty;
    private byte[] _utf8 = Array.Empty<byte>();

    [GlobalSetup]
    public void Setup() {
        _text = Position == "first" ? "1" : "20";
        _utf8 = Encoding.UTF8.GetBytes( _text );
    }

    [Benchmark]
    public bool Bcl_EnumTryParse() {
        return Enum.TryParse<ProbeTwenty>( _text, true, out _ );
    }

    [Benchmark]
    public bool Char_TryParse() {
        return EnumParser.TryParse<ProbeTwenty>( _text.AsSpan(), out _ );
    }

    [Benchmark]
    public bool Utf8_TryParse() {
        return EnumParser.TryParse<ProbeTwenty>( _utf8, out _ );
    }
}
