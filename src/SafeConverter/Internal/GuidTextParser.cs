namespace SafeConverter.Internal;

/// <summary>
/// Guid 文本快速解析
/// </summary>
internal static class GuidTextParser {
    /// <summary>
    /// 0x 前缀 + 32 位十六进制长度
    /// </summary>
    private const int HexPrefixedLength = 34;
    /// <summary>
    /// 32 位十六进制长度
    /// </summary>
    private const int HexLength = 32;

    /// <summary>
    /// 解析字符文本
    /// </summary>
    /// <param name="value">输入值</param>
    /// <param name="result">解析结果</param>
    public static bool TryParse( ReadOnlySpan<char> value, out Guid result ) {
        result = default;
        if ( value.Length < HexLength )
            return false;
        if ( value.Length == HexPrefixedLength && Validation.IsHexPrefix( value ) )
            return Guid.TryParse( value.Slice( 2 ), out result );
        return Guid.TryParse( value, out result );
    }

    /// <summary>
    /// 解析 UTF-8 文本
    /// </summary>
    /// <param name="value">输入值</param>
    /// <param name="result">解析结果</param>
    public static bool TryParse( ReadOnlySpan<byte> value, out Guid result ) {
        result = default;
        if ( value.Length < HexLength )
            return false;
        if ( value.Length == HexPrefixedLength && Validation.IsHexPrefix( value ) )
            return TryParseHexPayload( value.Slice( 2 ), out result );
        char format = GetFormat( value );
#if NET10_0_OR_GREATER
        if ( format != '\0' )
            return Guid.TryParse( value, out result );
#else
        if ( format != '\0'
            && Utf8Parser.TryParse( value, out result, out int consumed, format )
            && consumed == value.Length )
            return true;
#endif
        return TryParseFallback( value, out result );
    }

    /// <summary>
    /// 解析 32 位十六进制负载
    /// </summary>
    private static bool TryParseHexPayload( ReadOnlySpan<byte> value, out Guid result ) {
#if NET10_0_OR_GREATER
        return Guid.TryParse( value, out result );
#else
        return Utf8Parser.TryParse( value, out result, out int consumed, 'N' ) && consumed == value.Length;
#endif
    }

    /// <summary>
    /// 根据长度与边界字符判定常见 Guid 格式
    /// </summary>
    private static char GetFormat( ReadOnlySpan<byte> value ) {
        return value.Length switch {
            HexLength => 'N',
            36 => 'D',
            38 when value[0] == (byte)'{' => 'B',
            38 when value[0] == (byte)'(' => 'P',
            _ => '\0',
        };
    }

    /// <summary>
    /// 按字符跨度兜底解析 UTF-8 文本
    /// </summary>
    private static bool TryParseFallback( ReadOnlySpan<byte> value, out Guid result ) {
        const int MaxGuidTextLength = 256;
        ReadOnlySpan<byte> text = TrimAsciiWhitespace( value );
        if ( text.Length > MaxGuidTextLength ) {
            result = default;
            return false;
        }
        Span<char> buffer = stackalloc char[MaxGuidTextLength];
        int written = Encoding.UTF8.GetChars( text, buffer );
        return Guid.TryParse( buffer.Slice( 0, written ), out result );
    }

    /// <summary>
    /// 去除首尾 ASCII 空白
    /// </summary>
    private static ReadOnlySpan<byte> TrimAsciiWhitespace( ReadOnlySpan<byte> value ) {
        int start = 0;
        int end = value.Length;
        while ( start < end && IsAsciiWhitespace( value[start] ) )
            start++;
        while ( end > start && IsAsciiWhitespace( value[end - 1] ) )
            end--;
        return value.Slice( start, end - start );
    }

    /// <summary>
    /// 判断是否为 ASCII 空白字节
    /// </summary>
    private static bool IsAsciiWhitespace( byte value ) {
        return value == (byte)' ' || value == (byte)'\t' || value == (byte)'\n' || value == (byte)'\r';
    }
}
