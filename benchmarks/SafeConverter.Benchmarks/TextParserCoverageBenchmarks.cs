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
        return CharSpanParser.Parse<bool>( CoverageInputs.BoolText.AsSpan() );
    }

    [BenchmarkCategory( "char-parser-all" )]
    [Benchmark]
    public byte CharParser_Byte() {
        return CharSpanParser.Parse<byte>( CoverageInputs.ByteText.AsSpan() );
    }

    [BenchmarkCategory( "char-parser-all" )]
    [Benchmark]
    public sbyte CharParser_SByte() {
        return CharSpanParser.Parse<sbyte>( CoverageInputs.SByteText.AsSpan() );
    }

    [BenchmarkCategory( "char-parser-all" )]
    [Benchmark]
    public short CharParser_Short() {
        return CharSpanParser.Parse<short>( CoverageInputs.ShortText.AsSpan() );
    }

    [BenchmarkCategory( "char-parser-all" )]
    [Benchmark]
    public ushort CharParser_UShort() {
        return CharSpanParser.Parse<ushort>( CoverageInputs.UShortText.AsSpan() );
    }

    [BenchmarkCategory( "char-parser-all" )]
    [Benchmark]
    public int CharParser_Int() {
        return CharSpanParser.Parse<int>( CoverageInputs.IntText.AsSpan() );
    }

    [BenchmarkCategory( "char-parser-all" )]
    [Benchmark]
    public uint CharParser_UInt() {
        return CharSpanParser.Parse<uint>( CoverageInputs.UIntText.AsSpan() );
    }

    [BenchmarkCategory( "char-parser-all" )]
    [Benchmark]
    public long CharParser_Long() {
        return CharSpanParser.Parse<long>( CoverageInputs.LongText.AsSpan() );
    }

    [BenchmarkCategory( "char-parser-all" )]
    [Benchmark]
    public ulong CharParser_ULong() {
        return CharSpanParser.Parse<ulong>( CoverageInputs.ULongText.AsSpan() );
    }

    [BenchmarkCategory( "char-parser-all" )]
    [Benchmark]
    public float CharParser_Float() {
        return CharSpanParser.Parse<float>( CoverageInputs.FloatText.AsSpan() );
    }

    [BenchmarkCategory( "char-parser-all" )]
    [Benchmark]
    public double CharParser_Double() {
        return CharSpanParser.Parse<double>( CoverageInputs.DoubleText.AsSpan() );
    }

    [BenchmarkCategory( "char-parser-all" )]
    [Benchmark]
    public decimal CharParser_Decimal() {
        return CharSpanParser.Parse<decimal>( CoverageInputs.DecimalText.AsSpan() );
    }

    [BenchmarkCategory( "char-parser-all" )]
    [Benchmark]
    public char CharParser_Char() {
        return CharSpanParser.Parse<char>( CoverageInputs.CharText.AsSpan() );
    }

    [BenchmarkCategory( "char-parser-all" )]
    [Benchmark]
    public DateTime CharParser_DateTime() {
        return CharSpanParser.Parse<DateTime>( CoverageInputs.DateTimeText.AsSpan() );
    }

    [BenchmarkCategory( "char-parser-all" )]
    [Benchmark]
    public DateTimeOffset CharParser_DateTimeOffset() {
        return CharSpanParser.Parse<DateTimeOffset>( CoverageInputs.DateTimeOffsetText.AsSpan() );
    }

    [BenchmarkCategory( "char-parser-all" )]
    [Benchmark]
    public DateOnly CharParser_DateOnly() {
        return CharSpanParser.Parse<DateOnly>( CoverageInputs.DateOnlyText.AsSpan() );
    }

    [BenchmarkCategory( "char-parser-all" )]
    [Benchmark]
    public TimeOnly CharParser_TimeOnly() {
        return CharSpanParser.Parse<TimeOnly>( CoverageInputs.TimeOnlyText.AsSpan() );
    }

    [BenchmarkCategory( "char-parser-all" )]
    [Benchmark]
    public TimeSpan CharParser_TimeSpan() {
        return CharSpanParser.Parse<TimeSpan>( CoverageInputs.TimeSpanText.AsSpan() );
    }

    [BenchmarkCategory( "char-parser-all" )]
    [Benchmark]
    public Guid CharParser_Guid() {
        return CharSpanParser.Parse<Guid>( CoverageInputs.GuidText.AsSpan() );
    }

    [BenchmarkCategory( "char-parser-all" )]
    [Benchmark]
    public ProbeColor CharParser_Enum() {
        return CharSpanParser.Parse<ProbeColor>( CoverageInputs.EnumText.AsSpan() );
    }

    [BenchmarkCategory( "char-parser-all" )]
    [Benchmark]
    public string CharParser_String() {
        return CharSpanParser.Parse<string>( CoverageInputs.StringText.AsSpan() );
    }

    [BenchmarkCategory( "char-parser-all" )]
    [Benchmark]
    public byte[] CharParser_Bytes() {
        return CharSpanParser.Parse<byte[]>( CoverageInputs.StringText.AsSpan() );
    }

    [BenchmarkCategory( "byte-parser-special" )]
    [Benchmark]
    public string ByteParser_String() {
        return ByteSpanParser.Parse<string>( CoverageInputs.Utf8StringText );
    }

    [BenchmarkCategory( "byte-parser-special" )]
    [Benchmark]
    public byte[] ByteParser_Bytes() {
        return ByteSpanParser.Parse<byte[]>( CoverageInputs.Utf8StringText );
    }
}
