using System;
using System.Text;
namespace SafeConverter.Tests;

/// <summary>
/// 矩阵用长整型底层枚举
/// </summary>
public enum MatrixLongEnum : ulong {
    /// <summary>
    /// 超大值
    /// </summary>
    Huge = ulong.MaxValue,
}

/// <summary>
/// 数值目标泛型分派与 object 入口矩阵测试
/// </summary>
public class SafeConvertNumericMatrixTest {

    #region 辅助类型

    /// <summary>
    /// 矩阵用枚举
    /// </summary>
    public enum MatrixColor {
        /// <summary>
        /// 绿色
        /// </summary>
        Green = 2,
    }

    /// <summary>
    /// 不受支持的引用类型探针
    /// </summary>
    private sealed class UnsupportedReference {
    }

    /// <summary>
    /// 格式化抛异常探针
    /// </summary>
    private sealed class FormattableThrowingProbe : IFormattable {
        public string ToString( string format, IFormatProvider formatProvider ) => throw new InvalidOperationException();
        public override string ToString() => throw new InvalidOperationException();
    }

    /// <summary>
    /// 转字符串抛异常探针
    /// </summary>
    private sealed class ThrowingProbe {
        public override string ToString() => throw new InvalidOperationException();
    }

    #endregion

    #region 泛型分派 - 整数目标

    /// <summary>
    /// 测试整数目标泛型分派 - 各源类型分支
    /// </summary>
    [Fact]
    public void TestTryTo_GenericDispatch_IntegerTargets() {
        // 短整型目标: int/int?/char/枚举/引用/Rest 源
        Assert.True( SafeConvert.TryToSByte( (int)42, out sbyte sbyteValue ) );
        Assert.Equal( (sbyte)42, sbyteValue );
        Assert.True( SafeConvert.TryToSByte( (int?)42, out sbyteValue ) );
        Assert.Equal( (sbyte)42, sbyteValue );
        Assert.False( SafeConvert.TryToSByte( (int?)null, out sbyteValue ) );
        Assert.Equal( (sbyte)0, sbyteValue );
        Assert.True( SafeConvert.TryToSByte( 'x', out sbyteValue ) );
        Assert.Equal( (sbyte)120, sbyteValue );
        Assert.False( SafeConvert.TryToSByte( (char)223, out sbyteValue ) );
        Assert.True( SafeConvert.TryToSByte( MatrixColor.Green, out sbyteValue ) );
        Assert.Equal( (sbyte)2, sbyteValue );
        Assert.False( SafeConvert.TryToSByte( new UnsupportedReference(), out sbyteValue ) );
        Assert.False( SafeConvert.TryToSByte( DateTime.MinValue, out sbyteValue ) );
        Assert.False( SafeConvert.TryToSByte( (int)300, out sbyteValue ) );
        Assert.False( SafeConvert.TryToSByte( (int)-300, out sbyteValue ) );

        Assert.True( SafeConvert.TryToByte( (int)42, out byte byteValue ) );
        Assert.Equal( (byte)42, byteValue );
        Assert.True( SafeConvert.TryToByte( (int?)42, out byteValue ) );
        Assert.Equal( (byte)42, byteValue );
        Assert.False( SafeConvert.TryToByte( (int?)null, out byteValue ) );
        Assert.True( SafeConvert.TryToByte( 'x', out byteValue ) );
        Assert.Equal( (byte)120, byteValue );
        Assert.False( SafeConvert.TryToByte( (char)300, out byteValue ) );
        Assert.True( SafeConvert.TryToByte( MatrixColor.Green, out byteValue ) );
        Assert.Equal( (byte)2, byteValue );
        Assert.False( SafeConvert.TryToByte( new UnsupportedReference(), out byteValue ) );
        Assert.False( SafeConvert.TryToByte( DateTime.MinValue, out byteValue ) );
        Assert.False( SafeConvert.TryToByte( (int)-1, out byteValue ) );

        Assert.True( SafeConvert.TryToInt16( (int)42, out short shortValue ) );
        Assert.Equal( (short)42, shortValue );
        Assert.True( SafeConvert.TryToInt16( (int?)42, out shortValue ) );
        Assert.Equal( (short)42, shortValue );
        Assert.False( SafeConvert.TryToInt16( (int?)null, out shortValue ) );
        Assert.True( SafeConvert.TryToInt16( 'x', out shortValue ) );
        Assert.Equal( (short)120, shortValue );
        Assert.False( SafeConvert.TryToInt16( (char)65535, out shortValue ) );
        Assert.True( SafeConvert.TryToInt16( MatrixColor.Green, out shortValue ) );
        Assert.Equal( (short)2, shortValue );
        Assert.False( SafeConvert.TryToInt16( new UnsupportedReference(), out shortValue ) );
        Assert.False( SafeConvert.TryToInt16( DateTime.MinValue, out shortValue ) );
        Assert.False( SafeConvert.TryToInt16( (int)40000, out shortValue ) );

        Assert.True( SafeConvert.TryToUInt16( (int)42, out ushort ushortValue ) );
        Assert.Equal( (ushort)42, ushortValue );
        Assert.True( SafeConvert.TryToUInt16( (int?)42, out ushortValue ) );
        Assert.Equal( (ushort)42, ushortValue );
        Assert.False( SafeConvert.TryToUInt16( (int?)null, out ushortValue ) );
        Assert.True( SafeConvert.TryToUInt16( 'x', out ushortValue ) );
        Assert.Equal( (ushort)120, ushortValue );
        Assert.True( SafeConvert.TryToUInt16( MatrixColor.Green, out ushortValue ) );
        Assert.Equal( (ushort)2, ushortValue );
        Assert.False( SafeConvert.TryToUInt16( new UnsupportedReference(), out ushortValue ) );
        Assert.False( SafeConvert.TryToUInt16( DateTime.MinValue, out ushortValue ) );
        Assert.False( SafeConvert.TryToUInt16( (int)-1, out ushortValue ) );
        Assert.False( SafeConvert.TryToUInt16( (object)70000m, out ushortValue ) );

        // 长整型目标: int/int?/long?/char/枚举/引用/Rest 源
        Assert.True( SafeConvert.TryToInt64( (int)42, out long longValue ) );
        Assert.Equal( 42L, longValue );
        Assert.True( SafeConvert.TryToInt64( (int?)42, out longValue ) );
        Assert.Equal( 42L, longValue );
        Assert.False( SafeConvert.TryToInt64( (int?)null, out longValue ) );
        Assert.True( SafeConvert.TryToInt64( (long?)42, out longValue ) );
        Assert.Equal( 42L, longValue );
        Assert.False( SafeConvert.TryToInt64( (long?)null, out longValue ) );
        Assert.True( SafeConvert.TryToInt64( 'x', out longValue ) );
        Assert.Equal( 120L, longValue );
        Assert.True( SafeConvert.TryToInt64( MatrixColor.Green, out longValue ) );
        Assert.Equal( 2L, longValue );
        Assert.False( SafeConvert.TryToInt64( new UnsupportedReference(), out longValue ) );
        Assert.False( SafeConvert.TryToInt64( DateTime.MinValue, out longValue ) );

        Assert.True( SafeConvert.TryToUInt64( 'x', out ulong ulongValue ) );
        Assert.Equal( 120UL, ulongValue );
        Assert.True( SafeConvert.TryToUInt64( MatrixColor.Green, out ulongValue ) );
        Assert.Equal( 2UL, ulongValue );
        Assert.False( SafeConvert.TryToUInt64( new UnsupportedReference(), out ulongValue ) );
        Assert.False( SafeConvert.TryToUInt64( DateTime.MinValue, out ulongValue ) );
    }

    /// <summary>
    /// 测试整数目标 object 入口 - 装箱分派分支
    /// </summary>
    [Fact]
    public void TestTryTo_ObjectEntry_IntegerTargets() {
        Assert.True( SafeConvert.TryToSByte( (object)(sbyte)42, out sbyte sbyteValue ) );
        Assert.Equal( (sbyte)42, sbyteValue );
        Assert.True( SafeConvert.TryToSByte( (object)"42", out sbyteValue ) );
        Assert.Equal( (sbyte)42, sbyteValue );
        Assert.True( SafeConvert.TryToSByte( (object)42, out sbyteValue ) );
        Assert.Equal( (sbyte)42, sbyteValue );
        Assert.True( SafeConvert.TryToSByte( (object)MatrixColor.Green, out sbyteValue ) );
        Assert.Equal( (sbyte)2, sbyteValue );
        Assert.False( SafeConvert.TryToSByte( (object)300, out sbyteValue ) );

        Assert.True( SafeConvert.TryToInt16( (object)(short)42, out short shortValue ) );
        Assert.Equal( (short)42, shortValue );
        Assert.True( SafeConvert.TryToInt16( (object)42, out shortValue ) );
        Assert.Equal( (short)42, shortValue );
        Assert.True( SafeConvert.TryToInt16( (object)MatrixColor.Green, out shortValue ) );
        Assert.Equal( (short)2, shortValue );
        Assert.False( SafeConvert.TryToInt16( (object)40000, out shortValue ) );

        Assert.True( SafeConvert.TryToUInt16( (object)(ushort)42, out ushort ushortValue ) );
        Assert.Equal( (ushort)42, ushortValue );
        Assert.True( SafeConvert.TryToUInt16( (object)42, out ushortValue ) );
        Assert.Equal( (ushort)42, ushortValue );
        Assert.True( SafeConvert.TryToUInt16( (object)MatrixColor.Green, out ushortValue ) );
        Assert.Equal( (ushort)2, ushortValue );
        Assert.False( SafeConvert.TryToUInt16( (object)-1, out ushortValue ) );

        Assert.True( SafeConvert.TryToUInt32( (object)42u, out uint uintValue ) );
        Assert.Equal( 42u, uintValue );
        Assert.True( SafeConvert.TryToUInt32( (object)42, out uintValue ) );
        Assert.Equal( 42u, uintValue );
        Assert.True( SafeConvert.TryToUInt32( (object)MatrixColor.Green, out uintValue ) );
        Assert.Equal( 2u, uintValue );
        Assert.False( SafeConvert.TryToUInt32( (object)-1L, out uintValue ) );
        Assert.False( SafeConvert.TryToUInt32( (object)-1f, out uintValue ) );

        Assert.True( SafeConvert.TryToInt64( (object)42L, out long longValue ) );
        Assert.Equal( 42L, longValue );
        Assert.True( SafeConvert.TryToInt64( (object)42, out longValue ) );
        Assert.Equal( 42L, longValue );
        Assert.True( SafeConvert.TryToInt64( (object)MatrixColor.Green, out longValue ) );
        Assert.Equal( 2L, longValue );
        Assert.False( SafeConvert.TryToInt64( (object)99999999999999999999m, out longValue ) );

        Assert.True( SafeConvert.TryToUInt64( (object)42UL, out ulong ulongValue ) );
        Assert.Equal( 42UL, ulongValue );
        Assert.True( SafeConvert.TryToUInt64( (object)42, out ulongValue ) );
        Assert.Equal( 42UL, ulongValue );
        Assert.True( SafeConvert.TryToUInt64( (object)MatrixColor.Green, out ulongValue ) );
        Assert.Equal( 2UL, ulongValue );
        Assert.False( SafeConvert.TryToUInt64( (object)-1L, out ulongValue ) );

        // int 慢路径: byte[]、引用回退、char?、不支持值类型
        Assert.True( SafeConvert.TryToInt32( BitConverter.GetBytes( 42 ), out int intValue ) );
        Assert.Equal( 42, intValue );
        Assert.False( SafeConvert.TryToInt32( new byte[] { 1, 2 }, out intValue ) );
        Assert.True( SafeConvert.TryToInt32( (char?)'x', out intValue ) );
        Assert.Equal( 120, intValue );
        Assert.True( SafeConvert.TryToInt32( (object)42L, out intValue ) );
        Assert.Equal( 42, intValue );
        Assert.False( SafeConvert.TryToInt32( (object)new UnsupportedReference(), out intValue ) );
        Assert.False( SafeConvert.TryToInt32( Guid.NewGuid(), out intValue ) );
        Assert.True( SafeConvert.TryTo<int>( (object)42L, out int umbrellaValue ) );
        Assert.Equal( 42, umbrellaValue );
    }

    #endregion

    #region 泛型分派 - 实数与字符目标

    /// <summary>
    /// 测试实数目标 object 入口与舍入管道
    /// </summary>
    [Fact]
    public void TestTryTo_RealTargets_ObjectAndRounding() {
        Assert.True( SafeConvert.TryToSingle( (object)42f, out float floatValue ) );
        Assert.Equal( 42f, floatValue );
        Assert.True( SafeConvert.TryToSingle( (object)42d, out floatValue ) );
        Assert.Equal( 42f, floatValue );
        Assert.True( SafeConvert.TryToSingle( (object)42, out floatValue ) );
        Assert.Equal( 42f, floatValue );
        Assert.True( SafeConvert.TryToSingle( (object)MatrixColor.Green, out floatValue ) );
        Assert.Equal( 2f, floatValue );

        Assert.True( SafeConvert.TryToDouble( (object)42d, out double doubleValue ) );
        Assert.Equal( 42d, doubleValue );
        Assert.True( SafeConvert.TryToDouble( (object)42, out doubleValue ) );
        Assert.Equal( 42d, doubleValue );
        Assert.True( SafeConvert.TryToDouble( (object)42f, out doubleValue ) );
        Assert.Equal( 42d, doubleValue );
        Assert.True( SafeConvert.TryToDouble( (object)MatrixColor.Green, out doubleValue ) );
        Assert.Equal( 2d, doubleValue );

        Assert.True( SafeConvert.TryToDecimal( (object)42m, out decimal decimalValue ) );
        Assert.Equal( 42m, decimalValue );
        Assert.True( SafeConvert.TryToDecimal( (object)42, out decimalValue ) );
        Assert.Equal( 42m, decimalValue );
        Assert.True( SafeConvert.TryToDecimal( (object)42f, out decimalValue ) );
        Assert.Equal( 42m, decimalValue );
        Assert.True( SafeConvert.TryToDecimal( (object)42d, out decimalValue ) );
        Assert.Equal( 42m, decimalValue );
        Assert.True( SafeConvert.TryToDecimal( (object)MatrixColor.Green, out decimalValue ) );
        Assert.Equal( 2m, decimalValue );

        // 舍入管道: char span / byte span
        Assert.True( SafeConvert.TryToSingle( "3.14159".AsSpan(), 2, out float roundedFloat ) );
        Assert.Equal( 3.14f, roundedFloat );
        Assert.False( SafeConvert.TryToSingle( "abc".AsSpan(), 2, out roundedFloat ) );
        // byte span 为二进制字节: float 小端/大端读回
        byte[] floatBytes = BitConverter.GetBytes( 3.14f );
        Assert.True( SafeConvert.TryToSingle( floatBytes, true, 2, out roundedFloat ) );
        Assert.Equal( 3.14f, roundedFloat );
        Array.Reverse( floatBytes );
        Assert.True( SafeConvert.TryToSingle( floatBytes, false, 2, out roundedFloat ) );
        Assert.Equal( 3.14f, roundedFloat );

        Assert.True( SafeConvert.TryToDouble( "3.14159".AsSpan(), 2, out double roundedDouble ) );
        Assert.Equal( 3.14d, roundedDouble );
        Assert.False( SafeConvert.TryToDouble( "abc".AsSpan(), 2, out roundedDouble ) );
        byte[] doubleBytes = BitConverter.GetBytes( 3.14d );
        Assert.True( SafeConvert.TryToDouble( doubleBytes, true, 2, out roundedDouble ) );
        Assert.Equal( 3.14d, roundedDouble );
        Array.Reverse( doubleBytes );
        Assert.True( SafeConvert.TryToDouble( doubleBytes, false, 2, out roundedDouble ) );
        Assert.Equal( 3.14d, roundedDouble );

        Assert.True( SafeConvert.TryToDecimal( "3.14159".AsSpan(), 2, out decimal roundedDecimal ) );
        Assert.Equal( 3.14m, roundedDecimal );
        // byte span 为二进制字节: decimal 小端/大端读回
        byte[] decimalBytes = new byte[16];
        int[] bits = decimal.GetBits( 3.14m );
        for ( int i = 0; i < 4; i++ )
            BitConverter.GetBytes( bits[i] ).CopyTo( decimalBytes, i * 4 );
        Assert.True( SafeConvert.TryToDecimal( decimalBytes, true, 2, out roundedDecimal ) );
        Assert.Equal( 3.14m, roundedDecimal );
        Array.Reverse( decimalBytes );
        Assert.True( SafeConvert.TryToDecimal( decimalBytes, false, 2, out roundedDecimal ) );
        Assert.Equal( 3.14m, roundedDecimal );
        // digits 超过 28 收敛到 28 位,本例小数位不足 28,结果原样返回
        Assert.True( SafeConvert.TryToDecimal( "3.14159".AsSpan(), 29, out roundedDecimal ) );
        Assert.Equal( 3.14159m, roundedDecimal );

        // 溢出与超范围
        Assert.False( SafeConvert.TryToSingle( (object)double.MaxValue, out floatValue ) );
        Assert.False( SafeConvert.TryToDecimal( (object)double.MaxValue, out decimalValue ) );
        Assert.False( SafeConvert.TryToDecimal( (object)float.MaxValue, out decimalValue ) );
        Assert.False( SafeConvert.TryToInt64( (object)float.MaxValue, out long longValue ) );
        Assert.False( SafeConvert.TryToInt64( (object)decimal.MaxValue, out longValue ) );
        Assert.False( SafeConvert.TryToUInt64( (object)decimal.MaxValue, out ulong ulongValue ) );

    }

    #endregion

    #region 泛型分派 - 日期时间与杂项目标

    /// <summary>
    /// 测试日期时间与杂项目标的泛型分派与 object 入口
    /// </summary>
    [Fact]
    public void TestTryTo_TemporalAndMiscTargets() {
        DateTime sample = new( 2024, 5, 6, 7, 8, 9 );

        // TimeSpan: int 源按 tick、byte[] 源按 8 字节 tick、不支持源
        Assert.True( SafeConvert.TryToTimeSpan( (int)42, out TimeSpan timeSpanValue ) );
        Assert.Equal( new TimeSpan( 42 ), timeSpanValue );
        Assert.True( SafeConvert.TryToTimeSpan( BitConverter.GetBytes( 600000000L ), out timeSpanValue ) );
        Assert.Equal( new TimeSpan( 600000000 ), timeSpanValue );
        Assert.False( SafeConvert.TryToTimeSpan( new UnsupportedReference(), out timeSpanValue ) );

        // DateTimeOffset: DateOnly 源
        Assert.True( SafeConvert.TryToDateTimeOffset( new DateOnly( 2024, 5, 6 ), out DateTimeOffset offsetValue ) );
        Assert.Equal( new DateTimeOffset( new DateTime( 2024, 5, 6 ) ), offsetValue );
        Assert.False( SafeConvert.TryToDateTimeOffset( new UnsupportedReference(), out offsetValue ) );

        // DateOnly: DateTime 与 DateTimeOffset 源
        Assert.True( SafeConvert.TryToDateOnly( sample, out DateOnly dateOnlyValue ) );
        Assert.Equal( new DateOnly( 2024, 5, 6 ), dateOnlyValue );
        Assert.True( SafeConvert.TryToDateOnly( new DateTimeOffset( sample ), out dateOnlyValue ) );
        Assert.Equal( new DateOnly( 2024, 5, 6 ), dateOnlyValue );
        Assert.False( SafeConvert.TryToDateOnly( new UnsupportedReference(), out dateOnlyValue ) );

        // DateTime object 入口: 装箱时间类型、数值 tick、枚举
        Assert.True( SafeConvert.TryTo<DateTime>( (object)sample, out DateTime dateTimeValue ) );
        Assert.Equal( sample, dateTimeValue );
        Assert.True( SafeConvert.TryTo<DateTime>( (object)sample.Ticks, out dateTimeValue ) );
        Assert.Equal( sample, dateTimeValue );
        Assert.True( SafeConvert.TryTo<DateTime>( (object)42, out dateTimeValue ) );
        Assert.Equal( 42, dateTimeValue.Ticks );
        Assert.True( SafeConvert.TryTo<DateTime>( (object)42u, out dateTimeValue ) );
        Assert.Equal( 42, dateTimeValue.Ticks );
        Assert.True( SafeConvert.TryTo<DateTime>( (object)MatrixColor.Green, out dateTimeValue ) );
        Assert.Equal( 2, dateTimeValue.Ticks );
        Assert.False( SafeConvert.TryTo<DateTime>( (object)4000000000000000000L, out dateTimeValue ) );
        Assert.True( SafeConvert.TryTo<DateTime>( (object)'x', out dateTimeValue ) );
        Assert.Equal( 120, dateTimeValue.Ticks );
        Assert.True( SafeConvert.TryTo<DateTime>( (object)120UL, out dateTimeValue ) );
        Assert.Equal( 120, dateTimeValue.Ticks );
        Assert.False( SafeConvert.TryTo<DateTime>( (object)ulong.MaxValue, out dateTimeValue ) );

        // Guid object 入口: 装箱 Guid、枚举、char
        Guid guid = new( "11223344-5566-7788-99aa-bbccddeeff00" );
        Assert.True( SafeConvert.TryTo<Guid>( (object)guid, out Guid guidValue ) );
        Assert.Equal( guid, guidValue );
        Assert.True( SafeConvert.TryTo<Guid>( (object)MatrixColor.Green, out guidValue ) );
        Assert.Equal( new Guid( 2u, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 ), guidValue );
        Assert.True( SafeConvert.TryTo<Guid>( (object)'x', out guidValue ) );
        Assert.Equal( new Guid( 120u, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 ), guidValue );
        byte[] guidBytes = guid.ToByteArray();
        Assert.True( SafeConvert.TryTo<Guid>( (object)guidBytes, out guidValue ) );
        Assert.Equal( guid, guidValue );

        // TimeOnly object 入口: 装箱时间类型、越界 TimeSpan、不支持
        TimeOnly noon = new( 12, 0 );
        Assert.True( SafeConvert.TryTo<TimeOnly>( (object)noon, out TimeOnly timeOnlyValue ) );
        Assert.Equal( noon, timeOnlyValue );
        Assert.True( SafeConvert.TryTo<TimeOnly>( (object)sample, out timeOnlyValue ) );
        Assert.Equal( new TimeOnly( 7, 8, 9 ), timeOnlyValue );
        Assert.True( SafeConvert.TryTo<TimeOnly>( (object)new DateTimeOffset( sample ), out timeOnlyValue ) );
        Assert.Equal( new TimeOnly( 7, 8, 9 ), timeOnlyValue );
        Assert.False( SafeConvert.TryTo<TimeOnly>( (object)TimeSpan.FromHours( 25 ), out timeOnlyValue ) );
        Assert.False( SafeConvert.TryTo<TimeOnly>( (object)42, out timeOnlyValue ) );

        // char: byte[] 源、object 装箱、不支持
        byte[] charBytes = BitConverter.GetBytes( 'A' );
        Assert.True( SafeConvert.TryToChar( charBytes, out char charValue ) );
        Assert.Equal( 'A', charValue );
        Assert.True( SafeConvert.TryToChar( (object)'A', out charValue ) );
        Assert.Equal( 'A', charValue );
        Assert.True( SafeConvert.TryToChar( (object)charBytes, out charValue ) );
        Assert.Equal( 'A', charValue );
        Assert.False( SafeConvert.TryToChar( (object)42, out charValue ) );
        Assert.False( SafeConvert.TryToChar( new UnsupportedReference(), out charValue ) );

        // 布尔与枚举 object 回退
        Assert.False( SafeConvert.TryToBool( "abc", out bool boolValue ) );
        Assert.False( SafeConvert.TryToBool( Guid.NewGuid(), out boolValue ) );
        Assert.False( SafeConvert.TryTo<MatrixColor>( (object)new UnsupportedReference(), out MatrixColor colorValue ) );
        Assert.True( SafeConvert.TryTo<MatrixColor>( (object)"Green", out colorValue ) );
        Assert.Equal( MatrixColor.Green, colorValue );
        Assert.False( SafeConvert.TryTo<MatrixColor>( (object)999, out colorValue ) );
    }

    /// <summary>
    /// 测试字符串目标格式化异常兜底
    /// </summary>
    [Fact]
    public void TestTryTo_StringTarget_FormatException() {
        Assert.True( SafeConvert.TryTo<string>( (object)new FormattableThrowingProbe(), out string text ) );
        Assert.Equal( string.Empty, text );
        Assert.True( SafeConvert.TryTo<string>( (object)new ThrowingProbe(), out text ) );
        Assert.Equal( string.Empty, text );

    }

    /// <summary>
    /// 测试泛型入口 double 目标的各源类型分支
    /// </summary>
    [Fact]
    public void TestTryToDouble_GenericSources() {
        Assert.True( SafeConvert.TryToDouble( (double?)42, out double value ) );
        Assert.Equal( 42d, value );
        Assert.True( SafeConvert.TryToDouble( (int)42, out value ) );
        Assert.Equal( 42d, value );
        Assert.True( SafeConvert.TryToDouble( (int?)42, out value ) );
        Assert.Equal( 42d, value );
        Assert.False( SafeConvert.TryToDouble( (int?)null, out value ) );
        Assert.Equal( 0d, value );
        Assert.True( SafeConvert.TryToDouble( 'x', out value ) );
        Assert.Equal( 120d, value );
        Assert.True( SafeConvert.TryToDouble( MatrixColor.Green, out value ) );
        Assert.Equal( 2d, value );
        Assert.False( SafeConvert.TryToDouble( new UnsupportedReference(), out value ) );
        Assert.False( SafeConvert.TryToDouble( DateTime.MinValue, out value ) );
    }

    /// <summary>
    /// 测试日期时间与杂项目标的 object 入口剩余分支
    /// </summary>
    [Fact]
    public void TestTryTo_ObjectEntry_ResidualTemporalBranches() {
        DateTime sample = new( 2024, 5, 6, 7, 8, 9 );

        Assert.True( SafeConvert.TryTo<char>( (object)'A', out char charValue ) );
        Assert.Equal( 'A', charValue );
        Assert.True( SafeConvert.TryTo<char>( (object)"A", out charValue ) );
        Assert.Equal( 'A', charValue );
        Assert.True( SafeConvert.TryTo<char>( (object)BitConverter.GetBytes( 'A' ), out charValue ) );
        Assert.Equal( 'A', charValue );

        Assert.True( SafeConvert.TryTo<DateTimeOffset>( (object)new DateTimeOffset( sample ), out DateTimeOffset offsetValue ) );
        Assert.Equal( new DateTimeOffset( sample ), offsetValue );
        Assert.True( SafeConvert.TryTo<DateTimeOffset>( (object)sample, out offsetValue ) );
        Assert.Equal( new DateTimeOffset( sample ), offsetValue );
        Assert.True( SafeConvert.TryTo<DateTimeOffset>( (object)new DateOnly( 2024, 5, 6 ), out offsetValue ) );
        Assert.Equal( new DateTimeOffset( new DateTime( 2024, 5, 6 ) ), offsetValue );
        Assert.False( SafeConvert.TryTo<DateTimeOffset>( (object)42, out offsetValue ) );

        Assert.True( SafeConvert.TryTo<TimeSpan>( (object)new TimeSpan( 42 ), out TimeSpan timeSpanValue ) );
        Assert.Equal( new TimeSpan( 42 ), timeSpanValue );
        Assert.True( SafeConvert.TryTo<TimeSpan>( (object)BitConverter.GetBytes( 600000000L ), out timeSpanValue ) );
        Assert.Equal( new TimeSpan( 600000000 ), timeSpanValue );
        Assert.True( SafeConvert.TryTo<TimeSpan>( (object)42, out timeSpanValue ) );
        Assert.Equal( new TimeSpan( 42 ), timeSpanValue );
        Assert.False( SafeConvert.TryTo<TimeSpan>( (object)new UnsupportedReference(), out timeSpanValue ) );

        Assert.True( SafeConvert.TryTo<DateOnly>( (object)new DateOnly( 2024, 5, 6 ), out DateOnly dateOnlyValue ) );
        Assert.Equal( new DateOnly( 2024, 5, 6 ), dateOnlyValue );
        Assert.True( SafeConvert.TryTo<DateOnly>( (object)new DateTimeOffset( sample ), out dateOnlyValue ) );
        Assert.Equal( new DateOnly( 2024, 5, 6 ), dateOnlyValue );
        Assert.False( SafeConvert.TryTo<DateOnly>( (object)42, out dateOnlyValue ) );

        Assert.True( SafeConvert.TryTo<DateTime>( (object)(ulong?)120UL, out DateTime dateTimeValue ) );
        Assert.Equal( 120, dateTimeValue.Ticks );
        Assert.False( SafeConvert.TryToDateTime( Guid.NewGuid(), out dateTimeValue ) );
        // 13 位毫秒时间戳走 TimestampHelper 快路径,按 Unix 语义转本机时间
        Assert.True( SafeConvert.TryTo<DateTime>( (object)1672599845678L, out dateTimeValue ) );
        Assert.Equal( DateTimeOffset.FromUnixTimeMilliseconds( 1672599845678L ).LocalDateTime.Ticks, dateTimeValue.Ticks );
        Assert.True( SafeConvert.TryTo<DateTime>( (object)BitConverter.GetBytes( sample.Ticks ), out dateTimeValue ) );
        Assert.Equal( sample, dateTimeValue );

        Assert.True( SafeConvert.TryToInt32ObjectDirect( (object)42, out int intValue ) );
        Assert.Equal( 42, intValue );
        Assert.False( SafeConvert.TryToInt32( (object)new byte[] { 1, 2 }, out intValue ) );
        Assert.False( SafeConvert.TryToInt32( new UnsupportedReference(), out intValue ) );
    }

    /// <summary>
    /// 测试 byte 目标各源类型的越界失败
    /// </summary>
    [Fact]
    public void TestTryToByte_SourceOutOfRange() {
        Assert.False( SafeConvert.TryToByte( (sbyte)-1, out byte value ) );
        Assert.Equal( (byte)0, value );
        Assert.False( SafeConvert.TryToByte( (short)300, out value ) );
        Assert.False( SafeConvert.TryToByte( (ushort)300, out value ) );
        Assert.False( SafeConvert.TryToByte( (uint)300, out value ) );
        Assert.False( SafeConvert.TryToByte( 300L, out value ) );
        Assert.False( SafeConvert.TryToByte( 300UL, out value ) );
        Assert.False( SafeConvert.TryToByte( 300f, out value ) );
        Assert.False( SafeConvert.TryToByte( 300d, out value ) );
        Assert.False( SafeConvert.TryToByte( 300m, out value ) );
    }

    /// <summary>
    /// 测试枚举未定义值经 object 入口的数值直通与失败分支
    /// </summary>
    [Fact]
    public void TestTryTo_ObjectEntry_UndefinedEnum() {
        // 未定义枚举值按底层裸数值直通,超出目标范围才失败
        TryToInt32ProbeEnum undefined = (TryToInt32ProbeEnum)999;
        Assert.False( SafeConvert.TryToSByte( (object)undefined, out sbyte sbyteValue ) );
        Assert.Equal( (sbyte)0, sbyteValue );
        Assert.True( SafeConvert.TryToInt16( (object)undefined, out short shortValue ) );
        Assert.Equal( (short)999, shortValue );
        Assert.True( SafeConvert.TryToUInt16( (object)undefined, out ushort ushortValue ) );
        Assert.Equal( (ushort)999, ushortValue );
        Assert.True( SafeConvert.TryToUInt32( (object)undefined, out uint uintValue ) );
        Assert.Equal( 999u, uintValue );

        // 底层值超出 int 范围的枚举走取值失败分支
        Assert.False( SafeConvert.TryToSByte( (object)MatrixLongEnum.Huge, out sbyteValue ) );
        Assert.False( SafeConvert.TryToInt16( (object)MatrixLongEnum.Huge, out shortValue ) );
        Assert.False( SafeConvert.TryToUInt16( (object)MatrixLongEnum.Huge, out ushortValue ) );
    }

    /// <summary>
    /// 测试字符串重载空引用与特殊浮点值入口
    /// </summary>
    [Fact]
    public void TestTryTo_NullStringAndSpecialFloats() {
        Assert.False( SafeConvert.TryToBool( (string)null, out bool boolValue ) );
        Assert.False( boolValue );
        Assert.False( SafeConvert.TryToSByte( (string)null, out sbyte sbyteValue ) );
        Assert.False( SafeConvert.TryToInt16( (string)null, out short shortValue ) );
        Assert.False( SafeConvert.TryToUInt16( (string)null, out ushort ushortValue ) );
        Assert.False( SafeConvert.TryToUInt32( (string)null, out uint uintValue ) );
        Assert.False( SafeConvert.TryToInt64( (string)null, out long longValue ) );
        Assert.False( SafeConvert.TryToUInt64( (string)null, out ulong ulongValue ) );
        Assert.False( SafeConvert.TryToSingle( (string)null, out float floatValue ) );
        Assert.False( SafeConvert.TryToDouble( (string)null, out double doubleValue ) );
        Assert.False( SafeConvert.TryToDecimal( (string)null, out decimal decimalValue ) );
        Assert.False( SafeConvert.TryToDateTime( (string)null, out DateTime dateTimeValue ) );
        Assert.False( SafeConvert.TryToGuid( (string)null, out Guid guidValue ) );
        Assert.False( SafeConvert.TryToTimeSpan( (string)null, out TimeSpan timeSpanValue ) );
        Assert.False( SafeConvert.TryToDateTimeOffset( (string)null, out DateTimeOffset offsetValue ) );
        Assert.False( SafeConvert.TryToDateOnly( (string)null, out DateOnly dateOnlyValue ) );
        Assert.False( SafeConvert.TryToTimeOnly( (string)null, out TimeOnly timeOnlyValue ) );
        Assert.False( SafeConvert.TryToChar( (string)null, out char charValue ) );

        // 无穷大与 NaN 解析成功后舍入管道拒绝
        Assert.False( SafeConvert.TryToSingle( "1e50".AsSpan(), 2, out floatValue ) );
        Assert.False( SafeConvert.TryToDouble( "1e400".AsSpan(), 2, out doubleValue ) );
        Assert.False( SafeConvert.TryToDecimal( (object)float.NaN, out decimalValue ) );
        Assert.False( SafeConvert.TryToDecimal( (object)double.NaN, out decimalValue ) );
        Assert.False( SafeConvert.TryToUInt32( (int)-1, out uintValue ) );
        Assert.False( SafeConvert.TryToUInt32( Guid.NewGuid(), out uintValue ) );
        Assert.False( SafeConvert.TryToSingle( Guid.NewGuid(), out float nanFloat ) );
        Assert.False( SafeConvert.TryToDecimal( Guid.NewGuid(), out decimalValue ) );
    }

    #endregion
}
