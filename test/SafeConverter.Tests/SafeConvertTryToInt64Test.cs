namespace SafeConverter;

/// <summary>
/// Int64 尝试转换测试
/// </summary>
public class SafeConvertTryToInt64Test {

    #region TryToInt64

    /// <summary>
    /// 测试尝试转换为 Int64 - 字符串、泛型输入与装箱对象
    /// </summary>
    [Fact]
    public void TestTryToInt64_SuccessPaths() {
        SafeConvert.TryToInt64( "42", out long expected );
        Assert.True( SafeConvert.TryToInt64( "42", out long fromString ) );
        Assert.Equal( expected, fromString );
        Assert.True( SafeConvert.TryToInt64( expected, out long fromTyped ) );
        Assert.Equal( expected, fromTyped );
        Assert.True( SafeConvert.TryToInt64( (object)"42", out long fromObject ) );
        Assert.Equal( expected, fromObject );
    }

    /// <summary>
    /// 测试尝试转换为 Int64 - 失败返回 false 且结果为 default
    /// </summary>
    [Fact]
    public void TestTryToInt64_Failure() {
        Assert.False( SafeConvert.TryToInt64( string.Empty, out long emptyText ) );
        Assert.Equal( default( long ), emptyText );
        Assert.False( SafeConvert.TryToInt64( (object)null, out long nullObject ) );
        Assert.Equal( default( long ), nullObject );
    }

    #endregion

}
