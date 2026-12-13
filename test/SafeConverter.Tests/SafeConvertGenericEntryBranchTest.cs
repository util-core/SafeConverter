namespace SafeConverter.Tests;

/// <summary>
/// 泛型入口快路径分支测试
/// </summary>
public class SafeConvertGenericEntryBranchTest {

    #region 辅助类型

    /// <summary>
    /// 不受支持的引用类型探针
    /// </summary>
    private sealed class UnsupportedProbe {
    }

    #endregion

    #region 整数泛型入口

    /// <summary>
    /// 测试泛型入口转 sbyte - 可空、整数、字符、枚举与引用类型分支
    /// </summary>
    [Fact]
    public void TestTryToSByte_GenericEntryBranches() {
        Assert.False( SafeConvert.TryToSByte( (sbyte?)null, out sbyte fromNull ) );
        Assert.True( SafeConvert.TryToSByte( (sbyte?)7, out sbyte fromNullable ) );
        Assert.Equal( (sbyte)7, fromNullable );
        Assert.True( SafeConvert.TryToSByte( 7, out sbyte fromInt ) );
        Assert.Equal( (sbyte)7, fromInt );
        Assert.True( SafeConvert.TryToSByte( (int?)7, out sbyte fromNullableInt ) );
        Assert.Equal( (sbyte)7, fromNullableInt );
        Assert.True( SafeConvert.TryToSByte( 'A', out sbyte fromChar ) );
        Assert.Equal( (sbyte)65, fromChar );
        Assert.True( SafeConvert.TryToSByte( SByteRangeEnum.Max, out sbyte fromEnum ) );
        Assert.Equal( sbyte.MaxValue, fromEnum );
        Assert.False( SafeConvert.TryToSByte( IgnoredColor.Yellow, out sbyte fromIgnoredEnum ) );
        Assert.False( SafeConvert.TryToSByte( new UnsupportedProbe(), out sbyte fromReference ) );
    }

    /// <summary>
    /// 测试泛型入口转 short - 可空、整数、字符、枚举与引用类型分支
    /// </summary>
    [Fact]
    public void TestTryToInt16_GenericEntryBranches() {
        Assert.False( SafeConvert.TryToInt16( (short?)null, out short fromNull ) );
        Assert.True( SafeConvert.TryToInt16( (short?)7, out short fromNullable ) );
        Assert.Equal( (short)7, fromNullable );
        Assert.True( SafeConvert.TryToInt16( 7, out short fromInt ) );
        Assert.Equal( (short)7, fromInt );
        Assert.True( SafeConvert.TryToInt16( (int?)7, out short fromNullableInt ) );
        Assert.Equal( (short)7, fromNullableInt );
        Assert.True( SafeConvert.TryToInt16( 'A', out short fromChar ) );
        Assert.Equal( (short)65, fromChar );
        Assert.True( SafeConvert.TryToInt16( Int16RangeEnum.Max, out short fromEnum ) );
        Assert.Equal( short.MaxValue, fromEnum );
        Assert.False( SafeConvert.TryToInt16( IgnoredColor.Yellow, out short fromIgnoredEnum ) );
        Assert.False( SafeConvert.TryToInt16( new UnsupportedProbe(), out short fromReference ) );
    }

    /// <summary>
    /// 测试泛型入口转 ushort - 可空、整数、字符、枚举与引用类型分支
    /// </summary>
    [Fact]
    public void TestTryToUInt16_GenericEntryBranches() {
        Assert.False( SafeConvert.TryToUInt16( (ushort?)null, out ushort fromNull ) );
        Assert.True( SafeConvert.TryToUInt16( (ushort?)7, out ushort fromNullable ) );
        Assert.Equal( (ushort)7, fromNullable );
        Assert.True( SafeConvert.TryToUInt16( 7, out ushort fromInt ) );
        Assert.Equal( (ushort)7, fromInt );
        Assert.True( SafeConvert.TryToUInt16( (int?)7, out ushort fromNullableInt ) );
        Assert.Equal( (ushort)7, fromNullableInt );
        Assert.True( SafeConvert.TryToUInt16( 'A', out ushort fromChar ) );
        Assert.Equal( (ushort)65, fromChar );
        Assert.True( SafeConvert.TryToUInt16( UInt16RangeEnum.Max, out ushort fromEnum ) );
        Assert.Equal( ushort.MaxValue, fromEnum );
        Assert.False( SafeConvert.TryToUInt16( IgnoredColor.Yellow, out ushort fromIgnoredEnum ) );
        Assert.False( SafeConvert.TryToUInt16( new UnsupportedProbe(), out ushort fromReference ) );
    }

    /// <summary>
    /// 测试泛型入口转 uint - 可空、整数、字符、枚举与引用类型分支
    /// </summary>
    [Fact]
    public void TestTryToUInt32_GenericEntryBranches() {
        Assert.False( SafeConvert.TryToUInt32( (uint?)null, out uint fromNull ) );
        Assert.True( SafeConvert.TryToUInt32( (uint?)7u, out uint fromNullable ) );
        Assert.Equal( 7u, fromNullable );
        Assert.True( SafeConvert.TryToUInt32( 7, out uint fromInt ) );
        Assert.Equal( 7u, fromInt );
        Assert.True( SafeConvert.TryToUInt32( (int?)7, out uint fromNullableInt ) );
        Assert.Equal( 7u, fromNullableInt );
        Assert.True( SafeConvert.TryToUInt32( 'A', out uint fromChar ) );
        Assert.Equal( 65u, fromChar );
        Assert.True( SafeConvert.TryToUInt32( UInt32RangeEnum.Max, out uint fromEnum ) );
        Assert.Equal( uint.MaxValue, fromEnum );
        Assert.False( SafeConvert.TryToUInt32( IgnoredColor.Yellow, out uint fromIgnoredEnum ) );
        Assert.False( SafeConvert.TryToUInt32( new UnsupportedProbe(), out uint fromReference ) );
    }

    #endregion

    #region 浮点泛型入口

    /// <summary>
    /// 测试泛型入口转 float - 可空、双精度、整数、字符、枚举与引用类型分支
    /// </summary>
    [Fact]
    public void TestTryToSingle_GenericEntryBranches() {
        Assert.False( SafeConvert.TryToSingle<float?>( null, null, out float fromNull ) );
        Assert.True( SafeConvert.TryToSingle<float?>( 7.5f, null, out float fromNullable ) );
        Assert.Equal( 7.5f, fromNullable );
        Assert.True( SafeConvert.TryToSingle<double>( 7.5d, null, out float fromDouble ) );
        Assert.Equal( 7.5f, fromDouble );
        Assert.True( SafeConvert.TryToSingle<double?>( 7.5d, null, out float fromNullableDouble ) );
        Assert.Equal( 7.5f, fromNullableDouble );
        Assert.True( SafeConvert.TryToSingle<int>( 7, null, out float fromInt ) );
        Assert.Equal( 7f, fromInt );
        Assert.True( SafeConvert.TryToSingle<int?>( 7, null, out float fromNullableInt ) );
        Assert.Equal( 7f, fromNullableInt );
        Assert.True( SafeConvert.TryToSingle<char>( 'A', null, out float fromChar ) );
        Assert.Equal( 65f, fromChar );
        Assert.True( SafeConvert.TryToSingle<ByteRangeEnum>( ByteRangeEnum.Max, null, out float fromEnum ) );
        Assert.Equal( 255f, fromEnum );
        Assert.False( SafeConvert.TryToSingle<UnsupportedProbe>( new UnsupportedProbe(), null, out float fromReference ) );
    }

    /// <summary>
    /// 测试泛型入口转 decimal - 可空、双精度、整数、字符、枚举与引用类型分支
    /// </summary>
    [Fact]
    public void TestTryToDecimal_GenericEntryBranches() {
        Assert.False( SafeConvert.TryToDecimal<decimal?>( null, null, out decimal fromNull ) );
        Assert.True( SafeConvert.TryToDecimal<decimal?>( 7.5m, null, out decimal fromNullable ) );
        Assert.Equal( 7.5m, fromNullable );
        Assert.True( SafeConvert.TryToDecimal<double>( 7.5d, null, out decimal fromDouble ) );
        Assert.Equal( 7.5m, fromDouble );
        Assert.True( SafeConvert.TryToDecimal<double?>( 7.5d, null, out decimal fromNullableDouble ) );
        Assert.Equal( 7.5m, fromNullableDouble );
        Assert.True( SafeConvert.TryToDecimal<int>( 7, null, out decimal fromInt ) );
        Assert.Equal( 7m, fromInt );
        Assert.True( SafeConvert.TryToDecimal<int?>( 7, null, out decimal fromNullableInt ) );
        Assert.Equal( 7m, fromNullableInt );
        Assert.True( SafeConvert.TryToDecimal<char>( 'A', null, out decimal fromChar ) );
        Assert.Equal( 65m, fromChar );
        Assert.True( SafeConvert.TryToDecimal<ByteRangeEnum>( ByteRangeEnum.Max, null, out decimal fromEnum ) );
        Assert.Equal( 255m, fromEnum );
        Assert.False( SafeConvert.TryToDecimal<UnsupportedProbe>( new UnsupportedProbe(), null, out decimal fromReference ) );
    }

    #endregion
}
