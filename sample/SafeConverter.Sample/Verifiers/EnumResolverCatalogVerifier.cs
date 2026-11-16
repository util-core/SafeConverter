using SafeConverter.Enums;

namespace SafeConverter.Sample.Verifiers;

/// <summary>
/// EnumResolverCatalog 全重载调用验证
/// </summary>
public static class EnumResolverCatalogVerifier {

    #region Verify

    /// <summary>
    /// 验证各形状枚举的解析器注册与忽略特性生效,注册由源生成的模块初始化器完成
    /// </summary>
    public static void Verify() {
        VerifyRegistered();
        VerifyIgnored();
    }

    #endregion

    #region 已注册

    /// <summary>
    /// 验证全部示例枚举均已注册解析器
    /// </summary>
    private static void VerifyRegistered() {
        Require( EnumResolverCatalog.GetResolver( typeof( SampleColor ) ) != null, "SampleColor 解析器已注册" );
        Require( EnumResolverCatalog.GetResolver( typeof( SampleByteEnum ) ) != null, "SampleByteEnum 解析器已注册" );
        Require( EnumResolverCatalog.GetResolver( typeof( SampleSByteEnum ) ) != null, "SampleSByteEnum 解析器已注册" );
        Require( EnumResolverCatalog.GetResolver( typeof( SampleShortEnum ) ) != null, "SampleShortEnum 解析器已注册" );
        Require( EnumResolverCatalog.GetResolver( typeof( SampleUShortEnum ) ) != null, "SampleUShortEnum 解析器已注册" );
        Require( EnumResolverCatalog.GetResolver( typeof( SampleIntEnum ) ) != null, "SampleIntEnum 解析器已注册" );
        Require( EnumResolverCatalog.GetResolver( typeof( SampleUIntEnum ) ) != null, "SampleUIntEnum 解析器已注册" );
        Require( EnumResolverCatalog.GetResolver( typeof( SampleLongEnum ) ) != null, "SampleLongEnum 解析器已注册" );
        Require( EnumResolverCatalog.GetResolver( typeof( SampleULongEnum ) ) != null, "SampleULongEnum 解析器已注册" );
        Require( EnumResolverCatalog.GetResolver( typeof( SampleStatus ) ) != null, "SampleStatus 解析器已注册" );
        Require( EnumResolverCatalog.GetResolver( typeof( SamplePermissions ) ) != null, "SamplePermissions 解析器已注册" );
        Require( EnumResolverCatalog.GetResolver( typeof( SampleBytePermissions ) ) != null, "SampleBytePermissions 解析器已注册" );
        Require( EnumResolverCatalog.GetResolver( typeof( SampleAliasEnum ) ) != null, "SampleAliasEnum 解析器已注册" );
        Require( EnumResolverCatalog.GetResolver( typeof( SampleCaseConflictEnum ) ) != null, "SampleCaseConflictEnum 解析器已注册" );
        Require( EnumResolverCatalog.GetResolver( typeof( SampleLanguageEnum ) ) != null, "SampleLanguageEnum 解析器已注册" );
        Require( EnumResolverCatalog.GetResolver( typeof( SampleColor? ) ) != null, "可空枚举解析器已注册" );
        Require( EnumResolvers<SampleColor>.Resolver != null, "SampleColor 泛型解析器已注册" );
    }

    #endregion

    #region 已忽略

    /// <summary>
    /// 验证被 IgnoreEnumResolver 忽略的枚举未注册解析器
    /// </summary>
    private static void VerifyIgnored() {
        Require( EnumResolvers<SampleIgnoredColor>.Resolver == null, "按类型忽略的枚举无解析器" );
        Require( EnumResolvers<SampleIgnoredAnimal>.Resolver == null, "按全名忽略的枚举无解析器" );
        Require( EnumResolverCatalog.GetResolver( typeof( SampleIgnoredColor ) ) == null, "忽略枚举目录查询返回 null" );
    }

    #endregion
}
