namespace SafeConverter;

/// <summary>
/// 枚举解析器,零抛错:未注册元数据时解析失败返回 false,不做反射回退
/// </summary>
public static class EnumParser {
    /// <summary>
    /// UTF-8 名称输入的硬上限,超过该长度直接拒绝,避免内存放大
    /// </summary>
    private const int MaxInputBytes = 64 * 1024;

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
    /// <param name="result">解析结果</param>
    [EnumParse]
    public static bool TryParse<T>( ReadOnlySpan<byte> input, out T result ) {
        result = default;
        if( input.Length > MaxInputBytes )
            return false;
        input = SpanCleaner.Clean( input );
        if( input.IsEmpty || TypeMeta<T>.IsEnum == false )
            return false;
        var meta = EnumMeta<T>.Meta;
        var typed = EnumMeta<T>.TypedMeta;
        if( meta == null || typed == null )
            return false;
        if( typed is IUtf8EnumMeta<T> utf8 && utf8.TryParseName( input, out T parsed ) ) {
            result = parsed;
            return true;
        }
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
    /// 解析枚举,依赖源生成或手动注册的枚举元数据
    /// </summary>
    /// <typeparam name="T">枚举类型</typeparam>
    /// <param name="value">枚举字符串</param>
    /// <param name="result">解析结果</param>
    [EnumParse]
    public static bool TryParse<T>( ReadOnlySpan<char> value, out T result ) {
        result = default;
        value = SpanCleaner.Clean( value );
        if( value.IsEmpty || TypeMeta<T>.IsEnum == false )
            return false;
        var meta = EnumMeta<T>.Meta;
        var typed = EnumMeta<T>.TypedMeta;
        if( meta == null || typed == null )
            return false;
        if( typed is INameEnumMeta<T> lookup && lookup.TryParseName( value, out T named ) ) {
            result = named;
            return true;
        }
        if( typed.TryParse( value, out T parsed ) == false )
            return false;
        // 非 Flags 枚举始终校验原始值是否已定义;Flags 的纯数字/符号/逗号/空白输入
        // 需要额外校验(名称组合与名称均由 Enum.TryParse 保证成员存在,已定义位组合合法)
        if( meta.IsFlags == false || meta.DataType != typeof( int ) || NeedsDefinitionCheck( value ) ) {
            Int128? rawValue = EnumHelper.GetRawValue( parsed );
            if( rawValue.HasValue == false || EnumHelper.IsDefinedValue( meta, rawValue.Value ) == false )
                return false;
        }
        result = parsed;
        return true;
    }

    /// <summary>
    /// 是否需要值映射校验(纯数字、带符号、逗号分隔与空白输入需要)
    /// </summary>
    private static bool NeedsDefinitionCheck( ReadOnlySpan<char> value ) {
        for( int i = 0; i < value.Length; i++ ) {
            char c = value[i];
            if( char.IsDigit( c ) || c == '-' || c == '+' || c == ',' || char.IsWhiteSpace( c ) )
                continue;
            return false;
        }
        return true;
    }
}
