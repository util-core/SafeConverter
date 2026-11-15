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

    #region P1-2 GetValue 校验

    /// <summary>
    /// GetValue 的数值/字符串/枚举实例路径必须一致校验定义
    /// </summary>
    [Fact]
    public void P1_2_GetValue_RejectsUndefinedValuesOnEveryPath() {
        Assert.Null( EnumHelper.GetValue( typeof( R3FixNonFlags ), 4 ) );
        Assert.Null( EnumHelper.GetValue( typeof( R3FixNonFlags ), "4" ) );
        Assert.Null( EnumHelper.GetValue<R3FixNonFlags>( 4 ) );
        Assert.Null( EnumHelper.GetValue<R3FixNonFlags>( (object)4 ) );
        Assert.Null( EnumHelper.GetValue<R3FixNonFlags>( (R3FixNonFlags)4 ) );

        Assert.Equal( 2, EnumHelper.GetValue( typeof( R3FixNonFlags ), 2 ) );
        Assert.Equal( 2, EnumHelper.GetValue<R3FixNonFlags>( (object)R3FixNonFlags.B ) );
        Assert.Equal( 2, EnumHelper.GetValue<R3FixNonFlags>( R3FixNonFlags.B ) );
    }

    /// <summary>
    /// GetValue 必须拒绝另一个枚举类型的实例
    /// </summary>
    [Fact]
    public void P1_2_GetValue_RejectsForeignEnumType() {
        Assert.Null( EnumHelper.GetValue<R3FixNonFlags>( R3FixOtherEnum.Z ) );
        Assert.Null( EnumHelper.GetValue<R3FixNonFlags>( (object)R3FixOtherEnum.Z ) );
        Assert.Null( EnumHelper.GetValue( typeof( R3FixNonFlags ), (object)R3FixOtherEnum.Z ) );
        Assert.Null( EnumHelper.GetValue( typeof( R3FixNonFlags ), R3FixOtherEnum.Z ) );
    }

    /// <summary>
    /// GetValue 对合法 Flags 组合仍返回枚举值
    /// </summary>
    [Fact]
    public void P1_2_GetValue_AcceptsValidFlagsCombination() {
        Assert.Equal( 3, EnumHelper.GetValue<R3FixFlagsNoComposite>( 3 ) );
        Assert.Equal( 3, EnumHelper.GetValue<R3FixFlagsNoComposite>( (object)3 ) );
        Assert.Equal( 3, EnumHelper.GetValue<R3FixFlagsNoComposite>( R3FixFlagsNoComposite.A | R3FixFlagsNoComposite.B ) );
        Assert.Null( EnumHelper.GetValue<R3FixFlagsNoComposite>( 8 ) );
    }

    #endregion
}
