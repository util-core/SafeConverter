namespace SafeConverter.Sample.Verifiers;

/// <summary>
/// SafeConvert 门面示例:泛型转换、舍入、二进制与列表入口
/// </summary>
public static class SafeConvertVerifier {

    #region Verify

    /// <summary>
    /// 演示 SafeConvert 的通用转换入口
    /// </summary>
    public static void Verify() {
        VerifyTryTo();
        VerifyTryToGeneric();
        VerifyDigits();
        VerifyToBytes();
        VerifyToList();
    }

    #endregion

    #region TryTo

    /// <summary>
    /// 演示装箱对象到目标类型的转换
    /// </summary>
    private static void VerifyTryTo() {
        Require( SafeConvert.TryTo<int>( (object)"42", out int text ) && text == 42, "TryTo<int> 文本" );
        Require( SafeConvert.TryTo<int>( (object)42L, out int narrowed ) && narrowed == 42, "TryTo<int> long 窄化" );
        Require( SafeConvert.TryTo<int>( (object)3.9, out int truncated ) && truncated == 3, "TryTo<int> 截断小数" );
        Require( SafeConvert.TryTo<SampleColor>( (object)"green", out SampleColor color ) && color == SampleColor.Green, "TryTo<枚举>" );
        Require( SafeConvert.TryTo<string>( (object)123, out string formatted ) && formatted == "123", "TryTo<string> 格式化" );
        Require( SafeConvert.TryTo<byte[]>( (object)"abc", out byte[] payload ) && payload.AsSpan().SequenceEqual( "abc"u8 ), "TryTo<byte[]> UTF-8" );
        Require( SafeConvert.TryTo<int?>( (object)"42", out int? nullable ) && nullable == 42, "TryTo<int?>" );
        Require( SafeConvert.TryTo<int?>( null, out int? missing ) == false && missing == null, "TryTo<int?> null" );
        Require( SafeConvert.TryTo<object>( (object)42, out object boxed ) && boxed is int and 42, "TryTo<object>" );
        Require( SafeConvert.TryTo<SampleIgnoredColor>( (object)"White", out _ ) == false, "TryTo<忽略枚举>" );
        Require( SafeConvert.TryTo<string>( null, out _ ) == false, "TryTo<string> null" );
    }

    #endregion

    #region TryTo 双泛型

    /// <summary>
    /// 演示输入类型与目标类型均已知的双泛型入口
    /// </summary>
    private static void VerifyTryToGeneric() {
        Require( SafeConvert.TryTo<long, int>( 42L, out int narrowed ) && narrowed == 42, "TryTo<long,int>" );
        Require( SafeConvert.TryTo<string, int>( "42", out int text ) && text == 42, "TryTo<string,int>" );
        Require( SafeConvert.TryTo<object, int>( (object)42, out int boxed ) && boxed == 42, "TryTo<object,int>" );
        Require( SafeConvert.TryTo<int, long?>( 42, out long? nullable ) && nullable == 42, "TryTo<int,long?>" );
        Require( SafeConvert.TryTo<SampleColor, string>( SampleColor.Green, out string name ) && name == "Green", "TryTo<枚举,string>" );
        Require( SafeConvert.TryTo<string, byte[]>( "abc", out byte[] payload ) && payload.AsSpan().SequenceEqual( "abc"u8 ), "TryTo<string,byte[]>" );
        Require( SafeConvert.TryTo<SampleStatus, SampleColor>( SampleStatus.Succeeded, out SampleColor cross ) && cross == SampleColor.Green, "TryTo<枚举,枚举>" );
        Require( SafeConvert.TryTo<string, object>( "text", out object reference ) && reference is string and "text", "TryTo<string,object>" );
        Require( SafeConvert.TryTo<object, string>( (object)"text", out string downcast ) && downcast == "text", "TryTo<object,string>" );
        Require( SafeConvert.TryTo<string, int>( "abc", out _ ) == false, "TryTo<string,int> 失败" );
        Require( SafeConvert.TryTo<int?, int>( null, out _ ) == false, "TryTo<int?,int> null" );
    }

    #endregion

    #region 舍入

    /// <summary>
    /// 演示 float、double、decimal 的 digits 重载
    /// </summary>
    private static void VerifyDigits() {
        Require( SafeConvert.TryToSingle( 1.2345f, 2, out float singleGeneric ) && singleGeneric == 1.23f, "TryToSingle<T> digits" );
        Require( SafeConvert.TryToSingle( (object)1.2345f, 2, out float singleObject ) && singleObject == 1.23f, "TryToSingle(object) digits" );
        Require( SafeConvert.TryToSingle( "1.2345", 2, out float singleText ) && singleText == 1.23f, "TryToSingle(string) digits" );
        Require( SafeConvert.TryToSingle( "1.2345".AsSpan(), 2, out float singleSpan ) && singleSpan == 1.23f, "TryToSingle(span) digits" );
        Require( SafeConvert.TryToSingle( BufferConvert.ToBytes( 1.2345f ).AsSpan(), true, 2, out float singleBytes ) && singleBytes == 1.23f, "TryToSingle(byte span) digits" );
        Require( SafeConvert.TryToSingle( 1.2345f, null, out float singleRaw ) && singleRaw == 1.2345f, "TryToSingle digits:null" );
        Require( SafeConvert.TryToSingle( 1.2345678f, 9, out float singleClamped ) && singleClamped == float.Round( 1.2345678f, 6, MidpointRounding.AwayFromZero ), "TryToSingle digits 上限" );
        Require( SafeConvert.TryToSingle( "NaN", 2, out _ ) == false, "TryToSingle NaN 舍入失败" );

        Require( SafeConvert.TryToDouble( 1.2345, 2, out double doubleGeneric ) && doubleGeneric == 1.23, "TryToDouble<T> digits" );
        Require( SafeConvert.TryToDouble( (object)1.2345, 2, out double doubleObject ) && doubleObject == 1.23, "TryToDouble(object) digits" );
        Require( SafeConvert.TryToDouble( "1.2345", 2, out double doubleText ) && doubleText == 1.23, "TryToDouble(string) digits" );
        Require( SafeConvert.TryToDouble( "1.2345".AsSpan(), 2, out double doubleSpan ) && doubleSpan == 1.23, "TryToDouble(span) digits" );
        Require( SafeConvert.TryToDouble( BufferConvert.ToBytes( 1.2345 ).AsSpan(), true, 2, out double doubleBytes ) && doubleBytes == 1.23, "TryToDouble(byte span) digits" );
        Require( SafeConvert.TryToDouble( 1.2345, -1, out double doubleRaw ) && doubleRaw == 1.2345, "TryToDouble digits 负数保持原值" );
        Require( SafeConvert.TryToDouble( 1.234567890123456, 99, out double doubleClamped ) && doubleClamped == Math.Round( 1.234567890123456, 15, MidpointRounding.AwayFromZero ), "TryToDouble digits 上限" );
        Require( SafeConvert.TryToDouble( "Infinity", 2, out _ ) == false, "TryToDouble Infinity 舍入失败" );

        Require( SafeConvert.TryToDecimal( 1.2350m, 2, out decimal decimalGeneric ) && decimalGeneric == 1.24m, "TryToDecimal<T> digits" );
        Require( SafeConvert.TryToDecimal( (object)1.2350m, 2, out decimal decimalObject ) && decimalObject == 1.24m, "TryToDecimal(object) digits" );
        Require( SafeConvert.TryToDecimal( "1.2350", 2, out decimal decimalText ) && decimalText == 1.24m, "TryToDecimal(string) digits" );
        Require( SafeConvert.TryToDecimal( "1.2350".AsSpan(), 2, out decimal decimalSpan ) && decimalSpan == 1.24m, "TryToDecimal(span) digits" );
        Require( SafeConvert.TryToDecimal( BufferConvert.ToBytes( 1.2350m ).AsSpan(), true, 2, out decimal decimalBytes ) && decimalBytes == 1.24m, "TryToDecimal(byte span) digits" );
        Require( SafeConvert.TryToDecimal( 1.2350m, 99, out decimal decimalClamped ) && decimalClamped == 1.235m, "TryToDecimal digits 上限" );
    }

    #endregion

    #region TryToBytes

    /// <summary>
    /// 演示按二进制布局写出字节数组
    /// </summary>
    private static void VerifyToBytes() {
        Require( SafeConvert.TryToBytes( 123, out byte[] little ) && little.AsSpan().SequenceEqual( new byte[] { 0x7B, 0x00, 0x00, 0x00 } ), "TryToBytes 默认小端" );
        Require( SafeConvert.TryToBytes( 123, false, out byte[] big ) && big.AsSpan().SequenceEqual( new byte[] { 0x00, 0x00, 0x00, 0x7B } ), "TryToBytes 大端" );
        Require( SafeConvert.TryToBytes( "abc", out byte[] text ) && text.AsSpan().SequenceEqual( "abc"u8 ), "TryToBytes 文本" );
        Require( SafeConvert.TryToBytes( 1.5m, out byte[] money ) && money.Length == 16 && BufferConvert.ReadDecimal( money ) == 1.5m, "TryToBytes decimal" );
        Require( SafeConvert.TryToBytes( TimeSpan.FromSeconds( 1 ), out byte[] duration ) && BufferConvert.ReadTimeSpan( duration ) == TimeSpan.FromSeconds( 1 ), "TryToBytes TimeSpan" );
        Require( SafeConvert.TryToBytes( Guid.Empty, out byte[] guid ) && BufferConvert.ReadGuid( guid ) == Guid.Empty, "TryToBytes Guid" );
        byte[] original = { 1, 2, 3 };
        Require( SafeConvert.TryToBytes<byte[]>( original, out byte[] same ) && ReferenceEquals( original, same ), "TryToBytes byte[] 原引用" );
        Require( SafeConvert.TryToBytes( DateTimeOffset.Now, out _ ) == false, "TryToBytes 不支持的类型" );
    }

    #endregion

    #region TryToList

    /// <summary>
    /// 演示逗号分隔文本解析为列表
    /// </summary>
    private static void VerifyToList() {
        Require( SafeConvert.TryToList<int>( "1,2,abc,3".AsSpan(), out List<int> numbers )
            && numbers.Count == 3 && numbers[0] == 1 && numbers[1] == 2 && numbers[2] == 3, "TryToList 跳过非法段" );
        Require( SafeConvert.TryToList<int>( ReadOnlySpan<char>.Empty, out List<int> empty ) && empty.Count == 0, "TryToList 空输入" );
        Require( SafeConvert.TryToList<SampleColor>( "Red, green, 99".AsSpan(), out List<SampleColor> colors )
            && colors.Count == 2 && colors[0] == SampleColor.Red && colors[1] == SampleColor.Green, "TryToList 枚举" );
    }

    #endregion
}
