using System;
using BenchmarkDotNet.Attributes;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// TryTo&lt;TInput,TResult&gt; 分派顺序对照:每个用例固定执行 16 次,
/// 用 OperationsPerInvoke 折算为单次成本,降低 delegate 开销占比。
/// 值类型目标由 JIT 折叠为单一分支,顺序无关;引用类型目标只剩
/// byte[] / object / string 三个运行期比较,用于验证高频目标前置的收益。
/// </summary>
[MemoryDiagnoser]
[ShortRunJob]
public class TryToTwoGenericOrderBenchmarks {
    private const int Ops = 16;

    private readonly string[] _strings;
    private readonly object[] _stringObjects;
    private readonly object[] _boxedInts;
    private readonly byte[][] _buffers;
    private readonly long[] _longs;

    public TryToTwoGenericOrderBenchmarks() {
        _strings = new string[Ops];
        _stringObjects = new object[Ops];
        _boxedInts = new object[Ops];
        _buffers = new byte[Ops][];
        _longs = new long[Ops];
        for ( int i = 0; i < Ops; i++ ) {
            _strings[i] = "value-" + i;
            _stringObjects[i] = _strings[i];
            _boxedInts[i] = 123456789 + i;
            _buffers[i] = new byte[] { (byte)i, (byte)( i + 1 ), (byte)( i + 2 ), (byte)( i + 3 ) };
            _longs[i] = 123456789L + i;
        }
    }

    [GlobalSetup]
    public void Validate() {
        Ensure( SafeConvert.TryTo<string, string>( _strings[0], out string text ) && text == _strings[0], "string -> string" );
        Ensure( SafeConvert.TryTo<string, object>( _strings[0], out object obj ) && ReferenceEquals( obj, _strings[0] ), "string -> object" );
        Ensure( SafeConvert.TryTo<byte[], byte[]>( _buffers[0], out byte[] bytes ) && ReferenceEquals( bytes, _buffers[0] ), "byte[] -> byte[]" );
        Ensure( SafeConvert.TryTo<long, int>( _longs[0], out int number ) && number == 123456789, "long -> int" );
        Ensure( SafeConvert.TryTo<object, string>( _stringObjects[0], out string fromObject ) && fromObject == _strings[0], "object(string) -> string" );
        Ensure( SafeConvert.TryTo<object, object>( _stringObjects[0], out object identity ) && ReferenceEquals( identity, _strings[0] ), "object -> object" );
        Ensure( SafeConvert.TryTo<object, int>( _boxedInts[0], out int fromBoxed ) && fromBoxed == 123456789, "object(int) -> int" );
    }

    private static void Ensure( bool success, string caseName ) {
        if ( success == false )
            throw new InvalidOperationException( $"{caseName}: 期望成功,实际失败" );
    }

    #region 引用类型目标(顺序敏感)

    [Benchmark( OperationsPerInvoke = Ops )]
    public int StringTarget_StringSource() {
        int sum = 0;
        for ( int i = 0; i < Ops; i++ )
            sum += SafeConvert.TryTo<string, string>( _strings[i], out string value ) ? value.Length : 0;
        return sum;
    }

    [Benchmark( OperationsPerInvoke = Ops )]
    public int ObjectTarget_StringSource() {
        int sum = 0;
        for ( int i = 0; i < Ops; i++ )
            sum += SafeConvert.TryTo<string, object>( _strings[i], out object value ) ? 1 : 0;
        return sum;
    }

    [Benchmark( OperationsPerInvoke = Ops )]
    public int BytesTarget_BytesSource() {
        int sum = 0;
        for ( int i = 0; i < Ops; i++ )
            sum += SafeConvert.TryTo<byte[], byte[]>( _buffers[i], out byte[] value ) ? value.Length : 0;
        return sum;
    }

    #endregion

    #region 值类型目标(顺序无关,对照)

    [Benchmark( OperationsPerInvoke = Ops )]
    public int IntTarget_LongSource() {
        int sum = 0;
        for ( int i = 0; i < Ops; i++ )
            sum += SafeConvert.TryTo<long, int>( _longs[i], out int value ) ? value : 0;
        return sum;
    }

    #endregion

    #region object 输入(验证顶部 typeof(TInput) 分派)

    [Benchmark( OperationsPerInvoke = Ops )]
    public int StringTarget_ObjectSource() {
        int sum = 0;
        for ( int i = 0; i < Ops; i++ )
            sum += SafeConvert.TryTo<object, string>( _stringObjects[i], out string value ) ? value.Length : 0;
        return sum;
    }

    [Benchmark( OperationsPerInvoke = Ops )]
    public int ObjectTarget_ObjectSource() {
        int sum = 0;
        for ( int i = 0; i < Ops; i++ )
            sum += SafeConvert.TryTo<object, object>( _stringObjects[i], out object value ) ? 1 : 0;
        return sum;
    }

    [Benchmark( OperationsPerInvoke = Ops )]
    public int IntTarget_ObjectSource() {
        int sum = 0;
        for ( int i = 0; i < Ops; i++ )
            sum += SafeConvert.TryTo<object, int>( _boxedInts[i], out int value ) ? value : 0;
        return sum;
    }

    #endregion
}
