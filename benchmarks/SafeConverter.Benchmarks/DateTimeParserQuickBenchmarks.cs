using System;
using System.Globalization;
using System.Text;
using BenchmarkDotNet.Attributes;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// DateTime 文本解析快速基准:ISO、紧凑格式、纯日期、Unix 时间戳与非法输入
/// </summary>
[MemoryDiagnoser]
[ShortRunJob]
public class DateTimeParserQuickBenchmarks {
    [Params( "iso", "iso_t", "compact", "compact_date", "date_only", "timestamp", "invalid" )]
    public string Case { get; set; }

    private string _text = string.Empty;
    private byte[] _utf8 = Array.Empty<byte>();

    [GlobalSetup]
    public void Setup() {
        TimeConvert.IsUseUtc = true;
        TimeConvert.UnspecifiedIsUtc = true;
        _text = Case switch {
            "iso" => "2023-01-15 12:34:56",
            "iso_t" => "2023-01-15T12:34:56",
            "compact" => "20230115123456",
            "compact_date" => "20230115",
            "date_only" => "2023-01-15",
            "timestamp" => "1673757296",
            "invalid" => "2023-99-99",
            _ => "2023-01-15 12:34:56",
        };
        _utf8 = Encoding.UTF8.GetBytes( _text );
    }

    [Benchmark]
    public DateTime Convert_ToDateTime() {
        try {
            return Convert.ToDateTime( _text, CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public DateTime Bcl_DateTimeTryParse() {
        return DateTime.TryParse( _text.AsSpan(), CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out DateTime value ) ? value : default;
    }

    [Benchmark]
    public DateTime CharSpanParser_TryParse() {
        return CharSpanParser.TryParse<DateTime>( _text.AsSpan(), out DateTime value ) ? value : default;
    }

    [Benchmark]
    public DateTime ByteSpanParser_TryParse() {
        return ByteSpanParser.TryParse<DateTime>( _utf8, out DateTime value ) ? value : default;
    }
}
