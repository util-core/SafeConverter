namespace SafeConverter;

/// <summary>
/// 枚举转换辅助测试
/// </summary>
public class EnumHelperTest {

    #region 测试初始化

    /// <summary>
    /// 手动 Flags 元数据
    /// </summary>
    private readonly ManualFlagsMeta _meta = new();

    #endregion

    #region IsDefinedValue

    /// <summary>
    /// 测试判断原始值 - 手动元数据的合法 Flags 组合
    /// </summary>
    [Fact]
    public void TestIsDefinedValue_ManualFlagsCombination() {
        Assert.True( EnumHelper.IsDefinedValue( _meta, 3 ) );
        Assert.False( EnumHelper.IsDefinedValue( _meta, 8 ) );
    }

    /// <summary>
    /// 测试判断原始值 - 手动元数据字典键枚举不分配
    /// </summary>
    [Fact]
    public void TestIsDefinedValue_ManualDictionaryIsAllocationFree() {
        for( int i = 0; i < 1000; i++ )
            EnumHelper.IsDefinedValue( _meta, 3 );
        long before = GC.GetAllocatedBytesForCurrentThread();
        for( int i = 0; i < 10000; i++ )
            EnumHelper.IsDefinedValue( _meta, 3 );
        Assert.Equal( 0, GC.GetAllocatedBytesForCurrentThread() - before );
    }

    #endregion
}
