namespace SafeConverter.Internal;

using System.Numerics;
using System.Runtime.InteropServices;

/// <summary>
/// 常用数值文本公共解析入口
/// </summary>
internal static class NumberTextParser {
    /// <summary>
    /// 十进制数字解析样式
    /// </summary>
    private const NumberStyles IntegerStyle = NumberStyles.Integer | NumberStyles.AllowThousands;
    /// <summary>
    /// 十六进制数字解析样式
    /// </summary>
    private const NumberStyles HexStyle = NumberStyles.HexNumber;
    /// <summary>
    /// 浮点数解析样式
    /// </summary>
    private const NumberStyles FloatStyle = NumberStyles.Float | NumberStyles.AllowThousands;
    /// <summary>
    /// ASCII 数字零
    /// </summary>
    private const uint Zero = (uint)'0';
    /// <summary>
    /// 小数点
    /// </summary>
    private const uint Dot = (uint)'.';
    /// <summary>
    /// 固定不变区域文化
    /// </summary>
    private static readonly CultureInfo InvariantCulture = CultureInfo.InvariantCulture;

    /// <summary>
    /// 解析为 bool 类型
    /// </summary>
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    public static bool TryParseBool<TElement>( ReadOnlySpan<TElement> value, out bool result )
        where TElement : unmanaged, INumber<TElement> {
        result = false;
        int length = value.Length;
        if( length == 1 ) {
            uint code = uint.CreateChecked( value[0] );
            if( code == (uint)'1' ) {
                result = true;
                return true;
            }
            return code == (uint)'0';
        }
        if( length == 2 ) {
            if( ( uint.CreateChecked( value[0] ) | 0x20 ) == (uint)'n'
                && ( uint.CreateChecked( value[1] ) | 0x20 ) == (uint)'o' ) {
                return true;
            }
            return false;
        }
        if( length == 3 ) {
            if( ( uint.CreateChecked( value[0] ) | 0x20 ) == (uint)'y'
                && ( uint.CreateChecked( value[1] ) | 0x20 ) == (uint)'e'
                && ( uint.CreateChecked( value[2] ) | 0x20 ) == (uint)'s' ) {
                result = true;
                return true;
            }
            return false;
        }
        if( length == 4 ) {
            if( ( uint.CreateChecked( value[0] ) | 0x20 ) == (uint)'t'
                && ( uint.CreateChecked( value[1] ) | 0x20 ) == (uint)'r'
                && ( uint.CreateChecked( value[2] ) | 0x20 ) == (uint)'u'
                && ( uint.CreateChecked( value[3] ) | 0x20 ) == (uint)'e' ) {
                result = true;
                return true;
            }
            return false;
        }
        if( length == 5 ) {
            if( ( uint.CreateChecked( value[0] ) | 0x20 ) == (uint)'f'
                && ( uint.CreateChecked( value[1] ) | 0x20 ) == (uint)'a'
                && ( uint.CreateChecked( value[2] ) | 0x20 ) == (uint)'l'
                && ( uint.CreateChecked( value[3] ) | 0x20 ) == (uint)'s'
                && ( uint.CreateChecked( value[4] ) | 0x20 ) == (uint)'e' ) {
                return true;
            }
            return false;
        }
        return false;
    }

    /// <summary>
    /// 解析为 int 类型
    /// </summary>
    public static bool TryParseInt32<TElement>( ReadOnlySpan<TElement> value, bool truncateFraction, out int result )
        where TElement : unmanaged, INumber<TElement> {
        IntParseStatus status = AsciiNumberParser.TryParseInt32Core( value, truncateFraction, out result );
        if( status == IntParseStatus.Success )
            return true;
        if( status == IntParseStatus.Overflow || status == IntParseStatus.Invalid )
            return false;
        if( status == IntParseStatus.Grouped ) {
            status = AsciiNumberParser.TryParseInt32GroupedCore( value, truncateFraction, out result );
            if( status == IntParseStatus.Success )
                return true;
            if( status == IntParseStatus.Overflow )
                return false;
        }
        if( IsHexPrefix( value ) )
            return TryParseInt32Bcl( value.Slice( 2 ), HexStyle, out result );
        if( TryParseInt32Bcl( value, IntegerStyle, out result ) )
            return true;
        if( truncateFraction == false )
            return false;
        if( TryGetIntegerPart( value, out ReadOnlySpan<TElement> intInteger ) == false )
            return false;
        return TryParseInt32Bcl( intInteger, IntegerStyle, out result );
    }

    /// <summary>
    /// 解析为 long 类型
    /// </summary>
    public static bool TryParseInt64<TElement>( ReadOnlySpan<TElement> value, bool truncateFraction, out long result )
        where TElement : unmanaged, INumber<TElement> {
        IntParseStatus status = AsciiNumberParser.TryParseInt64Core( value, truncateFraction, out result );
        if( status == IntParseStatus.Success )
            return true;
        if( status == IntParseStatus.Overflow || status == IntParseStatus.Invalid )
            return false;
        if( status == IntParseStatus.Grouped ) {
            status = AsciiNumberParser.TryParseInt64GroupedCore( value, truncateFraction, out result );
            if( status == IntParseStatus.Success )
                return true;
            if( status == IntParseStatus.Overflow )
                return false;
        }
        if( IsHexPrefix( value ) )
            return TryParseInt64Bcl( value.Slice( 2 ), HexStyle, out result );
        if( TryParseInt64Bcl( value, IntegerStyle, out result ) )
            return true;
        if( truncateFraction == false )
            return false;
        if( TryGetIntegerPart( value, out ReadOnlySpan<TElement> longInteger ) == false )
            return false;
        return TryParseInt64Bcl( longInteger, IntegerStyle, out result );
    }

    /// <summary>
    /// 解析为 ulong 类型
    /// </summary>
    public static bool TryParseUInt64<TElement>( ReadOnlySpan<TElement> value, bool truncateFraction, out ulong result )
        where TElement : unmanaged, INumber<TElement> {
        IntParseStatus status = AsciiNumberParser.TryParseUInt64Core( value, truncateFraction, out result );
        if( status == IntParseStatus.Success )
            return true;
        if( status == IntParseStatus.Overflow || status == IntParseStatus.Invalid )
            return false;
        if( status == IntParseStatus.Grouped ) {
            status = AsciiNumberParser.TryParseUInt64GroupedCore( value, truncateFraction, out result );
            if( status == IntParseStatus.Success )
                return true;
            if( status == IntParseStatus.Overflow )
                return false;
        }
        if( IsHexPrefix( value ) )
            return TryParseUInt64Bcl( value.Slice( 2 ), HexStyle, out result );
        if( TryParseUInt64Bcl( value, IntegerStyle, out result ) )
            return true;
        if( truncateFraction == false )
            return false;
        if( TryGetIntegerPart( value, out ReadOnlySpan<TElement> ulongInteger ) == false )
            return false;
        return TryParseUInt64Bcl( ulongInteger, IntegerStyle, out result );
    }

    /// <summary>
    /// 解析为 double 类型
    /// </summary>
    public static bool TryParseDouble<TElement>( ReadOnlySpan<TElement> value, out double result )
        where TElement : unmanaged, INumber<TElement> {
        if( typeof( TElement ) == typeof( char ) ) {
            ReadOnlySpan<char> chars = MemoryMarshal.Cast<TElement, char>( value );
            if( AsciiNumberParser.TryParseDoubleSimple( chars, out result ) )
                return true;
            if( CanUseFloatFallback( chars ) == false ) {
                result = 0;
                return false;
            }
            return double.TryParse( chars, FloatStyle, InvariantCulture, out result );
        }
        ReadOnlySpan<byte> bytes = MemoryMarshal.Cast<TElement, byte>( value );
        if( AsciiNumberParser.TryParseDoubleSimple( bytes, out result ) )
            return true;
        if( CanUseFloatFallback( bytes ) == false ) {
            result = 0;
            return false;
        }
        return double.TryParse( bytes, FloatStyle, InvariantCulture, out result );
    }

    /// <summary>
    /// 判断文本是否可能被浮点回退解析接受
    /// </summary>
    public static bool CanUseFloatFallback<TElement>( ReadOnlySpan<TElement> value )
        where TElement : unmanaged, INumber<TElement> {
        for( int i = 0; i < value.Length; i++ ) {
            uint code = uint.CreateChecked( value[i] );
            if( code == 0x20 || code == 0x09 || code == 0x0D || code == 0x0A )
                continue;
            if( code > 0x7F )
                return true;
            uint digit = code - Zero;
            if( digit <= 9 )
                return true;
            uint lower = code | 0x20;
            return lower == (uint)'n' || lower == (uint)'i'
                || code == Dot || code == (uint)'+' || code == (uint)'-' || code == (uint)',';
        }
        return false;
    }

    /// <summary>
    /// 是否为十六进制前缀
    /// </summary>
    private static bool IsHexPrefix<TElement>( ReadOnlySpan<TElement> value )
        where TElement : unmanaged, INumber<TElement> {
        if( value.Length < 2 )
            return false;
        if( uint.CreateChecked( value[0] ) != Zero )
            return false;
        return ( uint.CreateChecked( value[1] ) | 0x20 ) == (uint)'x';
    }

    /// <summary>
    /// 尝试取唯一小数点之前的整数部分
    /// </summary>
    private static bool TryGetIntegerPart<TElement>( ReadOnlySpan<TElement> value, out ReadOnlySpan<TElement> integer )
        where TElement : unmanaged, INumber<TElement> {
        int dotIndex = -1;
        for( int i = 0; i < value.Length; i++ ) {
            if( uint.CreateChecked( value[i] ) != Dot )
                continue;
            if( dotIndex >= 0 ) {
                integer = default;
                return false;
            }
            dotIndex = i;
        }
        if( dotIndex < 0 ) {
            integer = default;
            return false;
        }
        for( int i = dotIndex + 1; i < value.Length; i++ ) {
            if( uint.CreateChecked( value[i] ) - Zero > 9 ) {
                integer = default;
                return false;
            }
        }
        integer = value.Slice( 0, dotIndex );
        return true;
    }

    /// <summary>
    /// 按元素类型执行 int 解析
    /// </summary>
    private static bool TryParseInt32Bcl<TElement>( ReadOnlySpan<TElement> value, NumberStyles style, out int result )
        where TElement : unmanaged, INumber<TElement> {
        if( typeof( TElement ) == typeof( char ) )
            return int.TryParse( MemoryMarshal.Cast<TElement, char>( value ), style, InvariantCulture, out result );
        return int.TryParse( MemoryMarshal.Cast<TElement, byte>( value ), style, InvariantCulture, out result );
    }

    /// <summary>
    /// 按元素类型执行 long 解析
    /// </summary>
    private static bool TryParseInt64Bcl<TElement>( ReadOnlySpan<TElement> value, NumberStyles style, out long result )
        where TElement : unmanaged, INumber<TElement> {
        if( typeof( TElement ) == typeof( char ) )
            return long.TryParse( MemoryMarshal.Cast<TElement, char>( value ), style, InvariantCulture, out result );
        return long.TryParse( MemoryMarshal.Cast<TElement, byte>( value ), style, InvariantCulture, out result );
    }

    /// <summary>
    /// 按元素类型执行 ulong 解析
    /// </summary>
    private static bool TryParseUInt64Bcl<TElement>( ReadOnlySpan<TElement> value, NumberStyles style, out ulong result )
        where TElement : unmanaged, INumber<TElement> {
        if( typeof( TElement ) == typeof( char ) )
            return ulong.TryParse( MemoryMarshal.Cast<TElement, char>( value ), style, InvariantCulture, out result );
        return ulong.TryParse( MemoryMarshal.Cast<TElement, byte>( value ), style, InvariantCulture, out result );
    }
}
