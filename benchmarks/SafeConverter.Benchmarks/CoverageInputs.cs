using System;
using System.Text;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// 全类型覆盖基准输入。每种目标类型都提供文本、UTF-8、装箱文本、装箱值、二进制缓冲区与集合文本,
/// 保证全类型矩阵使用同一份固定输入,便于跨类型横向比较。
/// </summary>
internal static class CoverageInputs {

    /// <summary>廉价操作轮换样本数</summary>
    public const int SampleCount = BenchmarkInputs.SampleCount;

    #region 文本

    public static readonly string BoolText = "true";
    public static readonly string ByteText = "200";
    public static readonly string SByteText = "-123";
    public static readonly string ShortText = "-12345";
    public static readonly string UShortText = "54321";
    public static readonly string IntText = "123456789";
    public static readonly string UIntText = "4000000000";
    public static readonly string LongText = "1234567890123";
    public static readonly string ULongText = "18000000000000000000";
    public static readonly string FloatText = "12345.678";
    public static readonly string DoubleText = "12345.678";
    public static readonly string DecimalText = "12345.678";
    public static readonly string CharText = "X";
    public static readonly string DateTimeText = "2023-01-15 12:34:56";
    public static readonly string DateTimeOffsetText = "2023-01-15T12:34:56+08:00";
    public static readonly string DateOnlyText = "2023-01-15";
    public static readonly string TimeOnlyText = "12:34:56";
    public static readonly string TimeSpanText = "01:30:00";
    public static readonly string GuidText = "83B0233C-A24F-49FD-8083-1337209EBC9A";
    public static readonly string EnumText = "Green";
    public static readonly string StringText = "SafeConverter";

    public static readonly string InvalidNumericText = "abc";
    public static readonly string InvalidBoolText = "maybe";
    public static readonly string InvalidTemporalText = "2023-99-99";
    public static readonly string InvalidTimeSpanText = "not-a-duration";
    public static readonly string InvalidGuidText = "not-a-guid";
    public static readonly string InvalidEnumText = "Purple";
    public static readonly string InvalidCharText = "ab";

    #endregion

    #region 装箱文本

    public static readonly object BoxedBoolText = BoolText;
    public static readonly object BoxedByteText = ByteText;
    public static readonly object BoxedSByteText = SByteText;
    public static readonly object BoxedShortText = ShortText;
    public static readonly object BoxedUShortText = UShortText;
    public static readonly object BoxedIntText = IntText;
    public static readonly object BoxedUIntText = UIntText;
    public static readonly object BoxedLongText = LongText;
    public static readonly object BoxedULongText = ULongText;
    public static readonly object BoxedFloatText = FloatText;
    public static readonly object BoxedDoubleText = DoubleText;
    public static readonly object BoxedDecimalText = DecimalText;
    public static readonly object BoxedCharText = CharText;
    public static readonly object BoxedDateTimeText = DateTimeText;
    public static readonly object BoxedDateTimeOffsetText = DateTimeOffsetText;
    public static readonly object BoxedDateOnlyText = DateOnlyText;
    public static readonly object BoxedTimeOnlyText = TimeOnlyText;
    public static readonly object BoxedTimeSpanText = TimeSpanText;
    public static readonly object BoxedGuidText = GuidText;
    public static readonly object BoxedEnumText = EnumText;
    public static readonly object BoxedStringText = StringText;

    #endregion

    #region 装箱值(同型快路径)

    public static readonly object BoxedBoolValue = true;
    public static readonly object BoxedByteValue = ByteValue;
    public static readonly object BoxedSByteValue = SByteValue;
    public static readonly object BoxedShortValue = ShortValue;
    public static readonly object BoxedUShortValue = UShortValue;
    public static readonly object BoxedIntValue = 123456789;
    public static readonly object BoxedUIntValue = 4000000000u;
    public static readonly object BoxedLongValue = 1234567890123L;
    public static readonly object BoxedULongValue = 18000000000000000000UL;
    public static readonly object BoxedFloatValue = FloatValue;
    public static readonly object BoxedDoubleValue = DoubleValue;
    public static readonly object BoxedDecimalValue = DecimalValue;
    public static readonly object BoxedCharValue = CharValue;
    public static readonly object BoxedDateTimeValue = DateTimeValue;
    public static readonly object BoxedDateTimeOffsetValue = DateTimeOffsetValue;
    public static readonly object BoxedDateOnlyValue = DateOnlyValue;
    public static readonly object BoxedTimeOnlyValue = TimeOnlyValue;
    public static readonly object BoxedTimeSpanValue = TimeSpanValue;
    public static readonly object BoxedGuidValue = GuidValue;
    public static readonly object BoxedEnumValue = ProbeColor.Green;
    public static readonly object BoxedStringValue = StringText;
    public static readonly object BoxedBytesValue = Utf8StringText;

    #endregion

    #region UTF-8 文本

    public static readonly byte[] Utf8BoolText = Encoding.UTF8.GetBytes( BoolText );
    public static readonly byte[] Utf8ByteText = Encoding.UTF8.GetBytes( ByteText );
    public static readonly byte[] Utf8SByteText = Encoding.UTF8.GetBytes( SByteText );
    public static readonly byte[] Utf8ShortText = Encoding.UTF8.GetBytes( ShortText );
    public static readonly byte[] Utf8UShortText = Encoding.UTF8.GetBytes( UShortText );
    public static readonly byte[] Utf8IntText = Encoding.UTF8.GetBytes( IntText );
    public static readonly byte[] Utf8UIntText = Encoding.UTF8.GetBytes( UIntText );
    public static readonly byte[] Utf8LongText = Encoding.UTF8.GetBytes( LongText );
    public static readonly byte[] Utf8ULongText = Encoding.UTF8.GetBytes( ULongText );
    public static readonly byte[] Utf8FloatText = Encoding.UTF8.GetBytes( FloatText );
    public static readonly byte[] Utf8DoubleText = Encoding.UTF8.GetBytes( DoubleText );
    public static readonly byte[] Utf8DecimalText = Encoding.UTF8.GetBytes( DecimalText );
    public static readonly byte[] Utf8CharText = Encoding.UTF8.GetBytes( CharText );
    public static readonly byte[] Utf8DateTimeText = Encoding.UTF8.GetBytes( DateTimeText );
    public static readonly byte[] Utf8DateTimeOffsetText = Encoding.UTF8.GetBytes( DateTimeOffsetText );
    public static readonly byte[] Utf8DateOnlyText = Encoding.UTF8.GetBytes( DateOnlyText );
    public static readonly byte[] Utf8TimeOnlyText = Encoding.UTF8.GetBytes( TimeOnlyText );
    public static readonly byte[] Utf8TimeSpanText = Encoding.UTF8.GetBytes( TimeSpanText );
    public static readonly byte[] Utf8GuidText = Encoding.UTF8.GetBytes( GuidText );
    public static readonly byte[] Utf8EnumText = Encoding.UTF8.GetBytes( EnumText );
    public static readonly byte[] Utf8StringText = Encoding.UTF8.GetBytes( StringText );

    #endregion

    #region 值

    public const bool BoolValue = true;
    public const byte ByteValue = 200;
    public const sbyte SByteValue = -123;
    public const short ShortValue = -12345;
    public const ushort UShortValue = 54321;
    public const uint UIntValue = 4000000000u;
    public const ulong ULongValue = 18000000000000000000UL;
    public const float FloatValue = 12345.678f;
    public const double DoubleValue = 12345.678d;
    public static readonly decimal DecimalValue = 12345.678m;
    public const char CharValue = 'X';
    public static readonly DateTime DateTimeValue = new( 2023, 1, 15, 12, 34, 56 );
    public static readonly DateTimeOffset DateTimeOffsetValue = new( 2023, 1, 15, 12, 34, 56, TimeSpan.FromHours( 8 ) );
    public static readonly DateOnly DateOnlyValue = new( 2023, 1, 15 );
    public static readonly TimeOnly TimeOnlyValue = new( 12, 34, 56 );
    public static readonly TimeSpan TimeSpanValue = TimeSpan.FromMinutes( 90 );
    public static readonly Guid GuidValue = new( "83B0233C-A24F-49FD-8083-1337209EBC9A" );

    // 跨类型转换基准的源值,使用可变量避免常量折叠
    public static readonly byte CastByte = 123;
    public static readonly sbyte CastSByte = -123;
    public static readonly short CastShort = -12345;
    public static readonly ushort CastUShort = 54321;
    public static readonly int CastInt = 123456789;
    public static readonly uint CastUInt = 4000000000u;
    public static readonly long CastLong = 1234567890123L;
    public static readonly ulong CastULong = 123456789UL;
    public static readonly float CastFloat = 12345.678f;
    public static readonly double CastDouble = 12345.678d;
    public static readonly decimal CastDecimal = 12345.678m;

    #endregion

    #region 二进制

    /// <summary>16 组 16 字节缓冲区,内容可变且对全部宽度都是合法值,避免常量折叠</summary>
    public static readonly byte[][] Buffers = CreateBuffers();

    /// <summary>长度不足的缓冲区,用于 Read*OrNull 失败路径</summary>
    public static readonly byte[] EmptyBuffer = Array.Empty<byte>();
    public static readonly byte[] OneByteBuffer = new byte[1];
    public static readonly byte[] ThreeByteBuffer = new byte[3];
    public static readonly byte[] SevenByteBuffer = new byte[7];
    public static readonly byte[] FifteenByteBuffer = new byte[15];

    /// <summary>UTF-8 字符串二进制缓冲区</summary>
    public static readonly byte[] BinaryString = Utf8StringText;

    /// <summary>写入目标缓冲区,足够容纳最大 16 字节负载</summary>
    public static readonly byte[] WriteBuffer = new byte[64];

    /// <summary>写入失败缓冲区,仅容纳 1 字节</summary>
    public static readonly byte[] TinyWriteBuffer = new byte[1];

    private static byte[][] CreateBuffers() {
        var buffers = new byte[SampleCount][];
        for ( int i = 0; i < buffers.Length; i++ ) {
            buffers[i] = new byte[16];
            BufferConvert.ToBytes( 1000 + i ).CopyTo( buffers[i], 0 );
        }
        return buffers;
    }

    #endregion

    #region 集合文本

    public static readonly string BoolListText = "true, false, true";
    public static readonly string ByteListText = "1, 2, 3";
    public static readonly string SByteListText = "-1, 2, -3";
    public static readonly string ShortListText = "-1, 2, -3";
    public static readonly string UShortListText = "1, 2, 3";
    public static readonly string IntListText = "1, 2, 3, 4";
    public static readonly string UIntListText = "1, 2, 3";
    public static readonly string LongListText = "1, 2, 3";
    public static readonly string ULongListText = "1, 2, 3";
    public static readonly string FloatListText = "1.5, 2.5, 3.5";
    public static readonly string DoubleListText = "1.5, 2.5, 3.5";
    public static readonly string DecimalListText = "1.5, 2.5, 3.5";
    public static readonly string CharListText = "a, b, c";
    public static readonly string DateTimeListText = "2023-01-15 12:34:56, 2023-01-16 01:02:03";
    public static readonly string DateTimeOffsetListText = "2023-01-15T12:34:56+08:00, 2023-01-16T01:02:03-05:00";
    public static readonly string DateOnlyListText = "2023-01-15, 2023-01-16";
    public static readonly string TimeOnlyListText = "12:34:56, 01:02:03";
    public static readonly string TimeSpanListText = "01:30:00, 00:15:00";
    public static readonly string GuidListText = BenchmarkInputs.GuidListText;
    public static readonly string EnumListText = "Red, Green, Blue";
    public static readonly string StringListText = "a, b, c";

    public static readonly string Base64Text = BenchmarkInputs.Base64Text;
    public static readonly string HexText = BenchmarkInputs.HexText;

    #endregion
}
