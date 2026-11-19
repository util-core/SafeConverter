namespace SafeConverter;

/// <summary>
/// Int16 尝试转换测试
/// </summary>
public class SafeConvertTryToInt16Test {

    #region TryToInt16

    /// <summary>
    /// 测试尝试转换为 Int16 - 字符串、泛型输入与装箱对象
    /// </summary>
    [Fact]
    public void TestTryToInt16_SuccessPaths() {
        SafeConvert.TryToInt16( "42", out short expected );
        Assert.True( SafeConvert.TryToInt16( "42", out short fromString ) );
        Assert.Equal( expected, fromString );
        Assert.True( SafeConvert.TryToInt16( expected, out short fromTyped ) );
        Assert.Equal( expected, fromTyped );
        Assert.True( SafeConvert.TryToInt16( (object)"42", out short fromObject ) );
        Assert.Equal( expected, fromObject );
    }

    /// <summary>
    /// 测试尝试转换为 Int16 - 失败返回 false 且结果为 default
    /// </summary>
    [Fact]
    public void TestTryToInt16_Failure() {
        Assert.False( SafeConvert.TryToInt16( string.Empty, out short emptyText ) );
        Assert.Equal( default( short ), emptyText );
        Assert.False( SafeConvert.TryToInt16( (object)null, out short nullObject ) );
        Assert.Equal( default( short ), nullObject );
    }

    #endregion

}
