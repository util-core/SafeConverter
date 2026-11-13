using System;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// GenericTypeConverter 全类型双向转换矩阵。该类是泛型分发与二进制读写的类型桥,
/// 每次调用只做 typeof 分支与 Unsafe.As,成本必须保持恒定。
/// </summary>
[MemoryDiagnoser]
[GroupBenchmarksBy( BenchmarkLogicalGroupRule.ByCategory )]
[CategoriesColumn]
public class GenericConverterCoverageBenchmarks {

    [BenchmarkCategory( "gtc-bool" )]
    [Benchmark]
    public bool From_Bool() {
        return GenericTypeConverter.FromBool<bool>( CoverageInputs.BoolValue );
    }

    [BenchmarkCategory( "gtc-bool" )]
    [Benchmark]
    public bool To_Bool() {
        return GenericTypeConverter.ToBool<bool>( CoverageInputs.BoolValue );
    }

    [BenchmarkCategory( "gtc-byte" )]
    [Benchmark]
    public byte From_Byte() {
        return GenericTypeConverter.FromByte<byte>( CoverageInputs.ByteValue );
    }

    [BenchmarkCategory( "gtc-byte" )]
    [Benchmark]
    public byte To_Byte() {
        return GenericTypeConverter.ToByte<byte>( CoverageInputs.ByteValue );
    }

    [BenchmarkCategory( "gtc-sbyte" )]
    [Benchmark]
    public sbyte From_SByte() {
        return GenericTypeConverter.FromSByte<sbyte>( CoverageInputs.SByteValue );
    }

    [BenchmarkCategory( "gtc-sbyte" )]
    [Benchmark]
    public sbyte To_SByte() {
        return GenericTypeConverter.ToSByte<sbyte>( CoverageInputs.SByteValue );
    }

    [BenchmarkCategory( "gtc-short" )]
    [Benchmark]
    public short From_Short() {
        return GenericTypeConverter.FromShort<short>( CoverageInputs.ShortValue );
    }

    [BenchmarkCategory( "gtc-short" )]
    [Benchmark]
    public short To_Short() {
        return GenericTypeConverter.ToShort<short>( CoverageInputs.ShortValue );
    }

    [BenchmarkCategory( "gtc-ushort" )]
    [Benchmark]
    public ushort From_UShort() {
        return GenericTypeConverter.FromUShort<ushort>( CoverageInputs.UShortValue );
    }

    [BenchmarkCategory( "gtc-ushort" )]
    [Benchmark]
    public ushort To_UShort() {
        return GenericTypeConverter.ToUShort<ushort>( CoverageInputs.UShortValue );
    }

    [BenchmarkCategory( "gtc-int" )]
    [Benchmark]
    public int From_Int() {
        return GenericTypeConverter.FromInt<int>( 123456789 );
    }

    [BenchmarkCategory( "gtc-int" )]
    [Benchmark]
    public int To_Int() {
        return GenericTypeConverter.ToInt<int>( 123456789 );
    }

    [BenchmarkCategory( "gtc-uint" )]
    [Benchmark]
    public uint From_UInt() {
        return GenericTypeConverter.FromUInt<uint>( CoverageInputs.UIntValue );
    }

    [BenchmarkCategory( "gtc-uint" )]
    [Benchmark]
    public uint To_UInt() {
        return GenericTypeConverter.ToUInt<uint>( CoverageInputs.UIntValue );
    }

    [BenchmarkCategory( "gtc-long" )]
    [Benchmark]
    public long From_Long() {
        return GenericTypeConverter.FromLong<long>( 1234567890123L );
    }

    [BenchmarkCategory( "gtc-long" )]
    [Benchmark]
    public long To_Long() {
        return GenericTypeConverter.ToLong<long>( 1234567890123L );
    }

    [BenchmarkCategory( "gtc-ulong" )]
    [Benchmark]
    public ulong From_ULong() {
        return GenericTypeConverter.FromULong<ulong>( CoverageInputs.ULongValue );
    }

    [BenchmarkCategory( "gtc-ulong" )]
    [Benchmark]
    public ulong To_ULong() {
        return GenericTypeConverter.ToULong<ulong>( CoverageInputs.ULongValue );
    }

    [BenchmarkCategory( "gtc-float" )]
    [Benchmark]
    public float From_Float() {
        return GenericTypeConverter.FromFloat<float>( CoverageInputs.FloatValue );
    }

    [BenchmarkCategory( "gtc-float" )]
    [Benchmark]
    public float To_Float() {
        return GenericTypeConverter.ToFloat<float>( CoverageInputs.FloatValue );
    }

    [BenchmarkCategory( "gtc-double" )]
    [Benchmark]
    public double From_Double() {
        return GenericTypeConverter.FromDouble<double>( CoverageInputs.DoubleValue );
    }

    [BenchmarkCategory( "gtc-double" )]
    [Benchmark]
    public double To_Double() {
        return GenericTypeConverter.ToDouble<double>( CoverageInputs.DoubleValue );
    }

    [BenchmarkCategory( "gtc-decimal" )]
    [Benchmark]
    public decimal From_Decimal() {
        return GenericTypeConverter.FromDecimal<decimal>( CoverageInputs.DecimalValue );
    }

    [BenchmarkCategory( "gtc-decimal" )]
    [Benchmark]
    public decimal To_Decimal() {
        return GenericTypeConverter.ToDecimal<decimal>( CoverageInputs.DecimalValue );
    }

    [BenchmarkCategory( "gtc-char" )]
    [Benchmark]
    public char From_Char() {
        return GenericTypeConverter.FromChar<char>( CoverageInputs.CharValue );
    }

    [BenchmarkCategory( "gtc-char" )]
    [Benchmark]
    public char To_Char() {
        return GenericTypeConverter.ToChar<char>( CoverageInputs.CharValue );
    }

    [BenchmarkCategory( "gtc-datetime" )]
    [Benchmark]
    public DateTime From_DateTime() {
        return GenericTypeConverter.FromDateTime<DateTime>( CoverageInputs.DateTimeValue );
    }

    [BenchmarkCategory( "gtc-datetime" )]
    [Benchmark]
    public DateTime To_DateTime() {
        return GenericTypeConverter.ToDateTime<DateTime>( CoverageInputs.DateTimeValue );
    }

    [BenchmarkCategory( "gtc-datetimeoffset" )]
    [Benchmark]
    public DateTimeOffset From_DateTimeOffset() {
        return GenericTypeConverter.FromDateTimeOffset<DateTimeOffset>( CoverageInputs.DateTimeOffsetValue );
    }

    [BenchmarkCategory( "gtc-datetimeoffset" )]
    [Benchmark]
    public DateTimeOffset To_DateTimeOffset() {
        return GenericTypeConverter.ToDateTimeOffset<DateTimeOffset>( CoverageInputs.DateTimeOffsetValue );
    }

    [BenchmarkCategory( "gtc-dateonly" )]
    [Benchmark]
    public DateOnly From_DateOnly() {
        return GenericTypeConverter.FromDateOnly<DateOnly>( CoverageInputs.DateOnlyValue );
    }

    [BenchmarkCategory( "gtc-dateonly" )]
    [Benchmark]
    public DateOnly To_DateOnly() {
        return GenericTypeConverter.ToDateOnly<DateOnly>( CoverageInputs.DateOnlyValue );
    }

    [BenchmarkCategory( "gtc-timeonly" )]
    [Benchmark]
    public TimeOnly From_TimeOnly() {
        return GenericTypeConverter.FromTimeOnly<TimeOnly>( CoverageInputs.TimeOnlyValue );
    }

    [BenchmarkCategory( "gtc-timeonly" )]
    [Benchmark]
    public TimeOnly To_TimeOnly() {
        return GenericTypeConverter.ToTimeOnly<TimeOnly>( CoverageInputs.TimeOnlyValue );
    }

    [BenchmarkCategory( "gtc-timespan" )]
    [Benchmark]
    public TimeSpan From_TimeSpan() {
        return GenericTypeConverter.FromTimeSpan<TimeSpan>( CoverageInputs.TimeSpanValue );
    }

    [BenchmarkCategory( "gtc-timespan" )]
    [Benchmark]
    public TimeSpan To_TimeSpan() {
        return GenericTypeConverter.ToTimeSpan<TimeSpan>( CoverageInputs.TimeSpanValue );
    }

    [BenchmarkCategory( "gtc-guid" )]
    [Benchmark]
    public Guid From_Guid() {
        return GenericTypeConverter.FromGuid<Guid>( CoverageInputs.GuidValue );
    }

    [BenchmarkCategory( "gtc-guid" )]
    [Benchmark]
    public Guid To_Guid() {
        return GenericTypeConverter.ToGuid<Guid>( CoverageInputs.GuidValue );
    }

    [BenchmarkCategory( "gtc-string" )]
    [Benchmark]
    public string From_String() {
        return GenericTypeConverter.FromString<string>( CoverageInputs.StringText );
    }

    [BenchmarkCategory( "gtc-string" )]
    [Benchmark]
    public string To_String() {
        return GenericTypeConverter.ToString<string>( CoverageInputs.StringText );
    }

    [BenchmarkCategory( "gtc-bytes" )]
    [Benchmark]
    public byte[] From_Bytes() {
        return GenericTypeConverter.FromByteArray<byte[]>( CoverageInputs.Utf8StringText );
    }

    [BenchmarkCategory( "gtc-bytes" )]
    [Benchmark]
    public byte[] To_Bytes() {
        return GenericTypeConverter.ToByteArray<byte[]>( CoverageInputs.Utf8StringText );
    }

    [BenchmarkCategory( "gtc-nullable" )]
    [Benchmark]
    public int? From_Nullable_Int() {
        return GenericTypeConverter.FromInt<int?>( 123456789 );
    }

    [BenchmarkCategory( "gtc-nullable" )]
    [Benchmark]
    public int? To_Nullable_Int() {
        return GenericTypeConverter.ToNullableInt<int?>( (int?)123456789 );
    }

    [BenchmarkCategory( "gtc-generic" )]
    [Benchmark]
    public long To_Int_To_Long() {
        return GenericTypeConverter.To<int, long>( 123456789 );
    }

    [BenchmarkCategory( "gtc-generic" )]
    [Benchmark]
    public int To_Enum_To_Int() {
        return GenericTypeConverter.To<ProbeColor, int>( ProbeColor.Green );
    }
}
