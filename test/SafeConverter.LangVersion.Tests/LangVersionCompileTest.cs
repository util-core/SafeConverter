using System.Text;
using SafeConverter;
using Xunit;

namespace SafeConverter.LangVersion.Tests;

/// <summary>
/// C# 12 消费方编译与运行验证:字符串字面量必须解析到显式 string 重载
/// </summary>
public enum LangColor {
    Red = 1,
    Green = 2
}

/// <summary>
/// 低语言版本编译冒烟测试
/// </summary>
public class LangVersionCompileTest {

    /// <summary>
    /// string 字面量在 C# 12 下不应出现 CS0121,且目标语义与 string 重载一致
    /// </summary>
    [Fact]
    public void StringLiteral_ResolvesToStringOverload() {
        Assert.Equal( LangColor.Green, SafeConvert.To<LangColor>( "Green" ) );
        Assert.Equal( LangColor.Red, SafeConvert.To<LangColor>( "1" ) );
        Assert.Equal( Encoding.UTF8.GetBytes( "hello" ), SafeConvert.To<byte[]>( "hello" ) );
        Assert.Equal( "123", SafeConvert.To<object>( "123" ) );
        Assert.Equal( 123, SafeConvert.To<int>( "123" ) );
    }
}
