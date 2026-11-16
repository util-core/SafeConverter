using System.Globalization;
using System.Text;
using SafeConverter;
using SafeConverter.Enums;
using Xunit;

namespace SafeConverter.Tests;

/// <summary>
/// 源生成器底层类型覆盖测试
/// </summary>
public class EnumResolverUnderlyingTypeTest {

    #region 范围守卫

    /// <summary>
    /// 测试定义校验与名称/描述查找 - 覆盖全部底层类型的范围守卫
    /// </summary>
    [Theory]
    [InlineData( typeof( SByteRangeEnum ), "-128", "127", "-129", "128" )]
    [InlineData( typeof( ByteRangeEnum ), "0", "255", "-1", "256" )]
    [InlineData( typeof( Int16RangeEnum ), "-32768", "32767", "-32769", "32768" )]
    [InlineData( typeof( UInt16RangeEnum ), "0", "65535", "-1", "65536" )]
    [InlineData( typeof( Int32RangeEnum ), "-2147483648", "2147483647", "-2147483649", "2147483648" )]
    [InlineData( typeof( UInt32RangeEnum ), "0", "4294967295", "-1", "4294967296" )]
    [InlineData( typeof( Int64RangeEnum ), "-9223372036854775808", "9223372036854775807", "-9223372036854775809", "9223372036854775808" )]
    [InlineData( typeof( UInt64RangeEnum ), "0", "18446744073709551615", "-1", "18446744073709551616" )]
    public void RangeGuard_CoversAllUnderlyingTypes( Type enumType, string minText, string maxText, string belowText, string aboveText ) {
        IEnumResolver resolver = EnumResolverCatalog.GetResolver( enumType );
        Assert.NotNull( resolver );
        Int128 min = Int128.Parse( minText, CultureInfo.InvariantCulture );
        Int128 max = Int128.Parse( maxText, CultureInfo.InvariantCulture );
        Int128 below = Int128.Parse( belowText, CultureInfo.InvariantCulture );
        Int128 above = Int128.Parse( aboveText, CultureInfo.InvariantCulture );

        Assert.True( resolver.IsDefined( min ) );
        Assert.True( resolver.IsDefined( max ) );
        Assert.False( resolver.IsDefined( below ) );
        Assert.False( resolver.IsDefined( above ) );

        Assert.True( resolver.TryGetName( min, out string minName ) );
        Assert.Equal( "Min", minName );
        Assert.True( resolver.TryGetName( max, out string maxName ) );
        Assert.Equal( "Max", maxName );
        Assert.False( resolver.TryGetName( below, out _ ) );
        Assert.False( resolver.TryGetName( above, out _ ) );

        Assert.True( resolver.TryGetDescription( min, out string minDescription ) );
        Assert.Equal( "Min", minDescription );
        Assert.True( resolver.TryGetDescription( max, out string maxDescription ) );
        Assert.Equal( "Max", maxDescription );
        Assert.False( resolver.TryGetDescription( below, out _ ) );
        Assert.False( resolver.TryGetDescription( above, out _ ) );
    }

    #endregion

    #region 文本解析范围

    /// <summary>
    /// 测试 char/UTF-8 解析 - 覆盖全部底层类型的范围守卫
    /// </summary>
    [Theory]
    [InlineData( typeof( SByteRangeEnum ), "-128", "127", "-129", "128" )]
    [InlineData( typeof( ByteRangeEnum ), "0", "255", "-1", "256" )]
    [InlineData( typeof( Int16RangeEnum ), "-32768", "32767", "-32769", "32768" )]
    [InlineData( typeof( UInt16RangeEnum ), "0", "65535", "-1", "65536" )]
    [InlineData( typeof( Int32RangeEnum ), "-2147483648", "2147483647", "-2147483649", "2147483648" )]
    [InlineData( typeof( UInt32RangeEnum ), "0", "4294967295", "-1", "4294967296" )]
    [InlineData( typeof( Int64RangeEnum ), "-9223372036854775808", "9223372036854775807", "-9223372036854775809", "9223372036854775808" )]
    [InlineData( typeof( UInt64RangeEnum ), "0", "18446744073709551615", "-1", "18446744073709551616" )]
    public void TryParseValue_CharAndUtf8_RespectRangeGuard( Type enumType, string minText, string maxText, string belowText, string aboveText ) {
        IEnumResolver resolver = EnumResolverCatalog.GetResolver( enumType );
        Assert.NotNull( resolver );
        Int128 min = Int128.Parse( minText, CultureInfo.InvariantCulture );
        Int128 max = Int128.Parse( maxText, CultureInfo.InvariantCulture );

        Assert.True( resolver.TryParseValue( minText.AsSpan(), out Int128 charMin ) );
        Assert.Equal( min, charMin );
        Assert.True( resolver.TryParseValue( maxText.AsSpan(), out Int128 charMax ) );
        Assert.Equal( max, charMax );
        Assert.False( resolver.TryParseValue( belowText.AsSpan(), out _ ) );
        Assert.False( resolver.TryParseValue( aboveText.AsSpan(), out _ ) );

        Assert.True( resolver.TryParseValue( Encoding.UTF8.GetBytes( minText ), out Int128 utf8Min ) );
        Assert.Equal( min, utf8Min );
        Assert.True( resolver.TryParseValue( Encoding.UTF8.GetBytes( maxText ), out Int128 utf8Max ) );
        Assert.Equal( max, utf8Max );
        Assert.False( resolver.TryParseValue( Encoding.UTF8.GetBytes( belowText ), out _ ) );
        Assert.False( resolver.TryParseValue( Encoding.UTF8.GetBytes( aboveText ), out _ ) );
    }

    #endregion

    #region Flags

    /// <summary>
    /// 测试 Flags 掩码与范围守卫 - 覆盖全部底层类型
    /// </summary>
    [Theory]
    [InlineData( typeof( SByteFlagsEnum ), "-129", "128" )]
    [InlineData( typeof( ByteFlagsEnum ), "-1", "256" )]
    [InlineData( typeof( Int16FlagsEnum ), "-32769", "32768" )]
    [InlineData( typeof( UInt16FlagsEnum ), "-1", "65536" )]
    [InlineData( typeof( Int32FlagsEnum ), "-2147483649", "2147483648" )]
    [InlineData( typeof( UInt32FlagsEnum ), "-1", "4294967296" )]
    [InlineData( typeof( Int64FlagsEnum ), "-9223372036854775809", "9223372036854775808" )]
    [InlineData( typeof( UInt64FlagsEnum ), "-1", "18446744073709551616" )]
    public void Flags_MaskAndRangeGuard_CoverAllUnderlyingTypes( Type enumType, string belowText, string aboveText ) {
        IEnumResolver resolver = EnumResolverCatalog.GetResolver( enumType );
        Assert.NotNull( resolver );
        Assert.True( resolver.IsDefined( 0 ) );
        Assert.True( resolver.IsDefined( 3 ) );
        Assert.False( resolver.IsDefined( 4 ) );
        Assert.True( resolver.TryParseValue( "1,2".AsSpan(), out Int128 charCombination ) );
        Assert.Equal( 3, (int)charCombination );
        Assert.False( resolver.TryParseValue( "1,4".AsSpan(), out _ ) );
        Assert.True( resolver.TryParseValue( "1,2"u8, out Int128 utf8Combination ) );
        Assert.Equal( 3, (int)utf8Combination );
        Assert.False( resolver.TryParseValue( "1,4"u8, out _ ) );
        Assert.False( resolver.IsDefined( Int128.Parse( belowText, CultureInfo.InvariantCulture ) ) );
        Assert.False( resolver.IsDefined( Int128.Parse( aboveText, CultureInfo.InvariantCulture ) ) );
    }

    #endregion
}

/// <summary>
/// sbyte 底层范围枚举
/// </summary>
public enum SByteRangeEnum : sbyte {
    Min = sbyte.MinValue,
    Max = sbyte.MaxValue
}

/// <summary>
/// byte 底层范围枚举
/// </summary>
public enum ByteRangeEnum : byte {
    Min = byte.MinValue,
    Max = byte.MaxValue
}

/// <summary>
/// short 底层范围枚举
/// </summary>
public enum Int16RangeEnum : short {
    Min = short.MinValue,
    Max = short.MaxValue
}

/// <summary>
/// ushort 底层范围枚举
/// </summary>
public enum UInt16RangeEnum : ushort {
    Min = ushort.MinValue,
    Max = ushort.MaxValue
}

/// <summary>
/// int 底层范围枚举
/// </summary>
public enum Int32RangeEnum : int {
    Min = int.MinValue,
    Max = int.MaxValue
}

/// <summary>
/// uint 底层范围枚举
/// </summary>
public enum UInt32RangeEnum : uint {
    Min = uint.MinValue,
    Max = uint.MaxValue
}

/// <summary>
/// long 底层范围枚举
/// </summary>
public enum Int64RangeEnum : long {
    Min = long.MinValue,
    Max = long.MaxValue
}

/// <summary>
/// ulong 底层范围枚举
/// </summary>
public enum UInt64RangeEnum : ulong {
    Min = ulong.MinValue,
    Max = ulong.MaxValue
}

/// <summary>
/// sbyte 底层 Flags 枚举
/// </summary>
[Flags]
public enum SByteFlagsEnum : sbyte {
    None = 0,
    A = 1,
    B = 2
}

/// <summary>
/// byte 底层 Flags 枚举
/// </summary>
[Flags]
public enum ByteFlagsEnum : byte {
    None = 0,
    A = 1,
    B = 2
}

/// <summary>
/// short 底层 Flags 枚举
/// </summary>
[Flags]
public enum Int16FlagsEnum : short {
    None = 0,
    A = 1,
    B = 2
}

/// <summary>
/// ushort 底层 Flags 枚举
/// </summary>
[Flags]
public enum UInt16FlagsEnum : ushort {
    None = 0,
    A = 1,
    B = 2
}

/// <summary>
/// int 底层 Flags 枚举
/// </summary>
[Flags]
public enum Int32FlagsEnum : int {
    None = 0,
    A = 1,
    B = 2
}

/// <summary>
/// uint 底层 Flags 枚举
/// </summary>
[Flags]
public enum UInt32FlagsEnum : uint {
    None = 0,
    A = 1,
    B = 2
}

/// <summary>
/// long 底层 Flags 枚举
/// </summary>
[Flags]
public enum Int64FlagsEnum : long {
    None = 0,
    A = 1,
    B = 2
}

/// <summary>
/// ulong 底层 Flags 枚举
/// </summary>
[Flags]
public enum UInt64FlagsEnum : ulong {
    None = 0,
    A = 1,
    B = 2
}
