namespace SafeConverter.Sample.Verifiers;

/// <summary>
/// EnumHelper 全重载调用验证
/// </summary>
public static class EnumHelperVerifier {

    #region Verify

    /// <summary>
    /// 验证 EnumHelper 全部入口
    /// </summary>
    public static void Verify() {
        VerifyIsDefined();
        VerifyGetIntValue();
        VerifyGetIntValueFromObject();
        VerifyGetValue();
        VerifyGetDescription();
        VerifyParse();
        VerifyParseFromObject();
    }

    #endregion

    #region IsDefined

    /// <summary>
    /// 验证 IsDefined 各底层类型与边界值
    /// </summary>
    private static void VerifyIsDefined() {
        Require( EnumHelper.IsDefined<SampleColor>( 1 ) && EnumHelper.IsDefined<SampleColor>( 2 ), "IsDefined(int) 已定义成员" );
        Require( EnumHelper.IsDefined<SampleColor>( 3 ) == false, "IsDefined(int) 未定义成员" );
        Require( EnumHelper.IsDefined<SampleColor>( "green" ), "IsDefined(string) 忽略大小写" );
        Require( EnumHelper.IsDefined<SampleColor>( " green " ), "IsDefined(string) 清理空白" );
        Require( EnumHelper.IsDefined<SampleColor>( string.Empty ) == false, "IsDefined(string) 空串" );
        Require( EnumHelper.IsDefined<SampleColor>( "3" ) == false, "IsDefined(string) 未定义值" );
        Require( EnumHelper.IsDefined<SampleByteEnum>( byte.MaxValue ), "IsDefined byte 上界" );
        Require( EnumHelper.IsDefined<SampleByteEnum>( 254 ) == false, "IsDefined byte 越界成员" );
        Require( EnumHelper.IsDefined<SampleSByteEnum>( -2 ), "IsDefined sbyte 负值" );
        Require( EnumHelper.IsDefined<SampleSByteEnum>( -1 ) == false, "IsDefined sbyte 未定义负值" );
        Require( EnumHelper.IsDefined<SampleUShortEnum>( ushort.MaxValue ), "IsDefined ushort 上界" );
        Require( EnumHelper.IsDefined<SampleLongEnum>( "1099511627776" ), "IsDefined(string) long 大值" );
        Require( EnumHelper.IsDefined<SamplePermissions>( 3 ), "IsDefined Flags 合法组合" );
        Require( EnumHelper.IsDefined<SamplePermissions>( 7 ), "IsDefined Flags 全集" );
        Require( EnumHelper.IsDefined<SamplePermissions>( 8 ) == false, "IsDefined Flags 非法组合" );
        Require( EnumHelper.IsDefined<SampleStatus?>( 1 ), "IsDefined 可空枚举" );
    }

    #endregion

    #region GetIntValue

    /// <summary>
    /// 验证 GetIntValue 各底层类型与超范围返回 null
    /// </summary>
    private static void VerifyGetIntValue() {
        Require( EnumHelper.GetIntValue( SampleColor.Green ) == 2, "GetIntValue(int 底层)" );
        Require( EnumHelper.GetIntValue<SampleByteEnum>( SampleByteEnum.Max ) == byte.MaxValue, "GetIntValue(byte 底层)" );
        Require( EnumHelper.GetIntValue<SampleSByteEnum>( SampleSByteEnum.Negative ) == -2, "GetIntValue(sbyte 底层)" );
        Require( EnumHelper.GetIntValue<SampleUShortEnum>( SampleUShortEnum.Max ) == ushort.MaxValue, "GetIntValue(ushort 底层)" );
        Require( EnumHelper.GetIntValue<SampleUIntEnum>( SampleUIntEnum.Max ) == null, "GetIntValue uint 超出 int 范围返回 null" );
        Require( EnumHelper.GetIntValue( SampleLongEnum.Big ) == null, "GetIntValue long 大值返回 null" );
        Require( EnumHelper.GetIntValue<SampleStatus?>( SampleStatus.Running ) == 1, "GetIntValue 可空枚举" );
    }

    #endregion

    #region GetIntValueFromObject

    /// <summary>
    /// 验证装箱数值与装箱枚举的取值
    /// </summary>
    private static void VerifyGetIntValueFromObject() {
        Require( EnumHelper.GetIntValueFromObject( (object)42 ) == 42, "GetIntValueFromObject(int)" );
        Require( EnumHelper.GetIntValueFromObject( (object)(byte)7 ) == 7, "GetIntValueFromObject(byte)" );
        Require( EnumHelper.GetIntValueFromObject( (object)(sbyte)( -7 ) ) == -7, "GetIntValueFromObject(sbyte)" );
        Require( EnumHelper.GetIntValueFromObject( (object)(short)( -300 ) ) == -300, "GetIntValueFromObject(short)" );
        Require( EnumHelper.GetIntValueFromObject( (object)(ushort)300 ) == 300, "GetIntValueFromObject(ushort)" );
        Require( EnumHelper.GetIntValueFromObject( (object)uint.MaxValue ) == null, "GetIntValueFromObject(uint) 超范围" );
        Require( EnumHelper.GetIntValueFromObject( (object)42L ) == 42, "GetIntValueFromObject(long)" );
        Require( EnumHelper.GetIntValueFromObject( (object)ulong.MaxValue ) == null, "GetIntValueFromObject(ulong) 超范围" );
        Require( EnumHelper.GetIntValueFromObject( (object)SampleColor.Green ) == 2, "GetIntValueFromObject(枚举)" );
        Require( EnumHelper.GetIntValueFromObject( (object)SampleByteEnum.Max ) == byte.MaxValue, "GetIntValueFromObject(byte 枚举)" );
        Require( EnumHelper.GetIntValueFromObject( (object)SampleSByteEnum.Negative ) == -2, "GetIntValueFromObject(sbyte 枚举)" );
        Require( EnumHelper.GetIntValueFromObject( (object)SampleLongEnum.Big ) == null, "GetIntValueFromObject(long 枚举) 超范围" );
        Require( EnumHelper.GetIntValueFromObject( (object)"42" ) == null, "GetIntValueFromObject(字符串) 返回 null" );
    }

    #endregion

    #region GetValue

    /// <summary>
    /// 验证 GetValue 强类型、object 与 Type 重载
    /// </summary>
    private static void VerifyGetValue() {
        Require( EnumHelper.GetValue( SampleColor.Red ) == 1, "GetValue(枚举实例)" );
        Require( EnumHelper.GetValue( SampleSByteEnum.Negative ) == -2, "GetValue(sbyte 枚举实例)" );
        Require( EnumHelper.GetValue<SampleColor>( (object)"green" ) == 2, "GetValue(object 名称)" );
        Require( EnumHelper.GetValue<SampleColor>( (object)2 ) == 2, "GetValue(object 数值)" );
        Require( EnumHelper.GetValue<SampleColor>( (object)(byte)2 ) == 2, "GetValue(object byte)" );
        Require( EnumHelper.GetValue<SampleColor>( (object)SampleColor.Green ) == 2, "GetValue(object 枚举实例)" );
        Require( EnumHelper.GetValue<SampleColor>( (object)SampleStatus.Running ) == null, "GetValue(object 其它枚举) 拒绝" );
        Require( EnumHelper.GetValue<SampleColor>( (object)"99" ) == null, "GetValue(object 未定义值)" );
        Require( EnumHelper.GetValue<SampleCaseConflictEnum>( (object)"Value" ) == 1, "GetValue(object 大小写冲突精确名)" );
        Require( EnumHelper.GetValue<SamplePermissions>( (SamplePermissions)3 ) == 3, "GetValue(Flags 合法组合)" );
        Require( EnumHelper.GetValue<SamplePermissions>( (SamplePermissions)8 ) == null, "GetValue(Flags 非法组合)" );
        Require( EnumHelper.GetValue<SampleColor>( (SampleColor)9 ) == null, "GetValue(未定义实例)" );
        Require( EnumHelper.GetValue<SampleULongEnum>( SampleULongEnum.Big ) == null, "GetValue(ulong 大值) 超出 int 范围" );
        Require( EnumHelper.GetValue( typeof( SampleColor ), "green" ) == 2, "GetValue(Type,string)" );
        Require( EnumHelper.GetValue( typeof( SampleColor ), SampleColor.Green ) == 2, "GetValue(Type,枚举实例)" );
        Require( EnumHelper.GetValue( typeof( SampleColor ), 2 ) == 2, "GetValue(Type,int)" );
        Require( EnumHelper.GetValue( typeof( SampleColor? ), 2 ) == 2, "GetValue(Type 可空,int)" );
        Require( EnumHelper.GetValue( typeof( SampleColor ), SampleStatus.Running ) == null, "GetValue(Type,其它枚举) 拒绝" );
        Require( EnumHelper.GetValue( typeof( int ), 2 ) == null, "GetValue(Type 非枚举) 返回 null" );
        Require( EnumHelper.GetValue( typeof( SampleColor ), null ) == null, "GetValue(Type,null) 返回 null" );
    }

    #endregion

    #region GetDescription

    /// <summary>
    /// 验证 GetDescription 描述与回退名称
    /// </summary>
    private static void VerifyGetDescription() {
        Require( EnumHelper.GetDescription( SampleStatus.Running ) == "运行中", "GetDescription 描述" );
        Require( EnumHelper.GetDescription<SampleStatus>( SampleStatus.Failed ) == "失败", "GetDescription 描述2" );
        Require( EnumHelper.GetDescription( SampleColor.Red ) == "Red", "GetDescription 无描述回退成员名" );
        Require( EnumHelper.GetDescription<SampleByteEnum>( SampleByteEnum.Max ) == "Max", "GetDescription byte 枚举" );
        Require( EnumHelper.GetDescription<SampleStatus>( (SampleStatus)99 ) == null, "GetDescription 未定义值" );
        Require( EnumHelper.GetDescription<SampleStatus?>( SampleStatus.Running ) == "运行中", "GetDescription 可空枚举" );
    }

    #endregion

    #region Parse

    /// <summary>
    /// 验证 Parse 字符、数值与泛型输入重载
    /// </summary>
    private static void VerifyParse() {
        Require( EnumHelper.Parse<SampleStatus>( "running".AsSpan() ) == SampleStatus.Running, "Parse(span) 忽略大小写" );
        Require( EnumHelper.Parse<SampleStatus>( "  RUNNING  ".AsSpan() ) == SampleStatus.Running, "Parse(span) 清理空白" );
        Require( EnumHelper.Parse<SampleStatus>( "1".AsSpan() ) == SampleStatus.Running, "Parse(span) 按值解析" );
        Require( EnumHelper.Parse<SampleStatus>( "99".AsSpan() ) == default( SampleStatus ), "Parse(span) 未定义值返回 default" );
        Require( EnumHelper.Parse<SampleStatus>( 1 ) == SampleStatus.Running, "Parse(int)" );
        Require( EnumHelper.Parse<SampleStatus>( 99 ) == default( SampleStatus ), "Parse(int) 未定义值返回 default" );
        Require( EnumHelper.Parse<SampleByteEnum>( byte.MaxValue ) == SampleByteEnum.Max, "Parse(int) byte 上界" );
        Require( EnumHelper.Parse<SampleSByteEnum>( -2 ) == SampleSByteEnum.Negative, "Parse(int) sbyte 负值" );
        Require( EnumHelper.Parse<SampleShortEnum>( -300 ) == SampleShortEnum.Negative, "Parse(int) short 负值" );
        Require( EnumHelper.Parse<SampleUShortEnum>( ushort.MaxValue ) == SampleUShortEnum.Max, "Parse(int) ushort 上界" );
        Require( EnumHelper.Parse<long, SampleLongEnum>( 1L << 40 ) == SampleLongEnum.Big, "Parse<TInput,TEnum> long 大值" );
        Require( EnumHelper.Parse<ulong, SampleULongEnum>( 1UL << 62 ) == SampleULongEnum.Big, "Parse<TInput,TEnum> ulong 大值" );
        Require( EnumHelper.Parse<int, SampleColor>( 2 ) == SampleColor.Green, "Parse<TInput,TEnum> int" );
        Require( EnumHelper.Parse<long, SampleColor>( 1 ) == SampleColor.Red, "Parse<TInput,TEnum> long 窄转换" );
    }

    #endregion

    #region ParseFromObject

    /// <summary>
    /// 验证 ParseFromObject 名称、数值、Flags 组合与非法输入
    /// </summary>
    private static void VerifyParseFromObject() {
        Require( EnumHelper.ParseFromObject<SampleStatus>( (object)"failed" ) == SampleStatus.Failed, "ParseFromObject 名称" );
        Require( EnumHelper.ParseFromObject<SampleStatus>( (object)1 ) == SampleStatus.Running, "ParseFromObject 数值" );
        Require( EnumHelper.ParseFromObject<SampleStatus>( (object)(byte)2 ) == SampleStatus.Succeeded, "ParseFromObject byte" );
        Require( EnumHelper.ParseFromObject<SamplePermissions>( (object)3 ) == (SamplePermissions)( SamplePermissions.Read | SamplePermissions.Write ), "ParseFromObject Flags 组合" );
        Require( EnumHelper.ParseFromObject<SampleLongEnum>( (object)SampleLongEnum.Big ) == SampleLongEnum.Big, "ParseFromObject long 枚举实例" );
        Require( EnumHelper.ParseFromObject<SampleULongEnum>( (object)( 1UL << 62 ) ) == SampleULongEnum.Big, "ParseFromObject ulong 大值" );
        Require( EnumHelper.ParseFromObject<SampleColor>( (object)42 ) == default( SampleColor ), "ParseFromObject 未定义值" );
        Require( EnumHelper.ParseFromObject<SampleColor>( null ) == default( SampleColor ), "ParseFromObject null" );
        Require( EnumHelper.ParseFromObject<SampleColor>( (object)true ) == default( SampleColor ), "ParseFromObject 非数值类型" );
    }

    #endregion
}
