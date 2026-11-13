# SafeConverter 性能基准

基于 BenchmarkDotNet 的基准工程,用于复现并守护性能主张:

- **0 分配**:`Allocated` 列中 SafeConverter 路径应为 `0 B`(`ToList` 等返回集合的 API 除外);
- **失败路径收益**:脏数据下与 `System.Convert` + `try/catch` 对照;
- **诚实对照**:成功路径与 BCL 专用 API 同输入对比,比值即语义(容错、泛型分发、窄化检查)的成本;
- **回归护栏**:优化前后在同一机器跑同一组基准,以 `Mean`/`Allocated` 变化判断是否回退。

当前规模:**23 个基准类、864 个基准方法、200 个 `BenchmarkCategory`**。数值、布尔、字符、日期时间、Guid、枚举、可空目标、object 分发、二进制读写、集合与全部公开辅助类均有独立基准。

## 运行

```bash
# 全量(必须 Release,Debug 数字无意义)
dotnet run -c Release --project benchmarks/SafeConverter.Benchmarks

# 快速模式:减少迭代次数,适合单类回归;全量仍需约 10~15 分钟
dotnet run -c Release --project benchmarks/SafeConverter.Benchmarks -- --job short

# 只跑某一类
dotnet run -c Release --project benchmarks/SafeConverter.Benchmarks -- --filter "*FailurePathBenchmarks*"

# 接线验证:每项只执行一次,约 20 秒,不产出有效性能数字
dotnet run -c Release --project benchmarks/SafeConverter.Benchmarks -- --job dry
```

报告默认输出到 `BenchmarkDotNet.Artifacts/results/`,包含 Markdown、CSV、HTML。用 `--artifacts <目录>` 可分离前后两次结果,例如本轮优化的前后对照保存在 `artifacts-before/results/` 与 `artifacts-after/results/`,数值类的最终复测保存在 `artifacts-final/results/`。

```bash
# 只跑新增的三个基准类,保持前后同口径
dotnet run -c Release --project benchmarks/SafeConverter.Benchmarks -- --job short --filter "*NumericTextBenchmarks*" "*DateTextBenchmarks*" "*PipelineBenchmarks*" --artifacts "benchmarks/artifacts-after"
```

## 场景矩阵

| 类别 | 基准 |
|---|---|
| `string->int` | `int.Parse` / `int.TryParse` / `System.Convert` / `SafeConvert`(string、span) |
| `object->int` | `System.Convert` / `SafeConvert`(装箱) |
| `int->int` | 直接返回 / `SafeConvert`(同型直返) |
| `long->byte` | 手写范围检查 / `SafeConvert.ToByte`(窄化) |
| `dirty-string` | `System.Convert` + try/catch / `SafeConvert` 默认值 / `OrNull` |
| `narrowing-overflow` | `System.Convert` + try/catch / `SafeConvert` / `OrNull` |
| `string->decimal`、`string->datetime`、`string->bool`、`string->guid` | BCL 对应 API / `SafeConvert` |
| `compact-datetime` | `TryParseExact` / `SafeConvert`(紧凑日期) |
| `byte[8]->long` | `BinaryPrimitives` / `BufferConvert.ReadInt64` |
| `enum->int`、`string->enum` | 直接强转 / `Enum.Parse` / `Enum.TryParse`(string、span) / `SafeConvert`(源生成器元数据) |
| `string->guid` | `Guid.Parse` / `Guid.TryParse`(string、span) / `Guid.TryParseExact("D")` / `SafeConvert`(string、span) |
| `guid-rotating` | 轮换 16 个 Guid 输入的同一组对照,排除固定输入被提前计算的影响 |
| `digits->int`、`digits->long` | BCL 解析 / `SafeConvert` / `CharSpanParser` / `ByteSpanParser` 同输入对照 |
| `tolerant->int` | 十六进制、小数截断、千分位、符号、引号包裹与首尾空白 |
| `multiple-dots` | 多点串失败路径(char 泛型、span、UTF-8) |
| `enum-variants` | 名称、忽略大小写、数值、Flags 组合、未定义值、UTF-8 |
| `compact-date-8`、`compact-datetime-14`、`iso-datetime` | BCL 精确/常规解析 / `SafeConvert` / 泛型入口 / UTF-8 |
| `unix-timestamp` | 秒与毫秒时间戳(char 与 UTF-8) |
| `dateonly`、`timeonly`、`timespan`、`duration-text`、`datetimeoffset` | BCL / `SafeConvert` / UTF-8 |
| `clean-char`、`clean-byte` | 干净输入、引号包裹与首尾空白 |
| `utf8-primitives` | UTF-8 文本到 bool / decimal / Guid / enum |
| `generic-vs-typed` | `To<T>(span)` 与专用 `ToX(span)` 对照 |
| `allocating-apis` | `ToList` / `ToGuidList` / `ToBase64` / `ToBytes` / `ToBytes(hex 文本)` / `TryWrite` 分配 |
| `nullable-targets` | `To<int?>` / `decimal?` / `TimeSpan?`(object、二进制 span),核对 0 B |
| `object-targets` | `object→long/double/bool/DateTime/Guid/TimeSpan` 与 BCL `Convert` 对照 |
| `flags-value` | Flags 数值组合与名称组合,覆盖 `IsDefinedValue` 掩码路径 |
| `utf8-enum` | UTF-8 枚举名称解析与 `Encoding.UTF8.GetChars` 基线对照,核对零转码收益 |

每个 `BenchmarkCategory` 内以 BCL 或手写实现为基线,`Ratio` 列即相对基线的倍数。

## 基线

历史基线数字与 2026-11-12 热路径优化前后对照见 [performance-optimization.md](../document/performance-optimization.md)。本工程不把数字写死在代码里,回归时以同机复跑的结果为准。

## 说明

- 输入为进程启动时构造的固定值,避免随机轮换带来的跨次抖动;也避免索引递增逻辑混入被测成本。
- `int→int`、装箱、窄化、enum→int、byte[]→long 这类廉价操作每次调用轮换 16 个样本(`OperationsPerInvoke`),避免 JIT 常量折叠/循环外提把耗时压成 0 ns。
- 所有 BCL 对照显式使用 `InvariantCulture`,与 SafeConverter 的文化语义对齐。
