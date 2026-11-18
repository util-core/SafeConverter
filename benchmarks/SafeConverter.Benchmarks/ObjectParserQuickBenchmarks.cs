using System;
using System.Globalization;
using System.Text;
using BenchmarkDotNet.Attributes;
using SafeConverter;
using SafeConverter.Internal;

namespace SafeConverterBenchmarks;

/// <summary>
/// object 类型推断快速基准:bool/整数/浮点/Guid/日期时间/时长/文本回退两条入口
/// </summary>
[MemoryDiagnoser]
[ShortRunJob]
public class ObjectParserQuickBenchmarks {
    private const NumberStyles IntegerStyle = NumberStyles.Integer | NumberStyles.AllowThousands;
    private const NumberStyles HexStyle = NumberStyles.HexNumber;
    private const NumberStyles FloatStyle = NumberStyles.Float | NumberStyles.AllowThousands;
    private static readonly CultureInfo InvariantCulture = CultureInfo.InvariantCulture;

    [Params( "bool", "int", "long_max", "ulong_max", "double", "thousands", "guid_d", "guid_n",
        "date_iso", "date_iso_t", "date_offset", "timespan", "clock", "date_named", "multidot",
        "string_short", "string_long", "string_cjk", "invalid_numeric", "nan" )]
    public string Case { get; set; }

    private string _text = string.Empty;
    private byte[] _utf8 = Array.Empty<byte>();

    [GlobalSetup]
    public void Setup() {
        _text = Case switch {
            "bool" => "true",
            "int" => "123456",
            "long_max" => "9223372036854775807",
            "ulong_max" => "18446744073709551615",
            "double" => "12345.678",
            "thousands" => "1,234,567",
            "guid_d" => "d3b07384-d9a0-4c9e-8a2b-9f9f6a1e2b3c",
            "guid_n" => "abcdef0123456789abcdef0123456789",
            "date_iso" => "2023-01-15",
            "date_iso_t" => "2023-01-15T12:34:56",
            "date_offset" => "2023-01-15T12:34:56+08:00",
            "timespan" => "1h30m",
            "clock" => "12:34:56",
            "date_named" => "Jan 15, 2023",
            "multidot" => "1.2.3",
            "string_short" => "hello",
            "string_long" => new string( 'x', 64 ),
            "string_cjk" => "你好，世界",
            "invalid_numeric" => "123abc",
            "nan" => "NaN",
            _ => "hello",
        };
        _utf8 = Encoding.UTF8.GetBytes( _text );
        ValidateLegacyResult();
    }

    [Benchmark]
    public object CharSpanParser_TryParse() {
        return CharSpanParser.TryParse<object>( _text.AsSpan(), out object value ) ? value : null;
    }

    [Benchmark]
    public object ByteSpanParser_TryParse() {
        return ByteSpanParser.TryParse<object>( _utf8, out object value ) ? value : null;
    }

    /// <summary>
    /// 优化前的顺序探测参考实现(Char),用于同轮对照
    /// </summary>
    [Benchmark]
    public object Legacy_Sequential_Char() {
        return LegacyParseChar( SpanCleaner.Clean( _text.AsSpan() ) );
    }

    /// <summary>
    /// 优化前的顺序探测参考实现(Byte),用于同轮对照
    /// </summary>
    [Benchmark]
    public object Legacy_Sequential_Byte() {
        return LegacyParseByte( SpanCleaner.Clean( _utf8 ) );
    }

    /// <summary>
    /// 校验参考实现与当前推断结果一致;ulong_max 是唯一预期差异
    /// </summary>
    private void ValidateLegacyResult() {
        object currentChar = CharSpanParser.TryParse<object>( _text.AsSpan(), out object charValue ) ? charValue : null;
        object currentByte = ByteSpanParser.TryParse<object>( _utf8, out object byteValue ) ? byteValue : null;
        object legacyChar = LegacyParseChar( SpanCleaner.Clean( _text.AsSpan() ) );
        object legacyByte = LegacyParseByte( SpanCleaner.Clean( _utf8 ) );
        if ( Case == "ulong_max" ) {
            if ( currentChar is not ulong || currentByte is not ulong )
                throw new InvalidOperationException( $"ulong_max 应推断为 ulong,实际 {currentChar?.GetType()}/{currentByte?.GetType()}" );
            if ( legacyChar is not double || legacyByte is not double )
                throw new InvalidOperationException( $"ulong_max 旧实现应推断为 double,实际 {legacyChar?.GetType()}/{legacyByte?.GetType()}" );
            return;
        }
        if ( currentChar?.GetType() != legacyChar?.GetType() || object.Equals( currentChar, legacyChar ) == false )
            throw new InvalidOperationException( $"Char 推断不一致: 当前 {currentChar}({currentChar?.GetType()}) 旧实现 {legacyChar}({legacyChar?.GetType()})" );
        if ( currentByte?.GetType() != legacyByte?.GetType() || object.Equals( currentByte, legacyByte ) == false )
            throw new InvalidOperationException( $"Byte 推断不一致: 当前 {currentByte}({currentByte?.GetType()}) 旧实现 {legacyByte}({legacyByte?.GetType()})" );
    }

    /// <summary>
    /// 旧实现:按 bool → int → long → double → Guid → DateTime → DateTimeOffset → TimeSpan → string 逐项探测
    /// </summary>
    private static object LegacyParseChar( ReadOnlySpan<char> value ) {
        if ( CharSpanParser.TryParse<bool>( value, false, out bool boolValue ) )
            return boolValue;
        if ( TryLegacyInt32( value, out int intValue ) )
            return intValue;
        if ( TryLegacyInt64( value, out long longValue ) )
            return longValue;
        if ( AsciiNumberParser.TryParseDoubleSimple( value, out double doubleValue )
            || double.TryParse( value, FloatStyle, InvariantCulture, out doubleValue ) )
            return doubleValue;
        if ( GuidTextParser.TryParse( value, out Guid guidValue ) )
            return guidValue;
        if ( CharSpanParser.TryParse<DateTime>( value, false, out DateTime dateTimeValue ) )
            return dateTimeValue;
        if ( CharSpanParser.TryParse<DateTimeOffset>( value, false, out DateTimeOffset dateTimeOffsetValue ) )
            return dateTimeOffsetValue;
        if ( CharSpanParser.TryParse<TimeSpan>( value, false, out TimeSpan timeSpanValue ) )
            return timeSpanValue;
        return value.ToString();
    }

    /// <summary>
    /// 旧实现:按 bool → int → long → double → Guid → DateTime → DateTimeOffset → TimeSpan → string 逐项探测
    /// </summary>
    private static object LegacyParseByte( ReadOnlySpan<byte> value ) {
        if ( ByteSpanParser.TryParse<bool>( value, false, out bool boolValue ) )
            return boolValue;
        if ( TryLegacyInt32( value, out int intValue ) )
            return intValue;
        if ( TryLegacyInt64( value, out long longValue ) )
            return longValue;
        if ( AsciiNumberParser.TryParseDoubleSimple( value, out double doubleValue )
            || double.TryParse( value, FloatStyle, InvariantCulture, out doubleValue ) )
            return doubleValue;
        if ( ByteSpanParser.TryParse<Guid>( value, false, out Guid guidValue ) )
            return guidValue;
        if ( ByteSpanParser.TryParse<DateTime>( value, false, out DateTime dateTimeValue ) )
            return dateTimeValue;
        if ( ByteSpanParser.TryParse<DateTimeOffset>( value, false, out DateTimeOffset dateTimeOffsetValue ) )
            return dateTimeOffsetValue;
        if ( ByteSpanParser.TryParse<TimeSpan>( value, false, out TimeSpan timeSpanValue ) )
            return timeSpanValue;
        return Encoding.UTF8.GetString( value );
    }

    /// <summary>
    /// 旧 int 核心:状态机 → 千分位 → 0x 十六进制 → BCL,不截断小数
    /// </summary>
    private static bool TryLegacyInt32( ReadOnlySpan<char> value, out int result ) {
        IntParseStatus status = AsciiNumberParser.TryParseInt32( value, false, out result );
        if ( status == IntParseStatus.Success )
            return true;
        if ( status == IntParseStatus.Overflow || status == IntParseStatus.Invalid )
            return false;
        if ( status == IntParseStatus.Grouped ) {
            status = AsciiNumberParser.TryParseInt32Grouped( value, false, out result );
            if ( status == IntParseStatus.Success )
                return true;
            if ( status == IntParseStatus.Overflow )
                return false;
        }
        if ( Validation.IsHexPrefix( value ) )
            return int.TryParse( value.Slice( 2 ), HexStyle, InvariantCulture, out result );
        return int.TryParse( value, IntegerStyle, InvariantCulture, out result );
    }

    /// <summary>
    /// 旧 int 核心:状态机 → 千分位 → 0x 十六进制 → BCL,不截断小数
    /// </summary>
    private static bool TryLegacyInt32( ReadOnlySpan<byte> value, out int result ) {
        IntParseStatus status = AsciiNumberParser.TryParseInt32( value, false, out result );
        if ( status == IntParseStatus.Success )
            return true;
        if ( status == IntParseStatus.Overflow || status == IntParseStatus.Invalid )
            return false;
        if ( status == IntParseStatus.Grouped ) {
            status = AsciiNumberParser.TryParseInt32Grouped( value, false, out result );
            if ( status == IntParseStatus.Success )
                return true;
            if ( status == IntParseStatus.Overflow )
                return false;
        }
        if ( Validation.IsHexPrefix( value ) )
            return int.TryParse( value.Slice( 2 ), HexStyle, InvariantCulture, out result );
        return int.TryParse( value, IntegerStyle, InvariantCulture, out result );
    }

    /// <summary>
    /// 旧 long 核心:状态机 → 千分位 → 0x 十六进制 → BCL,不截断小数
    /// </summary>
    private static bool TryLegacyInt64( ReadOnlySpan<char> value, out long result ) {
        IntParseStatus status = AsciiNumberParser.TryParseInt64( value, false, out result );
        if ( status == IntParseStatus.Success )
            return true;
        if ( status == IntParseStatus.Overflow || status == IntParseStatus.Invalid )
            return false;
        if ( status == IntParseStatus.Grouped ) {
            status = AsciiNumberParser.TryParseInt64Grouped( value, false, out result );
            if ( status == IntParseStatus.Success )
                return true;
            if ( status == IntParseStatus.Overflow )
                return false;
        }
        if ( Validation.IsHexPrefix( value ) )
            return long.TryParse( value.Slice( 2 ), HexStyle, InvariantCulture, out result );
        return long.TryParse( value, IntegerStyle, InvariantCulture, out result );
    }

    /// <summary>
    /// 旧 long 核心:状态机 → 千分位 → 0x 十六进制 → BCL,不截断小数
    /// </summary>
    private static bool TryLegacyInt64( ReadOnlySpan<byte> value, out long result ) {
        IntParseStatus status = AsciiNumberParser.TryParseInt64( value, false, out result );
        if ( status == IntParseStatus.Success )
            return true;
        if ( status == IntParseStatus.Overflow || status == IntParseStatus.Invalid )
            return false;
        if ( status == IntParseStatus.Grouped ) {
            status = AsciiNumberParser.TryParseInt64Grouped( value, false, out result );
            if ( status == IntParseStatus.Success )
                return true;
            if ( status == IntParseStatus.Overflow )
                return false;
        }
        if ( Validation.IsHexPrefix( value ) )
            return long.TryParse( value.Slice( 2 ), HexStyle, InvariantCulture, out result );
        return long.TryParse( value, IntegerStyle, InvariantCulture, out result );
    }
}
