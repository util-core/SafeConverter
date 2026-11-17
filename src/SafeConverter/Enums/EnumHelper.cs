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
    private const int StackAllocThreshold = 4096;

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
        input = TrimAsciiWhitespace( input );
        if( input.Length > StackAllocThreshold )
            return false;
        Span<char> charBuffer = stackalloc char[input.Length];
        int written = Encoding.UTF8.GetChars( input, charBuffer );
        return resolver.TryParseValue( charBuffer.Slice( 0, written ), out value );
    }

    /// <summary>
    /// 去除首尾 ASCII 空白
    /// </summary>
    private static ReadOnlySpan<byte> TrimAsciiWhitespace( ReadOnlySpan<byte> value ) {
        int start = 0;
        int end = value.Length;
        while( start < end && IsAsciiWhitespace( value[start] ) )
            start++;
        while( end > start && IsAsciiWhitespace( value[end - 1] ) )
            end--;
        return value.Slice( start, end - start );
    }

    /// <summary>
    /// 判断是否为 ASCII 空白字节
    /// </summary>
    private static bool IsAsciiWhitespace( byte value ) {
        return value == (byte)' ' || value == (byte)'\t' || value == (byte)'\n' || value == (byte)'\r';
    }

    #endregion
}
