namespace SafeConverter.Sample.Verifiers;

/// <summary>
/// SafeConvert 枚举转换路径全验证:对象到枚举、泛型到枚举与枚举到数值
/// </summary>
public static class SafeConvertEnumVerifier {

    #region Verify

    /// <summary>
    /// 验证 SafeConvert 全部枚举相关入口
    /// </summary>
    public static void Verify() {
        VerifyTryToEnumFromObject();
        VerifyTryToGenericToEnum();
        VerifyEnumToBool();
        VerifyEnumToByte();
        VerifyEnumToSByte();
        VerifyEnumToInt16();
        VerifyEnumToUInt16();
        VerifyEnumToInt32();
        VerifyEnumToUInt32();
        VerifyEnumToInt64();
        VerifyEnumToUInt64();
    }

    #endregion

    #region 对象到枚举

    /// <summary>
    /// 验证 TryTo 泛型入口的枚举结果路径
    /// </summary>
    private static void VerifyTryToEnumFromObject() {
        Require( SafeConvert.TryTo<SampleColor>( (object)"green", out var named ) && named == SampleColor.Green, "TryTo<枚举>(object) 名称" );
        Require( SafeConvert.TryTo<SampleStatus>( (object)"  RUNNING  ", out var spaced ) && spaced == SampleStatus.Running, "TryTo<枚举>(object) 清理空白" );
        Require( SafeConvert.TryTo<SampleColor>( (object)2, out var numeric ) && numeric == SampleColor.Green, "TryTo<枚举>(object) 数值" );
        Require( SafeConvert.TryTo<SampleColor>( (object)SampleColor.Red, out var instance ) && instance == SampleColor.Red, "TryTo<枚举>(object) 枚举实例" );
        Require( SafeConvert.TryTo<SampleColor>( (object)9, out _ ) == false, "TryTo<枚举>(object) 未定义值" );
        Require( SafeConvert.TryTo<SampleColor>( (object)null, out _ ) == false, "TryTo<枚举>(object) null" );
        Require( SafeConvert.TryTo<SampleColor>( (object)true, out _ ) == false, "TryTo<枚举>(object) 非数值类型" );
        Require( SafeConvert.TryTo<SampleStatus>( (object)"99", out _ ) == false, "TryTo<枚举>(object) 未定义数值文本" );
    }

    #endregion

    #region 泛型到枚举

    /// <summary>
    /// 验证 TryTo 双泛型入口的枚举结果路径
    /// </summary>
    private static void VerifyTryToGenericToEnum() {
        Require( SafeConvert.TryTo<long, SampleColor>( 1L, out var longParsed ) && longParsed == SampleColor.Red, "TryTo<TInput,枚举> long" );
        Require( SafeConvert.TryTo<long, SampleColor>( 99L, out _ ) == false, "TryTo<TInput,枚举> 未定义值" );
        Require( SafeConvert.TryTo<string, SampleStatus>( "failed", out var stringParsed ) && stringParsed == SampleStatus.Failed, "TryTo<TInput,枚举> string" );
        Require( SafeConvert.TryTo<string, SampleStatus>( null, out _ ) == false, "TryTo<TInput,枚举> string null" );
        Require( SafeConvert.TryTo<int?, SampleColor>( 2, out var nullableIntParsed ) && nullableIntParsed == SampleColor.Green, "TryTo<TInput,枚举> int?" );
        Require( SafeConvert.TryTo<int?, SampleColor>( null, out _ ) == false, "TryTo<TInput,枚举> int? null" );
        Require( SafeConvert.TryTo<SampleStatus, SampleColor>( SampleStatus.Succeeded, out var crossEnumParsed ) && crossEnumParsed == SampleColor.Green, "TryTo<TInput,枚举> 其它枚举实例按值校验" );
        Require( SafeConvert.TryTo<SampleColor, string>( SampleColor.Green, out var text ) && text == "Green", "TryTo<枚举,string> 枚举转名称" );
    }

    #endregion

    #region 枚举到布尔

    /// <summary>
    /// 验证枚举到布尔转换,零值为 false
    /// </summary>
    private static void VerifyEnumToBool() {
        Require( SafeConvert.TryToBool<SampleStatus>( SampleStatus.Succeeded, out var truthy ) && truthy, "TryToBool<T枚举> 非零值" );
        Require( SafeConvert.TryToBool<SampleStatus>( SampleStatus.Pending, out var falsy ) && falsy == false, "TryToBool<T枚举> 零值" );
        Require( SafeConvert.TryToBool( (object)SampleColor.Green, out var boxedTruthy ) && boxedTruthy, "TryToBool(object 枚举) 非零值" );
        Require( SafeConvert.TryToBool( (object)SampleStatus.Pending, out var boxedFalsy ) && boxedFalsy == false, "TryToBool(object 枚举) 零值" );
    }

    #endregion

    #region 枚举到字节

    /// <summary>
    /// 验证枚举到字节转换与窄类型范围拒绝
    /// </summary>
    private static void VerifyEnumToByte() {
        Require( SafeConvert.TryToByte<SampleColor>( SampleColor.Green, out var colorParsed ) && colorParsed == 2, "TryToByte<T枚举>" );
        Require( SafeConvert.TryToByte<SampleByteEnum>( SampleByteEnum.Max, out var maxParsed ) && maxParsed == byte.MaxValue, "TryToByte<T枚举> 上界" );
        Require( SafeConvert.TryToByte<SampleShortEnum>( SampleShortEnum.Positive, out _ ) == false, "TryToByte<T枚举> 超出范围" );
        Require( SafeConvert.TryToByte<SampleULongEnum>( SampleULongEnum.Big, out _ ) == false, "TryToByte<T枚举> 超出 int 范围" );
        Require( SafeConvert.TryToByte( (object)SampleColor.Green, out var boxedParsed ) && boxedParsed == 2, "TryToByte(object 枚举)" );
        Require( SafeConvert.TryToByte( (object)SampleULongEnum.Big, out _ ) == false, "TryToByte(object 枚举) 超出 int 范围" );
    }

    #endregion

    #region 枚举到有符号字节

    /// <summary>
    /// 验证枚举到有符号字节转换与负值支持
    /// </summary>
    private static void VerifyEnumToSByte() {
        Require( SafeConvert.TryToSByte<SampleSByteEnum>( SampleSByteEnum.Negative, out var negativeParsed ) && negativeParsed == -2, "TryToSByte<T枚举> 负值" );
        Require( SafeConvert.TryToSByte<SampleSByteEnum>( SampleSByteEnum.Positive, out var positiveParsed ) && positiveParsed == 3, "TryToSByte<T枚举> 正值" );
        Require( SafeConvert.TryToSByte<SampleByteEnum>( SampleByteEnum.Max, out _ ) == false, "TryToSByte<T枚举> 超出范围" );
        Require( SafeConvert.TryToSByte( (object)SampleSByteEnum.Negative, out var boxedParsed ) && boxedParsed == -2, "TryToSByte(object 枚举) 负值" );
    }

    #endregion

    #region 枚举到短整型

    /// <summary>
    /// 验证枚举到 16 位有符号整数转换
    /// </summary>
    private static void VerifyEnumToInt16() {
        Require( SafeConvert.TryToInt16<SampleShortEnum>( SampleShortEnum.Negative, out var negativeParsed ) && negativeParsed == -300, "TryToInt16<T枚举> 负值" );
        Require( SafeConvert.TryToInt16<SampleShortEnum>( SampleShortEnum.Positive, out var positiveParsed ) && positiveParsed == 300, "TryToInt16<T枚举> 正值" );
        Require( SafeConvert.TryToInt16<SampleUShortEnum>( SampleUShortEnum.Max, out _ ) == false, "TryToInt16<T枚举> 超出范围" );
        Require( SafeConvert.TryToInt16( (object)SampleShortEnum.Negative, out var boxedParsed ) && boxedParsed == -300, "TryToInt16(object 枚举) 负值" );
        Require( SafeConvert.TryToInt16( (object)SampleUShortEnum.Max, out _ ) == false, "TryToInt16(object 枚举) 超出范围" );
    }

    #endregion

    #region 枚举到无符号短整型

    /// <summary>
    /// 验证枚举到 16 位无符号整数转换
    /// </summary>
    private static void VerifyEnumToUInt16() {
        Require( SafeConvert.TryToUInt16<SampleUShortEnum>( SampleUShortEnum.Max, out var maxParsed ) && maxParsed == ushort.MaxValue, "TryToUInt16<T枚举> 上界" );
        Require( SafeConvert.TryToUInt16<SampleSByteEnum>( SampleSByteEnum.Negative, out _ ) == false, "TryToUInt16<T枚举> 负值拒绝" );
        Require( SafeConvert.TryToUInt16( (object)SampleUShortEnum.Max, out var boxedParsed ) && boxedParsed == ushort.MaxValue, "TryToUInt16(object 枚举) 上界" );
    }

    #endregion

    #region 枚举到整型

    /// <summary>
    /// 验证枚举到 32 位有符号整数转换与边界
    /// </summary>
    private static void VerifyEnumToInt32() {
        Require( SafeConvert.TryToInt32<SampleColor>( SampleColor.Green, out var colorParsed ) && colorParsed == 2, "TryToInt32<T枚举>" );
        Require( SafeConvert.TryToInt32<SampleIntEnum>( SampleIntEnum.Min, out var minParsed ) && minParsed == int.MinValue, "TryToInt32<T枚举> 下界" );
        Require( SafeConvert.TryToInt32<SampleIntEnum>( SampleIntEnum.Max, out var maxParsed ) && maxParsed == int.MaxValue, "TryToInt32<T枚举> 上界" );
        Require( SafeConvert.TryToInt32<SampleULongEnum>( SampleULongEnum.Big, out _ ) == false, "TryToInt32<T枚举> 超出 int 范围" );
        Require( SafeConvert.TryToInt32( (object)SampleColor.Green, out var boxedParsed ) && boxedParsed == 2, "TryToInt32(object 枚举)" );
        Require( SafeConvert.TryToInt32( (object)SampleIntEnum.Min, out var boxedMinParsed ) && boxedMinParsed == int.MinValue, "TryToInt32(object 枚举) 下界" );
        Require( SafeConvert.TryToInt32( (object)SampleULongEnum.Big, out _ ) == false, "TryToInt32(object 枚举) 超出 int 范围" );
    }

    #endregion

    #region 枚举到无符号整型

    /// <summary>
    /// 验证枚举到 32 位无符号整数转换,uint 上界走 ulong 取值路径
    /// </summary>
    private static void VerifyEnumToUInt32() {
        Require( SafeConvert.TryToUInt32<SampleUIntEnum>( SampleUIntEnum.Max, out var maxParsed ) && maxParsed == uint.MaxValue, "TryToUInt32<T枚举> 上界" );
        Require( SafeConvert.TryToUInt32<SampleSByteEnum>( SampleSByteEnum.Negative, out _ ) == false, "TryToUInt32<T枚举> 负值拒绝" );
        Require( SafeConvert.TryToUInt32( (object)SampleUIntEnum.Max, out var boxedParsed ) && boxedParsed == uint.MaxValue, "TryToUInt32(object 枚举) 上界" );
    }

    #endregion

    #region 枚举到长整型

    /// <summary>
    /// 验证枚举到 64 位有符号整数转换与超出 int 范围的大值
    /// </summary>
    private static void VerifyEnumToInt64() {
        Require( SafeConvert.TryToInt64<SampleLongEnum>( SampleLongEnum.Big, out var bigParsed ) && bigParsed == 1L << 40, "TryToInt64<T枚举> 超出 int 范围大值" );
        Require( SafeConvert.TryToInt64<SampleULongEnum>( SampleULongEnum.Big, out var ulongParsed ) && ulongParsed == 1L << 62, "TryToInt64<T枚举> ulong 大值" );
        Require( SafeConvert.TryToInt64<SampleIgnoredColor>( SampleIgnoredColor.White, out _ ) == false, "TryToInt64<T枚举> 忽略枚举无解析器" );
        Require( SafeConvert.TryToInt64( (object)SampleLongEnum.Big, out var boxedParsed ) && boxedParsed == 1L << 40, "TryToInt64(object 枚举) 大值" );
        Require( SafeConvert.TryToInt64( (object)SampleIgnoredColor.White, out var ignoredParsed ) && ignoredParsed == 1, "TryToInt64(object 枚举) 忽略枚举按原始值提取" );
    }

    #endregion

    #region 枚举到无符号长整型

    /// <summary>
    /// 验证枚举到 64 位无符号整数转换与负值拒绝
    /// </summary>
    private static void VerifyEnumToUInt64() {
        Require( SafeConvert.TryToUInt64<SampleULongEnum>( SampleULongEnum.Big, out var bigParsed ) && bigParsed == 1UL << 62, "TryToUInt64<T枚举> 大值" );
        Require( SafeConvert.TryToUInt64<SampleSByteEnum>( SampleSByteEnum.Negative, out _ ) == false, "TryToUInt64<T枚举> 负值拒绝" );
        Require( SafeConvert.TryToUInt64<SampleIgnoredColor>( SampleIgnoredColor.White, out _ ) == false, "TryToUInt64<T枚举> 忽略枚举无解析器" );
        Require( SafeConvert.TryToUInt64( (object)SampleULongEnum.Big, out var boxedParsed ) && boxedParsed == 1UL << 62, "TryToUInt64(object 枚举) 大值" );
        Require( SafeConvert.TryToUInt64( (object)SampleIgnoredColor.White, out var ignoredParsed ) && ignoredParsed == 1, "TryToUInt64(object 枚举) 忽略枚举按原始值提取" );
    }

    #endregion
}
