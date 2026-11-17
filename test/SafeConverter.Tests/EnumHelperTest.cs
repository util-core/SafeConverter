using System.Text;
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

    #region ContainsNonAscii

    /// <summary>
    /// 非 ASCII 判定:空输入与纯 ASCII 返回 false,任一高位字节返回 true
    /// </summary>
    [Fact]
    public void ContainsNonAscii_ScansAllBytes() {
        Assert.False( EnumHelper.ContainsNonAscii( ReadOnlySpan<byte>.Empty ) );
        Assert.False( EnumHelper.ContainsNonAscii( "Green"u8 ) );
        Assert.True( EnumHelper.ContainsNonAscii( "Café"u8 ) );
        Assert.True( EnumHelper.ContainsNonAscii( new byte[] { 0x47, 0x80 } ) );
    }

    #endregion

    #region TryParseUtf8Fallback

    /// <summary>
    /// UTF-8 回退解析守卫:空解析器、空输入与超限输入返回 false,零抛错
    /// </summary>
    [Fact]
    public void TryParseUtf8Fallback_Guards_ReturnFalse() {
        Assert.False( EnumHelper.TryParseUtf8Fallback( null, "Green"u8, out _ ) );
        IEnumResolver resolver = EnumResolvers<TestColor>.Resolver;
        Assert.False( EnumHelper.TryParseUtf8Fallback( resolver, ReadOnlySpan<byte>.Empty, out _ ) );
        Assert.False( EnumHelper.TryParseUtf8Fallback( resolver, new byte[EnumHelper.MaxInputBytes + 1], out _ ) );
    }

    /// <summary>
    /// UTF-8 回退解析:短输入走栈缓冲,超栈阈值输入走池缓冲,均正确解析
    /// </summary>
    [Fact]
    public void TryParseUtf8Fallback_ShortAndLongInputs_Parse() {
        IEnumResolver resolver = EnumResolvers<TestColor>.Resolver;
        Assert.True( EnumHelper.TryParseUtf8Fallback( resolver, "Green"u8, out Int128 shortValue ) );
        Assert.Equal( (Int128)2, shortValue );

        string longName = typeof( LongNameEnum ).GetEnumNames()[0];
        Assert.True( EnumHelper.TryParseUtf8Fallback( EnumResolvers<LongNameEnum>.Resolver, Encoding.UTF8.GetBytes( longName ), out Int128 longValue ) );
        Assert.Equal( (Int128)1, longValue );
    }

    /// <summary>
    /// 测试 UTF-8 回退解析 - 去除首尾空白并拒绝超大输入
    /// </summary>
    [Fact]
    public void TestTryParseUtf8Fallback_TrimsAndRejectsOversize() {
        IEnumResolver resolver = EnumResolvers<TestColor>.Resolver;
        string padded = new string( ' ', 5_000 ) + "Green";
        Assert.True( EnumHelper.TryParseUtf8Fallback( resolver, Encoding.UTF8.GetBytes( padded ), out Int128 paddedValue ) );
        Assert.Equal( (Int128)2, paddedValue );
        Assert.False( EnumHelper.TryParseUtf8Fallback( resolver, Encoding.UTF8.GetBytes( new string( 'z', 10_000 ) ), out _ ) );
    }

    #endregion
}
