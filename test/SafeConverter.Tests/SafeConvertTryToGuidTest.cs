namespace SafeConverter;

/// <summary>
/// Guid 尝试转换测试
/// </summary>
public class SafeConvertTryToGuidTest {

    #region TryToGuid

    /// <summary>
    /// 测试尝试转换为 Guid - 字符串、泛型输入与装箱对象
    /// </summary>
    [Fact]
    public void TestTryToGuid_SuccessPaths() {
        SafeConvert.TryToGuid( "0f8fad5b-d9cb-469f-a165-70867728950e", out Guid expected );
        Assert.True( SafeConvert.TryToGuid( "0f8fad5b-d9cb-469f-a165-70867728950e", out Guid fromString ) );
        Assert.Equal( expected, fromString );
        Assert.True( SafeConvert.TryToGuid( expected, out Guid fromTyped ) );
        Assert.Equal( expected, fromTyped );
        Assert.True( SafeConvert.TryToGuid( (object)"0f8fad5b-d9cb-469f-a165-70867728950e", out Guid fromObject ) );
        Assert.Equal( expected, fromObject );
    }

    /// <summary>
    /// 测试尝试转换为 Guid - 失败返回 false 且结果为 default
    /// </summary>
    [Fact]
    public void TestTryToGuid_Failure() {
        Assert.False( SafeConvert.TryToGuid( string.Empty, out Guid emptyText ) );
        Assert.Equal( default( Guid ), emptyText );
        Assert.False( SafeConvert.TryToGuid( (object)null, out Guid nullObject ) );
        Assert.Equal( default( Guid ), nullObject );
    }

    #endregion
}
