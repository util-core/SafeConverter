using System;
using SafeConverter;
using SafeConverter.Enums;

namespace SafeConverter.AotSmoke;

/// <summary>
/// AOT/裁剪冒烟测试枚举,解析器由源生成模块初始化器注册
/// </summary>
public enum AotColor {
    Red = 1,
    Green = 2
}

/// <summary>
/// AOT/裁剪冒烟入口
/// </summary>
public static class Program {
    /// <summary>
    /// 运行关键路径,全部通过返回 0
    /// </summary>
    public static int Main() {
        Require( EnumResolvers<AotColor>.Resolver != null, "module initializer registered resolver" );
        Require( BufferConvert.ToBytesFromHex( "DE-AD" ).AsSpan().SequenceEqual( new byte[] { 0xDE, 0xAD } ), "hex bytes" );
        Require( SafeConvert.TryTo( "123", out int value ) && value == 123, "try to" );
        Require( EnumParser.IsDefined<AotColor>( 2 ), "is defined" );
        Require( EnumParser.GetDescription( AotColor.Green ) == "Green", "description" );
        return 0;
    }

    private static void Require( bool condition, string name ) {
        if( condition == false )
            throw new InvalidOperationException( $"{name} failed" );
    }
}
