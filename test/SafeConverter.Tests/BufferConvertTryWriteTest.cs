namespace SafeConverter.Tests;

/// <summary>
/// 泛型写入入口可空源类型测试
/// </summary>
[Collection( "TimeConvertGlobalSwitches" )]
public class BufferConvertTryWriteTest {

    #region 测试初始化

    /// <summary>
    /// 断言日期时间读写结果与期望值一致
    /// </summary>
    private static void AssertDateTimeValue( DateTime expected, DateTime actual ) {
        Assert.Equal( expected.Kind, actual.Kind );
        Assert.Equal( expected.Ticks, actual.Ticks );
    }

    #endregion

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

    /// <summary>
    /// 测试日期时间字节读写 - 按全局开关归一化并保留目标类型
    /// </summary>
    [Fact]
    public void TestDateTimeBuffer_NormalizesByGlobalSwitch() {
        bool oldUseUtc = TimeConvert.IsUseUtc;
        bool oldUnspecifiedIsUtc = TimeConvert.UnspecifiedIsUtc;
        try {
            TimeConvert.UnspecifiedIsUtc = false;
            DateTime utcInput = new DateTime( 2024, 5, 6, 7, 8, 9, DateTimeKind.Utc );
            Span<byte> buffer = stackalloc byte[8];
            TimeConvert.IsUseUtc = true;
            Assert.True( BufferConvert.TryWriteDateTime( utcInput, buffer ) );
            AssertDateTimeValue( utcInput, BufferConvert.ReadDateTime( buffer ) );
            AssertDateTimeValue( utcInput, BufferConvert.ReadDateTime( BufferConvert.ToBytes( utcInput ) ) );

            TimeConvert.IsUseUtc = false;
            DateTime expectedLocal = utcInput.ToLocalTime();
            Assert.True( BufferConvert.TryWriteDateTime( utcInput, buffer ) );
            AssertDateTimeValue( expectedLocal, BufferConvert.ReadDateTime( buffer ) );
            AssertDateTimeValue( expectedLocal, BufferConvert.ReadDateTime( BufferConvert.ToBytes( utcInput ) ) );

            DateTime unspecifiedInput = new DateTime( 2024, 5, 6, 7, 8, 9 );
            Assert.True( BufferConvert.TryWriteDateTime( unspecifiedInput, buffer ) );
            AssertDateTimeValue( DateTime.SpecifyKind( unspecifiedInput, DateTimeKind.Local ), BufferConvert.ReadDateTime( buffer ) );
            TimeConvert.IsUseUtc = true;
            AssertDateTimeValue( DateTime.SpecifyKind( unspecifiedInput, DateTimeKind.Utc ), BufferConvert.ReadDateTime( buffer ) );
        }
        finally {
            TimeConvert.IsUseUtc = oldUseUtc;
            TimeConvert.UnspecifiedIsUtc = oldUnspecifiedIsUtc;
        }
    }

    #endregion

    #region TryWrite byte[] 偏移重载

    /// <summary>
    /// 测试写入字节数组偏移重载 - 全类型写入后按偏移读取往返一致
    /// </summary>
    [Fact]
    public void TestTryWrite_ArrayStartIndex_RoundTrip() {
        byte[] buffer = new byte[64];
        Array.Fill( buffer, (byte)0xCC );

        Assert.True( BufferConvert.TryWriteChar( '中', buffer, 2 ) );
        Assert.Equal( '中', BufferConvert.ReadChar( buffer, 2 ) );

        Assert.True( BufferConvert.TryWriteInt16( -1234, buffer, 4 ) );
        Assert.Equal( (short)-1234, BufferConvert.ReadInt16( buffer, 4 ) );

        Assert.True( BufferConvert.TryWriteUInt16( 54321, buffer, 6 ) );
        Assert.Equal( (ushort)54321, BufferConvert.ReadUInt16( buffer, 6 ) );

        Assert.True( BufferConvert.TryWriteUInt32( 3123456789U, buffer, 8 ) );
        Assert.Equal( 3123456789U, BufferConvert.ReadUInt32( buffer, 8 ) );

        Assert.True( BufferConvert.TryWriteUInt64( 12345678901234567890UL, buffer, 12 ) );
        Assert.Equal( 12345678901234567890UL, BufferConvert.ReadUInt64( buffer, 12 ) );

        Assert.True( BufferConvert.TryWriteSingle( 123.456f, buffer, 20 ) );
        Assert.Equal( 123.456f, BufferConvert.ReadSingle( buffer, 20 ) );

        Assert.True( BufferConvert.TryWriteDouble( 123.456789d, buffer, 24 ) );
        Assert.Equal( 123.456789d, BufferConvert.ReadDouble( buffer, 24 ) );

        DateTime date = new( 2026, 11, 12, 10, 20, 30 );
        Assert.True( BufferConvert.TryWriteDateTime( date, buffer, 32 ) );
        Assert.Equal( date, BufferConvert.ReadDateTime( buffer, 32 ) );

        TimeSpan span = TimeSpan.FromSeconds( 90.5 );
        Assert.True( BufferConvert.TryWriteTimeSpan( span, buffer, 40 ) );
        Assert.Equal( span, BufferConvert.ReadTimeSpan( buffer, 40 ) );

        // 大端序写入后按大端序读回
        Assert.True( BufferConvert.TryWriteChar( '中', buffer, 48, false ) );
        Assert.Equal( '中', BufferConvert.ReadChar( buffer, 48, false ) );
        Assert.True( BufferConvert.TryWriteDateTime( date, buffer, 50, false ) );
        Assert.Equal( date, BufferConvert.ReadDateTime( buffer, 50, false ) );
    }

    /// <summary>
    /// 测试写入字节数组偏移重载 - 空间不足或偏移越界返回 false 且不破坏原内容
    /// </summary>
    [Fact]
    public void TestTryWrite_ArrayStartIndex_InsufficientSpace() {
        byte[] buffer = new byte[8];
        Array.Fill( buffer, (byte)0xCC );

        Assert.False( BufferConvert.TryWriteBool( true, buffer, 8 ) );
        Assert.False( BufferConvert.TryWriteByte( 1, buffer, 8 ) );
        Assert.False( BufferConvert.TryWriteSByte( 1, buffer, 8 ) );
        Assert.False( BufferConvert.TryWriteChar( 'A', buffer, 7 ) );
        Assert.False( BufferConvert.TryWriteInt16( 1, buffer, 7 ) );
        Assert.False( BufferConvert.TryWriteUInt16( 1, buffer, 7 ) );
        Assert.False( BufferConvert.TryWriteInt32( 1, buffer, 5 ) );
        Assert.False( BufferConvert.TryWriteUInt32( 1, buffer, 5 ) );
        Assert.False( BufferConvert.TryWriteInt64( 1, buffer, 1 ) );
        Assert.False( BufferConvert.TryWriteUInt64( 1, buffer, 1 ) );
        Assert.False( BufferConvert.TryWriteSingle( 1, buffer, 5 ) );
        Assert.False( BufferConvert.TryWriteDouble( 1, buffer, 1 ) );
        Assert.False( BufferConvert.TryWriteDecimal( 1m, buffer, 0 ) );
        Assert.False( BufferConvert.TryWriteDateTime( DateTime.Now, buffer, 1 ) );
        Assert.False( BufferConvert.TryWriteTimeSpan( TimeSpan.FromSeconds( 1 ), buffer, 1 ) );
        Assert.False( BufferConvert.TryWriteGuid( Guid.NewGuid(), buffer, 1 ) );
        Assert.False( BufferConvert.TryWriteByteArray( new byte[9], buffer, 0 ) );

        // 失败后原内容不被破坏
        Assert.All( buffer, b => Assert.Equal( 0xCC, b ) );
    }

    #endregion
}
