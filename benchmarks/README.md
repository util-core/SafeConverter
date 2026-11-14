# SafeConverter 性能基准

基于 BenchmarkDotNet 的基准工程,用于复现并守护性能主张:

- **0 分配**:`Allocated` 列中 SafeConverter 路径应为 `0 B`(`ToList` 等返回集合的 API 除外);
- **失败路径收益**:脏数据下与 `System.Convert` + `try/catch` 对照;
- **诚实对照**:成功路径与 BCL 专用 API 同输入对比,比值即语义(容错、泛型分发、窄化检查)的成本;
- **回归护栏**:优化前后在同一机器跑同一组基准,以 `Mean`/`Allocated` 变化判断是否回退。

当前规模:**23 个基准类、865 个基准方法、200 个 `BenchmarkCategory`**。数值、布尔、字符、日期时间、Guid、枚举、可空目标、object 分发、二进制读写、集合与全部公开辅助类均有独立基准。

## 运行

```bash
# 全量(必须 Release,Debug 数字无意义);默认 job 预计 1.5 小时以上
dotnet run -c Release --project benchmarks/SafeConverter.Benchmarks

# 快速模式:减少迭代次数,适合日常回归;全量预计 30~50 分钟
dotnet run -c Release --project benchmarks/SafeConverter.Benchmarks -- --job short

# 只跑全类型覆盖主矩阵(14 个 *CoverageBenchmarks 类)
dotnet run -c Release --project benchmarks/SafeConverter.Benchmarks -- --job short --filter "*CoverageBenchmarks*"

# 只跑某一类
dotnet run -c Release --project benchmarks/SafeConverter.Benchmarks -- --filter "*HelperCoverageBenchmarks*"

# 查看全部基准清单,不执行
dotnet run -c Release --project benchmarks/SafeConverter.Benchmarks -- --list flat

# 接线验证:每项只执行一次,约 4~5 分钟,不产出有效性能数字
dotnet run -c Release --project benchmarks/SafeConverter.Benchmarks -- --job dry
```

报告默认输出到 `BenchmarkDotNet.Artifacts/results/`,包含 Markdown、CSV、HTML。用 `--artifacts <目录>` 可分离前后两次结果,例如本轮优化的前后对照保存在 `artifacts-before/results/` 与 `artifacts-after/results/`,数值类的最终复测保存在 `artifacts-final/results/`。

```bash
# 只跑新增的三个基准类,保持前后同口径
dotnet run -c Release --project benchmarks/SafeConverter.Benchmarks -- --job short --filter "*NumericTextBenchmarks*" "*DateTextBenchmarks*" "*PipelineBenchmarks*" --artifacts "benchmarks/artifacts-after"
```

