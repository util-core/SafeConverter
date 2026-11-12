namespace SafeConverter.Generators.Internal;

/// <summary>
/// 枚举成员,record语义用于增量缓存比较
/// </summary>
internal readonly record struct EnumMember( string Name, string Description, object Value );
