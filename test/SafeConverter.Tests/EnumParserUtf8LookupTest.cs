using System.Text;
using SafeConverter.Enums;

namespace SafeConverter.Tests;

/// <summary>
/// UTF-8 枚举名称查表测试
/// </summary>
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

    /// <summary>
    /// 注册手动元数据
    /// </summary>
    public EnumParserUtf8LookupTest() {
        EnumMetaCatalog.Add( typeof( ManualColor ), new ManualColorMeta() );
    }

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

        // 数值与 Flags 组合回退转码后由 BCL 解析
        Assert.True( EnumParser.TryParse<TestColor>( "3"u8, out TestColor byValue ) );
        Assert.Equal( TestColor.Blue, byValue );
        Assert.False( EnumParser.TryParse<TestColor>( "10"u8, out _ ) );
        Assert.True( EnumParser.TryParse<TestFlags>( "A, B"u8, out TestFlags flags ) );
        Assert.Equal( TestFlags.A | TestFlags.B, flags );
        Assert.False( EnumParser.TryParse<FixNonFlags>( "A,B"u8, out _ ) );

        // 可空枚举
        Assert.True( EnumParser.TryParse<TestColor?>( "Red"u8, out TestColor? nullable ) );
        Assert.Equal( (TestColor?)TestColor.Red, nullable );

        // 手动注册与无元数据
        Assert.True( EnumParser.TryParse<ManualColor>( "White"u8, out ManualColor manual ) );
        Assert.Equal( ManualColor.White, manual );
        Assert.False( EnumParser.TryParse<IgnoredColor>( "Yellow"u8, out _ ) );

        // 非 ASCII 名称不进字节查表,精确名与大小写变体均回退 char 路径
        Assert.True( EnumParser.TryParse<AccentNameEnum>( "Café"u8, out AccentNameEnum accent ) );
        Assert.Equal( AccentNameEnum.Café, accent );
        bool bcl = System.Enum.TryParse<AccentNameEnum>( "CAFÉ", true, out AccentNameEnum bclValue );
        bool ours = EnumParser.TryParse<AccentNameEnum>( "CAFÉ"u8, out AccentNameEnum oursValue );
        Assert.Equal( bcl, ours );
        if( bcl )
            Assert.Equal( bclValue, oursValue );
    }

    #endregion
}
