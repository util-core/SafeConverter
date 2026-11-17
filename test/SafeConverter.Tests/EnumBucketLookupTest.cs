namespace SafeConverter;

/// <summary>
/// 大型名称桶与大小写冲突的分桶查找测试
/// </summary>
public class EnumBucketLookupTest {

    #region 测试枚举

    public enum LargeLookupEnum {
        Member01 = 1,
        Member02 = 2,
        Member03 = 3,
        Member04 = 4,
        Member05 = 5,
        Member06 = 6,
        Member07 = 7,
        Member08 = 8,
        Member09 = 9,
        Member10 = 10,
        Member11 = 11,
        Member12 = 12,
        Member13 = 13,
        Member14 = 14,
        Member15 = 15,
        Member16 = 16
    }

    public enum LargeCaseConflictEnum {
        Alpha = 1,
        alpha = 2,
        Beta = 3,
        beta = 4,
        Gamma = 5,
        gamma = 6,
        Delta = 7,
        delta = 8
    }

    #endregion

    /// <summary>
    /// 测试大名称桶的全部成员、大小写变体与 UTF-8 入口
    /// </summary>
    [Fact]
    public void TestLargeLookup_AllMembers() {
        for ( int i = 1; i <= 16; i++ ) {
            LargeLookupEnum expected = (LargeLookupEnum)i;
            string name = "Member" + i.ToString( "00" );
            Assert.True( EnumParser.TryParse<LargeLookupEnum>( name.AsSpan(), out LargeLookupEnum charValue ), name );
            Assert.Equal( expected, charValue );
            Assert.True( EnumParser.TryParse<LargeLookupEnum>( name.ToUpperInvariant().AsSpan(), out charValue ), name );
            Assert.Equal( expected, charValue );
            Assert.True( EnumParser.TryParse<LargeLookupEnum>( name.ToLowerInvariant().AsSpan(), out charValue ), name );
            Assert.Equal( expected, charValue );
            Assert.True( EnumParser.TryParse<LargeLookupEnum>( Encoding.UTF8.GetBytes( name ), out LargeLookupEnum byteValue ), name );
            Assert.Equal( expected, byteValue );
            Assert.True( EnumParser.TryParse<LargeLookupEnum>( Encoding.UTF8.GetBytes( name.ToUpperInvariant() ), out byteValue ), name );
            Assert.Equal( expected, byteValue );
        }
        Assert.False( EnumParser.TryParse<LargeLookupEnum>( "Member17".AsSpan(), out _ ) );
        Assert.False( EnumParser.TryParse<LargeLookupEnum>( "Member17"u8, out _ ) );
    }

    /// <summary>
    /// 测试大名称桶内大小写冲突按无符号值升序先命中
    /// </summary>
    [Fact]
    public void TestLargeLookup_CaseConflict() {
        ( string Name, LargeCaseConflictEnum Expected )[] cases = [
            ( "Alpha", LargeCaseConflictEnum.Alpha ),
            ( "alpha", LargeCaseConflictEnum.Alpha ),
            ( "ALPHA", LargeCaseConflictEnum.Alpha ),
            ( "Beta", LargeCaseConflictEnum.Beta ),
            ( "beta", LargeCaseConflictEnum.Beta ),
            ( "BETA", LargeCaseConflictEnum.Beta ),
            ( "Gamma", LargeCaseConflictEnum.Gamma ),
            ( "gamma", LargeCaseConflictEnum.Gamma ),
            ( "Delta", LargeCaseConflictEnum.Delta ),
            ( "delta", LargeCaseConflictEnum.Delta ),
        ];
        foreach ( var item in cases ) {
            Assert.True( EnumParser.TryParse<LargeCaseConflictEnum>( item.Name.AsSpan(), out LargeCaseConflictEnum charValue ), item.Name );
            Assert.Equal( item.Expected, charValue );
            Assert.True( EnumParser.TryParse<LargeCaseConflictEnum>( Encoding.UTF8.GetBytes( item.Name ), out LargeCaseConflictEnum byteValue ), item.Name );
            Assert.Equal( item.Expected, byteValue );
        }
    }

    /// <summary>
    /// 测试大名称桶内 Unicode 大小写折叠与非 ASCII 输入
    /// </summary>
    [Fact]
    public void TestLargeLookup_UnicodeFallback() {
        Assert.False( EnumParser.TryParse<LargeLookupEnum>( "Ｍember01".AsSpan(), out _ ) );
        Assert.False( EnumParser.TryParse<LargeLookupEnum>( Encoding.UTF8.GetBytes( "Ｍember01" ), out _ ) );
        Assert.True( EnumParser.TryParse<LargeLookupEnum>( "member01".AsSpan(), out LargeLookupEnum value ) );
        Assert.Equal( LargeLookupEnum.Member01, value );
    }
}
