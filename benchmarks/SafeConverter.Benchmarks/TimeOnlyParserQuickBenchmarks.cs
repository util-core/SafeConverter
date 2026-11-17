using System;
using System.Globalization;
using System.Text;
using BenchmarkDotNet.Attributes;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// TimeOnly 文本解析快速基准:时分秒、小数秒、时分、非补零、AM/PM、日期前缀与非法输入
/// </summary>
[MemoryDiagnoser]
[ShortRunJob]
public class TimeOnlyParserQuickBenchmarks {
    [Params( "hhmmss", "hhmmss_fraction", "hhmm", "non_padded", "ampm", "date_t", "date_t_hm", "fraction8", "invalid" )]
    public string Case { get; set; }

    private string _text = string.Empty;
    private byte[] _utf8 = Array.Empty<byte>();

    [GlobalSetup]
    public void Setup() {
        _text = Case switch {
            "hhmmss" => "12:34:56",
            "hhmmss_fraction" => "12:34:56.1234567",
            "hhmm" => "12:34",
            "non_padded" => "1:2:3",
            "ampm" => "12:34:56 PM",
            "date_t" => "2023-01-15T12:34:56",
            "date_t_hm" => "2023-01-15T12:34",
            "fraction8" => "12:34:56.12345678",
            "invalid" => "24:00:00",
            _ => "12:34:56",
        };
        _utf8 = Encoding.UTF8.GetBytes( _text );
    }

    [Benchmark]
    public TimeOnly Bcl_ParseWithCatch() {
        try {
            return TimeOnly.Parse( _text, CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public TimeOnly Bcl_TimeOnlyTryParse() {
        return TimeOnly.TryParse( _text.AsSpan(), CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out TimeOnly value ) ? value : default;
    }

    [Benchmark]
    public TimeOnly CharSpanParser_TryParse() {
        return CharSpanParser.TryParse<TimeOnly>( _text.AsSpan(), out TimeOnly value ) ? value : default;
    }

    [Benchmark]
    public TimeOnly ByteSpanParser_TryParse() {
        return ByteSpanParser.TryParse<TimeOnly>( _utf8, out TimeOnly value ) ? value : default;
    }
}
