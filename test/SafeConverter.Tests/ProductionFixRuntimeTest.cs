namespace SafeConverter.Tests;

/// <summary>
/// 第三次评估 P2/P3 与功能缺口回归测试
/// </summary>
public class ProductionFixRuntimeTest {

    #region P2-1 装箱枚举分配

    /// <summary>
    /// 装箱枚举直接拆箱后,主要数值入口不应再产生每次调用分配
    /// </summary>
    [Fact]
    public void P2_1_BoxedEnumNumericPaths_AreAllocationFree() {
        object boxed = R3FixNonFlags.B;

        Assert.Equal( 0, MeasureAlloc( () => EnumHelper.GetIntValueFromObject( boxed ) ) );
        Assert.Equal( 0, MeasureAlloc( () => EnumHelper.GetRawValueFromObject( boxed ) ) );
        Assert.Equal( 0, MeasureAlloc( () => SafeConvert.ToIntOrNull<object>( boxed ) ) );
        Assert.Equal( 0, MeasureAlloc( () => SafeConvert.To<int>( boxed ) ) );
        Assert.Equal( 0, MeasureAlloc( () => SafeConvert.ToLongOrNull<object>( boxed ) ) );
        Assert.Equal( 0, MeasureAlloc( () => SafeConvert.ToDecimalOrNull<object>( boxed ) ) );
        Assert.Equal( 0, MeasureAlloc( () => SafeConvert.ToDoubleOrNull<object>( boxed ) ) );
    }

    #endregion

    #region P2-2 EnumParser 大输入

    /// <summary>
    /// 超大 UTF-8 输入应直接拒绝,不能按输入长度放大分配
    /// </summary>
    [Fact]
    public void P2_2_HugeUtf8Input_IsRejectedWithoutLargeAllocation() {
        byte[] input = Encoding.UTF8.GetBytes( new string( '1', 2 * 1024 * 1024 ) );
        for( int i = 0; i < 3; i++ )
            Assert.False( EnumParser.TryParse<R3FixNonFlags>( input, out _ ) );

        long before = GC.GetAllocatedBytesForCurrentThread();
        Assert.False( EnumParser.TryParse<R3FixNonFlags>( input, out _ ) );
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( allocated <= 1024, $"超大输入拒绝路径分配 {allocated} B" );
    }

    /// <summary>
    /// 大但未超限的输入应使用池化缓冲区,避免每次 2 倍托管分配
    /// </summary>
    [Fact]
    public void P2_2_LargeUtf8Input_UsesPooledBuffer() {
        byte[] input = Encoding.UTF8.GetBytes( new string( 'x', 1000 ) );
        for( int i = 0; i < 100; i++ )
            Assert.False( EnumParser.TryParse<R3FixNonFlags>( input, out _ ) );

        long before = GC.GetAllocatedBytesForCurrentThread();
        for( int i = 0; i < 1000; i++ )
            Assert.False( EnumParser.TryParse<R3FixNonFlags>( input, out _ ) );
        long perCall = ( GC.GetAllocatedBytesForCurrentThread() - before ) / 1000;
        Assert.True( perCall <= 64, $"每次解析分配 {perCall} B" );
    }

    #endregion

    #region P2-5 TryTo / ToOrNull

    /// <summary>
    /// 通用 TryTo 必须能区分成功与失败,而不是返回默认值
    /// </summary>
    [Fact]
    public void P2_5_TryTo_ReportsSuccessAndFailure() {
        Assert.True( SafeConvert.TryTo( "123", out int value ) );
        Assert.Equal( 123, value );
        Assert.False( SafeConvert.TryTo( "abc", out value ) );
        Assert.False( SafeConvert.TryTo( string.Empty, out value ) );
        Assert.False( SafeConvert.TryTo( (object)null, out value ) );
        Assert.False( SafeConvert.TryTo( "", out int? nullableValue ) );
        Assert.Null( nullableValue );

        Assert.True( SafeConvert.TryTo( (object)42, out value ) );
        Assert.Equal( 42, value );
        Assert.False( SafeConvert.TryTo( (object)new object(), out value ) );
    }

    /// <summary>
    /// TryTo 必须复用枚举定义校验
    /// </summary>
    [Fact]
    public void P2_5_TryTo_ValidatesEnums() {
        Assert.True( SafeConvert.TryTo( "B", out R3FixNonFlags defined ) );
        Assert.Equal( R3FixNonFlags.B, defined );
        Assert.False( SafeConvert.TryTo( "3", out R3FixNonFlags undefined ) );
        Assert.Equal( default, undefined );

        Assert.True( SafeConvert.TryTo( "3", out R3FixFlagsNoComposite flags ) );
        Assert.Equal( R3FixFlagsNoComposite.A | R3FixFlagsNoComposite.B, flags );
        Assert.False( SafeConvert.TryTo( "8", out R3FixFlagsNoComposite invalidFlags ) );
        Assert.Equal( default, invalidFlags );
    }

    /// <summary>
    /// TryTo 的文本/对象/双泛型入口应保持一致
    /// </summary>
    [Fact]
    public void P2_5_TryTo_TextObjectAndTwoGenericEntries() {
        Assert.True( SafeConvert.TryTo( "hello", out byte[] bytes ) );
        Assert.Equal( Encoding.UTF8.GetBytes( "hello" ), bytes );

        Assert.True( SafeConvert.TryTo( "123", out object boxed ) );
        Assert.IsType<string>( boxed );
        Assert.Equal( "123", boxed );

        Assert.True( SafeConvert.TryTo<string, int>( "456", out int twoGeneric ) );
        Assert.Equal( 456, twoGeneric );
        Assert.False( SafeConvert.TryTo<string, int>( "abc", out int twoGenericFailure ) );
        Assert.Equal( 0, twoGenericFailure );
    }

    /// <summary>
    /// TryTo 覆盖全部目标类型分支,确保分派矩阵完整
    /// </summary>
    [Fact]
    public void P2_5_TryTo_TargetMatrix() {
        Assert.True( SafeConvert.TryTo( "1", out bool boolValue ) && boolValue );
        Assert.True( SafeConvert.TryTo( "123", out byte byteValue ) && byteValue == 123 );
        Assert.True( SafeConvert.TryTo( "-123", out sbyte sbyteValue ) && sbyteValue == -123 );
        Assert.True( SafeConvert.TryTo( "123", out short shortValue ) && shortValue == 123 );
        Assert.True( SafeConvert.TryTo( "123", out ushort ushortValue ) && ushortValue == 123 );
        Assert.True( SafeConvert.TryTo( "123", out int intValue ) && intValue == 123 );
        Assert.True( SafeConvert.TryTo( "123", out uint uintValue ) && uintValue == 123 );
        Assert.True( SafeConvert.TryTo( "123", out long longValue ) && longValue == 123 );
        Assert.True( SafeConvert.TryTo( "123", out ulong ulongValue ) && ulongValue == 123 );
        Assert.True( SafeConvert.TryTo( "1.5", out float floatValue ) && floatValue == 1.5f );
        Assert.True( SafeConvert.TryTo( "1.5", out double doubleValue ) && doubleValue == 1.5d );
        Assert.True( SafeConvert.TryTo( "1.5", out decimal decimalValue ) && decimalValue == 1.5m );
        Assert.True( SafeConvert.TryTo( "abc", out string stringValue ) && stringValue == "abc" );
        Assert.True( SafeConvert.TryTo( (object)'x', out char charValue ) && charValue == 'x' );
        Assert.True( SafeConvert.TryTo( "1h30m", out TimeSpan timeSpanValue ) && timeSpanValue == TimeSpan.FromMinutes( 90 ) );
        Assert.True( SafeConvert.TryTo( "2024-01-02", out DateTime dateTimeValue ) && dateTimeValue == new DateTime( 2024, 1, 2 ) );
        Assert.True( SafeConvert.TryTo( "2024-01-02", out DateOnly dateOnlyValue ) && dateOnlyValue == new DateOnly( 2024, 1, 2 ) );
        Assert.True( SafeConvert.TryTo( "03:04:05", out TimeOnly timeOnlyValue ) && timeOnlyValue == new TimeOnly( 3, 4, 5 ) );
        Assert.True( SafeConvert.TryTo( "2024-01-02T03:04:05+08:00", out DateTimeOffset offsetValue ) );
        Assert.True( SafeConvert.TryTo( (object)Guid.Empty, out Guid guidValue ) && guidValue == Guid.Empty );

        Assert.True( SafeConvert.TryTo( "1", out bool? nullableBool ) && nullableBool == true );
        Assert.True( SafeConvert.TryTo( "123", out int? nullableInt ) && nullableInt == 123 );
        Assert.True( SafeConvert.TryTo( (object)DateTime.Now, out DateOnly fromDateTime ) );
        Assert.True( SafeConvert.TryTo( (object)DateOnly.FromDateTime( DateTime.Now ), out DateTime fromDateOnly ) );
        Assert.True( SafeConvert.TryTo( (object)DateTime.Now, out TimeOnly timeFromDateTime ) );
        Assert.True( SafeConvert.TryTo( (object)123, out TimeSpan ticksValue ) && ticksValue == TimeSpan.FromTicks( 123 ) );
        Assert.True( SafeConvert.TryTo( (object)DateTimeOffset.Now, out DateTimeOffset sameOffset ) );

        Assert.False( SafeConvert.TryTo( (object)new object(), out DateTime invalidDate ) );
        Assert.False( SafeConvert.TryTo( (object)new object(), out char invalidChar ) );
        Assert.False( SafeConvert.TryTo( (object)new object(), out TimeSpan invalidTimeSpan ) );
    }

    /// <summary>
    /// ToOrNull 对可空目标应返回 null,对引用类型失败返回 null
    /// </summary>
    [Fact]
    public void P2_5_ToOrNull_ReturnsNullOnFailure() {
        Assert.Null( SafeConvert.ToOrNull<int?>( "abc" ) );
        Assert.Equal( 123, SafeConvert.ToOrNull<int?>( "123" ) );
        Assert.Null( SafeConvert.ToOrNull<byte[]>( (object)new object() ) );
        Assert.Equal( Encoding.UTF8.GetBytes( "hello" ), SafeConvert.ToOrNull<byte[]>( "hello" ) );
    }

    #endregion

    #region P3-2 空输入一致性

    /// <summary>
    /// ByteSpanParser.Parse&lt;string&gt;(empty) 应与 CharSpanParser 一致返回空字符串
    /// </summary>
    [Fact]
    public void P3_2_ByteSpanParser_EmptyString_IsConsistent() {
        Assert.Equal( string.Empty, ByteSpanParser.Parse<string>( ReadOnlySpan<byte>.Empty ) );
        Assert.Equal( string.Empty, CharSpanParser.Parse<string>( ReadOnlySpan<char>.Empty ) );
        Assert.True( ByteSpanParser.TryParse<string>( ReadOnlySpan<byte>.Empty, out string value ) );
        Assert.Equal( string.Empty, value );
        Assert.Empty( ByteSpanParser.Parse<byte[]>( ReadOnlySpan<byte>.Empty ) );
    }

    #endregion

    #region 功能缺口:跨日期类型与 TimeSpan

    /// <summary>
    /// DateTime/DateTimeOffset/DateOnly 之间应支持常用跨类型对象转换
    /// </summary>
    [Fact]
    public void P3_DateTypes_CrossObjectConversions() {
        var dateTime = new DateTime( 2024, 1, 2, 3, 4, 5 );
        var dateOnly = new DateOnly( 2024, 1, 2 );
        var offset = new DateTimeOffset( 2024, 1, 2, 3, 4, 5, TimeSpan.FromHours( 8 ) );

        Assert.Equal( dateOnly, SafeConvert.To<DateOnly>( dateTime ) );
        Assert.Equal( dateOnly, SafeConvert.To<DateOnly>( offset ) );
        Assert.Equal( dateOnly.ToDateTime( TimeOnly.MinValue ), SafeConvert.To<DateTime>( dateOnly ) );
        Assert.Equal( dateTime, SafeConvert.To<DateTime>( offset ) );
        Assert.Equal( dateTime, SafeConvert.To<DateTimeOffset>( dateTime ).DateTime );
        Assert.Equal( offset, SafeConvert.To<DateTimeOffset>( offset ) );
        Assert.Equal( new TimeOnly( 3, 4, 5 ), SafeConvert.To<TimeOnly>( dateTime ) );

        // 双泛型入口必须与 object 入口一致
        Assert.Equal( dateOnly, SafeConvert.To<DateTime, DateOnly>( dateTime ) );
        Assert.Equal( dateOnly, SafeConvert.To<DateTimeOffset, DateOnly>( offset ) );
        Assert.Equal( dateOnly.ToDateTime( TimeOnly.MinValue ), SafeConvert.To<DateOnly, DateTime>( dateOnly ) );
        Assert.Equal( dateTime, SafeConvert.To<DateTimeOffset, DateTime>( offset ) );
    }

    /// <summary>
    /// TimeSpan 应支持从数值 Ticks 的对象转换
    /// </summary>
    [Fact]
    public void P3_TimeSpan_FromTicks() {
        Assert.Equal( TimeSpan.FromTicks( 123456789L ), SafeConvert.To<TimeSpan>( (object)123456789L ) );
        Assert.Equal( TimeSpan.FromTicks( 123456789L ), SafeConvert.To<TimeSpan>( (object)(int)123456789 ) );
        Assert.Equal( TimeSpan.FromTicks( 123456789L ), SafeConvert.To<long, TimeSpan>( 123456789L ) );
        Assert.Equal( TimeSpan.FromTicks( 123456789L ), SafeConvert.To<TimeSpan, TimeSpan>( TimeSpan.FromTicks( 123456789L ) ) );
    }

    #endregion

    #region P3-2 TimeConvert 局部选项

    /// <summary>
    /// 调用方选项必须优先于进程级静态开关,支持局部配置
    /// </summary>
    [Fact]
    public void P3_2_TimeConvert_OptionsAreScoped() {
        var date = new DateTime( 2024, 1, 2, 3, 4, 5, DateTimeKind.Unspecified );
        var utcOptions = new TimeConvertOptions { IsUseUtc = true, UnspecifiedIsUtc = true };
        var localOptions = new TimeConvertOptions { IsUseUtc = false, UnspecifiedIsUtc = false };

        Assert.Equal( DateTimeKind.Utc, TimeConvert.Normalize( date, utcOptions ).Kind );
        Assert.Equal( DateTimeKind.Local, TimeConvert.Normalize( date, localOptions ).Kind );
        Assert.Equal( DateTimeKind.Utc, TimeConvert.Normalize( (DateTime?)date, utcOptions ).Value.Kind );
        Assert.Null( TimeConvert.Normalize( (DateTime?)null, utcOptions ) );
    }

    #endregion

    #region 功能缺口:枚举描述

    /// <summary>
    /// 枚举描述 API 应读取生成元数据的 ValueToDescriptionMap
    /// </summary>
    [Fact]
    public void P3_EnumDescription_GetAndParse() {
        Assert.Equal( "B2", EnumHelper.GetDescription( EnumSample.B ) );
        Assert.Equal( "Red", EnumHelper.GetDescription( TestColor.Red ) );
        Assert.Null( EnumHelper.GetDescription( ( R3FixNonFlags )4 ) );

        Assert.Equal( EnumSample.B, EnumHelper.ParseDescription<EnumSample>( "B2" ) );
        Assert.True( EnumHelper.TryParseDescription( "b2", out EnumSample parsed ) );
        Assert.Equal( EnumSample.B, parsed );
        Assert.False( EnumHelper.TryParseDescription<EnumSample>( "not-exists", out _ ) );
        Assert.Equal( default, EnumHelper.ParseDescription<EnumSample>( "not-exists" ) );
    }

    #endregion

    #region 分配测量

    /// <summary>
    /// 测量每次调用分配字节数,先预热以排除 JIT 干扰
    /// </summary>
    private static long MeasureAlloc( Action action ) {
        for( int i = 0; i < 2_000; i++ )
            action();
        const int iterations = 10_000;
        long before = GC.GetAllocatedBytesForCurrentThread();
        for( int i = 0; i < iterations; i++ )
            action();
        return ( GC.GetAllocatedBytesForCurrentThread() - before ) / iterations;
    }

    #endregion
}
