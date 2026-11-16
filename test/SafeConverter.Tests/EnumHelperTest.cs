using SafeConverter.Enums;
using Xunit;

namespace SafeConverter.Tests;

/// <summary>
/// 枚举解析共享工具方法测试
/// </summary>
public class EnumHelperTest {

    /// <summary>
    /// 数字/符号起始判定与首字符分派规则一致
    /// </summary>
    [Fact]
    public void IsNumericStart_MatchesDispatchRules() {
        Assert.True( EnumHelper.IsNumericStart( '0' ) );
        Assert.True( EnumHelper.IsNumericStart( '9' ) );
        Assert.True( EnumHelper.IsNumericStart( '-' ) );
        Assert.True( EnumHelper.IsNumericStart( '+' ) );
        Assert.False( EnumHelper.IsNumericStart( 'a' ) );
        Assert.True( EnumHelper.IsNumericStart( (byte)'5' ) );
        Assert.False( EnumHelper.IsNumericStart( (byte)'x' ) );
    }

    /// <summary>
    /// ASCII 忽略大小写只折叠 A-Z,非 ASCII 字节必须精确匹配
    /// </summary>
    [Fact]
    public void EqualsAsciiIgnoreCase_FoldsAsciiOnly() {
        Assert.True( EnumHelper.EqualsAsciiIgnoreCase( "aBc"u8, "AbC"u8 ) );
        Assert.False( EnumHelper.EqualsAsciiIgnoreCase( "abc"u8, "abd"u8 ) );
        Assert.True( EnumHelper.EqualsAsciiIgnoreCase( "Café"u8, "Café"u8 ) );
        Assert.False( EnumHelper.EqualsAsciiIgnoreCase( "Café"u8, "CAFÉ"u8 ) );
    }
}
