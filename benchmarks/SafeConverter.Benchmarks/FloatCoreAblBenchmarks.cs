using System;
using System.Text;
using BenchmarkDotNet.Attributes;
using SafeConverter;
using SafeConverter.Internal;

namespace SafeConverterBenchmarks;

/// <summary>
/// A/B 对照公共输入与冻结的旧手写实现,泛型化前的参考代码
/// </summary>
public abstract class FloatCoreAblInput {
    private const ulong MaxBeforeScale = 1844674407370955161UL;
    private const ulong MaxExactDoubleInteger = 1UL << 53;
    private const ulong MaxExactFloatInteger = 1UL << 24;
    private const ulong MaxBeforeWideScale = 1_000_000_000_000_000_000UL;
    private static readonly UInt128 DecimalMaxMantissaDiv10 = ( UInt128.MaxValue >> 32 ) / 10;
    private static readonly double[] DoublePowersOfTen = [
        1e0, 1e1, 1e2, 1e3, 1e4, 1e5, 1e6, 1e7, 1e8, 1e9, 1e10, 1e11,
        1e12, 1e13, 1e14, 1e15, 1e16, 1e17, 1e18, 1e19, 1e20, 1e21, 1e22,
    ];
    private static readonly float[] FloatPowersOfTen = [
        1e0f, 1e1f, 1e2f, 1e3f, 1e4f, 1e5f, 1e6f, 1e7f, 1e8f, 1e9f, 1e10f,
    ];

    [Params( "fraction", "wide" )]
    public string Case { get; set; }

    protected string Text = string.Empty;
    protected byte[] Utf8 = Array.Empty<byte>();

    [GlobalSetup]
    public void Setup() {
        Text = Case switch {
            "digits" => "123456",
            "fraction" => "123.456",
            // double/float 超精确范围失败,decimal 走 128 位路径
            "wide" => "9007199254740993",
            _ => "0",
        };
        Utf8 = Encoding.UTF8.GetBytes( Text );
    }

    protected static bool TryParseDoubleSimpleChar( ReadOnlySpan<char> value, out double result ) {
        result = 0;
        if( value.IsEmpty )
            return false;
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
        ulong accumulator = 0;
        int integerDigits = 0;
        int fractionDigits = 0;
        int digitCount = 0;
        bool seenDot = false;
        for( ; index < value.Length; index++ ) {
            char c = value[index];
            if( c == '.' ) {
                if( seenDot )
                    return false;
                seenDot = true;
                continue;
            }
            if( c == ',' ) {
                if( seenDot || integerDigits == 0 )
                    return false;
                continue;
            }
            uint digit = (uint)( c - '0' );
            if( digit > 9 )
                return false;
            if( seenDot ) {
                fractionDigits++;
                if( fractionDigits > 22 )
                    return false;
            }
            else {
                integerDigits++;
            }
            accumulator = accumulator * 10 + digit;
            if( accumulator > MaxExactDoubleInteger )
                return false;
            digitCount++;
        }
        if( digitCount == 0 )
            return false;
        double parsed = accumulator;
        if( fractionDigits > 0 )
            parsed /= DoublePowersOfTen[fractionDigits];
        result = negative ? -parsed : parsed;
        return true;
    }

    protected static bool TryParseDoubleSimpleUtf8( ReadOnlySpan<byte> value, out double result ) {
        result = 0;
        if( value.IsEmpty )
            return false;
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
        ulong accumulator = 0;
        int integerDigits = 0;
        int fractionDigits = 0;
        int digitCount = 0;
        bool seenDot = false;
        for( ; index < value.Length; index++ ) {
            byte c = value[index];
            if( c == (byte)'.' ) {
                if( seenDot )
                    return false;
                seenDot = true;
                continue;
            }
            if( c == (byte)',' ) {
                if( seenDot || integerDigits == 0 )
                    return false;
                continue;
            }
            uint digit = (uint)( c - (byte)'0' );
            if( digit > 9 )
                return false;
            if( seenDot ) {
                fractionDigits++;
                if( fractionDigits > 22 )
                    return false;
            }
            else {
                integerDigits++;
            }
            accumulator = accumulator * 10 + digit;
            if( accumulator > MaxExactDoubleInteger )
                return false;
            digitCount++;
        }
        if( digitCount == 0 )
            return false;
        double parsed = accumulator;
        if( fractionDigits > 0 )
            parsed /= DoublePowersOfTen[fractionDigits];
        result = negative ? -parsed : parsed;
        return true;
    }

    protected static bool TryParseFloatSimpleChar( ReadOnlySpan<char> value, out float result ) {
        result = 0;
        if( value.IsEmpty )
            return false;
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
        ulong accumulator = 0;
        int integerDigits = 0;
        int fractionDigits = 0;
        int digitCount = 0;
        bool seenDot = false;
        for( ; index < value.Length; index++ ) {
            char c = value[index];
            if( c == '.' ) {
                if( seenDot )
                    return false;
                seenDot = true;
                continue;
            }
            if( c == ',' ) {
                if( seenDot || integerDigits == 0 )
                    return false;
                continue;
            }
            uint digit = (uint)( c - '0' );
            if( digit > 9 )
                return false;
            if( seenDot ) {
                fractionDigits++;
                if( fractionDigits > 10 )
                    return false;
            }
            else {
                integerDigits++;
            }
            if( accumulator > MaxBeforeScale )
                return false;
            ulong scaled = accumulator * 10;
            if( scaled > ulong.MaxValue - digit )
                return false;
            accumulator = scaled + digit;
            digitCount++;
        }
        if( digitCount == 0 )
            return false;
        float parsed;
        if( fractionDigits > 0 ) {
            if( accumulator > MaxExactFloatInteger )
                return false;
            parsed = (float)accumulator / FloatPowersOfTen[fractionDigits];
        }
        else {
            parsed = accumulator;
        }
        result = negative ? -parsed : parsed;
        return true;
    }

    protected static bool TryParseFloatSimpleUtf8( ReadOnlySpan<byte> value, out float result ) {
        result = 0;
        if( value.IsEmpty )
            return false;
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
        ulong accumulator = 0;
        int integerDigits = 0;
        int fractionDigits = 0;
        int digitCount = 0;
        bool seenDot = false;
        for( ; index < value.Length; index++ ) {
            byte c = value[index];
            if( c == (byte)'.' ) {
                if( seenDot )
                    return false;
                seenDot = true;
                continue;
            }
            if( c == (byte)',' ) {
                if( seenDot || integerDigits == 0 )
                    return false;
                continue;
            }
            uint digit = (uint)( c - (byte)'0' );
            if( digit > 9 )
                return false;
            if( seenDot ) {
                fractionDigits++;
                if( fractionDigits > 10 )
                    return false;
            }
            else {
                integerDigits++;
            }
            if( accumulator > MaxBeforeScale )
                return false;
            ulong scaled = accumulator * 10;
            if( scaled > ulong.MaxValue - digit )
                return false;
            accumulator = scaled + digit;
            digitCount++;
        }
        if( digitCount == 0 )
            return false;
        float parsed;
        if( fractionDigits > 0 ) {
            if( accumulator > MaxExactFloatInteger )
                return false;
            parsed = (float)accumulator / FloatPowersOfTen[fractionDigits];
        }
        else {
            parsed = accumulator;
        }
        result = negative ? -parsed : parsed;
        return true;
    }

    internal static DecimalParseStatus TryParseDecimalSimpleChar( ReadOnlySpan<char> value, out decimal result ) {
        result = 0m;
        if( value.IsEmpty )
            return DecimalParseStatus.Invalid;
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
        ulong mantissa64 = 0;
        UInt128 mantissa = default;
        bool wide = false;
        int integerDigits = 0;
        int fractionDigits = 0;
        int digitCount = 0;
        bool seenDot = false;
        for( ; index < value.Length; index++ ) {
            char c = value[index];
            if( c == '.' ) {
                if( seenDot )
                    return DecimalParseStatus.Invalid;
                seenDot = true;
                continue;
            }
            if( c == ',' ) {
                if( seenDot || integerDigits == 0 )
                    return DecimalParseStatus.Invalid;
                continue;
            }
            uint digit = (uint)( c - '0' );
            if( digit > 9 )
                return DecimalParseStatus.Invalid;
            if( seenDot ) {
                fractionDigits++;
                if( fractionDigits > 28 )
                    return DecimalParseStatus.Fallback;
            }
            else {
                integerDigits++;
            }
            if( wide == false ) {
                if( mantissa64 > MaxBeforeWideScale ) {
                    wide = true;
                    mantissa = (UInt128)mantissa64 * 10 + digit;
                }
                else {
                    mantissa64 = mantissa64 * 10 + digit;
                }
            }
            else {
                if( mantissa > DecimalMaxMantissaDiv10 || ( mantissa == DecimalMaxMantissaDiv10 && digit > 5 ) ) {
                    if( seenDot == false || fractionDigits == 0 )
                        return DecimalParseStatus.Invalid;
                    return DecimalParseStatus.Fallback;
                }
                mantissa = mantissa * 10 + digit;
            }
            digitCount++;
        }
        if( digitCount == 0 )
            return DecimalParseStatus.Invalid;
        UInt128 valueBits = wide ? mantissa : mantissa64;
        unchecked {
            result = new decimal(
                (int)(uint)valueBits,
                (int)(uint)( valueBits >> 32 ),
                (int)(uint)( valueBits >> 64 ),
                negative,
                (byte)fractionDigits );
        }
        return DecimalParseStatus.Success;
    }

    internal static DecimalParseStatus TryParseDecimalSimpleUtf8( ReadOnlySpan<byte> value, out decimal result ) {
        result = 0m;
        if( value.IsEmpty )
            return DecimalParseStatus.Invalid;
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
        ulong mantissa64 = 0;
        UInt128 mantissa = default;
        bool wide = false;
        int integerDigits = 0;
        int fractionDigits = 0;
        int digitCount = 0;
        bool seenDot = false;
        for( ; index < value.Length; index++ ) {
            byte c = value[index];
            if( c == (byte)'.' ) {
                if( seenDot )
                    return DecimalParseStatus.Invalid;
                seenDot = true;
                continue;
            }
            if( c == (byte)',' ) {
                if( seenDot || integerDigits == 0 )
                    return DecimalParseStatus.Invalid;
                continue;
            }
            uint digit = (uint)( c - (byte)'0' );
            if( digit > 9 )
                return DecimalParseStatus.Invalid;
            if( seenDot ) {
                fractionDigits++;
                if( fractionDigits > 28 )
                    return DecimalParseStatus.Fallback;
            }
            else {
                integerDigits++;
            }
            if( wide == false ) {
                if( mantissa64 > MaxBeforeWideScale ) {
                    wide = true;
                    mantissa = (UInt128)mantissa64 * 10 + digit;
                }
                else {
                    mantissa64 = mantissa64 * 10 + digit;
                }
            }
            else {
                if( mantissa > DecimalMaxMantissaDiv10 || ( mantissa == DecimalMaxMantissaDiv10 && digit > 5 ) ) {
                    if( seenDot == false || fractionDigits == 0 )
                        return DecimalParseStatus.Invalid;
                    return DecimalParseStatus.Fallback;
                }
                mantissa = mantissa * 10 + digit;
            }
            digitCount++;
        }
        if( digitCount == 0 )
            return DecimalParseStatus.Invalid;
        UInt128 valueBits = wide ? mantissa : mantissa64;
        unchecked {
            result = new decimal(
                (int)(uint)valueBits,
                (int)(uint)( valueBits >> 32 ),
                (int)(uint)( valueBits >> 64 ),
                negative,
                (byte)fractionDigits );
        }
        return DecimalParseStatus.Success;
    }

    protected static bool TryParseMaxChar( ReadOnlySpan<char> value, ulong max, out ulong result ) {
        result = 0;
        if( value.IsEmpty )
            return false;
        ulong accumulator = 0;
        for( int i = 0; i < value.Length; i++ ) {
            uint digit = (uint)( value[i] - '0' );
            if( digit > 9 )
                return false;
            if( accumulator > MaxBeforeScale )
                return false;
            ulong scaled = accumulator * 10;
            if( scaled > ulong.MaxValue - digit )
                return false;
            accumulator = scaled + digit;
        }
        if( accumulator > max )
            return false;
        result = accumulator;
        return true;
    }

    protected static bool TryParseMaxUtf8( ReadOnlySpan<byte> value, ulong max, out ulong result ) {
        result = 0;
        if( value.IsEmpty )
            return false;
        ulong accumulator = 0;
        for( int i = 0; i < value.Length; i++ ) {
            uint digit = (uint)( value[i] - (byte)'0' );
            if( digit > 9 )
                return false;
            if( accumulator > MaxBeforeScale )
                return false;
            ulong scaled = accumulator * 10;
            if( scaled > ulong.MaxValue - digit )
                return false;
            accumulator = scaled + digit;
        }
        if( accumulator > max )
            return false;
        result = accumulator;
        return true;
    }
}

/// <summary>
/// double 解析内核 A/B 对照:旧实现为基线
/// </summary>
[MemoryDiagnoser]
[ShortRunJob]
public class DoubleCoreAblBenchmarks : FloatCoreAblInput {
    [Benchmark( Baseline = true )]
    public double Old_Char() {
        return TryParseDoubleSimpleChar( Text.AsSpan(), out double value ) ? value : 0;
    }

    [Benchmark]
    public double New_Char() {
        return AsciiNumberParser.TryParseDoubleSimple( Text.AsSpan(), out double value ) ? value : 0;
    }

    [Benchmark]
    public double Old_Utf8() {
        return TryParseDoubleSimpleUtf8( Utf8, out double value ) ? value : 0;
    }

    [Benchmark]
    public double New_Utf8() {
        return AsciiNumberParser.TryParseDoubleSimple( Utf8, out double value ) ? value : 0;
    }
}

/// <summary>
/// float 解析内核 A/B 对照:旧实现为基线
/// </summary>
[MemoryDiagnoser]
[ShortRunJob]
public class FloatCoreAblBenchmarks : FloatCoreAblInput {
    [Benchmark( Baseline = true )]
    public float Old_Char() {
        return TryParseFloatSimpleChar( Text.AsSpan(), out float value ) ? value : 0;
    }

    [Benchmark]
    public float New_Char() {
        return AsciiNumberParser.TryParseFloatSimple( Text.AsSpan(), out float value ) ? value : 0;
    }

    [Benchmark]
    public float Old_Utf8() {
        return TryParseFloatSimpleUtf8( Utf8, out float value ) ? value : 0;
    }

    [Benchmark]
    public float New_Utf8() {
        return AsciiNumberParser.TryParseFloatSimple( Utf8, out float value ) ? value : 0;
    }
}

/// <summary>
/// decimal 解析内核 A/B 对照:旧实现为基线
/// </summary>
[MemoryDiagnoser]
[ShortRunJob]
public class DecimalCoreAblBenchmarks : FloatCoreAblInput {
    [Benchmark( Baseline = true )]
    public decimal Old_Char() {
        return TryParseDecimalSimpleChar( Text.AsSpan(), out decimal value ) == DecimalParseStatus.Success ? value : 0;
    }

    [Benchmark]
    public decimal New_Char() {
        return AsciiNumberParser.TryParseDecimalSimple( Text.AsSpan(), out decimal value ) == DecimalParseStatus.Success ? value : 0;
    }

    [Benchmark]
    public decimal Old_Utf8() {
        return TryParseDecimalSimpleUtf8( Utf8, out decimal value ) == DecimalParseStatus.Success ? value : 0;
    }

    [Benchmark]
    public decimal New_Utf8() {
        return AsciiNumberParser.TryParseDecimalSimple( Utf8, out decimal value ) == DecimalParseStatus.Success ? value : 0;
    }
}

/// <summary>
/// 上限无符号解析内核 A/B 对照:旧实现为基线
/// </summary>
[MemoryDiagnoser]
[ShortRunJob]
public class MaxCoreAblBenchmarks : FloatCoreAblInput {
    private const ulong Limit = 1_000_000UL;

    [Benchmark( Baseline = true )]
    public ulong Old_Char() {
        return TryParseMaxChar( Text.AsSpan(), Limit, out ulong value ) ? value : 0;
    }

    [Benchmark]
    public ulong New_Char() {
        return AsciiNumberParser.TryParse( Text.AsSpan(), Limit, out ulong value ) ? value : 0;
    }

    [Benchmark]
    public ulong Old_Utf8() {
        return TryParseMaxUtf8( Utf8, Limit, out ulong value ) ? value : 0;
    }

    [Benchmark]
    public ulong New_Utf8() {
        return AsciiNumberParser.TryParse( Utf8, Limit, out ulong value ) ? value : 0;
    }
}
