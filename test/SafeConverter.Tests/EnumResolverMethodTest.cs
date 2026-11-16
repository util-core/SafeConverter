using System.Reflection;
using SafeConverter.Enums;

namespace SafeConverter.Tests;

/// <summary>
/// 枚举元数据 switch 方法测试
/// </summary>
[Collection( "ZeroAllocation" )]
public class EnumResolverMethodTest {

    #region IsDefined

    /// <summary>
    /// 测试判断原始值 - 精确成员命中,未定义拒绝
    /// </summary>
    [Fact]
    public void TestIsDefined_MemberAndUndefined() {
        IEnumResolver resolver = EnumResolvers<TestColor>.Resolver;
        Assert.True( resolver.IsDefined( 1 ) );
        Assert.True( resolver.IsDefined( 3 ) );
        Assert.False( resolver.IsDefined( 4 ) );
        Assert.False( resolver.IsDefined( 999 ) );
    }

    /// <summary>
    /// 测试判断原始值 - Flags 精确成员与合法组合命中,越界位拒绝
    /// </summary>
    [Fact]
    public void TestIsDefined_FlagsCombination() {
        IEnumResolver resolver = EnumResolvers<TestFlags>.Resolver;
        Assert.True( resolver.IsDefined( 1 ) );
        Assert.True( resolver.IsDefined( 3 ) );
        Assert.False( resolver.IsDefined( 8 ) );
    }

    /// <summary>
    /// 测试判断原始值 - long 底层大值不截断
    /// </summary>
    [Fact]
    public void TestIsDefined_LongUnderlying() {
        IEnumResolver resolver = EnumResolvers<TestLong>.Resolver;
        Assert.True( resolver.IsDefined( long.MaxValue ) );
        Assert.False( resolver.IsDefined( long.MaxValue - 1 ) );
    }

    #endregion

    #region GetValue

    /// <summary>
    /// 测试取原值 - 不校验定义,可空实例返回 null
    /// </summary>
    [Fact]
    public void TestGetValue_MemberUndefinedAndNullable() {
        var resolver = EnumResolvers<TestColor>.Resolver;
        Assert.Equal( (Int128)2, resolver.GetValue( TestColor.Green ) );
        Assert.Equal( (Int128)999, resolver.GetValue( (TestColor)999 ) );

        var nullableResolver = EnumResolvers<TestColor?>.Resolver;
        Assert.Equal( (Int128)1, nullableResolver.GetValue( TestColor.Red ) );
        Assert.Null( nullableResolver.GetValue( null ) );
    }

    /// <summary>
    /// 测试取原值 - long/ulong 大值不截断
    /// </summary>
    [Fact]
    public void TestGetValue_LargeUnderlying() {
        Assert.Equal( (Int128)long.MaxValue, EnumResolvers<TestLong>.Resolver.GetValue( TestLong.Big ) );
        Assert.Equal( (Int128)ulong.MaxValue, EnumResolvers<TestULong>.Resolver.GetValue( TestULong.Big ) );
    }

    #endregion

    #region TryGetName

    /// <summary>
    /// 测试取名称 - 命中返回成员名,未定义返回 false
    /// </summary>
    [Fact]
    public void TestTryGetName_MemberAndUndefined() {
        IEnumResolver resolver = EnumResolvers<TestColor>.Resolver;
        Assert.True( resolver.TryGetName( 2, out string name ) );
        Assert.Equal( "Green", name );
        Assert.False( resolver.TryGetName( 999, out _ ) );
    }

    #endregion

    #region TryGetDescription

    /// <summary>
    /// 测试取描述 - 有 Description 用描述,无 Description 回退枚举名,未定义返回 false
    /// </summary>
    [Fact]
    public void TestTryGetDescription_DescriptionAndFallback() {
        IEnumResolver resolver = EnumResolvers<EnumSample>.Resolver;
        Assert.True( resolver.TryGetDescription( 2, out string described ) );
        Assert.Equal( "B2", described );
        Assert.True( resolver.TryGetDescription( 1, out string fallback ) );
        Assert.Equal( "A", fallback );
        Assert.False( resolver.TryGetDescription( 999, out _ ) );
    }

    #endregion

    #region TryGetInstance

    /// <summary>
    /// 测试取实例 - 已定义值转实例,未定义与未注册拒绝
    /// </summary>
    [Fact]
    public void TestTryGetInstance_DefinedAndUndefined() {
        var resolver = EnumResolvers<TestColor>.Resolver;
        Assert.True( resolver.IsDefined( 2 ) );
        Assert.True( resolver.TryGetInstance( 2, out TestColor defined ) );
        Assert.Equal( TestColor.Green, defined );
        Assert.False( resolver.IsDefined( 999 ) );
        Assert.True( resolver.TryGetInstance( 999, out TestColor undefined ) );
        Assert.Equal( (TestColor)999, undefined );

        var nullableResolver = EnumResolvers<TestColor?>.Resolver;
        Assert.True( nullableResolver.IsDefined( 1 ) );
        Assert.True( nullableResolver.TryGetInstance( 1, out TestColor? nullable ) );
        Assert.Equal( TestColor.Red, nullable );
        Assert.False( nullableResolver.IsDefined( 999 ) );
        Assert.True( nullableResolver.TryGetInstance( 999, out TestColor? undefinedNullable ) );
        Assert.Equal( (TestColor?)999, undefinedNullable );

        Assert.Null( EnumResolvers<IgnoredColor>.Resolver );
    }

    #endregion

    #region 产物形态护栏

    /// <summary>
    /// 测试产物形态 - 生成解析器不再包含字典字段与 map 属性
    /// </summary>
    [Fact]
    public void TestGeneratedResolver_HasNoDictionaryFields() {
        Type resolverType = EnumResolvers<TestColor>.Resolver.GetType();
        var fieldNames = resolverType.GetFields( BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance )
            .Select( item => item.Name ).ToArray();
        Assert.DoesNotContain( fieldNames, item =>
            item.Contains( "nameToValue" ) || item.Contains( "valueToName" ) || item.Contains( "valueToDescription" ) );
        Assert.Null( resolverType.GetProperty( "NameToValueMap" ) );
        Assert.Null( resolverType.GetProperty( "ValueToNameMap" ) );
        Assert.Null( resolverType.GetProperty( "ValueToDescriptionMap" ) );
    }

    /// <summary>
    /// 测试分配 - 定义校验/取名称/取描述全部零分配
    /// </summary>
    [Fact]
    public void TestMethods_AllocationFree() {
        IEnumResolver resolver = EnumResolvers<EnumSample>.Resolver;
        resolver.IsDefined( 2 );
        resolver.TryGetName( 2, out _ );
        resolver.TryGetDescription( 2, out _ );
        long before = GC.GetAllocatedBytesForCurrentThread();
        for( int i = 0; i < 10000; i++ ) {
            resolver.IsDefined( 2 );
            resolver.TryGetName( 2, out _ );
            resolver.TryGetDescription( 2, out _ );
        }
        Assert.Equal( 0, GC.GetAllocatedBytesForCurrentThread() - before );
    }

    #endregion
}
