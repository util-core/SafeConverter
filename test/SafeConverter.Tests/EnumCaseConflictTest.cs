using SafeConverter.Enums;

namespace SafeConverter.Tests;

/// <summary>
/// 大小写冲突枚举解析器测试
/// </summary>
public class EnumCaseConflictTest {

    #region TryGetName

    /// <summary>
    /// 测试取名称 - 大小写冲突时保留先声明成员,未定义值返回 false
    /// </summary>
    [Fact]
    public void TestTryGetName_CaseConflictKeepsFirstMember() {
        IEnumResolver resolver = EnumResolvers<CaseConflictEnum>.Resolver;
        Assert.NotNull( resolver );
        Assert.True( resolver.TryGetName( 1, out string first ) );
        Assert.Equal( "A", first );
        Assert.False( resolver.TryGetName( 3, out _ ) );
    }

    #endregion

    #region TryParse

    /// <summary>
    /// 测试解析枚举 - 名称映射与解析结果一致
    /// </summary>
    [Fact]
    public void TestTryParse_CaseConflictMatchesMap() {
        Assert.True( EnumParser.TryParse<CaseConflictEnum>( "A".AsSpan(), out CaseConflictEnum parsed ) );
        Assert.Equal( CaseConflictEnum.A, parsed );
        Assert.True( EnumParser.TryParse<CaseConflictEnum>( "a".AsSpan(), out CaseConflictEnum lower ) );
        Assert.Equal( CaseConflictEnum.A, lower );
        Assert.True( EnumParser.IsDefined<CaseConflictEnum>( "A" ) );

        // 生成解析器直接承担冲突名称查找,按无符号值升序先命中,与 BCL 一致
        IEnumResolver<CaseConflictEnum> resolver = EnumResolvers<CaseConflictEnum>.Resolver;
        Assert.True( resolver.TryParseValue( "a".AsSpan(), out Int128 byName ) );
        Assert.Equal( 1, (int)byName );
        Assert.True( resolver.TryParseValue( "a"u8, out Int128 byUtf8 ) );
        Assert.Equal( 1, (int)byUtf8 );
    }

    #endregion
}
