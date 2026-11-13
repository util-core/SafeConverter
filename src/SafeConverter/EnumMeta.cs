namespace SafeConverter;

/// <summary>
/// 枚举元数据缓存,每枚举类型一份;目录版本变化时自动刷新,保证最后注册生效
/// </summary>
/// <typeparam name="T">枚举类型</typeparam>
public static class EnumMeta<T> {
    /// <summary>
    /// 与目录版本绑定的元数据快照
    /// </summary>
    private sealed class MetaHolder {
        internal MetaHolder( IEnumMeta meta, IEnumMeta<T> typedMeta, int version ) {
            Meta = meta;
            TypedMeta = typedMeta;
            Version = version;
        }

        /// <summary>
        /// 非强类型元数据
        /// </summary>
        internal IEnumMeta Meta { get; }

        /// <summary>
        /// 强类型元数据
        /// </summary>
        internal IEnumMeta<T> TypedMeta { get; }

        /// <summary>
        /// 快照对应的目录版本
        /// </summary>
        internal int Version { get; }
    }

    private static MetaHolder _holder;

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
    private static MetaHolder GetHolder() {
        MetaHolder holder = Volatile.Read( ref _holder );
        int version = EnumMetaCatalog.Version;
        if( holder != null && holder.Version == version )
            return holder;
        IEnumMeta meta = EnumMetaCatalog.GetMeta( TypeMeta<T>.UnderlyingType );
        var updated = new MetaHolder( meta, meta as IEnumMeta<T>, version );
        Volatile.Write( ref _holder, updated );
        return updated;
    }
}
