namespace SafeConverter.Tests;

/// <summary>
/// 字节流边界测试
/// </summary>
public class BufferConvertBoundaryTest {

    #region ReadString

    /// <summary>
    /// 测试读取字符串 - 起始索引与长度相加溢出
    /// </summary>
    [Fact]
    public void TestReadString_IndexCountOverflow() {
        byte[] buffer = new byte[] { 1, 2, 3 };
        Assert.Equal( string.Empty, BufferConvert.ReadString( buffer, int.MaxValue, 10 ) );
        Assert.Equal( string.Empty, BufferConvert.ReadString( buffer, 2, int.MaxValue ) );
    }

    #endregion

    #region TryWriteString

    /// <summary>
    /// 测试写入字符串 - 起始索引与长度相加溢出
    /// </summary>
    [Fact]
    public void TestTryWriteString_IndexCountOverflow() {
        byte[] buffer = new byte[4];
        Assert.False( BufferConvert.TryWriteString( "a", buffer, 1, int.MaxValue ) );
        Assert.False( BufferConvert.TryWriteString( "a", buffer, 0, int.MaxValue ) );
    }

    #endregion

    #region OrNull 空缓冲

    /// <summary>
    /// 测试可空读取 - 空缓冲区与 null 数组一律返回 null
    /// </summary>
    [Fact]
    public void TestOrNull_EmptyOrNullBuffer_ReturnsNull() {
        Assert.Null( BufferConvert.ReadBoolOrNull( ReadOnlySpan<byte>.Empty ) );
        Assert.Null( BufferConvert.ReadBoolOrNull( (byte[])null ) );
        Assert.Null( BufferConvert.ReadByteOrNull( ReadOnlySpan<byte>.Empty ) );
        Assert.Null( BufferConvert.ReadByteOrNull( Array.Empty<byte>() ) );
        Assert.Null( BufferConvert.ReadSByteOrNull( ReadOnlySpan<byte>.Empty ) );
        Assert.Null( BufferConvert.ReadSByteOrNull( Array.Empty<byte>() ) );
        Assert.Null( BufferConvert.ReadCharOrNull( ReadOnlySpan<byte>.Empty ) );
        Assert.Null( BufferConvert.ReadCharOrNull( Array.Empty<byte>() ) );
        Assert.Null( BufferConvert.ReadInt16OrNull( ReadOnlySpan<byte>.Empty ) );
        Assert.Null( BufferConvert.ReadInt16OrNull( Array.Empty<byte>() ) );
        Assert.Null( BufferConvert.ReadUInt16OrNull( ReadOnlySpan<byte>.Empty ) );
        Assert.Null( BufferConvert.ReadUInt16OrNull( Array.Empty<byte>() ) );
        Assert.Null( BufferConvert.ReadInt32OrNull( ReadOnlySpan<byte>.Empty ) );
        Assert.Null( BufferConvert.ReadInt32OrNull( Array.Empty<byte>() ) );
        Assert.Null( BufferConvert.ReadUInt32OrNull( ReadOnlySpan<byte>.Empty ) );
        Assert.Null( BufferConvert.ReadUInt32OrNull( Array.Empty<byte>() ) );
        Assert.Null( BufferConvert.ReadInt64OrNull( ReadOnlySpan<byte>.Empty ) );
        Assert.Null( BufferConvert.ReadInt64OrNull( Array.Empty<byte>() ) );
        Assert.Null( BufferConvert.ReadUInt64OrNull( ReadOnlySpan<byte>.Empty ) );
        Assert.Null( BufferConvert.ReadUInt64OrNull( Array.Empty<byte>() ) );
        Assert.Null( BufferConvert.ReadSingleOrNull( ReadOnlySpan<byte>.Empty ) );
        Assert.Null( BufferConvert.ReadSingleOrNull( Array.Empty<byte>() ) );
        Assert.Null( BufferConvert.ReadDoubleOrNull( ReadOnlySpan<byte>.Empty ) );
        Assert.Null( BufferConvert.ReadDoubleOrNull( Array.Empty<byte>() ) );
        Assert.Null( BufferConvert.ReadDecimalOrNull( ReadOnlySpan<byte>.Empty ) );
        Assert.Null( BufferConvert.ReadDecimalOrNull( Array.Empty<byte>() ) );
        Assert.Null( BufferConvert.ReadDateTimeOrNull( ReadOnlySpan<byte>.Empty ) );
        Assert.Null( BufferConvert.ReadDateTimeOrNull( Array.Empty<byte>() ) );
        Assert.Null( BufferConvert.ReadTimeSpanOrNull( ReadOnlySpan<byte>.Empty ) );
        Assert.Null( BufferConvert.ReadTimeSpanOrNull( Array.Empty<byte>() ) );
        Assert.Null( BufferConvert.ReadGuidOrNull( ReadOnlySpan<byte>.Empty ) );
        Assert.Null( BufferConvert.ReadGuidOrNull( Array.Empty<byte>() ) );
    }

    #endregion

    #region 数值语义

    /// <summary>
    /// 测试布尔读取 - 非 0 字节即为 true
    /// </summary>
    [Fact]
    public void TestReadBool_NonZeroByteIsTrue() {
        Assert.False( BufferConvert.ReadBoolOrNull( new byte[] { 0 } ).Value );
        Assert.True( BufferConvert.ReadBoolOrNull( new byte[] { 2 } ).Value );
        Assert.True( BufferConvert.ReadBoolOrNull( new byte[] { 0xFF } ).Value );
    }

    /// <summary>
    /// 测试可空读取 - null 数组一律返回 null
    /// </summary>
    [Fact]
    public void TestOrNull_NullArray_ReturnsNull() {
        Assert.Null( BufferConvert.ReadInt16OrNull( null, 0 ) );
        Assert.Null( BufferConvert.ReadUInt16OrNull( null, 0 ) );
        Assert.Null( BufferConvert.ReadUInt32OrNull( null, 0 ) );
        Assert.Null( BufferConvert.ReadInt64OrNull( null, 0 ) );
        Assert.Null( BufferConvert.ReadUInt64OrNull( null, 0 ) );
        Assert.Null( BufferConvert.ReadSingleOrNull( null, 0 ) );
        Assert.Null( BufferConvert.ReadDoubleOrNull( null, 0 ) );
        Assert.Equal( string.Empty, BufferConvert.ReadString( (byte[])null, (Encoding)null ) );
    }

    /// <summary>
    /// 测试 Span 写入 - 空间不足返回 false
    /// </summary>
    [Fact]
    public void TestTryWrite_SpanInsufficientSpace_ReturnsFalse() {
        Assert.False( BufferConvert.TryWriteBool( true, Span<byte>.Empty ) );
        Assert.False( BufferConvert.TryWriteByte( 1, Span<byte>.Empty ) );
        Assert.False( BufferConvert.TryWriteSByte( 1, Span<byte>.Empty ) );
        Assert.False( BufferConvert.TryWriteInt16( 1, new byte[1] ) );
        Assert.False( BufferConvert.TryWriteUInt16( 1, new byte[1] ) );
        Assert.False( BufferConvert.TryWriteInt32( 1, new byte[3] ) );
        Assert.False( BufferConvert.TryWriteUInt32( 1, new byte[3] ) );
        Assert.False( BufferConvert.TryWriteInt64( 1, new byte[7] ) );
        Assert.False( BufferConvert.TryWriteUInt64( 1, new byte[7] ) );
        Assert.False( BufferConvert.TryWriteSingle( 1, new byte[3] ) );
        Assert.False( BufferConvert.TryWriteDouble( 1, new byte[7] ) );
        Assert.False( BufferConvert.TryWriteDecimal( 1m, new byte[15] ) );
        Assert.False( BufferConvert.TryWriteGuid( Guid.NewGuid(), new byte[15] ) );
        Assert.False( BufferConvert.TryWriteByteArray( new byte[4], new byte[3] ) );

        // 非 0 值不能整除 0 的写入
        Assert.False( BufferConvert.TryWriteString( "hi", Span<byte>.Empty ) );
    }

    /// <summary>
    /// 测试写入字符串 - 严格编码写入失败,空字符串 0 字节成功
    /// </summary>
    [Fact]
    public void TestToBytes_StrictEncodingFailure_ReturnsEmpty() {
        Encoding asciiStrict = Encoding.GetEncoding( "ascii", EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback );
        Assert.Empty( BufferConvert.ToBytes( "中", asciiStrict ) );
        Assert.False( BufferConvert.TryWriteString( "中", new byte[16], asciiStrict ) );
    }

    /// <summary>
    /// 测试读取字符串 - 空 Span 返回空字符串
    /// </summary>
    [Fact]
    public void TestReadString_EmptySpan_ReturnsEmpty() {
        Assert.Equal( string.Empty, BufferConvert.ReadString( ReadOnlySpan<byte>.Empty ) );
    }

    /// <summary>
    /// 测试可空 DateTime 读取 - 非法 ticks 返回 null,合法边界往返一致
    /// </summary>
    [Fact]
    public void TestReadDateTimeOrNull_TickValidation() {
        // long.MaxValue 超出 DateTime.Ticks 上限
        Assert.Null( BufferConvert.ReadDateTimeOrNull( BufferConvert.ToBytes( long.MaxValue ) ) );
        // 负 ticks 低于下限
        Assert.Null( BufferConvert.ReadDateTimeOrNull( BufferConvert.ToBytes( -1L ) ) );

        Assert.Equal( DateTime.MinValue, BufferConvert.ReadDateTimeOrNull( BufferConvert.ToBytes( DateTime.MinValue.Ticks ) ).Value );
        Assert.Equal( DateTime.MaxValue, BufferConvert.ReadDateTimeOrNull( BufferConvert.ToBytes( DateTime.MaxValue.Ticks ) ).Value );
    }

    /// <summary>
    /// 测试可空 decimal 读取 - scale 超 28 返回 null,带刻度负数大端序往返一致
    /// </summary>
    [Fact]
    public void TestReadDecimalOrNull_ScaleAndEndianness() {
        // flags 高位字节为 scale,scale=29 超出 decimal 上限
        byte[] overScale = new byte[16];
        overScale[14] = 29;
        Assert.Null( BufferConvert.ReadDecimalOrNull( overScale ) );

        decimal value = -1234567890.123456789m;
        Assert.Equal( value, BufferConvert.ReadDecimalOrNull( BufferConvert.ToBytes( value, false ), false ).Value );
    }

    #endregion

    #region TryWriteString 语义

    /// <summary>
    /// 测试写入字符串 - 空文本写入视为成功,空间不足与严格回退失败
    /// </summary>
    [Fact]
    public void TestTryWriteString_EmptyInputAndShortBuffer() {
        // 空文本写入 0 字节,任意缓冲区包括空缓冲区都成功
        Assert.True( BufferConvert.TryWriteString( null, Span<byte>.Empty ) );
        Assert.True( BufferConvert.TryWriteString( string.Empty, Span<byte>.Empty ) );
        Assert.True( BufferConvert.TryWriteString( null, new byte[0] ) );
        Assert.True( BufferConvert.TryWriteString( string.Empty, new byte[0] ) );
        Assert.True( BufferConvert.TryWriteString( null, (byte[])null ) );
        Assert.True( BufferConvert.TryWriteString( string.Empty, new byte[4], 4 ) );

        // 空间不足返回 false
        Assert.False( BufferConvert.TryWriteString( "hello", new byte[4] ) );
        Assert.False( BufferConvert.TryWriteString( "hello", new byte[10], 1, 3 ) );

        // 严格回退编码遇到不可映射字符返回 false 且不抛错
        Encoding asciiStrict = Encoding.GetEncoding( "ascii", EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback );
        Assert.False( BufferConvert.TryWriteString( "中", new byte[10], asciiStrict ) );

        // 成功写入后内容正确
        byte[] target = new byte[10];
        Assert.True( BufferConvert.TryWriteString( "hi", target, 2 ) );
        Assert.Equal( "hi", Encoding.UTF8.GetString( target, 2, 2 ) );
    }

    #endregion
}
