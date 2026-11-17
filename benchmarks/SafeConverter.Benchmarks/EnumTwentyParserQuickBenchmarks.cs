using System;
using System.Text;
using BenchmarkDotNet.Attributes;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// 20 成员枚举名称解析快速基准:首成员与末成员
/// </summary>
[MemoryDiagnoser]
[ShortRunJob]
public class EnumTwentyParserQuickBenchmarks {
    [Params( "first", "last" )]
    public string Position { get; set; }

    private string _name = string.Empty;
    private byte[] _utf8 = Array.Empty<byte>();

    [GlobalSetup]
    public void Setup() {
        _name = Position == "first" ? "New" : "Closed";
        _utf8 = Encoding.UTF8.GetBytes( _name );
    }

    [Benchmark]
    public bool Bcl_EnumTryParse() {
        return Enum.TryParse<ProbeTwenty>( _name, true, out _ );
    }

    [Benchmark]
    public bool Char_TryParse() {
        return EnumParser.TryParse<ProbeTwenty>( _name.AsSpan(), out _ );
    }

    [Benchmark]
    public bool Utf8_TryParse() {
        return EnumParser.TryParse<ProbeTwenty>( _utf8, out _ );
    }
}
