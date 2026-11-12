namespace SafeConverter;

/// <summary>
/// Span清洗器
/// </summary>
public static class SpanCleaner {

    #region 常量

    /// <summary>
    /// 空格
    /// </summary>
    private const byte Space = (byte)' ';
    /// <summary>
    /// 双引号 "
    /// </summary>
    private const byte DoubleQuote = (byte)'"';
    /// <summary>
    /// 单引号 '
    /// </summary>
    private const byte SingleQuote = (byte)'\'';
    /// <summary>
    /// 反引号 `
    /// </summary>
    private const byte BackQuote = (byte)'`';
    /// <summary>
    /// UTF8 BOM 首字节 0xEF
    /// </summary>
    private const byte BomByte1 = 0xEF;
    /// <summary>
    /// UTF8 BOM 第二字节 0xBB
    /// </summary>
    private const byte BomByte2 = 0xBB;
    /// <summary>
    /// UTF8 BOM 第三字节 0xBF
    /// </summary>
    private const byte BomByte3 = 0xBF;

    #endregion

    #region TrimSpace

    /// <summary>
    /// 去除首尾空格
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="trimAll">是否去除首尾所有空格，默认值: false，仅去除首尾各一个空格</param>
    public static ReadOnlySpan<char> TrimSpace( ReadOnlySpan<char> input, bool trimAll = false ) {
        int start = 0;
        int end = input.Length;
        if ( trimAll ) {
            while ( start < end && input[start] == ' ' ) {
                start++;
            }
            while ( end > start && input[end - 1] == ' ' ) {
                end--;
            }

        } else {
            if ( start < end && input[start] == ' ' )
                start++;
            if ( end > start && input[end - 1] == ' ' )
                end--;
        }
        return input.Slice( start, end - start );
    }

    /// <summary>
    /// 去除首尾空格
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="trimAll">是否去除首尾所有空格，默认值: false，仅去除首尾各一个空格</param>
    public static ReadOnlySpan<byte> TrimSpace( ReadOnlySpan<byte> input, bool trimAll = false ) {
        int start = 0;
        int end = input.Length;
        if ( trimAll ) {
            while ( start < end && input[start] == Space )
                start++;
            while ( end > start && input[end - 1] == Space )
                end--;
            return input.Slice( start, end - start );
        } else {
            if ( start < end && input[start] == Space )
                start++;
            if ( end > start && input[end - 1] == Space )
                end--;
        }
        return input.Slice( start, end - start );
    }

    #endregion

    #region Trim

    /// <summary>
    /// 去除首尾空白字符（空格、BOM）
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="trimAll">是否去除首尾所有空白字符，默认值: false,仅去除首尾各2个空白字符</param>
    public static ReadOnlySpan<char> Trim( ReadOnlySpan<char> input, bool trimAll = false ) {
        int start = 0;
        int end = input.Length;
        char bom = '\uFEFF';
        if ( trimAll ) {
            while ( start < end ) {
                char c = input[start];
                if ( c != ' ' && c != bom )
                    break;
                start++;
            }
            while ( end > start ) {
                char c = input[end - 1];
                if ( c != ' ' && c != bom )
                    break;
                end--;
            }
            return input.Slice( start, end - start );
        }
        for ( int i = 0; i < 2 && start < end; i++ ) {
            char c = input[start];
            if ( c != ' ' && c != bom )
                break;
            start++;
        }
        for ( int i = 0; i < 2 && end > start; i++ ) {
            char c = input[end - 1];
            if ( c != ' ' && c != bom )
                break;
            end--;
        }
        return input.Slice( start, end - start );
    }

    /// <summary>
    /// 去除首尾空白字符（空格、BOM）
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="trimAll">是否去除首尾所有空白字符，默认值: false,仅去除首尾各2个空白字符</param>
    public static ReadOnlySpan<byte> Trim( ReadOnlySpan<byte> input, bool trimAll = false ) {
        int start = 0;
        int end = input.Length;
        if ( trimAll ) {
            while ( start < end ) {
                if ( input.Length - start >= 3 && input[start] == BomByte1 && input[start + 1] == BomByte2 && input[start + 2] == BomByte3 ) {
                    start += 3;
                    continue;
                }
                if ( input[start] == Space ) {
                    start++;
                    continue;
                }
                break;
            }
            while ( end > start ) {
                if ( end - start >= 3 && input[end - 3] == BomByte1 && input[end - 2] == BomByte2 && input[end - 1] == BomByte3 ) {
                    end -= 3;
                    continue;
                }
                if ( input[end - 1] == Space ) {
                    end--;
                    continue;
                }
                break;
            }
            return input.Slice( start, end - start );
        }
        for ( int i = 0; i < 2 && start < end; i++ ) {
            bool consumed = false;
            if ( input.Length - start >= 3 && input[start] == BomByte1 && input[start + 1] == BomByte2 && input[start + 2] == BomByte3 ) {
                start += 3;
                consumed = true;
            }
            if ( consumed == false && input[start] == Space ) {
                start++;
                consumed = true;
            }
            if ( consumed == false )
                break;
        }
        for ( int i = 0; i < 2 && end > start; i++ ) {
            bool consumed = false;
            if ( end - start >= 3 && input[end - 3] == BomByte1 && input[end - 2] == BomByte2 && input[end - 1] == BomByte3 ) {
                end -= 3;
                consumed = true;
            }
            if ( consumed == false && input[end - 1] == Space ) {
                end--;
                consumed = true;
            }
            if ( consumed == false )
                break;
        }
        return input.Slice( start, end - start );
    }

    #endregion

    #region TrimAll

    /// <summary>
    /// 去除首尾全部空白字符（空格、换行、回车、制表符、BOM）
    /// </summary>
    /// <param name="input">输入值</param>
    public static ReadOnlySpan<char> TrimAll( ReadOnlySpan<char> input ) {
        int start = 0;
        int end = input.Length;
        while ( start < end && IsTrimChar( input[start] ) ) {
            start++;
        }
        while ( end > start && IsTrimChar( input[end - 1] ) ) {
            end--;
        }
        return input.Slice( start, end - start );
    }

    /// <summary>
    /// 是否需要去除的字符
    /// </summary>
    private static bool IsTrimChar( char c ) {
        return c == ' ' || c == '\t' || c == '\n' || c == '\r' || c == '\uFEFF';
    }

    /// <summary>
    /// 去除首尾全部空白字节（空格、换行、回车、制表符、UTF‑8 BOM）
    /// </summary>
    /// <param name="input">输入值</param>
    public static ReadOnlySpan<byte> TrimAll( ReadOnlySpan<byte> input ) {
        int start = 0;
        int end = input.Length;
        while ( start < end ) {
            if ( input.Length - start >= 3 && input[start] == BomByte1 && input[start + 1] == BomByte2 && input[start + 2] == BomByte3 ) {
                start += 3;
                continue;
            }
            if ( IsTrimByte( input[start] ) ) {
                start++;
                continue;
            }
            break;
        }
        while ( end > start ) {
            if ( end - start >= 3 && input[end - 3] == BomByte1 && input[end - 2] == BomByte2 && input[end - 1] == BomByte3 ) {
                end -= 3;
                continue;
            }
            if ( IsTrimByte( input[end - 1] ) ) {
                end--;
                continue;
            }
            break;
        }
        return input.Slice( start, end - start );
    }

    /// <summary>
    /// 是否需要去除的空白字节(空格、换行、回车、制表符)
    /// </summary>
    private static bool IsTrimByte( byte b ) {
        return b == (byte)' ' || b == (byte)'\t' || b == (byte)'\n' || b == (byte)'\r';
    }

    #endregion

    #region Unquote

    /// <summary>
    /// 去除首尾成对的引号(单引号,双引号,反引号)
    /// </summary>
    /// <param name="input">输入值</param>
    public static ReadOnlySpan<char> Unquote( ReadOnlySpan<char> input ) {
        if ( input.Length < 2 )
            return input;
        char first = input[0];
        if ( first != '"' && first != '\'' && first != '`' )
            return input;
        char last = input[^1];
        if ( first == last )
            return input[1..^1];
        return input;
    }

    /// <summary>
    /// 去除首尾成对的引号(单引号,双引号,反引号)
    /// </summary>
    /// <param name="input">输入值</param>
    public static ReadOnlySpan<byte> Unquote( ReadOnlySpan<byte> input ) {
        if ( input.Length < 2 )
            return input;
        byte first = input[0];
        if ( first != DoubleQuote && first != SingleQuote && first != BackQuote )
            return input;
        byte last = input[^1];
        if ( first == last )
            return input.Slice( 1, input.Length - 2 );
        return input;
    }

    #endregion

    #region Clean

    /// <summary>
    /// 清洗字符串
    /// </summary>
    /// <param name="input">输入值</param>
    public static ReadOnlySpan<char> Clean( ReadOnlySpan<char> input ) {
        if ( input.IsEmpty )
            return input;
        // 常见干净输入直接返回,省去 Trim/Unquote 的边界循环
        if ( IsCleanChar( input[0] ) == false && IsCleanChar( input[^1] ) == false )
            return input;
        input = Trim( input, true );
        return Unquote( input );
    }

    /// <summary>
    /// 是否需要在清洗阶段处理的边界字符
    /// </summary>
    private static bool IsCleanChar( char c ) {
        return c == ' ' || c == '\uFEFF' || c == '"' || c == '\'' || c == '`';
    }

    /// <summary>
    /// 清洗字节流
    /// </summary>
    /// <param name="input">输入值</param>
    public static ReadOnlySpan<byte> Clean( ReadOnlySpan<byte> input ) {
        input = Trim( input, true );
        return Unquote( input );
    } 

    #endregion
}
