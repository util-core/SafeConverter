using System;
using System.Globalization;
using System.Text;
using BenchmarkDotNet.Attributes;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// double 文本解析快速基准:纯整数、小数、科学计数法、千分位与非法输入
/// </summary>
[MemoryDiagnoser]
[ShortRunJob]
public class DoubleParserQuickBenchmarks {
    [Params( "integer", "decimal", "exponent", "thousands", "invalid" )]
    public string Case { get; set; }

    private string _text = string.Empty;
    private byte[] _utf8 = Array.Empty<byte>();

    [GlobalSetup]
    public void Setup() {
        _text = Case switch {
            "integer" => "123456789",
            "decimal" => "12345.678",
            "exponent" => "1.2345678E+10",
            "thousands" => "12,345.678",
            "invalid" => "abc",
            _ => "0",
        };
        _utf8 = Encoding.UTF8.GetBytes( _text );
    }

    [Benchmark]
    public double Convert_ToDouble() {
        try {
            return Convert.ToDouble( _text, CultureInfo.InvariantCulture );
        }
        catch {
            return 0;
        }
    }

    [Benchmark]
    public double Bcl_DoubleTryParse() {
        return double.TryParse( _text.AsSpan(), NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out double value ) ? value : 0;
    }

    [Benchmark]
    public double Bcl_DoubleTryParse_FloatOnly() {
        return double.TryParse( _text.AsSpan(), NumberStyles.Float, CultureInfo.InvariantCulture, out double value ) ? value : 0;
    }

    [Benchmark]
    public double CharSpanParser_TryParse() {
        return CharSpanParser.TryParse<double>( _text.AsSpan(), out double value ) ? value : 0;
    }

    [Benchmark]
    public double ByteSpanParser_TryParse() {
        return ByteSpanParser.TryParse<double>( _utf8, out double value ) ? value : 0;
    }
}
