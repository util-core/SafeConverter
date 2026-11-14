namespace SafeConverter.Generators.Internal;

/// <summary>
/// 枚举元数据生成产物名称
/// </summary>
internal static class EnumMetaNames {
    /// <summary>
    /// 生成产物命名空间
    /// </summary>
    internal const string GeneratedNamespace = "SafeConverter.Internal.Generated";
    /// <summary>
    /// 枚举元数据初始化器类名
    /// </summary>
    internal const string InitializerClass = "EnumMetaGeneratedInitializer";
    /// <summary>
    /// 枚举元数据接口全名,未引用该接口时不生成
    /// </summary>
    internal const string EnumMetaInterface = "SafeConverter.Enums.IEnumMeta";
    /// <summary>
    /// 枚举元数据目录全名
    /// </summary>
    internal const string Catalog = "SafeConverter.Enums.EnumMetaCatalog";
    /// <summary>
    /// 枚举成员描述特性全名
    /// </summary>
    internal const string DescriptionAttribute = "System.ComponentModel.DescriptionAttribute";
    /// <summary>
    /// 枚举解析入口特性全名
    /// </summary>
    internal const string EnumParseAttribute = "SafeConverter.EnumParseAttribute";
    /// <summary>
    /// 忽略特性全名
    /// </summary>
    internal const string IgnoreAttribute = "SafeConverter.IgnoreEnumMetaAttribute";
    /// <summary>
    /// 产物导入的命名空间清单,显式导入以保证产物不依赖消费方的 global using
    /// </summary>
    internal static readonly string[] ImportNamespaces = new[] {
        "System",
        "System.Collections.Generic",
        "System.Runtime.CompilerServices",
        "SafeConverter",
    };
}
