namespace SafeConverter.Tests;

/// <summary>
/// 泛型写入入口可空源类型测试
/// </summary>
public class BufferConvertTryWriteTest {

    #region TryWrite 可空源类型

    /// <summary>
    /// 测试泛型写入入口 - 可空源类型写入后按对应读取入口往返一致
    /// </summary>
    [Fact]
    public void TestTryWrite_NullableSourceTypes() {
        Span<byte> buffer = new byte[32];

        Assert.True( BufferConvert.TryWrite( (bool?)true, buffer ) );
        Assert.True( BufferConvert.ReadBool( buffer ) );

        Assert.True( BufferConvert.TryWrite( (byte?)7, buffer ) );
        Assert.Equal( (byte)7, BufferConvert.ReadByte( buffer ) );

        Assert.True( BufferConvert.TryWrite( (sbyte?)-7, buffer ) );
        Assert.Equal( (sbyte)-7, BufferConvert.ReadSByte( buffer ) );

        Assert.True( BufferConvert.TryWrite( (char?)'A', buffer ) );
        Assert.Equal( 'A', BufferConvert.ReadChar( buffer ) );

        Assert.True( BufferConvert.TryWrite( (short?)-7, buffer ) );
        Assert.Equal( (short)-7, BufferConvert.ReadInt16( buffer ) );

        Assert.True( BufferConvert.TryWrite( (ushort?)7, buffer ) );
        Assert.Equal( (ushort)7, BufferConvert.ReadUInt16( buffer ) );

        Assert.True( BufferConvert.TryWrite( (int?)-7, buffer ) );
        Assert.Equal( -7, BufferConvert.ReadInt32( buffer ) );

        Assert.True( BufferConvert.TryWrite( (uint?)7u, buffer ) );
        Assert.Equal( 7u, BufferConvert.ReadUInt32( buffer ) );

        Assert.True( BufferConvert.TryWrite( (long?)-7L, buffer ) );
        Assert.Equal( -7L, BufferConvert.ReadInt64( buffer ) );

        Assert.True( BufferConvert.TryWrite( (ulong?)7UL, buffer ) );
        Assert.Equal( 7UL, BufferConvert.ReadUInt64( buffer ) );

        Assert.True( BufferConvert.TryWrite( (float?)7.5f, buffer ) );
        Assert.Equal( 7.5f, BufferConvert.ReadSingle( buffer ) );

        Assert.True( BufferConvert.TryWrite( (double?)7.5d, buffer ) );
        Assert.Equal( 7.5d, BufferConvert.ReadDouble( buffer ) );

        Assert.True( BufferConvert.TryWrite( (decimal?)7.5m, buffer ) );
        Assert.Equal( 7.5m, BufferConvert.ReadDecimal( buffer ) );

        DateTime dateTime = new( 2024, 5, 6, 7, 8, 9 );
        Assert.True( BufferConvert.TryWrite( (DateTime?)dateTime, buffer ) );
        Assert.Equal( dateTime, BufferConvert.ReadDateTime( buffer ) );

        TimeSpan timeSpan = TimeSpan.FromSeconds( 90 );
        Assert.True( BufferConvert.TryWrite( (TimeSpan?)timeSpan, buffer ) );
        Assert.Equal( timeSpan, BufferConvert.ReadTimeSpan( buffer ) );

        Guid guid = new( "11223344-5566-7788-99aa-bbccddeeff00" );
        Assert.True( BufferConvert.TryWrite( (Guid?)guid, buffer ) );
        Assert.Equal( guid, BufferConvert.ReadGuid( buffer ) );
    }

    /// <summary>
    /// 测试泛型写入入口 - 可空源类型无值时写入失败
    /// </summary>
    [Fact]
    public void TestTryWrite_NullableSourceWithoutValue() {
        Span<byte> buffer = new byte[32];
        Assert.False( BufferConvert.TryWrite( (int?)null, buffer ) );
        Assert.False( BufferConvert.TryWrite( (Guid?)null, buffer ) );
    }

    #endregion
}
