namespace SafeConverter.Internal;

/// <summary>
/// 纯 ASCII 数字文本快速解析
/// </summary>
internal static class AsciiNumberParser {
    private const ulong MaxBeforeScale = 1844674407370955161UL;
    private const char DotChar = '.';
    private const byte DotByte = (byte)'.';

    /// <summary>
    /// 尝试把纯数字文本解析为不超过指定上限的无符号整数
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="max">允许的最大值</param>
    /// <param name="result">解析结果</param>
    public static bool TryParse( ReadOnlySpan<char> value, ulong max, out ulong result ) {
        result = 0;
        if( value.IsEmpty )
            return false;
        ulong accumulator = 0;
        for( int i = 0; i < value.Length; i++ ) {
            uint digit = (uint)( value[i] - '0' );
            if( digit > 9 )
                return false;
            if( accumulator > MaxBeforeScale )
                return false;
            ulong scaled = accumulator * 10;
            if( scaled > ulong.MaxValue - digit )
                return false;
            accumulator = scaled + digit;
        }
        if( accumulator > max )
            return false;
        result = accumulator;
        return true;
    }

    /// <summary>
    /// 尝试把纯数字 UTF-8 文本解析为不超过指定上限的无符号整数
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="max">允许的最大值</param>
    /// <param name="result">解析结果</param>
    public static bool TryParse( ReadOnlySpan<byte> value, ulong max, out ulong result ) {
        result = 0;
        if( value.IsEmpty )
            return false;
        ulong accumulator = 0;
        for( int i = 0; i < value.Length; i++ ) {
            uint digit = (uint)( value[i] - (byte)'0' );
            if( digit > 9 )
                return false;
            if( accumulator > MaxBeforeScale )
                return false;
            ulong scaled = accumulator * 10;
            if( scaled > ulong.MaxValue - digit )
                return false;
            accumulator = scaled + digit;
        }
        if( accumulator > max )
            return false;
        result = accumulator;
        return true;
    }

    /// <summary>
    /// 尝试取唯一小数点之前的整数部分
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="integer">小数点之前的片段</param>
    public static bool TryGetIntegerPart( ReadOnlySpan<char> value, out ReadOnlySpan<char> integer ) {
        int dotIndex = value.IndexOf( DotChar );
        if( dotIndex < 0 || value.Slice( dotIndex + 1 ).IndexOf( DotChar ) >= 0 ) {
            integer = default;
            return false;
        }
        ReadOnlySpan<char> fraction = value.Slice( dotIndex + 1 );
        foreach( char c in fraction ) {
            if( (uint)( c - '0' ) > 9 ) {
                integer = default;
                return false;
            }
        }
        integer = value.Slice( 0, dotIndex );
        return true;
    }

    /// <summary>
    /// 尝试取唯一小数点之前的 UTF-8 整数部分
    /// </summary>
    /// <param name="value">输入文本</param>
    /// <param name="integer">小数点之前的片段</param>
    public static bool TryGetIntegerPart( ReadOnlySpan<byte> value, out ReadOnlySpan<byte> integer ) {
        int dotIndex = value.IndexOf( DotByte );
        if( dotIndex < 0 || value.Slice( dotIndex + 1 ).IndexOf( DotByte ) >= 0 ) {
            integer = default;
            return false;
        }
        ReadOnlySpan<byte> fraction = value.Slice( dotIndex + 1 );
        foreach( byte b in fraction ) {
            if( (uint)( b - (byte)'0' ) > 9 ) {
                integer = default;
                return false;
            }
        }
        integer = value.Slice( 0, dotIndex );
        return true;
    }
}
