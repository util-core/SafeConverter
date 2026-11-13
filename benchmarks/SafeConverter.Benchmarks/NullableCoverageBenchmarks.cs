using System;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// 可空目标全类型矩阵:typed OrNull、泛型 T? 的 span 与 object 入口、以及失败路径。
/// 成功/失败统一返回 HasValue,避免 Nullable 装箱干扰分配列。
/// </summary>
[MemoryDiagnoser]
[GroupBenchmarksBy( BenchmarkLogicalGroupRule.ByCategory )]
[CategoriesColumn]
public class NullableCoverageBenchmarks {

    #region bool

    [BenchmarkCategory( "nullable-bool" )]
    [Benchmark]
    public bool OrNull_Bool_String() {
        return SafeConvert.ToBoolOrNull( CoverageInputs.BoolText ).HasValue;
    }

    [BenchmarkCategory( "nullable-bool" )]
    [Benchmark]
    public bool Generic_Bool_Nullable_Span() {
        return SafeConvert.To<bool?>( CoverageInputs.BoolText.AsSpan() ).HasValue;
    }

    [BenchmarkCategory( "nullable-bool" )]
    [Benchmark]
    public bool Generic_Bool_Nullable_Object() {
        return SafeConvert.To<bool?>( CoverageInputs.BoxedBoolText ).HasValue;
    }

    [BenchmarkCategory( "nullable-bool" )]
    [Benchmark]
    public bool OrNull_Bool_Invalid() {
        return SafeConvert.ToBoolOrNull( CoverageInputs.InvalidBoolText ).HasValue;
    }

    #endregion

    #region byte

    [BenchmarkCategory( "nullable-byte" )]
    [Benchmark]
    public bool OrNull_Byte_String() {
        return SafeConvert.ToByteOrNull( CoverageInputs.ByteText ).HasValue;
    }

    [BenchmarkCategory( "nullable-byte" )]
    [Benchmark]
    public bool Generic_Byte_Nullable_Span() {
        return SafeConvert.To<byte?>( CoverageInputs.ByteText.AsSpan() ).HasValue;
    }

    [BenchmarkCategory( "nullable-byte" )]
    [Benchmark]
    public bool Generic_Byte_Nullable_Object() {
        return SafeConvert.To<byte?>( CoverageInputs.BoxedByteText ).HasValue;
    }

    [BenchmarkCategory( "nullable-byte" )]
    [Benchmark]
    public bool OrNull_Byte_Invalid() {
        return SafeConvert.ToByteOrNull( CoverageInputs.InvalidNumericText ).HasValue;
    }

    #endregion

    #region sbyte

    [BenchmarkCategory( "nullable-sbyte" )]
    [Benchmark]
    public bool OrNull_SByte_String() {
        return SafeConvert.ToSByteOrNull( CoverageInputs.SByteText ).HasValue;
    }

    [BenchmarkCategory( "nullable-sbyte" )]
    [Benchmark]
    public bool Generic_SByte_Nullable_Span() {
        return SafeConvert.To<sbyte?>( CoverageInputs.SByteText.AsSpan() ).HasValue;
    }

    [BenchmarkCategory( "nullable-sbyte" )]
    [Benchmark]
    public bool Generic_SByte_Nullable_Object() {
        return SafeConvert.To<sbyte?>( CoverageInputs.BoxedSByteText ).HasValue;
    }

    [BenchmarkCategory( "nullable-sbyte" )]
    [Benchmark]
    public bool OrNull_SByte_Invalid() {
        return SafeConvert.ToSByteOrNull( CoverageInputs.InvalidNumericText ).HasValue;
    }

    #endregion

    #region short

    [BenchmarkCategory( "nullable-short" )]
    [Benchmark]
    public bool OrNull_Short_String() {
        return SafeConvert.ToShortOrNull( CoverageInputs.ShortText ).HasValue;
    }

    [BenchmarkCategory( "nullable-short" )]
    [Benchmark]
    public bool Generic_Short_Nullable_Span() {
        return SafeConvert.To<short?>( CoverageInputs.ShortText.AsSpan() ).HasValue;
    }

    [BenchmarkCategory( "nullable-short" )]
    [Benchmark]
    public bool Generic_Short_Nullable_Object() {
        return SafeConvert.To<short?>( CoverageInputs.BoxedShortText ).HasValue;
    }

    [BenchmarkCategory( "nullable-short" )]
    [Benchmark]
    public bool OrNull_Short_Invalid() {
        return SafeConvert.ToShortOrNull( CoverageInputs.InvalidNumericText ).HasValue;
    }

    #endregion

    #region ushort

    [BenchmarkCategory( "nullable-ushort" )]
    [Benchmark]
    public bool OrNull_UShort_String() {
        return SafeConvert.ToUShortOrNull( CoverageInputs.UShortText ).HasValue;
    }

    [BenchmarkCategory( "nullable-ushort" )]
    [Benchmark]
    public bool Generic_UShort_Nullable_Span() {
        return SafeConvert.To<ushort?>( CoverageInputs.UShortText.AsSpan() ).HasValue;
    }

    [BenchmarkCategory( "nullable-ushort" )]
    [Benchmark]
    public bool Generic_UShort_Nullable_Object() {
        return SafeConvert.To<ushort?>( CoverageInputs.BoxedUShortText ).HasValue;
    }

    [BenchmarkCategory( "nullable-ushort" )]
    [Benchmark]
    public bool OrNull_UShort_Invalid() {
        return SafeConvert.ToUShortOrNull( CoverageInputs.InvalidNumericText ).HasValue;
    }

    #endregion

    #region int

    [BenchmarkCategory( "nullable-int" )]
    [Benchmark]
    public bool OrNull_Int_String() {
        return SafeConvert.ToIntOrNull( CoverageInputs.IntText ).HasValue;
    }

    [BenchmarkCategory( "nullable-int" )]
    [Benchmark]
    public bool Generic_Int_Nullable_Span() {
        return SafeConvert.To<int?>( CoverageInputs.IntText.AsSpan() ).HasValue;
    }

    [BenchmarkCategory( "nullable-int" )]
    [Benchmark]
    public bool Generic_Int_Nullable_Object() {
        return SafeConvert.To<int?>( CoverageInputs.BoxedIntText ).HasValue;
    }

    [BenchmarkCategory( "nullable-int" )]
    [Benchmark]
    public bool OrNull_Int_Invalid() {
        return SafeConvert.ToIntOrNull( CoverageInputs.InvalidNumericText ).HasValue;
    }

    [BenchmarkCategory( "nullable-int" )]
    [Benchmark]
    public bool TryTo_Int_Nullable_Object() {
        return SafeConvert.TryTo<int?>( CoverageInputs.BoxedIntText, out _ );
    }

    #endregion

    #region uint

    [BenchmarkCategory( "nullable-uint" )]
    [Benchmark]
    public bool OrNull_UInt_String() {
        return SafeConvert.ToUIntOrNull( CoverageInputs.UIntText ).HasValue;
    }

    [BenchmarkCategory( "nullable-uint" )]
    [Benchmark]
    public bool Generic_UInt_Nullable_Span() {
        return SafeConvert.To<uint?>( CoverageInputs.UIntText.AsSpan() ).HasValue;
    }

    [BenchmarkCategory( "nullable-uint" )]
    [Benchmark]
    public bool Generic_UInt_Nullable_Object() {
        return SafeConvert.To<uint?>( CoverageInputs.BoxedUIntText ).HasValue;
    }

    [BenchmarkCategory( "nullable-uint" )]
    [Benchmark]
    public bool OrNull_UInt_Invalid() {
        return SafeConvert.ToUIntOrNull( CoverageInputs.InvalidNumericText ).HasValue;
    }

    #endregion

    #region long

    [BenchmarkCategory( "nullable-long" )]
    [Benchmark]
    public bool OrNull_Long_String() {
        return SafeConvert.ToLongOrNull( CoverageInputs.LongText ).HasValue;
    }

    [BenchmarkCategory( "nullable-long" )]
    [Benchmark]
    public bool Generic_Long_Nullable_Span() {
        return SafeConvert.To<long?>( CoverageInputs.LongText.AsSpan() ).HasValue;
    }

    [BenchmarkCategory( "nullable-long" )]
    [Benchmark]
    public bool Generic_Long_Nullable_Object() {
        return SafeConvert.To<long?>( CoverageInputs.BoxedLongText ).HasValue;
    }

    [BenchmarkCategory( "nullable-long" )]
    [Benchmark]
    public bool OrNull_Long_Invalid() {
        return SafeConvert.ToLongOrNull( CoverageInputs.InvalidNumericText ).HasValue;
    }

    #endregion

    #region ulong

    [BenchmarkCategory( "nullable-ulong" )]
    [Benchmark]
    public bool OrNull_ULong_String() {
        return SafeConvert.ToULongOrNull( CoverageInputs.ULongText ).HasValue;
    }

    [BenchmarkCategory( "nullable-ulong" )]
    [Benchmark]
    public bool Generic_ULong_Nullable_Span() {
        return SafeConvert.To<ulong?>( CoverageInputs.ULongText.AsSpan() ).HasValue;
    }

    [BenchmarkCategory( "nullable-ulong" )]
    [Benchmark]
    public bool Generic_ULong_Nullable_Object() {
        return SafeConvert.To<ulong?>( CoverageInputs.BoxedULongText ).HasValue;
    }

    [BenchmarkCategory( "nullable-ulong" )]
    [Benchmark]
    public bool OrNull_ULong_Invalid() {
        return SafeConvert.ToULongOrNull( CoverageInputs.InvalidNumericText ).HasValue;
    }

    #endregion

    #region float

    [BenchmarkCategory( "nullable-float" )]
    [Benchmark]
    public bool OrNull_Float_String() {
        return SafeConvert.ToFloatOrNull( CoverageInputs.FloatText ).HasValue;
    }

    [BenchmarkCategory( "nullable-float" )]
    [Benchmark]
    public bool Generic_Float_Nullable_Span() {
        return SafeConvert.To<float?>( CoverageInputs.FloatText.AsSpan() ).HasValue;
    }

    [BenchmarkCategory( "nullable-float" )]
    [Benchmark]
    public bool Generic_Float_Nullable_Object() {
        return SafeConvert.To<float?>( CoverageInputs.BoxedFloatText ).HasValue;
    }

    [BenchmarkCategory( "nullable-float" )]
    [Benchmark]
    public bool OrNull_Float_Invalid() {
        return SafeConvert.ToFloatOrNull( CoverageInputs.InvalidNumericText ).HasValue;
    }

    #endregion

    #region double

    [BenchmarkCategory( "nullable-double" )]
    [Benchmark]
    public bool OrNull_Double_String() {
        return SafeConvert.ToDoubleOrNull( CoverageInputs.DoubleText ).HasValue;
    }

    [BenchmarkCategory( "nullable-double" )]
    [Benchmark]
    public bool Generic_Double_Nullable_Span() {
        return SafeConvert.To<double?>( CoverageInputs.DoubleText.AsSpan() ).HasValue;
    }

    [BenchmarkCategory( "nullable-double" )]
    [Benchmark]
    public bool Generic_Double_Nullable_Object() {
        return SafeConvert.To<double?>( CoverageInputs.BoxedDoubleText ).HasValue;
    }

    [BenchmarkCategory( "nullable-double" )]
    [Benchmark]
    public bool OrNull_Double_Invalid() {
        return SafeConvert.ToDoubleOrNull( CoverageInputs.InvalidNumericText ).HasValue;
    }

    #endregion

    #region decimal

    [BenchmarkCategory( "nullable-decimal" )]
    [Benchmark]
    public bool OrNull_Decimal_String() {
        return SafeConvert.ToDecimalOrNull( CoverageInputs.DecimalText ).HasValue;
    }

    [BenchmarkCategory( "nullable-decimal" )]
    [Benchmark]
    public bool Generic_Decimal_Nullable_Span() {
        return SafeConvert.To<decimal?>( CoverageInputs.DecimalText.AsSpan() ).HasValue;
    }

    [BenchmarkCategory( "nullable-decimal" )]
    [Benchmark]
    public bool Generic_Decimal_Nullable_Object() {
        return SafeConvert.To<decimal?>( CoverageInputs.BoxedDecimalText ).HasValue;
    }

    [BenchmarkCategory( "nullable-decimal" )]
    [Benchmark]
    public bool OrNull_Decimal_Invalid() {
        return SafeConvert.ToDecimalOrNull( CoverageInputs.InvalidNumericText ).HasValue;
    }

    #endregion

    #region char

    [BenchmarkCategory( "nullable-char" )]
    [Benchmark]
    public bool OrNull_Char_String() {
        return SafeConvert.ToCharOrNull( CoverageInputs.CharText ).HasValue;
    }

    [BenchmarkCategory( "nullable-char" )]
    [Benchmark]
    public bool Generic_Char_Nullable_Span() {
        return SafeConvert.To<char?>( CoverageInputs.CharText.AsSpan() ).HasValue;
    }

    [BenchmarkCategory( "nullable-char" )]
    [Benchmark]
    public bool Generic_Char_Nullable_Object() {
        return SafeConvert.To<char?>( CoverageInputs.BoxedCharText ).HasValue;
    }

    [BenchmarkCategory( "nullable-char" )]
    [Benchmark]
    public bool OrNull_Char_Invalid() {
        return SafeConvert.ToCharOrNull( CoverageInputs.InvalidCharText ).HasValue;
    }

    #endregion

    #region DateTime

    [BenchmarkCategory( "nullable-datetime" )]
    [Benchmark]
    public bool OrNull_DateTime_String() {
        return SafeConvert.ToDateTimeOrNull( CoverageInputs.DateTimeText ).HasValue;
    }

    [BenchmarkCategory( "nullable-datetime" )]
    [Benchmark]
    public bool Generic_DateTime_Nullable_Span() {
        return SafeConvert.To<DateTime?>( CoverageInputs.DateTimeText.AsSpan() ).HasValue;
    }

    [BenchmarkCategory( "nullable-datetime" )]
    [Benchmark]
    public bool Generic_DateTime_Nullable_Object() {
        return SafeConvert.To<DateTime?>( CoverageInputs.BoxedDateTimeText ).HasValue;
    }

    [BenchmarkCategory( "nullable-datetime" )]
    [Benchmark]
    public bool OrNull_DateTime_Invalid() {
        return SafeConvert.ToDateTimeOrNull( CoverageInputs.InvalidTemporalText ).HasValue;
    }

    [BenchmarkCategory( "nullable-datetime" )]
    [Benchmark]
    public bool TryTo_DateTime_Nullable_Object() {
        return SafeConvert.TryTo<DateTime?>( CoverageInputs.BoxedDateTimeText, out _ );
    }

    #endregion

    #region DateTimeOffset

    [BenchmarkCategory( "nullable-datetimeoffset" )]
    [Benchmark]
    public bool OrNull_DateTimeOffset_String() {
        return SafeConvert.ToDateTimeOffsetOrNull( CoverageInputs.DateTimeOffsetText ).HasValue;
    }

    [BenchmarkCategory( "nullable-datetimeoffset" )]
    [Benchmark]
    public bool Generic_DateTimeOffset_Nullable_Span() {
        return SafeConvert.To<DateTimeOffset?>( CoverageInputs.DateTimeOffsetText.AsSpan() ).HasValue;
    }

    [BenchmarkCategory( "nullable-datetimeoffset" )]
    [Benchmark]
    public bool Generic_DateTimeOffset_Nullable_Object() {
        return SafeConvert.To<DateTimeOffset?>( CoverageInputs.BoxedDateTimeOffsetText ).HasValue;
    }

    [BenchmarkCategory( "nullable-datetimeoffset" )]
    [Benchmark]
    public bool OrNull_DateTimeOffset_Invalid() {
        return SafeConvert.ToDateTimeOffsetOrNull( CoverageInputs.InvalidTemporalText ).HasValue;
    }

    #endregion

    #region DateOnly

    [BenchmarkCategory( "nullable-dateonly" )]
    [Benchmark]
    public bool OrNull_DateOnly_String() {
        return SafeConvert.ToDateOnlyOrNull( CoverageInputs.DateOnlyText ).HasValue;
    }

    [BenchmarkCategory( "nullable-dateonly" )]
    [Benchmark]
    public bool Generic_DateOnly_Nullable_Span() {
        return SafeConvert.To<DateOnly?>( CoverageInputs.DateOnlyText.AsSpan() ).HasValue;
    }

    [BenchmarkCategory( "nullable-dateonly" )]
    [Benchmark]
    public bool Generic_DateOnly_Nullable_Object() {
        return SafeConvert.To<DateOnly?>( CoverageInputs.BoxedDateOnlyText ).HasValue;
    }

    [BenchmarkCategory( "nullable-dateonly" )]
    [Benchmark]
    public bool OrNull_DateOnly_Invalid() {
        return SafeConvert.ToDateOnlyOrNull( CoverageInputs.InvalidTemporalText ).HasValue;
    }

    #endregion

    #region TimeOnly

    [BenchmarkCategory( "nullable-timeonly" )]
    [Benchmark]
    public bool OrNull_TimeOnly_String() {
        return SafeConvert.ToTimeOnlyOrNull( CoverageInputs.TimeOnlyText ).HasValue;
    }

    [BenchmarkCategory( "nullable-timeonly" )]
    [Benchmark]
    public bool Generic_TimeOnly_Nullable_Span() {
        return SafeConvert.To<TimeOnly?>( CoverageInputs.TimeOnlyText.AsSpan() ).HasValue;
    }

    [BenchmarkCategory( "nullable-timeonly" )]
    [Benchmark]
    public bool Generic_TimeOnly_Nullable_Object() {
        return SafeConvert.To<TimeOnly?>( CoverageInputs.BoxedTimeOnlyText ).HasValue;
    }

    [BenchmarkCategory( "nullable-timeonly" )]
    [Benchmark]
    public bool OrNull_TimeOnly_Invalid() {
        return SafeConvert.ToTimeOnlyOrNull( CoverageInputs.InvalidTemporalText ).HasValue;
    }

    #endregion

    #region TimeSpan

    [BenchmarkCategory( "nullable-timespan" )]
    [Benchmark]
    public bool OrNull_TimeSpan_String() {
        return SafeConvert.ToTimeSpanOrNull( CoverageInputs.TimeSpanText ).HasValue;
    }

    [BenchmarkCategory( "nullable-timespan" )]
    [Benchmark]
    public bool Generic_TimeSpan_Nullable_Span() {
        return SafeConvert.To<TimeSpan?>( CoverageInputs.TimeSpanText.AsSpan() ).HasValue;
    }

    [BenchmarkCategory( "nullable-timespan" )]
    [Benchmark]
    public bool Generic_TimeSpan_Nullable_Object() {
        return SafeConvert.To<TimeSpan?>( CoverageInputs.BoxedTimeSpanText ).HasValue;
    }

    [BenchmarkCategory( "nullable-timespan" )]
    [Benchmark]
    public bool OrNull_TimeSpan_Invalid() {
        return SafeConvert.ToTimeSpanOrNull( CoverageInputs.InvalidTimeSpanText ).HasValue;
    }

    #endregion

    #region nullable enum

    [BenchmarkCategory( "nullable-enum" )]
    [Benchmark]
    public bool Generic_Enum_Nullable_Span() {
        return SafeConvert.To<ProbeColor?>( CoverageInputs.EnumText.AsSpan() ).HasValue;
    }

    [BenchmarkCategory( "nullable-enum" )]
    [Benchmark]
    public bool Generic_Enum_Nullable_Object() {
        return SafeConvert.To<ProbeColor?>( CoverageInputs.BoxedEnumText ).HasValue;
    }

    [BenchmarkCategory( "nullable-enum" )]
    [Benchmark]
    public bool TryTo_Enum_Nullable_Object() {
        return SafeConvert.TryTo<ProbeColor?>( CoverageInputs.BoxedEnumText, out _ );
    }

    [BenchmarkCategory( "nullable-enum" )]
    [Benchmark]
    public bool OrNull_Enum_Invalid() {
        return SafeConvert.To<ProbeColor?>( CoverageInputs.InvalidEnumText.AsSpan() ).HasValue;
    }

    #endregion

    #region Guid

    [BenchmarkCategory( "nullable-guid" )]
    [Benchmark]
    public bool OrNull_Guid_String() {
        return SafeConvert.ToGuidOrNull( CoverageInputs.GuidText ).HasValue;
    }

    [BenchmarkCategory( "nullable-guid" )]
    [Benchmark]
    public bool Generic_Guid_Nullable_Span() {
        return SafeConvert.To<Guid?>( CoverageInputs.GuidText.AsSpan() ).HasValue;
    }

    [BenchmarkCategory( "nullable-guid" )]
    [Benchmark]
    public bool Generic_Guid_Nullable_Object() {
        return SafeConvert.To<Guid?>( CoverageInputs.BoxedGuidText ).HasValue;
    }

    [BenchmarkCategory( "nullable-guid" )]
    [Benchmark]
    public bool OrNull_Guid_Invalid() {
        return SafeConvert.ToGuidOrNull( CoverageInputs.InvalidGuidText ).HasValue;
    }

    [BenchmarkCategory( "nullable-guid" )]
    [Benchmark]
    public bool TryTo_Guid_Nullable_Object() {
        return SafeConvert.TryTo<Guid?>( CoverageInputs.BoxedGuidText, out _ );
    }

    #endregion
}
