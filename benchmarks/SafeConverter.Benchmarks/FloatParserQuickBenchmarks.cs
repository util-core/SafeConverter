using System;
using System.Globalization;
using System.Text;
using BenchmarkDotNet.Attributes;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// float 文本解析快速基准:简单十进制快路径与指数/千分位/特殊值/非法输入回退
/// </summary>
[MemoryDiagnoser]
[ShortRunJob]
public class FloatParserQuickBenchmarks {
    [Params( "integer", "decimal", "signed", "small", "short", "many_digits", "thousands", "exponent", "max", "min", "nan", "infinity", "whitespace", "multidot", "invalid", "suffix" )]
    public string Case { get; set; }

    private string _text = string.Empty;
    private byte[] _utf8 = Array.Empty<byte>();

    [GlobalSetup]
    public void Setup() {
        _text = Case switch {
            "integer" => "123456",
            "decimal" => "123.456",
            "signed" => "-99.99",
            "small" => "0.0001",
            "short" => "0.1",
            "many_digits" => "1234567.8",
            "thousands" => "12,345.678",
            "exponent" => "1.2345678E+10",
            "max" => "3.4028235E+38",
            "min" => "-3.4028235E+38",
            "nan" => "NaN",
            "infinity" => "Infinity",
            "whitespace" => " 123.45 ",
            "multidot" => "1.2.3",
            "invalid" => "abc",
            "suffix" => "123.45abc",
            _ => "0",
        };
        _utf8 = Encoding.UTF8.GetBytes( _text );
    }

    [Benchmark]
    public float Convert_ToSingle() {
        try {
            return Convert.ToSingle( _text, CultureInfo.InvariantCulture );
        }
        catch {
            return 0f;
        }
    }

    [Benchmark]
    public float Bcl_FloatTryParse() {
        return float.TryParse( _text, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out float value ) ? value : 0f;
    }

    [Benchmark]
    public float CharSpanParser_TryParse() {
        return CharSpanParser.TryParse<float>( _text.AsSpan(), out float value ) ? value : 0f;
    }

    [Benchmark]
    public float ByteSpanParser_TryParse() {
        return ByteSpanParser.TryParse<float>( _utf8, out float value ) ? value : 0f;
    }
}
