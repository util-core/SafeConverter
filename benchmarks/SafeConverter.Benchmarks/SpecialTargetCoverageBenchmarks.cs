using System;
using System.Text;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// string / byte[] / object 特殊目标与 BufferConvert 字符串、十六进制、Base64 API。
/// 这些入口不参与普通数值矩阵,但对零分配主张同样关键。
/// </summary>
[MemoryDiagnoser]
[GroupBenchmarksBy( BenchmarkLogicalGroupRule.ByCategory )]
[CategoriesColumn]
public class SpecialTargetCoverageBenchmarks {

    #region string target

    [BenchmarkCategory( "special-string" )]
    [Benchmark]
    public string To_String_Span() {
        return SafeConvert.To<string>( CoverageInputs.StringText.AsSpan() );
    }

    [BenchmarkCategory( "special-string" )]
    [Benchmark]
    public string To_String_Object() {
        return SafeConvert.To<string>( CoverageInputs.BoxedStringText );
    }

    #endregion

    #region byte[] target

    [BenchmarkCategory( "special-bytes" )]
    [Benchmark( Baseline = true )]
    public byte[] Bcl_Utf8_GetBytes() {
        return Encoding.UTF8.GetBytes( CoverageInputs.StringText );
    }

    [BenchmarkCategory( "special-bytes" )]
    [Benchmark]
    public byte[] To_Bytes_String() {
        return SafeConvert.To<byte[]>( CoverageInputs.StringText );
    }

    [BenchmarkCategory( "special-bytes" )]
    [Benchmark]
    public byte[] To_Bytes_Span() {
        return SafeConvert.To<byte[]>( CoverageInputs.StringText.AsSpan() );
    }

    [BenchmarkCategory( "special-bytes" )]
    [Benchmark]
    public byte[] To_Bytes_Object() {
        return SafeConvert.To<byte[]>( CoverageInputs.BoxedStringText );
    }

    [BenchmarkCategory( "special-bytes" )]
    [Benchmark]
    public byte[] BufferConvert_ToBytes_String() {
        return BufferConvert.ToBytes( CoverageInputs.StringText );
    }

    [BenchmarkCategory( "special-bytes" )]
    [Benchmark]
    public bool TryWriteByteArray() {
        return BufferConvert.TryWriteByteArray( CoverageInputs.Utf8StringText, CoverageInputs.WriteBuffer );
    }

    #endregion

    #region object target

    [BenchmarkCategory( "special-object" )]
    [Benchmark]
    public object To_Object_String() {
        return SafeConvert.To<object>( CoverageInputs.StringText );
    }

    [BenchmarkCategory( "special-object" )]
    [Benchmark]
    public object To_Object_Span() {
        return SafeConvert.To<object>( CoverageInputs.StringText.AsSpan() );
    }

    [BenchmarkCategory( "special-object" )]
    [Benchmark]
    public object To_Object_Bytes() {
        return SafeConvert.To<object>( CoverageInputs.Utf8StringText );
    }

    #endregion

    #region buffer string

    [BenchmarkCategory( "special-buffer-string" )]
    [Benchmark( Baseline = true )]
    public string Bcl_Utf8_GetString() {
        return Encoding.UTF8.GetString( CoverageInputs.BinaryString );
    }

    [BenchmarkCategory( "special-buffer-string" )]
    [Benchmark]
    public string BufferConvert_ReadString() {
        return BufferConvert.ReadString( CoverageInputs.BinaryString.AsSpan() );
    }

    [BenchmarkCategory( "special-buffer-string" )]
    [Benchmark]
    public string BufferConvert_ReadString_Slice() {
        return BufferConvert.ReadString( CoverageInputs.BinaryString, 0, 5 );
    }

    [BenchmarkCategory( "special-buffer-string" )]
    [Benchmark]
    public bool BufferConvert_TryWriteString() {
        return BufferConvert.TryWriteString( CoverageInputs.StringText, CoverageInputs.WriteBuffer );
    }

    #endregion

    #region base64

    [BenchmarkCategory( "special-base64" )]
    [Benchmark( Baseline = true )]
    public string Bcl_Base64() {
        return Convert.ToBase64String( Encoding.UTF8.GetBytes( CoverageInputs.Base64Text ) );
    }

    [BenchmarkCategory( "special-base64" )]
    [Benchmark]
    public string SafeConvert_ToBase64() {
        return SafeConvert.ToBase64( CoverageInputs.Base64Text );
    }

    #endregion

    #region hex

    [BenchmarkCategory( "special-hex" )]
    [Benchmark]
    public byte[] BufferConvert_ToBytesFromHex() {
        return BufferConvert.ToBytesFromHex( CoverageInputs.HexText );
    }

    [BenchmarkCategory( "special-hex" )]
    [Benchmark]
    public bool BufferConvert_TryToBytesFromHex() {
        return BufferConvert.TryToBytesFromHex( CoverageInputs.HexText, out _ );
    }

    [BenchmarkCategory( "special-hex" )]
    [Benchmark]
    public byte[] BufferConvert_ToBytesAuto() {
        return BufferConvert.ToBytesAuto( CoverageInputs.HexText );
    }

    #endregion
}
