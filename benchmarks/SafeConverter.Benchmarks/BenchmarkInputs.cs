namespace SafeConverterBenchmarks;

/// <summary>
/// 基准输入。静态字段在进程启动时构造,不进入测量区间。
/// 使用固定输入而非随机轮换,保证跨次运行、跨机器可比。
/// 数值/枚举输入刻意经数组取值并轮换:const/字面量会被 JIT 常量折叠,
/// 单一不变输入还可能被循环外提,使简单转换测出 0 ns,失去回归意义。
/// </summary>
internal static class BenchmarkInputs {

    /// <summary>微操作基准每次调用处理的样本数,配合 OperationsPerInvoke 折算为单次操作成本</summary>
    public const int SampleCount = 16;

    public static readonly string Number = "123456789";

    public static readonly string Dirty = "abc";

    public static readonly string Decimal = "123456.789";

    public static readonly string DateTimeText = "2023-01-15 12:34:56";

    public static readonly string CompactDateTime = "20230115123456";

    public static readonly string TrueString = "true";

    public static readonly string Guid = "83B0233C-A24F-49FD-8083-1337209EBC9A";

    public static readonly string EnumName = "Green";

    public static readonly int[] IntValues = CreateIntValues();

    public static readonly object[] BoxedInts = CreateBoxedInts();

    public static readonly long[] ByteRangeLongs = CreateByteRangeLongs();

    public static readonly long[] OverflowLongs = CreateOverflowLongs();

    public static readonly ProbeColor[] EnumValues = CreateEnumValues();

    public static readonly byte[][] Buffers = CreateBuffers();

    private static int[] CreateIntValues() {
        var values = new int[SampleCount];
        for ( int i = 0; i < values.Length; i++ )
            values[i] = 123456789 + i;
        return values;
    }

    private static object[] CreateBoxedInts() {
        var values = new object[SampleCount];
        for ( int i = 0; i < values.Length; i++ )
            values[i] = 123456789 + i;
        return values;
    }

    private static long[] CreateByteRangeLongs() {
        var values = new long[SampleCount];
        for ( int i = 0; i < values.Length; i++ )
            values[i] = 20 + i * 10;
        return values;
    }

    private static long[] CreateOverflowLongs() {
        var values = new long[SampleCount];
        for ( int i = 0; i < values.Length; i++ )
            values[i] = 300 + i;
        return values;
    }

    private static ProbeColor[] CreateEnumValues() {
        var values = new ProbeColor[SampleCount];
        for ( int i = 0; i < values.Length; i++ )
            values[i] = (ProbeColor)( i % 3 + 1 );
        return values;
    }

    private static byte[][] CreateBuffers() {
        var values = new byte[SampleCount][];
        for ( int i = 0; i < values.Length; i++ )
            values[i] = new byte[] { (byte)( i + 1 ), 2, 3, 4, 5, 6, 7, 8 };
        return values;
    }
}
