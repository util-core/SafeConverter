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
    /// 忽略大小写后同名的成员只保留先声明者进入名称查找,值名称映射保持全部成员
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
        // 冲突名称组不进入长度分桶名称查找,由 BCL 回退解析
        Assert.DoesNotContain( "case 1:", generated );
    }

    /// <summary>
    /// 测试生成枚举解析器 - 名称解析改由生成期查找承担
    /// </summary>
    [Fact]
    public void TestGeneratedResolver_NameLookup() {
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
        Assert.Contains( "TryParseByName", generated );
        Assert.Contains( "switch( input.Length )", generated );
        Assert.Contains( "OrdinalIgnoreCase", generated );
        Assert.Contains( "Enum.TryParse", generated );

        // 大小写冲突:名称查找保留先声明者,值名称映射保持全部成员
        const string conflict = @"
using SafeConverter;
public enum LookupConflict { A = 1, a = 2 }";
        var ( conflictText, conflictErrors ) = Run( conflict );
        Assert.Empty( conflictErrors );
        Assert.Contains( "TryParseByName", conflictText );
        Assert.Contains( "1 => \"A\"", conflictText );
        Assert.Contains( "2 => \"a\"", conflictText );
        // 冲突名称组不进入长度分桶名称查找,由 BCL 回退解析
        Assert.DoesNotContain( "case 1:", conflictText );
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
        Assert.Contains( "IEnumUtf8NameLookup", generated );
        Assert.Contains( "TryParseByName", generated );
        Assert.Contains( "\"Green\"u8", generated );
        Assert.Contains( "EqualsAsciiIgnoreCase", generated );
    }

    /// <summary>
    /// 测试生成枚举解析器 - char 名称查找对外暴露独立接口
    /// </summary>
    [Fact]
    public void TestGeneratedResolver_NameLookupContract() {
        const string source = @"
using SafeConverter;
public enum ContractColor { Red = 1, Green = 2 }";
        var ( generated, errors ) = Run( source );
        Assert.Empty( errors );
        Assert.Contains( "IEnumNameLookup", generated );
        Assert.Contains( "public bool TryParseByName", generated );
    }
}
