using SafeConverter;
using Xunit;

namespace SafeConverter.Tests;

/// <summary>
/// 枚举名称与数值混合组合解析测试
/// </summary>
public class EnumParserMixedCombinationTest {

    #region Flags

    /// <summary>
    /// Flags 名称、数值与混合组合均可解析
    /// </summary>
    [Theory]
    [InlineData( "A,B" )]
    [InlineData( "1,2" )]
    [InlineData( "A,2" )]
    [InlineData( "1,B" )]
    [InlineData( "A, 2" )]
    [InlineData( " A , 2 " )]
    public void Flags_MixedCombination_IsParsed( string input ) {
        Assert.True( EnumParser.TryParse<TestFlags>( input, out TestFlags value ) );
        Assert.Equal( TestFlags.A | TestFlags.B, value );
    }

    /// <summary>
    /// Flags 混合组合的 UTF-8 入口与 char 入口一致
    /// </summary>
    [Fact]
    public void Flags_MixedCombination_Utf8() {
        Assert.True( EnumParser.TryParse<TestFlags>( "1,2"u8, out TestFlags value ) );
        Assert.Equal( TestFlags.A | TestFlags.B, value );
        Assert.True( EnumParser.TryParse<TestFlags>( "A,2"u8, out TestFlags mixed ) );
        Assert.Equal( TestFlags.A | TestFlags.B, mixed );
        Assert.True( EnumParser.TryParse<TestFlags>( " A , 2 "u8, out TestFlags spaced ) );
        Assert.Equal( TestFlags.A | TestFlags.B, spaced );
    }

    /// <summary>
    /// Flags 组合最终值未覆盖声明位时必须拒绝
    /// </summary>
    [Fact]
    public void Flags_UndefinedCombination_IsRejected() {
        Assert.False( EnumParser.TryParse<TestFlags>( "1,8", out _ ) );
        Assert.False( EnumParser.TryParse<TestFlags>( "8", out _ ) );
        Assert.False( EnumParser.TryParse<TestFlags>( "A,", out _ ) );
        Assert.False( EnumParser.TryParse<TestFlags>( ",A", out _ ) );
        Assert.False( EnumParser.TryParse<TestFlags>( "A,,B", out _ ) );
        Assert.False( EnumParser.TryParse<TestFlags>( "A,2,"u8, out _ ) );
    }

    #endregion

    #region 非 Flags

    /// <summary>
    /// 非 Flags 枚举不支持逗号组合,即使组合结果已声明也拒绝
    /// </summary>
    [Fact]
    public void NonFlags_Combination_IsRejected() {
        Assert.False( EnumParser.TryParse<DefinedCombination>( "1,2", out _ ) );
        Assert.False( EnumParser.TryParse<DefinedCombination>( "A,2"u8, out _ ) );
        Assert.False( EnumParser.TryParse<DefinedCombination>( "A,B", out _ ) );
        Assert.False( EnumParser.TryParse<FixNonFlags>( "1,2", out _ ) );
    }

    #endregion

    #region IsDefined

    /// <summary>
    /// IsDefined 的字符串与 UTF-8 入口复用值解析与定义校验
    /// </summary>
    [Fact]
    public void IsDefined_MixedCombination_UsesValueValidation() {
        Assert.True( EnumParser.IsDefined<TestFlags>( "1,2" ) );
        Assert.True( EnumParser.IsDefined<TestFlags>( "A,2"u8 ) );
        Assert.False( EnumParser.IsDefined<TestFlags>( "1,8" ) );
    }

    #endregion
}
