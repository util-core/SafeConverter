namespace SafeConverter;

/// <summary>
/// 枚举解析入口标记
/// </summary>
[AttributeUsage( AttributeTargets.Method, Inherited = true )]
public sealed class EnumParseAttribute : Attribute {
}
