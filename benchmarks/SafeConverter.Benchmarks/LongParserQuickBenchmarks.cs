using System;
using System.Globalization;
using System.Text;
using BenchmarkDotNet.Attributes;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// long 文本解析快速基准:纯数字快路径、符号/千分位/小数/十六进制回退、边界与非法输入
/// </summary>
[MemoryDiagnoser]
[ShortRunJob]
public class LongParserQuickBenchmarks {
    [Params( "digits", "max", "min", "overflow" )]
    public string Case { get; set; }

    private string _text = string.Empty;
    private byte[] _utf8 = Array.Empty<byte>();

    [GlobalSetup]
    public void Setup() {
        _text = Case switch {
            "digits" => "1234567890123",
            "max" => "9223372036854775807",
            "min" => "-9223372036854775808",
            "signed" => "-1234567890123",
            "plus" => "+1234567890123",
            "thousands" => "1,234,567,890,123",
            "max_thousands" => "9,223,372,036,854,775,807",
            "fraction" => "1234567890123.45",
            "signed_fraction" => "-1234567890123.45",
            "hex" => "0x7FFFFFFFFFFFFFFF",
            "hex_min" => "0x8000000000000000",
            "overflow" => "9223372036854775808",
            "underflow" => "-9223372036854775809",
            "whitespace" => " 1234567890123 ",
            "multidot" => "1.2.3",
            "invalid" => "abc",
            "suffix" => "1234567890123abc",
            _ => "0",
        };
        _utf8 = Encoding.UTF8.GetBytes( _text );
    }

    [Benchmark]
    public long Convert_ToInt64() {
        try {
            return Convert.ToInt64( _text, CultureInfo.InvariantCulture );
        }
        catch {
            return 0;
        }
    }

    [Benchmark]
    public long Bcl_LongTryParse() {
        return long.TryParse( _text, NumberStyles.Integer, CultureInfo.InvariantCulture, out long value ) ? value : 0;
    }

    [Benchmark]
    public long CharSpanParser_TryParse() {
        return CharSpanParser.TryParse<long>( _text.AsSpan(), out long value ) ? value : 0;
    }

    [Benchmark]
    public long ByteSpanParser_TryParse() {
        return ByteSpanParser.TryParse<long>( _utf8, out long value ) ? value : 0;
    }
}
