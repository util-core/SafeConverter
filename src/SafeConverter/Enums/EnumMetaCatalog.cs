namespace SafeConverter.Enums;

/// <summary>
/// 枚举元数据目录
/// </summary>
public static class EnumMetaCatalog {
    /// <summary>
    /// 枚举类型到枚举元数据的映射,支持并发读写
    /// </summary>
    private static readonly ConcurrentDictionary<Type, IEnumMeta> _meta = new();

    /// <summary>
    /// 元数据版本号,每次成功注册后递增,供泛型缓存失效
    /// </summary>
    private static int _version;

    /// <summary>
    /// 当前元数据版本号
    /// </summary>
    internal static int Version => Volatile.Read( ref _version );

    /// <summary>
    /// 获取枚举元数据
    /// </summary>
    /// <param name="enumType">枚举类型,允许可空枚举类型</param>
    public static IEnumMeta GetMeta( Type enumType ) {
        Type realType = ToEnumType( enumType );
        return realType != null && _meta.TryGetValue( realType, out var meta ) ? meta : null;
    }

    /// <summary>
    /// 添加枚举元数据,重复注册时以最后一次为准
    /// </summary>
    /// <param name="enumType">枚举类型,允许可空枚举类型</param>
    /// <param name="meta">枚举元数据</param>
    /// <exception cref="ArgumentException">类型不是枚举或元数据底层类型与枚举不一致</exception>
    public static void Add( Type enumType, IEnumMeta meta ) {
        if( enumType == null || meta == null )
            return;
        Type realType = Validate( enumType, meta );
        _meta[realType] = meta;
        Interlocked.Increment( ref _version );
    }

    /// <summary>
    /// 仅在枚举类型尚未注册时添加元数据,不校验已存在项,不覆盖已有元数据
    /// </summary>
    /// <param name="enumType">枚举类型,允许可空枚举类型</param>
    /// <param name="meta">枚举元数据</param>
    /// <returns>添加成功返回 true;参数非法或已存在返回 false</returns>
    public static bool TryAdd( Type enumType, IEnumMeta meta ) {
        if( enumType == null || meta == null )
            return false;
        Type realType;
        try {
            realType = Validate( enumType, meta );
        }
        catch( ArgumentException ) {
            return false;
        }
        if( _meta.TryAdd( realType, meta ) == false )
            return false;
        Interlocked.Increment( ref _version );
        return true;
    }

    /// <summary>
    /// 规范化并校验枚举类型与元数据
    /// </summary>
    private static Type Validate( Type enumType, IEnumMeta meta ) {
        Type realType = ToEnumType( enumType );
        if( realType == null )
            throw new ArgumentException( $"{enumType} 不是枚举类型", nameof( enumType ) );
        Type underlyingType = Enum.GetUnderlyingType( realType );
        if( meta.DataType != underlyingType )
            throw new ArgumentException(
                $"{realType} 的底层类型为 {underlyingType},但元数据 DataType 为 {meta.DataType ?? typeof( void )}",
                nameof( meta ) );
        return realType;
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
}
