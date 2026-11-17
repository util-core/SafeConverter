using System;
using System.Globalization;
using System.Text;
using BenchmarkDotNet.Attributes;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// DateTimeOffset 文本解析快速基准:ISO、显式偏移、紧凑格式、纯日期、Unix 时间戳与非法输入
/// </summary>
[MemoryDiagnoser]
[ShortRunJob]
public class DateTimeOffsetParserQuickBenchmarks {
    [Params( "iso", "iso_t", "iso_offset", "iso_z", "compact", "compact_date", "date_only", "timestamp", "invalid" )]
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
            "iso_offset" => "2023-01-15T12:34:56+08:00",
            "iso_z" => "2023-01-15T12:34:56Z",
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
    public DateTimeOffset Bcl_ParseWithCatch() {
        try {
            return DateTimeOffset.Parse( _text, CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public DateTimeOffset Bcl_DateTimeOffsetTryParse() {
        return DateTimeOffset.TryParse( _text.AsSpan(), CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out DateTimeOffset value ) ? value : default;
    }

    [Benchmark]
    public DateTimeOffset CharSpanParser_TryParse() {
        return CharSpanParser.TryParse<DateTimeOffset>( _text.AsSpan(), out DateTimeOffset value ) ? value : default;
    }

    [Benchmark]
    public DateTimeOffset ByteSpanParser_TryParse() {
        return ByteSpanParser.TryParse<DateTimeOffset>( _utf8, out DateTimeOffset value ) ? value : default;
    }
}
