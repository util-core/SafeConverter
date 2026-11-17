using System;
using System.Globalization;
using System.Text;
using BenchmarkDotNet.Attributes;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// DateOnly 文本解析快速基准:ISO、紧凑格式、日期时间、非补零、月份名与非法输入
/// </summary>
[MemoryDiagnoser]
[ShortRunJob]
public class DateOnlyParserQuickBenchmarks {
    [Params( "iso", "slash", "compact", "compact_time", "iso_t", "named", "non_padded", "us", "invalid" )]
    public string Case { get; set; }

    private string _text = string.Empty;
    private byte[] _utf8 = Array.Empty<byte>();

    [GlobalSetup]
    public void Setup() {
        _text = Case switch {
            "iso" => "2023-01-15",
            "slash" => "2023/01/15",
            "compact" => "20230115",
            "compact_time" => "20230115123456",
            "iso_t" => "2023-01-15T12:34:56",
            "named" => "Jan 15, 2023",
            "non_padded" => "2023-1-5",
            "us" => "01/15/2023",
            "invalid" => "2023-99-99",
            _ => "2023-01-15",
        };
        _utf8 = Encoding.UTF8.GetBytes( _text );
    }

    [Benchmark]
    public DateOnly Bcl_ParseWithCatch() {
        try {
            return DateOnly.Parse( _text, CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public DateOnly Bcl_DateOnlyTryParse() {
        return DateOnly.TryParse( _text.AsSpan(), CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out DateOnly value ) ? value : default;
    }

    [Benchmark]
    public DateOnly CharSpanParser_TryParse() {
        return CharSpanParser.TryParse<DateOnly>( _text.AsSpan(), out DateOnly value ) ? value : default;
    }

    [Benchmark]
    public DateOnly ByteSpanParser_TryParse() {
        return ByteSpanParser.TryParse<DateOnly>( _utf8, out DateOnly value ) ? value : default;
    }
}
