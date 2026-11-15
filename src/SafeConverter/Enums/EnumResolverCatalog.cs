namespace SafeConverter.Enums;

/// <summary>
/// 枚举解析器目录
/// </summary>
public static class EnumResolverCatalog {
    /// <summary>
    /// 枚举类型到枚举解析器的映射
    /// </summary>
    private static readonly ConcurrentDictionary<Type, IEnumResolver> _meta = new();

    /// <summary>
    /// 获取枚举解析器
    /// </summary>
    /// <param name="enumType">枚举类型,允许可空枚举类型</param>
    public static IEnumResolver GetMeta( Type enumType ) {
        Type realType = ToEnumType( enumType );
        return realType != null && _meta.TryGetValue( realType, out var meta ) ? meta : null;
    }

    /// <summary>
    /// 去除可空包装并验证枚举类型
    /// </summary>
    private static Type ToEnumType( Type enumType ) {
        if( enumType == null )
            return null;
        Type realType = Nullable.GetUnderlyingType( enumType ) ?? enumType;
        return realType.IsEnum ? realType : null;
    }

    /// <summary>
    /// 供源生成的模块初始化器注册枚举解析器,重复注册以最后一次为准
    /// </summary>
    /// <param name="enumType">枚举类型,允许可空枚举类型</param>
    /// <param name="meta">枚举解析器</param>
    /// <exception cref="ArgumentException">类型不是枚举</exception>
    public static void Add( Type enumType, IEnumResolver meta ) {
        if( enumType == null || meta == null )
            return;
        Type realType = Validate( enumType );
        _meta[realType] = meta;
    }

    /// <summary>
    /// 规范化并校验枚举类型
    /// </summary>
    private static Type Validate( Type enumType ) {
        Type realType = ToEnumType( enumType );
        if( realType == null )
            throw new ArgumentException( $"{enumType} 不是枚举类型", nameof( enumType ) );
        return realType;
    }
}
