namespace SafeConverter;

/// <summary>
/// 字节流操作
/// </summary>
public static class BufferConvert {

    #region ReadBool

    /// <summary>
    /// 从字节缓冲区读取布尔值
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    public static bool ReadBool( ReadOnlySpan<byte> buffer ) {
        return ReadBoolOrNull( buffer ) ?? false;
    }

    /// <summary>
    /// 从字节缓冲区读取布尔值
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="startIndex">起始位置</param>
    public static bool ReadBool( byte[] buffer, int startIndex = 0 ) {
        return ReadBoolOrNull( buffer, startIndex ) ?? false;
    }

    #endregion

    #region ReadBoolOrNull

    /// <summary>
    /// 从字节缓冲区读取布尔值
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    public static bool? ReadBoolOrNull( ReadOnlySpan<byte> buffer ) {
        if ( buffer.Length < 1 )
            return null;
        return buffer[0] != 0;
    }

    /// <summary>
    /// 从字节缓冲区读取布尔值
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="startIndex">起始位置</param>
    public static bool? ReadBoolOrNull( byte[] buffer, int startIndex = 0 ) {
        if ( HasRange( buffer, startIndex, 1 ) == false )
            return null;
        return buffer[startIndex] != 0;
    }

    /// <summary>
    /// 校验字节数组从指定位置起是否有足够长度
    /// </summary>
    private static bool HasRange( byte[] buffer, int startIndex, int size ) {
        return buffer != null && startIndex >= 0 && buffer.Length - startIndex >= size;
    }

    #endregion

    #region ReadChar

    /// <summary>
    /// 从字节缓冲区读取字符
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static char ReadChar( ReadOnlySpan<byte> buffer, bool isLittleEndian = true ) {
        return ReadCharOrNull( buffer, isLittleEndian ) ?? '\0';
    }
    /// <summary>
    /// 从字节缓冲区读取字符
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static char ReadChar( byte[] buffer, bool isLittleEndian = true ) {
        return ReadCharOrNull( buffer, isLittleEndian ) ?? '\0';
    }

    /// <summary>
    /// 从字节数组指定位置读取字符
    /// </summary>
    /// <param name="buffer">字节数组</param>
    /// <param name="startIndex">起始位置</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static char ReadChar( byte[] buffer, int startIndex, bool isLittleEndian = true ) {
        return ReadCharOrNull( buffer, startIndex, isLittleEndian ) ?? '\0';
    }

    #endregion

    #region ReadCharOrNull

    /// <summary>
    /// 从字节缓冲区读取可空字符
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static char? ReadCharOrNull( ReadOnlySpan<byte> buffer, bool isLittleEndian = true ) {
        if ( buffer.Length < 2 )
            return null;
        ushort value = isLittleEndian ? BinaryPrimitives.ReadUInt16LittleEndian( buffer ) : BinaryPrimitives.ReadUInt16BigEndian( buffer );
        return (char)value;
    }
    /// <summary>
    /// 从字节缓冲区读取可空字符
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static char? ReadCharOrNull( byte[] buffer, bool isLittleEndian = true ) {
        if ( buffer == null || buffer.Length < 2 )
            return null;
        return ReadCharOrNull( buffer.AsSpan( 0, 2 ), isLittleEndian );
    }

    /// <summary>
    /// 从字节数组指定位置读取可空字符
    /// </summary>
    /// <param name="buffer">字节数组</param>
    /// <param name="startIndex">起始位置</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static char? ReadCharOrNull( byte[] buffer, int startIndex, bool isLittleEndian = true ) {
        if ( HasRange( buffer, startIndex, 2 ) == false )
            return null;
        return ReadCharOrNull( buffer.AsSpan( startIndex, 2 ), isLittleEndian );
    }

    #endregion

    #region ReadByte

    /// <summary>
    /// 从字节缓冲区读取8位无符号整数
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    public static byte ReadByte( ReadOnlySpan<byte> buffer ) {
        return ReadByteOrNull( buffer ) ?? 0;
    }

    /// <summary>
    /// 从字节缓冲区读取8位无符号整数
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="startIndex">起始位置</param>
    public static byte ReadByte( byte[] buffer, int startIndex = 0 ) {
        return ReadByteOrNull( buffer, startIndex ) ?? 0;
    }

    #endregion

    #region ReadByteOrNull

    /// <summary>
    /// 从字节缓冲区读取8位无符号整数
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    public static byte? ReadByteOrNull( ReadOnlySpan<byte> buffer ) {
        if ( buffer.Length < 1 )
            return null;
        return buffer[0];
    }

    /// <summary>
    /// 从字节缓冲区读取8位无符号整数
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="startIndex">起始位置</param>
    public static byte? ReadByteOrNull( byte[] buffer, int startIndex = 0 ) {
        if ( HasRange( buffer, startIndex, 1 ) == false )
            return null;
        return buffer[startIndex];
    }

    #endregion

    #region ReadSByte

    /// <summary>
    /// 从字节缓冲区读取8位有符号整数
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    public static sbyte ReadSByte( ReadOnlySpan<byte> buffer ) {
        return ReadSByteOrNull( buffer ) ?? 0;
    }

    /// <summary>
    /// 从字节缓冲区读取8位有符号整数
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="startIndex">起始位置</param>
    public static sbyte ReadSByte( byte[] buffer, int startIndex = 0 ) {
        return ReadSByteOrNull( buffer, startIndex ) ?? 0;
    }

    #endregion

    #region ReadSByteOrNull

    /// <summary>
    /// 从字节缓冲区读取8位有符号整数
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    public static sbyte? ReadSByteOrNull( ReadOnlySpan<byte> buffer ) {
        if ( buffer.Length < 1 )
            return null;
        return (sbyte)buffer[0];
    }

    /// <summary>
    /// 从字节缓冲区读取8位有符号整数
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="startIndex">起始位置</param>
    public static sbyte? ReadSByteOrNull( byte[] buffer, int startIndex = 0 ) {
        if ( HasRange( buffer, startIndex, 1 ) == false )
            return null;
        return (sbyte)buffer[startIndex];
    }

    #endregion

    #region ReadInt16

    /// <summary>
    /// 从字节缓冲区读取16位有符号整数
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static short ReadInt16( ReadOnlySpan<byte> buffer, bool isLittleEndian = true ) {
        return ReadInt16OrNull( buffer, isLittleEndian ) ?? 0;
    }

    /// <summary>
    /// 从字节缓冲区读取16位有符号整数
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static short ReadInt16( byte[] buffer, bool isLittleEndian = true ) {
        return ReadInt16OrNull( buffer, isLittleEndian ) ?? 0;
    }

    /// <summary>
    /// 从字节数组指定位置读取16位有符号整数
    /// </summary>
    /// <param name="buffer">字节数组</param>
    /// <param name="startIndex">起始位置</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static short ReadInt16( byte[] buffer, int startIndex, bool isLittleEndian = true ) {
        return ReadInt16OrNull( buffer, startIndex, isLittleEndian ) ?? 0;
    }

    #endregion

    #region ReadInt16OrNull

    /// <summary>
    /// 从字节缓冲区读取16位有符号整数
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static short? ReadInt16OrNull( ReadOnlySpan<byte> buffer, bool isLittleEndian = true ) {
        if ( buffer.Length < 2 )
            return null;
        return isLittleEndian ? BinaryPrimitives.ReadInt16LittleEndian( buffer ) : BinaryPrimitives.ReadInt16BigEndian( buffer );
    }

    /// <summary>
    /// 从字节缓冲区读取16位有符号整数
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static short? ReadInt16OrNull( byte[] buffer, bool isLittleEndian = true ) {
        if ( buffer == null || buffer.Length < 2 )
            return null;
        return ReadInt16OrNull( buffer.AsSpan( 0, 2 ), isLittleEndian );
    }

    /// <summary>
    /// 从字节数组指定位置读取16位有符号整数
    /// </summary>
    /// <param name="buffer">字节数组</param>
    /// <param name="startIndex">起始位置</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static short? ReadInt16OrNull( byte[] buffer, int startIndex, bool isLittleEndian = true ) {
        if ( HasRange( buffer, startIndex, 2 ) == false )
            return null;
        return ReadInt16OrNull( buffer.AsSpan( startIndex, 2 ), isLittleEndian );
    }

    #endregion

    #region ReadUInt16

    /// <summary>
    /// 从字节缓冲区读取16位无符号整数
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static ushort ReadUInt16( ReadOnlySpan<byte> buffer, bool isLittleEndian = true ) {
        return ReadUInt16OrNull( buffer, isLittleEndian ) ?? 0;
    }

    /// <summary>
    /// 从字节缓冲区读取16位无符号整数
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static ushort ReadUInt16( byte[] buffer, bool isLittleEndian = true ) {
        return ReadUInt16OrNull( buffer, isLittleEndian ) ?? 0;
    }

    /// <summary>
    /// 从字节数组指定位置读取16位无符号整数
    /// </summary>
    /// <param name="buffer">字节数组</param>
    /// <param name="startIndex">起始位置</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static ushort ReadUInt16( byte[] buffer, int startIndex, bool isLittleEndian = true ) {
        return ReadUInt16OrNull( buffer, startIndex, isLittleEndian ) ?? 0;
    }

    #endregion

    #region ReadUInt16OrNull

    /// <summary>
    /// 从字节缓冲区读取16位无符号整数
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static ushort? ReadUInt16OrNull( ReadOnlySpan<byte> buffer, bool isLittleEndian = true ) {
        if ( buffer.Length < 2 )
            return null;
        return isLittleEndian ? BinaryPrimitives.ReadUInt16LittleEndian( buffer ) : BinaryPrimitives.ReadUInt16BigEndian( buffer );
    }

    /// <summary>
    /// 从字节缓冲区读取16位无符号整数
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static ushort? ReadUInt16OrNull( byte[] buffer, bool isLittleEndian = true ) {
        if ( buffer == null || buffer.Length < 2 )
            return null;
        return ReadUInt16OrNull( buffer.AsSpan( 0, 2 ), isLittleEndian );
    }

    /// <summary>
    /// 从字节数组指定位置读取16位无符号整数
    /// </summary>
    /// <param name="buffer">字节数组</param>
    /// <param name="startIndex">起始位置</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static ushort? ReadUInt16OrNull( byte[] buffer, int startIndex, bool isLittleEndian = true ) {
        if ( HasRange( buffer, startIndex, 2 ) == false )
            return null;
        return ReadUInt16OrNull( buffer.AsSpan( startIndex, 2 ), isLittleEndian );
    }

    #endregion

    #region ReadInt32    

    /// <summary>
    /// 从字节缓冲区读取32位有符号整数
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static int ReadInt32( ReadOnlySpan<byte> buffer, bool isLittleEndian = true ) {
        return ReadInt32OrNull( buffer, isLittleEndian ) ?? 0;
    }

    /// <summary>
    /// 从字节缓冲区读取32位有符号整数
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static int ReadInt32( byte[] buffer, bool isLittleEndian = true ) {
        return ReadInt32OrNull( buffer, isLittleEndian ) ?? 0;
    }

    /// <summary>
    /// 从字节数组指定位置读取32位有符号整数
    /// </summary>
    /// <param name="buffer">字节数组</param>
    /// <param name="startIndex">起始位置</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static int ReadInt32( byte[] buffer, int startIndex, bool isLittleEndian = true ) {
        return ReadInt32OrNull( buffer, startIndex, isLittleEndian ) ?? 0;
    }

    #endregion

    #region ReadInt32OrNull

    /// <summary>
    /// 从字节缓冲区读取32位有符号整数
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static int? ReadInt32OrNull( ReadOnlySpan<byte> buffer, bool isLittleEndian = true ) {
        if ( buffer.Length < 4 )
            return null;
        return isLittleEndian ? BinaryPrimitives.ReadInt32LittleEndian( buffer ) : BinaryPrimitives.ReadInt32BigEndian( buffer );
    }

    /// <summary>
    /// 从字节缓冲区读取32位有符号整数
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static int? ReadInt32OrNull( byte[] buffer, bool isLittleEndian = true ) {
        if ( buffer == null || buffer.Length < 4 )
            return null;
        return ReadInt32OrNull( buffer.AsSpan( 0, 4 ), isLittleEndian );
    }

    /// <summary>
    /// 从字节数组指定位置读取32位有符号整数
    /// </summary>
    /// <param name="buffer">字节数组</param>
    /// <param name="startIndex">起始位置</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static int? ReadInt32OrNull( byte[] buffer, int startIndex, bool isLittleEndian = true ) {
        if ( HasRange( buffer, startIndex, 4 ) == false )
            return null;
        return ReadInt32OrNull( buffer.AsSpan( startIndex, 4 ), isLittleEndian );
    }

    #endregion

    #region ReadUInt32    

    /// <summary>
    /// 从字节缓冲区读取32位无符号整数
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static uint ReadUInt32( ReadOnlySpan<byte> buffer, bool isLittleEndian = true ) {
        return ReadUInt32OrNull( buffer, isLittleEndian ) ?? 0;
    }

    /// <summary>
    /// 从字节缓冲区读取32位无符号整数
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static uint ReadUInt32( byte[] buffer, bool isLittleEndian = true ) {
        return ReadUInt32OrNull( buffer, isLittleEndian ) ?? 0;
    }

    /// <summary>
    /// 从字节数组指定位置读取32位无符号整数
    /// </summary>
    /// <param name="buffer">字节数组</param>
    /// <param name="startIndex">起始位置</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static uint ReadUInt32( byte[] buffer, int startIndex, bool isLittleEndian = true ) {
        return ReadUInt32OrNull( buffer, startIndex, isLittleEndian ) ?? 0;
    }

    #endregion

    #region ReadUInt32OrNull

    /// <summary>
    /// 从字节缓冲区读取32位无符号整数
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static uint? ReadUInt32OrNull( ReadOnlySpan<byte> buffer, bool isLittleEndian = true ) {
        if ( buffer.Length < 4 )
            return null;
        return isLittleEndian ? BinaryPrimitives.ReadUInt32LittleEndian( buffer ) : BinaryPrimitives.ReadUInt32BigEndian( buffer );
    }

    /// <summary>
    /// 从字节缓冲区读取32位无符号整数
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static uint? ReadUInt32OrNull( byte[] buffer, bool isLittleEndian = true ) {
        if ( buffer == null || buffer.Length < 4 )
            return null;
        return ReadUInt32OrNull( buffer.AsSpan( 0, 4 ), isLittleEndian );
    }

    /// <summary>
    /// 从字节数组指定位置读取32位无符号整数
    /// </summary>
    /// <param name="buffer">字节数组</param>
    /// <param name="startIndex">起始位置</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static uint? ReadUInt32OrNull( byte[] buffer, int startIndex, bool isLittleEndian = true ) {
        if ( HasRange( buffer, startIndex, 4 ) == false )
            return null;
        return ReadUInt32OrNull( buffer.AsSpan( startIndex, 4 ), isLittleEndian );
    }

    #endregion

    #region ReadInt64    

    /// <summary>
    /// 从字节缓冲区读取64位有符号整数
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static long ReadInt64( ReadOnlySpan<byte> buffer, bool isLittleEndian = true ) {
        return ReadInt64OrNull( buffer, isLittleEndian ) ?? 0;
    }

    /// <summary>
    /// 从字节缓冲区读取64位有符号整数
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static long ReadInt64( byte[] buffer, bool isLittleEndian = true ) {
        return ReadInt64OrNull( buffer, isLittleEndian ) ?? 0;
    }

    /// <summary>
    /// 从字节数组指定位置读取64位有符号整数
    /// </summary>
    /// <param name="buffer">字节数组</param>
    /// <param name="startIndex">起始位置</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static long ReadInt64( byte[] buffer, int startIndex, bool isLittleEndian = true ) {
        return ReadInt64OrNull( buffer, startIndex, isLittleEndian ) ?? 0;
    }

    #endregion

    #region ReadInt64OrNull

    /// <summary>
    /// 从字节缓冲区读取64位有符号整数
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static long? ReadInt64OrNull( ReadOnlySpan<byte> buffer, bool isLittleEndian = true ) {
        if ( buffer.Length < 8 )
            return null;
        return isLittleEndian ? BinaryPrimitives.ReadInt64LittleEndian( buffer ) : BinaryPrimitives.ReadInt64BigEndian( buffer );
    }

    /// <summary>
    /// 从字节缓冲区读取64位有符号整数
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static long? ReadInt64OrNull( byte[] buffer, bool isLittleEndian = true ) {
        if ( buffer == null || buffer.Length < 8 )
            return null;
        return ReadInt64OrNull( buffer.AsSpan( 0, 8 ), isLittleEndian );
    }

    /// <summary>
    /// 从字节数组指定位置读取64位有符号整数
    /// </summary>
    /// <param name="buffer">字节数组</param>
    /// <param name="startIndex">起始位置</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static long? ReadInt64OrNull( byte[] buffer, int startIndex, bool isLittleEndian = true ) {
        if ( HasRange( buffer, startIndex, 8 ) == false )
            return null;
        return ReadInt64OrNull( buffer.AsSpan( startIndex, 8 ), isLittleEndian );
    }

    #endregion

    #region ReadUInt64    

    /// <summary>
    /// 从字节缓冲区读取64位无符号整数
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static ulong ReadUInt64( ReadOnlySpan<byte> buffer, bool isLittleEndian = true ) {
        return ReadUInt64OrNull( buffer, isLittleEndian ) ?? 0;
    }

    /// <summary>
    /// 从字节缓冲区读取64位无符号整数
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static ulong ReadUInt64( byte[] buffer, bool isLittleEndian = true ) {
        return ReadUInt64OrNull( buffer, isLittleEndian ) ?? 0;
    }

    /// <summary>
    /// 从字节数组指定位置读取64位无符号整数
    /// </summary>
    /// <param name="buffer">字节数组</param>
    /// <param name="startIndex">起始位置</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static ulong ReadUInt64( byte[] buffer, int startIndex, bool isLittleEndian = true ) {
        return ReadUInt64OrNull( buffer, startIndex, isLittleEndian ) ?? 0;
    }

    #endregion

    #region ReadUInt64OrNull

    /// <summary>
    /// 从字节缓冲区读取64位无符号整数
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static ulong? ReadUInt64OrNull( ReadOnlySpan<byte> buffer, bool isLittleEndian = true ) {
        if ( buffer.Length < 8 )
            return null;
        return isLittleEndian ? BinaryPrimitives.ReadUInt64LittleEndian( buffer ) : BinaryPrimitives.ReadUInt64BigEndian( buffer );
    }

    /// <summary>
    /// 从字节缓冲区读取64位无符号整数
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static ulong? ReadUInt64OrNull( byte[] buffer, bool isLittleEndian = true ) {
        if ( buffer == null || buffer.Length < 8 )
            return null;
        return ReadUInt64OrNull( buffer.AsSpan( 0, 8 ), isLittleEndian );
    }

    /// <summary>
    /// 从字节数组指定位置读取64位无符号整数
    /// </summary>
    /// <param name="buffer">字节数组</param>
    /// <param name="startIndex">起始位置</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static ulong? ReadUInt64OrNull( byte[] buffer, int startIndex, bool isLittleEndian = true ) {
        if ( HasRange( buffer, startIndex, 8 ) == false )
            return null;
        return ReadUInt64OrNull( buffer.AsSpan( startIndex, 8 ), isLittleEndian );
    }

    #endregion

    #region ReadSingle    

    /// <summary>
    /// 从字节缓冲区读取32位浮点数
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static float ReadSingle( ReadOnlySpan<byte> buffer, bool isLittleEndian = true ) {
        return ReadSingleOrNull( buffer, isLittleEndian ) ?? 0f;
    }

    /// <summary>
    /// 从字节缓冲区读取32位浮点数
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static float ReadSingle( byte[] buffer, bool isLittleEndian = true ) {
        return ReadSingleOrNull( buffer, isLittleEndian ) ?? 0f;
    }

    /// <summary>
    /// 从字节数组指定位置读取32位浮点数
    /// </summary>
    /// <param name="buffer">字节数组</param>
    /// <param name="startIndex">起始位置</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static float ReadSingle( byte[] buffer, int startIndex, bool isLittleEndian = true ) {
        return ReadSingleOrNull( buffer, startIndex, isLittleEndian ) ?? 0f;
    }

    #endregion

    #region ReadSingleOrNull

    /// <summary>
    /// 从字节缓冲区读取32位浮点数
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static float? ReadSingleOrNull( ReadOnlySpan<byte> buffer, bool isLittleEndian = true ) {
        if ( buffer.Length < 4 )
            return null;
        return isLittleEndian ? BinaryPrimitives.ReadSingleLittleEndian( buffer ) : BinaryPrimitives.ReadSingleBigEndian( buffer );
    }

    /// <summary>
    /// 从字节缓冲区读取32位浮点数
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static float? ReadSingleOrNull( byte[] buffer, bool isLittleEndian = true ) {
        if ( buffer == null || buffer.Length < 4 )
            return null;
        return ReadSingleOrNull( buffer.AsSpan( 0, 4 ), isLittleEndian );
    }

    /// <summary>
    /// 从字节数组指定位置读取32位浮点数
    /// </summary>
    /// <param name="buffer">字节数组</param>
    /// <param name="startIndex">起始位置</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static float? ReadSingleOrNull( byte[] buffer, int startIndex, bool isLittleEndian = true ) {
        if ( HasRange( buffer, startIndex, 4 ) == false )
            return null;
        return ReadSingleOrNull( buffer.AsSpan( startIndex, 4 ), isLittleEndian );
    }

    #endregion

    #region ReadDouble    

    /// <summary>
    /// 从字节缓冲区读取64位浮点数
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static double ReadDouble( ReadOnlySpan<byte> buffer, bool isLittleEndian = true ) {
        return ReadDoubleOrNull( buffer, isLittleEndian ) ?? 0;
    }

    /// <summary>
    /// 从字节缓冲区读取64位浮点数
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static double ReadDouble( byte[] buffer, bool isLittleEndian = true ) {
        return ReadDoubleOrNull( buffer, isLittleEndian ) ?? 0;
    }

    /// <summary>
    /// 从字节数组指定位置读取64位浮点数
    /// </summary>
    /// <param name="buffer">字节数组</param>
    /// <param name="startIndex">起始位置</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static double ReadDouble( byte[] buffer, int startIndex, bool isLittleEndian = true ) {
        return ReadDoubleOrNull( buffer, startIndex, isLittleEndian ) ?? 0;
    }

    #endregion

    #region ReadDoubleOrNull

    /// <summary>
    /// 从字节缓冲区读取64位浮点数
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static double? ReadDoubleOrNull( ReadOnlySpan<byte> buffer, bool isLittleEndian = true ) {
        if ( buffer.Length < 8 )
            return null;
        return isLittleEndian ? BinaryPrimitives.ReadDoubleLittleEndian( buffer ) : BinaryPrimitives.ReadDoubleBigEndian( buffer );
    }

    /// <summary>
    /// 从字节缓冲区读取64位浮点数
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static double? ReadDoubleOrNull( byte[] buffer, bool isLittleEndian = true ) {
        if ( buffer == null || buffer.Length < 8 )
            return null;
        return ReadDoubleOrNull( buffer.AsSpan( 0, 8 ), isLittleEndian );
    }

    /// <summary>
    /// 从字节数组指定位置读取64位浮点数
    /// </summary>
    /// <param name="buffer">字节数组</param>
    /// <param name="startIndex">起始位置</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static double? ReadDoubleOrNull( byte[] buffer, int startIndex, bool isLittleEndian = true ) {
        if ( HasRange( buffer, startIndex, 8 ) == false )
            return null;
        return ReadDoubleOrNull( buffer.AsSpan( startIndex, 8 ), isLittleEndian );
    }

    #endregion

    #region ReadDecimal

    /// <summary>
    /// 从字节缓冲区读取128位高精度十进制浮点数
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static decimal ReadDecimal( ReadOnlySpan<byte> buffer, bool isLittleEndian = true ) {
        return ReadDecimalOrNull( buffer, isLittleEndian ) ?? 0m;
    }

    /// <summary>
    /// 从字节缓冲区读取128位高精度十进制浮点数
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static decimal ReadDecimal( byte[] buffer, bool isLittleEndian = true ) {
        return ReadDecimalOrNull( buffer, isLittleEndian ) ?? 0m;
    }

    /// <summary>
    /// 从字节数组指定位置读取128位高精度十进制浮点数
    /// </summary>
    /// <param name="buffer">字节数组</param>
    /// <param name="startIndex">起始位置</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static decimal ReadDecimal( byte[] buffer, int startIndex, bool isLittleEndian = true ) {
        return ReadDecimalOrNull( buffer, startIndex, isLittleEndian ) ?? 0m;
    }

    #endregion

    #region ReadDecimalOrNull

    /// <summary>
    /// 从字节缓冲区读取128位高精度十进制浮点数
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static decimal? ReadDecimalOrNull( ReadOnlySpan<byte> buffer, bool isLittleEndian = true ) {
        if ( buffer.Length < 16 )
            return null;
        Span<byte> data = stackalloc byte[16];
        buffer.Slice( 0, 16 ).CopyTo( data );
        if ( isLittleEndian == false )
            data.Reverse();
        int lo = BinaryPrimitives.ReadInt32LittleEndian( data );
        int mid = BinaryPrimitives.ReadInt32LittleEndian( data.Slice( 4 ) );
        int hi = BinaryPrimitives.ReadInt32LittleEndian( data.Slice( 8 ) );
        int flags = BinaryPrimitives.ReadInt32LittleEndian( data.Slice( 12 ) );
        int scale = ( flags >> 16 ) & 0xFF;
        if ( scale > 28 )
            return null;
        return new decimal( lo, mid, hi, ( flags & unchecked( (int)0x80000000 ) ) != 0, (byte)scale );
    }

    /// <summary>
    /// 从字节缓冲区读取128位高精度十进制浮点数
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static decimal? ReadDecimalOrNull( byte[] buffer, bool isLittleEndian = true ) {
        if ( buffer == null || buffer.Length < 16 )
            return null;
        return ReadDecimalOrNull( buffer.AsSpan( 0, 16 ), isLittleEndian );
    }

    /// <summary>
    /// 从字节数组指定位置读取128位高精度十进制浮点数
    /// </summary>
    /// <param name="buffer">字节数组</param>
    /// <param name="startIndex">起始位置</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static decimal? ReadDecimalOrNull( byte[] buffer, int startIndex, bool isLittleEndian = true ) {
        if ( HasRange( buffer, startIndex, 16 ) == false )
            return null;
        return ReadDecimalOrNull( buffer.AsSpan( startIndex, 16 ), isLittleEndian );
    }

    #endregion

    #region ReadString

    /// <summary>
    /// 从字节缓冲区读取字符串
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="encoding">字符编码,默认值: UTF8</param>
    public static string ReadString( ReadOnlySpan<byte> buffer, Encoding encoding = null ) {
        if ( buffer.Length == 0 )
            return string.Empty;
        encoding ??= Encoding.UTF8;
        return Decode( buffer, encoding );
    }

    /// <summary>
    /// 从字节缓冲区读取字符串
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="encoding">字符编码,默认值: UTF8</param>
    public static string ReadString( byte[] buffer, Encoding encoding = null ) {
        if ( buffer == null || buffer.Length == 0 )
            return string.Empty;
        encoding ??= Encoding.UTF8;
        return Decode( buffer, encoding );
    }

    /// <summary>
    /// 从字节缓冲区读取字符串
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="index">起始位置</param>
    /// <param name="encoding">字符编码,默认值: UTF8</param>
    public static string ReadString( byte[] buffer, int index, Encoding encoding = null ) {
        if ( buffer == null )
            return string.Empty;
        return ReadString( buffer, index, buffer.Length - index, encoding );
    }

    /// <summary>
    /// 从字节缓冲区读取字符串
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="index">起始位置</param>
    /// <param name="count">字节数量</param>
    /// <param name="encoding">字符编码,默认值: UTF8</param>
    public static string ReadString( byte[] buffer, int index, int count, Encoding encoding = null ) {
        if ( buffer == null || count <= 0 )
            return string.Empty;
        if ( index < 0 || count > buffer.Length - index )
            return string.Empty;
        encoding ??= Encoding.UTF8;
        return Decode( buffer, index, count, encoding );
    }

    /// <summary>
    /// 按编码解码字节,解码失败返回空字符串
    /// </summary>
    private static string Decode( ReadOnlySpan<byte> buffer, Encoding encoding ) {
        try {
            return encoding.GetString( buffer );
        }
        catch ( DecoderFallbackException ) {
            return string.Empty;
        }
    }

    /// <summary>
    /// 按编码解码字节片段,解码失败返回空字符串
    /// </summary>
    private static string Decode( byte[] buffer, int index, int count, Encoding encoding ) {
        try {
            return encoding.GetString( buffer, index, count );
        }
        catch ( DecoderFallbackException ) {
            return string.Empty;
        }
    }

    #endregion

    #region ReadDateTime

    /// <summary>
    /// 从字节缓冲区读取日期时间
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static DateTime ReadDateTime( ReadOnlySpan<byte> buffer, bool isLittleEndian = true ) {
        return ReadDateTimeOrNull( buffer, isLittleEndian ) ?? default;
    }

    /// <summary>
    /// 从字节缓冲区读取日期时间
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static DateTime ReadDateTime( byte[] buffer, bool isLittleEndian = true ) {
        return ReadDateTimeOrNull( buffer, isLittleEndian ) ?? default;
    }

    /// <summary>
    /// 从字节数组指定位置读取日期时间
    /// </summary>
    /// <param name="buffer">字节数组</param>
    /// <param name="startIndex">起始位置</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static DateTime ReadDateTime( byte[] buffer, int startIndex, bool isLittleEndian = true ) {
        return ReadDateTimeOrNull( buffer, startIndex, isLittleEndian ) ?? default;
    }
    #endregion

    #region ReadDateTimeOrNull

    /// <summary>
    /// 从字节缓冲区读取归一化日期时间
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static DateTime? ReadDateTimeOrNull( ReadOnlySpan<byte> buffer, bool isLittleEndian = true ) {
        if ( buffer.Length < 8 )
            return null;
        long? ticks = ReadInt64OrNull( buffer, isLittleEndian );
        if ( ticks == null )
            return null;
        long tickValue = ticks.Value;
        if ( tickValue < DateTime.MinValue.Ticks || tickValue > DateTime.MaxValue.Ticks )
            return null;
        return DateTime.SpecifyKind( new DateTime( tickValue ), TimeConvert.IsUseUtc ? DateTimeKind.Utc : DateTimeKind.Local );
    }

    /// <summary>
    /// 从字节缓冲区读取日期时间
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static DateTime? ReadDateTimeOrNull( byte[] buffer, bool isLittleEndian = true ) {
        if ( buffer == null || buffer.Length < 8 )
            return null;
        return ReadDateTimeOrNull( buffer.AsSpan( 0, 8 ), isLittleEndian );
    }

    /// <summary>
    /// 从字节数组指定位置读取日期时间
    /// </summary>
    /// <param name="buffer">字节数组</param>
    /// <param name="startIndex">起始位置</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static DateTime? ReadDateTimeOrNull( byte[] buffer, int startIndex, bool isLittleEndian = true ) {
        if( HasRange( buffer, startIndex, 8 ) == false )
            return null;
        return ReadDateTimeOrNull( buffer.AsSpan( startIndex, 8 ), isLittleEndian );
    }

    #endregion

    #region ReadTimeSpan

    /// <summary>
    /// 从字节缓冲区读取时间跨度
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static TimeSpan ReadTimeSpan( ReadOnlySpan<byte> buffer, bool isLittleEndian = true ) {
        return ReadTimeSpanOrNull( buffer, isLittleEndian ) ?? default;
    }

    /// <summary>
    /// 从字节数组读取时间跨度
    /// </summary>
    /// <param name="buffer">字节数组</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static TimeSpan ReadTimeSpan( byte[] buffer, bool isLittleEndian = true ) {
        return ReadTimeSpanOrNull( buffer, isLittleEndian ) ?? default;
    }

    /// <summary>
    /// 从字节数组指定位置读取时间跨度
    /// </summary>
    /// <param name="buffer">字节数组</param>
    /// <param name="startIndex">起始位置</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static TimeSpan ReadTimeSpan( byte[] buffer, int startIndex, bool isLittleEndian = true ) {
        return ReadTimeSpanOrNull( buffer, startIndex, isLittleEndian ) ?? default;
    }

    /// <summary>
    /// 从字节缓冲区读取可空时间跨度
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static TimeSpan? ReadTimeSpanOrNull( ReadOnlySpan<byte> buffer, bool isLittleEndian = true ) {
        long? ticks = ReadInt64OrNull( buffer, isLittleEndian );
        return ticks.HasValue ? new TimeSpan( ticks.Value ) : null;
    }

    /// <summary>
    /// 从字节数组读取可空时间跨度
    /// </summary>
    /// <param name="buffer">字节数组</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static TimeSpan? ReadTimeSpanOrNull( byte[] buffer, bool isLittleEndian = true ) {
        if( buffer == null || buffer.Length < 8 )
            return null;
        return ReadTimeSpanOrNull( buffer.AsSpan( 0, 8 ), isLittleEndian );
    }

    /// <summary>
    /// 从字节数组指定位置读取可空时间跨度
    /// </summary>
    /// <param name="buffer">字节数组</param>
    /// <param name="startIndex">起始位置</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static TimeSpan? ReadTimeSpanOrNull( byte[] buffer, int startIndex, bool isLittleEndian = true ) {
        if( HasRange( buffer, startIndex, 8 ) == false )
            return null;
        return ReadTimeSpanOrNull( buffer.AsSpan( startIndex, 8 ), isLittleEndian );
    }

    #endregion

    #region ReadGuid

    /// <summary>
    /// 从字节缓冲区读取 Guid
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static Guid ReadGuid( ReadOnlySpan<byte> buffer, bool isLittleEndian = true ) {
        return ReadGuidOrNull( buffer, isLittleEndian ) ?? Guid.Empty;
    }

    /// <summary>
    /// 从字节数组读取 Guid
    /// </summary>
    /// <param name="buffer">字节数组</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static Guid ReadGuid( byte[] buffer, bool isLittleEndian = true ) {
        return ReadGuidOrNull( buffer, isLittleEndian ) ?? Guid.Empty;
    }

    /// <summary>
    /// 从字节数组指定位置读取 Guid
    /// </summary>
    /// <param name="buffer">字节数组</param>
    /// <param name="startIndex">起始位置</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static Guid ReadGuid( byte[] buffer, int startIndex, bool isLittleEndian = true ) {
        return ReadGuidOrNull( buffer, startIndex, isLittleEndian ) ?? Guid.Empty;
    }

    #endregion

    #region ReadGuidOrNull

    /// <summary>
    /// 从字节缓冲区读取可空 Guid
    /// </summary>
    /// <param name="buffer">字节缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static Guid? ReadGuidOrNull( ReadOnlySpan<byte> buffer, bool isLittleEndian = true ) {
        if ( buffer.Length < 16 )
            return null;
        ReadOnlySpan<byte> span = buffer.Slice( 0, 16 );
        if ( isLittleEndian )
            return new Guid( span );
        return new Guid(
            BinaryPrimitives.ReadInt32BigEndian( span ),
            BinaryPrimitives.ReadInt16BigEndian( span.Slice( 4 ) ),
            BinaryPrimitives.ReadInt16BigEndian( span.Slice( 6 ) ),
            span[8], span[9], span[10], span[11],
            span[12], span[13], span[14], span[15]
        );
    }

    /// <summary>
    /// 从字节缓冲区读取可空 Guid
    /// </summary>
    /// <param name="buffer">字节数组</param>
    /// <param name="startIndex">起始位置</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static Guid? ReadGuidOrNull( byte[] buffer, int startIndex = 0, bool isLittleEndian = true ) {
        if ( buffer == null || startIndex < 0 || buffer.Length - startIndex < 16 )
            return null;
        return ReadGuidOrNull( buffer.AsSpan( startIndex, 16 ), isLittleEndian );
    }

    #endregion

    #region ToBytes

    /// <summary>
    /// 将布尔值转换为字节数组
    /// </summary>
    /// <param name="input">输入值</param>
    public static byte[] ToBytes( bool input ) {
        byte[] buffer = new byte[1];
        TryWriteBool( input, buffer );
        return buffer;
    }

    /// <summary>
    /// 将字符转换为字节数组
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static byte[] ToBytes( char input, bool isLittleEndian = true ) {
        byte[] buffer = new byte[2];
        TryWriteChar( input, buffer.AsSpan(), isLittleEndian );
        return buffer;
    }

    /// <summary>
    /// 将8位无符号整数转换为字节数组
    /// </summary>
    /// <param name="input">输入值</param>
    public static byte[] ToBytes( byte input ) {
        byte[] buffer = new byte[1];
        TryWriteByte( input, buffer );
        return buffer;
    }

    /// <summary>
    /// 将8位有符号整数转换为字节数组
    /// </summary>
    /// <param name="input">输入值</param>
    public static byte[] ToBytes( sbyte input ) {
        byte[] buffer = new byte[1];
        TryWriteSByte( input, buffer );
        return buffer;
    }

    /// <summary>
    /// 将16位有符号整数转换为字节数组
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static byte[] ToBytes( short input, bool isLittleEndian = true ) {
        byte[] buffer = new byte[2];
        TryWriteInt16( input, buffer.AsSpan(), isLittleEndian );
        return buffer;
    }

    /// <summary>
    /// 将16位无符号整数转换为字节数组
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static byte[] ToBytes( ushort input, bool isLittleEndian = true ) {
        byte[] buffer = new byte[2];
        TryWriteUInt16( input, buffer.AsSpan(), isLittleEndian );
        return buffer;
    }

    /// <summary>
    /// 将32位有符号整数转换为字节数组
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static byte[] ToBytes( int input, bool isLittleEndian = true ) {
        byte[] buffer = new byte[4];
        TryWriteInt32( input, buffer.AsSpan(), isLittleEndian );
        return buffer;
    }

    /// <summary>
    /// 将32位无符号整数转换为字节数组
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static byte[] ToBytes( uint input, bool isLittleEndian = true ) {
        byte[] buffer = new byte[4];
        TryWriteUInt32( input, buffer.AsSpan(), isLittleEndian );
        return buffer;
    }

    /// <summary>
    /// 将64位有符号整数转换为字节数组
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static byte[] ToBytes( long input, bool isLittleEndian = true ) {
        byte[] buffer = new byte[8];
        TryWriteInt64( input, buffer.AsSpan(), isLittleEndian );
        return buffer;
    }

    /// <summary>
    /// 将64位无符号整数转换为字节数组
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static byte[] ToBytes( ulong input, bool isLittleEndian = true ) {
        byte[] buffer = new byte[8];
        TryWriteUInt64( input, buffer.AsSpan(), isLittleEndian );
        return buffer;
    }

    /// <summary>
    /// 将32位浮点数转换为字节数组
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static byte[] ToBytes( float input, bool isLittleEndian = true ) {
        byte[] buffer = new byte[4];
        TryWriteSingle( input, buffer.AsSpan(), isLittleEndian );
        return buffer;
    }

    /// <summary>
    /// 将64位浮点数转换为字节数组
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static byte[] ToBytes( double input, bool isLittleEndian = true ) {
        byte[] buffer = new byte[8];
        TryWriteDouble( input, buffer.AsSpan(), isLittleEndian );
        return buffer;
    }

    /// <summary>
    /// 将128位高精度十进制浮点数转换为字节数组
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static byte[] ToBytes( decimal input, bool isLittleEndian = true ) {
        byte[] buffer = new byte[16];
        TryWriteDecimal( input, buffer.AsSpan(), isLittleEndian );
        return buffer;
    }

    /// <summary>
    /// 将字符串按 UTF-8 编码为字节数组。本方法始终按文本处理,
    /// 十六进制文本请显式调用 <see cref="ToBytesFromHex(string)"/> 或 <see cref="ToBytesAuto(string)"/>
    /// </summary>
    /// <param name="input">输入值</param>
    public static byte[] ToBytes( string input ) {
        return ToBytes( input, Encoding.UTF8 );
    }

    /// <summary>
    /// 将字符串按指定编码转换为字节数组。本方法始终按文本处理,不会嗅探十六进制
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="encoding">字符编码,默认值: UTF8</param>
    public static byte[] ToBytes( string input, Encoding encoding ) {
        if( string.IsNullOrEmpty( input ) )
            return Array.Empty<byte>();
        encoding ??= Encoding.UTF8;
        try {
            return encoding.GetBytes( input );
        }
        catch( EncoderFallbackException ) {
            return Array.Empty<byte>();
        }
    }

    /// <summary>
    /// 将十六进制字符串转换为字节数组,支持 0x 前缀及 -、:、空格分隔
    /// </summary>
    /// <param name="hex">十六进制文本</param>
    /// <returns>非法或空输入返回空数组</returns>
    public static byte[] ToBytesFromHex( string hex ) {
        TryToBytesFromHex( hex, out byte[] bytes );
        return bytes;
    }

    /// <summary>
    /// 尝试将十六进制字符串转换为字节数组
    /// </summary>
    /// <param name="hex">十六进制文本</param>
    /// <param name="bytes">转换结果,非法输入时为空数组</param>
    /// <returns>合法十六进制或空输入返回 true;非法格式返回 false</returns>
    public static bool TryToBytesFromHex( string hex, out byte[] bytes ) {
        if( string.IsNullOrEmpty( hex ) ) {
            bytes = Array.Empty<byte>();
            return true;
        }
        if( Validation.IsHexString( hex ) == false ) {
            bytes = Array.Empty<byte>();
            return false;
        }
        bytes = HexToBytes( hex );
        return true;
    }

    /// <summary>
    /// 自动识别十六进制文本的旧版兼容入口:命中十六进制格式时按十六进制解码,否则按编码转换为文本
    /// </summary>
    /// <param name="input">输入值</param>
    public static byte[] ToBytesAuto( string input ) {
        return ToBytesAuto( input, Encoding.UTF8 );
    }

    /// <summary>
    /// 自动识别十六进制文本的旧版兼容入口:命中十六进制格式时按十六进制解码,否则按指定编码转换为文本
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="encoding">文本编码,默认值: UTF8</param>
    public static byte[] ToBytesAuto( string input, Encoding encoding ) {
        if( string.IsNullOrEmpty( input ) )
            return Array.Empty<byte>();
        if( Validation.IsHexString( input ) )
            return HexToBytes( input );
        return ToBytes( input, encoding );
    }

    /// <summary>
    /// 十六进制字符串转换为字节数组
    /// </summary>
    /// <remarks>调用方必须先通过 Validation.IsHexString 校验</remarks>
    private static byte[] HexToBytes( string hex ) {
        ReadOnlySpan<char> span = hex.AsSpan();
        if ( Validation.IsHexPrefix( span ) )
            span = span.Slice( 2 );
        int digitCount = 0;
        for ( int i = 0; i < span.Length; i++ ) {
            char c = span[i];
            if ( c == '-' || c == ':' || c == ' ' )
                continue;
            digitCount++;
        }
        byte[] bytes = new byte[digitCount / 2];
        int index = 0;
        int high = -1;
        for ( int i = 0; i < span.Length; i++ ) {
            char c = span[i];
            if ( c == '-' || c == ':' || c == ' ' )
                continue;
            int nibble = GetHexNibble( c );
            if ( high < 0 ) {
                high = nibble;
                continue;
            }
            bytes[index] = (byte)( ( high << 4 ) | nibble );
            index++;
            high = -1;
        }
        return bytes;
    }

    /// <summary>
    /// 十六进制字符转半字节值
    /// </summary>
    private static int GetHexNibble( char c ) {
        uint digit = (uint)( c - '0' );
        if ( digit <= 9 )
            return (int)digit;
        uint upper = (uint)( c - 'A' );
        if ( upper <= 5 )
            return (int)( upper + 10 );
        uint lower = (uint)( c - 'a' );
        if ( lower <= 5 )
            return (int)( lower + 10 );
        return -1;
    }

    /// <summary>
    /// 将日期时间归一化后转换为字节数组
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static byte[] ToBytes( DateTime input, bool isLittleEndian = true ) {
        return ToBytes( TimeConvert.Normalize( input ).Ticks, isLittleEndian );
    }

    /// <summary>
    /// 将时间跨度转换为字节数组
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static byte[] ToBytes( TimeSpan input, bool isLittleEndian = true ) {
        return ToBytes( input.Ticks, isLittleEndian );
    }

    /// <summary>
    /// 将 Guid 转换为字节数组
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static byte[] ToBytes( Guid input, bool isLittleEndian = true ) {
        byte[] buffer = new byte[16];
        TryWriteGuid( input, buffer, 0, isLittleEndian );
        return buffer;
    }

    #endregion

    #region TryWriteBool

    /// <summary>
    /// 将布尔值写入字节缓冲区,成功写入返回true
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="buffer">目标缓冲区</param>
    /// <param name="startIndex">缓冲区起始位置</param>
    public static bool TryWriteBool( bool input, byte[] buffer, int startIndex = 0 ) {
        if ( HasRange( buffer, startIndex, 1 ) == false )
            return false;
        return TryWriteBool( input, buffer.AsSpan( startIndex, 1 ) );
    }

    /// <summary>
    /// 将布尔值写入字节缓冲区,成功写入返回true
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="buffer">目标缓冲区</param>
    public static bool TryWriteBool( bool input, Span<byte> buffer ) {
        if ( buffer.Length < 1 )
            return false;
        buffer[0] = (byte)( input ? 1 : 0 );
        return true;
    }

    #endregion

    #region TryWriteChar

    /// <summary>
    /// 将字符写入字节缓冲区,成功写入返回true
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="buffer">目标缓冲区</param>
    /// <param name="startIndex">缓冲区起始位置</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static bool TryWriteChar( char input, byte[] buffer, int startIndex = 0, bool isLittleEndian = true ) {
        if ( HasRange( buffer, startIndex, 2 ) == false )
            return false;
        return TryWriteChar( input, buffer.AsSpan( startIndex, 2 ), isLittleEndian );
    }

    /// <summary>
    /// 将字符写入字节缓冲区,成功写入返回true
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="buffer">目标缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static bool TryWriteChar( char input, Span<byte> buffer, bool isLittleEndian = true ) {
        if ( buffer.Length < 2 )
            return false;
        ushort value = input;
        if ( isLittleEndian )
            BinaryPrimitives.WriteUInt16LittleEndian( buffer, value );
        else
            BinaryPrimitives.WriteUInt16BigEndian( buffer, value );
        return true;
    }

    #endregion

    #region TryWriteByte

    /// <summary>
    /// 将8位无符号整数写入字节缓冲区,成功写入返回true
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="buffer">目标缓冲区</param>
    /// <param name="startIndex">缓冲区起始位置</param>
    public static bool TryWriteByte( byte input, byte[] buffer, int startIndex = 0 ) {
        if ( HasRange( buffer, startIndex, 1 ) == false )
            return false;
        return TryWriteByte( input, buffer.AsSpan( startIndex, 1 ) );
    }

    /// <summary>
    /// 将8位无符号整数写入字节缓冲区,成功写入返回true
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="buffer">目标缓冲区</param>
    public static bool TryWriteByte( byte input, Span<byte> buffer ) {
        if ( buffer.Length < 1 )
            return false;
        buffer[0] = input;
        return true;
    }

    #endregion

    #region TryWriteSByte

    /// <summary>
    /// 将8位有符号整数写入字节缓冲区,成功写入返回true
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="buffer">目标缓冲区</param>
    /// <param name="startIndex">缓冲区起始位置</param>
    public static bool TryWriteSByte( sbyte input, byte[] buffer, int startIndex = 0 ) {
        if ( HasRange( buffer, startIndex, 1 ) == false )
            return false;
        return TryWriteSByte( input, buffer.AsSpan( startIndex, 1 ) );
    }

    /// <summary>
    /// 将8位有符号整数写入字节缓冲区,成功写入返回true
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="buffer">目标缓冲区</param>
    public static bool TryWriteSByte( sbyte input, Span<byte> buffer ) {
        if ( buffer.Length < 1 )
            return false;
        buffer[0] = (byte)input;
        return true;
    }

    #endregion

    #region TryWriteInt16

    /// <summary>
    /// 将16位有符号整数写入字节缓冲区,成功写入返回true
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="buffer">目标缓冲区</param>
    /// <param name="startIndex">缓冲区起始位置</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static bool TryWriteInt16( short input, byte[] buffer, int startIndex = 0, bool isLittleEndian = true ) {
        if ( HasRange( buffer, startIndex, 2 ) == false )
            return false;
        return TryWriteInt16( input, buffer.AsSpan( startIndex, 2 ), isLittleEndian );
    }

    /// <summary>
    /// 将16位有符号整数写入字节缓冲区,成功写入返回true
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="buffer">目标缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static bool TryWriteInt16( short input, Span<byte> buffer, bool isLittleEndian = true ) {
        if ( buffer.Length < 2 )
            return false;
        if ( isLittleEndian )
            BinaryPrimitives.WriteInt16LittleEndian( buffer, input );
        else
            BinaryPrimitives.WriteInt16BigEndian( buffer, input );
        return true;
    }

    #endregion

    #region TryWriteUInt16

    /// <summary>
    /// 将16位无符号整数写入字节缓冲区,成功写入返回true
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="buffer">目标缓冲区</param>
    /// <param name="startIndex">缓冲区起始位置</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static bool TryWriteUInt16( ushort input, byte[] buffer, int startIndex = 0, bool isLittleEndian = true ) {
        if ( HasRange( buffer, startIndex, 2 ) == false )
            return false;
        return TryWriteUInt16( input, buffer.AsSpan( startIndex, 2 ), isLittleEndian );
    }

    /// <summary>
    /// 将16位无符号整数写入字节缓冲区,成功写入返回true
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="buffer">目标缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static bool TryWriteUInt16( ushort input, Span<byte> buffer, bool isLittleEndian = true ) {
        if ( buffer.Length < 2 )
            return false;
        if ( isLittleEndian )
            BinaryPrimitives.WriteUInt16LittleEndian( buffer, input );
        else
            BinaryPrimitives.WriteUInt16BigEndian( buffer, input );
        return true;
    }

    #endregion

    #region TryWriteInt32

    /// <summary>
    /// 将32位有符号整数写入字节缓冲区,成功写入返回true
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="buffer">目标缓冲区</param>
    /// <param name="startIndex">缓冲区起始位置</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static bool TryWriteInt32( int input, byte[] buffer, int startIndex = 0, bool isLittleEndian = true ) {
        if ( HasRange( buffer, startIndex, 4 ) == false )
            return false;
        return TryWriteInt32( input, buffer.AsSpan( startIndex, 4 ), isLittleEndian );
    }

    /// <summary>
    /// 将32位有符号整数写入字节缓冲区,成功写入返回true
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="buffer">目标缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static bool TryWriteInt32( int input, Span<byte> buffer, bool isLittleEndian = true ) {
        if ( buffer.Length < 4 )
            return false;
        if ( isLittleEndian )
            BinaryPrimitives.WriteInt32LittleEndian( buffer, input );
        else
            BinaryPrimitives.WriteInt32BigEndian( buffer, input );
        return true;
    }

    #endregion

    #region TryWriteUInt32

    /// <summary>
    /// 将32位无符号整数写入字节缓冲区,成功写入返回true
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="buffer">目标缓冲区</param>
    /// <param name="startIndex">缓冲区起始位置</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static bool TryWriteUInt32( uint input, byte[] buffer, int startIndex = 0, bool isLittleEndian = true ) {
        if ( HasRange( buffer, startIndex, 4 ) == false )
            return false;
        return TryWriteUInt32( input, buffer.AsSpan( startIndex, 4 ), isLittleEndian );
    }

    /// <summary>
    /// 将32位无符号整数写入字节缓冲区,成功写入返回true
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="buffer">目标缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static bool TryWriteUInt32( uint input, Span<byte> buffer, bool isLittleEndian = true ) {
        if ( buffer.Length < 4 )
            return false;
        if ( isLittleEndian )
            BinaryPrimitives.WriteUInt32LittleEndian( buffer, input );
        else
            BinaryPrimitives.WriteUInt32BigEndian( buffer, input );
        return true;
    }

    #endregion

    #region TryWriteInt64

    /// <summary>
    /// 将64位有符号整数写入字节缓冲区,成功写入返回true
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="buffer">目标缓冲区</param>
    /// <param name="startIndex">缓冲区起始位置</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static bool TryWriteInt64( long input, byte[] buffer, int startIndex = 0, bool isLittleEndian = true ) {
        if ( HasRange( buffer, startIndex, 8 ) == false )
            return false;
        return TryWriteInt64( input, buffer.AsSpan( startIndex, 8 ), isLittleEndian );
    }

    /// <summary>
    /// 将64位有符号整数写入字节缓冲区,成功写入返回true
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="buffer">目标缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static bool TryWriteInt64( long input, Span<byte> buffer, bool isLittleEndian = true ) {
        if ( buffer.Length < 8 )
            return false;
        if ( isLittleEndian )
            BinaryPrimitives.WriteInt64LittleEndian( buffer, input );
        else
            BinaryPrimitives.WriteInt64BigEndian( buffer, input );
        return true;
    }

    #endregion

    #region TryWriteUInt64

    /// <summary>
    /// 将64位无符号整数写入字节缓冲区,成功写入返回true
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="buffer">目标缓冲区</param>
    /// <param name="startIndex">缓冲区起始位置</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static bool TryWriteUInt64( ulong input, byte[] buffer, int startIndex = 0, bool isLittleEndian = true ) {
        if ( HasRange( buffer, startIndex, 8 ) == false )
            return false;
        return TryWriteUInt64( input, buffer.AsSpan( startIndex, 8 ), isLittleEndian );
    }

    /// <summary>
    /// 将64位无符号整数写入字节缓冲区,成功写入返回true
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="buffer">目标缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static bool TryWriteUInt64( ulong input, Span<byte> buffer, bool isLittleEndian = true ) {
        if ( buffer.Length < 8 )
            return false;
        if ( isLittleEndian )
            BinaryPrimitives.WriteUInt64LittleEndian( buffer, input );
        else
            BinaryPrimitives.WriteUInt64BigEndian( buffer, input );
        return true;
    }

    #endregion

    #region TryWriteSingle

    /// <summary>
    /// 将32位浮点数写入字节缓冲区,成功写入返回true
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="buffer">目标缓冲区</param>
    /// <param name="startIndex">缓冲区起始位置</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static bool TryWriteSingle( float input, byte[] buffer, int startIndex = 0, bool isLittleEndian = true ) {
        if ( HasRange( buffer, startIndex, 4 ) == false )
            return false;
        return TryWriteSingle( input, buffer.AsSpan( startIndex, 4 ), isLittleEndian );
    }

    /// <summary>
    /// 将32位浮点数写入字节缓冲区,成功写入返回true
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="buffer">目标缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static bool TryWriteSingle( float input, Span<byte> buffer, bool isLittleEndian = true ) {
        if ( buffer.Length < 4 )
            return false;
        if ( isLittleEndian )
            BinaryPrimitives.WriteSingleLittleEndian( buffer, input );
        else
            BinaryPrimitives.WriteSingleBigEndian( buffer, input );
        return true;
    }

    #endregion

    #region TryWriteDouble

    /// <summary>
    /// 将64位浮点数写入字节缓冲区,成功写入返回true
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="buffer">目标缓冲区</param>
    /// <param name="startIndex">缓冲区起始位置</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static bool TryWriteDouble( double input, byte[] buffer, int startIndex = 0, bool isLittleEndian = true ) {
        if ( HasRange( buffer, startIndex, 8 ) == false )
            return false;
        return TryWriteDouble( input, buffer.AsSpan( startIndex, 8 ), isLittleEndian );
    }

    /// <summary>
    /// 将64位浮点数写入字节缓冲区,成功写入返回true
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="buffer">目标缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static bool TryWriteDouble( double input, Span<byte> buffer, bool isLittleEndian = true ) {
        if ( buffer.Length < 8 )
            return false;
        if ( isLittleEndian )
            BinaryPrimitives.WriteDoubleLittleEndian( buffer, input );
        else
            BinaryPrimitives.WriteDoubleBigEndian( buffer, input );
        return true;
    }

    #endregion

    #region TryWriteDecimal

    /// <summary>
    /// 将128位高精度十进制浮点数写入字节缓冲区,成功写入返回true
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="buffer">目标缓冲区</param>
    /// <param name="startIndex">缓冲区起始位置</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static bool TryWriteDecimal( decimal input, byte[] buffer, int startIndex = 0, bool isLittleEndian = true ) {
        if ( HasRange( buffer, startIndex, 16 ) == false )
            return false;
        return TryWriteDecimal( input, buffer.AsSpan( startIndex, 16 ), isLittleEndian );
    }

    /// <summary>
    /// 将128位高精度十进制浮点数写入字节缓冲区,成功写入返回true
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="buffer">目标缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static bool TryWriteDecimal( decimal input, Span<byte> buffer, bool isLittleEndian = true ) {
        if ( buffer.Length < 16 )
            return false;
        Span<int> bits = stackalloc int[4];
        decimal.GetBits( input, bits );
        Span<byte> target = buffer.Slice( 0, 16 );
        BinaryPrimitives.WriteInt32LittleEndian( target, bits[0] );
        BinaryPrimitives.WriteInt32LittleEndian( target.Slice( 4 ), bits[1] );
        BinaryPrimitives.WriteInt32LittleEndian( target.Slice( 8 ), bits[2] );
        BinaryPrimitives.WriteInt32LittleEndian( target.Slice( 12 ), bits[3] );
        if ( isLittleEndian == false )
            target.Reverse();
        return true;
    }

    #endregion    

    #region TryWriteString

    /// <summary>
    /// 将字符串写入字节缓冲区,成功写入返回true
    /// </summary>
    /// <param name="input">输入字符串</param>
    /// <param name="buffer">目标缓冲区</param>
    /// <param name="encoding">字符编码,默认值: UTF8</param>
    public static bool TryWriteString( string input, byte[] buffer, Encoding encoding = null ) {
        if ( string.IsNullOrEmpty( input ) )
            return true;
        if ( buffer == null )
            return false;
        return TryWriteString( input, buffer, 0, buffer.Length, encoding );
    }

    /// <summary>
    /// 将字符串写入字节缓冲区,成功写入返回true
    /// </summary>
    /// <param name="input">输入字符串</param>
    /// <param name="buffer">目标缓冲区</param>
    /// <param name="startIndex">缓冲区起始位置</param>
    /// <param name="encoding">字符编码,默认值: UTF8</param>
    public static bool TryWriteString( string input, byte[] buffer, int startIndex, Encoding encoding = null ) {
        if ( string.IsNullOrEmpty( input ) )
            return true;
        if ( buffer == null || startIndex < 0 || startIndex > buffer.Length )
            return false;
        return TryWriteString( input, buffer, startIndex, buffer.Length - startIndex, encoding );
    }

    /// <summary>
    /// 将字符串写入字节缓冲区,成功写入返回true
    /// </summary>
    /// <param name="input">输入字符串</param>
    /// <param name="buffer">目标缓冲区</param>
    /// <param name="startIndex">缓冲区起始位置</param>
    /// <param name="count">最大写入字节数</param>
    /// <param name="encoding">字符编码,默认值: UTF8</param>
    public static bool TryWriteString( string input, byte[] buffer, int startIndex, int count, Encoding encoding = null ) {
        if ( string.IsNullOrEmpty( input ) )
            return true;
        if ( buffer == null || startIndex < 0 || count <= 0 || count > buffer.Length - startIndex )
            return false;
        return TryWriteString( input, buffer.AsSpan( startIndex, count ), encoding );
    }

    /// <summary>
    /// 将字符串写入字节缓冲区,成功写入返回true
    /// </summary>
    /// <param name="input">输入字符串</param>
    /// <param name="buffer">目标缓冲区</param>
    /// <param name="encoding">字符编码,默认值: UTF8</param>
    /// <returns>成功写入返回true</returns>
    public static bool TryWriteString( string input, Span<byte> buffer, Encoding encoding = null ) {
        // 空文本写入 0 字节,空缓冲区也应视为成功
        if ( string.IsNullOrEmpty( input ) )
            return true;
        if ( buffer.Length == 0 )
            return false;
        encoding ??= Encoding.UTF8;
        int byteCount;
        try {
            byteCount = encoding.GetByteCount( input );
        }
        catch( EncoderFallbackException ) {
            return false;
        }
        if ( byteCount > buffer.Length )
            return false;
        if ( byteCount == 0 )
            return true;
        encoding.GetBytes( input, buffer.Slice( 0, byteCount ) );
        return true;
    }

    #endregion

    #region TryWriteDateTime

    /// <summary>
    /// 将日期时间归一化后写入字节缓冲区
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="buffer">目标缓冲区</param>
    /// <param name="startIndex">缓冲区起始位置</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static bool TryWriteDateTime( DateTime input, byte[] buffer, int startIndex = 0, bool isLittleEndian = true ) {
        return TryWriteInt64( TimeConvert.Normalize( input ).Ticks, buffer, startIndex, isLittleEndian );
    }

    /// <summary>
    /// 将日期时间归一化后写入字节缓冲区
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="buffer">目标缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static bool TryWriteDateTime( DateTime input, Span<byte> buffer, bool isLittleEndian = true ) {
        return TryWriteInt64( TimeConvert.Normalize( input ).Ticks, buffer, isLittleEndian );
    }

    /// <summary>
    /// 将时间跨度写入字节数组
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="buffer">目标缓冲区</param>
    /// <param name="startIndex">缓冲区起始位置</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static bool TryWriteTimeSpan( TimeSpan input, byte[] buffer, int startIndex = 0, bool isLittleEndian = true ) {
        return TryWriteInt64( input.Ticks, buffer, startIndex, isLittleEndian );
    }

    /// <summary>
    /// 将时间跨度写入字节缓冲区
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="buffer">目标缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static bool TryWriteTimeSpan( TimeSpan input, Span<byte> buffer, bool isLittleEndian = true ) {
        return TryWriteInt64( input.Ticks, buffer, isLittleEndian );
    }
    #endregion

    #region TryWriteGuid

    /// <summary>
    /// 将 Guid 写入字节缓冲区
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="buffer">目标缓冲区</param>
    /// <param name="startIndex">起始偏移</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static bool TryWriteGuid( Guid input, byte[] buffer, int startIndex = 0, bool isLittleEndian = true ) {
        if ( HasRange( buffer, startIndex, 16 ) == false )
            return false;
        return TryWriteGuid( input, buffer.AsSpan( startIndex, 16 ), isLittleEndian );
    }

    /// <summary>
    /// 将 Guid 写入字节缓冲区
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="buffer">目标缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static bool TryWriteGuid( Guid input, Span<byte> buffer, bool isLittleEndian = true ) {
        if ( buffer.Length < 16 )
            return false;
        if ( isLittleEndian )
            return input.TryWriteBytes( buffer );
        input.TryWriteBytes( buffer );
        BinaryPrimitives.WriteInt32BigEndian( buffer, BinaryPrimitives.ReadInt32LittleEndian( buffer ) );
        BinaryPrimitives.WriteInt16BigEndian( buffer.Slice( 4 ), BinaryPrimitives.ReadInt16LittleEndian( buffer.Slice( 4 ) ) );
        BinaryPrimitives.WriteInt16BigEndian( buffer.Slice( 6 ), BinaryPrimitives.ReadInt16LittleEndian( buffer.Slice( 6 ) ) );
        return true;
    }

    #endregion

    #region TryWriteByteArray

    /// <summary>
    /// 将字节数组写入字节缓冲区,成功写入返回true
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="buffer">目标缓冲区</param>
    public static bool TryWriteByteArray( byte[] input, Span<byte> buffer ) {
        if ( input == null || buffer.Length < input.Length )
            return false;
        input.AsSpan().CopyTo( buffer );
        return true;
    }

    /// <summary>
    /// 将字节数组写入字节缓冲区,成功写入返回true
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="buffer">目标缓冲区</param>
    /// <param name="startIndex">缓冲区起始位置</param>
    public static bool TryWriteByteArray( byte[] input, byte[] buffer, int startIndex = 0 ) {
        if ( input == null || HasRange( buffer, startIndex, input.Length ) == false )
            return false;
        return TryWriteByteArray( input, buffer.AsSpan( startIndex ) );
    }

    #endregion

    #region TryWrite

    /// <summary>
    /// 写入字节缓冲区,成功写入返回true
    /// </summary>
    /// <typeparam name="T">输入值类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="buffer">目标缓冲区</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static bool TryWrite<T>( T input, Span<byte> buffer, bool isLittleEndian = true ) {
        if ( input == null )
            return false;
        if ( typeof( T ) == typeof( string ) ) {
            string value = GenericTypeConverter.ToString( input );
            return TryWriteString( value, buffer );
        }
        if ( typeof( T ) == typeof( byte[] ) ) {
            byte[] value = GenericTypeConverter.ToByteArray( input );
            return TryWriteByteArray( value, buffer );
        }
        if ( typeof( T ) == typeof( bool ) ) {
            bool value = GenericTypeConverter.ToBool( input );
            return TryWriteBool( value, buffer );
        }
        if ( typeof( T ) == typeof( bool? ) ) {
            bool? nullableValue = GenericTypeConverter.ToNullableBool( input );
            return TryWriteBool( nullableValue.Value, buffer );
        }
        if ( typeof( T ) == typeof( byte ) ) {
            byte value = GenericTypeConverter.ToByte( input );
            return TryWriteByte( value, buffer );
        }
        if ( typeof( T ) == typeof( byte? ) ) {
            byte? nullableValue = GenericTypeConverter.ToNullableByte( input );
            return TryWriteByte( nullableValue.Value, buffer );
        }
        if ( typeof( T ) == typeof( sbyte ) ) {
            sbyte value = GenericTypeConverter.ToSByte( input );
            return TryWriteSByte( value, buffer );
        }
        if ( typeof( T ) == typeof( sbyte? ) ) {
            sbyte? nullableValue = GenericTypeConverter.ToNullableSByte( input );
            return TryWriteSByte( nullableValue.Value, buffer );
        }
        if ( typeof( T ) == typeof( char ) ) {
            char value = GenericTypeConverter.ToChar( input );
            return TryWriteChar( value, buffer, isLittleEndian );
        }
        if ( typeof( T ) == typeof( char? ) ) {
            char? nullableValue = GenericTypeConverter.ToNullableChar( input );
            return TryWriteChar( nullableValue.Value, buffer, isLittleEndian );
        }
        if ( typeof( T ) == typeof( short ) ) {
            short value = GenericTypeConverter.ToShort( input );
            return TryWriteInt16( value, buffer, isLittleEndian );
        }
        if ( typeof( T ) == typeof( short? ) ) {
            short? nullableValue = GenericTypeConverter.ToNullableShort( input );
            return TryWriteInt16( nullableValue.Value, buffer, isLittleEndian );
        }
        if ( typeof( T ) == typeof( ushort ) ) {
            ushort value = GenericTypeConverter.ToUShort( input );
            return TryWriteUInt16( value, buffer, isLittleEndian );
        }
        if ( typeof( T ) == typeof( ushort? ) ) {
            ushort? nullableValue = GenericTypeConverter.ToNullableUShort( input );
            return TryWriteUInt16( nullableValue.Value, buffer, isLittleEndian );
        }
        if ( typeof( T ) == typeof( int ) ) {
            int value = GenericTypeConverter.ToInt( input );
            return TryWriteInt32( value, buffer, isLittleEndian );
        }
        if ( typeof( T ) == typeof( int? ) ) {
            int? nullableValue = GenericTypeConverter.ToNullableInt( input );
            return TryWriteInt32( nullableValue.Value, buffer, isLittleEndian );
        }
        if ( typeof( T ) == typeof( uint ) ) {
            uint value = GenericTypeConverter.ToUInt( input );
            return TryWriteUInt32( value, buffer, isLittleEndian );
        }
        if ( typeof( T ) == typeof( uint? ) ) {
            uint? nullableValue = GenericTypeConverter.ToNullableUInt( input );
            return TryWriteUInt32( nullableValue.Value, buffer, isLittleEndian );
        }
        if ( typeof( T ) == typeof( long ) ) {
            long value = GenericTypeConverter.ToLong( input );
            return TryWriteInt64( value, buffer, isLittleEndian );
        }
        if ( typeof( T ) == typeof( long? ) ) {
            long? nullableValue = GenericTypeConverter.ToNullableLong( input );
            return TryWriteInt64( nullableValue.Value, buffer, isLittleEndian );
        }
        if ( typeof( T ) == typeof( ulong ) ) {
            ulong value = GenericTypeConverter.ToULong( input );
            return TryWriteUInt64( value, buffer, isLittleEndian );
        }
        if ( typeof( T ) == typeof( ulong? ) ) {
            ulong? nullableValue = GenericTypeConverter.ToNullableULong( input );
            return TryWriteUInt64( nullableValue.Value, buffer, isLittleEndian );
        }
        if ( typeof( T ) == typeof( float ) ) {
            float value = GenericTypeConverter.ToFloat( input );
            return TryWriteSingle( value, buffer, isLittleEndian );
        }
        if ( typeof( T ) == typeof( float? ) ) {
            float? nullableValue = GenericTypeConverter.ToNullableFloat( input );
            return TryWriteSingle( nullableValue.Value, buffer, isLittleEndian );
        }
        if ( typeof( T ) == typeof( double ) ) {
            double value = GenericTypeConverter.ToDouble( input );
            return TryWriteDouble( value, buffer, isLittleEndian );
        }
        if ( typeof( T ) == typeof( double? ) ) {
            double? nullableValue = GenericTypeConverter.ToNullableDouble( input );
            return TryWriteDouble( nullableValue.Value, buffer, isLittleEndian );
        }
        if ( typeof( T ) == typeof( decimal ) ) {
            decimal value = GenericTypeConverter.ToDecimal( input );
            return TryWriteDecimal( value, buffer, isLittleEndian );
        }
        if ( typeof( T ) == typeof( decimal? ) ) {
            decimal? nullableValue = GenericTypeConverter.ToNullableDecimal( input );
            return TryWriteDecimal( nullableValue.Value, buffer, isLittleEndian );
        }
        if ( typeof( T ) == typeof( DateTime ) ) {
            DateTime value = GenericTypeConverter.ToDateTime( input );
            return TryWriteDateTime( value, buffer, isLittleEndian );
        }
        if ( typeof( T ) == typeof( DateTime? ) ) {
            DateTime? nullableValue = GenericTypeConverter.ToNullableDateTime( input );
            return TryWriteDateTime( nullableValue.Value, buffer, isLittleEndian );
        }
        if ( typeof( T ) == typeof( TimeSpan ) ) {
            TimeSpan value = GenericTypeConverter.ToTimeSpan( input );
            return TryWriteTimeSpan( value, buffer, isLittleEndian );
        }
        if ( typeof( T ) == typeof( TimeSpan? ) ) {
            TimeSpan? nullableValue = GenericTypeConverter.ToNullableTimeSpan( input );
            return TryWriteTimeSpan( nullableValue.Value, buffer, isLittleEndian );
        }
        if ( typeof( T ) == typeof( Guid ) ) {
            Guid value = GenericTypeConverter.ToGuid( input );
            return TryWriteGuid( value, buffer, isLittleEndian );
        }
        if ( typeof( T ) == typeof( Guid? ) ) {
            Guid? nullableValue = GenericTypeConverter.ToNullableGuid( input );
            return TryWriteGuid( nullableValue.Value, buffer, isLittleEndian );
        }
        return false;
    }

    /// <summary>
    /// 写入字节缓冲区,成功写入返回true
    /// </summary>
    /// <typeparam name="T">输入值类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="buffer">目标缓冲区</param>
    /// <param name="startIndex">写入起始偏移,默认值: 0</param>
    /// <param name="isLittleEndian">是否小端序,默认值: true</param>
    public static bool TryWrite<T>( T input, byte[] buffer, int startIndex = 0, bool isLittleEndian = true ) {
        if ( buffer == null || startIndex < 0 || startIndex > buffer.Length )
            return false;
        return TryWrite( input, buffer.AsSpan( startIndex ), isLittleEndian );
    } 

    #endregion
}