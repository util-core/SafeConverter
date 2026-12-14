using System;
using System.Globalization;
using System.Text;
using BenchmarkDotNet.Attributes;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// int 文本解析快速基准:纯数字快路径、符号/千分位/小数/十六进制回退、越界与非法输入
/// </summary>
[MemoryDiagnoser]
[ShortRunJob]
public class IntParserQuickBenchmarks {
    [Params( "digits", "signed", "whitespace", "overflow", "invalid" )]
    public string Case { get; set; }

    private string _text = string.Empty;
    private byte[] _utf8 = Array.Empty<byte>();

    [GlobalSetup]
    public void Setup() {
        _text = Case switch {
            "digits" => "123456789",
            "max" => "2147483647",
            "signed" => "-123456789",
            "thousands" => "1,234,567",
            "fraction" => "123.45",
            "hex" => "0x7FFFFFFF",
            "overflow" => "2147483648",
            "whitespace" => " 123456789 ",
            "multidot" => "1.2.3",
            "invalid" => "abc",
            _ => "0",
        };
        _utf8 = Encoding.UTF8.GetBytes( _text );
    }

    [Benchmark]
    public int Convert_ToInt32() {
        try {
            return Convert.ToInt32( _text, CultureInfo.InvariantCulture );
        }
        catch {
            return 0;
        }
    }

    [Benchmark]
    public int Bcl_IntTryParse() {
        return int.TryParse( _text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value ) ? value : 0;
    }

    [Benchmark]
    public int CharSpanParser_TryParse() {
        return CharSpanParser.TryParse<int>( _text.AsSpan(), out int value ) ? value : 0;
    }

    [Benchmark]
    public int ByteSpanParser_TryParse() {
        return ByteSpanParser.TryParse<int>( _utf8, out int value ) ? value : 0;
    }
}
