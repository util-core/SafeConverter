using System;
using System.Globalization;
using BenchmarkDotNet.Attributes;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// TryToByte 各输入类型快速基准:字符串、装箱分派、全部值类型与窄化越界。
/// 输入按调用轮换 16 个样本,避免常量折叠与循环外提。
/// </summary>
[MemoryDiagnoser]
[ShortRunJob]
public class TryToByteQuickBenchmarks {
    private const NumberStyles IntegerStyle = NumberStyles.Integer | NumberStyles.AllowThousands;
    private static readonly CultureInfo InvariantCulture = CultureInfo.InvariantCulture;

    private readonly string[] _texts;
    private readonly string[] _invalidTexts;
    private readonly string[] _overflowTexts;
    private readonly object[] _boxedBytes;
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

    private readonly int[] _intOverflows;
    private readonly long[] _longOverflows;
    private readonly uint[] _uintOverflows;
    private readonly ulong[] _ulongOverflows;
    private readonly float[] _floatOverflows;
    private readonly double[] _doubleOverflows;
    private readonly decimal[] _decimalOverflows;
    private readonly sbyte[] _sbyteNegatives;
    private readonly short[] _shortNegatives;
    private readonly char[] _charOverflows;

    private int _cursor;

    public TryToByteQuickBenchmarks() {
        _texts = CreateStrings();
        _invalidTexts = CreateInvalidTexts();
        _overflowTexts = CreateOverflowTexts();
        _boxedBytes = CreateBoxed<byte>( 42 );
        _boxedTexts = CreateBoxed<string>( "42" );
        _boxedInts = CreateBoxed<int>( 42 );
        _boxedEnums = CreateBoxed<ProbeColor>( ProbeColor.Green );
        _boxedDoubles = CreateBoxed<double>( 42.9d );
        _boxedByteArrays = CreateBoxed<byte[]>( new byte[] { 42, 0, 0, 0 } );
        _unsupported = CreateUnsupported();
        _boxedNulls = new object[16];

        _boolValues = new[] { true, false, true, false, true, false, true, false, true, false, true, false, true, false, true, false };
        _nullableBools = new bool?[] { true, false, true, false, true, false, true, false, true, false, true, false, true, false, true, false };
        _intValues = Create<int>( 42 );
        _nullableInts = CreateNullable<int>( 42 );
        _longValues = Create<long>( 42L );
        _nullableLongs = CreateNullable<long>( 42L );
        _shortValues = Create<short>( 42 );
        _nullableShorts = CreateNullable<short>( 42 );
        _ushortValues = Create<ushort>( 42 );
        _nullableUShorts = CreateNullable<ushort>( 42 );
        _byteValues = Create<byte>( 42 );
        _nullableBytes = CreateNullable<byte>( 42 );
        _sbyteValues = Create<sbyte>( 42 );
        _nullableSBytes = CreateNullable<sbyte>( 42 );
        _uintValues = Create<uint>( 42U );
        _nullableUInts = CreateNullable<uint>( 42U );
        _ulongValues = Create<ulong>( 42UL );
        _nullableULongs = CreateNullable<ulong>( 42UL );
        _floatValues = Create<float>( 42.9f );
        _nullableFloats = CreateNullable<float>( 42.9f );
        _doubleValues = Create<double>( 42.9d );
        _nullableDoubles = CreateNullable<double>( 42.9d );
        _decimalValues = Create<decimal>( 42.9m );
        _nullableDecimals = CreateNullable<decimal>( 42.9m );
        _charValues = Create<char>( 'A' );
        _nullableChars = CreateNullable<char>( 'A' );
        _enumValues = CreateEnums();
        _nullableEnumValues = CreateNullableEnums();
        _byteArrays = CreateByteArrays();
        _dateTimes = CreateDateTimes();

        _intOverflows = Create<int>( 300 );
        _longOverflows = Create<long>( 300L );
        _uintOverflows = Create<uint>( 300U );
        _ulongOverflows = Create<ulong>( 300UL );
        _floatOverflows = Create<float>( 300.5f );
        _doubleOverflows = Create<double>( 300.5d );
        _decimalOverflows = Create<decimal>( 300.5m );
        _sbyteNegatives = Create<sbyte>( -1 );
        _shortNegatives = Create<short>( -1 );
        _charOverflows = Create<char>( (char)256 );
    }

    [GlobalSetup]
    public void Validate() {
        Ensure( SafeConvert.TryToByte( _texts[0], out byte value ), value, 42, "string" );
        EnsureFailure( SafeConvert.TryToByte( _invalidTexts[0], out _ ), "string invalid" );
        EnsureFailure( SafeConvert.TryToByte( _overflowTexts[0], out _ ), "string overflow" );
        Ensure( ToByteGeneric( _texts[0], out value ), value, 42, "generic string" );
        Ensure( SafeConvert.TryToByte( _boxedBytes[0], out value ), value, 42, "object(byte)" );
        Ensure( SafeConvert.TryToByte( _boxedTexts[0], out value ), value, 42, "object(string)" );
        Ensure( SafeConvert.TryToByte( _boxedInts[0], out value ), value, 42, "object(int)" );
        Ensure( SafeConvert.TryToByte( _boxedEnums[0], out value ), value, 2, "object(enum)" );
        Ensure( SafeConvert.TryToByte( _boxedDoubles[0], out value ), value, 42, "object(double)" );
        Ensure( SafeConvert.TryToByte( _boxedByteArrays[0], out value ), value, 42, "object(byte[])" );
        EnsureFailure( SafeConvert.TryToByte( _unsupported[0], out _ ), "object unsupported" );
        EnsureFailure( SafeConvert.TryToByte( _boxedNulls[0], out _ ), "object null" );
        Ensure( ToByteGeneric( _boxedInts[0], out value ), value, 42, "generic object" );
        Ensure( SafeConvert.TryToByte( _boolValues[0], out value ), value, 1, "bool" );
        Ensure( SafeConvert.TryToByte( _intValues[0], out value ), value, 42, "int" );
        Ensure( SafeConvert.TryToByte( _longValues[0], out value ), value, 42, "long" );
        Ensure( SafeConvert.TryToByte( _shortValues[0], out value ), value, 42, "short" );
        Ensure( SafeConvert.TryToByte( _ushortValues[0], out value ), value, 42, "ushort" );
        Ensure( SafeConvert.TryToByte( _byteValues[0], out value ), value, 42, "byte" );
        Ensure( SafeConvert.TryToByte( _sbyteValues[0], out value ), value, 42, "sbyte" );
        Ensure( SafeConvert.TryToByte( _uintValues[0], out value ), value, 42, "uint" );
        Ensure( SafeConvert.TryToByte( _ulongValues[0], out value ), value, 42, "ulong" );
        Ensure( SafeConvert.TryToByte( _floatValues[0], out value ), value, 42, "float" );
        Ensure( SafeConvert.TryToByte( _doubleValues[0], out value ), value, 42, "double" );
        Ensure( SafeConvert.TryToByte( _decimalValues[0], out value ), value, 42, "decimal" );
        Ensure( SafeConvert.TryToByte( _charValues[0], out value ), value, 65, "char" );
        Ensure( SafeConvert.TryToByte( _enumValues[0], out value ), value, 1, "enum" );
        Ensure( SafeConvert.TryToByte( _nullableEnumValues[0], out value ), value, 1, "enum?" );
        Ensure( SafeConvert.TryToByte( _byteArrays[0], out value ), value, 42, "byte[]" );
        EnsureFailure( SafeConvert.TryToByte( _dateTimes[0], out _ ), "DateTime" );
        EnsureFailure( SafeConvert.TryToByte( _intOverflows[0], out _ ), "int overflow" );
        EnsureFailure( SafeConvert.TryToByte( _longOverflows[0], out _ ), "long overflow" );
        EnsureFailure( SafeConvert.TryToByte( _uintOverflows[0], out _ ), "uint overflow" );
        EnsureFailure( SafeConvert.TryToByte( _ulongOverflows[0], out _ ), "ulong overflow" );
        EnsureFailure( SafeConvert.TryToByte( _floatOverflows[0], out _ ), "float overflow" );
        EnsureFailure( SafeConvert.TryToByte( _doubleOverflows[0], out _ ), "double overflow" );
        EnsureFailure( SafeConvert.TryToByte( _decimalOverflows[0], out _ ), "decimal overflow" );
        EnsureFailure( SafeConvert.TryToByte( _sbyteNegatives[0], out _ ), "sbyte negative" );
        EnsureFailure( SafeConvert.TryToByte( _shortNegatives[0], out _ ), "short negative" );
        EnsureFailure( SafeConvert.TryToByte( _charOverflows[0], out _ ), "char overflow" );
        EnsureFailure( SafeConvert.TryToByte( (byte?)null, out _ ), "byte? none" );
        EnsureFailure( SafeConvert.TryToByte( (int?)null, out _ ), "int? none" );
    }

    private T Sample<T>( T[] values ) {
        return values[_cursor++ & 15];
    }

    private static bool ToByteGeneric<T>( T input, out byte result ) {
        return SafeConvert.TryToByte( input, out result );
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

    private static string[] CreateStrings() {
        var values = new string[16];
        for ( int i = 0; i < values.Length; i++ )
            values[i] = ( 42 + i ).ToString( InvariantCulture );
        return values;
    }

    private static string[] CreateInvalidTexts() {
        var values = new string[16];
        for ( int i = 0; i < values.Length; i++ )
            values[i] = i switch {
                0 => "abc",
                1 => string.Empty,
                2 => "4 2",
                3 => "truth",
                _ => "invalid" + (char)( 'a' + i ),
            };
        return values;
    }

    private static string[] CreateOverflowTexts() {
        var values = new string[16];
        for ( int i = 0; i < values.Length; i++ )
            values[i] = ( 256 + i ).ToString( InvariantCulture );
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
            values[i] = new byte[] { (byte)( 42 + i ), 0, 0, 0 };
        return values;
    }

    private static DateTime[] CreateDateTimes() {
        var values = new DateTime[16];
        for ( int i = 0; i < values.Length; i++ )
            values[i] = new DateTime( 2026, 1, 1 ).AddDays( i );
        return values;
    }

    private static void Ensure( bool success, byte value, int expected, string caseName ) {
        if ( success == false || value != expected )
            throw new InvalidOperationException( $"{caseName}: 期望 {expected},实际 {value}({success})" );
    }

    private static void EnsureFailure( bool success, string caseName ) {
        if ( success )
            throw new InvalidOperationException( $"{caseName}: 期望失败,实际成功" );
    }

    #region 字符串

    [Benchmark( Baseline = true )]
    public byte Bcl_ByteTryParse() {
        return byte.TryParse( Sample( _texts ), IntegerStyle, InvariantCulture, out byte value ) ? value : (byte)0;
    }

    [Benchmark]
    public byte TryToByte_String() {
        return SafeConvert.TryToByte( Sample( _texts ), out byte value ) ? value : (byte)0;
    }

    [Benchmark]
    public byte TryToByte_String_Invalid() {
        return SafeConvert.TryToByte( Sample( _invalidTexts ), out byte value ) ? value : (byte)0;
    }

    /// <summary>
    /// 非法字符串解析对照:同输入下解析器本身的开销
    /// </summary>
    [Benchmark]
    public byte CharParser_TryParse_Invalid() {
        return CharSpanParser.TryParse<byte>( Sample( _invalidTexts ), out byte value ) ? value : (byte)0;
    }

    [Benchmark]
    public byte TryToByte_String_Overflow() {
        return SafeConvert.TryToByte( Sample( _overflowTexts ), out byte value ) ? value : (byte)0;
    }

    [Benchmark]
    public byte TryToByte_Generic_String() {
        return ToByteGeneric( Sample( _texts ), out byte value ) ? value : (byte)0;
    }

    #endregion

    #region 装箱对象

    [Benchmark]
    public byte TryToByte_Object_Byte() {
        return SafeConvert.TryToByte( Sample( _boxedBytes ), out byte value ) ? value : (byte)0;
    }

    [Benchmark]
    public byte TryToByte_Object_String() {
        return SafeConvert.TryToByte( Sample( _boxedTexts ), out byte value ) ? value : (byte)0;
    }

    [Benchmark]
    public byte TryToByte_Object_Int() {
        return SafeConvert.TryToByte( Sample( _boxedInts ), out byte value ) ? value : (byte)0;
    }

    [Benchmark]
    public byte TryToByte_Object_Enum() {
        return SafeConvert.TryToByte( Sample( _boxedEnums ), out byte value ) ? value : (byte)0;
    }

    [Benchmark]
    public byte TryToByte_Object_Double() {
        return SafeConvert.TryToByte( Sample( _boxedDoubles ), out byte value ) ? value : (byte)0;
    }

    [Benchmark]
    public byte TryToByte_Object_Bytes() {
        return SafeConvert.TryToByte( Sample( _boxedByteArrays ), out byte value ) ? value : (byte)0;
    }

    [Benchmark]
    public byte TryToByte_Object_Unsupported() {
        return SafeConvert.TryToByte( Sample( _unsupported ), out byte value ) ? value : (byte)0;
    }

    [Benchmark]
    public byte TryToByte_Object_Null() {
        return SafeConvert.TryToByte( Sample( _boxedNulls ), out byte value ) ? value : (byte)0;
    }

    [Benchmark]
    public byte TryToByte_Generic_Object() {
        return ToByteGeneric( Sample( _boxedInts ), out byte value ) ? value : (byte)0;
    }

    #endregion

    #region 值类型

    [Benchmark] public byte TryToByte_Bool() => SafeConvert.TryToByte( Sample( _boolValues ), out byte v ) ? v : (byte)0;
    [Benchmark] public byte TryToByte_NullableBool() => SafeConvert.TryToByte( Sample( _nullableBools ), out byte v ) ? v : (byte)0;
    [Benchmark] public byte TryToByte_Int() => SafeConvert.TryToByte( Sample( _intValues ), out byte v ) ? v : (byte)0;
    [Benchmark] public byte TryToByte_NullableInt() => SafeConvert.TryToByte( Sample( _nullableInts ), out byte v ) ? v : (byte)0;
    [Benchmark] public byte TryToByte_Long() => SafeConvert.TryToByte( Sample( _longValues ), out byte v ) ? v : (byte)0;
    [Benchmark] public byte TryToByte_NullableLong() => SafeConvert.TryToByte( Sample( _nullableLongs ), out byte v ) ? v : (byte)0;
    [Benchmark] public byte TryToByte_Short() => SafeConvert.TryToByte( Sample( _shortValues ), out byte v ) ? v : (byte)0;
    [Benchmark] public byte TryToByte_NullableShort() => SafeConvert.TryToByte( Sample( _nullableShorts ), out byte v ) ? v : (byte)0;
    [Benchmark] public byte TryToByte_UShort() => SafeConvert.TryToByte( Sample( _ushortValues ), out byte v ) ? v : (byte)0;
    [Benchmark] public byte TryToByte_NullableUShort() => SafeConvert.TryToByte( Sample( _nullableUShorts ), out byte v ) ? v : (byte)0;
    [Benchmark] public byte TryToByte_Byte() => SafeConvert.TryToByte( Sample( _byteValues ), out byte v ) ? v : (byte)0;
    [Benchmark] public byte TryToByte_NullableByte() => SafeConvert.TryToByte( Sample( _nullableBytes ), out byte v ) ? v : (byte)0;
    [Benchmark] public byte TryToByte_SByte() => SafeConvert.TryToByte( Sample( _sbyteValues ), out byte v ) ? v : (byte)0;
    [Benchmark] public byte TryToByte_NullableSByte() => SafeConvert.TryToByte( Sample( _nullableSBytes ), out byte v ) ? v : (byte)0;
    [Benchmark] public byte TryToByte_UInt() => SafeConvert.TryToByte( Sample( _uintValues ), out byte v ) ? v : (byte)0;
    [Benchmark] public byte TryToByte_NullableUInt() => SafeConvert.TryToByte( Sample( _nullableUInts ), out byte v ) ? v : (byte)0;
    [Benchmark] public byte TryToByte_ULong() => SafeConvert.TryToByte( Sample( _ulongValues ), out byte v ) ? v : (byte)0;
    [Benchmark] public byte TryToByte_NullableULong() => SafeConvert.TryToByte( Sample( _nullableULongs ), out byte v ) ? v : (byte)0;
    [Benchmark] public byte TryToByte_Float() => SafeConvert.TryToByte( Sample( _floatValues ), out byte v ) ? v : (byte)0;
    [Benchmark] public byte TryToByte_NullableFloat() => SafeConvert.TryToByte( Sample( _nullableFloats ), out byte v ) ? v : (byte)0;
    [Benchmark] public byte TryToByte_Double() => SafeConvert.TryToByte( Sample( _doubleValues ), out byte v ) ? v : (byte)0;
    [Benchmark] public byte TryToByte_NullableDouble() => SafeConvert.TryToByte( Sample( _nullableDoubles ), out byte v ) ? v : (byte)0;
    [Benchmark] public byte TryToByte_Decimal() => SafeConvert.TryToByte( Sample( _decimalValues ), out byte v ) ? v : (byte)0;
    [Benchmark] public byte TryToByte_NullableDecimal() => SafeConvert.TryToByte( Sample( _nullableDecimals ), out byte v ) ? v : (byte)0;
    [Benchmark] public byte TryToByte_Char() => SafeConvert.TryToByte( Sample( _charValues ), out byte v ) ? v : (byte)0;
    [Benchmark] public byte TryToByte_NullableChar() => SafeConvert.TryToByte( Sample( _nullableChars ), out byte v ) ? v : (byte)0;
    [Benchmark] public byte TryToByte_Enum() => SafeConvert.TryToByte( Sample( _enumValues ), out byte v ) ? v : (byte)0;
    [Benchmark] public byte TryToByte_NullableEnum() => SafeConvert.TryToByte( Sample( _nullableEnumValues ), out byte v ) ? v : (byte)0;
    [Benchmark] public byte TryToByte_Bytes() => SafeConvert.TryToByte( Sample( _byteArrays ), out byte v ) ? v : (byte)0;
    [Benchmark] public byte TryToByte_DateTime() => SafeConvert.TryToByte( Sample( _dateTimes ), out byte v ) ? v : (byte)0;

    #endregion

    #region 越界

    [Benchmark] public byte TryToByte_Int_Overflow() => SafeConvert.TryToByte( Sample( _intOverflows ), out byte v ) ? v : (byte)0;
    [Benchmark] public byte TryToByte_Long_Overflow() => SafeConvert.TryToByte( Sample( _longOverflows ), out byte v ) ? v : (byte)0;
    [Benchmark] public byte TryToByte_UInt_Overflow() => SafeConvert.TryToByte( Sample( _uintOverflows ), out byte v ) ? v : (byte)0;
    [Benchmark] public byte TryToByte_ULong_Overflow() => SafeConvert.TryToByte( Sample( _ulongOverflows ), out byte v ) ? v : (byte)0;
    [Benchmark] public byte TryToByte_Float_Overflow() => SafeConvert.TryToByte( Sample( _floatOverflows ), out byte v ) ? v : (byte)0;
    [Benchmark] public byte TryToByte_Double_Overflow() => SafeConvert.TryToByte( Sample( _doubleOverflows ), out byte v ) ? v : (byte)0;
    [Benchmark] public byte TryToByte_Decimal_Overflow() => SafeConvert.TryToByte( Sample( _decimalOverflows ), out byte v ) ? v : (byte)0;
    [Benchmark] public byte TryToByte_SByte_Negative() => SafeConvert.TryToByte( Sample( _sbyteNegatives ), out byte v ) ? v : (byte)0;
    [Benchmark] public byte TryToByte_Short_Negative() => SafeConvert.TryToByte( Sample( _shortNegatives ), out byte v ) ? v : (byte)0;
    [Benchmark] public byte TryToByte_Char_Overflow() => SafeConvert.TryToByte( Sample( _charOverflows ), out byte v ) ? v : (byte)0;

    #endregion

    #region 对象 int 对照

    [Benchmark]
    public byte Object_Int_Legacy() {
        object input = Sample( _boxedInts );
        Type type = input.GetType();
        if ( type == typeof( int ) ) {
            int value = (int)input;
            byte? converted = value >= 0 && value <= byte.MaxValue ? (byte)value : null;
            return converted.GetValueOrDefault();
        }
        return 0;
    }

    [Benchmark]
    public byte Object_Int_Direct() {
        object input = Sample( _boxedInts );
        if ( input is int value )
            return value >= 0 && value <= byte.MaxValue ? (byte)value : (byte)0;
        return 0;
    }

    #endregion

    #region decimal 写法对照

    [Benchmark]
    public byte Decimal_Legacy_Nullable() {
        decimal value = Sample( _decimalValues );
        decimal trunc = decimal.Truncate( value );
        byte? converted = trunc >= 0 && trunc <= byte.MaxValue ? (byte)trunc : null;
        return converted.GetValueOrDefault();
    }

    [Benchmark]
    public byte Decimal_Truncate_Try() {
        decimal value = Sample( _decimalValues );
        decimal trunc = decimal.Truncate( value );
        return trunc >= 0 && trunc <= byte.MaxValue ? (byte)trunc : (byte)0;
    }

    [Benchmark]
    public byte Decimal_Range_Try() {
        decimal value = Sample( _decimalValues );
        return value >= 0 && value < byte.MaxValue + 1m ? (byte)value : (byte)0;
    }

    #endregion
}
