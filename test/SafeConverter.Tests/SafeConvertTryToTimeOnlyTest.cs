namespace SafeConverter;

/// <summary>
/// TimeOnly 尝试转换测试
/// </summary>
public class SafeConvertTryToTimeOnlyTest {

    #region TryToTimeOnly

    /// <summary>
    /// 测试尝试转换为 TimeOnly - 字符串、泛型输入与装箱对象
    /// </summary>
    [Fact]
    public void TestTryToTimeOnly_SuccessPaths() {
        SafeConvert.TryToTimeOnly( "12:30", out TimeOnly expected );
        Assert.True( SafeConvert.TryToTimeOnly( "12:30", out TimeOnly fromString ) );
        Assert.Equal( expected, fromString );
        Assert.True( SafeConvert.TryToTimeOnly( expected, out TimeOnly fromTyped ) );
        Assert.Equal( expected, fromTyped );
        Assert.True( SafeConvert.TryToTimeOnly( (object)"12:30", out TimeOnly fromObject ) );
        Assert.Equal( expected, fromObject );
    }

    /// <summary>
    /// 测试尝试转换为 TimeOnly - 失败返回 false 且结果为 default
    /// </summary>
    [Fact]
    public void TestTryToTimeOnly_Failure() {
        Assert.False( SafeConvert.TryToTimeOnly( string.Empty, out TimeOnly emptyText ) );
        Assert.Equal( default( TimeOnly ), emptyText );
        Assert.False( SafeConvert.TryToTimeOnly( (object)null, out TimeOnly nullObject ) );
        Assert.Equal( default( TimeOnly ), nullObject );
    }

    #endregion
}
