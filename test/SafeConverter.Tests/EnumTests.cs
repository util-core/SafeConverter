using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using SafeConverter;
using SafeConverter.Internal;
using TypeMetadata;
using Xunit;

[assembly: IgnoreEnumMeta( typeof( SafeConverter.Tests.IgnoredColor ) )]

namespace SafeConverter.Tests;

/// <summary>
/// 测试用枚举:由源生成器自动生成元数据(在入口方法调用点被收集)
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
/// 测试用枚举:被程序集级忽略特性排除,用于验证无元数据路径
/// </summary>
public enum IgnoredColor {
    None = 0,
    Yellow = 4
}

/// <summary>
/// 手动注册元数据用的测试元数据(模拟无生成器的第三方注册)
/// </summary>
public class ManualColorMeta : IEnumMeta, IEnumMeta<ManualColor> {
    private readonly Dictionary<string, Int128> _nameToValue = new( StringComparer.OrdinalIgnoreCase ) {
        ["White"] = 10,
        ["Black"] = 20
    };
    private readonly Dictionary<Int128, string> _valueToName = new() {
        [10] = "White",
        [20] = "Black"
    };

    public Type DataType => typeof( int );
    public bool IsFlags => false;
    public IReadOnlyDictionary<string, Int128> NameToValueMap => _nameToValue;
    public IReadOnlyDictionary<Int128, string> ValueToNameMap => _valueToName;
    public IReadOnlyDictionary<Int128, string> ValueToDescriptionMap => _valueToName;

    public bool TryParse( ReadOnlySpan<char> input, out Int128 value ) {
        value = 0;
        if( Int128.TryParse( input, NumberStyles.Integer, CultureInfo.InvariantCulture, out value ) )
            return true;
        if( _nameToValue.TryGetValue( input.ToString(), out value ) )
            return true;
        return false;
    }

    public bool TryParse( ReadOnlySpan<char> input, out ManualColor value ) {
        if( TryParse( input, out Int128 intValue ) && intValue >= int.MinValue && intValue <= int.MaxValue && System.Enum.IsDefined( typeof( ManualColor ), (int)intValue ) ) {
            value = (ManualColor)(int)intValue;
            return true;
        }
        value = default;
        return false;
    }
}

/// <summary>
/// 手动注册元数据的枚举(模拟第三方程序集枚举)
/// </summary>
public enum ManualColor {
    White = 10,
    Black = 20
}

/// <summary>
/// 枚举解析与元数据测试:生成器路径、手动注册路径、无元数据路径
/// </summary>
public class EnumTests {

    public EnumTests() {
        EnumMetaCatalog.Add( typeof( ManualColor ), new ManualColorMeta() );
    }

    #region 生成器自动注册路径(消费程序集枚举)

    [Fact]
    public void TestGeneratedMetaParseByName() {
        Assert.True( EnumParser.TryParse<TestColor>( "Green", out var value ) );
        Assert.Equal( TestColor.Green, value );
    }

    [Fact]
    public void TestGeneratedMetaParseIgnoreNameCase() {
        // 生成器产物 OrdinalIgnoreCase,大小写不敏感
        Assert.True( EnumParser.TryParse<TestColor>( "green", out var value ) );
        Assert.Equal( TestColor.Green, value );
    }

    [Fact]
    public void TestGeneratedMetaParseByValue() {
        Assert.True( EnumParser.TryParse<TestColor>( "3", out var value ) );
        Assert.Equal( TestColor.Blue, value );
    }

    [Fact]
    public void TestGeneratedMetaNullableEnum() {
        Assert.True( EnumParser.TryParse<TestColor?>( "Red", out var value ) );
        Assert.Equal( TestColor.Red, value );
    }

    [Fact]
    public void TestGeneratedMetaLongUnderlying() {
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
    public void TestGeneratedMetaByteSpan() {
        var bytes = Encoding.UTF8.GetBytes( "Blue" );
        Assert.True( EnumParser.TryParse<TestColor>( bytes, out var value ) );
        Assert.Equal( TestColor.Blue, value );
    }

    [Fact]
    public void TestGeneratedMetaUndefinedValueRejected() {
        // 元数据解析接受任意数值,定义校验拦截未定义值
        Assert.False( EnumParser.TryParse<TestColor>( "10", out _ ) );
    }

    [Fact]
    public void TestGeneratedMetaUnknownName() {
        Assert.False( EnumParser.TryParse<TestColor>( "Purple", out _ ) );
    }

    [Fact]
    public void TestEnumMetaCache() {
        // 一次固化:Meta 与 TypedMeta 可缓存
        Assert.NotNull( EnumMeta<TestColor>.Meta );
        Assert.NotNull( EnumMeta<TestColor>.TypedMeta );
        Assert.Equal( typeof( int ), EnumMeta<TestColor>.Meta.DataType );
    }

    #endregion

    #region 手动注册路径(模拟第三方枚举)

    [Fact]
    public void TestManualMetaParseByName() {
        Assert.True( EnumParser.TryParse<ManualColor>( "White", out var value ) );
        Assert.Equal( ManualColor.White, value );
    }

    [Fact]
    public void TestManualMetaGetValue() {
        Assert.Equal( 10, EnumHelper.GetValue( ManualColor.White ) );
        Assert.Equal( 10, EnumHelper.GetValue( typeof( ManualColor ), "White" ) );
    }

    [Fact]
    public void TestManualMetaParseFromObject() {
        Assert.Equal( ManualColor.Black, EnumHelper.ParseFromObject<ManualColor>( "Black" ) );
        Assert.Equal( ManualColor.Black, EnumHelper.ParseFromObject<ManualColor>( 20 ) );
        Assert.Equal( ManualColor.Black, EnumHelper.ParseFromObject<ManualColor>( ManualColor.Black ) );
    }

    [Fact]
    public void TestManualMetaToInt() {
        Assert.Equal( 20, SafeConvert.ToInt( ManualColor.Black ) );
    }

    #endregion

    #region 无元数据路径(程序集级忽略排除,零抛错)

    [Fact]
    public void TestNoMetaParseFails() {
        // 忽略特性排除的枚举无元数据,解析返回 false,零抛错
        Assert.False( EnumParser.TryParse<IgnoredColor>( "Yellow", out _ ) );
    }

    [Fact]
    public void TestNoMetaParseBytesFails() {
        Assert.False( EnumParser.TryParse<IgnoredColor>( Encoding.UTF8.GetBytes( "Yellow" ), out _ ) );
    }

    [Fact]
    public void TestNoMetaGetIntValueReturnsNull() {
        Assert.Null( EnumHelper.GetIntValue( IgnoredColor.Yellow ) );
    }

    [Fact]
    public void TestNoMetaNonEnumType() {
        Assert.False( EnumParser.TryParse<int>( "1", out _ ) );
        Assert.Null( EnumHelper.GetIntValue( 5 ) );
    }

    [Fact]
    public void TestNoMetaEmpty() {
        Assert.False( EnumParser.TryParse<TestColor>( ReadOnlySpan<char>.Empty, out _ ) );
    }

    #endregion

    #region 装箱 object 路径(IConvertible)

    [Fact]
    public void TestBoxedEnumGetValue() {
        Assert.Equal( 2, EnumHelper.GetValue<TestColor>( (object)TestColor.Green ) );
        Assert.Equal( 1, SafeConvert.ToInt( (object)TestColor.Red ) );
    }

    [Fact]
    public void TestBclEnumGetValueViaObjectPath() {
        // BCL 枚举经装箱 object 路径,IConvertible 转换,无需元数据
        Assert.Equal( 1, SafeConvert.ToInt( (object)DayOfWeek.Monday ) );
        Assert.Equal( 12, EnumHelper.GetValue( typeof( ConsoleColor ), (object)ConsoleColor.Red ) );
    }

    #endregion
}
