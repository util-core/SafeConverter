using System;
using System.Globalization;
using System.Text;
using BenchmarkDotNet.Attributes;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// decimal 文本解析快速基准:整数、小数、千分位、上限、28 位精度、溢出与非法输入
/// </summary>
[MemoryDiagnoser]
[ShortRunJob]
public class DecimalParserQuickBenchmarks {
    private const NumberStyles Style = NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign | NumberStyles.AllowThousands;

    [Params( "int", "simple", "thousands", "max", "precision28", "overflow", "invalid" )]
    public string Case { get; set; }

    private string _text = string.Empty;
    private byte[] _utf8 = Array.Empty<byte>();

    [GlobalSetup]
    public void Setup() {
        _text = Case switch {
            "int" => "12345",
            "simple" => "12345.678",
            "thousands" => "12,345.678",
            "max" => "79228162514264337593543950335",
            "precision28" => "0.1234567890123456789012345678",
            "overflow" => "79228162514264337593543950336",
            "invalid" => "abc",
            _ => "12345.678",
        };
        _utf8 = Encoding.UTF8.GetBytes( _text );
    }

    [Benchmark]
    public decimal Convert_ToDecimal() {
        try {
            return Convert.ToDecimal( _text, CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public decimal Bcl_DecimalTryParse() {
        return decimal.TryParse( _text.AsSpan(), Style, CultureInfo.InvariantCulture, out decimal value ) ? value : default;
    }

    [Benchmark]
    public decimal CharSpanParser_TryParse() {
        return CharSpanParser.TryParse<decimal>( _text.AsSpan(), out decimal value ) ? value : default;
    }

    [Benchmark]
    public decimal ByteSpanParser_TryParse() {
        return ByteSpanParser.TryParse<decimal>( _utf8, out decimal value ) ? value : default;
    }
}
