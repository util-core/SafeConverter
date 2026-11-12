namespace SafeConverter;

/// <summary>
/// 枚举解析器,零抛错:未注册元数据时解析失败返回 false,不做反射回退
/// </summary>
public static class EnumParser {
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
        if( input.IsEmpty || TypeMeta<T>.IsEnum == false )
            return false;
        var parser = EnumMeta<T>.Parser;
        if( parser == null )
            return false;
        int maxCharCount = input.Length;
        Span<char> charBuffer = maxCharCount <= 256 ? stackalloc char[maxCharCount] : new char[maxCharCount];
        int written = Encoding.UTF8.GetChars( input, charBuffer );
        return TryParse( charBuffer.Slice( 0, written ), out result );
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
        if( value.IsEmpty || TypeMeta<T>.IsEnum == false )
            return false;
        var meta = EnumMeta<T>.Meta;
        var typed = EnumMeta<T>.TypedMeta;
        if( meta == null || typed == null )
            return false;
        if( typed.TryParse( value, out T parsed ) == false )
            return false;
        // int 底层枚举的名称由 TryParse 自身保证已定义;仅数字/符号/逗号输入,
        // 或非 int 底层(值映射以 int 为键,可能溢出)需要值映射校验
        if( meta.DataType != typeof( int ) || NeedsDefinitionCheck( value ) ) {
            int? intValue = meta.DataType == typeof( int ) && TypeMeta<T>.IsNullable == false
                ? GenericTypeConverter.To<T, int>( parsed )
                : EnumHelper.GetValue( parsed );
            if( intValue.HasValue == false || meta.ValueToNameMap.ContainsKey( intValue.Value ) == false )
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
