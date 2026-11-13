using System;
using System.Text;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// 辅助类覆盖:SpanCleaner、TimeSpanParser、TimeConvert、TimestampHelper、
/// EnumHelper、EnumParser、EnumMeta 与 EnumMetaCatalog。每个公开热路径至少一项。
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

    #region EnumHelper

    [BenchmarkCategory( "enum-helper" )]
    [Benchmark]
    public bool IsDefined_Int() {
        return EnumHelper.IsDefined<ProbeColor>( 2 );
    }

    [BenchmarkCategory( "enum-helper" )]
    [Benchmark]
    public bool IsDefined_String() {
        return EnumHelper.IsDefined<ProbeColor>( CoverageInputs.EnumText );
    }

    [BenchmarkCategory( "enum-helper" )]
    [Benchmark]
    public int GetIntValue() {
        return EnumHelper.GetIntValue( ProbeColor.Green ) ?? 0;
    }

    [BenchmarkCategory( "enum-helper" )]
    [Benchmark]
    public int GetValue_Instance() {
        return EnumHelper.GetValue( ProbeColor.Green ) ?? 0;
    }

    [BenchmarkCategory( "enum-helper" )]
    [Benchmark]
    public int GetValue_Object() {
        return EnumHelper.GetValue<ProbeColor>( (object)ProbeColor.Green ) ?? 0;
    }

    [BenchmarkCategory( "enum-helper" )]
    [Benchmark]
    public int GetValue_Type_Object() {
        return EnumHelper.GetValue( typeof( ProbeColor ), CoverageInputs.BoxedEnumText ) ?? 0;
    }

    [BenchmarkCategory( "enum-helper" )]
    [Benchmark]
    public int GetIntValueFromObject() {
        return EnumHelper.GetIntValueFromObject( ProbeColor.Green ) ?? 0;
    }

    [BenchmarkCategory( "enum-helper" )]
    [Benchmark]
    public string GetDescription() {
        return EnumHelper.GetDescription( ProbeDescribedColor.Green );
    }

    [BenchmarkCategory( "enum-helper" )]
    [Benchmark]
    public ProbeDescribedColor ParseDescription() {
        return EnumHelper.ParseDescription<ProbeDescribedColor>( "绿色" );
    }

    [BenchmarkCategory( "enum-helper" )]
    [Benchmark]
    public bool TryParseDescription() {
        return EnumHelper.TryParseDescription<ProbeDescribedColor>( "绿色", out _ );
    }

    [BenchmarkCategory( "enum-helper" )]
    [Benchmark]
    public ProbeColor Parse_Span() {
        return EnumHelper.Parse<ProbeColor>( CoverageInputs.EnumText.AsSpan() );
    }

    [BenchmarkCategory( "enum-helper" )]
    [Benchmark]
    public ProbeColor Parse_Int() {
        return EnumHelper.Parse<ProbeColor>( 2 );
    }

    [BenchmarkCategory( "enum-helper" )]
    [Benchmark]
    public ProbeColor Parse_Generic() {
        return EnumHelper.Parse<int, ProbeColor>( 2 );
    }

    [BenchmarkCategory( "enum-helper" )]
    [Benchmark]
    public ProbeColor ParseFromObject() {
        return EnumHelper.ParseFromObject<ProbeColor>( CoverageInputs.BoxedEnumText );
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
    public ProbeColor Parse_Name() {
        return EnumParser.Parse<ProbeColor>( CoverageInputs.EnumText.AsSpan() );
    }

    [BenchmarkCategory( "enum-parser" )]
    [Benchmark]
    public ProbeColor Parse_Utf8_Name() {
        return EnumParser.Parse<ProbeColor>( CoverageInputs.Utf8EnumText );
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
    public bool TryParse_Invalid() {
        return EnumParser.TryParse<ProbeColor>( CoverageInputs.InvalidEnumText.AsSpan(), out _ );
    }

    [BenchmarkCategory( "enum-parser" )]
    [Benchmark]
    public bool TryParse_Utf8_Name() {
        return EnumParser.TryParse<ProbeColor>( CoverageInputs.Utf8EnumText, out _ );
    }

    [BenchmarkCategory( "enum-parser" )]
    [Benchmark]
    public bool TryParse_Utf8_Flags() {
        return EnumParser.TryParse<ProbeAccess>( _flagsUtf8, out _ );
    }

    #endregion

    #region Enum meta

    [BenchmarkCategory( "enum-meta" )]
    [Benchmark]
    public int Meta_Get() {
        return EnumMeta<ProbeColor>.Meta.NameToValueMap.Count;
    }

    [BenchmarkCategory( "enum-meta" )]
    [Benchmark]
    public bool TypedMeta_Get() {
        return EnumMeta<ProbeColor>.TypedMeta != null;
    }

    [BenchmarkCategory( "enum-meta" )]
    [Benchmark]
    public bool Catalog_GetMeta() {
        return EnumMetaCatalog.GetMeta( typeof( ProbeColor ) ) != null;
    }

    [BenchmarkCategory( "enum-meta" )]
    [Benchmark]
    public bool Catalog_TryAdd_Existing() {
        return EnumMetaCatalog.TryAdd( typeof( ProbeColor ), EnumMeta<ProbeColor>.Meta );
    }

    #endregion

    #region large enum

    [BenchmarkCategory( "enum-large" )]
    [Benchmark]
    public ProbeLargeEnum LargeEnum_First() {
        return SafeConvert.To<ProbeLargeEnum>( "Member01" );
    }

    [BenchmarkCategory( "enum-large" )]
    [Benchmark]
    public ProbeLargeEnum LargeEnum_Middle() {
        return SafeConvert.To<ProbeLargeEnum>( "Member32" );
    }

    [BenchmarkCategory( "enum-large" )]
    [Benchmark]
    public ProbeLargeEnum LargeEnum_Last() {
        return SafeConvert.To<ProbeLargeEnum>( "Member64" );
    }

    [BenchmarkCategory( "enum-large" )]
    [Benchmark]
    public ProbeLargeEnum LargeEnum_Miss() {
        return SafeConvert.To<ProbeLargeEnum>( "Member65" );
    }

    #endregion
}
