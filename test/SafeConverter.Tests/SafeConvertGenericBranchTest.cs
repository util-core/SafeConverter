namespace SafeConverter.Tests;

/// <summary>
/// 泛型入口剩余分支测试
/// </summary>
public class SafeConvertGenericBranchTest {

    #region 辅助类型

    /// <summary>
    /// 不受支持的引用类型探针
    /// </summary>
    private sealed class UnsupportedProbe {
    }

    #endregion

    #region TryTo 双泛型入口

    /// <summary>
    /// 测试双泛型入口 - 各目标类型转换失败时返回失败
    /// </summary>
    [Fact]
    public void TestTryTo_TwoGenericFailureBranches() {
        Assert.False( SafeConvert.TryTo<UnsupportedProbe, byte[]>( new UnsupportedProbe(), out byte[] bytes ) );
        Assert.Null( bytes );
        Assert.False( SafeConvert.TryTo<string, bool>( "abc", out bool boolValue ) );
        Assert.False( SafeConvert.TryTo<string, byte>( "abc", out byte byteValue ) );
        Assert.False( SafeConvert.TryTo<string, sbyte>( "abc", out sbyte sbyteValue ) );
        Assert.False( SafeConvert.TryTo<string, short>( "abc", out short shortValue ) );
        Assert.False( SafeConvert.TryTo<string, ushort>( "abc", out ushort ushortValue ) );
        Assert.False( SafeConvert.TryTo<string, uint>( "abc", out uint uintValue ) );
        Assert.False( SafeConvert.TryTo<string, long>( "abc", out long longValue ) );
        Assert.False( SafeConvert.TryTo<string, ulong>( "abc", out ulong ulongValue ) );
        Assert.False( SafeConvert.TryTo<string, float>( "abc", out float floatValue ) );
        Assert.False( SafeConvert.TryTo<string, double>( "abc", out double doubleValue ) );
        Assert.False( SafeConvert.TryTo<string, decimal>( "abc", out decimal decimalValue ) );
        Assert.False( SafeConvert.TryTo<string, TimeSpan>( "abc", out TimeSpan timeSpan ) );
        Assert.False( SafeConvert.TryTo<string, DateTimeOffset>( "abc", out DateTimeOffset dateTimeOffset ) );
        Assert.False( SafeConvert.TryTo<string, DateOnly>( "abc", out DateOnly dateOnly ) );
        Assert.False( SafeConvert.TryTo<string, TimeOnly>( "abc", out TimeOnly timeOnly ) );
    }

    /// <summary>
    /// 测试双泛型入口 - 标识与字符目标类型分派
    /// </summary>
    [Fact]
    public void TestTryTo_TwoGenericGuidAndCharTargets() {
        Guid guid = new( "11223344-5566-7788-99aa-bbccddeeff00" );
        Assert.True( SafeConvert.TryTo<string, Guid>( "11223344-5566-7788-99aa-bbccddeeff00", out Guid guidValue ) );
        Assert.Equal( guid, guidValue );
        Assert.False( SafeConvert.TryTo<string, Guid>( "abc", out Guid failedGuid ) );

        Assert.True( SafeConvert.TryTo<string, char>( "A", out char charValue ) );
        Assert.Equal( 'A', charValue );
        Assert.False( SafeConvert.TryTo<string, char>( "AB", out char failedChar ) );
    }

    #endregion

    #region TryToBool 泛型入口

    /// <summary>
    /// 测试泛型入口转 bool - 可空、整数、字符、字节数组与枚举分支
    /// </summary>
    [Fact]
    public void TestTryToBool_GenericSourceTypes() {
        Assert.False( SafeConvert.TryToBool( (bool?)null, out bool fromNull ) );
        Assert.True( SafeConvert.TryToBool( (bool?)true, out bool fromNullableBool ) );
        Assert.True( fromNullableBool );
        Assert.True( SafeConvert.TryToBool( 7, out bool fromInt ) );
        Assert.True( fromInt );
        Assert.True( SafeConvert.TryToBool( (int?)7, out bool fromNullableInt ) );
        Assert.True( fromNullableInt );
        Assert.True( SafeConvert.TryToBool( 'A', out bool fromChar ) );
        Assert.True( fromChar );
        Assert.True( SafeConvert.TryToBool( 7UL, out bool fromULong ) );
        Assert.True( fromULong );
        Assert.True( SafeConvert.TryToBool( (ulong?)7UL, out bool fromNullableULong ) );
        Assert.True( fromNullableULong );

        Assert.True( SafeConvert.TryToBool( new byte[] { 1 }, out bool fromBytes ) );
        Assert.True( fromBytes );
        Assert.False( SafeConvert.TryToBool( Array.Empty<byte>(), out bool fromEmptyBytes ) );

        Assert.True( SafeConvert.TryToBool( ByteRangeEnum.Max, out bool fromEnum ) );
        Assert.True( fromEnum );
        Assert.False( SafeConvert.TryToBool( IgnoredColor.Yellow, out bool fromIgnoredEnum ) );
    }

    #endregion

    #region TryToDateTime 泛型入口

    /// <summary>
    /// 测试泛型入口转日期时间 - 可空、时间戳、字符、偏移量与枚举分支
    /// </summary>
    [Fact]
    public void TestTryToDateTime_GenericSourceTypes() {
        Assert.False( SafeConvert.TryToDateTime( (DateTime?)null, out DateTime fromNull ) );
        DateTime dateTime = new( 2024, 5, 6, 7, 8, 9 );
        Assert.True( SafeConvert.TryToDateTime( (DateTime?)dateTime, out DateTime fromNullable ) );
        Assert.Equal( dateTime, fromNullable );

        Assert.True( SafeConvert.TryToDateTime( 0L, out DateTime fromLong ) );
        Assert.True( SafeConvert.TryToDateTime( (long?)0L, out DateTime fromNullableLong ) );
        Assert.True( SafeConvert.TryToDateTime( 0, out DateTime fromInt ) );
        Assert.True( SafeConvert.TryToDateTime( (int?)0, out DateTime fromNullableInt ) );
        Assert.True( SafeConvert.TryToDateTime( 0u, out DateTime fromUInt ) );
        Assert.True( SafeConvert.TryToDateTime( (uint?)0u, out DateTime fromNullableUInt ) );
        Assert.True( SafeConvert.TryToDateTime( 'A', out DateTime fromChar ) );
        Assert.True( SafeConvert.TryToDateTime( 0UL, out DateTime fromULong ) );

        Assert.True( SafeConvert.TryToDateTime( new DateTimeOffset( dateTime ), out DateTime fromOffset ) );
        Assert.True( SafeConvert.TryToDateTime( DateOnly.FromDateTime( dateTime ), out DateTime fromDateOnly ) );
        Assert.True( SafeConvert.TryToDateTime( ByteRangeEnum.Min, out DateTime fromEnum ) );
        Assert.False( SafeConvert.TryToDateTime( new UnsupportedProbe(), out DateTime fromUnsupported ) );
    }

    #endregion

    #region TryToGuid 泛型入口

    /// <summary>
    /// 测试泛型入口转标识 - 可空、字符串、字符、枚举与不支持类型分支
    /// </summary>
    [Fact]
    public void TestTryToGuid_GenericSourceTypes() {
        Guid guid = new( "11223344-5566-7788-99aa-bbccddeeff00" );
        Assert.False( SafeConvert.TryToGuid( (Guid?)null, out Guid fromNull ) );
        Assert.True( SafeConvert.TryToGuid( (Guid?)guid, out Guid fromNullable ) );
        Assert.Equal( guid, fromNullable );
        Assert.True( SafeConvert.TryToGuid( "11223344-5566-7788-99aa-bbccddeeff00", out Guid fromText ) );
        Assert.Equal( guid, fromText );

        Assert.True( SafeConvert.TryToGuid( 'A', out Guid fromChar ) );
        Assert.False( SafeConvert.TryToGuid( '\0', out Guid fromEmptyChar ) );
        Assert.True( SafeConvert.TryToGuid( ByteRangeEnum.Max, out Guid fromEnum ) );
        Assert.False( SafeConvert.TryToGuid( IgnoredColor.Yellow, out Guid fromIgnoredEnum ) );
        Assert.False( SafeConvert.TryToGuid( new UnsupportedProbe(), out Guid fromUnsupported ) );
        Assert.False( SafeConvert.TryToGuid( 7, out Guid fromInt ) );
    }

    #endregion

    #region TryToTimeOnly 泛型入口

    /// <summary>
    /// 测试泛型入口转时间 - 日期时间、偏移量、时间跨度与不支持类型分支
    /// </summary>
    [Fact]
    public void TestTryToTimeOnly_GenericSourceTypes() {
        DateTime dateTime = new( 2024, 5, 6, 7, 8, 9 );
        Assert.True( SafeConvert.TryToTimeOnly( dateTime, out TimeOnly fromDateTime ) );
        Assert.Equal( new TimeOnly( 7, 8, 9 ), fromDateTime );
        Assert.True( SafeConvert.TryToTimeOnly( new DateTimeOffset( dateTime ), out TimeOnly fromOffset ) );
        Assert.Equal( new TimeOnly( 7, 8, 9 ), fromOffset );
        Assert.True( SafeConvert.TryToTimeOnly( TimeSpan.FromHours( 1 ), out TimeOnly fromTimeSpan ) );
        Assert.Equal( new TimeOnly( 1, 0 ), fromTimeSpan );
        Assert.False( SafeConvert.TryToTimeOnly( TimeSpan.FromDays( 2 ), out TimeOnly fromOutOfRange ) );
        Assert.False( SafeConvert.TryToTimeOnly( 7, out TimeOnly fromInt ) );
    }

    #endregion

    #region 枚举泛型入口

    /// <summary>
    /// 测试枚举双泛型入口 - 非枚举目标与各宽度数值源类型
    /// </summary>
    [Fact]
    public void TestTryParse_GenericSourceTypes() {
        // 目标类型不是枚举
        Assert.False( EnumParser.TryParse<int, int>( 7, out int notEnum ) );

        // 可空与各宽度整数源类型
        Assert.True( EnumParser.TryParse<int?, Int32RangeEnum>( int.MaxValue, out Int32RangeEnum fromNullableInt ) );
        Assert.Equal( Int32RangeEnum.Max, fromNullableInt );
        Assert.True( EnumParser.TryParse<byte, ByteRangeEnum>( byte.MaxValue, out ByteRangeEnum fromByte ) );
        Assert.Equal( ByteRangeEnum.Max, fromByte );
        Assert.True( EnumParser.TryParse<byte?, ByteRangeEnum>( byte.MaxValue, out ByteRangeEnum fromNullableByte ) );
        Assert.Equal( ByteRangeEnum.Max, fromNullableByte );
        Assert.True( EnumParser.TryParse<sbyte, SByteRangeEnum>( sbyte.MinValue, out SByteRangeEnum fromSByte ) );
        Assert.Equal( SByteRangeEnum.Min, fromSByte );
        Assert.True( EnumParser.TryParse<sbyte?, SByteRangeEnum>( sbyte.MinValue, out SByteRangeEnum fromNullableSByte ) );
        Assert.Equal( SByteRangeEnum.Min, fromNullableSByte );
        Assert.True( EnumParser.TryParse<short, Int16RangeEnum>( short.MaxValue, out Int16RangeEnum fromShort ) );
        Assert.Equal( Int16RangeEnum.Max, fromShort );
        Assert.True( EnumParser.TryParse<short?, Int16RangeEnum>( short.MaxValue, out Int16RangeEnum fromNullableShort ) );
        Assert.Equal( Int16RangeEnum.Max, fromNullableShort );
        Assert.True( EnumParser.TryParse<ushort, UInt16RangeEnum>( ushort.MaxValue, out UInt16RangeEnum fromUShort ) );
        Assert.Equal( UInt16RangeEnum.Max, fromUShort );
        Assert.True( EnumParser.TryParse<ushort?, UInt16RangeEnum>( ushort.MaxValue, out UInt16RangeEnum fromNullableUShort ) );
        Assert.Equal( UInt16RangeEnum.Max, fromNullableUShort );
        Assert.True( EnumParser.TryParse<uint?, UInt32RangeEnum>( uint.MaxValue, out UInt32RangeEnum fromNullableUInt ) );
        Assert.Equal( UInt32RangeEnum.Max, fromNullableUInt );
        Assert.True( EnumParser.TryParse<long?, Int64RangeEnum>( long.MaxValue, out Int64RangeEnum fromNullableLong ) );
        Assert.Equal( Int64RangeEnum.Max, fromNullableLong );
        Assert.True( EnumParser.TryParse<ulong?, UInt64RangeEnum>( ulong.MaxValue, out UInt64RangeEnum fromNullableULong ) );
        Assert.Equal( UInt64RangeEnum.Max, fromNullableULong );
    }

    /// <summary>
    /// 测试装箱对象取数值 - 枚举各底层类型与装箱数值类型
    /// </summary>
    [Fact]
    public void TestGetNumericValueFromObject_SourceTypes() {
        Assert.Equal( (Int128)255, EnumParser.GetNumericValueFromObject( ByteRangeEnum.Max ) );
        Assert.Equal( (Int128)sbyte.MinValue, EnumParser.GetNumericValueFromObject( SByteRangeEnum.Min ) );
        Assert.Equal( (Int128)short.MaxValue, EnumParser.GetNumericValueFromObject( Int16RangeEnum.Max ) );
        Assert.Equal( (Int128)ushort.MaxValue, EnumParser.GetNumericValueFromObject( UInt16RangeEnum.Max ) );
        Assert.Equal( (Int128)int.MaxValue, EnumParser.GetNumericValueFromObject( Int32RangeEnum.Max ) );
        Assert.Equal( (Int128)uint.MaxValue, EnumParser.GetNumericValueFromObject( UInt32RangeEnum.Max ) );
        Assert.Equal( (Int128)long.MaxValue, EnumParser.GetNumericValueFromObject( Int64RangeEnum.Max ) );
        Assert.Equal( (Int128)ulong.MaxValue, EnumParser.GetNumericValueFromObject( UInt64RangeEnum.Max ) );

        Assert.Equal( (Int128)7UL, EnumParser.GetNumericValueFromObject( 7UL ) );
        Assert.Equal( (Int128)7L, EnumParser.GetNumericValueFromObject( 7L ) );
        Assert.Equal( (Int128)7u, EnumParser.GetNumericValueFromObject( 7u ) );
        Assert.Equal( (Int128)7, EnumParser.GetNumericValueFromObject( 7 ) );
        Assert.Equal( (Int128)(ushort)7, EnumParser.GetNumericValueFromObject( (ushort)7 ) );
        Assert.Equal( (Int128)(short)7, EnumParser.GetNumericValueFromObject( (short)7 ) );
        Assert.Equal( (Int128)(byte)7, EnumParser.GetNumericValueFromObject( (byte)7 ) );
        Assert.Equal( (Int128)(sbyte)7, EnumParser.GetNumericValueFromObject( (sbyte)7 ) );
        Assert.Null( EnumParser.GetNumericValueFromObject( "7" ) );
    }

    /// <summary>
    /// 测试字符串入口取枚举成员值 - 无解析器时返回失败
    /// </summary>
    [Fact]
    public void TestTryGetNumericValue_WithoutResolver() {
        Assert.False( EnumParser.TryGetNumericValue<IgnoredColor>( "Yellow", out Int128 value ) );
        Assert.Equal( Int128.Zero, value );
    }

    #endregion

    #region SpanCleaner 字节清洗

    /// <summary>
    /// 测试字节跨度清洗 - 全量清洗与限量清洗的空格与 BOM 处理
    /// </summary>
    [Fact]
    public void TestSpanCleaner_TrimByteSpan() {
        byte[] spaces = { (byte)' ', (byte)' ', (byte)'7', (byte)' ', (byte)' ' };
        ReadOnlySpan<byte> trimAll = SpanCleaner.Trim( spaces, true );
        Assert.Equal( 1, trimAll.Length );
        Assert.Equal( (byte)'7', trimAll[0] );

        byte[] withBom = { 0xEF, 0xBB, 0xBF, (byte)'7', 0xEF, 0xBB, 0xBF };
        ReadOnlySpan<byte> bomTrimAll = SpanCleaner.Trim( withBom, true );
        Assert.Equal( 1, bomTrimAll.Length );
        Assert.Equal( (byte)'7', bomTrimAll[0] );

        ReadOnlySpan<byte> bomTrim = SpanCleaner.Trim( withBom );
        Assert.Equal( 1, bomTrim.Length );
        Assert.Equal( (byte)'7', bomTrim[0] );

        byte[] leading = { (byte)' ', (byte)' ', (byte)' ', (byte)'7' };
        ReadOnlySpan<byte> limited = SpanCleaner.Trim( leading );
        Assert.Equal( 2, limited.Length );
        Assert.Equal( (byte)' ', limited[0] );
        Assert.Equal( (byte)'7', limited[1] );
    }

    #endregion
}
