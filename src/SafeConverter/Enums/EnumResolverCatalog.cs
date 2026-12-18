namespace SafeConverter.Enums;

/// <summary>
/// 枚举解析器目录
/// </summary>
public static class EnumResolverCatalog {
    /// <summary>
    /// 枚举类型到枚举解析器的映射
    /// </summary>
    private static readonly ConcurrentDictionary<Type, IEnumResolver> _resolvers = new();

    /// <summary>
    /// 获取枚举解析器
    /// </summary>
    /// <param name="enumType">枚举类型</param>
    public static IEnumResolver GetResolver( Type enumType ) {
        Type realType = ToEnumType( enumType );
        return realType != null && _resolvers.TryGetValue( realType, out var resolver ) ? resolver : null;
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
    /// 注册枚举解析器
    /// </summary>
    /// <param name="enumType">枚举类型</param>
    /// <param name="resolver">枚举解析器</param>
    public static void Add( Type enumType, IEnumResolver resolver ) {
        if( enumType == null || resolver == null )
            return;
        Type realType = Validate( enumType );
        if( ImplementsResolver( resolver.GetType(), realType ) == false )
            throw new ArgumentException( $"{resolver.GetType()} 不是枚举类型 {realType} 的解析器", nameof( resolver ) );
        _resolvers[realType] = resolver;
    }

    /// <summary>
    /// 校验枚举类型
    /// </summary>
    private static Type Validate( Type enumType ) {
        Type realType = ToEnumType( enumType );
        if( realType == null )
            throw new ArgumentException( $"{enumType} 不是枚举类型", nameof( enumType ) );
        return realType;
    }

    /// <summary>
    /// 判断解析器类型是否实现指定枚举的泛型解析接口
    /// </summary>
    [System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage( "Trimming", "IL2070", Justification = "解析器由生成代码实例化，接口元数据随实现类型保留" )]
    private static bool ImplementsResolver( Type resolverType, Type enumType ) {
        foreach( Type interfaceType in resolverType.GetInterfaces() ) {
            if( interfaceType.IsGenericType
                && interfaceType.GetGenericTypeDefinition() == typeof( IEnumResolver<> )
                && interfaceType.GetGenericArguments()[0] == enumType )
                return true;
        }
        return false;
    }
}
