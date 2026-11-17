using System;
using System.Globalization;
using System.Text;
using BenchmarkDotNet.Attributes;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// short 文本解析快速基准:纯数字快路径、符号/千分位/小数/十六进制回退、边界与非法输入
/// </summary>
[MemoryDiagnoser]
[ShortRunJob]
public class ShortParserQuickBenchmarks {
    [Params( "digits", "max", "min", "signed", "plus", "thousands", "max_thousands", "fraction", "signed_fraction", "hex", "hex_min", "overflow", "underflow", "whitespace", "multidot", "invalid", "suffix" )]
    public string Case { get; set; }

    private string _text = string.Empty;
    private byte[] _utf8 = Array.Empty<byte>();

    [GlobalSetup]
    public void Setup() {
        _text = Case switch {
            "digits" => "1234",
            "max" => "32767",
            "min" => "-32768",
            "signed" => "-1234",
            "plus" => "+1234",
            "thousands" => "1,234",
            "max_thousands" => "32,767",
            "fraction" => "1234.56",
            "signed_fraction" => "-1234.56",
            "hex" => "0x7FFF",
            "hex_min" => "0x8000",
            "overflow" => "32768",
            "underflow" => "-32769",
            "whitespace" => " 1234 ",
            "multidot" => "1.2.3",
            "invalid" => "abc",
            "suffix" => "1234abc",
            _ => "0",
        };
        _utf8 = Encoding.UTF8.GetBytes( _text );
    }

    [Benchmark]
    public short Bcl_ShortTryParse() {
        return short.TryParse( _text, NumberStyles.Integer | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out short value ) ? value : (short)0;
    }

    [Benchmark]
    public short CharSpanParser_TryParse() {
        return CharSpanParser.TryParse<short>( _text.AsSpan(), out short value ) ? value : (short)0;
    }

    [Benchmark]
    public short ByteSpanParser_TryParse() {
        return ByteSpanParser.TryParse<short>( _utf8, out short value ) ? value : (short)0;
    }
}
