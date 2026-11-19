using System;
using System.Globalization;
using BenchmarkDotNet.Attributes;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// TryToSByte 各输入类型快速基准:字符串、装箱分派、全部值类型与窄化越界。
/// 输入按调用轮换 16 个样本,避免常量折叠与循环外提。
/// </summary>
[MemoryDiagnoser]
[ShortRunJob]
public class TryToSByteQuickBenchmarks {
    private const NumberStyles IntegerStyle = NumberStyles.Integer | NumberStyles.AllowThousands;
    private static readonly CultureInfo InvariantCulture = CultureInfo.InvariantCulture;

    private readonly string[] _texts;
    private readonly string[] _invalidTexts;
    private readonly string[] _overflowTexts;
    private readonly string[] _negativeOverflowTexts;
    private readonly object[] _boxedSBytes;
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
    private readonly byte[] _byteOverflows;
    private readonly ushort[] _ushortOverflows;
    private readonly short[] _shortNegatives;
    private readonly int[] _intNegatives;
    private readonly float[] _floatNegatives;
    private readonly char[] _charOverflows;

    private int _cursor;

    public TryToSByteQuickBenchmarks() {
        _texts = CreateStrings();
        _invalidTexts = CreateInvalidTexts();
        _overflowTexts = CreateOverflowTexts();
        _negativeOverflowTexts = CreateNegativeOverflowTexts();
        _boxedSBytes = CreateBoxed<sbyte>( 42 );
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

        _intOverflows = Create<int>( 128 );
        _longOverflows = Create<long>( 128L );
        _uintOverflows = Create<uint>( 128U );
        _ulongOverflows = Create<ulong>( 128UL );
        _floatOverflows = Create<float>( 128.5f );
        _doubleOverflows = Create<double>( 128.5d );
        _decimalOverflows = Create<decimal>( 128.5m );
        _byteOverflows = Create<byte>( 200 );
        _ushortOverflows = Create<ushort>( 200 );
        _shortNegatives = Create<short>( -129 );
        _intNegatives = Create<int>( -129 );
        _floatNegatives = Create<float>( -129.5f );
        _charOverflows = Create<char>( (char)200 );
    }

    [GlobalSetup]
    public void Validate() {
        Ensure( SafeConvert.TryToSByte( _texts[0], out sbyte value ), value, 42, "string" );
        EnsureFailure( SafeConvert.TryToSByte( _invalidTexts[0], out _ ), "string invalid" );
        EnsureFailure( SafeConvert.TryToSByte( _overflowTexts[0], out _ ), "string overflow" );
        EnsureFailure( SafeConvert.TryToSByte( _negativeOverflowTexts[0], out _ ), "string negative overflow" );
        Ensure( ToSByteGeneric( _texts[0], out value ), value, 42, "generic string" );
        Ensure( SafeConvert.TryToSByte( _boxedSBytes[0], out value ), value, 42, "object(sbyte)" );
        Ensure( SafeConvert.TryToSByte( _boxedTexts[0], out value ), value, 42, "object(string)" );
        Ensure( SafeConvert.TryToSByte( _boxedInts[0], out value ), value, 42, "object(int)" );
        Ensure( SafeConvert.TryToSByte( _boxedEnums[0], out value ), value, 2, "object(enum)" );
        Ensure( SafeConvert.TryToSByte( _boxedDoubles[0], out value ), value, 42, "object(double)" );
        Ensure( SafeConvert.TryToSByte( _boxedByteArrays[0], out value ), value, 42, "object(byte[])" );
        EnsureFailure( SafeConvert.TryToSByte( _unsupported[0], out _ ), "object unsupported" );
        EnsureFailure( SafeConvert.TryToSByte( _boxedNulls[0], out _ ), "object null" );
        Ensure( ToSByteGeneric( _boxedInts[0], out value ), value, 42, "generic object" );
        Ensure( SafeConvert.TryToSByte( _boolValues[0], out value ), value, 1, "bool" );
        Ensure( SafeConvert.TryToSByte( _intValues[0], out value ), value, 42, "int" );
        Ensure( SafeConvert.TryToSByte( _longValues[0], out value ), value, 42, "long" );
        Ensure( SafeConvert.TryToSByte( _shortValues[0], out value ), value, 42, "short" );
        Ensure( SafeConvert.TryToSByte( _ushortValues[0], out value ), value, 42, "ushort" );
        Ensure( SafeConvert.TryToSByte( _byteValues[0], out value ), value, 42, "byte" );
        Ensure( SafeConvert.TryToSByte( _sbyteValues[0], out value ), value, 42, "sbyte" );
        Ensure( SafeConvert.TryToSByte( _uintValues[0], out value ), value, 42, "uint" );
        Ensure( SafeConvert.TryToSByte( _ulongValues[0], out value ), value, 42, "ulong" );
        Ensure( SafeConvert.TryToSByte( _floatValues[0], out value ), value, 42, "float" );
        Ensure( SafeConvert.TryToSByte( _doubleValues[0], out value ), value, 42, "double" );
        Ensure( SafeConvert.TryToSByte( _decimalValues[0], out value ), value, 42, "decimal" );
        Ensure( SafeConvert.TryToSByte( _charValues[0], out value ), value, 65, "char" );
        Ensure( SafeConvert.TryToSByte( _enumValues[0], out value ), value, 1, "enum" );
        Ensure( SafeConvert.TryToSByte( _nullableEnumValues[0], out value ), value, 1, "enum?" );
        Ensure( SafeConvert.TryToSByte( _byteArrays[0], out value ), value, 42, "byte[]" );
        EnsureFailure( SafeConvert.TryToSByte( _dateTimes[0], out _ ), "DateTime" );
        EnsureFailure( SafeConvert.TryToSByte( _intOverflows[0], out _ ), "int overflow" );
        EnsureFailure( SafeConvert.TryToSByte( _longOverflows[0], out _ ), "long overflow" );
        EnsureFailure( SafeConvert.TryToSByte( _uintOverflows[0], out _ ), "uint overflow" );
        EnsureFailure( SafeConvert.TryToSByte( _ulongOverflows[0], out _ ), "ulong overflow" );
        EnsureFailure( SafeConvert.TryToSByte( _floatOverflows[0], out _ ), "float overflow" );
        EnsureFailure( SafeConvert.TryToSByte( _doubleOverflows[0], out _ ), "double overflow" );
        EnsureFailure( SafeConvert.TryToSByte( _decimalOverflows[0], out _ ), "decimal overflow" );
        EnsureFailure( SafeConvert.TryToSByte( _byteOverflows[0], out _ ), "byte overflow" );
        EnsureFailure( SafeConvert.TryToSByte( _ushortOverflows[0], out _ ), "ushort overflow" );
        EnsureFailure( SafeConvert.TryToSByte( _shortNegatives[0], out _ ), "short negative" );
        EnsureFailure( SafeConvert.TryToSByte( _intNegatives[0], out _ ), "int negative" );
        EnsureFailure( SafeConvert.TryToSByte( _floatNegatives[0], out _ ), "float negative" );
        EnsureFailure( SafeConvert.TryToSByte( _charOverflows[0], out _ ), "char overflow" );
        EnsureFailure( SafeConvert.TryToSByte( (sbyte?)null, out _ ), "sbyte? none" );
        EnsureFailure( SafeConvert.TryToSByte( (int?)null, out _ ), "int? none" );
    }

    private T Sample<T>( T[] values ) {
        return values[_cursor++ & 15];
    }

    private static bool ToSByteGeneric<T>( T input, out sbyte result ) {
        return SafeConvert.TryToSByte( input, out result );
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
            values[i] = ( 128 + i ).ToString( InvariantCulture );
        return values;
    }

    private static string[] CreateNegativeOverflowTexts() {
        var values = new string[16];
        for ( int i = 0; i < values.Length; i++ )
            values[i] = ( -129 - i ).ToString( InvariantCulture );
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

    private static void Ensure( bool success, sbyte value, int expected, string caseName ) {
        if ( success == false || value != expected )
            throw new InvalidOperationException( $"{caseName}: 期望 {expected},实际 {value}({success})" );
    }

    private static void EnsureFailure( bool success, string caseName ) {
        if ( success )
            throw new InvalidOperationException( $"{caseName}: 期望失败,实际成功" );
    }

    #region 字符串

    [Benchmark( Baseline = true )]
    public sbyte Bcl_SByteTryParse() {
        return sbyte.TryParse( Sample( _texts ), IntegerStyle, InvariantCulture, out sbyte value ) ? value : (sbyte)0;
    }

    [Benchmark]
    public sbyte TryToSByte_String() {
        return SafeConvert.TryToSByte( Sample( _texts ), out sbyte value ) ? value : (sbyte)0;
    }

    [Benchmark]
    public sbyte TryToSByte_String_Invalid() {
        return SafeConvert.TryToSByte( Sample( _invalidTexts ), out sbyte value ) ? value : (sbyte)0;
    }

    [Benchmark]
    public sbyte TryToSByte_String_Overflow() {
        return SafeConvert.TryToSByte( Sample( _overflowTexts ), out sbyte value ) ? value : (sbyte)0;
    }

    [Benchmark]
    public sbyte TryToSByte_String_NegativeOverflow() {
        return SafeConvert.TryToSByte( Sample( _negativeOverflowTexts ), out sbyte value ) ? value : (sbyte)0;
    }

    [Benchmark]
    public sbyte TryToSByte_Generic_String() {
        return ToSByteGeneric( Sample( _texts ), out sbyte value ) ? value : (sbyte)0;
    }

    #endregion

    #region 装箱对象

    [Benchmark]
    public sbyte TryToSByte_Object_SByte() {
        return SafeConvert.TryToSByte( Sample( _boxedSBytes ), out sbyte value ) ? value : (sbyte)0;
    }

    [Benchmark]
    public sbyte TryToSByte_Object_String() {
        return SafeConvert.TryToSByte( Sample( _boxedTexts ), out sbyte value ) ? value : (sbyte)0;
    }

    [Benchmark]
    public sbyte TryToSByte_Object_Int() {
        return SafeConvert.TryToSByte( Sample( _boxedInts ), out sbyte value ) ? value : (sbyte)0;
    }

    [Benchmark]
    public sbyte TryToSByte_Object_Enum() {
        return SafeConvert.TryToSByte( Sample( _boxedEnums ), out sbyte value ) ? value : (sbyte)0;
    }

    [Benchmark]
    public sbyte TryToSByte_Object_Double() {
        return SafeConvert.TryToSByte( Sample( _boxedDoubles ), out sbyte value ) ? value : (sbyte)0;
    }

    [Benchmark]
    public sbyte TryToSByte_Object_Bytes() {
        return SafeConvert.TryToSByte( Sample( _boxedByteArrays ), out sbyte value ) ? value : (sbyte)0;
    }

    [Benchmark]
    public sbyte TryToSByte_Object_Unsupported() {
        return SafeConvert.TryToSByte( Sample( _unsupported ), out sbyte value ) ? value : (sbyte)0;
    }

    [Benchmark]
    public sbyte TryToSByte_Object_Null() {
        return SafeConvert.TryToSByte( Sample( _boxedNulls ), out sbyte value ) ? value : (sbyte)0;
    }

    [Benchmark]
    public sbyte TryToSByte_Generic_Object() {
        return ToSByteGeneric( Sample( _boxedInts ), out sbyte value ) ? value : (sbyte)0;
    }

    #endregion

    #region 值类型

    [Benchmark] public sbyte TryToSByte_Bool() => SafeConvert.TryToSByte( Sample( _boolValues ), out sbyte v ) ? v : (sbyte)0;
    [Benchmark] public sbyte TryToSByte_NullableBool() => SafeConvert.TryToSByte( Sample( _nullableBools ), out sbyte v ) ? v : (sbyte)0;
    [Benchmark] public sbyte TryToSByte_Int() => SafeConvert.TryToSByte( Sample( _intValues ), out sbyte v ) ? v : (sbyte)0;
    [Benchmark] public sbyte TryToSByte_NullableInt() => SafeConvert.TryToSByte( Sample( _nullableInts ), out sbyte v ) ? v : (sbyte)0;
    [Benchmark] public sbyte TryToSByte_Long() => SafeConvert.TryToSByte( Sample( _longValues ), out sbyte v ) ? v : (sbyte)0;
    [Benchmark] public sbyte TryToSByte_NullableLong() => SafeConvert.TryToSByte( Sample( _nullableLongs ), out sbyte v ) ? v : (sbyte)0;
    [Benchmark] public sbyte TryToSByte_Short() => SafeConvert.TryToSByte( Sample( _shortValues ), out sbyte v ) ? v : (sbyte)0;
    [Benchmark] public sbyte TryToSByte_NullableShort() => SafeConvert.TryToSByte( Sample( _nullableShorts ), out sbyte v ) ? v : (sbyte)0;
    [Benchmark] public sbyte TryToSByte_UShort() => SafeConvert.TryToSByte( Sample( _ushortValues ), out sbyte v ) ? v : (sbyte)0;
    [Benchmark] public sbyte TryToSByte_NullableUShort() => SafeConvert.TryToSByte( Sample( _nullableUShorts ), out sbyte v ) ? v : (sbyte)0;
    [Benchmark] public sbyte TryToSByte_Byte() => SafeConvert.TryToSByte( Sample( _byteValues ), out sbyte v ) ? v : (sbyte)0;
    [Benchmark] public sbyte TryToSByte_NullableByte() => SafeConvert.TryToSByte( Sample( _nullableBytes ), out sbyte v ) ? v : (sbyte)0;
    [Benchmark] public sbyte TryToSByte_SByte() => SafeConvert.TryToSByte( Sample( _sbyteValues ), out sbyte v ) ? v : (sbyte)0;
    [Benchmark] public sbyte TryToSByte_NullableSByte() => SafeConvert.TryToSByte( Sample( _nullableSBytes ), out sbyte v ) ? v : (sbyte)0;
    [Benchmark] public sbyte TryToSByte_UInt() => SafeConvert.TryToSByte( Sample( _uintValues ), out sbyte v ) ? v : (sbyte)0;
    [Benchmark] public sbyte TryToSByte_NullableUInt() => SafeConvert.TryToSByte( Sample( _nullableUInts ), out sbyte v ) ? v : (sbyte)0;
    [Benchmark] public sbyte TryToSByte_ULong() => SafeConvert.TryToSByte( Sample( _ulongValues ), out sbyte v ) ? v : (sbyte)0;
    [Benchmark] public sbyte TryToSByte_NullableULong() => SafeConvert.TryToSByte( Sample( _nullableULongs ), out sbyte v ) ? v : (sbyte)0;
    [Benchmark] public sbyte TryToSByte_Float() => SafeConvert.TryToSByte( Sample( _floatValues ), out sbyte v ) ? v : (sbyte)0;
    [Benchmark] public sbyte TryToSByte_NullableFloat() => SafeConvert.TryToSByte( Sample( _nullableFloats ), out sbyte v ) ? v : (sbyte)0;
    [Benchmark] public sbyte TryToSByte_Double() => SafeConvert.TryToSByte( Sample( _doubleValues ), out sbyte v ) ? v : (sbyte)0;
    [Benchmark] public sbyte TryToSByte_NullableDouble() => SafeConvert.TryToSByte( Sample( _nullableDoubles ), out sbyte v ) ? v : (sbyte)0;
    [Benchmark] public sbyte TryToSByte_Decimal() => SafeConvert.TryToSByte( Sample( _decimalValues ), out sbyte v ) ? v : (sbyte)0;
    [Benchmark] public sbyte TryToSByte_NullableDecimal() => SafeConvert.TryToSByte( Sample( _nullableDecimals ), out sbyte v ) ? v : (sbyte)0;
    [Benchmark] public sbyte TryToSByte_Char() => SafeConvert.TryToSByte( Sample( _charValues ), out sbyte v ) ? v : (sbyte)0;
    [Benchmark] public sbyte TryToSByte_NullableChar() => SafeConvert.TryToSByte( Sample( _nullableChars ), out sbyte v ) ? v : (sbyte)0;
    [Benchmark] public sbyte TryToSByte_Enum() => SafeConvert.TryToSByte( Sample( _enumValues ), out sbyte v ) ? v : (sbyte)0;
    [Benchmark] public sbyte TryToSByte_NullableEnum() => SafeConvert.TryToSByte( Sample( _nullableEnumValues ), out sbyte v ) ? v : (sbyte)0;
    [Benchmark] public sbyte TryToSByte_Bytes() => SafeConvert.TryToSByte( Sample( _byteArrays ), out sbyte v ) ? v : (sbyte)0;
    [Benchmark] public sbyte TryToSByte_DateTime() => SafeConvert.TryToSByte( Sample( _dateTimes ), out sbyte v ) ? v : (sbyte)0;

    #endregion

    #region 越界

    [Benchmark] public sbyte TryToSByte_Int_Overflow() => SafeConvert.TryToSByte( Sample( _intOverflows ), out sbyte v ) ? v : (sbyte)0;
    [Benchmark] public sbyte TryToSByte_Long_Overflow() => SafeConvert.TryToSByte( Sample( _longOverflows ), out sbyte v ) ? v : (sbyte)0;
    [Benchmark] public sbyte TryToSByte_UInt_Overflow() => SafeConvert.TryToSByte( Sample( _uintOverflows ), out sbyte v ) ? v : (sbyte)0;
    [Benchmark] public sbyte TryToSByte_ULong_Overflow() => SafeConvert.TryToSByte( Sample( _ulongOverflows ), out sbyte v ) ? v : (sbyte)0;
    [Benchmark] public sbyte TryToSByte_Float_Overflow() => SafeConvert.TryToSByte( Sample( _floatOverflows ), out sbyte v ) ? v : (sbyte)0;
    [Benchmark] public sbyte TryToSByte_Double_Overflow() => SafeConvert.TryToSByte( Sample( _doubleOverflows ), out sbyte v ) ? v : (sbyte)0;
    [Benchmark] public sbyte TryToSByte_Decimal_Overflow() => SafeConvert.TryToSByte( Sample( _decimalOverflows ), out sbyte v ) ? v : (sbyte)0;
    [Benchmark] public sbyte TryToSByte_Byte_Overflow() => SafeConvert.TryToSByte( Sample( _byteOverflows ), out sbyte v ) ? v : (sbyte)0;
    [Benchmark] public sbyte TryToSByte_UShort_Overflow() => SafeConvert.TryToSByte( Sample( _ushortOverflows ), out sbyte v ) ? v : (sbyte)0;
    [Benchmark] public sbyte TryToSByte_Short_Negative() => SafeConvert.TryToSByte( Sample( _shortNegatives ), out sbyte v ) ? v : (sbyte)0;
    [Benchmark] public sbyte TryToSByte_Int_Negative() => SafeConvert.TryToSByte( Sample( _intNegatives ), out sbyte v ) ? v : (sbyte)0;
    [Benchmark] public sbyte TryToSByte_Float_Negative() => SafeConvert.TryToSByte( Sample( _floatNegatives ), out sbyte v ) ? v : (sbyte)0;
    [Benchmark] public sbyte TryToSByte_Char_Overflow() => SafeConvert.TryToSByte( Sample( _charOverflows ), out sbyte v ) ? v : (sbyte)0;

    #endregion
}
