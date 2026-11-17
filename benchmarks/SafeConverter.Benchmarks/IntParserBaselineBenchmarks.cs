using System;
using System.Globalization;
using System.Text;
using BenchmarkDotNet.Attributes;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// int 文本解析基线对比:Convert.ToInt32、不同 int.TryParse 重载与两种 Span 解析器
/// </summary>
[MemoryDiagnoser]
[ShortRunJob]
public class IntParserBaselineBenchmarks {
    [Params( "digits", "max", "signed", "whitespace" )]
    public string Case { get; set; }

    private string _text = string.Empty;
    private byte[] _utf8 = Array.Empty<byte>();

    [GlobalSetup]
    public void Setup() {
        _text = Case switch {
            "digits" => "123456789",
            "max" => "2147483647",
            "signed" => "-123456789",
            "whitespace" => " 123456789 ",
            _ => "0",
        };
        _utf8 = Encoding.UTF8.GetBytes( _text );
    }

    [Benchmark]
    public int Convert_ToInt32() {
        return Convert.ToInt32( _text, CultureInfo.InvariantCulture );
    }

    [Benchmark]
    public int IntTryParse_Default() {
        return int.TryParse( _text, out int value ) ? value : 0;
    }

    [Benchmark]
    public int IntTryParse_IntegerInvariant() {
        return int.TryParse( _text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value ) ? value : 0;
    }

    [Benchmark]
    public int IntTryParse_IntegerThousandsInvariant() {
        return int.TryParse( _text, NumberStyles.Integer | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out int value ) ? value : 0;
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
