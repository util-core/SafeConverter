using System;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// CharSpanParser / ByteSpanParser 全类型直接入口矩阵。SafeConvert 泛型入口虽然委托到这两个类,
/// 这里仍直接测量解析器本身,用于区分"泛型分发成本"与"解析成本"。
/// </summary>
[MemoryDiagnoser]
[GroupBenchmarksBy( BenchmarkLogicalGroupRule.ByCategory )]
[CategoriesColumn]
public class TextParserCoverageBenchmarks {
    [BenchmarkCategory( "char-parser-all" )]
    [Benchmark]
    public bool CharParser_Bool() {
        return CharSpanParser.TryParse<bool>( CoverageInputs.BoolText.AsSpan(), out var parsed ) ? parsed : default;
    }

    [BenchmarkCategory( "char-parser-all" )]
    [Benchmark]
    public byte CharParser_Byte() {
        return CharSpanParser.TryParse<byte>( CoverageInputs.ByteText.AsSpan(), out var parsed ) ? parsed : default;
    }

    [BenchmarkCategory( "char-parser-all" )]
    [Benchmark]
    public sbyte CharParser_SByte() {
        return CharSpanParser.TryParse<sbyte>( CoverageInputs.SByteText.AsSpan(), out var parsed ) ? parsed : default;
    }

    [BenchmarkCategory( "char-parser-all" )]
    [Benchmark]
    public short CharParser_Short() {
        return CharSpanParser.TryParse<short>( CoverageInputs.ShortText.AsSpan(), out var parsed ) ? parsed : default;
    }

    [BenchmarkCategory( "char-parser-all" )]
    [Benchmark]
    public ushort CharParser_UShort() {
        return CharSpanParser.TryParse<ushort>( CoverageInputs.UShortText.AsSpan(), out var parsed ) ? parsed : default;
    }

    [BenchmarkCategory( "char-parser-all" )]
    [Benchmark]
    public int CharParser_Int() {
        return CharSpanParser.TryParse<int>( CoverageInputs.IntText.AsSpan(), out var parsed ) ? parsed : default;
    }

    [BenchmarkCategory( "char-parser-all" )]
    [Benchmark]
    public uint CharParser_UInt() {
        return CharSpanParser.TryParse<uint>( CoverageInputs.UIntText.AsSpan(), out var parsed ) ? parsed : default;
    }

    [BenchmarkCategory( "char-parser-all" )]
    [Benchmark]
    public long CharParser_Long() {
        return CharSpanParser.TryParse<long>( CoverageInputs.LongText.AsSpan(), out var parsed ) ? parsed : default;
    }

    [BenchmarkCategory( "char-parser-all" )]
    [Benchmark]
    public ulong CharParser_ULong() {
        return CharSpanParser.TryParse<ulong>( CoverageInputs.ULongText.AsSpan(), out var parsed ) ? parsed : default;
    }

    [BenchmarkCategory( "char-parser-all" )]
    [Benchmark]
    public float CharParser_Float() {
        return CharSpanParser.TryParse<float>( CoverageInputs.FloatText.AsSpan(), out var parsed ) ? parsed : default;
    }

    [BenchmarkCategory( "char-parser-all" )]
    [Benchmark]
    public double CharParser_Double() {
        return CharSpanParser.TryParse<double>( CoverageInputs.DoubleText.AsSpan(), out var parsed ) ? parsed : default;
    }

    [BenchmarkCategory( "char-parser-all" )]
    [Benchmark]
    public decimal CharParser_Decimal() {
        return CharSpanParser.TryParse<decimal>( CoverageInputs.DecimalText.AsSpan(), out var parsed ) ? parsed : default;
    }

    [BenchmarkCategory( "char-parser-all" )]
    [Benchmark]
    public char CharParser_Char() {
        return CharSpanParser.TryParse<char>( CoverageInputs.CharText.AsSpan(), out var parsed ) ? parsed : default;
    }

    [BenchmarkCategory( "char-parser-all" )]
    [Benchmark]
    public DateTime CharParser_DateTime() {
        return CharSpanParser.TryParse<DateTime>( CoverageInputs.DateTimeText.AsSpan(), out var parsed ) ? parsed : default;
    }

    [BenchmarkCategory( "char-parser-all" )]
    [Benchmark]
    public DateTimeOffset CharParser_DateTimeOffset() {
        return CharSpanParser.TryParse<DateTimeOffset>( CoverageInputs.DateTimeOffsetText.AsSpan(), out var parsed ) ? parsed : default;
    }

    [BenchmarkCategory( "char-parser-all" )]
    [Benchmark]
    public DateOnly CharParser_DateOnly() {
        return CharSpanParser.TryParse<DateOnly>( CoverageInputs.DateOnlyText.AsSpan(), out var parsed ) ? parsed : default;
    }

    [BenchmarkCategory( "char-parser-all" )]
    [Benchmark]
    public TimeOnly CharParser_TimeOnly() {
        return CharSpanParser.TryParse<TimeOnly>( CoverageInputs.TimeOnlyText.AsSpan(), out var parsed ) ? parsed : default;
    }

    [BenchmarkCategory( "char-parser-all" )]
    [Benchmark]
    public TimeSpan CharParser_TimeSpan() {
        return CharSpanParser.TryParse<TimeSpan>( CoverageInputs.TimeSpanText.AsSpan(), out var parsed ) ? parsed : default;
    }

    [BenchmarkCategory( "char-parser-all" )]
    [Benchmark]
    public Guid CharParser_Guid() {
        return CharSpanParser.TryParse<Guid>( CoverageInputs.GuidText.AsSpan(), out var parsed ) ? parsed : default;
    }

    [BenchmarkCategory( "char-parser-all" )]
    [Benchmark]
    public ProbeColor CharParser_Enum() {
        return CharSpanParser.TryParse<ProbeColor>( CoverageInputs.EnumText.AsSpan(), out var parsed ) ? parsed : default;
    }

    [BenchmarkCategory( "char-parser-all" )]
    [Benchmark]
    public string CharParser_String() {
        return CharSpanParser.TryParse<string>( CoverageInputs.StringText.AsSpan(), out var parsed ) ? parsed : default;
    }

    [BenchmarkCategory( "char-parser-all" )]
    [Benchmark]
    public byte[] CharParser_Bytes() {
        return CharSpanParser.TryParse<byte[]>( CoverageInputs.StringText.AsSpan(), out var parsed ) ? parsed : default;
    }

    [BenchmarkCategory( "byte-parser-special" )]
    [Benchmark]
    public string ByteParser_String() {
        return ByteSpanParser.TryParse<string>( CoverageInputs.Utf8StringText, out var parsed ) ? parsed : default;
    }

    [BenchmarkCategory( "byte-parser-special" )]
    [Benchmark]
    public byte[] ByteParser_Bytes() {
        return ByteSpanParser.TryParse<byte[]>( CoverageInputs.Utf8StringText, out var parsed ) ? parsed : default;
    }
}
