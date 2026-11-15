namespace SafeConverter.Generators.Internal;

/// <summary>
/// 枚举解析器编译阶段管线结果
/// </summary>
/// <param name="Infos">编译单元收集的枚举信息集合</param>
/// <param name="Patterns">程序集级特性声明的忽略模式</param>
internal sealed record EnumResolverPipeline( EnumInfoCollection Infos, EnumResolverIgnoreFilter.IgnorePatterns Patterns );
