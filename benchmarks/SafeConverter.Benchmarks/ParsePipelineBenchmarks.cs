using System;
using BenchmarkDotNet.Attributes;
using SafeConverter;
using SafeConverter.Enums;
using SafeConverter.Internal;

namespace SafeConverterBenchmarks;

/// <summary>
/// 解析管线对比:公开入口、值先行(TryParseValue 校验 + TryGetInstance)、BCL 基线
/// 20 成员业务状态枚举,名称长度不一,首尾成员与名称/值文本全组合
/// </summary>
[MemoryDiagnoser]
[BenchmarkCategory( "parse-pipeline" )]
public class ParsePipelineBenchmarks {
    private static string NameFirst = "New";
    private static string NameLast = "Closed";
    private static string ValueFirst = "1";
    private static string ValueLast = "20";
    private static int IntFirst = 1;
    private static ProbeTwenty _instance;

    #region 公开入口:EnumParser.TryParse

    [Benchmark]
    public bool A_Name_First() {
        return EnumParser.TryParse<ProbeTwenty>( NameFirst.AsSpan(), out _ );
    }

    [Benchmark]
    public bool A_Name_Last() {
        return EnumParser.TryParse<ProbeTwenty>( NameLast.AsSpan(), out _ );
    }

    [Benchmark]
    public bool A_Value_First() {
        return EnumParser.TryParse<ProbeTwenty>( ValueFirst.AsSpan(), out _ );
    }

    [Benchmark]
    public bool A_Value_Last() {
        return EnumParser.TryParse<ProbeTwenty>( ValueLast.AsSpan(), out _ );
    }

    #endregion

    #region 值先行:TryParseValue → Int128 → TryGetInstance

    [Benchmark]
    public bool B_Name_First() {
        return ValueFirstPipeline( NameFirst.AsSpan() );
    }

    [Benchmark]
    public bool B_Name_Last() {
        return ValueFirstPipeline( NameLast.AsSpan() );
    }

    [Benchmark]
    public bool B_Value_First() {
        return ValueFirstPipeline( ValueFirst.AsSpan() );
    }

    [Benchmark]
    public bool B_Value_Last() {
        return ValueFirstPipeline( ValueLast.AsSpan() );
    }

    #endregion

    #region BCL 基线:Enum.Parse / Enum.TryParse

    [Benchmark]
    public ProbeTwenty D_Bcl_Parse_Name_First() {
        return Enum.Parse<ProbeTwenty>( NameFirst.AsSpan() );
    }

    [Benchmark]
    public ProbeTwenty D_Bcl_Parse_Name_Last() {
        return Enum.Parse<ProbeTwenty>( NameLast.AsSpan() );
    }

    [Benchmark]
    public ProbeTwenty D_Bcl_Parse_Value_First() {
        return Enum.Parse<ProbeTwenty>( ValueFirst.AsSpan() );
    }

    [Benchmark]
    public ProbeTwenty D_Bcl_Parse_Value_Last() {
        return Enum.Parse<ProbeTwenty>( ValueLast.AsSpan() );
    }

    [Benchmark]
    public bool E_Bcl_TryParse_Name_First() {
        return Enum.TryParse<ProbeTwenty>( NameFirst.AsSpan(), out _ );
    }

    [Benchmark]
    public bool E_Bcl_TryParse_Name_Last() {
        return Enum.TryParse<ProbeTwenty>( NameLast.AsSpan(), out _ );
    }

    [Benchmark]
    public bool E_Bcl_TryParse_Value_First() {
        return Enum.TryParse<ProbeTwenty>( ValueFirst.AsSpan(), out _ );
    }

    [Benchmark]
    public bool E_Bcl_TryParse_Value_Last() {
        return Enum.TryParse<ProbeTwenty>( ValueLast.AsSpan(), out _ );
    }

    #endregion

    #region 分段解剖:value 路径逐段成本

    [Benchmark]
    public int S0_Clean() {
        return SpanCleaner.Clean( ValueFirst.AsSpan() ).Length;
    }

    [Benchmark]
    public bool S1_TryParseValue_Name() {
        return EnumResolvers<ProbeTwenty>.Resolver.TryParseValue( NameFirst.AsSpan(), out Int128 _ );
    }

    [Benchmark]
    public bool S2_TryParseValue() {
        var resolver = EnumResolvers<ProbeTwenty>.Resolver;
        return resolver.TryParseValue( ValueFirst.AsSpan(), out Int128 _ );
    }

    [Benchmark]
    public bool S3_IsDefined() {
        var resolver = EnumResolvers<ProbeTwenty>.Resolver;
        return resolver.IsDefined( IntFirst );
    }

    [Benchmark]
    public bool S4_TryGetInstance() {
        return EnumResolvers<ProbeTwenty>.Resolver.TryGetInstance( IntFirst, out _instance );
    }

    [Benchmark]
    public ProbeTwenty S5_Bcl_Parse() {
        return Enum.Parse<ProbeTwenty>( ValueFirst.AsSpan() );
    }

    [Benchmark]
    public bool S6_Bcl_TryParse() {
        return Enum.TryParse<ProbeTwenty>( ValueFirst.AsSpan(), out _ );
    }

    #endregion

    /// <summary>
    /// 值先行管线:TryParseValue 解析,TryGetInstance 校验并转换
    /// </summary>
    private static bool ValueFirstPipeline( ReadOnlySpan<char> value ) {
        var resolver = EnumResolvers<ProbeTwenty>.Resolver;
        return resolver.TryParseValue( value, out Int128 parsed ) && resolver.TryGetInstance( parsed, out _instance );
    }
}
