using SafeConverter.Enums;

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
        VerifyIsDefinedUtf8();
        VerifyTryGetValue();
        VerifyTryGetNumericValueByType();
        VerifyTryGetDescription();
        VerifyGetItems();
        VerifyParse();
        VerifyTryParseIsClean();
        VerifyTryParseFromObject();
        VerifyEnumParseAttribute();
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

    #region IsDefined UTF-8

    /// <summary>
    /// 验证 IsDefined UTF-8 字节重载
    /// </summary>
    private static void VerifyIsDefinedUtf8() {
        Require( EnumParser.IsDefined<SampleStatus>( Encoding.UTF8.GetBytes( "Running" ) ), "IsDefined(bytes) 名称命中" );
        Require( EnumParser.IsDefined<SampleStatus>( Encoding.UTF8.GetBytes( "RUNNING" ) ), "IsDefined(bytes) 忽略大小写" );
        Require( EnumParser.IsDefined<SampleStatus>( Encoding.UTF8.GetBytes( " 2 " ) ), "IsDefined(bytes) 清理空白与数值" );
        Require( EnumParser.IsDefined<SampleStatus>( Encoding.UTF8.GetBytes( "\"failed\"" ) ), "IsDefined(bytes) 去除引号" );
        Require( EnumParser.IsDefined<SampleLanguageEnum>( Encoding.UTF8.GetBytes( "中文" ) ), "IsDefined(bytes) 非 ASCII 回退" );
        Require( EnumParser.IsDefined<SampleStatus>( Encoding.UTF8.GetBytes( "Nope" ) ) == false, "IsDefined(bytes) 未知名称" );
        Require( EnumParser.IsDefined<SampleStatus>( Encoding.UTF8.GetBytes( "99" ) ) == false, "IsDefined(bytes) 未定义值" );
        Require( EnumParser.IsDefined<SampleStatus>( Encoding.UTF8.GetBytes( "   " ) ) == false, "IsDefined(bytes) 空白输入" );
        Require( EnumParser.IsDefined<SampleStatus>( Array.Empty<byte>() ) == false, "IsDefined(bytes) 空缓冲区" );
    }

    #endregion

    #region TryGetValue

    /// <summary>
    /// 验证 TryGetValue 强类型、object 与 Type 重载
    /// </summary>
    private static void VerifyTryGetValue() {
        int value;
        Int128 numeric;
        Require( EnumParser.TryGetNumericValue( SampleColor.Red, out numeric ) && numeric == 1, "TryGetNumericValue(枚举实例)" );
        Require( EnumParser.TryGetNumericValue<SampleColor>( "green", out numeric ) && numeric == 2, "TryGetNumericValue(string)" );
        Require( EnumParser.TryGetNumericValue( SampleULongEnum.Big, out numeric ) && numeric == (Int128)( 1UL << 62 ), "TryGetNumericValue(ulong 大值) 不丢失" );
        Require( EnumParser.TryGetNumericValue<SampleColor>( (object)(SampleColor)9, out numeric ) && numeric == 9, "TryGetNumericValue(装箱枚举实例) 直接取值" );
        Require( EnumParser.TryGetValue( SampleColor.Red, out value ) && value == 1, "TryGetValue(枚举实例)" );
        Require( EnumParser.TryGetValue( SampleSByteEnum.Negative, out value ) && value == -2, "TryGetValue(sbyte 枚举实例)" );
        Require( EnumParser.TryGetValue( SampleIntEnum.Min, out value ) && value == int.MinValue, "TryGetValue(int 枚举实例) 下界" );
        Require( EnumParser.TryGetValue<SampleColor>( " green ", out value ) && value == 2, "TryGetValue(string) 清理空白" );
        Require( EnumParser.TryGetValue<SampleColor>( "2", out value ) && value == 2, "TryGetValue(string 数值)" );
        Require( EnumParser.TryGetValue<SampleColor>( (object)"green", out value ) && value == 2, "TryGetValue(object 名称)" );
        Require( EnumParser.TryGetValue<SampleColor>( (object)2, out value ) && value == 2, "TryGetValue(object 数值)" );
        Require( EnumParser.TryGetValue<SampleColor>( (object)(byte)2, out value ) && value == 2, "TryGetValue(object byte)" );
        Require( EnumParser.TryGetValue<SampleColor>( (object)SampleColor.Green, out value ) && value == 2, "TryGetValue(object 枚举实例)" );
        Require( EnumParser.TryGetValue<SampleColor>( (object)SampleStatus.Running, out _ ) == false, "TryGetValue(object 其它枚举) 拒绝" );
        Require( EnumParser.TryGetValue<SampleColor>( (object)"99", out _ ) == false, "TryGetValue(object 未定义值)" );
        Require( EnumParser.TryGetValue<SampleCaseConflictEnum>( (object)"Value", out value ) && value == 1, "TryGetValue(object 大小写冲突精确名)" );
        Require( EnumParser.TryGetValue<SamplePermissions>( (SamplePermissions)3, out value ) && value == 3, "TryGetValue(Flags 合法组合)" );
        Require( EnumParser.TryGetValue<SamplePermissions>( (SamplePermissions)8, out value ) && value == 8, "TryGetValue(枚举实例未定义组合) 直接取值" );
        Require( EnumParser.TryGetValue<SampleBytePermissions>( (SampleBytePermissions)3, out value ) && value == 3, "TryGetValue(byte Flags 合法组合)" );
        Require( EnumParser.TryGetValue<SampleColor>( (SampleColor)9, out value ) && value == 9, "TryGetValue(枚举实例未定义值) 直接取值" );
        Require( EnumParser.TryGetValue<SampleULongEnum>( SampleULongEnum.Big, out _ ) == false, "TryGetValue(ulong 大值) 超出 int 范围" );
        Require( EnumParser.TryGetValue( typeof( SampleColor ), "green", out value ) && value == 2, "TryGetValue(Type,string)" );
        Require( EnumParser.TryGetValue( typeof( SampleColor ), SampleColor.Green, out value ) && value == 2, "TryGetValue(Type,枚举实例)" );
        Require( EnumParser.TryGetValue( typeof( SampleColor ), 2, out value ) && value == 2, "TryGetValue(Type,int)" );
        Require( EnumParser.TryGetValue( typeof( SampleColor? ), 2, out value ) && value == 2, "TryGetValue(Type 可空,int)" );
        Require( EnumParser.TryGetValue( typeof( SampleColor ), SampleStatus.Running, out _ ) == false, "TryGetValue(Type,其它枚举) 拒绝" );
        Require( EnumParser.TryGetValue( typeof( int ), 2, out _ ) == false, "TryGetValue(Type 非枚举) 返回 false" );
        Require( EnumParser.TryGetValue( typeof( SampleColor ), null, out _ ) == false, "TryGetValue(Type,null) 返回 false" );
    }

    #endregion

    #region TryGetNumericValue Type

    /// <summary>
    /// 验证 TryGetNumericValue 的 Type + object 重载
    /// </summary>
    private static void VerifyTryGetNumericValueByType() {
        Int128 numeric;
        Require( EnumParser.TryGetNumericValue( typeof( SampleColor ), "green", out numeric ) && numeric == 2, "TryGetNumericValue(Type,string) 忽略大小写" );
        Require( EnumParser.TryGetNumericValue( typeof( SampleColor ), " Green ", out numeric ) && numeric == 2, "TryGetNumericValue(Type,string) 清理空白" );
        Require( EnumParser.TryGetNumericValue( typeof( SampleColor ), "2", out numeric ) && numeric == 2, "TryGetNumericValue(Type,string) 数值文本" );
        Require( EnumParser.TryGetNumericValue( typeof( SampleLongEnum ), "1099511627776", out numeric ) && numeric == 1L << 40, "TryGetNumericValue(Type,string) long 大值" );
        Require( EnumParser.TryGetNumericValue( typeof( SampleColor ), SampleColor.Green, out numeric ) && numeric == 2, "TryGetNumericValue(Type,枚举实例)" );
        Require( EnumParser.TryGetNumericValue( typeof( SampleColor ), (object)(SampleColor)9, out numeric ) && numeric == 9, "TryGetNumericValue(Type,装箱未定义实例) 直接取值" );
        Require( EnumParser.TryGetNumericValue( typeof( SampleColor ), 2, out numeric ) && numeric == 2, "TryGetNumericValue(Type,int)" );
        Require( EnumParser.TryGetNumericValue( typeof( SampleColor ), 9, out numeric ) == false, "TryGetNumericValue(Type,int 未定义值) 校验拒绝" );
        Require( EnumParser.TryGetNumericValue( typeof( SampleStatus ), SampleColor.Green, out _ ) == false, "TryGetNumericValue(Type,其它枚举) 拒绝" );
        Require( EnumParser.TryGetNumericValue( typeof( SampleColor ), null, out _ ) == false, "TryGetNumericValue(Type,null) 返回 false" );
        Require( EnumParser.TryGetNumericValue( typeof( int ), 2, out _ ) == false, "TryGetNumericValue(Type 非枚举) 返回 false" );
        Require( EnumParser.TryGetNumericValue( null, 2, out _ ) == false, "TryGetNumericValue(null) 返回 false" );
        Require( EnumParser.TryGetNumericValue( typeof( SampleIgnoredColor ), SampleIgnoredColor.White, out _ ) == false, "TryGetNumericValue(Type 忽略枚举) 返回 false" );
        Require( EnumParser.TryGetNumericValue( typeof( SampleBytePermissions ), (object)(byte)3, out numeric ) && numeric == 3, "TryGetNumericValue(Type,byte Flags 组合)" );
    }

    #endregion

    #region TryGetDescription

    /// <summary>
    /// 验证 TryGetDescription 描述与回退名称
    /// </summary>
    private static void VerifyTryGetDescription() {
        Require( EnumParser.TryGetDescription( SampleStatus.Running, out var description ) && description == "运行中", "TryGetDescription 描述" );
        Require( EnumParser.TryGetDescription<SampleStatus>( SampleStatus.Failed, out description ) && description == "失败", "TryGetDescription 描述2" );
        Require( EnumParser.TryGetDescription( SampleColor.Red, out description ) && description == "Red", "TryGetDescription 无描述回退成员名" );
        Require( EnumParser.TryGetDescription<SampleByteEnum>( SampleByteEnum.Max, out description ) && description == "Max", "TryGetDescription byte 枚举" );
        Require( EnumParser.TryGetDescription<SampleStatus>( (SampleStatus)99, out _ ) == false, "TryGetDescription 未定义值" );
        Require( EnumParser.TryGetDescription<SampleStatus?>( SampleStatus.Running, out description ) && description == "运行中", "TryGetDescription 可空枚举" );
        Require( EnumParser.TryGetDescription( SampleProbeTwenty.New, out description ) && description == "新建", "TryGetDescription 20 成员枚举首成员" );
        Require( EnumParser.TryGetDescription( SampleProbeTwenty.PartiallyRefunded, out description ) && description == "部分退款", "TryGetDescription 20 成员枚举中间成员" );
        Require( EnumParser.TryGetDescription( SampleProbeTwenty.Closed, out description ) && description == "已关闭", "TryGetDescription 20 成员枚举末成员" );
        Require( EnumParser.TryGetDescription<SampleStatus>( "running", out description ) && description == "运行中", "TryGetDescription(string) 名称" );
        Require( EnumParser.TryGetDescription<SampleStatus>( " 1 ", out description ) && description == "运行中", "TryGetDescription(string) 清理空白与数值" );
        Require( EnumParser.TryGetDescription<SampleStatus>( "99", out _ ) == false, "TryGetDescription(string) 未定义值" );
        Require( EnumParser.TryGetDescription<SampleStatus>( 1, out description ) && description == "运行中", "TryGetDescription(int)" );
        Require( EnumParser.TryGetDescription<SampleStatus>( 99, out _ ) == false, "TryGetDescription(int) 未定义值" );
        Require( EnumParser.TryGetDescription<SampleStatus>( (object)SampleStatus.Failed, out description ) && description == "失败", "TryGetDescription(object) 枚举实例" );
        Require( EnumParser.TryGetDescription<SampleStatus>( (object)"failed", out description ) && description == "失败", "TryGetDescription(object) 名称" );
        Require( EnumParser.TryGetDescription<SampleStatus>( (object)2, out description ) && description == "成功", "TryGetDescription(object) 数值" );
        Require( EnumParser.TryGetDescription<SampleStatus>( (object)99, out _ ) == false, "TryGetDescription(object) 未定义值" );
        Require( EnumParser.TryGetDescription( typeof( SampleStatus ), "running", out description ) && description == "运行中", "TryGetDescription(Type,string)" );
        Require( EnumParser.TryGetDescription( typeof( SampleStatus? ), 1, out description ) && description == "运行中", "TryGetDescription(Type 可空,int)" );
        Require( EnumParser.TryGetDescription( typeof( int ), 2, out _ ) == false, "TryGetDescription(Type 非枚举) 返回 false" );
    }

    #endregion

    #region GetItems

    /// <summary>
    /// 验证 GetItems 名称、值、描述与宽底层类型
    /// </summary>
    private static void VerifyGetItems() {
        var items = EnumParser.GetItems<SampleStatus>();
        Require( items.Count == 4, "GetItems 数量" );
        Require( items[1].Name == "Running" && items[1].Value == 1 && items[1].Description == "运行中", "GetItems 名称/值/描述" );
        Require( EnumParser.GetItems<SampleColor>()[0].Description == "Red", "GetItems 无描述回退成员名" );
        Require( EnumParser.GetItems<SampleULongEnum>()[1].Value == (Int128)( 1UL << 62 ), "GetItems ulong 大值不丢失" );
        var item = new EnumItem( "Custom", 42, "自定义" );
        Require( item.Name == "Custom" && item.Value == 42 && item.Description == "自定义", "EnumItem 构造与属性" );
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
        Require( EnumParser.TryParse<int, SampleColor>( 99, out _ ) == false, "TryParse<TInput,TEnum> 未定义值拒绝" );
        Require( EnumParser.TryParse<string, SampleColor>( "green", out var stringParsed ) && stringParsed == SampleColor.Green, "TryParse<TInput,TEnum> string 名称" );
        Require( EnumParser.TryParse<string, SampleColor>( null, out _ ) == false, "TryParse<TInput,TEnum> string null" );
        Require( EnumParser.TryParse<int?, SampleColor>( 2, out var nullableIntParsed ) && nullableIntParsed == SampleColor.Green, "TryParse<TInput,TEnum> int?" );
        Require( EnumParser.TryParse<int?, SampleColor>( null, out _ ) == false, "TryParse<TInput,TEnum> int? null" );
        Require( EnumParser.TryParse<byte?, SampleByteEnum>( byte.MaxValue, out var nullableByteParsed ) && nullableByteParsed == SampleByteEnum.Max, "TryParse<TInput,TEnum> byte?" );
        Require( EnumParser.TryParse<sbyte, SampleSByteEnum>( (sbyte)-2, out var sbyteParsed ) && sbyteParsed == SampleSByteEnum.Negative, "TryParse<TInput,TEnum> sbyte" );
        Require( EnumParser.TryParse<short?, SampleShortEnum>( (short)-300, out var nullableShortParsed ) && nullableShortParsed == SampleShortEnum.Negative, "TryParse<TInput,TEnum> short?" );
        Require( EnumParser.TryParse<ushort, SampleUShortEnum>( ushort.MaxValue, out var ushortParsed ) && ushortParsed == SampleUShortEnum.Max, "TryParse<TInput,TEnum> ushort" );
        Require( EnumParser.TryParse<uint, SampleUIntEnum>( uint.MaxValue, out var uintParsed ) && uintParsed == SampleUIntEnum.Max, "TryParse<TInput,TEnum> uint 上界" );
        Require( EnumParser.TryParse<uint, SampleColor>( (uint)2, out var uintNarrowParsed ) && uintNarrowParsed == SampleColor.Green, "TryParse<TInput,TEnum> uint 窄转换" );
        Require( EnumParser.TryParse<ulong?, SampleULongEnum>( 1UL << 62, out var nullableUlongParsed ) && nullableUlongParsed == SampleULongEnum.Big, "TryParse<TInput,TEnum> ulong?" );
        Require( EnumParser.TryParse<long?, SampleLongEnum>( 1L << 40, out var nullableLongParsed ) && nullableLongParsed == SampleLongEnum.Big, "TryParse<TInput,TEnum> long?" );
        Require( EnumParser.TryParse<SampleColor, SampleColor>( SampleColor.Green, out var sameTypeParsed ) && sameTypeParsed == SampleColor.Green, "TryParse<TInput,TEnum> 同类型已定义实例透传" );
        Require( EnumParser.TryParse<SampleColor, SampleColor>( (SampleColor)9, out _ ) == false, "TryParse<TInput,TEnum> 同类型未定义值拒绝" );
        Require( EnumParser.TryParse<SampleStatus, SampleColor>( SampleStatus.Succeeded, out var crossEnumParsed ) && crossEnumParsed == SampleColor.Green, "TryParse<TInput,TEnum> 其它枚举实例按值校验" );
        Require( EnumParser.TryParse<bool, SampleColor>( true, out _ ) == false, "TryParse<TInput,TEnum> 不支持的输入类型" );
        Require( EnumParser.TryParse<object, SampleStatus>( (object)"running", out var objectNameParsed ) && objectNameParsed == SampleStatus.Running, "TryParse<TInput,TEnum> object 名称" );
        Require( EnumParser.TryParse<object, SampleStatus>( null, out _ ) == false, "TryParse<TInput,TEnum> object null" );
    }

    #endregion

    #region TryParse isClean

    /// <summary>
    /// 验证跳过清洗时空白不会被自动去除
    /// </summary>
    private static void VerifyTryParseIsClean() {
        Require( EnumParser.TryParse<SampleStatus>( "running"u8, false, out var utf8 ) && utf8 == SampleStatus.Running, "TryParse(bytes,isClean:false) 干净输入" );
        Require( EnumParser.TryParse<SampleStatus>( " running "u8, false, out _ ) == false, "TryParse(bytes,isClean:false) 保留空白" );
        Require( EnumParser.TryParse<SampleStatus>( "running".AsSpan(), false, out var chars ) && chars == SampleStatus.Running, "TryParse(char,isClean:false) 干净输入" );
        Require( EnumParser.TryParse<SampleStatus>( " running ".AsSpan(), false, out _ ) == false, "TryParse(char,isClean:false) 保留空白" );
    }

    #endregion

    #region TryParseFromObject

    /// <summary>
    /// 验证 TryParseFromObject 名称、数值、Flags 组合与非法输入
    /// </summary>
    private static void VerifyTryParseFromObject() {
        Require( EnumParser.TryParseFromObject<SampleStatus>( (object)"failed", out var p167 ) && p167 == SampleStatus.Failed, "TryParseFromObject 名称" );
        Require( EnumParser.TryParseFromObject<SampleStatus>( (object)"  RUNNING  ", out var spacedParsed ) && spacedParsed == SampleStatus.Running, "TryParseFromObject 清理空白" );
        Require( EnumParser.TryParseFromObject<SampleStatus>( (object)1, out var p168 ) && p168 == SampleStatus.Running, "TryParseFromObject 数值" );
        Require( EnumParser.TryParseFromObject<SampleStatus>( (object)(byte)2, out var p169 ) && p169 == SampleStatus.Succeeded, "TryParseFromObject byte" );
        Require( EnumParser.TryParseFromObject<SamplePermissions>( (object)3, out var p170 ) && p170 == (SamplePermissions)( SamplePermissions.Read | SamplePermissions.Write ), "TryParseFromObject Flags 组合" );
        Require( EnumParser.TryParseFromObject<SampleBytePermissions>( (object)(byte)3, out var byteFlagsParsed ) && byteFlagsParsed == ( SampleBytePermissions.Read | SampleBytePermissions.Write ), "TryParseFromObject byte Flags 组合" );
        Require( EnumParser.TryParseFromObject<SampleIntEnum>( (object)SampleIntEnum.Min, out var intMinParsed ) && intMinParsed == SampleIntEnum.Min, "TryParseFromObject int 枚举实例" );
        Require( EnumParser.TryParseFromObject<SampleColor>( (object)SampleColor.Green, out var colorInstanceParsed ) && colorInstanceParsed == SampleColor.Green, "TryParseFromObject 枚举实例" );
        Require( EnumParser.TryParseFromObject<SampleSByteEnum>( (object)SampleSByteEnum.Negative, out var sbyteInstanceParsed ) && sbyteInstanceParsed == SampleSByteEnum.Negative, "TryParseFromObject sbyte 枚举实例" );
        Require( EnumParser.TryParseFromObject<SampleLongEnum>( (object)SampleLongEnum.Big, out var p171 ) && p171 == SampleLongEnum.Big, "TryParseFromObject long 枚举实例" );
        Require( EnumParser.TryParseFromObject<SampleULongEnum>( (object)( 1UL << 62 ), out var p172 ) && p172 == SampleULongEnum.Big, "TryParseFromObject ulong 大值" );
        Require( !EnumParser.TryParseFromObject<SampleColor>( (object)42, out _ ), "TryParseFromObject 未定义值" );
        Require( !EnumParser.TryParseFromObject<SampleColor>( null, out _ ), "TryParseFromObject null" );
        Require( !EnumParser.TryParseFromObject<SampleColor>( (object)true, out _ ), "TryParseFromObject 非数值类型" );
    }

    #endregion

    #region EnumParseAttribute

    /// <summary>
    /// 验证自定义 [EnumParse] 泛型入口收集调用点传入的外部枚举
    /// </summary>
    private static void VerifyEnumParseAttribute() {
        Require( SampleParseEntry.TryParse( "Monday", out DayOfWeek day ) && day == DayOfWeek.Monday, "[EnumParse] 自定义泛型入口解析外部枚举" );
        Require( SampleParseEntry.TryParse( "99", out DayOfWeek _ ) == false, "[EnumParse] 自定义泛型入口拒绝未定义值" );
    }

    #endregion
}
