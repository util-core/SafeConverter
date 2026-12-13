namespace SafeConverter.Sample.Verifiers;

/// <summary>
/// ByteSpanParser 示例:直接解析 UTF-8 字节片段,不分配中间字符串
/// </summary>
public static class ByteSpanParserVerifier {

    #region Verify

    /// <summary>
    /// 演示泛型入口、清洗开关与各类型专用入口
    /// </summary>
    public static void Verify() {
        VerifyGeneric();
        VerifyBool();
        VerifyTemporal();
        VerifyText();
    }

    #endregion

    #region 泛型入口

    /// <summary>
    /// 演示泛型解析与 isClean 开关
    /// </summary>
    private static void VerifyGeneric() {
        Require( ByteSpanParser.TryParse<int>( " 42 "u8, out int cleaned ) && cleaned == 42, "TryParse<int> 默认清洗" );
        Require( ByteSpanParser.TryParse<int>( "\"42\""u8, false, out _ ) == false, "TryParse<int> isClean:false 保留引号" );
        Require( ByteSpanParser.TryParse<int>( "42"u8, false, out int raw ) && raw == 42, "TryParse<int> isClean:false 干净输入" );
        Require( ByteSpanParser.TryParse<int?>( "42"u8, out int? nullable ) && nullable == 42, "TryParse<int?> 可空目标" );
        Require( ByteSpanParser.TryParse<byte[]>( "abc"u8, out byte[] bytes ) && bytes.AsSpan().SequenceEqual( "abc"u8 ), "TryParse<byte[]> 原样复制" );
        Require( ByteSpanParser.TryParse<string>( "hello"u8, out string text ) && text == "hello", "TryParse<string> UTF-8 解码" );
    }

    #endregion

    #region 布尔

    /// <summary>
    /// 演示布尔文本解析
    /// </summary>
    private static void VerifyBool() {
        Require( ByteSpanParser.TryParseBool<bool>( "yes"u8, out bool yes ) && yes, "TryParseBool yes" );
        Require( ByteSpanParser.TryParseBool<bool>( "0"u8, out bool zero ) && zero == false, "TryParseBool 0" );
        Require( ByteSpanParser.TryParseBool<bool?>( "true"u8, out bool? nullable ) && nullable == true, "TryParseBool 可空目标" );
        Require( ByteSpanParser.TryParseBool<int>( "1"u8, out _ ) == false, "TryParseBool 非布尔目标" );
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
            Require( ByteSpanParser.TryParseDateTime<DateTime>( "2023-01-15T12:34:56"u8, out DateTime dateTime )
                && dateTime.Year == 2023 && dateTime.Month == 1 && dateTime.Day == 15, "TryParseDateTime" );
            Require( ByteSpanParser.TryParseDateTimeOffset<DateTimeOffset>( "2023-01-15T12:34:56+08:00"u8, out DateTimeOffset offset )
                && offset.UtcDateTime == new DateTime( 2023, 1, 15, 4, 34, 56, DateTimeKind.Utc ), "TryParseDateTimeOffset" );
            Require( ByteSpanParser.TryParseDateOnly<DateOnly>( "2023-01-15"u8, out DateOnly dateOnly ) && dateOnly == new DateOnly( 2023, 1, 15 ), "TryParseDateOnly" );
            Require( ByteSpanParser.TryParseTimeOnly<TimeOnly>( "12:34:56"u8, out TimeOnly timeOnly ) && timeOnly == new TimeOnly( 12, 34, 56 ), "TryParseTimeOnly" );
        }
        finally {
            TimeConvert.IsUseUtc = useUtc;
        }
    }

    #endregion

    #region 文本

    /// <summary>
    /// 演示 Guid、字符串与 object 推断
    /// </summary>
    private static void VerifyText() {
        Guid expected = Guid.Parse( "0f8fad5b-d9cb-469f-a165-70867728950e" );
        Require( ByteSpanParser.TryParseGuid<Guid>( "0f8fad5b-d9cb-469f-a165-70867728950e"u8, out Guid guid ) && guid == expected, "TryParseGuid" );
        Require( ByteSpanParser.TryParseString<string>( "hello"u8, out string text ) && text == "hello", "TryParseString" );
        Require( ByteSpanParser.TryParseObject<object>( "42"u8, out object number ) && number is int value && value == 42, "TryParseObject 数值" );
        Require( ByteSpanParser.TryParseObject<object>( "hello"u8, out object word ) && word is string and "hello", "TryParseObject 文本" );
    }

    #endregion
}
