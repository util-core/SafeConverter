using SafeConverter.Enums;

[assembly: IgnoreEnumResolver( typeof( SafeConverter.Sample.Samples.SampleCustomResolverEnum ) )]

namespace SafeConverter.Sample.Samples;

/// <summary>
/// 自定义解析器示例枚举,按类型忽略源生成,仅由手工注册的 SampleCustomEnumResolver 提供解析
/// </summary>
public enum SampleCustomResolverEnum {
    /// <summary>
    /// 甲
    /// </summary>
    Alpha = 10,
    /// <summary>
    /// 乙
    /// </summary>
    Beta = 20
}

/// <summary>
/// SampleCustomResolverEnum 手工解析器,验证 EnumResolverCatalog.Add 注册与解析路由
/// </summary>
public sealed class SampleCustomEnumResolver : IEnumResolver<SampleCustomResolverEnum> {

    #region 字段

    /// <summary>
    /// 解析器实例
    /// </summary>
    public static readonly SampleCustomEnumResolver Instance = new();

    /// <summary>
    /// Alpha 成员值
    /// </summary>
    private const int AlphaValue = 10;

    /// <summary>
    /// Beta 成员值
    /// </summary>
    private const int BetaValue = 20;

    /// <summary>
    /// 枚举项列表
    /// </summary>
    private static readonly EnumItem[] _items = [
        new EnumItem( "Alpha", AlphaValue, "自定义甲" ),
        new EnumItem( "Beta", BetaValue, "自定义乙" )
    ];

    #endregion

    #region TryParseValue

    /// <summary>
    /// 解析枚举值
    /// </summary>
    /// <param name="input">输入值</param>
    /// <param name="value">枚举值</param>
    public bool TryParseValue( ReadOnlySpan<char> input, out Int128 value ) {
        value = default;
        if( input.IsEmpty )
            return false;
        if( input.Equals( "Alpha", StringComparison.OrdinalIgnoreCase ) || input.Equals( "10", StringComparison.Ordinal ) ) {
            value = AlphaValue;
            return true;
        }
        if( input.Equals( "Beta", StringComparison.OrdinalIgnoreCase ) || input.Equals( "20", StringComparison.Ordinal ) ) {
            value = BetaValue;
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解析枚举值
    /// </summary>
    /// <param name="input">UTF-8 输入值</param>
    /// <param name="value">枚举值</param>
    public bool TryParseValue( ReadOnlySpan<byte> input, out Int128 value ) {
        value = default;
        if( input.IsEmpty )
            return false;
        return TryParseValue( Encoding.UTF8.GetString( input ), out value );
    }

    #endregion

    #region IsDefined

    /// <summary>
    /// 判断枚举值是否定义
    /// </summary>
    /// <param name="value">枚举值</param>
    public bool IsDefined( Int128 value ) {
        return value == AlphaValue || value == BetaValue;
    }

    #endregion

    #region TryGetName

    /// <summary>
    /// 获取枚举名称
    /// </summary>
    /// <param name="value">枚举值</param>
    /// <param name="name">枚举名称</param>
    public bool TryGetName( Int128 value, out string name ) {
        if( value == AlphaValue ) {
            name = "Alpha";
            return true;
        }
        if( value == BetaValue ) {
            name = "Beta";
            return true;
        }
        name = null;
        return false;
    }

    #endregion

    #region TryGetDescription

    /// <summary>
    /// 获取枚举描述
    /// </summary>
    /// <param name="value">枚举值</param>
    /// <param name="description">枚举描述</param>
    public bool TryGetDescription( Int128 value, out string description ) {
        if( value == AlphaValue ) {
            description = "自定义甲";
            return true;
        }
        if( value == BetaValue ) {
            description = "自定义乙";
            return true;
        }
        description = null;
        return false;
    }

    #endregion

    #region GetItems

    /// <summary>
    /// 获取枚举项列表
    /// </summary>
    public IReadOnlyList<EnumItem> GetItems() {
        return _items;
    }

    #endregion

    #region GetValue

    /// <summary>
    /// 获取枚举值
    /// </summary>
    /// <param name="input">枚举实例</param>
    public Int128? GetValue( SampleCustomResolverEnum input ) {
        return (int)input;
    }

    #endregion

    #region TryGetInstance

    /// <summary>
    /// 获取枚举实例
    /// </summary>
    /// <param name="value">枚举值</param>
    /// <param name="result">枚举实例</param>
    public bool TryGetInstance( Int128 value, out SampleCustomResolverEnum result ) {
        if( value == AlphaValue ) {
            result = SampleCustomResolverEnum.Alpha;
            return true;
        }
        if( value == BetaValue ) {
            result = SampleCustomResolverEnum.Beta;
            return true;
        }
        result = default;
        return false;
    }

    #endregion
}
