namespace SafeConverter;

/// <summary>
/// UInt32 尝试转换测试
/// </summary>
public class SafeConvertTryToUInt32Test {

    #region TryToUInt32

    /// <summary>
    /// 测试尝试转换为 UInt32 - 字符串、泛型输入与装箱对象
    /// </summary>
    [Fact]
    public void TestTryToUInt32_SuccessPaths() {
        SafeConvert.TryToUInt32( "42", out uint expected );
        Assert.True( SafeConvert.TryToUInt32( "42", out uint fromString ) );
        Assert.Equal( expected, fromString );
        Assert.True( SafeConvert.TryToUInt32( expected, out uint fromTyped ) );
        Assert.Equal( expected, fromTyped );
        Assert.True( SafeConvert.TryToUInt32( (object)"42", out uint fromObject ) );
        Assert.Equal( expected, fromObject );
    }

    /// <summary>
    /// 测试尝试转换为 UInt32 - 失败返回 false 且结果为 default
    /// </summary>
    [Fact]
    public void TestTryToUInt32_Failure() {
        Assert.False( SafeConvert.TryToUInt32( string.Empty, out uint emptyText ) );
        Assert.Equal( default( uint ), emptyText );
        Assert.False( SafeConvert.TryToUInt32( (object)null, out uint nullObject ) );
        Assert.Equal( default( uint ), nullObject );
    }

    #endregion

}
