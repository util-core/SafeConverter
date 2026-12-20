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
        VerifyAdd();
        VerifyInterfaceMembers();
        VerifyIgnoreAttribute();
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
        Require( EnumResolvers<SampleIgnoredBird>.Resolver == null, "按 FullName 命名属性忽略的枚举无解析器" );
        Require( EnumResolverCatalog.GetResolver( typeof( SampleIgnoredColor ) ) == null, "忽略枚举目录查询返回 null" );
        Require( EnumResolverCatalog.GetResolver( typeof( SampleIgnoredBird ) ) == null, "FullName 命名属性忽略枚举目录查询返回 null" );
        Require( EnumResolverCatalog.GetResolver( null ) == null, "目录查询 null 类型返回 null" );
        Require( EnumResolverCatalog.GetResolver( typeof( int ) ) == null, "目录查询非枚举类型返回 null" );
    }

    #endregion

    #region 手工注册

    /// <summary>
    /// 验证 EnumResolverCatalog.Add 注册边界与自定义解析器路由
    /// </summary>
    private static void VerifyAdd() {
        EnumResolverCatalog.Add( null, SampleCustomEnumResolver.Instance );
        Require( EnumResolverCatalog.GetResolver( typeof( SampleCustomResolverEnum ) ) == null, "Add null 类型不注册" );
        EnumResolverCatalog.Add( typeof( SampleCustomResolverEnum ), null );
        Require( EnumResolverCatalog.GetResolver( typeof( SampleCustomResolverEnum ) ) == null, "Add null 解析器不注册" );
        bool thrown = false;
        try {
            EnumResolverCatalog.Add( typeof( int ), SampleCustomEnumResolver.Instance );
        }
        catch( ArgumentException ) {
            thrown = true;
        }
        Require( thrown, "Add 非枚举类型抛出 ArgumentException" );
        EnumResolverCatalog.Add( typeof( SampleCustomResolverEnum? ), SampleCustomEnumResolver.Instance );
        Require( EnumResolverCatalog.GetResolver( typeof( SampleCustomResolverEnum ) ) == SampleCustomEnumResolver.Instance, "Add 可空类型注册到底层类型" );
        Require( EnumResolvers<SampleCustomResolverEnum>.Resolver == SampleCustomEnumResolver.Instance, "泛型解析器缓存命中手工注册" );
        Require( EnumParser.IsDefined<SampleCustomResolverEnum>( 10 ), "IsDefined 路由手工解析器" );
        Require( EnumParser.IsDefined<SampleCustomResolverEnum>( 30 ) == false, "IsDefined 路由手工解析器未定义值" );
        Require( EnumParser.IsDefined<SampleCustomResolverEnum>( "beta" ), "IsDefined(string) 路由手工解析器" );
        Require( EnumParser.IsDefined<SampleCustomResolverEnum>( Encoding.UTF8.GetBytes( "alpha" ) ), "IsDefined(bytes) 路由手工解析器" );
        Require( EnumParser.TryGetNumericValue( typeof( SampleCustomResolverEnum ), " Beta ", out var numeric ) && numeric == 20, "TryGetNumericValue(Type) 路由手工解析器" );
        Require( EnumParser.TryGetNumericValue( typeof( SampleCustomResolverEnum ), (object)SampleCustomResolverEnum.Alpha, out numeric ) && numeric == 10, "TryGetNumericValue(Type,实例) 路由手工解析器" );
        Require( EnumParser.TryGetValue( typeof( SampleCustomResolverEnum ), 20, out var value ) && value == 20, "TryGetValue(Type) 路由手工解析器" );
        Require( EnumParser.TryGetDescription( typeof( SampleCustomResolverEnum ), SampleCustomResolverEnum.Alpha, out var description ) && description == "自定义甲", "TryGetDescription(Type) 路由手工解析器" );
        Require( EnumParser.TryGetDescription( typeof( SampleCustomResolverEnum ), "beta", out description ) && description == "自定义乙", "TryGetDescription(Type,string) 路由手工解析器" );
        Require( EnumParser.TryParse<SampleCustomResolverEnum>( "beta".AsSpan(), out var parsed ) && parsed == SampleCustomResolverEnum.Beta, "TryParse 路由手工解析器" );
        Require( EnumParser.TryParse<SampleCustomResolverEnum>( "30".AsSpan(), out _ ) == false, "TryParse 路由手工解析器未定义值" );
        Require( EnumParser.TryParse<SampleCustomResolverEnum>( Encoding.UTF8.GetBytes( "10" ), out var utf8Parsed ) && utf8Parsed == SampleCustomResolverEnum.Alpha, "TryParse(bytes) 路由手工解析器" );
        Require( EnumParser.TryGetValue( SampleCustomResolverEnum.Beta, out value ) && value == 20, "TryGetValue(实例) 路由手工解析器" );
        Require( EnumParser.TryGetDescription<SampleCustomResolverEnum>( SampleCustomResolverEnum.Beta, out description ) && description == "自定义乙", "TryGetDescription(实例) 路由手工解析器" );
        var items = EnumParser.GetItems<SampleCustomResolverEnum>();
        Require( items.Count == 2 && items[0].Name == "Alpha" && items[0].Description == "自定义甲", "GetItems 路由手工解析器" );
    }

    #endregion

    #region 接口成员

    /// <summary>
    /// 验证自定义解析器的 IEnumResolver 与 IEnumResolver&lt;TEnum&gt; 接口成员
    /// </summary>
    private static void VerifyInterfaceMembers() {
        VerifyResolver( SampleCustomEnumResolver.Instance );
        VerifyGenericResolver( SampleCustomEnumResolver.Instance );
    }

    /// <summary>
    /// 通过 IEnumResolver 接口调用成员
    /// </summary>
    private static void VerifyResolver( IEnumResolver resolver ) {
        Require( resolver.TryParseValue( "alpha".AsSpan(), out Int128 value ) && value == 10, "IEnumResolver.TryParseValue(char)" );
        Require( resolver.TryParseValue( "20"u8, out value ) && value == 20, "IEnumResolver.TryParseValue(UTF-8)" );
        Require( resolver.IsDefined( 10 ) && resolver.IsDefined( 30 ) == false, "IEnumResolver.IsDefined" );
        Require( resolver.TryGetName( 20, out string name ) && name == "Beta", "IEnumResolver.TryGetName" );
        Require( resolver.TryGetDescription( 10, out string description ) && description == "自定义甲", "IEnumResolver.TryGetDescription" );
        Require( resolver.GetItems().Count == 2 && resolver.GetItems()[0].Name == "Alpha", "IEnumResolver.GetItems" );
    }

    /// <summary>
    /// 通过 IEnumResolver&lt;TEnum&gt; 接口调用成员
    /// </summary>
    private static void VerifyGenericResolver( IEnumResolver<SampleCustomResolverEnum> resolver ) {
        Require( resolver.GetValue( SampleCustomResolverEnum.Alpha ) == 10, "IEnumResolver<T>.GetValue" );
        Require( resolver.TryGetInstance( 20, out SampleCustomResolverEnum beta ) && beta == SampleCustomResolverEnum.Beta, "IEnumResolver<T>.TryGetInstance" );
    }

    #endregion

    #region 忽略特性成员

    /// <summary>
    /// 验证 IgnoreEnumResolverAttribute 无参构造与属性读写
    /// </summary>
    private static void VerifyIgnoreAttribute() {
        IgnoreEnumResolverAttribute attribute = new IgnoreEnumResolverAttribute {
            EnumType = typeof( SampleIgnoredColor ),
            FullName = "SafeConverter.Sample.Samples.*",
            AssemblyName = "ThirdParty.*"
        };
        Require( attribute.EnumType == typeof( SampleIgnoredColor )
            && attribute.FullName == "SafeConverter.Sample.Samples.*"
            && attribute.AssemblyName == "ThirdParty.*", "IgnoreEnumResolverAttribute 无参构造与属性读写" );
    }

    #endregion
}
