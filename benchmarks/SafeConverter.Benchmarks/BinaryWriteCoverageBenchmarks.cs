using System;
using System.Buffers.Binary;
using System.Runtime.InteropServices;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// BufferConvert 全宽度二进制写入矩阵:每种类型覆盖 TryWrite 成功/缓冲区不足、
/// 分配型 ToBytes 与泛型 TryWrite 分发,并附 BinaryPrimitives/直接写入基线。
/// </summary>
[MemoryDiagnoser]
[GroupBenchmarksBy( BenchmarkLogicalGroupRule.ByCategory )]
[CategoriesColumn]
public class BinaryWriteCoverageBenchmarks {

    #region bool

    [BenchmarkCategory( "write-bool" )]
    [Benchmark( Baseline = true )]
    public bool Bcl_Bool_Write() {
        CoverageInputs.WriteBuffer[0] = CoverageInputs.BoolValue ? (byte)1 : (byte)0;
        return true;
    }

    [BenchmarkCategory( "write-bool" )]
    [Benchmark]
    public bool TryWrite_Bool() {
        return BufferConvert.TryWriteBool( CoverageInputs.BoolValue, CoverageInputs.WriteBuffer );
    }

    [BenchmarkCategory( "write-bool" )]
    [Benchmark]
    public bool TryWrite_Bool_Insufficient() {
        return BufferConvert.TryWriteBool( CoverageInputs.BoolValue, CoverageInputs.EmptyBuffer );
    }

    [BenchmarkCategory( "write-bool" )]
    [Benchmark]
    public byte[] ToBytes_Bool() {
        return BufferConvert.ToBytes( CoverageInputs.BoolValue );
    }

    [BenchmarkCategory( "write-bool" )]
    [Benchmark]
    public bool Generic_TryWrite_Bool() {
        return BufferConvert.TryWrite( CoverageInputs.BoolValue, CoverageInputs.WriteBuffer );
    }

    #endregion

    #region byte

    [BenchmarkCategory( "write-byte" )]
    [Benchmark( Baseline = true )]
    public bool Bcl_Byte_Write() {
        CoverageInputs.WriteBuffer[0] = CoverageInputs.ByteValue;
        return true;
    }

    [BenchmarkCategory( "write-byte" )]
    [Benchmark]
    public bool TryWrite_Byte() {
        return BufferConvert.TryWriteByte( CoverageInputs.ByteValue, CoverageInputs.WriteBuffer );
    }

    [BenchmarkCategory( "write-byte" )]
    [Benchmark]
    public bool TryWrite_Byte_Insufficient() {
        return BufferConvert.TryWriteByte( CoverageInputs.ByteValue, CoverageInputs.EmptyBuffer );
    }

    [BenchmarkCategory( "write-byte" )]
    [Benchmark]
    public byte[] ToBytes_Byte() {
        return BufferConvert.ToBytes( CoverageInputs.ByteValue );
    }

    [BenchmarkCategory( "write-byte" )]
    [Benchmark]
    public bool Generic_TryWrite_Byte() {
        return BufferConvert.TryWrite( CoverageInputs.ByteValue, CoverageInputs.WriteBuffer );
    }

    #endregion

    #region sbyte

    [BenchmarkCategory( "write-sbyte" )]
    [Benchmark( Baseline = true )]
    public bool Bcl_SByte_Write() {
        CoverageInputs.WriteBuffer[0] = unchecked( (byte)CoverageInputs.SByteValue );
        return true;
    }

    [BenchmarkCategory( "write-sbyte" )]
    [Benchmark]
    public bool TryWrite_SByte() {
        return BufferConvert.TryWriteSByte( CoverageInputs.SByteValue, CoverageInputs.WriteBuffer );
    }

    [BenchmarkCategory( "write-sbyte" )]
    [Benchmark]
    public bool TryWrite_SByte_Insufficient() {
        return BufferConvert.TryWriteSByte( CoverageInputs.SByteValue, CoverageInputs.EmptyBuffer );
    }

    [BenchmarkCategory( "write-sbyte" )]
    [Benchmark]
    public byte[] ToBytes_SByte() {
        return BufferConvert.ToBytes( CoverageInputs.SByteValue );
    }

    [BenchmarkCategory( "write-sbyte" )]
    [Benchmark]
    public bool Generic_TryWrite_SByte() {
        return BufferConvert.TryWrite( CoverageInputs.SByteValue, CoverageInputs.WriteBuffer );
    }

    #endregion

    #region char

    [BenchmarkCategory( "write-char" )]
    [Benchmark( Baseline = true )]
    public bool Bcl_Char_Write() {
        BinaryPrimitives.WriteUInt16LittleEndian( CoverageInputs.WriteBuffer, CoverageInputs.CharValue );
        return true;
    }

    [BenchmarkCategory( "write-char" )]
    [Benchmark]
    public bool TryWrite_Char() {
        return BufferConvert.TryWriteChar( CoverageInputs.CharValue, CoverageInputs.WriteBuffer );
    }

    [BenchmarkCategory( "write-char" )]
    [Benchmark]
    public bool TryWrite_Char_Insufficient() {
        return BufferConvert.TryWriteChar( CoverageInputs.CharValue, CoverageInputs.TinyWriteBuffer );
    }

    [BenchmarkCategory( "write-char" )]
    [Benchmark]
    public byte[] ToBytes_Char() {
        return BufferConvert.ToBytes( CoverageInputs.CharValue );
    }

    [BenchmarkCategory( "write-char" )]
    [Benchmark]
    public bool Generic_TryWrite_Char() {
        return BufferConvert.TryWrite( CoverageInputs.CharValue, CoverageInputs.WriteBuffer );
    }

    #endregion

    #region short

    [BenchmarkCategory( "write-short" )]
    [Benchmark( Baseline = true )]
    public bool Bcl_Short_Write() {
        BinaryPrimitives.WriteInt16LittleEndian( CoverageInputs.WriteBuffer, CoverageInputs.ShortValue );
        return true;
    }

    [BenchmarkCategory( "write-short" )]
    [Benchmark]
    public bool TryWrite_Short() {
        return BufferConvert.TryWriteInt16( CoverageInputs.ShortValue, CoverageInputs.WriteBuffer );
    }

    [BenchmarkCategory( "write-short" )]
    [Benchmark]
    public bool TryWrite_Short_Insufficient() {
        return BufferConvert.TryWriteInt16( CoverageInputs.ShortValue, CoverageInputs.TinyWriteBuffer );
    }

    [BenchmarkCategory( "write-short" )]
    [Benchmark]
    public byte[] ToBytes_Short() {
        return BufferConvert.ToBytes( CoverageInputs.ShortValue );
    }

    [BenchmarkCategory( "write-short" )]
    [Benchmark]
    public bool Generic_TryWrite_Short() {
        return BufferConvert.TryWrite( CoverageInputs.ShortValue, CoverageInputs.WriteBuffer );
    }

    #endregion

    #region ushort

    [BenchmarkCategory( "write-ushort" )]
    [Benchmark( Baseline = true )]
    public bool Bcl_UShort_Write() {
        BinaryPrimitives.WriteUInt16LittleEndian( CoverageInputs.WriteBuffer, CoverageInputs.UShortValue );
        return true;
    }

    [BenchmarkCategory( "write-ushort" )]
    [Benchmark]
    public bool TryWrite_UShort() {
        return BufferConvert.TryWriteUInt16( CoverageInputs.UShortValue, CoverageInputs.WriteBuffer );
    }

    [BenchmarkCategory( "write-ushort" )]
    [Benchmark]
    public bool TryWrite_UShort_Insufficient() {
        return BufferConvert.TryWriteUInt16( CoverageInputs.UShortValue, CoverageInputs.TinyWriteBuffer );
    }

    [BenchmarkCategory( "write-ushort" )]
    [Benchmark]
    public byte[] ToBytes_UShort() {
        return BufferConvert.ToBytes( CoverageInputs.UShortValue );
    }

    [BenchmarkCategory( "write-ushort" )]
    [Benchmark]
    public bool Generic_TryWrite_UShort() {
        return BufferConvert.TryWrite( CoverageInputs.UShortValue, CoverageInputs.WriteBuffer );
    }

    #endregion

    #region int

    [BenchmarkCategory( "write-int" )]
    [Benchmark( Baseline = true )]
    public bool Bcl_Int_Write() {
        BinaryPrimitives.WriteInt32LittleEndian( CoverageInputs.WriteBuffer, 123456789 );
        return true;
    }

    [BenchmarkCategory( "write-int" )]
    [Benchmark]
    public bool TryWrite_Int() {
        return BufferConvert.TryWriteInt32( 123456789, CoverageInputs.WriteBuffer );
    }

    [BenchmarkCategory( "write-int" )]
    [Benchmark]
    public bool TryWrite_Int_Insufficient() {
        return BufferConvert.TryWriteInt32( 123456789, CoverageInputs.TinyWriteBuffer );
    }

    [BenchmarkCategory( "write-int" )]
    [Benchmark]
    public byte[] ToBytes_Int() {
        return BufferConvert.ToBytes( 123456789 );
    }

    [BenchmarkCategory( "write-int" )]
    [Benchmark]
    public bool Generic_TryWrite_Int() {
        return BufferConvert.TryWrite( 123456789, CoverageInputs.WriteBuffer );
    }

    #endregion

    #region uint

    [BenchmarkCategory( "write-uint" )]
    [Benchmark( Baseline = true )]
    public bool Bcl_UInt_Write() {
        BinaryPrimitives.WriteUInt32LittleEndian( CoverageInputs.WriteBuffer, CoverageInputs.UIntValue );
        return true;
    }

    [BenchmarkCategory( "write-uint" )]
    [Benchmark]
    public bool TryWrite_UInt() {
        return BufferConvert.TryWriteUInt32( CoverageInputs.UIntValue, CoverageInputs.WriteBuffer );
    }

    [BenchmarkCategory( "write-uint" )]
    [Benchmark]
    public bool TryWrite_UInt_Insufficient() {
        return BufferConvert.TryWriteUInt32( CoverageInputs.UIntValue, CoverageInputs.TinyWriteBuffer );
    }

    [BenchmarkCategory( "write-uint" )]
    [Benchmark]
    public byte[] ToBytes_UInt() {
        return BufferConvert.ToBytes( CoverageInputs.UIntValue );
    }

    [BenchmarkCategory( "write-uint" )]
    [Benchmark]
    public bool Generic_TryWrite_UInt() {
        return BufferConvert.TryWrite( CoverageInputs.UIntValue, CoverageInputs.WriteBuffer );
    }

    #endregion

    #region long

    [BenchmarkCategory( "write-long" )]
    [Benchmark( Baseline = true )]
    public bool Bcl_Long_Write() {
        BinaryPrimitives.WriteInt64LittleEndian( CoverageInputs.WriteBuffer, 1234567890123L );
        return true;
    }

    [BenchmarkCategory( "write-long" )]
    [Benchmark]
    public bool TryWrite_Long() {
        return BufferConvert.TryWriteInt64( 1234567890123L, CoverageInputs.WriteBuffer );
    }

    [BenchmarkCategory( "write-long" )]
    [Benchmark]
    public bool TryWrite_Long_Insufficient() {
        return BufferConvert.TryWriteInt64( 1234567890123L, CoverageInputs.TinyWriteBuffer );
    }

    [BenchmarkCategory( "write-long" )]
    [Benchmark]
    public byte[] ToBytes_Long() {
        return BufferConvert.ToBytes( 1234567890123L );
    }

    [BenchmarkCategory( "write-long" )]
    [Benchmark]
    public bool Generic_TryWrite_Long() {
        return BufferConvert.TryWrite( 1234567890123L, CoverageInputs.WriteBuffer );
    }

    #endregion

    #region ulong

    [BenchmarkCategory( "write-ulong" )]
    [Benchmark( Baseline = true )]
    public bool Bcl_ULong_Write() {
        BinaryPrimitives.WriteUInt64LittleEndian( CoverageInputs.WriteBuffer, CoverageInputs.ULongValue );
        return true;
    }

    [BenchmarkCategory( "write-ulong" )]
    [Benchmark]
    public bool TryWrite_ULong() {
        return BufferConvert.TryWriteUInt64( CoverageInputs.ULongValue, CoverageInputs.WriteBuffer );
    }

    [BenchmarkCategory( "write-ulong" )]
    [Benchmark]
    public bool TryWrite_ULong_Insufficient() {
        return BufferConvert.TryWriteUInt64( CoverageInputs.ULongValue, CoverageInputs.TinyWriteBuffer );
    }

    [BenchmarkCategory( "write-ulong" )]
    [Benchmark]
    public byte[] ToBytes_ULong() {
        return BufferConvert.ToBytes( CoverageInputs.ULongValue );
    }

    [BenchmarkCategory( "write-ulong" )]
    [Benchmark]
    public bool Generic_TryWrite_ULong() {
        return BufferConvert.TryWrite( CoverageInputs.ULongValue, CoverageInputs.WriteBuffer );
    }

    #endregion

    #region float

    [BenchmarkCategory( "write-float" )]
    [Benchmark( Baseline = true )]
    public bool Bcl_Float_Write() {
        BinaryPrimitives.WriteSingleLittleEndian( CoverageInputs.WriteBuffer, CoverageInputs.FloatValue );
        return true;
    }

    [BenchmarkCategory( "write-float" )]
    [Benchmark]
    public bool TryWrite_Float() {
        return BufferConvert.TryWriteSingle( CoverageInputs.FloatValue, CoverageInputs.WriteBuffer );
    }

    [BenchmarkCategory( "write-float" )]
    [Benchmark]
    public bool TryWrite_Float_Insufficient() {
        return BufferConvert.TryWriteSingle( CoverageInputs.FloatValue, CoverageInputs.TinyWriteBuffer );
    }

    [BenchmarkCategory( "write-float" )]
    [Benchmark]
    public byte[] ToBytes_Float() {
        return BufferConvert.ToBytes( CoverageInputs.FloatValue );
    }

    [BenchmarkCategory( "write-float" )]
    [Benchmark]
    public bool Generic_TryWrite_Float() {
        return BufferConvert.TryWrite( CoverageInputs.FloatValue, CoverageInputs.WriteBuffer );
    }

    #endregion

    #region double

    [BenchmarkCategory( "write-double" )]
    [Benchmark( Baseline = true )]
    public bool Bcl_Double_Write() {
        BinaryPrimitives.WriteDoubleLittleEndian( CoverageInputs.WriteBuffer, CoverageInputs.DoubleValue );
        return true;
    }

    [BenchmarkCategory( "write-double" )]
    [Benchmark]
    public bool TryWrite_Double() {
        return BufferConvert.TryWriteDouble( CoverageInputs.DoubleValue, CoverageInputs.WriteBuffer );
    }

    [BenchmarkCategory( "write-double" )]
    [Benchmark]
    public bool TryWrite_Double_Insufficient() {
        return BufferConvert.TryWriteDouble( CoverageInputs.DoubleValue, CoverageInputs.TinyWriteBuffer );
    }

    [BenchmarkCategory( "write-double" )]
    [Benchmark]
    public byte[] ToBytes_Double() {
        return BufferConvert.ToBytes( CoverageInputs.DoubleValue );
    }

    [BenchmarkCategory( "write-double" )]
    [Benchmark]
    public bool Generic_TryWrite_Double() {
        return BufferConvert.TryWrite( CoverageInputs.DoubleValue, CoverageInputs.WriteBuffer );
    }

    #endregion

    #region decimal

    [BenchmarkCategory( "write-decimal" )]
    [Benchmark( Baseline = true )]
    public bool Bcl_Decimal_Write() {
        MemoryMarshal.Write( CoverageInputs.WriteBuffer, in CoverageInputs.DecimalValue );
        return true;
    }

    [BenchmarkCategory( "write-decimal" )]
    [Benchmark]
    public bool TryWrite_Decimal() {
        return BufferConvert.TryWriteDecimal( CoverageInputs.DecimalValue, CoverageInputs.WriteBuffer );
    }

    [BenchmarkCategory( "write-decimal" )]
    [Benchmark]
    public bool TryWrite_Decimal_Insufficient() {
        return BufferConvert.TryWriteDecimal( CoverageInputs.DecimalValue, CoverageInputs.TinyWriteBuffer );
    }

    [BenchmarkCategory( "write-decimal" )]
    [Benchmark]
    public byte[] ToBytes_Decimal() {
        return BufferConvert.ToBytes( CoverageInputs.DecimalValue );
    }

    [BenchmarkCategory( "write-decimal" )]
    [Benchmark]
    public bool Generic_TryWrite_Decimal() {
        return BufferConvert.TryWrite( CoverageInputs.DecimalValue, CoverageInputs.WriteBuffer );
    }

    #endregion

    #region DateTime

    [BenchmarkCategory( "write-datetime" )]
    [Benchmark( Baseline = true )]
    public bool Bcl_DateTime_Write() {
        BinaryPrimitives.WriteInt64LittleEndian( CoverageInputs.WriteBuffer, CoverageInputs.DateTimeValue.Ticks );
        return true;
    }

    [BenchmarkCategory( "write-datetime" )]
    [Benchmark]
    public bool TryWrite_DateTime() {
        return BufferConvert.TryWriteDateTime( CoverageInputs.DateTimeValue, CoverageInputs.WriteBuffer );
    }

    [BenchmarkCategory( "write-datetime" )]
    [Benchmark]
    public bool TryWrite_DateTime_Insufficient() {
        return BufferConvert.TryWriteDateTime( CoverageInputs.DateTimeValue, CoverageInputs.TinyWriteBuffer );
    }

    [BenchmarkCategory( "write-datetime" )]
    [Benchmark]
    public byte[] ToBytes_DateTime() {
        return BufferConvert.ToBytes( CoverageInputs.DateTimeValue );
    }

    [BenchmarkCategory( "write-datetime" )]
    [Benchmark]
    public bool Generic_TryWrite_DateTime() {
        return BufferConvert.TryWrite( CoverageInputs.DateTimeValue, CoverageInputs.WriteBuffer );
    }

    #endregion

    #region TimeSpan

    [BenchmarkCategory( "write-timespan" )]
    [Benchmark( Baseline = true )]
    public bool Bcl_TimeSpan_Write() {
        BinaryPrimitives.WriteInt64LittleEndian( CoverageInputs.WriteBuffer, CoverageInputs.TimeSpanValue.Ticks );
        return true;
    }

    [BenchmarkCategory( "write-timespan" )]
    [Benchmark]
    public bool TryWrite_TimeSpan() {
        return BufferConvert.TryWriteTimeSpan( CoverageInputs.TimeSpanValue, CoverageInputs.WriteBuffer );
    }

    [BenchmarkCategory( "write-timespan" )]
    [Benchmark]
    public bool TryWrite_TimeSpan_Insufficient() {
        return BufferConvert.TryWriteTimeSpan( CoverageInputs.TimeSpanValue, CoverageInputs.TinyWriteBuffer );
    }

    [BenchmarkCategory( "write-timespan" )]
    [Benchmark]
    public byte[] ToBytes_TimeSpan() {
        return BufferConvert.ToBytes( CoverageInputs.TimeSpanValue );
    }

    [BenchmarkCategory( "write-timespan" )]
    [Benchmark]
    public bool Generic_TryWrite_TimeSpan() {
        return BufferConvert.TryWrite( CoverageInputs.TimeSpanValue, CoverageInputs.WriteBuffer );
    }

    #endregion

    #region Guid

    [BenchmarkCategory( "write-guid" )]
    [Benchmark( Baseline = true )]
    public bool Bcl_Guid_Write() {
        CoverageInputs.GuidValue.TryWriteBytes( CoverageInputs.WriteBuffer );
        return true;
    }

    [BenchmarkCategory( "write-guid" )]
    [Benchmark]
    public bool TryWrite_Guid() {
        return BufferConvert.TryWriteGuid( CoverageInputs.GuidValue, CoverageInputs.WriteBuffer );
    }

    [BenchmarkCategory( "write-guid" )]
    [Benchmark]
    public bool TryWrite_Guid_Insufficient() {
        return BufferConvert.TryWriteGuid( CoverageInputs.GuidValue, CoverageInputs.TinyWriteBuffer );
    }

    [BenchmarkCategory( "write-guid" )]
    [Benchmark]
    public byte[] ToBytes_Guid() {
        return BufferConvert.ToBytes( CoverageInputs.GuidValue );
    }

    [BenchmarkCategory( "write-guid" )]
    [Benchmark]
    public bool Generic_TryWrite_Guid() {
        return BufferConvert.TryWrite( CoverageInputs.GuidValue, CoverageInputs.WriteBuffer );
    }

    #endregion
}
