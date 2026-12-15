using System;
using System.Runtime.CompilerServices;
using System.Globalization;
using BenchmarkDotNet.Attributes;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// 基础类型转换表统一用例矩阵:每个方法各 10 行,Convert.ToXXX 与 SafeConvert 同输入对照。
/// </summary>
[MemoryDiagnoser]
[WarmupCount(1)]
[IterationCount(3)]
[IterationTime(100)]
public class BasicTryToBoolBenchmarks {
    private int _cursor;

    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private string SampleString() => BasicConvertInputs.Strings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private string SampleInvalidString() => BasicConvertInputs.InvalidStrings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedInt() => BasicConvertInputs.BoxedInts[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedLong() => BasicConvertInputs.BoxedLongs[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedString() => BasicConvertInputs.BoxedStrings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedDecimal() => BasicConvertInputs.BoxedDecimals[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedEnum() => BasicConvertInputs.BoxedEnums[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedBytes() => BasicConvertInputs.BoxedByteArrays[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedNull() => BasicConvertInputs.BoxedNulls[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleUnsupported() => BasicConvertInputs.Unsupported[_cursor++ & 15];

    [Benchmark]
    public bool Convert_String() {
        try {
            return Convert.ToBoolean( SampleString(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public bool SafeConvert_String() {
        return SafeConvert.TryToBool( SampleString(), out bool value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_String_Invalid() {
        try {
            return Convert.ToBoolean( SampleInvalidString(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public bool SafeConvert_String_Invalid() {
        return SafeConvert.TryToBool( SampleInvalidString(), out bool value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_Object_Int() {
        try {
            return Convert.ToBoolean( SampleBoxedInt(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public bool SafeConvert_Object_Int() {
        return SafeConvert.TryToBool( SampleBoxedInt(), out bool value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_Object_Long() {
        try {
            return Convert.ToBoolean( SampleBoxedLong(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public bool SafeConvert_Object_Long() {
        return SafeConvert.TryToBool( SampleBoxedLong(), out bool value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_Object_String() {
        try {
            return Convert.ToBoolean( SampleBoxedString(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public bool SafeConvert_Object_String() {
        return SafeConvert.TryToBool( SampleBoxedString(), out bool value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_Object_Decimal() {
        try {
            return Convert.ToBoolean( SampleBoxedDecimal(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public bool SafeConvert_Object_Decimal() {
        return SafeConvert.TryToBool( SampleBoxedDecimal(), out bool value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_Object_Enum() {
        try {
            return Convert.ToBoolean( SampleBoxedEnum(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public bool SafeConvert_Object_Enum() {
        return SafeConvert.TryToBool( SampleBoxedEnum(), out bool value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_Object_Bytes() {
        try {
            return Convert.ToBoolean( SampleBoxedBytes(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public bool SafeConvert_Object_Bytes() {
        return SafeConvert.TryToBool( SampleBoxedBytes(), out bool value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_Object_Null() {
        try {
            return Convert.ToBoolean( SampleBoxedNull(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public bool SafeConvert_Object_Null() {
        return SafeConvert.TryToBool( SampleBoxedNull(), out bool value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_Object_Unsupported() {
        try {
            return Convert.ToBoolean( SampleUnsupported(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public bool SafeConvert_Object_Unsupported() {
        return SafeConvert.TryToBool( SampleUnsupported(), out bool value ) ? value : default;
    }

}

[MemoryDiagnoser]
[WarmupCount(1)]
[IterationCount(3)]
[IterationTime(100)]
public class BasicTryToByteBenchmarks {
    private int _cursor;

    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private string SampleString() => BasicConvertInputs.Strings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private string SampleInvalidString() => BasicConvertInputs.InvalidStrings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedInt() => BasicConvertInputs.BoxedInts[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedLong() => BasicConvertInputs.BoxedLongs[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedString() => BasicConvertInputs.BoxedStrings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedDecimal() => BasicConvertInputs.BoxedDecimals[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedEnum() => BasicConvertInputs.BoxedEnums[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedBytes() => BasicConvertInputs.BoxedByteArrays[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedNull() => BasicConvertInputs.BoxedNulls[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleUnsupported() => BasicConvertInputs.Unsupported[_cursor++ & 15];

    [Benchmark]
    public byte Convert_String() {
        try {
            return Convert.ToByte( SampleString(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public byte SafeConvert_String() {
        return SafeConvert.TryToByte( SampleString(), out byte value ) ? value : default;
    }

    [Benchmark]
    public byte Convert_String_Invalid() {
        try {
            return Convert.ToByte( SampleInvalidString(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public byte SafeConvert_String_Invalid() {
        return SafeConvert.TryToByte( SampleInvalidString(), out byte value ) ? value : default;
    }

    [Benchmark]
    public byte Convert_Object_Int() {
        try {
            return Convert.ToByte( SampleBoxedInt(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public byte SafeConvert_Object_Int() {
        return SafeConvert.TryToByte( SampleBoxedInt(), out byte value ) ? value : default;
    }

    [Benchmark]
    public byte Convert_Object_Long() {
        try {
            return Convert.ToByte( SampleBoxedLong(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public byte SafeConvert_Object_Long() {
        return SafeConvert.TryToByte( SampleBoxedLong(), out byte value ) ? value : default;
    }

    [Benchmark]
    public byte Convert_Object_String() {
        try {
            return Convert.ToByte( SampleBoxedString(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public byte SafeConvert_Object_String() {
        return SafeConvert.TryToByte( SampleBoxedString(), out byte value ) ? value : default;
    }

    [Benchmark]
    public byte Convert_Object_Decimal() {
        try {
            return Convert.ToByte( SampleBoxedDecimal(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public byte SafeConvert_Object_Decimal() {
        return SafeConvert.TryToByte( SampleBoxedDecimal(), out byte value ) ? value : default;
    }

    [Benchmark]
    public byte Convert_Object_Enum() {
        try {
            return Convert.ToByte( SampleBoxedEnum(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public byte SafeConvert_Object_Enum() {
        return SafeConvert.TryToByte( SampleBoxedEnum(), out byte value ) ? value : default;
    }

    [Benchmark]
    public byte Convert_Object_Bytes() {
        try {
            return Convert.ToByte( SampleBoxedBytes(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public byte SafeConvert_Object_Bytes() {
        return SafeConvert.TryToByte( SampleBoxedBytes(), out byte value ) ? value : default;
    }

    [Benchmark]
    public byte Convert_Object_Null() {
        try {
            return Convert.ToByte( SampleBoxedNull(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public byte SafeConvert_Object_Null() {
        return SafeConvert.TryToByte( SampleBoxedNull(), out byte value ) ? value : default;
    }

    [Benchmark]
    public byte Convert_Object_Unsupported() {
        try {
            return Convert.ToByte( SampleUnsupported(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public byte SafeConvert_Object_Unsupported() {
        return SafeConvert.TryToByte( SampleUnsupported(), out byte value ) ? value : default;
    }

}

[MemoryDiagnoser]
[WarmupCount(1)]
[IterationCount(3)]
[IterationTime(100)]
public class BasicTryToSByteBenchmarks {
    private int _cursor;

    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private string SampleString() => BasicConvertInputs.Strings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private string SampleInvalidString() => BasicConvertInputs.InvalidStrings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedInt() => BasicConvertInputs.BoxedInts[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedLong() => BasicConvertInputs.BoxedLongs[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedString() => BasicConvertInputs.BoxedStrings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedDecimal() => BasicConvertInputs.BoxedDecimals[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedEnum() => BasicConvertInputs.BoxedEnums[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedBytes() => BasicConvertInputs.BoxedByteArrays[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedNull() => BasicConvertInputs.BoxedNulls[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleUnsupported() => BasicConvertInputs.Unsupported[_cursor++ & 15];

    [Benchmark]
    public sbyte Convert_String() {
        try {
            return Convert.ToSByte( SampleString(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public sbyte SafeConvert_String() {
        return SafeConvert.TryToSByte( SampleString(), out sbyte value ) ? value : default;
    }

    [Benchmark]
    public sbyte Convert_String_Invalid() {
        try {
            return Convert.ToSByte( SampleInvalidString(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public sbyte SafeConvert_String_Invalid() {
        return SafeConvert.TryToSByte( SampleInvalidString(), out sbyte value ) ? value : default;
    }

    [Benchmark]
    public sbyte Convert_Object_Int() {
        try {
            return Convert.ToSByte( SampleBoxedInt(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public sbyte SafeConvert_Object_Int() {
        return SafeConvert.TryToSByte( SampleBoxedInt(), out sbyte value ) ? value : default;
    }

    [Benchmark]
    public sbyte Convert_Object_Long() {
        try {
            return Convert.ToSByte( SampleBoxedLong(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public sbyte SafeConvert_Object_Long() {
        return SafeConvert.TryToSByte( SampleBoxedLong(), out sbyte value ) ? value : default;
    }

    [Benchmark]
    public sbyte Convert_Object_String() {
        try {
            return Convert.ToSByte( SampleBoxedString(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public sbyte SafeConvert_Object_String() {
        return SafeConvert.TryToSByte( SampleBoxedString(), out sbyte value ) ? value : default;
    }

    [Benchmark]
    public sbyte Convert_Object_Decimal() {
        try {
            return Convert.ToSByte( SampleBoxedDecimal(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public sbyte SafeConvert_Object_Decimal() {
        return SafeConvert.TryToSByte( SampleBoxedDecimal(), out sbyte value ) ? value : default;
    }

    [Benchmark]
    public sbyte Convert_Object_Enum() {
        try {
            return Convert.ToSByte( SampleBoxedEnum(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public sbyte SafeConvert_Object_Enum() {
        return SafeConvert.TryToSByte( SampleBoxedEnum(), out sbyte value ) ? value : default;
    }

    [Benchmark]
    public sbyte Convert_Object_Bytes() {
        try {
            return Convert.ToSByte( SampleBoxedBytes(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public sbyte SafeConvert_Object_Bytes() {
        return SafeConvert.TryToSByte( SampleBoxedBytes(), out sbyte value ) ? value : default;
    }

    [Benchmark]
    public sbyte Convert_Object_Null() {
        try {
            return Convert.ToSByte( SampleBoxedNull(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public sbyte SafeConvert_Object_Null() {
        return SafeConvert.TryToSByte( SampleBoxedNull(), out sbyte value ) ? value : default;
    }

    [Benchmark]
    public sbyte Convert_Object_Unsupported() {
        try {
            return Convert.ToSByte( SampleUnsupported(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public sbyte SafeConvert_Object_Unsupported() {
        return SafeConvert.TryToSByte( SampleUnsupported(), out sbyte value ) ? value : default;
    }

}

[MemoryDiagnoser]
[WarmupCount(1)]
[IterationCount(3)]
[IterationTime(100)]
public class BasicTryToInt16Benchmarks {
    private int _cursor;

    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private string SampleString() => BasicConvertInputs.Strings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private string SampleInvalidString() => BasicConvertInputs.InvalidStrings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedInt() => BasicConvertInputs.BoxedInts[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedLong() => BasicConvertInputs.BoxedLongs[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedString() => BasicConvertInputs.BoxedStrings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedDecimal() => BasicConvertInputs.BoxedDecimals[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedEnum() => BasicConvertInputs.BoxedEnums[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedBytes() => BasicConvertInputs.BoxedByteArrays[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedNull() => BasicConvertInputs.BoxedNulls[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleUnsupported() => BasicConvertInputs.Unsupported[_cursor++ & 15];

    [Benchmark]
    public short Convert_String() {
        try {
            return Convert.ToInt16( SampleString(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public short SafeConvert_String() {
        return SafeConvert.TryToInt16( SampleString(), out short value ) ? value : default;
    }

    [Benchmark]
    public short Convert_String_Invalid() {
        try {
            return Convert.ToInt16( SampleInvalidString(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public short SafeConvert_String_Invalid() {
        return SafeConvert.TryToInt16( SampleInvalidString(), out short value ) ? value : default;
    }

    [Benchmark]
    public short Convert_Object_Int() {
        try {
            return Convert.ToInt16( SampleBoxedInt(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public short SafeConvert_Object_Int() {
        return SafeConvert.TryToInt16( SampleBoxedInt(), out short value ) ? value : default;
    }

    [Benchmark]
    public short Convert_Object_Long() {
        try {
            return Convert.ToInt16( SampleBoxedLong(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public short SafeConvert_Object_Long() {
        return SafeConvert.TryToInt16( SampleBoxedLong(), out short value ) ? value : default;
    }

    [Benchmark]
    public short Convert_Object_String() {
        try {
            return Convert.ToInt16( SampleBoxedString(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public short SafeConvert_Object_String() {
        return SafeConvert.TryToInt16( SampleBoxedString(), out short value ) ? value : default;
    }

    [Benchmark]
    public short Convert_Object_Decimal() {
        try {
            return Convert.ToInt16( SampleBoxedDecimal(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public short SafeConvert_Object_Decimal() {
        return SafeConvert.TryToInt16( SampleBoxedDecimal(), out short value ) ? value : default;
    }

    [Benchmark]
    public short Convert_Object_Enum() {
        try {
            return Convert.ToInt16( SampleBoxedEnum(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public short SafeConvert_Object_Enum() {
        return SafeConvert.TryToInt16( SampleBoxedEnum(), out short value ) ? value : default;
    }

    [Benchmark]
    public short Convert_Object_Bytes() {
        try {
            return Convert.ToInt16( SampleBoxedBytes(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public short SafeConvert_Object_Bytes() {
        return SafeConvert.TryToInt16( SampleBoxedBytes(), out short value ) ? value : default;
    }

    [Benchmark]
    public short Convert_Object_Null() {
        try {
            return Convert.ToInt16( SampleBoxedNull(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public short SafeConvert_Object_Null() {
        return SafeConvert.TryToInt16( SampleBoxedNull(), out short value ) ? value : default;
    }

    [Benchmark]
    public short Convert_Object_Unsupported() {
        try {
            return Convert.ToInt16( SampleUnsupported(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public short SafeConvert_Object_Unsupported() {
        return SafeConvert.TryToInt16( SampleUnsupported(), out short value ) ? value : default;
    }

}

[MemoryDiagnoser]
[WarmupCount(1)]
[IterationCount(3)]
[IterationTime(100)]
public class BasicTryToUInt16Benchmarks {
    private int _cursor;

    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private string SampleString() => BasicConvertInputs.Strings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private string SampleInvalidString() => BasicConvertInputs.InvalidStrings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedInt() => BasicConvertInputs.BoxedInts[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedLong() => BasicConvertInputs.BoxedLongs[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedString() => BasicConvertInputs.BoxedStrings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedDecimal() => BasicConvertInputs.BoxedDecimals[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedEnum() => BasicConvertInputs.BoxedEnums[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedBytes() => BasicConvertInputs.BoxedByteArrays[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedNull() => BasicConvertInputs.BoxedNulls[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleUnsupported() => BasicConvertInputs.Unsupported[_cursor++ & 15];

    [Benchmark]
    public ushort Convert_String() {
        try {
            return Convert.ToUInt16( SampleString(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public ushort SafeConvert_String() {
        return SafeConvert.TryToUInt16( SampleString(), out ushort value ) ? value : default;
    }

    [Benchmark]
    public ushort Convert_String_Invalid() {
        try {
            return Convert.ToUInt16( SampleInvalidString(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public ushort SafeConvert_String_Invalid() {
        return SafeConvert.TryToUInt16( SampleInvalidString(), out ushort value ) ? value : default;
    }

    [Benchmark]
    public ushort Convert_Object_Int() {
        try {
            return Convert.ToUInt16( SampleBoxedInt(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public ushort SafeConvert_Object_Int() {
        return SafeConvert.TryToUInt16( SampleBoxedInt(), out ushort value ) ? value : default;
    }

    [Benchmark]
    public ushort Convert_Object_Long() {
        try {
            return Convert.ToUInt16( SampleBoxedLong(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public ushort SafeConvert_Object_Long() {
        return SafeConvert.TryToUInt16( SampleBoxedLong(), out ushort value ) ? value : default;
    }

    [Benchmark]
    public ushort Convert_Object_String() {
        try {
            return Convert.ToUInt16( SampleBoxedString(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public ushort SafeConvert_Object_String() {
        return SafeConvert.TryToUInt16( SampleBoxedString(), out ushort value ) ? value : default;
    }

    [Benchmark]
    public ushort Convert_Object_Decimal() {
        try {
            return Convert.ToUInt16( SampleBoxedDecimal(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public ushort SafeConvert_Object_Decimal() {
        return SafeConvert.TryToUInt16( SampleBoxedDecimal(), out ushort value ) ? value : default;
    }

    [Benchmark]
    public ushort Convert_Object_Enum() {
        try {
            return Convert.ToUInt16( SampleBoxedEnum(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public ushort SafeConvert_Object_Enum() {
        return SafeConvert.TryToUInt16( SampleBoxedEnum(), out ushort value ) ? value : default;
    }

    [Benchmark]
    public ushort Convert_Object_Bytes() {
        try {
            return Convert.ToUInt16( SampleBoxedBytes(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public ushort SafeConvert_Object_Bytes() {
        return SafeConvert.TryToUInt16( SampleBoxedBytes(), out ushort value ) ? value : default;
    }

    [Benchmark]
    public ushort Convert_Object_Null() {
        try {
            return Convert.ToUInt16( SampleBoxedNull(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public ushort SafeConvert_Object_Null() {
        return SafeConvert.TryToUInt16( SampleBoxedNull(), out ushort value ) ? value : default;
    }

    [Benchmark]
    public ushort Convert_Object_Unsupported() {
        try {
            return Convert.ToUInt16( SampleUnsupported(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public ushort SafeConvert_Object_Unsupported() {
        return SafeConvert.TryToUInt16( SampleUnsupported(), out ushort value ) ? value : default;
    }

}

[MemoryDiagnoser]
[WarmupCount(1)]
[IterationCount(3)]
[IterationTime(100)]
public class BasicTryToInt32Benchmarks {
    private int _cursor;

    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private string SampleString() => BasicConvertInputs.Strings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private string SampleInvalidString() => BasicConvertInputs.InvalidStrings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedInt() => BasicConvertInputs.BoxedInts[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedLong() => BasicConvertInputs.BoxedLongs[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedString() => BasicConvertInputs.BoxedStrings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedDecimal() => BasicConvertInputs.BoxedDecimals[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedEnum() => BasicConvertInputs.BoxedEnums[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedBytes() => BasicConvertInputs.BoxedByteArrays[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedNull() => BasicConvertInputs.BoxedNulls[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleUnsupported() => BasicConvertInputs.Unsupported[_cursor++ & 15];

    [Benchmark]
    public int Convert_String() {
        try {
            return Convert.ToInt32( SampleString(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public int SafeConvert_String() {
        return SafeConvert.TryToInt32( SampleString(), out int value ) ? value : default;
    }

    [Benchmark]
    public int Convert_String_Invalid() {
        try {
            return Convert.ToInt32( SampleInvalidString(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public int SafeConvert_String_Invalid() {
        return SafeConvert.TryToInt32( SampleInvalidString(), out int value ) ? value : default;
    }

    [Benchmark]
    public int Convert_Object_Int() {
        try {
            return Convert.ToInt32( SampleBoxedInt(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public int SafeConvert_Object_Int() {
        return SafeConvert.TryToInt32( SampleBoxedInt(), out int value ) ? value : default;
    }

    [Benchmark]
    public int Convert_Object_Long() {
        try {
            return Convert.ToInt32( SampleBoxedLong(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public int SafeConvert_Object_Long() {
        return SafeConvert.TryToInt32( SampleBoxedLong(), out int value ) ? value : default;
    }

    [Benchmark]
    public int Convert_Object_String() {
        try {
            return Convert.ToInt32( SampleBoxedString(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public int SafeConvert_Object_String() {
        return SafeConvert.TryToInt32( SampleBoxedString(), out int value ) ? value : default;
    }

    [Benchmark]
    public int Convert_Object_Decimal() {
        try {
            return Convert.ToInt32( SampleBoxedDecimal(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public int SafeConvert_Object_Decimal() {
        return SafeConvert.TryToInt32( SampleBoxedDecimal(), out int value ) ? value : default;
    }

    [Benchmark]
    public int Convert_Object_Enum() {
        try {
            return Convert.ToInt32( SampleBoxedEnum(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public int SafeConvert_Object_Enum() {
        return SafeConvert.TryToInt32( SampleBoxedEnum(), out int value ) ? value : default;
    }

    [Benchmark]
    public int Convert_Object_Bytes() {
        try {
            return Convert.ToInt32( SampleBoxedBytes(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public int SafeConvert_Object_Bytes() {
        return SafeConvert.TryToInt32( SampleBoxedBytes(), out int value ) ? value : default;
    }

    [Benchmark]
    public int Convert_Object_Null() {
        try {
            return Convert.ToInt32( SampleBoxedNull(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public int SafeConvert_Object_Null() {
        return SafeConvert.TryToInt32( SampleBoxedNull(), out int value ) ? value : default;
    }

    [Benchmark]
    public int Convert_Object_Unsupported() {
        try {
            return Convert.ToInt32( SampleUnsupported(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public int SafeConvert_Object_Unsupported() {
        return SafeConvert.TryToInt32( SampleUnsupported(), out int value ) ? value : default;
    }

}

[MemoryDiagnoser]
[WarmupCount(1)]
[IterationCount(3)]
[IterationTime(100)]
public class BasicTryToUInt32Benchmarks {
    private int _cursor;

    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private string SampleString() => BasicConvertInputs.Strings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private string SampleInvalidString() => BasicConvertInputs.InvalidStrings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedInt() => BasicConvertInputs.BoxedInts[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedLong() => BasicConvertInputs.BoxedLongs[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedString() => BasicConvertInputs.BoxedStrings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedDecimal() => BasicConvertInputs.BoxedDecimals[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedEnum() => BasicConvertInputs.BoxedEnums[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedBytes() => BasicConvertInputs.BoxedByteArrays[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedNull() => BasicConvertInputs.BoxedNulls[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleUnsupported() => BasicConvertInputs.Unsupported[_cursor++ & 15];

    [Benchmark]
    public uint Convert_String() {
        try {
            return Convert.ToUInt32( SampleString(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public uint SafeConvert_String() {
        return SafeConvert.TryToUInt32( SampleString(), out uint value ) ? value : default;
    }

    [Benchmark]
    public uint Convert_String_Invalid() {
        try {
            return Convert.ToUInt32( SampleInvalidString(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public uint SafeConvert_String_Invalid() {
        return SafeConvert.TryToUInt32( SampleInvalidString(), out uint value ) ? value : default;
    }

    [Benchmark]
    public uint Convert_Object_Int() {
        try {
            return Convert.ToUInt32( SampleBoxedInt(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public uint SafeConvert_Object_Int() {
        return SafeConvert.TryToUInt32( SampleBoxedInt(), out uint value ) ? value : default;
    }

    [Benchmark]
    public uint Convert_Object_Long() {
        try {
            return Convert.ToUInt32( SampleBoxedLong(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public uint SafeConvert_Object_Long() {
        return SafeConvert.TryToUInt32( SampleBoxedLong(), out uint value ) ? value : default;
    }

    [Benchmark]
    public uint Convert_Object_String() {
        try {
            return Convert.ToUInt32( SampleBoxedString(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public uint SafeConvert_Object_String() {
        return SafeConvert.TryToUInt32( SampleBoxedString(), out uint value ) ? value : default;
    }

    [Benchmark]
    public uint Convert_Object_Decimal() {
        try {
            return Convert.ToUInt32( SampleBoxedDecimal(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public uint SafeConvert_Object_Decimal() {
        return SafeConvert.TryToUInt32( SampleBoxedDecimal(), out uint value ) ? value : default;
    }

    [Benchmark]
    public uint Convert_Object_Enum() {
        try {
            return Convert.ToUInt32( SampleBoxedEnum(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public uint SafeConvert_Object_Enum() {
        return SafeConvert.TryToUInt32( SampleBoxedEnum(), out uint value ) ? value : default;
    }

    [Benchmark]
    public uint Convert_Object_Bytes() {
        try {
            return Convert.ToUInt32( SampleBoxedBytes(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public uint SafeConvert_Object_Bytes() {
        return SafeConvert.TryToUInt32( SampleBoxedBytes(), out uint value ) ? value : default;
    }

    [Benchmark]
    public uint Convert_Object_Null() {
        try {
            return Convert.ToUInt32( SampleBoxedNull(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public uint SafeConvert_Object_Null() {
        return SafeConvert.TryToUInt32( SampleBoxedNull(), out uint value ) ? value : default;
    }

    [Benchmark]
    public uint Convert_Object_Unsupported() {
        try {
            return Convert.ToUInt32( SampleUnsupported(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public uint SafeConvert_Object_Unsupported() {
        return SafeConvert.TryToUInt32( SampleUnsupported(), out uint value ) ? value : default;
    }

}

[MemoryDiagnoser]
[WarmupCount(1)]
[IterationCount(3)]
[IterationTime(100)]
public class BasicTryToInt64Benchmarks {
    private int _cursor;

    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private string SampleString() => BasicConvertInputs.Strings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private string SampleInvalidString() => BasicConvertInputs.InvalidStrings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedInt() => BasicConvertInputs.BoxedInts[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedLong() => BasicConvertInputs.BoxedLongs[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedString() => BasicConvertInputs.BoxedStrings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedDecimal() => BasicConvertInputs.BoxedDecimals[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedEnum() => BasicConvertInputs.BoxedEnums[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedBytes() => BasicConvertInputs.BoxedByteArrays[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedNull() => BasicConvertInputs.BoxedNulls[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleUnsupported() => BasicConvertInputs.Unsupported[_cursor++ & 15];

    [Benchmark]
    public long Convert_String() {
        try {
            return Convert.ToInt64( SampleString(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public long SafeConvert_String() {
        return SafeConvert.TryToInt64( SampleString(), out long value ) ? value : default;
    }

    [Benchmark]
    public long Convert_String_Invalid() {
        try {
            return Convert.ToInt64( SampleInvalidString(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public long SafeConvert_String_Invalid() {
        return SafeConvert.TryToInt64( SampleInvalidString(), out long value ) ? value : default;
    }

    [Benchmark]
    public long Convert_Object_Int() {
        try {
            return Convert.ToInt64( SampleBoxedInt(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public long SafeConvert_Object_Int() {
        return SafeConvert.TryToInt64( SampleBoxedInt(), out long value ) ? value : default;
    }

    [Benchmark]
    public long Convert_Object_Long() {
        try {
            return Convert.ToInt64( SampleBoxedLong(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public long SafeConvert_Object_Long() {
        return SafeConvert.TryToInt64( SampleBoxedLong(), out long value ) ? value : default;
    }

    [Benchmark]
    public long Convert_Object_String() {
        try {
            return Convert.ToInt64( SampleBoxedString(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public long SafeConvert_Object_String() {
        return SafeConvert.TryToInt64( SampleBoxedString(), out long value ) ? value : default;
    }

    [Benchmark]
    public long Convert_Object_Decimal() {
        try {
            return Convert.ToInt64( SampleBoxedDecimal(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public long SafeConvert_Object_Decimal() {
        return SafeConvert.TryToInt64( SampleBoxedDecimal(), out long value ) ? value : default;
    }

    [Benchmark]
    public long Convert_Object_Enum() {
        try {
            return Convert.ToInt64( SampleBoxedEnum(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public long SafeConvert_Object_Enum() {
        return SafeConvert.TryToInt64( SampleBoxedEnum(), out long value ) ? value : default;
    }

    [Benchmark]
    public long Convert_Object_Bytes() {
        try {
            return Convert.ToInt64( SampleBoxedBytes(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public long SafeConvert_Object_Bytes() {
        return SafeConvert.TryToInt64( SampleBoxedBytes(), out long value ) ? value : default;
    }

    [Benchmark]
    public long Convert_Object_Null() {
        try {
            return Convert.ToInt64( SampleBoxedNull(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public long SafeConvert_Object_Null() {
        return SafeConvert.TryToInt64( SampleBoxedNull(), out long value ) ? value : default;
    }

    [Benchmark]
    public long Convert_Object_Unsupported() {
        try {
            return Convert.ToInt64( SampleUnsupported(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public long SafeConvert_Object_Unsupported() {
        return SafeConvert.TryToInt64( SampleUnsupported(), out long value ) ? value : default;
    }

}

[MemoryDiagnoser]
[WarmupCount(1)]
[IterationCount(3)]
[IterationTime(100)]
public class BasicTryToUInt64Benchmarks {
    private int _cursor;

    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private string SampleString() => BasicConvertInputs.Strings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private string SampleInvalidString() => BasicConvertInputs.InvalidStrings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedInt() => BasicConvertInputs.BoxedInts[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedLong() => BasicConvertInputs.BoxedLongs[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedString() => BasicConvertInputs.BoxedStrings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedDecimal() => BasicConvertInputs.BoxedDecimals[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedEnum() => BasicConvertInputs.BoxedEnums[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedBytes() => BasicConvertInputs.BoxedByteArrays[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedNull() => BasicConvertInputs.BoxedNulls[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleUnsupported() => BasicConvertInputs.Unsupported[_cursor++ & 15];

    [Benchmark]
    public ulong Convert_String() {
        try {
            return Convert.ToUInt64( SampleString(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public ulong SafeConvert_String() {
        return SafeConvert.TryToUInt64( SampleString(), out ulong value ) ? value : default;
    }

    [Benchmark]
    public ulong Convert_String_Invalid() {
        try {
            return Convert.ToUInt64( SampleInvalidString(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public ulong SafeConvert_String_Invalid() {
        return SafeConvert.TryToUInt64( SampleInvalidString(), out ulong value ) ? value : default;
    }

    [Benchmark]
    public ulong Convert_Object_Int() {
        try {
            return Convert.ToUInt64( SampleBoxedInt(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public ulong SafeConvert_Object_Int() {
        return SafeConvert.TryToUInt64( SampleBoxedInt(), out ulong value ) ? value : default;
    }

    [Benchmark]
    public ulong Convert_Object_Long() {
        try {
            return Convert.ToUInt64( SampleBoxedLong(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public ulong SafeConvert_Object_Long() {
        return SafeConvert.TryToUInt64( SampleBoxedLong(), out ulong value ) ? value : default;
    }

    [Benchmark]
    public ulong Convert_Object_String() {
        try {
            return Convert.ToUInt64( SampleBoxedString(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public ulong SafeConvert_Object_String() {
        return SafeConvert.TryToUInt64( SampleBoxedString(), out ulong value ) ? value : default;
    }

    [Benchmark]
    public ulong Convert_Object_Decimal() {
        try {
            return Convert.ToUInt64( SampleBoxedDecimal(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public ulong SafeConvert_Object_Decimal() {
        return SafeConvert.TryToUInt64( SampleBoxedDecimal(), out ulong value ) ? value : default;
    }

    [Benchmark]
    public ulong Convert_Object_Enum() {
        try {
            return Convert.ToUInt64( SampleBoxedEnum(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public ulong SafeConvert_Object_Enum() {
        return SafeConvert.TryToUInt64( SampleBoxedEnum(), out ulong value ) ? value : default;
    }

    [Benchmark]
    public ulong Convert_Object_Bytes() {
        try {
            return Convert.ToUInt64( SampleBoxedBytes(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public ulong SafeConvert_Object_Bytes() {
        return SafeConvert.TryToUInt64( SampleBoxedBytes(), out ulong value ) ? value : default;
    }

    [Benchmark]
    public ulong Convert_Object_Null() {
        try {
            return Convert.ToUInt64( SampleBoxedNull(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public ulong SafeConvert_Object_Null() {
        return SafeConvert.TryToUInt64( SampleBoxedNull(), out ulong value ) ? value : default;
    }

    [Benchmark]
    public ulong Convert_Object_Unsupported() {
        try {
            return Convert.ToUInt64( SampleUnsupported(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public ulong SafeConvert_Object_Unsupported() {
        return SafeConvert.TryToUInt64( SampleUnsupported(), out ulong value ) ? value : default;
    }

}

[MemoryDiagnoser]
[WarmupCount(1)]
[IterationCount(3)]
[IterationTime(100)]
public class BasicTryToSingleBenchmarks {
    private int _cursor;

    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private string SampleString() => BasicConvertInputs.Strings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private string SampleInvalidString() => BasicConvertInputs.InvalidStrings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedInt() => BasicConvertInputs.BoxedInts[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedLong() => BasicConvertInputs.BoxedLongs[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedString() => BasicConvertInputs.BoxedStrings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedDecimal() => BasicConvertInputs.BoxedDecimals[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedEnum() => BasicConvertInputs.BoxedEnums[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedBytes() => BasicConvertInputs.BoxedByteArrays[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedNull() => BasicConvertInputs.BoxedNulls[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleUnsupported() => BasicConvertInputs.Unsupported[_cursor++ & 15];

    [Benchmark]
    public float Convert_String() {
        try {
            return Convert.ToSingle( SampleString(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public float SafeConvert_String() {
        return SafeConvert.TryToSingle( SampleString(), out float value ) ? value : default;
    }

    [Benchmark]
    public float Convert_String_Invalid() {
        try {
            return Convert.ToSingle( SampleInvalidString(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public float SafeConvert_String_Invalid() {
        return SafeConvert.TryToSingle( SampleInvalidString(), out float value ) ? value : default;
    }

    [Benchmark]
    public float Convert_Object_Int() {
        try {
            return Convert.ToSingle( SampleBoxedInt(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public float SafeConvert_Object_Int() {
        return SafeConvert.TryToSingle( SampleBoxedInt(), out float value ) ? value : default;
    }

    [Benchmark]
    public float Convert_Object_Long() {
        try {
            return Convert.ToSingle( SampleBoxedLong(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public float SafeConvert_Object_Long() {
        return SafeConvert.TryToSingle( SampleBoxedLong(), out float value ) ? value : default;
    }

    [Benchmark]
    public float Convert_Object_String() {
        try {
            return Convert.ToSingle( SampleBoxedString(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public float SafeConvert_Object_String() {
        return SafeConvert.TryToSingle( SampleBoxedString(), out float value ) ? value : default;
    }

    [Benchmark]
    public float Convert_Object_Decimal() {
        try {
            return Convert.ToSingle( SampleBoxedDecimal(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public float SafeConvert_Object_Decimal() {
        return SafeConvert.TryToSingle( SampleBoxedDecimal(), out float value ) ? value : default;
    }

    [Benchmark]
    public float Convert_Object_Enum() {
        try {
            return Convert.ToSingle( SampleBoxedEnum(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public float SafeConvert_Object_Enum() {
        return SafeConvert.TryToSingle( SampleBoxedEnum(), out float value ) ? value : default;
    }

    [Benchmark]
    public float Convert_Object_Bytes() {
        try {
            return Convert.ToSingle( SampleBoxedBytes(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public float SafeConvert_Object_Bytes() {
        return SafeConvert.TryToSingle( SampleBoxedBytes(), out float value ) ? value : default;
    }

    [Benchmark]
    public float Convert_Object_Null() {
        try {
            return Convert.ToSingle( SampleBoxedNull(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public float SafeConvert_Object_Null() {
        return SafeConvert.TryToSingle( SampleBoxedNull(), out float value ) ? value : default;
    }

    [Benchmark]
    public float Convert_Object_Unsupported() {
        try {
            return Convert.ToSingle( SampleUnsupported(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public float SafeConvert_Object_Unsupported() {
        return SafeConvert.TryToSingle( SampleUnsupported(), out float value ) ? value : default;
    }

}

[MemoryDiagnoser]
[WarmupCount(1)]
[IterationCount(3)]
[IterationTime(100)]
public class BasicTryToDoubleBenchmarks {
    private int _cursor;

    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private string SampleString() => BasicConvertInputs.Strings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private string SampleInvalidString() => BasicConvertInputs.InvalidStrings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedInt() => BasicConvertInputs.BoxedInts[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedLong() => BasicConvertInputs.BoxedLongs[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedString() => BasicConvertInputs.BoxedStrings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedDecimal() => BasicConvertInputs.BoxedDecimals[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedEnum() => BasicConvertInputs.BoxedEnums[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedBytes() => BasicConvertInputs.BoxedByteArrays[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedNull() => BasicConvertInputs.BoxedNulls[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleUnsupported() => BasicConvertInputs.Unsupported[_cursor++ & 15];

    [Benchmark]
    public double Convert_String() {
        try {
            return Convert.ToDouble( SampleString(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public double SafeConvert_String() {
        return SafeConvert.TryToDouble( SampleString(), out double value ) ? value : default;
    }

    [Benchmark]
    public double Convert_String_Invalid() {
        try {
            return Convert.ToDouble( SampleInvalidString(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public double SafeConvert_String_Invalid() {
        return SafeConvert.TryToDouble( SampleInvalidString(), out double value ) ? value : default;
    }

    [Benchmark]
    public double Convert_Object_Int() {
        try {
            return Convert.ToDouble( SampleBoxedInt(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public double SafeConvert_Object_Int() {
        return SafeConvert.TryToDouble( SampleBoxedInt(), out double value ) ? value : default;
    }

    [Benchmark]
    public double Convert_Object_Long() {
        try {
            return Convert.ToDouble( SampleBoxedLong(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public double SafeConvert_Object_Long() {
        return SafeConvert.TryToDouble( SampleBoxedLong(), out double value ) ? value : default;
    }

    [Benchmark]
    public double Convert_Object_String() {
        try {
            return Convert.ToDouble( SampleBoxedString(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public double SafeConvert_Object_String() {
        return SafeConvert.TryToDouble( SampleBoxedString(), out double value ) ? value : default;
    }

    [Benchmark]
    public double Convert_Object_Decimal() {
        try {
            return Convert.ToDouble( SampleBoxedDecimal(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public double SafeConvert_Object_Decimal() {
        return SafeConvert.TryToDouble( SampleBoxedDecimal(), out double value ) ? value : default;
    }

    [Benchmark]
    public double Convert_Object_Enum() {
        try {
            return Convert.ToDouble( SampleBoxedEnum(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public double SafeConvert_Object_Enum() {
        return SafeConvert.TryToDouble( SampleBoxedEnum(), out double value ) ? value : default;
    }

    [Benchmark]
    public double Convert_Object_Bytes() {
        try {
            return Convert.ToDouble( SampleBoxedBytes(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public double SafeConvert_Object_Bytes() {
        return SafeConvert.TryToDouble( SampleBoxedBytes(), out double value ) ? value : default;
    }

    [Benchmark]
    public double Convert_Object_Null() {
        try {
            return Convert.ToDouble( SampleBoxedNull(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public double SafeConvert_Object_Null() {
        return SafeConvert.TryToDouble( SampleBoxedNull(), out double value ) ? value : default;
    }

    [Benchmark]
    public double Convert_Object_Unsupported() {
        try {
            return Convert.ToDouble( SampleUnsupported(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public double SafeConvert_Object_Unsupported() {
        return SafeConvert.TryToDouble( SampleUnsupported(), out double value ) ? value : default;
    }

}

[MemoryDiagnoser]
[WarmupCount(1)]
[IterationCount(3)]
[IterationTime(100)]
public class BasicTryToDecimalBenchmarks {
    private int _cursor;

    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private string SampleString() => BasicConvertInputs.Strings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private string SampleInvalidString() => BasicConvertInputs.InvalidStrings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedInt() => BasicConvertInputs.BoxedInts[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedLong() => BasicConvertInputs.BoxedLongs[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedString() => BasicConvertInputs.BoxedStrings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedDecimal() => BasicConvertInputs.BoxedDecimals[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedEnum() => BasicConvertInputs.BoxedEnums[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedBytes() => BasicConvertInputs.BoxedByteArrays[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedNull() => BasicConvertInputs.BoxedNulls[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleUnsupported() => BasicConvertInputs.Unsupported[_cursor++ & 15];

    [Benchmark]
    public decimal Convert_String() {
        try {
            return Convert.ToDecimal( SampleString(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public decimal SafeConvert_String() {
        return SafeConvert.TryToDecimal( SampleString(), out decimal value ) ? value : default;
    }

    [Benchmark]
    public decimal Convert_String_Invalid() {
        try {
            return Convert.ToDecimal( SampleInvalidString(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public decimal SafeConvert_String_Invalid() {
        return SafeConvert.TryToDecimal( SampleInvalidString(), out decimal value ) ? value : default;
    }

    [Benchmark]
    public decimal Convert_Object_Int() {
        try {
            return Convert.ToDecimal( SampleBoxedInt(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public decimal SafeConvert_Object_Int() {
        return SafeConvert.TryToDecimal( SampleBoxedInt(), out decimal value ) ? value : default;
    }

    [Benchmark]
    public decimal Convert_Object_Long() {
        try {
            return Convert.ToDecimal( SampleBoxedLong(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public decimal SafeConvert_Object_Long() {
        return SafeConvert.TryToDecimal( SampleBoxedLong(), out decimal value ) ? value : default;
    }

    [Benchmark]
    public decimal Convert_Object_String() {
        try {
            return Convert.ToDecimal( SampleBoxedString(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public decimal SafeConvert_Object_String() {
        return SafeConvert.TryToDecimal( SampleBoxedString(), out decimal value ) ? value : default;
    }

    [Benchmark]
    public decimal Convert_Object_Decimal() {
        try {
            return Convert.ToDecimal( SampleBoxedDecimal(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public decimal SafeConvert_Object_Decimal() {
        return SafeConvert.TryToDecimal( SampleBoxedDecimal(), out decimal value ) ? value : default;
    }

    [Benchmark]
    public decimal Convert_Object_Enum() {
        try {
            return Convert.ToDecimal( SampleBoxedEnum(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public decimal SafeConvert_Object_Enum() {
        return SafeConvert.TryToDecimal( SampleBoxedEnum(), out decimal value ) ? value : default;
    }

    [Benchmark]
    public decimal Convert_Object_Bytes() {
        try {
            return Convert.ToDecimal( SampleBoxedBytes(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public decimal SafeConvert_Object_Bytes() {
        return SafeConvert.TryToDecimal( SampleBoxedBytes(), out decimal value ) ? value : default;
    }

    [Benchmark]
    public decimal Convert_Object_Null() {
        try {
            return Convert.ToDecimal( SampleBoxedNull(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public decimal SafeConvert_Object_Null() {
        return SafeConvert.TryToDecimal( SampleBoxedNull(), out decimal value ) ? value : default;
    }

    [Benchmark]
    public decimal Convert_Object_Unsupported() {
        try {
            return Convert.ToDecimal( SampleUnsupported(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public decimal SafeConvert_Object_Unsupported() {
        return SafeConvert.TryToDecimal( SampleUnsupported(), out decimal value ) ? value : default;
    }

}

[MemoryDiagnoser]
[WarmupCount(1)]
[IterationCount(3)]
[IterationTime(100)]
public class BasicTryToCharBenchmarks {
    private int _cursor;

    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private string SampleString() => BasicConvertInputs.Strings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private string SampleInvalidString() => BasicConvertInputs.InvalidStrings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedInt() => BasicConvertInputs.BoxedInts[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedLong() => BasicConvertInputs.BoxedLongs[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedString() => BasicConvertInputs.BoxedStrings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedDecimal() => BasicConvertInputs.BoxedDecimals[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedEnum() => BasicConvertInputs.BoxedEnums[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedBytes() => BasicConvertInputs.BoxedByteArrays[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedNull() => BasicConvertInputs.BoxedNulls[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleUnsupported() => BasicConvertInputs.Unsupported[_cursor++ & 15];

    [Benchmark]
    public char Convert_String() {
        try {
            return Convert.ToChar( SampleString(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public char SafeConvert_String() {
        return SafeConvert.TryToChar( SampleString(), out char value ) ? value : default;
    }

    [Benchmark]
    public char Convert_String_Invalid() {
        try {
            return Convert.ToChar( SampleInvalidString(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public char SafeConvert_String_Invalid() {
        return SafeConvert.TryToChar( SampleInvalidString(), out char value ) ? value : default;
    }

    [Benchmark]
    public char Convert_Object_Int() {
        try {
            return Convert.ToChar( SampleBoxedInt(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public char SafeConvert_Object_Int() {
        return SafeConvert.TryToChar( SampleBoxedInt(), out char value ) ? value : default;
    }

    [Benchmark]
    public char Convert_Object_Long() {
        try {
            return Convert.ToChar( SampleBoxedLong(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public char SafeConvert_Object_Long() {
        return SafeConvert.TryToChar( SampleBoxedLong(), out char value ) ? value : default;
    }

    [Benchmark]
    public char Convert_Object_String() {
        try {
            return Convert.ToChar( SampleBoxedString(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public char SafeConvert_Object_String() {
        return SafeConvert.TryToChar( SampleBoxedString(), out char value ) ? value : default;
    }

    [Benchmark]
    public char Convert_Object_Decimal() {
        try {
            return Convert.ToChar( SampleBoxedDecimal(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public char SafeConvert_Object_Decimal() {
        return SafeConvert.TryToChar( SampleBoxedDecimal(), out char value ) ? value : default;
    }

    [Benchmark]
    public char Convert_Object_Enum() {
        try {
            return Convert.ToChar( SampleBoxedEnum(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public char SafeConvert_Object_Enum() {
        return SafeConvert.TryToChar( SampleBoxedEnum(), out char value ) ? value : default;
    }

    [Benchmark]
    public char Convert_Object_Bytes() {
        try {
            return Convert.ToChar( SampleBoxedBytes(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public char SafeConvert_Object_Bytes() {
        return SafeConvert.TryToChar( SampleBoxedBytes(), out char value ) ? value : default;
    }

    [Benchmark]
    public char Convert_Object_Null() {
        try {
            return Convert.ToChar( SampleBoxedNull(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public char SafeConvert_Object_Null() {
        return SafeConvert.TryToChar( SampleBoxedNull(), out char value ) ? value : default;
    }

    [Benchmark]
    public char Convert_Object_Unsupported() {
        try {
            return Convert.ToChar( SampleUnsupported(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public char SafeConvert_Object_Unsupported() {
        return SafeConvert.TryToChar( SampleUnsupported(), out char value ) ? value : default;
    }

}

[MemoryDiagnoser]
[WarmupCount(1)]
[IterationCount(3)]
[IterationTime(100)]
public class BasicTryToDateTimeBenchmarks {
    private int _cursor;

    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private string SampleString() => BasicConvertInputs.Strings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private string SampleInvalidString() => BasicConvertInputs.InvalidStrings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedInt() => BasicConvertInputs.BoxedInts[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedLong() => BasicConvertInputs.BoxedLongs[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedString() => BasicConvertInputs.BoxedStrings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedDecimal() => BasicConvertInputs.BoxedDecimals[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedEnum() => BasicConvertInputs.BoxedEnums[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedBytes() => BasicConvertInputs.BoxedByteArrays[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedNull() => BasicConvertInputs.BoxedNulls[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleUnsupported() => BasicConvertInputs.Unsupported[_cursor++ & 15];

    [Benchmark]
    public DateTime Convert_String() {
        try {
            return Convert.ToDateTime( SampleString(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public DateTime SafeConvert_String() {
        return SafeConvert.TryToDateTime( SampleString(), out DateTime value ) ? value : default;
    }

    [Benchmark]
    public DateTime Convert_String_Invalid() {
        try {
            return Convert.ToDateTime( SampleInvalidString(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public DateTime SafeConvert_String_Invalid() {
        return SafeConvert.TryToDateTime( SampleInvalidString(), out DateTime value ) ? value : default;
    }

    [Benchmark]
    public DateTime Convert_Object_Int() {
        try {
            return Convert.ToDateTime( SampleBoxedInt(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public DateTime SafeConvert_Object_Int() {
        return SafeConvert.TryToDateTime( SampleBoxedInt(), out DateTime value ) ? value : default;
    }

    [Benchmark]
    public DateTime Convert_Object_Long() {
        try {
            return Convert.ToDateTime( SampleBoxedLong(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public DateTime SafeConvert_Object_Long() {
        return SafeConvert.TryToDateTime( SampleBoxedLong(), out DateTime value ) ? value : default;
    }

    [Benchmark]
    public DateTime Convert_Object_String() {
        try {
            return Convert.ToDateTime( SampleBoxedString(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public DateTime SafeConvert_Object_String() {
        return SafeConvert.TryToDateTime( SampleBoxedString(), out DateTime value ) ? value : default;
    }

    [Benchmark]
    public DateTime Convert_Object_Decimal() {
        try {
            return Convert.ToDateTime( SampleBoxedDecimal(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public DateTime SafeConvert_Object_Decimal() {
        return SafeConvert.TryToDateTime( SampleBoxedDecimal(), out DateTime value ) ? value : default;
    }

    [Benchmark]
    public DateTime Convert_Object_Enum() {
        try {
            return Convert.ToDateTime( SampleBoxedEnum(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public DateTime SafeConvert_Object_Enum() {
        return SafeConvert.TryToDateTime( SampleBoxedEnum(), out DateTime value ) ? value : default;
    }

    [Benchmark]
    public DateTime Convert_Object_Bytes() {
        try {
            return Convert.ToDateTime( SampleBoxedBytes(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public DateTime SafeConvert_Object_Bytes() {
        return SafeConvert.TryToDateTime( SampleBoxedBytes(), out DateTime value ) ? value : default;
    }

    [Benchmark]
    public DateTime Convert_Object_Null() {
        try {
            return Convert.ToDateTime( SampleBoxedNull(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public DateTime SafeConvert_Object_Null() {
        return SafeConvert.TryToDateTime( SampleBoxedNull(), out DateTime value ) ? value : default;
    }

    [Benchmark]
    public DateTime Convert_Object_Unsupported() {
        try {
            return Convert.ToDateTime( SampleUnsupported(), CultureInfo.InvariantCulture );
        }
        catch {
            return default;
        }
    }

    [Benchmark]
    public DateTime SafeConvert_Object_Unsupported() {
        return SafeConvert.TryToDateTime( SampleUnsupported(), out DateTime value ) ? value : default;
    }

}

[MemoryDiagnoser]
[WarmupCount(1)]
[IterationCount(3)]
[IterationTime(100)]
public class BasicTryToGuidBenchmarks {
    private int _cursor;

    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private string SampleString() => BasicConvertInputs.Strings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private string SampleInvalidString() => BasicConvertInputs.InvalidStrings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedInt() => BasicConvertInputs.BoxedInts[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedLong() => BasicConvertInputs.BoxedLongs[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedString() => BasicConvertInputs.BoxedStrings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedDecimal() => BasicConvertInputs.BoxedDecimals[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedEnum() => BasicConvertInputs.BoxedEnums[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedBytes() => BasicConvertInputs.BoxedByteArrays[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedNull() => BasicConvertInputs.BoxedNulls[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleUnsupported() => BasicConvertInputs.Unsupported[_cursor++ & 15];

    [Benchmark]
    public bool Convert_String() {
        return BasicBclBaselines.TryGuid( SampleString() );
    }

    [Benchmark]
    public Guid SafeConvert_String() {
        return SafeConvert.TryToGuid( SampleString(), out Guid value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_String_Invalid() {
        return BasicBclBaselines.TryGuid( SampleInvalidString() );
    }

    [Benchmark]
    public Guid SafeConvert_String_Invalid() {
        return SafeConvert.TryToGuid( SampleInvalidString(), out Guid value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_Object_Int() {
        return BasicBclBaselines.TryGuid( SampleBoxedInt() );
    }

    [Benchmark]
    public Guid SafeConvert_Object_Int() {
        return SafeConvert.TryToGuid( SampleBoxedInt(), out Guid value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_Object_Long() {
        return BasicBclBaselines.TryGuid( SampleBoxedLong() );
    }

    [Benchmark]
    public Guid SafeConvert_Object_Long() {
        return SafeConvert.TryToGuid( SampleBoxedLong(), out Guid value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_Object_String() {
        return BasicBclBaselines.TryGuid( SampleBoxedString() );
    }

    [Benchmark]
    public Guid SafeConvert_Object_String() {
        return SafeConvert.TryToGuid( SampleBoxedString(), out Guid value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_Object_Decimal() {
        return BasicBclBaselines.TryGuid( SampleBoxedDecimal() );
    }

    [Benchmark]
    public Guid SafeConvert_Object_Decimal() {
        return SafeConvert.TryToGuid( SampleBoxedDecimal(), out Guid value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_Object_Enum() {
        return BasicBclBaselines.TryGuid( SampleBoxedEnum() );
    }

    [Benchmark]
    public Guid SafeConvert_Object_Enum() {
        return SafeConvert.TryToGuid( SampleBoxedEnum(), out Guid value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_Object_Bytes() {
        return BasicBclBaselines.TryGuid( SampleBoxedBytes() );
    }

    [Benchmark]
    public Guid SafeConvert_Object_Bytes() {
        return SafeConvert.TryToGuid( SampleBoxedBytes(), out Guid value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_Object_Null() {
        return BasicBclBaselines.TryGuid( SampleBoxedNull() );
    }

    [Benchmark]
    public Guid SafeConvert_Object_Null() {
        return SafeConvert.TryToGuid( SampleBoxedNull(), out Guid value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_Object_Unsupported() {
        return BasicBclBaselines.TryGuid( SampleUnsupported() );
    }

    [Benchmark]
    public Guid SafeConvert_Object_Unsupported() {
        return SafeConvert.TryToGuid( SampleUnsupported(), out Guid value ) ? value : default;
    }

}

[MemoryDiagnoser]
[WarmupCount(1)]
[IterationCount(3)]
[IterationTime(100)]
public class BasicTryToDateOnlyBenchmarks {
    private int _cursor;

    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private string SampleString() => BasicConvertInputs.Strings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private string SampleInvalidString() => BasicConvertInputs.InvalidStrings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedInt() => BasicConvertInputs.BoxedInts[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedLong() => BasicConvertInputs.BoxedLongs[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedString() => BasicConvertInputs.BoxedStrings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedDecimal() => BasicConvertInputs.BoxedDecimals[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedEnum() => BasicConvertInputs.BoxedEnums[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedBytes() => BasicConvertInputs.BoxedByteArrays[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedNull() => BasicConvertInputs.BoxedNulls[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleUnsupported() => BasicConvertInputs.Unsupported[_cursor++ & 15];

    [Benchmark]
    public bool Convert_String() {
        return BasicBclBaselines.TryDateOnly( SampleString() );
    }

    [Benchmark]
    public DateOnly SafeConvert_String() {
        return SafeConvert.TryToDateOnly( SampleString(), out DateOnly value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_String_Invalid() {
        return BasicBclBaselines.TryDateOnly( SampleInvalidString() );
    }

    [Benchmark]
    public DateOnly SafeConvert_String_Invalid() {
        return SafeConvert.TryToDateOnly( SampleInvalidString(), out DateOnly value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_Object_Int() {
        return BasicBclBaselines.TryDateOnly( SampleBoxedInt() );
    }

    [Benchmark]
    public DateOnly SafeConvert_Object_Int() {
        return SafeConvert.TryToDateOnly( SampleBoxedInt(), out DateOnly value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_Object_Long() {
        return BasicBclBaselines.TryDateOnly( SampleBoxedLong() );
    }

    [Benchmark]
    public DateOnly SafeConvert_Object_Long() {
        return SafeConvert.TryToDateOnly( SampleBoxedLong(), out DateOnly value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_Object_String() {
        return BasicBclBaselines.TryDateOnly( SampleBoxedString() );
    }

    [Benchmark]
    public DateOnly SafeConvert_Object_String() {
        return SafeConvert.TryToDateOnly( SampleBoxedString(), out DateOnly value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_Object_Decimal() {
        return BasicBclBaselines.TryDateOnly( SampleBoxedDecimal() );
    }

    [Benchmark]
    public DateOnly SafeConvert_Object_Decimal() {
        return SafeConvert.TryToDateOnly( SampleBoxedDecimal(), out DateOnly value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_Object_Enum() {
        return BasicBclBaselines.TryDateOnly( SampleBoxedEnum() );
    }

    [Benchmark]
    public DateOnly SafeConvert_Object_Enum() {
        return SafeConvert.TryToDateOnly( SampleBoxedEnum(), out DateOnly value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_Object_Bytes() {
        return BasicBclBaselines.TryDateOnly( SampleBoxedBytes() );
    }

    [Benchmark]
    public DateOnly SafeConvert_Object_Bytes() {
        return SafeConvert.TryToDateOnly( SampleBoxedBytes(), out DateOnly value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_Object_Null() {
        return BasicBclBaselines.TryDateOnly( SampleBoxedNull() );
    }

    [Benchmark]
    public DateOnly SafeConvert_Object_Null() {
        return SafeConvert.TryToDateOnly( SampleBoxedNull(), out DateOnly value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_Object_Unsupported() {
        return BasicBclBaselines.TryDateOnly( SampleUnsupported() );
    }

    [Benchmark]
    public DateOnly SafeConvert_Object_Unsupported() {
        return SafeConvert.TryToDateOnly( SampleUnsupported(), out DateOnly value ) ? value : default;
    }

}

[MemoryDiagnoser]
[WarmupCount(1)]
[IterationCount(3)]
[IterationTime(100)]
public class BasicTryToTimeOnlyBenchmarks {
    private int _cursor;

    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private string SampleString() => BasicConvertInputs.Strings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private string SampleInvalidString() => BasicConvertInputs.InvalidStrings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedInt() => BasicConvertInputs.BoxedInts[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedLong() => BasicConvertInputs.BoxedLongs[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedString() => BasicConvertInputs.BoxedStrings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedDecimal() => BasicConvertInputs.BoxedDecimals[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedEnum() => BasicConvertInputs.BoxedEnums[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedBytes() => BasicConvertInputs.BoxedByteArrays[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedNull() => BasicConvertInputs.BoxedNulls[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleUnsupported() => BasicConvertInputs.Unsupported[_cursor++ & 15];

    [Benchmark]
    public bool Convert_String() {
        return BasicBclBaselines.TryTimeOnly( SampleString() );
    }

    [Benchmark]
    public TimeOnly SafeConvert_String() {
        return SafeConvert.TryToTimeOnly( SampleString(), out TimeOnly value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_String_Invalid() {
        return BasicBclBaselines.TryTimeOnly( SampleInvalidString() );
    }

    [Benchmark]
    public TimeOnly SafeConvert_String_Invalid() {
        return SafeConvert.TryToTimeOnly( SampleInvalidString(), out TimeOnly value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_Object_Int() {
        return BasicBclBaselines.TryTimeOnly( SampleBoxedInt() );
    }

    [Benchmark]
    public TimeOnly SafeConvert_Object_Int() {
        return SafeConvert.TryToTimeOnly( SampleBoxedInt(), out TimeOnly value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_Object_Long() {
        return BasicBclBaselines.TryTimeOnly( SampleBoxedLong() );
    }

    [Benchmark]
    public TimeOnly SafeConvert_Object_Long() {
        return SafeConvert.TryToTimeOnly( SampleBoxedLong(), out TimeOnly value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_Object_String() {
        return BasicBclBaselines.TryTimeOnly( SampleBoxedString() );
    }

    [Benchmark]
    public TimeOnly SafeConvert_Object_String() {
        return SafeConvert.TryToTimeOnly( SampleBoxedString(), out TimeOnly value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_Object_Decimal() {
        return BasicBclBaselines.TryTimeOnly( SampleBoxedDecimal() );
    }

    [Benchmark]
    public TimeOnly SafeConvert_Object_Decimal() {
        return SafeConvert.TryToTimeOnly( SampleBoxedDecimal(), out TimeOnly value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_Object_Enum() {
        return BasicBclBaselines.TryTimeOnly( SampleBoxedEnum() );
    }

    [Benchmark]
    public TimeOnly SafeConvert_Object_Enum() {
        return SafeConvert.TryToTimeOnly( SampleBoxedEnum(), out TimeOnly value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_Object_Bytes() {
        return BasicBclBaselines.TryTimeOnly( SampleBoxedBytes() );
    }

    [Benchmark]
    public TimeOnly SafeConvert_Object_Bytes() {
        return SafeConvert.TryToTimeOnly( SampleBoxedBytes(), out TimeOnly value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_Object_Null() {
        return BasicBclBaselines.TryTimeOnly( SampleBoxedNull() );
    }

    [Benchmark]
    public TimeOnly SafeConvert_Object_Null() {
        return SafeConvert.TryToTimeOnly( SampleBoxedNull(), out TimeOnly value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_Object_Unsupported() {
        return BasicBclBaselines.TryTimeOnly( SampleUnsupported() );
    }

    [Benchmark]
    public TimeOnly SafeConvert_Object_Unsupported() {
        return SafeConvert.TryToTimeOnly( SampleUnsupported(), out TimeOnly value ) ? value : default;
    }

}

[MemoryDiagnoser]
[WarmupCount(1)]
[IterationCount(3)]
[IterationTime(100)]
public class BasicTryToTimeSpanBenchmarks {
    private int _cursor;

    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private string SampleString() => BasicConvertInputs.Strings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private string SampleInvalidString() => BasicConvertInputs.InvalidStrings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedInt() => BasicConvertInputs.BoxedInts[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedLong() => BasicConvertInputs.BoxedLongs[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedString() => BasicConvertInputs.BoxedStrings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedDecimal() => BasicConvertInputs.BoxedDecimals[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedEnum() => BasicConvertInputs.BoxedEnums[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedBytes() => BasicConvertInputs.BoxedByteArrays[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedNull() => BasicConvertInputs.BoxedNulls[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleUnsupported() => BasicConvertInputs.Unsupported[_cursor++ & 15];

    [Benchmark]
    public bool Convert_String() {
        return BasicBclBaselines.TryTimeSpan( SampleString() );
    }

    [Benchmark]
    public TimeSpan SafeConvert_String() {
        return SafeConvert.TryToTimeSpan( SampleString(), out TimeSpan value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_String_Invalid() {
        return BasicBclBaselines.TryTimeSpan( SampleInvalidString() );
    }

    [Benchmark]
    public TimeSpan SafeConvert_String_Invalid() {
        return SafeConvert.TryToTimeSpan( SampleInvalidString(), out TimeSpan value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_Object_Int() {
        return BasicBclBaselines.TryTimeSpan( SampleBoxedInt() );
    }

    [Benchmark]
    public TimeSpan SafeConvert_Object_Int() {
        return SafeConvert.TryToTimeSpan( SampleBoxedInt(), out TimeSpan value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_Object_Long() {
        return BasicBclBaselines.TryTimeSpan( SampleBoxedLong() );
    }

    [Benchmark]
    public TimeSpan SafeConvert_Object_Long() {
        return SafeConvert.TryToTimeSpan( SampleBoxedLong(), out TimeSpan value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_Object_String() {
        return BasicBclBaselines.TryTimeSpan( SampleBoxedString() );
    }

    [Benchmark]
    public TimeSpan SafeConvert_Object_String() {
        return SafeConvert.TryToTimeSpan( SampleBoxedString(), out TimeSpan value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_Object_Decimal() {
        return BasicBclBaselines.TryTimeSpan( SampleBoxedDecimal() );
    }

    [Benchmark]
    public TimeSpan SafeConvert_Object_Decimal() {
        return SafeConvert.TryToTimeSpan( SampleBoxedDecimal(), out TimeSpan value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_Object_Enum() {
        return BasicBclBaselines.TryTimeSpan( SampleBoxedEnum() );
    }

    [Benchmark]
    public TimeSpan SafeConvert_Object_Enum() {
        return SafeConvert.TryToTimeSpan( SampleBoxedEnum(), out TimeSpan value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_Object_Bytes() {
        return BasicBclBaselines.TryTimeSpan( SampleBoxedBytes() );
    }

    [Benchmark]
    public TimeSpan SafeConvert_Object_Bytes() {
        return SafeConvert.TryToTimeSpan( SampleBoxedBytes(), out TimeSpan value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_Object_Null() {
        return BasicBclBaselines.TryTimeSpan( SampleBoxedNull() );
    }

    [Benchmark]
    public TimeSpan SafeConvert_Object_Null() {
        return SafeConvert.TryToTimeSpan( SampleBoxedNull(), out TimeSpan value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_Object_Unsupported() {
        return BasicBclBaselines.TryTimeSpan( SampleUnsupported() );
    }

    [Benchmark]
    public TimeSpan SafeConvert_Object_Unsupported() {
        return SafeConvert.TryToTimeSpan( SampleUnsupported(), out TimeSpan value ) ? value : default;
    }

}

[MemoryDiagnoser]
[WarmupCount(1)]
[IterationCount(3)]
[IterationTime(100)]
public class BasicTryToDateTimeOffsetBenchmarks {
    private int _cursor;

    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private string SampleString() => BasicConvertInputs.Strings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private string SampleInvalidString() => BasicConvertInputs.InvalidStrings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedInt() => BasicConvertInputs.BoxedInts[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedLong() => BasicConvertInputs.BoxedLongs[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedString() => BasicConvertInputs.BoxedStrings[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedDecimal() => BasicConvertInputs.BoxedDecimals[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedEnum() => BasicConvertInputs.BoxedEnums[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedBytes() => BasicConvertInputs.BoxedByteArrays[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleBoxedNull() => BasicConvertInputs.BoxedNulls[_cursor++ & 15];
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private object SampleUnsupported() => BasicConvertInputs.Unsupported[_cursor++ & 15];

    [Benchmark]
    public bool Convert_String() {
        return BasicBclBaselines.TryDateTimeOffset( SampleString() );
    }

    [Benchmark]
    public DateTimeOffset SafeConvert_String() {
        return SafeConvert.TryToDateTimeOffset( SampleString(), out DateTimeOffset value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_String_Invalid() {
        return BasicBclBaselines.TryDateTimeOffset( SampleInvalidString() );
    }

    [Benchmark]
    public DateTimeOffset SafeConvert_String_Invalid() {
        return SafeConvert.TryToDateTimeOffset( SampleInvalidString(), out DateTimeOffset value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_Object_Int() {
        return BasicBclBaselines.TryDateTimeOffset( SampleBoxedInt() );
    }

    [Benchmark]
    public DateTimeOffset SafeConvert_Object_Int() {
        return SafeConvert.TryToDateTimeOffset( SampleBoxedInt(), out DateTimeOffset value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_Object_Long() {
        return BasicBclBaselines.TryDateTimeOffset( SampleBoxedLong() );
    }

    [Benchmark]
    public DateTimeOffset SafeConvert_Object_Long() {
        return SafeConvert.TryToDateTimeOffset( SampleBoxedLong(), out DateTimeOffset value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_Object_String() {
        return BasicBclBaselines.TryDateTimeOffset( SampleBoxedString() );
    }

    [Benchmark]
    public DateTimeOffset SafeConvert_Object_String() {
        return SafeConvert.TryToDateTimeOffset( SampleBoxedString(), out DateTimeOffset value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_Object_Decimal() {
        return BasicBclBaselines.TryDateTimeOffset( SampleBoxedDecimal() );
    }

    [Benchmark]
    public DateTimeOffset SafeConvert_Object_Decimal() {
        return SafeConvert.TryToDateTimeOffset( SampleBoxedDecimal(), out DateTimeOffset value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_Object_Enum() {
        return BasicBclBaselines.TryDateTimeOffset( SampleBoxedEnum() );
    }

    [Benchmark]
    public DateTimeOffset SafeConvert_Object_Enum() {
        return SafeConvert.TryToDateTimeOffset( SampleBoxedEnum(), out DateTimeOffset value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_Object_Bytes() {
        return BasicBclBaselines.TryDateTimeOffset( SampleBoxedBytes() );
    }

    [Benchmark]
    public DateTimeOffset SafeConvert_Object_Bytes() {
        return SafeConvert.TryToDateTimeOffset( SampleBoxedBytes(), out DateTimeOffset value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_Object_Null() {
        return BasicBclBaselines.TryDateTimeOffset( SampleBoxedNull() );
    }

    [Benchmark]
    public DateTimeOffset SafeConvert_Object_Null() {
        return SafeConvert.TryToDateTimeOffset( SampleBoxedNull(), out DateTimeOffset value ) ? value : default;
    }

    [Benchmark]
    public bool Convert_Object_Unsupported() {
        return BasicBclBaselines.TryDateTimeOffset( SampleUnsupported() );
    }

    [Benchmark]
    public DateTimeOffset SafeConvert_Object_Unsupported() {
        return SafeConvert.TryToDateTimeOffset( SampleUnsupported(), out DateTimeOffset value ) ? value : default;
    }

}
