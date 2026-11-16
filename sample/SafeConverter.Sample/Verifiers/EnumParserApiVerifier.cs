namespace SafeConverter.Sample.Verifiers;

/// <summary>
/// EnumParser 全重载调用验证
/// </summary>
public static class EnumParserApiVerifier {

    #region Verify

    /// <summary>
    /// 验证 EnumParser 全部入口
    /// </summary>
    public static void Verify() {
        VerifyIsDefined();
        VerifyGetValue();
        VerifyGetDescription();
        VerifyParse();
        VerifyTryParseFromObject();
    }

    #endregion

    #region IsDefined

    /// <summary>
    /// 验证 IsDefined 各底层类型与边界值
    /// </summary>
    private static void VerifyIsDefined() {
        Require( EnumParser.IsDefined<SampleColor>( 1 ) && EnumParser.IsDefined<SampleColor>( 2 ), "IsDefined(int) 已定义成员" );
        Require( EnumParser.IsDefined<SampleColor>( 3 ) == false, "IsDefined(int) 未定义成员" );
        Require( EnumParser.IsDefined<SampleColor>( "green" ), "IsDefined(string) 忽略大小写" );
        Require( EnumParser.IsDefined<SampleColor>( " green " ), "IsDefined(string) 清理空白" );
        Require( EnumParser.IsDefined<SampleColor>( string.Empty ) == false, "IsDefined(string) 空串" );
        Require( EnumParser.IsDefined<SampleColor>( "3" ) == false, "IsDefined(string) 未定义值" );
        Require( EnumParser.IsDefined<SampleByteEnum>( byte.MaxValue ), "IsDefined byte 上界" );
        Require( EnumParser.IsDefined<SampleByteEnum>( 254 ) == false, "IsDefined byte 越界成员" );
        Require( EnumParser.IsDefined<SampleSByteEnum>( -2 ), "IsDefined sbyte 负值" );
        Require( EnumParser.IsDefined<SampleSByteEnum>( -1 ) == false, "IsDefined sbyte 未定义负值" );
        Require( EnumParser.IsDefined<SampleUShortEnum>( ushort.MaxValue ), "IsDefined ushort 上界" );
        Require( EnumParser.IsDefined<SampleIntEnum>( int.MinValue ), "IsDefined int 下界" );
        Require( EnumParser.IsDefined<SampleIntEnum>( int.MaxValue ), "IsDefined int 上界" );
        Require( EnumParser.IsDefined<SampleIntEnum>( 1 ) == false, "IsDefined int 未定义值" );
        Require( EnumParser.IsDefined<SampleLongEnum>( "1099511627776" ), "IsDefined(string) long 大值" );
        Require( EnumParser.IsDefined<SamplePermissions>( 3 ), "IsDefined Flags 合法组合" );
        Require( EnumParser.IsDefined<SamplePermissions>( 7 ), "IsDefined Flags 全集" );
        Require( EnumParser.IsDefined<SamplePermissions>( 8 ) == false, "IsDefined Flags 非法组合" );
        Require( EnumParser.IsDefined<SampleBytePermissions>( 3 ), "IsDefined byte Flags 合法组合" );
        Require( EnumParser.IsDefined<SampleBytePermissions>( 8 ) == false, "IsDefined byte Flags 非法组合" );
        Require( EnumParser.IsDefined<SampleStatus?>( 1 ), "IsDefined 可空枚举" );
    }

    #endregion



    #region GetValue

    /// <summary>
    /// 验证 GetValue 强类型、object 与 Type 重载
    /// </summary>
    private static void VerifyGetValue() {
        Require( EnumParser.GetValue( SampleColor.Red ) == 1, "GetValue(枚举实例)" );
        Require( EnumParser.GetValue( SampleSByteEnum.Negative ) == -2, "GetValue(sbyte 枚举实例)" );
        Require( EnumParser.GetValue( SampleIntEnum.Min ) == int.MinValue, "GetValue(int 枚举实例) 下界" );
        Require( EnumParser.GetValue<SampleColor>( (object)"green" ) == 2, "GetValue(object 名称)" );
        Require( EnumParser.GetValue<SampleColor>( (object)2 ) == 2, "GetValue(object 数值)" );
        Require( EnumParser.GetValue<SampleColor>( (object)(byte)2 ) == 2, "GetValue(object byte)" );
        Require( EnumParser.GetValue<SampleColor>( (object)SampleColor.Green ) == 2, "GetValue(object 枚举实例)" );
        Require( EnumParser.GetValue<SampleColor>( (object)SampleStatus.Running ) == null, "GetValue(object 其它枚举) 拒绝" );
        Require( EnumParser.GetValue<SampleColor>( (object)"99" ) == null, "GetValue(object 未定义值)" );
        Require( EnumParser.GetValue<SampleCaseConflictEnum>( (object)"Value" ) == 1, "GetValue(object 大小写冲突精确名)" );
        Require( EnumParser.GetValue<SamplePermissions>( (SamplePermissions)3 ) == 3, "GetValue(Flags 合法组合)" );
        Require( EnumParser.GetValue<SamplePermissions>( (SamplePermissions)8 ) == null, "GetValue(Flags 非法组合)" );
        Require( EnumParser.GetValue<SampleBytePermissions>( (SampleBytePermissions)3 ) == 3, "GetValue(byte Flags 合法组合)" );
        Require( EnumParser.GetValue<SampleColor>( (SampleColor)9 ) == null, "GetValue(未定义实例)" );
        Require( EnumParser.GetValue<SampleULongEnum>( SampleULongEnum.Big ) == null, "GetValue(ulong 大值) 超出 int 范围" );
        Require( EnumParser.GetValue( typeof( SampleColor ), "green" ) == 2, "GetValue(Type,string)" );
        Require( EnumParser.GetValue( typeof( SampleColor ), SampleColor.Green ) == 2, "GetValue(Type,枚举实例)" );
        Require( EnumParser.GetValue( typeof( SampleColor ), 2 ) == 2, "GetValue(Type,int)" );
        Require( EnumParser.GetValue( typeof( SampleColor? ), 2 ) == 2, "GetValue(Type 可空,int)" );
        Require( EnumParser.GetValue( typeof( SampleColor ), SampleStatus.Running ) == null, "GetValue(Type,其它枚举) 拒绝" );
        Require( EnumParser.GetValue( typeof( int ), 2 ) == null, "GetValue(Type 非枚举) 返回 null" );
        Require( EnumParser.GetValue( typeof( SampleColor ), null ) == null, "GetValue(Type,null) 返回 null" );
    }

    #endregion

    #region GetDescription

    /// <summary>
    /// 验证 GetDescription 描述与回退名称
    /// </summary>
    private static void VerifyGetDescription() {
        Require( EnumParser.GetDescription( SampleStatus.Running ) == "运行中", "GetDescription 描述" );
        Require( EnumParser.GetDescription<SampleStatus>( SampleStatus.Failed ) == "失败", "GetDescription 描述2" );
        Require( EnumParser.GetDescription( SampleColor.Red ) == "Red", "GetDescription 无描述回退成员名" );
        Require( EnumParser.GetDescription<SampleByteEnum>( SampleByteEnum.Max ) == "Max", "GetDescription byte 枚举" );
        Require( EnumParser.GetDescription<SampleStatus>( (SampleStatus)99 ) == null, "GetDescription 未定义值" );
        Require( EnumParser.GetDescription<SampleStatus?>( SampleStatus.Running ) == "运行中", "GetDescription 可空枚举" );
        Require( EnumParser.GetDescription( SampleProbeTwenty.New ) == "新建", "GetDescription 20 成员枚举首成员" );
        Require( EnumParser.GetDescription( SampleProbeTwenty.PartiallyRefunded ) == "部分退款", "GetDescription 20 成员枚举中间成员" );
        Require( EnumParser.GetDescription( SampleProbeTwenty.Closed ) == "已关闭", "GetDescription 20 成员枚举末成员" );
    }

    #endregion

    #region TryParse

    /// <summary>
    /// 验证 TryParse 字符、数值与泛型输入重载
    /// </summary>
    private static void VerifyParse() {
        Require( EnumParser.TryParse<SampleStatus>( "running".AsSpan(), out var p143 ) && p143 == SampleStatus.Running, "TryParse(span) 忽略大小写" );
        Require( EnumParser.TryParse<SampleStatus>( "  RUNNING  ".AsSpan(), out var p144 ) && p144 == SampleStatus.Running, "TryParse(span) 清理空白" );
        Require( EnumParser.TryParse<SampleStatus>( "1".AsSpan(), out var p145 ) && p145 == SampleStatus.Running, "TryParse(span) 按值解析" );
        Require( !EnumParser.TryParse<SampleStatus>( "99".AsSpan(), out _ ), "TryParse(span) 未定义值拒绝" );
        Require( EnumParser.TryParse<SampleStatus>( 1, out var p147 ) && p147 == SampleStatus.Running, "TryParse(int)" );
        Require( !EnumParser.TryParse<SampleStatus>( 99, out _ ), "TryParse(int) 未定义值拒绝" );
        Require( EnumParser.TryParse<SampleByteEnum>( byte.MaxValue, out var p149 ) && p149 == SampleByteEnum.Max, "TryParse(int) byte 上界" );
        Require( EnumParser.TryParse<SampleSByteEnum>( -2, out var p150 ) && p150 == SampleSByteEnum.Negative, "TryParse(int) sbyte 负值" );
        Require( EnumParser.TryParse<SampleShortEnum>( -300, out var p151 ) && p151 == SampleShortEnum.Negative, "TryParse(int) short 负值" );
        Require( EnumParser.TryParse<SampleUShortEnum>( ushort.MaxValue, out var p152 ) && p152 == SampleUShortEnum.Max, "TryParse(int) ushort 上界" );
        Require( EnumParser.TryParse<SampleIntEnum>( int.MinValue, out var intMinParsed ) && intMinParsed == SampleIntEnum.Min, "TryParse(int) int 下界" );
        Require( EnumParser.TryParse<SampleIntEnum>( int.MaxValue, out var intMaxParsed ) && intMaxParsed == SampleIntEnum.Max, "TryParse(int) int 上界" );
        Require( EnumParser.TryParse<SampleBytePermissions>( "Read, Write".AsSpan(), out var byteFlagsParsed ) && byteFlagsParsed == ( SampleBytePermissions.Read | SampleBytePermissions.Write ), "TryParse(span) byte Flags 组合" );
        Require( EnumParser.TryParse<long, SampleLongEnum>( 1L << 40, out var p153 ) && p153 == SampleLongEnum.Big, "TryParse<TInput,TEnum> long 大值" );
        Require( EnumParser.TryParse<ulong, SampleULongEnum>( 1UL << 62, out var p154 ) && p154 == SampleULongEnum.Big, "TryParse<TInput,TEnum> ulong 大值" );
        Require( EnumParser.TryParse<int, SampleColor>( 2, out var p155 ) && p155 == SampleColor.Green, "TryParse<TInput,TEnum> int" );
        Require( EnumParser.TryParse<long, SampleColor>( 1, out var p156 ) && p156 == SampleColor.Red, "TryParse<TInput,TEnum> long 窄转换" );
    }

    #endregion

    #region TryParseFromObject

    /// <summary>
    /// 验证 TryParseFromObject 名称、数值、Flags 组合与非法输入
    /// </summary>
    private static void VerifyTryParseFromObject() {
        Require( EnumParser.TryParseFromObject<SampleStatus>( (object)"failed", out var p167 ) && p167 == SampleStatus.Failed, "TryParseFromObject 名称" );
        Require( EnumParser.TryParseFromObject<SampleStatus>( (object)1, out var p168 ) && p168 == SampleStatus.Running, "TryParseFromObject 数值" );
        Require( EnumParser.TryParseFromObject<SampleStatus>( (object)(byte)2, out var p169 ) && p169 == SampleStatus.Succeeded, "TryParseFromObject byte" );
        Require( EnumParser.TryParseFromObject<SamplePermissions>( (object)3, out var p170 ) && p170 == (SamplePermissions)( SamplePermissions.Read | SamplePermissions.Write ), "TryParseFromObject Flags 组合" );
        Require( EnumParser.TryParseFromObject<SampleBytePermissions>( (object)(byte)3, out var byteFlagsParsed ) && byteFlagsParsed == ( SampleBytePermissions.Read | SampleBytePermissions.Write ), "TryParseFromObject byte Flags 组合" );
        Require( EnumParser.TryParseFromObject<SampleIntEnum>( (object)SampleIntEnum.Min, out var intMinParsed ) && intMinParsed == SampleIntEnum.Min, "TryParseFromObject int 枚举实例" );
        Require( EnumParser.TryParseFromObject<SampleLongEnum>( (object)SampleLongEnum.Big, out var p171 ) && p171 == SampleLongEnum.Big, "TryParseFromObject long 枚举实例" );
        Require( EnumParser.TryParseFromObject<SampleULongEnum>( (object)( 1UL << 62 ), out var p172 ) && p172 == SampleULongEnum.Big, "TryParseFromObject ulong 大值" );
        Require( !EnumParser.TryParseFromObject<SampleColor>( (object)42, out _ ), "TryParseFromObject 未定义值" );
        Require( !EnumParser.TryParseFromObject<SampleColor>( null, out _ ), "TryParseFromObject null" );
        Require( !EnumParser.TryParseFromObject<SampleColor>( (object)true, out _ ), "TryParseFromObject 非数值类型" );
    }

    #endregion
}
