namespace SafeConverter.Sample.Verifiers;

/// <summary>
/// BufferConvert 全重载调用验证
/// </summary>
public static class BufferConvertVerifier {

    #region 字段

    /// <summary>
    /// 二进制缓冲区
    /// </summary>
    private static readonly byte[] _bytes = new byte[64];

    #endregion

    #region Verify

    /// <summary>
    /// 调用 BufferConvert 的全部公开重载
    /// </summary>
    public static void Verify() {
        Span<byte> writable = stackalloc byte[64];
        BufferConvert.ReadBool( _bytes );
        BufferConvert.ReadBool( _bytes, 0 );
        BufferConvert.ReadBoolOrNull( _bytes );
        BufferConvert.ReadBoolOrNull( _bytes, 0 );
        BufferConvert.ReadChar( _bytes, true );
        BufferConvert.ReadChar( _bytes, true );
        BufferConvert.ReadChar( _bytes, 0, true );
        BufferConvert.ReadCharOrNull( _bytes, true );
        BufferConvert.ReadCharOrNull( _bytes, true );
        BufferConvert.ReadCharOrNull( _bytes, 0, true );
        BufferConvert.ReadByte( _bytes );
        BufferConvert.ReadByte( _bytes, 0 );
        BufferConvert.ReadByteOrNull( _bytes );
        BufferConvert.ReadByteOrNull( _bytes, 0 );
        BufferConvert.ReadSByte( _bytes );
        BufferConvert.ReadSByte( _bytes, 0 );
        BufferConvert.ReadSByteOrNull( _bytes );
        BufferConvert.ReadSByteOrNull( _bytes, 0 );
        BufferConvert.ReadInt16( _bytes, true );
        BufferConvert.ReadInt16( _bytes, true );
        BufferConvert.ReadInt16( _bytes, 0, true );
        BufferConvert.ReadInt16OrNull( _bytes, true );
        BufferConvert.ReadInt16OrNull( _bytes, true );
        BufferConvert.ReadInt16OrNull( _bytes, 0, true );
        BufferConvert.ReadUInt16( _bytes, true );
        BufferConvert.ReadUInt16( _bytes, true );
        BufferConvert.ReadUInt16( _bytes, 0, true );
        BufferConvert.ReadUInt16OrNull( _bytes, true );
        BufferConvert.ReadUInt16OrNull( _bytes, true );
        BufferConvert.ReadUInt16OrNull( _bytes, 0, true );
        BufferConvert.ReadInt32( _bytes, true );
        BufferConvert.ReadInt32( _bytes, true );
        BufferConvert.ReadInt32( _bytes, 0, true );
        BufferConvert.ReadInt32OrNull( _bytes, true );
        BufferConvert.ReadInt32OrNull( _bytes, true );
        BufferConvert.ReadInt32OrNull( _bytes, 0, true );
        BufferConvert.ReadUInt32( _bytes, true );
        BufferConvert.ReadUInt32( _bytes, true );
        BufferConvert.ReadUInt32( _bytes, 0, true );
        BufferConvert.ReadUInt32OrNull( _bytes, true );
        BufferConvert.ReadUInt32OrNull( _bytes, true );
        BufferConvert.ReadUInt32OrNull( _bytes, 0, true );
        BufferConvert.ReadInt64( _bytes, true );
        BufferConvert.ReadInt64( _bytes, true );
        BufferConvert.ReadInt64( _bytes, 0, true );
        BufferConvert.ReadInt64OrNull( _bytes, true );
        BufferConvert.ReadInt64OrNull( _bytes, true );
        BufferConvert.ReadInt64OrNull( _bytes, 0, true );
        BufferConvert.ReadUInt64( _bytes, true );
        BufferConvert.ReadUInt64( _bytes, true );
        BufferConvert.ReadUInt64( _bytes, 0, true );
        BufferConvert.ReadUInt64OrNull( _bytes, true );
        BufferConvert.ReadUInt64OrNull( _bytes, true );
        BufferConvert.ReadUInt64OrNull( _bytes, 0, true );
        BufferConvert.ReadSingle( _bytes, true );
        BufferConvert.ReadSingle( _bytes, true );
        BufferConvert.ReadSingle( _bytes, 0, true );
        BufferConvert.ReadSingleOrNull( _bytes, true );
        BufferConvert.ReadSingleOrNull( _bytes, true );
        BufferConvert.ReadSingleOrNull( _bytes, 0, true );
        BufferConvert.ReadDouble( _bytes, true );
        BufferConvert.ReadDouble( _bytes, true );
        BufferConvert.ReadDouble( _bytes, 0, true );
        BufferConvert.ReadDoubleOrNull( _bytes, true );
        BufferConvert.ReadDoubleOrNull( _bytes, true );
        BufferConvert.ReadDoubleOrNull( _bytes, 0, true );
        BufferConvert.ReadDecimal( _bytes, true );
        BufferConvert.ReadDecimal( _bytes, true );
        BufferConvert.ReadDecimal( _bytes, 0, true );
        BufferConvert.ReadDecimalOrNull( _bytes, true );
        BufferConvert.ReadDecimalOrNull( _bytes, true );
        BufferConvert.ReadDecimalOrNull( _bytes, 0, true );
        BufferConvert.ReadString( _bytes, Encoding.UTF8 );
        BufferConvert.ReadString( _bytes, Encoding.UTF8 );
        BufferConvert.ReadString( _bytes, 0, Encoding.UTF8 );
        BufferConvert.ReadString( _bytes, 0, 0, Encoding.UTF8 );
        BufferConvert.ReadDateTime( _bytes, true );
        BufferConvert.ReadDateTime( _bytes, true );
        BufferConvert.ReadDateTime( _bytes, 0, true );
        BufferConvert.ReadDateTimeOrNull( _bytes, true );
        BufferConvert.ReadDateTimeOrNull( _bytes, true );
        BufferConvert.ReadDateTimeOrNull( _bytes, 0, true );
        BufferConvert.ReadTimeSpan( _bytes, true );
        BufferConvert.ReadTimeSpan( _bytes, true );
        BufferConvert.ReadTimeSpan( _bytes, 0, true );
        BufferConvert.ReadTimeSpanOrNull( _bytes, true );
        BufferConvert.ReadTimeSpanOrNull( _bytes, true );
        BufferConvert.ReadTimeSpanOrNull( _bytes, 0, true );
        BufferConvert.ReadGuid( _bytes, true );
        BufferConvert.ReadGuid( _bytes, true );
        BufferConvert.ReadGuid( _bytes, 0, true );
        BufferConvert.ReadGuidOrNull( _bytes, true );
        BufferConvert.ReadGuidOrNull( _bytes, 0, true );
        BufferConvert.ToBytes( true );
        BufferConvert.ToBytes( 'A', true );
        BufferConvert.ToBytes( (byte)42 );
        BufferConvert.ToBytes( (sbyte)42 );
        BufferConvert.ToBytes( (short)42, true );
        BufferConvert.ToBytes( (ushort)42, true );
        BufferConvert.ToBytes( 42, true );
        BufferConvert.ToBytes( 42U, true );
        BufferConvert.ToBytes( 42L, true );
        BufferConvert.ToBytes( 42UL, true );
        BufferConvert.ToBytes( 42.5f, true );
        BufferConvert.ToBytes( 42.5, true );
        BufferConvert.ToBytes( 42.5m, true );
        BufferConvert.ToBytes( "42" );
        BufferConvert.ToBytes( "42", Encoding.UTF8 );
        BufferConvert.ToBytesFromHex( "42" );
        BufferConvert.TryToBytesFromHex( "42", out _ );
        BufferConvert.ToBytesAuto( "42" );
        BufferConvert.ToBytesAuto( "42", Encoding.UTF8 );
        BufferConvert.ToBytes( new DateTime( 2023, 1, 1 ), true );
        BufferConvert.ToBytes( TimeSpan.FromMinutes( 1 ), true );
        BufferConvert.ToBytes( Guid.Empty, true );
        BufferConvert.TryWriteBool( true, _bytes, 0 );
        BufferConvert.TryWriteBool( true, writable );
        BufferConvert.TryWriteChar( 'A', _bytes, 0, true );
        BufferConvert.TryWriteChar( 'A', writable, true );
        BufferConvert.TryWriteByte( (byte)42, _bytes, 0 );
        BufferConvert.TryWriteByte( (byte)42, writable );
        BufferConvert.TryWriteSByte( (sbyte)42, _bytes, 0 );
        BufferConvert.TryWriteSByte( (sbyte)42, writable );
        BufferConvert.TryWriteInt16( (short)42, _bytes, 0, true );
        BufferConvert.TryWriteInt16( (short)42, writable, true );
        BufferConvert.TryWriteUInt16( (ushort)42, _bytes, 0, true );
        BufferConvert.TryWriteUInt16( (ushort)42, writable, true );
        BufferConvert.TryWriteInt32( 42, _bytes, 0, true );
        BufferConvert.TryWriteInt32( 42, writable, true );
        BufferConvert.TryWriteUInt32( 42U, _bytes, 0, true );
        BufferConvert.TryWriteUInt32( 42U, writable, true );
        BufferConvert.TryWriteInt64( 42L, _bytes, 0, true );
        BufferConvert.TryWriteInt64( 42L, writable, true );
        BufferConvert.TryWriteUInt64( 42UL, _bytes, 0, true );
        BufferConvert.TryWriteUInt64( 42UL, writable, true );
        BufferConvert.TryWriteSingle( 42.5f, _bytes, 0, true );
        BufferConvert.TryWriteSingle( 42.5f, writable, true );
        BufferConvert.TryWriteDouble( 42.5, _bytes, 0, true );
        BufferConvert.TryWriteDouble( 42.5, writable, true );
        BufferConvert.TryWriteDecimal( 42.5m, _bytes, 0, true );
        BufferConvert.TryWriteDecimal( 42.5m, writable, true );
        BufferConvert.TryWriteString( "42", _bytes, Encoding.UTF8 );
        BufferConvert.TryWriteString( "42", _bytes, 0, Encoding.UTF8 );
        BufferConvert.TryWriteString( "42", _bytes, 0, 0, Encoding.UTF8 );
        BufferConvert.TryWriteString( "42", writable, Encoding.UTF8 );
        BufferConvert.TryWriteDateTime( new DateTime( 2023, 1, 1 ), _bytes, 0, true );
        BufferConvert.TryWriteDateTime( new DateTime( 2023, 1, 1 ), writable, true );
        BufferConvert.TryWriteTimeSpan( TimeSpan.FromMinutes( 1 ), _bytes, 0, true );
        BufferConvert.TryWriteTimeSpan( TimeSpan.FromMinutes( 1 ), writable, true );
        BufferConvert.TryWriteGuid( Guid.Empty, _bytes, 0, true );
        BufferConvert.TryWriteGuid( Guid.Empty, writable, true );
        BufferConvert.TryWriteByteArray( _bytes, writable );
        BufferConvert.TryWriteByteArray( _bytes, _bytes, 0 );
        BufferConvert.TryWrite<int>( 42, writable, true );
        BufferConvert.TryWrite<int>( 42, _bytes, 0, true );
    }

    #endregion
}
