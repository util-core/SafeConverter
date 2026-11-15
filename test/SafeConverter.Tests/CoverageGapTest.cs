using System;
using System.Text;
using SafeConverter;
using Xunit;

namespace SafeConverter.Tests;

/// <summary>
/// 低覆盖公开路径补充测试
/// </summary>
public class CoverageGapTest {

    #region BufferConvert TryWrite 泛型

    /// <summary>
    /// 测试 TryWrite&lt;T&gt; 的常用类型分派与边界
    /// </summary>
    [Fact]
    public void TryWriteGeneric_CoversSupportedTypes() {
        byte[] buffer = new byte[32];
        Assert.True( BufferConvert.TryWrite( true, buffer ) );
        Assert.True( BufferConvert.TryWrite( (byte)1, buffer ) );
        Assert.True( BufferConvert.TryWrite( (sbyte)-1, buffer ) );
        Assert.True( BufferConvert.TryWrite( (short)-2, buffer ) );
        Assert.True( BufferConvert.TryWrite( (ushort)2, buffer ) );
        Assert.True( BufferConvert.TryWrite( 3, buffer ) );
        Assert.True( BufferConvert.TryWrite( 4U, buffer ) );
        Assert.True( BufferConvert.TryWrite( 5L, buffer ) );
        Assert.True( BufferConvert.TryWrite( 6UL, buffer ) );
        Assert.True( BufferConvert.TryWrite( 7f, buffer ) );
        Assert.True( BufferConvert.TryWrite( 8d, buffer ) );
        Assert.True( BufferConvert.TryWrite( 9m, buffer ) );
        Assert.True( BufferConvert.TryWrite( 'A', buffer ) );
        Assert.True( BufferConvert.TryWrite( new DateTime( 2023, 1, 1 ), buffer ) );
        Assert.True( BufferConvert.TryWrite( TimeSpan.FromSeconds( 1 ), buffer ) );
        Assert.True( BufferConvert.TryWrite( Guid.NewGuid(), buffer ) );
        Assert.True( BufferConvert.TryWrite( "ab", buffer ) );
        Assert.True( BufferConvert.TryWrite( new byte[] { 1, 2, 3 }, buffer ) );

        Assert.False( BufferConvert.TryWrite( 1, new byte[2] ) );
        Assert.False( BufferConvert.TryWrite( (string)null, buffer ) );
        Assert.False( BufferConvert.TryWrite( new object(), buffer ) );
    }

    #endregion

    #region EnumHelper 低覆盖分支

    /// <summary>
    /// 测试非 int 底层枚举的 int 解析与泛型数值解析
    /// </summary>
    [Fact]
    public void EnumHelper_ParseNumericPaths_Work() {
        Assert.Equal( FixLongEnum.Small, EnumHelper.Parse<FixLongEnum>( 1 ) );
        Assert.Equal( FixLongEnum.Big, EnumHelper.Parse<long, FixLongEnum>( long.MaxValue ) );
        Assert.Equal( FixLongEnum.Big, EnumHelper.Parse<object, FixLongEnum>( long.MaxValue ) );
        Assert.Equal( FixULongEnum.Big, EnumHelper.Parse<ulong, FixULongEnum>( ulong.MaxValue ) );
        Assert.Equal( FixUIntEnum.Big, EnumHelper.Parse<uint, FixUIntEnum>( 4_000_000_000U ) );
    }

    #endregion

    #region IgnoreEnumResolverAttribute

    /// <summary>
    /// 测试忽略特性的构造与属性
    /// </summary>
    [Fact]
    public void IgnoreEnumResolverAttribute_Properties_Work() {
        var attribute = new IgnoreEnumResolverAttribute( typeof( FixNonFlags ) ) {
            FullName = "My.Namespace.*",
            AssemblyName = "ThirdParty.*"
        };
        Assert.Equal( typeof( FixNonFlags ), attribute.EnumType );
        Assert.Equal( "My.Namespace.*", attribute.FullName );
        Assert.Equal( "ThirdParty.*", attribute.AssemblyName );
    }

    #endregion

    #region BufferConvert ReadString

    /// <summary>
    /// 测试 ReadString 的编码、索引与计数重载
    /// </summary>
    [Fact]
    public void ReadString_Overloads_Work() {
        byte[] text = Encoding.UTF8.GetBytes( "hello" );
        Assert.Equal( "hello", BufferConvert.ReadString( text ) );
        Assert.Equal( "hello", BufferConvert.ReadString( text, Encoding.UTF8 ) );
        Assert.Equal( "ell", BufferConvert.ReadString( text, 1, 3 ) );
        Assert.Equal( "ell", BufferConvert.ReadString( text, 1, 3, Encoding.UTF8 ) );
        Assert.Equal( string.Empty, BufferConvert.ReadString( text, -1 ) );
        Assert.Equal( string.Empty, BufferConvert.ReadString( text, 99 ) );
        Assert.Equal( string.Empty, BufferConvert.ReadString( text, 1, -1 ) );
        Assert.Equal( string.Empty, BufferConvert.ReadString( (byte[])null ) );
    }

    #endregion

    #region ByteSpanParser 文本类型

    /// <summary>
    /// 测试 UTF-8 的 DateOnly/TimeOnly/DateTimeOffset/String/Object 解析
    /// </summary>
    [Fact]
    public void ByteSpanParser_TextTypes_Work() {
        Assert.Equal( new DateOnly( 2023, 1, 1 ), ByteSpanParser.Parse<DateOnly>( "2023-01-01"u8 ) );
        Assert.Equal( new TimeOnly( 12, 30 ), ByteSpanParser.Parse<TimeOnly>( "12:30"u8 ) );
        DateTimeOffset offset = ByteSpanParser.Parse<DateTimeOffset>( "2023-01-01T12:30:00+08:00"u8 );
        Assert.Equal( new DateTime( 2023, 1, 1, 12, 30, 0 ), offset.DateTime );
        Assert.Equal( "hello", ByteSpanParser.Parse<string>( "hello"u8 ) );
        Assert.IsType<double>( ByteSpanParser.Parse<object>( "1.5"u8 ) );
    }

    #endregion
}
