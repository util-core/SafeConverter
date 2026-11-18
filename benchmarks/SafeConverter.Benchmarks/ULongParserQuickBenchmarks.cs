using System;
using System.Globalization;
using System.Text;
using BenchmarkDotNet.Attributes;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// ulong 文本解析快速基准:纯数字快路径、符号/千分位/小数/十六进制回退、边界与非法输入
/// </summary>
[MemoryDiagnoser]
[ShortRunJob]
public class ULongParserQuickBenchmarks {
    [Params( "digits", "max", "min", "negative", "plus", "thousands", "max_thousands", "fraction", "signed_fraction", "hex", "hex_max", "hex_overflow", "overflow", "underflow", "whitespace", "multidot", "invalid", "suffix" )]
    public string Case { get; set; }

    private string _text = string.Empty;
    private byte[] _utf8 = Array.Empty<byte>();

    [GlobalSetup]
    public void Setup() {
        _text = Case switch {
            "digits" => "1234567890",
            "max" => "18446744073709551615",
            "min" => "0",
            "negative" => "-123",
            "plus" => "+123",
            "thousands" => "1,234,567,890",
            "max_thousands" => "18,446,744,073,709,551,615",
            "fraction" => "1234567890.45",
            "signed_fraction" => "-123.45",
            "hex" => "0x7FFFFFFFFFFFFFFF",
            "hex_max" => "0xFFFFFFFFFFFFFFFF",
            "hex_overflow" => "0x10000000000000000",
            "overflow" => "18446744073709551616",
            "underflow" => "-1",
            "whitespace" => " 1234567890 ",
            "multidot" => "1.2.3",
            "invalid" => "abc",
            "suffix" => "1234567890abc",
            _ => "0",
        };
        _utf8 = Encoding.UTF8.GetBytes( _text );
    }

    [Benchmark]
    public ulong Bcl_ULongTryParse() {
        return ulong.TryParse( _text, NumberStyles.Integer | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out ulong value ) ? value : 0ul;
    }

    [Benchmark]
    public ulong CharSpanParser_TryParse() {
        return CharSpanParser.TryParse<ulong>( _text.AsSpan(), out ulong value ) ? value : 0ul;
    }

    [Benchmark]
    public ulong ByteSpanParser_TryParse() {
        return ByteSpanParser.TryParse<ulong>( _utf8, out ulong value ) ? value : 0ul;
    }
}
