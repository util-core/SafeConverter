using System.Text;
using SafeConverter.Enums;

namespace SafeConverter.Tests;

/// <summary>
/// 枚举公开面漏网路径补充测试
/// </summary>
public class EnumCoverageGapTest {

    #region IsDefined(int)

    /// <summary>
    /// 测试判断成员是否存在 - int 数值入口:命中、未定义、负数与 int 边界
    /// </summary>
    [Fact]
    public void IsDefined_IntValue_CoversSignAndBoundary() {
        Assert.True( EnumParser.IsDefined<TestColor>( 1 ) );
        Assert.False( EnumParser.IsDefined<TestColor>( 4 ) );
        Assert.True( EnumParser.IsDefined<TestSigned>( -3 ) );
        Assert.False( EnumParser.IsDefined<TestSigned>( -4 ) );
        Assert.True( EnumParser.IsDefined<Int32RangeEnum>( int.MinValue ) );
        Assert.True( EnumParser.IsDefined<Int32RangeEnum>( int.MaxValue ) );
        Assert.True( EnumParser.IsDefined<TestColor?>( 2 ) );
        Assert.False( EnumParser.IsDefined<IgnoredColor>( 4 ) );
    }

    /// <summary>
    /// 测试判断成员是否存在 - byte 底层枚举按数值判定,含 255 边界
    /// </summary>
    [Fact]
    public void IsDefined_IntValue_ByteUnderlyingBoundary() {
        Assert.True( EnumParser.IsDefined<HttpMethod>( 255 ) );
        Assert.False( EnumParser.IsDefined<HttpMethod>( 100 ) );
    }

    #endregion

    #region TryParse(int)

    /// <summary>
    /// 测试解析枚举 - int 数值入口:负数成员与 int 底层边界
    /// </summary>
    [Fact]
    public void TryParse_IntValue_NegativeAndBoundary() {
        Assert.True( EnumParser.TryParse<TestSigned>( -3, out TestSigned negative ) );
        Assert.Equal( TestSigned.Negative, negative );
        Assert.False( EnumParser.TryParse<TestSigned>( -4, out _ ) );
        Assert.True( EnumParser.TryParse<Int32RangeEnum>( int.MinValue, out Int32RangeEnum min ) );
        Assert.Equal( Int32RangeEnum.Min, min );
        Assert.True( EnumParser.TryParse<Int32RangeEnum>( int.MaxValue, out Int32RangeEnum max ) );
        Assert.Equal( Int32RangeEnum.Max, max );
        Assert.False( EnumParser.TryParse<TestColor>( 10, out _ ) );
        Assert.True( EnumParser.TryParse<HttpMethod>( 9, out HttpMethod custom ) );
        Assert.Equal( HttpMethod.Custom, custom );
    }

    #endregion

    #region 泛型入口 TInput→TEnum

    /// <summary>
    /// 测试解析枚举 - 不支持的值类型输入一律拒绝
    /// </summary>
    [Fact]
    public void TryParse_UnsupportedValueTypes_AreRejected() {
        Assert.False( EnumParser.TryParse<bool, TestColor>( true, out _ ) );
        Assert.False( EnumParser.TryParse<double, TestColor>( 1.5, out _ ) );
        Assert.False( EnumParser.TryParse<char, TestColor>( 'A', out _ ) );
        Assert.False( EnumParser.TryParse<DateTime, TestColor>( default, out _ ) );
    }

    /// <summary>
    /// 测试解析枚举 - 枚举转枚举按数值校验目标已定义,同名同值成员命中
    /// </summary>
    [Fact]
    public void TryParse_EnumToEnum_ValidatesTargetDefinition() {
        Assert.True( EnumParser.TryParse<EnumToEnumSource, EnumToEnumTarget>( EnumToEnumSource.B, out EnumToEnumTarget mapped ) );
        Assert.Equal( EnumToEnumTarget.B, mapped );
        Assert.False( EnumParser.TryParse<EnumToEnumSource, EnumToEnumTarget>( (EnumToEnumSource)9, out _ ) );
    }

    /// <summary>
    /// 测试解析枚举 - 跨底层类型枚举按数值转换,目标未定义拒绝
    /// </summary>
    [Fact]
    public void TryParse_CrossEnumNumericValue_Validated() {
        Assert.True( EnumParser.TryParse<TestLong, TestColor>( TestLong.Small, out TestColor coerced ) );
        Assert.Equal( TestColor.Red, coerced );
        Assert.False( EnumParser.TryParse<TestLong, TestColor>( (TestLong)99, out _ ) );
    }

    #endregion

    #region 清洗边界

    /// <summary>
    /// 测试解析枚举 - 成对引号包裹的名称与数值清洗后命中
    /// </summary>
    [Fact]
    public void TryParse_QuotedInput_IsUnquoted() {
        Assert.True( EnumParser.TryParse<TestColor>( "\"Green\"".AsSpan(), out TestColor doubleQuoted ) );
        Assert.Equal( TestColor.Green, doubleQuoted );
        Assert.True( EnumParser.TryParse<TestColor>( "'Green'".AsSpan(), out TestColor singleQuoted ) );
        Assert.Equal( TestColor.Green, singleQuoted );
        Assert.True( EnumParser.TryParse<TestColor>( "`Green`".AsSpan(), out TestColor backQuoted ) );
        Assert.Equal( TestColor.Green, backQuoted );
        Assert.True( EnumParser.TryParse<TestColor>( "\"3\"".AsSpan(), out TestColor numeric ) );
        Assert.Equal( TestColor.Blue, numeric );
        // 不成对引号不剥离
        Assert.False( EnumParser.TryParse<TestColor>( "\"Green".AsSpan(), out _ ) );
    }

    /// <summary>
    /// 测试解析枚举 - UTF-8 BOM 前缀字节清洗后命中,char 入口 BOM 同样剥离
    /// </summary>
    [Fact]
    public void TryParse_BomPrefix_IsTrimmed() {
        byte[] bom = Encoding.UTF8.GetPreamble();
        byte[] text = Encoding.UTF8.GetBytes( "Green" );
        byte[] withBom = new byte[bom.Length + text.Length];
        bom.CopyTo( withBom, 0 );
        text.CopyTo( withBom, bom.Length );
        Assert.True( EnumParser.TryParse<TestColor>( withBom, out TestColor fromUtf8 ) );
        Assert.Equal( TestColor.Green, fromUtf8 );
        Assert.True( EnumParser.TryParse<TestColor>( "\uFEFFGreen".AsSpan(), out TestColor fromChar ) );
        Assert.Equal( TestColor.Green, fromChar );
    }

    #endregion

    #region 输入上限

    /// <summary>
    /// 测试解析枚举 - byte 入口超长输入直接拒绝,上限内仅空白填充仍命中
    /// </summary>
    [Fact]
    public void TryParse_Bytes_MaxInputBytesGuard() {
        byte[] oversize = new byte[EnumHelper.MaxInputBytes + 1];
        Assert.False( EnumParser.TryParse<TestColor>( oversize, out _ ) );

        // 上限内空白填充清洗后命中,名称置于尾部以利用首部空白全量剥离
        byte[] boundary = new byte[EnumHelper.MaxInputBytes - 1];
        Array.Fill( boundary, (byte)' ' );
        Encoding.UTF8.GetBytes( "Green", 0, 5, boundary, boundary.Length - 5 );
        Assert.True( EnumParser.TryParse<TestColor>( boundary, out TestColor padded ) );
        Assert.Equal( TestColor.Green, padded );
    }

    /// <summary>
    /// 测试判断成员是否存在 - byte 入口超长输入直接拒绝,常规输入不受影响
    /// </summary>
    [Fact]
    public void IsDefined_Bytes_MaxInputBytesGuard() {
        Assert.False( EnumParser.IsDefined<TestColor>( new byte[EnumHelper.MaxInputBytes + 1] ) );
        Assert.True( EnumParser.IsDefined<TestColor>( "Green"u8 ) );
    }

    #endregion

    #region 解析器目录

    /// <summary>
    /// 测试解析器目录 - 注册非枚举类型抛出参数异常
    /// </summary>
    [Fact]
    public void Catalog_Add_NonEnumType_Throws() {
        Assert.Throws<ArgumentException>( () => EnumResolverCatalog.Add( typeof( int ), EnumResolvers<TestColor>.Resolver ) );
    }

    /// <summary>
    /// 测试解析器目录 - 空类型或空解析器注册为无副作用跳过
    /// </summary>
    [Fact]
    public void Catalog_Add_NullArguments_AreNoOp() {
        EnumResolverCatalog.Add( null, EnumResolvers<TestColor>.Resolver );
        EnumResolverCatalog.Add( typeof( TestColor ), null );
        Assert.NotNull( EnumResolverCatalog.GetResolver( typeof( TestColor ) ) );
    }

    /// <summary>
    /// 测试解析器目录 - 非枚举、空类型与被忽略枚举查询返回 null
    /// </summary>
    [Fact]
    public void Catalog_GetResolver_NonEnumAndIgnored_ReturnNull() {
        Assert.Null( EnumResolverCatalog.GetResolver( typeof( int ) ) );
        Assert.Null( EnumResolverCatalog.GetResolver( null ) );
        Assert.Null( EnumResolverCatalog.GetResolver( typeof( IgnoredColor ) ) );
    }

    /// <summary>
    /// 测试解析器目录 - 可空包装去除后命中同一解析器实例
    /// </summary>
    [Fact]
    public void Catalog_GetResolver_UnwrapsNullable() {
        Assert.Same( EnumResolverCatalog.GetResolver( typeof( TestColor ) ), EnumResolverCatalog.GetResolver( typeof( TestColor? ) ) );
    }

    /// <summary>
    /// 测试解析器入口 - 非枚举泛型参数解析器为 null
    /// </summary>
    [Fact]
    public void EnumResolvers_NonEnumType_ResolverIsNull() {
        Assert.Null( EnumResolvers<int>.Resolver );
    }

    /// <summary>
    /// 测试解析器目录 - 解析器泛型类型与枚举不匹配时拒绝注册且保留已有解析器
    /// </summary>
    [Fact]
    public void Catalog_Add_ResolverTypeMismatch_Throws() {
        IEnumResolver mismatched = EnumResolvers<TestColor>.Resolver;
        IEnumResolver original = EnumResolverCatalog.GetResolver( typeof( TestFlags ) );

        Assert.Throws<ArgumentException>( () => EnumResolverCatalog.Add( typeof( TestFlags ), mismatched ) );
        Assert.Same( original, EnumResolverCatalog.GetResolver( typeof( TestFlags ) ) );
        Assert.True( EnumParser.TryParse<TestFlags>( "A, B".AsSpan(), out TestFlags flags ) );
        Assert.Equal( TestFlags.A | TestFlags.B, flags );
    }

    /// <summary>
    /// 测试解析器入口 - 仅实现非可空接口的手工解析器用于可空枚举时返回 null 且 TryParse 不抛异常
    /// </summary>
    [Fact]
    public void EnumResolvers_NullableCustomResolver_ReturnsNullWithoutThrowing() {
        EnumResolverCatalog.Add( typeof( CatalogHiddenColor ), new CatalogHiddenColorResolver() );

        Assert.True( EnumParser.TryParse<CatalogHiddenColor>( 1, out CatalogHiddenColor defined ) );
        Assert.Equal( CatalogHiddenColor.A, defined );
        Assert.Null( EnumResolvers<CatalogHiddenColor?>.Resolver );
        Assert.False( EnumParser.TryParse<CatalogHiddenColor?>( "A".AsSpan(), out CatalogHiddenColor? nullable ) );
        Assert.Null( nullable );
    }

    #endregion

    #region Type 入口守卫

    /// <summary>
    /// 测试获取成员值 - Type 入口对空类型、非枚举与空输入拒绝
    /// </summary>
    [Fact]
    public void TryGetNumericValue_TypeEntry_Guards() {
        Assert.False( EnumParser.TryGetNumericValue( (Type)null, 2, out _ ) );
        Assert.False( EnumParser.TryGetNumericValue( typeof( int ), 2, out _ ) );
        Assert.False( EnumParser.TryGetNumericValue( typeof( TestColor ), null, out _ ) );
        Assert.False( EnumParser.TryGetValue( typeof( TestColor ), null, out _ ) );
        Assert.True( EnumParser.TryGetNumericValue( typeof( TestColor? ), TestColor.Blue, out Int128 nullableValue ) );
        Assert.Equal( (Int128)3, nullableValue );
    }

    #endregion

    #region 描述与名称边界

    /// <summary>
    /// 测试获取枚举描述 - Flags 合法组合值无独立描述,返回 false
    /// </summary>
    [Fact]
    public void TryGetDescription_FlagsCombination_ReturnsFalse() {
        Assert.False( EnumParser.TryGetDescription<TestFlags>( (TestFlags)3, out _ ) );
        Assert.True( EnumParser.TryGetDescription<TestFlags>( TestFlags.A, out string description ) );
        Assert.Equal( "A", description );
    }

    /// <summary>
    /// 测试取名称 - 别名同值保留先声明成员
    /// </summary>
    [Fact]
    public void TryGetName_AliasValue_KeepsFirstMember() {
        IEnumResolver resolver = EnumResolvers<TestAlias>.Resolver;
        Assert.True( resolver.TryGetName( 1, out string name ) );
        Assert.Equal( "First", name );
    }

    /// <summary>
    /// 测试获取枚举项 - Flags 枚举按成员列出而非位掩码
    /// </summary>
    [Fact]
    public void GetItems_FlagsEnum_ListsMembers() {
        IReadOnlyList<EnumItem> items = EnumParser.GetItems<TestFlags>();
        Assert.Equal( 4, items.Count );
        Assert.Equal( new[] { "None", "A", "B", "C" }, items.Select( item => item.Name ).ToArray() );
        Assert.Equal( new Int128[] { 0, 1, 2, 4 }, items.Select( item => item.Value ).ToArray() );
    }

    #endregion

    #region TryParseFromObject

    /// <summary>
    /// 测试从对象解析枚举 - 外部枚举按数值校验目标已定义后转换
    /// </summary>
    [Fact]
    public void TryParseFromObject_ForeignEnum_ValidatesTargetDefinition() {
        Assert.True( EnumParser.TryParseFromObject<TestColor>( (object)TestLong.Small, out TestColor coerced ) );
        Assert.Equal( TestColor.Red, coerced );
        Assert.False( EnumParser.TryParseFromObject<TestColor>( (object)(TestLong)99, out _ ) );
    }

    #endregion

    #region SafeConvert 枚举路径

    /// <summary>
    /// 测试 SafeConvert.TryTo - 装箱字符串、数值与枚举输入转枚举,未定义拒绝
    /// </summary>
    [Fact]
    public void SafeConvertTryTo_EnumTarget_Work() {
        Assert.True( SafeConvert.TryTo<TestColor>( (object)"Green", out TestColor fromText ) );
        Assert.Equal( TestColor.Green, fromText );
        Assert.True( SafeConvert.TryTo<TestColor>( (object)TestLong.Small, out TestColor fromForeignEnum ) );
        Assert.Equal( TestColor.Red, fromForeignEnum );
        Assert.True( SafeConvert.TryTo<TestColor>( (object)2, out TestColor fromNumber ) );
        Assert.Equal( TestColor.Green, fromNumber );
        Assert.True( SafeConvert.TryTo<TestColor>( (object)EnumToEnumSource.B, out TestColor fromEnum ) );
        Assert.Equal( TestColor.Red, fromEnum );
        Assert.True( SafeConvert.TryTo<TestFlags>( (object)3, out TestFlags flags ) );
        Assert.Equal( TestFlags.A | TestFlags.B, flags );
        Assert.False( SafeConvert.TryTo<TestColor>( (object)999, out _ ) );
        Assert.False( SafeConvert.TryTo<TestColor>( (object)null, out _ ) );
    }

    #endregion

    #region EnumItem

    /// <summary>
    /// 测试枚举项 - 构造后名称、值与描述可读
    /// </summary>
    [Fact]
    public void EnumItem_Properties_Work() {
        var item = new EnumItem( "X", 7, "描述" );
        Assert.Equal( "X", item.Name );
        Assert.Equal( (Int128)7, item.Value );
        Assert.Equal( "描述", item.Description );
    }

    #endregion
}

/// <summary>
/// 仅用于手工注册测试的文件局部枚举,源生成器不收集
/// </summary>
file enum CatalogHiddenColor {
    A = 1,
    B = 2
}

/// <summary>
/// 仅实现非可空接口的手工解析器
/// </summary>
file sealed class CatalogHiddenColorResolver : IEnumResolver<CatalogHiddenColor> {

    /// <summary>
    /// 解析枚举值
    /// </summary>
    public bool TryParseValue( ReadOnlySpan<char> input, out Int128 value ) {
        if( input.Length == 1 && input[0] == 'A' ) {
            value = 1;
            return true;
        }
        value = 0;
        return false;
    }

    /// <summary>
    /// 解析枚举值
    /// </summary>
    public bool TryParseValue( ReadOnlySpan<byte> input, out Int128 value ) {
        if( input.Length == 1 && input[0] == (byte)'A' ) {
            value = 1;
            return true;
        }
        value = 0;
        return false;
    }

    /// <summary>
    /// 判断枚举值是否定义
    /// </summary>
    public bool IsDefined( Int128 value ) => value == 1 || value == 2;

    /// <summary>
    /// 获取枚举名称
    /// </summary>
    public bool TryGetName( Int128 value, out string name ) {
        name = value == 1 ? "A" : value == 2 ? "B" : null;
        return name != null;
    }

    /// <summary>
    /// 获取枚举描述
    /// </summary>
    public bool TryGetDescription( Int128 value, out string description ) {
        description = null;
        return false;
    }

    /// <summary>
    /// 获取枚举项列表
    /// </summary>
    public IReadOnlyList<EnumItem> GetItems() => Array.Empty<EnumItem>();

    /// <summary>
    /// 获取枚举值
    /// </summary>
    public Int128? GetValue( CatalogHiddenColor input ) => (int)input;

    /// <summary>
    /// 获取枚举实例
    /// </summary>
    public bool TryGetInstance( Int128 value, out CatalogHiddenColor result ) {
        result = (CatalogHiddenColor)(int)value;
        return IsDefined( value );
    }
}
