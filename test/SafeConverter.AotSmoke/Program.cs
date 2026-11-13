using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using SafeConverter;

namespace SafeConverter.AotSmoke;

/// <summary>
/// AOT/裁剪冒烟测试枚举
/// </summary>
public enum AotColor {
    Red = 1,
    Green = 2
}

/// <summary>
/// 手动元数据,避免 AOT 发布时把 netstandard2.0 生成器项目带入编译
/// </summary>
public sealed class AotColorMeta : IEnumMeta, IEnumMeta<AotColor> {
    private readonly Dictionary<string, Int128> _nameToValue = new( StringComparer.OrdinalIgnoreCase ) {
        ["Red"] = 1,
        ["Green"] = 2
    };
    private readonly Dictionary<Int128, string> _valueToName = new() {
        [1] = "Red",
        [2] = "Green"
    };

    public Type DataType => typeof( int );
    public bool IsFlags => false;
    public IReadOnlyDictionary<string, Int128> NameToValueMap => _nameToValue;
    public IReadOnlyDictionary<Int128, string> ValueToNameMap => _valueToName;
    public IReadOnlyDictionary<Int128, string> ValueToDescriptionMap => _valueToName;

    public bool TryParse( ReadOnlySpan<char> input, out Int128 value ) {
        value = default;
        if( Int128.TryParse( input, NumberStyles.Integer, CultureInfo.InvariantCulture, out value ) )
            return true;
        return _nameToValue.TryGetValue( input.ToString(), out value );
    }

    public bool TryParse( ReadOnlySpan<char> input, out AotColor value ) {
        value = default;
        if( _nameToValue.TryGetValue( input.ToString(), out Int128 raw ) ) {
            value = (AotColor)(int)raw;
            return true;
        }
        return false;
    }
}

/// <summary>
/// AOT/裁剪冒烟入口
/// </summary>
public static class Program {
    /// <summary>
    /// 运行关键路径,全部通过返回 0
    /// </summary>
    public static int Main() {
        EnumMetaCatalog.Add( typeof( AotColor ), new AotColorMeta() );
        Require( SafeConvert.To<AotColor>( "Green" ) == AotColor.Green, "enum string" );
        Require( SafeConvert.To<AotColor>( 1 ) == AotColor.Red, "enum numeric" );
        Require( SafeConvert.To<byte[]>( "hello" ).AsSpan().SequenceEqual( Encoding.UTF8.GetBytes( "hello" ) ), "text bytes" );
        Require( BufferConvert.ToBytesFromHex( "DE-AD" ).AsSpan().SequenceEqual( new byte[] { 0xDE, 0xAD } ), "hex bytes" );
        Require( SafeConvert.TryTo( "123", out int value ) && value == 123, "try to" );
        Require( EnumHelper.IsDefined<AotColor>( 2 ), "is defined" );
        Require( EnumHelper.GetDescription( AotColor.Green ) == "Green", "description" );
        return 0;
    }

    private static void Require( bool condition, string name ) {
        if( condition == false )
            throw new InvalidOperationException( $"{name} failed" );
    }
}
