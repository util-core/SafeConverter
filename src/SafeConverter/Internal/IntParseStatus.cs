namespace SafeConverter.Internal;

/// <summary>
/// int 快速解析状态
/// </summary>
internal enum IntParseStatus {
    /// <summary>
    /// 非纯数字结构,需要回退解析
    /// </summary>
    NotNumeric = 0,
    /// <summary>
    /// 数值越界
    /// </summary>
    Overflow = 1,
    /// <summary>
    /// 解析成功
    /// </summary>
    Success = 2,
    /// <summary>
    /// 含千分位分隔符,需要尝试千分位快路径
    /// </summary>
    Grouped = 3,
    /// <summary>
    /// 结构非法,回退解析也必然失败
    /// </summary>
    Invalid = 4,
}
