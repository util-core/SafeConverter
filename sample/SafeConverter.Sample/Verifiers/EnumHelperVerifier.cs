using SafeConverter.Enums;

namespace SafeConverter.Sample.Verifiers;

/// <summary>
/// EnumHelper 全方法调用验证
/// </summary>
public static class EnumHelperVerifier {

    #region Verify

    /// <summary>
    /// 验证 EnumHelper 全部公开方法
    /// </summary>
    public static void Verify() {
        VerifyIsNumericStart();
        VerifyContainsNonAscii();
        VerifyEqualsAsciiIgnoreCase();
        VerifyTryParseUtf8Fallback();
    }

    #endregion

    #region IsNumericStart

    /// <summary>
    /// 验证数字或符号起始判定,字符与字节重载分派规则一致
    /// </summary>
    private static void VerifyIsNumericStart() {
        Require( EnumHelper.IsNumericStart( '0' ), "IsNumericStart(char) 数字下界" );
        Require( EnumHelper.IsNumericStart( '9' ), "IsNumericStart(char) 数字上界" );
        Require( EnumHelper.IsNumericStart( '-' ), "IsNumericStart(char) 负号" );
        Require( EnumHelper.IsNumericStart( '+' ), "IsNumericStart(char) 正号" );
        Require( EnumHelper.IsNumericStart( '/' ) == false, "IsNumericStart(char) 数字前边界" );
        Require( EnumHelper.IsNumericStart( ':' ) == false, "IsNumericStart(char) 数字后边界" );
        Require( EnumHelper.IsNumericStart( 'a' ) == false, "IsNumericStart(char) 字母" );
        Require( EnumHelper.IsNumericStart( (byte)'5' ), "IsNumericStart(byte) 数字" );
        Require( EnumHelper.IsNumericStart( (byte)'-' ), "IsNumericStart(byte) 负号" );
        Require( EnumHelper.IsNumericStart( (byte)'+' ), "IsNumericStart(byte) 正号" );
        Require( EnumHelper.IsNumericStart( (byte)'/' ) == false, "IsNumericStart(byte) 数字前边界" );
        Require( EnumHelper.IsNumericStart( (byte)':' ) == false, "IsNumericStart(byte) 数字后边界" );
        Require( EnumHelper.IsNumericStart( (byte)'x' ) == false, "IsNumericStart(byte) 字母" );
    }

    #endregion

    #region ContainsNonAscii

    /// <summary>
    /// 验证非 ASCII 字节检测
    /// </summary>
    private static void VerifyContainsNonAscii() {
        Require( EnumHelper.ContainsNonAscii( "Running"u8 ) == false, "ContainsNonAscii 纯 ASCII" );
        Require( EnumHelper.ContainsNonAscii( "中文"u8 ), "ContainsNonAscii 含中文" );
        Require( EnumHelper.ContainsNonAscii( "a\x0080b"u8 ), "ContainsNonAscii 高位字节" );
        Require( EnumHelper.ContainsNonAscii( Array.Empty<byte>() ) == false, "ContainsNonAscii 空缓冲区" );
    }

    #endregion

    #region EqualsAsciiIgnoreCase

    /// <summary>
    /// 验证 ASCII 忽略大小写比较,非 ASCII 字节精确匹配
    /// </summary>
    private static void VerifyEqualsAsciiIgnoreCase() {
        Require( EnumHelper.EqualsAsciiIgnoreCase( "aBc"u8, "AbC"u8 ), "EqualsAsciiIgnoreCase 大小写折叠" );
        Require( EnumHelper.EqualsAsciiIgnoreCase( "Running"u8, "Running"u8 ), "EqualsAsciiIgnoreCase 精确相等" );
        Require( EnumHelper.EqualsAsciiIgnoreCase( "中文"u8, "中文"u8 ), "EqualsAsciiIgnoreCase 非 ASCII 精确相等" );
        Require( EnumHelper.EqualsAsciiIgnoreCase( "abc"u8, "abd"u8 ) == false, "EqualsAsciiIgnoreCase 内容差异" );
        Require( EnumHelper.EqualsAsciiIgnoreCase( "ab"u8, "abc"u8 ) == false, "EqualsAsciiIgnoreCase 长度差异" );
        Require( EnumHelper.EqualsAsciiIgnoreCase( "Café"u8, "CAFÉ"u8 ) == false, "EqualsAsciiIgnoreCase 非 ASCII 不折叠" );
        Require( EnumHelper.EqualsAsciiIgnoreCase( Array.Empty<byte>(), Array.Empty<byte>() ), "EqualsAsciiIgnoreCase 空缓冲区相等" );
    }

    #endregion

    #region TryParseUtf8Fallback

    /// <summary>
    /// 验证 UTF-8 回退解析:解码、名称、数值、空白清理与输入长度上限
    /// </summary>
    private static void VerifyTryParseUtf8Fallback() {
        var resolver = EnumResolvers<SampleStatus>.Resolver;
        Require( EnumHelper.TryParseUtf8Fallback( null, "running"u8, out _ ) == false, "TryParseUtf8Fallback null 解析器" );
        Require( EnumHelper.TryParseUtf8Fallback( resolver, Array.Empty<byte>(), out _ ) == false, "TryParseUtf8Fallback 空输入" );
        Require( EnumHelper.TryParseUtf8Fallback( resolver, "running"u8, out var named ) && named == 1, "TryParseUtf8Fallback 名称" );
        Require( EnumHelper.TryParseUtf8Fallback( resolver, "RUNNING"u8, out var upper ) && upper == 1, "TryParseUtf8Fallback 忽略大小写" );
        Require( EnumHelper.TryParseUtf8Fallback( resolver, "2"u8, out var numeric ) && numeric == 2, "TryParseUtf8Fallback 数值文本" );
        Require( EnumHelper.TryParseUtf8Fallback( resolver, "中文"u8, out _ ) == false, "TryParseUtf8Fallback 未知名称" );
        Require( EnumHelper.TryParseUtf8Fallback( resolver, " 3 "u8, out var trimmed ) && trimmed == 3, "TryParseUtf8Fallback 清理空白" );
        Require( EnumHelper.TryParseUtf8Fallback( resolver, Encoding.UTF8.GetBytes( "2" + new string( ' ', 300 ) ), out var padded ) && padded == 2, "TryParseUtf8Fallback 长输入" );
        Require( EnumHelper.TryParseUtf8Fallback( resolver, new byte[4097], out _ ) == false, "TryParseUtf8Fallback 超过长度上限" );
        Require( EnumHelper.TryParseUtf8Fallback( EnumResolvers<SampleLanguageEnum>.Resolver, Encoding.UTF8.GetBytes( "中文" ), out var chinese ) && chinese == 1, "TryParseUtf8Fallback 非 ASCII 名称" );
    }

    #endregion
}
