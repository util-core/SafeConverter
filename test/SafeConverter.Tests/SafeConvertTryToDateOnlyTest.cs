namespace SafeConverter;

/// <summary>
/// DateOnly 尝试转换测试
/// </summary>
public class SafeConvertTryToDateOnlyTest {

    #region TryToDateOnly

    /// <summary>
    /// 测试尝试转换为 DateOnly - 字符串、泛型输入与装箱对象
    /// </summary>
    [Fact]
    public void TestTryToDateOnly_SuccessPaths() {
        SafeConvert.TryToDateOnly( "2023-01-01", out DateOnly expected );
        Assert.True( SafeConvert.TryToDateOnly( "2023-01-01", out DateOnly fromString ) );
        Assert.Equal( expected, fromString );
        Assert.True( SafeConvert.TryToDateOnly( expected, out DateOnly fromTyped ) );
        Assert.Equal( expected, fromTyped );
        Assert.True( SafeConvert.TryToDateOnly( (object)"2023-01-01", out DateOnly fromObject ) );
        Assert.Equal( expected, fromObject );
    }

    /// <summary>
    /// 测试尝试转换为 DateOnly - 失败返回 false 且结果为 default
    /// </summary>
    [Fact]
    public void TestTryToDateOnly_Failure() {
        Assert.False( SafeConvert.TryToDateOnly( string.Empty, out DateOnly emptyText ) );
        Assert.Equal( default( DateOnly ), emptyText );
        Assert.False( SafeConvert.TryToDateOnly( (object)null, out DateOnly nullObject ) );
        Assert.Equal( default( DateOnly ), nullObject );
    }

    #endregion
}
