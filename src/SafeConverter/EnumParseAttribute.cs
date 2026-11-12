namespace SafeConverter;

/// <summary>
/// 源生成枚举解析入口标记,标记的方法调用点会被生成器收集枚举类型
/// </summary>
[AttributeUsage( AttributeTargets.Method, Inherited = true )]
public sealed class EnumParseAttribute : Attribute {
}
