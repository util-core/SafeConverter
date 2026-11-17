namespace SafeConverter.Internal;

/// <summary>
/// decimal 简单文本快路径状态
/// </summary>
internal enum DecimalParseStatus {
    /// <summary>
    /// 解析成功
    /// </summary>
    Success,
    /// <summary>
    /// 需要回退
    /// </summary>
    Fallback,
    /// <summary>
    /// 确定性非法,无需回退 BCL
    /// </summary>
    Invalid,
}
