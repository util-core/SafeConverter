using System.Text;
using SafeConverter.Enums;

namespace SafeConverter.Tests;

/// <summary>
/// UTF-8 枚举名称查找测试
/// </summary>
[Collection( "ZeroAllocation" )]
public class EnumParserUtf8LookupTest {

    #region 测试初始化

    /// <summary>
    /// 长枚举成员名
    /// </summary>
    private static readonly string _longName = typeof( LongNameEnum ).GetEnumNames()[0];

    /// <summary>
    /// 长枚举成员名的 UTF-8 字节
    /// </summary>
    private static readonly byte[] _longNameUtf8 = Encoding.UTF8.GetBytes( _longName );

    #endregion

    #region TryParse

    /// <summary>
    /// 测试解析枚举 - UTF-8 长名称零转码
    /// </summary>
    [Fact]
    public void TestTryParse_LongNameNoTranscode() {
        int iterations = 1_000;
        for( int i = 0; i < 2_000; i++ )
            EnumParser.TryParse<LongNameEnum>( _longNameUtf8, out _ );
        long before = GC.GetAllocatedBytesForCurrentThread();
        for( int i = 0; i < iterations; i++ )
            EnumParser.TryParse<LongNameEnum>( _longNameUtf8, out _ );
        long perCall = ( GC.GetAllocatedBytesForCurrentThread() - before ) / iterations;
        Assert.True( perCall == 0, $"每次调用分配 {perCall} B,预期零转码" );
    }

    /// <summary>
    /// 测试解析枚举 - UTF-8 各路径语义保持等价
    /// </summary>
    [Fact]
    public void TestTryParse_Utf8Semantics() {
        // 精确名称与 ASCII 大小写折叠
        Assert.True( EnumParser.TryParse<TestColor>( "Green"u8, out TestColor exact ) );
        Assert.Equal( TestColor.Green, exact );
        Assert.True( EnumParser.TryParse<TestColor>( "gReEn"u8, out TestColor mixed ) );
        Assert.Equal( TestColor.Green, mixed );

        // 数值走数字快路径;Flags 组合名回退转码后由生成解析器按逗号组合解析
        Assert.True( EnumParser.TryParse<TestColor>( "3"u8, out TestColor byValue ) );
        Assert.Equal( TestColor.Blue, byValue );
        Assert.False( EnumParser.TryParse<TestColor>( "10"u8, out _ ) );
        Assert.True( EnumParser.TryParse<TestFlags>( "A, B"u8, out TestFlags flags ) );
        Assert.Equal( TestFlags.A | TestFlags.B, flags );
        Assert.False( EnumParser.TryParse<FixNonFlags>( "A,B"u8, out _ ) );

        // 可空枚举
        Assert.True( EnumParser.TryParse<TestColor?>( "Red"u8, out TestColor? nullable ) );
        Assert.Equal( (TestColor?)TestColor.Red, nullable );

        // 无解析器
        Assert.False( EnumParser.TryParse<IgnoredColor>( "Yellow"u8, out _ ) );

        // 非 ASCII 名称不进字节查找,精确名与大小写变体均回退 char 路径
        Assert.True( EnumParser.TryParse<AccentNameEnum>( "Café"u8, out AccentNameEnum accent ) );
        Assert.Equal( AccentNameEnum.Café, accent );
        bool expected = System.Enum.TryParse<AccentNameEnum>( "CAFÉ", true, out AccentNameEnum expectedValue );
        bool ours = EnumParser.TryParse<AccentNameEnum>( "CAFÉ"u8, out AccentNameEnum oursValue );
        Assert.Equal( expected, ours );
        if( expected )
            Assert.Equal( expectedValue, oursValue );
    }

    #endregion

    #region 数字快路径

    /// <summary>
    /// 测试解析枚举 - UTF-8 数字负数与 ulong 大值直接命中
    /// </summary>
    [Fact]
    public void TestTryParse_Numeric_SignedAndUnsignedRange() {
        Assert.True( EnumParser.TryParse<TestColor>( "+3"u8, out TestColor plus ) );
        Assert.Equal( TestColor.Blue, plus );
        Assert.True( EnumParser.TryParse<TestSigned>( "-3"u8, out TestSigned negative ) );
        Assert.Equal( TestSigned.Negative, negative );
        Assert.True( EnumParser.TryParse<TestSigned>( "-5000000000"u8, out TestSigned farNegative ) );
        Assert.Equal( TestSigned.FarNegative, farNegative );
        Assert.True( EnumParser.TryParse<TestSigned>( "0"u8, out TestSigned zero ) );
        Assert.Equal( TestSigned.Zero, zero );
        Assert.True( EnumParser.TryParse<TestSigned>( "5"u8, out TestSigned positive ) );
        Assert.Equal( TestSigned.Positive, positive );
        Assert.True( EnumParser.TryParse<TestUInt>( "4000000000"u8, out TestUInt uintBig ) );
        Assert.Equal( TestUInt.Big, uintBig );
        Assert.True( EnumParser.TryParse<TestULong>( "18446744073709551615"u8, out TestULong big ) );
        Assert.Equal( TestULong.Big, big );
        Assert.True( EnumParser.TryParse<TestLong>( "9223372036854775807"u8, out TestLong longBig ) );
        Assert.Equal( TestLong.Big, longBig );
    }

    /// <summary>
    /// 测试解析枚举 - UTF-8 数字未定义与非纯整数走完整语义
    /// </summary>
    [Fact]
    public void TestTryParse_Numeric_UndefinedAndNonPure() {
        Assert.False( EnumParser.TryParse<TestColor>( "99"u8, out _ ) );
        Assert.False( EnumParser.TryParse<TestColor>( "1abc"u8, out _ ) );
        Assert.False( EnumParser.TryParse<TestSigned>( "-"u8, out _ ) );
        Assert.True( EnumParser.TryParse<TestSigned>( " -3 "u8, out TestSigned cleaned ) );
        Assert.Equal( TestSigned.Negative, cleaned );
        // 超出 64 位的数值没有任何枚举能定义,直接拒绝
        Assert.False( EnumParser.TryParse<TestULong>( "18446744073709551616"u8, out _ ) );
        // int/long/ulong 解析不了的写法仍由回退路径按底层类型重新解析
        Assert.True( EnumParser.TryParse<TestULong>( "+18446744073709551615"u8, out TestULong plusMax ) );
        Assert.Equal( TestULong.Big, plusMax );
        // BCL 本身拒绝 0x 前缀(实测),生成解析器行为保持一致
        Assert.False( EnumParser.TryParse<TestColor>( "0x02"u8, out _ ) );
    }

    /// <summary>
    /// 测试解析枚举 - UTF-8 数字快路径零分配
    /// </summary>
    [Fact]
    public void TestTryParse_Numeric_AllocationFree() {
        for( int i = 0; i < 1000; i++ )
            EnumParser.TryParse<TestColor>( "2"u8, out _ );
        long before = GC.GetAllocatedBytesForCurrentThread();
        for( int i = 0; i < 10000; i++ )
            EnumParser.TryParse<TestColor>( "2"u8, out _ );
        Assert.Equal( 0, GC.GetAllocatedBytesForCurrentThread() - before );
    }

    #endregion
}
