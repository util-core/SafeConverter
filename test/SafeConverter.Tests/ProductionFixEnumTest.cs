using SafeConverter.Enums;

namespace SafeConverter.Tests;

/// <summary>
/// Flags 数值组合测试枚举:故意不声明 1|2 的复合成员
/// </summary>
[Flags]
public enum R3FixFlagsNoComposite {
    None = 0,
    A = 1,
    B = 2,
    C = 4
}

/// <summary>
/// 非 Flags 测试枚举
/// </summary>
public enum R3FixNonFlags {
    A = 1,
    B = 2
}

/// <summary>
/// 另一个枚举类型,用于跨枚举类型校验
/// </summary>
public enum R3FixOtherEnum {
    Z = 1
}

/// <summary>
/// 第三次评估 P1/P3 枚举回归测试
/// </summary>
public class ProductionFixEnumTest {

    #region P1-2 TryGetValue 校验

    /// <summary>
    /// TryGetValue 的数值/字符串输入校验定义,枚举实例直接取其底层值
    /// </summary>
    [Fact]
    public void P1_2_TryGetValue_RejectsUndefinedInputValues() {
        Assert.False( EnumParser.TryGetValue( typeof( R3FixNonFlags ), 4, out _ ) );
        Assert.False( EnumParser.TryGetValue( typeof( R3FixNonFlags ), "4", out _ ) );
        Assert.False( EnumParser.TryGetValue<R3FixNonFlags>( 4, out _ ) );
        Assert.False( EnumParser.TryGetValue<R3FixNonFlags>( (object)4, out _ ) );
        Assert.False( EnumParser.TryGetValue<R3FixNonFlags>( "4", out _ ) );

        Assert.True( EnumParser.TryGetValue<R3FixNonFlags>( " B ", out int value ) );
        Assert.Equal( 2, value );
        Assert.True( EnumParser.TryGetValue<R3FixNonFlags>( (R3FixNonFlags)4, out value ) );
        Assert.Equal( 4, value );
        Assert.True( EnumParser.TryGetValue( typeof( R3FixNonFlags ), 2, out value ) );
        Assert.Equal( 2, value );
        Assert.True( EnumParser.TryGetValue<R3FixNonFlags>( (object)R3FixNonFlags.B, out value ) );
        Assert.Equal( 2, value );
        Assert.True( EnumParser.TryGetValue<R3FixNonFlags>( R3FixNonFlags.B, out value ) );
        Assert.Equal( 2, value );
    }

    /// <summary>
    /// TryGetValue 必须拒绝另一个枚举类型的实例
    /// </summary>
    [Fact]
    public void P1_2_TryGetValue_RejectsForeignEnumType() {
        Assert.False( EnumParser.TryGetValue<R3FixNonFlags>( R3FixOtherEnum.Z, out _ ) );
        Assert.False( EnumParser.TryGetValue<R3FixNonFlags>( (object)R3FixOtherEnum.Z, out _ ) );
        Assert.False( EnumParser.TryGetValue( typeof( R3FixNonFlags ), (object)R3FixOtherEnum.Z, out _ ) );
        Assert.False( EnumParser.TryGetValue( typeof( R3FixNonFlags ), R3FixOtherEnum.Z, out _ ) );
    }

    /// <summary>
    /// TryGetValue 对合法 Flags 组合仍返回枚举值
    /// </summary>
    [Fact]
    public void P1_2_TryGetValue_AcceptsValidFlagsCombination() {
        Assert.True( EnumParser.TryGetValue<R3FixFlagsNoComposite>( 3, out int value ) );
        Assert.Equal( 3, value );
        Assert.True( EnumParser.TryGetValue<R3FixFlagsNoComposite>( (object)3, out value ) );
        Assert.Equal( 3, value );
        Assert.True( EnumParser.TryGetValue<R3FixFlagsNoComposite>( R3FixFlagsNoComposite.A | R3FixFlagsNoComposite.B, out value ) );
        Assert.Equal( 3, value );
        Assert.False( EnumParser.TryGetValue<R3FixFlagsNoComposite>( 8, out _ ) );
    }

    #endregion
}
