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
    /// 是否数值类型
    /// </summary>
    /// <typeparam name="T">待判定类型</typeparam>
    public static bool IsNumeric<T>() {
        Type type = Nullable.GetUnderlyingType( typeof( T ) ) ?? typeof( T );
        switch( Type.GetTypeCode( type ) ) {
            case TypeCode.Byte:
            case TypeCode.SByte:
            case TypeCode.Int16:
            case TypeCode.UInt16:
            case TypeCode.Int32:
            case TypeCode.UInt32:
            case TypeCode.Int64:
            case TypeCode.UInt64:
            case TypeCode.Single:
            case TypeCode.Double:
            case TypeCode.Decimal:
                return true;
            default:
                return false;
        }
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
        // 纯分隔符没有有效十六进制数字,不能判定为十六进制文本
        if( isOdd || validLength == 0 )
            return false;
        return true;
    }
}
