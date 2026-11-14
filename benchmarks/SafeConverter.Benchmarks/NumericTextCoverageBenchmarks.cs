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
