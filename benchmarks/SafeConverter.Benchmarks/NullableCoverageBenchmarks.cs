using System;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// 可空目标全类型矩阵:typed OrNull、泛型 T? 的 span 与 object 入口、以及失败路径。
/// 成功/失败统一返回 HasValue,避免 Nullable 装箱干扰分配列。
/// </summary>
[MemoryDiagnoser]
[GroupBenchmarksBy( BenchmarkLogicalGroupRule.ByCategory )]
[CategoriesColumn]
public class NullableCoverageBenchmarks {

    #region int

    [BenchmarkCategory( "nullable-int" )]
    [Benchmark]
    public bool TryTo_Int_Nullable_Object() {
        return SafeConvert.TryTo<int?>( CoverageInputs.BoxedIntText, out _ );
    }

    #endregion

    #region DateTime

    [BenchmarkCategory( "nullable-datetime" )]
    [Benchmark]
    public bool TryTo_DateTime_Nullable_Object() {
        return SafeConvert.TryTo<DateTime?>( CoverageInputs.BoxedDateTimeText, out _ );
    }

    #endregion

    #region nullable enum

    [BenchmarkCategory( "nullable-enum" )]
    [Benchmark]
    public bool TryTo_Enum_Nullable_Object() {
        return SafeConvert.TryTo<ProbeColor?>( CoverageInputs.BoxedEnumText, out _ );
    }

    #endregion

    #region Guid

    [BenchmarkCategory( "nullable-guid" )]
    [Benchmark]
    public bool TryTo_Guid_Nullable_Object() {
        return SafeConvert.TryTo<Guid?>( CoverageInputs.BoxedGuidText, out _ );
    }

    #endregion
}
