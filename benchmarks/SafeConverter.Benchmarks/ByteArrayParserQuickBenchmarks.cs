using System;
using System.Text;
using BenchmarkDotNet.Attributes;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// byte[] 文本解析快速基准:UTF-8 编码分配与字节副本
/// </summary>
[MemoryDiagnoser]
[ShortRunJob]
public class ByteArrayParserQuickBenchmarks {
    [Params( "ascii_short", "ascii_long", "latin", "cjk", "emoji", "mixed", "quoted", "whitespace", "surrogate", "whitespace_only" )]
    public string Case { get; set; }

    private string _text = string.Empty;
    private byte[] _utf8 = Array.Empty<byte>();

    [GlobalSetup]
    public void Setup() {
        _text = Case switch {
            "ascii_short" => "hello",
            "ascii_long" => new string( 'a', 300 ),
            "latin" => "café",
            "cjk" => "你好，世界",
            "emoji" => "😀",
            "mixed" => "abc中é😀",
            "quoted" => "\"hello\"",
            "whitespace" => "  hello  ",
            "surrogate" => "\uD83D",
            "whitespace_only" => "   ",
            _ => "hello",
        };
        _utf8 = Encoding.UTF8.GetBytes( _text );
    }

    [Benchmark]
    public byte[] Bcl_Utf8GetBytes() {
        return Encoding.UTF8.GetBytes( _text );
    }

    [Benchmark]
    public byte[] Bcl_ByteArrayClone() {
        return _utf8.AsSpan().ToArray();
    }

    [Benchmark]
    public byte[] CharSpanParser_TryParse() {
        return CharSpanParser.TryParse<byte[]>( _text.AsSpan(), out byte[] value ) ? value : null;
    }

    [Benchmark]
    public byte[] ByteSpanParser_TryParse() {
        return ByteSpanParser.TryParse<byte[]>( _utf8, out byte[] value ) ? value : null;
    }
}
