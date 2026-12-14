namespace SafeConverter.Tests;

/// <summary>
/// 装箱入口与字节入口分支测试
/// </summary>
public class SafeConvertObjectEntryTest {

    #region 辅助类型

    /// <summary>
    /// 不受支持的引用类型探针
    /// </summary>
    private sealed class UnsupportedProbe {
    }

    #endregion

    #region TryTo 装箱入口

    /// <summary>
    /// 测试装箱入口按目标类型分派 - 目标类型分支与失败分支
    /// </summary>
    [Fact]
    public void TestTryTo_ObjectTargetDispatch() {
        // 字符串目标:输入非字符串时按不变文化转文本
        Assert.True( SafeConvert.TryTo<string>( (object)7, out string text ) );
        Assert.Equal( "7", text );

        // 字节数组目标:字符串按 UTF-8 编码,其余类型失败
        Assert.True( SafeConvert.TryTo<byte[]>( (object)"AB", out byte[] bytes ) );
        Assert.Equal( new byte[] { 0x41, 0x42 }, bytes );
        Assert.False( SafeConvert.TryTo<byte[]>( (object)7, out byte[] noBytes ) );
        Assert.Null( noBytes );

        // 布尔目标
        Assert.True( SafeConvert.TryTo<bool>( (object)"true", out bool boolValue ) );
        Assert.True( boolValue );
        Assert.True( SafeConvert.TryTo<bool?>( (object)"true", out bool? nullableBool ) );
        Assert.True( nullableBool );

        // 各宽度整数目标
        Assert.True( SafeConvert.TryTo<long>( (object)"7", out long longValue ) );
        Assert.Equal( 7L, longValue );
        Assert.True( SafeConvert.TryTo<long?>( (object)"7", out long? nullableLong ) );
        Assert.Equal( 7L, nullableLong );
        Assert.True( SafeConvert.TryTo<byte>( (object)"7", out byte byteValue ) );
        Assert.Equal( (byte)7, byteValue );
        Assert.True( SafeConvert.TryTo<byte?>( (object)"7", out byte? nullableByte ) );
        Assert.Equal( (byte)7, nullableByte );
        Assert.True( SafeConvert.TryTo<sbyte>( (object)"7", out sbyte sbyteValue ) );
        Assert.Equal( (sbyte)7, sbyteValue );
        Assert.True( SafeConvert.TryTo<sbyte?>( (object)"7", out sbyte? nullableSByte ) );
        Assert.Equal( (sbyte)7, nullableSByte );
        Assert.True( SafeConvert.TryTo<short>( (object)"7", out short shortValue ) );
        Assert.Equal( (short)7, shortValue );
        Assert.True( SafeConvert.TryTo<short?>( (object)"7", out short? nullableShort ) );
        Assert.Equal( (short)7, nullableShort );
        Assert.True( SafeConvert.TryTo<ushort>( (object)"7", out ushort ushortValue ) );
        Assert.Equal( (ushort)7, ushortValue );
        Assert.True( SafeConvert.TryTo<ushort?>( (object)"7", out ushort? nullableUShort ) );
        Assert.Equal( (ushort)7, nullableUShort );
        Assert.True( SafeConvert.TryTo<uint>( (object)"7", out uint uintValue ) );
        Assert.Equal( 7u, uintValue );
        Assert.True( SafeConvert.TryTo<uint?>( (object)"7", out uint? nullableUInt ) );
        Assert.Equal( 7u, nullableUInt );
        Assert.True( SafeConvert.TryTo<ulong>( (object)"7", out ulong ulongValue ) );
        Assert.Equal( 7UL, ulongValue );
        Assert.True( SafeConvert.TryTo<ulong?>( (object)"7", out ulong? nullableULong ) );
        Assert.Equal( 7UL, nullableULong );

        // 浮点目标
        Assert.True( SafeConvert.TryTo<double>( (object)"7.5", out double doubleValue ) );
        Assert.Equal( 7.5d, doubleValue );
        Assert.True( SafeConvert.TryTo<double?>( (object)"7.5", out double? nullableDouble ) );
        Assert.Equal( 7.5d, nullableDouble );
        Assert.True( SafeConvert.TryTo<decimal>( (object)"7.5", out decimal decimalValue ) );
        Assert.Equal( 7.5m, decimalValue );
        Assert.True( SafeConvert.TryTo<decimal?>( (object)"7.5", out decimal? nullableDecimal ) );
        Assert.Equal( 7.5m, nullableDecimal );
        Assert.True( SafeConvert.TryTo<float>( (object)"7.5", out float floatValue ) );
        Assert.Equal( 7.5f, floatValue );
        Assert.True( SafeConvert.TryTo<float?>( (object)"7.5", out float? nullableFloat ) );
        Assert.Equal( 7.5f, nullableFloat );

        // 字符目标
        Assert.True( SafeConvert.TryTo<char?>( (object)"A", out char? nullableChar ) );
        Assert.Equal( 'A', nullableChar );

        // 标识与时间目标:仅断言分派成功且可空目标有值
        Assert.True( SafeConvert.TryTo<Guid>( (object)"11223344-5566-7788-99aa-bbccddeeff00", out Guid guid ) );
        Assert.Equal( new Guid( "11223344-5566-7788-99aa-bbccddeeff00" ), guid );
        Assert.True( SafeConvert.TryTo<Guid?>( (object)"11223344-5566-7788-99aa-bbccddeeff00", out Guid? nullableGuid ) );
        Assert.True( nullableGuid.HasValue );
        Assert.True( SafeConvert.TryTo<DateTime?>( (object)"2024-05-06", out DateTime? nullableDateTime ) );
        Assert.True( nullableDateTime.HasValue );
        Assert.True( SafeConvert.TryTo<DateTimeOffset>( (object)"2024-05-06", out DateTimeOffset dateTimeOffset ) );
        Assert.Equal( 2024, dateTimeOffset.Year );
        Assert.True( SafeConvert.TryTo<DateTimeOffset?>( (object)"2024-05-06", out DateTimeOffset? nullableDateTimeOffset ) );
        Assert.True( nullableDateTimeOffset.HasValue );
        Assert.True( SafeConvert.TryTo<DateOnly?>( (object)"2024-05-06", out DateOnly? nullableDateOnly ) );
        Assert.True( nullableDateOnly.HasValue );
        Assert.True( SafeConvert.TryTo<TimeOnly?>( (object)"07:08:09", out TimeOnly? nullableTimeOnly ) );
        Assert.True( nullableTimeOnly.HasValue );
        Assert.True( SafeConvert.TryTo<TimeSpan?>( (object)"00:01:30", out TimeSpan? nullableTimeSpan ) );
        Assert.Equal( TimeSpan.FromSeconds( 90 ), nullableTimeSpan );

        // 空输入与不支持的目标类型
        Assert.False( SafeConvert.TryTo<int>( (object)null, out int fromNull ) );
        Assert.Equal( 0, fromNull );
        Assert.False( SafeConvert.TryTo<UnsupportedProbe>( (object)"7", out UnsupportedProbe unsupported ) );
        Assert.Null( unsupported );
    }

    /// <summary>
    /// 测试装箱入口目标为 object - 非空原样返回,空输入返回失败
    /// </summary>
    [Fact]
    public void TestTryTo_ObjectTarget() {
        Assert.True( SafeConvert.TryTo<object>( (object)"x", out object fromText ) );
        Assert.True( fromText is string text && text == "x" );
        Assert.True( SafeConvert.TryTo<object>( (object)42, out object fromInt ) );
        Assert.True( fromInt is int number && number == 42 );
        Assert.False( SafeConvert.TryTo<object>( (object)null, out object fromNull ) );
        Assert.Null( fromNull );
    }

    /// <summary>
    /// 测试装箱入口枚举目标 - 输入已是目标枚举类型时同样按定义校验
    /// </summary>
    [Fact]
    public void TestTryTo_EnumTargetValidatesDefinition() {
        Assert.True( SafeConvert.TryTo<TestColor>( (object)TestColor.Green, out TestColor defined ) );
        Assert.Equal( TestColor.Green, defined );

        Assert.False( SafeConvert.TryTo<TestColor>( (object)(TestColor)999, out TestColor undefined ) );
        Assert.Equal( default( TestColor ), undefined );

        Assert.False( SafeConvert.TryTo<TestColor?>( (object)(TestColor)999, out TestColor? nullableUndefined ) );
        Assert.Null( nullableUndefined );

        Assert.False( SafeConvert.TryTo<IgnoredColor>( (object)IgnoredColor.Yellow, out IgnoredColor ignored ) );
        Assert.Equal( default( IgnoredColor ), ignored );

        Assert.True( SafeConvert.TryTo<TestColor>( (object)"Green", out TestColor fromText ) );
        Assert.Equal( TestColor.Green, fromText );
    }

    #endregion

    #region TryToBool 装箱入口

    /// <summary>
    /// 测试装箱入口转 bool - 布尔、枚举、字节数组与各数值类型分支
    /// </summary>
    [Fact]
    public void TestTryToBool_ObjectSourceTypes() {
        // 装箱布尔
        Assert.True( SafeConvert.TryToBool( (object)true, out bool fromBool ) );
        Assert.True( fromBool );
        Assert.True( SafeConvert.TryToBool( (object)false, out bool fromFalse ) );
        Assert.False( fromFalse );

        // 装箱枚举按底层类型判定非零
        Assert.True( SafeConvert.TryToBool( (object)ByteRangeEnum.Max, out bool fromByteEnum ) );
        Assert.True( fromByteEnum );
        Assert.True( SafeConvert.TryToBool( (object)ByteRangeEnum.Min, out bool fromZeroByteEnum ) );
        Assert.False( fromZeroByteEnum );
        Assert.True( SafeConvert.TryToBool( (object)SByteRangeEnum.Max, out bool fromSByteEnum ) );
        Assert.True( fromSByteEnum );
        Assert.True( SafeConvert.TryToBool( (object)Int16RangeEnum.Max, out bool fromInt16Enum ) );
        Assert.True( fromInt16Enum );
        Assert.True( SafeConvert.TryToBool( (object)UInt16RangeEnum.Max, out bool fromUInt16Enum ) );
        Assert.True( fromUInt16Enum );
        Assert.True( SafeConvert.TryToBool( (object)Int32RangeEnum.Max, out bool fromInt32Enum ) );
        Assert.True( fromInt32Enum );
        Assert.True( SafeConvert.TryToBool( (object)UInt32RangeEnum.Max, out bool fromUInt32Enum ) );
        Assert.True( fromUInt32Enum );
        Assert.True( SafeConvert.TryToBool( (object)Int64RangeEnum.Max, out bool fromInt64Enum ) );
        Assert.True( fromInt64Enum );
        Assert.True( SafeConvert.TryToBool( (object)UInt64RangeEnum.Max, out bool fromUInt64Enum ) );
        Assert.True( fromUInt64Enum );

        // 字节数组按首字节判定
        Assert.True( SafeConvert.TryToBool( (object)new byte[] { 1 }, out bool fromBytes ) );
        Assert.True( fromBytes );
        Assert.False( SafeConvert.TryToBool( (object)Array.Empty<byte>(), out bool fromEmptyBytes ) );

        // 各数值类型按非零判定
        Assert.True( SafeConvert.TryToBool( (object)1, out bool fromInt ) );
        Assert.True( fromInt );
        Assert.True( SafeConvert.TryToBool( (object)0, out bool fromZeroInt ) );
        Assert.False( fromZeroInt );
        Assert.True( SafeConvert.TryToBool( (object)1L, out bool fromLong ) );
        Assert.True( fromLong );
        Assert.True( SafeConvert.TryToBool( (object)1d, out bool fromDouble ) );
        Assert.True( fromDouble );
        Assert.True( SafeConvert.TryToBool( (object)1m, out bool fromDecimal ) );
        Assert.True( fromDecimal );
        Assert.True( SafeConvert.TryToBool( (object)'A', out bool fromChar ) );
        Assert.True( fromChar );
        Assert.True( SafeConvert.TryToBool( (object)(byte)1, out bool fromByte ) );
        Assert.True( fromByte );
        Assert.True( SafeConvert.TryToBool( (object)(sbyte)1, out bool fromSByte ) );
        Assert.True( fromSByte );
        Assert.True( SafeConvert.TryToBool( (object)(short)1, out bool fromShort ) );
        Assert.True( fromShort );
        Assert.True( SafeConvert.TryToBool( (object)(ushort)1, out bool fromUShort ) );
        Assert.True( fromUShort );
        Assert.True( SafeConvert.TryToBool( (object)1u, out bool fromUInt ) );
        Assert.True( fromUInt );
        Assert.True( SafeConvert.TryToBool( (object)1UL, out bool fromULong ) );
        Assert.True( fromULong );
        Assert.True( SafeConvert.TryToBool( (object)1f, out bool fromFloat ) );
        Assert.True( fromFloat );

        // 空输入与不支持类型
        Assert.False( SafeConvert.TryToBool( (object)null, out bool fromNull ) );
        Assert.False( SafeConvert.TryToBool( new UnsupportedProbe(), out bool unsupported ) );
    }

    #endregion

    #region TryToByte 泛型入口

    /// <summary>
    /// 测试泛型入口转 byte - 快路径、字节数组、枚举、引用类型与兜底分支
    /// </summary>
    [Fact]
    public void TestTryToByte_GenericSourceTypes() {
        // 可空输入无值
        Assert.False( SafeConvert.TryToByte( (byte?)null, out byte fromNull ) );
        Assert.Equal( 0, fromNull );

        // object 源类型转装箱入口
        Assert.True( SafeConvert.TryToByte<object>( (object)7, out byte fromObject ) );
        Assert.Equal( (byte)7, fromObject );

        // 可空与整数源类型
        Assert.True( SafeConvert.TryToByte( (byte?)7, out byte fromNullableByte ) );
        Assert.Equal( (byte)7, fromNullableByte );
        Assert.True( SafeConvert.TryToByte( 7, out byte fromInt ) );
        Assert.Equal( (byte)7, fromInt );
        Assert.True( SafeConvert.TryToByte( (int?)7, out byte fromNullableInt ) );
        Assert.Equal( (byte)7, fromNullableInt );
        Assert.True( SafeConvert.TryToByte( 7L, out byte fromLong ) );
        Assert.Equal( (byte)7, fromLong );
        Assert.True( SafeConvert.TryToByte( (long?)7L, out byte fromNullableLong ) );
        Assert.Equal( (byte)7, fromNullableLong );

        // 字节数组
        Assert.True( SafeConvert.TryToByte( new byte[] { 7 }, out byte fromBytes ) );
        Assert.Equal( (byte)7, fromBytes );
        Assert.False( SafeConvert.TryToByte( Array.Empty<byte>(), out byte fromEmptyBytes ) );

        // 字符与浮点源类型按范围守卫截断
        Assert.True( SafeConvert.TryToByte( 'A', out byte fromChar ) );
        Assert.Equal( (byte)65, fromChar );
        Assert.True( SafeConvert.TryToByte( 7.9m, out byte fromDecimal ) );
        Assert.Equal( (byte)7, fromDecimal );
        Assert.True( SafeConvert.TryToByte( (decimal?)7.9m, out byte fromNullableDecimal ) );
        Assert.Equal( (byte)7, fromNullableDecimal );
        Assert.True( SafeConvert.TryToByte( 7UL, out byte fromULong ) );
        Assert.Equal( (byte)7, fromULong );
        Assert.True( SafeConvert.TryToByte( (ulong?)7UL, out byte fromNullableULong ) );
        Assert.Equal( (byte)7, fromNullableULong );
        Assert.True( SafeConvert.TryToByte( 7.9f, out byte fromFloat ) );
        Assert.Equal( (byte)7, fromFloat );
        Assert.True( SafeConvert.TryToByte( (float?)7.9f, out byte fromNullableFloat ) );
        Assert.Equal( (byte)7, fromNullableFloat );
        Assert.True( SafeConvert.TryToByte( 7.9d, out byte fromDouble ) );
        Assert.Equal( (byte)7, fromDouble );
        Assert.True( SafeConvert.TryToByte( (double?)7.9d, out byte fromNullableDouble ) );
        Assert.Equal( (byte)7, fromNullableDouble );

        // 枚举源类型
        Assert.True( SafeConvert.TryToByte( ByteRangeEnum.Max, out byte fromEnum ) );
        Assert.Equal( (byte)255, fromEnum );
        Assert.False( SafeConvert.TryToByte( IgnoredColor.Yellow, out byte fromIgnoredEnum ) );

        // 不支持的引用类型转装箱入口
        Assert.False( SafeConvert.TryToByte( new UnsupportedProbe(), out byte fromUnsupportedReference ) );

        // 其余数值类型走兜底分支
        Assert.True( SafeConvert.TryToByte( true, out byte fromBool ) );
        Assert.Equal( (byte)1, fromBool );
        Assert.True( SafeConvert.TryToByte( (bool?)true, out byte fromNullableBool ) );
        Assert.Equal( (byte)1, fromNullableBool );
        Assert.True( SafeConvert.TryToByte( (sbyte)7, out byte fromSByte ) );
        Assert.Equal( (byte)7, fromSByte );
        Assert.True( SafeConvert.TryToByte( (sbyte?)7, out byte fromNullableSByte ) );
        Assert.Equal( (byte)7, fromNullableSByte );
        Assert.True( SafeConvert.TryToByte( (short)7, out byte fromShort ) );
        Assert.Equal( (byte)7, fromShort );
        Assert.True( SafeConvert.TryToByte( (short?)7, out byte fromNullableShort ) );
        Assert.Equal( (byte)7, fromNullableShort );
        Assert.True( SafeConvert.TryToByte( (ushort)7, out byte fromUShort ) );
        Assert.Equal( (byte)7, fromUShort );
        Assert.True( SafeConvert.TryToByte( (ushort?)7, out byte fromNullableUShort ) );
        Assert.Equal( (byte)7, fromNullableUShort );
        Assert.True( SafeConvert.TryToByte( 7u, out byte fromUInt ) );
        Assert.Equal( (byte)7, fromUInt );
        Assert.True( SafeConvert.TryToByte( (uint?)7u, out byte fromNullableUInt ) );
        Assert.Equal( (byte)7, fromNullableUInt );

        // 兜底分支不支持的值类型
        Assert.False( SafeConvert.TryToByte( TimeSpan.FromSeconds( 1 ), out byte fromTimeSpan ) );
        Assert.Equal( 0, fromTimeSpan );
    }

    #endregion

    #region TryToByte 装箱与字符串入口

    /// <summary>
    /// 测试装箱入口转 byte - 各装箱类型分支与失败分支
    /// </summary>
    [Fact]
    public void TestTryToByte_ObjectSourceTypes() {
        Assert.True( SafeConvert.TryToByte( (object)(byte)7, out byte fromByte ) );
        Assert.Equal( (byte)7, fromByte );
        Assert.True( SafeConvert.TryToByte( (object)7, out byte fromInt ) );
        Assert.Equal( (byte)7, fromInt );
        Assert.True( SafeConvert.TryToByte( (object)ByteRangeEnum.Max, out byte fromEnum ) );
        Assert.Equal( (byte)255, fromEnum );
        Assert.False( SafeConvert.TryToByte( (object)IgnoredColor.Yellow, out byte fromIgnoredEnum ) );
        Assert.True( SafeConvert.TryToByte( (object)new byte[] { 7 }, out byte fromBytes ) );
        Assert.Equal( (byte)7, fromBytes );
        Assert.False( SafeConvert.TryToByte( (object)Array.Empty<byte>(), out byte fromEmptyBytes ) );
        Assert.True( SafeConvert.TryToByte( (object)7L, out byte fromLong ) );
        Assert.Equal( (byte)7, fromLong );
        Assert.True( SafeConvert.TryToByte( (object)7.9d, out byte fromDouble ) );
        Assert.Equal( (byte)7, fromDouble );
        Assert.True( SafeConvert.TryToByte( (object)7.9m, out byte fromDecimal ) );
        Assert.Equal( (byte)7, fromDecimal );
        Assert.True( SafeConvert.TryToByte( (object)true, out byte fromBool ) );
        Assert.Equal( (byte)1, fromBool );
        Assert.True( SafeConvert.TryToByte( (object)'A', out byte fromChar ) );
        Assert.Equal( (byte)65, fromChar );
        Assert.True( SafeConvert.TryToByte( (object)(sbyte)7, out byte fromSByte ) );
        Assert.Equal( (byte)7, fromSByte );
        Assert.True( SafeConvert.TryToByte( (object)(short)7, out byte fromShort ) );
        Assert.Equal( (byte)7, fromShort );
        Assert.True( SafeConvert.TryToByte( (object)(ushort)7, out byte fromUShort ) );
        Assert.Equal( (byte)7, fromUShort );
        Assert.True( SafeConvert.TryToByte( (object)7u, out byte fromUInt ) );
        Assert.Equal( (byte)7, fromUInt );
        Assert.True( SafeConvert.TryToByte( (object)7UL, out byte fromULong ) );
        Assert.Equal( (byte)7, fromULong );
        Assert.True( SafeConvert.TryToByte( (object)7.9f, out byte fromFloat ) );
        Assert.Equal( (byte)7, fromFloat );

        // 空输入与不支持类型
        Assert.False( SafeConvert.TryToByte( (object)null, out byte fromNull ) );
        Assert.False( SafeConvert.TryToByte( new UnsupportedProbe(), out byte unsupported ) );
    }

    /// <summary>
    /// 测试字符串入口转 byte - 空字符串输入返回失败
    /// </summary>
    [Fact]
    public void TestTryToByte_NullString() {
        Assert.False( SafeConvert.TryToByte( (string)null, out byte fromNull ) );
        Assert.Equal( 0, fromNull );
    }

    #endregion

    #region TryGetValueFromInstance

    /// <summary>
    /// 测试装箱枚举实例取成员值 - 非枚举、无解析器与各底层类型范围
    /// </summary>
    [Fact]
    public void TestTryGetValueFromInstance_UnderlyingTypes() {
        // 非枚举与无解析器
        Assert.False( EnumParser.TryGetValueFromInstance( 7, out int fromInt ) );
        Assert.False( EnumParser.TryGetValueFromInstance( IgnoredColor.Yellow, out int fromIgnored ) );

        // 窄于 int 的底层类型
        Assert.True( EnumParser.TryGetValueFromInstance( ByteRangeEnum.Max, out int fromByte ) );
        Assert.Equal( 255, fromByte );
        Assert.True( EnumParser.TryGetValueFromInstance( SByteRangeEnum.Min, out int fromSByte ) );
        Assert.Equal( sbyte.MinValue, fromSByte );
        Assert.True( EnumParser.TryGetValueFromInstance( Int16RangeEnum.Max, out int fromInt16 ) );
        Assert.Equal( short.MaxValue, fromInt16 );
        Assert.True( EnumParser.TryGetValueFromInstance( UInt16RangeEnum.Max, out int fromUInt16 ) );
        Assert.Equal( ushort.MaxValue, fromUInt16 );
        Assert.True( EnumParser.TryGetValueFromInstance( Int32RangeEnum.Max, out int fromInt32 ) );
        Assert.Equal( int.MaxValue, fromInt32 );

        // 宽于 int 的底层类型:范围内取值,越界拒绝
        Assert.True( EnumParser.TryGetValueFromInstance( FixUIntEnum.Small, out int fromUInt32 ) );
        Assert.Equal( 1, fromUInt32 );
        Assert.False( EnumParser.TryGetValueFromInstance( FixUIntEnum.Big, out int fromBigUInt32 ) );
        Assert.True( EnumParser.TryGetValueFromInstance( FixLongEnum.Small, out int fromInt64 ) );
        Assert.Equal( 1, fromInt64 );
        Assert.False( EnumParser.TryGetValueFromInstance( FixLongEnum.Big, out int fromBigInt64 ) );
        Assert.True( EnumParser.TryGetValueFromInstance( FixULongEnum.Small, out int fromUInt64 ) );
        Assert.Equal( 1, fromUInt64 );
        Assert.False( EnumParser.TryGetValueFromInstance( FixULongEnum.Big, out int fromBigUInt64 ) );
    }

    #endregion
}
