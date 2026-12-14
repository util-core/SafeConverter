using System;
using System.Globalization;
using System.Text;
using BenchmarkDotNet.Attributes;
using SafeConverter;
using SafeConverter.Internal;

namespace SafeConverterBenchmarks;

/// <summary>
/// byte 解析内核泛型化 A/B 对照:冻结的旧手写实现与新泛型内核同轮背靠背测量
/// </summary>
[MemoryDiagnoser]
[ShortRunJob]
public class ByteCoreAblBenchmarks {
    [Params( "digits", "fraction" )]
    public string Case { get; set; }

    private string _text = string.Empty;
    private byte[] _utf8 = Array.Empty<byte>();

    [GlobalSetup]
    public void Setup() {
        _text = Case switch {
            "digits" => "123",
            "max" => "255",
            "min" => "0",
            "negative" => "-123",
            "plus" => "+123",
            "thousands" => "1,234",
            "max_thousands" => "0,255",
            "fraction" => "123.45",
            "hex" => "0x7F",
            "hex_max" => "0xFF",
            "hex_overflow" => "0x100",
            "overflow" => "256",
            "underflow" => "-1",
            "whitespace" => " 123 ",
            "multidot" => "1.2.3",
            "invalid" => "abc",
            "suffix" => "123abc",
            _ => "0",
        };
        _utf8 = Encoding.UTF8.GetBytes( _text );
    }

    [Benchmark( Baseline = true )]
    public byte Old_Char() {
        return OldTryParseByteChar( _text.AsSpan(), true, out byte value ) == IntParseStatus.Success ? value : (byte)0;
    }

    [Benchmark]
    public byte New_Char() {
        return AsciiNumberParser.TryParseByte( _text.AsSpan(), true, out byte value ) == IntParseStatus.Success ? value : (byte)0;
    }

    [Benchmark]
    public byte Old_Utf8() {
        return OldTryParseByteUtf8( _utf8, true, out byte value ) == IntParseStatus.Success ? value : (byte)0;
    }

    [Benchmark]
    public byte New_Utf8() {
        return AsciiNumberParser.TryParseByte( _utf8, true, out byte value ) == IntParseStatus.Success ? value : (byte)0;
    }

    /// <summary>
    /// 旧 char 手写实现,泛型化前的冻结参考代码
    /// </summary>
    private static IntParseStatus OldTryParseByteChar( ReadOnlySpan<char> value, bool truncateFraction, out byte result ) {
        result = 0;
        if( value.IsEmpty )
            return IntParseStatus.NotNumeric;
        int index = 0;
        bool negative = false;
        char first = value[0];
        if( first == '-' ) {
            negative = true;
            index = 1;
        }
        else if( first == '+' ) {
            index = 1;
        }
        ulong limit = byte.MaxValue;
        ulong accumulator = 0;
        int start = index;
        for( ; index < value.Length; index++ ) {
            char c = value[index];
            if( c == '.' )
                break;
            uint digit = (uint)( c - '0' );
            if( digit > 9 ) {
                if( c == ',' )
                    return index > start ? IntParseStatus.Grouped : IntParseStatus.NotNumeric;
                if( c > 0x7F || c == ' ' || c == '\t' || c == '\n' || c == '\r' || c == '\f' || c == '\v' )
                    return IntParseStatus.NotNumeric;
                if( ( c == 'x' || c == 'X' ) && index == 1 && first == '0' )
                    return IntParseStatus.NotNumeric;
                return IntParseStatus.Invalid;
            }
            accumulator = accumulator * 10 + digit;
            if( accumulator > limit )
                return IntParseStatus.Overflow;
        }
        if( index == start )
            return IntParseStatus.Invalid;
        if( index < value.Length ) {
            if( truncateFraction == false )
                return IntParseStatus.NotNumeric;
            index++;
            for( ; index < value.Length; index++ ) {
                if( (uint)( value[index] - '0' ) > 9 )
                    return IntParseStatus.Invalid;
            }
        }
        if( negative ) {
            if( accumulator != 0 )
                return IntParseStatus.Invalid;
            result = 0;
            return IntParseStatus.Success;
        }
        result = (byte)accumulator;
        return IntParseStatus.Success;
    }

    /// <summary>
    /// 旧 UTF-8 手写实现,泛型化前的冻结参考代码
    /// </summary>
    private static IntParseStatus OldTryParseByteUtf8( ReadOnlySpan<byte> value, bool truncateFraction, out byte result ) {
        result = 0;
        if( value.IsEmpty )
            return IntParseStatus.NotNumeric;
        int index = 0;
        bool negative = false;
        byte first = value[0];
        if( first == (byte)'-' ) {
            negative = true;
            index = 1;
        }
        else if( first == (byte)'+' ) {
            index = 1;
        }
        ulong limit = byte.MaxValue;
        ulong accumulator = 0;
        int start = index;
        for( ; index < value.Length; index++ ) {
            byte c = value[index];
            if( c == (byte)'.' )
                break;
            uint digit = (uint)( c - (byte)'0' );
            if( digit > 9 ) {
                if( c == (byte)',' )
                    return index > start ? IntParseStatus.Grouped : IntParseStatus.NotNumeric;
                if( c > 0x7F || c == (byte)' ' || c == (byte)'\t' || c == (byte)'\n' || c == (byte)'\r' || c == (byte)'\f' || c == (byte)'\v' )
                    return IntParseStatus.NotNumeric;
                if( ( c == (byte)'x' || c == (byte)'X' ) && index == 1 && first == (byte)'0' )
                    return IntParseStatus.NotNumeric;
                return IntParseStatus.Invalid;
            }
            accumulator = accumulator * 10 + digit;
            if( accumulator > limit )
                return IntParseStatus.Overflow;
        }
        if( index == start )
            return IntParseStatus.Invalid;
        if( index < value.Length ) {
            if( truncateFraction == false )
                return IntParseStatus.NotNumeric;
            index++;
            for( ; index < value.Length; index++ ) {
                if( (uint)( value[index] - (byte)'0' ) > 9 )
                    return IntParseStatus.Invalid;
            }
        }
        if( negative ) {
            if( accumulator != 0 )
                return IntParseStatus.Invalid;
            result = 0;
            return IntParseStatus.Success;
        }
        result = (byte)accumulator;
        return IntParseStatus.Success;
    }
}
