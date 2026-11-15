using System;
using BenchmarkDotNet.Attributes;
using SafeConverter;
using SafeConverter.Enums;

namespace SafeConverterBenchmarks;

/// <summary>
/// 解析管线对比:现状(名称先行)、值先行(先转 Int128 再转实例)、首字符分派
/// 20 成员定长名称枚举,首尾成员与名称/值文本全组合
/// </summary>
[MemoryDiagnoser]
[BenchmarkCategory( "parse-pipeline" )]
public class ParsePipelineBenchmarks {
    private static string NameFirst = "Member01";
    private static string NameLast = "Member20";
    private static string ValueFirst = "1";
    private static string ValueLast = "20";
    private static int IntFirst = 1;

    #region 现状:名称先行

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

    #region 首字符分派:数字/负号走值,其余走名称表

    [Benchmark]
    public bool C_Name_First() {
        return DispatchPipeline( NameFirst.AsSpan() );
    }

    [Benchmark]
    public bool C_Name_Last() {
        return DispatchPipeline( NameLast.AsSpan() );
    }

    [Benchmark]
    public bool C_Value_First() {
        return DispatchPipeline( ValueFirst.AsSpan() );
    }

    [Benchmark]
    public bool C_Value_Last() {
        return DispatchPipeline( ValueLast.AsSpan() );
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
    public bool S1_NameProbe_Waste() {
        var resolver = EnumResolvers<ProbeTwenty>.Resolver;
        return resolver.TryParseByName( ValueFirst.AsSpan(), out _ );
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
        return EnumResolvers<ProbeTwenty>.Resolver.TryGetInstance( IntFirst, out _ );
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
    /// 值先行管线:TryParseValue 转 Int128,TryGetInstance 校验并转实例
    /// </summary>
    private static bool ValueFirstPipeline( ReadOnlySpan<char> value ) {
        var resolver = EnumResolvers<ProbeTwenty>.Resolver;
        return resolver.TryParseValue( value, out Int128 raw ) && resolver.TryGetInstance( raw, out _ );
    }

    /// <summary>
    /// 分派管线:首字符为数字或负号走 Int128 直解,其余走名称表直达实例
    /// </summary>
    private static bool DispatchPipeline( ReadOnlySpan<char> value ) {
        var resolver = EnumResolvers<ProbeTwenty>.Resolver;
        char first = value[0];
        if( ( first >= '0' && first <= '9' ) || first == '-' ) {
            if( Int128.TryParse( value, out Int128 raw ) )
                return resolver.TryGetInstance( raw, out _ );
        }
        return resolver.TryParseByName( value, out _ );
    }
}
