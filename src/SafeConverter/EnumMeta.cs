namespace SafeConverter;

/// <summary>
/// 枚举元数据缓存,每枚举类型一份,静态构造一次固化,不追踪晚注册
/// </summary>
/// <typeparam name="T">枚举类型</typeparam>
public static class EnumMeta<T> {
    /// <summary>
    /// 枚举元数据,未注册时为 null
    /// </summary>
    public static readonly IEnumMeta Meta = EnumMetaCatalog.GetMeta( TypeMeta<T>.UnderlyingType );
    /// <summary>
    /// 强类型枚举元数据,未注册或类型不匹配时为 null
    /// </summary>
    public static readonly IEnumMeta<T> TypedMeta = Meta as IEnumMeta<T>;
    /// <summary>
    /// 枚举解析器委托,由元数据工厂创建,未注册元数据时为 null
    /// </summary>
    public static readonly Func<ReadOnlySpan<char>, (bool Success, T Value)> Parser = CreateParser( Meta );

    /// <summary>
    /// 创建枚举解析器委托
    /// </summary>
    private static Func<ReadOnlySpan<char>, (bool Success, T Value)> CreateParser( IEnumMeta meta ) {
        if( meta is not IEnumMeta<T> typed )
            return null;
        return span => typed.TryParse( span, out var value ) ? ( true, value ) : ( false, default );
    }
}
