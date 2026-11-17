using System;
using System.Text;
using BenchmarkDotNet.Attributes;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// 64 成员枚举名称解析快速基准:长度桶内首成员与末成员
/// </summary>
[MemoryDiagnoser]
[ShortRunJob]
public class EnumLargeParserQuickBenchmarks {
    [Params( "first", "last" )]
    public string Position { get; set; }

    private string _name = string.Empty;
    private byte[] _utf8 = Array.Empty<byte>();

    [GlobalSetup]
    public void Setup() {
        _name = Position == "first" ? "Member01" : "Member64";
        _utf8 = Encoding.UTF8.GetBytes( _name );
    }

    [Benchmark]
    public bool Bcl_EnumTryParse() {
        return Enum.TryParse<ProbeLargeEnum>( _name, true, out _ );
    }

    [Benchmark]
    public bool Char_TryParse() {
        return EnumParser.TryParse<ProbeLargeEnum>( _name.AsSpan(), out _ );
    }

    [Benchmark]
    public bool Utf8_TryParse() {
        return EnumParser.TryParse<ProbeLargeEnum>( _utf8, out _ );
    }
}
