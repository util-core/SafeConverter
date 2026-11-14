namespace SafeConverter;

/// <summary>
/// Guid 尝试转换测试
/// </summary>
public class SafeConvertTryToGuidTest {

    #region TryToGuid

    /// <summary>
    /// 测试尝试转换为 Guid - 字符串、字符跨度、泛型输入与装箱对象
    /// </summary>
    [Fact]
    public void TestTryToGuid_SuccessPaths() {
        SafeConvert.TryToGuid( "0f8fad5b-d9cb-469f-a165-70867728950e", out Guid expected );
        Assert.True( SafeConvert.TryToGuid( "0f8fad5b-d9cb-469f-a165-70867728950e", out Guid fromString ) );
        Assert.Equal( expected, fromString );
        Assert.True( SafeConvert.TryToGuid( "0f8fad5b-d9cb-469f-a165-70867728950e".AsSpan(), out Guid fromSpan ) );
        Assert.Equal( expected, fromSpan );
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
        Assert.False( SafeConvert.TryToGuid( ReadOnlySpan<char>.Empty, out Guid emptySpan ) );
        Assert.Equal( default( Guid ), emptySpan );
        Assert.False( SafeConvert.TryToGuid( (object)null, out Guid nullObject ) );
        Assert.Equal( default( Guid ), nullObject );
    }

    /// <summary>
    /// 测试尝试转换为 Guid - 二进制字节跨度与空缓冲
    /// </summary>
    [Fact]
    public void TestTryToGuid_BinaryBytes() {
        byte[] bytes = new byte[16];
        Guid? expected = SafeConvert.TryToGuid( new ReadOnlySpan<byte>( bytes ), true, out Guid expectedValue ) ? expectedValue : null;
        bool ok = SafeConvert.TryToGuid( new ReadOnlySpan<byte>( bytes ), true, out Guid result );
        Assert.Equal( expected.HasValue, ok );
        Assert.Equal( expected.GetValueOrDefault(), result );
        Assert.False( SafeConvert.TryToGuid( ReadOnlySpan<byte>.Empty, true, out Guid empty ) );
        Assert.Equal( default( Guid ), empty );
    }

    /// <summary>
    /// 测试尝试转换为 Guid - UTF-8 文本字节跨度与低层解析器一致
    /// </summary>
    [Fact]
    public void TestTryToGuidFromUtf8_FromUtf8() {
        byte[] text = Encoding.UTF8.GetBytes( "0f8fad5b-d9cb-469f-a165-70867728950e" );
        bool expectedOk = ByteSpanParser.TryParse<Guid>( text, out Guid expected );
        bool ok = SafeConvert.TryToGuidFromUtf8( text, out Guid result );
        Assert.Equal( expectedOk, ok );
        Assert.Equal( expected, result );
        Assert.False( SafeConvert.TryToGuidFromUtf8( ReadOnlySpan<byte>.Empty, out Guid empty ) );
        Assert.Equal( default( Guid ), empty );
    }

    #endregion
}
