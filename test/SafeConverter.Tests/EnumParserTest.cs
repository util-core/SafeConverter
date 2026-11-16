using SafeConverter.Enums;
using SafeConverter.Tests;

namespace SafeConverter;

/// <summary>
/// 枚举解析器测试
/// </summary>
[Collection( "ZeroAllocation" )]
public class EnumParserTest {

    #region IsDefinedValue

    /// <summary>
    /// 测试判断枚举值 - 生成解析器非 Flags 枚举按 switch 成员校验
    /// </summary>
    [Fact]
    public void TestIsDefinedValue_GeneratedNonFlags() {
        IEnumResolver resolver = EnumResolvers<TestColor>.Resolver;
        Assert.True( EnumParser.IsDefinedValue( resolver, 1 ) );
        Assert.False( EnumParser.IsDefinedValue( resolver, 999 ) );
    }

    /// <summary>
    /// 测试判断枚举值 - 生成解析器 Flags 枚举按内联掩码校验合法组合
    /// </summary>
    [Fact]
    public void TestIsDefinedValue_GeneratedFlagsCombination() {
        IEnumResolver resolver = EnumResolvers<TestFlags>.Resolver;
        Assert.True( EnumParser.IsDefinedValue( resolver, 3 ) );
        Assert.False( EnumParser.IsDefinedValue( resolver, 8 ) );
    }

    /// <summary>
    /// 测试判断枚举值 - 生成解析器定义校验不分配
    /// </summary>
    [Fact]
    public void TestIsDefinedValue_GeneratedDictionaryIsAllocationFree() {
        for( int i = 0; i < 1000; i++ )
            EnumParser.IsDefinedValue( EnumResolvers<TestColor>.Resolver, 1 );
        long before = GC.GetAllocatedBytesForCurrentThread();
        for( int i = 0; i < 10000; i++ )
            EnumParser.IsDefinedValue( EnumResolvers<TestColor>.Resolver, 1 );
        Assert.Equal( 0, GC.GetAllocatedBytesForCurrentThread() - before );
    }

    #endregion

    #region IsDefined

    /// <summary>
    /// 测试判断成员是否存在 - UTF-16 名称与数字命中,未定义与非法拒绝
    /// </summary>
    [Fact]
    public void TestIsDefined_Char_NameAndNumeric() {
        Assert.True( EnumParser.IsDefined<TestColor>( "Green".AsSpan() ) );
        Assert.True( EnumParser.IsDefined<TestColor>( "2".AsSpan() ) );
        Assert.True( EnumParser.IsDefined<TestColor>( "gReEn".AsSpan() ) );
        Assert.True( EnumParser.IsDefined<TestFlags>( "A, B".AsSpan() ) );
        Assert.False( EnumParser.IsDefined<TestColor>( "99".AsSpan() ) );
        Assert.False( EnumParser.IsDefined<TestSigned>( "-4".AsSpan() ) );
        Assert.False( EnumParser.IsDefined<TestColor>( "abc".AsSpan() ) );
        Assert.False( EnumParser.IsDefined<TestColor>( ReadOnlySpan<char>.Empty ) );
        Assert.False( EnumParser.IsDefined<IgnoredColor>( "Yellow".AsSpan() ) );
    }

    /// <summary>
    /// 测试判断成员是否存在 - UTF-8 名称与数字命中,未定义与非法拒绝
    /// </summary>
    [Fact]
    public void TestIsDefined_Utf8_NameAndNumeric() {
        Assert.True( EnumParser.IsDefined<TestColor>( "Green"u8 ) );
        Assert.True( EnumParser.IsDefined<TestColor>( "2"u8 ) );
        Assert.True( EnumParser.IsDefined<TestColor>( "gReEn"u8 ) );
        Assert.True( EnumParser.IsDefined<TestFlags>( "A, B"u8 ) );
        Assert.False( EnumParser.IsDefined<TestColor>( "99"u8 ) );
        Assert.False( EnumParser.IsDefined<TestSigned>( "-4"u8 ) );
        Assert.False( EnumParser.IsDefined<TestColor>( "abc"u8 ) );
        Assert.False( EnumParser.IsDefined<TestColor>( ReadOnlySpan<byte>.Empty ) );
        Assert.False( EnumParser.IsDefined<IgnoredColor>( "Yellow"u8 ) );
    }

    /// <summary>
    /// 测试判断成员是否存在 - UTF-8 入口零分配
    /// </summary>
    [Fact]
    public void TestIsDefined_Utf8_AllocationFree() {
        for( int i = 0; i < 1000; i++ ) {
            EnumParser.IsDefined<TestColor>( "Green"u8 );
            EnumParser.IsDefined<TestColor>( "2"u8 );
        }
        long before = GC.GetAllocatedBytesForCurrentThread();
        for( int i = 0; i < 10000; i++ ) {
            EnumParser.IsDefined<TestColor>( "Green"u8 );
            EnumParser.IsDefined<TestColor>( "2"u8 );
        }
        Assert.Equal( 0, GC.GetAllocatedBytesForCurrentThread() - before );
    }

    #endregion

    #region TryGetNumericValue

    /// <summary>
    /// 测试获取成员值 - 实例、字符串、object 与 Type 入口
    /// </summary>
    [Fact]
    public void TestTryGetNumericValue_AllOverloads() {
        Assert.True( EnumParser.TryGetNumericValue( TestColor.Green, out Int128 numeric ) );
        Assert.Equal( (Int128)2, numeric );

        Assert.True( EnumParser.TryGetNumericValue<TestColor>( " green ", out numeric ) );
        Assert.Equal( (Int128)2, numeric );
        Assert.True( EnumParser.TryGetNumericValue<TestColor>( "2", out numeric ) );
        Assert.Equal( (Int128)2, numeric );
        Assert.False( EnumParser.TryGetNumericValue<TestColor>( "abc", out _ ) );

        Assert.True( EnumParser.TryGetNumericValue<TestColor>( (object)TestColor.Green, out numeric ) );
        Assert.Equal( (Int128)2, numeric );
        Assert.True( EnumParser.TryGetNumericValue<TestColor>( (object)"Green", out numeric ) );
        Assert.Equal( (Int128)2, numeric );
        Assert.True( EnumParser.TryGetNumericValue<TestColor>( (object)(TestColor)99, out numeric ) );
        Assert.Equal( (Int128)99, numeric );
        Assert.False( EnumParser.TryGetNumericValue<TestColor>( (object)99, out _ ) );
        Assert.False( EnumParser.TryGetNumericValue<TestColor>( (object)TestLong.Small, out _ ) );

        Assert.True( EnumParser.TryGetNumericValue( typeof( TestColor ), "Green", out numeric ) );
        Assert.Equal( (Int128)2, numeric );
        Assert.True( EnumParser.TryGetNumericValue( typeof( TestColor ), TestColor.Green, out numeric ) );
        Assert.Equal( (Int128)2, numeric );
        Assert.True( EnumParser.TryGetNumericValue( typeof( TestColor ), (object)(TestColor)99, out numeric ) );
        Assert.Equal( (Int128)99, numeric );
    }

    /// <summary>
    /// 测试获取成员值 - 宽底层类型不丢失,int 入口仍拒绝越界
    /// </summary>
    [Fact]
    public void TestTryGetNumericValue_WideUnderlyingValue() {
        Assert.True( EnumParser.TryGetNumericValue( TestULong.Big, out Int128 numeric ) );
        Assert.Equal( (Int128)ulong.MaxValue, numeric );
        Assert.True( EnumParser.TryGetNumericValue<TestULong>( "Big", out numeric ) );
        Assert.Equal( (Int128)ulong.MaxValue, numeric );
        Assert.False( EnumParser.TryGetValue( TestULong.Big, out _ ) );
    }

    #endregion

    #region GetDescription

    /// <summary>
    /// 测试获取枚举描述 - 实例、字符串、object 与 Type 入口
    /// </summary>
    [Fact]
    public void TestGetDescription_AllOverloads() {
        Assert.Equal( "B2", EnumParser.GetDescription( EnumSample.B ) );
        Assert.Equal( "A", EnumParser.GetDescription( EnumSample.A ) );
        Assert.Null( EnumParser.GetDescription( (EnumSample)99 ) );

        Assert.Equal( "B2", EnumParser.GetDescription<EnumSample>( "b" ) );
        Assert.Equal( "B2", EnumParser.GetDescription<EnumSample>( " 2 " ) );
        Assert.Null( EnumParser.GetDescription<EnumSample>( "99" ) );
        Assert.Null( EnumParser.GetDescription<EnumSample>( "abc" ) );
        Assert.Null( EnumParser.GetDescription<EnumSample>( (string)null ) );
        Assert.Null( EnumParser.GetDescription<EnumSample>( " " ) );

        Assert.Equal( "B2", EnumParser.GetDescription<EnumSample>( (object)EnumSample.B ) );
        Assert.Equal( "B2", EnumParser.GetDescription<EnumSample>( (object)"B" ) );
        Assert.Equal( "B2", EnumParser.GetDescription<EnumSample>( (object)2 ) );
        Assert.Null( EnumParser.GetDescription<EnumSample>( (object)99 ) );
        Assert.Null( EnumParser.GetDescription<EnumSample>( (object)TestLong.Small ) );
        Assert.Null( EnumParser.GetDescription<EnumSample>( (object)null ) );

        Assert.Equal( "B2", EnumParser.GetDescription( typeof( EnumSample ), "B" ) );
        Assert.Equal( "B2", EnumParser.GetDescription( typeof( EnumSample ), EnumSample.B ) );
        Assert.Equal( "B2", EnumParser.GetDescription( typeof( EnumSample ), 2 ) );
        Assert.Equal( "B2", EnumParser.GetDescription( typeof( EnumSample? ), "B" ) );
        Assert.Null( EnumParser.GetDescription( typeof( EnumSample ), "abc" ) );
        Assert.Null( EnumParser.GetDescription( typeof( EnumSample ), 99 ) );
        Assert.Null( EnumParser.GetDescription( typeof( EnumSample? ), null ) );
        Assert.Null( EnumParser.GetDescription( typeof( int ), 2 ) );
        Assert.Null( EnumParser.GetDescription( (Type)null, "B" ) );
    }

    /// <summary>
    /// 测试获取枚举描述 - 可空实例为空时返回 null
    /// </summary>
    [Fact]
    public void TestGetDescription_NullableInstance() {
        Assert.Equal( "运行中", EnumParser.GetDescription<TestStatus?>( TestStatus.Running ) );
        Assert.Null( EnumParser.GetDescription<TestStatus?>( (TestStatus?)null ) );
    }

    /// <summary>
    /// 测试获取枚举描述 - int 数值入口
    /// </summary>
    [Fact]
    public void TestGetDescription_IntValue() {
        Assert.Equal( "B2", EnumParser.GetDescription<EnumSample>( 2 ) );
        Assert.Equal( "A", EnumParser.GetDescription<EnumSample>( 1 ) );
        Assert.Null( EnumParser.GetDescription<EnumSample>( 99 ) );
        Assert.Equal( "成功", EnumParser.GetDescription<TestStatus?>( 2 ) );
    }

    /// <summary>
    /// 测试获取枚举描述 - int 入口不装箱
    /// </summary>
    [Fact]
    public void TestGetDescription_IntValue_AllocationFree() {
        for( int i = 0; i < 1000; i++ )
            EnumParser.GetDescription<EnumSample>( 2 );
        long before = GC.GetAllocatedBytesForCurrentThread();
        for( int i = 0; i < 10000; i++ )
            EnumParser.GetDescription<EnumSample>( 2 );
        Assert.Equal( 0, GC.GetAllocatedBytesForCurrentThread() - before );
    }

    #endregion

    #region GetItems

    /// <summary>
    /// 测试获取枚举项 - 名称、值、描述与声明顺序
    /// </summary>
    [Fact]
    public void TestGetItems_AllProperties() {
        List<EnumItem> items = EnumParser.GetItems<TestStatus>();
        Assert.Equal( 4, items.Count );
        Assert.Equal( "None", items[0].Name );
        Assert.Equal( (Int128)0, items[0].Value );
        Assert.Equal( "无状态", items[0].Description );
        Assert.Equal( "Running", items[1].Name );
        Assert.Equal( (Int128)1, items[1].Value );
        Assert.Equal( "运行中", items[1].Description );
        Assert.Equal( "Fail", items[3].Name );
        Assert.Equal( (Int128)3, items[3].Value );
        Assert.Equal( "失败", items[3].Description );
    }

    /// <summary>
    /// 测试获取枚举项 - 无描述回退成员名,宽底层类型值不截断
    /// </summary>
    [Fact]
    public void TestGetItems_FallbackAndWideUnderlying() {
        List<EnumItem> colors = EnumParser.GetItems<TestColor>();
        Assert.Equal( new[] { "Red", "Green", "Blue" }, colors.Select( item => item.Description ).ToArray() );

        EnumItem big = Assert.Single( EnumParser.GetItems<TestULong>() );
        Assert.Equal( "Big", big.Name );
        Assert.Equal( (Int128)ulong.MaxValue, big.Value );
        Assert.Equal( "Big", big.Description );
    }

    /// <summary>
    /// 测试获取枚举项 - 可空枚举与无解析器枚举
    /// </summary>
    [Fact]
    public void TestGetItems_NullableAndIgnored() {
        Assert.Equal( 3, EnumParser.GetItems<TestColor?>().Count );
        Assert.Empty( EnumParser.GetItems<IgnoredColor>() );
    }

    /// <summary>
    /// 测试获取枚举项 - 每次返回独立列表,修改不影响后续调用
    /// </summary>
    [Fact]
    public void TestGetItems_ReturnsIndependentList() {
        List<EnumItem> first = EnumParser.GetItems<TestColor>();
        first.Clear();
        first.Add( new EnumItem( "X", 0, "X" ) );
        List<EnumItem> second = EnumParser.GetItems<TestColor>();
        Assert.Equal( 3, second.Count );
        Assert.Equal( "Red", second[0].Name );
    }

    /// <summary>
    /// 测试获取枚举项 - 别名同值按首成员去重,与名称/描述查找一致
    /// </summary>
    [Fact]
    public void TestGetItems_AliasDeduplicatesByValue() {
        List<EnumItem> items = EnumParser.GetItems<TestAlias>();
        Assert.Equal( 2, items.Count );
        Assert.Equal( "First", items[0].Name );
        Assert.Equal( (Int128)1, items[0].Value );
        Assert.Equal( "Third", items[1].Name );
        Assert.Equal( (Int128)2, items[1].Value );
    }

    #endregion
}
