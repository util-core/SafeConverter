using SafeConverter;
using SafeConverter.Enums;
using Xunit;

namespace SafeConverter.Tests;

/// <summary>
/// Flags 语义边界测试
/// </summary>
public class FlagsSemanticsTest {

    /// <summary>
    /// 复合成员:精确成员有名称,位子集按掩码通过但无名称
    /// </summary>
    [Fact]
    public void CompositeMember_ExactNameAndSubsetDefinition() {
        IEnumResolver resolver = EnumResolvers<CompositeFlags>.Resolver;
        Assert.True( resolver.IsDefined( 7 ) );
        Assert.True( resolver.IsDefined( 3 ) );
        Assert.False( resolver.IsDefined( 8 ) );

        Assert.True( resolver.TryGetName( 7, out string name ) );
        Assert.Equal( "All", name );
        Assert.False( resolver.TryGetName( 3, out _ ) );

        Assert.True( resolver.TryParseValue( "All", out Int128 all ) );
        Assert.Equal( 7, (int)all );
        Assert.True( resolver.TryParseValue( "All,A", out Int128 allPlusA ) );
        Assert.Equal( 7, (int)allPlusA );
        Assert.True( resolver.TryParseValue( "7", out Int128 numeric ) );
        Assert.Equal( 7, (int)numeric );
        Assert.True( resolver.TryParseValue( "3", out Int128 subset ) );
        Assert.Equal( 3, (int)subset );
    }

    /// <summary>
    /// 名称组合:忽略大小写、None、重复段与零值
    /// </summary>
    [Fact]
    public void NameCases_NoneAndDuplicates() {
        Assert.True( EnumParser.TryParse<TestFlags>( "a,b", out TestFlags lower ) );
        Assert.Equal( TestFlags.A | TestFlags.B, lower );
        Assert.True( EnumParser.TryParse<TestFlags>( "a,b"u8, out TestFlags lowerUtf8 ) );
        Assert.Equal( TestFlags.A | TestFlags.B, lowerUtf8 );

        Assert.True( EnumParser.TryParse<TestFlags>( "None,A", out TestFlags noneA ) );
        Assert.Equal( TestFlags.A, noneA );
        Assert.True( EnumParser.TryParse<TestFlags>( "A,A", out TestFlags duplicate ) );
        Assert.Equal( TestFlags.A, duplicate );
        Assert.True( EnumParser.TryParse<TestFlags>( "0", out TestFlags zero ) );
        Assert.Equal( TestFlags.None, zero );
    }

    /// <summary>
    /// 数值入口:合法组合通过,越界位拒绝
    /// </summary>
    [Fact]
    public void NumericEntryPoints_ValidateMask() {
        Assert.True( EnumParser.TryParse<TestFlags>( 3, out TestFlags value ) );
        Assert.Equal( TestFlags.A | TestFlags.B, value );
        Assert.False( EnumParser.TryParse<TestFlags>( 8, out _ ) );
        Assert.True( EnumParser.TryParseFromObject<TestFlags>( (object)3, out TestFlags boxed ) );
        Assert.Equal( TestFlags.A | TestFlags.B, boxed );
        Assert.False( EnumParser.TryParseFromObject<TestFlags>( (object)8, out _ ) );
    }

    /// <summary>
    /// signed 高位掩码:符号扩展与范围守卫
    /// </summary>
    [Fact]
    public void SignedHighBit_MaskAndRange() {
        IEnumResolver resolver = EnumResolvers<SignedHighFlags>.Resolver;
        Assert.True( resolver.IsDefined( int.MinValue ) );
        Assert.True( resolver.IsDefined( int.MinValue | 1 ) );
        Assert.False( resolver.IsDefined( int.MaxValue ) );
        Assert.False( resolver.IsDefined( -1 ) );

        Assert.True( resolver.TryParseValue( "High", out Int128 high ) );
        Assert.Equal( int.MinValue, (int)high );
        Assert.True( resolver.TryParseValue( "High,Low", out Int128 highLow ) );
        Assert.Equal( int.MinValue | 1, (int)highLow );
        Assert.True( resolver.TryParseValue( "-2147483648", out Int128 numeric ) );
        Assert.Equal( int.MinValue, (int)numeric );
        Assert.False( resolver.TryParseValue( "-1", out _ ) );
        Assert.False( resolver.TryParseValue( "-1"u8, out _ ) );
    }

    /// <summary>
    /// 组合段:空段、末位逗号、越界位与多段合法组合
    /// </summary>
    [Fact]
    public void Combination_InvalidSegments_AreRejected() {
        Assert.False( EnumParser.TryParse<TestFlags>( "", out _ ) );
        Assert.False( EnumParser.TryParse<TestFlags>( " ", out _ ) );
        Assert.False( EnumParser.TryParse<TestFlags>( "A, ,B", out _ ) );
        Assert.False( EnumParser.TryParse<TestFlags>( "A,", out _ ) );
        Assert.False( EnumParser.TryParse<TestFlags>( ",A", out _ ) );
        Assert.False( EnumParser.TryParse<TestFlags>( "A,Foo", out _ ) );
        Assert.False( EnumParser.TryParse<TestFlags>( "A,Foo"u8, out _ ) );
        Assert.False( EnumParser.TryParse<TestFlags>( "A,8", out _ ) );
        Assert.False( EnumParser.TryParse<TestFlags>( "1,2,8", out _ ) );
        Assert.True( EnumParser.TryParse<TestFlags>( "1,2,4", out TestFlags all ) );
        Assert.Equal( TestFlags.A | TestFlags.B | TestFlags.C, all );
    }
}

/// <summary>
/// 声明复合成员的 Flags 枚举
/// </summary>
[Flags]
public enum CompositeFlags {
    None = 0,
    A = 1,
    B = 2,
    C = 4,
    All = A | B | C
}

/// <summary>
/// signed 高位 Flags 枚举
/// </summary>
[Flags]
public enum SignedHighFlags {
    None = 0,
    Low = 1,
    High = int.MinValue
}
