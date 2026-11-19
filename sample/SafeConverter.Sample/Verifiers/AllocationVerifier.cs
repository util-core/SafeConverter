using System.Runtime.CompilerServices;

namespace SafeConverter.Sample.Verifiers;

/// <summary>
/// 原生镜像分配护栏
/// </summary>
public static class AllocationVerifier {
    /// <summary>
    /// 防止死代码消除的累加器
    /// </summary>
    private static long _sink;

    /// <summary>
    /// 验证装箱往返与字符跨度泛型入口在原生镜像中的分配
    /// </summary>
    public static void Verify() {
        for( int i = 0; i < 10_000; i++ ) {
            _sink += BoxRoundTrip<int>( 1 );
            _sink += UnsafeRoundTrip<int>( 1 );
            CharSpanParser.TryParse<int>( "42".AsSpan(), out int warmup );
            _sink += warmup;
            SafeConvert.TryTo<long, int>( 42L, out _ );
            SafeConvert.TryToInt32( 42L, out _ );
            SafeConvert.TryToTimeSpan( 123L, out _ );
            SafeConvert.TryToDateTimeOffset( new DateTime( 2023, 1, 1 ), out _ );
            SafeConvert.TryToChar( 'A', out _ );
        }
        long boxBefore = GC.GetAllocatedBytesForCurrentThread();
        for( int i = 0; i < 10_000; i++ )
            _sink += BoxRoundTrip<int>( 1 );
        long boxed = GC.GetAllocatedBytesForCurrentThread() - boxBefore;
        long unsafeBefore = GC.GetAllocatedBytesForCurrentThread();
        for( int i = 0; i < 10_000; i++ )
            _sink += UnsafeRoundTrip<int>( 1 );
        long unboxed = GC.GetAllocatedBytesForCurrentThread() - unsafeBefore;
        long pathBefore = GC.GetAllocatedBytesForCurrentThread();
        for( int i = 0; i < 10_000; i++ ) {
            CharSpanParser.TryParse<int>( "42".AsSpan(), out int parsed );
            _sink += parsed;
        }
        long path = GC.GetAllocatedBytesForCurrentThread() - pathBefore;
        long genericBefore = GC.GetAllocatedBytesForCurrentThread();
        for( int i = 0; i < 10_000; i++ ) {
            SafeConvert.TryTo<long, int>( 42L, out _ );
            SafeConvert.TryToInt32( 42L, out _ );
            SafeConvert.TryToTimeSpan( 123L, out _ );
            SafeConvert.TryToDateTimeOffset( new DateTime( 2023, 1, 1 ), out _ );
            SafeConvert.TryToChar( 'A', out _ );
        }
        long generic = GC.GetAllocatedBytesForCurrentThread() - genericBefore;
        Console.WriteLine( $"Allocation: box={boxed} B, unsafe={unboxed} B, TryToSpan={path} B, generic={generic} B" );
        if( boxed != 0 || unboxed != 0 || path != 0 || generic != 0 )
            throw new InvalidOperationException( "原生镜像中存在非零分配" );
    }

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
}
