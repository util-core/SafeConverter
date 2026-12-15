using System;
using System.Globalization;
using System.Text;
using BenchmarkDotNet.Attributes;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// 原“失败路径”记录并入文本类型转换主表时,补齐缺失用例的 BCL 与 Char/Byte 列。
/// </summary>
[MemoryDiagnoser]
[WarmupCount(1)]
[IterationCount(3)]
[IterationTime(100)]
public class FailureMergeBenchmarks {
    private const NumberStyles DecimalStyle = NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign | NumberStyles.AllowThousands;
    private const NumberStyles DoubleStyle = NumberStyles.Float | NumberStyles.AllowThousands;
    private static readonly CultureInfo InvariantCulture = CultureInfo.InvariantCulture;

    private readonly string _timeOnlyText = "24:00:00";
    private readonly byte[] _timeOnlyUtf8;
    private readonly string _decimalText = "79228162514264337593543950336";
    private readonly byte[] _decimalUtf8;
    private readonly string _doubleText = "abc";
    private readonly byte[] _doubleUtf8;
    private readonly string _dateTimeOffsetText = "2023-99-99";
    private readonly byte[] _dateTimeOffsetUtf8;
    private readonly string _dateOnlyText = "2023-99-99";
    private readonly byte[] _dateOnlyUtf8;
    private readonly string _timeSpanText = "not-a-duration";
    private readonly byte[] _timeSpanUtf8;

    public FailureMergeBenchmarks() {
        _timeOnlyUtf8 = Encoding.UTF8.GetBytes( _timeOnlyText );
        _decimalUtf8 = Encoding.UTF8.GetBytes( _decimalText );
        _doubleUtf8 = Encoding.UTF8.GetBytes( _doubleText );
        _dateTimeOffsetUtf8 = Encoding.UTF8.GetBytes( _dateTimeOffsetText );
        _dateOnlyUtf8 = Encoding.UTF8.GetBytes( _dateOnlyText );
        _timeSpanUtf8 = Encoding.UTF8.GetBytes( _timeSpanText );
    }

    #region TimeOnly 24:00:00

    [Benchmark]
    public TimeOnly Bcl_TryParse_TimeOnly() {
        return TimeOnly.TryParse( _timeOnlyText.AsSpan(), InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out TimeOnly value ) ? value : default;
    }

    [Benchmark]
    public TimeOnly Bcl_ParseCatch_TimeOnly() {
        try {
            return TimeOnly.Parse( _timeOnlyText, InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public TimeOnly CharSpanParser_TimeOnly() {
        return CharSpanParser.TryParse<TimeOnly>( _timeOnlyText.AsSpan(), out TimeOnly value ) ? value : default;
    }

    [Benchmark]
    public TimeOnly ByteSpanParser_TimeOnly() {
        return ByteSpanParser.TryParse<TimeOnly>( _timeOnlyUtf8, out TimeOnly value ) ? value : default;
    }

    #endregion

    #region decimal overflow

    [Benchmark]
    public decimal Bcl_TryParse_Decimal() {
        return decimal.TryParse( _decimalText.AsSpan(), DecimalStyle, InvariantCulture, out decimal value ) ? value : 0m;
    }

    [Benchmark]
    public decimal Bcl_ParseCatch_Decimal() {
        try {
            return decimal.Parse( _decimalText, DecimalStyle, InvariantCulture );
        }
        catch {
            return 0m;
        }
    }

    [Benchmark]
    public decimal Bcl_Convert_Decimal() {
        try {
            return Convert.ToDecimal( _decimalText, InvariantCulture );
        }
        catch {
            return 0m;
        }
    }

    [Benchmark]
    public decimal CharSpanParser_Decimal() {
        return CharSpanParser.TryParse<decimal>( _decimalText.AsSpan(), out decimal value ) ? value : 0m;
    }

    [Benchmark]
    public decimal ByteSpanParser_Decimal() {
        return ByteSpanParser.TryParse<decimal>( _decimalUtf8, out decimal value ) ? value : 0m;
    }

    #endregion

    #region double abc

    [Benchmark]
    public double Bcl_TryParse_Double() {
        return double.TryParse( _doubleText.AsSpan(), DoubleStyle, InvariantCulture, out double value ) ? value : 0d;
    }

    [Benchmark]
    public double Bcl_ParseCatch_Double() {
        try {
            return double.Parse( _doubleText, DoubleStyle, InvariantCulture );
        }
        catch {
            return 0d;
        }
    }

    [Benchmark]
    public double Bcl_Convert_Double() {
        try {
            return Convert.ToDouble( _doubleText, InvariantCulture );
        }
        catch {
            return 0d;
        }
    }

    [Benchmark]
    public double CharSpanParser_Double() {
        return CharSpanParser.TryParse<double>( _doubleText.AsSpan(), out double value ) ? value : 0d;
    }

    [Benchmark]
    public double ByteSpanParser_Double() {
        return ByteSpanParser.TryParse<double>( _doubleUtf8, out double value ) ? value : 0d;
    }

    #endregion

    #region DateTimeOffset 2023-99-99

    [Benchmark]
    public DateTimeOffset Bcl_TryParse_DateTimeOffset() {
        return DateTimeOffset.TryParse( _dateTimeOffsetText.AsSpan(), InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out DateTimeOffset value ) ? value : default;
    }

    [Benchmark]
    public DateTimeOffset Bcl_ParseCatch_DateTimeOffset() {
        try {
            return DateTimeOffset.Parse( _dateTimeOffsetText, InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public DateTimeOffset CharSpanParser_DateTimeOffset() {
        return CharSpanParser.TryParse<DateTimeOffset>( _dateTimeOffsetText.AsSpan(), out DateTimeOffset value ) ? value : default;
    }

    [Benchmark]
    public DateTimeOffset ByteSpanParser_DateTimeOffset() {
        return ByteSpanParser.TryParse<DateTimeOffset>( _dateTimeOffsetUtf8, out DateTimeOffset value ) ? value : default;
    }

    #endregion

    #region DateOnly 2023-99-99

    [Benchmark]
    public DateOnly Bcl_TryParse_DateOnly() {
        return DateOnly.TryParse( _dateOnlyText.AsSpan(), InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out DateOnly value ) ? value : default;
    }

    [Benchmark]
    public DateOnly Bcl_ParseCatch_DateOnly() {
        try {
            return DateOnly.Parse( _dateOnlyText, InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public DateOnly CharSpanParser_DateOnly() {
        return CharSpanParser.TryParse<DateOnly>( _dateOnlyText.AsSpan(), out DateOnly value ) ? value : default;
    }

    [Benchmark]
    public DateOnly ByteSpanParser_DateOnly() {
        return ByteSpanParser.TryParse<DateOnly>( _dateOnlyUtf8, out DateOnly value ) ? value : default;
    }

    #endregion

    #region TimeSpan not-a-duration

    [Benchmark]
    public TimeSpan Bcl_TryParse_TimeSpan() {
        return TimeSpan.TryParse( _timeSpanText.AsSpan(), InvariantCulture, out TimeSpan value ) ? value : default;
    }

    [Benchmark]
    public TimeSpan Bcl_ParseCatch_TimeSpan() {
        try {
            return TimeSpan.Parse( _timeSpanText, InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public TimeSpan CharSpanParser_TimeSpan() {
        return CharSpanParser.TryParse<TimeSpan>( _timeSpanText.AsSpan(), out TimeSpan value ) ? value : default;
    }

    [Benchmark]
    public TimeSpan ByteSpanParser_TimeSpan() {
        return ByteSpanParser.TryParse<TimeSpan>( _timeSpanUtf8, out TimeSpan value ) ? value : default;
    }

    #endregion
}
