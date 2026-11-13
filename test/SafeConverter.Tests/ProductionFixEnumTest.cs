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
/// byte 底层 Flags 测试枚举
/// </summary>
[Flags]
public enum R3FixFlagsByte : byte {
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
/// 可替换元数据测试枚举
/// </summary>
public enum R3FixReplaceableEnum {
    A = 1,
    B = 2
}

/// <summary>
/// 错误底层类型的元数据,用于验证目录拒绝非法注册
/// </summary>
public sealed class R3FixWrongWidthMeta : IEnumMeta, IEnumMeta<R3FixNonFlags> {
    private readonly Dictionary<string, Int128> _nameToValue = new() { ["A"] = 1 };
    private readonly Dictionary<Int128, string> _valueToName = new() { [1] = "A" };

    public Type DataType => typeof( ulong );
    public bool IsFlags => false;
    public IReadOnlyDictionary<string, Int128> NameToValueMap => _nameToValue;
    public IReadOnlyDictionary<Int128, string> ValueToNameMap => _valueToName;
    public IReadOnlyDictionary<Int128, string> ValueToDescriptionMap => _valueToName;

    public bool TryParse( ReadOnlySpan<char> input, out Int128 value ) {
        value = default;
        return _nameToValue.TryGetValue( input.ToString(), out value );
    }

    public bool TryParse( ReadOnlySpan<char> input, out R3FixNonFlags value ) {
        value = default;
        return false;
    }
}

/// <summary>
/// 合法的手动元数据,用于验证替换与最后写入生效
/// </summary>
public sealed class R3FixReplaceableMeta : IEnumMeta, IEnumMeta<R3FixReplaceableEnum>, INameEnumMeta<R3FixReplaceableEnum> {
    private readonly Dictionary<string, Int128> _nameToValue = new( StringComparer.OrdinalIgnoreCase ) {
        ["Custom"] = 7
    };
    private readonly Dictionary<Int128, string> _valueToName = new() {
        [7] = "Custom"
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

    public bool TryParse( ReadOnlySpan<char> input, out R3FixReplaceableEnum value ) {
        value = default;
        if( _nameToValue.TryGetValue( input.ToString(), out Int128 raw ) ) {
            value = (R3FixReplaceableEnum)(int)raw;
            return true;
        }
        return false;
    }

    public bool TryParseName( ReadOnlySpan<char> input, out R3FixReplaceableEnum value )
        => TryParse( input, out value );
}

/// <summary>
/// 第三次评估 P1/P3 枚举回归测试
/// </summary>
public class ProductionFixEnumTest {

    #region P1-1 Flags 数值组合

    /// <summary>
    /// Flags 数值组合在 IsDefined/Parse/GetValue 全路径应保持一致
    /// </summary>
    [Fact]
    public void P1_1_FlagsNumericCombination_IsConsistentAcrossAllPaths() {
        const int combination = 3;

        Assert.True( EnumHelper.IsDefined<R3FixFlagsNoComposite>( combination ) );
        Assert.True( EnumHelper.IsDefined<R3FixFlagsNoComposite>( "3" ) );
        Assert.True( EnumHelper.IsDefined<R3FixFlagsNoComposite>( "A,B" ) );
        Assert.True( EnumHelper.IsDefined<R3FixFlagsNoComposite>( "A, B" ) );
        Assert.False( EnumHelper.IsDefined<R3FixFlagsNoComposite>( 8 ) );
        Assert.False( EnumHelper.IsDefined<R3FixFlagsNoComposite>( "8" ) );

        Assert.Equal( R3FixFlagsNoComposite.A | R3FixFlagsNoComposite.B, EnumHelper.Parse<R3FixFlagsNoComposite>( combination ) );
        Assert.Equal( R3FixFlagsNoComposite.A | R3FixFlagsNoComposite.B, EnumHelper.Parse<R3FixFlagsNoComposite>( (byte)combination ) );
        Assert.Equal( R3FixFlagsNoComposite.A | R3FixFlagsNoComposite.B, EnumHelper.ParseFromObject<R3FixFlagsNoComposite>( combination ) );
        Assert.Equal( R3FixFlagsNoComposite.A | R3FixFlagsNoComposite.B, SafeConvert.To<R3FixFlagsNoComposite>( combination ) );
        Assert.Equal( R3FixFlagsNoComposite.A | R3FixFlagsNoComposite.B, SafeConvert.To<R3FixFlagsNoComposite>( (object)combination ) );
        Assert.Equal( R3FixFlagsNoComposite.A | R3FixFlagsNoComposite.B, SafeConvert.To<R3FixFlagsNoComposite>( (byte)combination ) );
        Assert.Equal( R3FixFlagsNoComposite.A | R3FixFlagsNoComposite.B, SafeConvert.To<R3FixFlagsNoComposite>( (long)combination ) );
        Assert.Equal( R3FixFlagsNoComposite.A | R3FixFlagsNoComposite.B, SafeConvert.To<R3FixFlagsNoComposite>( "3" ) );
    }

    /// <summary>
    /// 非 Flags 枚举仍应拒绝未定义数值,避免修复 Flags 时放宽校验
    /// </summary>
    [Fact]
    public void P1_1_NonFlagsUndefinedValue_IsStillRejected() {
        Assert.False( EnumHelper.IsDefined<R3FixNonFlags>( 3 ) );
        Assert.False( EnumHelper.IsDefined<R3FixNonFlags>( "3" ) );
        Assert.False( EnumHelper.IsDefined<R3FixNonFlags>( "A,B" ) );
        Assert.Equal( default, EnumHelper.Parse<R3FixNonFlags>( 3 ) );
        Assert.Equal( default, SafeConvert.To<R3FixNonFlags>( 3 ) );
        Assert.Equal( default, SafeConvert.To<R3FixNonFlags>( (object)3 ) );
    }

    /// <summary>
    /// byte 底层 Flags 组合必须走同一掩码校验
    /// </summary>
    [Fact]
    public void P1_1_ByteUnderlyingFlagsCombination_IsAccepted() {
        Assert.True( EnumHelper.IsDefined<R3FixFlagsByte>( 3 ) );
        Assert.True( EnumHelper.IsDefined<R3FixFlagsByte>( (byte)3 ) );
        Assert.Equal( R3FixFlagsByte.A | R3FixFlagsByte.B, EnumHelper.Parse<R3FixFlagsByte>( (byte)3 ) );
        Assert.Equal( R3FixFlagsByte.A | R3FixFlagsByte.B, SafeConvert.To<R3FixFlagsByte>( (object)(byte)3 ) );
        Assert.Equal( default( R3FixFlagsByte ), SafeConvert.To<R3FixFlagsByte>( (byte)8 ) );
    }

    #endregion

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
    /// GetValue 对合法 Flags 组合仍返回原始值
    /// </summary>
    [Fact]
    public void P1_2_GetValue_AcceptsValidFlagsCombination() {
        Assert.Equal( 3, EnumHelper.GetValue<R3FixFlagsNoComposite>( 3 ) );
        Assert.Equal( 3, EnumHelper.GetValue<R3FixFlagsNoComposite>( (object)3 ) );
        Assert.Equal( 3, EnumHelper.GetValue<R3FixFlagsNoComposite>( R3FixFlagsNoComposite.A | R3FixFlagsNoComposite.B ) );
        Assert.Null( EnumHelper.GetValue<R3FixFlagsNoComposite>( 8 ) );
    }

    #endregion

    #region P1-3 手动元数据注册校验

    /// <summary>
    /// 错误底层类型的元数据必须被拒绝,不能污染全局目录
    /// </summary>
    [Fact]
    public void P1_3_Add_RejectsWrongUnderlyingType() {
        var meta = new R3FixWrongWidthMeta();
        Assert.Throws<ArgumentException>( () => EnumMetaCatalog.Add( typeof( R3FixNonFlags ), meta ) );
        Assert.False( EnumMetaCatalog.TryAdd( typeof( R3FixNonFlags ), meta ) );

        // 目录未被污染:生成元数据仍然生效,且不会抛 NotSupportedException
        Assert.Equal( 2, SafeConvert.ToInt( R3FixNonFlags.B ) );
        Assert.Equal( R3FixNonFlags.B, SafeConvert.To<R3FixNonFlags>( 2 ) );
    }

    /// <summary>
    /// 非枚举类型必须被拒绝
    /// </summary>
    [Fact]
    public void P1_3_Add_RejectsNonEnumType() {
        var meta = new R3FixWrongWidthMeta();
        Assert.Throws<ArgumentException>( () => EnumMetaCatalog.Add( typeof( string ), meta ) );
        Assert.False( EnumMetaCatalog.TryAdd( typeof( string ), meta ) );
    }

    /// <summary>
    /// null 注册保持零抛错
    /// </summary>
    [Fact]
    public void P1_3_Add_NullInputs_AreIgnored() {
        EnumMetaCatalog.Add( null, new R3FixWrongWidthMeta() );
        EnumMetaCatalog.Add( typeof( R3FixNonFlags ), null );
        Assert.Null( EnumMetaCatalog.GetMeta( null ) );
    }

    /// <summary>
    /// 合法手动元数据可注册,并且晚上注册后缓存必须刷新(最后写入生效)
    /// </summary>
    [Fact]
    public void P1_3_Add_ValidMeta_ReplacesCachedMeta() {
        EnumMetaCatalog.Add( typeof( R3FixReplaceableEnum ), new R3FixReplaceableMeta() );

        Assert.IsType<R3FixReplaceableMeta>( EnumMeta<R3FixReplaceableEnum>.Meta );
        Assert.True( EnumParser.TryParse<R3FixReplaceableEnum>( "Custom", out R3FixReplaceableEnum value ) );
        Assert.Equal( (R3FixReplaceableEnum)7, value );
        Assert.False( EnumParser.TryParse<R3FixReplaceableEnum>( "A", out _ ) );
    }

    /// <summary>
    /// TryAdd 已存在时返回 false,不覆盖现有元数据
    /// </summary>
    [Fact]
    public void P1_3_TryAdd_DoesNotOverwriteExistingMeta() {
        Assert.False( EnumMetaCatalog.TryAdd( typeof( R3FixReplaceableEnum ), new R3FixReplaceableMeta() ) );
    }

    #endregion
}
