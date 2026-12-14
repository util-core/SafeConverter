using SafeConverter.Enums;

namespace SafeConverter.Tests;

/// <summary>
/// Flags 枚举全位成员边界测试
/// </summary>
public class FlagsAllBitsMemberTest {

    #region 全位成员不参与组合掩码

    /// <summary>
    /// 测试含全位成员时掩码不放行掩码外的值
    /// </summary>
    [Fact]
    public void TestAllBitsMember_MaskStaysEffective() {
        IEnumResolver resolver = EnumResolvers<AllBitsFlags>.Resolver;
        Assert.True( resolver.IsDefined( 1 ) );
        Assert.True( resolver.IsDefined( 3 ) );
        Assert.True( resolver.IsDefined( -1 ) );
        Assert.False( resolver.IsDefined( 4 ) );
        Assert.False( resolver.IsDefined( 12345 ) );
    }

    /// <summary>
    /// 测试含全位成员时解析入口拒绝掩码外的值
    /// </summary>
    [Fact]
    public void TestAllBitsMember_ParseRejectsOutOfMaskValue() {
        Assert.True( EnumParser.TryParse<AllBitsFlags>( 3, out AllBitsFlags combination ) );
        Assert.Equal( AllBitsFlags.Read | AllBitsFlags.Write, combination );
        Assert.True( EnumParser.TryParse<AllBitsFlags>( -1, out AllBitsFlags all ) );
        Assert.Equal( AllBitsFlags.All, all );
        Assert.False( EnumParser.TryParse<AllBitsFlags>( 4, out AllBitsFlags outOfMask ) );
        Assert.False( EnumParser.TryParse<AllBitsFlags>( 12345, out AllBitsFlags arbitrary ) );
    }

    /// <summary>
    /// 测试仅有全位成员时只认精确成员
    /// </summary>
    [Fact]
    public void TestOnlyAllBitsMember_OnlyExactMemberDefined() {
        IEnumResolver resolver = EnumResolvers<OnlyAllBitsFlags>.Resolver;
        Assert.True( resolver.IsDefined( -1 ) );
        Assert.False( resolver.IsDefined( 1 ) );
        Assert.False( resolver.IsDefined( 12345 ) );
    }

    /// <summary>
    /// 测试无符号全位成员时掩码不放行掩码外的值
    /// </summary>
    [Fact]
    public void TestUnsignedAllBitsMember_MaskStaysEffective() {
        IEnumResolver resolver = EnumResolvers<ULongAllBitsFlags>.Resolver;
        Assert.True( resolver.IsDefined( 1 ) );
        Assert.True( resolver.IsDefined( ulong.MaxValue ) );
        Assert.False( resolver.IsDefined( 2 ) );
    }

    #endregion
}

/// <summary>
/// 含全位成员的 Flags 枚举
/// </summary>
[Flags]
public enum AllBitsFlags {
    None = 0,
    Read = 1,
    Write = 2,
    All = -1
}

/// <summary>
/// 仅含全位成员的 Flags 枚举
/// </summary>
[Flags]
public enum OnlyAllBitsFlags {
    All = -1
}

/// <summary>
/// 含无符号全位成员的 Flags 枚举
/// </summary>
[Flags]
public enum ULongAllBitsFlags : ulong {
    A = 1,
    All = ulong.MaxValue
}
