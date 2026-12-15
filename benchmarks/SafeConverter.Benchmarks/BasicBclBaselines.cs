using System;
using System.Collections.Generic;
using System.Globalization;

namespace SafeConverterBenchmarks;

/// <summary>
/// 基础类型转换表中无 Convert.ToXXX 入口时使用的 BCL 等效转换基线。
/// </summary>
internal static class BasicBclBaselines {
    private static readonly CultureInfo InvariantCulture = CultureInfo.InvariantCulture;
    private const DateTimeStyles TemporalStyles = DateTimeStyles.AllowWhiteSpaces;

    public static bool TryGuid( string input ) => Guid.TryParse( input, out _ );

    public static bool TryGuid( object input ) {
        if( input is Guid )
            return true;
        if( input is string text )
            return Guid.TryParse( text, out _ );
        if( input is byte[] bytes ) {
            try {
                _ = new Guid( bytes );
                return true;
            }
            catch {
                return false;
            }
        }
        return false;
    }

    public static bool TryDateOnly( string input ) => DateOnly.TryParse( input, InvariantCulture, TemporalStyles, out _ );

    public static bool TryDateOnly( object input ) {
        if( input is DateOnly )
            return true;
        if( input is DateTime dateTime ) {
            _ = DateOnly.FromDateTime( dateTime );
            return true;
        }
        if( input is DateTimeOffset offset ) {
            _ = DateOnly.FromDateTime( offset.DateTime );
            return true;
        }
        if( input is string text )
            return DateOnly.TryParse( text, InvariantCulture, TemporalStyles, out _ );
        return false;
    }

    public static bool TryTimeOnly( string input ) => TimeOnly.TryParse( input, InvariantCulture, TemporalStyles, out _ );

    public static bool TryTimeOnly( object input ) {
        if( input is TimeOnly )
            return true;
        if( input is DateTime dateTime ) {
            _ = TimeOnly.FromDateTime( dateTime );
            return true;
        }
        if( input is DateTimeOffset offset ) {
            _ = TimeOnly.FromDateTime( offset.DateTime );
            return true;
        }
        if( input is TimeSpan span ) {
            if( span < TimeSpan.Zero || span >= TimeSpan.FromDays( 1 ) )
                return false;
            _ = TimeOnly.FromTimeSpan( span );
            return true;
        }
        if( input is string text )
            return TimeOnly.TryParse( text, InvariantCulture, TemporalStyles, out _ );
        return false;
    }

    public static bool TryDateTimeOffset( string input ) => DateTimeOffset.TryParse( input, InvariantCulture, TemporalStyles, out _ );

    public static bool TryDateTimeOffset( object input ) {
        if( input is DateTimeOffset )
            return true;
        if( input is DateTime dateTime ) {
            try {
                _ = new DateTimeOffset( dateTime );
                return true;
            }
            catch {
                return false;
            }
        }
        if( input is DateOnly dateOnly ) {
            try {
                _ = new DateTimeOffset( dateOnly.ToDateTime( TimeOnly.MinValue ) );
                return true;
            }
            catch {
                return false;
            }
        }
        if( input is string text )
            return DateTimeOffset.TryParse( text, InvariantCulture, TemporalStyles, out _ );
        return false;
    }

    public static bool TryTimeSpan( string input ) => TimeSpan.TryParse( input, InvariantCulture, out _ );

    public static bool TryTimeSpan( object input ) {
        if( input is TimeSpan )
            return true;
        if( input is string text )
            return TimeSpan.TryParse( text, InvariantCulture, out _ );
        if( input is byte[] bytes ) {
            try {
                _ = new TimeSpan( BitConverter.ToInt64( bytes, 0 ) );
                return true;
            }
            catch {
                return false;
            }
        }
        if( input is int intValue ) {
            _ = new TimeSpan( intValue );
            return true;
        }
        if( input is long longValue ) {
            _ = new TimeSpan( longValue );
            return true;
        }
        if( input is short shortValue ) {
            _ = new TimeSpan( shortValue );
            return true;
        }
        if( input is ushort ushortValue ) {
            _ = new TimeSpan( ushortValue );
            return true;
        }
        if( input is byte byteValue ) {
            _ = new TimeSpan( byteValue );
            return true;
        }
        if( input is sbyte sbyteValue ) {
            _ = new TimeSpan( sbyteValue );
            return true;
        }
        if( input is uint uintValue ) {
            _ = new TimeSpan( uintValue );
            return true;
        }
        if( input is ulong ulongValue ) {
            if( ulongValue > long.MaxValue )
                return false;
            _ = new TimeSpan( (long)ulongValue );
            return true;
        }
        if( input is Enum ) {
            try {
                _ = new TimeSpan( Convert.ToInt64( input, InvariantCulture ) );
                return true;
            }
            catch {
                return false;
            }
        }
        return false;
    }

    public static List<int> SplitToList( string input ) {
        string[] parts = input.Split( ',' );
        var values = new List<int>( parts.Length );
        foreach( string part in parts ) {
            if( int.TryParse( part, NumberStyles.Integer | NumberStyles.AllowThousands, InvariantCulture, out int value ) )
                values.Add( value );
        }
        return values.Count == 0 ? null : values;
    }
}
