using System;
using BenchmarkDotNet.Attributes;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// TryToBool 各输入类型快速基准:字符串、装箱分派、全部值类型与不可转换路径。
/// 输入按调用轮换 16 个样本,避免常量折叠与循环外提。
/// </summary>
[MemoryDiagnoser]
[ShortRunJob]
public class TryToBoolQuickBenchmarks {
    private readonly string[] _texts;
    private readonly string[] _invalidTexts;
    private readonly object[] _boxedBools;
    private readonly object[] _boxedTexts;
    private readonly object[] _boxedInts;
    private readonly object[] _boxedEnums;
    private readonly object[] _boxedDoubles;
    private readonly object[] _boxedByteArrays;
    private readonly object[] _unsupported;
    private readonly object[] _boxedNulls;

    private readonly bool[] _boolValues;
    private readonly bool?[] _nullableBools;
    private readonly int[] _intValues;
    private readonly int?[] _nullableInts;
    private readonly long[] _longValues;
    private readonly long?[] _nullableLongs;
    private readonly short[] _shortValues;
    private readonly short?[] _nullableShorts;
    private readonly ushort[] _ushortValues;
    private readonly ushort?[] _nullableUShorts;
    private readonly byte[] _byteValues;
    private readonly byte?[] _nullableBytes;
    private readonly sbyte[] _sbyteValues;
    private readonly sbyte?[] _nullableSBytes;
    private readonly uint[] _uintValues;
    private readonly uint?[] _nullableUInts;
    private readonly ulong[] _ulongValues;
    private readonly ulong?[] _nullableULongs;
    private readonly float[] _floatValues;
    private readonly float?[] _nullableFloats;
    private readonly double[] _doubleValues;
    private readonly double?[] _nullableDoubles;
    private readonly decimal[] _decimalValues;
    private readonly decimal?[] _nullableDecimals;
    private readonly char[] _charValues;
    private readonly char?[] _nullableChars;
    private readonly ProbeColor[] _enumValues;
    private readonly ProbeColor?[] _nullableEnumValues;
    private readonly byte[][] _byteArrays;
    private readonly DateTime[] _dateTimes;

    private int _cursor;

    public TryToBoolQuickBenchmarks() {
        _texts = CreateTexts();
        _invalidTexts = CreateInvalidTexts();
        _boxedBools = CreateBoxed<bool>( true );
        _boxedTexts = CreateBoxed<string>( "true" );
        _boxedInts = CreateBoxed<int>( 1 );
        _boxedEnums = CreateBoxed<ProbeColor>( ProbeColor.Green );
        _boxedDoubles = CreateBoxed<double>( 1.5d );
        _boxedByteArrays = CreateBoxed<byte[]>( new byte[] { 1, 0, 0, 0 } );
        _unsupported = CreateUnsupported();
        _boxedNulls = new object[16];

        _boolValues = new[] { true, false, true, false, true, false, true, false, true, false, true, false, true, false, true, false };
        _nullableBools = new bool?[] { true, false, true, false, true, false, true, false, true, false, true, false, true, false, true, false };
        _intValues = Create<int>( 1 );
        _nullableInts = CreateNullable<int>( 1 );
        _longValues = Create<long>( 1L );
        _nullableLongs = CreateNullable<long>( 1L );
        _shortValues = Create<short>( 1 );
        _nullableShorts = CreateNullable<short>( 1 );
        _ushortValues = Create<ushort>( 1 );
        _nullableUShorts = CreateNullable<ushort>( 1 );
        _byteValues = Create<byte>( 1 );
        _nullableBytes = CreateNullable<byte>( 1 );
        _sbyteValues = Create<sbyte>( 1 );
        _nullableSBytes = CreateNullable<sbyte>( 1 );
        _uintValues = Create<uint>( 1U );
        _nullableUInts = CreateNullable<uint>( 1U );
        _ulongValues = Create<ulong>( 1UL );
        _nullableULongs = CreateNullable<ulong>( 1UL );
        _floatValues = Create<float>( 1.5f );
        _nullableFloats = CreateNullable<float>( 1.5f );
        _doubleValues = Create<double>( 1.5d );
        _nullableDoubles = CreateNullable<double>( 1.5d );
        _decimalValues = Create<decimal>( 1.5m );
        _nullableDecimals = CreateNullable<decimal>( 1.5m );
        _charValues = Create<char>( 'A' );
        _nullableChars = CreateNullable<char>( 'A' );
        _enumValues = CreateEnums();
        _nullableEnumValues = CreateNullableEnums();
        _byteArrays = CreateByteArrays();
        _dateTimes = CreateDateTimes();
    }

    [GlobalSetup]
    public void Validate() {
        Ensure( SafeConvert.TryToBool( _texts[0], out bool value ), value, true, "string" );
        Ensure( SafeConvert.TryToBool( _texts[1], out value ), value, false, "string false" );
        EnsureFailure( SafeConvert.TryToBool( _invalidTexts[0], out _ ), "string invalid" );
        Ensure( ToBoolGeneric( _texts[0], out value ), value, true, "generic string" );
        Ensure( SafeConvert.TryToBool( _boxedBools[0], out value ), value, true, "object(bool)" );
        Ensure( SafeConvert.TryToBool( _boxedTexts[0], out value ), value, true, "object(string)" );
        Ensure( SafeConvert.TryToBool( _boxedInts[0], out value ), value, true, "object(int)" );
        Ensure( SafeConvert.TryToBool( _boxedEnums[0], out value ), value, true, "object(enum)" );
        Ensure( SafeConvert.TryToBool( _boxedDoubles[0], out value ), value, true, "object(double)" );
        Ensure( SafeConvert.TryToBool( _boxedByteArrays[0], out value ), value, true, "object(byte[])" );
        EnsureFailure( SafeConvert.TryToBool( _unsupported[0], out _ ), "object unsupported" );
        EnsureFailure( SafeConvert.TryToBool( _boxedNulls[0], out _ ), "object null" );
        Ensure( ToBoolGeneric( _boxedInts[0], out value ), value, true, "generic object" );
        Ensure( SafeConvert.TryToBool( _boolValues[0], out value ), value, true, "bool" );
        Ensure( SafeConvert.TryToBool( _nullableBools[0], out value ), value, true, "bool?" );
        Ensure( SafeConvert.TryToBool( _intValues[0], out value ), value, true, "int" );
        Ensure( SafeConvert.TryToBool( _nullableInts[0], out value ), value, true, "int?" );
        Ensure( SafeConvert.TryToBool( _longValues[0], out value ), value, true, "long" );
        Ensure( SafeConvert.TryToBool( _shortValues[0], out value ), value, true, "short" );
        Ensure( SafeConvert.TryToBool( _ushortValues[0], out value ), value, true, "ushort" );
        Ensure( SafeConvert.TryToBool( _byteValues[0], out value ), value, true, "byte" );
        Ensure( SafeConvert.TryToBool( _sbyteValues[0], out value ), value, true, "sbyte" );
        Ensure( SafeConvert.TryToBool( _uintValues[0], out value ), value, true, "uint" );
        Ensure( SafeConvert.TryToBool( _ulongValues[0], out value ), value, true, "ulong" );
        Ensure( SafeConvert.TryToBool( _floatValues[0], out value ), value, true, "float" );
        Ensure( SafeConvert.TryToBool( _doubleValues[0], out value ), value, true, "double" );
        Ensure( SafeConvert.TryToBool( _decimalValues[0], out value ), value, true, "decimal" );
        Ensure( SafeConvert.TryToBool( _charValues[0], out value ), value, true, "char" );
        Ensure( SafeConvert.TryToBool( _enumValues[0], out value ), value, true, "enum" );
        Ensure( SafeConvert.TryToBool( _nullableEnumValues[0], out value ), value, true, "enum?" );
        Ensure( SafeConvert.TryToBool( _byteArrays[0], out value ), value, true, "byte[]" );
        EnsureFailure( SafeConvert.TryToBool( _dateTimes[0], out _ ), "DateTime" );
        EnsureFailure( SafeConvert.TryToBool( (bool?)null, out _ ), "bool? none" );
        EnsureFailure( SafeConvert.TryToBool( (int?)null, out _ ), "int? none" );
        EnsureFailure( SafeConvert.TryToBool( (decimal?)null, out _ ), "decimal? none" );
    }

    private T Sample<T>( T[] values ) {
        return values[_cursor++ & 15];
    }

    private static bool ToBoolGeneric<T>( T input, out bool result ) {
        return SafeConvert.TryToBool( input, out result );
    }

    private static T[] Create<T>( T seed ) where T : struct, IComparable<T> {
        var values = new T[16];
        for ( int i = 0; i < values.Length; i++ )
            values[i] = Add( seed, i );
        return values;
    }

    private static T?[] CreateNullable<T>( T seed ) where T : struct, IComparable<T> {
        var values = new T?[16];
        for ( int i = 0; i < values.Length; i++ )
            values[i] = Add( seed, i );
        return values;
    }

    private static T Add<T>( T seed, int offset ) where T : struct, IComparable<T> {
        object value = seed switch {
            int typed => typed + offset,
            long typed => typed + offset,
            short typed => (short)( typed + offset ),
            ushort typed => (ushort)( typed + offset ),
            byte typed => (byte)( typed + offset ),
            sbyte typed => (sbyte)( typed + offset ),
            uint typed => typed + (uint)offset,
            ulong typed => typed + (ulong)offset,
            float typed => typed + offset,
            double typed => typed + offset,
            decimal typed => typed + offset,
            char typed => (char)( typed + offset ),
            _ => throw new NotSupportedException( typeof( T ).Name ),
        };
        return (T)value;
    }

    private static ProbeColor[] CreateEnums() {
        var values = new ProbeColor[16];
        for ( int i = 0; i < values.Length; i++ )
            values[i] = (ProbeColor)( i % 3 + 1 );
        return values;
    }

    private static ProbeColor?[] CreateNullableEnums() {
        var values = new ProbeColor?[16];
        for ( int i = 0; i < values.Length; i++ )
            values[i] = (ProbeColor)( i % 3 + 1 );
        return values;
    }

    private static string[] CreateTexts() {
        string[] pool = ["true", "false", "1", "0", "yes", "no", " TRUE ", "false", "true", "false", "1", "0", "yes", "no", "true", "false"];
        return pool;
    }

    private static string[] CreateInvalidTexts() {
        var values = new string[16];
        for ( int i = 0; i < values.Length; i++ )
            values[i] = i switch {
                0 => "abc",
                1 => string.Empty,
                2 => "12x",
                3 => "truth",
                4 => "fals",
                5 => "2",
                _ => "invalid" + (char)( 'a' + i ),
            };
        return values;
    }

    private static object[] CreateBoxed<T>( T seed ) {
        var values = new object[16];
        for ( int i = 0; i < values.Length; i++ )
            values[i] = seed;
        return values;
    }

    private static object[] CreateUnsupported() {
        var values = new object[16];
        for ( int i = 0; i < values.Length; i++ )
            values[i] = new object();
        return values;
    }

    private static byte[][] CreateByteArrays() {
        var values = new byte[16][];
        for ( int i = 0; i < values.Length; i++ )
            values[i] = i switch {
                0 => new byte[] { 1, 0, 0, 0 },
                1 => new byte[] { 0, 1, 1, 1 },
                _ => new byte[] { (byte)( i + 1 ), 0, 0, 0 },
            };
        return values;
    }

    private static DateTime[] CreateDateTimes() {
        var values = new DateTime[16];
        for ( int i = 0; i < values.Length; i++ )
            values[i] = new DateTime( 2026, 1, 1 ).AddDays( i );
        return values;
    }

    private static void Ensure( bool success, bool value, bool expected, string caseName ) {
        if ( success == false || value != expected )
            throw new InvalidOperationException( $"{caseName}: 期望 {expected},实际 {value}({success})" );
    }

    private static void EnsureFailure( bool success, string caseName ) {
        if ( success )
            throw new InvalidOperationException( $"{caseName}: 期望失败,实际成功" );
    }

    #region 字符串

    [Benchmark( Baseline = true )]
    public bool Bcl_BoolTryParse() {
        return bool.TryParse( Sample( _texts ), out bool value ) && value;
    }

    [Benchmark]
    public bool TryToBool_String() {
        return SafeConvert.TryToBool( Sample( _texts ), out bool value ) && value;
    }

    [Benchmark]
    public bool TryToBool_String_Invalid() {
        return SafeConvert.TryToBool( Sample( _invalidTexts ), out bool value ) && value;
    }

    [Benchmark]
    public bool TryToBool_Generic_String() {
        return ToBoolGeneric( Sample( _texts ), out bool value ) && value;
    }

    #endregion

    #region 装箱对象

    [Benchmark]
    public bool TryToBool_Object_Bool() {
        return SafeConvert.TryToBool( Sample( _boxedBools ), out bool value ) && value;
    }

    [Benchmark]
    public bool TryToBool_Object_String() {
        return SafeConvert.TryToBool( Sample( _boxedTexts ), out bool value ) && value;
    }

    [Benchmark]
    public bool TryToBool_Object_Int() {
        return SafeConvert.TryToBool( Sample( _boxedInts ), out bool value ) && value;
    }

    [Benchmark]
    public bool TryToBool_Object_Enum() {
        return SafeConvert.TryToBool( Sample( _boxedEnums ), out bool value ) && value;
    }

    /// <summary>
    /// 装箱枚举零值判定对照:直接 TypeCode 分派,不经 Int128 中间值
    /// </summary>
    [Benchmark]
    public bool TryToBool_Object_Enum_Direct() {
        object input = Sample( _boxedEnums );
        switch ( Type.GetTypeCode( input.GetType() ) ) {
            case TypeCode.Byte: return (byte)input != 0;
            case TypeCode.SByte: return (sbyte)input != 0;
            case TypeCode.Int16: return (short)input != 0;
            case TypeCode.UInt16: return (ushort)input != 0;
            case TypeCode.Int32: return (int)input != 0;
            case TypeCode.UInt32: return (uint)input != 0;
            case TypeCode.Int64: return (long)input != 0;
            case TypeCode.UInt64: return (ulong)input != 0;
            default: return false;
        }
    }

    [Benchmark]
    public bool TryToBool_Object_Double() {
        return SafeConvert.TryToBool( Sample( _boxedDoubles ), out bool value ) && value;
    }

    [Benchmark]
    public bool TryToBool_Object_Bytes() {
        return SafeConvert.TryToBool( Sample( _boxedByteArrays ), out bool value ) && value;
    }

    [Benchmark]
    public bool TryToBool_Object_Unsupported() {
        return SafeConvert.TryToBool( Sample( _unsupported ), out bool value ) && value;
    }

    [Benchmark]
    public bool TryToBool_Object_Null() {
        return SafeConvert.TryToBool( Sample( _boxedNulls ), out bool value ) && value;
    }

    [Benchmark]
    public bool TryToBool_Generic_Object() {
        return ToBoolGeneric( Sample( _boxedInts ), out bool value ) && value;
    }

    #endregion

    #region 值类型

    [Benchmark]
    public bool TryToBool_Bool() {
        return SafeConvert.TryToBool( Sample( _boolValues ), out bool value ) && value;
    }

    [Benchmark]
    public bool TryToBool_NullableBool() {
        return SafeConvert.TryToBool( Sample( _nullableBools ), out bool value ) && value;
    }

    [Benchmark]
    public bool TryToBool_Int() {
        return SafeConvert.TryToBool( Sample( _intValues ), out bool value ) && value;
    }

    [Benchmark]
    public bool TryToBool_NullableInt() {
        return SafeConvert.TryToBool( Sample( _nullableInts ), out bool value ) && value;
    }

    [Benchmark]
    public bool TryToBool_Long() {
        return SafeConvert.TryToBool( Sample( _longValues ), out bool value ) && value;
    }

    [Benchmark]
    public bool TryToBool_NullableLong() {
        return SafeConvert.TryToBool( Sample( _nullableLongs ), out bool value ) && value;
    }

    [Benchmark]
    public bool TryToBool_Short() {
        return SafeConvert.TryToBool( Sample( _shortValues ), out bool value ) && value;
    }

    [Benchmark]
    public bool TryToBool_NullableShort() {
        return SafeConvert.TryToBool( Sample( _nullableShorts ), out bool value ) && value;
    }

    [Benchmark]
    public bool TryToBool_UShort() {
        return SafeConvert.TryToBool( Sample( _ushortValues ), out bool value ) && value;
    }

    [Benchmark]
    public bool TryToBool_NullableUShort() {
        return SafeConvert.TryToBool( Sample( _nullableUShorts ), out bool value ) && value;
    }

    [Benchmark]
    public bool TryToBool_Byte() {
        return SafeConvert.TryToBool( Sample( _byteValues ), out bool value ) && value;
    }

    [Benchmark]
    public bool TryToBool_NullableByte() {
        return SafeConvert.TryToBool( Sample( _nullableBytes ), out bool value ) && value;
    }

    [Benchmark]
    public bool TryToBool_SByte() {
        return SafeConvert.TryToBool( Sample( _sbyteValues ), out bool value ) && value;
    }

    [Benchmark]
    public bool TryToBool_NullableSByte() {
        return SafeConvert.TryToBool( Sample( _nullableSBytes ), out bool value ) && value;
    }

    [Benchmark]
    public bool TryToBool_UInt() {
        return SafeConvert.TryToBool( Sample( _uintValues ), out bool value ) && value;
    }

    [Benchmark]
    public bool TryToBool_NullableUInt() {
        return SafeConvert.TryToBool( Sample( _nullableUInts ), out bool value ) && value;
    }

    [Benchmark]
    public bool TryToBool_ULong() {
        return SafeConvert.TryToBool( Sample( _ulongValues ), out bool value ) && value;
    }

    [Benchmark]
    public bool TryToBool_NullableULong() {
        return SafeConvert.TryToBool( Sample( _nullableULongs ), out bool value ) && value;
    }

    [Benchmark]
    public bool TryToBool_Float() {
        return SafeConvert.TryToBool( Sample( _floatValues ), out bool value ) && value;
    }

    [Benchmark]
    public bool TryToBool_NullableFloat() {
        return SafeConvert.TryToBool( Sample( _nullableFloats ), out bool value ) && value;
    }

    [Benchmark]
    public bool TryToBool_Double() {
        return SafeConvert.TryToBool( Sample( _doubleValues ), out bool value ) && value;
    }

    [Benchmark]
    public bool TryToBool_NullableDouble() {
        return SafeConvert.TryToBool( Sample( _nullableDoubles ), out bool value ) && value;
    }

    [Benchmark]
    public bool TryToBool_Decimal() {
        return SafeConvert.TryToBool( Sample( _decimalValues ), out bool value ) && value;
    }

    [Benchmark]
    public bool TryToBool_NullableDecimal() {
        return SafeConvert.TryToBool( Sample( _nullableDecimals ), out bool value ) && value;
    }

    [Benchmark]
    public bool TryToBool_Char() {
        return SafeConvert.TryToBool( Sample( _charValues ), out bool value ) && value;
    }

    [Benchmark]
    public bool TryToBool_NullableChar() {
        return SafeConvert.TryToBool( Sample( _nullableChars ), out bool value ) && value;
    }

    [Benchmark]
    public bool TryToBool_Enum() {
        return SafeConvert.TryToBool( Sample( _enumValues ), out bool value ) && value;
    }

    [Benchmark]
    public bool TryToBool_NullableEnum() {
        return SafeConvert.TryToBool( Sample( _nullableEnumValues ), out bool value ) && value;
    }

    [Benchmark]
    public bool TryToBool_Bytes() {
        return SafeConvert.TryToBool( Sample( _byteArrays ), out bool value ) && value;
    }

    [Benchmark]
    public bool TryToBool_DateTime() {
        return SafeConvert.TryToBool( Sample( _dateTimes ), out bool value ) && value;
    }

    #endregion
}
