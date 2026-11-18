namespace SafeConverter;

/// <summary>
/// byte[] 文本解析差分与分配量测试:内容逐字节一致、只分配结果数组
/// </summary>
[Collection( "ZeroAllocation" )]
public class ByteArrayParserDifferentialTest {

    #region 测试初始化

    /// <summary>
    /// 断言字符入口与清洗后的 UTF-8 编码一致
    /// </summary>
    private static void AssertCharMatchesEncoding( string text, bool isClean ) {
        ReadOnlySpan<char> span = text.AsSpan();
        if ( isClean )
            span = SpanCleaner.Clean( span );
        bool expectedOk = span.Length > 0;
        bool actualOk = CharSpanParser.TryParse<byte[]>( text.AsSpan(), isClean, out byte[] actual );
        Assert.True( expectedOk == actualOk, $"结果不一致: '{text}'" );
        if ( expectedOk == false ) {
            Assert.Null( actual );
            return;
        }
        Assert.Equal( Encoding.UTF8.GetBytes( span.ToString() ), actual );
    }

    /// <summary>
    /// 断言字节入口与清洗后的字节副本一致
    /// </summary>
    private static void AssertByteMatchesCopy( byte[] bytes, bool isClean ) {
        ReadOnlySpan<byte> span = bytes;
        if ( isClean )
            span = SpanCleaner.Clean( span );
        bool expectedOk = span.Length > 0;
        bool actualOk = ByteSpanParser.TryParse<byte[]>( bytes, isClean, out byte[] actual );
        Assert.True( expectedOk == actualOk, $"结果不一致: {Convert.ToHexString( bytes )}" );
        if ( expectedOk == false ) {
            Assert.Null( actual );
            return;
        }
        Assert.Equal( span.ToArray(), actual );
    }

    /// <summary>
    /// 字符串转 UTF-8 字节
    /// </summary>
    private static byte[] ToUtf8( string text ) {
        return Encoding.UTF8.GetBytes( text );
    }

    /// <summary>
    /// 用 Utf8.FromUtf16 转换 UTF-16 文本
    /// </summary>
    private static byte[] Utf8FromUtf16( string text ) {
        byte[] buffer = new byte[text.Length * 3 + 4];
        System.Buffers.OperationStatus status = System.Text.Unicode.Utf8.FromUtf16( text.AsSpan(), buffer, out _, out int written, true, true );
        Assert.Equal( System.Buffers.OperationStatus.Done, status );
        return buffer.AsSpan( 0, written ).ToArray();
    }

    #endregion

    #region TryParse

    /// <summary>
    /// 测试随机字符文本与 UTF-8 编码一致
    /// </summary>
    [Fact]
    public void TestTryParse_ByteArray_CharRandom() {
        var random = new Random( 20261203 );
        for ( int i = 0; i < 20_000; i++ ) {
            int length = random.Next( 1, 65 );
            var chars = new char[length];
            for ( int j = 0; j < length; j++ )
                chars[j] = (char)random.Next( 0x10000 );
            string text = new string( chars );
            AssertCharMatchesEncoding( text, true );
            AssertCharMatchesEncoding( text, false );
        }
    }

    /// <summary>
    /// 测试随机字节序列与字节副本一致
    /// </summary>
    [Fact]
    public void TestTryParse_ByteArray_ByteRandom() {
        var random = new Random( 20261204 );
        for ( int i = 0; i < 20_000; i++ ) {
            byte[] bytes = new byte[random.Next( 1, 513 )];
            random.NextBytes( bytes );
            AssertByteMatchesCopy( bytes, true );
            AssertByteMatchesCopy( bytes, false );
        }
    }

    /// <summary>
    /// 测试长文本、代理项与清洗两态
    /// </summary>
    [Fact]
    public void TestTryParse_ByteArray_Boundaries() {
        string[] charCases = [
            "a", "hello", new string( 'a', 300 ), "café", "你好，世界", "😀", "abc中é😀",
            "\"hello\"", "  hello  ", "\uD83D", "\uFFFD", " ", "\t",
            "\uDC00", "\uD83D\uD83D", "\uDC00\uDC00", "A\uD83D", "\uD83D\uDE00\uD83D",
            "\uD83D\uDC00\uDC00", "中\uD83D中", new string( '\uD83D', 256 ),
        ];
        foreach ( string text in charCases ) {
            AssertCharMatchesEncoding( text, true );
            AssertCharMatchesEncoding( text, false );
        }
        byte[][] byteCases = [
            [ 0x61 ], [ 0x00 ], [ 0xFF ], [ 0x80, 0x81 ],
            Encoding.UTF8.GetBytes( new string( 'a', 300 ) ),
            Encoding.UTF8.GetBytes( "你好，世界" ),
            [ 0x20, 0x20, 0x61, 0x20, 0x20 ],
            [ 0x22, 0x61, 0x22 ],
        ];
        foreach ( byte[] bytes in byteCases ) {
            AssertByteMatchesCopy( bytes, true );
            AssertByteMatchesCopy( bytes, false );
        }
    }

    /// <summary>
    /// 测试字符入口每次只分配结果数组
    /// </summary>
    [Fact]
    public void TestTryParse_ByteArray_CharAllocationMatchesResult() {
        string[] cases = [ "hello", new string( 'a', 300 ), "你好，世界", "abc中é😀", "😀" ];
        foreach ( string text in cases ) {
            ReadOnlySpan<char> span = text.AsSpan();
            int expectedLength = Encoding.UTF8.GetByteCount( span );
            for ( int i = 0; i < 100; i++ )
                CharSpanParser.TryParse<byte[]>( span, out _ );
            long before = GC.GetAllocatedBytesForCurrentThread();
            for ( int i = 0; i < 1_000; i++ )
                CharSpanParser.TryParse<byte[]>( span, out _ );
            long actual = GC.GetAllocatedBytesForCurrentThread() - before;
            before = GC.GetAllocatedBytesForCurrentThread();
            for ( int i = 0; i < 1_000; i++ )
                _ = new byte[expectedLength];
            long control = GC.GetAllocatedBytesForCurrentThread() - before;
            Assert.True( actual == control, $"CharSpanParser.TryParse<byte[]> '{text}' 分配 {actual} B,单数组对照 {control} B" );
        }
    }

    /// <summary>
    /// 测试字节入口每次只分配结果数组
    /// </summary>
    [Fact]
    public void TestTryParse_ByteArray_ByteAllocationMatchesResult() {
        string[] cases = [ "hello", new string( 'a', 300 ), "你好，世界", "abc中é😀", "\uFFFD" ];
        foreach ( string text in cases ) {
            byte[] utf8 = ToUtf8( text );
            for ( int i = 0; i < 100; i++ )
                ByteSpanParser.TryParse<byte[]>( utf8, out _ );
            long before = GC.GetAllocatedBytesForCurrentThread();
            for ( int i = 0; i < 1_000; i++ )
                ByteSpanParser.TryParse<byte[]>( utf8, out _ );
            long actual = GC.GetAllocatedBytesForCurrentThread() - before;
            before = GC.GetAllocatedBytesForCurrentThread();
            for ( int i = 0; i < 1_000; i++ )
                _ = new byte[utf8.Length];
            long control = GC.GetAllocatedBytesForCurrentThread() - before;
            Assert.True( actual == control, $"ByteSpanParser.TryParse<byte[]> '{text}' 分配 {actual} B,单数组对照 {control} B" );
        }
    }

    /// <summary>
    /// 测试大文本与大字节序列清洗两态的内容一致
    /// </summary>
    [Fact]
    public void TestTryParse_ByteArray_LargeContent() {
        var builder = new StringBuilder();
        for ( int i = 0; i < 2048; i++ )
            builder.Append( "abc中é😀" );
        string[] charCases = [ new string( 'a', 4096 ), new string( '中', 4096 ), builder.ToString() ];
        foreach ( string text in charCases ) {
            AssertCharMatchesEncoding( text, true );
            AssertCharMatchesEncoding( text, false );
        }
        var random = new Random( 20261206 );
        for ( int i = 0; i < 3; i++ ) {
            byte[] bytes = new byte[16384];
            random.NextBytes( bytes );
            AssertByteMatchesCopy( bytes, true );
            AssertByteMatchesCopy( bytes, false );
        }
    }

    /// <summary>
    /// 测试大输入每次只分配结果数组
    /// </summary>
    [Fact]
    public void TestTryParse_ByteArray_LargeAllocationMatchesResult() {
        string[] charCases = [ new string( 'a', 4096 ), new string( '中', 4096 ) ];
        foreach ( string text in charCases ) {
            ReadOnlySpan<char> span = text.AsSpan();
            int expectedLength = Encoding.UTF8.GetByteCount( span );
            for ( int i = 0; i < 100; i++ )
                CharSpanParser.TryParse<byte[]>( span, out _ );
            long before = GC.GetAllocatedBytesForCurrentThread();
            for ( int i = 0; i < 200; i++ )
                CharSpanParser.TryParse<byte[]>( span, out _ );
            long actual = GC.GetAllocatedBytesForCurrentThread() - before;
            before = GC.GetAllocatedBytesForCurrentThread();
            for ( int i = 0; i < 200; i++ )
                _ = new byte[expectedLength];
            long control = GC.GetAllocatedBytesForCurrentThread() - before;
            Assert.True( actual == control, $"CharSpanParser.TryParse<byte[]> 长度 {expectedLength} 分配 {actual} B,单数组对照 {control} B" );
        }
        byte[][] byteCases = [ new byte[4096], new byte[16384] ];
        foreach ( byte[] bytes in byteCases ) {
            Array.Fill( bytes, (byte)'a' );
            for ( int i = 0; i < 100; i++ )
                ByteSpanParser.TryParse<byte[]>( bytes, out _ );
            long before = GC.GetAllocatedBytesForCurrentThread();
            for ( int i = 0; i < 200; i++ )
                ByteSpanParser.TryParse<byte[]>( bytes, out _ );
            long actual = GC.GetAllocatedBytesForCurrentThread() - before;
            before = GC.GetAllocatedBytesForCurrentThread();
            for ( int i = 0; i < 200; i++ )
                _ = new byte[bytes.Length];
            long control = GC.GetAllocatedBytesForCurrentThread() - before;
            Assert.True( actual == control, $"ByteSpanParser.TryParse<byte[]> 长度 {bytes.Length} 分配 {actual} B,单数组对照 {control} B" );
        }
    }

    /// <summary>
    /// 测试孤立代理项编码只分配结果数组
    /// </summary>
    [Fact]
    public void TestTryParse_ByteArray_CharLoneSurrogateAllocation() {
        string text = new string( '\uD83D', 16 );
        AssertCharMatchesEncoding( text, true );
        ReadOnlySpan<char> span = text.AsSpan();
        int expectedLength = Encoding.UTF8.GetByteCount( span );
        for ( int i = 0; i < 100; i++ )
            CharSpanParser.TryParse<byte[]>( span, out _ );
        long before = GC.GetAllocatedBytesForCurrentThread();
        for ( int i = 0; i < 1_000; i++ )
            CharSpanParser.TryParse<byte[]>( span, out _ );
        long actual = GC.GetAllocatedBytesForCurrentThread() - before;
        before = GC.GetAllocatedBytesForCurrentThread();
        for ( int i = 0; i < 1_000; i++ )
            _ = new byte[expectedLength];
        long control = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( actual == control, $"CharSpanParser.TryParse<byte[]> 孤立代理项分配 {actual} B,单数组对照 {control} B" );
    }

    /// <summary>
    /// 测试字节入口返回独立副本且按切片范围复制
    /// </summary>
    [Fact]
    public void TestTryParse_ByteArray_CopySemantics() {
        byte[] source = [ 0x20, 0x61, 0x62, 0x63, 0x20 ];
        Assert.True( ByteSpanParser.TryParse<byte[]>( source.AsSpan(), false, out byte[] whole ) );
        Assert.Equal( source, whole );
        Assert.NotSame( source, whole );
        Assert.True( ByteSpanParser.TryParse<byte[]>( source.AsSpan( 1, 3 ), false, out byte[] copied ) );
        Assert.Equal( new byte[] { 0x61, 0x62, 0x63 }, copied );
        Assert.NotSame( source, copied );
        Assert.True( ByteSpanParser.TryParse<byte[]>( source.AsSpan(), true, out byte[] cleaned ) );
        Assert.Equal( new byte[] { 0x61, 0x62, 0x63 }, cleaned );
        Assert.NotSame( source, cleaned );
    }

    /// <summary>
    /// 测试 Utf8.FromUtf16 与 BCL 替换语义逐位一致
    /// </summary>
    [Fact]
    public void TestTryParse_ByteArray_Utf8ReplacementSemantics() {
        string[] cases = [
            "\uD83D", "\uDC00", "\uD83D\uD83D", "\uDC00\uDC00", "\uD83D\uDE00",
            "\uD83D\uDE00\uD83D", "A\uD83D", "中\uD83D中", "😀\uDC00", "\uD83D\uDC00\uDC00",
        ];
        foreach ( string text in cases )
            Assert.Equal( Encoding.UTF8.GetBytes( text ), Utf8FromUtf16( text ) );
        var random = new Random( 20261207 );
        for ( int i = 0; i < 20_000; i++ ) {
            int length = random.Next( 1, 33 );
            var chars = new char[length];
            for ( int j = 0; j < length; j++ )
                chars[j] = random.Next( 4 ) == 0
                    ? (char)random.Next( 0xD800, 0xE000 )
                    : (char)random.Next( 0x10000 );
            string text = new string( chars );
            Assert.Equal( Encoding.UTF8.GetBytes( text ), Utf8FromUtf16( text ) );
        }
    }

    #endregion
}
