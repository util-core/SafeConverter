namespace SafeConverter.Tests;

/// <summary>
/// 枚举数值文本快路径与回退语义测试
/// </summary>
public class EnumNumericTextTest {

    #region 边界用例

    /// <summary>
    /// 测试 32 位有符号枚举的数值文本边界与回退
    /// </summary>
    [Fact]
    public void TestNumericText_Int32() {
        string[] texts = [
            "1", "+1", "-1", " 1 ", "1 ", "+0", "-0", "0001", "0000000000000000000000000001",
            "1,0", "0x1", "1.5", "", "-", "+", "abc",
            "2147483647", "2147483648", "-2147483648", "-2147483649",
            "99999999999999999999999999999999999999",
        ];
        foreach ( string text in texts )
            AssertMatchesBcl<Int32RangeEnum>( text );
    }

    /// <summary>
    /// 测试 64 位有符号枚举的数值文本边界与回退
    /// </summary>
    [Fact]
    public void TestNumericText_Int64() {
        string[] texts = [
            "1", "+1", "-1", " 1 ", "0001", "1,0", "0x1", "1.5", "", "-", "+", "abc",
            "9223372036854775807", "9223372036854775808",
            "-9223372036854775808", "-9223372036854775809",
            "18446744073709551615", "18446744073709551616",
            "99999999999999999999999999999999999999",
        ];
        foreach ( string text in texts )
            AssertMatchesBcl<Int64RangeEnum>( text );
    }

    /// <summary>
    /// 测试 64 位无符号枚举的数值文本边界与回退
    /// </summary>
    [Fact]
    public void TestNumericText_UInt64() {
        string[] texts = [
            "0", "+0", "-0", "1", "+1", "-1", " 1 ", "0001", "1,0", "0x1", "1.5", "", "-", "+", "abc",
            "9223372036854775807", "9223372036854775808", "18446744073709551615", "18446744073709551616",
            "99999999999999999999999999999999999999",
        ];
        foreach ( string text in texts )
            AssertMatchesBcl<UInt64RangeEnum>( text );
    }

    /// <summary>
    /// 测试 8/16 位有符号与无符号枚举的范围检查
    /// </summary>
    [Fact]
    public void TestNumericText_SmallUnderlyingTypes() {
        string[] texts = [ "0", "1", "-0", "-1", "+1", " 1 ", "0001", "1,0", "1.5", "abc", "255", "256", "-128", "-129", "127", "128", "65535", "65536" ];
        foreach ( string text in texts ) {
            AssertMatchesBcl<ByteRangeEnum>( text );
            AssertMatchesBcl<SByteRangeEnum>( text );
            AssertMatchesBcl<Int16RangeEnum>( text );
            AssertMatchesBcl<UInt16RangeEnum>( text );
            AssertMatchesBcl<UInt32RangeEnum>( text );
        }
    }

    #endregion

    #region 辅助方法

    /// <summary>
    /// 与 BCL 数值解析加定义校验的结果对比
    /// </summary>
    private static void AssertMatchesBcl<T>( string text ) where T : struct, Enum {
        bool expectedOk = Enum.TryParse<T>( text, true, out T expected ) && Enum.IsDefined( typeof( T ), expected );
        bool charOk = EnumParser.TryParse<T>( text.AsSpan(), out T charValue );
        bool byteOk = EnumParser.TryParse<T>( Encoding.UTF8.GetBytes( text ), out T byteValue );
        Assert.Equal( expectedOk, charOk );
        Assert.Equal( expectedOk, byteOk );
        if ( expectedOk ) {
            Assert.Equal( expected, charValue );
            Assert.Equal( expected, byteValue );
        }
    }

    #endregion
}
