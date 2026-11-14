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
/// 枚举元数据生成器单元测试:直接以 Roslyn 驱动生成器,验证收集、忽略与产物内容
/// </summary>
public class EnumMetaGeneratorTest {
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
        references.Add( MetadataReference.CreateFromFile( typeof( IEnumMeta ).Assembly.Location ) );
        var compilation = CSharpCompilation.Create(
            "GeneratorTests",
            new[] { tree },
            references,
            new CSharpCompilationOptions( OutputKind.DynamicallyLinkedLibrary ) );
        GeneratorDriver driver = CSharpGeneratorDriver.Create( new EnumMetaGenerator() );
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
    /// long 最小值与最大值参与 DefinedMask 时仍必须生成可编译代码
    /// </summary>
    [Fact]
    public void LongMinMaxEnum_DefinedMaskCompiles() {
        const string source = @"
using SafeConverter;
public enum BigRange : long {
    Min = long.MinValue,
    Max = long.MaxValue
}";
        var (generated, errors) = Run( source );
        Assert.Empty( errors );
        Assert.Contains( "DefinedMask =>", generated );
    }

    /// <summary>
    /// Flags 特性必须传递到生成元数据
    /// </summary>
    [Fact]
    public void FlagsEnum_MarksIsFlags() {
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
        Assert.Contains( "IsFlags => true", generated );
    }

    /// <summary>
    /// 非 Flags 枚举标记为 false
    /// </summary>
    [Fact]
    public void NonFlagsEnum_MarksIsFlagsFalse() {
        const string source = @"
using SafeConverter;
public enum Plain : byte {
    One = 1,
    Two = 2
}";
        var (generated, errors) = Run( source );
        Assert.Empty( errors );
        Assert.Contains( "IsFlags => false", generated );
        Assert.Contains( "typeof( byte )", generated );
    }

    /// <summary>
    /// 程序集级忽略特性必须跳过匹配枚举
    /// </summary>
    [Fact]
    public void IgnoredEnum_IsSkipped() {
        const string source = @"
using SafeConverter;
[assembly: IgnoreEnumMeta( typeof( Secret ) )]
public enum Secret { A = 1 }
public enum Visible { B = 2 }";
        var (generated, errors) = Run( source );
        Assert.Empty( errors );
        Assert.DoesNotContain( "SecretEnumMeta", generated );
        Assert.Contains( "VisibleEnumMeta", generated );
    }

    /// <summary>
    /// 元数据字典必须惰性构建,且生成 Flags 掩码常量,降低模块初始化成本
    /// </summary>
    [Fact]
    public void GeneratedMeta_UsesLazyDictionariesAndDefinedMask() {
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
        Assert.Contains( "System.Lazy<", generated );
        Assert.Contains( "NameToValueMap => _nameToValue.Value", generated );
        Assert.Contains( "ValueToNameMap => _valueToName.Value", generated );
        Assert.Contains( "ValueToDescriptionMap => _valueToDescription.Value", generated );
        Assert.Contains( "DefinedMask =>", generated );
        Assert.DoesNotContain( "NameToValueMap { get; } = new", generated );
    }

    /// <summary>
    /// 显式调用点收集:方法参数/返回值中的外部枚举无 [EnumParse] 时,由程序集扫描兜底
    /// </summary>
    [Fact]
    public void EnumUsedInMembers_IsCollected() {
        const string source = @"
using System;
using SafeConverter;
public class Holder {
    public DayOfWeek Value { get; set; }
}";
        var (generated, errors) = Run( source );
        Assert.Empty( errors );
        Assert.Contains( "DayOfWeekEnumMeta", generated );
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
        Assert.DoesNotContain( "HiddenEnumMeta", generated );
        Assert.Contains( "VisibleEnumMeta", generated );
    }

    /// <summary>
    /// 忽略大小写后同名的成员只保留先声明者,避免元数据被覆盖
    /// </summary>
    [Fact]
    public void TestCaseInsensitiveNameConflict_KeepsFirstMember() {
        const string source = @"
using SafeConverter;
public enum CaseEnum { A = 1, a = 2 }";
        var (generated, errors) = Run( source );
        Assert.Empty( errors );
        Assert.Contains( "[\"A\"] = 1", generated );
        Assert.DoesNotContain( "[\"a\"] = 2", generated );
    }

    /// <summary>
    /// 测试生成枚举元数据 - 名称解析改由生成期查表承担
    /// </summary>
    [Fact]
    public void TestGeneratedMeta_NameLookup() {
        // 常规枚举:按长度分桶与忽略大小写比较,数值与组合输入仍回退 BCL
        const string color = @"
using SafeConverter;
public enum LookupColor {
    Red = 1,
    Green = 2,
    Blue = 3
}";
        var ( generated, errors ) = Run( color );
        Assert.Empty( errors );
        Assert.Contains( "TryParseName", generated );
        Assert.Contains( "switch( input.Length )", generated );
        Assert.Contains( "OrdinalIgnoreCase", generated );
        Assert.Contains( "Enum.TryParse", generated );

        // 大小写冲突:查表成员集合与名称映射一致,保留先声明者
        const string conflict = @"
using SafeConverter;
public enum LookupConflict { A = 1, a = 2 }";
        var ( conflictText, conflictErrors ) = Run( conflict );
        Assert.Empty( conflictErrors );
        Assert.Contains( "TryParseName", conflictText );
        Assert.Contains( "[\"A\"] = 1", conflictText );
        Assert.DoesNotContain( "[\"a\"] = 2", conflictText );
    }

    /// <summary>
    /// 测试生成枚举元数据 - UTF-8 名称查表与两份强类型实现
    /// </summary>
    [Fact]
    public void TestGeneratedMeta_Utf8NameLookup() {
        const string source = @"
using SafeConverter;
public enum Utf8LookupColor { Red = 1, Green = 2 }";
        var ( generated, errors ) = Run( source );
        Assert.Empty( errors );
        Assert.Contains( "IUtf8EnumMeta", generated );
        Assert.Contains( "TryParseName", generated );
        Assert.Contains( "\"Green\"u8", generated );
        Assert.Contains( "EqualsAsciiIgnoreCase", generated );
    }

    /// <summary>
    /// 测试生成枚举元数据 - char 名称查表对外暴露独立契约
    /// </summary>
    [Fact]
    public void TestGeneratedMeta_NameLookupContract() {
        const string source = @"
using SafeConverter;
public enum ContractColor { Red = 1, Green = 2 }";
        var ( generated, errors ) = Run( source );
        Assert.Empty( errors );
        Assert.Contains( "INameEnumMeta", generated );
        Assert.Contains( "public bool TryParseName", generated );
    }
}
