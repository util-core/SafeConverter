namespace SafeConverter.Internal;

/// <summary>
/// 时间文本解析状态
/// </summary>
internal enum TimeParseStatus {
    /// <summary>
    /// 解析成功
    /// </summary>
    Success,
    /// <summary>
    /// 结构匹配但分量非法,无需回退通用解析
    /// </summary>
    Invalid,
    /// <summary>
    /// 不属于固定时间结构,交由通用解析处理
    /// </summary>
    Unsupported,
}
