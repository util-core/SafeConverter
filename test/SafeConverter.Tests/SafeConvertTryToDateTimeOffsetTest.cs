namespace SafeConverter;

/// <summary>
/// DateTimeOffset 尝试转换测试
/// </summary>
public class SafeConvertTryToDateTimeOffsetTest {

    #region TryToDateTimeOffset

    /// <summary>
    /// 测试尝试转换为 DateTimeOffset - 字符串、泛型输入与装箱对象
    /// </summary>
    [Fact]
    public void TestTryToDateTimeOffset_SuccessPaths() {
        SafeConvert.TryToDateTimeOffset( "2023-01-01T12:30:00+08:00", out DateTimeOffset expected );
        Assert.True( SafeConvert.TryToDateTimeOffset( "2023-01-01T12:30:00+08:00", out DateTimeOffset fromString ) );
        Assert.Equal( expected, fromString );
        Assert.True( SafeConvert.TryToDateTimeOffset( expected, out DateTimeOffset fromTyped ) );
        Assert.Equal( expected, fromTyped );
        Assert.True( SafeConvert.TryToDateTimeOffset( (object)"2023-01-01T12:30:00+08:00", out DateTimeOffset fromObject ) );
        Assert.Equal( expected, fromObject );
    }

    /// <summary>
    /// 测试尝试转换为 DateTimeOffset - 失败返回 false 且结果为 default
    /// </summary>
    [Fact]
    public void TestTryToDateTimeOffset_Failure() {
        Assert.False( SafeConvert.TryToDateTimeOffset( string.Empty, out DateTimeOffset emptyText ) );
        Assert.Equal( default( DateTimeOffset ), emptyText );
        Assert.False( SafeConvert.TryToDateTimeOffset( (object)null, out DateTimeOffset nullObject ) );
        Assert.Equal( default( DateTimeOffset ), nullObject );
    }

    #endregion
}
