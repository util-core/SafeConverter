using System;
using System.Globalization;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// 全数值类型文本入口矩阵:每个目标类型都覆盖 typed string、typed char span、
/// 泛型 char span 与 UTF-8 文本四条高频路径,并以 BCL 专用解析为基线。
/// </summary>
[MemoryDiagnoser]
[GroupBenchmarksBy( BenchmarkLogicalGroupRule.ByCategory )]
[CategoriesColumn]
public class NumericTextCoverageBenchmarks {

    #region byte

    [BenchmarkCategory( "byte-text" )]
    [Benchmark( Baseline = true )]
    public byte Bcl_Byte_Parse() {
        return byte.Parse( CoverageInputs.ByteText, NumberStyles.Integer, CultureInfo.InvariantCulture );
    }

    [BenchmarkCategory( "byte-text" )]
    [Benchmark]
    public byte SafeConvert_Byte_String() {
        return SafeConvert.ToByte( CoverageInputs.ByteText );
    }

    [BenchmarkCategory( "byte-text" )]
    [Benchmark]
    public byte SafeConvert_Byte_Span() {
        return SafeConvert.ToByte( CoverageInputs.ByteText.AsSpan() );
    }

    [BenchmarkCategory( "byte-text" )]
    [Benchmark]
    public byte SafeConvert_Byte_Generic_Span() {
        return SafeConvert.To<byte>( CoverageInputs.ByteText.AsSpan() );
    }

    [BenchmarkCategory( "byte-text" )]
    [Benchmark]
    public byte ByteSpanParser_Byte() {
        return ByteSpanParser.Parse<byte>( CoverageInputs.Utf8ByteText );
    }

    #endregion

    #region sbyte

    [BenchmarkCategory( "sbyte-text" )]
    [Benchmark( Baseline = true )]
    public sbyte Bcl_SByte_Parse() {
        return sbyte.Parse( CoverageInputs.SByteText, NumberStyles.Integer, CultureInfo.InvariantCulture );
    }

    [BenchmarkCategory( "sbyte-text" )]
    [Benchmark]
    public sbyte SafeConvert_SByte_String() {
        return SafeConvert.ToSByte( CoverageInputs.SByteText );
    }

    [BenchmarkCategory( "sbyte-text" )]
    [Benchmark]
    public sbyte SafeConvert_SByte_Span() {
        return SafeConvert.ToSByte( CoverageInputs.SByteText.AsSpan() );
    }

    [BenchmarkCategory( "sbyte-text" )]
    [Benchmark]
    public sbyte SafeConvert_SByte_Generic_Span() {
        return SafeConvert.To<sbyte>( CoverageInputs.SByteText.AsSpan() );
    }

    [BenchmarkCategory( "sbyte-text" )]
    [Benchmark]
    public sbyte ByteSpanParser_SByte() {
        return ByteSpanParser.Parse<sbyte>( CoverageInputs.Utf8SByteText );
    }

    #endregion

    #region short

    [BenchmarkCategory( "short-text" )]
    [Benchmark( Baseline = true )]
    public short Bcl_Short_Parse() {
        return short.Parse( CoverageInputs.ShortText, NumberStyles.Integer, CultureInfo.InvariantCulture );
    }

    [BenchmarkCategory( "short-text" )]
    [Benchmark]
    public short SafeConvert_Short_String() {
        return SafeConvert.ToShort( CoverageInputs.ShortText );
    }

    [BenchmarkCategory( "short-text" )]
    [Benchmark]
    public short SafeConvert_Short_Span() {
        return SafeConvert.ToShort( CoverageInputs.ShortText.AsSpan() );
    }

    [BenchmarkCategory( "short-text" )]
    [Benchmark]
    public short SafeConvert_Short_Generic_Span() {
        return SafeConvert.To<short>( CoverageInputs.ShortText.AsSpan() );
    }

    [BenchmarkCategory( "short-text" )]
    [Benchmark]
    public short ByteSpanParser_Short() {
        return ByteSpanParser.Parse<short>( CoverageInputs.Utf8ShortText );
    }

    #endregion

    #region ushort

    [BenchmarkCategory( "ushort-text" )]
    [Benchmark( Baseline = true )]
    public ushort Bcl_UShort_Parse() {
        return ushort.Parse( CoverageInputs.UShortText, NumberStyles.Integer, CultureInfo.InvariantCulture );
    }

    [BenchmarkCategory( "ushort-text" )]
    [Benchmark]
    public ushort SafeConvert_UShort_String() {
        return SafeConvert.ToUShort( CoverageInputs.UShortText );
    }

    [BenchmarkCategory( "ushort-text" )]
    [Benchmark]
    public ushort SafeConvert_UShort_Span() {
        return SafeConvert.ToUShort( CoverageInputs.UShortText.AsSpan() );
    }

    [BenchmarkCategory( "ushort-text" )]
    [Benchmark]
    public ushort SafeConvert_UShort_Generic_Span() {
        return SafeConvert.To<ushort>( CoverageInputs.UShortText.AsSpan() );
    }

    [BenchmarkCategory( "ushort-text" )]
    [Benchmark]
    public ushort ByteSpanParser_UShort() {
        return ByteSpanParser.Parse<ushort>( CoverageInputs.Utf8UShortText );
    }

    #endregion

    #region int

    [BenchmarkCategory( "int-text" )]
    [Benchmark( Baseline = true )]
    public int Bcl_Int_Parse() {
        return int.Parse( CoverageInputs.IntText, NumberStyles.Integer, CultureInfo.InvariantCulture );
    }

    [BenchmarkCategory( "int-text" )]
    [Benchmark]
    public int SafeConvert_Int_String() {
        return SafeConvert.ToInt( CoverageInputs.IntText );
    }

    [BenchmarkCategory( "int-text" )]
    [Benchmark]
    public int SafeConvert_Int_Span() {
        return SafeConvert.ToInt( CoverageInputs.IntText.AsSpan() );
    }

    [BenchmarkCategory( "int-text" )]
    [Benchmark]
    public int SafeConvert_Int_Generic_Span() {
        return SafeConvert.To<int>( CoverageInputs.IntText.AsSpan() );
    }

    [BenchmarkCategory( "int-text" )]
    [Benchmark]
    public int ByteSpanParser_Int() {
        return ByteSpanParser.Parse<int>( CoverageInputs.Utf8IntText );
    }

    #endregion

    #region uint

    [BenchmarkCategory( "uint-text" )]
    [Benchmark( Baseline = true )]
    public uint Bcl_UInt_Parse() {
        return uint.Parse( CoverageInputs.UIntText, NumberStyles.Integer, CultureInfo.InvariantCulture );
    }

    [BenchmarkCategory( "uint-text" )]
    [Benchmark]
    public uint SafeConvert_UInt_String() {
        return SafeConvert.ToUInt( CoverageInputs.UIntText );
    }

    [BenchmarkCategory( "uint-text" )]
    [Benchmark]
    public uint SafeConvert_UInt_Span() {
        return SafeConvert.ToUInt( CoverageInputs.UIntText.AsSpan() );
    }

    [BenchmarkCategory( "uint-text" )]
    [Benchmark]
    public uint SafeConvert_UInt_Generic_Span() {
        return SafeConvert.To<uint>( CoverageInputs.UIntText.AsSpan() );
    }

    [BenchmarkCategory( "uint-text" )]
    [Benchmark]
    public uint ByteSpanParser_UInt() {
        return ByteSpanParser.Parse<uint>( CoverageInputs.Utf8UIntText );
    }

    #endregion

    #region long

    [BenchmarkCategory( "long-text" )]
    [Benchmark( Baseline = true )]
    public long Bcl_Long_Parse() {
        return long.Parse( CoverageInputs.LongText, NumberStyles.Integer, CultureInfo.InvariantCulture );
    }

    [BenchmarkCategory( "long-text" )]
    [Benchmark]
    public long SafeConvert_Long_String() {
        return SafeConvert.ToLong( CoverageInputs.LongText );
    }

    [BenchmarkCategory( "long-text" )]
    [Benchmark]
    public long SafeConvert_Long_Span() {
        return SafeConvert.ToLong( CoverageInputs.LongText.AsSpan() );
    }

    [BenchmarkCategory( "long-text" )]
    [Benchmark]
    public long SafeConvert_Long_Generic_Span() {
        return SafeConvert.To<long>( CoverageInputs.LongText.AsSpan() );
    }

    [BenchmarkCategory( "long-text" )]
    [Benchmark]
    public long ByteSpanParser_Long() {
        return ByteSpanParser.Parse<long>( CoverageInputs.Utf8LongText );
    }

    #endregion

    #region ulong

    [BenchmarkCategory( "ulong-text" )]
    [Benchmark( Baseline = true )]
    public ulong Bcl_ULong_Parse() {
        return ulong.Parse( CoverageInputs.ULongText, NumberStyles.Integer, CultureInfo.InvariantCulture );
    }

    [BenchmarkCategory( "ulong-text" )]
    [Benchmark]
    public ulong SafeConvert_ULong_String() {
        return SafeConvert.ToULong( CoverageInputs.ULongText );
    }

    [BenchmarkCategory( "ulong-text" )]
    [Benchmark]
    public ulong SafeConvert_ULong_Span() {
        return SafeConvert.ToULong( CoverageInputs.ULongText.AsSpan() );
    }

    [BenchmarkCategory( "ulong-text" )]
    [Benchmark]
    public ulong SafeConvert_ULong_Generic_Span() {
        return SafeConvert.To<ulong>( CoverageInputs.ULongText.AsSpan() );
    }

    [BenchmarkCategory( "ulong-text" )]
    [Benchmark]
    public ulong ByteSpanParser_ULong() {
        return ByteSpanParser.Parse<ulong>( CoverageInputs.Utf8ULongText );
    }

    #endregion

    #region float

    [BenchmarkCategory( "float-text" )]
    [Benchmark( Baseline = true )]
    public float Bcl_Float_Parse() {
        return float.Parse( CoverageInputs.FloatText, NumberStyles.Float, CultureInfo.InvariantCulture );
    }

    [BenchmarkCategory( "float-text" )]
    [Benchmark]
    public float SafeConvert_Float_String() {
        return SafeConvert.ToFloat( CoverageInputs.FloatText );
    }

    [BenchmarkCategory( "float-text" )]
    [Benchmark]
    public float SafeConvert_Float_Span() {
        return SafeConvert.ToFloat( CoverageInputs.FloatText.AsSpan() );
    }

    [BenchmarkCategory( "float-text" )]
    [Benchmark]
    public float SafeConvert_Float_Generic_Span() {
        return SafeConvert.To<float>( CoverageInputs.FloatText.AsSpan() );
    }

    [BenchmarkCategory( "float-text" )]
    [Benchmark]
    public float ByteSpanParser_Float() {
        return ByteSpanParser.Parse<float>( CoverageInputs.Utf8FloatText );
    }

    #endregion

    #region double

    [BenchmarkCategory( "double-text" )]
    [Benchmark( Baseline = true )]
    public double Bcl_Double_Parse() {
        return double.Parse( CoverageInputs.DoubleText, NumberStyles.Float, CultureInfo.InvariantCulture );
    }

    [BenchmarkCategory( "double-text" )]
    [Benchmark]
    public double SafeConvert_Double_String() {
        return SafeConvert.ToDouble( CoverageInputs.DoubleText );
    }

    [BenchmarkCategory( "double-text" )]
    [Benchmark]
    public double SafeConvert_Double_Span() {
        return SafeConvert.ToDouble( CoverageInputs.DoubleText.AsSpan() );
    }

    [BenchmarkCategory( "double-text" )]
    [Benchmark]
    public double SafeConvert_Double_Generic_Span() {
        return SafeConvert.To<double>( CoverageInputs.DoubleText.AsSpan() );
    }

    [BenchmarkCategory( "double-text" )]
    [Benchmark]
    public double ByteSpanParser_Double() {
        return ByteSpanParser.Parse<double>( CoverageInputs.Utf8DoubleText );
    }

    #endregion

    #region decimal

    [BenchmarkCategory( "decimal-text" )]
    [Benchmark( Baseline = true )]
    public decimal Bcl_Decimal_Parse() {
        return decimal.Parse( CoverageInputs.DecimalText, NumberStyles.Number, CultureInfo.InvariantCulture );
    }

    [BenchmarkCategory( "decimal-text" )]
    [Benchmark]
    public decimal SafeConvert_Decimal_String() {
        return SafeConvert.ToDecimal( CoverageInputs.DecimalText );
    }

    [BenchmarkCategory( "decimal-text" )]
    [Benchmark]
    public decimal SafeConvert_Decimal_Span() {
        return SafeConvert.ToDecimal( CoverageInputs.DecimalText.AsSpan() );
    }

    [BenchmarkCategory( "decimal-text" )]
    [Benchmark]
    public decimal SafeConvert_Decimal_Generic_Span() {
        return SafeConvert.To<decimal>( CoverageInputs.DecimalText.AsSpan() );
    }

    [BenchmarkCategory( "decimal-text" )]
    [Benchmark]
    public decimal ByteSpanParser_Decimal() {
        return ByteSpanParser.Parse<decimal>( CoverageInputs.Utf8DecimalText );
    }

    #endregion

    #region bool

    [BenchmarkCategory( "bool-text" )]
    [Benchmark( Baseline = true )]
    public bool Bcl_Bool_Parse() {
        return bool.Parse( CoverageInputs.BoolText );
    }

    [BenchmarkCategory( "bool-text" )]
    [Benchmark]
    public bool SafeConvert_Bool_String() {
        return SafeConvert.ToBool( CoverageInputs.BoolText );
    }

    [BenchmarkCategory( "bool-text" )]
    [Benchmark]
    public bool SafeConvert_Bool_Span() {
        return SafeConvert.ToBool( CoverageInputs.BoolText.AsSpan() );
    }

    [BenchmarkCategory( "bool-text" )]
    [Benchmark]
    public bool SafeConvert_Bool_Generic_Span() {
        return SafeConvert.To<bool>( CoverageInputs.BoolText.AsSpan() );
    }

    [BenchmarkCategory( "bool-text" )]
    [Benchmark]
    public bool ByteSpanParser_Bool() {
        return ByteSpanParser.Parse<bool>( CoverageInputs.Utf8BoolText );
    }

    #endregion

    #region char

    [BenchmarkCategory( "char-text" )]
    [Benchmark( Baseline = true )]
    public char Bcl_Char_Parse() {
        return char.Parse( CoverageInputs.CharText );
    }

    [BenchmarkCategory( "char-text" )]
    [Benchmark]
    public char SafeConvert_Char_String() {
        return SafeConvert.ToChar( CoverageInputs.CharText );
    }

    [BenchmarkCategory( "char-text" )]
    [Benchmark]
    public char SafeConvert_Char_Span() {
        return SafeConvert.ToChar( CoverageInputs.CharText.AsSpan() );
    }

    [BenchmarkCategory( "char-text" )]
    [Benchmark]
    public char SafeConvert_Char_Generic_Span() {
        return SafeConvert.To<char>( CoverageInputs.CharText.AsSpan() );
    }

    [BenchmarkCategory( "char-text" )]
    [Benchmark]
    public char ByteSpanParser_Char() {
        return ByteSpanParser.Parse<char>( CoverageInputs.Utf8CharText );
    }

    #endregion

    #region enum

    [BenchmarkCategory( "enum-text" )]
    [Benchmark( Baseline = true )]
    public ProbeColor Bcl_Enum_Parse() {
        return Enum.Parse<ProbeColor>( CoverageInputs.EnumText );
    }

    [BenchmarkCategory( "enum-text" )]
    [Benchmark]
    public ProbeColor SafeConvert_Enum_String() {
        return SafeConvert.To<ProbeColor>( CoverageInputs.EnumText );
    }

    [BenchmarkCategory( "enum-text" )]
    [Benchmark]
    public ProbeColor SafeConvert_Enum_Span() {
        return SafeConvert.To<ProbeColor>( CoverageInputs.EnumText.AsSpan() );
    }

    [BenchmarkCategory( "enum-text" )]
    [Benchmark]
    public ProbeColor CharSpanParser_Enum() {
        return CharSpanParser.Parse<ProbeColor>( CoverageInputs.EnumText.AsSpan() );
    }

    [BenchmarkCategory( "enum-text" )]
    [Benchmark]
    public ProbeColor ByteSpanParser_Enum() {
        return ByteSpanParser.Parse<ProbeColor>( CoverageInputs.Utf8EnumText );
    }

    #endregion
}
