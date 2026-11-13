using System;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// SafeConvert 专用二进制入口 ToX(ReadOnlySpan&lt;byte&gt;) 全类型矩阵,
/// 覆盖直接读取与 OrNull 两种形式。char 无专用二进制入口,由泛型矩阵覆盖。
/// </summary>
[MemoryDiagnoser]
[GroupBenchmarksBy( BenchmarkLogicalGroupRule.ByCategory )]
[CategoriesColumn]
public class TypedBinaryCoverageBenchmarks {

    #region bool

    [BenchmarkCategory( "typed-binary-bool" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int ToBool_Binary() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.ToBool( CoverageInputs.Buffers[i] ) ? 1 : 0;
        return sum;
    }

    [BenchmarkCategory( "typed-binary-bool" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int ToBoolOrNull_Binary() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.ToBoolOrNull( CoverageInputs.Buffers[i] ) == true ? 1 : 0;
        return sum;
    }

    #endregion

    #region byte

    [BenchmarkCategory( "typed-binary-byte" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int ToByte_Binary() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.ToByte( CoverageInputs.Buffers[i] );
        return sum;
    }

    [BenchmarkCategory( "typed-binary-byte" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int ToByteOrNull_Binary() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.ToByteOrNull( CoverageInputs.Buffers[i] ) ?? 0;
        return sum;
    }

    #endregion

    #region sbyte

    [BenchmarkCategory( "typed-binary-sbyte" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int ToSByte_Binary() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.ToSByte( CoverageInputs.Buffers[i] );
        return sum;
    }

    [BenchmarkCategory( "typed-binary-sbyte" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int ToSByteOrNull_Binary() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.ToSByteOrNull( CoverageInputs.Buffers[i] ) ?? 0;
        return sum;
    }

    #endregion

    #region short

    [BenchmarkCategory( "typed-binary-short" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int ToShort_Binary() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.ToShort( CoverageInputs.Buffers[i] );
        return sum;
    }

    [BenchmarkCategory( "typed-binary-short" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int ToShortOrNull_Binary() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.ToShortOrNull( CoverageInputs.Buffers[i] ) ?? 0;
        return sum;
    }

    #endregion

    #region ushort

    [BenchmarkCategory( "typed-binary-ushort" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int ToUShort_Binary() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.ToUShort( CoverageInputs.Buffers[i] );
        return sum;
    }

    [BenchmarkCategory( "typed-binary-ushort" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int ToUShortOrNull_Binary() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.ToUShortOrNull( CoverageInputs.Buffers[i] ) ?? 0;
        return sum;
    }

    #endregion

    #region int

    [BenchmarkCategory( "typed-binary-int" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int ToInt_Binary() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.ToInt( CoverageInputs.Buffers[i] );
        return sum;
    }

    [BenchmarkCategory( "typed-binary-int" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int ToIntOrNull_Binary() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.ToIntOrNull( CoverageInputs.Buffers[i] ) ?? 0;
        return sum;
    }

    #endregion

    #region uint

    [BenchmarkCategory( "typed-binary-uint" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public uint ToUInt_Binary() {
        uint sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.ToUInt( CoverageInputs.Buffers[i] );
        return sum;
    }

    [BenchmarkCategory( "typed-binary-uint" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public uint ToUIntOrNull_Binary() {
        uint sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.ToUIntOrNull( CoverageInputs.Buffers[i] ) ?? 0;
        return sum;
    }

    #endregion

    #region long

    [BenchmarkCategory( "typed-binary-long" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public long ToLong_Binary() {
        long sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.ToLong( CoverageInputs.Buffers[i] );
        return sum;
    }

    [BenchmarkCategory( "typed-binary-long" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public long ToLongOrNull_Binary() {
        long sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.ToLongOrNull( CoverageInputs.Buffers[i] ) ?? 0;
        return sum;
    }

    #endregion

    #region ulong

    [BenchmarkCategory( "typed-binary-ulong" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public ulong ToULong_Binary() {
        ulong sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.ToULong( CoverageInputs.Buffers[i] );
        return sum;
    }

    [BenchmarkCategory( "typed-binary-ulong" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public ulong ToULongOrNull_Binary() {
        ulong sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.ToULongOrNull( CoverageInputs.Buffers[i] ) ?? 0;
        return sum;
    }

    #endregion

    #region float

    [BenchmarkCategory( "typed-binary-float" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public float ToFloat_Binary() {
        float sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.ToFloat( CoverageInputs.Buffers[i] );
        return sum;
    }

    [BenchmarkCategory( "typed-binary-float" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public float ToFloatOrNull_Binary() {
        float sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.ToFloatOrNull( CoverageInputs.Buffers[i] ) ?? 0f;
        return sum;
    }

    #endregion

    #region double

    [BenchmarkCategory( "typed-binary-double" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public double ToDouble_Binary() {
        double sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.ToDouble( CoverageInputs.Buffers[i] );
        return sum;
    }

    [BenchmarkCategory( "typed-binary-double" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public double ToDoubleOrNull_Binary() {
        double sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.ToDoubleOrNull( CoverageInputs.Buffers[i] ) ?? 0d;
        return sum;
    }

    #endregion

    #region decimal

    [BenchmarkCategory( "typed-binary-decimal" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public decimal ToDecimal_Binary() {
        decimal sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.ToDecimal( CoverageInputs.Buffers[i] );
        return sum;
    }

    [BenchmarkCategory( "typed-binary-decimal" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public decimal ToDecimalOrNull_Binary() {
        decimal sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.ToDecimalOrNull( CoverageInputs.Buffers[i] ) ?? 0m;
        return sum;
    }

    #endregion

    #region DateTime

    [BenchmarkCategory( "typed-binary-datetime" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public long ToDateTime_Binary() {
        long sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.ToDateTime( CoverageInputs.Buffers[i] ).Ticks;
        return sum;
    }

    [BenchmarkCategory( "typed-binary-datetime" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public long ToDateTimeOrNull_Binary() {
        long sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.ToDateTimeOrNull( CoverageInputs.Buffers[i] )?.Ticks ?? 0;
        return sum;
    }

    #endregion

    #region TimeSpan

    [BenchmarkCategory( "typed-binary-timespan" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public long ToTimeSpan_Binary() {
        long sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.ToTimeSpan( CoverageInputs.Buffers[i] ).Ticks;
        return sum;
    }

    [BenchmarkCategory( "typed-binary-timespan" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public long ToTimeSpanOrNull_Binary() {
        long sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.ToTimeSpanOrNull( CoverageInputs.Buffers[i] )?.Ticks ?? 0;
        return sum;
    }

    #endregion

    #region Guid

    [BenchmarkCategory( "typed-binary-guid" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int ToGuid_Binary() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.ToGuid( CoverageInputs.Buffers[i] ).GetHashCode();
        return sum;
    }

    [BenchmarkCategory( "typed-binary-guid" )]
    [Benchmark( OperationsPerInvoke = CoverageInputs.SampleCount )]
    public int ToGuidOrNull_Binary() {
        int sum = 0;
        for ( int i = 0; i < CoverageInputs.SampleCount; i++ )
            sum += SafeConvert.ToGuidOrNull( CoverageInputs.Buffers[i] )?.GetHashCode() ?? 0;
        return sum;
    }

    #endregion
}
