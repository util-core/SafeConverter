using System;
using System.Globalization;
using BenchmarkDotNet.Attributes;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// TryToInt32 各输入类型快速基准:字符串、装箱分派、全部值类型与越界失败路径。
/// 输入按调用轮换 16 个样本,避免常量折叠与循环外提;每个方法对应一个泛型实例化。
/// </summary>
[MemoryDiagnoser]
[ShortRunJob]
public class TryToInt32QuickBenchmarks {
    private const NumberStyles IntegerStyle = NumberStyles.Integer | NumberStyles.AllowThousands;
    private static readonly CultureInfo InvariantCulture = CultureInfo.InvariantCulture;

    private readonly string[] _texts;
    private readonly string[] _invalidTexts;
    private readonly object[] _boxedInts;
    private readonly object[] _boxedTexts;
    private readonly object[] _boxedLongs;
    private readonly object[] _boxedEnums;
    private readonly object[] _boxedBytes;
    private readonly object[] _boxedBools;
    private readonly object[] _boxedChars;
    private readonly object[] _boxedSBytes;
    private readonly object[] _boxedShorts;
    private readonly object[] _boxedUShorts;
    private readonly object[] _boxedUInts;
    private readonly object[] _boxedULongs;
    private readonly object[] _boxedFloats;
    private readonly object[] _boxedDoubles;
    private readonly object[] _boxedDecimals;
    private readonly object[] _boxedByteArrays;
    private readonly object[] _unsupported;
    private readonly object[] _boxedNulls;

    private readonly int[] _intValues;
    private readonly int?[] _nullableInts;
    private readonly int? _nullableIntNone = null;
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
    private readonly bool[] _boolValues;
    private readonly bool?[] _nullableBools;
    private readonly char[] _charValues;
    private readonly char?[] _nullableChars;
    private readonly ProbeColor[] _enumValues;
    private readonly ProbeColor?[] _nullableEnumValues;
    private readonly byte[][] _byteArrays;

    private readonly long[] _longOverflows;
    private readonly uint[] _uintOverflows;
    private readonly ulong[] _ulongOverflows;
    private readonly float[] _floatOverflows;
    private readonly double[] _doubleOverflows;
    private readonly decimal[] _decimalOverflows;

    private int _cursor;

    public TryToInt32QuickBenchmarks() {
        _texts = CreateStrings();
        _invalidTexts = CreateInvalidTexts();
        _boxedInts = CreateBoxed<int>( 123456789 );
        _boxedTexts = CreateBoxed<string>( "123456789" );
        _boxedLongs = CreateBoxed<long>( 123456789L );
        _boxedEnums = CreateBoxed<ProbeColor>( ProbeColor.Green );
        _boxedBytes = CreateBoxed<byte>( 122 );
        _boxedBools = CreateBoxed<bool>( true );
        _boxedChars = CreateBoxed<char>( 'A' );
        _boxedSBytes = CreateBoxed<sbyte>( 122 );
        _boxedShorts = CreateBoxed<short>( 12345 );
        _boxedUShorts = CreateBoxed<ushort>( 12345 );
        _boxedUInts = CreateBoxed<uint>( 123456789U );
        _boxedULongs = CreateBoxed<ulong>( 123456789UL );
        _boxedFloats = CreateBoxed<float>( 1234567.9f );
        _boxedDoubles = CreateBoxed<double>( 123456789.9d );
        _boxedDecimals = CreateBoxed<decimal>( 123456789.9m );
        _boxedByteArrays = CreateBoxed<byte[]>( new byte[] { 0x15, 0xCD, 0x5B, 0x07 } );
        _unsupported = CreateUnsupported();
        _boxedNulls = new object[16];

        _intValues = Create<int>( 123456789 );
        _nullableInts = CreateNullable<int>( 123456789 );
        _longValues = Create<long>( 123456789L );
        _nullableLongs = CreateNullable<long>( 123456789L );
        _shortValues = Create<short>( 12345 );
        _nullableShorts = CreateNullable<short>( 12345 );
        _ushortValues = Create<ushort>( 12345 );
        _nullableUShorts = CreateNullable<ushort>( 12345 );
        _byteValues = Create<byte>( 122 );
        _nullableBytes = CreateNullable<byte>( 122 );
        _sbyteValues = Create<sbyte>( 100 );
        _nullableSBytes = CreateNullable<sbyte>( 100 );
        _uintValues = Create<uint>( 123456789U );
        _nullableUInts = CreateNullable<uint>( 123456789U );
        _ulongValues = Create<ulong>( 123456789UL );
        _nullableULongs = CreateNullable<ulong>( 123456789UL );
        _floatValues = Create<float>( 1234567.9f );
        _nullableFloats = CreateNullable<float>( 1234567.9f );
        _doubleValues = Create<double>( 123456789.9d );
        _nullableDoubles = CreateNullable<double>( 123456789.9d );
        _decimalValues = Create<decimal>( 123456789.9m );
        _nullableDecimals = CreateNullable<decimal>( 123456789.9m );
        _boolValues = new[] { true, false, true, false, true, false, true, false, true, false, true, false, true, false, true, false };
        _nullableBools = new bool?[] { true, false, true, false, true, false, true, false, true, false, true, false, true, false, true, false };
        _charValues = Create<char>( 'A' );
        _nullableChars = CreateNullable<char>( 'A' );
        _enumValues = CreateEnums();
        _nullableEnumValues = CreateNullableEnums();
        _byteArrays = CreateByteArrays();

        _longOverflows = Create<long>( 2147483648L );
        _uintOverflows = Create<uint>( uint.MaxValue - 15 );
        _ulongOverflows = Create<ulong>( ulong.MaxValue - 15 );
        _floatOverflows = Create<float>( 2147483648f );
        _doubleOverflows = Create<double>( 2147483648d );
        _decimalOverflows = Create<decimal>( 2147483648m );
    }

    [GlobalSetup]
    public void Validate() {
        Ensure( SafeConvert.TryToInt32( _texts[0], out int value ), value, 123456789, "string" );
        Ensure( SafeConvert.TryToInt32( _boxedInts[0], out value ), value, 123456789, "object(int)" );
        Ensure( SafeConvert.TryToInt32( _boxedTexts[0], out value ), value, 123456789, "object(string)" );
        Ensure( SafeConvert.TryToInt32( _boxedLongs[0], out value ), value, 123456789, "object(long)" );
        Ensure( SafeConvert.TryToInt32( _boxedEnums[0], out value ), value, 2, "object(enum)" );
        Ensure( SafeConvert.TryToInt32( _boxedBytes[0], out value ), value, 122, "object(byte)" );
        Ensure( SafeConvert.TryToInt32( _boxedBools[0], out value ), value, 1, "object(bool)" );
        Ensure( SafeConvert.TryToInt32( _boxedChars[0], out value ), value, 65, "object(char)" );
        Ensure( SafeConvert.TryToInt32( _boxedSBytes[0], out value ), value, 122, "object(sbyte)" );
        Ensure( SafeConvert.TryToInt32( _boxedShorts[0], out value ), value, 12345, "object(short)" );
        Ensure( SafeConvert.TryToInt32( _boxedUShorts[0], out value ), value, 12345, "object(ushort)" );
        Ensure( SafeConvert.TryToInt32( _boxedUInts[0], out value ), value, 123456789, "object(uint)" );
        Ensure( SafeConvert.TryToInt32( _boxedULongs[0], out value ), value, 123456789, "object(ulong)" );
        Ensure( SafeConvert.TryToInt32( _boxedFloats[0], out value ), value, 1234567, "object(float)" );
        Ensure( SafeConvert.TryToInt32( _boxedDoubles[0], out value ), value, 123456789, "object(double)" );
        Ensure( SafeConvert.TryToInt32( _boxedDecimals[0], out value ), value, 123456789, "object(decimal)" );
        Ensure( SafeConvert.TryToInt32( _boxedByteArrays[0], out value ), value, 123456789, "object(byte[])" );
        Ensure( SafeConvert.TryToInt32( _intValues[0], out value ), value, 123456789, "int" );
        Ensure( SafeConvert.TryToInt32( _nullableInts[0], out value ), value, 123456789, "int?" );
        Ensure( SafeConvert.TryToInt32( _longValues[0], out value ), value, 123456789, "long" );
        Ensure( SafeConvert.TryToInt32( _shortValues[0], out value ), value, 12345, "short" );
        Ensure( SafeConvert.TryToInt32( _ushortValues[0], out value ), value, 12345, "ushort" );
        Ensure( SafeConvert.TryToInt32( _byteValues[0], out value ), value, 122, "byte" );
        Ensure( SafeConvert.TryToInt32( _sbyteValues[0], out value ), value, 100, "sbyte" );
        Ensure( SafeConvert.TryToInt32( _uintValues[0], out value ), value, 123456789, "uint" );
        Ensure( SafeConvert.TryToInt32( _ulongValues[0], out value ), value, 123456789, "ulong" );
        Ensure( SafeConvert.TryToInt32( _floatValues[0], out value ), value, 1234567, "float" );
        Ensure( SafeConvert.TryToInt32( _doubleValues[0], out value ), value, 123456789, "double" );
        Ensure( SafeConvert.TryToInt32( _decimalValues[0], out value ), value, 123456789, "decimal" );
        Ensure( SafeConvert.TryToInt32( _boolValues[0], out value ), value, 1, "bool" );
        Ensure( SafeConvert.TryToInt32( _charValues[0], out value ), value, 65, "char" );
        Ensure( SafeConvert.TryToInt32( _enumValues[0], out value ), value, 1, "enum" );
        Ensure( SafeConvert.TryToInt32( _nullableEnumValues[0], out value ), value, 1, "enum?" );
        Ensure( SafeConvert.TryToInt32( _byteArrays[0], out value ), value, 123456789, "byte[]" );
        EnsureFailure( SafeConvert.TryToInt32( _invalidTexts[0], out _ ), "string invalid" );
        EnsureFailure( SafeConvert.TryToInt32( _boxedNulls[0], out _ ), "object null" );
        EnsureFailure( SafeConvert.TryToInt32( _nullableIntNone, out _ ), "int? none" );
        EnsureFailure( SafeConvert.TryToInt32( _longOverflows[0], out _ ), "long overflow" );
        EnsureFailure( SafeConvert.TryToInt32( _uintOverflows[0], out _ ), "uint overflow" );
        EnsureFailure( SafeConvert.TryToInt32( _ulongOverflows[0], out _ ), "ulong overflow" );
        EnsureFailure( SafeConvert.TryToInt32( _floatOverflows[0], out _ ), "float overflow" );
        EnsureFailure( SafeConvert.TryToInt32( _doubleOverflows[0], out _ ), "double overflow" );
        EnsureFailure( SafeConvert.TryToInt32( _decimalOverflows[0], out _ ), "decimal overflow" );
    }

    private T Sample<T>( T[] values ) {
        return values[_cursor++ & 15];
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

    /// <summary>
    /// 依据类型生成递增样本;刻意不引入随机数,保证跨次运行可比
    /// </summary>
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
            values[i] = i == 0 ? "123456789" : ( 123456789 + i ).ToString( InvariantCulture );
        return values;
    }

    private static string[] CreateInvalidTexts() {
        var values = new string[16];
        for ( int i = 0; i < values.Length; i++ )
            values[i] = i == 0 ? "abc" : "abc" + (char)( 'a' + i );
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
        for ( int i = 0; i < values.Length; i++ ) {
            int number = 123456789 + i;
            values[i] = new[] { (byte)number, (byte)( number >> 8 ), (byte)( number >> 16 ), (byte)( number >> 24 ) };
        }
        return values;
    }

    private static void Ensure( bool success, int value, int expected, string caseName ) {
        if ( success == false || value != expected )
            throw new InvalidOperationException( $"{caseName}: 期望 {expected},实际 {value}({success})" );
    }

    private static void EnsureFailure( bool success, string caseName ) {
        if ( success )
            throw new InvalidOperationException( $"{caseName}: 期望失败,实际成功" );
    }

    #region 字符串

    [Benchmark( Baseline = true )]
    public int Bcl_IntTryParse() {
        return int.TryParse( Sample( _texts ), IntegerStyle, InvariantCulture, out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryToInt32_String() {
        return SafeConvert.TryToInt32( Sample( _texts ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryToInt32_String_Invalid() {
        return SafeConvert.TryToInt32( Sample( _invalidTexts ), out int value ) ? value : 0;
    }

    #endregion

    #region 装箱对象

    [Benchmark]
    public int Direct_Int() {
        return Sample( _intValues );
    }

    [Benchmark]
    public int Direct_UnboxInt() {
        return (int)Sample( _boxedInts );
    }

    [Benchmark]
    public int TryToInt32_Object_Int() {
        return SafeConvert.TryToInt32( Sample( _boxedInts ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryToInt32_Object_String() {
        return SafeConvert.TryToInt32( Sample( _boxedTexts ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryToInt32_Object_Long() {
        return SafeConvert.TryToInt32( Sample( _boxedLongs ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryToInt32_Object_Enum() {
        return SafeConvert.TryToInt32( Sample( _boxedEnums ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryToInt32_Object_Byte() {
        return SafeConvert.TryToInt32( Sample( _boxedBytes ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryToInt32_Object_Bool() {
        return SafeConvert.TryToInt32( Sample( _boxedBools ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryToInt32_Object_Char() {
        return SafeConvert.TryToInt32( Sample( _boxedChars ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryToInt32_Object_SByte() {
        return SafeConvert.TryToInt32( Sample( _boxedSBytes ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryToInt32_Object_Short() {
        return SafeConvert.TryToInt32( Sample( _boxedShorts ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryToInt32_Object_UShort() {
        return SafeConvert.TryToInt32( Sample( _boxedUShorts ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryToInt32_Object_UInt() {
        return SafeConvert.TryToInt32( Sample( _boxedUInts ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryToInt32_Object_ULong() {
        return SafeConvert.TryToInt32( Sample( _boxedULongs ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryToInt32_Object_Float() {
        return SafeConvert.TryToInt32( Sample( _boxedFloats ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryToInt32_Object_Double() {
        return SafeConvert.TryToInt32( Sample( _boxedDoubles ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryToInt32_Object_Decimal() {
        return SafeConvert.TryToInt32( Sample( _boxedDecimals ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryToInt32_Object_Bytes() {
        return SafeConvert.TryToInt32( Sample( _boxedByteArrays ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryToInt32_Object_Unsupported() {
        return SafeConvert.TryToInt32( Sample( _unsupported ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryToInt32_Object_Null() {
        return SafeConvert.TryToInt32( Sample( _boxedNulls ), out int value ) ? value : 0;
    }

    #endregion

    #region 值类型

    [Benchmark]
    public int TryToInt32_Int() {
        return SafeConvert.TryToInt32( Sample( _intValues ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryToInt32_NullableInt() {
        return SafeConvert.TryToInt32( Sample( _nullableInts ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryToInt32_NullableInt_None() {
        return SafeConvert.TryToInt32( _nullableIntNone, out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryToInt32_Long() {
        return SafeConvert.TryToInt32( Sample( _longValues ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryToInt32_NullableLong() {
        return SafeConvert.TryToInt32( Sample( _nullableLongs ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryToInt32_Short() {
        return SafeConvert.TryToInt32( Sample( _shortValues ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryToInt32_NullableShort() {
        return SafeConvert.TryToInt32( Sample( _nullableShorts ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryToInt32_UShort() {
        return SafeConvert.TryToInt32( Sample( _ushortValues ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryToInt32_NullableUShort() {
        return SafeConvert.TryToInt32( Sample( _nullableUShorts ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryToInt32_Byte() {
        return SafeConvert.TryToInt32( Sample( _byteValues ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryToInt32_NullableByte() {
        return SafeConvert.TryToInt32( Sample( _nullableBytes ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryToInt32_SByte() {
        return SafeConvert.TryToInt32( Sample( _sbyteValues ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryToInt32_NullableSByte() {
        return SafeConvert.TryToInt32( Sample( _nullableSBytes ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryToInt32_UInt() {
        return SafeConvert.TryToInt32( Sample( _uintValues ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryToInt32_NullableUInt() {
        return SafeConvert.TryToInt32( Sample( _nullableUInts ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryToInt32_ULong() {
        return SafeConvert.TryToInt32( Sample( _ulongValues ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryToInt32_NullableULong() {
        return SafeConvert.TryToInt32( Sample( _nullableULongs ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryToInt32_Float() {
        return SafeConvert.TryToInt32( Sample( _floatValues ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryToInt32_NullableFloat() {
        return SafeConvert.TryToInt32( Sample( _nullableFloats ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryToInt32_Double() {
        return SafeConvert.TryToInt32( Sample( _doubleValues ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryToInt32_NullableDouble() {
        return SafeConvert.TryToInt32( Sample( _nullableDoubles ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryToInt32_Decimal() {
        return SafeConvert.TryToInt32( Sample( _decimalValues ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryToInt32_NullableDecimal() {
        return SafeConvert.TryToInt32( Sample( _nullableDecimals ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryToInt32_Bool() {
        return SafeConvert.TryToInt32( Sample( _boolValues ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryToInt32_NullableBool() {
        return SafeConvert.TryToInt32( Sample( _nullableBools ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryToInt32_Char() {
        return SafeConvert.TryToInt32( Sample( _charValues ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryToInt32_NullableChar() {
        return SafeConvert.TryToInt32( Sample( _nullableChars ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryToInt32_Enum() {
        return SafeConvert.TryToInt32( Sample( _enumValues ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryToInt32_NullableEnum() {
        return SafeConvert.TryToInt32( Sample( _nullableEnumValues ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryToInt32_Bytes() {
        return SafeConvert.TryToInt32( Sample( _byteArrays ), out int value ) ? value : 0;
    }

    #endregion

    #region decimal 截断对照

    [Benchmark]
    public int Decimal_Legacy_NullableTruncate() {
        decimal value = Sample( _decimalValues );
        decimal trunc = decimal.Truncate( value );
        int? converted = trunc >= int.MinValue && trunc <= int.MaxValue ? (int)trunc : null;
        return converted.GetValueOrDefault();
    }

    [Benchmark]
    public int Decimal_Truncate_Bool() {
        decimal value = Sample( _decimalValues );
        decimal trunc = decimal.Truncate( value );
        if ( trunc >= int.MinValue && trunc <= int.MaxValue )
            return (int)trunc;
        return 0;
    }

    [Benchmark]
    public int Decimal_Range_Bool() {
        decimal value = Sample( _decimalValues );
        if ( value > int.MinValue - 1m && value < int.MaxValue + 1m )
            return (int)value;
        return 0;
    }

    [Benchmark]
    public int Float_Legacy_Truncate() {
        float value = Sample( _floatValues );
        float trunc = MathF.Truncate( value );
        if ( trunc >= -2147483648f && trunc < 2147483648f )
            return (int)trunc;
        return 0;
    }

    [Benchmark]
    public int Float_Range() {
        float value = Sample( _floatValues );
        if ( value >= -2147483648f && value < 2147483648f )
            return (int)value;
        return 0;
    }

    [Benchmark]
    public int Double_Legacy_Truncate() {
        double value = Sample( _doubleValues );
        double trunc = Math.Truncate( value );
        if ( trunc >= int.MinValue && trunc <= int.MaxValue )
            return (int)trunc;
        return 0;
    }

    [Benchmark]
    public int Double_Range() {
        double value = Sample( _doubleValues );
        if ( value > int.MinValue - 1d && value < int.MaxValue + 1d )
            return (int)value;
        return 0;
    }

    #endregion

    #region 越界

    [Benchmark]
    public int TryToInt32_Long_Overflow() {
        return SafeConvert.TryToInt32( Sample( _longOverflows ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryToInt32_UInt_Overflow() {
        return SafeConvert.TryToInt32( Sample( _uintOverflows ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryToInt32_ULong_Overflow() {
        return SafeConvert.TryToInt32( Sample( _ulongOverflows ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryToInt32_Float_Overflow() {
        return SafeConvert.TryToInt32( Sample( _floatOverflows ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryToInt32_Double_Overflow() {
        return SafeConvert.TryToInt32( Sample( _doubleOverflows ), out int value ) ? value : 0;
    }

    [Benchmark]
    public int TryToInt32_Decimal_Overflow() {
        return SafeConvert.TryToInt32( Sample( _decimalOverflows ), out int value ) ? value : 0;
    }

    #endregion
}
