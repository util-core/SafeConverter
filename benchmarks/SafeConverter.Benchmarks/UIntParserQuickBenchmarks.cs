using System;
using System.Globalization;
using System.Text;
using BenchmarkDotNet.Attributes;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// uint 文本解析快速基准:纯数字快路径、符号/千分位/小数/十六进制回退、边界与非法输入
/// </summary>
[MemoryDiagnoser]
[ShortRunJob]
public class UIntParserQuickBenchmarks {
    [Params( "digits", "max", "min", "negative", "plus", "thousands", "max_thousands", "fraction", "signed_fraction", "hex", "hex_max", "hex_overflow", "overflow", "underflow", "whitespace", "multidot", "invalid", "suffix" )]
    public string Case { get; set; }

    private string _text = string.Empty;
    private byte[] _utf8 = Array.Empty<byte>();

    [GlobalSetup]
    public void Setup() {
        _text = Case switch {
            "digits" => "123456",
            "max" => "4294967295",
            "min" => "0",
            "negative" => "-123",
            "plus" => "+123",
            "thousands" => "1,234,567",
            "max_thousands" => "4,294,967,295",
            "fraction" => "123456.45",
            "signed_fraction" => "-123.45",
            "hex" => "0x7FFFFFFF",
            "hex_max" => "0xFFFFFFFF",
            "hex_overflow" => "0x100000000",
            "overflow" => "4294967296",
            "underflow" => "-1",
            "whitespace" => " 123456 ",
            "multidot" => "1.2.3",
            "invalid" => "abc",
            "suffix" => "123456abc",
            _ => "0",
        };
        _utf8 = Encoding.UTF8.GetBytes( _text );
    }

    [Benchmark]
    public uint Bcl_UIntTryParse() {
        return uint.TryParse( _text, NumberStyles.Integer | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out uint value ) ? value : 0u;
    }

    [Benchmark]
    public uint CharSpanParser_TryParse() {
        return CharSpanParser.TryParse<uint>( _text.AsSpan(), out uint value ) ? value : 0u;
    }

    [Benchmark]
    public uint ByteSpanParser_TryParse() {
        return ByteSpanParser.TryParse<uint>( _utf8, out uint value ) ? value : 0u;
    }
}
