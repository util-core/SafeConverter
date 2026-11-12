using System.Collections;
using SafeConverter;
using Convert = SafeConverter.SafeConvert;

namespace SafeConverter.Tests;

/// <summary>
/// 类型转换测试
/// </summary>
public class ConvertTest {

    #region ToBool

    /// <summary>
    /// 转换为布尔值
    /// </summary>
    [Fact]
    public void TestToBool() {
        Assert.False( Convert.ToBool<string>( null ) );
        Assert.False( Convert.ToBool( "" ) );
        Assert.False( Convert.ToBool( "abc" ) );
        Assert.False( Convert.ToBool( "invalid" ) );
        Assert.True( Convert.ToBool( "true" ) );
        Assert.True( Convert.ToBool( true ) );
        Assert.True( Convert.ToBool( 1 ) );
        Assert.False( Convert.ToBool( false ) );
        Assert.False( Convert.ToBool( 0 ) );
    }

    #endregion

    #region ToBoolOrNull

    /// <summary>
    /// 转换为可空布尔值
    /// </summary>
    [Fact]
    public void TestToBoolOrNull() {
        // 空值与无效字符串
        Assert.Null( Convert.ToBoolOrNull<string>( null ) );
        Assert.Null( Convert.ToBoolOrNull( "" ) );
        Assert.Null( Convert.ToBoolOrNull( "   " ) );
        Assert.Null( Convert.ToBoolOrNull( "abc" ) );
        Assert.Null( Convert.ToBoolOrNull( "12a3" ) );
        Assert.Null( Convert.ToBoolOrNull( "true123" ) );
        Assert.Null( Convert.ToBoolOrNull( "false_0" ) );
        Assert.Null( Convert.ToBoolOrNull( "1e5" ) );

        // 布尔字符串合法转换
        Assert.Equal( true, Convert.ToBoolOrNull( "true" ) );
        Assert.Equal( false, Convert.ToBoolOrNull( "false" ) );
        Assert.Equal( true, Convert.ToBoolOrNull( "  true  " ) );
        Assert.Equal( false, Convert.ToBoolOrNull( " FALSE " ) );
        Assert.Equal( true, Convert.ToBoolOrNull( "1" ) );
        Assert.Equal( false, Convert.ToBoolOrNull( "0" ) );

        // bool 原生类型
        Assert.Equal( true, Convert.ToBoolOrNull( true ) );
        Assert.Equal( false, Convert.ToBoolOrNull( false ) );

        // 可空bool
        bool? nullBool = null;
        bool? trueBool = true;
        bool? falseBool = false;
        Assert.Null( Convert.ToBoolOrNull( nullBool ) );
        Assert.Equal( true, Convert.ToBoolOrNull( trueBool ) );
        Assert.Equal( false, Convert.ToBoolOrNull( falseBool ) );

        // byte / byte?
        byte? nullByte = null;
        byte zeroByte = 0;
        byte valByte = 1;
        byte bigByte = 255;
        Assert.Null( Convert.ToBoolOrNull( nullByte ) );
        Assert.Equal( false, Convert.ToBoolOrNull( zeroByte ) );
        Assert.Equal( true, Convert.ToBoolOrNull( valByte ) );
        Assert.Equal( true, Convert.ToBoolOrNull( bigByte ) );

        // sbyte / sbyte?
        sbyte? nullSByte = null;
        sbyte zeroSByte = 0;
        sbyte posSByte = 127;
        sbyte negSByte = -50;
        Assert.Null( Convert.ToBoolOrNull( nullSByte ) );
        Assert.Equal( false, Convert.ToBoolOrNull( zeroSByte ) );
        Assert.Equal( true, Convert.ToBoolOrNull( posSByte ) );
        Assert.Equal( true, Convert.ToBoolOrNull( negSByte ) );

        // short / short?
        short? nullShort = null;
        short zeroShort = 0;
        short posShort = 99;
        short negShort = -120;
        Assert.Null( Convert.ToBoolOrNull( nullShort ) );
        Assert.Equal( false, Convert.ToBoolOrNull( zeroShort ) );
        Assert.Equal( true, Convert.ToBoolOrNull( posShort ) );
        Assert.Equal( true, Convert.ToBoolOrNull( negShort ) );

        // ushort / ushort?
        ushort? nullUShort = null;
        ushort zeroUShort = 0;
        ushort valUShort = 200;
        Assert.Null( Convert.ToBoolOrNull( nullUShort ) );
        Assert.Equal( false, Convert.ToBoolOrNull( zeroUShort ) );
        Assert.Equal( true, Convert.ToBoolOrNull( valUShort ) );

        // int / int?
        int? nullInt = null;
        int zeroInt = 0;
        int posInt = 1234;
        int negInt = -999;
        Assert.Null( Convert.ToBoolOrNull( nullInt ) );
        Assert.Equal( false, Convert.ToBoolOrNull( zeroInt ) );
        Assert.Equal( true, Convert.ToBoolOrNull( posInt ) );
        Assert.Equal( true, Convert.ToBoolOrNull( negInt ) );

        // uint / uint?
        uint? nullUInt = null;
        uint zeroUInt = 0U;
        uint valUInt = 500U;
        Assert.Null( Convert.ToBoolOrNull( nullUInt ) );
        Assert.Equal( false, Convert.ToBoolOrNull( zeroUInt ) );
        Assert.Equal( true, Convert.ToBoolOrNull( valUInt ) );

        // long / long?
        long? nullLong = null;
        long zeroLong = 0L;
        long posLong = 9999L;
        long negLong = -1234L;
        Assert.Null( Convert.ToBoolOrNull( nullLong ) );
        Assert.Equal( false, Convert.ToBoolOrNull( zeroLong ) );
        Assert.Equal( true, Convert.ToBoolOrNull( posLong ) );
        Assert.Equal( true, Convert.ToBoolOrNull( negLong ) );

        // ulong / ulong?
        ulong? nullULong = null;
        ulong zeroULong = 0UL;
        ulong valULong = 888UL;
        Assert.Null( Convert.ToBoolOrNull( nullULong ) );
        Assert.Equal( false, Convert.ToBoolOrNull( zeroULong ) );
        Assert.Equal( true, Convert.ToBoolOrNull( valULong ) );

        // float / float?
        float? nullFloat = null;
        float zeroFloat = 0f;
        float posFloat = 0.01f;
        float negFloat = -10.99f;
        Assert.Null( Convert.ToBoolOrNull( nullFloat ) );
        Assert.Equal( false, Convert.ToBoolOrNull( zeroFloat ) );
        Assert.Equal( true, Convert.ToBoolOrNull( posFloat ) );
        Assert.Equal( true, Convert.ToBoolOrNull( negFloat ) );

        // double / double?
        double? nullDouble = null;
        double zeroDouble = 0d;
        double posDouble = 99.99;
        double negDouble = -0.1;
        Assert.Null( Convert.ToBoolOrNull( nullDouble ) );
        Assert.Equal( false, Convert.ToBoolOrNull( zeroDouble ) );
        Assert.Equal( true, Convert.ToBoolOrNull( posDouble ) );
        Assert.Equal( true, Convert.ToBoolOrNull( negDouble ) );

        // decimal / decimal?
        decimal? nullDec = null;
        decimal zeroDec = 0m;
        decimal posDec = 12.34m;
        decimal negDec = -5.67m;
        Assert.Null( Convert.ToBoolOrNull( nullDec ) );
        Assert.Equal( false, Convert.ToBoolOrNull( zeroDec ) );
        Assert.Equal( true, Convert.ToBoolOrNull( posDec ) );
        Assert.Equal( true, Convert.ToBoolOrNull( negDec ) );

        // ReadOnlySpan<char> 合法
        ReadOnlySpan<char> spanTrue = "true".AsSpan();
        ReadOnlySpan<char> spanFalse = "false".AsSpan();
        ReadOnlySpan<char> spanOne = "1".AsSpan();
        ReadOnlySpan<char> spanZero = "0".AsSpan();
        ReadOnlySpan<char> spanTrim = "  1  ".AsSpan();
        Assert.Equal( true, Convert.ToBoolOrNull( spanTrue ) );
        Assert.Equal( false, Convert.ToBoolOrNull( spanFalse ) );
        Assert.Equal( true, Convert.ToBoolOrNull( spanOne ) );
        Assert.Equal( false, Convert.ToBoolOrNull( spanZero ) );
        Assert.Equal( true, Convert.ToBoolOrNull( spanTrim ) );

        // ReadOnlySpan<char> 非法
        ReadOnlySpan<char> spanEmpty = "".AsSpan();
        ReadOnlySpan<char> spanSpace = "   ".AsSpan();
        ReadOnlySpan<char> spanInvalid = "abc123".AsSpan();
        Assert.Null( Convert.ToBoolOrNull( spanEmpty ) );
        Assert.Null( Convert.ToBoolOrNull( spanSpace ) );
        Assert.Null( Convert.ToBoolOrNull( spanInvalid ) );

        // 泛型传入ReadOnlySpan<char>
        ReadOnlySpan<char> genericSpan = "1".AsSpan();
        Assert.Equal( true, Convert.ToBoolOrNull( genericSpan ) );

        // byte[] 字节数组
        byte[] nullBuffer = null;
        byte[] emptyBuffer = Array.Empty<byte>();
        byte[] zeroBuffer = new byte[] { 0 };
        byte[] trueBuffer1 = new byte[] { 1 };
        byte[] trueBuffer2 = new byte[] { 5, 99, 20 };
        Assert.Null( Convert.ToBoolOrNull( nullBuffer ) );
        Assert.Null( Convert.ToBoolOrNull( emptyBuffer ) );
        Assert.Equal( false, Convert.ToBoolOrNull( zeroBuffer ) );
        Assert.Equal( true, Convert.ToBoolOrNull( trueBuffer1 ) );
        Assert.Equal( true, Convert.ToBoolOrNull( trueBuffer2 ) );

        // ReadOnlySpan<byte> 字节跨度测试
        ReadOnlySpan<byte> spanByteEmpty = Array.Empty<byte>().AsSpan();
        ReadOnlySpan<byte> spanByteZero = new byte[] { 0 }.AsSpan();
        ReadOnlySpan<byte> spanByteTrue = new byte[] { 10, 50 }.AsSpan();
        Assert.Null( Convert.ToBoolOrNull( spanByteEmpty ) );
        Assert.Equal( false, Convert.ToBoolOrNull( spanByteZero ) );
        Assert.Equal( true, Convert.ToBoolOrNull( spanByteTrue ) );
    }

    #endregion

    #region ToBoolOrNullFromObject

    /// <summary>
    /// 测试转换为可空布尔值 - object
    /// </summary>
    [Fact]
    public void TestToBoolOrNullFromObject() {
        // null、未知对象
        Assert.Null( Convert.ToBoolOrNullFromObject( null ) );
        Assert.Null( Convert.ToBoolOrNullFromObject( new object() ) );

        // bool 原生类型
        Assert.True( Convert.ToBoolOrNullFromObject( true ) );
        Assert.False( Convert.ToBoolOrNullFromObject( false ) );

        // string 文本解析
        Assert.True( Convert.ToBoolOrNullFromObject( "true" ) );
        Assert.False( Convert.ToBoolOrNullFromObject( "false" ) );
        Assert.Null( Convert.ToBoolOrNullFromObject( "abc" ) );

        // int 数值：非0=true，0=false
        Assert.True( Convert.ToBoolOrNullFromObject( 123 ) );
        Assert.False( Convert.ToBoolOrNullFromObject( 0 ) );
        Assert.True( Convert.ToBoolOrNullFromObject( -99 ) );

        // long
        Assert.True( Convert.ToBoolOrNullFromObject( 9999L ) );
        Assert.False( Convert.ToBoolOrNullFromObject( 0L ) );
        Assert.True( Convert.ToBoolOrNullFromObject( -1L ) );

        // char（字符编码非0为true）
        Assert.True( Convert.ToBoolOrNullFromObject( 'A' ) );
        Assert.False( Convert.ToBoolOrNullFromObject( '\0' ) );

        // byte / sbyte / short / ushort
        Assert.True( Convert.ToBoolOrNullFromObject( (byte)200 ) );
        Assert.False( Convert.ToBoolOrNullFromObject( (byte)0 ) );
        Assert.True( Convert.ToBoolOrNullFromObject( (sbyte)-50 ) );
        Assert.False( Convert.ToBoolOrNullFromObject( (sbyte)0 ) );
        Assert.True( Convert.ToBoolOrNullFromObject( (short)-1000 ) );
        Assert.False( Convert.ToBoolOrNullFromObject( (short)0 ) );
        Assert.True( Convert.ToBoolOrNullFromObject( (ushort)50000 ) );
        Assert.False( Convert.ToBoolOrNullFromObject( (ushort)0 ) );

        // uint
        Assert.True( Convert.ToBoolOrNullFromObject( 100000U ) );
        Assert.False( Convert.ToBoolOrNullFromObject( 0U ) );

        // ulong
        Assert.True( Convert.ToBoolOrNullFromObject( 12345UL ) );
        Assert.False( Convert.ToBoolOrNullFromObject( 0UL ) );

        // float
        Assert.True( Convert.ToBoolOrNullFromObject( 123.99f ) );
        Assert.False( Convert.ToBoolOrNullFromObject( 0.0f ) );

        // double
        Assert.True( Convert.ToBoolOrNullFromObject( 456.123 ) );
        Assert.False( Convert.ToBoolOrNullFromObject( 0d ) );

        // decimal
        Assert.True( Convert.ToBoolOrNullFromObject( 789.99m ) );
        Assert.False( Convert.ToBoolOrNullFromObject( 0m ) );

        // 装箱可空类型
        Assert.True( Convert.ToBoolOrNullFromObject( (int?)888 ) );
        Assert.False( Convert.ToBoolOrNullFromObject( (int?)0 ) );
        Assert.True( Convert.ToBoolOrNullFromObject( (bool?)true ) );
        Assert.False( Convert.ToBoolOrNullFromObject( (bool?)false ) );
    }

    #endregion

    #region ToByte

    /// <summary>
    /// 转换为8位无符号整数
    /// </summary>
    [Fact]
    public void TestToByte() {
        Assert.Equal( (byte)0, Convert.ToByte<string>( null ) );
        Assert.Equal( (byte)0, Convert.ToByte( "" ) );
        Assert.Equal( (byte)0, Convert.ToByte( "abc" ) );
        Assert.Equal( (byte)123, Convert.ToByte( "123" ) );
    }

    #endregion

    #region ToByteOrNull

    /// <summary>
    /// 转换为8位可空无符号整数
    /// </summary>
    [Fact]
    public void TestToByteOrNull() {
        // 空值和无效值
        Assert.Null( Convert.ToByteOrNull<string>( null ) );
        Assert.Null( Convert.ToByteOrNull( "" ) );
        Assert.Null( Convert.ToByteOrNull( "1A" ) );
        Assert.Null( Convert.ToByteOrNull( "   " ) );
        Assert.Null( Convert.ToByteOrNull( "abc123" ) );
        Assert.Null( Convert.ToByteOrNull( "256" ) );
        Assert.Null( Convert.ToByteOrNull( "-1" ) );
        Assert.Null( Convert.ToByteOrNull( -1 ) );
        Assert.Null( Convert.ToByteOrNull( "1e10" ) );        
        Assert.Null( Convert.ToByteOrNull( "0x" ) );

        // 字符串转换
        Assert.Equal( (byte)0, Convert.ToByteOrNull( "0" ) );
        Assert.Equal( (byte)1, Convert.ToByteOrNull( "1" ) );
        Assert.Equal( (byte)123, Convert.ToByteOrNull( "123" ) );
        Assert.Equal( (byte)123, Convert.ToByteOrNull( "   123  " ) );
        Assert.Equal( (byte)123, Convert.ToByteOrNull( "+123" ) );
        Assert.Equal( (byte)12, Convert.ToByteOrNull( "12.3" ) );
        Assert.Equal( (byte)123, Convert.ToByteOrNull( "00123" ) );
        Assert.Equal( (byte)123, Convert.ToByteOrNull( "0x7B" ) );
        Assert.Equal( (byte)255, Convert.ToByteOrNull( "255" ) );
        Assert.Equal( (byte)255, Convert.ToByteOrNull( "0xFF" ) );

        // 数值类型转换
        Assert.Equal( (byte)123, Convert.ToByteOrNull( 123 ) );
        Assert.Equal( (byte)123, Convert.ToByteOrNull( 123.45 ) );
        Assert.Equal( (byte)123, Convert.ToByteOrNull( 123.45f ) );
        Assert.Equal( (byte)123, Convert.ToByteOrNull( 123.45m ) );
        Assert.Equal( (byte)123, Convert.ToByteOrNull( 123L ) );
        Assert.Equal( (byte)123, Convert.ToByteOrNull( (short)123 ) );

        // bool转换
        Assert.Equal( (byte)1, Convert.ToByteOrNull( true ) );
        Assert.Equal( (byte)0, Convert.ToByteOrNull( false ) );

        // 合法ReadOnlySpan<char>
        ReadOnlySpan<char> spanZero = "0".AsSpan();
        ReadOnlySpan<char> spanNormal = "123".AsSpan();
        ReadOnlySpan<char> spanTrim = "  255  ".AsSpan();
        ReadOnlySpan<char> spanHex = "0xFF".AsSpan();
        ReadOnlySpan<char> spanPlus = "+100".AsSpan();
        ReadOnlySpan<char> spanZeroPrefix = "00099".AsSpan();

        Assert.Equal( (byte)0, Convert.ToByteOrNull( spanZero ) );
        Assert.Equal( (byte)123, Convert.ToByteOrNull( spanNormal ) );
        Assert.Equal( (byte)255, Convert.ToByteOrNull( spanTrim ) );
        Assert.Equal( (byte)255, Convert.ToByteOrNull( spanHex ) );
        Assert.Equal( (byte)100, Convert.ToByteOrNull( spanPlus ) );
        Assert.Equal( (byte)99, Convert.ToByteOrNull( spanZeroPrefix ) );

        // 非法Span
        ReadOnlySpan<char> spanEmpty = "".AsSpan();
        ReadOnlySpan<char> spanSpace = "   ".AsSpan();
        ReadOnlySpan<char> spanOverflow = "256".AsSpan();
        ReadOnlySpan<char> spanNegative = "-1".AsSpan();
        ReadOnlySpan<char> spanLetter = "12A".AsSpan();
        ReadOnlySpan<char> spanHexInvalid = "0x".AsSpan();

        Assert.Null( Convert.ToByteOrNull( spanEmpty ) );
        Assert.Null( Convert.ToByteOrNull( spanSpace ) );
        Assert.Null( Convert.ToByteOrNull( spanOverflow ) );
        Assert.Null( Convert.ToByteOrNull( spanNegative ) );
        Assert.Null( Convert.ToByteOrNull( spanLetter ) );
        Assert.Null( Convert.ToByteOrNull( spanHexInvalid ) );

        // 泛型传入ReadOnlySpan<char>
        ReadOnlySpan<char> genericSpan = "199".AsSpan();
        Assert.Equal( (byte)199, Convert.ToByteOrNull( genericSpan ) );

        // 可空布尔
        bool? nullBool = null;
        bool? trueBool = true;
        bool? falseBool = false;
        Assert.Null( Convert.ToByteOrNull( nullBool ) );
        Assert.Equal( (byte)1, Convert.ToByteOrNull( trueBool ) );
        Assert.Equal( (byte)0, Convert.ToByteOrNull( falseBool ) );

        // 可空byte
        byte? nullByte = null;
        byte? valByte = 123;
        int overByte = 256;
        Assert.Null( Convert.ToByteOrNull( nullByte ) );
        Assert.Equal( (byte)123, Convert.ToByteOrNull( valByte ) );
        Assert.Null( Convert.ToByteOrNull( overByte ) );

        // 可空sbyte
        sbyte? nullSByte = null;
        sbyte? valSByte = 120;
        sbyte? negSByte = -5;
        Assert.Null( Convert.ToByteOrNull( nullSByte ) );
        Assert.Equal( (byte)120, Convert.ToByteOrNull( valSByte ) );
        Assert.Null( Convert.ToByteOrNull( negSByte ) );

        // 可空short
        short? nullShort = null;
        short? valShort = 200;
        short? overShort = 256;
        short? negShort = -10;
        Assert.Null( Convert.ToByteOrNull( nullShort ) );
        Assert.Equal( (byte)200, Convert.ToByteOrNull( valShort ) );
        Assert.Null( Convert.ToByteOrNull( overShort ) );
        Assert.Null( Convert.ToByteOrNull( negShort ) );

        // 可空int
        int? nullInt = null;
        int? valInt = 255;
        int? overInt = 256;
        int? negInt = -1;
        Assert.Null( Convert.ToByteOrNull( nullInt ) );
        Assert.Equal( (byte)255, Convert.ToByteOrNull( valInt ) );
        Assert.Null( Convert.ToByteOrNull( overInt ) );
        Assert.Null( Convert.ToByteOrNull( negInt ) );

        // 可空浮点（带小数截断）
        float? nullFloat = null;
        float? valFloat = 123.99f;
        float? overFloat = 256.1f;
        Assert.Null( Convert.ToByteOrNull( nullFloat ) );
        Assert.Equal( (byte)123, Convert.ToByteOrNull( valFloat ) );
        Assert.Null( Convert.ToByteOrNull( overFloat ) );

        double? nullDouble = null;
        double? valDouble = 200.99;
        double? negDouble = -10.5;
        Assert.Null( Convert.ToByteOrNull( nullDouble ) );
        Assert.Equal( (byte)200, Convert.ToByteOrNull( valDouble ) );
        Assert.Null( Convert.ToByteOrNull( negDouble ) );

        decimal? nullDec = null;
        decimal? valDec = 150.99m;
        Assert.Null( Convert.ToByteOrNull( nullDec ) );
        Assert.Equal( (byte)150, Convert.ToByteOrNull( valDec ) );

        // byte[] 字节数组转换
        byte[] nullBuffer = null;
        byte[] emptyBuffer = Array.Empty<byte>();
        byte[] zeroBuffer = new byte[] { 0 };
        byte[] dataBuffer1 = new byte[] { 123 };
        byte[] dataBuffer2 = new byte[] { 255, 10, 20 };
        Assert.Null( Convert.ToByteOrNull( nullBuffer ) );
        Assert.Null( Convert.ToByteOrNull( emptyBuffer ) );
        Assert.Equal( (byte)0, Convert.ToByteOrNull( zeroBuffer ) );
        Assert.Equal( (byte)123, Convert.ToByteOrNull( dataBuffer1 ) );
        Assert.Equal( (byte)255, Convert.ToByteOrNull( dataBuffer2 ) );

        // ReadOnlySpan<byte> 只读字节跨度
        ReadOnlySpan<byte> spanEmptyByte = Array.Empty<byte>().AsSpan();
        ReadOnlySpan<byte> spanZeroByte = new byte[] { 0 }.AsSpan();
        ReadOnlySpan<byte> spanDataByte = new byte[] { 200 }.AsSpan();
        Assert.Null( Convert.ToByteOrNull( spanEmptyByte ) );
        Assert.Equal( (byte)0, Convert.ToByteOrNull( spanZeroByte ) );
        Assert.Equal( (byte)200, Convert.ToByteOrNull( spanDataByte ) );

    }

    #endregion

    #region ToByteOrNullFromObject

    /// <summary>
    /// 测试转换为8位可空无符号整数 - object
    /// </summary>
    [Fact]
    public void TestToByteOrNullFromObject() {
        //null
        Assert.Null( Convert.ToByteOrNullFromObject( null ) );
        Assert.Null( Convert.ToByteOrNullFromObject( new object() ) );

        // byte
        Assert.Equal( (byte)123, Convert.ToByteOrNullFromObject( (byte)123 ) );
        Assert.Equal( byte.MaxValue, Convert.ToByteOrNullFromObject( byte.MaxValue ) );

        // string
        Assert.Equal( (byte)45, Convert.ToByteOrNullFromObject( "45" ) );
        Assert.Null( Convert.ToByteOrNullFromObject( "300" ) );
        Assert.Null( Convert.ToByteOrNullFromObject( "abc" ) );

        // int
        Assert.Equal( (byte)99, Convert.ToByteOrNullFromObject( 99 ) );
        Assert.Null( Convert.ToByteOrNullFromObject( -1 ) );
        Assert.Null( Convert.ToByteOrNullFromObject( 300 ) );

        // bool
        Assert.Equal( (byte)1, Convert.ToByteOrNullFromObject( true ) );
        Assert.Equal( (byte)0, Convert.ToByteOrNullFromObject( false ) );

        // sbyte / short / ushort
        Assert.Equal( (byte)50, Convert.ToByteOrNullFromObject( (sbyte)50 ) );
        Assert.Null( Convert.ToByteOrNullFromObject( (sbyte)-20 ) );
        Assert.Equal( (byte)77, Convert.ToByteOrNullFromObject( (short)77 ) );
        Assert.Null( Convert.ToByteOrNullFromObject( (short)260 ) );
        Assert.Equal( (byte)88, Convert.ToByteOrNullFromObject( (ushort)88 ) );
        Assert.Null( Convert.ToByteOrNullFromObject( (ushort)300 ) );

        // uint
        Assert.Equal( (byte)100, Convert.ToByteOrNullFromObject( 100U ) );
        Assert.Null( Convert.ToByteOrNullFromObject( 300U ) );

        // ulong
        Assert.Equal( (byte)120, Convert.ToByteOrNullFromObject( 120UL ) );
        Assert.Null( Convert.ToByteOrNullFromObject( 300UL ) );

        // float
        Assert.Equal( (byte)123, Convert.ToByteOrNullFromObject( 123.99f ) );
        Assert.Null( Convert.ToByteOrNullFromObject( -5f ) );
        Assert.Null( Convert.ToByteOrNullFromObject( 300f ) );

        // double
        Assert.Equal( (byte)200, Convert.ToByteOrNullFromObject( 200.99 ) );
        Assert.Null( Convert.ToByteOrNullFromObject( 260.5 ) );

        // decimal
        Assert.Equal( (byte)66, Convert.ToByteOrNullFromObject( 66.99m ) );
        Assert.Null( Convert.ToByteOrNullFromObject( 300m ) );

        // 测试枚举 TestStatus
        Assert.Equal( (byte)0, Convert.ToByteOrNullFromObject( TestStatus.None ) );
        Assert.Equal( (byte)2, Convert.ToByteOrNullFromObject( TestStatus.Success ) );
        Assert.Equal( (byte)3, Convert.ToByteOrNullFromObject( TestStatus.Fail ) );

        // 装箱可空类型
        Assert.Equal( (byte)88, Convert.ToByteOrNullFromObject( (int?)88 ) );
        Assert.Null( Convert.ToByteOrNullFromObject( (int?)300 ) );
        Assert.Equal( (byte)1, Convert.ToByteOrNullFromObject( (bool?)true ) );
        Assert.Equal( (byte)0, Convert.ToByteOrNullFromObject( (bool?)false ) );
    }

    #endregion

    #region ToSByte

    /// <summary>
    /// 转换为8位有符号整数
    /// </summary>
    [Fact]
    public void TestToSByte() {
        Assert.Equal( (sbyte)0, Convert.ToSByte<string>( null ) );
        Assert.Equal( (sbyte)0, Convert.ToSByte( "" ) );
        Assert.Equal( (sbyte)0, Convert.ToSByte( "abc" ) );
        Assert.Equal( (sbyte)123, Convert.ToSByte( "123" ) );
        Assert.Equal( (sbyte)-123, Convert.ToSByte( "-123" ) );
        Assert.Equal( (sbyte)127, Convert.ToSByte( "127" ) );
        Assert.Equal( (sbyte)-128, Convert.ToSByte( "-128" ) );
    }

    #endregion

    #region ToSByteOrNull

    /// <summary>
    /// 转换为8位可空有符号整数
    /// </summary>
    [Fact]
    public void TestToSByteOrNull() {
        // 空值和无效字符串
        Assert.Null( Convert.ToSByteOrNull<string>( null ) );
        Assert.Null( Convert.ToSByteOrNull( "" ) );
        Assert.Null( Convert.ToSByteOrNull( "1A" ) );
        Assert.Null( Convert.ToSByteOrNull( "   " ) );
        Assert.Null( Convert.ToSByteOrNull( "abc123" ) );
        Assert.Null( Convert.ToSByteOrNull( "128" ) );
        Assert.Null( Convert.ToSByteOrNull( "-129" ) );
        Assert.Null( Convert.ToSByteOrNull( 128 ) );
        Assert.Null( Convert.ToSByteOrNull( -129 ) );
        Assert.Null( Convert.ToSByteOrNull( "1e10" ) );
        Assert.Null( Convert.ToSByteOrNull( "0x" ) );

        //支持16进制字符串转换为sbyte
        Assert.Equal( (sbyte)127, Convert.ToSByteOrNull( "0x7F" ) );

        // 字符串合法转换
        Assert.Equal( (sbyte)0, Convert.ToSByteOrNull( "0" ) );
        Assert.Equal( (sbyte)1, Convert.ToSByteOrNull( "1" ) );
        Assert.Equal( (sbyte)-1, Convert.ToSByteOrNull( "-1" ) );
        Assert.Equal( (sbyte)120, Convert.ToSByteOrNull( "120" ) );
        Assert.Equal( (sbyte)-128, Convert.ToSByteOrNull( "-128" ) );
        Assert.Equal( (sbyte)127, Convert.ToSByteOrNull( "127" ) );
        Assert.Equal( (sbyte)120, Convert.ToSByteOrNull( "   120  " ) );
        Assert.Equal( (sbyte)-100, Convert.ToSByteOrNull( "  -100  " ) );
        Assert.Equal( (sbyte)100, Convert.ToSByteOrNull( "+100" ) );
        Assert.Equal( (sbyte)99, Convert.ToSByteOrNull( "00099" ) );

        // 基础数值类型转换
        Assert.Equal( (sbyte)120, Convert.ToSByteOrNull( 120 ) );
        Assert.Equal( (sbyte)-120, Convert.ToSByteOrNull( -120 ) );
        Assert.Equal( (sbyte)120, Convert.ToSByteOrNull( 120.99 ) );
        Assert.Equal( (sbyte)-50, Convert.ToSByteOrNull( -50.99f ) );
        Assert.Equal( (sbyte)77, Convert.ToSByteOrNull( 77.99m ) );
        Assert.Equal( (sbyte)20, Convert.ToSByteOrNull( 20L ) );
        Assert.Equal( (sbyte)-33, Convert.ToSByteOrNull( (short)-33 ) );
        Assert.Null( Convert.ToSByteOrNull( (short)200 ) );
        Assert.Null( Convert.ToSByteOrNull( 300u ) );

        // bool类型转换
        Assert.Equal( (sbyte)1, Convert.ToSByteOrNull( true ) );
        Assert.Equal( (sbyte)0, Convert.ToSByteOrNull( false ) );

        // 合法ReadOnlySpan<char>测试
        ReadOnlySpan<char> spanZero = "0".AsSpan();
        ReadOnlySpan<char> spanPositive = "127".AsSpan();
        ReadOnlySpan<char> spanNegative = "-128".AsSpan();
        ReadOnlySpan<char> spanTrim = "  -99  ".AsSpan();
        ReadOnlySpan<char> spanPlus = "+88".AsSpan();
        ReadOnlySpan<char> spanZeroPrefix = "00055".AsSpan();

        Assert.Equal( (sbyte)0, Convert.ToSByteOrNull( spanZero ) );
        Assert.Equal( (sbyte)127, Convert.ToSByteOrNull( spanPositive ) );
        Assert.Equal( (sbyte)-128, Convert.ToSByteOrNull( spanNegative ) );
        Assert.Equal( (sbyte)-99, Convert.ToSByteOrNull( spanTrim ) );
        Assert.Equal( (sbyte)88, Convert.ToSByteOrNull( spanPlus ) );
        Assert.Equal( (sbyte)55, Convert.ToSByteOrNull( spanZeroPrefix ) );

        // 非法ReadOnlySpan<char>测试
        ReadOnlySpan<char> spanEmpty = "".AsSpan();
        ReadOnlySpan<char> spanSpace = "   ".AsSpan();
        ReadOnlySpan<char> spanUpperOverflow = "128".AsSpan();
        ReadOnlySpan<char> spanLowerOverflow = "-129".AsSpan();
        ReadOnlySpan<char> spanLetter = "12A".AsSpan();
        ReadOnlySpan<char> spanHexInvalid = "0x".AsSpan();

        Assert.Null( Convert.ToSByteOrNull( spanEmpty ) );
        Assert.Null( Convert.ToSByteOrNull( spanSpace ) );
        Assert.Null( Convert.ToSByteOrNull( spanUpperOverflow ) );
        Assert.Null( Convert.ToSByteOrNull( spanLowerOverflow ) );
        Assert.Null( Convert.ToSByteOrNull( spanLetter ) );
        Assert.Null( Convert.ToSByteOrNull( spanHexInvalid ) );

        // 泛型传入ReadOnlySpan<char>
        ReadOnlySpan<char> genericSpan = "-66".AsSpan();
        Assert.Equal( (sbyte)-66, Convert.ToSByteOrNull( genericSpan ) );

        // 可空布尔测试
        bool? nullBool = null;
        bool? trueBool = true;
        bool? falseBool = false;
        Assert.Null( Convert.ToSByteOrNull( nullBool ) );
        Assert.Equal( (sbyte)1, Convert.ToSByteOrNull( trueBool ) );
        Assert.Equal( (sbyte)0, Convert.ToSByteOrNull( falseBool ) );

        // 可空byte测试
        byte? nullByte = null;
        byte? inRangeByte = 100;
        byte? overflowByte = 130;
        Assert.Null( Convert.ToSByteOrNull( nullByte ) );
        Assert.Equal( (sbyte)100, Convert.ToSByteOrNull( inRangeByte ) );
        Assert.Null( Convert.ToSByteOrNull( overflowByte ) );

        // 可空sbyte测试
        sbyte? nullSByte = null;
        sbyte? positiveSByte = 120;
        sbyte? negativeSByte = -111;
        Assert.Null( Convert.ToSByteOrNull( nullSByte ) );
        Assert.Equal( (sbyte)120, Convert.ToSByteOrNull( positiveSByte ) );
        Assert.Equal( (sbyte)-111, Convert.ToSByteOrNull( negativeSByte ) );

        // 可空short测试
        short? nullShort = null;
        short? validPosShort = 99;
        short? validNegShort = -128;
        short? upperOverflowShort = 200;
        short? lowerOverflowShort = -200;
        Assert.Null( Convert.ToSByteOrNull( nullShort ) );
        Assert.Equal( (sbyte)99, Convert.ToSByteOrNull( validPosShort ) );
        Assert.Equal( (sbyte)-128, Convert.ToSByteOrNull( validNegShort ) );
        Assert.Null( Convert.ToSByteOrNull( upperOverflowShort ) );
        Assert.Null( Convert.ToSByteOrNull( lowerOverflowShort ) );

        // 可空ushort测试
        ushort? nullUShort = null;
        ushort? validUShort = 120;
        ushort? overflowUShort = 200;
        Assert.Null( Convert.ToSByteOrNull( nullUShort ) );
        Assert.Equal( (sbyte)120, Convert.ToSByteOrNull( validUShort ) );
        Assert.Null( Convert.ToSByteOrNull( overflowUShort ) );

        // 可空int测试
        int? nullInt = null;
        int? validPosInt = 127;
        int? validNegInt = -128;
        int? upperOverflowInt = 300;
        int? lowerOverflowInt = -300;
        Assert.Null( Convert.ToSByteOrNull( nullInt ) );
        Assert.Equal( (sbyte)127, Convert.ToSByteOrNull( validPosInt ) );
        Assert.Equal( (sbyte)-128, Convert.ToSByteOrNull( validNegInt ) );
        Assert.Null( Convert.ToSByteOrNull( upperOverflowInt ) );
        Assert.Null( Convert.ToSByteOrNull( lowerOverflowInt ) );

        // 可空uint测试
        uint? nullUInt = null;
        uint? validUInt = 50U;
        uint? overflowUInt = 200U;
        Assert.Null( Convert.ToSByteOrNull( nullUInt ) );
        Assert.Equal( (sbyte)50, Convert.ToSByteOrNull( validUInt ) );
        Assert.Null( Convert.ToSByteOrNull( overflowUInt ) );

        // 可空long测试
        long? nullLong = null;
        long? validLong = -77L;
        long? overflowLong = 500L;
        Assert.Null( Convert.ToSByteOrNull( nullLong ) );
        Assert.Equal( (sbyte)-77, Convert.ToSByteOrNull( validLong ) );
        Assert.Null( Convert.ToSByteOrNull( overflowLong ) );

        // 可空ulong测试
        ulong? nullULong = null;
        ulong? validULong = 90UL;
        ulong? overflowULong = 200UL;
        Assert.Null( Convert.ToSByteOrNull( nullULong ) );
        Assert.Equal( (sbyte)90, Convert.ToSByteOrNull( validULong ) );
        Assert.Null( Convert.ToSByteOrNull( overflowULong ) );

        // 可空浮点类型（截断小数部分）
        float? nullFloat = null;
        float? validPosFloat = 120.99f;
        float? validNegFloat = -100.99f;
        float? floatOverflow = 200.2f;
        Assert.Null( Convert.ToSByteOrNull( nullFloat ) );
        Assert.Equal( (sbyte)120, Convert.ToSByteOrNull( validPosFloat ) );
        Assert.Equal( (sbyte)-100, Convert.ToSByteOrNull( validNegFloat ) );
        Assert.Null( Convert.ToSByteOrNull( floatOverflow ) );

        double? nullDouble = null;
        double? validDouble = -33.99;
        double? doubleOverflow = -130.1;
        Assert.Null( Convert.ToSByteOrNull( nullDouble ) );
        Assert.Equal( (sbyte)-33, Convert.ToSByteOrNull( validDouble ) );
        Assert.Null( Convert.ToSByteOrNull( doubleOverflow ) );

        decimal? nullDec = null;
        decimal? validDec = 111.99m;
        decimal? decOverflow = 150m;
        Assert.Null( Convert.ToSByteOrNull( nullDec ) );
        Assert.Equal( (sbyte)111, Convert.ToSByteOrNull( validDec ) );
        Assert.Null( Convert.ToSByteOrNull( decOverflow ) );

        // byte[] 字节数组
        byte[] nullBuffer = null;
        byte[] emptyBuffer = Array.Empty<byte>();
        byte[] zeroBuffer = new byte[] { 0 };
        byte[] negBuffer = new byte[] { 0xFF };
        byte[] posBuffer = new byte[] { 10, 99 };
        Assert.Null( Convert.ToSByteOrNull( nullBuffer ) );
        Assert.Null( Convert.ToSByteOrNull( emptyBuffer ) );
        Assert.Equal( (sbyte)0, Convert.ToSByteOrNull( zeroBuffer ) );
        Assert.Equal( (sbyte)-1, Convert.ToSByteOrNull( negBuffer ) );
        Assert.Equal( (sbyte)10, Convert.ToSByteOrNull( posBuffer ) );

        // ReadOnlySpan<byte> 只读字节跨度
        ReadOnlySpan<byte> spanEmptyByte = Array.Empty<byte>().AsSpan();
        ReadOnlySpan<byte> spanZeroByte = new byte[] { 0 }.AsSpan();
        ReadOnlySpan<byte> spanNegByte = new byte[] { 0xFF }.AsSpan();
        ReadOnlySpan<byte> spanPosByte = new byte[] { 127 }.AsSpan();
        Assert.Null( Convert.ToSByteOrNull( spanEmptyByte ) );
        Assert.Equal( (sbyte)0, Convert.ToSByteOrNull( spanZeroByte ) );
        Assert.Equal( (sbyte)-1, Convert.ToSByteOrNull( spanNegByte ) );
        Assert.Equal( (sbyte)127, Convert.ToSByteOrNull( spanPosByte ) );
        ReadOnlySpan<byte> genericByteSpan = new byte[] { 5 }.AsSpan();
        Assert.Equal( (sbyte)5, Convert.ToSByteOrNull( genericByteSpan ) );
    }

    #endregion

    #region ToSByteOrNullFromObject

    /// <summary>
    /// 测试转换为8位可空有符号整数 - object
    /// </summary>
    [Fact]
    public void TestToSByteOrNullFromObject() {
        //null
        Assert.Null( Convert.ToSByteOrNullFromObject( null ) );
        Assert.Null( Convert.ToSByteOrNullFromObject( new object() ) );

        // sbyte
        Assert.Equal( (sbyte)120, Convert.ToSByteOrNullFromObject( (sbyte)120 ) );
        Assert.Equal( sbyte.MinValue, Convert.ToSByteOrNullFromObject( sbyte.MinValue ) );
        Assert.Equal( sbyte.MaxValue, Convert.ToSByteOrNullFromObject( sbyte.MaxValue ) );

        // string
        Assert.Equal( (sbyte)-60, Convert.ToSByteOrNullFromObject( "-60" ) );
        Assert.Equal( (sbyte)99, Convert.ToSByteOrNullFromObject( "99" ) );
        Assert.Null( Convert.ToSByteOrNullFromObject( "130" ) );
        Assert.Null( Convert.ToSByteOrNullFromObject( "-130" ) );
        Assert.Null( Convert.ToSByteOrNullFromObject( "abc" ) );

        // int
        Assert.Equal( (sbyte)-30, Convert.ToSByteOrNullFromObject( -30 ) );
        Assert.Equal( (sbyte)88, Convert.ToSByteOrNullFromObject( 88 ) );
        Assert.Null( Convert.ToSByteOrNullFromObject( -130 ) );
        Assert.Null( Convert.ToSByteOrNullFromObject( 130 ) );

        // bool
        Assert.Equal( (sbyte)1, Convert.ToSByteOrNullFromObject( true ) );
        Assert.Equal( (sbyte)0, Convert.ToSByteOrNullFromObject( false ) );

        // byte / short / ushort
        Assert.Equal( (sbyte)50, Convert.ToSByteOrNullFromObject( (byte)50 ) );
        Assert.Null( Convert.ToSByteOrNullFromObject( (byte)130 ) );
        Assert.Equal( (sbyte)-77, Convert.ToSByteOrNullFromObject( (short)-77 ) );
        Assert.Null( Convert.ToSByteOrNullFromObject( (short)130 ) );
        Assert.Equal( (sbyte)80, Convert.ToSByteOrNullFromObject( (ushort)80 ) );
        Assert.Null( Convert.ToSByteOrNullFromObject( (ushort)130 ) );

        // uint
        Assert.Equal( (sbyte)100, Convert.ToSByteOrNullFromObject( 100U ) );
        Assert.Null( Convert.ToSByteOrNullFromObject( 130U ) );

        // ulong
        Assert.Equal( (sbyte)110, Convert.ToSByteOrNullFromObject( 110UL ) );
        Assert.Null( Convert.ToSByteOrNullFromObject( 130UL ) );

        // float
        Assert.Equal( (sbyte)-99, Convert.ToSByteOrNullFromObject( -99.99f ) );
        Assert.Equal( (sbyte)120, Convert.ToSByteOrNullFromObject( 120.99f ) );
        Assert.Null( Convert.ToSByteOrNullFromObject( -130f ) );
        Assert.Null( Convert.ToSByteOrNullFromObject( 130f ) );

        // double
        Assert.Equal( (sbyte)-40, Convert.ToSByteOrNullFromObject( -40.99 ) );
        Assert.Null( Convert.ToSByteOrNullFromObject( 130.5 ) );

        // decimal
        Assert.Equal( (sbyte)77, Convert.ToSByteOrNullFromObject( 77.99m ) );
        Assert.Null( Convert.ToSByteOrNullFromObject( 130m ) );

        // 测试枚举 TestStatus
        Assert.Equal( (sbyte)0, Convert.ToSByteOrNullFromObject( TestStatus.None ) );
        Assert.Equal( (sbyte)2, Convert.ToSByteOrNullFromObject( TestStatus.Success ) );
        Assert.Equal( (sbyte)3, Convert.ToSByteOrNullFromObject( TestStatus.Fail ) );

        // 装箱可空类型
        Assert.Equal( (sbyte)-66, Convert.ToSByteOrNullFromObject( (int?)-66 ) );
        Assert.Null( Convert.ToSByteOrNullFromObject( (int?)130 ) );
        Assert.Equal( (sbyte)1, Convert.ToSByteOrNullFromObject( (bool?)true ) );
        Assert.Equal( (sbyte)0, Convert.ToSByteOrNullFromObject( (bool?)false ) );
    }

    #endregion

    #region ToInt16

    /// <summary>
    /// 转换为16位有符号整数
    /// </summary>
    [Fact]
    public void TestToInt16() {
        Assert.Equal( (short)0, Convert.ToInt16<string>( null ) );
        Assert.Equal( (short)0, Convert.ToInt16( "" ) );
        Assert.Equal( (short)0, Convert.ToInt16( "abc" ) );
        Assert.Equal( (short)123, Convert.ToInt16( "123" ) );
        Assert.Equal( (short)-123, Convert.ToInt16( "-123" ) );
        Assert.Equal( (short)32767, Convert.ToInt16( "32767" ) );
        Assert.Equal( (short)-32768, Convert.ToInt16( "-32768" ) );
    }

    /// <summary>
    /// 转换为16位有符号整数
    /// </summary>
    [Fact]
    public void TestToShort() {
        Assert.Equal( (short)123, Convert.ToShort( "123" ) );
    }

    #endregion

    #region ToInt16OrNull

    /// <summary>
    /// 转换为16位可空有符号整数
    /// </summary>
    [Fact]
    public void TestToInt16OrNull() {
        // 空值和无效值
        Assert.Null( Convert.ToInt16OrNull<string>( null ) );
        Assert.Null( Convert.ToInt16OrNull( "" ) );
        Assert.Null( Convert.ToInt16OrNull( "1A" ) );
        Assert.Null( Convert.ToInt16OrNull( "   " ) );
        Assert.Null( Convert.ToInt16OrNull( "abc123" ) );
        Assert.Null( Convert.ToInt16OrNull( "32768" ) );
        Assert.Null( Convert.ToInt16OrNull( "-32769" ) );
        Assert.Null( Convert.ToInt16OrNull( "1e10" ) );
        Assert.Null( Convert.ToInt16OrNull( "0x" ) );

        // 从字符串转换
        Assert.Equal( (short)0, Convert.ToInt16OrNull( "0" ) );
        Assert.Equal( (short)1, Convert.ToInt16OrNull( "1" ) );
        Assert.Equal( (short)123, Convert.ToInt16OrNull( "123" ) );
        Assert.Equal( (short)-123, Convert.ToInt16OrNull( "-123" ) );
        Assert.Equal( (short)123, Convert.ToInt16OrNull( "   123  " ) );
        Assert.Equal( (short)123, Convert.ToInt16OrNull( "+123" ) );
        Assert.Equal( (short)123, Convert.ToInt16OrNull( "00123" ) );
        Assert.Equal( (short)123, Convert.ToInt16OrNull( "123.45" ) );
        Assert.Equal( (short)32767, Convert.ToInt16OrNull( "32767" ) );
        Assert.Equal( (short)-32768, Convert.ToInt16OrNull( "-32768" ) );

        // 从数值类型转换
        Assert.Equal( (short)123, Convert.ToInt16OrNull( 123 ) );
        Assert.Equal( (short)123, Convert.ToInt16OrNull( 123.45 ) );
        Assert.Equal( (short)123, Convert.ToInt16OrNull( 123.45f ) );
        Assert.Equal( (short)123, Convert.ToInt16OrNull( 123.45m ) );
        Assert.Equal( (short)123, Convert.ToInt16OrNull( 123L ) );
        Assert.Equal( (short)123, Convert.ToInt16OrNull( (short)123 ) );
        Assert.Equal( (short)1, Convert.ToInt16OrNull( true ) );
        Assert.Equal( (short)0, Convert.ToInt16OrNull( false ) );
        Assert.Equal( (short)-123, Convert.ToInt16OrNull( -123 ) );
        Assert.Equal( (short)-123, Convert.ToInt16OrNull( -123.45 ) );
    }

    /// <summary>
    /// 转换为可空16位有符号整数
    /// </summary>
    [Fact]
    public void TestToShortOrNull() {
        // 空值与无效字符串
        Assert.Null( Convert.ToShortOrNull<string>( null ) );
        Assert.Null( Convert.ToShortOrNull( "" ) );
        Assert.Null( Convert.ToShortOrNull( "   " ) );
        Assert.Null( Convert.ToShortOrNull( "abc" ) );
        Assert.Null( Convert.ToShortOrNull( "12a3" ) );
        Assert.Null( Convert.ToShortOrNull( "32768" ) );
        Assert.Null( Convert.ToShortOrNull( "-32769" ) );


        // 合法数字字符串
        Assert.Equal( (short)0, Convert.ToShortOrNull( "0" ) );
        Assert.Equal( (short)0, Convert.ToShortOrNull( "0.99" ) );
        Assert.Equal( (short)123, Convert.ToShortOrNull( "123" ) );
        Assert.Equal( (short)123, Convert.ToShortOrNull( "123.45" ) );
        Assert.Equal( (short)-32768, Convert.ToShortOrNull( "-32768" ) );
        Assert.Equal( (short)32767, Convert.ToShortOrNull( "32767" ) );
        Assert.Equal( (short)-99, Convert.ToShortOrNull( "  -99  " ) );

        // bool / bool?
        bool? nullBool = null;
        Assert.Null( Convert.ToShortOrNull( nullBool ) );
        Assert.Equal( (short)1, Convert.ToShortOrNull( true ) );
        Assert.Equal( (short)0, Convert.ToShortOrNull( false ) );

        // byte / byte?
        byte? nullByte = null;
        Assert.Null( Convert.ToShortOrNull( nullByte ) );
        Assert.Equal( (short)0, Convert.ToShortOrNull( (byte)0 ) );
        Assert.Equal( (short)255, Convert.ToShortOrNull( (byte)255 ) );

        // sbyte / sbyte?
        sbyte? nullSByte = null;
        Assert.Null( Convert.ToShortOrNull( nullSByte ) );
        Assert.Equal( (short)-128, Convert.ToShortOrNull( (sbyte)-128 ) );
        Assert.Equal( (short)127, Convert.ToShortOrNull( (sbyte)127 ) );

        // short / short?
        short? nullShort = null;
        Assert.Null( Convert.ToShortOrNull( nullShort ) );
        Assert.Equal( (short)-32768, Convert.ToShortOrNull( (short)-32768 ) );
        Assert.Equal( (short)32767, Convert.ToShortOrNull( (short)32767 ) );

        // ushort / ushort?
        ushort? nullUShort = null;
        Assert.Null( Convert.ToShortOrNull( nullUShort ) );
        Assert.Equal( (short)0, Convert.ToShortOrNull( (ushort)0 ) );
        Assert.Equal( (short)32767, Convert.ToShortOrNull( (ushort)32767 ) );
        Assert.Null( Convert.ToShortOrNull( (ushort)32768 ) );

        // int / int?
        int? nullInt = null;
        Assert.Null( Convert.ToShortOrNull( nullInt ) );
        Assert.Equal( (short)-1000, Convert.ToShortOrNull( -1000 ) );
        Assert.Equal( (short)32767, Convert.ToShortOrNull( 32767 ) );
        Assert.Null( Convert.ToShortOrNull( 32768 ) );
        Assert.Null( Convert.ToShortOrNull( -32769 ) );

        // uint / uint?
        uint? nullUInt = null;
        Assert.Null( Convert.ToShortOrNull( nullUInt ) );
        Assert.Equal( (short)0, Convert.ToShortOrNull( 0U ) );
        Assert.Equal( (short)1000, Convert.ToShortOrNull( 1000U ) );
        Assert.Null( Convert.ToShortOrNull( 32768U ) );

        // long / long?
        long? nullLong = null;
        Assert.Null( Convert.ToShortOrNull( nullLong ) );
        Assert.Equal( (short)-5000, Convert.ToShortOrNull( -5000L ) );
        Assert.Equal( (short)32767, Convert.ToShortOrNull( 32767L ) );
        Assert.Null( Convert.ToShortOrNull( 32768L ) );
        Assert.Null( Convert.ToShortOrNull( -32769L ) );

        // ulong / ulong?
        ulong? nullULong = null;
        Assert.Null( Convert.ToShortOrNull( nullULong ) );
        Assert.Equal( (short)999, Convert.ToShortOrNull( 999UL ) );
        Assert.Null( Convert.ToShortOrNull( 32768UL ) );

        // float / float?
        float? nullFloat = null;
        Assert.Null( Convert.ToShortOrNull( nullFloat ) );
        Assert.Equal( (short)123, Convert.ToShortOrNull( 123.99f ) );
        Assert.Equal( (short)-50, Convert.ToShortOrNull( -50.99f ) );
        Assert.Null( Convert.ToShortOrNull( 32768.0f ) );

        // double / double?
        double? nullDouble = null;
        Assert.Null( Convert.ToShortOrNull( nullDouble ) );
        Assert.Equal( (short)0, Convert.ToShortOrNull( 0.99d ) );
        Assert.Equal( (short)-32768, Convert.ToShortOrNull( -32768.99d ) );
        Assert.Null( Convert.ToShortOrNull( 32768d ) );

        // decimal / decimal?
        decimal? nullDec = null;
        Assert.Null( Convert.ToShortOrNull( nullDec ) );
        Assert.Equal( (short)32767, Convert.ToShortOrNull( 32767.99m ) );
        Assert.Equal( (short)-10, Convert.ToShortOrNull( -10.99m ) );
        Assert.Null( Convert.ToShortOrNull( 32768m ) );

        // ReadOnlySpan<char> 合法
        ReadOnlySpan<char> spanMin = "-32768".AsSpan();
        ReadOnlySpan<char> spanMax = "32767".AsSpan();
        ReadOnlySpan<char> spanTrim = "  -123  ".AsSpan();
        Assert.Equal( (short)-32768, Convert.ToShortOrNull( spanMin ) );
        Assert.Equal( (short)32767, Convert.ToShortOrNull( spanMax ) );
        Assert.Equal( (short)-123, Convert.ToShortOrNull( spanTrim ) );

        // ReadOnlySpan<char> 非法
        ReadOnlySpan<char> spanEmpty = "".AsSpan();
        ReadOnlySpan<char> spanOverflow = "32768".AsSpan();
        ReadOnlySpan<char> spanFloat = "1.23".AsSpan();
        Assert.Null( Convert.ToShortOrNull( spanEmpty ) );
        Assert.Null( Convert.ToShortOrNull( spanOverflow ) );
        Assert.Equal( (short)1, Convert.ToShortOrNull( spanFloat ) );

        // 泛型传入ReadOnlySpan<char>
        ReadOnlySpan<char> genericSpan = "99".AsSpan();
        Assert.Equal( (short)99, Convert.ToShortOrNull( genericSpan ) );

        // byte[] 16位整数读取
        byte[] nullArr = null;
        byte[] emptyArr = Array.Empty<byte>();
        byte[] zeroArr = new byte[] { 0, 0 };
        byte[] posArr = new byte[] { 0x0A, 0x00 };
        byte[] negArr = new byte[] { 0xFF, 0xFF };
        Assert.Null( Convert.ToShortOrNull( nullArr ) );
        Assert.Null( Convert.ToShortOrNull( emptyArr ) );
        Assert.Equal( (short)0, Convert.ToShortOrNull( zeroArr ) );
        Assert.Equal( (short)10, Convert.ToShortOrNull( posArr ) );
        Assert.Equal( (short)-1, Convert.ToShortOrNull( negArr ) );

        // ReadOnlySpan<byte> 字节跨度
        ReadOnlySpan<byte> spanEmptyByte = Array.Empty<byte>().AsSpan();
        ReadOnlySpan<byte> spanZeroByte = new byte[] { 0, 0 }.AsSpan();
        ReadOnlySpan<byte> spanNegByte = new byte[] { 0xFF, 0xFF }.AsSpan();
        Assert.Null( Convert.ToShortOrNull( spanEmptyByte ) );
        Assert.Equal( (short)0, Convert.ToShortOrNull( spanZeroByte ) );
        Assert.Equal( (short)-1, Convert.ToShortOrNull( spanNegByte ) );

    }

    #endregion

    #region ToInt16OrNullFromObject

    /// <summary>
    /// 测试转换为可空16位有符号整数 - object
    /// </summary>
    [Fact]
    public void TestToShortOrNullFromObject() {
        //null
        Assert.Null( Convert.ToShortOrNullFromObject( null ) );
        Assert.Null( Convert.ToShortOrNullFromObject( new object() ) );

        // short
        Assert.Equal( (short)1234, Convert.ToShortOrNullFromObject( (short)1234 ) );
        Assert.Equal( short.MinValue, Convert.ToShortOrNullFromObject( short.MinValue ) );
        Assert.Equal( short.MaxValue, Convert.ToShortOrNullFromObject( short.MaxValue ) );

        // string
        Assert.Equal( (short)-600, Convert.ToShortOrNullFromObject( "-600" ) );
        Assert.Equal( (short)9999, Convert.ToShortOrNullFromObject( "9999" ) );
        Assert.Null( Convert.ToShortOrNullFromObject( "40000" ) );
        Assert.Null( Convert.ToShortOrNullFromObject( "abc" ) );

        // int
        Assert.Equal( (short)-3000, Convert.ToShortOrNullFromObject( -3000 ) );
        Assert.Equal( (short)8888, Convert.ToShortOrNullFromObject( 8888 ) );
        Assert.Null( Convert.ToShortOrNullFromObject( -40000 ) );
        Assert.Null( Convert.ToShortOrNullFromObject( 40000 ) );

        // bool
        Assert.Equal( (short)1, Convert.ToShortOrNullFromObject( true ) );
        Assert.Equal( (short)0, Convert.ToShortOrNullFromObject( false ) );

        // byte / sbyte
        Assert.Equal( (short)200, Convert.ToShortOrNullFromObject( (byte)200 ) );
        Assert.Equal( (short)-50, Convert.ToShortOrNullFromObject( (sbyte)-50 ) );

        // ushort
        Assert.Equal( (short)5000, Convert.ToShortOrNullFromObject( (ushort)5000 ) );
        Assert.Null( Convert.ToShortOrNullFromObject( (ushort)40000 ) );

        // uint
        Assert.Equal( (short)10000, Convert.ToShortOrNullFromObject( 10000U ) );
        Assert.Null( Convert.ToShortOrNullFromObject( 40000U ) );

        // ulong
        Assert.Equal( (short)12345, Convert.ToShortOrNullFromObject( 12345UL ) );
        Assert.Null( Convert.ToShortOrNullFromObject( 40000UL ) );

        // float
        Assert.Equal( (short)-9999, Convert.ToShortOrNullFromObject( -9999.99f ) );
        Assert.Equal( (short)12345, Convert.ToShortOrNullFromObject( 12345.99f ) );
        Assert.Null( Convert.ToShortOrNullFromObject( 40000f ) );

        // double
        Assert.Equal( (short)-5000, Convert.ToShortOrNullFromObject( -5000.99 ) );
        Assert.Null( Convert.ToShortOrNullFromObject( 40000.5 ) );

        // decimal
        Assert.Equal( (short)6666, Convert.ToShortOrNullFromObject( 6666.99m ) );
        Assert.Null( Convert.ToShortOrNullFromObject( 40000m ) );

        // 测试枚举 TestStatus
        Assert.Equal( (short)0, Convert.ToShortOrNullFromObject( TestStatus.None ) );
        Assert.Equal( (short)2, Convert.ToShortOrNullFromObject( TestStatus.Success ) );
        Assert.Equal( (short)3, Convert.ToShortOrNullFromObject( TestStatus.Fail ) );

        // 装箱可空类型
        Assert.Equal( (short)-666, Convert.ToShortOrNullFromObject( (int?)-666 ) );
        Assert.Null( Convert.ToShortOrNullFromObject( (int?)40000 ) );
        Assert.Equal( (short)1, Convert.ToShortOrNullFromObject( (bool?)true ) );
        Assert.Equal( (short)0, Convert.ToShortOrNullFromObject( (bool?)false ) );
    }

    #endregion

    #region ToUInt16

    /// <summary>
    /// 转换为无符号16位整数
    /// </summary>
    [Fact]
    public void TestToUInt16() {
        Assert.Equal( (ushort)0, Convert.ToUInt16<string>( null ) );
        Assert.Equal( (ushort)0, Convert.ToUInt16( "" ) );
        Assert.Equal( (ushort)0, Convert.ToUInt16( "abc" ) );
        Assert.Equal( (ushort)123, Convert.ToUInt16( "123" ) );
        Assert.Equal( (ushort)65535, Convert.ToUInt16( "65535" ) );
    }

    /// <summary>
    /// 转换为无符号16位整数
    /// </summary>
    [Fact]
    public void TestToUShort() {
        Assert.Equal( (ushort)123, Convert.ToUShort( "123" ) );
    }

    #endregion

    #region ToUInt16OrNull

    /// <summary>
    /// 转换为无符号16位可空整数
    /// </summary>
    [Fact]
    public void TestToUInt16OrNull() {
        // 空值和无效值
        Assert.Null( Convert.ToUInt16OrNull<string>( null ) );
        Assert.Null( Convert.ToUInt16OrNull( "" ) );
        Assert.Null( Convert.ToUInt16OrNull( "1A" ) );
        Assert.Null( Convert.ToUInt16OrNull( "   " ) );
        Assert.Null( Convert.ToUInt16OrNull( "abc123" ) );
        Assert.Null( Convert.ToUInt16OrNull( "65536" ) );
        Assert.Null( Convert.ToUInt16OrNull( "-1" ) );
        Assert.Null( Convert.ToUInt16OrNull( -1 ) );
        Assert.Null( Convert.ToUInt16OrNull( "1e10" ) );
        Assert.Null( Convert.ToUInt16OrNull( "0x" ) );

        // 从字符串转换
        Assert.Equal( (ushort)0, Convert.ToUInt16OrNull( "0" ) );
        Assert.Equal( (ushort)1, Convert.ToUInt16OrNull( "1" ) );
        Assert.Equal( (ushort)123, Convert.ToUInt16OrNull( "123" ) );
        Assert.Equal( (ushort)123, Convert.ToUInt16OrNull( "   123  " ) );
        Assert.Equal( (ushort)123, Convert.ToUInt16OrNull( "+123" ) );
        Assert.Equal( (ushort)123, Convert.ToUInt16OrNull( "00123" ) );
        Assert.Equal( (ushort)123, Convert.ToUInt16OrNull( "123.45" ) );
        Assert.Equal( (ushort)123, Convert.ToUInt16OrNull( "0x7B" ) );
        Assert.Equal( (ushort)65535, Convert.ToUInt16OrNull( "65535" ) );
        Assert.Equal( (ushort)65535, Convert.ToUInt16OrNull( "0xFFFF" ) );

        // 从数值类型转换
        Assert.Equal( (ushort)123, Convert.ToUInt16OrNull( 123 ) );
        Assert.Equal( (ushort)123, Convert.ToUInt16OrNull( 123.45 ) );
        Assert.Equal( (ushort)123, Convert.ToUInt16OrNull( 123.45f ) );
        Assert.Equal( (ushort)123, Convert.ToUInt16OrNull( 123.45m ) );
        Assert.Equal( (ushort)123, Convert.ToUInt16OrNull( 123L ) );
        Assert.Equal( (ushort)123, Convert.ToUInt16OrNull( (short)123 ) );
        Assert.Equal( (ushort)1, Convert.ToUInt16OrNull( true ) );
        Assert.Equal( (ushort)0, Convert.ToUInt16OrNull( false ) );

        // 从字节数组转换
        byte[] bytes = { 0x01, 0x00 };
        Assert.Equal( (ushort)1, Convert.ToUInt16OrNull( bytes ) );
        byte[] shortBytes = { 0x01 };
        Assert.Null( Convert.ToUInt16OrNull( shortBytes ) );
    }

    /// <summary>
    /// 转换为可空16位无符号整数
    /// </summary>
    [Fact]
    public void TestToUShortOrNull() {
        // 无效字符串、空值场景
        Assert.Null( Convert.ToUShortOrNull<string>( null ) );
        Assert.Null( Convert.ToUShortOrNull( "" ) );
        Assert.Null( Convert.ToUShortOrNull( "   " ) );
        Assert.Null( Convert.ToUShortOrNull( "abc" ) );
        Assert.Null( Convert.ToUShortOrNull( "12A3" ) );
        Assert.Null( Convert.ToUShortOrNull( "-1" ) );
        Assert.Null( Convert.ToUShortOrNull( "65536" ) );
        Assert.Null( Convert.ToUShortOrNull( "0x" ) );

        // 合法字符串转换
        Assert.Equal( (ushort)0, Convert.ToUShortOrNull( "0" ) );
        Assert.Equal( (ushort)1, Convert.ToUShortOrNull( "1" ) );
        Assert.Equal( (ushort)123, Convert.ToUShortOrNull( "123" ) );
        Assert.Equal( (ushort)123, Convert.ToUShortOrNull( "   123  " ) );
        Assert.Equal( (ushort)123, Convert.ToUShortOrNull( "+123" ) );
        Assert.Equal( (ushort)123, Convert.ToUShortOrNull( "00123" ) );
        Assert.Equal( (ushort)255, Convert.ToUShortOrNull( "0xFF" ) );
        Assert.Equal( (ushort)65535, Convert.ToUShortOrNull( "65535" ) );
        Assert.Equal( (ushort)123, Convert.ToUShortOrNull( "123.45" ) );

        // bool 以及 bool?
        bool? nullBool = null;
        Assert.Null( Convert.ToUShortOrNull( nullBool ) );
        Assert.Equal( (ushort)1, Convert.ToUShortOrNull( true ) );
        Assert.Equal( (ushort)0, Convert.ToUShortOrNull( false ) );

        // byte / byte?
        byte? nullByte = null;
        Assert.Null( Convert.ToUShortOrNull( nullByte ) );
        Assert.Equal( (ushort)0, Convert.ToUShortOrNull( (byte)0 ) );
        Assert.Equal( (ushort)255, Convert.ToUShortOrNull( (byte)255 ) );

        // sbyte / sbyte?
        sbyte? nullSByte = null;
        Assert.Null( Convert.ToUShortOrNull( nullSByte ) );
        Assert.Null( Convert.ToUShortOrNull( (sbyte)-5 ) );
        Assert.Equal( (ushort)120, Convert.ToUShortOrNull( (sbyte)120 ) );

        // short / short?（专门覆盖修复的边界逻辑）
        short? nullShort = null;
        Assert.Null( Convert.ToUShortOrNull( nullShort ) );
        Assert.Null( Convert.ToUShortOrNull( (short)-32768 ) );
        Assert.Null( Convert.ToUShortOrNull( (short)-1 ) );
        Assert.Equal( (ushort)0, Convert.ToUShortOrNull( (short)0 ) );
        Assert.Equal( (ushort)1024, Convert.ToUShortOrNull( (short)1024 ) );
        Assert.Equal( (ushort)32767, Convert.ToUShortOrNull( (short)32767 ) );

        // ushort / ushort?
        ushort? nullUShort = null;
        Assert.Null( Convert.ToUShortOrNull( nullUShort ) );
        Assert.Equal( (ushort)0, Convert.ToUShortOrNull( (ushort)0 ) );
        Assert.Equal( (ushort)65535, Convert.ToUShortOrNull( (ushort)65535 ) );

        // int / int?
        int? nullInt = null;
        Assert.Null( Convert.ToUShortOrNull( nullInt ) );
        Assert.Null( Convert.ToUShortOrNull( -1 ) );
        Assert.Equal( (ushort)500, Convert.ToUShortOrNull( 500 ) );
        Assert.Null( Convert.ToUShortOrNull( 65536 ) );

        // uint / uint?
        uint? nullUInt = null;
        Assert.Null( Convert.ToUShortOrNull( nullUInt ) );
        Assert.Equal( (ushort)50000, Convert.ToUShortOrNull( 50000U ) );
        Assert.Null( Convert.ToUShortOrNull( 65536U ) );

        // long / long?
        long? nullLong = null;
        Assert.Null( Convert.ToUShortOrNull( nullLong ) );
        Assert.Null( Convert.ToUShortOrNull( -1L ) );
        Assert.Equal( (ushort)30000, Convert.ToUShortOrNull( 30000L ) );
        Assert.Null( Convert.ToUShortOrNull( 70000L ) );

        // ulong / ulong?
        ulong? nullULong = null;
        Assert.Null( Convert.ToUShortOrNull( nullULong ) );
        Assert.Equal( (ushort)60000, Convert.ToUShortOrNull( 60000UL ) );
        Assert.Null( Convert.ToUShortOrNull( 70000UL ) );

        // float / float? 截断小数再校验范围
        float? nullFloat = null;
        Assert.Null( Convert.ToUShortOrNull( nullFloat ) );
        Assert.Null( Convert.ToUShortOrNull( -10.2f ) );
        Assert.Equal( (ushort)123, Convert.ToUShortOrNull( 123.99f ) );
        Assert.Null( Convert.ToUShortOrNull( 70000.0f ) );

        // double / double?
        double? nullDouble = null;
        Assert.Null( Convert.ToUShortOrNull( nullDouble ) );
        Assert.Null( Convert.ToUShortOrNull( -5.8d ) );
        Assert.Equal( (ushort)50000, Convert.ToUShortOrNull( 50000.99d ) );
        Assert.Null( Convert.ToUShortOrNull( 65536d ) );

        // decimal / decimal?
        decimal? nullDec = null;
        Assert.Null( Convert.ToUShortOrNull( nullDec ) );
        Assert.Equal( (ushort)22222, Convert.ToUShortOrNull( 22222.99m ) );
        Assert.Null( Convert.ToUShortOrNull( -1.2m ) );
        Assert.Null( Convert.ToUShortOrNull( 70000m ) );

        // ReadOnlySpan<char>
        ReadOnlySpan<char> spanValid = "55000".AsSpan();
        ReadOnlySpan<char> spanOverflow = "65536".AsSpan();
        ReadOnlySpan<char> spanNeg = "-100".AsSpan();
        ReadOnlySpan<char> spanHex = "0xFFFF".AsSpan();
        Assert.Equal( (ushort)55000, Convert.ToUShortOrNull( spanValid ) );
        Assert.Null( Convert.ToUShortOrNull( spanOverflow ) );
        Assert.Null( Convert.ToUShortOrNull( spanNeg ) );
        Assert.Equal( (ushort)65535, Convert.ToUShortOrNull( spanHex ) );

        // byte[] 
        byte[] nullByteArray = null;
        byte[] emptyByteArray = Array.Empty<byte>();
        byte[] zeroByteArray = new byte[] { 0x00, 0x00 };
        byte[] maxByteArray = new byte[] { 0xFF, 0xFF };
        byte[] sampleByteArray = new byte[] { 0x10, 0x00 };
        Assert.Null( Convert.ToUShortOrNull( nullByteArray ) );
        Assert.Null( Convert.ToUShortOrNull( emptyByteArray ) );
        Assert.Equal( (ushort)0, Convert.ToUShortOrNull( zeroByteArray ) );
        Assert.Equal( (ushort)65535, Convert.ToUShortOrNull( maxByteArray ) );
        Assert.Equal( (ushort)16, Convert.ToUShortOrNull( sampleByteArray ) );

        // ReadOnlySpan<byte> 端序测试
        ReadOnlySpan<byte> spanByteEmpty = Array.Empty<byte>().AsSpan();
        ReadOnlySpan<byte> spanByteMax = new byte[] { 0xFF, 0xFF }.AsSpan();
        ReadOnlySpan<byte> spanByteSample = new byte[] { 0x20, 0x00 }.AsSpan();
        Assert.Null( Convert.ToUShortOrNull( spanByteEmpty ) );
        Assert.Equal( (ushort)65535, Convert.ToUShortOrNull( spanByteMax ) );
        Assert.Equal( (ushort)32, Convert.ToUShortOrNull( spanByteSample ) );

        // ToUInt16、ToUShort两套别名一致性校验
        Assert.Equal( Convert.ToUInt16( (short)-1 ), Convert.ToUShort( (short)-1 ) );
        Assert.Equal( Convert.ToUInt16( (short)32767 ), Convert.ToUShort( (short)32767 ) );
        Assert.Equal( Convert.ToUInt16( "2000" ), Convert.ToUShort( "2000" ) );
    }


    #endregion

    #region ToUInt16OrNullFromObject

    /// <summary>
    /// 测试转换为可空16位无符号整数 - object
    /// </summary>
    [Fact]
    public void TestToUShortOrNullFromObject() {
        //null
        Assert.Null( Convert.ToUShortOrNullFromObject( null ) );
        Assert.Null( Convert.ToUShortOrNullFromObject( new object() ) );

        // ushort
        Assert.Equal( (ushort)1234, Convert.ToUShortOrNullFromObject( (ushort)1234 ) );
        Assert.Equal( ushort.MinValue, Convert.ToUShortOrNullFromObject( ushort.MinValue ) );
        Assert.Equal( ushort.MaxValue, Convert.ToUShortOrNullFromObject( ushort.MaxValue ) );

        // string
        Assert.Equal( (ushort)9999, Convert.ToUShortOrNullFromObject( "9999" ) );
        Assert.Null( Convert.ToUShortOrNullFromObject( "-100" ) );
        Assert.Null( Convert.ToUShortOrNullFromObject( "70000" ) );
        Assert.Null( Convert.ToUShortOrNullFromObject( "abc" ) );

        // int
        Assert.Equal( (ushort)8888, Convert.ToUShortOrNullFromObject( 8888 ) );
        Assert.Null( Convert.ToUShortOrNullFromObject( -500 ) );
        Assert.Null( Convert.ToUShortOrNullFromObject( 70000 ) );

        // bool
        Assert.Equal( (ushort)1, Convert.ToUShortOrNullFromObject( true ) );
        Assert.Equal( (ushort)0, Convert.ToUShortOrNullFromObject( false ) );

        // byte / sbyte / short
        Assert.Equal( (ushort)200, Convert.ToUShortOrNullFromObject( (byte)200 ) );
        Assert.Equal( (ushort)50, Convert.ToUShortOrNullFromObject( (sbyte)50 ) );
        Assert.Null( Convert.ToUShortOrNullFromObject( (sbyte)-20 ) );
        Assert.Equal( (ushort)3000, Convert.ToUShortOrNullFromObject( (short)3000 ) );
        Assert.Null( Convert.ToUShortOrNullFromObject( (short)-100 ) );

        // uint
        Assert.Equal( (ushort)10000, Convert.ToUShortOrNullFromObject( 10000U ) );
        Assert.Null( Convert.ToUShortOrNullFromObject( 70000U ) );

        // ulong
        Assert.Equal( (ushort)12345, Convert.ToUShortOrNullFromObject( 12345UL ) );
        Assert.Null( Convert.ToUShortOrNullFromObject( 70000UL ) );

        // float
        Assert.Equal( (ushort)12345, Convert.ToUShortOrNullFromObject( 12345.99f ) );
        Assert.Null( Convert.ToUShortOrNullFromObject( -1f ) );
        Assert.Null( Convert.ToUShortOrNullFromObject( 70000f ) );

        // double
        Assert.Equal( (ushort)5000, Convert.ToUShortOrNullFromObject( 5000.99 ) );
        Assert.Null( Convert.ToUShortOrNullFromObject( 70000.5 ) );

        // decimal
        Assert.Equal( (ushort)6666, Convert.ToUShortOrNullFromObject( 6666.99m ) );
        Assert.Null( Convert.ToUShortOrNullFromObject( 70000m ) );

        // 测试枚举 TestStatus
        Assert.Equal( (ushort)0, Convert.ToUShortOrNullFromObject( TestStatus.None ) );
        Assert.Equal( (ushort)2, Convert.ToUShortOrNullFromObject( TestStatus.Success ) );
        Assert.Equal( (ushort)3, Convert.ToUShortOrNullFromObject( TestStatus.Fail ) );

        // 装箱可空类型
        Assert.Equal( (ushort)666, Convert.ToUShortOrNullFromObject( (int?)666 ) );
        Assert.Null( Convert.ToUShortOrNullFromObject( (int?)-100 ) );
        Assert.Equal( (ushort)1, Convert.ToUShortOrNullFromObject( (bool?)true ) );
        Assert.Equal( (ushort)0, Convert.ToUShortOrNullFromObject( (bool?)false ) );
    }

    #endregion

    #region ToInt

    /// <summary>
    /// 转换为32位整数
    /// </summary>
    [Fact]
    public void TestToInt() {
        object obj = 123;
        Assert.Equal( 123, Convert.ToInt( obj ) );
        Assert.Equal( 0, Convert.ToInt<string>( null ) );
        Assert.Equal( 0, Convert.ToInt( "" ) );
        Assert.Equal( 0, Convert.ToInt( "abc" ) );
        Assert.Equal( 123, Convert.ToInt( "123" ) );
        Assert.Equal( 123, Convert.ToInt( 123.45 ) );
    }

    /// <summary>
    /// 转换为32位整数
    /// </summary>
    [Fact]
    public void TestToInt32() {
        Assert.Equal( 123, Convert.ToInt32( "123" ) );
    }

    #endregion

    #region ToIntOrNull

    /// <summary>
    /// 转换为可空整数
    /// </summary>
    [Fact]
    public void TestToIntOrNull() {
        //空值和无效值
        Assert.Null( Convert.ToIntOrNull<string>( null ) );
        Assert.Null( Convert.ToIntOrNull( "" ) );
        Assert.Null( Convert.ToIntOrNull( "1A" ) );
        Assert.Null( Convert.ToIntOrNull( "   " ) );
        Assert.Null( Convert.ToIntOrNull( "\t" ) );
        Assert.Null( Convert.ToIntOrNull( "\n" ) );
        Assert.Null( Convert.ToIntOrNull( "abc123" ) );
        Assert.Null( Convert.ToIntOrNull( "123abc" ) );
        Assert.Null( Convert.ToIntOrNull( "1e10" ) );
        Assert.Null( Convert.ToIntOrNull( "2147483648" ) );
        Assert.Null( Convert.ToIntOrNull( "-2147483649" ) );

        //从字符串转换
        Assert.Equal( 0, Convert.ToIntOrNull( "0" ) );
        Assert.Equal( 1, Convert.ToIntOrNull( "1" ) );
        Assert.Equal( -123, Convert.ToIntOrNull( "-123" ) );
        Assert.Equal( 123, Convert.ToIntOrNull( "   123   " ) );
        Assert.Equal( 123, Convert.ToIntOrNull( "+123" ) );
        Assert.Equal( 123, Convert.ToIntOrNull( "00123" ) );
        Assert.Equal( 123, Convert.ToIntOrNull( "0x7B" ) );

        //从数值类型转换
        Assert.Equal( 123, Convert.ToIntOrNull( 123 ) );
        Assert.Equal( 123, Convert.ToIntOrNull( 123.45 ) );
        Assert.Equal( 123, Convert.ToIntOrNull( 123.45f ) );
        Assert.Equal( 123, Convert.ToIntOrNull( 123.45m ) );
        Assert.Equal( 123, Convert.ToIntOrNull( 123L ) );
        Assert.Equal( 123, Convert.ToIntOrNull( (short)123 ) );
        Assert.Equal( 1, Convert.ToIntOrNull( true ) );
        Assert.Equal( 0, Convert.ToIntOrNull( false ) );
        Assert.Equal( 1, Convert.ToIntOrNull( 1.9999999 ) );

        //从字节数组转换
        byte[] bytes = { 0x01, 0x00, 0x00, 0x00 };
        Assert.Equal( 1, Convert.ToIntOrNull( bytes ) );
        byte[] bytes2 = { 0x01, 0x00, 0x00, 0x00, 0x00 };
        Assert.Equal( 1, Convert.ToIntOrNull( bytes2 ) );
        byte[] bytes3 = { 0x01, 0x00 };
        Assert.Null( Convert.ToIntOrNull( bytes3 ) );
    }

    /// <summary>
    /// 转换为可空32位有符号整数
    /// </summary>
    [Fact]
    public void TestToInt32OrNull() {
        // 空值、无效字符串场景
        Assert.Null( Convert.ToInt32OrNull<string>( null ) );
        Assert.Null( Convert.ToInt32OrNull( "" ) );
        Assert.Null( Convert.ToInt32OrNull( "   " ) );
        Assert.Null( Convert.ToInt32OrNull( "abc" ) );
        Assert.Null( Convert.ToInt32OrNull( "12A3" ) );
        Assert.Null( Convert.ToInt32OrNull( "2147483648" ) );
        Assert.Null( Convert.ToInt32OrNull( "-2147483649" ) );
        Assert.Null( Convert.ToInt32OrNull( "0x" ) );

        // 合法数字字符串
        Assert.Equal( 0, Convert.ToInt32OrNull( "0" ) );
        Assert.Equal( 1, Convert.ToInt32OrNull( "1" ) );
        Assert.Equal( -123, Convert.ToInt32OrNull( "-123" ) );
        Assert.Equal( 123, Convert.ToInt32OrNull( "   123  " ) );
        Assert.Equal( 123, Convert.ToInt32OrNull( "123.45" ) );
        Assert.Equal( 123, Convert.ToInt32OrNull( "+123" ) );
        Assert.Equal( 123, Convert.ToInt32OrNull( "00123" ) );
        Assert.Equal( 255, Convert.ToInt32OrNull( "0xFF" ) );
        Assert.Equal( int.MinValue, Convert.ToInt32OrNull( "-2147483648" ) );
        Assert.Equal( int.MaxValue, Convert.ToInt32OrNull( "2147483647" ) );

        // bool / bool?
        bool? nullBool = null;
        Assert.Null( Convert.ToInt32OrNull( nullBool ) );
        Assert.Equal( 1, Convert.ToInt32OrNull( true ) );
        Assert.Equal( 0, Convert.ToInt32OrNull( false ) );

        // byte / byte?
        byte? nullByte = null;
        Assert.Null( Convert.ToInt32OrNull( nullByte ) );
        Assert.Equal( 0, Convert.ToInt32OrNull( (byte)0 ) );
        Assert.Equal( 255, Convert.ToInt32OrNull( (byte)255 ) );

        // sbyte / sbyte?
        sbyte? nullSByte = null;
        Assert.Null( Convert.ToInt32OrNull( nullSByte ) );
        Assert.Equal( -128, Convert.ToInt32OrNull( (sbyte)-128 ) );
        Assert.Equal( 127, Convert.ToInt32OrNull( (sbyte)127 ) );

        // short / short?
        short? nullShort = null;
        Assert.Null( Convert.ToInt32OrNull( nullShort ) );
        Assert.Equal( -32768, Convert.ToInt32OrNull( (short)-32768 ) );
        Assert.Equal( 32767, Convert.ToInt32OrNull( (short)32767 ) );

        // ushort / ushort?
        ushort? nullUShort = null;
        Assert.Null( Convert.ToInt32OrNull( nullUShort ) );
        Assert.Equal( 0, Convert.ToInt32OrNull( (ushort)0 ) );
        Assert.Equal( 32767, Convert.ToInt32OrNull( (ushort)32767 ) );

        // int / int?
        int? nullInt = null;
        Assert.Null( Convert.ToInt32OrNull( nullInt ) );
        Assert.Equal( int.MinValue, Convert.ToInt32OrNull( int.MinValue ) );
        Assert.Equal( int.MaxValue, Convert.ToInt32OrNull( int.MaxValue ) );

        // uint / uint?
        uint? nullUInt = null;
        Assert.Null( Convert.ToInt32OrNull( nullUInt ) );
        Assert.Equal( 100000, Convert.ToInt32OrNull( 100000U ) );
        Assert.Null( Convert.ToInt32OrNull( 3000000000U ) );

        // long / long?
        long? nullLong = null;
        Assert.Null( Convert.ToInt32OrNull( nullLong ) );
        Assert.Equal( int.MinValue, Convert.ToInt32OrNull( -2147483648L ) );
        Assert.Equal( int.MaxValue, Convert.ToInt32OrNull( 2147483647L ) );
        Assert.Null( Convert.ToInt32OrNull( 2147483648L ) );
        Assert.Null( Convert.ToInt32OrNull( -2147483649L ) );

        // ulong / ulong?
        ulong? nullULong = null;
        Assert.Null( Convert.ToInt32OrNull( nullULong ) );
        Assert.Equal( 100000, Convert.ToInt32OrNull( 100000UL ) );
        Assert.Null( Convert.ToInt32OrNull( 3000000000UL ) );

        // float / float? 截断小数
        float? nullFloat = null;
        Assert.Null( Convert.ToInt32OrNull( nullFloat ) );
        Assert.Equal( 123, Convert.ToInt32OrNull( 123.99f ) );
        Assert.Equal( -128, Convert.ToInt32OrNull( -128.99f ) );
        Assert.Null( Convert.ToInt32OrNull( 2147483649d ) );

        // double / double?
        double? nullDouble = null;
        Assert.Null( Convert.ToInt32OrNull( nullDouble ) );
        Assert.Equal( 50000, Convert.ToInt32OrNull( 50000.99d ) );
        Assert.Equal( int.MinValue, Convert.ToInt32OrNull( -2147483648.99d ) );
        Assert.Null( Convert.ToInt32OrNull( 2147483648d ) );

        // decimal / decimal?
        decimal? nullDec = null;
        Assert.Null( Convert.ToInt32OrNull( nullDec ) );
        Assert.Equal( 22222, Convert.ToInt32OrNull( 22222.99m ) );
        Assert.Equal( int.MaxValue, Convert.ToInt32OrNull( 2147483647.99m ) );
        Assert.Null( Convert.ToInt32OrNull( 2147483648m ) );

        // ReadOnlySpan<char>
        ReadOnlySpan<char> spanMin = "-2147483648".AsSpan();
        ReadOnlySpan<char> spanMax = "2147483647".AsSpan();
        ReadOnlySpan<char> spanHex = "0x7FFFFFFF".AsSpan();
        Assert.Equal( int.MinValue, Convert.ToInt32OrNull( spanMin ) );
        Assert.Equal( int.MaxValue, Convert.ToInt32OrNull( spanMax ) );
        Assert.Equal( int.MaxValue, Convert.ToInt32OrNull( spanHex ) );

        // byte[] 小端序4字节读取
        byte[] nullArr = null;
        byte[] emptyArr = Array.Empty<byte>();
        byte[] zeroArr = new byte[] { 0x00, 0x00, 0x00, 0x00 };
        byte[] maxArr = new byte[] { 0xFF, 0xFF, 0xFF, 0x7F };
        byte[] minArr = new byte[] { 0x00, 0x00, 0x00, 0x80 };
        Assert.Null( Convert.ToInt32OrNull( nullArr ) );
        Assert.Null( Convert.ToInt32OrNull( emptyArr ) );
        Assert.Equal( 0, Convert.ToInt32OrNull( zeroArr ) );
        Assert.Equal( int.MaxValue, Convert.ToInt32OrNull( maxArr ) );
        Assert.Equal( int.MinValue, Convert.ToInt32OrNull( minArr ) );

        // ReadOnlySpan<byte>
        ReadOnlySpan<byte> spanEmptyByte = Array.Empty<byte>().AsSpan();
        ReadOnlySpan<byte> spanMaxByte = new byte[] { 0xFF, 0xFF, 0xFF, 0x7F }.AsSpan();
        ReadOnlySpan<byte> spanMinByte = new byte[] { 0x00, 0x00, 0x00, 0x80 }.AsSpan();
        Assert.Null( Convert.ToInt32OrNull( spanEmptyByte ) );
        Assert.Equal( int.MaxValue, Convert.ToInt32OrNull( spanMaxByte ) );
        Assert.Equal( int.MinValue, Convert.ToInt32OrNull( spanMinByte ) );

        // ToInt32 / ToInt 别名一致性校验
        Assert.Equal( Convert.ToInt32( (short)-128 ), Convert.ToInt( (short)-128 ) );
        Assert.Equal( Convert.ToInt32( "2147483647" ), Convert.ToInt( "2147483647" ) );
        Assert.Equal( Convert.ToInt32( spanMaxByte ), Convert.ToInt( spanMaxByte ) );
    }

    #endregion

    #region ToIntOrNullFromObject

    /// <summary>
    /// 测试转换为可空32位有符号整数 - object
    /// </summary>
    [Fact]
    public void TestToIntOrNullFromObject() {
        //null
        Assert.Null( Convert.ToIntOrNullFromObject( null ) );
        Assert.Null( Convert.ToIntOrNullFromObject( new object() ) );

        // int
        Assert.Equal( 123, Convert.ToIntOrNullFromObject( 123 ) );

        // string
        Assert.Equal( 456, Convert.ToIntOrNullFromObject( "456" ) );
        Assert.Null( Convert.ToIntOrNullFromObject( "abc" ) );

        // long
        Assert.Equal( 9999, Convert.ToIntOrNullFromObject( 9999L ) );
        Assert.Null( Convert.ToIntOrNullFromObject( long.MaxValue ) );

        // bool
        Assert.Equal( 1, Convert.ToIntOrNullFromObject( true ) );
        Assert.Equal( 0, Convert.ToIntOrNullFromObject( false ) );

        // char
        Assert.Equal( 65, Convert.ToIntOrNullFromObject( 'A' ) );

        // byte / sbyte / short / ushort
        Assert.Equal( 200, Convert.ToIntOrNullFromObject( (byte)200 ) );
        Assert.Equal( -50, Convert.ToIntOrNullFromObject( (sbyte)-50 ) );
        Assert.Equal( -1000, Convert.ToIntOrNullFromObject( (short)-1000 ) );
        Assert.Equal( 50000, Convert.ToIntOrNullFromObject( (ushort)50000 ) );

        // uint
        Assert.Equal( 100000, Convert.ToIntOrNullFromObject( 100000U ) );
        Assert.Null( Convert.ToIntOrNullFromObject( uint.MaxValue ) );

        // ulong
        Assert.Equal( 12345, Convert.ToIntOrNullFromObject( 12345UL ) );
        Assert.Null( Convert.ToIntOrNullFromObject( ulong.MaxValue ) );

        // float
        Assert.Equal( 123, Convert.ToIntOrNullFromObject( 123.99f ) );
        Assert.Null( Convert.ToIntOrNullFromObject( float.MaxValue ) );

        // double
        Assert.Equal( 456, Convert.ToIntOrNullFromObject( 456.123 ) );

        // decimal
        Assert.Equal( 789, Convert.ToIntOrNullFromObject( 789.99m ) );

        // 测试枚举 TestStatus
        Assert.Equal( 0, Convert.ToIntOrNullFromObject( TestStatus.None ) );
        Assert.Equal( 2, Convert.ToIntOrNullFromObject( TestStatus.Success ) );
        Assert.Equal( 3, Convert.ToIntOrNullFromObject( TestStatus.Fail ) );

        // 装箱可空类型
        Assert.Equal( 888, Convert.ToIntOrNullFromObject( (int?)888 ) );
        Assert.Equal( 1, Convert.ToIntOrNullFromObject( (bool?)true ) );
    } 

    #endregion

    #region ToUInt

    /// <summary>
    /// 转换为无符号32位整数
    /// </summary>
    [Fact]
    public void TestToUInt() {
        Assert.Equal( 0U, Convert.ToUInt<string>( null ) );
        Assert.Equal( 0U, Convert.ToUInt( "" ) );
        Assert.Equal( 0U, Convert.ToUInt( "abc" ) );
        Assert.Equal( 123U, Convert.ToUInt( "123" ) );
        Assert.Equal( 123U, Convert.ToUInt( 123.45 ) );
        Assert.Equal( 4294967295U, Convert.ToUInt( "4294967295" ) );
    }

    /// <summary>
    /// 转换为无符号32位整数
    /// </summary>
    [Fact]
    public void TestToUInt32() {
        Assert.Equal( 123U, Convert.ToUInt32( "123" ) );
        Assert.Equal( 0U, Convert.ToUInt32<string>( null ) );
        Assert.Equal( 0U, Convert.ToUInt32( "abc" ) );
        Assert.Equal( 4294967295U, Convert.ToUInt32( "4294967295" ) );
    }

    #endregion

    #region ToUIntOrNull

    /// <summary>
    /// 测试转换为无符号32位可空整数
    /// </summary>
    [Fact]
    public void TestToUIntOrNull() {
        // 空值和无效值
        Assert.Null( Convert.ToUIntOrNull<string>( null ) );
        Assert.Null( Convert.ToUIntOrNull( "" ) );
        Assert.Null( Convert.ToUIntOrNull( "1A" ) );
        Assert.Null( Convert.ToUIntOrNull( "   " ) );
        Assert.Null( Convert.ToUIntOrNull( "abc123" ) );
        Assert.Null( Convert.ToUIntOrNull( "123abc" ) );
        Assert.Null( Convert.ToUIntOrNull( "-1" ) );
        Assert.Null( Convert.ToUIntOrNull( -1 ) );
        Assert.Null( Convert.ToUIntOrNull( "4294967296" ) );
        Assert.Null( Convert.ToUIntOrNull( "1e10" ) );

        // 从字符串转换
        Assert.Equal( 0U, Convert.ToUIntOrNull( "0" ) );
        Assert.Equal( 1U, Convert.ToUIntOrNull( "1" ) );
        Assert.Equal( 123U, Convert.ToUIntOrNull( "123" ) );
        Assert.Equal( 123U, Convert.ToUIntOrNull( "   123   " ) );
        Assert.Equal( 123U, Convert.ToUIntOrNull( "+123" ) );
        Assert.Equal( 123U, Convert.ToUIntOrNull( "00123" ) );
        Assert.Equal( 123U, Convert.ToUIntOrNull( "0x7B" ) );
        Assert.Equal( 4294967295U, Convert.ToUIntOrNull( "4294967295" ) );

        // 从数值类型转换
        Assert.Equal( 123U, Convert.ToUIntOrNull( 123 ) );
        Assert.Equal( 123U, Convert.ToUIntOrNull( 123.45 ) );
        Assert.Equal( 123U, Convert.ToUIntOrNull( 123.45f ) );
        Assert.Equal( 123U, Convert.ToUIntOrNull( 123.45m ) );
        Assert.Equal( 123U, Convert.ToUIntOrNull( 123L ) );
        Assert.Equal( 123U, Convert.ToUIntOrNull( (short)123 ) );
        Assert.Equal( 1U, Convert.ToUIntOrNull( true ) );
        Assert.Equal( 0U, Convert.ToUIntOrNull( false ) );
        Assert.Equal( 1778019U, Convert.ToUIntOrNull( "1778019.78" ) );
        Assert.Equal( 1778019U, Convert.ToUIntOrNull( "1778019.7801684" ) );
        Assert.Equal( 1U, Convert.ToUIntOrNull( 1.9999999 ) );

        // 从字节数组转换
        byte[] bytes = { 0x01, 0x00, 0x00, 0x00 };
        Assert.Equal( 1U, Convert.ToUIntOrNull( bytes ) );
        byte[] shortBytes = { 0x01, 0x00 };
        Assert.Null( Convert.ToUIntOrNull( shortBytes ) );
    }

    /// <summary>
    /// 测试转换为无符号32位可空整数
    /// </summary>
    [Fact]
    public void TestToUInt32OrNull() {
        //空值、非法字符串
        Assert.Null( Convert.ToUInt32OrNull<string>( null ) );
        Assert.Null( Convert.ToUInt32OrNull( "" ) );
        Assert.Null( Convert.ToUInt32OrNull( "   " ) );
        Assert.Null( Convert.ToUInt32OrNull( "abc" ) );
        Assert.Null( Convert.ToUInt32OrNull( "12A3" ) );
        Assert.Null( Convert.ToUInt32OrNull( "4294967296" ) );
        Assert.Null( Convert.ToUInt32OrNull( "-1" ) );
        Assert.Null( Convert.ToUInt32OrNull( "123E+0" ) );
        Assert.Null( Convert.ToUInt32OrNull( "0x" ) );
        //合法十进制、十六进制字符串
        Assert.Equal( 0U, Convert.ToUInt32OrNull( "0" ) );
        Assert.Equal( 1U, Convert.ToUInt32OrNull( "1" ) );
        Assert.Equal( 123U, Convert.ToUInt32OrNull( "   123   " ) );
        Assert.Equal( 123U, Convert.ToUInt32OrNull( "+123" ) );
        Assert.Equal( 123U, Convert.ToUInt32OrNull( "00123" ) );
        Assert.Equal( 255U, Convert.ToUInt32OrNull( "0xFF" ) );
        Assert.Equal( 123U, Convert.ToUInt32OrNull( "123.45" ) );
        Assert.Equal( uint.MaxValue, Convert.ToUInt32OrNull( "4294967295" ) );
        //bool / bool?
        bool? nullBool = null;
        Assert.Null( Convert.ToUInt32OrNull( nullBool ) );
        Assert.Equal( 1U, Convert.ToUInt32OrNull( true ) );
        Assert.Equal( 0U, Convert.ToUInt32OrNull( false ) );
        //byte / byte?
        byte? nullByte = null;
        Assert.Null( Convert.ToUInt32OrNull( nullByte ) );
        Assert.Equal( 0U, Convert.ToUInt32OrNull( (byte)0 ) );
        Assert.Equal( 255U, Convert.ToUInt32OrNull( (byte)255 ) );
        //sbyte / sbyte?
        sbyte? nullSByte = null;
        Assert.Null( Convert.ToUInt32OrNull( nullSByte ) );
        Assert.Null( Convert.ToUInt32OrNull( (sbyte)-1 ) );
        Assert.Equal( 127U, Convert.ToUInt32OrNull( (sbyte)127 ) );
        //short / short?
        short? nullShort = null;
        Assert.Null( Convert.ToUInt32OrNull( nullShort ) );
        Assert.Null( Convert.ToUInt32OrNull( (short)-32768 ) );
        Assert.Equal( 32767U, Convert.ToUInt32OrNull( (short)32767 ) );
        //ushort / ushort?
        ushort? nullUShort = null;
        Assert.Null( Convert.ToUInt32OrNull( nullUShort ) );
        Assert.Equal( 0U, Convert.ToUInt32OrNull( (ushort)0 ) );
        Assert.Equal( 65535U, Convert.ToUInt32OrNull( (ushort)65535 ) );
        //int / int?
        int? nullInt = null;
        Assert.Null( Convert.ToUInt32OrNull( nullInt ) );
        Assert.Equal( 0U, Convert.ToUInt32OrNull( 0 ) );
        Assert.Null( Convert.ToUInt32OrNull( -1 ) );
        Assert.Equal( 2147483647U, Convert.ToUInt32OrNull( 2147483647 ) );
        //uint / uint?
        uint? nullUInt = null;
        Assert.Null( Convert.ToUInt32OrNull( nullUInt ) );
        Assert.Equal( 100000U, Convert.ToUInt32OrNull( 100000U ) );
        Assert.Equal( uint.MaxValue, Convert.ToUInt32OrNull( 4294967295U ) );
        //long / long?
        long? nullLong = null;
        Assert.Null( Convert.ToUInt32OrNull( nullLong ) );
        Assert.Equal( 100000U, Convert.ToUInt32OrNull( 100000L ) );
        Assert.Equal( 2147483648U, Convert.ToUInt32OrNull( 2147483648L ) );
        Assert.Null( Convert.ToUInt32OrNull( -1L ) );
        //ulong / ulong?
        ulong? nullULong = null;
        Assert.Null( Convert.ToUInt32OrNull( nullULong ) );
        Assert.Equal( 100000U, Convert.ToUInt32OrNull( 100000UL ) );
        Assert.Equal( 3000000000U, Convert.ToUInt32OrNull( 3000000000UL ) );
        Assert.Null( Convert.ToUInt32OrNull( 5000000000UL ) );
        //float / float? 截断小数
        float? nullFloat = null;
        Assert.Null( Convert.ToUInt32OrNull( nullFloat ) );
        Assert.Equal( 1U, Convert.ToUInt32OrNull( 1.99f ) );
        Assert.Equal( 0U, Convert.ToUInt32OrNull( 0.99f ) );
        Assert.Null( Convert.ToUInt32OrNull( -1.99f ) );
        Assert.Equal( uint.MaxValue, Convert.ToUInt32OrNull( "4294967295" ) );

        //double / double?
        double? nullDouble = null;
        Assert.Null( Convert.ToUInt32OrNull( nullDouble ) );
        Assert.Equal( 100000U, Convert.ToUInt32OrNull( 100000.99d ) );
        Assert.Equal( uint.MaxValue, Convert.ToUInt32OrNull( 4294967295.99d ) );
        Assert.Null( Convert.ToUInt32OrNull( 4294967296d ) );
        Assert.Null( Convert.ToUInt32OrNull( -1.99d ) );
        //decimal / decimal?
        decimal? nullDec = null;
        Assert.Null( Convert.ToUInt32OrNull( nullDec ) );
        Assert.Equal( 22222U, Convert.ToUInt32OrNull( 22222.99m ) );
        Assert.Equal( uint.MaxValue, Convert.ToUInt32OrNull( 4294967295.99m ) );
        Assert.Null( Convert.ToUInt32OrNull( -1.99m ) );
        Assert.Null( Convert.ToUInt32OrNull( 4294967296m ) );
        //ReadOnlySpan<char>
        ReadOnlySpan<char> spanHex = "0xFFFFFFFF".AsSpan();
        ReadOnlySpan<char> spanMin = "0".AsSpan();
        ReadOnlySpan<char> spanMax = "4294967295".AsSpan();
        Assert.Equal( uint.MaxValue, Convert.ToUInt32OrNull( spanHex ) );
        Assert.Equal( 0U, Convert.ToUInt32OrNull( spanMin ) );
        Assert.Equal( uint.MaxValue, Convert.ToUInt32OrNull( spanMax ) );
        //byte[] 4字节小端
        byte[] nullArr = null;
        byte[] emptyArr = Array.Empty<byte>();
        byte[] intMaxArr = new byte[] { 0xFF, 0xFF, 0xFF, 0x7F };
        byte[] fullMaxArr = new byte[] { 0xFF, 0xFF, 0xFF, 0xFF };
        Assert.Null( Convert.ToUInt32OrNull( nullArr ) );
        Assert.Null( Convert.ToUInt32OrNull( emptyArr ) );
        Assert.Equal( (uint)int.MaxValue, Convert.ToUInt32OrNull( intMaxArr ) );
        Assert.Equal( uint.MaxValue, Convert.ToUInt32OrNull( fullMaxArr ) );
        //ReadOnlySpan<byte>
        ReadOnlySpan<byte> spanMaxByte = new byte[] { 0xFF, 0xFF, 0xFF, 0xFF }.AsSpan();
        Assert.Null( Convert.ToUInt32OrNull( Array.Empty<byte>() ) );
        Assert.Equal( uint.MaxValue, Convert.ToUInt32OrNull( spanMaxByte ) );
    }

    #endregion

    #region ToUIntOrNullFromObject

    /// <summary>
    /// 测试转换为可空32位无符号整数 - object
    /// </summary>
    [Fact]
    public void TestToUIntOrNullFromObject() {
        //null
        Assert.Null( Convert.ToUIntOrNullFromObject( null ) );
        Assert.Null( Convert.ToUIntOrNullFromObject( new object() ) );

        // uint
        Assert.Equal( 12345U, Convert.ToUIntOrNullFromObject( 12345U ) );
        Assert.Equal( uint.MinValue, Convert.ToUIntOrNullFromObject( uint.MinValue ) );
        Assert.Equal( uint.MaxValue, Convert.ToUIntOrNullFromObject( uint.MaxValue ) );

        // string
        Assert.Equal( 99999U, Convert.ToUIntOrNullFromObject( "99999" ) );
        Assert.Null( Convert.ToUIntOrNullFromObject( "-100" ) );
        Assert.Null( Convert.ToUIntOrNullFromObject( "abc" ) );

        // int
        Assert.Equal( 88888U, Convert.ToUIntOrNullFromObject( 88888 ) );
        Assert.Null( Convert.ToUIntOrNullFromObject( -500 ) );

        // bool
        Assert.Equal( 1U, Convert.ToUIntOrNullFromObject( true ) );
        Assert.Equal( 0U, Convert.ToUIntOrNullFromObject( false ) );

        // byte / sbyte / short / ushort
        Assert.Equal( 200U, Convert.ToUIntOrNullFromObject( (byte)200 ) );
        Assert.Equal( 50U, Convert.ToUIntOrNullFromObject( (sbyte)50 ) );
        Assert.Null( Convert.ToUIntOrNullFromObject( (sbyte)-20 ) );
        Assert.Equal( 3000U, Convert.ToUIntOrNullFromObject( (short)3000 ) );
        Assert.Null( Convert.ToUIntOrNullFromObject( (short)-100 ) );
        Assert.Equal( 50000U, Convert.ToUIntOrNullFromObject( (ushort)50000 ) );

        // long
        Assert.Equal( 100000U, Convert.ToUIntOrNullFromObject( 100000L ) );
        Assert.Null( Convert.ToUIntOrNullFromObject( -1000L ) );
        Assert.Null( Convert.ToUIntOrNullFromObject( long.MaxValue ) );

        // ulong
        Assert.Equal( 123456U, Convert.ToUIntOrNullFromObject( 123456UL ) );
        Assert.Null( Convert.ToUIntOrNullFromObject( ulong.MaxValue ) );

        // float
        Assert.Equal( 123456U, Convert.ToUIntOrNullFromObject( 123456.99f ) );
        Assert.Null( Convert.ToUIntOrNullFromObject( -1f ) );

        // double
        Assert.Equal( 500000U, Convert.ToUIntOrNullFromObject( 500000.99 ) );
        Assert.Null( Convert.ToUIntOrNullFromObject( -10.0 ) );

        // decimal
        Assert.Equal( 666666U, Convert.ToUIntOrNullFromObject( 666666.99m ) );
        Assert.Null( Convert.ToUIntOrNullFromObject( -100m ) );

        // 测试枚举 TestStatus
        Assert.Equal( 0U, Convert.ToUIntOrNullFromObject( TestStatus.None ) );
        Assert.Equal( 2U, Convert.ToUIntOrNullFromObject( TestStatus.Success ) );
        Assert.Equal( 3U, Convert.ToUIntOrNullFromObject( TestStatus.Fail ) );

        // 装箱可空类型
        Assert.Equal( 6666U, Convert.ToUIntOrNullFromObject( (int?)6666 ) );
        Assert.Null( Convert.ToUIntOrNullFromObject( (int?)-100 ) );
        Assert.Equal( 1U, Convert.ToUIntOrNullFromObject( (bool?)true ) );
        Assert.Equal( 0U, Convert.ToUIntOrNullFromObject( (bool?)false ) );
    }

    #endregion

    #region ToInt64

    /// <summary>
    /// 转换为64位有符号整数
    /// </summary>
    [Fact]
    public void TestToInt64() {
        Assert.Equal( 0L, Convert.ToInt64<string>( null ) );
        Assert.Equal( 0L, Convert.ToInt64( "" ) );
        Assert.Equal( 0L, Convert.ToInt64( "abc" ) );
        Assert.Equal( 123L, Convert.ToInt64( "123" ) );
        Assert.Equal( -123L, Convert.ToInt64( "-123" ) );
        Assert.Equal( 9223372036854775807L, Convert.ToInt64( "9223372036854775807" ) );
        Assert.Equal( -9223372036854775808L, Convert.ToInt64( "-9223372036854775808" ) );
    }

    /// <summary>
    /// 转换为64位有符号整数
    /// </summary>
    [Fact]
    public void TestToLong() {
        Assert.Equal( 123L, Convert.ToLong( "123" ) );
    }

    #endregion

    #region ToInt64OrNull

    /// <summary>
    /// 转换为64位可空有符号整数
    /// </summary>
    [Fact]
    public void TestToInt64OrNull() {
        // 空值和无效值
        Assert.Null( Convert.ToInt64OrNull<string>( null ) );
        Assert.Null( Convert.ToInt64OrNull( "" ) );
        Assert.Null( Convert.ToInt64OrNull( "1A" ) );
        Assert.Null( Convert.ToInt64OrNull( "   " ) );
        Assert.Null( Convert.ToInt64OrNull( "abc123" ) );
        Assert.Null( Convert.ToInt64OrNull( "9223372036854775808" ) );
        Assert.Null( Convert.ToInt64OrNull( "-9223372036854775809" ) );
        Assert.Null( Convert.ToInt64OrNull( "1e20" ) );
        Assert.Null( Convert.ToInt64OrNull( "0x" ) );

        // 从字符串转换
        Assert.Equal( 0L, Convert.ToInt64OrNull( "0" ) );
        Assert.Equal( 1L, Convert.ToInt64OrNull( "1" ) );
        Assert.Equal( 123L, Convert.ToInt64OrNull( "123" ) );
        Assert.Equal( -123L, Convert.ToInt64OrNull( "-123" ) );
        Assert.Equal( 123L, Convert.ToInt64OrNull( "   123  " ) );
        Assert.Equal( 123L, Convert.ToInt64OrNull( "+123" ) );
        Assert.Equal( 123L, Convert.ToInt64OrNull( "00123" ) );
        Assert.Equal( 123L, Convert.ToInt64OrNull( "123.45" ) );
        Assert.Equal( 123L, Convert.ToInt64OrNull( "0x7B" ) );
        Assert.Equal( 9223372036854775807L, Convert.ToInt64OrNull( "9223372036854775807" ) );
        Assert.Equal( -9223372036854775808L, Convert.ToInt64OrNull( "-9223372036854775808" ) );
        Assert.Equal( -1L, Convert.ToInt64OrNull( "0xFFFFFFFFFFFFFFFF" ) );

        // 从数值类型转换
        Assert.Equal( 123L, Convert.ToInt64OrNull( 123 ) );
        Assert.Equal( 123L, Convert.ToInt64OrNull( 123.45 ) );
        Assert.Equal( 123L, Convert.ToInt64OrNull( 123.45f ) );
        Assert.Equal( 123L, Convert.ToInt64OrNull( 123.45m ) );
        Assert.Equal( 123L, Convert.ToInt64OrNull( 123L ) );
        Assert.Equal( 123L, Convert.ToInt64OrNull( (short)123 ) );
        Assert.Equal( 1L, Convert.ToInt64OrNull( true ) );
        Assert.Equal( 0L, Convert.ToInt64OrNull( false ) );
        Assert.Equal( -123L, Convert.ToInt64OrNull( -123 ) );
        Assert.Equal( -123L, Convert.ToInt64OrNull( -123.45 ) );

        // 从字节数组转换
        byte[] bytes = { 0x01, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };
        Assert.Equal( 1L, Convert.ToInt64OrNull( bytes ) );
        byte[] shortBytes = { 0x01, 0x00 };
        Assert.Null( Convert.ToInt64OrNull( shortBytes ) );
    }

    /// <summary>
    /// 测试转换为64位有符号可空整数
    /// </summary>
    [Fact]
    public void TestToLongOrNull() {
        //空值、非法字符串
        Assert.Null( Convert.ToLongOrNull<string>( null ) );
        Assert.Null( Convert.ToLongOrNull( "" ) );
        Assert.Null( Convert.ToLongOrNull( "   " ) );
        Assert.Null( Convert.ToLongOrNull( "abc" ) );
        Assert.Null( Convert.ToLongOrNull( "12A3" ) );
        Assert.Null( Convert.ToLongOrNull( "9223372036854775808" ) );
        Assert.Null( Convert.ToLongOrNull( "123E+0" ) );
        Assert.Null( Convert.ToLongOrNull( "0x" ) );
        //合法十进制、十六进制字符串
        Assert.Equal( 0L, Convert.ToLongOrNull( "0" ) );
        Assert.Equal( 1L, Convert.ToLongOrNull( "1" ) );
        Assert.Equal( 123L, Convert.ToLongOrNull( "   123   " ) );
        Assert.Equal( 123L, Convert.ToLongOrNull( "+123" ) );
        Assert.Equal( 123L, Convert.ToLongOrNull( "00123" ) );
        Assert.Equal( 255L, Convert.ToLongOrNull( "0xFF" ) );
        Assert.Equal( 123L, Convert.ToLongOrNull( "123.45" ) );
        Assert.Equal( long.MaxValue, Convert.ToLongOrNull( "9223372036854775807" ) );
        Assert.Equal( long.MinValue, Convert.ToLongOrNull( "-9223372036854775808" ) );
        //bool / bool?
        bool? nullBool = null;
        Assert.Null( Convert.ToLongOrNull( nullBool ) );
        Assert.Equal( 1L, Convert.ToLongOrNull( true ) );
        Assert.Equal( 0L, Convert.ToLongOrNull( false ) );
        //byte / byte?
        byte? nullByte = null;
        Assert.Null( Convert.ToLongOrNull( nullByte ) );
        Assert.Equal( 0L, Convert.ToLongOrNull( (byte)0 ) );
        Assert.Equal( 255L, Convert.ToLongOrNull( (byte)255 ) );
        //sbyte / sbyte?
        sbyte? nullSByte = null;
        Assert.Null( Convert.ToLongOrNull( nullSByte ) );
        Assert.Equal( -1L, Convert.ToLongOrNull( (sbyte)-1 ) );
        Assert.Equal( 127L, Convert.ToLongOrNull( (sbyte)127 ) );
        //short / short?
        short? nullShort = null;
        Assert.Null( Convert.ToLongOrNull( nullShort ) );
        Assert.Equal( -32768L, Convert.ToLongOrNull( (short)-32768 ) );
        Assert.Equal( 32767L, Convert.ToLongOrNull( (short)32767 ) );
        //ushort / ushort?
        ushort? nullUShort = null;
        Assert.Null( Convert.ToLongOrNull( nullUShort ) );
        Assert.Equal( 0L, Convert.ToLongOrNull( (ushort)0 ) );
        Assert.Equal( 65535L, Convert.ToLongOrNull( (ushort)65535 ) );
        //int / int?
        int? nullInt = null;
        Assert.Null( Convert.ToLongOrNull( nullInt ) );
        Assert.Equal( 0L, Convert.ToLongOrNull( 0 ) );
        Assert.Equal( -1L, Convert.ToLongOrNull( -1 ) );
        Assert.Equal( 2147483647L, Convert.ToLongOrNull( 2147483647 ) );
        //uint / uint?
        uint? nullUInt = null;
        Assert.Null( Convert.ToLongOrNull( nullUInt ) );
        Assert.Equal( 100000L, Convert.ToLongOrNull( 100000U ) );
        Assert.Equal( 4294967295L, Convert.ToLongOrNull( 4294967295U ) );
        //long / long?
        long? nullLong = null;
        Assert.Null( Convert.ToLongOrNull( nullLong ) );
        Assert.Equal( 100000L, Convert.ToLongOrNull( 100000L ) );
        Assert.Equal( long.MaxValue, Convert.ToLongOrNull( long.MaxValue ) );
        Assert.Equal( long.MinValue, Convert.ToLongOrNull( long.MinValue ) );
        //ulong / ulong?
        ulong? nullULong = null;
        Assert.Null( Convert.ToLongOrNull( nullULong ) );
        Assert.Equal( 100000L, Convert.ToLongOrNull( 100000UL ) );
        Assert.Equal( 9223372036854775807L, Convert.ToLongOrNull( 9223372036854775807UL ) );
        Assert.Null( Convert.ToLongOrNull( 9223372036854775808UL ) );
        //float / float? 截断小数
        float? nullFloat = null;
        Assert.Null( Convert.ToLongOrNull( nullFloat ) );
        Assert.Equal( 1L, Convert.ToLongOrNull( 1.99f ) );
        Assert.Equal( 0L, Convert.ToLongOrNull( 0.99f ) );
        Assert.Equal( -1L, Convert.ToLongOrNull( -1.99f ) );
        //double / double?
        double? nullDouble = null;
        Assert.Null( Convert.ToLongOrNull( nullDouble ) );
        Assert.Equal( 100000L, Convert.ToLongOrNull( 100000.99d ) );
        Assert.Null( Convert.ToLongOrNull( 9223372036854775807.99d ) );
        Assert.Equal( 9223372036854774784L, Convert.ToLongOrNull( 9223372036854774784.99d ) );
        Assert.Equal( -1L, Convert.ToLongOrNull( -1.99d ) );
        //decimal / decimal?
        decimal? nullDec = null;
        Assert.Null( Convert.ToLongOrNull( nullDec ) );
        Assert.Equal( 22222L, Convert.ToLongOrNull( 22222.99m ) );
        Assert.Equal( long.MaxValue, Convert.ToLongOrNull( 9223372036854775807.99m ) );
        Assert.Null( Convert.ToLongOrNull( 9223372036854775808m ) );
        Assert.Equal( -1L, Convert.ToLongOrNull( -1.99m ) );
        //ReadOnlySpan<char>
        ReadOnlySpan<char> spanHex = "0x7FFFFFFFFFFFFFFF".AsSpan();
        ReadOnlySpan<char> spanMin = "-9223372036854775808".AsSpan();
        ReadOnlySpan<char> spanMax = "9223372036854775807".AsSpan();
        Assert.Equal( long.MaxValue, Convert.ToLongOrNull( spanHex ) );
        Assert.Equal( long.MinValue, Convert.ToLongOrNull( spanMin ) );
        Assert.Equal( long.MaxValue, Convert.ToLongOrNull( spanMax ) );
        //byte[] 8字节小端
        byte[] nullArr = null;
        byte[] emptyArr = Array.Empty<byte>();
        byte[] longMaxArr = new byte[] { 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0x7F };
        byte[] longMinArr = new byte[] { 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x80 };
        Assert.Null( Convert.ToLongOrNull( nullArr ) );
        Assert.Null( Convert.ToLongOrNull( emptyArr ) );
        Assert.Equal( long.MaxValue, Convert.ToLongOrNull( longMaxArr ) );
        Assert.Equal( long.MinValue, Convert.ToLongOrNull( longMinArr ) );
        //ReadOnlySpan<byte>
        ReadOnlySpan<byte> spanMaxByte = new byte[] { 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0x7F }.AsSpan();
        Assert.Null( Convert.ToLongOrNull( Array.Empty<byte>() ) );
        Assert.Equal( long.MaxValue, Convert.ToLongOrNull( spanMaxByte ) );
    }

    #endregion

    #region ToInt64OrNullFromObject

    /// <summary>
    /// 测试转换为可空64位有符号整数 - object
    /// </summary>
    [Fact]
    public void TestToLongOrNullFromObject() {
        //null
        Assert.Null( Convert.ToLongOrNullFromObject( null ) );
        Assert.Null( Convert.ToLongOrNullFromObject( new object() ) );

        // long
        Assert.Equal( 123456789L, Convert.ToLongOrNullFromObject( 123456789L ) );
        Assert.Equal( long.MinValue, Convert.ToLongOrNullFromObject( long.MinValue ) );
        Assert.Equal( long.MaxValue, Convert.ToLongOrNullFromObject( long.MaxValue ) );

        // string
        Assert.Equal( 9999999999L, Convert.ToLongOrNullFromObject( "9999999999" ) );
        Assert.Equal( -8888888888L, Convert.ToLongOrNullFromObject( "-8888888888" ) );
        Assert.Null( Convert.ToLongOrNullFromObject( "abc" ) );

        // int
        Assert.Equal( 88888L, Convert.ToLongOrNullFromObject( 88888 ) );
        Assert.Equal( -500L, Convert.ToLongOrNullFromObject( -500 ) );

        // bool
        Assert.Equal( 1L, Convert.ToLongOrNullFromObject( true ) );
        Assert.Equal( 0L, Convert.ToLongOrNullFromObject( false ) );

        // byte / sbyte / short / ushort / uint
        Assert.Equal( 200L, Convert.ToLongOrNullFromObject( (byte)200 ) );
        Assert.Equal( -50L, Convert.ToLongOrNullFromObject( (sbyte)-50 ) );
        Assert.Equal( -3000L, Convert.ToLongOrNullFromObject( (short)-3000 ) );
        Assert.Equal( 50000L, Convert.ToLongOrNullFromObject( (ushort)50000 ) );
        Assert.Equal( 100000L, Convert.ToLongOrNullFromObject( 100000U ) );

        // ulong
        Assert.Equal( 123456L, Convert.ToLongOrNullFromObject( 123456UL ) );
        Assert.Null( Convert.ToLongOrNullFromObject( (ulong)long.MaxValue + 1 ) );

        // float
        Assert.Equal( 123456L, Convert.ToLongOrNullFromObject( 123456.99f ) );
        Assert.Equal( -9999L, Convert.ToLongOrNullFromObject( -9999.99f ) );

        // double
        Assert.Equal( 500000L, Convert.ToLongOrNullFromObject( 500000.99 ) );
        Assert.Equal( -100000L, Convert.ToLongOrNullFromObject( -100000.99 ) );

        // decimal
        Assert.Equal( 666666L, Convert.ToLongOrNullFromObject( 666666.99m ) );
        Assert.Equal( -777777L, Convert.ToLongOrNullFromObject( -777777.99m ) );

        // 测试枚举 TestStatus
        Assert.Equal( 0L, Convert.ToLongOrNullFromObject( TestStatus.None ) );
        Assert.Equal( 2L, Convert.ToLongOrNullFromObject( TestStatus.Success ) );
        Assert.Equal( 3L, Convert.ToLongOrNullFromObject( TestStatus.Fail ) );

        // 装箱可空类型
        Assert.Equal( 6666L, Convert.ToLongOrNullFromObject( (int?)6666 ) );
        Assert.Equal( -100L, Convert.ToLongOrNullFromObject( (int?)-100 ) );
        Assert.Equal( 1L, Convert.ToLongOrNullFromObject( (bool?)true ) );
        Assert.Equal( 0L, Convert.ToLongOrNullFromObject( (bool?)false ) );
    }

    #endregion

    #region ToUInt64

    /// <summary>
    /// 转换为无符号64位整数
    /// </summary>
    [Fact]
    public void TestToUInt64() {
        Assert.Equal( 0UL, Convert.ToUInt64<string>( null ) );
        Assert.Equal( 0UL, Convert.ToUInt64( "" ) );
        Assert.Equal( 0UL, Convert.ToUInt64( "abc" ) );
        Assert.Equal( 123UL, Convert.ToUInt64( "123" ) );
        Assert.Equal( 18446744073709551615UL, Convert.ToUInt64( "18446744073709551615" ) );
    }

    /// <summary>
    /// 转换为无符号64位整数
    /// </summary>
    [Fact]
    public void TestToULong() {
        Assert.Equal( 123UL, Convert.ToULong( "123" ) );
    }

    #endregion

    #region ToUInt64OrNull

    /// <summary>
    /// 转换为无符号64位可空整数
    /// </summary>
    [Fact]
    public void TestToUInt64OrNull() {
        // 空值和无效值
        Assert.Null( Convert.ToUInt64OrNull<string>( null ) );
        Assert.Null( Convert.ToUInt64OrNull( "" ) );
        Assert.Null( Convert.ToUInt64OrNull( "1A" ) );
        Assert.Null( Convert.ToUInt64OrNull( "   " ) );
        Assert.Null( Convert.ToUInt64OrNull( "abc123" ) );
        Assert.Null( Convert.ToUInt64OrNull( "18446744073709551616" ) );
        Assert.Null( Convert.ToUInt64OrNull( "-1" ) );
        Assert.Null( Convert.ToUInt64OrNull( -1 ) );
        Assert.Null( Convert.ToUInt64OrNull( "1e20" ) );
        Assert.Null( Convert.ToUInt64OrNull( "0x" ) );

        // 从字符串转换
        Assert.Equal( 0UL, Convert.ToUInt64OrNull( "0" ) );
        Assert.Equal( 1UL, Convert.ToUInt64OrNull( "1" ) );
        Assert.Equal( 123UL, Convert.ToUInt64OrNull( "123" ) );
        Assert.Equal( 123UL, Convert.ToUInt64OrNull( "   123  " ) );
        Assert.Equal( 123UL, Convert.ToUInt64OrNull( "+123" ) );
        Assert.Equal( 123UL, Convert.ToUInt64OrNull( "00123" ) );
        Assert.Equal( 123UL, Convert.ToUInt64OrNull( "123.45" ) );
        Assert.Equal( 123UL, Convert.ToUInt64OrNull( "0x7B" ) );
        Assert.Equal( 18446744073709551615UL, Convert.ToUInt64OrNull( "18446744073709551615" ) );
        Assert.Equal( 18446744073709551615UL, Convert.ToUInt64OrNull( "0xFFFFFFFFFFFFFFFF" ) );

        // 从数值类型转换
        Assert.Equal( 123UL, Convert.ToUInt64OrNull( 123 ) );
        Assert.Equal( 123UL, Convert.ToUInt64OrNull( 123.45 ) );
        Assert.Equal( 123UL, Convert.ToUInt64OrNull( 123.45f ) );
        Assert.Equal( 123UL, Convert.ToUInt64OrNull( 123.45m ) );
        Assert.Equal( 123UL, Convert.ToUInt64OrNull( 123L ) );
        Assert.Equal( 123UL, Convert.ToUInt64OrNull( (short)123 ) );
        Assert.Equal( 1UL, Convert.ToUInt64OrNull( true ) );
        Assert.Equal( 0UL, Convert.ToUInt64OrNull( false ) );

        // 从字节数组转换
        byte[] bytes = { 0x01, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };
        Assert.Equal( 1UL, Convert.ToUInt64OrNull( bytes ) );
        byte[] shortBytes = { 0x01, 0x00 };
        Assert.Null( Convert.ToUInt64OrNull( shortBytes ) );
    }

    /// <summary>
    /// 测试转换为64位无符号可空整数
    /// </summary>
    [Fact]
    public void TestToULongOrNull() {
        //空值、非法字符串
        Assert.Null( Convert.ToULongOrNull<string>( null ) );
        Assert.Null( Convert.ToULongOrNull( "" ) );
        Assert.Null( Convert.ToULongOrNull( "   " ) );
        Assert.Null( Convert.ToULongOrNull( "abc" ) );
        Assert.Null( Convert.ToULongOrNull( "12A3" ) );
        Assert.Null( Convert.ToULongOrNull( "18446744073709551616" ) );
        Assert.Null( Convert.ToULongOrNull( "-1" ) );
        Assert.Null( Convert.ToULongOrNull( "123E+0" ) );
        Assert.Null( Convert.ToULongOrNull( "0x" ) );
        //合法十进制、十六进制字符串
        Assert.Equal( 0UL, Convert.ToULongOrNull( "0" ) );
        Assert.Equal( 1UL, Convert.ToULongOrNull( "1" ) );
        Assert.Equal( 123UL, Convert.ToULongOrNull( "   123   " ) );
        Assert.Equal( 123UL, Convert.ToULongOrNull( "+123" ) );
        Assert.Equal( 123UL, Convert.ToULongOrNull( "00123" ) );
        Assert.Equal( 255UL, Convert.ToULongOrNull( "0xFF" ) );
        Assert.Equal( 123UL, Convert.ToULongOrNull( "123.45" ) );
        Assert.Equal( ulong.MaxValue, Convert.ToULongOrNull( "18446744073709551615" ) );
        //bool / bool?
        bool? nullBool = null;
        Assert.Null( Convert.ToULongOrNull( nullBool ) );
        Assert.Equal( 1UL, Convert.ToULongOrNull( true ) );
        Assert.Equal( 0UL, Convert.ToULongOrNull( false ) );
        //byte / byte?
        byte? nullByte = null;
        Assert.Null( Convert.ToULongOrNull( nullByte ) );
        Assert.Equal( 0UL, Convert.ToULongOrNull( (byte)0 ) );
        Assert.Equal( 255UL, Convert.ToULongOrNull( (byte)255 ) );
        //sbyte / sbyte?
        sbyte? nullSByte = null;
        Assert.Null( Convert.ToULongOrNull( nullSByte ) );
        Assert.Null( Convert.ToULongOrNull( (sbyte)-1 ) );
        Assert.Equal( 127UL, Convert.ToULongOrNull( (sbyte)127 ) );
        //short / short?
        short? nullShort = null;
        Assert.Null( Convert.ToULongOrNull( nullShort ) );
        Assert.Null( Convert.ToULongOrNull( (short)-32768 ) );
        Assert.Equal( 32767UL, Convert.ToULongOrNull( (short)32767 ) );
        //ushort / ushort?
        ushort? nullUShort = null;
        Assert.Null( Convert.ToULongOrNull( nullUShort ) );
        Assert.Equal( 0UL, Convert.ToULongOrNull( (ushort)0 ) );
        Assert.Equal( 65535UL, Convert.ToULongOrNull( (ushort)65535 ) );
        //int / int?
        int? nullInt = null;
        Assert.Null( Convert.ToULongOrNull( nullInt ) );
        Assert.Equal( 0UL, Convert.ToULongOrNull( 0 ) );
        Assert.Null( Convert.ToULongOrNull( -1 ) );
        Assert.Equal( 2147483647UL, Convert.ToULongOrNull( 2147483647 ) );
        //uint / uint?
        uint? nullUInt = null;
        Assert.Null( Convert.ToULongOrNull( nullUInt ) );
        Assert.Equal( 100000UL, Convert.ToULongOrNull( 100000U ) );
        Assert.Equal( uint.MaxValue, Convert.ToULongOrNull( 4294967295U ) );
        //long / long?
        long? nullLong = null;
        Assert.Null( Convert.ToULongOrNull( nullLong ) );
        Assert.Equal( 100000UL, Convert.ToULongOrNull( 100000L ) );
        Assert.Equal( 9223372036854775807UL, Convert.ToULongOrNull( 9223372036854775807L ) );
        Assert.Null( Convert.ToULongOrNull( -1L ) );
        //ulong / ulong?
        ulong? nullULong = null;
        Assert.Null( Convert.ToULongOrNull( nullULong ) );
        Assert.Equal( 100000UL, Convert.ToULongOrNull( 100000UL ) );
        Assert.Equal( ulong.MaxValue, Convert.ToULongOrNull( 18446744073709551615UL ) );
        //float / float? 截断小数
        float? nullFloat = null;
        Assert.Null( Convert.ToULongOrNull( nullFloat ) );
        Assert.Equal( 1UL, Convert.ToULongOrNull( 1.99f ) );
        Assert.Equal( 0UL, Convert.ToULongOrNull( 0.99f ) );
        Assert.Null( Convert.ToULongOrNull( -1.99f ) );
        //double / double?
        double? nullDouble = null;
        Assert.Null( Convert.ToULongOrNull( nullDouble ) );
        Assert.Equal( 100000UL, Convert.ToULongOrNull( 100000.99d ) );
        Assert.Null( Convert.ToULongOrNull( 18446744073709551615.99d ) );
        Assert.Equal( 18446744073709549568UL, Convert.ToULongOrNull( 18446744073709549568d ) );
        Assert.Null( Convert.ToULongOrNull( -1.99d ) );
        //decimal / decimal?
        decimal? nullDec = null;
        Assert.Null( Convert.ToULongOrNull( nullDec ) );
        Assert.Equal( 22222UL, Convert.ToULongOrNull( 22222.99m ) );
        Assert.Equal( ulong.MaxValue, Convert.ToULongOrNull( 18446744073709551615.99m ) );
        Assert.Null( Convert.ToULongOrNull( -1.99m ) );
        Assert.Null( Convert.ToULongOrNull( 18446744073709551616m ) );
        //ReadOnlySpan<char>
        ReadOnlySpan<char> spanHex = "0xFFFFFFFFFFFFFFFF".AsSpan();
        ReadOnlySpan<char> spanMin = "0".AsSpan();
        ReadOnlySpan<char> spanMax = "18446744073709551615".AsSpan();
        Assert.Equal( ulong.MaxValue, Convert.ToULongOrNull( spanHex ) );
        Assert.Equal( 0UL, Convert.ToULongOrNull( spanMin ) );
        Assert.Equal( ulong.MaxValue, Convert.ToULongOrNull( spanMax ) );
        //byte[] 8字节小端
        byte[] nullArr = null;
        byte[] emptyArr = Array.Empty<byte>();
        byte[] ulongMaxArr = new byte[] { 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF };
        Assert.Null( Convert.ToULongOrNull( nullArr ) );
        Assert.Null( Convert.ToULongOrNull( emptyArr ) );
        Assert.Equal( ulong.MaxValue, Convert.ToULongOrNull( ulongMaxArr ) );
        //ReadOnlySpan<byte>
        ReadOnlySpan<byte> spanMaxByte = new byte[] { 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF }.AsSpan();
        Assert.Null( Convert.ToULongOrNull( Array.Empty<byte>() ) );
        Assert.Equal( ulong.MaxValue, Convert.ToULongOrNull( spanMaxByte ) );
    }

    #endregion

    #region ToUInt64OrNullFromObject

    /// <summary>
    /// 测试转换为可空64位无符号整数 - object
    /// </summary>
    [Fact]
    public void TestToULongOrNullFromObject() {
        //null
        Assert.Null( Convert.ToULongOrNullFromObject( null ) );
        Assert.Null( Convert.ToULongOrNullFromObject( new object() ) );

        // ulong
        Assert.Equal( 123456789UL, Convert.ToULongOrNullFromObject( 123456789UL ) );
        Assert.Equal( ulong.MinValue, Convert.ToULongOrNullFromObject( ulong.MinValue ) );
        Assert.Equal( ulong.MaxValue, Convert.ToULongOrNullFromObject( ulong.MaxValue ) );

        // string
        Assert.Equal( 9999999999UL, Convert.ToULongOrNullFromObject( "9999999999" ) );
        Assert.Null( Convert.ToULongOrNullFromObject( "-123" ) );
        Assert.Null( Convert.ToULongOrNullFromObject( "abc" ) );

        // int
        Assert.Equal( 88888UL, Convert.ToULongOrNullFromObject( 88888 ) );
        Assert.Null( Convert.ToULongOrNullFromObject( -500 ) );

        // bool
        Assert.Equal( 1UL, Convert.ToULongOrNullFromObject( true ) );
        Assert.Equal( 0UL, Convert.ToULongOrNullFromObject( false ) );

        // byte / sbyte / short / ushort / uint
        Assert.Equal( 200UL, Convert.ToULongOrNullFromObject( (byte)200 ) );
        Assert.Equal( 50UL, Convert.ToULongOrNullFromObject( (sbyte)50 ) );
        Assert.Null( Convert.ToULongOrNullFromObject( (sbyte)-20 ) );
        Assert.Equal( 3000UL, Convert.ToULongOrNullFromObject( (short)3000 ) );
        Assert.Null( Convert.ToULongOrNullFromObject( (short)-100 ) );
        Assert.Equal( 50000UL, Convert.ToULongOrNullFromObject( (ushort)50000 ) );
        Assert.Equal( 100000UL, Convert.ToULongOrNullFromObject( 100000U ) );

        // long
        Assert.Equal( 100000UL, Convert.ToULongOrNullFromObject( 100000L ) );
        Assert.Null( Convert.ToULongOrNullFromObject( -1000L ) );

        // float
        Assert.Equal( 123456UL, Convert.ToULongOrNullFromObject( 123456.99f ) );
        Assert.Null( Convert.ToULongOrNullFromObject( -1f ) );

        // double
        Assert.Equal( 500000UL, Convert.ToULongOrNullFromObject( 500000.99 ) );
        Assert.Null( Convert.ToULongOrNullFromObject( -10.0 ) );

        // decimal
        Assert.Equal( 666666UL, Convert.ToULongOrNullFromObject( 666666.99m ) );
        Assert.Null( Convert.ToULongOrNullFromObject( -100m ) );

        // 测试枚举 TestStatus
        Assert.Equal( 0UL, Convert.ToULongOrNullFromObject( TestStatus.None ) );
        Assert.Equal( 2UL, Convert.ToULongOrNullFromObject( TestStatus.Success ) );
        Assert.Equal( 3UL, Convert.ToULongOrNullFromObject( TestStatus.Fail ) );

        // 装箱可空类型
        Assert.Equal( 6666UL, Convert.ToULongOrNullFromObject( (int?)6666 ) );
        Assert.Null( Convert.ToULongOrNullFromObject( (int?)-100 ) );
        Assert.Equal( 1UL, Convert.ToULongOrNullFromObject( (bool?)true ) );
        Assert.Equal( 0UL, Convert.ToULongOrNullFromObject( (bool?)false ) );
    }

    #endregion

    #region ToSingle

    /// <summary>
    /// 转换为32位浮点数
    /// </summary>
    [Fact]
    public void TestToSingle() {
        Assert.Equal( 0f, Convert.ToSingle<string>( null ) );
        Assert.Equal( 0f, Convert.ToSingle( "" ) );
        Assert.Equal( 0f, Convert.ToSingle( "abc" ) );
        Assert.Equal( 123.45f, Convert.ToSingle( "123.45" ) );
        Assert.Equal( 123.45f, Convert.ToSingle( 123.45 ) );
    }

    /// <summary>
    /// 转换为32位浮点数
    /// </summary>
    [Fact]
    public void TestToFloat() {
        Assert.Equal( 123.45f, Convert.ToFloat( "123.45" ) );
    }

    #endregion

    #region ToSingleOrNull

    /// <summary>
    /// 转换为32位可空浮点数
    /// </summary>
    [Fact]
    public void TestToSingleOrNull() {
        // 空值和无效值
        Assert.Null( Convert.ToSingleOrNull<string>( null ) );
        Assert.Null( Convert.ToSingleOrNull( "" ) );
        Assert.Null( Convert.ToSingleOrNull( "1A" ) );
        Assert.Null( Convert.ToSingleOrNull( "   " ) );
        Assert.Null( Convert.ToSingleOrNull( "\t" ) );
        Assert.Null( Convert.ToSingleOrNull( "\n" ) );
        Assert.Null( Convert.ToSingleOrNull( "abc123" ) );
        Assert.Null( Convert.ToSingleOrNull( "123abc" ) );

        // 从字符串转换
        Assert.Equal( 0f, Convert.ToSingleOrNull( "0" ) );
        Assert.Equal( 1f, Convert.ToSingleOrNull( "1" ) );
        Assert.Equal( -123.45f, Convert.ToSingleOrNull( "-123.45" ) );
        Assert.Equal( 123.45f, Convert.ToSingleOrNull( "   123.45   " ) );
        Assert.Equal( 123.45f, Convert.ToSingleOrNull( "+123.45" ) );
        Assert.Equal( 123.45f, Convert.ToSingleOrNull( "00123.45" ) );
        Assert.Equal( 12300f, Convert.ToSingleOrNull( "1.23E+4" ) );
        Assert.Null( Convert.ToSingleOrNull( "NaN" ) );
        Assert.Null( Convert.ToSingleOrNull( "1e1000" ) );
        Assert.Null( Convert.ToSingleOrNull( "Infinity" ) );
        Assert.Null( Convert.ToSingleOrNull( "-Infinity" ) );

        // 从数值类型转换
        Assert.Equal( 123.45f, Convert.ToSingleOrNull( 123.45 ) );
        Assert.Equal( 123.45f, Convert.ToSingleOrNull( 123.45f ) );
        Assert.Equal( 123.45f, Convert.ToSingleOrNull( 123.45m ) );
        Assert.Equal( 123f, Convert.ToSingleOrNull( 123 ) );
        Assert.Equal( 123f, Convert.ToSingleOrNull( 123L ) );
        Assert.Equal( 123f, Convert.ToSingleOrNull( (short)123 ) );
        Assert.Equal( 1f, Convert.ToSingleOrNull( true ) );
        Assert.Equal( 0f, Convert.ToSingleOrNull( false ) );

        // 从字节数组转换
        byte[] bytes = BitConverter.GetBytes( 123.45f );
        Assert.Equal( 123.45f, Convert.ToSingleOrNull( bytes ) );
        byte[] shortBytes = { 0x01, 0x00 };
        Assert.Null( Convert.ToSingleOrNull( shortBytes ) );

        // 四舍五入测试
        Assert.Equal( 123.46f, Convert.ToSingleOrNull( 123.456f, digits: 2 ) );
        Assert.Equal( 123f, Convert.ToSingleOrNull( 123.456f, digits: 0 ) );
        Assert.Equal( 124f, Convert.ToSingleOrNull( 123.567f, digits: 0 ) );
        Assert.Equal( 123.456f, Convert.ToSingleOrNull( 123.456f, digits: null ) );
        Assert.Equal( 123.456f, Convert.ToSingleOrNull( 123.456f ) );
    }

    /// <summary>
    /// 测试转换为32位单精度可空浮点数
    /// </summary>
    [Fact]
    public void TestToFloatOrNull() {
        // 1. 空值、非法字符串基础用例
        Assert.Null( Convert.ToFloatOrNull<string>( null ) );
        Assert.Null( Convert.ToFloatOrNull( "" ) );
        Assert.Null( Convert.ToFloatOrNull( "   " ) );
        Assert.Null( Convert.ToFloatOrNull( "abc123" ) );
        Assert.Null( Convert.ToFloatOrNull( "123A.45" ) );
        Assert.Null( Convert.ToFloatOrNull( "999999999999999999999999999999999E+40" ) );
        Assert.Null( Convert.ToFloatOrNull( "-999999999999999999999999999999999E+40" ) );
        Assert.Null( Convert.ToFloatOrNull( "0x123" ) );

        // 2. digits=null 不做四舍五入，保持原值
        Assert.Equal( 123.456f, Convert.ToFloatOrNull( "123.456" ) );
        Assert.Equal( -7.891f, Convert.ToFloatOrNull( -7.891m ) );
        Assert.Equal( 2.5f, Convert.ToFloatOrNull( 2.5f ) );
        Assert.Equal( -2.5f, Convert.ToFloatOrNull( -2.5d ) );

        // 3. 四舍五入核心逻辑（MidpointRounding.AwayFromZero 传统四舍五入）
        // 正数中点 .5 进位
        Assert.Equal( 123f, Convert.ToFloatOrNull( "123.4", 0 ) );
        Assert.Equal( 124f, Convert.ToFloatOrNull( "123.5", 0 ) );
        Assert.Equal( 123.4f, Convert.ToFloatOrNull( "123.44", 1 ) );
        Assert.Equal( 123.5f, Convert.ToFloatOrNull( "123.45", 1 ) );
        // 负数中点 .5 远离0进位
        Assert.Equal( -123f, Convert.ToFloatOrNull( "-123.4", 0 ) );
        Assert.Equal( -124f, Convert.ToFloatOrNull( "-123.5", 0 ) );
        Assert.Equal( -123.4f, Convert.ToFloatOrNull( "-123.44", 1 ) );
        Assert.Equal( -123.5f, Convert.ToFloatOrNull( "-123.45", 1 ) );
        // 多小数位保留
        Assert.Equal( 3.142f, Convert.ToFloatOrNull( "3.1415926", 3 ) );
        Assert.Equal( -3.142f, Convert.ToFloatOrNull( "-3.1415926", 3 ) );

        // 4. digits 负数，不做舍入保持原值
        Assert.Equal( 1.999f, Convert.ToFloatOrNull( "1.999", -1 ) );
        Assert.Equal( -5.678f, Convert.ToFloatOrNull( -5.678f, -5 ) );

        // 5. 布尔类型转换
        bool? nullBool = null;
        Assert.Null( Convert.ToFloatOrNull( nullBool ) );
        Assert.Equal( 1f, Convert.ToFloatOrNull( true ) );
        Assert.Equal( 0f, Convert.ToFloatOrNull( false ) );
        Assert.Equal( 1f, Convert.ToFloatOrNull( true, 2 ) );
        Assert.Equal( 0f, Convert.ToFloatOrNull( false, 5 ) );

        // 6. 整数系列转换 + 舍入校验
        // byte
        byte? nullByte = null;
        Assert.Null( Convert.ToFloatOrNull( nullByte ) );
        Assert.Equal( 255f, Convert.ToFloatOrNull( (byte)255, 2 ) );
        // sbyte 负数
        sbyte? nullSbyte = null;
        Assert.Null( Convert.ToFloatOrNull( nullSbyte ) );
        Assert.Equal( -5f, Convert.ToFloatOrNull( (sbyte)-5, 1 ) );
        // short / ushort
        Assert.Equal( 32767f, Convert.ToFloatOrNull( (short)32767, 1 ) );
        Assert.Equal( 65535f, Convert.ToFloatOrNull( (ushort)65535, 0 ) );
        // int / uint
        Assert.Equal( 12345f, Convert.ToFloatOrNull( 12345, 2 ) );
        Assert.Equal( 98765f, Convert.ToFloatOrNull( 98765U, 1 ) );
        // long / ulong
        Assert.Equal( 99999f, Convert.ToFloatOrNull( 99999L, 3 ) );
        Assert.Equal( 123456f, Convert.ToFloatOrNull( 123456UL, 0 ) );

        // 7. 浮点互转 + 边界校验
        // float
        float? nullF = null;
        Assert.Null( Convert.ToFloatOrNull( nullF ) );
        Assert.Equal( 1.23f, Convert.ToFloatOrNull( 1.234f, 2 ) );
        // double 超出float范围返回null
        Assert.Null( Convert.ToFloatOrNull( 3.4028235E+39d ) );
        Assert.Null( Convert.ToFloatOrNull( -3.4028235E+39d ) );
        Assert.Equal( float.MaxValue, Convert.ToFloatOrNull( (double)float.MaxValue, 2 ) );
        // decimal 边界校验
        decimal? nullDec = null;
        Assert.Null( Convert.ToFloatOrNull( nullDec ) );
        Assert.Equal( 123.46f, Convert.ToFloatOrNull( 123.456m, 2 ) );

        // 8. ReadOnlySpan<char> 字符串解析+舍入
        ReadOnlySpan<char> spanNum = "12.345".AsSpan();
        ReadOnlySpan<char> spanNeg = "-9.875".AsSpan();
        Assert.Equal( 12.35f, Convert.ToFloatOrNull( spanNum, 2 ) );
        Assert.Equal( -9.88f, Convert.ToFloatOrNull( spanNeg, 2 ) );
        Assert.Equal( 12.345f, Convert.ToFloatOrNull( spanNum ) );

        // 9. byte[] 4字节单精度浮点数二进制转换
        byte[] nullArr = null;
        byte[] emptyArr = Array.Empty<byte>();
        byte[] floatMaxBytes = new byte[] { 0xFF, 0xFF, 0x7F, 0x7F };
        byte[] floatMinBytes = new byte[] { 0xFF, 0xFF, 0x7F, 0xFF };
        Assert.Null( Convert.ToFloatOrNull( nullArr ) );
        Assert.Null( Convert.ToFloatOrNull( emptyArr ) );
        Assert.Equal( float.MaxValue, Convert.ToFloatOrNull( floatMaxBytes, digits: 3 ) );
        Assert.Equal( float.MinValue, Convert.ToFloatOrNull( floatMinBytes, digits: 1 ) );

        // 10. ToFloat 非可空重载兜底默认值校验
        Assert.Equal( 0f, Convert.ToFloat<string>( null ) );
        Assert.Equal( 123.5f, Convert.ToFloat( "123.45", 1 ) );
    }

    #endregion

    #region ToFloatOrNullFromObject

    /// <summary>
    /// 测试转换为可空32位单精度浮点数 - object
    /// </summary>
    [Fact]
    public void TestToFloatOrNullFromObject() {
        //null、未知对象
        Assert.Null( Convert.ToFloatOrNullFromObject( null ) );
        Assert.Null( Convert.ToFloatOrNullFromObject( new object() ) );

        // float原生
        Assert.Equal( 123.45f, Convert.ToFloatOrNullFromObject( 123.45f ) );
        Assert.Equal( -99.9f, Convert.ToFloatOrNullFromObject( -99.9f ) );
        // 四舍五入参数digits
        Assert.Equal( 123.5f, Convert.ToFloatOrNullFromObject( 123.45f, 1 ) );
        Assert.Equal( 123f, Convert.ToFloatOrNullFromObject( 123.45f, 0 ) );
        Assert.Equal( 123.45f, Convert.ToFloatOrNullFromObject( 123.45f, null ) );

        // string解析
        Assert.Equal( 123.99f, Convert.ToFloatOrNullFromObject( "123.99" ) );
        Assert.Equal( -45.5f, Convert.ToFloatOrNullFromObject( "-45.5" ) );
        Assert.Null( Convert.ToFloatOrNullFromObject( "abc" ) );

        // int
        Assert.Equal( 888f, Convert.ToFloatOrNullFromObject( 888 ) );
        Assert.Equal( -100f, Convert.ToFloatOrNullFromObject( -100 ) );

        // double
        Assert.Equal( 123.4f, Convert.ToFloatOrNullFromObject( 123.4 ) );
        Assert.Null( Convert.ToFloatOrNullFromObject( double.MaxValue ) );

        // bool
        Assert.Equal( 1f, Convert.ToFloatOrNullFromObject( true ) );
        Assert.Equal( 0f, Convert.ToFloatOrNullFromObject( false ) );

        // byte / sbyte / short / ushort / uint / long / ulong
        Assert.Equal( 200f, Convert.ToFloatOrNullFromObject( (byte)200 ) );
        Assert.Equal( -50f, Convert.ToFloatOrNullFromObject( (sbyte)-50 ) );
        Assert.Equal( -3000f, Convert.ToFloatOrNullFromObject( (short)-3000 ) );
        Assert.Equal( 50000f, Convert.ToFloatOrNullFromObject( (ushort)50000 ) );
        Assert.Equal( 100000f, Convert.ToFloatOrNullFromObject( 100000U ) );
        Assert.Equal( 123456f, Convert.ToFloatOrNullFromObject( 123456L ) );
        Assert.Equal( 654321f, Convert.ToFloatOrNullFromObject( 654321UL ) );

        // decimal
        Assert.Equal( 77.88f, Convert.ToFloatOrNullFromObject( 77.88m ) );       

        // 装箱可空类型
        Assert.Equal( 66f, Convert.ToFloatOrNullFromObject( (int?)66 ) );
        Assert.Equal( 1f, Convert.ToFloatOrNullFromObject( (bool?)true ) );
        Assert.Equal( 0f, Convert.ToFloatOrNullFromObject( (bool?)false ) );
    }

    #endregion

    #region ToDouble

    /// <summary>
    /// 转换为64位浮点数
    /// </summary>
    [Fact]
    public void TestToDouble() {
        Assert.Equal( 0d, Convert.ToDouble<string>( null ) );
        Assert.Equal( 0d, Convert.ToDouble( "" ) );
        Assert.Equal( 0d, Convert.ToDouble( "abc" ) );
        Assert.Equal( 123.456d, Convert.ToDouble( "123.456" ) );
        Assert.Equal( 123.456d, Convert.ToDouble( 123.456 ) );
    }

    #endregion

    #region ToDoubleOrNull

    /// <summary>
    /// 转换为64位可空浮点数
    /// </summary>
    [Fact]
    public void TestToDoubleOrNull() {
        // 空值和无效值
        Assert.Null( Convert.ToDoubleOrNull<string>( null ) );
        Assert.Null( Convert.ToDoubleOrNull( "" ) );
        Assert.Null( Convert.ToDoubleOrNull( "1A" ) );
        Assert.Null( Convert.ToDoubleOrNull( "   " ) );
        Assert.Null( Convert.ToDoubleOrNull( "\t" ) );
        Assert.Null( Convert.ToDoubleOrNull( "\n" ) );
        Assert.Null( Convert.ToDoubleOrNull( "abc123" ) );
        Assert.Null( Convert.ToDoubleOrNull( "123abc" ) );
        Assert.Null( Convert.ToDoubleOrNull( "NaN" ) );
        Assert.Null( Convert.ToDoubleOrNull( "1e1000" ) );
        Assert.Null( Convert.ToDoubleOrNull( "Infinity" ) );
        Assert.Null( Convert.ToDoubleOrNull( "-Infinity" ) );

        // 从字符串转换
        Assert.Equal( 0d, Convert.ToDoubleOrNull( "0" ) );
        Assert.Equal( 1d, Convert.ToDoubleOrNull( "1" ) );
        Assert.Equal( -123.456d, Convert.ToDoubleOrNull( "-123.456" ) );
        Assert.Equal( 123.456d, Convert.ToDoubleOrNull( "   123.456   " ) );
        Assert.Equal( 123.456d, Convert.ToDoubleOrNull( "+123.456" ) );
        Assert.Equal( 123.456d, Convert.ToDoubleOrNull( "00123.456" ) );
        Assert.Equal( 12300d, Convert.ToDoubleOrNull( "1.23E+4" ) );

        // 从数值类型转换
        Assert.Equal( 123.456d, Convert.ToDoubleOrNull( 123.456 ) );
        Assert.Equal( 123.5d, Convert.ToDoubleOrNull( 123.5f ) );
        Assert.Equal( 123.456d, Convert.ToDoubleOrNull( 123.456m ) );
        Assert.Equal( 123d, Convert.ToDoubleOrNull( 123 ) );
        Assert.Equal( 123d, Convert.ToDoubleOrNull( 123L ) );
        Assert.Equal( 123d, Convert.ToDoubleOrNull( (short)123 ) );
        Assert.Equal( 1d, Convert.ToDoubleOrNull( true ) );
        Assert.Equal( 0d, Convert.ToDoubleOrNull( false ) );

        // 从字节数组转换
        byte[] bytes = BitConverter.GetBytes( 123.456d );
        Assert.Equal( 123.456d, Convert.ToDoubleOrNull( bytes ) );
        byte[] shortBytes = { 0x01, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };
        Assert.Null( Convert.ToDoubleOrNull( shortBytes ) );

        // 四舍五入测试
        Assert.Equal( 123.46d, Convert.ToDoubleOrNull( 123.456789d, digits: 2 ) );
        Assert.Equal( 123d, Convert.ToDoubleOrNull( 123.456789d, digits: 0 ) );
        Assert.Equal( 124d, Convert.ToDoubleOrNull( 123.567d, digits: 0 ) );
        Assert.Equal( 123.456789d, Convert.ToDoubleOrNull( 123.456789d, digits: null ) );
        Assert.Equal( 123.456789d, Convert.ToDoubleOrNull( 123.456789d ) );
    }

    /// <summary>
    /// 测试转换为64位双精度可空浮点数
    /// </summary>
    [Fact]
    public void TestToDoubleOrNull_2() {
        // 1. 空值、非法字符串基础用例
        Assert.Null( Convert.ToDoubleOrNull<string>( null ) );
        Assert.Null( Convert.ToDoubleOrNull( "" ) );
        Assert.Null( Convert.ToDoubleOrNull( "   " ) );
        Assert.Null( Convert.ToDoubleOrNull( "abc666" ) );
        Assert.Null( Convert.ToDoubleOrNull( "666A.99" ) );
        Assert.Null( Convert.ToDoubleOrNull( "999999999999999999999999999999999E+310" ) );
        Assert.Null( Convert.ToDoubleOrNull( "-999999999999999999999999999999999E+310" ) );
        Assert.Null( Convert.ToDoubleOrNull( "0x789" ) );

        // 2. digits=null 不做四舍五入，保持原值
        Assert.Equal( 123.456789d, Convert.ToDoubleOrNull( "123.456789" ) );
        Assert.Equal( -7.891234d, Convert.ToDoubleOrNull( -7.891234m ) );
        Assert.Equal( 2.5d, Convert.ToDoubleOrNull( 2.5f ) );
        Assert.Equal( -2.5d, Convert.ToDoubleOrNull( -2.5d ) );

        // 3. 四舍五入核心逻辑 MidpointRounding.AwayFromZero 传统四舍五入
        // 正数中点 .5 进位
        Assert.Equal( 123d, Convert.ToDoubleOrNull( "123.4", 0 ) );
        Assert.Equal( 124d, Convert.ToDoubleOrNull( "123.5", 0 ) );
        Assert.Equal( 123.4d, Convert.ToDoubleOrNull( "123.44", 1 ) );
        Assert.Equal( 123.5d, Convert.ToDoubleOrNull( "123.45", 1 ) );
        // 负数中点 .5 远离0进位
        Assert.Equal( -123d, Convert.ToDoubleOrNull( "-123.4", 0 ) );
        Assert.Equal( -124d, Convert.ToDoubleOrNull( "-123.5", 0 ) );
        Assert.Equal( -123.4d, Convert.ToDoubleOrNull( "-123.44", 1 ) );
        Assert.Equal( -123.5d, Convert.ToDoubleOrNull( "-123.45", 1 ) );
        // 多小数位保留
        Assert.Equal( 3.1416d, Convert.ToDoubleOrNull( "3.1415926535", 4 ) );
        Assert.Equal( -3.1416d, Convert.ToDoubleOrNull( "-3.1415926535", 4 ) );

        // 4. digits 负数，不做舍入保持原值
        Assert.Equal( 1.99999d, Convert.ToDoubleOrNull( "1.99999", -2 ) );
        Assert.Equal( -5.6789d, Convert.ToDoubleOrNull( -5.6789d, -5 ) );

        // 5. 布尔类型转换
        bool? nullBool = null;
        Assert.Null( Convert.ToDoubleOrNull( nullBool ) );
        Assert.Equal( 1d, Convert.ToDoubleOrNull( true ) );
        Assert.Equal( 0d, Convert.ToDoubleOrNull( false ) );
        Assert.Equal( 1d, Convert.ToDoubleOrNull( true, 3 ) );
        Assert.Equal( 0d, Convert.ToDoubleOrNull( false, 5 ) );

        // 6. 整数系列转换 + 舍入校验
        // byte
        byte? nullByte = null;
        Assert.Null( Convert.ToDoubleOrNull( nullByte ) );
        Assert.Equal( 255d, Convert.ToDoubleOrNull( (byte)255, 2 ) );
        // sbyte 负数
        sbyte? nullSbyte = null;
        Assert.Null( Convert.ToDoubleOrNull( nullSbyte ) );
        Assert.Equal( -5d, Convert.ToDoubleOrNull( (sbyte)-5, 1 ) );
        // short / ushort
        Assert.Equal( 32767d, Convert.ToDoubleOrNull( (short)32767, 1 ) );
        Assert.Equal( 65535d, Convert.ToDoubleOrNull( (ushort)65535, 0 ) );
        // int / uint
        Assert.Equal( 12345d, Convert.ToDoubleOrNull( 12345, 2 ) );
        Assert.Equal( 98765d, Convert.ToDoubleOrNull( 98765U, 1 ) );
        // long / ulong
        Assert.Equal( 99999d, Convert.ToDoubleOrNull( 99999L, 3 ) );
        Assert.Equal( 123456d, Convert.ToDoubleOrNull( 123456UL, 0 ) );

        // 7. 浮点互转 + 边界校验
        // float 转double无超限风险
        float? nullF = null;
        Assert.Null( Convert.ToDoubleOrNull( nullF ) );
        Assert.Equal( 1.23d, Convert.ToDoubleOrNull( 1.234f, 2 ) );
        // double 自身边界校验
        Assert.Null( Convert.ToDoubleOrNull( double.MaxValue * 2d ) );
        Assert.Null( Convert.ToDoubleOrNull( double.MinValue * 2d ) );
        Assert.Equal( double.MaxValue, Convert.ToDoubleOrNull( double.MaxValue, 2 ) );
        Assert.Equal( double.MinValue, Convert.ToDoubleOrNull( double.MinValue, 2 ) );
        // decimal 边界超限返回null
        decimal? nullDec = null;
        Assert.Null( Convert.ToDoubleOrNull( nullDec ) );
        // 超大decimal超出double范围转换为无穷，Rounding拦截返回null
        Assert.Null( Convert.ToDoubleOrNull( "1.8E+309" ) );
        Assert.Null( Convert.ToDoubleOrNull( "-1.8E+309" ) );
        Assert.Equal( 123.46d, Convert.ToDoubleOrNull( 123.456m, 2 ) );

        // 8. ReadOnlySpan<char> 字符串解析+舍入
        ReadOnlySpan<char> spanNum = "12.3456".AsSpan();
        ReadOnlySpan<char> spanNeg = "-9.8756".AsSpan();
        Assert.Equal( 12.35d, Convert.ToDoubleOrNull( spanNum, 2 ) );
        Assert.Equal( -9.88d, Convert.ToDoubleOrNull( spanNeg, 2 ) );
        Assert.Equal( 12.3456d, Convert.ToDoubleOrNull( spanNum ) );

        // 9. byte[] 8字节双精度浮点数小端
        byte[] nullArr = null;
        byte[] emptyArr = Array.Empty<byte>();
        // double 最大值小端字节
        byte[] doubleMaxBytes = new byte[] { 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xEF, 0x7F };
        // double 最小值小端字节
        byte[] doubleMinBytes = new byte[] { 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xEF, 0xFF };
        Assert.Null( Convert.ToDoubleOrNull( nullArr ) );
        Assert.Null( Convert.ToDoubleOrNull( emptyArr ) );
        Assert.Equal( double.MaxValue, Convert.ToDoubleOrNull( doubleMaxBytes, digits: 3 ) );
        Assert.Equal( double.MinValue, Convert.ToDoubleOrNull( doubleMinBytes, digits: 1 ) );

        // 10. ReadOnlySpan<byte> 二进制浮点校验
        ReadOnlySpan<byte> spanMaxByte = new byte[] { 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xEF, 0x7F }.AsSpan();
        Assert.Null( Convert.ToDoubleOrNull( Array.Empty<byte>() ) );
        Assert.Equal( double.MaxValue, Convert.ToDoubleOrNull( spanMaxByte, digits: 2 ) );

        // 11. ToDouble 非可空重载兜底默认值校验
        Assert.Equal( 0d, Convert.ToDouble<string>( null ) );
        Assert.Equal( 123.5d, Convert.ToDouble( "123.45", 1 ) );
        // digits=null 不四舍五入兜底
        Assert.Equal( 123.456d, Convert.ToDouble( "123.456" ) );
    }

    #endregion

    #region ToDoubleOrNullFromObject

    /// <summary>
    /// 测试转换为可空64位双精度浮点数 - object
    /// </summary>
    [Fact]
    public void TestToDoubleOrNullFromObject() {
        //null、未知对象
        Assert.Null( Convert.ToDoubleOrNullFromObject( null ) );
        Assert.Null( Convert.ToDoubleOrNullFromObject( new object() ) );

        // double原生
        Assert.Equal( 123.456d, Convert.ToDoubleOrNullFromObject( 123.456d ) );
        Assert.Equal( -99.99d, Convert.ToDoubleOrNullFromObject( -99.99d ) );
        // 四舍五入digits参数
        Assert.Equal( 123.5d, Convert.ToDoubleOrNullFromObject( 123.456d, 1 ) );
        Assert.Equal( 123d, Convert.ToDoubleOrNullFromObject( 123.456d, 0 ) );
        Assert.Equal( 123.456d, Convert.ToDoubleOrNullFromObject( 123.456d, null ) );

        // string解析
        Assert.Equal( 123.999d, Convert.ToDoubleOrNullFromObject( "123.999" ) );
        Assert.Equal( -45.55d, Convert.ToDoubleOrNullFromObject( "-45.55" ) );
        Assert.Null( Convert.ToDoubleOrNullFromObject( "abc" ) );

        // int
        Assert.Equal( 888d, Convert.ToDoubleOrNullFromObject( 888 ) );
        Assert.Equal( -100d, Convert.ToDoubleOrNullFromObject( -100 ) );

        // float
        Assert.Equal( 12.34f, Convert.ToDoubleOrNullFromObject( 12.34f ) );
        Assert.Equal( -56.78f, Convert.ToDoubleOrNullFromObject( -56.78f ) );

        // bool
        Assert.Equal( 1d, Convert.ToDoubleOrNullFromObject( true ) );
        Assert.Equal( 0d, Convert.ToDoubleOrNullFromObject( false ) );

        // byte / sbyte / short / ushort / uint / long / ulong
        Assert.Equal( 200d, Convert.ToDoubleOrNullFromObject( (byte)200 ) );
        Assert.Equal( -50d, Convert.ToDoubleOrNullFromObject( (sbyte)-50 ) );
        Assert.Equal( -3000d, Convert.ToDoubleOrNullFromObject( (short)-3000 ) );
        Assert.Equal( 50000d, Convert.ToDoubleOrNullFromObject( (ushort)50000 ) );
        Assert.Equal( 100000d, Convert.ToDoubleOrNullFromObject( 100000U ) );
        Assert.Equal( 123456d, Convert.ToDoubleOrNullFromObject( 123456L ) );
        Assert.Equal( 654321d, Convert.ToDoubleOrNullFromObject( 654321UL ) );

        // decimal
        Assert.Equal( 77.888d, Convert.ToDoubleOrNullFromObject( 77.888m ) );

        // 装箱可空类型
        Assert.Equal( 66d, Convert.ToDoubleOrNullFromObject( (int?)66 ) );
        Assert.Equal( 1d, Convert.ToDoubleOrNullFromObject( (bool?)true ) );
        Assert.Equal( 0d, Convert.ToDoubleOrNullFromObject( (bool?)false ) );
    }

    #endregion

    #region ToDecimal

    /// <summary>
    /// 转换为128位浮点数
    /// </summary>
    [Fact]
    public void TestToDecimal() {
        Assert.Equal( 0m, Convert.ToDecimal<string>( null ) );
        Assert.Equal( 0m, Convert.ToDecimal( "" ) );
        Assert.Equal( 0m, Convert.ToDecimal( "abc" ) );
        Assert.Equal( 123.456m, Convert.ToDecimal( "123.456" ) );
        Assert.Equal( 123.456m, Convert.ToDecimal( 123.456 ) );
    }

    #endregion

    #region ToDecimalOrNull

    /// <summary>
    /// 转换为128位可空浮点数
    /// </summary>
    [Fact]
    public void TestToDecimalOrNull() {
        // 空值和无效值
        Assert.Null( Convert.ToDecimalOrNull<string>( null ) );
        Assert.Null( Convert.ToDecimalOrNull( "" ) );
        Assert.Null( Convert.ToDecimalOrNull( "1A" ) );
        Assert.Null( Convert.ToDecimalOrNull( "   " ) );
        Assert.Null( Convert.ToDecimalOrNull( "\t" ) );
        Assert.Null( Convert.ToDecimalOrNull( "\n" ) );
        Assert.Null( Convert.ToDecimalOrNull( "abc123" ) );
        Assert.Null( Convert.ToDecimalOrNull( "123abc" ) );
        Assert.Null( Convert.ToDecimalOrNull( "1.23E+4" ) );
        Assert.Null( Convert.ToDecimalOrNull( "NaN" ) );
        Assert.Null( Convert.ToDecimalOrNull( "Infinity" ) );

        // 从字符串转换
        Assert.Equal( 0m, Convert.ToDecimalOrNull( "0" ) );
        Assert.Equal( 1m, Convert.ToDecimalOrNull( "1" ) );
        Assert.Equal( -123.456m, Convert.ToDecimalOrNull( "-123.456" ) );
        Assert.Equal( 123.456m, Convert.ToDecimalOrNull( "   123.456   " ) );
        Assert.Equal( 123.456m, Convert.ToDecimalOrNull( "+123.456" ) );
        Assert.Equal( 123.456m, Convert.ToDecimalOrNull( "00123.456" ) );
        Assert.Equal( 1234.56m, Convert.ToDecimalOrNull( "1,234.56" ) );
        Assert.Equal( 123.4567890123456789012345678m, Convert.ToDecimalOrNull( "123.4567890123456789012345678" ) );

        // 从数值类型转换
        Assert.Equal( 123.456m, Convert.ToDecimalOrNull( 123.456 ) );
        Assert.Equal( 123.456m, Convert.ToDecimalOrNull( 123.456f ) );
        Assert.Equal( 123.456m, Convert.ToDecimalOrNull( 123.456m ) );
        Assert.Equal( 123m, Convert.ToDecimalOrNull( 123 ) );
        Assert.Equal( 123m, Convert.ToDecimalOrNull( 123L ) );
        Assert.Equal( 123m, Convert.ToDecimalOrNull( (short)123 ) );
        Assert.Equal( 1m, Convert.ToDecimalOrNull( true ) );
        Assert.Equal( 0m, Convert.ToDecimalOrNull( false ) );

        // 四舍五入测试
        Assert.Equal( 123.46m, Convert.ToDecimalOrNull( 123.456789m, digits: 2 ) );
        Assert.Equal( 123m, Convert.ToDecimalOrNull( 123.456789m, digits: 0 ) );
        Assert.Equal( 124m, Convert.ToDecimalOrNull( 123.567m, digits: 0 ) );
        Assert.Equal( 123.456789m, Convert.ToDecimalOrNull( 123.456789m, digits: null ) );
        Assert.Equal( 123.456789m, Convert.ToDecimalOrNull( 123.456789m ) );
        Assert.Equal( 123.45678901m, Convert.ToDecimalOrNull( 123.4567890123456789m, digits: 8 ) );
        Assert.Equal( 123.45678901234567890123m, Convert.ToDecimalOrNull( 123.45678901234567890123456789m, digits: 20 ) );
    }

    /// <summary>
    /// 测试转换为128位十进制可空浮点数
    /// </summary>
    [Fact]
    public void TestToDecimalOrNull_2() {
        // 1. 空值、非法字符串基础用例
        Assert.Null( Convert.ToDecimalOrNull<string>( null ) );
        Assert.Null( Convert.ToDecimalOrNull( "" ) );
        Assert.Null( Convert.ToDecimalOrNull( "   " ) );
        Assert.Null( Convert.ToDecimalOrNull( "abc888" ) );
        Assert.Null( Convert.ToDecimalOrNull( "888X.77" ) );
        Assert.Null( Convert.ToDecimalOrNull( "0x1234" ) );

        // 2. digits=null 不做四舍五入，保持原值
        Assert.Equal( 123.456789m, Convert.ToDecimalOrNull( "123.456789" ) );
        Assert.Equal( -7.891234m, Convert.ToDecimalOrNull( -7.891234m ) );
        Assert.Equal( 2.5m, Convert.ToDecimalOrNull( 2.5f ) );
        Assert.Equal( -2.5m, Convert.ToDecimalOrNull( -2.5d ) );

        // 3. 四舍五入
        // 正数中点 .5 进位
        Assert.Equal( 123m, Convert.ToDecimalOrNull( "123.4", 0 ) );
        Assert.Equal( 124m, Convert.ToDecimalOrNull( "123.5", 0 ) );
        Assert.Equal( 123.4m, Convert.ToDecimalOrNull( "123.44", 1 ) );
        Assert.Equal( 123.5m, Convert.ToDecimalOrNull( "123.45", 1 ) );
        // 负数中点 .5 远离0进位
        Assert.Equal( -123m, Convert.ToDecimalOrNull( "-123.4", 0 ) );
        Assert.Equal( -124m, Convert.ToDecimalOrNull( "-123.5", 0 ) );
        Assert.Equal( -123.4m, Convert.ToDecimalOrNull( "-123.44", 1 ) );
        Assert.Equal( -123.5m, Convert.ToDecimalOrNull( "-123.45", 1 ) );
        // 多小数位保留
        Assert.Equal( 3.1416m, Convert.ToDecimalOrNull( "3.1415926535", 4 ) );
        Assert.Equal( -3.1416m, Convert.ToDecimalOrNull( "-3.1415926535", 4 ) );

        // 4. digits 负数，不做舍入保持原值
        Assert.Equal( 1.99999m, Convert.ToDecimalOrNull( "1.99999", -2 ) );
        Assert.Equal( -5.6789m, Convert.ToDecimalOrNull( -5.6789m, -5 ) );

        // 5. 布尔类型转换
        bool? nullBool = null;
        Assert.Null( Convert.ToDecimalOrNull( nullBool ) );
        Assert.Equal( 1m, Convert.ToDecimalOrNull( true ) );
        Assert.Equal( 0m, Convert.ToDecimalOrNull( false ) );
        Assert.Equal( 1m, Convert.ToDecimalOrNull( true, 3 ) );
        Assert.Equal( 0m, Convert.ToDecimalOrNull( false, 5 ) );

        // 6. 整数系列转换 + 舍入校验
        // byte
        byte? nullByte = null;
        Assert.Null( Convert.ToDecimalOrNull( nullByte ) );
        Assert.Equal( 255m, Convert.ToDecimalOrNull( (byte)255, 2 ) );
        // sbyte 负数
        sbyte? nullSbyte = null;
        Assert.Null( Convert.ToDecimalOrNull( nullSbyte ) );
        Assert.Equal( -5m, Convert.ToDecimalOrNull( (sbyte)-5, 1 ) );
        // short / ushort
        Assert.Equal( 32767m, Convert.ToDecimalOrNull( (short)32767, 1 ) );
        Assert.Equal( 65535m, Convert.ToDecimalOrNull( (ushort)65535, 0 ) );
        // int / uint
        Assert.Equal( 12345m, Convert.ToDecimalOrNull( 12345, 2 ) );
        Assert.Equal( 98765m, Convert.ToDecimalOrNull( 98765U, 1 ) );
        // long / ulong
        Assert.Equal( 99999m, Convert.ToDecimalOrNull( 99999L, 3 ) );
        Assert.Equal( 123456m, Convert.ToDecimalOrNull( 123456UL, 0 ) );

        // 7. 浮点转decimal边界校验
        float? nullF = null;
        Assert.Null( Convert.ToDecimalOrNull( nullF ) );
        Assert.Equal( 1.23m, Convert.ToDecimalOrNull( 1.234f, 2 ) );
        // float极值超出decimal区间，返回null
        Assert.Null( Convert.ToDecimalOrNull( float.MaxValue ) );
        Assert.Null( Convert.ToDecimalOrNull( float.MinValue ) );
        // double极值超出decimal区间，返回null
        Assert.Null( Convert.ToDecimalOrNull( double.MaxValue ) );
        Assert.Null( Convert.ToDecimalOrNull( double.MinValue ) );

        // 8. decimal原生类型转换
        decimal? nullDec = null;
        Assert.Null( Convert.ToDecimalOrNull( nullDec ) );
        Assert.Equal( 123.46m, Convert.ToDecimalOrNull( 123.456m, 2 ) );
        Assert.Equal( 123.456m, Convert.ToDecimalOrNull( 123.456m ) );

        // 9. ReadOnlySpan<char> 字符串解析+舍入
        ReadOnlySpan<char> spanNum = "12.3456".AsSpan();
        ReadOnlySpan<char> spanNeg = "-9.8756".AsSpan();
        Assert.Equal( 12.35m, Convert.ToDecimalOrNull( spanNum, 2 ) );
        Assert.Equal( -9.88m, Convert.ToDecimalOrNull( spanNeg, 2 ) );
        Assert.Equal( 12.3456m, Convert.ToDecimalOrNull( spanNum ) );

        // 10. byte[] 16字节decimal二进制读写
        byte[] nullArr = null;
        byte[] emptyArr = Array.Empty<byte>();
        decimal testDec = 123456.78901234m;
        byte[] decBytes = BufferConvert.ToBytes( testDec );

        Assert.Null( Convert.ToDecimalOrNull( nullArr ) );
        Assert.Null( Convert.ToDecimalOrNull( emptyArr ) );

        // 场景A：不传digits，无四舍五入，完整匹配原始decimal
        Assert.Equal( testDec, Convert.ToDecimalOrNull( decBytes ) );

        // 场景B：digits=2，执行保留2位小数四舍五入，匹配舍入后结果
        decimal rounded2 = decimal.Round( testDec, 2, MidpointRounding.AwayFromZero );
        Assert.Equal( rounded2, Convert.ToDecimalOrNull( decBytes, digits: 2 ) );

        // 场景C：digits=3，执行保留3位小数四舍五入，匹配舍入后结果
        decimal rounded3 = decimal.Round( testDec, 3, MidpointRounding.AwayFromZero );
        Assert.Equal( rounded3, Convert.ToDecimalOrNull( decBytes, digits: 3 ) );

        // 11. ReadOnlySpan<byte> 二进制浮点校验
        ReadOnlySpan<byte> decSpan = decBytes.AsSpan();
        Assert.Equal( testDec, Convert.ToDecimalOrNull( decSpan ) );
        Assert.Equal( rounded2, Convert.ToDecimalOrNull( decSpan, digits: 2 ) );

        // 12. ToDecimal 非可空重载默认值校验
        Assert.Equal( 0m, Convert.ToDecimal<string>( null ) );
        Assert.Equal( 123.5m, Convert.ToDecimal( "123.45", 1 ) );
        Assert.Equal( 123.456m, Convert.ToDecimal( "123.456" ) );
    }

    #endregion

    #region ToDecimalOrNullFromObject

    /// <summary>
    /// 测试转换为可空128位高精度十进制浮点数 - object
    /// </summary>
    [Fact]
    public void TestToDecimalOrNullFromObject() {
        //null、未知对象
        Assert.Null( Convert.ToDecimalOrNullFromObject( null ) );
        Assert.Null( Convert.ToDecimalOrNullFromObject( new object() ) );

        // decimal原生
        Assert.Equal( 123.456m, Convert.ToDecimalOrNullFromObject( 123.456m ) );
        Assert.Equal( -99.99m, Convert.ToDecimalOrNullFromObject( -99.99m ) );
        // 四舍五入digits参数
        Assert.Equal( 123.5m, Convert.ToDecimalOrNullFromObject( 123.456m, 1 ) );
        Assert.Equal( 123m, Convert.ToDecimalOrNullFromObject( 123.456m, 0 ) );
        Assert.Equal( 123.456m, Convert.ToDecimalOrNullFromObject( 123.456m, null ) );

        // string解析
        Assert.Equal( 123.999m, Convert.ToDecimalOrNullFromObject( "123.999" ) );
        Assert.Equal( -45.55m, Convert.ToDecimalOrNullFromObject( "-45.55" ) );
        Assert.Null( Convert.ToDecimalOrNullFromObject( "abc" ) );

        // int
        Assert.Equal( 888m, Convert.ToDecimalOrNullFromObject( 888 ) );
        Assert.Equal( -100m, Convert.ToDecimalOrNullFromObject( -100 ) );

        // float
        Assert.Equal( 12.34m, Convert.ToDecimalOrNullFromObject( 12.34f ) );
        Assert.Equal( -56.78m, Convert.ToDecimalOrNullFromObject( -56.78f ) );

        // double
        Assert.Equal( 77.123m, Convert.ToDecimalOrNullFromObject( 77.123 ) );
        Assert.Null( Convert.ToDecimalOrNullFromObject( double.MaxValue ) );

        // bool
        Assert.Equal( 1m, Convert.ToDecimalOrNullFromObject( true ) );
        Assert.Equal( 0m, Convert.ToDecimalOrNullFromObject( false ) );

        // byte / sbyte / short / ushort / uint / long / ulong
        Assert.Equal( 200m, Convert.ToDecimalOrNullFromObject( (byte)200 ) );
        Assert.Equal( -50m, Convert.ToDecimalOrNullFromObject( (sbyte)-50 ) );
        Assert.Equal( -3000m, Convert.ToDecimalOrNullFromObject( (short)-3000 ) );
        Assert.Equal( 50000m, Convert.ToDecimalOrNullFromObject( (ushort)50000 ) );
        Assert.Equal( 100000m, Convert.ToDecimalOrNullFromObject( 100000U ) );
        Assert.Equal( 123456m, Convert.ToDecimalOrNullFromObject( 123456L ) );
        Assert.Equal( 654321m, Convert.ToDecimalOrNullFromObject( 654321UL ) );

        // 装箱可空类型
        Assert.Equal( 66m, Convert.ToDecimalOrNullFromObject( (int?)66 ) );
        Assert.Equal( 1m, Convert.ToDecimalOrNullFromObject( (bool?)true ) );
        Assert.Equal( 0m, Convert.ToDecimalOrNullFromObject( (bool?)false ) );
    }

    #endregion

    #region ToDateTime

    /// <summary>
    /// 转换为日期时间
    /// </summary>
    [Fact]
    public void TestToDateTime() {
        Assert.Equal( DateTime.MinValue, Convert.ToDateTime<string>( null ) );
        Assert.Equal( DateTime.MinValue, Convert.ToDateTime( "" ) );
        Assert.Equal( DateTime.MinValue, Convert.ToDateTime( "abc" ) );
        Assert.Equal( new DateTime( 2023, 12, 31 ), Convert.ToDateTime( "2023-12-31" ) );
        Assert.Equal( new DateTime( 2023, 12, 31, 23, 59, 59 ), Convert.ToDateTime( "2023-12-31 23:59:59" ) );
        Assert.Equal( new DateTime( 2023, 12, 31 ), Convert.ToDateTime( new DateTime( 2023, 12, 31 ) ) );
    }

    #endregion

    #region ToDateTimeOrNull

    /// <summary>
    /// 转换为可空日期时间
    /// </summary>
    [Fact]
    public void TestToDateTimeOrNull() {
        // 空值和无效值
        Assert.Null( Convert.ToDateTimeOrNull<string>( null ) );
        Assert.Null( Convert.ToDateTimeOrNull( "" ) );
        Assert.Null( Convert.ToDateTimeOrNull( "abc" ) );
        Assert.Null( Convert.ToDateTimeOrNull( "invalid-date" ) );
        Assert.Null( Convert.ToDateTimeOrNull( "   " ) );
        Assert.Null( Convert.ToDateTimeOrNull( "\t" ) );
        Assert.Null( Convert.ToDateTimeOrNull( "\n" ) );
        Assert.Null( Convert.ToDateTimeOrNull( "0" ) );
        Assert.Null( Convert.ToDateTimeOrNull( "-1" ) );

        // 标准日期格式
        Assert.Equal( new DateTime( 2023, 12, 31 ), Convert.ToDateTimeOrNull( "2023-12-31" ) );
        Assert.Equal( new DateTime( 2023, 12, 31 ), Convert.ToDateTimeOrNull( "2023/12/31" ) );
        Assert.Equal( new DateTime( 2023, 12, 31 ), Convert.ToDateTimeOrNull( "2023.12.31" ) );
        Assert.Equal( new DateTime( 2023, 12, 31 ), Convert.ToDateTimeOrNull( "   2023-12-31   " ) );

        // 日期时间格式
        Assert.Equal( new DateTime( 2023, 12, 31, 23, 59, 59 ), Convert.ToDateTimeOrNull( "2023-12-31 23:59:59" ) );
        Assert.Equal( new DateTime( 2023, 12, 31, 23, 59, 59 ), Convert.ToDateTimeOrNull( "2023/12/31 23:59:59" ) );
        Assert.Equal( new DateTime( 2023, 12, 31, 23, 59, 59 ), Convert.ToDateTimeOrNull( "2023.12.31 23:59:59" ) );
        Assert.Equal( new DateTime( 2023, 12, 31, 23, 59, 0 ), Convert.ToDateTimeOrNull( "2023-12-31 23:59" ) );
        Assert.Equal( new DateTime( 2023, 12, 31, 23, 59, 59 ), Convert.ToDateTimeOrNull( "2023-12-31T23:59:59" ) );
        Assert.Equal( new DateTime( 2023, 12, 31, 23, 59, 59, 123 ), Convert.ToDateTimeOrNull( "2023-12-31T23:59:59.123" ) );
        Assert.Equal( new DateTime( 2023, 12, 31 ), Convert.ToDateTimeOrNull( "20231231" ) );
        Assert.Equal( new DateTime( 2023, 12, 31, 23, 59, 59 ), Convert.ToDateTimeOrNull( "20231231235959" ) );
        Assert.Equal( new DateTime( 2023, 12, 31 ), Convert.ToDateTimeOrNull( "12/31/2023" ) );

        // Unix 时间戳（秒）
        DateTime expectedSec = DateTimeOffset.FromUnixTimeSeconds( 1672599845L ).LocalDateTime;
        Assert.Equal( expectedSec, Convert.ToDateTimeOrNull( 1672599845L ) );
        Assert.Equal( expectedSec, Convert.ToDateTimeOrNull( "1672599845" ) );

        // Unix 时间戳（毫秒）
        DateTime expectedMs = DateTimeOffset.FromUnixTimeMilliseconds( 1672599845678L ).LocalDateTime;
        Assert.Equal( expectedMs, Convert.ToDateTimeOrNull( 1672599845678 ) );
        Assert.Equal( expectedMs, Convert.ToDateTimeOrNull( "1672599845678" ) );
    }

    /// <summary>
    /// 测试转换为64位日期时间可空类型
    /// </summary>
    [Fact]
    public void TestToDateTimeOrNull_2() {
        // 空输入、非法字符串校验
        Assert.Null( Convert.ToDateTimeOrNull<string>( null ) );
        Assert.Null( Convert.ToDateTimeOrNull( "" ) );
        Assert.Null( Convert.ToDateTimeOrNull( "   " ) );
        Assert.Null( Convert.ToDateTimeOrNull( "abc123" ) );
        Assert.Null( Convert.ToDateTimeOrNull( "123X.45" ) );
        Assert.Null( Convert.ToDateTimeOrNull( "0x123456" ) );
        Assert.Null( Convert.ToDateTimeOrNull( "2025/13/01" ) );

        // int / uint 32位整数刻度（ticks）
        Assert.Equal( new DateTime( 123456 ), Convert.ToDateTimeOrNull( 123456 ) );
        Assert.Equal( new DateTime( 987654321 ), Convert.ToDateTimeOrNull( 987654321U ) );

        // long / ulong 64位整数刻度（核心时间戳）
        long tickVal = new DateTime( 2026, 1, 1, 12, 30, 45 ).Ticks;
        Assert.Equal( new DateTime( tickVal ), Convert.ToDateTimeOrNull( tickVal ) );
        Assert.Equal( new DateTime( tickVal ), Convert.ToDateTimeOrNull( (ulong)tickVal ) );
        // 溢出边界
        Assert.Null( Convert.ToDateTimeOrNull( long.MaxValue ) );

        // 字符串标准日期解析
        string dtStr1 = "2026-05-20 10:20:30";
        DateTime expect1 = DateTime.Parse( dtStr1, CultureInfo.InvariantCulture );
        Assert.Equal( expect1, Convert.ToDateTimeOrNull( dtStr1 ) );

        // ReadOnlySpan<char> 字符串解析
        ReadOnlySpan<char> spanDt = dtStr1.AsSpan();
        Assert.Equal( expect1, Convert.ToDateTimeOrNull( spanDt ) );

        // byte[] / ReadOnlySpan<byte> 二进制读写校验（long小端8字节）
        byte[] nullArr = null;
        byte[] emptyArr = Array.Empty<byte>();
        long testTicks = new DateTime( 2026, 7, 11, 14, 22, 11 ).Ticks;
        byte[] dtBytes = BufferConvert.ToBytes( testTicks );

        Assert.Null( Convert.ToDateTimeOrNull( nullArr ) );
        Assert.Null( Convert.ToDateTimeOrNull( emptyArr ) );
        Assert.Null( Convert.ToDateTimeOrNull( new byte[3] ) );

        // 二进制完整读取，原值匹配
        DateTime targetDt = new DateTime( testTicks );
        Assert.Equal( targetDt, Convert.ToDateTimeOrNull( dtBytes ) );
        Assert.Equal( targetDt, Convert.ToDateTimeOrNull( dtBytes.AsSpan() ) );

        // ToDateTime 非可空重载兜底默认值
        Assert.Equal( DateTime.MinValue, Convert.ToDateTime<string>( null ) );
        Assert.Equal( DateTime.MinValue, Convert.ToDateTime<int?>( null ) );

        // 浮点类型输入（float/double/decimal 不支持，统一返回null）
        Assert.Null( Convert.ToDateTimeOrNull( 123.45f ) );
        Assert.Null( Convert.ToDateTimeOrNull( 123.45d ) );
        Assert.Null( Convert.ToDateTimeOrNull( 123.45m ) );

        // byte/sbyte/short/ushort 无意义短整数，返回null
        Assert.Null( Convert.ToDateTimeOrNull( (byte)100 ) );
        Assert.Null( Convert.ToDateTimeOrNull( (sbyte)-50 ) );
        Assert.Null( Convert.ToDateTimeOrNull( (short)1234 ) );
        Assert.Null( Convert.ToDateTimeOrNull( (ushort)9999 ) );

        // Unix 时间戳测试
        // 秒级时间戳
        long unixSec = 1782691200;
        DateTime secDt = DateTime.UnixEpoch.AddSeconds( unixSec ).ToLocalTime();
        Assert.Equal( secDt, Convert.ToDateTimeOrNull( unixSec ) );
        Assert.Equal( secDt, Convert.ToDateTimeOrNull( (ulong)unixSec ) );

        // 毫秒级时间戳
        long unixMs = 1782691200123;
        DateTime msDt = DateTime.UnixEpoch.AddMilliseconds( unixMs ).ToLocalTime();
        Assert.Equal( msDt, Convert.ToDateTimeOrNull( unixMs ) );
        Assert.Equal( msDt, Convert.ToDateTimeOrNull( (ulong)unixMs ) );

        // 字符串Unix时间戳
        Assert.Equal( secDt, Convert.ToDateTimeOrNull( unixSec.ToString() ) );
        Assert.Equal( msDt, Convert.ToDateTimeOrNull( unixMs.ToString() ) );
    }

    #endregion

    #region ToDateTimeOrNullFromObject

    /// <summary>
    /// 测试转换为可空日期时间 - object
    /// </summary>
    [Fact]
    public void TestToDateTimeOrNullFromObject() {
        //null、未知对象
        Assert.Null( Convert.ToDateTimeOrNullFromObject( null ) );
        Assert.Null( Convert.ToDateTimeOrNullFromObject( new object() ) );

        // DateTime原生
        DateTime testDate = new DateTime( 2026, 07, 17, 10, 20, 30 );
        Assert.Equal( testDate, Convert.ToDateTimeOrNullFromObject( testDate ) );

        // 字符串日期解析
        Assert.Equal( new DateTime( 2026, 07, 17 ), Convert.ToDateTimeOrNullFromObject( "2026-07-17" ) );
        Assert.Equal( new DateTime( 2026, 07, 17, 10, 20, 30 ), Convert.ToDateTimeOrNullFromObject( "2026-07-17 10:20:30" ) );
        Assert.Null( Convert.ToDateTimeOrNullFromObject( "invalid-date-text" ) );

        // int 秒级时间戳
        int secondIntTs = 1784361600;
        Assert.Equal( TimeConvert.GetTimeFromUnixTimeSeconds( 1784361600L ), Convert.ToDateTimeOrNullFromObject( secondIntTs ) );
        Assert.Null( Convert.ToDateTimeOrNullFromObject( -9999 ) );

        // long 秒、毫秒、Ticks
        long secondTs = 1784361600L;
        long millisecondTs = 1784361600123L;
        long tickValue = new DateTime( 2026, 07, 17 ).Ticks;
        Assert.Equal( TimeConvert.GetTimeFromUnixTimeSeconds( secondTs ), Convert.ToDateTimeOrNullFromObject( secondTs ) );
        Assert.Equal( TimeConvert.GetTimeFromUnixTimeMilliseconds( millisecondTs ), Convert.ToDateTimeOrNullFromObject( millisecondTs ) );
        Assert.Equal( new DateTime( tickValue ), Convert.ToDateTimeOrNullFromObject( tickValue ) );
        Assert.Null( Convert.ToDateTimeOrNullFromObject( long.MaxValue - 100 ) );

        // ulong
        ulong validUlongTs = 1784361600UL;
        ulong overLongMaxValue = (ulong)long.MaxValue + 1;
        Assert.Equal( TimeConvert.GetTimeFromUnixTimeSeconds( (long)validUlongTs ), Convert.ToDateTimeOrNullFromObject( validUlongTs ) );
        Assert.Null( Convert.ToDateTimeOrNullFromObject( overLongMaxValue ) );

        // 装箱可空类型
        Assert.Equal( TimeConvert.GetTimeFromUnixTimeSeconds( 1784361600L ), Convert.ToDateTimeOrNullFromObject( (long?)1784361600L ) );
        Assert.Null( Convert.ToDateTimeOrNullFromObject( (long?)long.MaxValue - 1 ) );
    }

    #endregion

    #region ToGuid

    /// <summary>
    /// 转换为Guid
    /// </summary>
    [Fact]
    public void TestToGuid() {
        Assert.Equal( new Guid( "B9EB56E9-B720-40B4-9425-00483D311DDC" ), Convert.ToGuidOrNull( "B9EB56E9-B720-40B4-9425-00483D311DDC" ) );
    }

    #endregion

    #region ToGuidOrNull

    /// <summary>
    /// 转换为可空Guid
    /// </summary>
    [Fact]
    public void TestToGuidOrNull() {
        // 空值和无效值
        Assert.Null( Convert.ToGuidOrNull<string>( null ) );
        Assert.Null( Convert.ToGuidOrNull( "" ) );
        Assert.Null( Convert.ToGuidOrNull( "abc" ) );
        Assert.Null( Convert.ToGuidOrNull( "invalid-guid" ) );
        Assert.Null( Convert.ToGuidOrNull( "123" ) );
        Assert.Null( Convert.ToGuidOrNull( "   " ) );
        Assert.Null( Convert.ToGuidOrNull( "\t" ) );
        Assert.Null( Convert.ToGuidOrNull( "\n" ) );
        Assert.Null( Convert.ToGuidOrNull( "0x" ) );
        Assert.Null( Convert.ToGuidOrNull( "0x123" ) );
        Assert.Null( Convert.ToGuidOrNull( "0x12345678123412341234123456789abc0" ) );
        Assert.Null( Convert.ToGuidOrNull( "0x12345678123412341234123456789ab" ) );
        Assert.Null( Convert.ToGuidOrNull( "12345678-1234-1234-1234-123456789ab" ) );
        Assert.Null( Convert.ToGuidOrNull( "12345678-1234-1234-1234-123456789abcd" ) );
        Assert.Null( Convert.ToGuidOrNull( "12345678-1234-1234-1234-123456789abc-extra" ) );
        Assert.Null( Convert.ToGuidOrNull( "g2345678-1234-1234-1234-123456789abc" ) );
        Assert.Null( Convert.ToGuidOrNull( "12345678-1234-1234-1234-123456789abg" ) );
        Assert.Null( Convert.ToGuidOrNull( new byte[0] ) );
        Assert.Null( Convert.ToGuidOrNull( new byte[15] ) );
        Assert.Equal( Guid.Empty, Convert.ToGuidOrNull( new byte[17] ) );
        Assert.Null( Convert.ToGuidOrNull( "12345678_1234_1234_1234_123456789abc" ) );
        Assert.Null( Convert.ToGuidOrNull( "12345678.1234.1234.1234.123456789abc" ) );

        // 各种格式
        Assert.Equal( Guid.Parse( "12345678-1234-1234-1234-123456789abc" ), Convert.ToGuidOrNull( "12345678-1234-1234-1234-123456789abc" ) );
        Assert.Equal( Guid.Parse( "12345678-1234-1234-1234-123456789abc" ), Convert.ToGuidOrNull( "12345678123412341234123456789abc" ) );
        Assert.Equal( Guid.Parse( "12345678-1234-1234-1234-123456789abc" ), Convert.ToGuidOrNull( "{12345678-1234-1234-1234-123456789abc}" ) );
        Assert.Equal( Guid.Parse( "12345678-1234-1234-1234-123456789abc" ), Convert.ToGuidOrNull( "(12345678-1234-1234-1234-123456789abc)" ) );
        Assert.Equal( Guid.Parse( "12345678-1234-1234-1234-123456789abc" ), Convert.ToGuidOrNull( "0x12345678123412341234123456789abc" ) );
        Assert.Equal( Guid.Parse( "A1B2C3D4-E5F6-7890-ABCD-EF1234567890" ), Convert.ToGuidOrNull( "A1B2C3D4E5F67890ABCDEF1234567890" ) );

        // 大小写测试
        Assert.Equal( Guid.Parse( "12345678-1234-1234-1234-123456789abc" ), Convert.ToGuidOrNull( "12345678-1234-1234-1234-123456789ABC" ) );
        Assert.Equal( Guid.Parse( "12345678-1234-1234-1234-123456789abc" ), Convert.ToGuidOrNull( "12345678-1234-1234-1234-123456789abc" ) );
        Assert.Equal( Guid.Parse( "12345678-1234-1234-1234-123456789abc" ), Convert.ToGuidOrNull( "12345678123412341234123456789ABC" ) );
        Assert.Equal( Guid.Parse( "12345678-1234-1234-1234-123456789abc" ), Convert.ToGuidOrNull( "12345678123412341234123456789abc" ) );
        Assert.Equal( Guid.Parse( "A1B2C3D4-E5F6-7890-ABCD-EF1234567890" ), Convert.ToGuidOrNull( "a1B2c3D4E5F67890ABcDEF1234567890" ) );

        // 字节数组
        byte[] bytes = { 0x78, 0x56, 0x34, 0x12, 0x34, 0x12, 0x34, 0x12, 0x12, 0x34, 0x12, 0x34, 0x56, 0x78, 0x9a, 0xbc };
        Assert.Equal( Guid.Parse( "12345678-1234-1234-1234-123456789abc" ), Convert.ToGuidOrNull( bytes ) );

        // Guid 类型直接转换
        Guid testGuid = Guid.Parse( "12345678-1234-1234-1234-123456789abc" );
        Assert.Equal( testGuid, Convert.ToGuidOrNull( testGuid ) );

        // Guid.Empty
        Assert.Equal( Guid.Empty, Convert.ToGuidOrNull( Guid.Empty ) );
        Assert.Equal( Guid.Empty, Convert.ToGuidOrNull( new byte[16] ) );
        Assert.Equal( Guid.Empty, Convert.ToGuidOrNull( "00000000-0000-0000-0000-000000000000" ) );
        Assert.Equal( Guid.Empty, Convert.ToGuidOrNull( "00000000000000000000000000000000" ) );
        Assert.Equal( Guid.Empty, Convert.ToGuidOrNull( "{00000000-0000-0000-0000-000000000000}" ) );
        Assert.Equal( Guid.Empty, Convert.ToGuidOrNull( "(00000000-0000-0000-0000-000000000000)" ) );
        Assert.Equal( Guid.Empty, Convert.ToGuidOrNull( "0x00000000000000000000000000000000" ) );

        // 最大 Guid 值
        Assert.Equal( Guid.Parse( "ffffffff-ffff-ffff-ffff-ffffffffffff" ), Convert.ToGuidOrNull( "ffffffff-ffff-ffff-ffff-ffffffffffff" ) );
        Assert.Equal( Guid.Parse( "ffffffff-ffff-ffff-ffff-ffffffffffff" ), Convert.ToGuidOrNull( "0xffffffffffffffffffffffffffffffff" ) );

        // 空格处理
        Assert.Equal( Guid.Parse( "12345678-1234-1234-1234-123456789abc" ), Convert.ToGuidOrNull( "  12345678-1234-1234-1234-123456789abc  " ) );
        Assert.Equal( Guid.Parse( "12345678-1234-1234-1234-123456789abc" ), Convert.ToGuidOrNull( "\t12345678-1234-1234-1234-123456789abc\t" ) );

        // 前导/尾随空格
        Assert.Equal( Guid.Parse( "12345678-1234-1234-1234-123456789abc" ), Convert.ToGuidOrNull( "  {12345678-1234-1234-1234-123456789abc}  " ) );
        Assert.Equal( Guid.Parse( "12345678-1234-1234-1234-123456789abc" ), Convert.ToGuidOrNull( "  (12345678-1234-1234-1234-123456789abc)  " ) );

        // 混用大小写的十六进制
        Assert.Equal( Guid.Parse( "12345678-1234-1234-1234-123456789abc" ), Convert.ToGuidOrNull( "0x12345678123412341234123456789ABC" ) );
        Assert.Equal( Guid.Parse( "12345678-1234-1234-1234-123456789abc" ), Convert.ToGuidOrNull( "0x12345678123412341234123456789abc" ) );
        Assert.Equal( Guid.Parse( "12345678-1234-1234-1234-123456789abc" ), Convert.ToGuidOrNull( "0X12345678123412341234123456789abc" ) );
    }

    #endregion

    #region ToGuidOrNullFromObject

    /// <summary>
    /// 测试转换为可空 Guid - object
    /// </summary>
    [Fact]
    public void TestToGuidOrNullFromObject() {
        // null、未知对象
        Assert.Null( Convert.ToGuidOrNullFromObject( null ) );
        Assert.Null( Convert.ToGuidOrNullFromObject( new object() ) );

        // Guid 原生类型
        Guid targetGuid = Guid.Parse( "3F2504E0-4F89-11D3-9A0C-0305E82C3301" );
        Assert.Equal( targetGuid, Convert.ToGuidOrNullFromObject( targetGuid ) );

        // 合法字符串解析
        string validGuidText = "3F2504E0-4F89-11D3-9A0C-0305E82C3301";
        Assert.Equal( targetGuid, Convert.ToGuidOrNullFromObject( validGuidText ) );
        // 非法字符串返回 null
        Assert.Null( Convert.ToGuidOrNullFromObject( "abc123-not-guid" ) );

        // byte[] 二进制读取
        byte[] guidBuffer = targetGuid.ToByteArray();
        Assert.Equal( targetGuid, Convert.ToGuidOrNullFromObject( guidBuffer ) );
        Assert.Null( Convert.ToGuidOrNullFromObject( new byte[0] ) );
        Assert.Null( Convert.ToGuidOrNullFromObject( new byte[15] ) );

        // 可空Guid装箱
        Assert.Equal( targetGuid, Convert.ToGuidOrNullFromObject( (Guid?)targetGuid ) );
        Assert.Null( Convert.ToGuidOrNullFromObject( (Guid?)null ) );
    }

    #endregion

    #region ToBytes

    /// <summary>
    /// 测试转换为字节数组
    /// </summary>
    [Fact]
    public void TestToBytes() {
        // 1. 空值与非法类型拦截
        Assert.Null( Convert.ToBytes<string>( null ) );
        Assert.Null( Convert.ToBytes<int?>( null ) );
        Assert.Null( Convert.ToBytes<Guid?>( null ) );
        Assert.Null( Convert.ToBytes<object>( new object() ) );

        // 2. byte[] 直接返回（引用相等）
        byte[] originalBytes = new byte[] { 1, 2, 3, 4 };
        Assert.Same( originalBytes, Convert.ToBytes<byte[]>( originalBytes ) );

        // 3. 基础数值类型（默认小端序）
        // bool (1字节)
        Assert.Equal( new byte[] { 1 }, Convert.ToBytes( true ) );
        Assert.Equal( new byte[] { 0 }, Convert.ToBytes( false ) );

        // byte (1字节)
        Assert.Equal( new byte[] { 0xCC }, Convert.ToBytes( (byte)0xCC ) );

        // sbyte (1字节)
        Assert.Equal( new byte[] { 0xF0 }, Convert.ToBytes( (sbyte)-16 ) );

        // char (2字节 UTF16)
        Assert.Equal( new byte[] { 0x41, 0x00 }, Convert.ToBytes( 'A' ) );
        Assert.Equal( new byte[] { 0x00, 0x41 }, Convert.ToBytes( 'A', isLittleEndian: false ) );

        // short (2字节，小端序)
        Assert.Equal( new byte[] { 0xFF, 0x7F }, Convert.ToBytes( (short)32767 ) );
        Assert.Equal( new byte[] { 0x7F, 0xFF }, Convert.ToBytes( (short)32767, isLittleEndian: false ) );

        // ushort (2字节)
        Assert.Equal( new byte[] { 0xFF, 0xFF }, Convert.ToBytes( (ushort)65535 ) );
        Assert.Equal( new byte[] { 0xFF, 0xFF }, Convert.ToBytes( (ushort)65535, isLittleEndian: false ) );

        // int (4字节，小端序)
        Assert.Equal( new byte[] { 0x78, 0x56, 0x34, 0x12 }, Convert.ToBytes( 0x12345678 ) );
        Assert.Equal( new byte[] { 0x12, 0x34, 0x56, 0x78 }, Convert.ToBytes( 0x12345678, isLittleEndian: false ) );

        // uint (4字节)
        Assert.Equal( new byte[] { 0xAA, 0xBB, 0xCC, 0xDD }, Convert.ToBytes( 0xDDCCBBAAU ) );
        Assert.Equal( new byte[] { 0xDD, 0xCC, 0xBB, 0xAA }, Convert.ToBytes( 0xDDCCBBAAU, isLittleEndian: false ) );

        // long (8字节，小端序)
        Assert.Equal( new byte[] { 0x01, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 }, Convert.ToBytes( 1L ) );
        Assert.Equal( new byte[] { 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x01 }, Convert.ToBytes( 1L, isLittleEndian: false ) );

        // ulong (8字节)
        Assert.Equal( new byte[] { 0x02, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 }, Convert.ToBytes( 2UL ) );

        // float (4字节)
        Assert.Equal( 4, Convert.ToBytes( 1.23f ).Length );

        // double (8字节)
        Assert.Equal( 8, Convert.ToBytes( 1.23d ).Length );

        // decimal (16字节)
        Assert.Equal( 16, Convert.ToBytes( 123.45m ).Length );

        // 4. 可空数值类型 (Nullable)
        // bool?
        bool? nullableBoolTrue = true;
        bool? nullableBoolFalse = false;
        bool? nullBool = null;
        Assert.Equal( new byte[] { 1 }, Convert.ToBytes( nullableBoolTrue ) );
        Assert.Equal( new byte[] { 0 }, Convert.ToBytes( nullableBoolFalse ) );
        Assert.Null( Convert.ToBytes( nullBool ) );

        // byte?
        byte? nullableByte = 0xDD;
        byte? nullByte = null;
        Assert.Equal( new byte[] { 0xDD }, Convert.ToBytes( nullableByte ) );
        Assert.Null( Convert.ToBytes( nullByte ) );

        // sbyte?
        sbyte? nullableSByte = -5;
        sbyte? nullSByte = null;
        Assert.Equal( new byte[] { 0xFB }, Convert.ToBytes( nullableSByte ) );
        Assert.Null( Convert.ToBytes( nullSByte ) );

        // char?
        char? nullableChar = '中';
        char? nullChar = null;
        Assert.Equal( 2, Convert.ToBytes( nullableChar, true ).Length );
        Assert.Null( Convert.ToBytes( nullChar ) );

        // short?
        short? nullableShort = 123;
        short? nullShort = null;
        Assert.Equal( new byte[] { 0x7B, 0x00 }, Convert.ToBytes( nullableShort ) );
        Assert.Null( Convert.ToBytes( nullShort ) );

        // ushort?
        ushort? nullableUShort = 65535;
        ushort? nullUShort = null;
        Assert.Equal( new byte[] { 0xFF, 0xFF }, Convert.ToBytes( nullableUShort ) );
        Assert.Null( Convert.ToBytes( nullUShort ) );

        // int?
        int? nullableInt = 123;
        int? nullInt = null;
        Assert.Equal( new byte[] { 0x7B, 0x00, 0x00, 0x00 }, Convert.ToBytes( nullableInt ) );
        Assert.Null( Convert.ToBytes( nullInt ) );

        // uint?
        uint? nullableUInt = 0x12345678U;
        uint? nullUInt = null;
        Assert.Equal( new byte[] { 0x78, 0x56, 0x34, 0x12 }, Convert.ToBytes( nullableUInt ) );
        Assert.Null( Convert.ToBytes( nullUInt ) );

        // long?
        long? nullableLong = 123456L;
        long? nullLong = null;
        Assert.Equal( 8, Convert.ToBytes( nullableLong ).Length );
        Assert.Null( Convert.ToBytes( nullLong ) );

        // ulong?
        ulong? nullableULong = 999UL;
        ulong? nullULong = null;
        Assert.Equal( 8, Convert.ToBytes( nullableULong ).Length );
        Assert.Null( Convert.ToBytes( nullULong ) );

        // float?
        float? nullableFloat = 3.14f;
        float? nullFloat = null;
        Assert.Equal( 4, Convert.ToBytes( nullableFloat ).Length );
        Assert.Null( Convert.ToBytes( nullFloat ) );

        // double?
        double? nullableDouble = Math.E;
        double? nullDouble = null;
        Assert.Equal( 8, Convert.ToBytes( nullableDouble ).Length );
        Assert.Null( Convert.ToBytes( nullDouble ) );

        // decimal?
        decimal? nullableDecimal = 99.99m;
        decimal? nullDecimal = null;
        Assert.Equal( 16, Convert.ToBytes( nullableDecimal ).Length );
        Assert.Null( Convert.ToBytes( nullDecimal ) );

        // Guid? 测试
        Guid? nullGuid = null;
        Assert.Null( Convert.ToBytes( nullGuid ) );
        Guid testGuid = Guid.NewGuid();
        Assert.Equal( 16, Convert.ToBytes( testGuid ).Length );
        Assert.Equal( 16, Convert.ToBytes( (Guid?)testGuid ).Length );

        // 5. DateTime 测试 (Ticks 8字节)
        DateTime dt = new DateTime( 2024, 1, 1, 0, 0, 0, DateTimeKind.Utc );
        byte[] dtBytes = Convert.ToBytes( dt );
        Assert.Equal( 8, dtBytes.Length );
        DateTime? nullableDt = dt;
        DateTime? nullDt = null;
        Assert.Equal( 8, Convert.ToBytes( nullableDt ).Length );
        Assert.Null( Convert.ToBytes( nullDt ) );

        // 6. 字符串转换 (默认 UTF-8)
        Assert.Equal( new byte[] { 0x68, 0x65, 0x6C, 0x6C, 0x6F }, Convert.ToBytes( "hello" ) );
        Assert.Equal( new byte[] { 0xE4, 0xBD, 0xA0, 0xE5, 0xA5, 0xBD }, Convert.ToBytes( "你好" ) );
        Assert.Empty( Convert.ToBytes( string.Empty ) );
        Assert.Null( Convert.ToBytes<string>( null ) );
    }

    #endregion

    #region ToGuidList

    /// <summary>
    /// 转换为Guid集合
    /// </summary>
    [Fact]
    public void TestToGuidList() {
        Assert.Empty( Convert.ToGuidList( null ) );
        Assert.Empty( Convert.ToGuidList( "" ) );

        const string guid = "83B0233C-A24F-49FD-8083-1337209EBC9A";
        Assert.Single( Convert.ToGuidList( guid ) );
        Assert.Equal( new Guid( guid ), Convert.ToGuidList( guid )[0] );

        const string guid2 = "    83B0233C-A24F-49FD-8083-1337209EBC9A   ,    EAB523C6-2FE7-47BE-89D5-C6D440C3033A   ";
        Assert.Equal( 2, Convert.ToGuidList( guid2 ).Count );
        Assert.Equal( new Guid( "83B0233C-A24F-49FD-8083-1337209EBC9A" ), Convert.ToGuidList( guid2 )[0] );
        Assert.Equal( new Guid( "EAB523C6-2FE7-47BE-89D5-C6D440C3033A" ), Convert.ToGuidList( guid2 )[1] );
    }

    /// <summary>
    /// 转换为Guid集合
    /// </summary>
    [Fact]
    public void TestToGuidList_2() {
        const string guid = "  83B0233C-A24F-49FD-8083-1337209EBC9A  ,  ,  ,  ,  ,  EAB523C6-2FE7-47BE-89D5-C6D440C3033A  ,   , , , ";
        Assert.Equal( 2, Convert.ToGuidList( guid ).Count );
        Assert.Equal( new Guid( "83B0233C-A24F-49FD-8083-1337209EBC9A" ), Convert.ToGuidList( guid )[0] );
        Assert.Equal( new Guid( "EAB523C6-2FE7-47BE-89D5-C6D440C3033A" ), Convert.ToGuidList( guid )[1] );
    }

    #endregion

    #region ToList

    /// <summary>
    /// 泛型集合转换
    /// </summary>
    [Fact]
    public void TestToList() {
        Assert.Empty( Convert.ToList<string>( null ) );
        Assert.Single( Convert.ToList<string>( "1" ) );
        Assert.Equal( 2, Convert.ToList<string>( "1,2" ).Count );
        Assert.Equal( 2, Convert.ToList<int>( " 1, 2 " )[1] );
    }

    #endregion

    #region To

    /// <summary>
    /// 测试通用泛型转换
    /// </summary>
    [Fact]
    public void TestTo_1() {
        Assert.Equal( string.Empty, Convert.To<string>( "" ) );
        Assert.Equal( "1A", Convert.To<string>( "1A" ) );
        Assert.Equal( 0, Convert.To<int>( (object)null ) );
        Assert.Equal( 0, Convert.To<int>( "" ) );
        Assert.Equal( 0, Convert.To<int>( "2A" ) );
        Assert.Equal( 1, Convert.To<int>( "1" ) );
        Assert.Null( Convert.To<int?>( (object)null ) );
        Assert.Null( Convert.To<int?>( "" ) );
        Assert.Null( Convert.To<int?>( "3A" ) );
        Assert.Equal( Guid.Empty, Convert.To<Guid>( "" ) );
        Assert.Equal( Guid.Empty, Convert.To<Guid>( "4A" ) );
        Assert.Equal( new Guid( "B9EB56E9-B720-40B4-9425-00483D311DDC" ), Convert.To<Guid>( "B9EB56E9-B720-40B4-9425-00483D311DDC" ) );
        Assert.Equal( new Guid( "B9EB56E9-B720-40B4-9425-00483D311DDC" ), Convert.To<Guid?>( "B9EB56E9-B720-40B4-9425-00483D311DDC" ) );
        Assert.Equal( 12.5, Convert.To<double>( "12.5" ) );
        Assert.Equal( 12.5, Convert.To<double?>( "12.5" ) );
        Assert.Equal( 12.5M, Convert.To<decimal>( "12.5" ) );
        Assert.True( Convert.To<bool>( "true" ) );
        Assert.Equal( new DateTime( 2000, 1, 1 ), Convert.To<DateTime>( "2000-1-1" ) );
        Assert.Equal( new DateTime( 2000, 1, 1 ), Convert.To<DateTime?>( "2000-1-1" ) );
        var guid = Guid.NewGuid();
        Assert.Equal( guid.ToString(), Convert.To<string>( guid ) );
        Assert.Equal( EnumSample.C, Convert.To<EnumSample>( "c" ) );
    }

    /// <summary>
    /// 测试通用泛型转换 - 双泛型参数重载
    /// </summary>
    [Fact]
    public void TestTo_2() {
        // 所有类型null输入，统一返回默认值
        Assert.Equal( default( bool ), Convert.To<object, bool>( null ) );
        Assert.Equal( default( bool? ), Convert.To<string, bool?>( null ) );
        Assert.Equal( default( sbyte? ), Convert.To<string, sbyte?>( null ) );
        Assert.Equal( default( int ), Convert.To<string, int>( null ) );
        Assert.Equal( default( long ), Convert.To<string, long>( null ) );
        Assert.Equal( default( float ), Convert.To<string, float>( null ) );
        Assert.Equal( default( decimal ), Convert.To<string, decimal>( null ) );
        Assert.Equal( default( DateTime ), Convert.To<string, DateTime>( null ) );
        Assert.Equal( default( Guid ), Convert.To<string, Guid>( null ) );
        Assert.Equal( default( string ), Convert.To<object, string>( null ) );
        Assert.Equal( default( byte[] ), Convert.To<string, byte[]>( null ) );
        Assert.Equal( default( TestStatus ), Convert.To<object, TestStatus>( null ) );

        // 返回值为bool、bool?
        Assert.True( Convert.To<int, bool>( 1 ) );
        Assert.False( Convert.To<string, bool>( "0" ) );
        Assert.True( Convert.To<string, bool>( "true" ) );
        Assert.True( Convert.To<string, bool?>( "1" ).Value );
        Assert.False( Convert.To<string, bool?>( "false" ).Value );

        // 返回值为byte、byte?
        Assert.Equal( (byte)123, Convert.To<string, byte>( "123" ) );
        Assert.Equal( (byte)255, Convert.To<int, byte>( 255 ) );
        Assert.Equal( (byte)50, Convert.To<string, byte?>( "50" ).Value );

        // 返回值为sbyte、sbyte?
        Assert.Equal( (sbyte)-50, Convert.To<string, sbyte>( "-50" ) );
        Assert.Equal( (sbyte)100, Convert.To<int, sbyte>( 100 ) );
        Assert.Equal( (sbyte)-10, Convert.To<string, sbyte?>( "-10" ).Value );

        // 返回值为short、short?
        Assert.Equal( (short)-999, Convert.To<string, short>( "-999" ) );
        Assert.Equal( (short)1234, Convert.To<int, short>( 1234 ) );
        Assert.Equal( (short)500, Convert.To<string, short?>( "500" ).Value );

        // 返回值为ushort、ushort?
        Assert.Equal( (ushort)999, Convert.To<string, ushort>( "999" ) );
        Assert.Equal( (ushort)1234, Convert.To<int, ushort>( 1234 ) );
        Assert.Equal( (ushort)600, Convert.To<string, ushort?>( "600" ).Value );

        // 返回值为int、int?
        Assert.Equal( 12345, Convert.To<string, int>( "12345" ) );
        Assert.Equal( -9876, Convert.To<long, int>( -9876L ) );
        Assert.Equal( 54321, Convert.To<string, int?>( "54321" ).Value );

        // 返回值为uint、uint?
        Assert.Equal( 12345U, Convert.To<string, uint>( "12345" ) );
        Assert.Equal( 999U, Convert.To<int, uint>( 999 ) );
        Assert.Equal( 777U, Convert.To<string, uint?>( "777" ).Value );

        // 返回值为long、long?
        Assert.Equal( 123456789L, Convert.To<string, long>( "123456789" ) );
        Assert.Equal( -987654321L, Convert.To<int, long>( -987654321 ) );
        Assert.Equal( 55555L, Convert.To<string, long?>( "55555" ).Value );

        // 返回值为ulong、ulong?
        Assert.Equal( 123456789UL, Convert.To<string, ulong>( "123456789" ) );
        Assert.Equal( 888UL, Convert.To<int, ulong>( 888 ) );
        Assert.Equal( 666UL, Convert.To<string, ulong?>( "666" ).Value );

        // 返回值为float、float?，浮点增加精度误差容限
        Assert.Equal( 123.45f, Convert.To<string, float>( "123.45" ), 0.0001f );
        Assert.Equal( 99.9f, Convert.To<double, float>( 99.9d ), 0.0001f );
        Assert.Equal( 50.5f, Convert.To<string, float?>( "50.5" ).Value, 0.0001f );

        // 返回值为double、double?，浮点增加精度误差容限
        Assert.Equal( 1234.56d, Convert.To<string, double>( "1234.56" ), 0.0001d );
        Assert.Equal( 77.7d, Convert.To<float, double>( 77.7f ), 0.0001d );
        Assert.Equal( 10.1d, Convert.To<string, double?>( "10.1" ).Value, 0.0001d );

        // 返回值为decimal、decimal?
        Assert.Equal( 12345.67m, Convert.To<string, decimal>( "12345.67" ) );
        Assert.Equal( 999.99m, Convert.To<double, decimal>( 999.99d ) );
        Assert.Equal( 500.5m, Convert.To<string, decimal?>( "500.5" ).Value );

        // 返回值为DateTime、DateTime?
        string dateStr = "2026-07-13";
        DateTime expectDt = new DateTime( 2026, 7, 13 );
        Assert.Equal( expectDt, Convert.To<string, DateTime>( dateStr ) );
        Assert.Equal( expectDt, Convert.To<string, DateTime?>( dateStr ).Value );

        // 返回值为Guid、Guid?，支持字符串、16字节数组输入
        string guidStr = "c70a7d6e-8f32-41b1-9d05-2f8e44ac0011";
        Guid expectGuid = Guid.Parse( guidStr );
        Assert.Equal( expectGuid, Convert.To<string, Guid>( guidStr ) );
        Assert.Equal( expectGuid, Convert.To<string, Guid?>( guidStr ).Value );
        byte[] guidBuf = new byte[16] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16 };
        Assert.Equal( new Guid( guidBuf ), Convert.To<byte[], Guid>( guidBuf ) );

        // 返回值为string，各类类型转字符串
        Assert.Equal( "12345", Convert.To<int, string>( 12345 ) );
        Assert.Equal( "Success", Convert.To<TestStatus, string>( TestStatus.Success ) );

        // 返回值为枚举类型TestStatus
        Assert.Equal( TestStatus.Success, Convert.To<int, TestStatus>( 2 ) );
        Assert.Equal( TestStatus.Fail, Convert.To<string, TestStatus>( "Fail" ) );
        Assert.Equal( TestStatus.Running, Convert.To<object, TestStatus>( 1 ) );

        // TInput为object装箱对象场景
        object boxInt = 2;
        Assert.Equal( TestStatus.Success, Convert.To<object, TestStatus>( boxInt ) );
        object boxStr = "3";
        Assert.Equal( TestStatus.Fail, Convert.To<object, TestStatus>( boxStr ) );
        object boxGuid = expectGuid;
        Assert.Equal( expectGuid, Convert.To<object, Guid>( boxGuid ) );
        object boxEnum = TestStatus.Running;
        Assert.Equal( 1, Convert.To<object, int>( boxEnum ) );

        //返回object
        Assert.Equal( 1, Convert.To<int, object>( 1 ) );
    }

    /// <summary>
    /// 测试通用泛型转换 - object参数重载
    /// </summary>
    [Fact]
    public void TestTo_3() {
        // 1. null输入全部返回默认值
        Assert.Equal( default( bool ), Convert.To<bool>( (object)null ) );
        Assert.Equal( default( byte ), Convert.To<byte>( (object)null ) );
        Assert.Equal( default( sbyte ), Convert.To<sbyte>( (object)null ) );
        Assert.Equal( default( short ), Convert.To<short>( (object)null ) );
        Assert.Equal( default( ushort ), Convert.To<ushort>( (object)null ) );
        Assert.Equal( default( int ), Convert.To<int>( (object)null ) );
        Assert.Equal( default( uint ), Convert.To<uint>( (object)null ) );
        Assert.Equal( default( long ), Convert.To<long>( (object)null ) );
        Assert.Equal( default( ulong ), Convert.To<ulong>( (object)null ) );
        Assert.Equal( default( float ), Convert.To<float>( (object)null ) );
        Assert.Equal( default( double ), Convert.To<double>( (object)null ) );
        Assert.Equal( default( decimal ), Convert.To<decimal>( (object)null ) );
        Assert.Equal( default( DateTime ), Convert.To<DateTime>( (object)null ) );
        Assert.Equal( default( Guid ), Convert.To<Guid>( (object)null ) );
        Assert.Equal( default( string ), Convert.To<string>( (object)null ) );

        // 2. 同类型直通
        object boolObj = true;
        Assert.True( Convert.To<bool>( boolObj ) );
        object intObj = 123;
        Assert.Equal( 123, Convert.To<int>( intObj ) );
        object strObj = "demo";
        Assert.Equal( "demo", Convert.To<string>( strObj ) );
        object dtSame = new DateTime( 2026, 1, 1 );
        Assert.Equal( dtSame, Convert.To<DateTime>( dtSame ) );
        Guid guidSame = Guid.NewGuid();
        Assert.Equal( guidSame, Convert.To<Guid>( guidSame ) );

        // 3. 常用类型
        Assert.True( Convert.To<bool>( "true" ) );
        Assert.False( Convert.To<bool>( 0 ) );
        Assert.Equal( 66, Convert.To<int>( "66" ) );
        Assert.Equal( 123L, Convert.To<long>( 123 ) );
        Assert.Equal( 9.9d, Convert.To<double>( "9.9" ) );
        Assert.Equal( 10.5m, Convert.To<decimal>( 10.5 ) );
        DateTime dtRes = Convert.To<DateTime>( "2026-07-01" );
        Assert.Equal( 2026, dtRes.Year );
        Guid targetGuid = Guid.Parse( "00000001-0000-0000-0000-000000000000" );
        Assert.Equal( targetGuid, Convert.To<Guid>( "00000001-0000-0000-0000-000000000000" ) );

        // 4. 不常用类型
        Assert.Equal( (byte)12, Convert.To<byte>( "12" ) );
        Assert.Equal( (sbyte)-5, Convert.To<sbyte>( "-5" ) );
        Assert.Equal( (short)-99, Convert.To<short>( "-99" ) );
        Assert.Equal( (ushort)200, Convert.To<ushort>( "200" ) );
        Assert.Equal( 500U, Convert.To<uint>( "500" ) );
        Assert.Equal( 8888UL, Convert.To<ulong>( "8888" ) );
        Assert.Equal( 2.2f, Convert.To<float>( "2.2" ) );

        // 5. 目标类型为string
        Assert.Equal( "100", Convert.To<string>( 100 ) );
        Assert.Equal( "False", Convert.To<string>( false ) );

        // 6. 枚举转换 使用TestStatus
        Assert.Equal( TestStatus.Running, Convert.To<TestStatus>( 1 ) );
        Assert.Equal( TestStatus.Success, Convert.To<TestStatus>( "Success" ) );
        Assert.Equal( TestStatus.Fail, Convert.To<TestStatus>( 3L ) );
        Assert.Equal( TestStatus.None, Convert.To<TestStatus>( 0 ) );

        // 7. 转换失败返回默认值
        Assert.Equal( 0, Convert.To<int>( "abc" ) );
        Assert.Equal( default( byte ), Convert.To<byte>( "9999" ) );
        Assert.Equal( default( Guid ), Convert.To<Guid>( "wrong-guid" ) );
        Assert.Equal( default( DateTime ), Convert.To<DateTime>( "99999-99-99" ) );
        Assert.Equal( default( TestStatus ), Convert.To<TestStatus>( "Unknown" ) );
    }
    #endregion
}