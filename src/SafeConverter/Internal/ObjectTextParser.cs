namespace SafeConverter.Internal;

using System.Numerics;
using System.Runtime.InteropServices;

/// <summary>
/// object 文本推断解析
/// </summary>
internal static class ObjectTextParser {
    /// <summary>
    /// ASCII 数字零
    /// </summary>
    private const uint Zero = (uint)'0';
    /// <summary>
    /// 小数点
    /// </summary>
    private const uint Dot = (uint)'.';
    /// <summary>
    /// 逗号
    /// </summary>
    private const uint Comma = (uint)',';
    /// <summary>
    /// 正号
    /// </summary>
    private const uint Plus = (uint)'+';
    /// <summary>
    /// 负号
    /// </summary>
    private const uint Minus = (uint)'-';
    /// <summary>
    /// 冒号
    /// </summary>
    private const uint Colon = (uint)':';

    /// <summary>
    /// 解析为 object 类型核心
    /// </summary>
    public static bool TryParseObject<TElement>( ReadOnlySpan<TElement> value, out object result )
        where TElement : unmanaged, INumber<TElement> {
        result = null;
        if( value.IsEmpty ) {
            result = string.Empty;
            return true;
        }
        if( NumberTextParser.TryParseBool( value, out bool boolValue ) ) {
            result = boolValue;
            return true;
        }
        if( IsObjectNumberStart( value[0] ) ) {
            if( NumberTextParser.TryParseInt32( value, false, out int intValue ) ) {
                result = intValue;
                return true;
            }
            if( HasFractionOrExponent( value ) == false ) {
                if( NumberTextParser.TryParseInt64( value, false, out long longValue ) ) {
                    result = longValue;
                    return true;
                }
                if( NumberTextParser.TryParseUInt64( value, false, out ulong ulongValue ) ) {
                    result = ulongValue;
                    return true;
                }
            }
            if( CouldBeDouble( value ) && NumberTextParser.TryParseDouble( value, out double doubleValue ) ) {
                result = doubleValue;
                return true;
            }
        }
        else if( IsSpecialDoubleWord( value ) && NumberTextParser.TryParseDouble( value, out double specialValue ) ) {
            result = specialValue;
            return true;
        }
        if( IsGuidShape( value ) && TryParseGuid( value, out Guid guidValue ) ) {
            result = guidValue;
            return true;
        }
        if( ContainsDigit( value ) == false ) {
            result = GetString( value );
            return true;
        }
        bool isDurationShape = IsDurationShape( value );
        if( isDurationShape && DurationTextParser.TryParseValue( value, out TimeSpan durationValue ) ) {
            result = durationValue;
            return true;
        }
        if( TemporalTextParser.TryParseDateTime<TElement, DateTime>( value, out DateTime dateTimeValue ) ) {
            result = dateTimeValue;
            return true;
        }
        if( ( isDurationShape || ContainsColon( value ) )
            && DurationTextParser.TryParseValue( value, out TimeSpan timeSpanValue ) ) {
            result = timeSpanValue;
            return true;
        }
        result = GetString( value );
        return true;
    }

    /// <summary>
    /// 是否为 object 推断的数值起始字符
    /// </summary>
    private static bool IsObjectNumberStart<TElement>( TElement value )
        where TElement : unmanaged, INumber<TElement> {
        uint code = uint.CreateChecked( value );
        if( code >= Zero && code <= Zero + 9 )
            return true;
        if( code == Plus || code == Minus || code == Dot || code == Comma )
            return true;
        return IsWhiteSpace( value );
    }

    /// <summary>
    /// 是否为空白字符
    /// </summary>
    private static bool IsWhiteSpace<TElement>( TElement value )
        where TElement : unmanaged, INumber<TElement> {
        uint code = uint.CreateChecked( value );
        if( typeof( TElement ) == typeof( char ) )
            return char.IsWhiteSpace( (char)code );
        return code == 0x20 || code - 0x09 <= 4;
    }

    /// <summary>
    /// 是否存在小数点或指数标记(十六进制除外)
    /// </summary>
    private static bool HasFractionOrExponent<TElement>( ReadOnlySpan<TElement> value )
        where TElement : unmanaged, INumber<TElement> {
        if( IsHexPrefix( value ) )
            return false;
        for( int i = 0; i < value.Length; i++ ) {
            uint code = uint.CreateChecked( value[i] );
            if( code == Dot || ( code | 0x20 ) == (uint)'e' )
                return true;
        }
        return false;
    }

    /// <summary>
    /// 是否可能为浮点数,用于跳过日期/时长等明显非数值形状的 BCL 浮点尝试
    /// </summary>
    private static bool CouldBeDouble<TElement>( ReadOnlySpan<TElement> value )
        where TElement : unmanaged, INumber<TElement> {
        if( IsSpecialDoubleWord( value ) )
            return true;
        int start = 0;
        int end = value.Length;
        while( start < end && IsWhiteSpace( value[start] ) )
            start++;
        while( end > start && IsWhiteSpace( value[end - 1] ) )
            end--;
        if( start == end )
            return false;
        bool hasDigit = false;
        for( int i = start; i < end; i++ ) {
            uint code = uint.CreateChecked( value[i] );
            if( code >= Zero && code <= Zero + 9 ) {
                hasDigit = true;
                continue;
            }
            if( code == Dot || code == Comma || ( code | 0x20 ) == (uint)'e' )
                continue;
            if( code == Plus || code == Minus ) {
                if( i == start )
                    continue;
                uint previous = uint.CreateChecked( value[i - 1] );
                if( ( previous | 0x20 ) == (uint)'e' )
                    continue;
                return false;
            }
            return false;
        }
        return hasDigit;
    }

    /// <summary>
    /// 是否为 NaN 或 Infinity(BCL 忽略大小写)
    /// </summary>
    private static bool IsSpecialDoubleWord<TElement>( ReadOnlySpan<TElement> value )
        where TElement : unmanaged, INumber<TElement> {
        if( value.IsEmpty == false ) {
            uint first = uint.CreateChecked( value[0] );
            if( first == Plus || first == Minus )
                value = value.Slice( 1 );
        }
        if( value.Length == 3 ) {
            return ( uint.CreateChecked( value[0] ) | 0x20 ) == (uint)'n'
                && ( uint.CreateChecked( value[1] ) | 0x20 ) == (uint)'a'
                && ( uint.CreateChecked( value[2] ) | 0x20 ) == (uint)'n';
        }
        if( value.Length == 8 ) {
            return ( uint.CreateChecked( value[0] ) | 0x20 ) == (uint)'i'
                && ( uint.CreateChecked( value[1] ) | 0x20 ) == (uint)'n'
                && ( uint.CreateChecked( value[2] ) | 0x20 ) == (uint)'f'
                && ( uint.CreateChecked( value[3] ) | 0x20 ) == (uint)'i'
                && ( uint.CreateChecked( value[4] ) | 0x20 ) == (uint)'n'
                && ( uint.CreateChecked( value[5] ) | 0x20 ) == (uint)'i'
                && ( uint.CreateChecked( value[6] ) | 0x20 ) == (uint)'t'
                && ( uint.CreateChecked( value[7] ) | 0x20 ) == (uint)'y';
        }
        return false;
    }

    /// <summary>
    /// 是否为 Guid 的可能形状
    /// </summary>
    private static bool IsGuidShape<TElement>( ReadOnlySpan<TElement> value )
        where TElement : unmanaged, INumber<TElement> {
        int length = value.Length;
        if( length == 32 || length == 36 || length == 38 )
            return true;
        if( length == 34 && IsHexPrefix( value ) )
            return true;
        uint first = uint.CreateChecked( value[0] );
        if( first == (uint)'{' || first == (uint)'(' )
            return true;
        return IsWhiteSpace( value[0] ) || IsWhiteSpace( value[length - 1] );
    }

    /// <summary>
    /// 是否包含 ASCII 数字
    /// </summary>
    private static bool ContainsDigit<TElement>( ReadOnlySpan<TElement> value )
        where TElement : unmanaged, INumber<TElement> {
        for( int i = 0; i < value.Length; i++ ) {
            uint code = uint.CreateChecked( value[i] );
            if( code >= Zero && code <= Zero + 9 )
                return true;
        }
        return false;
    }

    /// <summary>
    /// 是否包含冒号
    /// </summary>
    private static bool ContainsColon<TElement>( ReadOnlySpan<TElement> value )
        where TElement : unmanaged, INumber<TElement> {
        for( int i = 0; i < value.Length; i++ ) {
            if( uint.CreateChecked( value[i] ) == Colon )
                return true;
        }
        return false;
    }

    /// <summary>
    /// 是否为 d/h/m/s 单位组成的纯时长形状
    /// </summary>
    private static bool IsDurationShape<TElement>( ReadOnlySpan<TElement> value )
        where TElement : unmanaged, INumber<TElement> {
        bool hasDigit = false;
        bool hasUnit = false;
        for( int i = 0; i < value.Length; i++ ) {
            uint code = uint.CreateChecked( value[i] );
            if( code >= Zero && code <= Zero + 9 ) {
                hasDigit = true;
                continue;
            }
            if( code == Dot || code == Plus || code == Minus || code == Comma || IsWhiteSpace( value[i] ) )
                continue;
            uint lower = code | 0x20;
            if( lower == (uint)'d' || lower == (uint)'h' || lower == (uint)'m' || lower == (uint)'s' ) {
                hasUnit = true;
                continue;
            }
            return false;
        }
        return hasDigit && hasUnit;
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
    /// 按元素类型解析 Guid
    /// </summary>
    private static bool TryParseGuid<TElement>( ReadOnlySpan<TElement> value, out Guid result )
        where TElement : unmanaged, INumber<TElement> {
        if( typeof( TElement ) == typeof( char ) )
            return GuidTextParser.TryParse( MemoryMarshal.Cast<TElement, char>( value ), out result );
        return GuidTextParser.TryParse( MemoryMarshal.Cast<TElement, byte>( value ), out result );
    }

    /// <summary>
    /// 按元素类型转换文本
    /// </summary>
    private static string GetString<TElement>( ReadOnlySpan<TElement> value )
        where TElement : unmanaged, INumber<TElement> {
        if( typeof( TElement ) == typeof( char ) )
            return MemoryMarshal.Cast<TElement, char>( value ).ToString();
        return Encoding.UTF8.GetString( MemoryMarshal.Cast<TElement, byte>( value ) );
    }
}
