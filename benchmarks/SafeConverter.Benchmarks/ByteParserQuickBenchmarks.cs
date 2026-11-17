using System;
using System.Globalization;
using System.Text;
using BenchmarkDotNet.Attributes;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// byte 文本解析快速基准:纯数字快路径、符号/千分位/小数/十六进制回退、边界与非法输入
/// </summary>
[MemoryDiagnoser]
[ShortRunJob]
public class ByteParserQuickBenchmarks {
    [Params( "digits", "max", "min", "negative", "plus", "thousands", "max_thousands", "fraction", "hex", "hex_max", "hex_overflow", "overflow", "underflow", "whitespace", "multidot", "invalid", "suffix" )]
    public string Case { get; set; }

    private string _text = string.Empty;
    private byte[] _utf8 = Array.Empty<byte>();

    [GlobalSetup]
    public void Setup() {
        _text = Case switch {
            "digits" => "123",
            "max" => "255",
            "min" => "0",
            "negative" => "-123",
            "plus" => "+123",
            "thousands" => "1,234",
            "max_thousands" => "0,255",
            "fraction" => "123.45",
            "hex" => "0x7F",
            "hex_max" => "0xFF",
            "hex_overflow" => "0x100",
            "overflow" => "256",
            "underflow" => "-1",
            "whitespace" => " 123 ",
            "multidot" => "1.2.3",
            "invalid" => "abc",
            "suffix" => "123abc",
            _ => "0",
        };
        _utf8 = Encoding.UTF8.GetBytes( _text );
    }

    [Benchmark]
    public byte Bcl_ByteTryParse() {
        return byte.TryParse( _text, NumberStyles.Integer | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out byte value ) ? value : (byte)0;
    }

    [Benchmark]
    public byte CharSpanParser_TryParse() {
        return CharSpanParser.TryParse<byte>( _text.AsSpan(), out byte value ) ? value : (byte)0;
    }

    [Benchmark]
    public byte ByteSpanParser_TryParse() {
        return ByteSpanParser.TryParse<byte>( _utf8, out byte value ) ? value : (byte)0;
    }
}
