using SafeConverter.Enums;

namespace SafeConverter.Tests;

/// <summary>
/// 枚举名称查找测试
/// </summary>
public class EnumParserNameLookupTest {

    #region TryParse

    /// <summary>
    /// 测试解析枚举 - 名称、大小写与数值语义保持等价
    /// </summary>
    [Fact]
    public void TestTryParse_NameAndValue() {
        // 精确名称与忽略大小写
        Assert.True( EnumParser.TryParse<TestColor>( "Green", out TestColor exact ) );
        Assert.Equal( TestColor.Green, exact );
        Assert.True( EnumParser.TryParse<TestColor>( "gReEn", out TestColor mixed ) );
        Assert.Equal( TestColor.Green, mixed );

        // 大小写冲突:按底层无符号值升序先命中,与 BCL ignoreCase 一致
        Assert.True( EnumParser.TryParse<CaseConflictEnum>( "a", out CaseConflictEnum conflict ) );
        Assert.Equal( CaseConflictEnum.A, conflict );

        // 冲突方向反转:声明顺序不影响,仍按无符号值升序先命中值较小者
        Assert.True( EnumParser.TryParse<LowerFirstConflictEnum>( "A", out LowerFirstConflictEnum reversed ) );
        Assert.Equal( LowerFirstConflictEnum.A, reversed );

        // 关键字成员名的生成引用
        Assert.True( EnumParser.TryParse<KeywordNameEnum>( "class", out KeywordNameEnum keyword ) );
        Assert.Equal( KeywordNameEnum.@class, keyword );

        // 未知名称
        Assert.False( EnumParser.TryParse<TestColor>( "Purple", out _ ) );

        // 数值与未定义值仍由定义校验拦截
        Assert.True( EnumParser.TryParse<TestColor>( "3", out TestColor byValue ) );
        Assert.Equal( TestColor.Blue, byValue );
        Assert.False( EnumParser.TryParse<TestColor>( "10", out _ ) );

        // Flags 名称组合与 long 底层大值
        Assert.True( EnumParser.TryParse<TestFlags>( "A, B", out TestFlags flags ) );
        Assert.Equal( TestFlags.A | TestFlags.B, flags );
        Assert.True( EnumParser.TryParse<TestLong>( "Big", out TestLong big ) );
        Assert.Equal( TestLong.Big, big );
    }

    /// <summary>
    /// 测试解析枚举 - UTF-8、可空与无解析器路径
    /// </summary>
    [Fact]
    public void TestTryParse_OtherPaths() {
        // UTF-8 名称
        Assert.True( EnumParser.TryParse<TestColor>( "Blue"u8, out TestColor utf8 ) );
        Assert.Equal( TestColor.Blue, utf8 );

        // 可空枚举
        Assert.True( EnumParser.TryParse<TestColor?>( "Red", out TestColor? nullable ) );
        Assert.Equal( (TestColor?)TestColor.Red, nullable );

        // 无解析器零抛错
        Assert.False( EnumParser.TryParse<IgnoredColor>( "Yellow", out _ ) );
    }

    /// <summary>
    /// 测试解析枚举 - 生成解析器对外暴露泛型解析器接口
    /// </summary>
    [Fact]
    public void TestTryParse_NameLookupContract() {
        Type[] interfaces = EnumResolvers<TestColor>.Resolver.GetType().GetInterfaces();
        Assert.Contains( interfaces, item => item.Name.Contains( "IEnumResolver`1" ) );
    }

    /// <summary>
    /// 测试解析枚举 - 未命中名称查找时定义校验不降级
    /// </summary>
    [Fact]
    public void TestTryParse_DefinitionCheckFallback() {
        // 非 Flags 逗号组合会产生未定义值,组合解析后必须拒绝
        Assert.False( EnumParser.TryParse<FixNonFlags>( "A,B", out _ ) );
        Assert.False( EnumParser.TryParse<FixNonFlags>( "A,C", out _ ) );
        Assert.True( EnumParser.TryParse<FixNonFlags>( "A", out FixNonFlags single ) );
        Assert.Equal( FixNonFlags.A, single );

        // Flags 名称组合与数值组合
        Assert.True( EnumParser.TryParse<TestFlags>( "A, B", out TestFlags flags ) );
        Assert.Equal( TestFlags.A | TestFlags.B, flags );
        Assert.True( EnumParser.TryParse<TestFlags>( "3", out TestFlags numeric ) );
        Assert.Equal( TestFlags.A | TestFlags.B, numeric );

        // 未定义值与未知名称仍被拒绝
        Assert.False( EnumParser.TryParse<TestColor>( "10", out _ ) );
        Assert.False( EnumParser.TryParse<TestColor>( "Purple", out _ ) );
    }

    #endregion
}
