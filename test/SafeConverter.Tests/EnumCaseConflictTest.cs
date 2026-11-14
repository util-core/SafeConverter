using SafeConverter.Enums;

namespace SafeConverter.Tests;

/// <summary>
/// 大小写冲突枚举元数据测试
/// </summary>
public class EnumCaseConflictTest {

    #region NameToValueMap

    /// <summary>
    /// 测试名称值映射 - 大小写冲突时保留先声明成员
    /// </summary>
    [Fact]
    public void TestNameToValueMap_CaseConflictKeepsFirstMember() {
        IEnumMeta meta = EnumMeta<CaseConflictEnum>.Meta;
        Assert.NotNull( meta );
        Assert.Single( meta.NameToValueMap );
        Assert.Equal( (Int128)1, meta.NameToValueMap["A"] );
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
        Assert.True( EnumHelper.IsDefined<CaseConflictEnum>( "A" ) );
    }

    #endregion
}
