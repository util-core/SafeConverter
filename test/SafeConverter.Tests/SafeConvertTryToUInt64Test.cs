namespace SafeConverter;

/// <summary>
/// UInt64 尝试转换测试
/// </summary>
public class SafeConvertTryToUInt64Test {

    #region TryToUInt64

    /// <summary>
    /// 测试尝试转换为 UInt64 - 字符串、泛型输入与装箱对象
    /// </summary>
    [Fact]
    public void TestTryToUInt64_SuccessPaths() {
        SafeConvert.TryToUInt64( "42", out ulong expected );
        Assert.True( SafeConvert.TryToUInt64( "42", out ulong fromString ) );
        Assert.Equal( expected, fromString );
        Assert.True( SafeConvert.TryToUInt64( expected, out ulong fromTyped ) );
        Assert.Equal( expected, fromTyped );
        Assert.True( SafeConvert.TryToUInt64( (object)"42", out ulong fromObject ) );
        Assert.Equal( expected, fromObject );
    }

    /// <summary>
    /// 测试尝试转换为 UInt64 - 失败返回 false 且结果为 default
    /// </summary>
    [Fact]
    public void TestTryToUInt64_Failure() {
        Assert.False( SafeConvert.TryToUInt64( string.Empty, out ulong emptyText ) );
        Assert.Equal( default( ulong ), emptyText );
        Assert.False( SafeConvert.TryToUInt64( (object)null, out ulong nullObject ) );
        Assert.Equal( default( ulong ), nullObject );
    }

    #endregion

}
