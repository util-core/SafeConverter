using System;
using System.Collections.Generic;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// 集合与分配型 API 全类型矩阵:ToList&lt;T&gt; 覆盖全部可解析类型,
/// ToBytes&lt;T&gt; 覆盖泛型二进制序列化,并保留 ToGuidList。
/// </summary>
[MemoryDiagnoser]
[GroupBenchmarksBy( BenchmarkLogicalGroupRule.ByCategory )]
[CategoriesColumn]
public class CollectionCoverageBenchmarks {

    #region ToList

    [BenchmarkCategory( "list-all" )]
    [Benchmark]
    public List<bool> ToList_Bool() {
        return SafeConvert.ToList<bool>( CoverageInputs.BoolListText.AsSpan() );
    }

    [BenchmarkCategory( "list-all" )]
    [Benchmark]
    public List<byte> ToList_Byte() {
        return SafeConvert.ToList<byte>( CoverageInputs.ByteListText.AsSpan() );
    }

    [BenchmarkCategory( "list-all" )]
    [Benchmark]
    public List<sbyte> ToList_SByte() {
        return SafeConvert.ToList<sbyte>( CoverageInputs.SByteListText.AsSpan() );
    }

    [BenchmarkCategory( "list-all" )]
    [Benchmark]
    public List<short> ToList_Short() {
        return SafeConvert.ToList<short>( CoverageInputs.ShortListText.AsSpan() );
    }

    [BenchmarkCategory( "list-all" )]
    [Benchmark]
    public List<ushort> ToList_UShort() {
        return SafeConvert.ToList<ushort>( CoverageInputs.UShortListText.AsSpan() );
    }

    [BenchmarkCategory( "list-all" )]
    [Benchmark]
    public List<int> ToList_Int() {
        return SafeConvert.ToList<int>( CoverageInputs.IntListText.AsSpan() );
    }

    [BenchmarkCategory( "list-all" )]
    [Benchmark]
    public List<uint> ToList_UInt() {
        return SafeConvert.ToList<uint>( CoverageInputs.UIntListText.AsSpan() );
    }

    [BenchmarkCategory( "list-all" )]
    [Benchmark]
    public List<long> ToList_Long() {
        return SafeConvert.ToList<long>( CoverageInputs.LongListText.AsSpan() );
    }

    [BenchmarkCategory( "list-all" )]
    [Benchmark]
    public List<ulong> ToList_ULong() {
        return SafeConvert.ToList<ulong>( CoverageInputs.ULongListText.AsSpan() );
    }

    [BenchmarkCategory( "list-all" )]
    [Benchmark]
    public List<float> ToList_Float() {
        return SafeConvert.ToList<float>( CoverageInputs.FloatListText.AsSpan() );
    }

    [BenchmarkCategory( "list-all" )]
    [Benchmark]
    public List<double> ToList_Double() {
        return SafeConvert.ToList<double>( CoverageInputs.DoubleListText.AsSpan() );
    }

    [BenchmarkCategory( "list-all" )]
    [Benchmark]
    public List<decimal> ToList_Decimal() {
        return SafeConvert.ToList<decimal>( CoverageInputs.DecimalListText.AsSpan() );
    }

    [BenchmarkCategory( "list-all" )]
    [Benchmark]
    public List<char> ToList_Char() {
        return SafeConvert.ToList<char>( CoverageInputs.CharListText.AsSpan() );
    }

    [BenchmarkCategory( "list-all" )]
    [Benchmark]
    public List<DateTime> ToList_DateTime() {
        return SafeConvert.ToList<DateTime>( CoverageInputs.DateTimeListText.AsSpan() );
    }

    [BenchmarkCategory( "list-all" )]
    [Benchmark]
    public List<DateTimeOffset> ToList_DateTimeOffset() {
        return SafeConvert.ToList<DateTimeOffset>( CoverageInputs.DateTimeOffsetListText.AsSpan() );
    }

    [BenchmarkCategory( "list-all" )]
    [Benchmark]
    public List<DateOnly> ToList_DateOnly() {
        return SafeConvert.ToList<DateOnly>( CoverageInputs.DateOnlyListText.AsSpan() );
    }

    [BenchmarkCategory( "list-all" )]
    [Benchmark]
    public List<TimeOnly> ToList_TimeOnly() {
        return SafeConvert.ToList<TimeOnly>( CoverageInputs.TimeOnlyListText.AsSpan() );
    }

    [BenchmarkCategory( "list-all" )]
    [Benchmark]
    public List<TimeSpan> ToList_TimeSpan() {
        return SafeConvert.ToList<TimeSpan>( CoverageInputs.TimeSpanListText.AsSpan() );
    }

    [BenchmarkCategory( "list-all" )]
    [Benchmark]
    public List<Guid> ToList_Guid() {
        return SafeConvert.ToList<Guid>( CoverageInputs.GuidListText.AsSpan() );
    }

    [BenchmarkCategory( "list-all" )]
    [Benchmark]
    public List<ProbeColor> ToList_Enum() {
        return SafeConvert.ToList<ProbeColor>( CoverageInputs.EnumListText.AsSpan() );
    }

    [BenchmarkCategory( "list-all" )]
    [Benchmark]
    public List<string> ToList_String() {
        return SafeConvert.ToList<string>( CoverageInputs.StringListText.AsSpan() );
    }

    [BenchmarkCategory( "list-all" )]
    [Benchmark]
    public List<byte[]> ToList_Bytes() {
        return SafeConvert.ToList<byte[]>( CoverageInputs.StringListText.AsSpan() );
    }

    [BenchmarkCategory( "list-guid" )]
    [Benchmark]
    public List<Guid> ToGuidList() {
        return SafeConvert.ToGuidList( CoverageInputs.GuidListText.AsSpan() );
    }

    #endregion

    #region ToBytes<T>

    [BenchmarkCategory( "tobytes-generic" )]
    [Benchmark]
    public byte[] ToBytes_Bool() {
        return SafeConvert.ToBytes( CoverageInputs.BoolValue );
    }

    [BenchmarkCategory( "tobytes-generic" )]
    [Benchmark]
    public byte[] ToBytes_Byte() {
        return SafeConvert.ToBytes( CoverageInputs.ByteValue );
    }

    [BenchmarkCategory( "tobytes-generic" )]
    [Benchmark]
    public byte[] ToBytes_SByte() {
        return SafeConvert.ToBytes( CoverageInputs.SByteValue );
    }

    [BenchmarkCategory( "tobytes-generic" )]
    [Benchmark]
    public byte[] ToBytes_Short() {
        return SafeConvert.ToBytes( CoverageInputs.ShortValue );
    }

    [BenchmarkCategory( "tobytes-generic" )]
    [Benchmark]
    public byte[] ToBytes_UShort() {
        return SafeConvert.ToBytes( CoverageInputs.UShortValue );
    }

    [BenchmarkCategory( "tobytes-generic" )]
    [Benchmark]
    public byte[] ToBytes_Int() {
        return SafeConvert.ToBytes( 123456789 );
    }

    [BenchmarkCategory( "tobytes-generic" )]
    [Benchmark]
    public byte[] ToBytes_UInt() {
        return SafeConvert.ToBytes( CoverageInputs.UIntValue );
    }

    [BenchmarkCategory( "tobytes-generic" )]
    [Benchmark]
    public byte[] ToBytes_Long() {
        return SafeConvert.ToBytes( 1234567890123L );
    }

    [BenchmarkCategory( "tobytes-generic" )]
    [Benchmark]
    public byte[] ToBytes_ULong() {
        return SafeConvert.ToBytes( CoverageInputs.ULongValue );
    }

    [BenchmarkCategory( "tobytes-generic" )]
    [Benchmark]
    public byte[] ToBytes_Float() {
        return SafeConvert.ToBytes( CoverageInputs.FloatValue );
    }

    [BenchmarkCategory( "tobytes-generic" )]
    [Benchmark]
    public byte[] ToBytes_Double() {
        return SafeConvert.ToBytes( CoverageInputs.DoubleValue );
    }

    [BenchmarkCategory( "tobytes-generic" )]
    [Benchmark]
    public byte[] ToBytes_Decimal() {
        return SafeConvert.ToBytes( CoverageInputs.DecimalValue );
    }

    [BenchmarkCategory( "tobytes-generic" )]
    [Benchmark]
    public byte[] ToBytes_Char() {
        return SafeConvert.ToBytes( CoverageInputs.CharValue );
    }

    [BenchmarkCategory( "tobytes-generic" )]
    [Benchmark]
    public byte[] ToBytes_DateTime() {
        return SafeConvert.ToBytes( CoverageInputs.DateTimeValue );
    }

    [BenchmarkCategory( "tobytes-generic" )]
    [Benchmark]
    public byte[] ToBytes_TimeSpan() {
        return SafeConvert.ToBytes( CoverageInputs.TimeSpanValue );
    }

    [BenchmarkCategory( "tobytes-generic" )]
    [Benchmark]
    public byte[] ToBytes_Guid() {
        return SafeConvert.ToBytes( CoverageInputs.GuidValue );
    }

    [BenchmarkCategory( "tobytes-generic" )]
    [Benchmark]
    public byte[] ToBytes_String() {
        return SafeConvert.ToBytes( CoverageInputs.StringText );
    }

    [BenchmarkCategory( "tobytes-generic" )]
    [Benchmark]
    public byte[] ToBytes_Bytes() {
        return SafeConvert.ToBytes( CoverageInputs.Utf8StringText );
    }

    #endregion
}
