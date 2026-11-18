namespace SafeConverter;

/// <summary>
/// 时间跨度解析器,支持简易时长格式,如 10s、50ms、1h30m、1.5d
/// </summary>
public static class TimeSpanParser {
    /// <summary>
    /// 解析时间跨度
    /// </summary>
    /// <param name="input">输入值,支持 d/h/m/s/ms 单位,范例: 10s、50ms、1h30m、1.5h、-30s</param>
    /// <param name="result">解析结果</param>
    public static bool TryParse( ReadOnlySpan<byte> input, out TimeSpan result ) {
        return DurationTextParser.TryParse( input, out result );
    }

    /// <summary>
    /// 解析时间跨度
    /// </summary>
    /// <param name="input">输入值,支持 d/h/m/s/ms 单位,范例: 10s、50ms、1h30m、1.5h、-30s</param>
    /// <param name="result">解析结果</param>
    public static bool TryParse( ReadOnlySpan<char> input, out TimeSpan result ) {
        return DurationTextParser.TryParse( input, out result );
    }
}
