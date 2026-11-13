using System;
using System.Globalization;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// object 入口全类型矩阵。每个目标类型覆盖"装箱文本解析"与"同型直返"两条路径,
/// 并用 TryTo 覆盖可判失败入口;数值与常见类型附 System.Convert 基线。
/// </summary>
[MemoryDiagnoser]
[GroupBenchmarksBy( BenchmarkLogicalGroupRule.ByCategory )]
[CategoriesColumn]
public class ObjectDispatchCoverageBenchmarks {

    #region bool

    [BenchmarkCategory( "object-bool" )]
    [Benchmark( Baseline = true )]
    public bool Bcl_Bool_FromObject() {
        return Convert.ToBoolean( CoverageInputs.BoxedBoolText, CultureInfo.InvariantCulture );
    }

    [BenchmarkCategory( "object-bool" )]
    [Benchmark]
    public bool SafeConvert_Bool_FromTextObject() {
        return SafeConvert.To<bool>( CoverageInputs.BoxedBoolText );
    }

    [BenchmarkCategory( "object-bool" )]
    [Benchmark]
    public bool SafeConvert_Bool_FromTypedObject() {
        return SafeConvert.To<bool>( CoverageInputs.BoxedBoolValue );
    }

    [BenchmarkCategory( "object-bool" )]
    [Benchmark]
    public bool TryTo_Bool_FromTextObject() {
        return SafeConvert.TryTo<bool>( CoverageInputs.BoxedBoolText, out _ );
    }

    #endregion

    #region byte

    [BenchmarkCategory( "object-byte" )]
    [Benchmark( Baseline = true )]
    public byte Bcl_Byte_FromObject() {
        return Convert.ToByte( CoverageInputs.BoxedByteText, CultureInfo.InvariantCulture );
    }

    [BenchmarkCategory( "object-byte" )]
    [Benchmark]
    public byte SafeConvert_Byte_FromTextObject() {
        return SafeConvert.To<byte>( CoverageInputs.BoxedByteText );
    }

    [BenchmarkCategory( "object-byte" )]
    [Benchmark]
    public byte SafeConvert_Byte_FromTypedObject() {
        return SafeConvert.To<byte>( CoverageInputs.BoxedByteValue );
    }

    [BenchmarkCategory( "object-byte" )]
    [Benchmark]
    public bool TryTo_Byte_FromTextObject() {
        return SafeConvert.TryTo<byte>( CoverageInputs.BoxedByteText, out _ );
    }

    #endregion

    #region sbyte

    [BenchmarkCategory( "object-sbyte" )]
    [Benchmark( Baseline = true )]
    public sbyte Bcl_SByte_FromObject() {
        return Convert.ToSByte( CoverageInputs.BoxedSByteText, CultureInfo.InvariantCulture );
    }

    [BenchmarkCategory( "object-sbyte" )]
    [Benchmark]
    public sbyte SafeConvert_SByte_FromTextObject() {
        return SafeConvert.To<sbyte>( CoverageInputs.BoxedSByteText );
    }

    [BenchmarkCategory( "object-sbyte" )]
    [Benchmark]
    public sbyte SafeConvert_SByte_FromTypedObject() {
        return SafeConvert.To<sbyte>( CoverageInputs.BoxedSByteValue );
    }

    [BenchmarkCategory( "object-sbyte" )]
    [Benchmark]
    public bool TryTo_SByte_FromTextObject() {
        return SafeConvert.TryTo<sbyte>( CoverageInputs.BoxedSByteText, out _ );
    }

    #endregion

    #region short

    [BenchmarkCategory( "object-short" )]
    [Benchmark( Baseline = true )]
    public short Bcl_Short_FromObject() {
        return Convert.ToInt16( CoverageInputs.BoxedShortText, CultureInfo.InvariantCulture );
    }

    [BenchmarkCategory( "object-short" )]
    [Benchmark]
    public short SafeConvert_Short_FromTextObject() {
        return SafeConvert.To<short>( CoverageInputs.BoxedShortText );
    }

    [BenchmarkCategory( "object-short" )]
    [Benchmark]
    public short SafeConvert_Short_FromTypedObject() {
        return SafeConvert.To<short>( CoverageInputs.BoxedShortValue );
    }

    [BenchmarkCategory( "object-short" )]
    [Benchmark]
    public bool TryTo_Short_FromTextObject() {
        return SafeConvert.TryTo<short>( CoverageInputs.BoxedShortText, out _ );
    }

    #endregion

    #region ushort

    [BenchmarkCategory( "object-ushort" )]
    [Benchmark( Baseline = true )]
    public ushort Bcl_UShort_FromObject() {
        return Convert.ToUInt16( CoverageInputs.BoxedUShortText, CultureInfo.InvariantCulture );
    }

    [BenchmarkCategory( "object-ushort" )]
    [Benchmark]
    public ushort SafeConvert_UShort_FromTextObject() {
        return SafeConvert.To<ushort>( CoverageInputs.BoxedUShortText );
    }

    [BenchmarkCategory( "object-ushort" )]
    [Benchmark]
    public ushort SafeConvert_UShort_FromTypedObject() {
        return SafeConvert.To<ushort>( CoverageInputs.BoxedUShortValue );
    }

    [BenchmarkCategory( "object-ushort" )]
    [Benchmark]
    public bool TryTo_UShort_FromTextObject() {
        return SafeConvert.TryTo<ushort>( CoverageInputs.BoxedUShortText, out _ );
    }

    #endregion

    #region int

    [BenchmarkCategory( "object-int" )]
    [Benchmark( Baseline = true )]
    public int Bcl_Int_FromObject() {
        return Convert.ToInt32( CoverageInputs.BoxedIntText, CultureInfo.InvariantCulture );
    }

    [BenchmarkCategory( "object-int" )]
    [Benchmark]
    public int SafeConvert_Int_FromTextObject() {
        return SafeConvert.To<int>( CoverageInputs.BoxedIntText );
    }

    [BenchmarkCategory( "object-int" )]
    [Benchmark]
    public int SafeConvert_Int_FromTypedObject() {
        return SafeConvert.To<int>( CoverageInputs.BoxedIntValue );
    }

    [BenchmarkCategory( "object-int" )]
    [Benchmark]
    public bool TryTo_Int_FromTextObject() {
        return SafeConvert.TryTo<int>( CoverageInputs.BoxedIntText, out _ );
    }

    #endregion

    #region uint

    [BenchmarkCategory( "object-uint" )]
    [Benchmark( Baseline = true )]
    public uint Bcl_UInt_FromObject() {
        return Convert.ToUInt32( CoverageInputs.BoxedUIntText, CultureInfo.InvariantCulture );
    }

    [BenchmarkCategory( "object-uint" )]
    [Benchmark]
    public uint SafeConvert_UInt_FromTextObject() {
        return SafeConvert.To<uint>( CoverageInputs.BoxedUIntText );
    }

    [BenchmarkCategory( "object-uint" )]
    [Benchmark]
    public uint SafeConvert_UInt_FromTypedObject() {
        return SafeConvert.To<uint>( CoverageInputs.BoxedUIntValue );
    }

    [BenchmarkCategory( "object-uint" )]
    [Benchmark]
    public bool TryTo_UInt_FromTextObject() {
        return SafeConvert.TryTo<uint>( CoverageInputs.BoxedUIntText, out _ );
    }

    #endregion

    #region long

    [BenchmarkCategory( "object-long" )]
    [Benchmark( Baseline = true )]
    public long Bcl_Long_FromObject() {
        return Convert.ToInt64( CoverageInputs.BoxedLongText, CultureInfo.InvariantCulture );
    }

    [BenchmarkCategory( "object-long" )]
    [Benchmark]
    public long SafeConvert_Long_FromTextObject() {
        return SafeConvert.To<long>( CoverageInputs.BoxedLongText );
    }

    [BenchmarkCategory( "object-long" )]
    [Benchmark]
    public long SafeConvert_Long_FromTypedObject() {
        return SafeConvert.To<long>( CoverageInputs.BoxedLongValue );
    }

    [BenchmarkCategory( "object-long" )]
    [Benchmark]
    public bool TryTo_Long_FromTextObject() {
        return SafeConvert.TryTo<long>( CoverageInputs.BoxedLongText, out _ );
    }

    #endregion

    #region ulong

    [BenchmarkCategory( "object-ulong" )]
    [Benchmark( Baseline = true )]
    public ulong Bcl_ULong_FromObject() {
        return Convert.ToUInt64( CoverageInputs.BoxedULongText, CultureInfo.InvariantCulture );
    }

    [BenchmarkCategory( "object-ulong" )]
    [Benchmark]
    public ulong SafeConvert_ULong_FromTextObject() {
        return SafeConvert.To<ulong>( CoverageInputs.BoxedULongText );
    }

    [BenchmarkCategory( "object-ulong" )]
    [Benchmark]
    public ulong SafeConvert_ULong_FromTypedObject() {
        return SafeConvert.To<ulong>( CoverageInputs.BoxedULongValue );
    }

    [BenchmarkCategory( "object-ulong" )]
    [Benchmark]
    public bool TryTo_ULong_FromTextObject() {
        return SafeConvert.TryTo<ulong>( CoverageInputs.BoxedULongText, out _ );
    }

    #endregion

    #region float

    [BenchmarkCategory( "object-float" )]
    [Benchmark( Baseline = true )]
    public float Bcl_Float_FromObject() {
        return Convert.ToSingle( CoverageInputs.BoxedFloatText, CultureInfo.InvariantCulture );
    }

    [BenchmarkCategory( "object-float" )]
    [Benchmark]
    public float SafeConvert_Float_FromTextObject() {
        return SafeConvert.To<float>( CoverageInputs.BoxedFloatText );
    }

    [BenchmarkCategory( "object-float" )]
    [Benchmark]
    public float SafeConvert_Float_FromTypedObject() {
        return SafeConvert.To<float>( CoverageInputs.BoxedFloatValue );
    }

    [BenchmarkCategory( "object-float" )]
    [Benchmark]
    public bool TryTo_Float_FromTextObject() {
        return SafeConvert.TryTo<float>( CoverageInputs.BoxedFloatText, out _ );
    }

    #endregion

    #region double

    [BenchmarkCategory( "object-double" )]
    [Benchmark( Baseline = true )]
    public double Bcl_Double_FromObject() {
        return Convert.ToDouble( CoverageInputs.BoxedDoubleText, CultureInfo.InvariantCulture );
    }

    [BenchmarkCategory( "object-double" )]
    [Benchmark]
    public double SafeConvert_Double_FromTextObject() {
        return SafeConvert.To<double>( CoverageInputs.BoxedDoubleText );
    }

    [BenchmarkCategory( "object-double" )]
    [Benchmark]
    public double SafeConvert_Double_FromTypedObject() {
        return SafeConvert.To<double>( CoverageInputs.BoxedDoubleValue );
    }

    [BenchmarkCategory( "object-double" )]
    [Benchmark]
    public bool TryTo_Double_FromTextObject() {
        return SafeConvert.TryTo<double>( CoverageInputs.BoxedDoubleText, out _ );
    }

    #endregion

    #region decimal

    [BenchmarkCategory( "object-decimal" )]
    [Benchmark( Baseline = true )]
    public decimal Bcl_Decimal_FromObject() {
        return Convert.ToDecimal( CoverageInputs.BoxedDecimalText, CultureInfo.InvariantCulture );
    }

    [BenchmarkCategory( "object-decimal" )]
    [Benchmark]
    public decimal SafeConvert_Decimal_FromTextObject() {
        return SafeConvert.To<decimal>( CoverageInputs.BoxedDecimalText );
    }

    [BenchmarkCategory( "object-decimal" )]
    [Benchmark]
    public decimal SafeConvert_Decimal_FromTypedObject() {
        return SafeConvert.To<decimal>( CoverageInputs.BoxedDecimalValue );
    }

    [BenchmarkCategory( "object-decimal" )]
    [Benchmark]
    public bool TryTo_Decimal_FromTextObject() {
        return SafeConvert.TryTo<decimal>( CoverageInputs.BoxedDecimalText, out _ );
    }

    #endregion

    #region char

    [BenchmarkCategory( "object-char" )]
    [Benchmark( Baseline = true )]
    public char Bcl_Char_FromObject() {
        return Convert.ToChar( CoverageInputs.BoxedCharText, CultureInfo.InvariantCulture );
    }

    [BenchmarkCategory( "object-char" )]
    [Benchmark]
    public char SafeConvert_Char_FromTextObject() {
        return SafeConvert.To<char>( CoverageInputs.BoxedCharText );
    }

    [BenchmarkCategory( "object-char" )]
    [Benchmark]
    public char SafeConvert_Char_FromTypedObject() {
        return SafeConvert.To<char>( CoverageInputs.BoxedCharValue );
    }

    [BenchmarkCategory( "object-char" )]
    [Benchmark]
    public bool TryTo_Char_FromTextObject() {
        return SafeConvert.TryTo<char>( CoverageInputs.BoxedCharText, out _ );
    }

    #endregion

    #region DateTime

    [BenchmarkCategory( "object-datetime" )]
    [Benchmark( Baseline = true )]
    public DateTime Bcl_DateTime_FromObject() {
        return Convert.ToDateTime( CoverageInputs.BoxedDateTimeText, CultureInfo.InvariantCulture );
    }

    [BenchmarkCategory( "object-datetime" )]
    [Benchmark]
    public DateTime SafeConvert_DateTime_FromTextObject() {
        return SafeConvert.To<DateTime>( CoverageInputs.BoxedDateTimeText );
    }

    [BenchmarkCategory( "object-datetime" )]
    [Benchmark]
    public DateTime SafeConvert_DateTime_FromTypedObject() {
        return SafeConvert.To<DateTime>( CoverageInputs.BoxedDateTimeValue );
    }

    [BenchmarkCategory( "object-datetime" )]
    [Benchmark]
    public bool TryTo_DateTime_FromTextObject() {
        return SafeConvert.TryTo<DateTime>( CoverageInputs.BoxedDateTimeText, out _ );
    }

    #endregion

    #region DateTimeOffset

    [BenchmarkCategory( "object-datetimeoffset" )]
    [Benchmark]
    public DateTimeOffset SafeConvert_DateTimeOffset_FromTextObject() {
        return SafeConvert.To<DateTimeOffset>( CoverageInputs.BoxedDateTimeOffsetText );
    }

    [BenchmarkCategory( "object-datetimeoffset" )]
    [Benchmark]
    public DateTimeOffset SafeConvert_DateTimeOffset_FromTypedObject() {
        return SafeConvert.To<DateTimeOffset>( CoverageInputs.BoxedDateTimeOffsetValue );
    }

    [BenchmarkCategory( "object-datetimeoffset" )]
    [Benchmark]
    public bool TryTo_DateTimeOffset_FromTextObject() {
        return SafeConvert.TryTo<DateTimeOffset>( CoverageInputs.BoxedDateTimeOffsetText, out _ );
    }

    #endregion

    #region DateOnly

    [BenchmarkCategory( "object-dateonly" )]
    [Benchmark]
    public DateOnly SafeConvert_DateOnly_FromTextObject() {
        return SafeConvert.To<DateOnly>( CoverageInputs.BoxedDateOnlyText );
    }

    [BenchmarkCategory( "object-dateonly" )]
    [Benchmark]
    public DateOnly SafeConvert_DateOnly_FromTypedObject() {
        return SafeConvert.To<DateOnly>( CoverageInputs.BoxedDateOnlyValue );
    }

    [BenchmarkCategory( "object-dateonly" )]
    [Benchmark]
    public bool TryTo_DateOnly_FromTextObject() {
        return SafeConvert.TryTo<DateOnly>( CoverageInputs.BoxedDateOnlyText, out _ );
    }

    #endregion

    #region TimeOnly

    [BenchmarkCategory( "object-timeonly" )]
    [Benchmark]
    public TimeOnly SafeConvert_TimeOnly_FromTextObject() {
        return SafeConvert.To<TimeOnly>( CoverageInputs.BoxedTimeOnlyText );
    }

    [BenchmarkCategory( "object-timeonly" )]
    [Benchmark]
    public TimeOnly SafeConvert_TimeOnly_FromTypedObject() {
        return SafeConvert.To<TimeOnly>( CoverageInputs.BoxedTimeOnlyValue );
    }

    [BenchmarkCategory( "object-timeonly" )]
    [Benchmark]
    public bool TryTo_TimeOnly_FromTextObject() {
        return SafeConvert.TryTo<TimeOnly>( CoverageInputs.BoxedTimeOnlyText, out _ );
    }

    #endregion

    #region TimeSpan

    [BenchmarkCategory( "object-timespan" )]
    [Benchmark]
    public TimeSpan SafeConvert_TimeSpan_FromTextObject() {
        return SafeConvert.To<TimeSpan>( CoverageInputs.BoxedTimeSpanText );
    }

    [BenchmarkCategory( "object-timespan" )]
    [Benchmark]
    public TimeSpan SafeConvert_TimeSpan_FromTypedObject() {
        return SafeConvert.To<TimeSpan>( CoverageInputs.BoxedTimeSpanValue );
    }

    [BenchmarkCategory( "object-timespan" )]
    [Benchmark]
    public bool TryTo_TimeSpan_FromTextObject() {
        return SafeConvert.TryTo<TimeSpan>( CoverageInputs.BoxedTimeSpanText, out _ );
    }

    #endregion

    #region Guid

    [BenchmarkCategory( "object-guid" )]
    [Benchmark]
    public Guid SafeConvert_Guid_FromTextObject() {
        return SafeConvert.To<Guid>( CoverageInputs.BoxedGuidText );
    }

    [BenchmarkCategory( "object-guid" )]
    [Benchmark]
    public Guid SafeConvert_Guid_FromTypedObject() {
        return SafeConvert.To<Guid>( CoverageInputs.BoxedGuidValue );
    }

    [BenchmarkCategory( "object-guid" )]
    [Benchmark]
    public bool TryTo_Guid_FromTextObject() {
        return SafeConvert.TryTo<Guid>( CoverageInputs.BoxedGuidText, out _ );
    }

    #endregion

    #region enum

    [BenchmarkCategory( "object-enum" )]
    [Benchmark]
    public ProbeColor SafeConvert_Enum_FromTextObject() {
        return SafeConvert.To<ProbeColor>( CoverageInputs.BoxedEnumText );
    }

    [BenchmarkCategory( "object-enum" )]
    [Benchmark]
    public ProbeColor SafeConvert_Enum_FromTypedObject() {
        return SafeConvert.To<ProbeColor>( CoverageInputs.BoxedEnumValue );
    }

    [BenchmarkCategory( "object-enum" )]
    [Benchmark]
    public bool TryTo_Enum_FromTextObject() {
        return SafeConvert.TryTo<ProbeColor>( CoverageInputs.BoxedEnumText, out _ );
    }

    #endregion

    #region string

    [BenchmarkCategory( "object-string" )]
    [Benchmark]
    public string SafeConvert_String_FromTextObject() {
        return SafeConvert.To<string>( CoverageInputs.BoxedStringText );
    }

    [BenchmarkCategory( "object-string" )]
    [Benchmark]
    public bool TryTo_String_FromTextObject() {
        return SafeConvert.TryTo<string>( CoverageInputs.BoxedStringText, out _ );
    }

    #endregion

    #region byte[]

    [BenchmarkCategory( "object-bytes" )]
    [Benchmark]
    public byte[] SafeConvert_Bytes_FromTextObject() {
        return SafeConvert.To<byte[]>( CoverageInputs.BoxedStringText );
    }

    [BenchmarkCategory( "object-bytes" )]
    [Benchmark]
    public byte[] SafeConvert_Bytes_FromTypedObject() {
        return SafeConvert.To<byte[]>( CoverageInputs.BoxedBytesValue );
    }

    [BenchmarkCategory( "object-bytes" )]
    [Benchmark]
    public bool TryTo_Bytes_FromTextObject() {
        return SafeConvert.TryTo<byte[]>( CoverageInputs.BoxedStringText, out _ );
    }

    #endregion
}
