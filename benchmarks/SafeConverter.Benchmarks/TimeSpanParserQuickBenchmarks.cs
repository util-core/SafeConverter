using System;
using System.Globalization;
using System.Text;
using BenchmarkDotNet.Attributes;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// TimeSpan 文本解析快速基准:简易时长、标准格式、纯数字与非法输入
/// </summary>
[MemoryDiagnoser]
[ShortRunJob]
public class TimeSpanParserQuickBenchmarks {
    [Params( "combined", "single_s", "single_ms", "fraction", "standard", "standard_short", "plain_days", "negative", "invalid" )]
    public string Case { get; set; }

    private string _text = string.Empty;
    private byte[] _utf8 = Array.Empty<byte>();

    [GlobalSetup]
    public void Setup() {
        _text = Case switch {
            "combined" => "1h30m",
            "single_s" => "10s",
            "single_ms" => "50ms",
            "fraction" => "1.5h",
            "standard" => "01:30:00",
            "standard_short" => "1:30",
            "plain_days" => "10",
            "negative" => "-1h30m10s",
            "invalid" => "not-a-duration",
            _ => "1h30m",
        };
        _utf8 = Encoding.UTF8.GetBytes( _text );
    }

    [Benchmark]
    public TimeSpan Bcl_ParseWithCatch() {
        try {
            return TimeSpan.Parse( _text, CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public TimeSpan Bcl_TimeSpanTryParse() {
        return TimeSpan.TryParse( _text.AsSpan(), CultureInfo.InvariantCulture, out TimeSpan value ) ? value : default;
    }

    [Benchmark]
    public TimeSpan TimeSpanParser_TryParse() {
        return TimeSpanParser.TryParse( _text.AsSpan(), out TimeSpan value ) ? value : default;
    }

    [Benchmark]
    public TimeSpan TimeSpanParser_TryParseUtf8() {
        return TimeSpanParser.TryParse( _utf8, out TimeSpan value ) ? value : default;
    }
}
