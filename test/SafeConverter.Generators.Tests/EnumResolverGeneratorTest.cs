using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using SafeConverter.Generators;
using SafeConverter.Enums;
using Xunit;

namespace SafeConverter.Generators.Tests;

/// <summary>
/// 枚举解析器生成器单元测试:直接以 Roslyn 驱动生成器,验证收集、忽略与产物内容
/// </summary>
public class EnumResolverGeneratorTest {
    /// <summary>
    /// 运行生成器并返回生成源码、输出编译诊断
    /// </summary>
    private static (string GeneratedText, ImmutableArray<Diagnostic> Diagnostics) Run( string source ) {
        SyntaxTree tree = CSharpSyntaxTree.ParseText( source, new CSharpParseOptions( LanguageVersion.Latest ) );
        var references = new List<MetadataReference>();
        foreach( string path in ( (string)AppContext.GetData( "TRUSTED_PLATFORM_ASSEMBLIES" ) ).Split( Path.PathSeparator ) ) {
            if( string.IsNullOrEmpty( path ) || Path.GetFileName( path ).StartsWith( "SafeConverter", StringComparison.OrdinalIgnoreCase ) )
                continue;
            references.Add( MetadataReference.CreateFromFile( path ) );
        }
        references.Add( MetadataReference.CreateFromFile( typeof( IEnumResolver ).Assembly.Location ) );
        var compilation = CSharpCompilation.Create(
            "GeneratorTests",
            new[] { tree },
            references,
            new CSharpCompilationOptions( OutputKind.DynamicallyLinkedLibrary ) );
        GeneratorDriver driver = CSharpGeneratorDriver.Create( new EnumResolverGenerator() );
        driver = driver.RunGeneratorsAndUpdateCompilation( compilation, out Compilation output, out ImmutableArray<Diagnostic> diagnostics );
        GeneratorRunResult result = driver.GetRunResult().Results[0];
        string generatedText = string.Join( "\n", result.GeneratedSources.Select( generated => generated.SourceText.ToString() ) );
        ImmutableArray<Diagnostic> errors = diagnostics
            .Concat( output.GetDiagnostics() )
            .Where( diagnostic => diagnostic.Severity == DiagnosticSeverity.Error )
            .ToImmutableArray();
        return ( generatedText, errors );
    }

    /// <summary>
    /// long 底层枚举的大值必须按原值写入 Int128 映射,不能被截断为 0
    /// </summary>
    [Fact]
    public void LongUnderlyingEnum_PreservesLargeValue() {
        const string source = @"
using SafeConverter;
public enum BigEnum : long {
    Small = 1,
    Big = long.MaxValue
}";
        var (generated, errors) = Run( source );
        Assert.Empty( errors );
        Assert.Contains( "Int128", generated );
        Assert.Contains( "9223372036854775807L", generated );
        Assert.DoesNotContain( "[\"Big\"] = 0", generated );
    }

    /// <summary>
    /// long 最小值与最大值进入定义校验 switch 时仍必须生成可编译代码
    /// </summary>
    [Fact]
    public void LongMinMaxEnum_IsDefinedCompiles() {
        const string source = @"
using SafeConverter;
public enum BigRange : long {
    Min = long.MinValue,
    Max = long.MaxValue
}";
        var (generated, errors) = Run( source );
        Assert.Empty( errors );
        Assert.Contains( "-9223372036854775808L", generated );
    }

    /// <summary>
    /// Flags 枚举的定义校验内联掩码常量,精确成员走 or 模式
    /// </summary>
    [Fact]
    public void GeneratedFlagsEnum_InlineMask() {
        const string source = @"
using SafeConverter;
[System.Flags]
public enum Perm : int {
    None = 0,
    Read = 1,
    Write = 2
}";
        var (generated, errors) = Run( source );
        Assert.Empty( errors );
        Assert.Contains( "0 or 1 or 2 => true", generated );
        Assert.Contains( "value & ~", generated );
        Assert.DoesNotContain( "IsFlags", generated );
    }

    /// <summary>
    /// 非 Flags 枚举未定义值直接拒绝
    /// </summary>
    [Fact]
    public void GeneratedNonFlagsEnum_RejectsUndefined() {
        const string source = @"
using SafeConverter;
public enum Plain : byte {
    One = 1,
    Two = 2
}";
        var (generated, errors) = Run( source );
        Assert.Empty( errors );
        Assert.Contains( "_ => false", generated );
        Assert.DoesNotContain( "IsFlags", generated );
        Assert.DoesNotContain( "DataType", generated );
    }

    /// <summary>
    /// 程序集级忽略特性必须跳过匹配枚举
    /// </summary>
    [Fact]
    public void IgnoredEnum_IsSkipped() {
        const string source = @"
using SafeConverter;
[assembly: IgnoreEnumResolver( typeof( Secret ) )]
public enum Secret { A = 1 }
public enum Visible { B = 2 }";
        var (generated, errors) = Run( source );
        Assert.Empty( errors );
        Assert.DoesNotContain( "SecretEnumResolver", generated );
        Assert.Contains( "VisibleEnumResolver", generated );
    }

    /// <summary>
    /// 生成解析器必须以 switch 方法承担定义校验/取名称/取描述,不再生成字典
    /// </summary>
    [Fact]
    public void GeneratedResolver_UsesSwitchMethods() {
        const string source = @"
using SafeConverter;
[System.Flags]
public enum LazyFlags {
    None = 0,
    A = 1,
    B = 2
}";
        var (generated, errors) = Run( source );
        Assert.Empty( errors );
        Assert.Contains( "public bool IsDefined", generated );
        Assert.Contains( "public bool TryGetName", generated );
        Assert.Contains( "public bool TryGetDescription", generated );
        Assert.Contains( "public bool TryParseValue", generated );
        Assert.DoesNotContain( "System.Lazy<", generated );
        Assert.DoesNotContain( "NameToValueMap", generated );
        Assert.DoesNotContain( "ValueToNameMap", generated );
        Assert.DoesNotContain( "ValueToDescriptionMap", generated );
        Assert.DoesNotContain( "IsFlags", generated );
        Assert.DoesNotContain( "DataType", generated );
        Assert.DoesNotContain( "DefinedMask", generated );
    }

    /// <summary>
    /// 描述缺失时回退枚举名,描述常量进入查找方法
    /// </summary>
    [Fact]
    public void GeneratedResolver_DescriptionFallsBackToMemberName() {
        const string source = @"
using SafeConverter;
using System.ComponentModel;
public enum DescEnum {
    A = 1,
    [Description( ""甲"" )]
    B = 2
}";
        var (generated, errors) = Run( source );
        Assert.Empty( errors );
        Assert.Contains( "\"甲\"", generated );
        Assert.Contains( "\"A\"", generated );
    }

    /// <summary>
    /// 枚举项列表由源生成器写入静态数组,名称/值/描述不依赖运行期反射,别名同值按首成员去重
    /// </summary>
    [Fact]
    public void GeneratedResolver_GetItems() {
        const string source = @"
using SafeConverter;
using System.ComponentModel;
public enum ItemEnum : long {
    A = 1,
    [Description( ""B2"" )]
    B = 2,
    Second = 2,
    Big = long.MaxValue
}";
        var (generated, errors) = Run( source );
        Assert.Empty( errors );
        Assert.Contains( "#region GetItems", generated );
        Assert.Contains( "/// 枚举项列表", generated );
        Assert.Contains( "private static readonly EnumItem[] _items", generated );
        Assert.Contains( "public IReadOnlyList<EnumItem> GetItems()", generated );
        Assert.Contains( "new EnumItem( \"A\", 1L, \"A\" )", generated );
        Assert.Contains( "new EnumItem( \"B\", 2L, \"B2\" )", generated );
        Assert.Contains( "new EnumItem( \"Big\", 9223372036854775807L, \"Big\" )", generated );
        Assert.DoesNotContain( "new EnumItem( \"Second\"", generated );
        Assert.DoesNotContain( "GetFields", generated );
        Assert.DoesNotContain( "GetCustomAttribute", generated );
    }

    /// <summary>
    /// 显式调用点收集:方法参数/返回值中的外部枚举无 [EnumParse] 时,由程序集扫描兜底
    /// </summary>
    [Fact]
    public void EnumUsedInMembers_IsCollected() {        const string source = @"
using System;
using SafeConverter;
public class Holder {
    public DayOfWeek Value { get; set; }
}";
        var (generated, errors) = Run( source );
        Assert.Empty( errors );
        Assert.Contains( "DayOfWeekEnumResolver", generated );
    }

    /// <summary>
    /// 显式泛型入口调用点应收集外部枚举
    /// </summary>
    [Fact]
    public void ExplicitGenericEntryCall_CollectsExternalEnum() {
        const string source = @"
using System;
using SafeConverter;
public static class Entry {
    [EnumParse]
    public static TEnum DefaultOf<TEnum>() where TEnum : struct, Enum => default;
}
public class Caller {
    public void Run() { Entry.DefaultOf<DayOfWeek>(); }
}";
        var (generated, errors) = Run( source );
        Assert.Empty( errors );
        Assert.Contains( "DayOfWeekEnumResolver", generated );
    }

    /// <summary>
    /// Try 前缀入口的推断泛型调用点应收集外部枚举
    /// </summary>
    [Fact]
    public void InferredTryEntryCall_CollectsExternalEnum() {
        const string source = @"
using System;
using SafeConverter;
public class Caller {
    public void Run() { SafeConvert.TryToInt32( DayOfWeek.Monday, out int value ); }
}";
        var (generated, errors) = Run( source );
        Assert.Empty( errors );
        Assert.Contains( "DayOfWeekEnumResolver", generated );
    }

    /// <summary>
    /// 泛型接收者上的非泛型入口调用点应收集容器类型实参
    /// </summary>
    [Fact]
    public void GenericReceiverEntryCall_CollectsExternalEnum() {
        const string source = @"
using System;
using SafeConverter;
public static class Holder<T> {
    [EnumParse]
    public static void Touch() { }
}
public class Caller {
    public void Run() { Holder<DayOfWeek>.Touch(); }
}";
        var (generated, errors) = Run( source );
        Assert.Empty( errors );
        Assert.Contains( "DayOfWeekEnumResolver", generated );
    }

    /// <summary>
    /// 测试 TryToBytes 泛型入口调用点不收集外部枚举
    /// </summary>
    [Fact]
    public void TestTryToBytesEntryCall_DoesNotCollectExternalEnum() {
        const string source = @"
using System;
using SafeConverter;
public class Caller {
    public void Run() { SafeConvert.TryToBytes<DayOfWeek>( DayOfWeek.Monday, true, out byte[] bytes ); }
}";
        var (generated, errors) = Run( source );
        Assert.Empty( errors );
        Assert.DoesNotContain( "DayOfWeekEnumResolver", generated );
    }

    /// <summary>
    /// file 局部枚举必须跳过,避免产物跨文件引用导致编译失败
    /// </summary>
    [Fact]
    public void TestFileLocalEnum_Skipped() {
        const string source = @"
using SafeConverter;
file enum Hidden { A = 1 }
public enum Visible { B = 2 }";
        var (generated, errors) = Run( source );
        Assert.Empty( errors );
        Assert.DoesNotContain( "HiddenEnumResolver", generated );
        Assert.Contains( "VisibleEnumResolver", generated );
    }

    /// <summary>
    /// 忽略大小写后同名的成员按底层无符号值升序进入名称查找,匹配结果与 BCL 一致
    /// </summary>
    [Fact]
    public void TestCaseInsensitiveNameConflict_KeepsFirstMember() {
        const string source = @"
using SafeConverter;
public enum CaseEnum { A = 1, a = 2 }";
        var (generated, errors) = Run( source );
        Assert.Empty( errors );
        Assert.Contains( "1 => \"A\"", generated );
        Assert.Contains( "2 => \"a\"", generated );
        // 冲突组进入名称查找,按无符号值升序先命中值较小者,与 BCL Enum.TryParse 一致
        Assert.Contains( "case 1:", generated );
        Assert.DoesNotContain( "Enum.TryParse", generated );
    }

    /// <summary>
    /// 测试生成枚举解析器 - 名称解析改由生成期查找承担
    /// </summary>
    [Fact]
    public void TestGeneratedResolver_NameLookup() {
        // 常规枚举:按长度分桶与忽略大小写比较,数值输入由生成代码解析,非 Flags 不生成组合解析
        const string color = @"
using SafeConverter;
public enum LookupColor {
    Red = 1,
    Green = 2,
    Blue = 3
}";
        var ( generated, errors ) = Run( color );
        Assert.Empty( errors );
        Assert.Contains( "private bool TryParseName", generated );
        Assert.Contains( "switch( input.Length )", generated );
        Assert.Contains( "OrdinalIgnoreCase", generated );
        Assert.DoesNotContain( "TryParseCombination", generated );
        Assert.DoesNotContain( "input.IndexOf( ',' )", generated );
        Assert.Contains( "EnumHelper.", generated );
        Assert.DoesNotContain( "TryParseByName", generated );
        Assert.DoesNotContain( "Enum.TryParse", generated );
        Assert.DoesNotContain( "System.Enum", generated );

        // Flags 枚举才生成 char 组合解析,byte 入口遇到逗号统一回退 char
        const string flags = @"
using SafeConverter;
[System.Flags]
public enum LookupFlags { None = 0, A = 1, B = 2 }";
        var ( flagsText, flagsErrors ) = Run( flags );
        Assert.Empty( flagsErrors );
        Assert.Contains( "TryParseCombination", flagsText );
        Assert.Contains( "input.IndexOf( (byte)',' )", flagsText );
        Assert.DoesNotContain( "private bool TryParseCombination( ReadOnlySpan<byte>", flagsText );

        // 大小写冲突:名称查找包含全部成员,值名称映射保持全部成员
        const string conflict = @"
using SafeConverter;
public enum LookupConflict { A = 1, a = 2 }";
        var ( conflictText, conflictErrors ) = Run( conflict );
        Assert.Empty( conflictErrors );
        Assert.Contains( "private bool TryParseName", conflictText );
        Assert.DoesNotContain( "TryParseByName", conflictText );
        Assert.Contains( "1 => \"A\"", conflictText );
        Assert.Contains( "2 => \"a\"", conflictText );
        // 冲突组进入长度分桶名称查找,按无符号值升序比较
        Assert.Contains( "case 1:", conflictText );
    }

    /// <summary>
    /// 测试生成枚举解析器 - 大名称桶按区分字符分桶与数值快路径
    /// </summary>
    [Fact]
    public void TestGeneratedResolver_LargeNameBucket() {
        const string source = @"
using SafeConverter;
public enum LargeLookup {
    Item01 = 1, Item02 = 2, Item03 = 3, Item04 = 4,
    Item05 = 5, Item06 = 6, Item07 = 7, Item08 = 8,
    Item09 = 9, Item10 = 10, Item11 = 11, Item12 = 12,
    Item13 = 13, Item14 = 14, Item15 = 15, Item16 = 16
}
public enum LongLookup : long {
    A = 1, B = 2
}";
        var ( generated, errors ) = Run( source );
        Assert.Empty( errors );
        Assert.Contains( "switch( key )", generated );
        Assert.Contains( "char.ToUpperInvariant( key )", generated );
        Assert.Contains( "case '0':", generated );
        Assert.Contains( "case (byte)'0':", generated );
        Assert.Contains( "EnumNumericParser.TryParseInt32", generated );
        Assert.Contains( "EnumNumericParser.TryParseInt64", generated );
        Assert.Contains( "EnumHelper.EqualsAsciiIgnoreCase", generated );
        Assert.DoesNotContain( "Enum.TryParse", generated );
    }

    /// <summary>
    /// 测试生成枚举解析器 - UTF-8 名称查找与两份强类型实现
    /// </summary>
    [Fact]
    public void TestGeneratedResolver_Utf8NameLookup() {
        const string source = @"
using SafeConverter;
public enum Utf8LookupColor { Red = 1, Green = 2 }";
        var ( generated, errors ) = Run( source );
        Assert.Empty( errors );
        Assert.Contains( "IEnumResolver<", generated );
        Assert.Contains( "public bool TryParseValue( ReadOnlySpan<byte> input, out Int128 value )", generated );
        Assert.DoesNotContain( "TryParseByName", generated );
        Assert.Contains( "\"Green\"u8", generated );
        Assert.Contains( "EnumHelper.EqualsAsciiIgnoreCase", generated );
    }

    /// <summary>
    /// 测试生成枚举解析器 - 非 ASCII 名称按 UTF-8 字节长度分桶
    /// </summary>
    [Fact]
    public void TestGeneratedResolver_Utf8NonAsciiBucketUsesByteLength() {
        const string source = @"
using SafeConverter;
public enum AccentLookup { Café = 1 }";
        var ( generated, errors ) = Run( source );
        Assert.Empty( errors );
        Assert.Contains( "\"Café\"u8", generated );
        // Café 为 4 个 UTF-16 字符、5 个 UTF-8 字节,字节查找必须按字节长度分桶
        Assert.Contains( "case 5:", generated );
    }

    /// <summary>
    /// 测试生成枚举解析器 - 原值与实例互转使用 GetValue/TryGetInstance
    /// </summary>
    [Fact]
    public void TestGeneratedResolver_NameLookupContract() {
        const string source = @"
using SafeConverter;
public enum ContractColor { Red = 1, Green = 2 }";
        var ( generated, errors ) = Run( source );
        Assert.Empty( errors );
        Assert.Contains( "IEnumResolver<", generated );
        Assert.Contains( "public bool TryParseValue( ReadOnlySpan<char> input, out Int128 value )", generated );
        Assert.Contains( "public bool TryParseValue( ReadOnlySpan<byte> input, out Int128 value )", generated );
        Assert.Contains( "public Int128? GetValue( ContractColor input )", generated );
        Assert.Contains( "public Int128? GetValue( ContractColor? input )", generated );
        Assert.Contains( "public bool TryGetInstance( Int128 value, out ContractColor result )", generated );
        Assert.Contains( "result = (ContractColor)(int)value;", generated );
        Assert.DoesNotContain( "if( IsDefined( value ) == false )", generated );
        Assert.DoesNotContain( "TryParseByName", generated );
        Assert.DoesNotContain( "public ContractColor GetInstance", generated );
    }

    /// <summary>
    /// 测试生成枚举解析器 - 按正式代码 region 包裹,私有方法进入 TryParseValue 区域并按调用顺序排列
    /// </summary>
    [Fact]
    public void TestGeneratedResolver_RegionLayout() {
        const string source = @"
using SafeConverter;
[System.Flags]
public enum RegionColor { None = 0, Red = 1, Green = 2 }";
        var ( generated, errors ) = Run( source );
        Assert.Empty( errors );
        Assert.Contains( "#region IsDefined", generated );
        Assert.Contains( "#region TryGetName", generated );
        Assert.Contains( "#region TryGetDescription", generated );
        Assert.Contains( "#region GetItems", generated );
        Assert.Contains( "#region GetValue", generated );
        Assert.Contains( "#region TryGetInstance", generated );
        Assert.Contains( "#region TryParseValue", generated );
        int itemsRegion = generated.IndexOf( "#region GetItems" );
        Assert.True( itemsRegion > generated.IndexOf( "#region TryGetDescription" ) );
        Assert.True( itemsRegion < generated.IndexOf( "#region GetValue" ) );
        int regionStart = generated.IndexOf( "#region TryParseValue" );
        Assert.True( regionStart >= 0 );
        int charValueIndex = generated.IndexOf( "public bool TryParseValue( ReadOnlySpan<char> input", regionStart );
        int charNameIndex = generated.IndexOf( "private bool TryParseName( ReadOnlySpan<char> input", regionStart );
        int charNumericIndex = generated.IndexOf( "private bool TryParseNumeric( ReadOnlySpan<char> input", regionStart );
        int charCombinationIndex = generated.IndexOf( "private bool TryParseCombination( ReadOnlySpan<char> input", regionStart );
        int utf8ValueIndex = generated.IndexOf( "public bool TryParseValue( ReadOnlySpan<byte> input", regionStart );
        int utf8NameIndex = generated.IndexOf( "private bool TryParseName( ReadOnlySpan<byte> input", regionStart );
        int utf8NumericIndex = generated.IndexOf( "private bool TryParseNumeric( ReadOnlySpan<byte> input", regionStart );
        int utf8CombinationIndex = generated.IndexOf( "private bool TryParseCombination( ReadOnlySpan<byte> input", regionStart );
        int regionEnd = generated.IndexOf( "#endregion", regionStart );
        Assert.True( charValueIndex > regionStart );
        Assert.True( charNumericIndex > charValueIndex );
        Assert.True( charNameIndex > charNumericIndex );
        Assert.True( charCombinationIndex > charNameIndex );
        Assert.True( utf8ValueIndex > charCombinationIndex );
        Assert.True( utf8NumericIndex > utf8ValueIndex );
        Assert.True( utf8NameIndex > utf8NumericIndex );
        Assert.True( utf8NameIndex < regionEnd );
        Assert.Equal( -1, utf8CombinationIndex );
    }

    /// <summary>
    /// 测试生成枚举解析器 - 全部底层类型均生成范围守卫
    /// </summary>
    [Fact]
    public void TestGeneratedResolver_RangeGuard_CoversAllUnderlyingTypes() {
        const string source = @"
using SafeConverter;
public enum SByteRange : sbyte { A = 1 }
public enum ByteRange : byte { A = 1 }
public enum ShortRange : short { A = 1 }
public enum UShortRange : ushort { A = 1 }
public enum IntRange : int { A = 1 }
public enum UIntRange : uint { A = 1 }
public enum LongRange : long { A = 1 }
public enum ULongRange : ulong { A = 1 }";
        var ( generated, errors ) = Run( source );
        Assert.Empty( errors );
        Assert.Contains( "if( value < sbyte.MinValue || value > sbyte.MaxValue )", generated );
        Assert.Contains( "if( value < 0 || value > byte.MaxValue )", generated );
        Assert.Contains( "if( value < short.MinValue || value > short.MaxValue )", generated );
        Assert.Contains( "if( value < 0 || value > ushort.MaxValue )", generated );
        Assert.Contains( "if( value < int.MinValue || value > int.MaxValue )", generated );
        Assert.Contains( "if( value < 0 || value > uint.MaxValue )", generated );
        Assert.Contains( "if( value < long.MinValue || value > long.MaxValue )", generated );
        Assert.Contains( "if( value < 0 || value > ulong.MaxValue )", generated );
    }

    /// <summary>
    /// 测试生成枚举解析器 - 接口方法注释使用 inheritdoc,不复制接口摘要
    /// </summary>
    [Fact]
    public void TestGeneratedResolver_InheritsInterfaceDocs() {
        const string source = @"
using SafeConverter;
public enum DocColor { Red = 1, Green = 2 }";
        var ( generated, errors ) = Run( source );
        Assert.Empty( errors );
        Assert.Equal( 10, generated.Split( "/// <inheritdoc />" ).Length - 1 );
        Assert.DoesNotContain( "/// 判断枚举值是否已定义", generated );
        Assert.DoesNotContain( "/// 获取枚举名称", generated );
        Assert.DoesNotContain( "/// 获取枚举描述", generated );
        Assert.DoesNotContain( "/// 解析枚举值", generated );
        Assert.DoesNotContain( "/// 将枚举值转换为", generated );
    }

    /// <summary>
    /// 测试生成枚举解析器 - NumberStyles/CultureInfo/Utf8Parser 命名空间已提取
    /// </summary>
    [Fact]
    public void TestGeneratedResolver_ImportsParsingNamespaces() {
        const string source = @"
using SafeConverter;
public enum ImportColor { Red = 1, Green = 2 }";
        var ( generated, errors ) = Run( source );
        Assert.Empty( errors );
        Assert.Contains( "using System.Buffers.Text;", generated );
        Assert.Contains( "using System.Globalization;", generated );
        Assert.Contains( "NumberStyles.Integer", generated );
        Assert.Contains( "CultureInfo.InvariantCulture", generated );
        Assert.Contains( "Utf8Parser.TryParse", generated );
        Assert.DoesNotContain( "global::System.Buffers.Text", generated );
        Assert.DoesNotContain( "global::System.Globalization", generated );
    }

    /// <summary>
    /// 测试命名冲突 - 两个命名空间下同名枚举同时解析,生成代码不产生歧义编译错误
    /// </summary>
    [Fact]
    public void SameNamedEnums_InDifferentNamespaces_Compile() {
        const string source = @"
using SafeConverter;
using SafeConverter.Enums;
namespace A { public enum Sample { One = 1 } }
namespace B { public enum Sample { Two = 2 } }
public static class Entry {
    public static void Run() {
        EnumParser.TryParse( ""One"", out A.Sample a );
        EnumParser.TryParse( ""Two"", out B.Sample b );
    }
}";
        var ( generated, errors ) = Run( source );
        Assert.Empty( errors );
        Assert.Contains( "Sample", generated );
    }

    /// <summary>
    /// 测试命名冲突 - 枚举名与 BCL 类型同名,生成代码不与框架导入冲突
    /// </summary>
    [Fact]
    public void EnumNamedLikeBclTypes_Compile() {
        const string source = @"
using SafeConverter;
using SafeConverter.Enums;
namespace Conflicts {
    public enum Guid { One = 1 }
    public enum String { Two = 2 }
}
public static class Entry {
    public static void Run() {
        EnumParser.TryParse( ""One"", out Conflicts.Guid a );
        EnumParser.TryParse( ""Two"", out Conflicts.String b );
    }
}";
        var ( generated, errors ) = Run( source );
        Assert.Empty( errors );
        Assert.Contains( "Guid", generated );
    }

    /// <summary>
    /// 测试命名冲突 - 枚举名与产物命名空间链内已有类型同名,须按 global:: 限定发射
    /// </summary>
    [Fact]
    public void EnumShadowedByGeneratedNamespaceChain_Compile() {
        const string source = @"
using SafeConverter;
using SafeConverter.Enums;
namespace UserNs { public enum EnumParser { One = 1 } }
public static class Entry {
    public static void Run() {
        EnumParser.TryParse( ""One"", out UserNs.EnumParser a );
    }
}";
        var ( generated, errors ) = Run( source );
        Assert.Empty( errors );
        Assert.Contains( "global::UserNs.EnumParser", generated );
    }
}
