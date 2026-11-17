using System;
using System.Globalization;
using System.Text;
using BenchmarkDotNet.Attributes;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// bool 文本解析快速基准:标准 true/false、大小写混合、1/0、yes/no、空白清理与非法输入
/// </summary>
[MemoryDiagnoser]
[ShortRunJob]
public class BoolParserQuickBenchmarks {
    [Params( "true", "false", "TRUE", "FALSE", "TrUe", "FaLsE", "one", "zero", "yes", "no", "YES", "No", "wrapped", "invalid", "suffix", "empty" )]
    public string Case { get; set; }

    private string _text = string.Empty;
    private byte[] _utf8 = Array.Empty<byte>();

    [GlobalSetup]
    public void Setup() {
        _text = Case switch {
            "true" => "true",
            "false" => "false",
            "TRUE" => "TRUE",
            "FALSE" => "FALSE",
            "TrUe" => "TrUe",
            "FaLsE" => "FaLsE",
            "one" => "1",
            "zero" => "0",
            "yes" => "yes",
            "no" => "no",
            "YES" => "YES",
            "No" => "No",
            "wrapped" => " true ",
            "invalid" => "abc",
            "suffix" => "true1",
            "empty" => "",
            _ => "0",
        };
        _utf8 = Encoding.UTF8.GetBytes( _text );
    }

    [Benchmark]
    public bool Convert_ToBoolean() {
        try {
            return Convert.ToBoolean( _text, CultureInfo.InvariantCulture );
        }
        catch {
            return false;
        }
    }

    [Benchmark]
    public bool Bcl_BoolTryParse() {
        _ = bool.TryParse( _text, out bool value );
        return value;
    }

    [Benchmark]
    public bool CharSpanParser_TryParse() {
        _ = CharSpanParser.TryParse<bool>( _text.AsSpan(), out bool value );
        return value;
    }

    [Benchmark]
    public bool ByteSpanParser_TryParse() {
        _ = ByteSpanParser.TryParse<bool>( _utf8, out bool value );
        return value;
    }
}
