using System;
using System.Text;
using BenchmarkDotNet.Attributes;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// Guid 文本解析快速基准:D/N/B/P 标准格式、0x 前缀、引号包裹、非法输入与兜底格式
/// </summary>
[MemoryDiagnoser]
[ShortRunJob]
public class GuidParserQuickBenchmarks {
    [Params( "d", "n", "b", "p", "hex", "quoted", "invalid", "x", "long_invalid" )]
    public string Case { get; set; }

    private string _text = string.Empty;
    private byte[] _utf8 = Array.Empty<byte>();

    [GlobalSetup]
    public void Setup() {
        _text = Case switch {
            "d" => "0f8fad5b-d9cb-469f-a165-70867728950e",
            "n" => "0f8fad5bd9cb469fa16570867728950e",
            "b" => "{0f8fad5b-d9cb-469f-a165-70867728950e}",
            "p" => "(0f8fad5b-d9cb-469f-a165-70867728950e)",
            "hex" => "0x0f8fad5bd9cb469fa16570867728950e",
            "quoted" => "\"0f8fad5b-d9cb-469f-a165-70867728950e\"",
            "invalid" => "zzzzzzzz-d9cb-469f-a165-70867728950e",
            "x" => Guid.Parse( "0f8fad5b-d9cb-469f-a165-70867728950e" ).ToString( "X" ),
            "long_invalid" => new string( 'z', 300 ),
            _ => "0f8fad5b-d9cb-469f-a165-70867728950e",
        };
        _utf8 = Encoding.UTF8.GetBytes( _text );
    }

    [Benchmark]
    public Guid Bcl_GuidParse() {
        try {
            return Guid.Parse( _text );
        }
        catch {
            return Guid.Empty;
        }
    }

    [Benchmark]
    public Guid Bcl_GuidTryParse() {
        return Guid.TryParse( _text.AsSpan(), out Guid value ) ? value : Guid.Empty;
    }

#if NET10_0_OR_GREATER
    /// <summary>
    /// BCL 的 UTF-8 重载,优化前 Byte 路径的核心调用
    /// </summary>
    [Benchmark]
    public Guid Bcl_GuidTryParseUtf8() {
        return Guid.TryParse( _utf8, out Guid value ) ? value : Guid.Empty;
    }
#endif

    [Benchmark]
    public Guid CharSpanParser_TryParse() {
        return CharSpanParser.TryParse<Guid>( _text.AsSpan(), out Guid value ) ? value : Guid.Empty;
    }

    [Benchmark]
    public Guid ByteSpanParser_TryParse() {
        return ByteSpanParser.TryParse<Guid>( _utf8, out Guid value ) ? value : Guid.Empty;
    }
}
