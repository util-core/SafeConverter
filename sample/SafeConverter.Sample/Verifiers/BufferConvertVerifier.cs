namespace SafeConverter.Sample.Verifiers;

/// <summary>
/// BufferConvert 示例:二进制读写、端序、字符串与十六进制
/// </summary>
public static class BufferConvertVerifier {

    #region 字段

    /// <summary>
    /// 可复用缓冲区
    /// </summary>
    private static readonly byte[] _buffer = new byte[64];

    #endregion

    #region Verify

    /// <summary>
    /// 演示 BufferConvert 的全部公开入口
    /// </summary>
    public static void Verify() {
        VerifyBool();
        VerifyByte();
        VerifySByte();
        VerifyChar();
        VerifyInt16();
        VerifyUInt16();
        VerifyInt32();
        VerifyUInt32();
        VerifyInt64();
        VerifyUInt64();
        VerifySingle();
        VerifyDouble();
        VerifyDecimal();
        VerifyDateTime();
        VerifyTimeSpan();
        VerifyGuid();
        VerifyString();
        VerifyHex();
        VerifyByteArray();
        VerifyGenericWrite();
    }

    #endregion

    #region Bool

    /// <summary>
    /// 演示布尔读写
    /// </summary>
    private static void VerifyBool() {
        byte[] bytes = BufferConvert.ToBytes( true );
        Require( bytes.Length == 1 && bytes[0] == 1, "ToBytes(bool)" );
        Require( BufferConvert.ReadBool( bytes.AsSpan() ), "ReadBool(span)" );
        Require( BufferConvert.ReadBool( bytes, 0 ), "ReadBool(array)" );
        Require( BufferConvert.ReadBoolOrNull( bytes.AsSpan() ) == true, "ReadBoolOrNull(span)" );
        Require( BufferConvert.ReadBoolOrNull( Array.Empty<byte>() ) == null, "ReadBoolOrNull(span) 长度不足" );
        Require( BufferConvert.ReadBoolOrNull( bytes, 0 ) == true, "ReadBoolOrNull(array)" );
        Require( BufferConvert.ReadBoolOrNull( new byte[1], 1 ) == null, "ReadBoolOrNull(array) 越界" );
        Require( BufferConvert.TryWriteBool( false, _buffer, 2 ) && BufferConvert.ReadBool( _buffer, 2 ) == false, "TryWriteBool(array)" );
        Require( BufferConvert.TryWriteBool( true, _buffer.AsSpan() ) && BufferConvert.ReadBool( _buffer.AsSpan() ), "TryWriteBool(span)" );
    }

    #endregion

    #region Byte

    /// <summary>
    /// 演示 8 位无符号整数读写
    /// </summary>
    private static void VerifyByte() {
        byte[] bytes = BufferConvert.ToBytes( (byte)200 );
        Require( bytes.Length == 1 && bytes[0] == 200, "ToBytes(byte)" );
        Require( BufferConvert.ReadByte( bytes.AsSpan() ) == 200, "ReadByte(span)" );
        Require( BufferConvert.ReadByte( bytes, 0 ) == 200, "ReadByte(array)" );
        Require( BufferConvert.ReadByteOrNull( bytes.AsSpan() ) == 200, "ReadByteOrNull(span)" );
        Require( BufferConvert.ReadByteOrNull( Array.Empty<byte>() ) == null, "ReadByteOrNull(span) 长度不足" );
        Require( BufferConvert.ReadByteOrNull( bytes, 0 ) == 200, "ReadByteOrNull(array)" );
        Require( BufferConvert.ReadByteOrNull( bytes, 1 ) == null, "ReadByteOrNull(array) 越界" );
        Require( BufferConvert.TryWriteByte( 42, _buffer, 2 ) && BufferConvert.ReadByte( _buffer, 2 ) == 42, "TryWriteByte(array)" );
        Require( BufferConvert.TryWriteByte( 43, _buffer.AsSpan() ) && BufferConvert.ReadByte( _buffer.AsSpan() ) == 43, "TryWriteByte(span)" );
    }

    #endregion

    #region SByte

    /// <summary>
    /// 演示 8 位有符号整数读写
    /// </summary>
    private static void VerifySByte() {
        byte[] bytes = BufferConvert.ToBytes( (sbyte)-42 );
        Require( bytes.Length == 1 && bytes[0] == 0xD6, "ToBytes(sbyte)" );
        Require( BufferConvert.ReadSByte( bytes.AsSpan() ) == -42, "ReadSByte(span)" );
        Require( BufferConvert.ReadSByte( bytes, 0 ) == -42, "ReadSByte(array)" );
        Require( BufferConvert.ReadSByteOrNull( bytes.AsSpan() ) == -42, "ReadSByteOrNull(span)" );
        Require( BufferConvert.ReadSByteOrNull( Array.Empty<byte>() ) == null, "ReadSByteOrNull(span) 长度不足" );
        Require( BufferConvert.ReadSByteOrNull( bytes, 0 ) == -42, "ReadSByteOrNull(array)" );
        Require( BufferConvert.ReadSByteOrNull( bytes, 1 ) == null, "ReadSByteOrNull(array) 越界" );
        Require( BufferConvert.TryWriteSByte( -7, _buffer, 2 ) && BufferConvert.ReadSByte( _buffer, 2 ) == -7, "TryWriteSByte(array)" );
        Require( BufferConvert.TryWriteSByte( -8, _buffer.AsSpan() ) && BufferConvert.ReadSByte( _buffer.AsSpan() ) == -8, "TryWriteSByte(span)" );
    }

    #endregion

    #region Char

    /// <summary>
    /// 演示字符读写与端序切换
    /// </summary>
    private static void VerifyChar() {
        byte[] little = BufferConvert.ToBytes( '中' );
        byte[] big = BufferConvert.ToBytes( '中', false );
        Require( BufferConvert.ReadChar( little.AsSpan() ) == '中', "ReadChar(span)" );
        Require( BufferConvert.ReadChar( big, false ) == '中', "ReadChar(array) 大端" );
        Require( BufferConvert.ReadChar( Pad( little ), 2 ) == '中', "ReadChar(array,index)" );
        Require( BufferConvert.ReadCharOrNull( little.AsSpan() ) == '中', "ReadCharOrNull(span)" );
        Require( BufferConvert.ReadCharOrNull( new byte[1] ) == null, "ReadCharOrNull(span) 长度不足" );
        Require( BufferConvert.ReadCharOrNull( big, false ) == '中', "ReadCharOrNull(array) 大端" );
        Require( BufferConvert.ReadCharOrNull( Pad( big ), 2, false ) == '中', "ReadCharOrNull(array,index) 大端" );
        Require( BufferConvert.TryWriteChar( 'A', _buffer, 2 ) && BufferConvert.ReadChar( _buffer, 2 ) == 'A', "TryWriteChar(array)" );
        Require( BufferConvert.TryWriteChar( 'B', _buffer.AsSpan(), false ) && BufferConvert.ReadChar( _buffer.AsSpan(), false ) == 'B', "TryWriteChar(span) 大端" );
    }

    #endregion

    #region Int16

    /// <summary>
    /// 演示 16 位有符号整数读写
    /// </summary>
    private static void VerifyInt16() {
        byte[] little = BufferConvert.ToBytes( (short)-1234 );
        byte[] big = BufferConvert.ToBytes( (short)-1234, false );
        Require( BufferConvert.ReadInt16( little.AsSpan() ) == -1234, "ReadInt16(span)" );
        Require( BufferConvert.ReadInt16( big, false ) == -1234, "ReadInt16(array) 大端" );
        Require( BufferConvert.ReadInt16( Pad( little ), 2 ) == -1234, "ReadInt16(array,index)" );
        Require( BufferConvert.ReadInt16OrNull( little.AsSpan() ) == -1234, "ReadInt16OrNull(span)" );
        Require( BufferConvert.ReadInt16OrNull( new byte[1] ) == null, "ReadInt16OrNull(span) 长度不足" );
        Require( BufferConvert.ReadInt16OrNull( big, false ) == -1234, "ReadInt16OrNull(array) 大端" );
        Require( BufferConvert.ReadInt16OrNull( Pad( big ), 2, false ) == -1234, "ReadInt16OrNull(array,index) 大端" );
        Require( BufferConvert.TryWriteInt16( -1234, _buffer, 2 ) && BufferConvert.ReadInt16( _buffer, 2 ) == -1234, "TryWriteInt16(array)" );
        Require( BufferConvert.TryWriteInt16( 1234, _buffer.AsSpan(), false ) && BufferConvert.ReadInt16( _buffer.AsSpan(), false ) == 1234, "TryWriteInt16(span) 大端" );
    }

    #endregion

    #region UInt16

    /// <summary>
    /// 演示 16 位无符号整数读写
    /// </summary>
    private static void VerifyUInt16() {
        byte[] little = BufferConvert.ToBytes( (ushort)60000 );
        byte[] big = BufferConvert.ToBytes( (ushort)60000, false );
        Require( BufferConvert.ReadUInt16( little.AsSpan() ) == 60000, "ReadUInt16(span)" );
        Require( BufferConvert.ReadUInt16( big, false ) == 60000, "ReadUInt16(array) 大端" );
        Require( BufferConvert.ReadUInt16( Pad( little ), 2 ) == 60000, "ReadUInt16(array,index)" );
        Require( BufferConvert.ReadUInt16OrNull( little.AsSpan() ) == 60000, "ReadUInt16OrNull(span)" );
        Require( BufferConvert.ReadUInt16OrNull( new byte[1] ) == null, "ReadUInt16OrNull(span) 长度不足" );
        Require( BufferConvert.ReadUInt16OrNull( big, false ) == 60000, "ReadUInt16OrNull(array) 大端" );
        Require( BufferConvert.ReadUInt16OrNull( Pad( big ), 2, false ) == 60000, "ReadUInt16OrNull(array,index) 大端" );
        Require( BufferConvert.TryWriteUInt16( 60000, _buffer, 2 ) && BufferConvert.ReadUInt16( _buffer, 2 ) == 60000, "TryWriteUInt16(array)" );
        Require( BufferConvert.TryWriteUInt16( 60001, _buffer.AsSpan(), false ) && BufferConvert.ReadUInt16( _buffer.AsSpan(), false ) == 60001, "TryWriteUInt16(span) 大端" );
    }

    #endregion

    #region Int32

    /// <summary>
    /// 演示 32 位有符号整数读写
    /// </summary>
    private static void VerifyInt32() {
        byte[] little = BufferConvert.ToBytes( 123 );
        byte[] big = BufferConvert.ToBytes( 123, false );
        Require( little.AsSpan().SequenceEqual( new byte[] { 0x7B, 0x00, 0x00, 0x00 } ), "ToBytes(int) 小端" );
        Require( big.AsSpan().SequenceEqual( new byte[] { 0x00, 0x00, 0x00, 0x7B } ), "ToBytes(int) 大端" );
        Require( BufferConvert.ReadInt32( little.AsSpan() ) == 123, "ReadInt32(span)" );
        Require( BufferConvert.ReadInt32( big, false ) == 123, "ReadInt32(array) 大端" );
        Require( BufferConvert.ReadInt32( Pad( little ), 2 ) == 123, "ReadInt32(array,index)" );
        Require( BufferConvert.ReadInt32OrNull( little.AsSpan() ) == 123, "ReadInt32OrNull(span)" );
        Require( BufferConvert.ReadInt32OrNull( new byte[3] ) == null, "ReadInt32OrNull(span) 长度不足" );
        Require( BufferConvert.ReadInt32OrNull( big, false ) == 123, "ReadInt32OrNull(array) 大端" );
        Require( BufferConvert.ReadInt32OrNull( Pad( big ), 2, false ) == 123, "ReadInt32OrNull(array,index) 大端" );
        Require( BufferConvert.TryWriteInt32( 123, _buffer, 2 ) && BufferConvert.ReadInt32( _buffer, 2 ) == 123, "TryWriteInt32(array)" );
        Require( BufferConvert.TryWriteInt32( 456, _buffer.AsSpan(), false ) && BufferConvert.ReadInt32( _buffer.AsSpan(), false ) == 456, "TryWriteInt32(span) 大端" );
    }

    #endregion

    #region UInt32

    /// <summary>
    /// 演示 32 位无符号整数读写
    /// </summary>
    private static void VerifyUInt32() {
        byte[] little = BufferConvert.ToBytes( 4000000000U );
        byte[] big = BufferConvert.ToBytes( 4000000000U, false );
        Require( BufferConvert.ReadUInt32( little.AsSpan() ) == 4000000000U, "ReadUInt32(span)" );
        Require( BufferConvert.ReadUInt32( big, false ) == 4000000000U, "ReadUInt32(array) 大端" );
        Require( BufferConvert.ReadUInt32( Pad( little ), 2 ) == 4000000000U, "ReadUInt32(array,index)" );
        Require( BufferConvert.ReadUInt32OrNull( little.AsSpan() ) == 4000000000U, "ReadUInt32OrNull(span)" );
        Require( BufferConvert.ReadUInt32OrNull( new byte[3] ) == null, "ReadUInt32OrNull(span) 长度不足" );
        Require( BufferConvert.ReadUInt32OrNull( big, false ) == 4000000000U, "ReadUInt32OrNull(array) 大端" );
        Require( BufferConvert.ReadUInt32OrNull( Pad( big ), 2, false ) == 4000000000U, "ReadUInt32OrNull(array,index) 大端" );
        Require( BufferConvert.TryWriteUInt32( 4000000000U, _buffer, 2 ) && BufferConvert.ReadUInt32( _buffer, 2 ) == 4000000000U, "TryWriteUInt32(array)" );
        Require( BufferConvert.TryWriteUInt32( 4000000001U, _buffer.AsSpan(), false ) && BufferConvert.ReadUInt32( _buffer.AsSpan(), false ) == 4000000001U, "TryWriteUInt32(span) 大端" );
    }

    #endregion

    #region Int64

    /// <summary>
    /// 演示 64 位有符号整数读写
    /// </summary>
    private static void VerifyInt64() {
        byte[] little = BufferConvert.ToBytes( 1L << 40 );
        byte[] big = BufferConvert.ToBytes( 1L << 40, false );
        Require( BufferConvert.ReadInt64( little.AsSpan() ) == 1L << 40, "ReadInt64(span)" );
        Require( BufferConvert.ReadInt64( big, false ) == 1L << 40, "ReadInt64(array) 大端" );
        Require( BufferConvert.ReadInt64( Pad( little ), 2 ) == 1L << 40, "ReadInt64(array,index)" );
        Require( BufferConvert.ReadInt64OrNull( little.AsSpan() ) == 1L << 40, "ReadInt64OrNull(span)" );
        Require( BufferConvert.ReadInt64OrNull( new byte[7] ) == null, "ReadInt64OrNull(span) 长度不足" );
        Require( BufferConvert.ReadInt64OrNull( big, false ) == 1L << 40, "ReadInt64OrNull(array) 大端" );
        Require( BufferConvert.ReadInt64OrNull( Pad( big ), 2, false ) == 1L << 40, "ReadInt64OrNull(array,index) 大端" );
        Require( BufferConvert.TryWriteInt64( -1L, _buffer, 2 ) && BufferConvert.ReadInt64( _buffer, 2 ) == -1L, "TryWriteInt64(array)" );
        Require( BufferConvert.TryWriteInt64( 1L << 40, _buffer.AsSpan(), false ) && BufferConvert.ReadInt64( _buffer.AsSpan(), false ) == 1L << 40, "TryWriteInt64(span) 大端" );
    }

    #endregion

    #region UInt64

    /// <summary>
    /// 演示 64 位无符号整数读写
    /// </summary>
    private static void VerifyUInt64() {
        byte[] little = BufferConvert.ToBytes( 1UL << 60 );
        byte[] big = BufferConvert.ToBytes( 1UL << 60, false );
        Require( BufferConvert.ReadUInt64( little.AsSpan() ) == 1UL << 60, "ReadUInt64(span)" );
        Require( BufferConvert.ReadUInt64( big, false ) == 1UL << 60, "ReadUInt64(array) 大端" );
        Require( BufferConvert.ReadUInt64( Pad( little ), 2 ) == 1UL << 60, "ReadUInt64(array,index)" );
        Require( BufferConvert.ReadUInt64OrNull( little.AsSpan() ) == 1UL << 60, "ReadUInt64OrNull(span)" );
        Require( BufferConvert.ReadUInt64OrNull( new byte[7] ) == null, "ReadUInt64OrNull(span) 长度不足" );
        Require( BufferConvert.ReadUInt64OrNull( big, false ) == 1UL << 60, "ReadUInt64OrNull(array) 大端" );
        Require( BufferConvert.ReadUInt64OrNull( Pad( big ), 2, false ) == 1UL << 60, "ReadUInt64OrNull(array,index) 大端" );
        Require( BufferConvert.TryWriteUInt64( ulong.MaxValue, _buffer, 2 ) && BufferConvert.ReadUInt64( _buffer, 2 ) == ulong.MaxValue, "TryWriteUInt64(array)" );
        Require( BufferConvert.TryWriteUInt64( 1UL << 60, _buffer.AsSpan(), false ) && BufferConvert.ReadUInt64( _buffer.AsSpan(), false ) == 1UL << 60, "TryWriteUInt64(span) 大端" );
    }

    #endregion

    #region Single

    /// <summary>
    /// 演示单精度浮点数读写
    /// </summary>
    private static void VerifySingle() {
        byte[] little = BufferConvert.ToBytes( 1.5f );
        byte[] big = BufferConvert.ToBytes( 1.5f, false );
        Require( BufferConvert.ReadSingle( little.AsSpan() ) == 1.5f, "ReadSingle(span)" );
        Require( BufferConvert.ReadSingle( big, false ) == 1.5f, "ReadSingle(array) 大端" );
        Require( BufferConvert.ReadSingle( Pad( little ), 2 ) == 1.5f, "ReadSingle(array,index)" );
        Require( BufferConvert.ReadSingleOrNull( little.AsSpan() ) == 1.5f, "ReadSingleOrNull(span)" );
        Require( BufferConvert.ReadSingleOrNull( new byte[3] ) == null, "ReadSingleOrNull(span) 长度不足" );
        Require( BufferConvert.ReadSingleOrNull( big, false ) == 1.5f, "ReadSingleOrNull(array) 大端" );
        Require( BufferConvert.ReadSingleOrNull( Pad( big ), 2, false ) == 1.5f, "ReadSingleOrNull(array,index) 大端" );
        Require( BufferConvert.TryWriteSingle( 1.5f, _buffer, 2 ) && BufferConvert.ReadSingle( _buffer, 2 ) == 1.5f, "TryWriteSingle(array)" );
        Require( BufferConvert.TryWriteSingle( 2.5f, _buffer.AsSpan(), false ) && BufferConvert.ReadSingle( _buffer.AsSpan(), false ) == 2.5f, "TryWriteSingle(span) 大端" );
    }

    #endregion

    #region Double

    /// <summary>
    /// 演示双精度浮点数读写
    /// </summary>
    private static void VerifyDouble() {
        byte[] little = BufferConvert.ToBytes( 1.5 );
        byte[] big = BufferConvert.ToBytes( 1.5, false );
        Require( BufferConvert.ReadDouble( little.AsSpan() ) == 1.5, "ReadDouble(span)" );
        Require( BufferConvert.ReadDouble( big, false ) == 1.5, "ReadDouble(array) 大端" );
        Require( BufferConvert.ReadDouble( Pad( little ), 2 ) == 1.5, "ReadDouble(array,index)" );
        Require( BufferConvert.ReadDoubleOrNull( little.AsSpan() ) == 1.5, "ReadDoubleOrNull(span)" );
        Require( BufferConvert.ReadDoubleOrNull( new byte[7] ) == null, "ReadDoubleOrNull(span) 长度不足" );
        Require( BufferConvert.ReadDoubleOrNull( big, false ) == 1.5, "ReadDoubleOrNull(array) 大端" );
        Require( BufferConvert.ReadDoubleOrNull( Pad( big ), 2, false ) == 1.5, "ReadDoubleOrNull(array,index) 大端" );
        Require( BufferConvert.TryWriteDouble( 1.5, _buffer, 2 ) && BufferConvert.ReadDouble( _buffer, 2 ) == 1.5, "TryWriteDouble(array)" );
        Require( BufferConvert.TryWriteDouble( 2.5, _buffer.AsSpan(), false ) && BufferConvert.ReadDouble( _buffer.AsSpan(), false ) == 2.5, "TryWriteDouble(span) 大端" );
    }

    #endregion

    #region Decimal

    /// <summary>
    /// 演示 128 位 decimal 读写与非法 scale 校验
    /// </summary>
    private static void VerifyDecimal() {
        byte[] little = BufferConvert.ToBytes( 1.2350m );
        byte[] big = BufferConvert.ToBytes( 1.2350m, false );
        Require( BufferConvert.ReadDecimal( little.AsSpan() ) == 1.2350m, "ReadDecimal(span)" );
        Require( BufferConvert.ReadDecimal( big, false ) == 1.2350m, "ReadDecimal(array) 大端" );
        Require( BufferConvert.ReadDecimal( Pad( little ), 2 ) == 1.2350m, "ReadDecimal(array,index)" );
        Require( BufferConvert.ReadDecimalOrNull( little.AsSpan() ) == 1.2350m, "ReadDecimalOrNull(span)" );
        Require( BufferConvert.ReadDecimalOrNull( new byte[15] ) == null, "ReadDecimalOrNull(span) 长度不足" );
        Require( BufferConvert.ReadDecimalOrNull( big, false ) == 1.2350m, "ReadDecimalOrNull(array) 大端" );
        Require( BufferConvert.ReadDecimalOrNull( Pad( big ), 2, false ) == 1.2350m, "ReadDecimalOrNull(array,index) 大端" );
        byte[] invalidScale = new byte[16];
        invalidScale[14] = 29;
        Require( BufferConvert.ReadDecimalOrNull( invalidScale ) == null, "ReadDecimalOrNull 非法 scale" );
        Require( BufferConvert.TryWriteDecimal( 1.2350m, _buffer, 2 ) && BufferConvert.ReadDecimal( _buffer, 2 ) == 1.2350m, "TryWriteDecimal(array)" );
        Require( BufferConvert.TryWriteDecimal( 2.5m, _buffer.AsSpan(), false ) && BufferConvert.ReadDecimal( _buffer.AsSpan(), false ) == 2.5m, "TryWriteDecimal(span) 大端" );
    }

    #endregion

    #region DateTime

    /// <summary>
    /// 演示 DateTime 读写与非法 ticks 校验
    /// </summary>
    private static void VerifyDateTime() {
        DateTime value = new DateTime( 2023, 1, 15, 12, 0, 0, DateTimeKind.Utc );
        DateTime expected = value.ToLocalTime();
        byte[] little = BufferConvert.ToBytes( value );
        byte[] big = BufferConvert.ToBytes( value, false );
        Require( BufferConvert.ReadDateTime( little.AsSpan() ) == expected, "ReadDateTime(span)" );
        Require( BufferConvert.ReadDateTime( big, false ) == expected, "ReadDateTime(array) 大端" );
        Require( BufferConvert.ReadDateTime( Pad( little ), 2 ) == expected, "ReadDateTime(array,index)" );
        Require( BufferConvert.ReadDateTimeOrNull( little.AsSpan() ) == expected, "ReadDateTimeOrNull(span)" );
        Require( BufferConvert.ReadDateTimeOrNull( new byte[7] ) == null, "ReadDateTimeOrNull(span) 长度不足" );
        Require( BufferConvert.ReadDateTimeOrNull( big, false ) == expected, "ReadDateTimeOrNull(array) 大端" );
        Require( BufferConvert.ReadDateTimeOrNull( Pad( big ), 2, false ) == expected, "ReadDateTimeOrNull(array,index) 大端" );
        Require( BufferConvert.ReadDateTimeOrNull( new byte[8] ) == new DateTime( 0 ), "ReadDateTimeOrNull 最小 ticks" );
        Require( BufferConvert.TryWriteDateTime( value, _buffer, 2 ) && BufferConvert.ReadDateTime( _buffer, 2 ) == expected, "TryWriteDateTime(array)" );
        Require( BufferConvert.TryWriteDateTime( value, _buffer.AsSpan(), false ) && BufferConvert.ReadDateTime( _buffer.AsSpan(), false ) == expected, "TryWriteDateTime(span) 大端" );
        Require( BufferConvert.ReadDateTime( little.AsSpan() ).Kind == DateTimeKind.Local, "ReadDateTime Kind" );
    }

    #endregion

    #region TimeSpan

    /// <summary>
    /// 演示 TimeSpan 读写
    /// </summary>
    private static void VerifyTimeSpan() {
        TimeSpan value = TimeSpan.FromMinutes( 90 );
        byte[] little = BufferConvert.ToBytes( value );
        byte[] big = BufferConvert.ToBytes( value, false );
        Require( BufferConvert.ReadTimeSpan( little.AsSpan() ) == value, "ReadTimeSpan(span)" );
        Require( BufferConvert.ReadTimeSpan( big, false ) == value, "ReadTimeSpan(array) 大端" );
        Require( BufferConvert.ReadTimeSpan( Pad( little ), 2 ) == value, "ReadTimeSpan(array,index)" );
        Require( BufferConvert.ReadTimeSpanOrNull( little.AsSpan() ) == value, "ReadTimeSpanOrNull(span)" );
        Require( BufferConvert.ReadTimeSpanOrNull( new byte[7] ) == null, "ReadTimeSpanOrNull(span) 长度不足" );
        Require( BufferConvert.ReadTimeSpanOrNull( big, false ) == value, "ReadTimeSpanOrNull(array) 大端" );
        Require( BufferConvert.ReadTimeSpanOrNull( Pad( big ), 2, false ) == value, "ReadTimeSpanOrNull(array,index) 大端" );
        Require( BufferConvert.TryWriteTimeSpan( value, _buffer, 2 ) && BufferConvert.ReadTimeSpan( _buffer, 2 ) == value, "TryWriteTimeSpan(array)" );
        Require( BufferConvert.TryWriteTimeSpan( value, _buffer.AsSpan(), false ) && BufferConvert.ReadTimeSpan( _buffer.AsSpan(), false ) == value, "TryWriteTimeSpan(span) 大端" );
    }

    #endregion

    #region Guid

    /// <summary>
    /// 演示 Guid 读写与端序
    /// </summary>
    private static void VerifyGuid() {
        Guid value = Guid.Parse( "0f8fad5b-d9cb-469f-a165-70867728950e" );
        byte[] little = BufferConvert.ToBytes( value );
        byte[] big = BufferConvert.ToBytes( value, false );
        Require( BufferConvert.ReadGuid( little.AsSpan() ) == value, "ReadGuid(span)" );
        Require( BufferConvert.ReadGuid( big, false ) == value, "ReadGuid(array) 大端" );
        Require( BufferConvert.ReadGuid( Pad( little ), 2 ) == value, "ReadGuid(array,index)" );
        Require( BufferConvert.ReadGuidOrNull( little.AsSpan() ) == value, "ReadGuidOrNull(span)" );
        Require( BufferConvert.ReadGuidOrNull( new byte[15] ) == null, "ReadGuidOrNull(span) 长度不足" );
        Require( BufferConvert.ReadGuidOrNull( big, 0, false ) == value, "ReadGuidOrNull(array) 大端" );
        Require( BufferConvert.ReadGuidOrNull( Pad( little ), 2 ) == value, "ReadGuidOrNull(array,index)" );
        Require( BufferConvert.TryWriteGuid( value, _buffer, 2 ) && BufferConvert.ReadGuid( _buffer, 2 ) == value, "TryWriteGuid(array)" );
        Require( BufferConvert.TryWriteGuid( value, _buffer.AsSpan(), false ) && BufferConvert.ReadGuid( _buffer.AsSpan(), false ) == value, "TryWriteGuid(span) 大端" );
    }

    #endregion

    #region String

    /// <summary>
    /// 演示字符串读写与编码
    /// </summary>
    private static void VerifyString() {
        byte[] utf8 = BufferConvert.ToBytes( "hello" );
        Require( utf8.AsSpan().SequenceEqual( "hello"u8 ), "ToBytes(string)" );
        Require( BufferConvert.ToBytes( "hello", Encoding.Unicode ).Length == 10, "ToBytes(string,encoding)" );
        Require( BufferConvert.ToBytes( string.Empty ).Length == 0, "ToBytes(空串)" );
        Require( BufferConvert.ReadString( "hello"u8 ) == "hello", "ReadString(span)" );
        Require( BufferConvert.ReadString( utf8 ) == "hello", "ReadString(array)" );
        Require( BufferConvert.ReadString( utf8, 0 ) == "hello", "ReadString(array,index)" );
        Require( BufferConvert.ReadString( utf8, 0, 5 ) == "hello", "ReadString(array,index,count)" );
        Require( BufferConvert.ReadString( Encoding.Unicode.GetBytes( "hello" ), Encoding.Unicode ) == "hello", "ReadString 指定编码" );
        Require( BufferConvert.ReadString( Array.Empty<byte>() ) == string.Empty, "ReadString 空输入" );
        Require( BufferConvert.ReadString( (byte[])null ) == string.Empty, "ReadString null" );
        Require( BufferConvert.ReadString( utf8, 2, 99 ) == string.Empty, "ReadString 越界" );

        Array.Clear( _buffer );
        Require( BufferConvert.TryWriteString( "abc", _buffer ) && BufferConvert.ReadString( _buffer, 0, 3 ) == "abc", "TryWriteString(array)" );
        Require( BufferConvert.TryWriteString( "abc", _buffer, 4 ) && BufferConvert.ReadString( _buffer, 4, 3 ) == "abc", "TryWriteString(array,index)" );
        Require( BufferConvert.TryWriteString( "abc", _buffer, 8, 3 ) && BufferConvert.ReadString( _buffer, 8, 3 ) == "abc", "TryWriteString(array,index,count)" );
        Require( BufferConvert.TryWriteString( "abc", _buffer.AsSpan(), Encoding.UTF8 ) && BufferConvert.ReadString( _buffer.AsSpan( 0, 3 ) ) == "abc", "TryWriteString(span)" );
        Require( BufferConvert.TryWriteString( string.Empty, _buffer ), "TryWriteString 空文本" );
        Require( BufferConvert.TryWriteString( "abc", new byte[2] ) == false, "TryWriteString 缓冲区不足" );
    }

    #endregion

    #region 十六进制

    /// <summary>
    /// 演示十六进制与自动识别入口
    /// </summary>
    private static void VerifyHex() {
        Require( BufferConvert.ToBytesFromHex( "DE-AD" ).AsSpan().SequenceEqual( new byte[] { 0xDE, 0xAD } ), "ToBytesFromHex 分隔符" );
        Require( BufferConvert.ToBytesFromHex( "0x0A0B" ).AsSpan().SequenceEqual( new byte[] { 0x0A, 0x0B } ), "ToBytesFromHex 0x 前缀" );
        Require( BufferConvert.ToBytesFromHex( "XYZ" ).Length == 0, "ToBytesFromHex 非法输入" );
        Require( BufferConvert.TryToBytesFromHex( "DE-AD", out byte[] hex ) && hex.Length == 2, "TryToBytesFromHex" );
        Require( BufferConvert.TryToBytesFromHex( "XYZ", out byte[] invalid ) == false && invalid.Length == 0, "TryToBytesFromHex 非法输入" );
        Require( BufferConvert.TryToBytesFromHex( string.Empty, out byte[] empty ) && empty.Length == 0, "TryToBytesFromHex 空输入" );
        Require( BufferConvert.ToBytesAuto( "hello" ).AsSpan().SequenceEqual( "hello"u8 ), "ToBytesAuto 文本" );
        Require( BufferConvert.ToBytesAuto( "0x0A0B", Encoding.UTF8 ).AsSpan().SequenceEqual( new byte[] { 0x0A, 0x0B } ), "ToBytesAuto 十六进制" );
        Require( BufferConvert.ToBytesAuto( string.Empty, Encoding.UTF8 ).Length == 0, "ToBytesAuto 空输入" );
    }

    #endregion

    #region ByteArray

    /// <summary>
    /// 演示字节数组写入
    /// </summary>
    private static void VerifyByteArray() {
        byte[] input = { 1, 2, 3 };
        Require( BufferConvert.TryWriteByteArray( input, _buffer.AsSpan() ) && BufferConvert.ReadByte( _buffer, 0 ) == 1, "TryWriteByteArray(span)" );
        Require( BufferConvert.TryWriteByteArray( input, _buffer, 4 ) && BufferConvert.ReadByte( _buffer, 4 ) == 1, "TryWriteByteArray(array)" );
        Require( BufferConvert.TryWriteByteArray( null, _buffer.AsSpan() ) == false, "TryWriteByteArray null" );
        Require( BufferConvert.TryWriteByteArray( input, new byte[2] ) == false, "TryWriteByteArray 缓冲区不足" );
    }

    #endregion

    #region 泛型写入

    /// <summary>
    /// 演示 TryWrite 泛型入口对值、可空、字符串与字节数组的分派
    /// </summary>
    private static void VerifyGenericWrite() {
        Span<byte> span = stackalloc byte[64];
        Require( BufferConvert.TryWrite( 123, span ) && BufferConvert.ReadInt32( span ) == 123, "TryWrite<T>(span)" );
        Require( BufferConvert.TryWrite( 123, _buffer, 2, false ) && BufferConvert.ReadInt32( _buffer, 2, false ) == 123, "TryWrite<T>(array) 大端" );
        Require( BufferConvert.TryWrite( "abc", span ) && BufferConvert.ReadString( span.Slice( 0, 3 ) ) == "abc", "TryWrite<string>" );
        Require( BufferConvert.TryWrite( new byte[] { 1, 2, 3 }, span ) && BufferConvert.ReadByte( span ) == 1, "TryWrite<byte[]>" );
        int? nullable = 42;
        Require( BufferConvert.TryWrite( nullable, span ) && BufferConvert.ReadInt32( span ) == 42, "TryWrite<int?>" );
        Require( BufferConvert.TryWrite<string>( null, span ) == false, "TryWrite<T> null" );
        Require( BufferConvert.TryWrite( 1.5, new byte[4] ) == false, "TryWrite 缓冲区不足" );
    }

    #endregion

    #region 辅助

    /// <summary>
    /// 在数据前填充两个字节,用于验证带起始位置的读取重载
    /// </summary>
    private static byte[] Pad( byte[] value ) {
        byte[] padded = new byte[value.Length + 2];
        value.CopyTo( padded, 2 );
        return padded;
    }

    #endregion
}
