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
        Assert.True( EnumParser.IsDefined<CaseConflictEnum>( "A" ) );
    }

    #endregion
}
