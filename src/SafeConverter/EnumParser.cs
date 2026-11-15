namespace SafeConverter;

/// <summary>
/// 枚举解析器
/// </summary>
public static class EnumParser {
    /// <summary>
    /// UTF-8 名称输入的硬上限,超过该长度直接拒绝,避免内存放大
    /// </summary>
    internal const int MaxInputBytes = 64 * 1024;

    /// <summary>
    /// 栈上字符缓冲区上限,超过后使用 ArrayPool
    /// </summary>
    private const int StackAllocThreshold = 256;

    /// <summary>
    /// 解析枚举
    /// </summary>
    /// <typeparam name="T">枚举类型</typeparam>
    /// <param name="input">输入值</param>
    [EnumParse]
    public static T Parse<T>( ReadOnlySpan<byte> input ) {
        if( TryParse( input, out T result ) )
            return result;
        return default;
    }

    /// <summary>
    /// 解析枚举
    /// </summary>
    /// <typeparam name="T">枚举类型</typeparam>
    /// <param name="input">输入值</param>
    /// <param name="result">枚举实例</param>
    [EnumParse]
    public static bool TryParse<T>( ReadOnlySpan<byte> input, out T result ) {
        result = default;
        if( input.Length > MaxInputBytes )
            return false;
        input = SpanCleaner.Clean( input );
        if( input.IsEmpty || TypeMeta<T>.IsEnum == false )
            return false;
        var meta = EnumResolver<T>.Meta;
        if( meta == null )
            return false;
        if( meta is IEnumUtf8NameLookup<T> utf8 && utf8.TryParseByName( input, out T parsed ) ) {
            result = parsed;
            return true;
        }
        if( TryParseNumericValue( input, out Int128 fastValue ) && EnumHelper.TryParseRaw( fastValue, out result ) )
            return true;
        // 快路径未命中:hex、Flags 组合、大小写变体、非 ASCII 名称转码走 char 域全语义
        int maxCharCount = input.Length;
        if( maxCharCount <= StackAllocThreshold ) {
            Span<char> charBuffer = stackalloc char[maxCharCount];
            int written = Encoding.UTF8.GetChars( input, charBuffer );
            return TryParse( charBuffer.Slice( 0, written ), out result );
        }
        char[] poolBuffer = ArrayPool<char>.Shared.Rent( maxCharCount );
        try {
            Span<char> charBuffer = poolBuffer.AsSpan();
            int written = Encoding.UTF8.GetChars( input, charBuffer );
            return TryParse( charBuffer.Slice( 0, written ), out result );
        }
        finally {
            ArrayPool<char>.Shared.Return( poolBuffer );
        }
    }

    /// <summary>
    /// 解析纯十进制整数,非纯整数返回 false
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="value">枚举值</param>
    internal static bool TryParseNumericValue( ReadOnlySpan<byte> input, out Int128 value ) {
        if( input[0] == (byte)'-' ) {
            if( Utf8Parser.TryParse( input, out long signed, out int consumedSigned ) == false || consumedSigned != input.Length ) {
                value = default;
                return false;
            }
            value = signed;
            return true;
        }
        if( Utf8Parser.TryParse( input, out ulong unsigned, out int consumedUnsigned ) == false || consumedUnsigned != input.Length ) {
            value = default;
            return false;
        }
        value = unsigned;
        return true;
    }

    /// <summary>
    /// 解析枚举
    /// </summary>
    /// <typeparam name="T">枚举类型</typeparam>
    /// <param name="value">枚举字符串</param>
    [EnumParse]
    public static T Parse<T>( ReadOnlySpan<char> value ) {
        if( TryParse( value, out T result ) )
            return result;
        return default;
    }

    /// <summary>
    /// 解析枚举,依赖源生成的枚举解析器
    /// </summary>
    /// <typeparam name="T">枚举类型</typeparam>
    /// <param name="value">枚举字符串</param>
    /// <param name="result">枚举实例</param>
    [EnumParse]
    public static bool TryParse<T>( ReadOnlySpan<char> value, out T result ) {
        result = default;
        value = SpanCleaner.Clean( value );
        if( value.IsEmpty || TypeMeta<T>.IsEnum == false )
            return false;
        var meta = EnumResolver<T>.Meta;
        if( meta == null )
            return false;
        if( meta is IEnumNameLookup<T> lookup && lookup.TryParseByName( value, out T named ) ) {
            result = named;
            return true;
        }
        if( meta.TryParseValue( value, out Int128 value128 ) == false )
            return false;
        // 名称未命中时 TryParseValue 走 BCL 数字语义,未定义值由 TryParseRaw 内部校验
        return EnumHelper.TryParseRaw( value128, out result );
    }
}
