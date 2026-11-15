namespace SafeConverter.Enums;

/// <summary>
/// 枚举解析器缓存
/// </summary>
/// <typeparam name="T">枚举类型</typeparam>
public static class EnumResolver<T> {
    /// <summary>
    /// 解析器快照,首次访问时从目录读取后固化
    /// </summary>
    private static EnumResolverHolder<T> _holder;

    /// <summary>
    /// 枚举解析器,未注册时为 null
    /// </summary>
    public static IEnumResolver Meta => GetHolder().Meta;

    /// <summary>
    /// 获取解析器快照,首次访问时从目录读取并缓存
    /// </summary>
    private static EnumResolverHolder<T> GetHolder() {
        EnumResolverHolder<T> holder = Volatile.Read( ref _holder );
        if( holder != null )
            return holder;
        IEnumResolver meta = EnumResolverCatalog.GetMeta( TypeMeta<T>.UnderlyingType );
        var updated = new EnumResolverHolder<T>( meta );
        Volatile.Write( ref _holder, updated );
        return updated;
    }
}
