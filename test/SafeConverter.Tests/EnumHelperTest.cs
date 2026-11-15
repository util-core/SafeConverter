using SafeConverter.Enums;
using SafeConverter.Tests;

namespace SafeConverter;

/// <summary>
/// 枚举转换辅助测试
/// </summary>
public class EnumHelperTest {

    #region IsDefinedValue

    /// <summary>
    /// 测试判断枚举值 - 生成解析器非 Flags 枚举按 switch 成员校验
    /// </summary>
    [Fact]
    public void TestIsDefinedValue_GeneratedNonFlags() {
        IEnumResolver meta = EnumResolver<TestColor>.Meta;
        Assert.True( EnumHelper.IsDefinedValue( meta, 1 ) );
        Assert.False( EnumHelper.IsDefinedValue( meta, 999 ) );
    }

    /// <summary>
    /// 测试判断枚举值 - 生成解析器 Flags 枚举按内联掩码校验合法组合
    /// </summary>
    [Fact]
    public void TestIsDefinedValue_GeneratedFlagsCombination() {
        IEnumResolver meta = EnumResolver<TestFlags>.Meta;
        Assert.True( EnumHelper.IsDefinedValue( meta, 3 ) );
        Assert.False( EnumHelper.IsDefinedValue( meta, 8 ) );
    }

    /// <summary>
    /// 测试判断枚举值 - 生成解析器定义校验不分配
    /// </summary>
    [Fact]
    public void TestIsDefinedValue_GeneratedDictionaryIsAllocationFree() {
        for( int i = 0; i < 1000; i++ )
            EnumHelper.IsDefinedValue( EnumResolver<TestColor>.Meta, 1 );
        long before = GC.GetAllocatedBytesForCurrentThread();
        for( int i = 0; i < 10000; i++ )
            EnumHelper.IsDefinedValue( EnumResolver<TestColor>.Meta, 1 );
        Assert.Equal( 0, GC.GetAllocatedBytesForCurrentThread() - before );
    }

    #endregion

    #region IsDefined

    /// <summary>
    /// 测试判断成员是否存在 - UTF-8 名称与数字命中,未定义与非法拒绝
    /// </summary>
    [Fact]
    public void TestIsDefined_Utf8_NameAndNumeric() {
        Assert.True( EnumHelper.IsDefined<TestColor>( "Green"u8 ) );
        Assert.True( EnumHelper.IsDefined<TestColor>( "2"u8 ) );
        Assert.True( EnumHelper.IsDefined<TestColor>( "gReEn"u8 ) );
        Assert.True( EnumHelper.IsDefined<TestFlags>( "A, B"u8 ) );
        Assert.False( EnumHelper.IsDefined<TestColor>( "99"u8 ) );
        Assert.False( EnumHelper.IsDefined<TestSigned>( "-4"u8 ) );
        Assert.False( EnumHelper.IsDefined<TestColor>( "abc"u8 ) );
        Assert.False( EnumHelper.IsDefined<TestColor>( ReadOnlySpan<byte>.Empty ) );
        Assert.False( EnumHelper.IsDefined<IgnoredColor>( "Yellow"u8 ) );
    }

    /// <summary>
    /// 测试判断成员是否存在 - UTF-8 入口零分配
    /// </summary>
    [Fact]
    public void TestIsDefined_Utf8_AllocationFree() {
        for( int i = 0; i < 1000; i++ ) {
            EnumHelper.IsDefined<TestColor>( "Green"u8 );
            EnumHelper.IsDefined<TestColor>( "2"u8 );
        }
        long before = GC.GetAllocatedBytesForCurrentThread();
        for( int i = 0; i < 10000; i++ ) {
            EnumHelper.IsDefined<TestColor>( "Green"u8 );
            EnumHelper.IsDefined<TestColor>( "2"u8 );
        }
        Assert.Equal( 0, GC.GetAllocatedBytesForCurrentThread() - before );
    }

    #endregion
}
