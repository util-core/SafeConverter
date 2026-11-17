using System.Runtime.CompilerServices;

namespace SafeConverter;

/// <summary>
/// 泛型入口零分配护栏测试
/// </summary>
[Collection( "ZeroAllocation" )]
public class ZeroAllocationTest {

    #region 测试初始化

    /// <summary>
    /// 防止死代码消除的累加器
    /// </summary>
    private static long _sink;

    /// <summary>
    /// 装箱往返写法
    /// </summary>
    private static T BoxRoundTrip<T>( int value ) {
        return (T)(object)value;
    }

    /// <summary>
    /// Unsafe 往返写法
    /// </summary>
    private static T UnsafeRoundTrip<T>( int value ) {
        return Unsafe.As<int, T>( ref value );
    }

    /// <summary>
    /// 零分配可空值卫语句
    /// </summary>
    private static bool NullableGuard<T>( T input ) {
        return default( T ) is null && EqualityComparer<T>.Default.Equals( input, default );
    }

    #endregion

    #region 装箱往返

    /// <summary>
    /// 测试装箱往返 - 泛型值类型特化后是否消除分配
    /// </summary>
    [Fact]
    public void TestBoxRoundTrip_NoAllocation() {
        for( int i = 0; i < 10_000; i++ )
            _sink += BoxRoundTrip<int>( 1 );
        long before = GC.GetAllocatedBytesForCurrentThread();
        for( int i = 0; i < 10_000; i++ )
            _sink += BoxRoundTrip<int>( 1 );
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( allocated == 0, $"(T)(object) 往返分配 {allocated} B" );
    }

    /// <summary>
    /// 测试可空值卫语句 - 泛型值类型特化后不分配
    /// </summary>
    [Fact]
    public void TestNullableGuard_NoAllocation() {
        for( int i = 0; i < 10_000; i++ )
            _sink += NullableGuard<int>( 42 ) ? 1 : 0;
        long before = GC.GetAllocatedBytesForCurrentThread();
        for( int i = 0; i < 10_000; i++ )
            _sink += NullableGuard<int>( 42 ) ? 1 : 0;
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( allocated == 0, $"可空值卫语句分配 {allocated} B" );
    }

    /// <summary>
    /// 测试 Unsafe 往返 - 对照组不分配
    /// </summary>
    [Fact]
    public void TestUnsafeRoundTrip_NoAllocation() {
        for( int i = 0; i < 10_000; i++ )
            _sink += UnsafeRoundTrip<int>( 1 );
        long before = GC.GetAllocatedBytesForCurrentThread();
        for( int i = 0; i < 10_000; i++ )
            _sink += UnsafeRoundTrip<int>( 1 );
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( allocated == 0, $"Unsafe.As 往返分配 {allocated} B" );
    }

    #endregion

    #region 泛型入口逐路径

    /// <summary>
    /// 测试双泛型入口 - 值类型输入
    /// </summary>
    [Fact]
    public void TestTryTo_TwoGeneric_NoAllocation() {
        for( int i = 0; i < 2_000; i++ )
            SafeConvert.TryTo<long, int>( 42L, out _ );
        long before = GC.GetAllocatedBytesForCurrentThread();
        for( int i = 0; i < 1_000; i++ )
            SafeConvert.TryTo<long, int>( 42L, out _ );
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( allocated == 0, $"TryTo<TInput,TResult> 分配 {allocated} B" );
    }

    /// <summary>
    /// 测试字符跨度泛型目标入口
    /// </summary>
    [Fact]
    public void TestTryTo_SpanCharTarget_NoAllocation() {
        for( int i = 0; i < 2_000; i++ )
            SafeConvert.TryTo<int>( "42".AsSpan(), out _ );
        long before = GC.GetAllocatedBytesForCurrentThread();
        for( int i = 0; i < 1_000; i++ )
            SafeConvert.TryTo<int>( "42".AsSpan(), out _ );
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( allocated == 0, $"TryTo<T>(span<char>) 分配 {allocated} B" );
    }

    /// <summary>
    /// 测试具名泛型入口 - 数值目标
    /// </summary>
    [Fact]
    public void TestTryToInt32_GenericInput_NoAllocation() {
        for( int i = 0; i < 2_000; i++ )
            SafeConvert.TryToInt32( 42L, out _ );
        long before = GC.GetAllocatedBytesForCurrentThread();
        for( int i = 0; i < 1_000; i++ )
            SafeConvert.TryToInt32( 42L, out _ );
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( allocated == 0, $"TryToInt32<T> 分配 {allocated} B" );
    }

    /// <summary>
    /// 测试具名泛型入口 - 时间跨度目标
    /// </summary>
    [Fact]
    public void TestTryToTimeSpan_GenericInput_NoAllocation() {
        for( int i = 0; i < 2_000; i++ )
            SafeConvert.TryToTimeSpan( 123L, out _ );
        long before = GC.GetAllocatedBytesForCurrentThread();
        for( int i = 0; i < 1_000; i++ )
            SafeConvert.TryToTimeSpan( 123L, out _ );
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( allocated == 0, $"TryToTimeSpan<T> 分配 {allocated} B" );
    }

    /// <summary>
    /// 测试具名泛型入口 - 带偏移时间目标
    /// </summary>
    [Fact]
    public void TestTryToDateTimeOffset_GenericInput_NoAllocation() {
        DateTime value = new DateTime( 2023, 1, 1 );
        for( int i = 0; i < 2_000; i++ )
            SafeConvert.TryToDateTimeOffset( value, out _ );
        long before = GC.GetAllocatedBytesForCurrentThread();
        for( int i = 0; i < 1_000; i++ )
            SafeConvert.TryToDateTimeOffset( value, out _ );
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( allocated == 0, $"TryToDateTimeOffset<T> 分配 {allocated} B" );
    }

    /// <summary>
    /// 测试具名泛型入口 - 字符目标
    /// </summary>
    [Fact]
    public void TestTryToChar_GenericInput_NoAllocation() {
        for( int i = 0; i < 2_000; i++ )
            SafeConvert.TryToChar( 'A', out _ );
        long before = GC.GetAllocatedBytesForCurrentThread();
        for( int i = 0; i < 1_000; i++ )
            SafeConvert.TryToChar( 'A', out _ );
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( allocated == 0, $"TryToChar<T> 分配 {allocated} B" );
    }

    /// <summary>
    /// 测试对象参数入口 - 允许分配但结果正确
    /// </summary>
    [Fact]
    public void TestObjectEntries_KeepBehavior() {
        Assert.True( SafeConvert.TryTo<int>( (object)42, out int value ) );
        Assert.Equal( 42, value );
        Assert.True( SafeConvert.TryToInt32( (object)"42", out int named ) );
        Assert.Equal( 42, named );
    }

    /// <summary>
    /// 测试带小数位入口 - 单精度浮点
    /// </summary>
    [Fact]
    public void TestTryToSingle_Digits_NoAllocation() {
        for( int i = 0; i < 2_000; i++ )
            SafeConvert.TryToSingle( "1.2345", 2, out _ );
        long before = GC.GetAllocatedBytesForCurrentThread();
        for( int i = 0; i < 1_000; i++ )
            SafeConvert.TryToSingle( "1.2345", 2, out _ );
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( allocated == 0, $"TryToSingle(string,int?) 分配 {allocated} B" );
    }

    /// <summary>
    /// 测试带小数位入口 - 双精度浮点
    /// </summary>
    [Fact]
    public void TestTryToDouble_Digits_NoAllocation() {
        for( int i = 0; i < 2_000; i++ )
            SafeConvert.TryToDouble( "1.2345", 2, out _ );
        long before = GC.GetAllocatedBytesForCurrentThread();
        for( int i = 0; i < 1_000; i++ )
            SafeConvert.TryToDouble( "1.2345", 2, out _ );
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( allocated == 0, $"TryToDouble(string,int?) 分配 {allocated} B" );
    }

    /// <summary>
    /// 测试带小数位入口 - 高精度十进制
    /// </summary>
    [Fact]
    public void TestTryToDecimal_Digits_NoAllocation() {
        for( int i = 0; i < 2_000; i++ )
            SafeConvert.TryToDecimal( "1.2345", 2, out _ );
        long before = GC.GetAllocatedBytesForCurrentThread();
        for( int i = 0; i < 1_000; i++ )
            SafeConvert.TryToDecimal( "1.2345", 2, out _ );
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( allocated == 0, $"TryToDecimal(string,int?) 分配 {allocated} B" );
    }

    /// <summary>
    /// 测试字节跨度泛型目标入口
    /// </summary>
    [Fact]
    public void TestTryTo_SpanByteTarget_NoAllocation() {
        byte[] bytes = BufferConvert.ToBytes( 42 );
        for( int i = 0; i < 2_000; i++ )
            SafeConvert.TryTo<int>( bytes.AsSpan(), true, out _ );
        long before = GC.GetAllocatedBytesForCurrentThread();
        for( int i = 0; i < 1_000; i++ )
            SafeConvert.TryTo<int>( bytes.AsSpan(), true, out _ );
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( allocated == 0, $"TryTo<T>(span<byte>) 分配 {allocated} B" );
    }

    /// <summary>
    /// 测试字节数组泛型目标入口
    /// </summary>
    [Fact]
    public void TestTryTo_BytesTarget_NoAllocation() {
        byte[] bytes = BufferConvert.ToBytes( 42 );
        for( int i = 0; i < 2_000; i++ )
            SafeConvert.TryTo<int>( bytes, true, out _ );
        long before = GC.GetAllocatedBytesForCurrentThread();
        for( int i = 0; i < 1_000; i++ )
            SafeConvert.TryTo<int>( bytes, true, out _ );
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( allocated == 0, $"TryTo<T>(byte[]) 分配 {allocated} B" );
    }

    /// <summary>
    /// 测试字符跨度 int 入口零分配
    /// </summary>
    [Fact]
    public void TestTryParse_CharSpanInt_NoAllocation() {
        for( int i = 0; i < 2_000; i++ )
            CharSpanParser.TryParse<int>( "123".AsSpan(), out _ );
        long before = GC.GetAllocatedBytesForCurrentThread();
        for( int i = 0; i < 1_000; i++ )
            CharSpanParser.TryParse<int>( "123".AsSpan(), out _ );
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( allocated == 0, $"CharSpanParser.TryParse<int> 分配 {allocated} B" );
    }

    /// <summary>
    /// 测试字节跨度 int 入口零分配
    /// </summary>
    [Fact]
    public void TestTryParse_ByteSpanInt_NoAllocation() {
        for( int i = 0; i < 2_000; i++ )
            ByteSpanParser.TryParse<int>( "123"u8, out _ );
        long before = GC.GetAllocatedBytesForCurrentThread();
        for( int i = 0; i < 1_000; i++ )
            ByteSpanParser.TryParse<int>( "123"u8, out _ );
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( allocated == 0, $"ByteSpanParser.TryParse<int> 分配 {allocated} B" );
    }

    /// <summary>
    /// 测试字符跨度 long 入口零分配
    /// </summary>
    [Fact]
    public void TestTryParse_CharSpanLong_NoAllocation() {
        for( int i = 0; i < 2_000; i++ )
            CharSpanParser.TryParse<long>( "1234567890123".AsSpan(), out _ );
        long before = GC.GetAllocatedBytesForCurrentThread();
        for( int i = 0; i < 1_000; i++ )
            CharSpanParser.TryParse<long>( "1234567890123".AsSpan(), out _ );
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( allocated == 0, $"CharSpanParser.TryParse<long> 分配 {allocated} B" );
    }

    /// <summary>
    /// 测试字节跨度 long 入口零分配
    /// </summary>
    [Fact]
    public void TestTryParse_ByteSpanLong_NoAllocation() {
        for( int i = 0; i < 2_000; i++ )
            ByteSpanParser.TryParse<long>( "1234567890123"u8, out _ );
        long before = GC.GetAllocatedBytesForCurrentThread();
        for( int i = 0; i < 1_000; i++ )
            ByteSpanParser.TryParse<long>( "1234567890123"u8, out _ );
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( allocated == 0, $"ByteSpanParser.TryParse<long> 分配 {allocated} B" );
    }

    /// <summary>
    /// 测试字符跨度 bool 入口零分配
    /// </summary>
    [Fact]
    public void TestTryParse_CharSpanBool_NoAllocation() {
        for( int i = 0; i < 2_000; i++ ) {
            CharSpanParser.TryParse<bool>( "true".AsSpan(), out _ );
            CharSpanParser.TryParse<bool>( "false".AsSpan(), out _ );
        }
        long before = GC.GetAllocatedBytesForCurrentThread();
        for( int i = 0; i < 1_000; i++ ) {
            CharSpanParser.TryParse<bool>( "true".AsSpan(), out _ );
            CharSpanParser.TryParse<bool>( "false".AsSpan(), out _ );
        }
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( allocated == 0, $"CharSpanParser.TryParse<bool> 分配 {allocated} B" );
    }

    /// <summary>
    /// 测试字节跨度 bool 入口零分配
    /// </summary>
    [Fact]
    public void TestTryParse_ByteSpanBool_NoAllocation() {
        for( int i = 0; i < 2_000; i++ ) {
            ByteSpanParser.TryParse<bool>( "true"u8, out _ );
            ByteSpanParser.TryParse<bool>( "false"u8, out _ );
        }
        long before = GC.GetAllocatedBytesForCurrentThread();
        for( int i = 0; i < 1_000; i++ ) {
            ByteSpanParser.TryParse<bool>( "true"u8, out _ );
            ByteSpanParser.TryParse<bool>( "false"u8, out _ );
        }
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( allocated == 0, $"ByteSpanParser.TryParse<bool> 分配 {allocated} B" );
    }

    /// <summary>
    /// 测试字符跨度 double 入口零分配
    /// </summary>
    [Fact]
    public void TestTryParse_CharSpanDouble_NoAllocation() {
        for( int i = 0; i < 2_000; i++ ) {
            CharSpanParser.TryParse<double>( "12345".AsSpan(), out _ );
            CharSpanParser.TryParse<double>( "12345.678".AsSpan(), out _ );
        }
        long before = GC.GetAllocatedBytesForCurrentThread();
        for( int i = 0; i < 1_000; i++ ) {
            CharSpanParser.TryParse<double>( "12345".AsSpan(), out _ );
            CharSpanParser.TryParse<double>( "12345.678".AsSpan(), out _ );
        }
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( allocated == 0, $"CharSpanParser.TryParse<double> 分配 {allocated} B" );
    }

    /// <summary>
    /// 测试字节跨度 double 入口零分配
    /// </summary>
    [Fact]
    public void TestTryParse_ByteSpanDouble_NoAllocation() {
        for( int i = 0; i < 2_000; i++ ) {
            ByteSpanParser.TryParse<double>( "12345"u8, out _ );
            ByteSpanParser.TryParse<double>( "12345.678"u8, out _ );
        }
        long before = GC.GetAllocatedBytesForCurrentThread();
        for( int i = 0; i < 1_000; i++ ) {
            ByteSpanParser.TryParse<double>( "12345"u8, out _ );
            ByteSpanParser.TryParse<double>( "12345.678"u8, out _ );
        }
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( allocated == 0, $"ByteSpanParser.TryParse<double> 分配 {allocated} B" );
    }

    #endregion
}
