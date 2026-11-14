using SafeConverter.Enums;

namespace SafeConverter.Sample.Samples;

/// <summary>
/// 示例枚举手动元数据
/// </summary>
public sealed class SampleColorMeta : IEnumMeta, IEnumMeta<SampleColor> {

    #region 字段

    /// <summary>
    /// 名称到原始值映射
    /// </summary>
    private readonly Dictionary<string, Int128> _nameToValue = new( StringComparer.OrdinalIgnoreCase ) {
        ["Red"] = 1,
        ["Green"] = 2
    };

    /// <summary>
    /// 原始值到名称映射
    /// </summary>
    private readonly Dictionary<Int128, string> _valueToName = new() {
        [1] = "Red",
        [2] = "Green"
    };

    #endregion

    #region 属性

    /// <inheritdoc/>
    public Type DataType => typeof( int );

    /// <inheritdoc/>
    public bool IsFlags => false;

    /// <inheritdoc/>
    public IReadOnlyDictionary<string, Int128> NameToValueMap => _nameToValue;

    /// <inheritdoc/>
    public IReadOnlyDictionary<Int128, string> ValueToNameMap => _valueToName;

    /// <inheritdoc/>
    public IReadOnlyDictionary<Int128, string> ValueToDescriptionMap => _valueToName;

    #endregion

    #region TryParse

    /// <inheritdoc/>
    public bool TryParse( ReadOnlySpan<char> input, out Int128 value ) {
        value = default;
        if( Int128.TryParse( input, NumberStyles.Integer, CultureInfo.InvariantCulture, out value ) )
            return true;
        return _nameToValue.TryGetValue( input.ToString(), out value );
    }

    /// <inheritdoc/>
    public bool TryParse( ReadOnlySpan<char> input, out SampleColor value ) {
        value = default;
        if( _nameToValue.TryGetValue( input.ToString(), out Int128 raw ) ) {
            value = (SampleColor)(int)raw;
            return true;
        }
        return false;
    }

    #endregion
}
