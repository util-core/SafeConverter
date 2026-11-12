namespace SafeConverter.Internal;

/// <summary>
/// 验证器,转换库内部使用的子集
/// </summary>
internal static class Validation {
    /// <summary>
    /// 是否十六进制前缀 (0x 或 0X)
    /// </summary>
    /// <param name="value">输入值</param>
    public static bool IsHexPrefix( ReadOnlySpan<char> value ) {
        return value.Length >= 2 && value[0] == '0' && ( value[1] == 'x' || value[1] == 'X' );
    }

    /// <summary>
    /// 是否十六进制前缀 (0x 或 0X)
    /// </summary>
    /// <param name="value">输入utf8字节片段</param>
    public static bool IsHexPrefix( ReadOnlySpan<byte> value ) {
        return value.Length >= 2 && value[0] == (byte)'0' && ( value[1] == (byte)'x' || value[1] == (byte)'X' );
    }

    /// <summary>
    /// 是否整数
    /// </summary>
    /// <param name="value">输入值</param>
    public static bool IsInteger( object value ) {
        if( value == null )
            return false;
        if( value is int || value is byte || value is short || value is long || value is sbyte || value is ushort || value is uint || value is ulong )
            return true;
        return false;
    }

    /// <summary>
    /// 是否整数
    /// </summary>
    /// <param name="value">输入值</param>
    /// <param name="allowNegative">是否允许负数,默认值: true</param>
    public static bool IsInteger( ReadOnlySpan<char> value, bool allowNegative = true ) {
        if( value.IsEmpty )
            return false;
        int startIndex = 0;
        if( allowNegative && value[0] == '-' ) {
            if( value.Length == 1 )
                return false;
            startIndex = 1;
        }
        for( int i = startIndex; i < value.Length; i++ ) {
            if( char.IsDigit( value[i] ) == false )
                return false;
        }
        return true;
    }

    /// <summary>
    /// 是否十六进制字符串
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="requireEvenLength">是否需要偶数长度, 默认值: false</param>
    /// <param name="requireHexPrefix">是否需要 0x 前缀, 默认值: false</param>
    public static bool IsHexString( ReadOnlySpan<char> input, bool requireEvenLength = false, bool requireHexPrefix = false ) {
        if( input.IsEmpty )
            return false;
        int startIndex = 0;
        if( IsHexPrefix( input ) ) {
            startIndex = 2;
        } else if( requireHexPrefix )
            return false;
        if( startIndex >= input.Length )
            return false;
        bool isOdd = false;
        int validLength = 0;
        for( int i = startIndex; i < input.Length; i++ ) {
            char c = input[i];
            if( c == '-' || c == ':' || c == ' ' ) {
                if( isOdd )
                    return false;
                continue;
            }
            bool isHex = (uint)( c - '0' ) <= 9 || (uint)( c - 'A' ) <= 5 || (uint)( c - 'a' ) <= 5;
            validLength++;
            if( isHex == false )
                return false;
            isOdd = !isOdd;
        }
        if( isOdd )
            return false;
        if( requireEvenLength && ( validLength & 1 ) != 0 )
            return false;
        return true;
    }
}
