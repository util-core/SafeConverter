using SafeConverter.Enums;

namespace SafeConverter;

/// <summary>
/// 手动 Flags 元数据
/// </summary>
internal sealed class ManualFlagsMeta : IEnumMeta {
    /// <inheritdoc/>
    public Type DataType => typeof( int );
    /// <inheritdoc/>
    public bool IsFlags => true;
    /// <inheritdoc/>
    public IReadOnlyDictionary<string, Int128> NameToValueMap { get; } = new Dictionary<string, Int128>( StringComparer.OrdinalIgnoreCase ) {
        ["A"] = 1,
        ["B"] = 2
    };
    /// <inheritdoc/>
    public IReadOnlyDictionary<Int128, string> ValueToNameMap { get; } = new Dictionary<Int128, string> {
        [1] = "A",
        [2] = "B"
    };
    /// <inheritdoc/>
    public IReadOnlyDictionary<Int128, string> ValueToDescriptionMap { get; } = new Dictionary<Int128, string> {
        [1] = "A",
        [2] = "B"
    };

    /// <inheritdoc/>
    public bool TryParse( ReadOnlySpan<char> input, out Int128 value ) {
        return Int128.TryParse( input, NumberStyles.Integer, CultureInfo.InvariantCulture, out value );
    }
}
