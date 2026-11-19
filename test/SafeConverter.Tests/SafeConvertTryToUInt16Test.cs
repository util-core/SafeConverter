namespace SafeConverter;

/// <summary>
/// UInt16 尝试转换测试
/// </summary>
public class SafeConvertTryToUInt16Test {

    #region TryToUInt16

    /// <summary>
    /// 测试尝试转换为 UInt16 - 字符串、泛型输入与装箱对象
    /// </summary>
    [Fact]
    public void TestTryToUInt16_SuccessPaths() {
        SafeConvert.TryToUInt16( "42", out ushort expected );
        Assert.True( SafeConvert.TryToUInt16( "42", out ushort fromString ) );
        Assert.Equal( expected, fromString );
        Assert.True( SafeConvert.TryToUInt16( expected, out ushort fromTyped ) );
        Assert.Equal( expected, fromTyped );
        Assert.True( SafeConvert.TryToUInt16( (object)"42", out ushort fromObject ) );
        Assert.Equal( expected, fromObject );
    }

    /// <summary>
    /// 测试尝试转换为 UInt16 - 失败返回 false 且结果为 default
    /// </summary>
    [Fact]
    public void TestTryToUInt16_Failure() {
        Assert.False( SafeConvert.TryToUInt16( string.Empty, out ushort emptyText ) );
        Assert.Equal( default( ushort ), emptyText );
        Assert.False( SafeConvert.TryToUInt16( (object)null, out ushort nullObject ) );
        Assert.Equal( default( ushort ), nullObject );
    }

    #endregion

}
