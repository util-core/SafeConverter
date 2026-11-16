namespace SafeConverter.Enums;

/// <summary>
/// 枚举解析
/// </summary>
public static class EnumHelper {

    #region 常量

    /// <summary>
    /// 字节输入上限
    /// </summary>
    internal const int MaxInputBytes = 64 * 1024;
    /// <summary>
    /// 栈缓冲区上限
    /// </summary>
    private const int StackAllocThreshold = 256;

    #endregion

    #region IsNumericStart

    /// <summary>
    /// 是否数字或符号起始
    /// </summary>
    /// <param name="c">输入字符</param>
    public static bool IsNumericStart( char c ) {
        return (uint)( c - '0' ) <= 9 || c == '-' || c == '+';
    }

    /// <summary>
    /// 是否数字或符号起始
    /// </summary>
    /// <param name="b">输入字节</param>
    public static bool IsNumericStart( byte b ) {
        return (uint)( b - '0' ) <= 9 || b == (byte)'-' || b == (byte)'+';
    }

    #endregion

    #region ContainsNonAscii

    /// <summary>
    /// 是否包含非 ASCII 字节
    /// </summary>
    /// <param name="input">输入字节</param>
    public static bool ContainsNonAscii( ReadOnlySpan<byte> input ) {
        for( int i = 0; i < input.Length; i++ ) {
            if( input[i] >= 0x80 )
                return true;
        }
        return false;
    }

    #endregion

    #region EqualsAsciiIgnoreCase

    /// <summary>
    /// ASCII 忽略大小写比较,非 ASCII 字节精确比较
    /// </summary>
    /// <param name="input">输入字节</param>
    /// <param name="name">名称字节</param>
    public static bool EqualsAsciiIgnoreCase( ReadOnlySpan<byte> input, ReadOnlySpan<byte> name ) {
        if( input.Length != name.Length )
            return false;
        for( int i = 0; i < input.Length; i++ ) {
            byte left = input[i];
            byte right = name[i];
            if( left == right )
                continue;
            if( left >= (byte)'A' && left <= (byte)'Z' )
                left = (byte)( left + 32 );
            if( right >= (byte)'A' && right <= (byte)'Z' )
                right = (byte)( right + 32 );
            if( left != right )
                return false;
        }
        return true;
    }

    #endregion

    #region TryParseUtf8Fallback

    /// <summary>
    /// UTF-8 输入回退解析
    /// </summary>
    /// <param name="resolver">枚举解析器</param>
    /// <param name="input">UTF-8 输入</param>
    /// <param name="value">枚举值</param>
    public static bool TryParseUtf8Fallback( IEnumResolver resolver, ReadOnlySpan<byte> input, out Int128 value ) {
        value = default;
        if( resolver == null || input.IsEmpty || input.Length > MaxInputBytes )
            return false;
        if( input.Length <= StackAllocThreshold ) {
            Span<char> charBuffer = stackalloc char[input.Length];
            int written = Encoding.UTF8.GetChars( input, charBuffer );
            return resolver.TryParseValue( charBuffer.Slice( 0, written ), out value );
        }
        char[] poolBuffer = ArrayPool<char>.Shared.Rent( input.Length );
        try {
            int written = Encoding.UTF8.GetChars( input, poolBuffer );
            return resolver.TryParseValue( poolBuffer.AsSpan( 0, written ), out value );
        }
        finally {
            ArrayPool<char>.Shared.Return( poolBuffer );
        }
    }

    #endregion
}
