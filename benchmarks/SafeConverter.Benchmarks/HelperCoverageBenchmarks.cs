using System;
using System.Text;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using SafeConverter;
using SafeConverter.Enums;
using SafeConverter.Internal;

namespace SafeConverterBenchmarks;

/// <summary>
/// 辅助类覆盖:SpanCleaner、TimeSpanParser、TimeConvert、TimestampHelper、
/// EnumParser、EnumResolver 与 EnumResolverCatalog。每个公开热路径至少一项。
/// </summary>
[MemoryDiagnoser]
[GroupBenchmarksBy( BenchmarkLogicalGroupRule.ByCategory )]
[CategoriesColumn]
public class HelperCoverageBenchmarks {
    private static readonly string _quoted = "'123456789'";
    private static readonly byte[] _quotedUtf8 = Encoding.UTF8.GetBytes( _quoted );
    private static readonly string _duration = "1h30m";
    private static readonly byte[] _durationUtf8 = Encoding.UTF8.GetBytes( _duration );
    private static readonly byte[] _flagsUtf8 = Encoding.UTF8.GetBytes( "Read, Write" );
    private static readonly byte[] _numericUtf8 = Encoding.UTF8.GetBytes( BenchmarkInputs.EnumNumeric );
    private static readonly TimeConvertOptions _utcOptions = new() { IsUseUtc = true };

    #region SpanCleaner

    [BenchmarkCategory( "cleaner" )]
    [Benchmark]
    public int Clean_Char_Plain() {
        return SpanCleaner.Clean( BenchmarkInputs.Number.AsSpan() ).Length;
    }

    [BenchmarkCategory( "cleaner" )]
    [Benchmark]
    public int Clean_Char_Quoted() {
        return SpanCleaner.Clean( _quoted.AsSpan() ).Length;
    }

    [BenchmarkCategory( "cleaner" )]
    [Benchmark]
    public int Trim_Char() {
        return SpanCleaner.Trim( BenchmarkInputs.CleanText.AsSpan() ).Length;
    }

    [BenchmarkCategory( "cleaner" )]
    [Benchmark]
    public int Trim_Char_All() {
        return SpanCleaner.Trim( BenchmarkInputs.CleanText.AsSpan(), true ).Length;
    }

    [BenchmarkCategory( "cleaner" )]
    [Benchmark]
    public int TrimAll_Char() {
        return SpanCleaner.TrimAll( BenchmarkInputs.CleanText.AsSpan() ).Length;
    }

    [BenchmarkCategory( "cleaner" )]
    [Benchmark]
    public int Unquote_Char() {
        return SpanCleaner.Unquote( _quoted.AsSpan() ).Length;
    }

    [BenchmarkCategory( "cleaner" )]
    [Benchmark]
    public int Clean_Byte_Plain() {
        return SpanCleaner.Clean( BenchmarkInputs.Utf8Number ).Length;
    }

    [BenchmarkCategory( "cleaner" )]
    [Benchmark]
    public int Clean_Byte_Quoted() {
        return SpanCleaner.Clean( _quotedUtf8 ).Length;
    }

    [BenchmarkCategory( "cleaner" )]
    [Benchmark]
    public int Trim_Byte() {
        return SpanCleaner.Trim( BenchmarkInputs.Utf8CleanText ).Length;
    }

    [BenchmarkCategory( "cleaner" )]
    [Benchmark]
    public int TrimAll_Byte() {
        return SpanCleaner.TrimAll( BenchmarkInputs.Utf8CleanText ).Length;
    }

    [BenchmarkCategory( "cleaner" )]
    [Benchmark]
    public int Unquote_Byte() {
        return SpanCleaner.Unquote( _quotedUtf8 ).Length;
    }

    #endregion

    #region TimeSpanParser

    [BenchmarkCategory( "timespan-parser" )]
    [Benchmark]
    public bool Parse_Duration_Char() {
        return TimeSpanParser.TryParse( _duration.AsSpan(), out _ );
    }

    [BenchmarkCategory( "timespan-parser" )]
    [Benchmark]
    public bool Parse_Standard_Char() {
        return TimeSpanParser.TryParse( CoverageInputs.TimeSpanText.AsSpan(), out _ );
    }

    [BenchmarkCategory( "timespan-parser" )]
    [Benchmark]
    public bool Parse_Duration_Utf8() {
        return TimeSpanParser.TryParse( _durationUtf8, out _ );
    }

    #endregion

    #region TimeConvert / TimestampHelper

    [BenchmarkCategory( "time-convert" )]
    [Benchmark]
    public long Normalize_DateTime() {
        return TimeConvert.Normalize( CoverageInputs.DateTimeValue ).Ticks;
    }

    [BenchmarkCategory( "time-convert" )]
    [Benchmark]
    public long Normalize_DateTime_Options() {
        return TimeConvert.Normalize( CoverageInputs.DateTimeValue, _utcOptions ).Ticks;
    }

    [BenchmarkCategory( "time-convert" )]
    [Benchmark]
    public long Normalize_DateTimeOffset() {
        return TimeConvert.Normalize( CoverageInputs.DateTimeOffsetValue ).Ticks;
    }

    [BenchmarkCategory( "time-convert" )]
    [Benchmark]
    public long Normalize_DateTimeOffset_Options() {
        return TimeConvert.Normalize( CoverageInputs.DateTimeOffsetValue, _utcOptions ).Ticks;
    }

    [BenchmarkCategory( "time-convert" )]
    [Benchmark]
    public bool Normalize_Nullable_DateTime() {
        return TimeConvert.Normalize( (DateTime?)CoverageInputs.DateTimeValue ).HasValue;
    }

    [BenchmarkCategory( "time-convert" )]
    [Benchmark]
    public bool Normalize_Nullable_DateTime_Options() {
        return TimeConvert.Normalize( (DateTime?)CoverageInputs.DateTimeValue, _utcOptions ).HasValue;
    }

    [BenchmarkCategory( "time-convert" )]
    [Benchmark]
    public bool Normalize_Nullable_DateTimeOffset() {
        return TimeConvert.Normalize( (DateTimeOffset?)CoverageInputs.DateTimeOffsetValue ).HasValue;
    }

    [BenchmarkCategory( "time-convert" )]
    [Benchmark]
    public long GetTimeFromUnixTimeSeconds() {
        return TimeConvert.GetTimeFromUnixTimeSeconds( 1672599845 ).Ticks;
    }

    [BenchmarkCategory( "time-convert" )]
    [Benchmark]
    public long GetTimeFromUnixTimeMilliseconds() {
        return TimeConvert.GetTimeFromUnixTimeMilliseconds( 1672599845678 ).Ticks;
    }

    [BenchmarkCategory( "time-convert" )]
    [Benchmark]
    public bool Timestamp_TryConvert_Seconds() {
        return TimestampHelper.TryConvert( 1672599845, out _ );
    }

    [BenchmarkCategory( "time-convert" )]
    [Benchmark]
    public bool Timestamp_TryConvert_Milliseconds() {
        return TimestampHelper.TryConvert( 1672599845678, out _ );
    }

    [BenchmarkCategory( "time-convert" )]
    [Benchmark]
    public bool Timestamp_ToDateTimeOrNull() {
        return TimestampHelper.ToDateTimeOrNull( 1672599845 ).HasValue;
    }

    #endregion

    #region EnumParser

    [BenchmarkCategory( "enum-parser" )]
    [Benchmark]
    public bool IsDefined_Int() {
        return EnumParser.IsDefined<ProbeColor>( 2 );
    }

    [BenchmarkCategory( "enum-parser" )]
    [Benchmark]
    public bool IsDefined_String() {
        return EnumParser.IsDefined<ProbeColor>( CoverageInputs.EnumText );
    }

    [BenchmarkCategory( "enum-parser" )]
    [Benchmark]
    public bool IsDefined_Utf8_Name() {
        return EnumParser.IsDefined<ProbeColor>( CoverageInputs.Utf8EnumText );
    }

    [BenchmarkCategory( "enum-parser" )]
    [Benchmark]
    public bool IsDefined_Utf8_Numeric() {
        return EnumParser.IsDefined<ProbeColor>( _numericUtf8 );
    }

    [BenchmarkCategory( "enum-parser" )]
    [Benchmark]
    public int TryGetValue_Instance() {
        return EnumParser.TryGetValue( ProbeColor.Green, out int value ) ? value : 0;
    }

    [BenchmarkCategory( "enum-parser" )]
    [Benchmark]
    public int TryGetValue_Object() {
        return EnumParser.TryGetValue<ProbeColor>( (object)ProbeColor.Green, out int value ) ? value : 0;
    }

    [BenchmarkCategory( "enum-parser" )]
    [Benchmark]
    public int TryGetValue_Type_Object() {
        return EnumParser.TryGetValue( typeof( ProbeColor ), CoverageInputs.BoxedEnumText, out int value ) ? value : 0;
    }

    [BenchmarkCategory( "enum-parser" )]
    [Benchmark]
    public string TryGetDescription() {
        EnumParser.TryGetDescription( ProbeDescribedColor.Green, out string description );
        return description;
    }

    [BenchmarkCategory( "enum-parser" )]
    [Benchmark]
    public bool TryParse_Span() {
        return EnumParser.TryParse<ProbeColor>( CoverageInputs.EnumText.AsSpan(), out _ );
    }

    [BenchmarkCategory( "enum-parser" )]
    [Benchmark]
    public bool TryParse_Int() {
        return EnumParser.TryParse<ProbeColor>( 2, out _ );
    }

    [BenchmarkCategory( "enum-parser" )]
    [Benchmark]
    public bool TryParse_Generic() {
        return EnumParser.TryParse<int, ProbeColor>( 2, out _ );
    }

    [BenchmarkCategory( "enum-parser" )]
    [Benchmark]
    public bool TryParseFromObject() {
        return EnumParser.TryParseFromObject<ProbeColor>( CoverageInputs.BoxedEnumText, out _ );
    }

    #endregion

    #region EnumParser

    [BenchmarkCategory( "enum-parser" )]
    [Benchmark]
    public bool TryParse_Name() {
        return EnumParser.TryParse<ProbeColor>( CoverageInputs.EnumText.AsSpan(), out _ );
    }

    [BenchmarkCategory( "enum-parser" )]
    [Benchmark]
    public bool TryParse_Utf8_Name() {
        return EnumParser.TryParse<ProbeColor>( CoverageInputs.Utf8EnumText, out _ );
    }

    [BenchmarkCategory( "enum-parser" )]
    [Benchmark]
    public bool TryParse_IgnoreCase() {
        return EnumParser.TryParse<ProbeColor>( BenchmarkInputs.EnumIgnoreCase.AsSpan(), out _ );
    }

    [BenchmarkCategory( "enum-parser" )]
    [Benchmark]
    public bool TryParse_Numeric() {
        return EnumParser.TryParse<ProbeColor>( BenchmarkInputs.EnumNumeric.AsSpan(), out _ );
    }

    [BenchmarkCategory( "enum-parser" )]
    [Benchmark]
    public bool TryParse_Flags_Name() {
        return EnumParser.TryParse<ProbeAccess>( BenchmarkInputs.EnumFlags.AsSpan(), out _ );
    }

    [BenchmarkCategory( "enum-parser" )]
    [Benchmark]
    public bool TryParse_Flags_Numeric() {
        return EnumParser.TryParse<ProbeAccess>( BenchmarkInputs.EnumFlagsNumeric.AsSpan(), out _ );
    }

    [BenchmarkCategory( "enum-parser" )]
    [Benchmark]
    public bool TryParse_Undefined() {
        return EnumParser.TryParse<ProbeColor>( BenchmarkInputs.EnumUndefined.AsSpan(), out _ );
    }

    [BenchmarkCategory( "enum-parser" )]
    [Benchmark]
    public bool TryParse_Utf8_Numeric() {
        return EnumParser.TryParse<ProbeColor>( _numericUtf8, out _ );
    }

    [BenchmarkCategory( "enum-parser" )]
    [Benchmark]
    public bool TryParse_Utf8_Flags() {
        return EnumParser.TryParse<ProbeAccess>( _flagsUtf8, out _ );
    }

    #endregion

    #region Enum resolver

    [BenchmarkCategory( "enum-resolver" )]
    [Benchmark]
    public bool Resolver_IsDefined() {
        return EnumResolvers<ProbeColor>.Resolver.IsDefined( 2 );
    }

    [BenchmarkCategory( "enum-resolver" )]
    [Benchmark]
    public bool Catalog_GetResolver() {
        return EnumResolverCatalog.GetResolver( typeof( ProbeColor ) ) != null;
    }

    #endregion

}
