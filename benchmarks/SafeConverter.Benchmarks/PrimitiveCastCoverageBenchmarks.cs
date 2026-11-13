using System;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// 原语跨类型转换矩阵:每个数值源类型覆盖同型直返、宽化(long/double/decimal)
/// 与窄化(byte),用于守护 SafeConvert.To&lt;T&gt;(primitive) 的类型链成本。
/// 每次调用轮换 16 个递增值,避免常量折叠。
/// </summary>
[MemoryDiagnoser]
[GroupBenchmarksBy( BenchmarkLogicalGroupRule.ByCategory )]
[CategoriesColumn]
public class PrimitiveCastCoverageBenchmarks {

    #region byte

    [BenchmarkCategory( "cast-byte" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int Same_Byte() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<byte>( (byte)( CoverageInputs.CastByte + i ) );
        return sum;
    }

    [BenchmarkCategory( "cast-byte" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public long ToLong_FromByte() {
        long sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<long>( (byte)( CoverageInputs.CastByte + i ) );
        return sum;
    }

    [BenchmarkCategory( "cast-byte" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public double ToDouble_FromByte() {
        double sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<double>( (byte)( CoverageInputs.CastByte + i ) );
        return sum;
    }

    [BenchmarkCategory( "cast-byte" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public decimal ToDecimal_FromByte() {
        decimal sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<decimal>( (byte)( CoverageInputs.CastByte + i ) );
        return sum;
    }

    [BenchmarkCategory( "cast-byte" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int ToByte_FromByte() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<byte>( (byte)( CoverageInputs.CastByte + i ) );
        return sum;
    }

    #endregion

    #region sbyte

    [BenchmarkCategory( "cast-sbyte" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int Same_SByte() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<sbyte>( (sbyte)( CoverageInputs.CastSByte + i ) );
        return sum;
    }

    [BenchmarkCategory( "cast-sbyte" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public long ToLong_FromSByte() {
        long sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<long>( (sbyte)( CoverageInputs.CastSByte + i ) );
        return sum;
    }

    [BenchmarkCategory( "cast-sbyte" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public double ToDouble_FromSByte() {
        double sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<double>( (sbyte)( CoverageInputs.CastSByte + i ) );
        return sum;
    }

    [BenchmarkCategory( "cast-sbyte" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public decimal ToDecimal_FromSByte() {
        decimal sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<decimal>( (sbyte)( CoverageInputs.CastSByte + i ) );
        return sum;
    }

    [BenchmarkCategory( "cast-sbyte" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int ToByte_FromSByte() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<byte>( (sbyte)( CoverageInputs.CastSByte + i ) );
        return sum;
    }

    #endregion

    #region short

    [BenchmarkCategory( "cast-short" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int Same_Short() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<short>( (short)( CoverageInputs.CastShort + i ) );
        return sum;
    }

    [BenchmarkCategory( "cast-short" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public long ToLong_FromShort() {
        long sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<long>( (short)( CoverageInputs.CastShort + i ) );
        return sum;
    }

    [BenchmarkCategory( "cast-short" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public double ToDouble_FromShort() {
        double sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<double>( (short)( CoverageInputs.CastShort + i ) );
        return sum;
    }

    [BenchmarkCategory( "cast-short" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public decimal ToDecimal_FromShort() {
        decimal sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<decimal>( (short)( CoverageInputs.CastShort + i ) );
        return sum;
    }

    [BenchmarkCategory( "cast-short" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int ToByte_FromShort() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<byte>( (short)( CoverageInputs.CastShort + i ) );
        return sum;
    }

    #endregion

    #region ushort

    [BenchmarkCategory( "cast-ushort" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int Same_UShort() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<ushort>( (ushort)( CoverageInputs.CastUShort + i ) );
        return sum;
    }

    [BenchmarkCategory( "cast-ushort" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public long ToLong_FromUShort() {
        long sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<long>( (ushort)( CoverageInputs.CastUShort + i ) );
        return sum;
    }

    [BenchmarkCategory( "cast-ushort" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public double ToDouble_FromUShort() {
        double sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<double>( (ushort)( CoverageInputs.CastUShort + i ) );
        return sum;
    }

    [BenchmarkCategory( "cast-ushort" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public decimal ToDecimal_FromUShort() {
        decimal sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<decimal>( (ushort)( CoverageInputs.CastUShort + i ) );
        return sum;
    }

    [BenchmarkCategory( "cast-ushort" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int ToByte_FromUShort() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<byte>( (ushort)( CoverageInputs.CastUShort + i ) );
        return sum;
    }

    #endregion

    #region int

    [BenchmarkCategory( "cast-int" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int Same_Int() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<int>( CoverageInputs.CastInt + i );
        return sum;
    }

    [BenchmarkCategory( "cast-int" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public long ToLong_FromInt() {
        long sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<long>( CoverageInputs.CastInt + i );
        return sum;
    }

    [BenchmarkCategory( "cast-int" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public double ToDouble_FromInt() {
        double sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<double>( CoverageInputs.CastInt + i );
        return sum;
    }

    [BenchmarkCategory( "cast-int" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public decimal ToDecimal_FromInt() {
        decimal sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<decimal>( CoverageInputs.CastInt + i );
        return sum;
    }

    [BenchmarkCategory( "cast-int" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int ToByte_FromInt() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<byte>( CoverageInputs.CastInt + i );
        return sum;
    }

    #endregion

    #region uint

    [BenchmarkCategory( "cast-uint" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public uint Same_UInt() {
        uint sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<uint>( CoverageInputs.CastUInt + (uint)i );
        return sum;
    }

    [BenchmarkCategory( "cast-uint" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public long ToLong_FromUInt() {
        long sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<long>( CoverageInputs.CastUInt + (uint)i );
        return sum;
    }

    [BenchmarkCategory( "cast-uint" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public double ToDouble_FromUInt() {
        double sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<double>( CoverageInputs.CastUInt + (uint)i );
        return sum;
    }

    [BenchmarkCategory( "cast-uint" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public decimal ToDecimal_FromUInt() {
        decimal sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<decimal>( CoverageInputs.CastUInt + (uint)i );
        return sum;
    }

    [BenchmarkCategory( "cast-uint" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int ToByte_FromUInt() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<byte>( CoverageInputs.CastUInt + (uint)i );
        return sum;
    }

    #endregion

    #region long

    [BenchmarkCategory( "cast-long" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public long Same_Long() {
        long sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<long>( CoverageInputs.CastLong + i );
        return sum;
    }

    [BenchmarkCategory( "cast-long" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public long ToLong_FromLong() {
        long sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<long>( CoverageInputs.CastLong + i );
        return sum;
    }

    [BenchmarkCategory( "cast-long" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public double ToDouble_FromLong() {
        double sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<double>( CoverageInputs.CastLong + i );
        return sum;
    }

    [BenchmarkCategory( "cast-long" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public decimal ToDecimal_FromLong() {
        decimal sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<decimal>( CoverageInputs.CastLong + i );
        return sum;
    }

    [BenchmarkCategory( "cast-long" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int ToByte_FromLong() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<byte>( CoverageInputs.CastLong + i );
        return sum;
    }

    #endregion

    #region ulong

    [BenchmarkCategory( "cast-ulong" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public ulong Same_ULong() {
        ulong sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<ulong>( CoverageInputs.CastULong + (ulong)i );
        return sum;
    }

    [BenchmarkCategory( "cast-ulong" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public long ToLong_FromULong() {
        long sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<long>( CoverageInputs.CastULong + (ulong)i );
        return sum;
    }

    [BenchmarkCategory( "cast-ulong" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public double ToDouble_FromULong() {
        double sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<double>( CoverageInputs.CastULong + (ulong)i );
        return sum;
    }

    [BenchmarkCategory( "cast-ulong" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public decimal ToDecimal_FromULong() {
        decimal sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<decimal>( CoverageInputs.CastULong + (ulong)i );
        return sum;
    }

    [BenchmarkCategory( "cast-ulong" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int ToByte_FromULong() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<byte>( CoverageInputs.CastULong + (ulong)i );
        return sum;
    }

    #endregion

    #region float

    [BenchmarkCategory( "cast-float" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public float Same_Float() {
        float sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<float>( CoverageInputs.CastFloat + i );
        return sum;
    }

    [BenchmarkCategory( "cast-float" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public long ToLong_FromFloat() {
        long sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<long>( CoverageInputs.CastFloat + i );
        return sum;
    }

    [BenchmarkCategory( "cast-float" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public double ToDouble_FromFloat() {
        double sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<double>( CoverageInputs.CastFloat + i );
        return sum;
    }

    [BenchmarkCategory( "cast-float" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public decimal ToDecimal_FromFloat() {
        decimal sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<decimal>( CoverageInputs.CastFloat + i );
        return sum;
    }

    [BenchmarkCategory( "cast-float" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int ToByte_FromFloat() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<byte>( CoverageInputs.CastFloat + i );
        return sum;
    }

    #endregion

    #region double

    [BenchmarkCategory( "cast-double" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public double Same_Double() {
        double sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<double>( CoverageInputs.CastDouble + i );
        return sum;
    }

    [BenchmarkCategory( "cast-double" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public long ToLong_FromDouble() {
        long sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<long>( CoverageInputs.CastDouble + i );
        return sum;
    }

    [BenchmarkCategory( "cast-double" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public double ToDouble_FromDouble() {
        double sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<double>( CoverageInputs.CastDouble + i );
        return sum;
    }

    [BenchmarkCategory( "cast-double" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public decimal ToDecimal_FromDouble() {
        decimal sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<decimal>( CoverageInputs.CastDouble + i );
        return sum;
    }

    [BenchmarkCategory( "cast-double" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int ToByte_FromDouble() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<byte>( CoverageInputs.CastDouble + i );
        return sum;
    }

    #endregion

    #region decimal

    [BenchmarkCategory( "cast-decimal" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public decimal Same_Decimal() {
        decimal sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<decimal>( CoverageInputs.CastDecimal + i );
        return sum;
    }

    [BenchmarkCategory( "cast-decimal" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public long ToLong_FromDecimal() {
        long sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<long>( CoverageInputs.CastDecimal + i );
        return sum;
    }

    [BenchmarkCategory( "cast-decimal" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public double ToDouble_FromDecimal() {
        double sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<double>( CoverageInputs.CastDecimal + i );
        return sum;
    }

    [BenchmarkCategory( "cast-decimal" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public decimal ToDecimal_FromDecimal() {
        decimal sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<decimal>( CoverageInputs.CastDecimal + i );
        return sum;
    }

    [BenchmarkCategory( "cast-decimal" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int ToByte_FromDecimal() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.To<byte>( CoverageInputs.CastDecimal + i );
        return sum;
    }

    #endregion
}
