namespace SafeConverter;

/// <summary>
/// Char 尝试转换测试
/// </summary>
public class SafeConvertTryToCharTest {

    #region TryToChar

    /// <summary>
    /// 测试尝试转换为 Char - 字符串、泛型输入与装箱对象
    /// </summary>
    [Fact]
    public void TestTryToChar_SuccessPaths() {
        SafeConvert.TryToChar( "A", out char expected );
        Assert.True( SafeConvert.TryToChar( "A", out char fromString ) );
        Assert.Equal( expected, fromString );
        Assert.True( SafeConvert.TryToChar( expected, out char fromTyped ) );
        Assert.Equal( expected, fromTyped );
        Assert.True( SafeConvert.TryToChar( (object)"A", out char fromObject ) );
        Assert.Equal( expected, fromObject );
    }

    /// <summary>
    /// 测试尝试转换为 Char - 失败返回 false 且结果为 default
    /// </summary>
    [Fact]
    public void TestTryToChar_Failure() {
        Assert.False( SafeConvert.TryToChar( string.Empty, out char emptyText ) );
        Assert.Equal( default( char ), emptyText );
        Assert.False( SafeConvert.TryToChar( (object)null, out char nullObject ) );
        Assert.Equal( default( char ), nullObject );
    }

    #endregion
}
