using SafeConverter;

namespace SafeConverter.Sample.Samples;

/// <summary>
/// 自定义枚举解析入口示例,展示 [EnumParse] 标记泛型方法以收集调用点传入的枚举类型
/// </summary>
public static class SampleParseEntry {

    #region TryParse

    /// <summary>
    /// 解析枚举文本
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="text">文本</param>
    /// <param name="result">解析结果</param>
    [EnumParse]
    public static bool TryParse<TEnum>( string text, out TEnum result ) {
        return EnumParser.TryParse<TEnum>( text.AsSpan(), out result );
    }

    #endregion

}
