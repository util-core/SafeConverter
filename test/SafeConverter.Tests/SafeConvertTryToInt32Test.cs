namespace SafeConverter;

/// <summary>
/// 32 位有符号整数尝试转换测试
/// </summary>
public class SafeConvertTryToInt32Test {

    #region TryToInt32

    /// <summary>
    /// 测试尝试转换为 32 位有符号整数 - 字符串成功路径与容错格式
    /// </summary>
    [Fact]
    public void TestTryToInt32_StringSuccess() {
        Assert.True( SafeConvert.TryToInt32( "42", out int plain ) );
        Assert.Equal( 42, plain );
        Assert.True( SafeConvert.TryToInt32( " 42 ", out int cleaned ) );
        Assert.Equal( 42, cleaned );
        Assert.True( SafeConvert.TryToInt32( "0x2A", out int hex ) );
        Assert.Equal( 42, hex );
        Assert.True( SafeConvert.TryToInt32( "12.9", out int truncated ) );
        Assert.Equal( 12, truncated );
    }

    /// <summary>
    /// 测试尝试转换为 32 位有符号整数 - 失败返回 false 且结果为 default
    /// </summary>
    [Fact]
    public void TestTryToInt32_StringFailure() {
        Assert.False( SafeConvert.TryToInt32( "abc", out int invalid ) );
        Assert.Equal( 0, invalid );
        Assert.False( SafeConvert.TryToInt32( string.Empty, out int empty ) );
        Assert.Equal( 0, empty );
        Assert.False( SafeConvert.TryToInt32( (string)null, out int nullInput ) );
        Assert.Equal( 0, nullInput );
        Assert.False( SafeConvert.TryToInt32( "2147483648", out int overflow ) );
        Assert.Equal( 0, overflow );
    }

    /// <summary>
    /// 测试尝试转换为 32 位有符号整数 - 泛型输入与窄化越界
    /// </summary>
    [Fact]
    public void TestTryToInt32_GenericInput() {
        Assert.True( SafeConvert.TryToInt32( 42L, out int fromLong ) );
        Assert.Equal( 42, fromLong );
        Assert.True( SafeConvert.TryToInt32( (byte)7, out int fromByte ) );
        Assert.Equal( 7, fromByte );
        Assert.True( SafeConvert.TryToInt32( 42.9, out int fromDouble ) );
        Assert.Equal( 42, fromDouble );
        Assert.False( SafeConvert.TryToInt32( 2147483648L, out int overflow ) );
        Assert.Equal( 0, overflow );
    }

    /// <summary>
    /// 测试尝试转换为 32 位有符号整数 - 装箱对象输入
    /// </summary>
    [Fact]
    public void TestTryToInt32_ObjectInput() {
        Assert.True( SafeConvert.TryToInt32( (object)42, out int fromInt ) );
        Assert.Equal( 42, fromInt );
        Assert.True( SafeConvert.TryToInt32( (object)"42", out int fromText ) );
        Assert.Equal( 42, fromText );
        Assert.False( SafeConvert.TryToInt32( (object)null, out int nullInput ) );
        Assert.Equal( 0, nullInput );
    }

    /// <summary>
    /// 测试尝试转换为 32 位有符号整数 - 探针枚举经本入口注册解析器
    /// </summary>
    [Fact]
    public void TestTryToInt32_EnumProbeRegistersMetadata() {
        Assert.True( SafeConvert.TryToInt32( TryToInt32ProbeEnum.Two, out int value ) );
        Assert.Equal( 2, value );
    }

    /// <summary>
    /// 测试尝试转换为 32 位有符号整数 - 可空枚举与装箱枚举
    /// </summary>
    [Fact]
    public void TestTryToInt32_EnumNullableAndBoxed() {
        TryToInt32ProbeEnum? nullableEnum = TryToInt32ProbeEnum.Two;
        Assert.True( SafeConvert.TryToInt32( nullableEnum, out int fromNullable ) );
        Assert.Equal( 2, fromNullable );
        Assert.False( SafeConvert.TryToInt32( (TryToInt32ProbeEnum?)null, out int fromNone ) );
        Assert.Equal( 0, fromNone );
        Assert.True( SafeConvert.TryToInt32( (object)TryToInt32ProbeEnum.Two, out int fromBoxed ) );
        Assert.Equal( 2, fromBoxed );
    }

    /// <summary>
    /// 测试尝试转换为 32 位有符号整数 - 全部可空值类型输入与无值输入
    /// </summary>
    [Fact]
    public void TestTryToInt32_NullableInputs() {
        int? nullableInt = 42;
        Assert.True( SafeConvert.TryToInt32( nullableInt, out int fromInt ) );
        Assert.Equal( 42, fromInt );
        double? nullableDouble = 42.9;
        Assert.True( SafeConvert.TryToInt32( nullableDouble, out int fromDouble ) );
        Assert.Equal( 42, fromDouble );
        long? nullableLong = 42L;
        Assert.True( SafeConvert.TryToInt32( nullableLong, out int fromLong ) );
        Assert.Equal( 42, fromLong );
        bool? nullableBool = true;
        Assert.True( SafeConvert.TryToInt32( nullableBool, out int fromBool ) );
        Assert.Equal( 1, fromBool );
        byte? nullableByte = 7;
        Assert.True( SafeConvert.TryToInt32( nullableByte, out int fromByte ) );
        Assert.Equal( 7, fromByte );
        sbyte? nullableSByte = 7;
        Assert.True( SafeConvert.TryToInt32( nullableSByte, out int fromSByte ) );
        Assert.Equal( 7, fromSByte );
        short? nullableShort = 7;
        Assert.True( SafeConvert.TryToInt32( nullableShort, out int fromShort ) );
        Assert.Equal( 7, fromShort );
        ushort? nullableUShort = 7;
        Assert.True( SafeConvert.TryToInt32( nullableUShort, out int fromUShort ) );
        Assert.Equal( 7, fromUShort );
        uint? nullableUInt = 7U;
        Assert.True( SafeConvert.TryToInt32( nullableUInt, out int fromUInt ) );
        Assert.Equal( 7, fromUInt );
        ulong? nullableULong = 7UL;
        Assert.True( SafeConvert.TryToInt32( nullableULong, out int fromULong ) );
        Assert.Equal( 7, fromULong );
        float? nullableFloat = 7.9f;
        Assert.True( SafeConvert.TryToInt32( nullableFloat, out int fromFloat ) );
        Assert.Equal( 7, fromFloat );
        decimal? nullableDecimal = 7.9m;
        Assert.True( SafeConvert.TryToInt32( nullableDecimal, out int fromDecimal ) );
        Assert.Equal( 7, fromDecimal );
        Assert.False( SafeConvert.TryToInt32( (int?)null, out int noValue ) );
        Assert.Equal( 0, noValue );
    }

    /// <summary>
    /// 测试尝试转换为 32 位有符号整数 - 全部可空值类型无值输入返回失败且结果为 default
    /// </summary>
    [Fact]
    public void TestTryToInt32_AllNullableNone() {
        Assert.False( SafeConvert.TryToInt32( (int?)null, out int noInt ) );
        Assert.Equal( 0, noInt );
        Assert.False( SafeConvert.TryToInt32( (long?)null, out int noLong ) );
        Assert.Equal( 0, noLong );
        Assert.False( SafeConvert.TryToInt32( (double?)null, out int noDouble ) );
        Assert.Equal( 0, noDouble );
        Assert.False( SafeConvert.TryToInt32( (decimal?)null, out int noDecimal ) );
        Assert.Equal( 0, noDecimal );
        Assert.False( SafeConvert.TryToInt32( (uint?)null, out int noUInt ) );
        Assert.Equal( 0, noUInt );
        Assert.False( SafeConvert.TryToInt32( (ulong?)null, out int noULong ) );
        Assert.Equal( 0, noULong );
        Assert.False( SafeConvert.TryToInt32( (float?)null, out int noFloat ) );
        Assert.Equal( 0, noFloat );
        Assert.False( SafeConvert.TryToInt32( (char?)null, out int noChar ) );
        Assert.Equal( 0, noChar );
        Assert.False( SafeConvert.TryToInt32( (bool?)null, out int noBool ) );
        Assert.Equal( 0, noBool );
        Assert.False( SafeConvert.TryToInt32( (byte?)null, out int noByte ) );
        Assert.Equal( 0, noByte );
        Assert.False( SafeConvert.TryToInt32( (sbyte?)null, out int noSByte ) );
        Assert.Equal( 0, noSByte );
        Assert.False( SafeConvert.TryToInt32( (short?)null, out int noShort ) );
        Assert.Equal( 0, noShort );
        Assert.False( SafeConvert.TryToInt32( (ushort?)null, out int noUShort ) );
        Assert.Equal( 0, noUShort );
    }

    /// <summary>
    /// 测试尝试转换为 32 位有符号整数 - 全部非可空值类型输入
    /// </summary>
    [Fact]
    public void TestTryToInt32_AllValueTypeInputs() {
        Assert.True( SafeConvert.TryToInt32( 42, out int fromInt ) );
        Assert.Equal( 42, fromInt );
        Assert.True( SafeConvert.TryToInt32( true, out int fromBool ) );
        Assert.Equal( 1, fromBool );
        Assert.True( SafeConvert.TryToInt32( (byte)7, out int fromByte ) );
        Assert.Equal( 7, fromByte );
        Assert.True( SafeConvert.TryToInt32( (sbyte)7, out int fromSByte ) );
        Assert.Equal( 7, fromSByte );
        Assert.True( SafeConvert.TryToInt32( (short)7, out int fromShort ) );
        Assert.Equal( 7, fromShort );
        Assert.True( SafeConvert.TryToInt32( (ushort)7, out int fromUShort ) );
        Assert.Equal( 7, fromUShort );
        Assert.True( SafeConvert.TryToInt32( 7U, out int fromUInt ) );
        Assert.Equal( 7, fromUInt );
        Assert.True( SafeConvert.TryToInt32( 7UL, out int fromULong ) );
        Assert.Equal( 7, fromULong );
        Assert.True( SafeConvert.TryToInt32( 7.9f, out int fromFloat ) );
        Assert.Equal( 7, fromFloat );
        Assert.True( SafeConvert.TryToInt32( 7.9m, out int fromDecimal ) );
        Assert.Equal( 7, fromDecimal );
        Assert.True( SafeConvert.TryToInt32( 'A', out int fromChar ) );
        Assert.Equal( 65, fromChar );
    }

    /// <summary>
    /// 测试尝试转换为 32 位有符号整数 - 装箱对象的全部类型分支与不支持类型
    /// </summary>
    [Fact]
    public void TestTryToInt32_ObjectAllTypes() {
        Assert.True( SafeConvert.TryToInt32( (object)false, out int fromBool ) );
        Assert.Equal( 0, fromBool );
        Assert.True( SafeConvert.TryToInt32( (object)'A', out int fromChar ) );
        Assert.Equal( 65, fromChar );
        Assert.True( SafeConvert.TryToInt32( (object)(byte)7, out int fromByte ) );
        Assert.Equal( 7, fromByte );
        Assert.True( SafeConvert.TryToInt32( (object)(sbyte)7, out int fromSByte ) );
        Assert.Equal( 7, fromSByte );
        Assert.True( SafeConvert.TryToInt32( (object)(short)7, out int fromShort ) );
        Assert.Equal( 7, fromShort );
        Assert.True( SafeConvert.TryToInt32( (object)(ushort)7, out int fromUShort ) );
        Assert.Equal( 7, fromUShort );
        Assert.True( SafeConvert.TryToInt32( (object)7U, out int fromUInt ) );
        Assert.Equal( 7, fromUInt );
        Assert.True( SafeConvert.TryToInt32( (object)7UL, out int fromULong ) );
        Assert.Equal( 7, fromULong );
        Assert.True( SafeConvert.TryToInt32( (object)7.9f, out int fromFloat ) );
        Assert.Equal( 7, fromFloat );
        Assert.True( SafeConvert.TryToInt32( (object)7.9, out int fromDouble ) );
        Assert.Equal( 7, fromDouble );
        Assert.True( SafeConvert.TryToInt32( (object)7.9m, out int fromDecimal ) );
        Assert.Equal( 7, fromDecimal );
        Assert.True( SafeConvert.TryToInt32( (object)new byte[] { 42, 0, 0, 0 }, out int fromBytes ) );
        Assert.Equal( 42, fromBytes );
        Assert.False( SafeConvert.TryToInt32( new object(), out int unsupported ) );
        Assert.Equal( 0, unsupported );
    }

    /// <summary>
    /// 测试尝试转换为 32 位有符号整数 - 各数值类型越界返回失败
    /// </summary>
    [Fact]
    public void TestTryToInt32_OverflowAllNumeric() {
        Assert.False( SafeConvert.TryToInt32( uint.MaxValue, out int fromUInt ) );
        Assert.Equal( 0, fromUInt );
        Assert.False( SafeConvert.TryToInt32( ulong.MaxValue, out int fromULong ) );
        Assert.Equal( 0, fromULong );
        Assert.False( SafeConvert.TryToInt32( float.MaxValue, out int fromFloat ) );
        Assert.Equal( 0, fromFloat );
        Assert.False( SafeConvert.TryToInt32( double.MaxValue, out int fromDouble ) );
        Assert.Equal( 0, fromDouble );
        Assert.False( SafeConvert.TryToInt32( decimal.MaxValue, out int fromDecimal ) );
        Assert.Equal( 0, fromDecimal );
    }

    #endregion

    #region TryTo

    /// <summary>
    /// 测试通用尝试转换 - 转发到具名入口且可空目标保持语义
    /// </summary>
    [Fact]
    public void TestTryTo_ForwardsToInt32() {
        Assert.True( SafeConvert.TryTo<int>( "42", out int generic ) );
        Assert.Equal( 42, generic );
        Assert.False( SafeConvert.TryTo<int>( "abc", out int failed ) );
        Assert.Equal( 0, failed );
        Assert.True( SafeConvert.TryTo<int?>( "42", out int? nullable ) );
        Assert.Equal( 42, nullable );
    }

    #endregion
}
