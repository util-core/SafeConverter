namespace SafeConverter.Sample.Verifiers;

/// <summary>
/// EnumParser 全重载调用验证
/// </summary>
public static class EnumParserVerifier {

    #region 字段

    /// <summary>
    /// 二进制缓冲区
    /// </summary>
    private static readonly byte[] _bytes = new byte[64];

    #endregion

    #region Verify

    /// <summary>
    /// 验证 EnumParser 字符与 UTF-8 全部入口
    /// </summary>
    public static void Verify() {
        VerifyParseCharSpan();
        VerifyParseUtf8();
        VerifyNullableAndSpecial();
    }

    #endregion

    #region 字符解析

    /// <summary>
    /// 验证字符 span 解析:名称、数值、Flags 组合与非法输入
    /// </summary>
    private static void VerifyParseCharSpan() {
        Require( EnumParser.Parse<SampleStatus>( "Running".AsSpan() ) == SampleStatus.Running, "EnumParser.Parse(span) 名称" );
        Require( EnumParser.Parse<SampleStatus>( " running ".AsSpan() ) == SampleStatus.Running, "EnumParser.Parse(span) 忽略大小写与空白" );
        Require( EnumParser.Parse<SampleStatus>( "2".AsSpan() ) == SampleStatus.Succeeded, "EnumParser.Parse(span) 按值" );
        Require( EnumParser.Parse<SampleStatus>( "99".AsSpan() ) == default( SampleStatus ), "EnumParser.Parse(span) 未定义值" );
        Require( EnumParser.Parse<SampleStatus>( "PendingX".AsSpan() ) == default( SampleStatus ), "EnumParser.Parse(span) 未知名称" );
        Require( EnumParser.TryParse<SampleStatus>( "\"running\"".AsSpan(), out var quoted ) && quoted == SampleStatus.Running, "EnumParser.TryParse 去除引号" );
        Require( EnumParser.TryParse<SampleByteEnum>( "Max".AsSpan(), out var byteParsed ) && byteParsed == SampleByteEnum.Max, "EnumParser.TryParse byte 枚举" );
        Require( EnumParser.TryParse<SampleSByteEnum>( "-2".AsSpan(), out var sbyteParsed ) && sbyteParsed == SampleSByteEnum.Negative, "EnumParser.TryParse sbyte 负值" );
        Require( EnumParser.TryParse<SampleShortEnum>( "-300".AsSpan(), out var shortParsed ) && shortParsed == SampleShortEnum.Negative, "EnumParser.TryParse short 负值" );
        Require( EnumParser.TryParse<SampleUShortEnum>( "65535".AsSpan(), out var ushortParsed ) && ushortParsed == SampleUShortEnum.Max, "EnumParser.TryParse ushort 上界" );
        Require( EnumParser.TryParse<SampleLongEnum>( "1099511627776".AsSpan(), out var longParsed ) && longParsed == SampleLongEnum.Big, "EnumParser.TryParse long 大值" );
        Require( EnumParser.TryParse<SampleULongEnum>( "4611686018427387904".AsSpan(), out var ulongParsed ) && ulongParsed == SampleULongEnum.Big, "EnumParser.TryParse ulong 大值" );
        Require( EnumParser.TryParse<SamplePermissions>( "Read, Write".AsSpan(), out var flagsParsed ) && flagsParsed == (SamplePermissions)( SamplePermissions.Read | SamplePermissions.Write ), "EnumParser.TryParse Flags 组合" );
        Require( EnumParser.TryParse<SampleAliasEnum>( "Second".AsSpan(), out var aliasParsed ) && aliasParsed == SampleAliasEnum.Second, "EnumParser.TryParse 同值多名成员" );
        Require( EnumParser.TryParse<SampleLanguageEnum>( "中文".AsSpan(), out var chineseParsed ) && chineseParsed == SampleLanguageEnum.中文, "EnumParser.TryParse 非 ASCII 名称" );
        Require( EnumParser.TryParse<SampleStatus>( "   ".AsSpan(), out _ ) == false, "EnumParser.TryParse 空白输入" );
        Require( EnumParser.TryParse<SampleStatus>( "99999999999999999999999".AsSpan(), out _ ) == false, "EnumParser.TryParse 超长数值" );
    }

    #endregion

    #region UTF-8 解析

    /// <summary>
    /// 验证 UTF-8 字节解析:ASCII 查找、数值文本与非 ASCII 回退
    /// </summary>
    private static void VerifyParseUtf8() {
        Require( EnumParser.Parse<SampleStatus>( _bytes ) == default( SampleStatus ), "EnumParser.Parse(bytes) 全零缓冲区" );
        Require( EnumParser.TryParse<SampleStatus>( Encoding.UTF8.GetBytes( "Running" ), out var named ) && named == SampleStatus.Running, "EnumParser.TryParse(bytes) 名称查找" );
        Require( EnumParser.TryParse<SampleStatus>( Encoding.UTF8.GetBytes( "RUNNING" ), out var upper ) && upper == SampleStatus.Running, "EnumParser.TryParse(bytes) 忽略大小写" );
        Require( EnumParser.TryParse<SampleByteEnum>( Encoding.UTF8.GetBytes( "Max" ), out var byteParsed ) && byteParsed == SampleByteEnum.Max, "EnumParser.TryParse(bytes) byte 枚举" );
        Require( EnumParser.TryParse<SampleSByteEnum>( Encoding.UTF8.GetBytes( "-2" ), out var sbyteParsed ) && sbyteParsed == SampleSByteEnum.Negative, "EnumParser.TryParse(bytes) 负值文本" );
        Require( EnumParser.TryParse<SampleLongEnum>( Encoding.UTF8.GetBytes( "1099511627776" ), out var longParsed ) && longParsed == SampleLongEnum.Big, "EnumParser.TryParse(bytes) long 大值文本" );
        Require( EnumParser.TryParse<SampleLanguageEnum>( Encoding.UTF8.GetBytes( "中文" ), out var chineseParsed ) && chineseParsed == SampleLanguageEnum.中文, "EnumParser.TryParse(bytes) 非 ASCII 回退解码" );
        Require( EnumParser.TryParse<SampleStatus>( Array.Empty<byte>(), out _ ) == false, "EnumParser.TryParse(bytes) 空缓冲区" );
        Require( EnumParser.TryParse<SampleStatus>( Encoding.UTF8.GetBytes( "Nope" ), out _ ) == false, "EnumParser.TryParse(bytes) 未知名称" );
    }

    #endregion

    #region 可空与特殊形状

    /// <summary>
    /// 验证可空枚举与冲突形状枚举
    /// </summary>
    private static void VerifyNullableAndSpecial() {
        Require( EnumParser.TryParse<SampleStatus?>( "running".AsSpan(), out var nullable ) && nullable == SampleStatus.Running, "EnumParser.TryParse 可空枚举" );
        Require( EnumParser.TryParse<SampleStatus?>( "99".AsSpan(), out var nullableMiss ) == false && nullableMiss == null, "EnumParser.TryParse 可空枚举未定义值" );
        Require( EnumParser.Parse<SampleCaseConflictEnum>( "Value".AsSpan() ) == SampleCaseConflictEnum.Value, "EnumParser.Parse 大小写冲突精确名" );
        Require( EnumParser.TryParse<SampleCaseConflictEnum>( "Nope".AsSpan(), out _ ) == false, "EnumParser.TryParse 大小写冲突未知名称" );
    }

    #endregion
}
