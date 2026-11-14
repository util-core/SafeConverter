namespace SafeConverter.Enums;

/// <summary>
/// 枚举元数据缓存
/// </summary>
/// <typeparam name="T">枚举类型</typeparam>
public static class EnumMeta<T> {
    /// <summary>
    /// 当前元数据快照,与目录版本绑定,版本变化时整体替换
    /// </summary>
    private static EnumMetaHolder<T> _holder;

    /// <summary>
    /// 枚举元数据,未注册时为 null
    /// </summary>
    public static IEnumMeta Meta => GetHolder().Meta;

    /// <summary>
    /// 强类型枚举元数据,未注册或类型不匹配时为 null
    /// </summary>
    public static IEnumMeta<T> TypedMeta => GetHolder().TypedMeta;

    /// <summary>
    /// 获取与当前目录版本一致的元数据快照
    /// </summary>
    private static EnumMetaHolder<T> GetHolder() {
        EnumMetaHolder<T> holder = Volatile.Read( ref _holder );
        int version = EnumMetaCatalog.Version;
        if( holder != null && holder.Version == version )
            return holder;
        IEnumMeta meta = EnumMetaCatalog.GetMeta( TypeMeta<T>.UnderlyingType );
        var updated = new EnumMetaHolder<T>( meta, meta as IEnumMeta<T>, version );
        Volatile.Write( ref _holder, updated );
        return updated;
    }
}
