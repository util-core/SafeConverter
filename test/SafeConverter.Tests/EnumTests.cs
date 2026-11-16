using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using SafeConverter;
using SafeConverter.Enums;
using Xunit;

[assembly: IgnoreEnumResolver( typeof( SafeConverter.Tests.IgnoredColor ) )]

namespace SafeConverter.Tests;

/// <summary>
/// 测试用枚举:由源生成器自动生成解析器(在入口方法调用点被收集)
/// </summary>
public enum TestColor {
    Red = 1,
    Green = 2,
    Blue = 3
}

/// <summary>
/// 测试用长整型枚举
/// </summary>
public enum TestLong : long {
    Small = 1,
    Big = long.MaxValue
}

/// <summary>
/// 测试用含负数成员的枚举
/// </summary>
public enum TestSigned : long {
    FarNegative = -5_000_000_000L,
    Negative = -3,
    Zero = 0,
    Positive = 5
}

/// <summary>
/// 测试用 ulong 底层超出 long 范围的枚举
/// </summary>
public enum TestULong : ulong {
    Big = ulong.MaxValue
}

/// <summary>
/// 测试用别名枚举:First 与 Second 同值,枚举项按首成员去重
/// </summary>
public enum TestAlias {
    First = 1,
    Second = 1,
    Third = 2
}

/// <summary>
/// 测试用枚举:被程序集级忽略特性排除,用于验证无解析器路径
/// </summary>
public enum IgnoredColor {
    None = 0,
    Yellow = 4
}

/// <summary>
/// 枚举解析测试:生成器路径与无解析器路径
/// </summary>
public class EnumTests {

    #region 生成器自动注册路径(消费程序集枚举)

    [Fact]
    public void TestGeneratedResolverParseByName() {
        Assert.True( EnumParser.TryParse<TestColor>( "Green", out var value ) );
        Assert.Equal( TestColor.Green, value );
    }

    [Fact]
    public void TestGeneratedResolverParseIgnoreNameCase() {
        // 生成器产物 OrdinalIgnoreCase,大小写不敏感
        Assert.True( EnumParser.TryParse<TestColor>( "green", out var value ) );
        Assert.Equal( TestColor.Green, value );
    }

    [Fact]
    public void TestGeneratedResolverParseByValue() {
        Assert.True( EnumParser.TryParse<TestColor>( "3", out var value ) );
        Assert.Equal( TestColor.Blue, value );
    }

    [Fact]
    public void TestGeneratedResolverNullableEnum() {
        Assert.True( EnumParser.TryParse<TestColor?>( "Red", out var value ) );
        Assert.Equal( TestColor.Red, value );
    }

    [Fact]
    public void TestGeneratedResolverLongUnderlying() {
        // long 底层枚举的全部成员均可按名与按值解析
        Assert.True( EnumParser.TryParse<TestLong>( "Small", out var value ) );
        Assert.Equal( TestLong.Small, value );
        Assert.True( EnumParser.TryParse<TestLong>( "1", out value ) );
        Assert.Equal( TestLong.Small, value );
        Assert.True( EnumParser.TryParse<TestLong>( "Big", out value ) );
        Assert.Equal( TestLong.Big, value );
        Assert.True( EnumParser.TryParse<TestLong>( "9223372036854775807", out value ) );
        Assert.Equal( TestLong.Big, value );
    }

    [Fact]
    public void TestGeneratedResolverByteSpan() {
        var bytes = Encoding.UTF8.GetBytes( "Blue" );
        Assert.True( EnumParser.TryParse<TestColor>( bytes, out var value ) );
        Assert.Equal( TestColor.Blue, value );
    }

    [Fact]
    public void TestGeneratedResolverUndefinedValueRejected() {
        // BCL 解析接受任意数值,定义校验拦截未定义值
        Assert.False( EnumParser.TryParse<TestColor>( "10", out _ ) );
    }

    [Fact]
    public void TestGeneratedResolverUnknownName() {
        Assert.False( EnumParser.TryParse<TestColor>( "Purple", out _ ) );
    }

    [Fact]
    public void TestEnumResolverCache() {
        // 一次固化:Meta 可缓存
        Assert.NotNull( EnumResolvers<TestColor>.Resolver );
        Assert.True( EnumResolvers<TestColor>.Resolver.IsDefined( 2 ) );
    }

    #endregion

    #region 无解析器路径(程序集级忽略排除,零抛错)

    [Fact]
    public void TestNoMetaParseFails() {
        // 忽略特性排除的枚举无解析器,解析返回 false,零抛错
        Assert.False( EnumParser.TryParse<IgnoredColor>( "Yellow", out _ ) );
    }

    [Fact]
    public void TestNoMetaParseBytesFails() {
        Assert.False( EnumParser.TryParse<IgnoredColor>( Encoding.UTF8.GetBytes( "Yellow" ), out _ ) );
    }

    [Fact]
    public void TestNoMetaTryGetValueRejectsUnregistered() {
        // 必须校验是否定义:未注册枚举无法校验,一律返回 false
        Assert.False( EnumParser.TryGetValue( IgnoredColor.Yellow, out _ ) );
        Assert.False( EnumParser.TryGetValue<object>( IgnoredColor.Yellow, out _ ) );
        Assert.False( EnumParser.TryGetValue( typeof( IgnoredColor ), (object)IgnoredColor.Yellow, out _ ) );
    }

    [Fact]
    public void TestNoMetaNonEnumType() {
        Assert.False( EnumParser.TryParse<int>( "1", out _ ) );
    }

    [Fact]
    public void TestNoMetaEmpty() {
        Assert.False( EnumParser.TryParse<TestColor>( ReadOnlySpan<char>.Empty, out _ ) );
    }

    #endregion

}
