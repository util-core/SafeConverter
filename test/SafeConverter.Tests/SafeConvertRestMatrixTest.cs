namespace SafeConverter;

/// <summary>
/// 泛型与装箱入口兜底分支矩阵测试
/// </summary>
public class SafeConvertRestMatrixTest {

    #region 断言辅助

    /// <summary>
    /// 断言转换的成功标记与输出值
    /// </summary>
    private static void Expect<TInput, TTarget>( TInput input, bool expectedOk, TTarget expectedValue, string name, Func<TInput, (bool, TTarget)> convert ) {
        (bool ok, TTarget value) = convert( input );
        Assert.True( ok == expectedOk, $"{name}: 成功标记期望 {expectedOk}, 实际 {ok}" );
        Assert.Equal( expectedValue, value );
    }

    /// <summary>
    /// 泛型入口转 bool
    /// </summary>
    private static (bool, bool) ToBool<T>( T input ) {
        bool ok = SafeConvert.TryToBool<T>( input, out bool result );
        return ( ok, result );
    }

    /// <summary>
    /// 泛型入口转 sbyte
    /// </summary>
    private static (bool, sbyte) ToSByte<T>( T input ) {
        bool ok = SafeConvert.TryToSByte<T>( input, out sbyte result );
        return ( ok, result );
    }

    /// <summary>
    /// 泛型入口转 short
    /// </summary>
    private static (bool, short) ToInt16<T>( T input ) {
        bool ok = SafeConvert.TryToInt16<T>( input, out short result );
        return ( ok, result );
    }

    /// <summary>
    /// 泛型入口转 ushort
    /// </summary>
    private static (bool, ushort) ToUInt16<T>( T input ) {
        bool ok = SafeConvert.TryToUInt16<T>( input, out ushort result );
        return ( ok, result );
    }

    /// <summary>
    /// 泛型入口转 uint
    /// </summary>
    private static (bool, uint) ToUInt32<T>( T input ) {
        bool ok = SafeConvert.TryToUInt32<T>( input, out uint result );
        return ( ok, result );
    }

    /// <summary>
    /// 泛型入口转 long
    /// </summary>
    private static (bool, long) ToInt64<T>( T input ) {
        bool ok = SafeConvert.TryToInt64<T>( input, out long result );
        return ( ok, result );
    }

    /// <summary>
    /// 泛型入口转 ulong
    /// </summary>
    private static (bool, ulong) ToUInt64<T>( T input ) {
        bool ok = SafeConvert.TryToUInt64<T>( input, out ulong result );
        return ( ok, result );
    }

    /// <summary>
    /// 泛型入口转 float
    /// </summary>
    private static (bool, float) ToSingle<T>( T input ) {
        bool ok = SafeConvert.TryToSingle<T>( input, out float result );
        return ( ok, result );
    }

    /// <summary>
    /// 泛型入口转 double
    /// </summary>
    private static (bool, double) ToDouble<T>( T input ) {
        bool ok = SafeConvert.TryToDouble<T>( input, out double result );
        return ( ok, result );
    }

    /// <summary>
    /// 泛型入口转 decimal
    /// </summary>
    private static (bool, decimal) ToDecimal<T>( T input ) {
        bool ok = SafeConvert.TryToDecimal<T>( input, out decimal result );
        return ( ok, result );
    }

    /// <summary>
    /// 装箱入口转 sbyte
    /// </summary>
    private static (bool, sbyte) ToSByteFromObject( object input ) {
        bool ok = SafeConvert.TryToSByte( input, out sbyte result );
        return ( ok, result );
    }

    /// <summary>
    /// 装箱入口转 short
    /// </summary>
    private static (bool, short) ToInt16FromObject( object input ) {
        bool ok = SafeConvert.TryToInt16( input, out short result );
        return ( ok, result );
    }

    /// <summary>
    /// 装箱入口转 ushort
    /// </summary>
    private static (bool, ushort) ToUInt16FromObject( object input ) {
        bool ok = SafeConvert.TryToUInt16( input, out ushort result );
        return ( ok, result );
    }

    /// <summary>
    /// 装箱入口转 uint
    /// </summary>
    private static (bool, uint) ToUInt32FromObject( object input ) {
        bool ok = SafeConvert.TryToUInt32( input, out uint result );
        return ( ok, result );
    }

    /// <summary>
    /// 装箱入口转 long
    /// </summary>
    private static (bool, long) ToInt64FromObject( object input ) {
        bool ok = SafeConvert.TryToInt64( input, out long result );
        return ( ok, result );
    }

    /// <summary>
    /// 装箱入口转 ulong
    /// </summary>
    private static (bool, ulong) ToUInt64FromObject( object input ) {
        bool ok = SafeConvert.TryToUInt64( input, out ulong result );
        return ( ok, result );
    }

    /// <summary>
    /// 装箱入口转 float
    /// </summary>
    private static (bool, float) ToSingleFromObject( object input ) {
        bool ok = SafeConvert.TryToSingle( input, out float result );
        return ( ok, result );
    }

    /// <summary>
    /// 装箱入口转 double
    /// </summary>
    private static (bool, double) ToDoubleFromObject( object input ) {
        bool ok = SafeConvert.TryToDouble( input, out double result );
        return ( ok, result );
    }

    /// <summary>
    /// 装箱入口转 decimal
    /// </summary>
    private static (bool, decimal) ToDecimalFromObject( object input ) {
        bool ok = SafeConvert.TryToDecimal( input, out decimal result );
        return ( ok, result );
    }

    #endregion

    #region TryToBool 兜底分支

    /// <summary>
    /// 测试泛型入口转 bool - 兜底分支的其余源类型按非零判定
    /// </summary>
    [Fact]
    public void TestTryToBool_RestSourceTypes() {
        Expect<long, bool>( 7L, true, true, "long", ToBool );
        Expect<long?, bool>( 7L, true, true, "long?", ToBool );
        Expect<double, bool>( 7d, true, true, "double", ToBool );
        Expect<double?, bool>( 7d, true, true, "double?", ToBool );
        Expect<byte, bool>( 7, true, true, "byte", ToBool );
        Expect<byte?, bool>( 7, true, true, "byte?", ToBool );
        Expect<sbyte, bool>( 7, true, true, "sbyte", ToBool );
        Expect<sbyte?, bool>( 7, true, true, "sbyte?", ToBool );
        Expect<short, bool>( 7, true, true, "short", ToBool );
        Expect<short?, bool>( 7, true, true, "short?", ToBool );
        Expect<ushort, bool>( 7, true, true, "ushort", ToBool );
        Expect<ushort?, bool>( 7, true, true, "ushort?", ToBool );
        Expect<uint, bool>( 7u, true, true, "uint", ToBool );
        Expect<uint?, bool>( 7u, true, true, "uint?", ToBool );
        Expect<float, bool>( 7f, true, true, "float", ToBool );
        Expect<float?, bool>( 7f, true, true, "float?", ToBool );
        Expect<decimal, bool>( 7m, true, true, "decimal", ToBool );
        Expect<decimal?, bool>( 7m, true, true, "decimal?", ToBool );

        // 零值按 false 返回且成功标记为 true
        Expect<long, bool>( 0L, true, false, "long 零值", ToBool );
        Expect<double, bool>( 0d, true, false, "double 零值", ToBool );
        Expect<byte, bool>( 0, true, false, "byte 零值", ToBool );
        Expect<sbyte, bool>( 0, true, false, "sbyte 零值", ToBool );
        Expect<short, bool>( 0, true, false, "short 零值", ToBool );
        Expect<ushort, bool>( 0, true, false, "ushort 零值", ToBool );
        Expect<uint, bool>( 0u, true, false, "uint 零值", ToBool );
        Expect<float, bool>( 0f, true, false, "float 零值", ToBool );
        Expect<decimal, bool>( 0m, true, false, "decimal 零值", ToBool );
    }

    #endregion

    #region TryToSByte 兜底分支

    /// <summary>
    /// 测试泛型入口转 sbyte - 兜底分支的其余源类型与越界拒绝
    /// </summary>
    [Fact]
    public void TestTryToSByte_RestSourceTypes() {
        Expect<bool, sbyte>( true, true, 1, "bool", ToSByte );
        Expect<bool?, sbyte>( true, true, 1, "bool?", ToSByte );
        Expect<byte, sbyte>( 7, true, 7, "byte", ToSByte );
        Expect<byte?, sbyte>( 7, true, 7, "byte?", ToSByte );
        Expect<short, sbyte>( 7, true, 7, "short", ToSByte );
        Expect<short?, sbyte>( 7, true, 7, "short?", ToSByte );
        Expect<ushort, sbyte>( 7, true, 7, "ushort", ToSByte );
        Expect<ushort?, sbyte>( 7, true, 7, "ushort?", ToSByte );
        Expect<uint, sbyte>( 7u, true, 7, "uint", ToSByte );
        Expect<uint?, sbyte>( 7u, true, 7, "uint?", ToSByte );
        Expect<long, sbyte>( 7L, true, 7, "long", ToSByte );
        Expect<long?, sbyte>( 7L, true, 7, "long?", ToSByte );
        Expect<ulong, sbyte>( 7UL, true, 7, "ulong", ToSByte );
        Expect<ulong?, sbyte>( 7UL, true, 7, "ulong?", ToSByte );
        Expect<float, sbyte>( 7.9f, true, 7, "float 截断", ToSByte );
        Expect<float?, sbyte>( 7.9f, true, 7, "float? 截断", ToSByte );
        Expect<double, sbyte>( 7.9d, true, 7, "double 截断", ToSByte );
        Expect<double?, sbyte>( 7.9d, true, 7, "double? 截断", ToSByte );
        Expect<decimal, sbyte>( 7.9m, true, 7, "decimal 截断", ToSByte );
        Expect<decimal?, sbyte>( 7.9m, true, 7, "decimal? 截断", ToSByte );

        // 越界拒绝且输出默认值
        Expect<byte, sbyte>( 200, false, 0, "byte 越界", ToSByte );
        Expect<short, sbyte>( 300, false, 0, "short 越界", ToSByte );
        Expect<ushort, sbyte>( 300, false, 0, "ushort 越界", ToSByte );
        Expect<uint, sbyte>( 300u, false, 0, "uint 越界", ToSByte );
        Expect<long, sbyte>( 300L, false, 0, "long 越界", ToSByte );
        Expect<ulong, sbyte>( 300UL, false, 0, "ulong 越界", ToSByte );
        Expect<float, sbyte>( 300f, false, 0, "float 越界", ToSByte );
        Expect<double, sbyte>( 300d, false, 0, "double 越界", ToSByte );
        Expect<decimal, sbyte>( 300m, false, 0, "decimal 越界", ToSByte );
    }

    /// <summary>
    /// 测试装箱入口转 sbyte - 兜底分支的其余类型与字节数组
    /// </summary>
    [Fact]
    public void TestTryToSByte_ObjectRestSourceTypes() {
        Expect<object, sbyte>( true, true, 1, "bool", ToSByteFromObject );
        Expect<object, sbyte>( 'A', true, 65, "char", ToSByteFromObject );
        Expect<object, sbyte>( (byte)7, true, 7, "byte", ToSByteFromObject );
        Expect<object, sbyte>( (short)7, true, 7, "short", ToSByteFromObject );
        Expect<object, sbyte>( (ushort)7, true, 7, "ushort", ToSByteFromObject );
        Expect<object, sbyte>( 7u, true, 7, "uint", ToSByteFromObject );
        Expect<object, sbyte>( 7L, true, 7, "long", ToSByteFromObject );
        Expect<object, sbyte>( 7UL, true, 7, "ulong", ToSByteFromObject );
        Expect<object, sbyte>( 7.9f, true, 7, "float 截断", ToSByteFromObject );
        Expect<object, sbyte>( 7.9d, true, 7, "double 截断", ToSByteFromObject );
        Expect<object, sbyte>( 7.9m, true, 7, "decimal 截断", ToSByteFromObject );
        Expect<object, sbyte>( new byte[] { 7 }, true, 7, "byte[]", ToSByteFromObject );
        Expect<object, sbyte>( (short)300, false, 0, "short 越界", ToSByteFromObject );
        Expect<object, sbyte>( Array.Empty<byte>(), false, 0, "byte[] 长度不足", ToSByteFromObject );
    }

    #endregion

    #region TryToInt16 兜底分支

    /// <summary>
    /// 测试泛型入口转 short - 兜底分支的其余源类型与越界拒绝
    /// </summary>
    [Fact]
    public void TestTryToInt16_RestSourceTypes() {
        Expect<bool, short>( true, true, 1, "bool", ToInt16 );
        Expect<bool?, short>( true, true, 1, "bool?", ToInt16 );
        Expect<byte, short>( 7, true, 7, "byte", ToInt16 );
        Expect<byte?, short>( 7, true, 7, "byte?", ToInt16 );
        Expect<sbyte, short>( 7, true, 7, "sbyte", ToInt16 );
        Expect<sbyte?, short>( 7, true, 7, "sbyte?", ToInt16 );
        Expect<ushort, short>( 7, true, 7, "ushort", ToInt16 );
        Expect<ushort?, short>( 7, true, 7, "ushort?", ToInt16 );
        Expect<uint, short>( 7u, true, 7, "uint", ToInt16 );
        Expect<uint?, short>( 7u, true, 7, "uint?", ToInt16 );
        Expect<long, short>( 7L, true, 7, "long", ToInt16 );
        Expect<long?, short>( 7L, true, 7, "long?", ToInt16 );
        Expect<ulong, short>( 7UL, true, 7, "ulong", ToInt16 );
        Expect<ulong?, short>( 7UL, true, 7, "ulong?", ToInt16 );
        Expect<float, short>( 7.9f, true, 7, "float 截断", ToInt16 );
        Expect<float?, short>( 7.9f, true, 7, "float? 截断", ToInt16 );
        Expect<double, short>( 7.9d, true, 7, "double 截断", ToInt16 );
        Expect<double?, short>( 7.9d, true, 7, "double? 截断", ToInt16 );
        Expect<decimal, short>( 7.9m, true, 7, "decimal 截断", ToInt16 );
        Expect<decimal?, short>( 7.9m, true, 7, "decimal? 截断", ToInt16 );

        Expect<ushort, short>( 40000, false, 0, "ushort 越界", ToInt16 );
        Expect<uint, short>( 40000u, false, 0, "uint 越界", ToInt16 );
        Expect<long, short>( 40000L, false, 0, "long 越界", ToInt16 );
        Expect<ulong, short>( 40000UL, false, 0, "ulong 越界", ToInt16 );
        Expect<float, short>( 40000f, false, 0, "float 越界", ToInt16 );
        Expect<double, short>( 40000d, false, 0, "double 越界", ToInt16 );
        Expect<decimal, short>( 40000m, false, 0, "decimal 越界", ToInt16 );
    }

    /// <summary>
    /// 测试装箱入口转 short - 兜底分支的其余类型与字节数组
    /// </summary>
    [Fact]
    public void TestTryToInt16_ObjectRestSourceTypes() {
        Expect<object, short>( true, true, 1, "bool", ToInt16FromObject );
        Expect<object, short>( 'A', true, 65, "char", ToInt16FromObject );
        Expect<object, short>( (byte)7, true, 7, "byte", ToInt16FromObject );
        Expect<object, short>( (sbyte)7, true, 7, "sbyte", ToInt16FromObject );
        Expect<object, short>( (ushort)7, true, 7, "ushort", ToInt16FromObject );
        Expect<object, short>( 7u, true, 7, "uint", ToInt16FromObject );
        Expect<object, short>( 7L, true, 7, "long", ToInt16FromObject );
        Expect<object, short>( 7UL, true, 7, "ulong", ToInt16FromObject );
        Expect<object, short>( 7.9f, true, 7, "float 截断", ToInt16FromObject );
        Expect<object, short>( 7.9d, true, 7, "double 截断", ToInt16FromObject );
        Expect<object, short>( 7.9m, true, 7, "decimal 截断", ToInt16FromObject );
        Expect<object, short>( new byte[] { 7, 0 }, true, 7, "byte[]", ToInt16FromObject );
        Expect<object, short>( (ushort)40000, false, 0, "ushort 越界", ToInt16FromObject );
    }

    #endregion

    #region TryToUInt16 兜底分支

    /// <summary>
    /// 测试泛型入口转 ushort - 兜底分支的其余源类型与负值越界拒绝
    /// </summary>
    [Fact]
    public void TestTryToUInt16_RestSourceTypes() {
        Expect<bool, ushort>( true, true, 1, "bool", ToUInt16 );
        Expect<bool?, ushort>( true, true, 1, "bool?", ToUInt16 );
        Expect<byte, ushort>( 7, true, 7, "byte", ToUInt16 );
        Expect<byte?, ushort>( 7, true, 7, "byte?", ToUInt16 );
        Expect<sbyte, ushort>( 7, true, 7, "sbyte", ToUInt16 );
        Expect<sbyte?, ushort>( 7, true, 7, "sbyte?", ToUInt16 );
        Expect<short, ushort>( 7, true, 7, "short", ToUInt16 );
        Expect<short?, ushort>( 7, true, 7, "short?", ToUInt16 );
        Expect<uint, ushort>( 7u, true, 7, "uint", ToUInt16 );
        Expect<uint?, ushort>( 7u, true, 7, "uint?", ToUInt16 );
        Expect<long, ushort>( 7L, true, 7, "long", ToUInt16 );
        Expect<long?, ushort>( 7L, true, 7, "long?", ToUInt16 );
        Expect<ulong, ushort>( 7UL, true, 7, "ulong", ToUInt16 );
        Expect<ulong?, ushort>( 7UL, true, 7, "ulong?", ToUInt16 );
        Expect<float, ushort>( 7.9f, true, 7, "float 截断", ToUInt16 );
        Expect<float?, ushort>( 7.9f, true, 7, "float? 截断", ToUInt16 );
        Expect<double, ushort>( 7.9d, true, 7, "double 截断", ToUInt16 );
        Expect<double?, ushort>( 7.9d, true, 7, "double? 截断", ToUInt16 );
        Expect<decimal, ushort>( 7.9m, true, 7, "decimal 截断", ToUInt16 );
        Expect<decimal?, ushort>( 7.9m, true, 7, "decimal? 截断", ToUInt16 );

        Expect<sbyte, ushort>( -1, false, 0, "sbyte 负值", ToUInt16 );
        Expect<short, ushort>( -1, false, 0, "short 负值", ToUInt16 );
        Expect<long, ushort>( -1L, false, 0, "long 负值", ToUInt16 );
        Expect<float, ushort>( -1f, false, 0, "float 负值", ToUInt16 );
        Expect<uint, ushort>( 70000u, false, 0, "uint 越界", ToUInt16 );
        Expect<long, ushort>( 70000L, false, 0, "long 越界", ToUInt16 );
        Expect<ulong, ushort>( 70000UL, false, 0, "ulong 越界", ToUInt16 );
        Expect<double, ushort>( 70000d, false, 0, "double 越界", ToUInt16 );
    }

    /// <summary>
    /// 测试装箱入口转 ushort - 兜底分支的其余类型与字节数组
    /// </summary>
    [Fact]
    public void TestTryToUInt16_ObjectRestSourceTypes() {
        Expect<object, ushort>( true, true, 1, "bool", ToUInt16FromObject );
        Expect<object, ushort>( 'A', true, 65, "char", ToUInt16FromObject );
        Expect<object, ushort>( (byte)7, true, 7, "byte", ToUInt16FromObject );
        Expect<object, ushort>( (sbyte)7, true, 7, "sbyte", ToUInt16FromObject );
        Expect<object, ushort>( (short)7, true, 7, "short", ToUInt16FromObject );
        Expect<object, ushort>( 7u, true, 7, "uint", ToUInt16FromObject );
        Expect<object, ushort>( 7L, true, 7, "long", ToUInt16FromObject );
        Expect<object, ushort>( 7UL, true, 7, "ulong", ToUInt16FromObject );
        Expect<object, ushort>( 7.9f, true, 7, "float 截断", ToUInt16FromObject );
        Expect<object, ushort>( 7.9d, true, 7, "double 截断", ToUInt16FromObject );
        Expect<object, ushort>( 7.9m, true, 7, "decimal 截断", ToUInt16FromObject );
        Expect<object, ushort>( new byte[] { 7, 0 }, true, 7, "byte[]", ToUInt16FromObject );
        Expect<object, ushort>( (sbyte)-1, false, 0, "sbyte 负值", ToUInt16FromObject );
    }

    #endregion

    #region TryToUInt32 兜底分支

    /// <summary>
    /// 测试泛型入口转 uint - 兜底分支的其余源类型与负值越界拒绝
    /// </summary>
    [Fact]
    public void TestTryToUInt32_RestSourceTypes() {
        Expect<bool, uint>( true, true, 1u, "bool", ToUInt32 );
        Expect<bool?, uint>( true, true, 1u, "bool?", ToUInt32 );
        Expect<byte, uint>( 7, true, 7u, "byte", ToUInt32 );
        Expect<byte?, uint>( 7, true, 7u, "byte?", ToUInt32 );
        Expect<sbyte, uint>( 7, true, 7u, "sbyte", ToUInt32 );
        Expect<sbyte?, uint>( 7, true, 7u, "sbyte?", ToUInt32 );
        Expect<short, uint>( 7, true, 7u, "short", ToUInt32 );
        Expect<short?, uint>( 7, true, 7u, "short?", ToUInt32 );
        Expect<ushort, uint>( 7, true, 7u, "ushort", ToUInt32 );
        Expect<ushort?, uint>( 7, true, 7u, "ushort?", ToUInt32 );
        Expect<long, uint>( 7L, true, 7u, "long", ToUInt32 );
        Expect<long?, uint>( 7L, true, 7u, "long?", ToUInt32 );
        Expect<ulong, uint>( 7UL, true, 7u, "ulong", ToUInt32 );
        Expect<ulong?, uint>( 7UL, true, 7u, "ulong?", ToUInt32 );
        Expect<float, uint>( 7.9f, true, 7u, "float 截断", ToUInt32 );
        Expect<float?, uint>( 7.9f, true, 7u, "float? 截断", ToUInt32 );
        Expect<double, uint>( 7.9d, true, 7u, "double 截断", ToUInt32 );
        Expect<double?, uint>( 7.9d, true, 7u, "double? 截断", ToUInt32 );
        Expect<decimal, uint>( 7.9m, true, 7u, "decimal 截断", ToUInt32 );
        Expect<decimal?, uint>( 7.9m, true, 7u, "decimal? 截断", ToUInt32 );

        Expect<sbyte, uint>( -1, false, 0u, "sbyte 负值", ToUInt32 );
        Expect<short, uint>( -1, false, 0u, "short 负值", ToUInt32 );
        Expect<long, uint>( -1L, false, 0u, "long 负值", ToUInt32 );
        Expect<long, uint>( 5000000000L, false, 0u, "long 越界", ToUInt32 );
        Expect<ulong, uint>( 5000000000UL, false, 0u, "ulong 越界", ToUInt32 );
        Expect<double, uint>( 5000000000d, false, 0u, "double 越界", ToUInt32 );
        Expect<decimal, uint>( 5000000000m, false, 0u, "decimal 越界", ToUInt32 );
    }

    /// <summary>
    /// 测试装箱入口转 uint - 兜底分支的其余类型与字节数组
    /// </summary>
    [Fact]
    public void TestTryToUInt32_ObjectRestSourceTypes() {
        Expect<object, uint>( true, true, 1u, "bool", ToUInt32FromObject );
        Expect<object, uint>( 'A', true, 65u, "char", ToUInt32FromObject );
        Expect<object, uint>( (byte)7, true, 7u, "byte", ToUInt32FromObject );
        Expect<object, uint>( (sbyte)7, true, 7u, "sbyte", ToUInt32FromObject );
        Expect<object, uint>( (short)7, true, 7u, "short", ToUInt32FromObject );
        Expect<object, uint>( (ushort)7, true, 7u, "ushort", ToUInt32FromObject );
        Expect<object, uint>( 7L, true, 7u, "long", ToUInt32FromObject );
        Expect<object, uint>( 7UL, true, 7u, "ulong", ToUInt32FromObject );
        Expect<object, uint>( 7.9f, true, 7u, "float 截断", ToUInt32FromObject );
        Expect<object, uint>( 7.9d, true, 7u, "double 截断", ToUInt32FromObject );
        Expect<object, uint>( 7.9m, true, 7u, "decimal 截断", ToUInt32FromObject );
        Expect<object, uint>( new byte[] { 7, 0, 0, 0 }, true, 7u, "byte[]", ToUInt32FromObject );
        Expect<object, uint>( (sbyte)-1, false, 0u, "sbyte 负值", ToUInt32FromObject );
    }

    #endregion

    #region TryToInt64 兜底分支

    /// <summary>
    /// 测试泛型入口转 long - 兜底分支的其余源类型与越界拒绝
    /// </summary>
    [Fact]
    public void TestTryToInt64_RestSourceTypes() {
        Expect<bool, long>( true, true, 1L, "bool", ToInt64 );
        Expect<bool?, long>( true, true, 1L, "bool?", ToInt64 );
        Expect<byte, long>( 7, true, 7L, "byte", ToInt64 );
        Expect<byte?, long>( 7, true, 7L, "byte?", ToInt64 );
        Expect<sbyte, long>( 7, true, 7L, "sbyte", ToInt64 );
        Expect<sbyte?, long>( 7, true, 7L, "sbyte?", ToInt64 );
        Expect<short, long>( 7, true, 7L, "short", ToInt64 );
        Expect<short?, long>( 7, true, 7L, "short?", ToInt64 );
        Expect<ushort, long>( 7, true, 7L, "ushort", ToInt64 );
        Expect<ushort?, long>( 7, true, 7L, "ushort?", ToInt64 );
        Expect<uint, long>( 7u, true, 7L, "uint", ToInt64 );
        Expect<uint?, long>( 7u, true, 7L, "uint?", ToInt64 );
        Expect<ulong, long>( 7UL, true, 7L, "ulong", ToInt64 );
        Expect<ulong?, long>( 7UL, true, 7L, "ulong?", ToInt64 );
        Expect<float, long>( 7.9f, true, 7L, "float 截断", ToInt64 );
        Expect<float?, long>( 7.9f, true, 7L, "float? 截断", ToInt64 );
        Expect<double, long>( 7.9d, true, 7L, "double 截断", ToInt64 );
        Expect<double?, long>( 7.9d, true, 7L, "double? 截断", ToInt64 );
        Expect<decimal, long>( 7.9m, true, 7L, "decimal 截断", ToInt64 );
        Expect<decimal?, long>( 7.9m, true, 7L, "decimal? 截断", ToInt64 );

        Expect<ulong, long>( 9223372036854775808UL, false, 0L, "ulong 越界", ToInt64 );
        Expect<ulong, long>( ulong.MaxValue, false, 0L, "ulong 最大值", ToInt64 );
        Expect<double, long>( 1e19d, false, 0L, "double 越界", ToInt64 );
        Expect<decimal, long>( 1e19m, false, 0L, "decimal 越界", ToInt64 );
    }

    /// <summary>
    /// 测试装箱入口转 long - 兜底分支的其余类型与字节数组
    /// </summary>
    [Fact]
    public void TestTryToInt64_ObjectRestSourceTypes() {
        Expect<object, long>( true, true, 1L, "bool", ToInt64FromObject );
        Expect<object, long>( 'A', true, 65L, "char", ToInt64FromObject );
        Expect<object, long>( (byte)7, true, 7L, "byte", ToInt64FromObject );
        Expect<object, long>( (sbyte)7, true, 7L, "sbyte", ToInt64FromObject );
        Expect<object, long>( (short)7, true, 7L, "short", ToInt64FromObject );
        Expect<object, long>( (ushort)7, true, 7L, "ushort", ToInt64FromObject );
        Expect<object, long>( 7u, true, 7L, "uint", ToInt64FromObject );
        Expect<object, long>( 7UL, true, 7L, "ulong", ToInt64FromObject );
        Expect<object, long>( 7.9f, true, 7L, "float 截断", ToInt64FromObject );
        Expect<object, long>( 7.9d, true, 7L, "double 截断", ToInt64FromObject );
        Expect<object, long>( 7.9m, true, 7L, "decimal 截断", ToInt64FromObject );
        Expect<object, long>( new byte[] { 7, 0, 0, 0, 0, 0, 0, 0 }, true, 7L, "byte[]", ToInt64FromObject );
        Expect<object, long>( ulong.MaxValue, false, 0L, "ulong 最大值", ToInt64FromObject );
    }

    #endregion

    #region TryToUInt64 兜底分支

    /// <summary>
    /// 测试泛型入口转 ulong - 兜底分支的其余源类型与负值拒绝
    /// </summary>
    [Fact]
    public void TestTryToUInt64_RestSourceTypes() {
        Expect<bool, ulong>( true, true, 1UL, "bool", ToUInt64 );
        Expect<bool?, ulong>( true, true, 1UL, "bool?", ToUInt64 );
        Expect<byte, ulong>( 7, true, 7UL, "byte", ToUInt64 );
        Expect<byte?, ulong>( 7, true, 7UL, "byte?", ToUInt64 );
        Expect<sbyte, ulong>( 7, true, 7UL, "sbyte", ToUInt64 );
        Expect<sbyte?, ulong>( 7, true, 7UL, "sbyte?", ToUInt64 );
        Expect<short, ulong>( 7, true, 7UL, "short", ToUInt64 );
        Expect<short?, ulong>( 7, true, 7UL, "short?", ToUInt64 );
        Expect<ushort, ulong>( 7, true, 7UL, "ushort", ToUInt64 );
        Expect<ushort?, ulong>( 7, true, 7UL, "ushort?", ToUInt64 );
        Expect<uint, ulong>( 7u, true, 7UL, "uint", ToUInt64 );
        Expect<uint?, ulong>( 7u, true, 7UL, "uint?", ToUInt64 );
        Expect<long, ulong>( 7L, true, 7UL, "long", ToUInt64 );
        Expect<long?, ulong>( 7L, true, 7UL, "long?", ToUInt64 );
        Expect<float, ulong>( 7.9f, true, 7UL, "float 截断", ToUInt64 );
        Expect<float?, ulong>( 7.9f, true, 7UL, "float? 截断", ToUInt64 );
        Expect<double, ulong>( 7.9d, true, 7UL, "double 截断", ToUInt64 );
        Expect<double?, ulong>( 7.9d, true, 7UL, "double? 截断", ToUInt64 );
        Expect<decimal, ulong>( 7.9m, true, 7UL, "decimal 截断", ToUInt64 );
        Expect<decimal?, ulong>( 7.9m, true, 7UL, "decimal? 截断", ToUInt64 );

        Expect<sbyte, ulong>( -1, false, 0UL, "sbyte 负值", ToUInt64 );
        Expect<short, ulong>( -1, false, 0UL, "short 负值", ToUInt64 );
        Expect<long, ulong>( -1L, false, 0UL, "long 负值", ToUInt64 );
        Expect<float, ulong>( -1f, false, 0UL, "float 负值", ToUInt64 );
        Expect<double, ulong>( -1d, false, 0UL, "double 负值", ToUInt64 );
        Expect<decimal, ulong>( -1m, false, 0UL, "decimal 负值", ToUInt64 );
    }

    /// <summary>
    /// 测试装箱入口转 ulong - 兜底分支的其余类型与字节数组
    /// </summary>
    [Fact]
    public void TestTryToUInt64_ObjectRestSourceTypes() {
        Expect<object, ulong>( true, true, 1UL, "bool", ToUInt64FromObject );
        Expect<object, ulong>( 'A', true, 65UL, "char", ToUInt64FromObject );
        Expect<object, ulong>( (byte)7, true, 7UL, "byte", ToUInt64FromObject );
        Expect<object, ulong>( (sbyte)7, true, 7UL, "sbyte", ToUInt64FromObject );
        Expect<object, ulong>( (short)7, true, 7UL, "short", ToUInt64FromObject );
        Expect<object, ulong>( (ushort)7, true, 7UL, "ushort", ToUInt64FromObject );
        Expect<object, ulong>( 7u, true, 7UL, "uint", ToUInt64FromObject );
        Expect<object, ulong>( 7L, true, 7UL, "long", ToUInt64FromObject );
        Expect<object, ulong>( 7.9f, true, 7UL, "float 截断", ToUInt64FromObject );
        Expect<object, ulong>( 7.9d, true, 7UL, "double 截断", ToUInt64FromObject );
        Expect<object, ulong>( 7.9m, true, 7UL, "decimal 截断", ToUInt64FromObject );
        Expect<object, ulong>( new byte[] { 7, 0, 0, 0, 0, 0, 0, 0 }, true, 7UL, "byte[]", ToUInt64FromObject );
        Expect<object, ulong>( -1L, false, 0UL, "long 负值", ToUInt64FromObject );
    }

    /// <summary>
    /// 测试泛型入口转 ulong - 快路径类型与不支持的值类型
    /// </summary>
    [Fact]
    public void TestTryToUInt64_FastPathAndUnsupportedTypes() {
        // 快路径类型由入口直接处理,不经过兜底分支
        Expect<int, ulong>( 7, true, 7UL, "int", ToUInt64 );
        Expect<int?, ulong>( 7, true, 7UL, "int?", ToUInt64 );
        Expect<ulong, ulong>( 7UL, true, 7UL, "ulong", ToUInt64 );
        Expect<ulong?, ulong>( 7UL, true, 7UL, "ulong?", ToUInt64 );
        Expect<int, ulong>( -1, false, 0UL, "int 负值", ToUInt64 );
        Expect<ulong?, ulong>( null, false, 0UL, "ulong? 无值", ToUInt64 );

        // 兜底分支不支持的值类型
        Expect<Guid, ulong>( Guid.Empty, false, 0UL, "Guid", ToUInt64 );
        Expect<DateTime, ulong>( DateTime.MinValue, false, 0UL, "DateTime", ToUInt64 );
        Expect<TimeSpan, ulong>( TimeSpan.Zero, false, 0UL, "TimeSpan", ToUInt64 );
    }

    #endregion

    #region TryToSingle 兜底分支

    /// <summary>
    /// 测试泛型入口转 float - 兜底分支的其余源类型
    /// </summary>
    [Fact]
    public void TestTryToSingle_RestSourceTypes() {
        Expect<bool, float>( true, true, 1f, "bool", ToSingle );
        Expect<bool?, float>( true, true, 1f, "bool?", ToSingle );
        Expect<byte, float>( 7, true, 7f, "byte", ToSingle );
        Expect<byte?, float>( 7, true, 7f, "byte?", ToSingle );
        Expect<sbyte, float>( 7, true, 7f, "sbyte", ToSingle );
        Expect<sbyte?, float>( 7, true, 7f, "sbyte?", ToSingle );
        Expect<short, float>( 7, true, 7f, "short", ToSingle );
        Expect<short?, float>( 7, true, 7f, "short?", ToSingle );
        Expect<ushort, float>( 7, true, 7f, "ushort", ToSingle );
        Expect<ushort?, float>( 7, true, 7f, "ushort?", ToSingle );
        Expect<uint, float>( 7u, true, 7f, "uint", ToSingle );
        Expect<uint?, float>( 7u, true, 7f, "uint?", ToSingle );
        Expect<long, float>( 7L, true, 7f, "long", ToSingle );
        Expect<long?, float>( 7L, true, 7f, "long?", ToSingle );
        Expect<ulong, float>( 7UL, true, 7f, "ulong", ToSingle );
        Expect<ulong?, float>( 7UL, true, 7f, "ulong?", ToSingle );
        Expect<decimal, float>( 7.5m, true, 7.5f, "decimal", ToSingle );
        Expect<decimal?, float>( 7.5m, true, 7.5f, "decimal?", ToSingle );
    }

    /// <summary>
    /// 测试装箱入口转 float - 兜底分支的其余类型与字节数组
    /// </summary>
    [Fact]
    public void TestTryToSingle_ObjectRestSourceTypes() {
        Expect<object, float>( true, true, 1f, "bool", ToSingleFromObject );
        Expect<object, float>( 'A', true, 65f, "char", ToSingleFromObject );
        Expect<object, float>( (byte)7, true, 7f, "byte", ToSingleFromObject );
        Expect<object, float>( (sbyte)7, true, 7f, "sbyte", ToSingleFromObject );
        Expect<object, float>( (short)7, true, 7f, "short", ToSingleFromObject );
        Expect<object, float>( (ushort)7, true, 7f, "ushort", ToSingleFromObject );
        Expect<object, float>( 7u, true, 7f, "uint", ToSingleFromObject );
        Expect<object, float>( 7L, true, 7f, "long", ToSingleFromObject );
        Expect<object, float>( 7UL, true, 7f, "ulong", ToSingleFromObject );
        Expect<object, float>( 7.5m, true, 7.5f, "decimal", ToSingleFromObject );
        Expect<object, float>( BufferConvert.ToBytes( 7f ), true, 7f, "byte[]", ToSingleFromObject );
    }

    #endregion

    #region TryToDouble 兜底分支

    /// <summary>
    /// 测试泛型入口转 double - 兜底分支的其余源类型
    /// </summary>
    [Fact]
    public void TestTryToDouble_RestSourceTypes() {
        Expect<bool, double>( true, true, 1d, "bool", ToDouble );
        Expect<bool?, double>( true, true, 1d, "bool?", ToDouble );
        Expect<byte, double>( 7, true, 7d, "byte", ToDouble );
        Expect<byte?, double>( 7, true, 7d, "byte?", ToDouble );
        Expect<sbyte, double>( 7, true, 7d, "sbyte", ToDouble );
        Expect<sbyte?, double>( 7, true, 7d, "sbyte?", ToDouble );
        Expect<short, double>( 7, true, 7d, "short", ToDouble );
        Expect<short?, double>( 7, true, 7d, "short?", ToDouble );
        Expect<ushort, double>( 7, true, 7d, "ushort", ToDouble );
        Expect<ushort?, double>( 7, true, 7d, "ushort?", ToDouble );
        Expect<uint, double>( 7u, true, 7d, "uint", ToDouble );
        Expect<uint?, double>( 7u, true, 7d, "uint?", ToDouble );
        Expect<long, double>( 7L, true, 7d, "long", ToDouble );
        Expect<long?, double>( 7L, true, 7d, "long?", ToDouble );
        Expect<ulong, double>( 7UL, true, 7d, "ulong", ToDouble );
        Expect<ulong?, double>( 7UL, true, 7d, "ulong?", ToDouble );
        Expect<float, double>( 7.5f, true, 7.5d, "float", ToDouble );
        Expect<float?, double>( 7.5f, true, 7.5d, "float?", ToDouble );
        Expect<decimal, double>( 7.5m, true, 7.5d, "decimal", ToDouble );
        Expect<decimal?, double>( 7.5m, true, 7.5d, "decimal?", ToDouble );
    }

    /// <summary>
    /// 测试装箱入口转 double - 兜底分支的其余类型与字节数组
    /// </summary>
    [Fact]
    public void TestTryToDouble_ObjectRestSourceTypes() {
        Expect<object, double>( true, true, 1d, "bool", ToDoubleFromObject );
        Expect<object, double>( 'A', true, 65d, "char", ToDoubleFromObject );
        Expect<object, double>( (byte)7, true, 7d, "byte", ToDoubleFromObject );
        Expect<object, double>( (sbyte)7, true, 7d, "sbyte", ToDoubleFromObject );
        Expect<object, double>( (short)7, true, 7d, "short", ToDoubleFromObject );
        Expect<object, double>( (ushort)7, true, 7d, "ushort", ToDoubleFromObject );
        Expect<object, double>( 7u, true, 7d, "uint", ToDoubleFromObject );
        Expect<object, double>( 7L, true, 7d, "long", ToDoubleFromObject );
        Expect<object, double>( 7UL, true, 7d, "ulong", ToDoubleFromObject );
        Expect<object, double>( 7.5m, true, 7.5d, "decimal", ToDoubleFromObject );
        Expect<object, double>( BufferConvert.ToBytes( 7d ), true, 7d, "byte[]", ToDoubleFromObject );
    }

    #endregion

    #region TryToDecimal 兜底分支

    /// <summary>
    /// 测试泛型入口转 decimal - 兜底分支的其余源类型
    /// </summary>
    [Fact]
    public void TestTryToDecimal_RestSourceTypes() {
        Expect<bool, decimal>( true, true, 1m, "bool", ToDecimal );
        Expect<bool?, decimal>( true, true, 1m, "bool?", ToDecimal );
        Expect<byte, decimal>( 7, true, 7m, "byte", ToDecimal );
        Expect<byte?, decimal>( 7, true, 7m, "byte?", ToDecimal );
        Expect<sbyte, decimal>( 7, true, 7m, "sbyte", ToDecimal );
        Expect<sbyte?, decimal>( 7, true, 7m, "sbyte?", ToDecimal );
        Expect<short, decimal>( 7, true, 7m, "short", ToDecimal );
        Expect<short?, decimal>( 7, true, 7m, "short?", ToDecimal );
        Expect<ushort, decimal>( 7, true, 7m, "ushort", ToDecimal );
        Expect<ushort?, decimal>( 7, true, 7m, "ushort?", ToDecimal );
        Expect<uint, decimal>( 7u, true, 7m, "uint", ToDecimal );
        Expect<uint?, decimal>( 7u, true, 7m, "uint?", ToDecimal );
        Expect<long, decimal>( 7L, true, 7m, "long", ToDecimal );
        Expect<long?, decimal>( 7L, true, 7m, "long?", ToDecimal );
        Expect<ulong, decimal>( 7UL, true, 7m, "ulong", ToDecimal );
        Expect<ulong?, decimal>( 7UL, true, 7m, "ulong?", ToDecimal );
        Expect<float, decimal>( 7.5f, true, 7.5m, "float", ToDecimal );
        Expect<float?, decimal>( 7.5f, true, 7.5m, "float?", ToDecimal );
    }

    /// <summary>
    /// 测试装箱入口转 decimal - 兜底分支的其余类型与字节数组
    /// </summary>
    [Fact]
    public void TestTryToDecimal_ObjectRestSourceTypes() {
        Expect<object, decimal>( true, true, 1m, "bool", ToDecimalFromObject );
        Expect<object, decimal>( 'A', true, 65m, "char", ToDecimalFromObject );
        Expect<object, decimal>( (byte)7, true, 7m, "byte", ToDecimalFromObject );
        Expect<object, decimal>( (sbyte)7, true, 7m, "sbyte", ToDecimalFromObject );
        Expect<object, decimal>( (short)7, true, 7m, "short", ToDecimalFromObject );
        Expect<object, decimal>( (ushort)7, true, 7m, "ushort", ToDecimalFromObject );
        Expect<object, decimal>( 7u, true, 7m, "uint", ToDecimalFromObject );
        Expect<object, decimal>( 7L, true, 7m, "long", ToDecimalFromObject );
        Expect<object, decimal>( 7UL, true, 7m, "ulong", ToDecimalFromObject );
        Expect<object, decimal>( BufferConvert.ToBytes( 7m ), true, 7m, "byte[]", ToDecimalFromObject );
    }

    #endregion

    #region TryToBytes 兜底分支

    /// <summary>
    /// 测试泛型入口转字节数组 - 兜底分支写出后按对应读取入口往返一致
    /// </summary>
    [Fact]
    public void TestTryToBytes_RestSourceTypes() {
        AssertBytes( (bool?)true, bytes => BufferConvert.ReadBool( bytes ), "bool?" );
        AssertBytes( (byte?)7, bytes => BufferConvert.ReadByte( bytes ), "byte?" );
        AssertBytes( (sbyte)-7, bytes => BufferConvert.ReadSByte( bytes ), "sbyte" );
        AssertBytes( (sbyte?)-7, bytes => BufferConvert.ReadSByte( bytes ), "sbyte?" );
        AssertBytes( (short)-7, bytes => BufferConvert.ReadInt16( bytes ), "short" );
        AssertBytes( (short?)-7, bytes => BufferConvert.ReadInt16( bytes ), "short?" );
        AssertBytes( (ushort)7, bytes => BufferConvert.ReadUInt16( bytes ), "ushort" );
        AssertBytes( (ushort?)7, bytes => BufferConvert.ReadUInt16( bytes ), "ushort?" );
        AssertBytes( (int?)-7, bytes => BufferConvert.ReadInt32( bytes ), "int?" );
        AssertBytes( (long?)-7L, bytes => BufferConvert.ReadInt64( bytes ), "long?" );
        AssertBytes( 'A', bytes => BufferConvert.ReadChar( bytes ), "char" );
        AssertBytes( (char?)'A', bytes => BufferConvert.ReadChar( bytes ), "char?" );
        AssertBytes( 7u, bytes => BufferConvert.ReadUInt32( bytes ), "uint" );
        AssertBytes( (uint?)7u, bytes => BufferConvert.ReadUInt32( bytes ), "uint?" );
        AssertBytes( 7f, bytes => BufferConvert.ReadSingle( bytes ), "float" );
        AssertBytes( (float?)7f, bytes => BufferConvert.ReadSingle( bytes ), "float?" );
        AssertBytes( 7UL, bytes => BufferConvert.ReadUInt64( bytes ), "ulong" );
        AssertBytes( (ulong?)7UL, bytes => BufferConvert.ReadUInt64( bytes ), "ulong?" );
        AssertBytes( 7d, bytes => BufferConvert.ReadDouble( bytes ), "double" );
        AssertBytes( (double?)7d, bytes => BufferConvert.ReadDouble( bytes ), "double?" );
        AssertBytes( 7m, bytes => BufferConvert.ReadDecimal( bytes ), "decimal" );
        AssertBytes( (decimal?)7m, bytes => BufferConvert.ReadDecimal( bytes ), "decimal?" );
        AssertBytes( new DateTime( 2024, 5, 6, 7, 8, 9 ), bytes => BufferConvert.ReadDateTime( bytes ), "DateTime" );
        AssertBytes( (DateTime?)new DateTime( 2024, 5, 6, 7, 8, 9 ), bytes => BufferConvert.ReadDateTime( bytes ), "DateTime?" );
        AssertBytes( TimeSpan.FromSeconds( 90 ), bytes => BufferConvert.ReadTimeSpan( bytes ), "TimeSpan" );
        AssertBytes( (TimeSpan?)TimeSpan.FromSeconds( 90 ), bytes => BufferConvert.ReadTimeSpan( bytes ), "TimeSpan?" );
        Guid guid = new( "11223344-5566-7788-99aa-bbccddeeff00" );
        AssertBytes( guid, bytes => BufferConvert.ReadGuid( bytes ), "Guid" );
        AssertBytes( (Guid?)guid, bytes => BufferConvert.ReadGuid( bytes ), "Guid?" );
    }

    /// <summary>
    /// 测试泛型入口转字节数组 - 快路径源类型写出后往返一致
    /// </summary>
    [Fact]
    public void TestTryToBytes_FastPathSourceTypes() {
        Assert.True( SafeConvert.TryToBytes( -7, true, out byte[] fromInt ) );
        Assert.Equal( -7, BufferConvert.ReadInt32( fromInt ) );
        Assert.True( SafeConvert.TryToBytes( -7L, true, out byte[] fromLong ) );
        Assert.Equal( -7L, BufferConvert.ReadInt64( fromLong ) );
        Assert.True( SafeConvert.TryToBytes( true, out byte[] fromBool ) );
        Assert.True( BufferConvert.ReadBool( fromBool ) );
        Assert.True( SafeConvert.TryToBytes( (byte)7, out byte[] fromByte ) );
        Assert.Equal( (byte)7, BufferConvert.ReadByte( fromByte ) );
        Assert.True( SafeConvert.TryToBytes( "AB", out byte[] fromText ) );
        Assert.Equal( new byte[] { 0x41, 0x42 }, fromText );
        Assert.True( SafeConvert.TryToBytes( new byte[] { 1, 2 }, out byte[] fromBytes ) );
        Assert.Equal( new byte[] { 1, 2 }, fromBytes );
        Assert.False( SafeConvert.TryToBytes( (string)null, out byte[] fromNull ) );
        Assert.Null( fromNull );
    }

    /// <summary>
    /// 断言写出字节数组后按读取入口往返一致
    /// </summary>
    private static void AssertBytes<T>( T input, Func<byte[], T> read, string name ) {
        bool ok = SafeConvert.TryToBytes<T>( input, true, out byte[] bytes );
        Assert.True( ok, $"{name}: 写出失败" );
        Assert.NotNull( bytes );
        Assert.Equal( input, read( bytes ) );
    }

    #endregion
}
