namespace SafeConverter;

/// <summary>
/// Decimal 尝试转换测试
/// </summary>
public class SafeConvertTryToDecimalTest {

    #region TryToDecimal

    /// <summary>
    /// 测试尝试转换为 Decimal - 字符串、泛型输入与装箱对象
    /// </summary>
    [Fact]
    public void TestTryToDecimal_SuccessPaths() {
        SafeConvert.TryToDecimal( "42.5", out decimal expected );
        Assert.True( SafeConvert.TryToDecimal( "42.5", out decimal fromString ) );
        Assert.Equal( expected, fromString );
        Assert.True( SafeConvert.TryToDecimal( expected, out decimal fromTyped ) );
        Assert.Equal( expected, fromTyped );
        Assert.True( SafeConvert.TryToDecimal( (object)"42.5", out decimal fromObject ) );
        Assert.Equal( expected, fromObject );
    }

    /// <summary>
    /// 测试尝试转换为 Decimal - 失败返回 false 且结果为 default
    /// </summary>
    [Fact]
    public void TestTryToDecimal_Failure() {
        Assert.False( SafeConvert.TryToDecimal( string.Empty, out decimal emptyText ) );
        Assert.Equal( default( decimal ), emptyText );
        Assert.False( SafeConvert.TryToDecimal( (object)null, out decimal nullObject ) );
        Assert.Equal( default( decimal ), nullObject );
    }

    #endregion
}
