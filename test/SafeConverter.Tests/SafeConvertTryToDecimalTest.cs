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

    #region 溢出边界

    /// <summary>
    /// 测试尝试转换为 Decimal - 浮点超出范围返回 false
    /// </summary>
    [Fact]
    public void TestTryToDecimal_FloatOverflow() {
        Assert.False( SafeConvert.TryToDecimal( double.MaxValue, out decimal doubleMax ) );
        Assert.Equal( default( decimal ), doubleMax );
        Assert.False( SafeConvert.TryToDecimal( double.MinValue, out decimal doubleMin ) );
        Assert.Equal( default( decimal ), doubleMin );
        Assert.False( SafeConvert.TryToDecimal( float.MaxValue, out decimal floatMax ) );
        Assert.Equal( default( decimal ), floatMax );
        Assert.False( SafeConvert.TryToDecimal( float.MinValue, out decimal floatMin ) );
        Assert.Equal( default( decimal ), floatMin );
    }

    /// <summary>
    /// 测试尝试转换为 Decimal - 浮点非有限值返回 false
    /// </summary>
    [Fact]
    public void TestTryToDecimal_FloatNonFinite() {
        Assert.False( SafeConvert.TryToDecimal( double.NaN, out decimal nan ) );
        Assert.Equal( default( decimal ), nan );
        Assert.False( SafeConvert.TryToDecimal( double.PositiveInfinity, out decimal positiveInfinity ) );
        Assert.Equal( default( decimal ), positiveInfinity );
        Assert.False( SafeConvert.TryToDecimal( float.NegativeInfinity, out decimal negativeInfinity ) );
        Assert.Equal( default( decimal ), negativeInfinity );
    }

    /// <summary>
    /// 测试尝试转换为 Decimal - 浮点范围内正常转换
    /// </summary>
    [Fact]
    public void TestTryToDecimal_FloatWithinRange() {
        Assert.True( SafeConvert.TryToDecimal( 1.5d, out decimal fromDouble ) );
        Assert.Equal( 1.5m, fromDouble );
        Assert.True( SafeConvert.TryToDecimal( 1.5f, out decimal fromFloat ) );
        Assert.Equal( 1.5m, fromFloat );
        Assert.True( SafeConvert.TryToDecimal( 0d, out decimal zero ) );
        Assert.Equal( 0m, zero );
        Assert.True( SafeConvert.TryToDecimal( -1.5d, out decimal negative ) );
        Assert.Equal( -1.5m, negative );
    }

    #endregion
}
