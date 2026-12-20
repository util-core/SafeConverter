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
        Require( ByteSpanParser.TryParseBool( "yes"u8, out bool yes ) && yes, "TryParseBool yes" );
        Require( ByteSpanParser.TryParseBool( "0"u8, out bool zero ) && zero == false, "TryParseBool 0" );
        Require( ByteSpanParser.TryParse<bool?>( "true"u8, out bool? nullable ) && nullable == true, "TryParse 可空 bool 目标" );
    }

    #endregion

    #region 数字

    /// <summary>
    /// 演示各数值类型与字符专用入口
    /// </summary>
    private static void VerifyNumbers() {
        Require( ByteSpanParser.TryParseSByte( "-12"u8, out sbyte sbyteValue ) && sbyteValue == -12, "TryParseSByte" );
        Require( ByteSpanParser.TryParseByte( "255"u8, out byte byteValue ) && byteValue == 255, "TryParseByte" );
        Require( ByteSpanParser.TryParseInt16( "-1234"u8, out short shortValue ) && shortValue == -1234, "TryParseInt16" );
        Require( ByteSpanParser.TryParseUInt16( "65535"u8, out ushort ushortValue ) && ushortValue == 65535, "TryParseUInt16" );
        Require( ByteSpanParser.TryParseInt32( "1,234"u8, out int intValue ) && intValue == 1234, "TryParseInt32" );
        Require( ByteSpanParser.TryParseUInt32( "4000000000"u8, out uint uintValue ) && uintValue == 4000000000u, "TryParseUInt32" );
        Require( ByteSpanParser.TryParseInt64( "-1234567890123"u8, out long longValue ) && longValue == -1234567890123L, "TryParseInt64" );
        Require( ByteSpanParser.TryParseUInt64( "12345678901234567890"u8, out ulong ulongValue ) && ulongValue == 12345678901234567890UL, "TryParseUInt64" );
        Require( ByteSpanParser.TryParseSingle( "1.5"u8, out float singleValue ) && singleValue == 1.5f, "TryParseSingle" );
        Require( ByteSpanParser.TryParseDouble( "1,234.5"u8, out double doubleValue ) && doubleValue == 1234.5d, "TryParseDouble" );
        Require( ByteSpanParser.TryParseDecimal( "1.2300"u8, out decimal decimalValue ) && decimalValue == 1.2300m, "TryParseDecimal" );
        Require( ByteSpanParser.TryParseChar( "A"u8, out char charValue ) && charValue == 'A', "TryParseChar" );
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
            Require( ByteSpanParser.TryParseDateTime( "2023-01-15T12:34:56"u8, out DateTime dateTime )
                && dateTime.Year == 2023 && dateTime.Month == 1 && dateTime.Day == 15, "TryParseDateTime" );
            Require( ByteSpanParser.TryParseDateTimeOffset( "2023-01-15T12:34:56+08:00"u8, out DateTimeOffset offset )
                && offset.UtcDateTime == new DateTime( 2023, 1, 15, 4, 34, 56, DateTimeKind.Utc ), "TryParseDateTimeOffset" );
            Require( ByteSpanParser.TryParseDateOnly( "2023-01-15"u8, out DateOnly dateOnly ) && dateOnly == new DateOnly( 2023, 1, 15 ), "TryParseDateOnly" );
            Require( ByteSpanParser.TryParseTimeOnly( "12:34:56"u8, out TimeOnly timeOnly ) && timeOnly == new TimeOnly( 12, 34, 56 ), "TryParseTimeOnly" );
            Require( ByteSpanParser.TryParseTimeSpan( "1h30m"u8, out TimeSpan timeSpan ) && timeSpan == TimeSpan.FromMinutes( 90 ), "TryParseTimeSpan" );
        }
        finally {
            TimeConvert.IsUseUtc = useUtc;
        }
    }

    #endregion

    #region 文本

    /// <summary>
    /// 演示 Guid、字符串、字节数组与 object 推断
    /// </summary>
    private static void VerifyText() {
        Guid expected = Guid.Parse( "0f8fad5b-d9cb-469f-a165-70867728950e" );
        Require( ByteSpanParser.TryParseGuid( "0f8fad5b-d9cb-469f-a165-70867728950e"u8, out Guid guid ) && guid == expected, "TryParseGuid" );
        Require( ByteSpanParser.TryParseString( "hello"u8, out string text ) && text == "hello", "TryParseString" );
        Require( ByteSpanParser.TryParseBytes( "abc"u8, out byte[] bytes ) && bytes.AsSpan().SequenceEqual( "abc"u8 ), "TryParseBytes" );
        Require( ByteSpanParser.TryParseObject( "42"u8, out object number ) && number is int value && value == 42, "TryParseObject 数值" );
        Require( ByteSpanParser.TryParseObject( "hello"u8, out object word ) && word is string and "hello", "TryParseObject 文本" );
    }

    #endregion
}
