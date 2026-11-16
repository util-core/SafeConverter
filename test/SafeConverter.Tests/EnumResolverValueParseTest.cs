using System;
using SafeConverter.Enums;
using Xunit;

namespace SafeConverter.Tests;

/// <summary>
/// 枚举解析器值解析契约测试
/// </summary>
public class EnumResolverValueParseTest {

    #region 契约

    /// <summary>
    /// 解析面只保留 char/byte 两个 TryParseValue,不再暴露 TryParseByName
    /// </summary>
    [Fact]
    public void ResolverContract_ParseSurface_IsTwoValueOverloads() {
        Type baseType = typeof( IEnumResolver );
        var baseMethods = baseType.GetMethods();
        Assert.Equal( 2, Array.FindAll( baseMethods, method => method.Name == "TryParseValue" ).Length );
        Assert.DoesNotContain( baseMethods, method => method.Name == "TryParseByName" );
        Assert.DoesNotContain( typeof( IEnumResolver<> ).GetMethods(), method => method.Name == "TryParseByName" );
    }

    #endregion

    #region char

    /// <summary>
    /// char 输入:名称、数值与定义校验
    /// </summary>
    [Fact]
    public void TryParseValue_Char_NameValueAndDefinition() {
        IEnumResolver resolver = EnumResolvers<TestColor>.Resolver;
        Assert.True( resolver.TryParseValue( "Green".AsSpan(), out Int128 green ) );
        Assert.Equal( 2, (int)green );
        Assert.True( resolver.TryParseValue( "3".AsSpan(), out Int128 blue ) );
        Assert.Equal( 3, (int)blue );
        Assert.False( resolver.TryParseValue( "10".AsSpan(), out _ ) );
        Assert.False( resolver.TryParseValue( "Purple".AsSpan(), out _ ) );
    }

    /// <summary>
    /// char 输入:Flags 名称、数值与混合组合
    /// </summary>
    [Fact]
    public void TryParseValue_Char_FlagsAndMixedCombinations() {
        IEnumResolver resolver = EnumResolvers<TestFlags>.Resolver;
        Assert.True( resolver.TryParseValue( "A, B".AsSpan(), out Int128 names ) );
        Assert.Equal( 3, (int)names );
        Assert.True( resolver.TryParseValue( "1,2".AsSpan(), out Int128 numbers ) );
        Assert.Equal( 3, (int)numbers );
        Assert.True( resolver.TryParseValue( "A,2".AsSpan(), out Int128 mixed ) );
        Assert.Equal( 3, (int)mixed );
        Assert.True( resolver.TryParseValue( "1, B".AsSpan(), out Int128 mixedReversed ) );
        Assert.Equal( 3, (int)mixedReversed );
        Assert.False( resolver.TryParseValue( "1,8".AsSpan(), out _ ) );
        Assert.False( resolver.TryParseValue( "A,".AsSpan(), out _ ) );
        Assert.False( resolver.TryParseValue( "A,,B".AsSpan(), out _ ) );
    }

    #endregion

    #region UTF-8

    /// <summary>
    /// byte 输入:与 char 语义保持一致
    /// </summary>
    [Fact]
    public void TryParseValue_Utf8_MatchesCharSemantics() {
        IEnumResolver resolver = EnumResolvers<TestFlags>.Resolver;
        Assert.True( resolver.TryParseValue( "A, B"u8, out Int128 names ) );
        Assert.Equal( 3, (int)names );
        Assert.True( resolver.TryParseValue( "1,2"u8, out Int128 numbers ) );
        Assert.Equal( 3, (int)numbers );
        Assert.True( resolver.TryParseValue( "A,2"u8, out Int128 mixed ) );
        Assert.Equal( 3, (int)mixed );
        Assert.False( resolver.TryParseValue( "1,8"u8, out _ ) );
        Assert.False( resolver.TryParseValue( "A,"u8, out _ ) );
    }

    /// <summary>
    /// byte 输入:非 ASCII 名称与数值边界保持兼容
    /// </summary>
    [Fact]
    public void TryParseValue_Utf8_NonAsciiAndNumericEdges() {
        Assert.True( EnumResolvers<AccentNameEnum>.Resolver.TryParseValue( "Café"u8, out Int128 cafe ) );
        Assert.Equal( 1, (int)cafe );
        Assert.True( EnumResolvers<AccentNameEnum>.Resolver.TryParseValue( "CAFÉ"u8, out Int128 cafeUpper ) );
        Assert.Equal( 1, (int)cafeUpper );
        Assert.True( EnumResolvers<TestULong>.Resolver.TryParseValue( "+18446744073709551615"u8, out Int128 ulongMax ) );
        Assert.Equal( ulong.MaxValue, (ulong)ulongMax );
        Assert.False( EnumResolvers<TestColor>.Resolver.TryParseValue( "10"u8, out _ ) );
    }

    /// <summary>
    /// byte 输入:非 ASCII 名称组合与无符号数值边界回退
    /// </summary>
    [Fact]
    public void TryParseValue_Utf8_NonAsciiCombinationAndUnsignedEdge() {
        IEnumResolver accentResolver = EnumResolvers<AccentFlags>.Resolver;
        Assert.True( accentResolver.TryParseValue( "Café,Résumé"u8, out Int128 exact ) );
        Assert.Equal( 3, (int)exact );
        Assert.True( accentResolver.TryParseValue( "CAFÉ,RÉSUMÉ"u8, out Int128 upper ) );
        Assert.Equal( 3, (int)upper );

        IEnumResolver ulongResolver = EnumResolvers<ULongFlags>.Resolver;
        Assert.True( ulongResolver.TryParseValue( "A,+9223372036854775808"u8, out Int128 mixed ) );
        Assert.Equal( (Int128)( 1UL | ( 1UL << 63 ) ), mixed );
        Assert.True( ulongResolver.TryParseValue( "A,+9223372036854775808".AsSpan(), out Int128 mixedChar ) );
        Assert.Equal( mixed, mixedChar );
        Assert.False( ulongResolver.TryParseValue( "18446744073709551615"u8, out _ ) );
    }

    #endregion

    #region 组合与转换

    /// <summary>
    /// 非 Flags 枚举不支持逗号组合,即使组合结果已声明也拒绝
    /// </summary>
    [Fact]
    public void TryParseValue_NonFlagsCombination_IsRejected() {
        Assert.False( EnumResolvers<FixNonFlags>.Resolver.TryParseValue( "1,2"u8, out _ ) );
        Assert.False( EnumResolvers<DefinedCombination>.Resolver.TryParseValue( "1,2"u8, out _ ) );
        Assert.False( EnumResolvers<DefinedCombination>.Resolver.TryParseValue( "A,B".AsSpan(), out _ ) );
        Assert.False( EnumResolvers<DefinedCombination>.Resolver.TryParseValue( "A,2"u8, out _ ) );
    }

    /// <summary>
    /// TryGetInstance 校验并转换,未定义值拒绝
    /// </summary>
    [Fact]
    public void TryGetInstance_ValidatesAndConverts() {
        IEnumResolver<TestColor> resolver = EnumResolvers<TestColor>.Resolver;
        Assert.True( resolver.IsDefined( 3 ) );
        Assert.True( resolver.TryGetInstance( 3, out TestColor blue ) );
        Assert.Equal( TestColor.Blue, blue );
        Assert.False( resolver.IsDefined( 999 ) );
        Assert.True( resolver.TryGetInstance( 999, out TestColor undefined ) );
        Assert.Equal( (TestColor)999, undefined );
    }

    #endregion
}

/// <summary>
/// 非 Flags 但声明了组合值的测试枚举
/// </summary>
public enum DefinedCombination {
    A = 1,
    B = 2,
    AB = 3
}

/// <summary>
/// 非 ASCII 名称的 Flags 测试枚举
/// </summary>
[Flags]
public enum AccentFlags {
    None = 0,
    Café = 1,
    Résumé = 2
}

/// <summary>
/// ulong 底层 Flags 测试枚举,覆盖无符号数值边界回退
/// </summary>
[Flags]
public enum ULongFlags : ulong {
    None = 0,
    A = 1,
    High = 1UL << 63
}
