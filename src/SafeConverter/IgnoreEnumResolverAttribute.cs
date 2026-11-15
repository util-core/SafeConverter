namespace SafeConverter;

/// <summary>
/// 忽略生成枚举解析器
/// </summary>
[AttributeUsage( AttributeTargets.Assembly, AllowMultiple = true )]
public sealed class IgnoreEnumResolverAttribute : Attribute {
    /// <summary>
    /// 初始化忽略生成枚举解析器
    /// </summary>
    public IgnoreEnumResolverAttribute() {
    }

    /// <summary>
    /// 初始化忽略生成枚举解析器
    /// </summary>
    /// <param name="enumType">枚举类型</param>
    public IgnoreEnumResolverAttribute( Type enumType ) {
        EnumType = enumType;
    }

    /// <summary>
    /// 初始化忽略生成枚举解析器
    /// </summary>
    /// <param name="fullName">枚举全名,支持*通配符</param>
    public IgnoreEnumResolverAttribute( string fullName ) {
        FullName = fullName;
    }

    /// <summary>
    /// 枚举类型
    /// </summary>
    public Type EnumType { get; set; }

    /// <summary>
    /// 枚举全名,支持*通配符
    /// </summary>
    public string FullName { get; set; }

    /// <summary>
    /// 枚举所属程序集名,支持*通配符
    /// </summary>
    public string AssemblyName { get; set; }
}
