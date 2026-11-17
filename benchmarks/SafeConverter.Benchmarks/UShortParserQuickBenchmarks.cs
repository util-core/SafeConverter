using System;
using System.Globalization;
using System.Text;
using BenchmarkDotNet.Attributes;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// ushort 文本解析快速基准:纯数字快路径、符号/千分位/小数/十六进制回退、边界与非法输入
/// </summary>
[MemoryDiagnoser]
[ShortRunJob]
public class UShortParserQuickBenchmarks {
    [Params( "digits", "max", "min", "negative", "plus", "thousands", "max_thousands", "fraction", "hex", "hex_max", "hex_overflow", "overflow", "underflow", "whitespace", "multidot", "invalid", "suffix" )]
    public string Case { get; set; }

    private string _text = string.Empty;
    private byte[] _utf8 = Array.Empty<byte>();

    [GlobalSetup]
    public void Setup() {
        _text = Case switch {
            "digits" => "1234",
            "max" => "65535",
            "min" => "0",
            "negative" => "-1234",
            "plus" => "+1234",
            "thousands" => "1,234",
            "max_thousands" => "65,535",
            "fraction" => "1234.56",
            "hex" => "0x7FFF",
            "hex_max" => "0xFFFF",
            "hex_overflow" => "0x10000",
            "overflow" => "65536",
            "underflow" => "-1",
            "whitespace" => " 1234 ",
            "multidot" => "1.2.3",
            "invalid" => "abc",
            "suffix" => "1234abc",
            _ => "0",
        };
        _utf8 = Encoding.UTF8.GetBytes( _text );
    }

    [Benchmark]
    public ushort Bcl_UShortTryParse() {
        return ushort.TryParse( _text, NumberStyles.Integer | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out ushort value ) ? value : (ushort)0;
    }

    [Benchmark]
    public ushort CharSpanParser_TryParse() {
        return CharSpanParser.TryParse<ushort>( _text.AsSpan(), out ushort value ) ? value : (ushort)0;
    }

    [Benchmark]
    public ushort ByteSpanParser_TryParse() {
        return ByteSpanParser.TryParse<ushort>( _utf8, out ushort value ) ? value : (ushort)0;
    }
}
