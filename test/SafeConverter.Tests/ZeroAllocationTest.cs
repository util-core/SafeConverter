using System.Runtime.CompilerServices;
using SafeConverter.Tests;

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
    /// 防止结果字符串被消除的引用
    /// </summary>
    private static string _stringSink;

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
        return default( T ) is null && input is null;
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
    /// 测试可空值卫语句 - 可空值类型与引用类型输入不分配
    /// </summary>
    [Fact]
    public void TestNullableGuard_NullableAndReference_NoAllocation() {
        Assert.False( NullableGuard<int?>( 42 ) );
        Assert.True( NullableGuard<int?>( null ) );
        Assert.False( NullableGuard<string>( "42" ) );
        Assert.True( NullableGuard<string>( null ) );
        int?[] nullableSamples = new int?[16];
        string[] referenceSamples = new string[16];
        for( int i = 0; i < 16; i++ ) {
            nullableSamples[i] = i == 0 ? (int?)null : i;
            referenceSamples[i] = i == 0 ? null : "sample-" + i.ToString();
        }
        for( int i = 0; i < 2_000; i++ ) {
            int index = i & 15;
            _sink += NullableGuard<int?>( nullableSamples[index] ) ? 1 : 0;
            _sink += NullableGuard<string>( referenceSamples[index] ) ? 1 : 0;
        }
        long before = GC.GetAllocatedBytesForCurrentThread();
        for( int i = 0; i < 1_000; i++ ) {
            int index = i & 15;
            _sink += NullableGuard<int?>( nullableSamples[index] ) ? 1 : 0;
            _sink += NullableGuard<string>( referenceSamples[index] ) ? 1 : 0;
        }
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( allocated == 0, $"可空值与引用卫语句分配 {allocated} B" );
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
    /// 测试双泛型入口 - 值类型源到枚举目标不装箱
    /// </summary>
    [Fact]
    public void TestTryTo_TwoGeneric_EnumTarget_NoAllocation() {
        TryToInt32ProbeEnum? nullableSource = TryToInt32ProbeEnum.Two;
        for( int i = 0; i < 2_000; i++ ) {
            _sink += SafeConvert.TryTo<int, TryToInt32ProbeEnum>( 2, out TryToInt32ProbeEnum fromInt ) ? (int)fromInt : 0;
            _sink += SafeConvert.TryTo<long, TryToInt32ProbeEnum>( 2L, out TryToInt32ProbeEnum fromLong ) ? (int)fromLong : 0;
            _sink += SafeConvert.TryTo<int, TryToInt32ProbeEnum?>( 2, out TryToInt32ProbeEnum? fromIntNullable ) ? (int)( fromIntNullable ?? 0 ) : 0;
            _sink += SafeConvert.TryTo<TryToInt32ProbeEnum, TryToInt32ProbeEnum>( TryToInt32ProbeEnum.Two, out TryToInt32ProbeEnum sameType ) ? (int)sameType : 0;
            _sink += SafeConvert.TryTo<TryToInt32ProbeEnum?, TryToInt32ProbeEnum>( nullableSource, out TryToInt32ProbeEnum fromNullableSource ) ? (int)fromNullableSource : 0;
        }
        Assert.True( SafeConvert.TryTo<int, TryToInt32ProbeEnum>( 2, out TryToInt32ProbeEnum assertInt ) );
        Assert.Equal( TryToInt32ProbeEnum.Two, assertInt );
        Assert.True( SafeConvert.TryTo<int, TryToInt32ProbeEnum?>( 2, out TryToInt32ProbeEnum? assertNullableTarget ) );
        Assert.Equal( (TryToInt32ProbeEnum?)TryToInt32ProbeEnum.Two, assertNullableTarget );
        Assert.True( SafeConvert.TryTo<TryToInt32ProbeEnum, TryToInt32ProbeEnum>( TryToInt32ProbeEnum.Two, out TryToInt32ProbeEnum assertSameType ) );
        Assert.Equal( TryToInt32ProbeEnum.Two, assertSameType );
        Assert.True( SafeConvert.TryTo<TryToInt32ProbeEnum?, TryToInt32ProbeEnum>( nullableSource, out TryToInt32ProbeEnum assertNullableSource ) );
        Assert.Equal( TryToInt32ProbeEnum.Two, assertNullableSource );

        long before = GC.GetAllocatedBytesForCurrentThread();
        for( int i = 0; i < 1_000; i++ ) {
            _sink += SafeConvert.TryTo<int, TryToInt32ProbeEnum>( 2, out TryToInt32ProbeEnum fromInt ) ? (int)fromInt : 0;
            _sink += SafeConvert.TryTo<long, TryToInt32ProbeEnum>( 2L, out TryToInt32ProbeEnum fromLong ) ? (int)fromLong : 0;
            _sink += SafeConvert.TryTo<int, TryToInt32ProbeEnum?>( 2, out TryToInt32ProbeEnum? fromIntNullable ) ? (int)( fromIntNullable ?? 0 ) : 0;
            _sink += SafeConvert.TryTo<TryToInt32ProbeEnum, TryToInt32ProbeEnum>( TryToInt32ProbeEnum.Two, out TryToInt32ProbeEnum sameType ) ? (int)sameType : 0;
            _sink += SafeConvert.TryTo<TryToInt32ProbeEnum?, TryToInt32ProbeEnum>( nullableSource, out TryToInt32ProbeEnum fromNullableSource ) ? (int)fromNullableSource : 0;
        }
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( allocated == 0, $"TryTo<TInput,枚举> 分配 {allocated} B" );
    }

    /// <summary>
    /// 可空值类型源的无值判断不得引入装箱
    /// </summary>
    [Fact]
    public void TestTryTo_TwoGeneric_NullableGuard_NoAllocation() {
        int? value = 42;
        int? none = null;
        for( int i = 0; i < 2_000; i++ ) {
            SafeConvert.TryTo<int?, int>( value, out _ );
            SafeConvert.TryTo<int?, object>( none, out _ );
        }
        long before = GC.GetAllocatedBytesForCurrentThread();
        for( int i = 0; i < 1_000; i++ ) {
            SafeConvert.TryTo<int?, int>( value, out _ );
            SafeConvert.TryTo<int?, object>( none, out _ );
        }
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( allocated == 0, $"TryTo 可空源 null 判断分配 {allocated} B" );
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
    /// 测试具名泛型入口 - 可空值、文本、字节数组、枚举与对象路径不分配
    /// </summary>
    [Fact]
    public void TestTryToInt32_TypePaths_NoAllocation() {
        int?[] nullableSamples = new int?[16];
        string[] textSamples = new string[16];
        byte[][] bytesSamples = new byte[16][];
        TryToInt32ProbeEnum[] enumSamples = new TryToInt32ProbeEnum[16];
        object[] objectSamples = new object[16];
        for( int i = 0; i < 16; i++ ) {
            nullableSamples[i] = i == 0 ? (int?)null : i;
            textSamples[i] = ( i + 1 ).ToString();
            bytesSamples[i] = new byte[] { (byte)i, 0, 0, 0 };
            enumSamples[i] = TryToInt32ProbeEnum.Two;
            objectSamples[i] = (object)( i + 1 );
        }
        for( int i = 0; i < 2_000; i++ ) {
            int index = i & 15;
            _sink += SafeConvert.TryToInt32( nullableSamples[index], out int nullableValue ) ? nullableValue : 0;
            _sink += SafeConvert.TryToInt32( textSamples[index], out int textValue ) ? textValue : 0;
            _sink += SafeConvert.TryToInt32( bytesSamples[index], out int bytesValue ) ? bytesValue : 0;
            _sink += SafeConvert.TryToInt32( enumSamples[index], out int enumValue ) ? enumValue : 0;
            _sink += SafeConvert.TryToInt32( objectSamples[index], out int objectValue ) ? objectValue : 0;
        }
        long before = GC.GetAllocatedBytesForCurrentThread();
        for( int i = 0; i < 1_000; i++ ) {
            int index = i & 15;
            _sink += SafeConvert.TryToInt32( nullableSamples[index], out int nullableValue ) ? nullableValue : 0;
            _sink += SafeConvert.TryToInt32( textSamples[index], out int textValue ) ? textValue : 0;
            _sink += SafeConvert.TryToInt32( bytesSamples[index], out int bytesValue ) ? bytesValue : 0;
            _sink += SafeConvert.TryToInt32( enumSamples[index], out int enumValue ) ? enumValue : 0;
            _sink += SafeConvert.TryToInt32( objectSamples[index], out int objectValue ) ? objectValue : 0;
        }
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( allocated == 0, $"TryToInt32<T> 各类型路径分配 {allocated} B" );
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
    /// 测试浮点输入转十进制零分配
    /// </summary>
    [Fact]
    public void TestTryToDecimal_FloatInput_NoAllocation() {
        for( int i = 0; i < 2_000; i++ ) {
            SafeConvert.TryToDecimal( 1.5d, out _ );
            SafeConvert.TryToDecimal( 1.5f, out _ );
        }
        long before = GC.GetAllocatedBytesForCurrentThread();
        for( int i = 0; i < 1_000; i++ ) {
            SafeConvert.TryToDecimal( 1.5d, out _ );
            SafeConvert.TryToDecimal( 1.5f, out _ );
        }
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( allocated == 0, $"TryToDecimal(float/double) 分配 {allocated} B" );
    }

    /// <summary>
    /// 测试字节数组泛型目标入口
    /// </summary>
    [Fact]
    public void TestTryTo_BytesTarget_NoAllocation() {
        byte[] bytes = BufferConvert.ToBytes( 42 );
        for( int i = 0; i < 2_000; i++ )
            SafeConvert.TryTo<byte[], int>( bytes, out _ );
        long before = GC.GetAllocatedBytesForCurrentThread();
        for( int i = 0; i < 1_000; i++ )
            SafeConvert.TryTo<byte[], int>( bytes, out _ );
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( allocated == 0, $"TryTo<byte[],int> 分配 {allocated} B" );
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

    /// <summary>
    /// 测试字符跨度 DateTime 入口零分配
    /// </summary>
    [Fact]
    public void TestTryParse_CharSpanDateTime_NoAllocation() {
        for( int i = 0; i < 2_000; i++ ) {
            CharSpanParser.TryParse<DateTime>( "2023-01-15".AsSpan(), out _ );
            CharSpanParser.TryParse<DateTime>( "20230115".AsSpan(), out _ );
        }
        long before = GC.GetAllocatedBytesForCurrentThread();
        for( int i = 0; i < 1_000; i++ ) {
            CharSpanParser.TryParse<DateTime>( "2023-01-15".AsSpan(), out _ );
            CharSpanParser.TryParse<DateTime>( "20230115".AsSpan(), out _ );
        }
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( allocated == 0, $"CharSpanParser.TryParse<DateTime> 分配 {allocated} B" );
    }

    /// <summary>
    /// 测试字节跨度 DateTime 入口零分配
    /// </summary>
    [Fact]
    public void TestTryParse_ByteSpanDateTime_NoAllocation() {
        for( int i = 0; i < 2_000; i++ ) {
            ByteSpanParser.TryParse<DateTime>( "2023-01-15"u8, out _ );
            ByteSpanParser.TryParse<DateTime>( "20230115"u8, out _ );
        }
        long before = GC.GetAllocatedBytesForCurrentThread();
        for( int i = 0; i < 1_000; i++ ) {
            ByteSpanParser.TryParse<DateTime>( "2023-01-15"u8, out _ );
            ByteSpanParser.TryParse<DateTime>( "20230115"u8, out _ );
        }
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( allocated == 0, $"ByteSpanParser.TryParse<DateTime> 分配 {allocated} B" );
    }

    /// <summary>
    /// 测试字符跨度 Guid 入口零分配
    /// </summary>
    [Fact]
    public void TestTryParse_CharSpanGuid_NoAllocation() {
        for( int i = 0; i < 2_000; i++ ) {
            CharSpanParser.TryParse<Guid>( "0f8fad5b-d9cb-469f-a165-70867728950e".AsSpan(), out _ );
            CharSpanParser.TryParse<Guid>( "0x0f8fad5bd9cb469fa16570867728950e".AsSpan(), out _ );
        }
        long before = GC.GetAllocatedBytesForCurrentThread();
        for( int i = 0; i < 1_000; i++ ) {
            CharSpanParser.TryParse<Guid>( "0f8fad5b-d9cb-469f-a165-70867728950e".AsSpan(), out _ );
            CharSpanParser.TryParse<Guid>( "0x0f8fad5bd9cb469fa16570867728950e".AsSpan(), out _ );
        }
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( allocated == 0, $"CharSpanParser.TryParse<Guid> 分配 {allocated} B" );
    }

    /// <summary>
    /// 测试字节跨度 Guid 入口零分配(net8 不能走字符串回退)
    /// </summary>
    [Fact]
    public void TestTryParse_ByteSpanGuid_NoAllocation() {
        byte[][] cases = [
            "0f8fad5b-d9cb-469f-a165-70867728950e"u8.ToArray(),
            "0f8fad5bd9cb469fa16570867728950e"u8.ToArray(),
            "{0f8fad5b-d9cb-469f-a165-70867728950e}"u8.ToArray(),
            "(0f8fad5b-d9cb-469f-a165-70867728950e)"u8.ToArray(),
            "0x0f8fad5bd9cb469fa16570867728950e"u8.ToArray(),
        ];
        for( int i = 0; i < 2_000; i++ ) {
            foreach( byte[] item in cases )
                ByteSpanParser.TryParse<Guid>( item, out _ );
        }
        long before = GC.GetAllocatedBytesForCurrentThread();
        for( int i = 0; i < 1_000; i++ ) {
            foreach( byte[] item in cases )
                ByteSpanParser.TryParse<Guid>( item, out _ );
        }
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( allocated == 0, $"ByteSpanParser.TryParse<Guid> 分配 {allocated} B" );
    }

    /// <summary>
    /// 测试字节跨度 Guid 兜底分支零分配(X 格式、失败输入、超长与非法 UTF-8)
    /// </summary>
    [Fact]
    public void TestTryParse_ByteSpanGuidFallback_NoAllocation() {
        string x = Guid.Parse( "0f8fad5b-d9cb-469f-a165-70867728950e" ).ToString( "X" );
        byte[][] cases = [
            Encoding.UTF8.GetBytes( x ),
            Encoding.UTF8.GetBytes( x.ToUpperInvariant() ),
            Encoding.UTF8.GetBytes( $" {x} " ),
            "zzzzzzzz-d9cb-469f-a165-70867728950e"u8.ToArray(),
            "0xzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzz"u8.ToArray(),
            Encoding.UTF8.GetBytes( new string( 'z', 300 ) ),
            new byte[] { 0xFF, 0xFE, 0x80, (byte)'0' },
        ];
        for( int i = 0; i < 2_000; i++ ) {
            foreach( byte[] item in cases )
                ByteSpanParser.TryParse<Guid>( item, false, out _ );
        }
        long before = GC.GetAllocatedBytesForCurrentThread();
        for( int i = 0; i < 1_000; i++ ) {
            foreach( byte[] item in cases )
                ByteSpanParser.TryParse<Guid>( item, false, out _ );
        }
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( allocated == 0, $"ByteSpanParser.TryParse<Guid> 兜底分支分配 {allocated} B" );
    }

    /// <summary>
    /// 测试字符跨度 decimal 入口零分配(快路径与 BCL 回退)
    /// </summary>
    [Fact]
    public void TestTryParse_CharSpanDecimal_NoAllocation() {
        string[] cases = [
            "12345.678",
            "12,345.678",
            "79228162514264337593543950335",
            "0.12345678901234567890123456789",
            "79228162514264337593543950336",
            "1.23E5",
            new string( '9', 300 ),
        ];
        for( int i = 0; i < 2_000; i++ ) {
            foreach( string item in cases )
                CharSpanParser.TryParse<decimal>( item.AsSpan(), out _ );
        }
        long before = GC.GetAllocatedBytesForCurrentThread();
        for( int i = 0; i < 1_000; i++ ) {
            foreach( string item in cases )
                CharSpanParser.TryParse<decimal>( item.AsSpan(), out _ );
        }
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( allocated == 0, $"CharSpanParser.TryParse<decimal> 分配 {allocated} B" );
    }

    /// <summary>
    /// 测试字节跨度 decimal 入口零分配(快路径与 BCL 回退)
    /// </summary>
    [Fact]
    public void TestTryParse_ByteSpanDecimal_NoAllocation() {
        string[] texts = [
            "12345.678",
            "12,345.678",
            "79228162514264337593543950335",
            "0.12345678901234567890123456789",
            "79228162514264337593543950336",
            "1.23E5",
            new string( '9', 300 ),
        ];
        byte[][] cases = Array.ConvertAll( texts, Encoding.UTF8.GetBytes );
        for( int i = 0; i < 2_000; i++ ) {
            foreach( byte[] item in cases )
                ByteSpanParser.TryParse<decimal>( item, out _ );
        }
        long before = GC.GetAllocatedBytesForCurrentThread();
        for( int i = 0; i < 1_000; i++ ) {
            foreach( byte[] item in cases )
                ByteSpanParser.TryParse<decimal>( item, out _ );
        }
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( allocated == 0, $"ByteSpanParser.TryParse<decimal> 分配 {allocated} B" );
    }

    /// <summary>
    /// 测试字符跨度可空 decimal 入口零分配(成功、回退与确定性非法)
    /// </summary>
    [Fact]
    public void TestTryParse_CharSpanNullableDecimal_NoAllocation() {
        string[] cases = [
            "12345.678",
            "12,345.678",
            "79228162514264337593543950335",
            "0.12345678901234567890123456789",
            "79228162514264337593543950336",
            "1.23E5",
            new string( '9', 300 ),
        ];
        for( int i = 0; i < 2_000; i++ ) {
            foreach( string item in cases )
                CharSpanParser.TryParse<decimal?>( item.AsSpan(), out _ );
        }
        long before = GC.GetAllocatedBytesForCurrentThread();
        for( int i = 0; i < 1_000; i++ ) {
            foreach( string item in cases )
                CharSpanParser.TryParse<decimal?>( item.AsSpan(), out _ );
        }
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( allocated == 0, $"CharSpanParser.TryParse<decimal?> 分配 {allocated} B" );
    }

    /// <summary>
    /// 测试字节跨度可空 decimal 入口零分配(成功、回退与确定性非法)
    /// </summary>
    [Fact]
    public void TestTryParse_ByteSpanNullableDecimal_NoAllocation() {
        string[] texts = [
            "12345.678",
            "12,345.678",
            "79228162514264337593543950335",
            "0.12345678901234567890123456789",
            "79228162514264337593543950336",
            "1.23E5",
            new string( '9', 300 ),
        ];
        byte[][] cases = Array.ConvertAll( texts, Encoding.UTF8.GetBytes );
        for( int i = 0; i < 2_000; i++ ) {
            foreach( byte[] item in cases )
                ByteSpanParser.TryParse<decimal?>( item, out _ );
        }
        long before = GC.GetAllocatedBytesForCurrentThread();
        for( int i = 0; i < 1_000; i++ ) {
            foreach( byte[] item in cases )
                ByteSpanParser.TryParse<decimal?>( item, out _ );
        }
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( allocated == 0, $"ByteSpanParser.TryParse<decimal?> 分配 {allocated} B" );
    }

    #endregion

    #region string 目标分配对照

    /// <summary>
    /// 测试字符跨度 string 目标无额外堆分配
    /// </summary>
    [Fact]
    public void TestTryParse_CharSpanString_NoExtraAllocation() {
        const string text = "  hello world  ";
        ReadOnlySpan<char> cleaned = SpanCleaner.Clean( text.AsSpan() );
        for ( int i = 0; i < 2_000; i++ ) {
            CharSpanParser.TryParse<string>( text.AsSpan(), out string value );
            _stringSink = value;
            _stringSink = new string( cleaned );
        }
        long before = GC.GetAllocatedBytesForCurrentThread();
        for ( int i = 0; i < 1_000; i++ ) {
            CharSpanParser.TryParse<string>( text.AsSpan(), out string value );
            _stringSink = value;
        }
        long libraryAllocated = GC.GetAllocatedBytesForCurrentThread() - before;
        before = GC.GetAllocatedBytesForCurrentThread();
        for ( int i = 0; i < 1_000; i++ )
            _stringSink = new string( cleaned );
        long bclAllocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( libraryAllocated == bclAllocated, $"CharSpanParser.TryParse<string> 分配 {libraryAllocated} B,BCL 分配 {bclAllocated} B" );
    }

    /// <summary>
    /// 测试字节跨度 string 目标无额外堆分配
    /// </summary>
    [Fact]
    public void TestTryParse_ByteSpanString_NoExtraAllocation() {
        byte[] utf8 = Encoding.UTF8.GetBytes( "  hello world  " );
        ReadOnlySpan<byte> cleaned = SpanCleaner.Clean( utf8 );
        for ( int i = 0; i < 2_000; i++ ) {
            ByteSpanParser.TryParse<string>( utf8, out string value );
            _stringSink = value;
            _stringSink = Encoding.UTF8.GetString( cleaned );
        }
        long before = GC.GetAllocatedBytesForCurrentThread();
        for ( int i = 0; i < 1_000; i++ ) {
            ByteSpanParser.TryParse<string>( utf8, out string value );
            _stringSink = value;
        }
        long libraryAllocated = GC.GetAllocatedBytesForCurrentThread() - before;
        before = GC.GetAllocatedBytesForCurrentThread();
        for ( int i = 0; i < 1_000; i++ )
            _stringSink = Encoding.UTF8.GetString( cleaned );
        long bclAllocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( libraryAllocated == bclAllocated, $"ByteSpanParser.TryParse<string> 分配 {libraryAllocated} B,BCL 分配 {bclAllocated} B" );
    }

    #endregion

    #region 枚举目标零分配

    /// <summary>
    /// 测试字符跨度枚举目标零分配
    /// </summary>
    [Fact]
    public void TestTryParse_CharSpanEnum_NoAllocation() {
        ReadOnlySpan<char> name = "Running".AsSpan();
        ReadOnlySpan<char> numeric = "2".AsSpan();
        for ( int i = 0; i < 2_000; i++ ) {
            CharSpanParser.TryParse<TestStatus>( name, out TestStatus byName );
            _sink += (int)byName;
            CharSpanParser.TryParse<TestStatus>( numeric, false, out TestStatus byNumeric );
            _sink += (int)byNumeric;
        }
        long before = GC.GetAllocatedBytesForCurrentThread();
        for ( int i = 0; i < 1_000; i++ ) {
            CharSpanParser.TryParse<TestStatus>( name, out TestStatus byName );
            _sink += (int)byName;
            CharSpanParser.TryParse<TestStatus>( numeric, false, out TestStatus byNumeric );
            _sink += (int)byNumeric;
        }
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( allocated == 0, $"CharSpanParser 枚举入口分配 {allocated} B" );
    }

    /// <summary>
    /// 测试字节跨度枚举目标零分配
    /// </summary>
    [Fact]
    public void TestTryParse_ByteSpanEnum_NoAllocation() {
        ReadOnlySpan<byte> name = "Running"u8;
        ReadOnlySpan<byte> numeric = "2"u8;
        for ( int i = 0; i < 2_000; i++ ) {
            ByteSpanParser.TryParse<TestStatus>( name, out TestStatus byName );
            _sink += (int)byName;
            ByteSpanParser.TryParse<TestStatus>( numeric, false, out TestStatus byNumeric );
            _sink += (int)byNumeric;
        }
        long before = GC.GetAllocatedBytesForCurrentThread();
        for ( int i = 0; i < 1_000; i++ ) {
            ByteSpanParser.TryParse<TestStatus>( name, out TestStatus byName );
            _sink += (int)byName;
            ByteSpanParser.TryParse<TestStatus>( numeric, false, out TestStatus byNumeric );
            _sink += (int)byNumeric;
        }
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( allocated == 0, $"ByteSpanParser 枚举入口分配 {allocated} B" );
    }

    /// <summary>
    /// 测试字节跨度枚举 UTF-8 回退路径零分配
    /// </summary>
    [Fact]
    public void TestTryParse_ByteSpanEnumUtf8Fallback_NoAllocation() {
        ReadOnlySpan<byte> shortName = "Member01"u8;
        for ( int i = 0; i < 2_000; i++ )
            ByteSpanParser.TryParse<EnumBucketLookupTest.LargeLookupEnum>( shortName, out _ );
        byte[] wide = Encoding.UTF8.GetBytes( new string( 'ａ', 300 ) );
        long before = GC.GetAllocatedBytesForCurrentThread();
        for ( int i = 0; i < 1_000; i++ )
            ByteSpanParser.TryParse<EnumBucketLookupTest.LargeLookupEnum>( wide, out _ );
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( allocated == 0, $"ByteSpanParser 枚举 UTF-8 回退分配 {allocated} B" );
    }

    #endregion

    #region DateTimeOffset 目标零分配

    /// <summary>
    /// 测试字符跨度 DateTimeOffset 目标零分配
    /// </summary>
    [Fact]
    public void TestTryParse_CharSpanDateTimeOffset_NoAllocation() {
        ReadOnlySpan<char> iso = "2023-01-15T12:34:56+08:00".AsSpan();
        ReadOnlySpan<char> compact = "20230115123456".AsSpan();
        for ( int i = 0; i < 2_000; i++ ) {
            CharSpanParser.TryParse<DateTimeOffset>( iso, out _ );
            CharSpanParser.TryParse<DateTimeOffset>( compact, out _ );
        }
        long before = GC.GetAllocatedBytesForCurrentThread();
        for ( int i = 0; i < 1_000; i++ ) {
            CharSpanParser.TryParse<DateTimeOffset>( iso, out _ );
            CharSpanParser.TryParse<DateTimeOffset>( compact, out _ );
        }
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( allocated == 0, $"CharSpanParser.TryParse<DateTimeOffset> 分配 {allocated} B" );
    }

    /// <summary>
    /// 测试字节跨度 DateTimeOffset 目标零分配
    /// </summary>
    [Fact]
    public void TestTryParse_ByteSpanDateTimeOffset_NoAllocation() {
        ReadOnlySpan<byte> iso = "2023-01-15T12:34:56+08:00"u8;
        ReadOnlySpan<byte> compact = "20230115123456"u8;
        for ( int i = 0; i < 2_000; i++ ) {
            ByteSpanParser.TryParse<DateTimeOffset>( iso, out _ );
            ByteSpanParser.TryParse<DateTimeOffset>( compact, out _ );
        }
        long before = GC.GetAllocatedBytesForCurrentThread();
        for ( int i = 0; i < 1_000; i++ ) {
            ByteSpanParser.TryParse<DateTimeOffset>( iso, out _ );
            ByteSpanParser.TryParse<DateTimeOffset>( compact, out _ );
        }
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( allocated == 0, $"ByteSpanParser.TryParse<DateTimeOffset> 分配 {allocated} B" );
    }

    #endregion

    #region DateOnly 目标零分配

    /// <summary>
    /// 测试字符跨度 DateOnly 目标零分配
    /// </summary>
    [Fact]
    public void TestTryParse_CharSpanDateOnly_NoAllocation() {
        ReadOnlySpan<char> iso = "2023-01-15".AsSpan();
        ReadOnlySpan<char> compact = "20230115".AsSpan();
        for ( int i = 0; i < 2_000; i++ ) {
            CharSpanParser.TryParse<DateOnly>( iso, out _ );
            CharSpanParser.TryParse<DateOnly>( compact, out _ );
        }
        long before = GC.GetAllocatedBytesForCurrentThread();
        for ( int i = 0; i < 1_000; i++ ) {
            CharSpanParser.TryParse<DateOnly>( iso, out _ );
            CharSpanParser.TryParse<DateOnly>( compact, out _ );
        }
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( allocated == 0, $"CharSpanParser.TryParse<DateOnly> 分配 {allocated} B" );
    }

    /// <summary>
    /// 测试字节跨度 DateOnly 目标零分配
    /// </summary>
    [Fact]
    public void TestTryParse_ByteSpanDateOnly_NoAllocation() {
        ReadOnlySpan<byte> iso = "2023-01-15"u8;
        ReadOnlySpan<byte> compact = "20230115"u8;
        for ( int i = 0; i < 2_000; i++ ) {
            ByteSpanParser.TryParse<DateOnly>( iso, out _ );
            ByteSpanParser.TryParse<DateOnly>( compact, out _ );
        }
        long before = GC.GetAllocatedBytesForCurrentThread();
        for ( int i = 0; i < 1_000; i++ ) {
            ByteSpanParser.TryParse<DateOnly>( iso, out _ );
            ByteSpanParser.TryParse<DateOnly>( compact, out _ );
        }
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( allocated == 0, $"ByteSpanParser.TryParse<DateOnly> 分配 {allocated} B" );
    }

    #endregion

    #region TimeOnly 目标零分配

    /// <summary>
    /// 测试字符跨度 TimeOnly 目标零分配
    /// </summary>
    [Fact]
    public void TestTryParse_CharSpanTimeOnly_NoAllocation() {
        ReadOnlySpan<char> time = "12:34:56".AsSpan();
        ReadOnlySpan<char> nonPadded = "1:2:3".AsSpan();
        for ( int i = 0; i < 2_000; i++ ) {
            CharSpanParser.TryParse<TimeOnly>( time, out _ );
            CharSpanParser.TryParse<TimeOnly>( nonPadded, out _ );
        }
        long before = GC.GetAllocatedBytesForCurrentThread();
        for ( int i = 0; i < 1_000; i++ ) {
            CharSpanParser.TryParse<TimeOnly>( time, out _ );
            CharSpanParser.TryParse<TimeOnly>( nonPadded, out _ );
        }
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( allocated == 0, $"CharSpanParser.TryParse<TimeOnly> 分配 {allocated} B" );
    }

    /// <summary>
    /// 测试字节跨度 TimeOnly 目标零分配
    /// </summary>
    [Fact]
    public void TestTryParse_ByteSpanTimeOnly_NoAllocation() {
        ReadOnlySpan<byte> time = "12:34:56"u8;
        ReadOnlySpan<byte> nonPadded = "1:2:3"u8;
        for ( int i = 0; i < 2_000; i++ ) {
            ByteSpanParser.TryParse<TimeOnly>( time, out _ );
            ByteSpanParser.TryParse<TimeOnly>( nonPadded, out _ );
        }
        long before = GC.GetAllocatedBytesForCurrentThread();
        for ( int i = 0; i < 1_000; i++ ) {
            ByteSpanParser.TryParse<TimeOnly>( time, out _ );
            ByteSpanParser.TryParse<TimeOnly>( nonPadded, out _ );
        }
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( allocated == 0, $"ByteSpanParser.TryParse<TimeOnly> 分配 {allocated} B" );
    }

    #endregion

    #region TimeSpan 目标零分配

    /// <summary>
    /// 测试字符跨度 TimeSpan 目标零分配
    /// </summary>
    [Fact]
    public void TestTryParse_CharSpanTimeSpan_NoAllocation() {
        ReadOnlySpan<char> duration = "1h30m".AsSpan();
        ReadOnlySpan<char> standard = "01:30:00".AsSpan();
        for ( int i = 0; i < 2_000; i++ ) {
            CharSpanParser.TryParse<TimeSpan>( duration, out _ );
            CharSpanParser.TryParse<TimeSpan>( standard, out _ );
        }
        long before = GC.GetAllocatedBytesForCurrentThread();
        for ( int i = 0; i < 1_000; i++ ) {
            CharSpanParser.TryParse<TimeSpan>( duration, out _ );
            CharSpanParser.TryParse<TimeSpan>( standard, out _ );
        }
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( allocated == 0, $"CharSpanParser.TryParse<TimeSpan> 分配 {allocated} B" );
    }

    /// <summary>
    /// 测试字节跨度 TimeSpan 目标零分配
    /// </summary>
    [Fact]
    public void TestTryParse_ByteSpanTimeSpan_NoAllocation() {
        ReadOnlySpan<byte> duration = "1h30m"u8;
        ReadOnlySpan<byte> standard = "01:30:00"u8;
        for ( int i = 0; i < 2_000; i++ ) {
            ByteSpanParser.TryParse<TimeSpan>( duration, out _ );
            ByteSpanParser.TryParse<TimeSpan>( standard, out _ );
        }
        long before = GC.GetAllocatedBytesForCurrentThread();
        for ( int i = 0; i < 1_000; i++ ) {
            ByteSpanParser.TryParse<TimeSpan>( duration, out _ );
            ByteSpanParser.TryParse<TimeSpan>( standard, out _ );
        }
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( allocated == 0, $"ByteSpanParser.TryParse<TimeSpan> 分配 {allocated} B" );
    }

    /// <summary>
    /// 测试字符跨度 TimeSpan 小数分量零分配
    /// </summary>
    [Fact]
    public void TestTryParse_CharSpanTimeSpanFraction_NoAllocation() {
        ReadOnlySpan<char> fraction = "1.5h".AsSpan();
        for ( int i = 0; i < 2_000; i++ )
            CharSpanParser.TryParse<TimeSpan>( fraction, out _ );
        long before = GC.GetAllocatedBytesForCurrentThread();
        for ( int i = 0; i < 1_000; i++ )
            CharSpanParser.TryParse<TimeSpan>( fraction, out _ );
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( allocated == 0, $"CharSpanParser.TryParse<TimeSpan> 小数分量 分配 {allocated} B" );
    }

    /// <summary>
    /// 测试字节跨度 TimeSpan 小数分量零分配
    /// </summary>
    [Fact]
    public void TestTryParse_ByteSpanTimeSpanFraction_NoAllocation() {
        ReadOnlySpan<byte> fraction = "1.5h"u8;
        for ( int i = 0; i < 2_000; i++ )
            ByteSpanParser.TryParse<TimeSpan>( fraction, out _ );
        long before = GC.GetAllocatedBytesForCurrentThread();
        for ( int i = 0; i < 1_000; i++ )
            ByteSpanParser.TryParse<TimeSpan>( fraction, out _ );
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( allocated == 0, $"ByteSpanParser.TryParse<TimeSpan> 小数分量 分配 {allocated} B" );
    }

    /// <summary>
    /// 测试 TimeSpan 超长转码输入零分配
    /// </summary>
    [Fact]
    public void TestTryParse_TimeSpanLongInput_NoAllocation() {
        byte[] asciiLong = Encoding.UTF8.GetBytes( new string( 'x', 300 ) );
        byte[] wideLong = Encoding.UTF8.GetBytes( new string( 'ａ', 300 ) );
        for ( int i = 0; i < 2_000; i++ )
            TimeSpanParser.TryParse( "10s".AsSpan(), out _ );
        long before = GC.GetAllocatedBytesForCurrentThread();
        for ( int i = 0; i < 1_000; i++ ) {
            TimeSpanParser.TryParse( asciiLong, out _ );
            TimeSpanParser.TryParse( wideLong, out _ );
        }
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True( allocated == 0, $"TimeSpanParser 超长转码输入分配 {allocated} B" );
    }

    #endregion

    #region short 目标零分配

    /// <summary>
    /// 测试字符跨度 short 状态机各形状零分配
    /// </summary>
    [Fact]
    public void TestTryParse_CharSpanShort_NoAllocation() {
        string[] cases = [ "1234", "-1234", "+1234", "1,234", "-1234.56", "0x7FFF", "32768", "1234abc", "abc" ];
        foreach ( string text in cases ) {
            ReadOnlySpan<char> span = text.AsSpan();
            for ( int i = 0; i < 2_000; i++ )
                CharSpanParser.TryParse<short>( span, out _ );
            long before = GC.GetAllocatedBytesForCurrentThread();
            for ( int i = 0; i < 1_000; i++ )
                CharSpanParser.TryParse<short>( span, out _ );
            long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            Assert.True( allocated == 0, $"CharSpanParser.TryParse<short> '{text}' 分配 {allocated} B" );
        }
    }

    /// <summary>
    /// 测试字节跨度 short 状态机各形状零分配
    /// </summary>
    [Fact]
    public void TestTryParse_ByteSpanShort_NoAllocation() {
        string[] cases = [ "1234", "-1234", "+1234", "1,234", "-1234.56", "0x7FFF", "32768", "1234abc", "abc" ];
        foreach ( string text in cases ) {
            byte[] utf8 = Encoding.UTF8.GetBytes( text );
            for ( int i = 0; i < 2_000; i++ )
                ByteSpanParser.TryParse<short>( utf8, out _ );
            long before = GC.GetAllocatedBytesForCurrentThread();
            for ( int i = 0; i < 1_000; i++ )
                ByteSpanParser.TryParse<short>( utf8, out _ );
            long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            Assert.True( allocated == 0, $"ByteSpanParser.TryParse<short> '{text}' 分配 {allocated} B" );
        }
    }

    #endregion

    #region ushort 目标零分配

    /// <summary>
    /// 测试字符跨度 ushort 状态机各形状零分配
    /// </summary>
    [Fact]
    public void TestTryParse_CharSpanUShort_NoAllocation() {
        string[] cases = [ "1234", "+1234", "-0", "-1", "1,234", "65,535", "1234.56", "0xFFFF", "65536", "1234abc", "abc" ];
        foreach ( string text in cases ) {
            ReadOnlySpan<char> span = text.AsSpan();
            for ( int i = 0; i < 2_000; i++ )
                CharSpanParser.TryParse<ushort>( span, out _ );
            long before = GC.GetAllocatedBytesForCurrentThread();
            for ( int i = 0; i < 1_000; i++ )
                CharSpanParser.TryParse<ushort>( span, out _ );
            long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            Assert.True( allocated == 0, $"CharSpanParser.TryParse<ushort> '{text}' 分配 {allocated} B" );
        }
    }

    /// <summary>
    /// 测试字节跨度 ushort 状态机各形状零分配
    /// </summary>
    [Fact]
    public void TestTryParse_ByteSpanUShort_NoAllocation() {
        string[] cases = [ "1234", "+1234", "-0", "-1", "1,234", "65,535", "1234.56", "0xFFFF", "65536", "1234abc", "abc" ];
        foreach ( string text in cases ) {
            byte[] utf8 = Encoding.UTF8.GetBytes( text );
            for ( int i = 0; i < 2_000; i++ )
                ByteSpanParser.TryParse<ushort>( utf8, out _ );
            long before = GC.GetAllocatedBytesForCurrentThread();
            for ( int i = 0; i < 1_000; i++ )
                ByteSpanParser.TryParse<ushort>( utf8, out _ );
            long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            Assert.True( allocated == 0, $"ByteSpanParser.TryParse<ushort> '{text}' 分配 {allocated} B" );
        }
    }

    #endregion

    #region byte 目标零分配

    /// <summary>
    /// 测试字符跨度 byte 状态机各形状零分配
    /// </summary>
    [Fact]
    public void TestTryParse_CharSpanByte_NoAllocation() {
        string[] cases = [ "123", "+123", "-0", "-1", "0,255", "2,55", "1,234", "123.45", "0xFF", "256", "123abc", "abc" ];
        foreach ( string text in cases ) {
            ReadOnlySpan<char> span = text.AsSpan();
            for ( int i = 0; i < 2_000; i++ )
                CharSpanParser.TryParse<byte>( span, out _ );
            long before = GC.GetAllocatedBytesForCurrentThread();
            for ( int i = 0; i < 1_000; i++ )
                CharSpanParser.TryParse<byte>( span, out _ );
            long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            Assert.True( allocated == 0, $"CharSpanParser.TryParse<byte> '{text}' 分配 {allocated} B" );
        }
    }

    /// <summary>
    /// 测试字节跨度 byte 状态机各形状零分配
    /// </summary>
    [Fact]
    public void TestTryParse_ByteSpanByte_NoAllocation() {
        string[] cases = [ "123", "+123", "-0", "-1", "0,255", "2,55", "1,234", "123.45", "0xFF", "256", "123abc", "abc" ];
        foreach ( string text in cases ) {
            byte[] utf8 = Encoding.UTF8.GetBytes( text );
            for ( int i = 0; i < 2_000; i++ )
                ByteSpanParser.TryParse<byte>( utf8, out _ );
            long before = GC.GetAllocatedBytesForCurrentThread();
            for ( int i = 0; i < 1_000; i++ )
                ByteSpanParser.TryParse<byte>( utf8, out _ );
            long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            Assert.True( allocated == 0, $"ByteSpanParser.TryParse<byte> '{text}' 分配 {allocated} B" );
        }
    }

    #endregion

    #region sbyte 目标零分配

    /// <summary>
    /// 测试字符跨度 sbyte 状态机各形状零分配
    /// </summary>
    [Fact]
    public void TestTryParse_CharSpanSByte_NoAllocation() {
        string[] cases = [ "123", "+123", "-128", "-123", "0,127", "-0,128", "-1,23", "0,128", "1,234", "123.45", "-123.45", "0x7F", "0x80", "128", "-129", "123abc", "abc" ];
        foreach ( string text in cases ) {
            ReadOnlySpan<char> span = text.AsSpan();
            for ( int i = 0; i < 2_000; i++ )
                CharSpanParser.TryParse<sbyte>( span, out _ );
            long before = GC.GetAllocatedBytesForCurrentThread();
            for ( int i = 0; i < 1_000; i++ )
                CharSpanParser.TryParse<sbyte>( span, out _ );
            long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            Assert.True( allocated == 0, $"CharSpanParser.TryParse<sbyte> '{text}' 分配 {allocated} B" );
        }
    }

    /// <summary>
    /// 测试字节跨度 sbyte 状态机各形状零分配
    /// </summary>
    [Fact]
    public void TestTryParse_ByteSpanSByte_NoAllocation() {
        string[] cases = [ "123", "+123", "-128", "-123", "0,127", "-0,128", "-1,23", "0,128", "1,234", "123.45", "-123.45", "0x7F", "0x80", "128", "-129", "123abc", "abc" ];
        foreach ( string text in cases ) {
            byte[] utf8 = Encoding.UTF8.GetBytes( text );
            for ( int i = 0; i < 2_000; i++ )
                ByteSpanParser.TryParse<sbyte>( utf8, out _ );
            long before = GC.GetAllocatedBytesForCurrentThread();
            for ( int i = 0; i < 1_000; i++ )
                ByteSpanParser.TryParse<sbyte>( utf8, out _ );
            long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            Assert.True( allocated == 0, $"ByteSpanParser.TryParse<sbyte> '{text}' 分配 {allocated} B" );
        }
    }

    #endregion

    #region uint 目标零分配

    /// <summary>
    /// 测试字符跨度 uint 状态机各形状零分配
    /// </summary>
    [Fact]
    public void TestTryParse_CharSpanUInt_NoAllocation() {
        string[] cases = [ "123456", "+123456", "-0", "-1", "4,294,967,295", "5,000,000,000", "-1,23", "1,234,567", "123456.45", "0xFFFFFFFF", "0x100000000", "4294967296", "123456abc", "abc" ];
        foreach ( string text in cases ) {
            ReadOnlySpan<char> span = text.AsSpan();
            for ( int i = 0; i < 2_000; i++ )
                CharSpanParser.TryParse<uint>( span, out _ );
            long before = GC.GetAllocatedBytesForCurrentThread();
            for ( int i = 0; i < 1_000; i++ )
                CharSpanParser.TryParse<uint>( span, out _ );
            long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            Assert.True( allocated == 0, $"CharSpanParser.TryParse<uint> '{text}' 分配 {allocated} B" );
        }
    }

    /// <summary>
    /// 测试字节跨度 uint 状态机各形状零分配
    /// </summary>
    [Fact]
    public void TestTryParse_ByteSpanUInt_NoAllocation() {
        string[] cases = [ "123456", "+123456", "-0", "-1", "4,294,967,295", "5,000,000,000", "-1,23", "1,234,567", "123456.45", "0xFFFFFFFF", "0x100000000", "4294967296", "123456abc", "abc" ];
        foreach ( string text in cases ) {
            byte[] utf8 = Encoding.UTF8.GetBytes( text );
            for ( int i = 0; i < 2_000; i++ )
                ByteSpanParser.TryParse<uint>( utf8, out _ );
            long before = GC.GetAllocatedBytesForCurrentThread();
            for ( int i = 0; i < 1_000; i++ )
                ByteSpanParser.TryParse<uint>( utf8, out _ );
            long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            Assert.True( allocated == 0, $"ByteSpanParser.TryParse<uint> '{text}' 分配 {allocated} B" );
        }
    }

    #endregion

    #region ulong 目标零分配

    /// <summary>
    /// 测试字符跨度 ulong 状态机各形状零分配
    /// </summary>
    [Fact]
    public void TestTryParse_CharSpanULong_NoAllocation() {
        string[] cases = [ "1234567890", "+1234567890", "-0", "-1", "18,446,744,073,709,551,615", "19,999,999,999,999,999,999", "-1,23", "1,234,567,890", "1234567890.45", "0xFFFFFFFFFFFFFFFF", "0x10000000000000000", "18446744073709551616", "1234567890abc", "abc" ];
        foreach ( string text in cases ) {
            ReadOnlySpan<char> span = text.AsSpan();
            for ( int i = 0; i < 2_000; i++ )
                CharSpanParser.TryParse<ulong>( span, out _ );
            long before = GC.GetAllocatedBytesForCurrentThread();
            for ( int i = 0; i < 1_000; i++ )
                CharSpanParser.TryParse<ulong>( span, out _ );
            long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            Assert.True( allocated == 0, $"CharSpanParser.TryParse<ulong> '{text}' 分配 {allocated} B" );
        }
    }

    /// <summary>
    /// 测试字节跨度 ulong 状态机各形状零分配
    /// </summary>
    [Fact]
    public void TestTryParse_ByteSpanULong_NoAllocation() {
        string[] cases = [ "1234567890", "+1234567890", "-0", "-1", "18,446,744,073,709,551,615", "19,999,999,999,999,999,999", "-1,23", "1,234,567,890", "1234567890.45", "0xFFFFFFFFFFFFFFFF", "0x10000000000000000", "18446744073709551616", "1234567890abc", "abc" ];
        foreach ( string text in cases ) {
            byte[] utf8 = Encoding.UTF8.GetBytes( text );
            for ( int i = 0; i < 2_000; i++ )
                ByteSpanParser.TryParse<ulong>( utf8, out _ );
            long before = GC.GetAllocatedBytesForCurrentThread();
            for ( int i = 0; i < 1_000; i++ )
                ByteSpanParser.TryParse<ulong>( utf8, out _ );
            long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            Assert.True( allocated == 0, $"ByteSpanParser.TryParse<ulong> '{text}' 分配 {allocated} B" );
        }
    }

    #endregion

    #region float 目标零分配

    /// <summary>
    /// 测试字符跨度 float 简单快路径与回退各形状零分配
    /// </summary>
    [Fact]
    public void TestTryParse_CharSpanFloat_NoAllocation() {
        string[] cases = [ "123.456", "-99.99", "0.0001", "12,345.678", "1.2345678E+10", "3.4028235E+38", "NaN", "Infinity", "1.2.3", "123.45abc", "abc" ];
        foreach ( string text in cases ) {
            ReadOnlySpan<char> span = text.AsSpan();
            for ( int i = 0; i < 2_000; i++ )
                CharSpanParser.TryParse<float>( span, out _ );
            long before = GC.GetAllocatedBytesForCurrentThread();
            for ( int i = 0; i < 1_000; i++ )
                CharSpanParser.TryParse<float>( span, out _ );
            long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            Assert.True( allocated == 0, $"CharSpanParser.TryParse<float> '{text}' 分配 {allocated} B" );
        }
    }

    /// <summary>
    /// 测试字节跨度 float 简单快路径与回退各形状零分配
    /// </summary>
    [Fact]
    public void TestTryParse_ByteSpanFloat_NoAllocation() {
        string[] cases = [ "123.456", "-99.99", "0.0001", "12,345.678", "1.2345678E+10", "3.4028235E+38", "NaN", "Infinity", "1.2.3", "123.45abc", "abc" ];
        foreach ( string text in cases ) {
            byte[] utf8 = Encoding.UTF8.GetBytes( text );
            for ( int i = 0; i < 2_000; i++ )
                ByteSpanParser.TryParse<float>( utf8, out _ );
            long before = GC.GetAllocatedBytesForCurrentThread();
            for ( int i = 0; i < 1_000; i++ )
                ByteSpanParser.TryParse<float>( utf8, out _ );
            long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            Assert.True( allocated == 0, $"ByteSpanParser.TryParse<float> '{text}' 分配 {allocated} B" );
        }
    }

    #endregion

    #region char 目标零分配

    /// <summary>
    /// 测试字符跨度 char 各形状零分配
    /// </summary>
    [Fact]
    public void TestTryParse_CharSpanChar_NoAllocation() {
        string[] cases = [ "A", "5", "é", "中", "😀", "ab", "", "   ", "\"A\"", "\uFFFD" ];
        foreach ( string text in cases ) {
            ReadOnlySpan<char> span = text.AsSpan();
            for ( int i = 0; i < 2_000; i++ )
                CharSpanParser.TryParse<char>( span, out _ );
            long before = GC.GetAllocatedBytesForCurrentThread();
            for ( int i = 0; i < 1_000; i++ )
                CharSpanParser.TryParse<char>( span, out _ );
            long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            Assert.True( allocated == 0, $"CharSpanParser.TryParse<char> '{text}' 分配 {allocated} B" );
        }
    }

    /// <summary>
    /// 测试字节跨度 char 的 ASCII/2/3/4 字节与非法 UTF-8 零分配
    /// </summary>
    [Fact]
    public void TestTryParse_ByteSpanChar_NoAllocation() {
        string[] cases = [ "A", "5", "é", "中", "😀", "ab", "", "   ", "\"A\"", "\uFFFD" ];
        foreach ( string text in cases ) {
            byte[] utf8 = Encoding.UTF8.GetBytes( text );
            for ( int i = 0; i < 2_000; i++ )
                ByteSpanParser.TryParse<char>( utf8, out _ );
            long before = GC.GetAllocatedBytesForCurrentThread();
            for ( int i = 0; i < 1_000; i++ )
                ByteSpanParser.TryParse<char>( utf8, out _ );
            long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            Assert.True( allocated == 0, $"ByteSpanParser.TryParse<char> '{text}' 分配 {allocated} B" );
        }
        byte[][] invalidCases = [
            [ 0xFF ], [ 0x80 ], [ 0xC3 ], [ 0xF0 ],
            [ 0xC0, 0x80 ], [ 0xC1, 0xBF ], [ 0xC3, 0x41 ], [ 0xE4, 0xB8 ], [ 0x80, 0x80 ], [ 0xFF, 0xFF ],
            [ 0xE0, 0x80, 0x80 ], [ 0xED, 0xA0, 0x80 ], [ 0xE4, 0xB8, 0x41 ], [ 0xF0, 0x9F, 0x98 ],
            [ 0xF0, 0x9F, 0x98, 0x80 ],
        ];
        foreach ( byte[] invalid in invalidCases ) {
            for ( int i = 0; i < 2_000; i++ )
                ByteSpanParser.TryParse<char>( invalid, out _ );
            long invalidBefore = GC.GetAllocatedBytesForCurrentThread();
            for ( int i = 0; i < 1_000; i++ )
                ByteSpanParser.TryParse<char>( invalid, out _ );
            long allocated = GC.GetAllocatedBytesForCurrentThread() - invalidBefore;
            Assert.True( allocated == 0, $"ByteSpanParser.TryParse<char> {Convert.ToHexString( invalid )} 分配 {allocated} B" );
        }
    }

    #endregion

    #region 不清洗入口零分配

    /// <summary>
    /// 测试不清洗入口各目标零分配
    /// </summary>
    [Fact]
    public void TestTryParse_UncleanEntries_NoAllocation() {
        string[] texts = [ " 123 ", "123", "1,234", "1.5", "abc" ];
        foreach ( string text in texts ) {
            ReadOnlySpan<char> span = text.AsSpan();
            byte[] utf8 = Encoding.UTF8.GetBytes( text );
            for ( int i = 0; i < 2_000; i++ ) {
                CharSpanParser.TryParse<sbyte>( span, false, out _ );
                CharSpanParser.TryParse<uint>( span, false, out _ );
                CharSpanParser.TryParse<ulong>( span, false, out _ );
                CharSpanParser.TryParse<float>( span, false, out _ );
                CharSpanParser.TryParse<char>( span, false, out _ );
                ByteSpanParser.TryParse<sbyte>( utf8, false, out _ );
                ByteSpanParser.TryParse<uint>( utf8, false, out _ );
                ByteSpanParser.TryParse<ulong>( utf8, false, out _ );
                ByteSpanParser.TryParse<float>( utf8, false, out _ );
                ByteSpanParser.TryParse<char>( utf8, false, out _ );
            }
            long before = GC.GetAllocatedBytesForCurrentThread();
            for ( int i = 0; i < 1_000; i++ ) {
                CharSpanParser.TryParse<sbyte>( span, false, out _ );
                CharSpanParser.TryParse<uint>( span, false, out _ );
                CharSpanParser.TryParse<ulong>( span, false, out _ );
                CharSpanParser.TryParse<float>( span, false, out _ );
                CharSpanParser.TryParse<char>( span, false, out _ );
                ByteSpanParser.TryParse<sbyte>( utf8, false, out _ );
                ByteSpanParser.TryParse<uint>( utf8, false, out _ );
                ByteSpanParser.TryParse<ulong>( utf8, false, out _ );
                ByteSpanParser.TryParse<float>( utf8, false, out _ );
                ByteSpanParser.TryParse<char>( utf8, false, out _ );
            }
            long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            Assert.True( allocated == 0, $"不清洗入口 '{text}' 分配 {allocated} B" );
        }
    }

    #endregion
}
