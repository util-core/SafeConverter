namespace SafeConverter;

/// <summary>
/// 忽略生成枚举元数据
/// </summary>
[AttributeUsage( AttributeTargets.Assembly, AllowMultiple = true )]
public sealed class IgnoreEnumMetaAttribute : Attribute {
    /// <summary>
    /// 初始化忽略生成枚举元数据
    /// </summary>
    public IgnoreEnumMetaAttribute() {
    }

    /// <summary>
    /// 初始化忽略生成枚举元数据
    /// </summary>
    /// <param name="enumType">枚举类型</param>
    public IgnoreEnumMetaAttribute( Type enumType ) {
        EnumType = enumType;
    }

    /// <summary>
    /// 初始化忽略生成枚举元数据
    /// </summary>
    /// <param name="fullName">枚举全名,支持*通配符</param>
    public IgnoreEnumMetaAttribute( string fullName ) {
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
