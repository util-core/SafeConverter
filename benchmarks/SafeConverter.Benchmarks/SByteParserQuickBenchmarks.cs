using System;
using System.Globalization;
using System.Text;
using BenchmarkDotNet.Attributes;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// sbyte 文本解析快速基准:纯数字快路径、符号/千分位/小数/十六进制回退、边界与非法输入
/// </summary>
[MemoryDiagnoser]
[ShortRunJob]
public class SByteParserQuickBenchmarks {
    [Params( "digits", "max", "min", "negative", "plus", "thousands", "max_thousands", "fraction", "signed_fraction", "hex", "hex_min", "hex_overflow", "overflow", "underflow", "whitespace", "multidot", "invalid", "suffix" )]
    public string Case { get; set; }

    private string _text = string.Empty;
    private byte[] _utf8 = Array.Empty<byte>();

    [GlobalSetup]
    public void Setup() {
        _text = Case switch {
            "digits" => "123",
            "max" => "127",
            "min" => "-128",
            "negative" => "-123",
            "plus" => "+123",
            "thousands" => "1,234",
            "max_thousands" => "0,127",
            "fraction" => "123.45",
            "signed_fraction" => "-123.45",
            "hex" => "0x7F",
            "hex_min" => "0x80",
            "hex_overflow" => "0x100",
            "overflow" => "128",
            "underflow" => "-129",
            "whitespace" => " 123 ",
            "multidot" => "1.2.3",
            "invalid" => "abc",
            "suffix" => "123abc",
            _ => "0",
        };
        _utf8 = Encoding.UTF8.GetBytes( _text );
    }

    [Benchmark]
    public sbyte Bcl_SByteTryParse() {
        return sbyte.TryParse( _text, NumberStyles.Integer | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out sbyte value ) ? value : (sbyte)0;
    }

    [Benchmark]
    public sbyte CharSpanParser_TryParse() {
        return CharSpanParser.TryParse<sbyte>( _text.AsSpan(), out sbyte value ) ? value : (sbyte)0;
    }

    [Benchmark]
    public sbyte ByteSpanParser_TryParse() {
        return ByteSpanParser.TryParse<sbyte>( _utf8, out sbyte value ) ? value : (sbyte)0;
    }
}
