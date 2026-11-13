using System;
using System.Buffers.Binary;
using System.Runtime.InteropServices;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// BufferConvert 全宽度二进制读取矩阵:每种类型覆盖 Read、ReadOrNull 成功、
/// ReadOrNull 截断失败;多字节类型额外覆盖大端序,并附 BCL/BinaryPrimitives 基线。
/// 廉价读取每次调用轮换 16 个缓冲区,避免常量折叠。
/// </summary>
[MemoryDiagnoser]
[GroupBenchmarksBy( BenchmarkLogicalGroupRule.ByCategory )]
[CategoriesColumn]
public class BinaryReadCoverageBenchmarks {

    #region bool

    [BenchmarkCategory( "read-bool" )]
    [Benchmark( Baseline = true, OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int Bcl_Bool_Binary() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += CoverageInputs.Buffers[i][0] != 0 ? 1 : 0;
        return sum;
    }

    [BenchmarkCategory( "read-bool" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int Read_Bool() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += BufferConvert.ReadBool( CoverageInputs.Buffers[i] ) ? 1 : 0;
        return sum;
    }

    [BenchmarkCategory( "read-bool" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int ReadOrNull_Bool() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += BufferConvert.ReadBoolOrNull( CoverageInputs.Buffers[i] ) == true ? 1 : 0;
        return sum;
    }

    [BenchmarkCategory( "read-bool" )]
    [Benchmark]
    public bool ReadOrNull_Bool_Truncated() {
        return BufferConvert.ReadBoolOrNull( CoverageInputs.EmptyBuffer ).HasValue;
    }

    #endregion

    #region byte

    [BenchmarkCategory( "read-byte" )]
    [Benchmark( Baseline = true, OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int Bcl_Byte_Binary() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += CoverageInputs.Buffers[i][0];
        return sum;
    }

    [BenchmarkCategory( "read-byte" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int Read_Byte() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += BufferConvert.ReadByte( CoverageInputs.Buffers[i] );
        return sum;
    }

    [BenchmarkCategory( "read-byte" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int ReadOrNull_Byte() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += BufferConvert.ReadByteOrNull( CoverageInputs.Buffers[i] ) ?? 0;
        return sum;
    }

    [BenchmarkCategory( "read-byte" )]
    [Benchmark]
    public bool ReadOrNull_Byte_Truncated() {
        return BufferConvert.ReadByteOrNull( CoverageInputs.EmptyBuffer ).HasValue;
    }

    #endregion

    #region sbyte

    [BenchmarkCategory( "read-sbyte" )]
    [Benchmark( Baseline = true, OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int Bcl_SByte_Binary() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += (sbyte)CoverageInputs.Buffers[i][0];
        return sum;
    }

    [BenchmarkCategory( "read-sbyte" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int Read_SByte() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += BufferConvert.ReadSByte( CoverageInputs.Buffers[i] );
        return sum;
    }

    [BenchmarkCategory( "read-sbyte" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int ReadOrNull_SByte() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += BufferConvert.ReadSByteOrNull( CoverageInputs.Buffers[i] ) ?? 0;
        return sum;
    }

    [BenchmarkCategory( "read-sbyte" )]
    [Benchmark]
    public bool ReadOrNull_SByte_Truncated() {
        return BufferConvert.ReadSByteOrNull( CoverageInputs.EmptyBuffer ).HasValue;
    }

    #endregion

    #region char

    [BenchmarkCategory( "read-char" )]
    [Benchmark( Baseline = true, OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int Bcl_Char_Binary() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += (char)BinaryPrimitives.ReadUInt16LittleEndian( CoverageInputs.Buffers[i] );
        return sum;
    }

    [BenchmarkCategory( "read-char" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int Read_Char() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += BufferConvert.ReadChar( CoverageInputs.Buffers[i] );
        return sum;
    }

    [BenchmarkCategory( "read-char" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int ReadOrNull_Char() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += BufferConvert.ReadCharOrNull( CoverageInputs.Buffers[i] ) ?? '\0';
        return sum;
    }

    [BenchmarkCategory( "read-char" )]
    [Benchmark]
    public bool ReadOrNull_Char_Truncated() {
        return BufferConvert.ReadCharOrNull( CoverageInputs.OneByteBuffer ).HasValue;
    }

    [BenchmarkCategory( "read-char" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int Read_Char_BigEndian() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += BufferConvert.ReadChar( CoverageInputs.Buffers[i], false );
        return sum;
    }

    #endregion

    #region short

    [BenchmarkCategory( "read-short" )]
    [Benchmark( Baseline = true, OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int Bcl_Short_Binary() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += BinaryPrimitives.ReadInt16LittleEndian( CoverageInputs.Buffers[i] );
        return sum;
    }

    [BenchmarkCategory( "read-short" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int Read_Short() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += BufferConvert.ReadInt16( CoverageInputs.Buffers[i] );
        return sum;
    }

    [BenchmarkCategory( "read-short" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int ReadOrNull_Short() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += BufferConvert.ReadInt16OrNull( CoverageInputs.Buffers[i] ) ?? 0;
        return sum;
    }

    [BenchmarkCategory( "read-short" )]
    [Benchmark]
    public bool ReadOrNull_Short_Truncated() {
        return BufferConvert.ReadInt16OrNull( CoverageInputs.OneByteBuffer ).HasValue;
    }

    [BenchmarkCategory( "read-short" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int Read_Short_BigEndian() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += BufferConvert.ReadInt16( CoverageInputs.Buffers[i], false );
        return sum;
    }

    #endregion

    #region ushort

    [BenchmarkCategory( "read-ushort" )]
    [Benchmark( Baseline = true, OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int Bcl_UShort_Binary() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += BinaryPrimitives.ReadUInt16LittleEndian( CoverageInputs.Buffers[i] );
        return sum;
    }

    [BenchmarkCategory( "read-ushort" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int Read_UShort() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += BufferConvert.ReadUInt16( CoverageInputs.Buffers[i] );
        return sum;
    }

    [BenchmarkCategory( "read-ushort" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int ReadOrNull_UShort() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += BufferConvert.ReadUInt16OrNull( CoverageInputs.Buffers[i] ) ?? 0;
        return sum;
    }

    [BenchmarkCategory( "read-ushort" )]
    [Benchmark]
    public bool ReadOrNull_UShort_Truncated() {
        return BufferConvert.ReadUInt16OrNull( CoverageInputs.OneByteBuffer ).HasValue;
    }

    [BenchmarkCategory( "read-ushort" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int Read_UShort_BigEndian() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += BufferConvert.ReadUInt16( CoverageInputs.Buffers[i], false );
        return sum;
    }

    #endregion

    #region int

    [BenchmarkCategory( "read-int" )]
    [Benchmark( Baseline = true, OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int Bcl_Int_Binary() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += BinaryPrimitives.ReadInt32LittleEndian( CoverageInputs.Buffers[i] );
        return sum;
    }

    [BenchmarkCategory( "read-int" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int Read_Int() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += BufferConvert.ReadInt32( CoverageInputs.Buffers[i] );
        return sum;
    }

    [BenchmarkCategory( "read-int" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int ReadOrNull_Int() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += BufferConvert.ReadInt32OrNull( CoverageInputs.Buffers[i] ) ?? 0;
        return sum;
    }

    [BenchmarkCategory( "read-int" )]
    [Benchmark]
    public bool ReadOrNull_Int_Truncated() {
        return BufferConvert.ReadInt32OrNull( CoverageInputs.ThreeByteBuffer ).HasValue;
    }

    [BenchmarkCategory( "read-int" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int Read_Int_BigEndian() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += BufferConvert.ReadInt32( CoverageInputs.Buffers[i], false );
        return sum;
    }

    #endregion

    #region uint

    [BenchmarkCategory( "read-uint" )]
    [Benchmark( Baseline = true, OperationsPerInvoke = CoverageInputs.SampleCount )]
    public uint Bcl_UInt_Binary() {
        uint sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += BinaryPrimitives.ReadUInt32LittleEndian( CoverageInputs.Buffers[i] );
        return sum;
    }

    [BenchmarkCategory( "read-uint" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public uint Read_UInt() {
        uint sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += BufferConvert.ReadUInt32( CoverageInputs.Buffers[i] );
        return sum;
    }

    [BenchmarkCategory( "read-uint" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public uint ReadOrNull_UInt() {
        uint sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += BufferConvert.ReadUInt32OrNull( CoverageInputs.Buffers[i] ) ?? 0;
        return sum;
    }

    [BenchmarkCategory( "read-uint" )]
    [Benchmark]
    public bool ReadOrNull_UInt_Truncated() {
        return BufferConvert.ReadUInt32OrNull( CoverageInputs.ThreeByteBuffer ).HasValue;
    }

    [BenchmarkCategory( "read-uint" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public uint Read_UInt_BigEndian() {
        uint sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += BufferConvert.ReadUInt32( CoverageInputs.Buffers[i], false );
        return sum;
    }

    #endregion

    #region long

    [BenchmarkCategory( "read-long" )]
    [Benchmark( Baseline = true, OperationsPerInvoke = CoverageInputs.SampleCount )]
    public long Bcl_Long_Binary() {
        long sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += BinaryPrimitives.ReadInt64LittleEndian( CoverageInputs.Buffers[i] );
        return sum;
    }

    [BenchmarkCategory( "read-long" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public long Read_Long() {
        long sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += BufferConvert.ReadInt64( CoverageInputs.Buffers[i] );
        return sum;
    }

    [BenchmarkCategory( "read-long" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public long ReadOrNull_Long() {
        long sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += BufferConvert.ReadInt64OrNull( CoverageInputs.Buffers[i] ) ?? 0;
        return sum;
    }

    [BenchmarkCategory( "read-long" )]
    [Benchmark]
    public bool ReadOrNull_Long_Truncated() {
        return BufferConvert.ReadInt64OrNull( CoverageInputs.SevenByteBuffer ).HasValue;
    }

    [BenchmarkCategory( "read-long" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public long Read_Long_BigEndian() {
        long sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += BufferConvert.ReadInt64( CoverageInputs.Buffers[i], false );
        return sum;
    }

    #endregion

    #region ulong

    [BenchmarkCategory( "read-ulong" )]
    [Benchmark( Baseline = true, OperationsPerInvoke = CoverageInputs.SampleCount )]
    public ulong Bcl_ULong_Binary() {
        ulong sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += BinaryPrimitives.ReadUInt64LittleEndian( CoverageInputs.Buffers[i] );
        return sum;
    }

    [BenchmarkCategory( "read-ulong" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public ulong Read_ULong() {
        ulong sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += BufferConvert.ReadUInt64( CoverageInputs.Buffers[i] );
        return sum;
    }

    [BenchmarkCategory( "read-ulong" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public ulong ReadOrNull_ULong() {
        ulong sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += BufferConvert.ReadUInt64OrNull( CoverageInputs.Buffers[i] ) ?? 0;
        return sum;
    }

    [BenchmarkCategory( "read-ulong" )]
    [Benchmark]
    public bool ReadOrNull_ULong_Truncated() {
        return BufferConvert.ReadUInt64OrNull( CoverageInputs.SevenByteBuffer ).HasValue;
    }

    [BenchmarkCategory( "read-ulong" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public ulong Read_ULong_BigEndian() {
        ulong sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += BufferConvert.ReadUInt64( CoverageInputs.Buffers[i], false );
        return sum;
    }

    #endregion

    #region float

    [BenchmarkCategory( "read-float" )]
    [Benchmark( Baseline = true, OperationsPerInvoke = CoverageInputs.SampleCount )]
    public float Bcl_Float_Binary() {
        float sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += BinaryPrimitives.ReadSingleLittleEndian( CoverageInputs.Buffers[i] );
        return sum;
    }

    [BenchmarkCategory( "read-float" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public float Read_Float() {
        float sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += BufferConvert.ReadSingle( CoverageInputs.Buffers[i] );
        return sum;
    }

    [BenchmarkCategory( "read-float" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public float ReadOrNull_Float() {
        float sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += BufferConvert.ReadSingleOrNull( CoverageInputs.Buffers[i] ) ?? 0f;
        return sum;
    }

    [BenchmarkCategory( "read-float" )]
    [Benchmark]
    public bool ReadOrNull_Float_Truncated() {
        return BufferConvert.ReadSingleOrNull( CoverageInputs.ThreeByteBuffer ).HasValue;
    }

    [BenchmarkCategory( "read-float" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public float Read_Float_BigEndian() {
        float sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += BufferConvert.ReadSingle( CoverageInputs.Buffers[i], false );
        return sum;
    }

    #endregion

    #region double

    [BenchmarkCategory( "read-double" )]
    [Benchmark( Baseline = true, OperationsPerInvoke = CoverageInputs.SampleCount )]
    public double Bcl_Double_Binary() {
        double sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += BinaryPrimitives.ReadDoubleLittleEndian( CoverageInputs.Buffers[i] );
        return sum;
    }

    [BenchmarkCategory( "read-double" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public double Read_Double() {
        double sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += BufferConvert.ReadDouble( CoverageInputs.Buffers[i] );
        return sum;
    }

    [BenchmarkCategory( "read-double" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public double ReadOrNull_Double() {
        double sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += BufferConvert.ReadDoubleOrNull( CoverageInputs.Buffers[i] ) ?? 0d;
        return sum;
    }

    [BenchmarkCategory( "read-double" )]
    [Benchmark]
    public bool ReadOrNull_Double_Truncated() {
        return BufferConvert.ReadDoubleOrNull( CoverageInputs.SevenByteBuffer ).HasValue;
    }

    [BenchmarkCategory( "read-double" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public double Read_Double_BigEndian() {
        double sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += BufferConvert.ReadDouble( CoverageInputs.Buffers[i], false );
        return sum;
    }

    #endregion

    #region decimal

    [BenchmarkCategory( "read-decimal" )]
    [Benchmark( Baseline = true, OperationsPerInvoke = CoverageInputs.SampleCount )]
    public decimal Bcl_Decimal_Binary() {
        decimal sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += MemoryMarshal.Read<decimal>( CoverageInputs.Buffers[i] );
        return sum;
    }

    [BenchmarkCategory( "read-decimal" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public decimal Read_Decimal() {
        decimal sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += BufferConvert.ReadDecimal( CoverageInputs.Buffers[i] );
        return sum;
    }

    [BenchmarkCategory( "read-decimal" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public decimal ReadOrNull_Decimal() {
        decimal sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += BufferConvert.ReadDecimalOrNull( CoverageInputs.Buffers[i] ) ?? 0m;
        return sum;
    }

    [BenchmarkCategory( "read-decimal" )]
    [Benchmark]
    public bool ReadOrNull_Decimal_Truncated() {
        return BufferConvert.ReadDecimalOrNull( CoverageInputs.FifteenByteBuffer ).HasValue;
    }

    [BenchmarkCategory( "read-decimal" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public decimal Read_Decimal_BigEndian() {
        decimal sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += BufferConvert.ReadDecimal( CoverageInputs.Buffers[i], false );
        return sum;
    }

    #endregion

    #region DateTime

    [BenchmarkCategory( "read-datetime" )]
    [Benchmark( Baseline = true, OperationsPerInvoke = CoverageInputs.SampleCount )]
    public long Bcl_DateTime_Binary() {
        long sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += new DateTime( BinaryPrimitives.ReadInt64LittleEndian( CoverageInputs.Buffers[i] ) ).Ticks;
        return sum;
    }

    [BenchmarkCategory( "read-datetime" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public long Read_DateTime() {
        long sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += BufferConvert.ReadDateTime( CoverageInputs.Buffers[i] ).Ticks;
        return sum;
    }

    [BenchmarkCategory( "read-datetime" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public long ReadOrNull_DateTime() {
        long sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += BufferConvert.ReadDateTimeOrNull( CoverageInputs.Buffers[i] )?.Ticks ?? 0;
        return sum;
    }

    [BenchmarkCategory( "read-datetime" )]
    [Benchmark]
    public bool ReadOrNull_DateTime_Truncated() {
        return BufferConvert.ReadDateTimeOrNull( CoverageInputs.SevenByteBuffer ).HasValue;
    }

    [BenchmarkCategory( "read-datetime" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public long Read_DateTime_BigEndian() {
        long sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += BufferConvert.ReadDateTime( CoverageInputs.Buffers[i], false ).Ticks;
        return sum;
    }

    #endregion

    #region TimeSpan

    [BenchmarkCategory( "read-timespan" )]
    [Benchmark( Baseline = true, OperationsPerInvoke = CoverageInputs.SampleCount )]
    public long Bcl_TimeSpan_Binary() {
        long sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += new TimeSpan( BinaryPrimitives.ReadInt64LittleEndian( CoverageInputs.Buffers[i] ) ).Ticks;
        return sum;
    }

    [BenchmarkCategory( "read-timespan" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public long Read_TimeSpan() {
        long sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += BufferConvert.ReadTimeSpan( CoverageInputs.Buffers[i] ).Ticks;
        return sum;
    }

    [BenchmarkCategory( "read-timespan" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public long ReadOrNull_TimeSpan() {
        long sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += BufferConvert.ReadTimeSpanOrNull( CoverageInputs.Buffers[i] )?.Ticks ?? 0;
        return sum;
    }

    [BenchmarkCategory( "read-timespan" )]
    [Benchmark]
    public bool ReadOrNull_TimeSpan_Truncated() {
        return BufferConvert.ReadTimeSpanOrNull( CoverageInputs.SevenByteBuffer ).HasValue;
    }

    [BenchmarkCategory( "read-timespan" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public long Read_TimeSpan_BigEndian() {
        long sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += BufferConvert.ReadTimeSpan( CoverageInputs.Buffers[i], false ).Ticks;
        return sum;
    }

    #endregion

    #region Guid

    [BenchmarkCategory( "read-guid" )]
    [Benchmark( Baseline = true, OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int Bcl_Guid_Binary() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += new Guid( CoverageInputs.Buffers[i] ).GetHashCode();
        return sum;
    }

    [BenchmarkCategory( "read-guid" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int Read_Guid() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += BufferConvert.ReadGuid( CoverageInputs.Buffers[i] ).GetHashCode();
        return sum;
    }

    [BenchmarkCategory( "read-guid" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int ReadOrNull_Guid() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += BufferConvert.ReadGuidOrNull( CoverageInputs.Buffers[i] )?.GetHashCode() ?? 0;
        return sum;
    }

    [BenchmarkCategory( "read-guid" )]
    [Benchmark]
    public bool ReadOrNull_Guid_Truncated() {
        return BufferConvert.ReadGuidOrNull( CoverageInputs.FifteenByteBuffer ).HasValue;
    }

    [BenchmarkCategory( "read-guid" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int Read_Guid_BigEndian() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += BufferConvert.ReadGuid( CoverageInputs.Buffers[i], false ).GetHashCode();
        return sum;
    }

    #endregion
}
