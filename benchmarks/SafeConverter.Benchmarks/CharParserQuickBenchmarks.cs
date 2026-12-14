using System;
using System.Globalization;
using System.Text;
using BenchmarkDotNet.Attributes;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// char 文本解析快速基准:ASCII、2/3 字节 UTF-8、代理对、长度与清洗形状
/// </summary>
[MemoryDiagnoser]
[ShortRunJob]
public class CharParserQuickBenchmarks {
    [Params( "ascii", "digit", "latin", "cjk", "emoji", "two_chars", "empty", "whitespace", "quoted", "replacement" )]
    public string Case { get; set; }

    private string _text = string.Empty;
    private byte[] _utf8 = Array.Empty<byte>();

    [GlobalSetup]
    public void Setup() {
        _text = Case switch {
            "ascii" => "A",
            "digit" => "5",
            "latin" => "é",
            "cjk" => "中",
            "emoji" => "😀",
            "two_chars" => "ab",
            "empty" => "",
            "whitespace" => "   ",
            "quoted" => "\"A\"",
            "replacement" => "\uFFFD",
            _ => "A",
        };
        _utf8 = Encoding.UTF8.GetBytes( _text );
    }

    [Benchmark]
    public char Convert_ToChar() {
        try {
            return Convert.ToChar( _text, CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public char Bcl_CharTryParse() {
        return char.TryParse( _text, out char value ) ? value : default;
    }

    [Benchmark]
    public char CharSpanParser_TryParse() {
        return CharSpanParser.TryParse<char>( _text.AsSpan(), out char value ) ? value : default;
    }

    [Benchmark]
    public char ByteSpanParser_TryParse() {
        return ByteSpanParser.TryParse<char>( _utf8, out char value ) ? value : default;
    }
}
