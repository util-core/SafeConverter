namespace SafeConverter.Sample.Verifiers;

/// <summary>
/// CharSpanParser 示例:解析字符跨度并按需清洗引号与空白
/// </summary>
public static class CharSpanParserVerifier {

    #region Verify

    /// <summary>
    /// 演示泛型入口、清洗开关与各类型专用入口
    /// </summary>
    public static void Verify() {
        VerifyGeneric();
        VerifyBool();
        VerifyNumbers();
        VerifyTemporal();
        VerifyText();
    }

    #endregion

    #region 泛型入口

    /// <summary>
    /// 演示泛型解析与 isClean 开关
    /// </summary>
    private static void VerifyGeneric() {
        Require( CharSpanParser.TryParse<int>( "  \"1,234\"  ", out int cleaned ) && cleaned == 1234, "TryParse<int> 默认清洗" );
        Require( CharSpanParser.TryParse<int>( "\"42\"", false, out _ ) == false, "TryParse<int> isClean:false 保留引号" );
        Require( CharSpanParser.TryParse<int>( "42", false, out int raw ) && raw == 42, "TryParse<int> isClean:false 干净输入" );
        Require( CharSpanParser.TryParse<int?>( "42", out int? nullable ) && nullable == 42, "TryParse<int?> 可空目标" );
        Require( CharSpanParser.TryParse<byte[]>( "abc", out byte[] bytes ) && bytes.AsSpan().SequenceEqual( "abc"u8 ), "TryParse<byte[]> UTF-8 编码" );
        Require( CharSpanParser.TryParse<string>( "  hello  ", out string text ) && text == "hello", "TryParse<string> 清洗后返回" );
        Require( CharSpanParser.TryParse<SampleColor>( " green ", out SampleColor color ) && color == SampleColor.Green, "TryParse 枚举目标" );
    }

    #endregion

    #region 布尔

    /// <summary>
    /// 演示布尔文本解析
    /// </summary>
    private static void VerifyBool() {
        Require( CharSpanParser.TryParseBool( "yes", out bool yes ) && yes, "TryParseBool yes" );
        Require( CharSpanParser.TryParseBool( "0", out bool zero ) && zero == false, "TryParseBool 0" );
        Require( CharSpanParser.TryParse<bool?>( " true ", out bool? nullable ) && nullable == true, "TryParse 可空 bool 目标" );
    }

    #endregion

    #region 数字

    /// <summary>
    /// 演示各数值类型专用入口
    /// </summary>
    private static void VerifyNumbers() {
        Require( CharSpanParser.TryParseSByte( "-12", out sbyte sbyteValue ) && sbyteValue == -12, "TryParseSByte" );
        Require( CharSpanParser.TryParseByte( "255", out byte byteValue ) && byteValue == 255, "TryParseByte" );
        Require( CharSpanParser.TryParseInt16( "-1234", out short shortValue ) && shortValue == -1234, "TryParseInt16" );
        Require( CharSpanParser.TryParseUInt16( "65535", out ushort ushortValue ) && ushortValue == 65535, "TryParseUInt16" );
        Require( CharSpanParser.TryParseInt32( "1,234", out int intValue ) && intValue == 1234, "TryParseInt32" );
        Require( CharSpanParser.TryParseUInt32( "4000000000", out uint uintValue ) && uintValue == 4000000000u, "TryParseUInt32" );
        Require( CharSpanParser.TryParseInt64( "-1234567890123", out long longValue ) && longValue == -1234567890123L, "TryParseInt64" );
        Require( CharSpanParser.TryParseUInt64( "12345678901234567890", out ulong ulongValue ) && ulongValue == 12345678901234567890UL, "TryParseUInt64" );
        Require( CharSpanParser.TryParseSingle( "1.5", out float singleValue ) && singleValue == 1.5f, "TryParseSingle" );
        Require( CharSpanParser.TryParseDouble( "1,234.5", out double doubleValue ) && doubleValue == 1234.5d, "TryParseDouble" );
        Require( CharSpanParser.TryParseDecimal( "1.2300", out decimal decimalValue ) && decimalValue == 1.2300m, "TryParseDecimal" );
        Require( CharSpanParser.TryParseChar( "A", out char charValue ) && charValue == 'A', "TryParseChar" );
    }

    #endregion

    #region 时间

    /// <summary>
    /// 演示日期、偏移时间与时间类型专用入口
    /// </summary>
    private static void VerifyTemporal() {
        bool useUtc = TimeConvert.IsUseUtc;
        TimeConvert.IsUseUtc = false;
        try {
            Require( CharSpanParser.TryParseDateTime( "2023-01-15T12:34:56", out DateTime dateTime )
                && dateTime.Year == 2023 && dateTime.Month == 1 && dateTime.Day == 15, "TryParseDateTime" );
            Require( CharSpanParser.TryParseDateTimeOffset( "2023-01-15T12:34:56+08:00", out DateTimeOffset offset )
                && offset.UtcDateTime == new DateTime( 2023, 1, 15, 4, 34, 56, DateTimeKind.Utc ), "TryParseDateTimeOffset" );
            Require( CharSpanParser.TryParseDateOnly( "2023-01-15", out DateOnly dateOnly ) && dateOnly == new DateOnly( 2023, 1, 15 ), "TryParseDateOnly" );
            Require( CharSpanParser.TryParseTimeOnly( "12:34:56", out TimeOnly timeOnly ) && timeOnly == new TimeOnly( 12, 34, 56 ), "TryParseTimeOnly" );
            Require( CharSpanParser.TryParseTimeSpan( "1h30m", out TimeSpan timeSpan ) && timeSpan == TimeSpan.FromMinutes( 90 ), "TryParseTimeSpan" );
        }
        finally {
            TimeConvert.IsUseUtc = useUtc;
        }
    }

    #endregion

    #region 文本

    /// <summary>
    /// 演示 Guid、字节数组、字符串与 object 推断
    /// </summary>
    private static void VerifyText() {
        Guid expected = Guid.Parse( "0f8fad5b-d9cb-469f-a165-70867728950e" );
        Require( CharSpanParser.TryParseGuid( "0f8fad5b-d9cb-469f-a165-70867728950e", out Guid guid ) && guid == expected, "TryParseGuid" );
        Require( CharSpanParser.TryParseBytes( "abc", out byte[] bytes ) && bytes.AsSpan().SequenceEqual( "abc"u8 ), "TryParseBytes" );
        Require( CharSpanParser.TryParseString( "hello", out string text ) && text == "hello", "TryParseString" );
        Require( CharSpanParser.TryParseObject( "42", out object number ) && number is int value && value == 42, "TryParseObject 数值" );
        Require( CharSpanParser.TryParseObject( "hello", out object word ) && word is string and "hello", "TryParseObject 文本" );
    }

    #endregion
}
