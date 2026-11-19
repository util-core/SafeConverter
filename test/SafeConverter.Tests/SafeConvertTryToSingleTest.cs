namespace SafeConverter;

/// <summary>
/// Single 尝试转换测试
/// </summary>
public class SafeConvertTryToSingleTest {

    #region TryToSingle

    /// <summary>
    /// 测试尝试转换为 Single - 字符串、泛型输入与装箱对象
    /// </summary>
    [Fact]
    public void TestTryToSingle_SuccessPaths() {
        SafeConvert.TryToSingle( "42.5", out float expected );
        Assert.True( SafeConvert.TryToSingle( "42.5", out float fromString ) );
        Assert.Equal( expected, fromString );
        Assert.True( SafeConvert.TryToSingle( expected, out float fromTyped ) );
        Assert.Equal( expected, fromTyped );
        Assert.True( SafeConvert.TryToSingle( (object)"42.5", out float fromObject ) );
        Assert.Equal( expected, fromObject );
    }

    /// <summary>
    /// 测试尝试转换为 Single - 失败返回 false 且结果为 default
    /// </summary>
    [Fact]
    public void TestTryToSingle_Failure() {
        Assert.False( SafeConvert.TryToSingle( string.Empty, out float emptyText ) );
        Assert.Equal( default( float ), emptyText );
        Assert.False( SafeConvert.TryToSingle( (object)null, out float nullObject ) );
        Assert.Equal( default( float ), nullObject );
    }

    #endregion

}
