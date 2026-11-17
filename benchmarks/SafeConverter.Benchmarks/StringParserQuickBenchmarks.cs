using System;
using System.Text;
using BenchmarkDotNet.Attributes;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// string 文本解析快速基准:ASCII、长文本(ArrayPool 分支)、中文、引号与空白清洗
/// </summary>
[MemoryDiagnoser]
[ShortRunJob]
public class StringParserQuickBenchmarks {
    [Params( "short", "long", "cjk", "quoted", "whitespace" )]
    public string Case { get; set; }

    private string _text = string.Empty;
    private byte[] _utf8 = Array.Empty<byte>();

    [GlobalSetup]
    public void Setup() {
        _text = Case switch {
            "short" => "hello world",
            "long" => new string( 'x', 300 ),
            "cjk" => "你好，世界",
            "quoted" => "\"hello world\"",
            "whitespace" => "  hello world  ",
            _ => "hello world",
        };
        _utf8 = Encoding.UTF8.GetBytes( _text );
    }

    [Benchmark]
    public string Bcl_NewString() {
        return new string( _text.AsSpan() );
    }

    [Benchmark]
    public string Bcl_Utf8GetString() {
        return Encoding.UTF8.GetString( _utf8.AsSpan() );
    }

    [Benchmark]
    public string CharSpanParser_TryParse() {
        return CharSpanParser.TryParse<string>( _text.AsSpan(), out string value ) ? value : default;
    }

    [Benchmark]
    public string ByteSpanParser_TryParse() {
        return ByteSpanParser.TryParse<string>( _utf8, out string value ) ? value : default;
    }
}
