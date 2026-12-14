namespace SafeConverter.Tests;

/// <summary>
/// 枚举恒等入口校验测试
/// </summary>
public class EnumIdentityValidationTest {

    #region 恒等分支

    /// <summary>
    /// 测试恒等入口 - 已定义值原样通过
    /// </summary>
    [Fact]
    public void TestTryParse_IdentityDefinedValue() {
        Assert.True( EnumParser.TryParse<TestColor, TestColor>( TestColor.Green, out TestColor defined ) );
        Assert.Equal( TestColor.Green, defined );
        Assert.True( EnumParser.TryParse<TestColor?, TestColor?>( TestColor.Blue, out TestColor? nullableDefined ) );
        Assert.Equal( TestColor.Blue, nullableDefined );
    }

    /// <summary>
    /// 测试恒等入口 - 未定义值被拒绝且结果为默认值
    /// </summary>
    [Fact]
    public void TestTryParse_IdentityUndefinedValueRejected() {
        Assert.False( EnumParser.TryParse<TestColor, TestColor>( (TestColor)999, out TestColor undefined ) );
        Assert.Equal( default( TestColor ), undefined );
        Assert.False( EnumParser.TryParse<TestColor?, TestColor?>( (TestColor)999, out TestColor? nullableUndefined ) );
        Assert.Null( nullableUndefined );
    }

    /// <summary>
    /// 测试恒等入口 - 无解析器的枚举被拒绝
    /// </summary>
    [Fact]
    public void TestTryParse_IdentityWithoutResolverRejected() {
        Assert.False( EnumParser.TryParse<IgnoredColor, IgnoredColor>( IgnoredColor.Yellow, out IgnoredColor ignored ) );
        Assert.Equal( default( IgnoredColor ), ignored );
    }

    #endregion
}
