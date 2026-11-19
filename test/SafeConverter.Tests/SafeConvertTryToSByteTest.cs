namespace SafeConverter;

/// <summary>
/// SByte 尝试转换测试
/// </summary>
public class SafeConvertTryToSByteTest {

    #region TryToSByte

    /// <summary>
    /// 测试尝试转换为 SByte - 字符串、泛型输入与装箱对象
    /// </summary>
    [Fact]
    public void TestTryToSByte_SuccessPaths() {
        SafeConvert.TryToSByte( "42", out sbyte expected );
        Assert.True( SafeConvert.TryToSByte( "42", out sbyte fromString ) );
        Assert.Equal( expected, fromString );
        Assert.True( SafeConvert.TryToSByte( expected, out sbyte fromTyped ) );
        Assert.Equal( expected, fromTyped );
        Assert.True( SafeConvert.TryToSByte( (object)"42", out sbyte fromObject ) );
        Assert.Equal( expected, fromObject );
    }

    /// <summary>
    /// 测试尝试转换为 SByte - 失败返回 false 且结果为 default
    /// </summary>
    [Fact]
    public void TestTryToSByte_Failure() {
        Assert.False( SafeConvert.TryToSByte( string.Empty, out sbyte emptyText ) );
        Assert.Equal( default( sbyte ), emptyText );
        Assert.False( SafeConvert.TryToSByte( (object)null, out sbyte nullObject ) );
        Assert.Equal( default( sbyte ), nullObject );
    }

    #endregion
}
