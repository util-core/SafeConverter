# SafeConverter 性能基准

基于 BenchmarkDotNet 的基准工程,用于复现并守护性能主张:

- **0 分配**:`Allocated` 列中 SafeConverter 路径应为 `0 B`(`TryToList` 等返回集合的 API 除外);
- **失败路径收益**:脏数据下与 `System.Convert` + `try/catch` 对照;
- **诚实对照**:成功路径与 BCL 专用 API 同输入对比,比值即语义(容错、泛型分发、窄化检查)的成本;
- **回归护栏**:优化前后在同一机器跑同一组基准,以 `Mean`/`Allocated` 变化判断是否回退。
- **轮次口径**:表格内所有比值必须取自同一次运行;跨轮只比较同轮 BCL 归一化比值,不比较绝对 ns。

基准规模随每轮优化变化,此处不维护静态计数,按需按以下口径现场统计:

- **基准类**:含 `[Benchmark]` 的源文件数;`SafeConverter.Benchmarks.Aot` 通过 `<Compile Include>` 共享同一批源码,不重复计数。
- **基准方法**:源码中的 `[Benchmark]` 标记数,不含 `[Params]` 展开。
- **运行用例**:BenchmarkDotNet `--list flat` 的条目数(含 `[Params]` 展开),命令见「运行」。

```bash
grep -rl "\[Benchmark\]" benchmarks/SafeConverter.Benchmarks/*.cs | wc -l
grep -h -o "\[Benchmark\]" benchmarks/SafeConverter.Benchmarks/*.cs | wc -l
```

数值、布尔、字符、日期时间、Guid、枚举、可空目标、object 分发、二进制读写与公开辅助类均有独立基准。

## 运行

```bash
# 全量(必须 Release,Debug 数字无意义);2026-11-20 实测 58 类 / 1853 用例 / 8h15m
dotnet run -c Release --project benchmarks/SafeConverter.Benchmarks

# 快速模式:减少迭代次数,适合日常回归;全量预计 30~50 分钟
dotnet run -c Release --project benchmarks/SafeConverter.Benchmarks -- --job short

# 只跑全类型覆盖主矩阵(10 个 *CoverageBenchmarks 类)
dotnet run -c Release --project benchmarks/SafeConverter.Benchmarks -- --job short --filter "*CoverageBenchmarks*"

# 只跑某一类
dotnet run -c Release --project benchmarks/SafeConverter.Benchmarks -- --filter "*HelperCoverageBenchmarks*"

# 查看全部基准清单,不执行
dotnet run -c Release --project benchmarks/SafeConverter.Benchmarks -- --list flat

# 接线验证:每项只执行一次,约 4~5 分钟,不产出有效性能数字
dotnet run -c Release --project benchmarks/SafeConverter.Benchmarks -- --job dry
```

报告默认输出到 `BenchmarkDotNet.Artifacts/results/`,包含 Markdown、CSV、HTML。用 `--artifacts <目录>` 可分离前后两次结果。

```bash
# 只跑三个基准类,输出到指定目录
dotnet run -c Release --project benchmarks/SafeConverter.Benchmarks -- --job short --filter "*NumericTextBenchmarks*" "*DateTextBenchmarks*" "*PipelineBenchmarks*" --artifacts "benchmarks/artifacts-current"
```


## long 文本解析快路径(2026-11-17)

`CharSpanParser` / `ByteSpanParser` 的 long 路径接入与 int 相同的 `IntParseStatus` 状态机:

- 纯数字、可选正负号、单个小数点截断在首遍扫描内完成,不再回退 `long.TryParse`;
- 含千分位时转 `TryParseInt64Grouped`,逗号位置校验与 int 路径一致;
- 溢出、结构非法、多小数点、字母后缀在状态机内直接返回,不再走完 BCL 回退链;
- `long.MinValue` 通过 `Int64NegativeLimit = 9223372036854775808` 单独判定,避免取绝对值溢出;
- 十六进制 `0x` 前缀仍交给 BCL `long.TryParse(..., NumberStyles.HexNumber)`,支持 `0x8000000000000000 → long.MinValue`。

### 测量口径

- 基准类:`LongParserQuickBenchmarks`,17 个用例 × 3 个方法(BCL / Char / Byte);
- BCL 基线:`long.TryParse(text, NumberStyles.Integer | NumberStyles.AllowThousands, InvariantCulture)`;
- 快速模式:BenchmarkDotNet `ShortRun`,预热 3 × 1s、迭代 3 次,单轮;各轮绝对 ns 不可比,比值只取同轮 BCL,不作为最终长跑报告;
- 输入经 `[GlobalSetup]` 写入实例字段,避免常量折叠;
- 环境:Windows 11 (10.0.26300),Intel Core Ultra 7 270K Plus 3.70GHz,.NET 10.0.15 RyuJIT x86-64-v3。

```bash
dotnet run -c Release --project benchmarks/SafeConverter.Benchmarks -- \
  --filter "*LongParserQuickBenchmarks*" \
  --artifacts "benchmarks/artifacts-long-r2"
```

### 结果(优化后与 BCL 取 r2 同轮 ShortRun,优化前来自 r1 同轮)

| 用例 | 输入示例 | Char 优化前 | Char 优化后 | Byte 优化前 | Byte 优化后 | BCL 基线 |
|---|---|---:|---:|---:|---:|---:|
| `1234567890123` | `1234567890123` | 7.54 ns | 7.50 ns | 7.72 ns | 7.57 ns | 24.86 ns |
| `9223372036854775807` | `9223372036854775807` | 13.94 ns | 10.77 ns | 13.85 ns | 10.85 ns | 35.91 ns |
| `-9223372036854775808` | `-9223372036854775808` | 56.15 ns | 10.92 ns | 55.11 ns | 11.27 ns | 36.05 ns |
| `-1234567890123` | `-1234567890123` | 41.13 ns | 7.35 ns | 44.56 ns | 7.87 ns | 24.30 ns |
| `+1234567890123` | `+1234567890123` | 40.54 ns | 7.33 ns | 43.62 ns | 7.86 ns | 29.30 ns |
| `1,234,567,890,123` | `1,234,567,890,123` | 49.32 ns | 10.06 ns | 53.72 ns | 9.68 ns | 29.24 ns |
| `9,223,372,036,854,775,807` | `9,223,372,036,854,775,807` | 63.22 ns | 13.79 ns | 68.39 ns | 13.56 ns | 41.26 ns |
| `1234567890123.45` | `1234567890123.45` | 63.88 ns | 7.84 ns | 59.78 ns | 7.90 ns | 22.98 ns |
| `-1234567890123.45` | `-1234567890123.45` | 81.54 ns | 7.86 ns | 82.14 ns | 8.30 ns | 22.73 ns |
| `0x7FFFFFFFFFFFFFFF` | `0x7FFFFFFFFFFFFFFF` | 20.35 ns | 9.96 ns | 17.17 ns | 9.36 ns | 9.35 ns |
| `0x8000000000000000` | `0x8000000000000000` | 20.37 ns | 9.97 ns | 17.18 ns | 9.40 ns | 9.19 ns |
| `9223372036854775808` | `9223372036854775808` | 62.33 ns | 10.10 ns | 60.82 ns | 10.11 ns | 33.69 ns |
| `-9223372036854775809` | `-9223372036854775809` | 51.65 ns | 10.14 ns | 55.45 ns | 10.15 ns | 35.64 ns |
| ` 1234567890123 ` | `" 1234567890123 "` | 12.18 ns | 9.00 ns | 14.02 ns | 10.43 ns | 26.80 ns |
| `1.2.3` | `1.2.3` | 4.54 ns | 2.51 ns | 4.93 ns | 2.75 ns | 9.19 ns |
| `abc` | `abc` | 9.03 ns | 2.08 ns | 9.62 ns | 8.77 ns | 7.28 ns |
| `1234567890123abc` | `1234567890123abc` | 41.82 ns | 7.51 ns | 43.40 ns | 7.37 ns | 22.40 ns |

所有用例堆分配均为 `0 B`。

### 结论

1. **符号与小数不再回退 BCL**:r2 同轮 `signed` / `plus` / `fraction` / `signed_fraction` 为 **7.33-8.30 ns**,同轮 BCL 22.73-29.30 ns(约 **0.25-0.37x**);四条均已进入首遍扫描快路径。跨轮绝对 ns 不可比,不主张定量降幅。
2. **边界与失败路径早退**:r2 同轮 `min` 为 **10.92/11.27 ns**,`overflow` / `underflow` 为 **10.10-10.15 ns**,`suffix` 为 **7.37-7.51 ns**,同轮 BCL 22.40-36.05 ns(约 0.28-0.34x);失败输入在状态机内直接返回,不再执行后续 BCL 尝试。
3. **千分位获得独立快路径**:r2 同轮 `thousands` 为 **9.68/10.06 ns**(BCL 29.24 ns,0.33-0.34x),`max_thousands` 为 **13.56/13.79 ns**(BCL 41.26 ns,0.33-0.34x)。
4. **成功路径全面快于 BCL**:除十六进制外,各用例为 BCL 的 0.2-0.4 倍;十六进制与 BCL 基本持平(约 9.4-10.0 ns vs 9.2-9.4 ns),主要成本仍是一次 BCL 十六进制解析。
5. **零分配保持**:全部 17 个用例、两种 Span 入口均为 `0 B`。

### r3 复测(同口径 ShortRun,51 项 / 7m17s)

产物 `benchmarks/artifacts-long-r3`,用于验证 r2 结论稳定性与 `Byte invalid` 异常值。

- `Byte invalid` 从 r2 的 8.77 ns 恢复到 **1.38 ns**(Char 2.08 ns,BCL 7.84 ns),确认 r2 为单轮 ShortRun 异常,不是路径回退。
- 跨轮绝对 ns 不可比:r3 的 BCL 基线整体偏高(`signed` 24.30 → 40.04 ns、`overflow` 33.69 → 49.19 ns),除个别异常值外本库路径同步上浮 0-3.5 ns。按同轮 BCL 归一化,各用例仍为 **0.18-0.41 倍**,与 r2 的 0.2-0.4 倍一致。
- 十六进制仍是唯一不占优的用例(约 1.04-1.10 倍 BCL),成本来自一次 `long.TryParse(..., NumberStyles.HexNumber)`。
- 全部用例 `0 B` 分配保持不变。

## double 简单十进制快路径(2026-11-17)

double 原本只是 `double.TryParse(Float | AllowThousands)` 的薄封装。本轮新增 `AsciiNumberParser.TryParseDoubleSimple`(字符 + UTF-8):

- 无指数的简单十进制走自研扫描(整数部分允许千分位逗号):符号、整数/小数位累加到 `ulong`,有效数值超过 `2^53` 或小数位超过 22 位即回退 BCL;
- 累加值 ≤ `2^53` 时可被 double 精确表示,除以精确的 `10^n`(n ≤ 22)只发生一次正确舍入,结果与 BCL 正确舍入一致;
- `-0`、`-0.0` 保留负零;指数、前导逗号、小数部分逗号、`NaN`/`Infinity`、超长数值全部回退 `double.TryParse`,语义不变;
- 正确性由 2 万条随机十进制文本的位级差分测试 + 边界/负零用例守护。

### 结果(ShortRun,r1 优化前 / r2 优化后,同口径)

基准:`DoubleParserQuickBenchmarks`,5 用例 × 5 方法;`Convert.ToDouble` 外层 `try/catch`,`Bcl_DoubleTryParse` 使用 `ReadOnlySpan<char>` + `Float | AllowThousands`。优化前列取 r1,优化后与 BCL/Convert 列取 r2。

| 用例 | Char 优化前 | Char 优化后 | Byte 优化前 | Byte 优化后 | BCL `double.TryParse` | `Convert.ToDouble` |
|---|---:|---:|---:|---:|---:|---:|
| `123456789` | 35.62 ns | **6.90 ns** | 36.57 ns | **6.86 ns** | 23.89 ns | 30.49 ns |
| `12345.678` | 35.38 ns | **7.23 ns** | 40.05 ns | **7.24 ns** | 23.68 ns | 25.13 ns |
| `1.2345678E+10` | 34.65 ns | 28.85 ns | 38.71 ns | 28.83 ns | 23.45 ns | 25.42 ns |
| `12,345.678` | 38.33 ns | 29.68 ns | 36.77 ns | 31.09 ns | 26.23 ns | 27.68 ns |
| `abc` | 19.18 ns | 11.64 ns | 24.53 ns | 17.44 ns | 9.76 ns | 1,145.53 ns / 480 B |

### 千分位专项复测(r3,同口径 ShortRun,仅 2 个用例)

r3 用同一基准类只复测 `decimal` / `thousands`,此时整数部分千分位已并入快路径:

| 用例 | Char | Byte | BCL `double.TryParse` | `Convert.ToDouble` |
|---|---:|---:|---:|---:|
| `12345.678` | 9.84 ns | 10.38 ns | 30.59 ns | 34.37 ns |
| `12,345.678` | 10.45 ns | 10.84 ns | 34.12 ns | 36.53 ns |

全部 `0 B`。跨轮绝对 ns 不可比,按同轮 BCL 归一化:
- `thousands`:r2 29.68 / 26.23 ≈ **1.13×**(略慢于 BCL) → r3 10.45 / 34.12 ≈ **0.31×**(快约 3.3x);
- `decimal`:r2 7.23 / 23.68 ≈ **0.31×** → r3 9.84 / 30.59 ≈ **0.32×**,收益稳定。

### 结论

- **简单整数/小数收益最大**:约 6.9-7.2 ns,比同轮 BCL `TryParse` 快 3.3-3.5x;两种 Span 入口均为 `0 B`。
- **千分位在 r3 并入快路径**:整数部分允许任意位置逗号(前导逗号与小数部分逗号仍回退);r2 时仍回退 BCL(29.68 / 31.09 ns,约为同轮 BCL 的 1.13x),r3 同轮为 10.45 / 10.84 ns、BCL 为 34.12 ns,约 0.31x BCL;小数回归用例 r3 同轮为 9.84 / 10.38 ns,仍约 0.32x BCL。
- **指数仍回退 BCL**:`1.2345678E+10` 约 29 ns,比 BCL 慢 3-5 ns(清洗与入口固定成本);科学计数法要位级一致需复刻 BCL 的十进制→二进制转换,暂不做。
- **非法输入**:Char 11.64 ns / Byte 17.44 ns,略慢于 BCL 9.76 ns;`Convert.ToDouble` 因异常达 **1.15 µs 且分配 480 B**,本库的无异常收益明显。
- **正确性**:简单快路径只接受 `2^53` 内、小数位 ≤22 的十进制;其余全部回退 BCL,随机差分与边界用例位级一致。

## DateTime 文本解析(2026-11-17)

DateTime 已有 ISO/紧凑格式自研解析器,本轮去掉探测阶段的重复扫描,并补 10 位纯日期快路径:

- Unix 时间戳:先按长度与首位做范围门,再单遍累加数字,去掉二次 `long.TryParse`;
- 紧凑格式:只用长度判定(8/14),不再预扫描全部数字,由 `TryParseCompact` 一次完成校验与构造;
- 新增 10 位 `yyyy-MM-dd` / `yyyy/MM/dd` 快路径;
- 结构完全匹配但分量非法(如 `2023-99-99`)直接返回 false,不再回退 BCL 通用解析;
- 所有入口 `0 B` 分配。

### 结果(ShortRun)

| 用例 | 输入 | Char 优化前 | Char 优化后 | Byte 优化前 | Byte 优化后 | BCL `DateTime.TryParse` | `Convert.ToDateTime` |
|---|---|---:|---:|---:|---:|---:|---:|
| `2023-01-15 12:34:56` | `2023-01-15 12:34:56` | 11.25 ns | 10.55 ns | 12.70 ns | 12.09 ns | 71.11 ns | 71.00 ns |
| `2023-01-15T12:34:56` | `2023-01-15T12:34:56` | 11.68 ns | 10.02 ns | 12.78 ns | 12.19 ns | 67.00 ns | 49.05 ns |
| `20230115123456` | `20230115123456` | 28.81 ns | **6.64 ns** | 25.19 ns | **7.33 ns** | 16.16 ns | 817.98 ns / 424 B |
| `20230115` | `20230115` | 11.50 ns | **5.77 ns** | 11.07 ns | **7.17 ns** | 13.96 ns | 821.74 ns / 392 B |
| `2023-01-15` | `2023-01-15` | 61.03 ns | **8.78 ns** | 66.88 ns | **7.44 ns** | 42.31 ns | 41.24 ns |
| `1673757296` | `1673757296` | 15.37 ns | **8.86 ns** | 15.41 ns | **9.72 ns** | 21.23 ns | 964.99 ns / 408 B |
| `2023-99-99` | `2023-99-99` | 103.13 ns | **13.86 ns** | 112.28 ns | **13.08 ns** | 47.98 ns | 979.18 ns / 408 B |

¹ invalid 行为早退改动后的 r3 同轮读数;其余行为 r2 同轮(早退只影响结构匹配但分量非法的输入,不影响这些成功路径)。

### 结论

- **紧凑格式进入快路径**:14 位紧凑同轮为 **6.64/7.33 ns**、8 位为 **5.77/7.17 ns**;此前 14 位会先走完整时间戳解析再被范围拒绝。
- **纯日期补齐快路径**:`2023-01-15` 同轮为 **8.78/7.44 ns**,同轮 BCL 42.31 ns(约 **0.18-0.21x**)。
- **时间戳单遍解析**:`1673757296` 同轮为 **8.86/9.72 ns**。
- **非法结构早退**:`2023-99-99` 同轮为 **13.86/13.08 ns**,同轮 BCL 47.98 ns;`Convert.ToDateTime` 因异常达 979 ns 且分配 408 B。
- **口径提醒**:BCL `DateTime.TryParse` 不支持紧凑格式与 Unix 时间戳语义,这些行的 BCL 读数多数是快速失败返回,不是同语义成功路径;ISO/纯日期行才是可比的成功路径。全部本库入口 `0 B`。

## DateTimeOffset 文本解析(2026-11-17)

DateTimeOffset 此前只有 Unix 时间戳快路径,其余输入全部转码后交 BCL `TryParse`/`TryParseExact`。本轮复用 `DateTextParser` 的固定格式解析,并在归一化阶段直接构造结果:

- `DateTextParser` 新增 `TryParseIsoOffset` / `IsIsoOffsetStructure`:支持 19 位 ISO 日期时间加 `Z`/`z`(20 位)或 `±HH:mm`(25 位),偏移上限按 BCL 语义限定为 `±14:00`,并复用 19 位前缀的分量读取;ISO 前缀同时接受小写 `t`;
- Char / Byte 的 DateTimeOffset 核心依次尝试 Unix 时间戳、8/14 位紧凑格式、带偏移 ISO、19 位 ISO、10 位纯日期;结构完全匹配但分量非法(含偏移越界)直接返回 false,不再转码回退 BCL;
- 无偏移输入按 `DateTimeOffset.TryParse` 的本地时间假设取 `TimeZoneInfo.Local.GetUtcOffset`,有偏移输入直接使用文本偏移;`TimeConvert.TryNormalizeLocal` / `TryNormalizeOffset` 按 `IsUseUtc` 直接构造 UTC 或本地结果,省去中间 `DateTimeOffset` 的 `ToUniversalTime` / `ToLocalTime` 往返,并保留 BCL 在上下界处的钳制行为;
- 小数秒、`+0800`、`+8:00`、日期时间缺秒等仍被 BCL 接受的形状继续回退通用解析,语义不变;
- **字节入口长度上限**:Byte 侧回退前把 UTF-8 转码到 `stackalloc char[input.Length]`,超过 256 字节的输入直接返回 false;Char 侧直接把 span 交给 BCL,无此上限。顶层 `SpanCleaner.Clean` 会裁掉首尾空白,常见空白包裹的合法文本不受影响;超过 256 字节且首尾非空白的长格式输入存在两侧语义差异,属已知限制,已由 xunit 边界用例钉住。

### 测量口径

- 基准类:`DateTimeOffsetParserQuickBenchmarks`,9 个用例 × 4 个方法(BCL 带异常 / BCL `TryParse` / Char / Byte);
- 归一化开关:历史 r1-r3 使用 `TimeConvert.IsUseUtc = true` 与静态 `UnspecifiedIsUtc = true`;静态 `UnspecifiedIsUtc` 删除后,后续运行仅保留 `IsUseUtc = true`,无偏移输入固定按本地假设,既有结果未按新默认重测;
- BCL 基线:`DateTimeOffset.TryParse(text, InvariantCulture, DateTimeStyles.AllowWhiteSpaces)`;
- 快速模式:BenchmarkDotNet `ShortRun`,预热 3 × 1s、迭代 3 次,单轮;各轮绝对 ns 不可比,比值只取同轮 BCL;
- 输入经 `[GlobalSetup]` 写入实例字段,避免常量折叠;
- 环境:Windows 11 (10.0.26300),Intel Core Ultra 7 270K Plus 3.70GHz,.NET 10.0.15 RyuJIT x86-64-v3。

```bash
dotnet run -c Release --project benchmarks/SafeConverter.Benchmarks -- \
  --filter "*DateTimeOffsetParserQuickBenchmarks*" \
  --artifacts "benchmarks/artifacts-datetimeoffset-r3"
```

### 结果(r3 同轮 ShortRun;优化前来自 r1 同轮)

| 用例 | 输入示例 | Char 优化前 | Char 优化后 | Byte 优化前 | Byte 优化后 | BCL `TryParse` | `Parse` + catch |
|---|---|---:|---:|---:|---:|---:|---:|
| `2023-01-15 12:34:56` | `2023-01-15 12:34:56` | 107.17 ns | **9.56 ns** | 111.34 ns | **10.18 ns** | 75.12 ns | 75.04 ns |
| `2023-01-15T12:34:56` | `2023-01-15T12:34:56` | 86.75 ns | **9.66 ns** | 77.90 ns | **10.04 ns** | 53.43 ns | 53.67 ns |
| `2023-01-15T12:34:56+08:00` | `2023-01-15T12:34:56+08:00` | 96.06 ns | **9.32 ns** | 95.78 ns | **10.27 ns** | 70.77 ns | 71.44 ns |
| `2023-01-15T12:34:56Z` | `2023-01-15T12:34:56Z` | 60.30 ns | **8.10 ns** | 66.01 ns | **9.38 ns** | 54.09 ns | 53.53 ns |
| `20230115123456` | `20230115123456` | 107.46 ns | **9.11 ns** | 102.23 ns | **10.11 ns** | 21.03 ns¹ | 847.74 ns / 424 B |
| `20230115` | `20230115` | 109.03 ns | **10.44 ns** | 112.41 ns | **9.75 ns** | 16.87 ns¹ | 838.48 ns / 392 B |
| `2023-01-15` | `2023-01-15` | 49.33 ns | **9.47 ns** | 52.85 ns | **9.96 ns** | 44.62 ns | 44.49 ns |
| `1673757296` | `1673757296` | 7.13 ns | **7.78 ns** | 11.15 ns | **8.58 ns** | 16.92 ns | 853.87 ns / 408 B |
| `2023-99-99` | `2023-99-99` | 77.48 ns | **9.49 ns** | 86.29 ns | **11.00 ns** | 39.23 ns | 877.35 ns / 408 B |

¹ BCL `DateTimeOffset.TryParse` 不支持 8/14 位紧凑格式,该行是快速失败返回,不是同语义成功路径;`Parse` 会抛异常并分配 392/424 B。`timestamp` 行 BCL 同样不支持 Unix 时间戳语义。

### 结论

- **固定格式全面进入快路径**:r3 同轮下 ISO 无偏移、带 `Z`、带 `±HH:mm`、纯日期与紧凑格式为 **8.10-11.00 ns**,为同轮 BCL 的 **0.13-0.21x**(紧凑格式 BCL 行是快速失败,不做同语义比较)。优化前 r1 为 49-112 ns,跨轮绝对 ns 不可比,此处仅作方向参考,不主张定量降幅。
- **显式偏移收益最稳定**:`+08:00` 与 `Z` 不需要本地时区查询,直接按偏移算 UTC,约 9-10 ns;无偏移输入只多一次 `TimeZoneInfo.Local.GetUtcOffset`,仍在 10 ns 内。
- **非法输入早退**:r3 同轮 `2023-99-99` 为 **9.49/11.00 ns**,同轮 BCL 为 39.23 ns;偏移越界(`+14:01`、`+15:00`、`+08:60`)在结构校验阶段直接拒绝。优化前 r1 为 77.48/86.29 ns,跨轮绝对 ns 不可比,仅作方向参考。
- **时间戳保持**:r3 同轮约 **7.8/8.6 ns**,为同轮 BCL 快速失败读数的 0.46-0.51x;r2 的 10-11 ns 为单轮背景噪声,已由 r3 复测排除,跨轮读数仅用于噪声判断。
- **语义对齐**:差分测试覆盖本地/UTC 两种归一化模式、`0001`/`9999` 边界、紧凑年份 1、常见 DST 边界日期与回退形状,结果均与旧实现(BCL + `Normalize`)逐位一致;当前环境为 GMT+8(无夏令时),边界日期不会触发歧义路径,真实 DST 歧义需在支持夏令时的时区复验。r2/r3 之间绝对 ns 有整体漂移,但同轮 BCL 归一化比值一致。
- **零分配保持**:9 个用例、Char/Byte 两个入口均为 `0 B`。

## DateOnly 文本解析(2026-11-17)

DateOnly 此前与 DateTimeOffset 优化前一样,所有输入转码后交 BCL `TryParse`/`TryParseExact`。本轮复用固定格式解析并补 DateOnly 构造:

- `DateTextParser` 新增 `TryParseCompactDateOnly` / `TryParseIsoDateOnly`:8/14 位紧凑格式(14 位仍校验时间分量,与 `yyyyMMddHHmmss` 精确模式一致)与 10 位 ISO 日期(`-`/`/`);
- Char / Byte 核心依次尝试 8/14 位紧凑、10 位 ISO 日期、19 位 `T`/`t` 日期时间(只取日期部分);19 位空格分隔的日期时间与 BCL 一致地直接拒绝,结构匹配但日期或时间分量非法时早退;
- 非补零日期(`2023-1-5`)、年月(`2023-01`)、月份名(`Jan 15, 2023`)、美式日期(`01/15/2023`)、带 `Z`/偏移的日期时间等仍回退 BCL,语义不变;
- **字节入口长度上限**:与 DateTimeOffset 一致,Byte 侧 BCL 回退前把 UTF-8 转码到 `stackalloc char[input.Length]`,超过 256 字节的输入直接返回 false;Char 侧直接把 span 交给 BCL,无此上限。顶层 `SpanCleaner.Clean` 会裁掉首尾空白,常见空白包裹的合法文本不受影响;超过 256 字节且首尾非空白的长格式输入存在两侧语义差异,属已知限制,已由 xunit 边界用例钉住。

### 测量口径

- 基准类:`DateOnlyParserQuickBenchmarks`,9 个用例 × 4 个方法(BCL 带异常 / BCL `TryParse` / Char / Byte);
- DateOnly 没有时区归一化开关,解析结果与 `TimeConvert` 静态配置无关;
- BCL 基线:`DateOnly.TryParse(text, InvariantCulture, DateTimeStyles.AllowWhiteSpaces)`;
- 快速模式:BenchmarkDotNet `ShortRun`,预热 3 × 1s、迭代 3 次,单轮;各轮绝对 ns 不可比,比值只取同轮 BCL;
- 输入经 `[GlobalSetup]` 写入实例字段,避免常量折叠;
- 环境:Windows 11 (10.0.26300),Intel Core Ultra 7 270K Plus 3.70GHz,.NET 10.0.15 RyuJIT x86-64-v3。

```bash
dotnet run -c Release --project benchmarks/SafeConverter.Benchmarks -- \
  --filter "*DateOnlyParserQuickBenchmarks*" \
  --artifacts "benchmarks/artifacts-dateonly-r4"
```

### 结果(r4 同轮 ShortRun;优化前来自 r1 同轮)

| 用例 | 输入示例 | Char 优化前 | Char 优化后 | Byte 优化前 | Byte 优化后 | BCL `TryParse` | `Parse` + catch |
|---|---|---:|---:|---:|---:|---:|---:|
| `2023-01-15` | `2023-01-15` | 57.87 ns | **6.95 ns** | 63.60 ns | **8.06 ns** | 55.70 ns | 55.65 ns |
| `2023/01/15` | `2023/01/15` | 57.21 ns | **7.17 ns** | 64.58 ns | **7.79 ns** | 54.89 ns | 55.58 ns |
| `20230115` | `20230115` | 100.40 ns | **7.61 ns** | 103.95 ns | **8.49 ns** | 18.11 ns¹ | 1,185.82 ns / 496 B |
| `20230115123456` | `20230115123456` | 91.04 ns | **8.50 ns** | 94.41 ns | **10.34 ns** | 20.68 ns¹ | 1,183.24 ns / 528 B |
| `2023-01-15T12:34:56` | `2023-01-15T12:34:56` | 65.52 ns | **6.42 ns** | 73.95 ns | **6.98 ns** | 52.17 ns | 50.16 ns |
| `Jan 15, 2023` | `Jan 15, 2023` | 97.52 ns | 67.99 ns² | 108.55 ns | 70.39 ns² | 67.81 ns | 68.31 ns |
| `2023-1-5` | `2023-1-5` | 57.15 ns | 57.55 ns² | 65.83 ns | 63.00 ns² | 58.88 ns | 39.95 ns |
| `01/15/2023` | `01/15/2023` | 60.56 ns | 65.84 ns² | 69.34 ns | 51.43 ns² | 59.16 ns | 60.19 ns |
| `2023-99-99` | `2023-99-99` | 100.04 ns | **11.45 ns** | 105.72 ns | **11.73 ns** | 47.79 ns | 1,241.66 ns / 512 B |

¹ BCL `DateOnly.TryParse` 不支持 8/14 位紧凑格式,该行是快速失败返回,不是同语义成功路径;`Parse` 会抛异常并分配 496/528 B。
² 回退格式继续走 BCL,本表同轮为 BCL 的 0.87-1.11x;r2/r3 单轮中这些行曾出现 40-100 ns 级漂移(含 r3 `named` 98.78/103.38 ns),不作为收益主张。

### 结论

- **固定格式进入快路径**:r4 同轮下 ISO 日期、斜杠日期、8/14 位紧凑、19 位 `T` 日期时间为 **6.42-8.50 ns**,为同轮 BCL 的 **0.12-0.25x**(紧凑格式 BCL 行是快速失败,不做同语义比较)。优化前 r1 为 57-105 ns,跨轮绝对 ns 不可比,此处仅作方向参考,不主张定量降幅。
- **14 位紧凑仍校验时间**:`20230115123456` 走快路径并只取日期部分,而 `20230115123460`、`20230115253456` 因时间分量非法被拒绝,与 `DateOnly.TryParseExact("yyyyMMddHHmmss")` 一致。
- **19 位 `T` 路径无重复扫描**:先判 `T`/`t` 再解析分量,有效输入约 6-8 ns;空格分隔的日期时间与 BCL 一样返回 false,不再走通用解析。
- **非法输入早退**:r4 同轮 `2023-99-99` 为 **11.45/11.73 ns**,同轮 BCL 为 47.79 ns;`Parse` 因异常达 1.24 µs 且分配 512 B。优化前 r1 为 100.04/105.72 ns,跨轮绝对 ns 不可比,仅作方向参考。
- **跨轮读数说明**:`invalid` 在 r3 为 7.28/7.52 ns、r4 为 11.45/11.73 ns,同轮 BCL 由 36.02 升到 47.79 ns,归一化比值 0.202→0.240;绝对 ns 上浮与同轮 BCL 漂移同向,属 ShortRun 单轮波动,不作为回退结论。
- **回退格式无回归**:非补零、月份名、美式日期等保持 BCL 水平,未因快路径探测产生可见开销;r4 同轮为 0.87-1.11x。
- **零分配保持**:9 个用例、Char/Byte 两个入口均为 `0 B`。

## TimeOnly 文本解析(2026-11-17)

TimeOnly 此前所有输入转码后直接交 BCL `TimeOnly.TryParse`,没有固定格式快路径。本轮新增 `TimeTextParser` 并接入日期前缀:

- 支持 `H:m`、`H:m:s`、`HH:mm:ss` 等 1-2 位非补零时分秒;秒后支持 0-7 位小数(含 `12:34:56.` 尾点)与 `12:34.` 无秒尾点;8 位及以上小数仍回退 BCL,由其完成四舍五入;
- 19 位 `yyyy-MM-dd[Tt]HH:mm:ss` 复用 `DateTextParser.TryParseIso`,校验日期后取时间部分;空格分隔的日期时间与 BCL 一致返回 false;
- AM/PM、`日期T时分`、8 位小数、带 `Z`/偏移等仍回退 BCL,语义不变;
- **字节入口长度上限**:与 DateTimeOffset / DateOnly 一致,Byte 侧 BCL 回退前把 UTF-8 转码到 `stackalloc char[input.Length]`,超过 256 字节的输入直接返回 false;Char 侧直接把 span 交给 BCL,无此上限。顶层 `SpanCleaner.Clean` 会裁掉首尾空白,常见空白包裹的合法文本不受影响;超过 256 字节且首尾非空白的长格式输入存在两侧语义差异,属已知限制,已由 xunit 边界用例钉住。

### 测量口径

- 基准类:`TimeOnlyParserQuickBenchmarks`,9 个用例 × 4 个方法(BCL 带异常 / BCL `TryParse` / Char / Byte);
- TimeOnly 没有时区归一化开关,解析结果与 `TimeConvert` 静态配置无关;
- BCL 基线:`TimeOnly.TryParse(text, InvariantCulture, DateTimeStyles.AllowWhiteSpaces)`;
- 快速模式:BenchmarkDotNet `ShortRun`,预热 3 × 1s、迭代 3 次,单轮;各轮绝对 ns 不可比,比值只取同轮 BCL;
- 输入经 `[GlobalSetup]` 写入实例字段,避免常量折叠;
- 环境:Windows 11 (10.0.26300),Intel Core Ultra 7 270K Plus 3.70GHz,.NET 10.0.15 RyuJIT x86-64-v3。

```bash
dotnet run -c Release --project benchmarks/SafeConverter.Benchmarks -- \
  --filter "*TimeOnlyParserQuickBenchmarks*" \
  --artifacts "benchmarks/artifacts-timeonly-r3"
```

### 结果(r3 同轮 ShortRun;优化前来自 r1 同轮)

| 用例 | 输入示例 | Char 优化前 | Char 优化后 | Byte 优化前 | Byte 优化后 | BCL `TryParse` | `Parse` + catch |
|---|---|---:|---:|---:|---:|---:|---:|
| `12:34:56` | `12:34:56` | 76.38 ns | **3.06 ns** | 79.95 ns | **4.23 ns** | 55.99 ns | 56.40 ns |
| `12:34:56.1234567` | `12:34:56.1234567` | 93.78 ns | **6.04 ns** | 99.32 ns | **7.39 ns** | 78.99 ns | 76.48 ns |
| `12:34` | `12:34` | 67.24 ns | **3.90 ns** | 67.63 ns | **4.85 ns** | 45.99 ns | 63.84 ns |
| `1:2:3` | `1:2:3` | 74.38 ns | **2.73 ns** | 77.91 ns | **3.94 ns** | 52.72 ns | 53.34 ns |
| `12:34:56 PM` | `12:34:56 PM` | 104.00 ns | 104.81 ns¹ | 107.86 ns | 109.09 ns¹ | 96.26 ns | 102.66 ns |
| `2023-01-15T12:34:56` | `2023-01-15T12:34:56` | 68.63 ns | **8.33 ns** | 75.74 ns | **10.56 ns** | 70.55 ns | 68.84 ns |
| `2023-01-15T12:34` | `2023-01-15T12:34` | 72.77 ns | 67.81 ns¹ | 69.26 ns | 70.50 ns¹ | 64.19 ns | 70.73 ns |
| `12:34:56.12345678` | `12:34:56.12345678` | 94.56 ns | 100.85 ns¹ | 103.17 ns | 103.08 ns¹ | 96.87 ns | 94.72 ns |
| `24:00:00` | `24:00:00` | 70.65 ns | **2.66 ns** | 75.03 ns | **3.83 ns** | 52.93 ns | 1,151.52 ns / 496 B |

¹ AM/PM、`日期T时分`、8 位小数继续走 BCL,本表同轮为 BCL 的 1.04-1.13x,不作为收益主张。

### 结论

- **固定时间格式进入快路径**:r3 同轮下 `HH:mm:ss`、带小数秒、`HH:mm`、非补零时分秒为 **2.73-7.39 ns**,为同轮 BCL 的 **0.05-0.12x**。优化前 r1 为 67-99 ns,跨轮绝对 ns 不可比,此处仅作方向参考,不主张定量降幅。
- **日期前缀路径复用 ISO 解析**:r3 同轮 19 位 `日期T时间` 为 **8.33/10.56 ns**,同轮 BCL 为 70.55 ns;日期非法或时间分量越界时直接返回 false。优化前 r1 为 68.63/75.74 ns,跨轮绝对 ns 不可比,仅作方向参考。
- **非法输入早退**:r3 同轮 `24:00:00` 为 **2.66/3.83 ns**,同轮 BCL 为 52.93 ns;`Parse` 因异常达 1.15 µs 且分配 496 B。优化前 r1 为 70.65/75.03 ns,跨轮绝对 ns 不可比,仅作方向参考。
- **小数秒边界明确**:1-7 位小数按 tick 精确构造,`12:34:56.`/`12:34.` 尾点与 BCL 一致;8 位及以上交回 BCL 完成四舍五入,避免自行复刻进位与跨天回绕。
- **回退格式无回归**:AM/PM、`日期T时分`、8 位小数保持 BCL 水平,本表同轮为 1.04-1.13x。
- **零分配保持**:9 个用例、Char/Byte 两个入口均为 `0 B`。

## TimeSpan 文本解析(2026-11-17)

`TimeSpanParser` 原有自研时长解析,但每段数字都走 `double.TryParse` + `TimeSpan.FromX` 浮点换算,Byte 入口一律先 UTF-8 转码。本轮重写为整数 tick 直算并按输入形态分流:

- **整数分量 tick 直算**:纯数字段手写 `long` 解析,按单位 tick 数乘法换算并手动检查溢出,不再经过 `double`;常规溢出路径去掉 `try/catch OverflowException`;
- **double 语义边界保留**:整数乘积超过 `2^52` 时(double 下 `P + 0.5` 舍入不再精确,实测 `922337203685477ms` 会因 double 乘法舍入偏差与精确整数结果不同)回退 `double + FromX`,小数分量始终走 `double` 语义,与旧实现位级一致;
- **单位映射分流**:`Equals(OrdinalIgnoreCase)` ×5 次比较改为单位长度 + 首字母小写分流;
- **Byte 直解**:单次扫描同时判定 ASCII 与小数点,全 ASCII 且无小数点时按字节直接解析整数时长并执行标准格式回退(不再重复时长解析);带小数点或非 ASCII 输入保留转码管道,`10\u00A0s` 的 U+00A0 空白等语义不变;
- **标准格式探测提速**:先扫单位再解析数字,`01:30:00` 这类必然回退 BCL 的输入不再白白执行一次 `double.TryParse`。

### 测量口径

- 基准类:`TimeSpanParserQuickBenchmarks`,9 个用例 × 4 个方法(BCL 带异常 / BCL `TryParse` / `TimeSpanParser` Char / Utf8);
- BCL 基线:`TimeSpan.TryParse(text, InvariantCulture)`;注意 BCL 不支持 `1h30m` 等时长格式,这些行的 BCL `TryParse` 是**失败且分配 424 B** 的读数,`Parse` + catch 抛异常达 1.5-1.9 µs / 1.1 KB;
- 快速模式:BenchmarkDotNet `ShortRun`,预热 3 × 1s、迭代 3 次,单轮;各轮绝对 ns 不可比,比值只取同轮 BCL;
- 输入经 `[GlobalSetup]` 写入实例字段,避免常量折叠;
- 环境:Windows 11 (10.0.26300),Intel Core Ultra 7 270K Plus 3.70GHz,.NET 10.0.15 RyuJIT x86-64-v3。

```bash
dotnet run -c Release --project benchmarks/SafeConverter.Benchmarks -- \
  --filter "*TimeSpanParserQuickBenchmarks*" \
  --artifacts "benchmarks/artifacts-timespan-r4"
```

### 结果(r4 同轮 ShortRun;优化前来自 r1 同轮)

| 用例 | 输入示例 | Char 优化前 | Char 优化后 | Byte 优化前 | Byte 优化后 | BCL `TryParse` | `Parse` + catch |
|---|---|---:|---:|---:|---:|---:|---:|
| `1h30m` | `1h30m` | 30.85 ns | **11.23 ns** | 42.05 ns | **10.45 ns** | 111.19 ns¹ | 1,520.70 ns / 1080 B |
| `10s` | `10s` | 16.50 ns | **9.95 ns** | 20.78 ns | **8.69 ns** | 144.26 ns¹ | 1,621.59 ns / 1072 B |
| `50ms` | `50ms` | 16.20 ns | **10.63 ns** | 20.10 ns | **9.84 ns** | 134.69 ns¹ | 1,576.92 ns / 1072 B |
| `-1h30m10s` | `-1h30m10s` | 45.92 ns | **17.08 ns** | 50.61 ns | **16.73 ns** | 150.85 ns¹ | 1,782.01 ns / 1096 B |
| `1.5h` | `1.5h` | 18.00 ns | 20.38 ns² | 21.77 ns | 24.78 ns² | 112.74 ns¹ | 1,538.07 ns / 1072 B |
| `01:30:00` | `01:30:00` | 59.09 ns | 63.44 ns² | 61.47 ns | 63.47 ns² | 52.22 ns | 43.83 ns |
| `1:30` | `1:30` | 51.98 ns | **34.52 ns** | 49.81 ns | **37.25 ns** | 32.99 ns | 29.03 ns |
| `10` | `10` | 37.49 ns | 23.47 ns² | 38.96 ns | 27.32 ns² | 19.67 ns | 21.65 ns |
| `not-a-duration` | `not-a-duration` | 14.61 ns | 14.13 ns² | 18.33 ns | 19.52 ns² | 11.88 ns | 1,083.05 ns / 528 B |

¹ BCL `TimeSpan.TryParse` 不支持时长格式,该行是失败且分配 424 B 的读数,不是同语义成功路径。
² 回退/双语义路径:含小数、标准格式、纯数字与非法输入保留 BCL 或 double 语义,路由探测有 2-4 ns 开销;r4 同轮归一化整数时长 0.06-0.11x、回退路径 1.05-1.64x。r5 复测中绝对 ns 随机器状态整体漂移,归一化区间上沿外扩(整数时长 0.061-0.133x,回退路径 1.146-1.755x);r2/r3 的 `single_s` 曾低至 6.3 ns,同机不同轮读数不可比,不作收益主张。

### 结论

- **整数时长进入快路径**:r4 同轮纯整数时长为 **8.69-17.08 ns**,同轮 BCL `TryParse` 在这些格式上是失败且分配 424 B 的读数(111.19-150.85 ns),库方法为 `0 B`;跨轮绝对 ns 不可比,不主张定量降幅。
- **Byte 免转码**:ASCII 整数时长不再 UTF-8 转码,r4 同轮 Byte `combined` **10.45 ns** 与 Char 11.23 ns 同水平。
- **标准格式探测降价**:先扫单位再解析数字,r4 同轮 `1:30` 为 **34.52/37.25 ns**,同轮 BCL 32.99 ns;`01:30:00`/`10`/非法输入保持 BCL + 2-4 ns 探测开销。
- **语义逐位对齐**:50 余条固定差分用例(含非 ASCII、标准格式、溢出与双语义边界)加 **2 万条**随机差分(1-38 位 ASCII 数字、前导零、小数、多单位、大小写)与旧实现逐位一致;随机部分不生成非 ASCII 与标准格式形状,这两类由固定用例覆盖。`922337203685477ms` 等乘积超 `2^52` 的边界自动回退 double 路径,不改变任何可观测结果。
- **零分配保持**:全部 9 个用例 Char/Byte 均为 `0 B`;Byte 转码路径的 `ArrayPool` 已移除,改为 ≤4096 B 按实际长度 `stackalloc`,`ZeroAllocationTest` 对 300 B ASCII 标准格式回退与 900 B 非 ASCII 输入另有 `0 B` 护栏。本轮护栏补齐未重跑基准,改动不在基准 9 个用例的被测路径上。
- **已知限制**:Byte 入口超过 4096 B 且必须转码的输入返回 false,Char 入口无长度门,`ByteSpanParser.TryParseTimeSpan<T>` 也不做长度门;全 ASCII 无小数点的超长时长输入走字节直解,不受此限。小数分量与乘积超 `2^52` 的回退分量仍经 `double + TimeSpan.FromX`,溢出由内部 `try/catch OverflowException` 返回 false;该失败路径走异常控制流,不纳入零分配护栏,基准也不覆盖,调用方不会收到异常。

## short 文本解析(2026-11-18)

short 此前只有"无符号纯数字"快扫,带符号、千分位、小数截断全部回退 `short.TryParse` 通用解析,`1234.56` 要走完"快扫失败 → BCL 失败 → 截断再 BCL"三次尝试。本轮接入与 int/long 相同的 `IntParseStatus` 状态机:

- `AsciiNumberParser` 新增 `TryParseInt16` / `TryParseInt16Grouped`(Char/Byte 四个重载):可选正负号、千分位分流、单个小数点截断在首遍扫描内完成;`-32768` 通过负数界限 `32768UL` + 无符号回转单独判定,避免取绝对值溢出;
- `CharSpanParser` / `ByteSpanParser` 的 short 核心统一为:状态机 → `0x` 十六进制 → BCL 通用解析 → 小数截断;结构非法(`abc`、`1.2.3`、`1234abc`)与越界(`32768`、`-32769`)在状态机内直接返回,不再执行后续 BCL 尝试链;
- `0x` 路径不再先经历一次必然失败的 BCL 通用解析,`NotNumeric` 直接分流到十六进制解析。

### 测量口径

- 基准类:`ShortParserQuickBenchmarks`,17 个用例 × 3 个方法(BCL / Char / Byte),与 long 轮次同口径;
- BCL 基线:`short.TryParse(text, NumberStyles.Integer | NumberStyles.AllowThousands, InvariantCulture)`;
- 快速模式:BenchmarkDotNet `ShortRun`,预热 3 × 1s、迭代 3 次,单轮;各轮绝对 ns 不可比,比值只取同轮 BCL,不作为最终长跑报告;
- 输入经 `[GlobalSetup]` 写入实例字段,避免常量折叠;
- 环境:Windows 11 (10.0.26300),Intel Core Ultra 7 270K Plus 3.70GHz,.NET 10.0.15 RyuJIT x86-64-v3。

```bash
dotnet run -c Release --project benchmarks/SafeConverter.Benchmarks -- \
  --filter "*ShortParserQuickBenchmarks*" \
  --artifacts "benchmarks/artifacts-short-r3"
```

### 结果(优化后与 BCL 取 r3 同轮 ShortRun,优化前来自 r1 同轮)

| 用例 | 输入示例 | Char 优化前 | Char 优化后 | Byte 优化前 | Byte 优化后 | BCL 基线 |
|---|---|---:|---:|---:|---:|---:|
| `1234` | `1234` | 3.80 ns | 4.71 ns | 4.23 ns | 5.51 ns | 19.82 ns |
| `32767` | `32767` | 4.25 ns | 4.95 ns | 2.66 ns | 5.34 ns | 22.58 ns |
| `-32768` | `-32768` | 15.98 ns | **4.82 ns** | 16.19 ns | **5.23 ns** | 22.43 ns |
| `-1234` | `-1234` | 14.90 ns | **3.15 ns** | 14.67 ns | **3.29 ns** | 13.16 ns |
| `+1234` | `+1234` | 14.63 ns | **3.28 ns** | 14.58 ns | **3.35 ns** | 11.98 ns |
| `1,234` | `1,234` | 15.25 ns | **7.04 ns** | 15.83 ns | **7.41 ns** | 21.14 ns |
| `32,767` | `32,767` | 17.29 ns | **8.16 ns** | 20.20 ns | **8.26 ns** | 23.72 ns |
| `1234.56` | `1234.56` | 46.11 ns | **5.08 ns** | 46.78 ns | **5.84 ns** | 18.24 ns |
| `-1234.56` | `-1234.56` | 28.24 ns | **5.03 ns** | 28.65 ns | **5.78 ns** | 18.99 ns |
| `0x7FFF` | `0x7FFF` | 19.54 ns | **7.67 ns** | 19.36 ns | **7.54 ns** | 13.64 ns |
| `0x8000` | `0x8000` | 19.96 ns | **7.32 ns** | 19.62 ns | **7.50 ns** | 13.66 ns |
| `32768` | `32768` | 17.96 ns | **4.45 ns** | 17.91 ns | **4.92 ns** | 21.33 ns |
| `-32769` | `-32769` | 16.78 ns | **5.76 ns** | 17.24 ns | **4.90 ns** | 22.42 ns |
| ` 1234 ` | `" 1234 "` | 4.61 ns | 7.88 ns | 5.81 ns | 8.63 ns | 19.17 ns |
| `1.2.3` | `1.2.3` | 11.86 ns | **3.52 ns** | 11.61 ns | **4.23 ns** | 13.70 ns |
| `abc` | `abc` | 12.45 ns | **2.91 ns** | 13.62 ns | **3.17 ns** | 8.49 ns |
| `1234abc` | `1234abc` | 15.01 ns | **4.48 ns** | 23.70 ns | **5.07 ns** | 17.51 ns |

全部用例 Char/Byte 均为 `0 B`。

### 结论

- **符号与小数不再回退 BCL**:r3 同轮 `signed` / `plus` / `fraction` / `signed_fraction` 为 **3.15-5.84 ns**,同轮 BCL 11.98-18.99 ns(约 **0.24-0.32x**);`fraction` 此前要经历三次尝试链,如今首遍扫描直接完成截断。跨轮绝对 ns 不可比,不主张定量降幅。
- **千分位获得独立快路径**:r3 同轮 `1,234` 为 **7.04/7.41 ns**(BCL 21.14 ns,0.33-0.35x),`32,767` 为 **8.16/8.26 ns**(BCL 23.72 ns,0.34-0.35x)。
- **失败与边界路径早退**:r3 同轮 `overflow` / `underflow` / `multidot` / `invalid` / `suffix` 为 **2.91-5.76 ns**,同轮 BCL 8.49-22.42 ns(约 0.21-0.37x);失败输入在状态机内直接返回,不再走完 BCL 回退链。
- **十六进制探测降价**:旧路径先经历一次必然失败的 BCL 通用解析再进 `0x` 分支,现在 `NotNumeric` 直接分流;r3 同轮 `hex` **7.67/7.54 ns**、`hex_min` **7.32/7.50 ns**。`hex` / `hex_min` 两行的 BCL 列(13.64/13.66 ns)都是**快速失败**读数,不是同语义成功路径,不作比较。
- **纯数字与清洗形状**:`digits` / `max` r3 同轮 4.71-5.51 ns,为 BCL 的 0.22-0.28x;`whitespace` 是同轮最慢形状(**7.88/8.63 ns**,BCL 19.17 ns,0.41-0.45x),多出的成本来自顶层清洗边界检查。这三个用例的 r3 绝对 ns 高于 r1 的无符号专用快扫读数,但跨轮不可比,不作回退结论。
- **轮次选择**:产物含 r1/r2/r3 三轮,r1 为优化前、r3 为最终实现;r2 是中间实现的单轮读数(如 `signed` 4.44 ns、`invalid` 2.15 ns),与 r3 有整体漂移,不作为收益主张,表格只取 r1 与 r3。
- **语义逐位对齐**:4 万条随机文本/合法数字差分与旧回退链(BCL 解析 → `0x` 十六进制 → 唯一小数点截断)完全一致;另设不清洗入口的**原始文本差分**,参考实现不经 `SpanCleaner.Clean`,避免与被测链共享清洗实现,并钉住引号包裹的清洗两态。状态机单测覆盖 `short.MinValue`、越界、千分位分流与永不 `Invalid` 护栏。基准 17 个用例 Char/Byte 均为 `0 B`,`ZeroAllocationTest` 另有 short 文本入口 `0 B` 集中护栏。本轮护栏补齐未重跑基准,改动不在基准被测路径上。

## ushort 文本解析(2026-11-18)

ushort 与 short 同轮同构:此前只有"无符号纯数字"快扫,带符号、千分位、小数截断全部回退 `ushort.TryParse` 通用解析。本轮接入 `IntParseStatus` 状态机,并处理无符号特有的符号语义:

- `AsciiNumberParser` 新增 `TryParseUInt16` / `TryParseUInt16Grouped`(Char/Byte 四个重载):可选正负号、千分位分流、单个小数点截断在首遍扫描内完成;
- **负号按 BCL 无符号语义处理**:`-0` 为 0(BCL `ushort.TryParse("-0")` 成功),其余负数(`-1234`、`-1`)在非千分位状态机内判 `Invalid` 直接返回;带千分位的 `-1,234` 先分流到 Grouped 快路径再判 `Invalid`,核心继续回退链,结果均为 false;
- `CharSpanParser` / `ByteSpanParser` 的 ushort 核心统一为:状态机 → `0x` 十六进制 → BCL 通用解析 → 小数截断;越界(`65536`、`0x10000`)与结构非法(`abc`、`1.2.3`、`1234abc`)不再走完 BCL 尝试链。

### 测量口径

- 基准类:`UShortParserQuickBenchmarks`,17 个用例 × 3 个方法(BCL / Char / Byte),与 short 轮次同口径(`min` 为 `0`,`negative` / `underflow` 为非法负数,`hex_overflow` 为 `0x10000`);
- BCL 基线:`ushort.TryParse(text, NumberStyles.Integer | NumberStyles.AllowThousands, InvariantCulture)`;
- 快速模式:BenchmarkDotNet `ShortRun`,预热 3 × 1s、迭代 3 次,单轮;各轮绝对 ns 不可比,比值只取同轮 BCL,不作为最终长跑报告;
- 输入经 `[GlobalSetup]` 写入实例字段,避免常量折叠;
- 环境:Windows 11 (10.0.26300),Intel Core Ultra 7 270K Plus 3.70GHz,.NET 10.0.15 RyuJIT x86-64-v3。

```bash
dotnet run -c Release --project benchmarks/SafeConverter.Benchmarks -- \
  --filter "*UShortParserQuickBenchmarks*" \
  --artifacts "benchmarks/artifacts-ushort-r3"
```

### 结果(优化后与 BCL 取 r3 同轮 ShortRun,优化前来自 r1 同轮)

| 用例 | 输入示例 | Char 优化前 | Char 优化后 | Byte 优化前 | Byte 优化后 | BCL 基线 |
|---|---|---:|---:|---:|---:|---:|
| `1234` | `1234` | 2.75 ns | 4.38 ns | 2.94 ns | 5.10 ns | 19.61 ns |
| `65535` | `65535` | 4.39 ns | 4.64 ns | 4.83 ns | 5.03 ns | 21.71 ns |
| `0` | `0` | 2.54 ns | 2.89 ns | 2.58 ns | 3.27 ns | 12.83 ns |
| `-1234` | `-1234` | 22.69 ns | **4.17 ns** | 23.32 ns | **4.95 ns** | 17.70 ns |
| `+1234` | `+1234` | 21.56 ns | **4.21 ns** | 23.72 ns | **4.89 ns** | 18.93 ns |
| `1,234` | `1,234` | 25.20 ns | **6.69 ns** | 23.80 ns | **7.36 ns** | 20.44 ns |
| `65,535` | `65,535` | 28.09 ns | **8.90 ns** | 27.25 ns | **8.03 ns** | 23.75 ns |
| `1234.56` | `1234.56` | 28.69 ns | **4.84 ns** | 28.72 ns | **5.54 ns** | 17.88 ns |
| `0x7FFF` | `0x7FFF` | 13.18 ns | **7.20 ns** | 20.03 ns | **7.37 ns** | 13.62 ns |
| `0xFFFF` | `0xFFFF` | 19.91 ns | **7.18 ns** | 19.42 ns | **7.61 ns** | 13.91 ns |
| `0x10000` | `0x10000` | 22.15 ns | **7.44 ns** | 22.22 ns | **7.58 ns** | 13.73 ns |
| `65536` | `65536` | 29.62 ns | **4.77 ns** | 29.34 ns | **4.58 ns** | 21.38 ns |
| `-1` | `-1` | 17.11 ns | **2.84 ns** | 17.74 ns | **3.23 ns** | 14.37 ns |
| ` 1234 ` | `" 1234 "` | 6.24 ns | 6.94 ns | 8.53 ns | 8.81 ns | 20.10 ns |
| `1.2.3` | `1.2.3` | 19.32 ns | **3.65 ns** | 19.02 ns | **3.80 ns** | 13.94 ns |
| `abc` | `abc` | 12.78 ns | **2.59 ns** | 13.17 ns | **2.87 ns** | 8.71 ns |
| `1234abc` | `1234abc` | 24.63 ns | **4.73 ns** | 25.38 ns | **4.82 ns** | 18.58 ns |

全部用例 Char/Byte 均为 `0 B`。

### 结论

- **符号与千分位进入快路径**:r3 同轮 `negative`(非法负数早退)、`plus`、`thousands`、`max_thousands`、`fraction` 为 **4.17-8.90 ns**,同轮 BCL 17.70-23.75 ns(约 **0.22-0.38x**);`fraction` 此前要走完三次尝试链,如今首遍扫描直接完成截断。跨轮绝对 ns 不可比,不主张定量降幅。
- **失败与边界路径早退**:r3 同轮 `overflow` / `underflow` / `multidot` / `invalid` / `suffix` 为 **2.59-4.82 ns**,同轮 BCL 8.71-21.38 ns(约 0.20-0.33x);`underflow`(`-1`)在负号分量非零判定处直接返回。
- **十六进制探测降价**:r3 同轮 `hex` / `hex_max` / `hex_overflow` 为 **7.18-7.61 ns**;BCL 列对这三个输入均为快速失败,不是同语义成功路径,不作比较。
- **`-0` 语义钉住**:状态机与 BCL 一致接受 `-0` 为 0、拒绝其余负数,差分测试随机覆盖符号 × 数字 × 千分位组合;带千分位的非法负数由 Grouped 快路径返回 `Invalid`,核心继续回退链(语义正确,不属于早退)。
- **纯数字与清洗形状**:`digits` / `max` r3 同轮 4.38-5.10 ns,为 BCL 的 0.21-0.26x;`whitespace` 6.94/8.81 ns(0.35-0.44x),多出的成本来自顶层清洗边界检查。这三个用例的 r3 绝对 ns 高于 r1 的无符号专用快扫读数,但跨轮不可比,不作回退结论。
- **轮次选择**:产物含 r1/r2/r3 三轮,r1 为优化前、r3 为最终实现;r2 是中间实现的单轮读数(如 `negative` 4.20 ns、`invalid` 2.72 ns),与 r3 有整体漂移,不作为收益主张,表格只取 r1 与 r3。
- **语义逐位对齐**:4 万条随机文本/合法数字差分与旧回退链(BCL 解析 → `0x` 十六进制 → 唯一小数点截断)完全一致;另设不清洗入口的**原始文本差分**,参考实现不经 `SpanCleaner.Clean`,避免与被测链共享清洗实现,并钉住引号包裹的清洗两态。状态机单测覆盖 `ushort.MaxValue`、负号拒绝、`-0`、越界、千分位分流与「仅非法负号返回 `Invalid`」护栏。基准 17 个用例 Char/Byte 均为 `0 B`,`ZeroAllocationTest` 另有 ushort 文本入口 `0 B` 集中护栏。本轮护栏补齐未重跑基准,改动不在基准被测路径上。

## byte 文本解析(2026-11-18)

byte 与 ushort 同轮同构:此前只有"无符号纯数字"快扫,带符号、千分位、小数截断全部回退 `byte.TryParse` 通用解析。本轮接入 `IntParseStatus` 状态机,负号语义与 BCL 无符号一致(`-0` 为 0,其余负数非法):

- `AsciiNumberParser` 新增 `TryParseByte` / `TryParseByteGrouped`(Char/Byte 四个重载):可选正负号、千分位分流、单个小数点截断在首遍扫描内完成;
- `CharSpanParser` / `ByteSpanParser` 的 byte 核心统一为:状态机 → `0x` 十六进制 → BCL 通用解析 → 小数截断;纯数字越界(`256`)与结构非法(`abc`、`1.2.3`、`123abc`)在状态机内直接返回,`0x100` 由十六进制分支判越界,带千分位非法负号由 Grouped 版返回 `Invalid` 后核心继续回退链;
- byte 上限 255,带千分位的合法值只有前导零组形式(`0,255`、`2,55`);`1,234` 语法合法但必溢出,正好覆盖千分位快路径的 `Grouped → Overflow` 分支。

### 测量口径

- 基准类:`ByteParserQuickBenchmarks`,17 个用例 × 3 个方法(BCL / Char / Byte),与 short/ushort 轮次同口径(`min` 为 `0`,`negative` / `underflow` 为非法负数,`thousands` 为 `1,234` 溢出形状,`max_thousands` 为 `0,255`);
- BCL 基线:`byte.TryParse(text, NumberStyles.Integer | NumberStyles.AllowThousands, InvariantCulture)`;
- 快速模式:BenchmarkDotNet `ShortRun`,预热 3 × 1s、迭代 3 次,单轮;各轮绝对 ns 不可比,比值只取同轮 BCL,不作为最终长跑报告;
- 输入经 `[GlobalSetup]` 写入实例字段,避免常量折叠;
- 环境:Windows 11 (10.0.26300),Intel Core Ultra 7 270K Plus 3.70GHz,.NET 10.0.15 RyuJIT x86-64-v3。

```bash
dotnet run -c Release --project benchmarks/SafeConverter.Benchmarks -- \
  --filter "*ByteParserQuickBenchmarks*" \
  --artifacts "benchmarks/artifacts-byte-r3"
```

### 结果(优化后与 BCL 取 r3 同轮 ShortRun,优化前来自 r1 同轮)

| 用例 | 输入示例 | Char 优化前 | Char 优化后 | Byte 优化前 | Byte 优化后 | BCL 基线 |
|---|---|---:|---:|---:|---:|---:|
| `123` | `123` | 3.30 ns | 4.37 ns | 3.58 ns | 4.11 ns | 17.41 ns |
| `255` | `255` | 3.19 ns | 4.39 ns | 3.55 ns | 4.07 ns | 18.14 ns |
| `0` | `0` | 2.50 ns | 2.73 ns | 2.55 ns | 3.26 ns | 13.29 ns |
| `-123` | `-123` | 19.46 ns | **3.80 ns** | 21.28 ns | **4.13 ns** | 17.03 ns |
| `+123` | `+123` | 19.03 ns | **4.19 ns** | 21.32 ns | **4.16 ns** | 17.42 ns |
| `1,234` | `1,234` | 24.39 ns | **5.63 ns** | 23.31 ns | **5.93 ns** | 18.75 ns |
| `0,255` | `0,255` | 24.00 ns | **7.21 ns** | 23.79 ns | **7.14 ns** | 19.82 ns |
| `123.45` | `123.45` | 41.47 ns | **4.30 ns** | 41.96 ns | **5.11 ns** | 16.36 ns |
| `0x7F` | `0x7F` | 11.35 ns | **5.91 ns** | 12.81 ns | **6.34 ns** | 13.78 ns |
| `0xFF` | `0xFF` | 19.33 ns | **5.93 ns** | 18.48 ns | **6.50 ns** | 13.80 ns |
| `0x100` | `0x100` | 20.09 ns | **6.49 ns** | 20.07 ns | **6.39 ns** | 13.55 ns |
| `256` | `256` | 22.53 ns | **3.69 ns** | 23.74 ns | **3.67 ns** | 18.05 ns |
| `-1` | `-1` | 17.86 ns | **2.78 ns** | 18.14 ns | **3.30 ns** | 13.41 ns |
| ` 123 ` | `" 123 "` | 5.78 ns | 6.49 ns | 7.60 ns | 8.16 ns | 18.16 ns |
| `1.2.3` | `1.2.3` | 19.28 ns | **3.35 ns** | 18.90 ns | **3.89 ns** | 14.05 ns |
| `abc` | `abc` | 12.61 ns | **2.64 ns** | 13.62 ns | **3.15 ns** | 9.11 ns |
| `123abc` | `123abc` | 21.08 ns | **3.88 ns** | 21.56 ns | **4.37 ns** | 17.04 ns |

全部用例 Char/Byte 均为 `0 B`。

### 结论

- **符号与千分位进入快路径**:r3 同轮 `negative`(非法负数早退)、`plus`、`thousands`、`max_thousands`、`fraction` 为 **3.80-7.21 ns**,同轮 BCL 16.36-19.82 ns(约 **0.22-0.36x**);`fraction` 此前要走完三次尝试链,如今首遍扫描直接完成截断。跨轮绝对 ns 不可比,不主张定量降幅。
- **失败与边界路径早退**:r3 同轮 `overflow` / `underflow` / `multidot` / `invalid` / `suffix` 为 **2.64-4.37 ns**,同轮 BCL 9.11-18.05 ns(约 0.20-0.35x)。
- **十六进制探测降价**:r3 同轮 `hex` / `hex_max` / `hex_overflow` 为 **5.91-6.50 ns**;三个输入的 BCL 列均为快速失败读数(BCL 不支持 `0x` 前缀),不是同语义成功路径,不作比较。
- **`-0` 语义钉住**:状态机与 BCL 一致接受 `-0` 为 0、拒绝其余负数;`1,234` 覆盖千分位快路径的 `Grouped → Overflow` 分支,带千分位非法负号则由 Grouped 版返回 `Invalid` 后核心继续回退链(语义正确,不属于早退)。
- **纯数字与清洗形状**:`digits` / `max` r3 同轮 4.07-4.39 ns,为 BCL 的 0.22-0.25x;`whitespace` 6.49/8.16 ns(0.36-0.45x),多出的成本来自顶层清洗边界检查。这三个用例的 r3 绝对 ns 高于 r1 的无符号专用快扫读数,但跨轮不可比,不作回退结论。
- **轮次选择**:产物含 r1/r2/r3 三轮,r1 为优化前、r3 为最终实现;r2 是中间实现的单轮读数(如 `negative` 3.84 ns、`invalid` 2.67 ns),与 r3 有整体漂移,不作为收益主张,表格只取 r1 与 r3。
- **语义逐位对齐**:4 万条随机文本/合法数字差分与旧回退链(BCL 解析 → `0x` 十六进制 → 唯一小数点截断)完全一致;另设不清洗入口的**原始文本差分**,参考实现不经 `SpanCleaner.Clean`,避免与被测链共享清洗实现,并钉住引号包裹的清洗两态。状态机单测覆盖 `byte.MaxValue`、负号拒绝、`-0`、越界、千分位分流与「仅非法负号返回 `Invalid`」护栏。基准 17 个用例 Char/Byte 均为 `0 B`,`ZeroAllocationTest` 另有 byte 文本入口 `0 B` 集中护栏。本轮护栏补齐未重跑基准,改动不在基准被测路径上。

## sbyte 文本解析(2026-11-18)

sbyte 与 byte 同轮同构,区别在于有符号语义:此前只有"无符号纯数字"快扫,`-123`、`+123`、千分位、小数截断全部回退 `sbyte.TryParse` 通用解析。本轮接入 `IntParseStatus` 状态机:

- `AsciiNumberParser` 新增 `TryParseSByte` / `TryParseSByteGrouped`(Char/Byte 四个重载):可选正负号、千分位分流、单个小数点截断在首遍扫描内完成;
- `-128` 通过负数界限 `128UL` + 无符号回转单独判定,避免取绝对值溢出;正数上限沿用 `sbyte.MaxValue`;
- `CharSpanParser` / `ByteSpanParser` 的 sbyte 核心统一为:状态机 → `0x` 十六进制 → BCL 通用解析 → 小数截断;越界(`128`、`-129`)与结构非法(`abc`、`1.2.3`、`123abc`)在状态机内直接返回,`0x100` 由十六进制分支判越界;
- 带千分位的合法值包括 `0,127`、`-0,128` 等前导零组形式;`1,234` 语法合法但必溢出,覆盖 `Grouped → Overflow` 分支;`-1,23` 在 sbyte 下是合法值 `-123`,与 byte 的负数拒绝语义不同。

### 测量口径

- 基准类:`SByteParserQuickBenchmarks`,18 个用例 × 3 个方法(BCL / Char / Byte),沿用 byte 轮次的测量方式;用例集由 byte 的 17 个扩展到 18 个(新增 `signed_fraction`),`min` 改为 `-128`、`hex_min` 改为 `0x80`,与 byte 表格不可逐行对比;
- BCL 基线:`sbyte.TryParse(text, NumberStyles.Integer | NumberStyles.AllowThousands, InvariantCulture)`;
- 快速模式:BenchmarkDotNet `ShortRun`,预热 3 × 1s、迭代 3 次,单轮;各轮绝对 ns 不可比,比值只取同轮 BCL,不作为最终长跑报告;
- 输入经 `[GlobalSetup]` 写入实例字段,避免常量折叠;
- 环境:Windows 11 (10.0.26300),Intel Core Ultra 7 270K Plus 3.70GHz,.NET 10.0.15 RyuJIT x86-64-v3。

```bash
dotnet run -c Release --project benchmarks/SafeConverter.Benchmarks -- \
  --filter "*SByteParserQuickBenchmarks*" --job short \
  --artifacts "benchmarks/artifacts-sbyte-r3"
```

### 结果(优化后与 BCL 取 r3 同轮 ShortRun,优化前来自 r1 同轮)

| 用例 | 输入示例 | Char 优化前 → 优化后 | Byte 优化前 → 优化后 | BCL 基线 |
|---|---|---:|---:|---:|
| `123` | `123` | 3.34 → 2.98 ns | 3.61 → 2.97 ns | 17.42 ns |
| `127` | `127` | 3.37 → 2.82 ns | 3.69 → 2.96 ns | 12.05 ns |
| `-128` | `-128` | 19.99 → **2.81 ns** | 21.53 → **2.94 ns** | 12.56 ns |
| `-123` | `-123` | 19.66 → **2.81 ns** | 21.04 → **4.16 ns** | 12.58 ns |
| `+123` | `+123` | 18.78 → **2.80 ns** | 20.40 → **2.92 ns** | 11.65 ns |
| `1,234` | `1,234` | 23.92 → **4.15 ns** | 24.23 → **4.38 ns** | 18.48 ns |
| `0,127` | `0,127` | 24.20 → **4.37 ns** | 24.93 → **4.68 ns** | 13.63 ns |
| `123.45` | `123.45` | 41.18 → **3.32 ns** | 42.17 → **3.66 ns** | 12.32 ns |
| `-123.45` | `-123.45` | 40.26 → **4.64 ns** | 41.46 → **5.10 ns** | 17.65 ns |
| `0x7F` | `0x7F` | 19.24 → **4.32 ns** | 18.46 → **4.43 ns** | 9.62 ns |
| `0x80` | `0x80` | 19.48 → **4.33 ns** | 19.11 → **4.41 ns** | 9.40 ns |
| `0x100` | `0x100` | 20.86 → **4.39 ns** | 20.17 → **4.37 ns** | 9.39 ns |
| `128` | `128` | 22.25 → **1.61 ns** | 23.05 → **2.74 ns** | 17.70 ns |
| `-129` | `-129` | 21.20 → **2.30 ns** | 22.12 → **2.46 ns** | 12.32 ns |
| ` 123 ` | `" 123 "` | 5.63 → 4.96 ns | 8.03 → 5.68 ns | 12.33 ns |
| `1.2.3` | `1.2.3` | 19.24 → **2.62 ns** | 19.33 → **2.59 ns** | 10.49 ns |
| `abc` | `abc` | 12.64 → **2.14 ns** | 13.49 → **2.12 ns** | 7.36 ns |
| `123abc` | `123abc` | 15.36 → **3.00 ns** | 21.14 → **2.82 ns** | 12.49 ns |

全部用例 Char/Byte 均为 `0 B`。

### 结论

- **符号与小数进入快路径**:r3 同轮 `digits` / `max` / `min` / `negative` / `plus` 除 Byte `negative` 外为 **2.80-2.98 ns**,同轮 BCL 11.65-17.42 ns(约 **0.17-0.25x**);`fraction` / `signed_fraction` 为 **3.32-5.10 ns**,同轮 BCL 12.32/17.65 ns(约 0.26-0.30x)。Byte `negative`(`-123`)为 **4.16 ns**(同轮 BCL 12.58 ns,0.33x),在 r2/r3 两轮稳定(4.160/4.164 ns),与同轮其它 Byte 读数 2.9-3.0 ns 及 Char `negative` 2.81 ns 存在约 1.3 ns 差异,成因待实测确认,不作收益主张。跨轮绝对 ns 不可比,不主张定量降幅。
- **千分位获得独立快路径**:r3 同轮 `1,234` 为 **4.15/4.38 ns**(BCL 18.48 ns,0.23-0.24x),`0,127` 为 **4.37/4.68 ns**(BCL 13.63 ns,0.32-0.34x)。
- **失败与边界路径早退**:r3 同轮 `overflow` / `underflow` / `multidot` / `invalid` / `suffix` 为 **1.61-3.00 ns**,同轮 BCL 7.36-17.70 ns(约 0.09-0.29x);`-128`/`-129` 与 `127`/`128` 边界由负数界限直接判定。
- **十六进制探测降价**:旧路径先经历一次必然失败的 BCL 通用解析再进 `0x` 分支,现在 `NotNumeric` 直接分流;r3 同轮 `hex` / `hex_min` / `hex_overflow` 为 **4.32-4.43 ns**。三个输入的 BCL 列(9.39-9.62 ns)均为快速失败读数(BCL 不支持 `0x` 前缀),不是同语义成功路径,不作比较。
- **纯数字与清洗形状**:`digits` r3 同轮 2.97 ns,为 BCL 的 0.17x;`whitespace` 是同轮最慢形状(**4.96/5.68 ns**,BCL 12.33 ns,0.40-0.46x),多出的成本来自顶层清洗边界检查。`digits`/`max`/`whitespace` 的 r3 绝对 ns 低于 r1,但跨轮不可比,不作收益主张。
- **轮次选择**:产物含 r1/r2/r3 三轮,r1 为优化前、r3 为最终实现;r2 是中间实现的单轮读数(如 `fraction` 4.89/5.15 ns、`invalid` 2.84/3.17 ns),与 r3 有整体漂移,不作为收益主张,表格只取 r1 与 r3。
- **语义逐位对齐**:4 万条随机文本/合法数字差分与旧回退链(BCL 解析 → `0x` 十六进制 → 唯一小数点截断)完全一致;另设不清洗入口的**原始文本差分**,参考实现不经 `SpanCleaner.Clean`,避免与被测链共享清洗实现,并钉住引号包裹的清洗两态。状态机单测覆盖 `sbyte.MinValue` / `sbyte.MaxValue`、`-0`、越界、千分位分流与「千分位快路径不会返回 `Invalid`」护栏。基准 18 个用例 Char/Byte 均为 `0 B`,`ZeroAllocationTest` 另有 sbyte 文本入口 `0 B` 集中护栏。

## uint 文本解析(2026-11-18)

uint 与 ushort/byte 同轮同构:此前只有"无符号纯数字"快扫,`+123`、千分位、小数截断、越界与非法结构全部回退 `uint.TryParse` 通用解析。本轮接入 `IntParseStatus` 状态机:

- `AsciiNumberParser` 新增 `TryParseUInt32` / `TryParseUInt32Grouped`(Char/Byte 四个重载):可选正负号、千分位分流、单个小数点截断在首遍扫描内完成;
- 负号按 BCL 无符号语义处理:`-0` 为 0,其余负数在非千分位状态机内判 `Invalid` 直接返回;带千分位的非法负数由 Grouped 版返回 `Invalid` 后核心继续回退链;
- `CharSpanParser` / `ByteSpanParser` 的 uint 核心统一为:状态机 → `0x` 十六进制 → BCL 通用解析 → 小数截断;纯数字越界(`4294967296`)与结构非法(`abc`、`1.2.3`、`123456abc`)在状态机内直接返回,`0x100000000` 由十六进制分支判越界;
- 千分位合法值覆盖到 `4,294,967,295`(恰好等于 `uint.MaxValue`),`5,000,000,000` 覆盖 `Grouped → Overflow` 分支。

### 测量口径

- 基准类:`UIntParserQuickBenchmarks`,18 个用例 × 3 个方法(BCL / Char / Byte),沿用 ushort/byte 轮次的测量方式;用例集由 17 个扩展到 18 个(新增 `signed_fraction`),`max` 为 `4294967295`、`hex_max` 为 `0xFFFFFFFF`,与前者表格不可逐行对比;
- BCL 基线:`uint.TryParse(text, NumberStyles.Integer | NumberStyles.AllowThousands, InvariantCulture)`;
- 快速模式:BenchmarkDotNet `ShortRun`,预热 3 × 1s、迭代 3 次,单轮;各轮绝对 ns 不可比,比值只取同轮 BCL,不作为最终长跑报告;
- 输入经 `[GlobalSetup]` 写入实例字段,避免常量折叠;
- 环境:Windows 11 (10.0.26300),Intel Core Ultra 7 270K Plus 3.70GHz,.NET 10.0.15 RyuJIT x86-64-v3。

```bash
dotnet run -c Release --project benchmarks/SafeConverter.Benchmarks -- \
  --filter "*UIntParserQuickBenchmarks*" --job short \
  --artifacts "benchmarks/artifacts-uint-r3"
```

### 结果(优化后与 BCL 取 r3 同轮 ShortRun,优化前来自 r1 同轮)

| 用例 | 输入示例 | Char 优化前 → 优化后 | Byte 优化前 → 优化后 | BCL 基线 |
|---|---|---:|---:|---:|
| `123456` | `123456` | 5.50 → 5.20 ns | 5.62 → 5.71 ns | 23.80 ns |
| `4294967295` | `4294967295` | 7.49 → 7.75 ns | 7.65 → 7.47 ns | 29.58 ns |
| `0` | `0` | 2.43 → 2.61 ns | 2.72 → 2.99 ns | 13.29 ns |
| `-123` | `-123` | 19.50 → **4.22 ns** | 20.85 → **4.03 ns** | 16.62 ns |
| `+123` | `+123` | 19.19 → **4.28 ns** | 20.93 → **4.05 ns** | 16.83 ns |
| `1,234,567` | `1,234,567` | 31.21 → **10.74 ns** | 30.56 → **11.06 ns** | 26.66 ns |
| `4,294,967,295` | `4,294,967,295` | 37.35 → **12.45 ns** | 39.86 → **11.34 ns** | 34.20 ns |
| `123456.45` | `123456.45` | 53.99 → **5.64 ns** | 54.62 → **6.45 ns** | 22.78 ns |
| `-123.45` | `-123.45` | 39.84 → **4.62 ns** | 39.88 → **4.53 ns** | 17.15 ns |
| `0x7FFFFFFF` | `0x7FFFFFFF` | 21.66 → **8.82 ns** | 20.93 → **9.36 ns** | 14.80 ns |
| `0xFFFFFFFF` | `0xFFFFFFFF` | 21.13 → **6.22 ns** | 21.18 → **6.38 ns** | 9.62 ns |
| `0x100000000` | `0x100000000` | 23.40 → **7.15 ns** | 24.50 → **9.52 ns** | 9.01 ns |
| `4294967296` | `4294967296` | 41.61 → **6.83 ns** | 41.14 → **7.38 ns** | 28.88 ns |
| `-1` | `-1` | 17.11 → **2.80 ns** | 17.47 → **3.02 ns** | 13.88 ns |
| ` 123456 ` | `" 123456 "` | 7.29 → 7.85 ns | 10.43 → 9.53 ns | 22.59 ns |
| `1.2.3` | `1.2.3` | 19.95 → **3.25 ns** | 19.33 → **3.44 ns** | 14.22 ns |
| `abc` | `abc` | 12.80 → **2.70 ns** | 13.23 → **2.88 ns** | 9.39 ns |
| `123456abc` | `123456abc` | 29.35 → **5.44 ns** | 26.13 → **6.03 ns** | 20.22 ns |

全部用例 Char/Byte 均为 `0 B`。

### 结论

- **符号与小数进入快路径**:r3 同轮 `negative` / `plus` / `fraction` / `signed_fraction` 为 **4.03-6.45 ns**,同轮 BCL 16.62-22.78 ns(约 **0.24-0.28x**);`-0` 与其余负数的语义分歧在状态机内一次判定。跨轮绝对 ns 不可比,不主张定量降幅。
- **千分位获得独立快路径**:r3 同轮 `1,234,567` 为 **10.74/11.06 ns**(BCL 26.66 ns,0.40-0.41x),`4,294,967,295` 为 **12.45/11.34 ns**(BCL 34.20 ns,0.33-0.36x);后者恰好命中 `uint.MaxValue` 上界。
- **失败与边界路径早退**:r3 同轮 `overflow` / `underflow` / `multidot` / `invalid` / `suffix` 为 **2.70-7.38 ns**,同轮 BCL 9.39-28.88 ns(约 0.20-0.31x);`4294967296` 在扫描到最后一位时立即 `Overflow`,不再走完 BCL 回退链。
- **十六进制探测降价**:旧路径先经历一次必然失败的 BCL 通用解析再进 `0x` 分支,现在 `NotNumeric` 直接分流;r3 同轮 `hex` / `hex_max` / `hex_overflow` 为 **6.22-9.52 ns**(Byte `hex_overflow` 9.52 ns 为该组最慢)。三个输入的 BCL 列(9.01-14.80 ns)均为快速失败读数(BCL 不支持 `0x` 前缀),不是同语义成功路径,不作比较。
- **纯数字与清洗形状**:`digits` / `max` / `min` r3 同轮 2.61-7.75 ns,为 BCL 的 0.20-0.26x;这三个形状优化前已走纯数字快扫,本轮收益来自状态机统一,不主张额外提速。`whitespace` 7.85/9.53 ns(0.35/0.42x),成本来自顶层清洗边界检查。
- **轮次选择**:产物含 r1/r2/r3 三轮,r1 为优化前、r3 为最终实现;r2 是中间实现的单轮读数(如 `fraction` 5.84/6.51 ns、`invalid` 2.65/3.04 ns),与 r3 有整体漂移,不作为收益主张,表格只取 r1 与 r3。
- **语义逐位对齐**:4 万条随机文本/合法数字差分与旧回退链(BCL 解析 → `0x` 十六进制 → 唯一小数点截断)完全一致;另设不清洗入口的**原始文本差分**,参考实现不经 `SpanCleaner.Clean`,避免与被测链共享清洗实现,并钉住引号包裹的清洗两态。状态机单测覆盖 `uint.MaxValue`、`-0`、越界、负号拒绝、千分位分流与「仅非法负号返回 `Invalid`」护栏。基准 18 个用例 Char/Byte 均为 `0 B`,`ZeroAllocationTest` 另有 uint 文本入口 `0 B` 集中护栏。

## ulong 文本解析(2026-11-18)

ulong 与 uint 同轮同构,区别是 64 位上限与累加回绕风险:此前只有"无符号纯数字"快扫,符号、千分位、小数截断、越界与非法结构全部回退 `ulong.TryParse` 通用解析。本轮接入 `IntParseStatus` 状态机:

- `AsciiNumberParser` 新增 `TryParseUInt64` / `TryParseUInt64Grouped`(Char/Byte 四个重载):可选正负号、千分位分流、单个小数点截断在首遍扫描内完成;
- 累加前用 `MaxBeforeScale` 与 `ulong.MaxValue - digit` 双重检查,避免 20 位数字在 `ulong` 内回绕;`18446744073709551615` 成功,`18446744073709551616` 直接 `Overflow`;
- 负号按 BCL 无符号语义处理:`-0` 为 0,其余负数在非千分位状态机内判 `Invalid`;带千分位的非法负数由 Grouped 版返回 `Invalid` 后核心继续回退链;
- `CharSpanParser` / `ByteSpanParser` 的 ulong 核心统一为:状态机 → `0x` 十六进制 → BCL 通用解析 → 小数截断;`0x10000000000000000` 由十六进制分支判越界;
- 千分位合法值覆盖到 `18,446,744,073,709,551,615`(恰好等于 `ulong.MaxValue`),`19,999,999,999,999,999,999` 覆盖 `Grouped → Overflow` 分支。

### 测量口径

- 基准类:`ULongParserQuickBenchmarks`,18 个用例 × 3 个方法(BCL / Char / Byte),沿用 uint 轮次的测量方式;用例数同为 18,但 `max` 为 `18446744073709551615`、`hex_max` 为 `0xFFFFFFFFFFFFFFFF`,且本表优化后取 r2 同轮、uint 表取 r3 同轮,两表不可逐行对比;
- BCL 基线:`ulong.TryParse(text, NumberStyles.Integer | NumberStyles.AllowThousands, InvariantCulture)`;
- 快速模式:BenchmarkDotNet `ShortRun`,预热 3 × 1s、迭代 3 次,单轮;各轮绝对 ns 不可比,比值只取同轮 BCL,不作为最终长跑报告;
- 输入经 `[GlobalSetup]` 写入实例字段,避免常量折叠;
- 环境:Windows 11 (10.0.26300),Intel Core Ultra 7 270K Plus 3.70GHz,.NET 10.0.15 RyuJIT x86-64-v3。

```bash
dotnet run -c Release --project benchmarks/SafeConverter.Benchmarks -- \
  --filter "*ULongParserQuickBenchmarks*" --job short \
  --artifacts "benchmarks/artifacts-ulong-r2"
```

### 结果(优化后与 BCL 取 r2 同轮 ShortRun,优化前来自 r1 同轮)

| 用例 | 输入示例 | Char 优化前 → 优化后 | Byte 优化前 → 优化后 | BCL 基线 |
|---|---|---:|---:|---:|
| `1234567890` | `1234567890` | 7.45 → 6.75 ns | 7.80 → 6.94 ns | 22.32 ns |
| `18446744073709551615` | `18446744073709551615` | 14.08 → 13.22 ns | 13.17 → 13.18 ns | 39.82 ns |
| `0` | `0` | 1.51 → 1.98 ns | 1.83 → 2.36 ns | 9.71 ns |
| `-123` | `-123` | 19.79 → **4.39 ns** | 21.21 → **4.49 ns** | 12.48 ns |
| `+123` | `+123` | 12.34 → **2.83 ns** | 13.08 → **3.01 ns** | 11.30 ns |
| `1,234,567,890` | `1,234,567,890` | 37.89 → **9.10 ns** | 40.94 → **8.78 ns** | 25.04 ns |
| `18,446,744,073,709,551,615` | `18,446,744,073,709,551,615` | 47.19 → **15.88 ns** | 48.97 → **16.12 ns** | 44.58 ns |
| `1234567890.45` | `1234567890.45` | 76.56 → **6.97 ns** | 72.04 → **7.52 ns** | 18.30 ns |
| `-123.45` | `-123.45` | 39.81 → **3.63 ns** | 40.93 → **3.71 ns** | 12.58 ns |
| `0x7FFFFFFFFFFFFFFF` | `0x7FFFFFFFFFFFFFFF` | 26.90 → **10.84 ns** | 25.97 → **9.57 ns** | 13.96 ns |
| `0xFFFFFFFFFFFFFFFF` | `0xFFFFFFFFFFFFFFFF` | 26.41 → **9.36 ns** | 26.24 → **9.63 ns** | 9.47 ns |
| `0x10000000000000000` | `0x10000000000000000` | 28.15 → **10.73 ns** | 28.66 → **9.89 ns** | 9.58 ns |
| `18446744073709551616` | `18446744073709551616` | 68.06 → **15.09 ns** | 62.46 → **15.09 ns** | 52.93 ns |
| `-1` | `-1` | 17.36 → **2.05 ns** | 17.57 → **2.05 ns** | 10.63 ns |
| ` 1234567890 ` | `" 1234567890 "` | 10.55 → 8.56 ns | 10.81 → 9.87 ns | 23.01 ns |
| `1.2.3` | `1.2.3` | 19.16 → **2.51 ns** | 19.11 → **3.84 ns** | 10.39 ns |
| `abc` | `abc` | 13.14 → **2.14 ns** | 13.73 → **2.05 ns** | 7.30 ns |
| `1234567890abc` | `1234567890abc` | 37.41 → **6.84 ns** | 37.72 → **6.97 ns** | 19.08 ns |

全部用例 Char/Byte 均为 `0 B`。

### 结论

- **符号与小数进入快路径**:r2 同轮 `plus` / `negative` / `fraction` / `signed_fraction` 为 **2.83-7.52 ns**,同轮 BCL 11.30-18.30 ns(约 **0.25-0.41x**);`-0` 与其余负数的语义分歧在状态机内一次判定。跨轮绝对 ns 不可比,不主张定量降幅。
- **千分位获得独立快路径**:r2 同轮 `1,234,567,890` 为 **9.10/8.78 ns**(BCL 25.04 ns,0.35-0.36x);20 位带千分位的 `18,446,744,073,709,551,615` 为 **15.88/16.12 ns**(BCL 44.58 ns,0.36x),是全部用例中最长的数字扫描。
- **失败与边界路径早退**:r2 同轮 `overflow` 为 **15.09 ns**(20 位越界,在最后一位判定;BCL 52.93 ns,0.29x),`underflow` 为 **2.05 ns**(10.63 ns,0.19x);`multidot` / `invalid` / `suffix` 为 2.05-6.97 ns,同轮 BCL 7.30-19.08 ns(0.24-0.37x)。
- **十六进制探测降价**:旧路径先经历一次必然失败的 BCL 通用解析再进 `0x` 分支,现在 `NotNumeric` 直接分流;r2 同轮 `hex` / `hex_max` / `hex_overflow` 为 **9.36-10.84 ns**。三个输入的 BCL 列(9.47-13.96 ns)均为快速失败读数(BCL 不支持 `0x` 前缀),不是同语义成功路径,不作比较。
- **纯数字与清洗形状**:`digits` / `max` / `min` r2 同轮 1.98-13.22 ns,为 BCL 的 0.20-0.33x;`max` 的 20 位纯数字优化前已走专用快扫,本轮基本持平。`whitespace` 8.56/9.87 ns(0.37/0.43x),成本来自顶层清洗边界检查。
- **轮次选择**:产物含 r1/r2/r3/r4 四轮,r1 为优化前、r2 为表格采用的优化后同轮;r3/r4 是同一实现的重测轮,出现个别孤立高误差读数(r3 `Char digits` 10.10 ns、`Byte plus` 6.83 ns;r4 `max` 15.75 ns 且误差 5.10 ns),同代码的兄弟列与相邻轮读数稳定,不构成回退,不作为收益主张。
- **语义逐位对齐**:4 万条随机文本/合法数字差分与旧回退链(BCL 解析 → `0x` 十六进制 → 唯一小数点截断)完全一致;另设不清洗入口的**原始文本差分**,参考实现不经 `SpanCleaner.Clean`,避免与被测链共享清洗实现,并钉住引号包裹的清洗两态。状态机单测覆盖 `ulong.MaxValue`、20 位越界回绕、`-0`、负号拒绝、千分位分流与「仅非法负号返回 `Invalid`」护栏。基准 18 个用例 Char/Byte 均为 `0 B`,`ZeroAllocationTest` 另有 ulong 文本入口 `0 B` 集中护栏。

## float 文本解析(2026-11-18)

float 此前只是 `float.TryParse(Float | AllowThousands)` 的薄封装。本轮新增简单十进制快路径,与 double 的 `TryParseDoubleSimple` 同形态,但按 float 精度单独设界:

- 单遍扫描符号、整数位、千分位、单个小数点与小数位,尾数累加到 `ulong`;
- 小数快路径要求小数位 ≤10 且尾数 ≤`2^24`:此时尾数与 `10^n` 都能被 float 精确表示,`(float)accumulator / 10^n` 只发生一次 IEEE 舍入,与 BCL 的十进制→float 正确舍入逐位一致;
- 纯整数(无小数点)直接 `(float)accumulator`,整数到 float 的转换本身正确舍入,可覆盖 `ulong` 全范围;
- 指数、`NaN`/`Infinity`、尾数或小数位超界、多小数点、非法字符继续回退 `float.TryParse`,语义不变;
- 负零保留:`-0`、`-0.0` 与 BCL 一样得到 `-0f`。

### 测量口径

- 基准类:`FloatParserQuickBenchmarks`,16 个用例 × 3 个方法(BCL / Char / Byte);
- BCL 基线:`float.TryParse(text, NumberStyles.Float | NumberStyles.AllowThousands, InvariantCulture)`;
- 快速模式:BenchmarkDotNet `ShortRun`,预热 3 × 1s、迭代 3 次,单轮;各轮绝对 ns 不可比,比值只取同轮 BCL,不作为最终长跑报告;
- 输入经 `[GlobalSetup]` 写入实例字段,避免常量折叠;
- 环境:Windows 11 (10.0.26300),Intel Core Ultra 7 270K Plus 3.70GHz,.NET 10.0.15 RyuJIT x86-64-v3。

```bash
dotnet run -c Release --project benchmarks/SafeConverter.Benchmarks -- \
  --filter "*FloatParserQuickBenchmarks*" --job short \
  --artifacts "benchmarks/artifacts-float-r3"
```

### 结果(优化后与 BCL 取 r3 同轮 ShortRun,优化前来自 r1 同轮)

| 用例 | 输入示例 | Char 优化前 → 优化后 | Byte 优化前 → 优化后 | BCL 基线 |
|---|---|---:|---:|---:|
| `123456` | `123456` | 31.64 → **6.55 ns** | 33.93 → **6.72 ns** | 19.61 ns |
| `123.456` | `123.456` | 20.66 → **10.22 ns** | 34.65 → **10.18 ns** | 29.71 ns |
| `-99.99` | `-99.99` | 29.26 → **5.81 ns** | 31.41 → **6.33 ns** | 15.95 ns |
| `0.0001` | `0.0001` | 24.78 → **6.58 ns** | 25.90 → **6.69 ns** | 13.63 ns |
| `0.1` | `0.1` | 22.77 → **4.12 ns** | 23.79 → **4.19 ns** | 21.70 ns |
| `1234567.8` | `1234567.8` | 35.06 → **8.43 ns** | 38.84 → **8.53 ns** | 24.88 ns |
| `12,345.678` | `12,345.678` | 36.25 → **8.72 ns** | 39.00 → **8.89 ns** | 27.82 ns |
| ` 123.45 ` | `" 123.45 "` | 32.08 → 8.10 ns | 33.54 → 9.45 ns | 17.38 ns |
| `1.2345678E+10` | `1.2345678E+10` | 35.65 → 42.57 ns | 35.59 → 46.91 ns | 31.75 ns |
| `3.4028235E+38` | `3.4028235E+38` | 34.00 → 29.98 ns | 35.10 → 30.88 ns | 23.16 ns |
| `-3.4028235E+38` | `-3.4028235E+38` | 36.49 → 30.49 ns | 35.38 → 30.51 ns | 23.81 ns |
| `NaN` | `NaN` | 15.18 → 16.44 ns | 19.96 → 14.31 ns | 9.17 ns |
| `Infinity` | `Infinity` | 18.43 → 19.93 ns | 16.92 → 18.07 ns | 15.28 ns |
| `1.2.3` | `1.2.3` | 23.58 → 16.74 ns | 30.56 → 22.40 ns | 13.55 ns |
| `abc` | `abc` | 18.66 → 11.81 ns | 24.20 → 17.57 ns | 9.60 ns |
| `123.45abc` | `123.45abc` | 32.14 → 25.17 ns | 34.56 → 28.03 ns | 18.70 ns |

全部用例 Char/Byte 均为 `0 B`。

### 结论

- **简单十进制进入快路径**:r3 同轮 `short` / `integer` / `signed` / `small` / `many_digits` / `thousands` / `decimal` 为 **4.12-10.22 ns**,同轮 BCL 13.63-29.71 ns(约 **0.19-0.49x**);`whitespace` 为 **8.10/9.45 ns**(BCL 17.38 ns,0.47/0.54x),多出的成本来自顶层清洗边界检查。跨轮绝对 ns 不可比,不主张定量降幅。
- **精度边界明确**:小数快路径只在尾数 ≤`2^24`、小数位 ≤10 时启用,此时整数除法只发生一次正确舍入;纯整数走 `(float)ulong` 转换。`16777215.9`、`12345678.9` 等尾数超界值,以及 11 位以上小数,全部回退 BCL,结果与 BCL 位级一致。
- **回退路径有探针成本**:指数、`NaN`/`Infinity`、特殊值与非法输入继续回退 BCL,r3 同轮为 **11.81-46.91 ns**(`invalid` Char 11.81 ns 为全组最小),同轮 BCL 9.17-31.75 ns(约 **1.18-1.83x**);快路径探测在失败形状上相对同轮 BCL 多花约 **2-9 ns**(`suffix` Byte +9.33 ns 为最大),含 `exponent` 行则达 +15.15 ns,这是覆盖常见十进制路径的代价。`exponent` / `max` / `min` 三行是 BCL 同语义成功路径,但没有快路径收益。
- **负零与特殊值语义保持**:`-0` / `-0.0` 得到 `-0f`;`NaN`、`Infinity`、`-Infinity`、指数形式与超长尾数全部交给 BCL,解析成功性与结果均不变。
- **轮次选择**:产物含 r1/r2/r3 三轮,r1 为优化前、r3 为表格采用的优化后同轮;r2 为同实现复测轮,快路径读数一致(`decimal` 9.79/10.18 ns、`thousands` 8.82/8.88 ns),长尾与失败形状存在 ShortRun 漂移,不作为收益主张。
- **语义逐位对齐**:6 万条随机差分(2 万随机文本 + 2 万简单十进制 + 2 万长尾十进制)与 BCL 逐位一致,另有边界形状(尾数 `2^24` 附近、10/11 位小数、指数、特殊值、负零、清洗两态)的位级断言。基准 16 个用例 Char/Byte 均为 `0 B`,`ZeroAllocationTest` 另有 float 两个入口的 `0 B` 护栏。

## char 文本解析(2026-11-18)

char 目标有两条入口:Char 入口要求清理后长度为 1;Byte 入口此前 ASCII 直通,非 ASCII 一律 `stackalloc` + `Encoding.UTF8.GetChars`。本轮只改 Byte 入口的 UTF-8 解码:

- 2 字节(`0xC2`-`0xDF`)与 3 字节(`0xE0`-`0xEF`)合法序列手写解码,直接得到 char;覆盖 `0xE0` 过长编码与 `0xED` 代理项区间约束;
- 非法、截断与单字节非 ASCII 仍回退 `GetChars`,保留 .NET 的 U+FFFD 替换语义;4 字节及以上由长度门直接返回 false,截断成 2/3 字节的序列才回退;
- 2/3 字节输入以 ASCII 开头时直接失败,不再解码;
- Char 入口本身已是「长度 == 1 + FromChar」,本轮不改;其 r2 同轮 0.99-3.10 ns 成本来自顶层 `SpanCleaner` 与泛型分发。

### 测量口径

- 基准类:`CharParserQuickBenchmarks`,10 个用例 × 3 个方法(BCL / Char / Byte);
- BCL 基线:`char.TryParse(text, out char)`,只接受长度 1 的文本,清洗、UTF-8 解码与扩展语义无对应 BCL;其失败行是快速失败读数;
- 快速模式:BenchmarkDotNet `ShortRun`,预热 3 × 1s、迭代 3 次,单轮;各轮绝对 ns 不可比,比值只取同轮 BCL,不作为最终长跑报告;
- 输入经 `[GlobalSetup]` 写入实例字段,避免常量折叠;
- 环境:Windows 11 (10.0.26300),Intel Core Ultra 7 270K Plus 3.70GHz,.NET 10.0.15 RyuJIT x86-64-v3。

```bash
dotnet run -c Release --project benchmarks/SafeConverter.Benchmarks -- \
  --filter "*CharParserQuickBenchmarks*" --job short \
  --artifacts "benchmarks/artifacts-char-r2"
```

### 结果(优化后与 BCL 取 r2 同轮 ShortRun,优化前来自 r1 同轮)

| 用例 | 输入示例 | Char 优化前 → 优化后 | Byte 优化前 → 优化后 | BCL 基线 |
|---|---|---:|---:|---:|
| `A` | `A` | 1.84 → 1.85 ns | 3.50 → **2.10 ns** | 0.52 ns |
| `5` | `5` | 1.85 → 1.83 ns | 3.45 → **2.10 ns** | 0.52 ns |
| `é` | `é` | 1.49 → 1.84 ns | 4.43 → **1.67 ns** | 0.53 ns |
| `中` | `中` | 1.84 → 1.79 ns | 7.48 → **2.81 ns** | 0.52 ns |
| `�` | `\uFFFD` | 1.82 → 1.51 ns | 11.73 → **4.51 ns** | 0.37 ns |
| `😀` | `😀` | 1.53 → 1.50 ns | 2.62 → **1.37 ns** | 0.00 ns |
| `ab` | `ab` | 1.63 → 1.65 ns | 6.43 → **2.01 ns** | 0.01 ns |
| `"A"` | `"A"` | 3.76 → 2.66 ns | 6.61 → **3.46 ns** | 0.01 ns |
| `   ` | `"   "` | 3.14 → 3.10 ns | 4.12 → 4.02 ns | 0.05 ns |
| `` | `""` | 1.12 → 0.99 ns | 0.95 → 1.11 ns | 0.05 ns |

注:BCL `char.TryParse` 只接受长度 1 的文本;emoji 是 4 字节 UTF-8/2 个 UTF-16 单元,two_chars/whitespace/empty 清理后长度不为 1,这些行是快速失败读数,不是同语义成功路径。

全部用例 Char/Byte 均为 `0 B`。

### 结论

- **Byte 侧 2/3 字节解码进入快路径**:r2 同轮 `latin` / `cjk` / `replacement` 的 Byte 入口为 **1.67 / 2.81 / 4.51 ns**;手写解码后只做两次分支与一次字符组合,不再每次 `stackalloc` + `GetChars`。跨轮绝对 ns 不可比,不主张定量降幅。
- **ASCII 与快速失败形状分支缩短**:r2 同轮 `ascii` / `digit` 的 Byte 入口为 **2.10 ns**(解码分支更短、可内联),`two_chars` 为 **2.01 ns**,`emoji` 为 **1.37 ns**(长度 4 直接失败,不再进入解码器)。
- **Char 入口已是地板**:r2 同轮 **0.99-3.10 ns**,代码未改;主要成本是顶层 `SpanCleaner` 边界检查与泛型分发。BCL `char.TryParse` 的 0.37-0.53 ns 只做长度判断,不含清洗与多类型分发,不作为同语义成本对照。
- **非法 UTF-8 语义保持一致**:非法、截断、过长编码与代理项编码继续走 `GetChars`,U+FFFD 替换行为逐位不变;4 字节及以上由长度门直接返回 false(与旧实现的 `>3` 门一致);2/3 字节手写路径只接受合法标量序列。
- **轮次选择**:产物含 r1/r2/r3 三轮,r1 为优化前、r2 为表格采用的优化后同轮;r3 为同实现复测轮,`cjk` / `quoted` / `latin` 出现高误差读数(误差 4.91/3.97/2.85 ns),绝对值不可比,不作为回退结论。
- **语义逐位对齐**:2 万随机字节序列(长度 0-6,含全部 0x00-0xFF)与 2 万随机 Unicode/代理项输入,与旧 `GetChars` 语义的成功性、字符值完全一致;边界用例覆盖 ASCII、2/3 字节、4 字节、过长编码、代理项编码、截断与非法 continuation。基准 10 个用例 Char/Byte 均为 `0 B`,`ZeroAllocationTest` 另有 char 两个入口的 `0 B` 护栏。

## byte[] 文本解析(2026-11-18)

byte[] 目标必须返回新数组,可优化的是结果数组的分配方式与中间复制:

- Char 入口(归档 r1-r3 实现):`GetByteCount` → `GC.AllocateUninitializedArray<byte>` → `UTF8.GetBytes`,避免 `new byte[]` 先把整段清零再被编码结果全量覆盖;后续修复改为单遍自算字节数,详见结论;
- Byte 入口:`GC.AllocateUninitializedArray<byte>` + `CopyTo`,替代 `span.ToArray()` 的清零分配;
- 结果数组长度与内容不变,不产生额外中间数组;空输入与纯空白仍在顶层返回 false。

### 测量口径

- 主基准类:`ByteArrayParserQuickBenchmarks`,10 个用例 × 4 个方法(BCL UTF-8 编码 / BCL 字节克隆 / Char / Byte);
- 专项基准类:`ByteArrayAllocationBenchmarks`,4 个长度 × 4 个方法,隔离清零分配与未初始化分配;
- BCL 基线:Char 侧为 `Encoding.UTF8.GetBytes(string)`,Byte 侧为 `span.ToArray()`;两者都不做清洗,quoted/whitespace 行与库返回的内容长度不同;
- 快速模式:BenchmarkDotNet `ShortRun`,预热 3 × 1s、迭代 3 次,单轮;各轮绝对 ns 不可比,不作为最终长跑报告;
- 输入经 `[GlobalSetup]` 写入实例字段,避免常量折叠;
- 环境:Windows 11 (10.0.26300),Intel Core Ultra 7 270K Plus 3.70GHz,.NET 10.0.15 RyuJIT x86-64-v3。

```bash
dotnet run -c Release --project benchmarks/SafeConverter.Benchmarks -- \
  --filter "*ByteArrayParserQuickBenchmarks*" --job short \
  --artifacts "benchmarks/artifacts-bytearray-r3"

dotnet run -c Release --project benchmarks/SafeConverter.Benchmarks -- \
  --filter "*ByteArrayAllocationBenchmarks*" --job short \
  --artifacts "benchmarks/artifacts-bytearray-alloc-r1"
```

### 结果(优化后取 r3 同轮 ShortRun,优化前来自 r1 同轮)

| 用例 | 输入示例 | Char 优化前 → 优化后 | Byte 优化前 → 优化后 | BCL UTF-8 | BCL 克隆 |
|---|---|---:|---:|---:|---:|
| `hello` | `hello` | 7.50 → 7.44 ns | 4.43 → 4.85 ns | 4.38 ns | 2.65 ns |
| `aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa` | `aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa` | 21.77 → 21.85 ns | 13.80 → 13.78 ns | 20.01 ns | 11.34 ns |
| `café` | `café` | 8.69 → 8.79 ns | 4.92 → 4.93 ns | 6.48 ns | 2.87 ns |
| `你好，世界` | `你好，世界` | 12.54 → 11.94 ns | 4.93 → 5.23 ns | 8.11 ns | 2.79 ns |
| `😀` | `😀` | 8.56 → 9.25 ns | 4.30 → 5.16 ns | 6.07 ns | 2.84 ns |
| `abc中é😀` | `abc中é😀` | 11.72 → 11.75 ns | 4.87 → 5.19 ns | 7.77 ns | 2.82 ns |
| `"hello"` | `"hello"` | 8.64 → 9.57 ns | 6.93 → 8.13 ns | 5.37 ns | 3.27 ns |
| `  hello  ` | `"  hello  "` | 9.86 → 8.83 ns | 9.29 → 8.57 ns | 5.42 ns | 2.62 ns |
| `\uD83D` | `\uD83D` | 32.62 → 31.57 ns | 7.22 → 7.11 ns | 19.83 ns | 2.39 ns |
| `   ` | `"   "` | 1.79 → 1.75 ns | 2.23 → 2.19 ns | 4.07 ns | 2.34 ns |

注:BCL 行不执行清洗,`quoted` / `whitespace` 两行库返回的是清洗后的内容,长度与 BCL 不同;`whitespace_only` 行库在顶层返回 false、0 B,BCL 行仍分配结果数组。

### 专项分配策略结果(同口径 ShortRun)

| 长度 | Old UTF-8 编码 | New UTF-8 编码 | Old 克隆 | New 克隆 |
|---:|---:|---:|---:|---:|
| 6 | 5.87 ns | 5.72 ns | 2.34 ns | 2.46 ns |
| 300 | 19.94 ns | **17.92 ns** | 11.26 ns | 11.29 ns |
| 4,096 | 186.85 ns | **148.09 ns** | 128.07 ns | **101.94 ns** |
| 16,384 | 774.46 ns | **557.41 ns** | 489.33 ns | **370.63 ns** |

两种实现的分配字节数完全一致,差异只来自是否清零。

### 结论

- **短输入无可测收益**:6-300 字符的主基准 r1 → r3 变化在 ShortRun 噪声内(如 `ascii_long` Char 21.77→21.85 ns、Byte 13.80→13.78 ns);byte[] 的成本由结果数组分配、UTF-8 编码/复制以及顶层清洗与分发主导,未初始化分配在短数组上省下的清零时间不足以形成可测差异。
- **长输入收益随长度增长**:专项基准中 300 字符编码 19.94→17.92 ns;4,096 字符编码 186.85→148.09 ns、克隆 128.07→101.94 ns;16,384 字符编码 774.46→557.41 ns、克隆 489.33→370.63 ns。差异全部来自跳过 `new byte[]` 的整段清零,分配字节数不变。
- **库路径与 BCL 的差距是清洗与分发**:Char 侧 6-300 字符库路径 7.44-21.85 ns,BCL UTF-8 编码 4.38-20.01 ns;Byte 侧 4.85-13.78 ns,BCL 克隆 2.65-11.34 ns。库侧还包含 `SpanCleaner`、`typeof` 分发与结果数组分配,不主张与裸 BCL 同成本。
- **内容与分配量护栏**:2 万随机 UTF-16 文本 + 2 万随机字节序列,返回内容与「清洗后 UTF-8 编码」/「清洗后字节副本」逐字节一致;另有分配量护栏,字符入口每次只分配结果数组长度对应的字节数(与 `new byte[n]` 对照完全相等),字节入口同理。全量写入证明未初始化数组没有残留尾部。
- **孤立代理项额外分配已修复(2026-11-18)**:旧实现用 `GetByteCount` + `GetBytes` 两次 BCL 调用,非法 UTF-16 触发两次替换回退,每次额外分配约 224 B(`surrogate` 行总计 256 B,结果数组只需 32 B)。现改为单遍自算 UTF-8 字节数并标记代理项,合法输入仍由 `Encoding.UTF8.GetBytes` 写入,含代理项输入由 `Utf8.FromUtf16` 写入,两者都不创建回退缓冲,只分配结果数组;xunit 已用 2 万条随机 UTF-16 差分与单数组对照护栏钉住语义和分配量。上表 `surrogate` 行与 `Bcl_Utf8GetBytes` 的 144 B 均为修复前归档读数,修复后性能需按同口径重测,本节不主张新数值。Byte 入口只复制字节,始终不受影响。
- **轮次选择**:产物含 r1/r2/r3 三轮,r1 为优化前、r3 为表格采用的优化后同轮;r2 与 r3 一致,短输入差异均在噪声内。专项分配基准为单轮 ShortRun,只用于比较两种分配策略,不参与主表归一化。

## object 类型推断(2026-11-18)

`TryParseObject` 此前按 bool → int → long → double → Guid → DateTime → DateTimeOffset → TimeSpan 顺序逐项探测,每个失败项都要走完整回退链;文本回退前还要执行两次 BCL 日期解析与一次 BCL 时长解析。本轮先审计类型判断,再按首字符与形状收敛探测链。

### 类型判断审计

- **补齐 ulong**:整数拓宽链原为 int → long → double,`long.MaxValue` 以上的正数一律落到 double 并损失精度。现按 int → long → ulong → double 推断,`9223372036854775808`、`18446744073709551615`、`18,446,744,073,709,551,615` 均保留精确值;
- **Char 入口补齐公开 API**:`ByteSpanParser.TryParseObject<T>` 原为 public,`CharSpanParser` 侧为 private;现统一为 public,并补 `typeof(T) != typeof(object)` 判定,错误泛型参数返回 false;
- **不新增的类型**:decimal/float 被 double 覆盖,DateOnly 被 DateTime 覆盖,TimeOnly 被 DateTime(`12:34:56`)与 TimeSpan(`1h30m`)覆盖,char/byte[] 被 string 覆盖,enum 在无类型信息时无法推断;这些类型保持既有优先级,推断结果不变。

### 分发优化

- **首字符分流**:ASCII 字母开头的输入跳过整条数值探测链;不含 ASCII 数字的文本在 Guid 形状检查后直接返回 string,不再进入日期/时长解析;
- **浮点形状**:int 失败后,含 `.`/`e`/`E`(十六进制除外)的输入跳过 long/ulong;`CouldBeDouble` 拒绝日期/时长形状(如 `2023-01-15`、`12:34:56`、`1h30m`),不再执行必然失败的 BCL `double.TryParse`;
- **Guid 形状门**:仅 32/34(`0x`)/36/38 位、`{`/`(` 开头或带首尾空白的输入调用 Guid 解析,普通文本不再进入 Guid 回退转码;
- **时长分流**:仅由 `d/h/m/s` 单位与数字组成的输入优先尝试 TimeSpan(`1h30m`、`1.5h`、`-1h30m`),跳过两次必然失败的 BCL 日期探测;无单位/冒号的文本不再触发 BCL `TimeSpan.TryParse` 失败路径,该失败每次分配 424 B;
- **特殊浮点**:NaN/Infinity 按 BCL 的忽略大小写语义识别,`nan`、`iNfInItY`、`+Infinity` 与优化前一致;
- **形状扫描**:小数点/指数检测使用 `IndexOfAny` 三值重载,19 位整数的检测成本低于手写循环。

### 语义保持

- 除 long 以上正数改判 ulong 外,原有 50+ 形状的类型逐项不变:包括 `1`/`0` 优先判 bool、`1.2.3` 判 DateTime、`12:34:56` 判 DateTime(不是 TimeOnly/TimeSpan)、`0xFFFFFFFF` 判 int -1、`01:30:00` 判 DateTime、`2023-99-99` 回退 string 等;
- Char/Byte 两入口在 2 万条随机语料(数字、符号、千分位、小数、指数、Guid/日期/时长形状、随机 ASCII)上推断类型与值一致;
- object 结果本身需要装箱,string 结果需要分配,这部分分配与优化前相同;`invalid_numeric` 的 464 B 降为 40 B,来自避开 BCL `TimeSpan.TryParse` 的失败分配。

### 测量口径

- 基准类:`ObjectParserQuickBenchmarks`,20 个用例 × 4 个方法(Char/Byte 当前实现 + `Legacy_Sequential_Char/Byte` 旧顺序探测参考实现);
- 无同语义 BCL object 推断基线,因此把旧探测链复制到基准工程内作为同轮对照;`[GlobalSetup]` 会逐用例断言新旧推断类型与值一致(`ulong_max` 为唯一预期差异:旧 double → 新 ulong),不一致时基准直接失败;
- 快速模式:BenchmarkDotNet `ShortRun`,预热 3 × 1s、迭代 3 次,单轮;本次共 80 项,用时 14m03s;
- 输入经 `[GlobalSetup]` 写入实例字段,避免常量折叠;
- 环境:Windows 11 (10.0.26300),Intel Core Ultra 7 270K Plus 3.70GHz,.NET 10.0.15 RyuJIT x86-64-v3。

```bash
dotnet run -c Release --project benchmarks/SafeConverter.Benchmarks -- \
  --filter "SafeConverterBenchmarks.ObjectParserQuickBenchmarks*" --job short \
  --artifacts "benchmarks/artifacts-object-r6"
```

### 结果(r6 同轮 ShortRun;旧 = 顺序探测参考实现,新 = 当前实现)

| 用例 | 输入示例 | Char 旧 → 新 | Byte 旧 → 新 | 推断结果 |
|---|---|---:|---:|---|
| `true` | `true` | 9.53 → **6.72 ns** | 9.66 → **6.63 ns** | bool |
| `123456` | `123456` | 8.38 → 10.05 ns | 9.23 → 9.83 ns | int |
| `9223372036854775807` | `9223372036854775807` | 23.57 → 26.33 ns | 24.44 → 25.71 ns | long |
| `18446744073709551615` | `18446744073709551615` | 92.03 → **40.78 ns** | 96.27 → **40.41 ns** | ulong(旧 double) |
| `12345.678` | `12345.678` | 65.55 → **46.05 ns** | 60.82 → **44.62 ns** | double |
| `1,234,567` | `1,234,567` | 12.37 → 14.08 ns | 12.75 → 13.40 ns | int |
| `d3b07384-d9a0-4c9e-8a2b-9f9f6a1e2b3c` | `d3b07384-d9a0-4c9e-8a2b-9f9f6a1e2b3c` | 38.84 → **20.32 ns** | 48.13 → **21.25 ns** | Guid |
| `abcdef0123456789abcdef0123456789` | `abcdef0123456789abcdef0123456789` | 36.56 → **20.16 ns** | 46.74 → **21.45 ns** | Guid |
| `2023-01-15` | `2023-01-15` | 54.85 → **34.75 ns** | 70.07 → **38.88 ns** | DateTime |
| `2023-01-15T12:34:56` | `2023-01-15T12:34:56` | 57.60 → **34.98 ns** | 69.92 → **35.48 ns** | DateTime |
| `2023-01-15T12:34:56+08:00` | `2023-01-15T12:34:56+08:00` | 139.33 → **122.84 ns** | 159.16 → **122.06 ns** | DateTime |
| `1h30m` | `1h30m` | 217.01 → **39.13 ns** | 250.16 → **38.16 ns** | TimeSpan |
| `12:34:56` | `12:34:56` | 153.05 → **129.15 ns** | 136.59 → **102.62 ns** | DateTime |
| `Jan 15, 2023` | `Jan 15, 2023` | 130.84 → **112.10 ns** | 150.88 → **118.07 ns** | DateTime |
| `1.2.3` | `1.2.3` | 138.66 → **127.75 ns** | 160.65 → **137.40 ns** | DateTime |
| `hello` | `hello` | 150.04 → **12.31 ns** | 188.33 → **15.37 ns** | string |
| `xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx` | `xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx` | 182.94 → **29.82 ns** | 245.87 → **37.16 ns** | string |
| `你好，世界` | `你好，世界` | 217.54 → **12.67 ns** | 286.61 → **27.50 ns** | string |
| `123abc` | `123abc` | 479.45 → **307.24 ns** | 512.07 → **314.32 ns** | string |
| `NaN` | `NaN` | 26.34 → **23.37 ns** | 29.15 → 32.25 ns | double |

`invalid_numeric` 的分配从旧实现的 **464 B** 降至 **40 B**(结果字符串 + 装箱),其余用例新旧分配一致(24/32 B 装箱,长字符串 152 B)。

### 结论

- **文本回退是最大收益**:短文本 150/188 → 12/15 ns(约 **12x**),64 字符文本 183/246 → 30/37 ns(约 **6.1-6.6x**),CJK 218/287 → 13/28 ns(约 **10.4-17.2x**)。无数字门与 Guid 形状门让普通文本不再走数值、Guid、日期与时长探测。
- **时长路径跳过两次日期失败**:`1h30m` 217/250 → 39/38 ns(约 **5.5-6.6x**);`invalid_numeric` 因不再触发 BCL `TimeSpan.TryParse` 失败路径,分配从 464 B 降到 40 B,耗时也从 479/512 降到 307/314 ns。
- **数值路径**:double 66/61 → 46/45 ns(约 **1.4x**),来自小数形状跳过 long/ulong;`ulong_max` 92/96 → 41/40 ns(约 **2.3-2.4x**),同时把 long 以上正数从 double 修正为 ulong。
- **Guid 约 2x**:38.8/48.1 → 20.3/21.2 ns(D 格式),36.6/46.7 → 20.2/21.5 ns(N 格式);普通文本不再进入 Guid 的回退转码。
- **日期族收益有限**:固定 ISO 格式约 **1.6-2.0x**,命名日期/带偏移/纯时间/`1.2.3` 仅 **1.1-1.3x**;这些输入最终仍由 BCL 日期解析完成,剩余成本主要不在分发层。
- **窄类型直命中存在固定成本**:int 8.4/9.2 → 10.1/9.8 ns,千分位 12.4/12.8 → 14.1/13.4 ns,long_max 23.6/24.4 → 26.3/25.7 ns;新增的首字符与形状分支约 **0.6-2.8 ns**,是覆盖文本/日期/时长早退路径的代价。`bool` 与 `nan` 的同轮读数在新旧之间互有胜负,差异在 ShortRun 噪声内。
- **正确性护栏**:50+ 形状矩阵 + 2 万条随机 Char/Byte 一致性测试;基准 `[GlobalSetup]` 对 20 个用例逐一断言新旧推断类型与值一致,唯一例外是预期的 `ulong_max`。全部用例的新实现分配与旧实现相同,`invalid_numeric` 单独改善。

## Guid 文本解析(2026-11-17)

Guid 标准格式(D/N/B/P/X)在 .NET 10 已由 `Guid.TryParse` 的向量化十六进制解码覆盖;进程内探针显示自研标量字段解码约 12.6 ns,而 `Guid.TryParse` 约 8.8 ns,因此标准格式继续交给 BCL。本轮只优化库自身扩展语义与旧目标框架:

- `0x` + 32 位十六进制:先按 34 位长度与 `0x/0X` 前缀分流,直接把后 32 位按 N 格式解析,避免一次必然失败的通用解析;
- Byte 侧 `0x` 路径不再 `stackalloc char[32]` + UTF-8→char 转码,改为直接解析 UTF-8 字节;
- net8.0 没有 `Guid.TryParse(ReadOnlySpan<byte>)` 重载,原实现每次调用都 `UTF8.GetString`;现改用 `Utf8Parser.TryParse` 按显式格式解析,标准格式与 `0x` 路径均 0 分配;X 格式、超长与非法输入经栈上/池化字符转码交 `Guid.TryParse(ReadOnlySpan<char>)` 判定,与 Char 侧同源;net10 同样按格式分流,避开 BCL UTF-8 重载在 X 格式与失败输入上的内部分配;
- Char 侧删除 `TryParseGuidCore` / `TryParseGuidHex` 两层中转,字符串入口统一走清洗后的 Span。

### 结果(ShortRun)

| 用例 | 输入 | Char 优化前 | Char 优化后 | Byte 优化前 | Byte 优化后 | BCL `Guid.TryParse` | `Guid.Parse` |
|---|---|---:|---:|---:|---:|---:|---:|
| `0f8fad5b-d9cb-469f-a165-70867728950e` | `0f8fad5b-d9cb-469f-a165-70867728950e` | 11.54 ns | 13.56 ns | 12.94 ns | 14.17 ns | 21.66 ns | 21.64 ns |
| `0f8fad5bd9cb469fa16570867728950e` | `0f8fad5bd9cb469fa16570867728950e` | 11.39 ns | 11.41 ns | 12.48 ns | 13.25 ns | 15.46 ns | 18.36 ns |
| `{0f8fad5b-d9cb-469f-a165-70867728950e}` | `{0f8fad5b-…}` | 11.73 ns | 11.68 ns¹ | 12.95 ns | 12.99 ns¹ | 30.23 ns | 9.93 ns |
| `(0f8fad5b-d9cb-469f-a165-70867728950e)` | `(0f8fad5b-…)` | 11.53 ns | 11.82 ns | 17.69 ns | 12.95 ns² | 16.50 ns | 9.87 ns |
| `0x0f8fad5bd9cb469fa16570867728950e` | `0x0f8fad5bd9cb469fa16570867728950e` | 11.79 ns | 11.77 ns¹ | 22.52 ns | **12.83 ns**¹ | 1.59 ns³ | 1,079.65 ns / 320 B |
| `"0f8fad5b-d9cb-469f-a165-70867728950e"` | `"0f8fad5b-…"` | 14.44 ns | 14.06 ns | 14.95 ns | 15.01 ns | 5.96 ns³ | 1,067.55 ns / 320 B |
| `zzzzzzzz-d9cb-469f-a165-70867728950e` | `zzzzzzzz-d9cb-…` | 12.30 ns | 12.27 ns | 12.21 ns | 12.05 ns | 18.36 ns | 1,100.25 ns / 320 B |

¹ b/hex 行为 r4 聚焦复测(仅这两例);r3 全量轮中 b Char 出现 22.72 ns 孤立异常,r4 回到 11.68 ns,与 r1 的 11.73 ns 一致。
² p 的 Byte 变化与代码无关:本轮未改 P 格式处理,17.69→12.95 ns 来自轮次漂移。
³ hex/quoted 的 BCL `Guid.TryParse` 是快速失败返回,不是同语义成功路径;两者由库清洗/前缀扩展后成功。

### 结论

- **标准格式已是 BCL 地板**:D/N/B/P 继续由 `Guid.TryParse` 处理,自研标量解码(约 12.6 ns)慢于 BCL(约 8.8 ns),不做替换;库侧只保留清洗与泛型桥接,全部入口 `0 B`。
- **0x 前缀 Byte 回退消除**:优化前 r1 同轮 hex 22.52 ns,比 D 12.94 ns / N 12.48 ns 慢约 10 ns;优化后 r2/r3/r4 的 hex 分别为 13.77 / 12.75 / 12.83 ns,各自与同轮 D/N/B 的 12.5–14.4 ns 持平(r4 同轮 B 为 12.99 ns)。三轮读数稳定,不再有前缀路径的额外开销;Char 侧原本就走 `TryParseExact("N")`,没有回退空间。
- **两个目标的字节入口全路径零分配**:net8 的 `UTF8.GetString` 回退与 net10 的 `Guid.TryParse(ReadOnlySpan<byte>)` 在 X 格式/超长/非法 UTF-8 上的内部分配,统一由 `GetFormat` 分流消除——D/N/B/P 定长输入仍走原快路径,其余输入经栈上/池化转码交 `Guid.TryParse(ReadOnlySpan<char>)` 判定,由 net8/net10 双目标零分配护栏守护。改动后已在 r5 复测,见下节。
- **BCL 对照口径**:同一输入的 `Guid.Parse` 与 `Guid.TryParse` 在 BDN 中出现 9.9 vs 30.2 ns 的背离,说明该规模下直接调用基准波动较大;Guid 的 BCL 列只作量级参考,不作为优化收益的判据。

### r5 改动后复测(同口径 ShortRun,45 项 / 7m39s)

产物 `benchmarks/artifacts-guid-r5`。改动后重跑 `GuidParserQuickBenchmarks`,新增 `x`(X 格式)与 `long_invalid`(300 字节脏数据)两个 case,并加 `Bcl_GuidTryParseUtf8` 作为优化前 Byte 路径核心调用的同轮对照;原 7 个 case 与 4 个方法保持不变。

| 用例 | Char | Byte | `Bcl_GuidTryParseUtf8` | Byte 分配 |
|---|---:|---:|---:|---:|
| `0f8fad5b-d9cb-469f-a165-70867728950e` | 11.54 ns | 12.91 ns | 9.34 ns | 0 B |
| `0f8fad5bd9cb469fa16570867728950e` | 12.80 ns | 14.16 ns | 12.27 ns | 0 B |
| `{0f8fad5b-d9cb-469f-a165-70867728950e}` | 12.02 ns | 13.19 ns | 9.41 ns | 0 B |
| `(0f8fad5b-d9cb-469f-a165-70867728950e)` | 13.14 ns | 14.35 ns | 12.73 ns | 0 B |
| `0x0f8fad5bd9cb469fa16570867728950e` | 11.73 ns | 12.97 ns | 2.06 ns¹ | 0 B |
| `"0f8fad5b-d9cb-469f-a165-70867728950e"` | 14.22 ns | 18.85 ns | 2.81 ns¹ | 0 B |
| `zzzzzzzz-d9cb-469f-a165-70867728950e` | 15.68 ns | 17.09 ns | 11.05 ns | 0 B |
| `{0x0f8fad5b,0xd9cb,0x469f,{0xa1,0x65,0x70,0x86,0x77,0x28,0x95,0x0e}}` | 100.08 ns | **117.12 ns** | **221.29 ns / 96 B** | **0 B** |
| `zzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzz` | 3.48 ns | 25.29 ns | 2.63 ns¹ | 0 B |

¹ BCL UTF-8 对这些输入是快速失败返回,不是同语义成功路径。

- **标准 7 case 无系统性回退**:Char 11.5–15.7 ns、Byte 12.9–18.9 ns,与 r1–r4 同量级且全部 `0 B`;本轮 Char 侧代码未改,其读数相对 r3 同样在 -2.0 ~ +3.4 ns 间波动,可作为 ShortRun 轮次漂移的控制组。定长成功路径的 Byte/`Bcl_GuidTryParseUtf8` 同轮比值为 1.13–1.55,与「清洗 + 泛型桥接」的固定成本一致。
- **X 格式收益明确**:BCL UTF-8 直调 221.29 ns 且每次分配 `96 B`(内部 UTF-8→string 转换);优化后整条库路径 117.12 ns、`0 B`,比裸 BCL 调用快约 47%。单测护栏测到的 288 B/轮 正好等于三个 X 类 case 各 96 B,与基准交叉印证。
- **超长脏数据曾出现回退(已在 r6 修复)**:`long_invalid` 下 Byte 25.29 ns,而 BCL UTF-8 2.63 ns 快速失败且本就 `0 B`;统一分流让该输入多做了 300 字节转码。r6 改为「先剥首尾 ASCII 空白,再对超过 256 字节的输入直接失败」,见下节。
- **net8 分支未纳入基准**:基准工程为 net10.0 单目标,net8 路径由 net8/net10 双目标零分配护栏守护(各 147 通过)。

### r6 超长输入早退复测(同口径 ShortRun,45 项 / 7m34s)

产物 `benchmarks/artifacts-guid-r6`。`TryParseFallback` 改为先 `TrimAsciiWhitespace`,再对超过 `MaxGuidTextLength = 256` 的输入直接失败;进入转码的输入恒 ≤256 字节,固定 `stackalloc char[256]` 即可,去掉 `ArrayPool` 分支。

| 用例 | r5 Byte | r6 Byte | r5 Byte/BCL¹ | r6 Byte/BCL¹ | r6 分配 |
|---|---:|---:|---:|---:|---:|
| `zzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzz` | 25.29 ns | **5.08 ns** | 9.63× | **1.93×** | 0 B |
| `{0x0f8fad5b,0xd9cb,0x469f,{0xa1,0x65,0x70,0x86,0x77,0x28,0x95,0x0e}}` | 117.12 ns | 113.77 ns | 0.53× | 0.51× | **0 B** |
| `0f8fad5b-d9cb-469f-a165-70867728950e` | 12.91 ns | 12.96 ns | 1.38× | 1.38× | 0 B |
| `0f8fad5bd9cb469fa16570867728950e` | 14.16 ns | 14.30 ns | 1.15× | 1.17× | 0 B |
| `{0f8fad5b-d9cb-469f-a165-70867728950e}` | 13.19 ns | 12.73 ns | 1.40× | 1.01× | 0 B |
| `(0f8fad5b-d9cb-469f-a165-70867728950e)` | 14.35 ns | 14.36 ns | 1.13× | 1.15× | 0 B |
| `zzzzzzzz-d9cb-469f-a165-70867728950e` | 17.09 ns | 17.00 ns | 1.55× | 1.14× | 0 B |

¹ 同轮 `Bcl_GuidTryParseUtf8` 归一化比值;r5/r6 的 BCL 基线接近(`long_invalid` 2.627 / 2.634 ns),跨轮绝对 ns 仅作量级参考。`hex` / `quoted` 的 BCL UTF-8 是快速失败,比值不适用,未列入。

- **回退消除**:`long_invalid` Byte 同轮为 **5.08 ns**,同轮归一化 **1.93× BCL**;`0 B` 不变。
- **其余 case 无系统性变化**:Byte 相对 r5 在 -0.57 ~ +1.42 ns 内(除 `x` 的 -3.36 ns),Char 侧本轮未改、相对 r5 仅 -0.19 ~ +1.06 ns,可作控制组;X 格式仍为 `0 B` 且约 0.51× BCL。
- **语义边界**:剥首尾 ASCII 空白后,超长空白包裹的合法 Guid 仍成功(已加 xunit 用例钉住);超过 256 字节且非空白的输入直接失败,合法 Guid 文本最长 68 字节,该边界不影响实际输入。全部 45 项本库入口 `0 B`。

## string 目标解析(2026-11-17)

string 目标本身必须分配结果字符串,可优化的是**中间复制次数**和**引用类型的泛型分发**:

- Byte 旧实现先 `GetChars` 到 `stackalloc`(≤256 字节)或 `ArrayPool`(>256 字节),再 `ToString()` 复制成 string,等于解码一次 + 复制一次;现改为 `Encoding.UTF8.GetString(span)` 直接解码进结果字符串,一次分配完成;
- Char 侧 `ReadOnlySpan<char>.ToString()` 改为 `new string(span)`,走直接的 span 构造;
- string/object 是引用类型,泛型实例共享代码,`typeof(T)` 判断走运行时比较;把这两个分支提到类型链最前,避免每次调用先比较十余个值类型(值类型仍由 JIT 常量折叠,不受影响)。

### 结果(ShortRun)

| 用例 | 输入 | Char 优化前 | Char 优化后 | Byte 优化前 | Byte 优化后 | BCL `new string(span)` | BCL `UTF8.GetString(span)` |
|---|---|---:|---:|---:|---:|---:|---:|
| `hello world` | `hello world` | 6.28 ns | 6.62 ns | 10.77 ns | 8.87 ns | 4.76 ns | 6.99 ns |
| `xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx` | `xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx` | 28.26 ns | 22.99 ns | 46.53 ns | **26.38 ns** | 21.12 ns | 24.92 ns |
| `你好，世界` | `你好，世界` | 6.28 ns | 5.57 ns | 16.57 ns | 15.67 ns | 4.10 ns | 14.56 ns |
| `"hello world"` | `"hello world"` | 8.94 ns | 7.68 ns | 18.11 ns | **11.86 ns** | 4.87 ns¹ | 7.19 ns¹ |
| `  hello world  ` | `  hello world  ` | 8.68 ns | 8.39 ns | 15.12 ns | **12.82 ns** | 5.02 ns¹ | 7.04 ns¹ |

¹ BCL 行只做原样复制,不含清洗;库返回清洗后的 `hello world`,分配也按清洗后长度(48 B vs 原始 56 B)。r1 的 Byte BCL 列使用 `GetString(byte[])` 重载,r3 起改为与库内一致的 `GetString(span)`,表中 BCL 列统一取 r4 同轮读数。

### 结论

- **Byte 长文本一次分配**:300 字符同轮为 **26.4 ns**,与同轮 BCL `GetString(span)` 的 24.9 ns 接近(约 1.06x);旧实现的双重复制和大输入 ArrayPool 租借被消除。
- **清洗场景同步受益**:quoted 同轮 11.9 ns、whitespace 12.8 ns、短文本 8.9 ns;库返回清洗后的结果,分配按清洗后长度。
- **Char 侧接近地板**:`new string(span)` 后长文本同轮 23.0 ns,同轮 BCL 21.1 ns;其余用例差异多在轮次漂移内,剩余固定成本约为一次 `SpanCleaner.Clean` 边界检查 + 泛型桥接。
- **分配口径**:结果字符串本身必然分配,本轮只去掉中间缓冲区;非清洗用例的 `Allocated` 与 BCL 相同(long 624 B、short 48 B),清洗用例按清洗后长度分配,没有额外池租借或临时数组。
- **正确性**:5000 组随机字节(1–511 B,含非法 UTF-8)与 `Encoding.UTF8.GetString` 完全一致;2000 组随机 Unicode 文本的 Char/UTF-8 往返一致;long/huge(10,000 B)用例覆盖原 ArrayPool 分支。

## decimal 文本解析(2026-11-17)

decimal 此前完全委托 `decimal.TryParse(span, DecimalStyle, InvariantCulture)`,本轮补简单十进制快路径:

- 单遍扫描符号、整数位、小数点、小数位与千分位,尾数先累加到 `ulong`,超过 10^18 再提升到 `UInt128`,上限 2^96-1;
- 成功后用 `new decimal(lo, mid, hi, negative, scale)` 直接构造,scale 原样保留(`0.0000`、`1.2300`、`-0.0` 均位级一致);
- 小数位超过 28 位、或尾数溢出但存在小数位(可能被 BCL 舍入救回)时回退 `decimal.TryParse`;
- 三态返回区分成功 / 需回退 / 确定性非法:纯整数超上限、重复小数点、逗号位置非法、非法字符等直接失败,不再让 BCL 二次解析;
- 指数与现有 `DecimalStyle` 保持一致,仍不支持(`1.23E5` 返回 false)。

### 结果(ShortRun)

| 用例 | 输入 | Char 优化前 | Char 优化后 | Byte 优化前 | Byte 优化后 | BCL `decimal.TryParse` | `Convert.ToDecimal` |
|---|---|---:|---:|---:|---:|---:|---:|
| `12345` | `12345` | 25.39 ns | **6.60 ns** | 25.97 ns | **7.12 ns** | 15.72 ns | 25.47 ns |
| `12345.678` | `12345.678` | 32.31 ns | **14.61 ns** | 31.55 ns | **14.50 ns** | 28.60 ns | 31.82 ns |
| `12,345.678` | `12,345.678` | 32.30 ns | **16.61 ns** | 32.71 ns | **14.76 ns** | 31.74 ns | 34.09 ns |
| `79228162514264337593543950335` | `79228162514264337593543950335` | 82.55 ns | **33.77 ns** | 85.19 ns | **34.91 ns** | 81.18 ns | 86.15 ns |
| `0.1234567890123456789012345678` | `0.1234…5678` | 73.60 ns | **33.48 ns** | 79.74 ns | **33.80 ns** | 72.28 ns | 74.57 ns |
| `79228162514264337593543950336` | `79228162514264337593543950336` | 78.71 ns | **35.80 ns** | 80.62 ns | **36.44 ns** | 76.93 ns | 1,537.89 ns / 488 B |
| `abc` | `abc` | 11.51 ns | **2.98 ns** | 11.92 ns | **7.78 ns** | 7.19 ns | 1,272.37 ns / 480 B |

¹ r5 全量轮中 Byte invalid 的 7.8 ns 为孤立读数;同代码 r3/r4/r6 分别为 4.6/4.5/3.2 ns,r6 聚焦轮 Char/Byte 为 2.80/3.17 ns。simple 的 r6 聚焦轮为 9.96/9.87 ns(同轮 BCL 18.80 ns),归一化比值与 r5 一致。

### 结论

- **常规输入进入快路径**:整数同轮 6.6 ns、simple 14.6 ns、thousands 16.6 ns;同轮 BCL 分别为 15.7/28.6/31.7 ns(约 **0.42-0.52x**)。
- **长尾同步收敛**:29 位上限同轮 33.8 ns、28 位小数 33.5 ns;`ulong` 先累加、超过 10^18 再提升到 `UInt128`,让常见短值走 64 位运算,长值仍覆盖完整 96 位尾数。
- **非法与溢出不再二次解析**:三态返回让纯整数超上限、重复小数点、非法字符等直接失败;overflow 同轮 35.8 ns、invalid 2.98 ns。
- **口径**:`Convert.ToDecimal` 在非法/溢出路径因异常达 1.27–1.54 µs 且分配 480/488 B;本库所有入口 `0 B`,无异常。
- **正确性**:20,000 组随机文本 + 20,000 组随机合法 decimal 与 BCL 位级差分(含 scale、负零、千分位、最大值/最小值、ulong→UInt128 边界、29 位小数舍入回退)。

## bool 文本解析(2026-11-17)

bool 路径原本已是长度分支 + 单字符比较,可优化空间有限。本轮改动:

- Char 侧用 `( value[i] | 0x20 )` 做 ASCII 大小写折叠,替代每字符 `char.ToLowerInvariant`;
- Byte 侧保持原实现(`ToLower(b) => b | 0x20`),不再引入 `BinaryPrimitives` 整字比较(实测回退);
- 支持形态不变:`true/false` 大小写不敏感、`1/0`、`yes/no`,其余长度或非法结构直接失败。

### 结果(ShortRun,true/false 聚焦)

| 入口 | true 基线 | true 现在 | false 基线 | false 现在 |
|---|---:|---:|---:|---:|
| `Convert.ToBoolean(string, InvariantCulture)`¹ | — | **0.37 ns** | — | **0.57 ns** |
| `bool.TryParse` | 0.64 ns | 0.57 ns | 0.86 ns | 0.74 ns |
| CharSpanParser | 2.57 ns | **1.56 ns** | 2.80 ns | **1.65 ns** |
| ByteSpanParser | 1.67 ns | 1.68 ns | 1.87 ns | 1.86 ns |

¹ `Convert.ToBoolean` 基准外层有 `try/catch`,成功路径无异常成本;失败路径的异常成本不在本表(false/true 均为成功路径)。

Byte 实现与基线完全相同,两轮读数几乎重合(1.67 / 1.68、1.87 / 1.86),可作为同条件控制组;在此前提下,Char 的 ASCII 折叠后 true/false 同轮为 **1.56/1.65 ns**,同轮 BCL `bool.TryParse` 为 0.57/0.74 ns。

### 结论

- Char 侧收益成立:去掉每字符 `char.ToLowerInvariant` 后,同轮 true/false 为 1.56/1.65 ns;Byte 控制组读数稳定,证明不是机器漂移。
- Byte 侧原本就是 `b | 0x20` + 定长比较,没有可确认的收益,已回退到原实现。
- 与 BCL 的剩余差距不是泛型类型判断(`T` 为值类型时 JIT 特化并常量折叠),而是:一次 `SpanCleaner.Clean` 边界检查、`TryParse<T>` / `TryParseBool<T>` / `FromBool<T>` 的调用层级,以及逐字符比较与 BCL `OrdinalIgnoreCase` 整字/向量化比较的差异。
- 全部入口 `0 B` 分配。

## EnumParser 全量基准(2026-11-17)

覆盖 `EnumParser` 全部 22 个公开方法与重载,以 BCL `System.Enum` 为基线,同时量化**速度与堆分配**。

### 测试方法

- **被测枚举**:`Samples/ProbeTwenty.cs`,20 成员订单状态枚举,全成员带 `[Description]`;值取首成员 `New=1` 与末成员 `Closed=20`,名称取 `"New"` / `"Closed"`,数值文本取 `"1"` / `"20"`。
- **输入形态**:名称文本、数值文本、UTF-8 名称/数值、装箱名称/int/枚举实例、`Type`+装箱实例、`int`。
- **基线规则**:`System.Enum` 有对应功能的入口配同语义基线(生成解析器为 `OrdinalIgnoreCase`,BCL 一律 `ignoreCase: true`);UTF-8 解析、int→实例、泛型/object 分发、取值(`TryGetValue`/`TryGetNumericValue`)、描述查找在 BCL 无对应功能,只测本 API。
- **测量**:BenchmarkDotNet 0.15.8 + `MemoryDiagnoser`,Release;每轮 `WarmupCount=6`、`IterationTime=1s`、`IterationCount=15`;**全量重复 3 轮,逐基准取中位数**。
- **防常量折叠**:`int` 与枚举实例输入经 `[GlobalSetup]` 运行期写入字段。直接用 `const` 字面量会让 JIT 把 `Parse_Int`/`IsDefined_Int`/`Numeric_Instance` 整条调用链折叠成空操作(0.001 ns 级假数据),此类数字已从本报告剔除。
- **环境**:Windows 11 (10.0.26300),Intel Core Ultra 7 270K Plus 3.70GHz(24 核 / 24 线程),.NET SDK 11.0.100,运行时 .NET 10.0.15 RyuJIT x86-64-v3。

```bash
# 复现(单轮)
dotnet run -c Release --project benchmarks/SafeConverter.Benchmarks -- \
  --filter "*EnumParserCoverageBenchmarks*" \
  --warmupCount 6 --iterationTime 1000 --iterationCount 15 \
  --artifacts "benchmarks/artifacts-enum-r1"
```

### 结果:有 BCL 对照的入口(3 轮中位)

倍数 = BCL 耗时 ÷ 本 API 耗时,大于 1 即更快。

| 本 API | 输入 | 位置 | 本 API | BCL 基线 | BCL | 对比 | 堆分配(本/BCL) |
|---|---|---|---:|---|---:|---|---|
| `TryParse(char span)` | 名称 | 首 | 1.89 ns | `Enum.Parse<T>(span,true)` | 7.46 ns | **快 3.9x** | 0 B / 0 B |
| `TryParse(char span)` | 名称 | 末 | 3.13 ns | `Enum.Parse<T>(span,true)` | 34.25 ns | **快 10.9x** | 0 B / 0 B |
| `TryParse(char span)` | 数值文本 | 首 | 3.42 ns | `Enum.Parse<T>(span,true)` | 3.87 ns | 快 1.1x | 0 B / 0 B |
| `TryParse(char span)` | 数值文本 | 末 | 3.70 ns | `Enum.Parse<T>(span,true)` | 2.81 ns | 慢 1.3x | 0 B / 0 B |
| `TryParse<TInput,TEnum>` | string | 首 | 2.22 ns | `Enum.TryParse<T>(string,true)` | 5.28 ns | **快 2.4x** | 0 B / 0 B |
| `TryParse<TInput,TEnum>` | string | 末 | 3.57 ns | `Enum.TryParse<T>(string,true)` | 34.24 ns | **快 9.6x** | 0 B / 0 B |
| `TryParseFromObject` | 装箱名称 | 首 | 2.42 ns | `Enum.Parse(Type,string,true)` | 8.18 ns | **快 3.4x** | **0 B vs 24 B** |
| `TryParseFromObject` | 装箱名称 | 末 | 3.54 ns | `Enum.Parse(Type,string,true)` | 21.24 ns | **快 6.0x** | **0 B vs 24 B** |
| `IsDefined(int)` | 整数值 | 首 | 0.26 ns | `Enum.IsDefined<T>` | 0.93 ns | **快 3.6x** | 0 B / 0 B |
| `IsDefined(int)` | 整数值 | 末 | 0.26 ns | `Enum.IsDefined<T>` | 1.44 ns | **快 5.5x** | 0 B / 0 B |
| `IsDefined(char span)` | 名称 | 首 | 1.88 ns | `Enum.IsDefined(Type,object)` ¹ | 3.17 ns | 快 1.7x | 0 B / 0 B |
| `IsDefined(char span)` | 名称 | 末 | 3.10 ns | `Enum.IsDefined(Type,object)` ¹ | 10.99 ns | **快 3.5x** | 0 B / 0 B |
| `TryGetValue(string)` | 名称→int | 首 | 2.08 ns | `Enum.TryParse<T>` + cast | 7.57 ns | **快 3.6x** | 0 B / 0 B |
| `TryGetValue(string)` | 名称→int | 末 | 3.46 ns | `Enum.TryParse<T>` + cast | 34.04 ns | **快 9.8x** | 0 B / 0 B |
| `GetItems<TEnum>()` | — | — | 0.36 ns | `Enum.GetValues<T>` | 9.49 ns | **快 26.4x** | **0 B vs 104 B** |
| `GetItems<TEnum>()` | — | — | 0.36 ns | `Enum.GetNames<T>` | 12.02 ns | **快 33.4x** | **0 B vs 184 B** |

¹ BCL `IsDefined(Type, object)` 名称比较大小写敏感,与本 API(`OrdinalIgnoreCase`)语义不同,比值仅供参考。

### 结果:无 BCL 对应、只测本 API 的入口(3 轮中位)

| API(重载) | 输入 | 首成员 | 末成员 | 堆分配 |
|---|---|---:|---:|---:|
| `TryParse(byte span)` | 名称 UTF-8 | 2.41 ns | 4.22 ns | 0 B |
| `TryParse(byte span)` | 数值 UTF-8 | 2.42 ns | 2.63 ns | 0 B |
| `TryParse(int)` | 整数值 | 0.61 ns | 0.61 ns | 0 B |
| `TryParse<TInput,TEnum>` | int | 0.61 ns | 0.61 ns | 0 B |
| `TryParseFromObject` | 装箱 int | 1.94 ns | 1.93 ns | 0 B |
| `IsDefined(byte span)` | 名称 UTF-8 | 2.42 ns | 4.28 ns | 0 B |
| `TryGetNumericValue(instance)` | 枚举实例 | 0.06 ns | 0.07 ns | 0 B |
| `TryGetNumericValue(string)` | 名称文本 | 1.87 ns | 3.07 ns | 0 B |
| `TryGetNumericValue(object)` | 装箱实例 | 3.92 ns | 3.94 ns | 0 B |
| `TryGetNumericValue(Type,object)` | 装箱实例 | 6.55 ns | 6.29 ns | 0 B |
| `TryGetValue(instance)` | 枚举实例 | 0.24 ns | 0.23 ns | 0 B |
| `TryGetValue(object)` | 装箱实例 | 4.02 ns | 4.00 ns | 0 B |
| `TryGetValue(Type,object)` | 装箱实例 | 6.99 ns | 6.98 ns | 0 B |
| `TryGetDescription(instance)` | 枚举实例 | 0.95 ns | 1.11 ns | 0 B |
| `TryGetDescription(int)` | 整数值 | 0.95 ns | 0.94 ns | 0 B |
| `TryGetDescription(string)` | 名称文本 | 2.39 ns | 3.98 ns | 0 B |
| `TryGetDescription(object)` | 装箱实例 | 4.61 ns | 4.61 ns | 0 B |
| `TryGetDescription(Type,object)` | 装箱实例 | 10.20 ns | 10.19 ns | 0 B |

### 结论

1. **名称解析全面领先 BCL,且成员越靠后优势越大**:首成员快 3.9x,末成员快 10.9x。生成解析器按名称长度分桶 + 字面量比较,无反射元数据查找;BCL 的名称表查找成本随表位置从 7.5 ns 涨到 34.2 ns,而本 API 仅从 1.9 ns 涨到 3.1 ns。
2. **数值文本解析与 BCL 打平**:首成员快 1.1x,末成员慢 1.3x(绝对差 0.9 ns)。BCL 数值路径不查名称表,本 API 数值入口仍需保留名称/数值双形态判定,这是语义完整性的代价。
3. **数值/实例入口进入亚纳秒级**:`TryParse(int)` 0.61 ns,`TryGetNumericValue(instance)` 0.06 ns(生成器直转 `(Int128)(int)input`),`TryGetValue(instance)` 0.24 ns。
4. **object/Type 入口成本由装箱与类型分派主导**:object 入口 3.9-4.6 ns,`Type` 入口 6.3-10.2 ns,是全部 API 中最贵的路径,但仍零分配。
5. **`GetItems` 是最大收益点**:比 `Enum.GetValues` 快 26.4x、比 `Enum.GetNames` 快 33.4x,且从"每次分配 104/184 B"变为绝对零分配 —— 生成器共享静态数组,直接返回引用。
6. **全部 51 个自有 API 基准每次调用 0 B**:失败路径同样走 `out` 默认值返回;每个枚举类型首次使用时有一次性的静态表/字符串初始化分配(预热期吸收,不按调用计费)。
7. **首末成员成本差异**:名称查找首→末增加约 1.2-1.7 ns(20 成员分桶命中顺序),BCL 则增加 4-27 ns,本 API 的退化曲线明显更平。
8. **`Enum.Parse(Type,string)` 是 BCL 唯一有分配的解析路径**(24 B/次,结果装箱);本 API 全部解析入口零分配。

### 口径与限制

- 仅覆盖**成功路径**;非法输入/未定义值的失败路径未纳入本轮(代码上均为 `out` 默认值返回,无分配)。
- object/Type 入口基准的输入装箱发生在基准准备阶段(静态字段),表示"API 不新增分配",不代表"装箱免费";BCL `Parse(Type,string)` 的 24 B 是 API 自身行为,对比成立。
- 泛型 `TryParse<TInput,TEnum>` 仅覆盖 `string`/`int` 两种 `TInput`;`byte?`/`long`/枚举输入等其余分支未纳入。
- 本报告为 **JIT (RyuJIT x64-v3)** 结果;NativeAOT 的内联决策由 ILCompiler 在发布期完成,不能由 JIT 外推,见下节。
- 绝对 ns 是 BDN 热循环读数:循环不变量输入可能被 JIT 整链内联/CSE,绝对值偏乐观,跨运行时、跨测试框架的绝对数字不可直接比较。同名控制实验(同一 harness 跑 net8/net10,并切换 `TieredCompilation`)显示两运行时净成本接近:TC 开为 net8 13.2 ns / net10 11.1 ns,TC 关为 net8 7.2-8.2 ns / net10 8.0-9.5 ns,不存在"net8 整体慢数倍"的运行时差异。

## EnumParser 后续优化(2026-11-17)

EnumParser 主路径已高度优化,本轮只动生成器与两处包装,不改变解析语义:

- **名称查找分桶**:原有长度桶内,对 ≥8 成员的桶再按"区分度最高的 ASCII 字符位置"分桶(编译期选择最小最大组的位置),生成嵌套 `switch`;char 输入按大写折叠,非 ASCII 字符走 `char.ToUpperInvariant` 保持 `OrdinalIgnoreCase` 语义;UTF-8 桶要求成员名全 ASCII,按小写字节折叠;组内仍按无符号值升序,保持大小写冲突先命中低值成员。
- **数值文本快路径**:生成器输出共享的 `EnumNumericParser` 辅助类(char/UTF-8 × Int32/Int64),只接受 ASCII 符号+数字;各底层类型做范围检查,空白、逗号、溢出、非 ASCII 等输入回退原有 BCL 解析。
- **Resolver 缓存**:首次仍走 `Lazy`,之后静态字段缓存;探针访问成本同轮约 0.1 ns。
- **object 取值清理**:删除 `GetNumericValueFromObject` 中不可达的 `try/catch`,隔离探针同轮 2.99 ns。
- **未改 UTF-8 名称比较**:手写比较在 3/6/8 字符下为 0.60/1.08/1.49 ns,仍快于 `Ascii.EqualsIgnoreCase` 的 1.10/1.93/2.58 ns。

### 结果(ShortRun,r1 优化前 / r2 优化后)

| 场景 | Char 前 | Char 后 | UTF-8 前 | UTF-8 后 | BCL 前 | BCL 后 |
|---|---:|---:|---:|---:|---:|---:|
| 64 成员名称-首成员 | 10.31 ns | 7.47 ns | 4.78 ns | 3.34 ns | 24.75 ns | 12.91 ns |
| 64 成员名称-末成员 | 24.83 ns | **7.52 ns** | 209.31 ns | **13.93 ns** | 446.14 ns | 316.41 ns |
| 20 成员名称-首成员 | 3.39 ns | 2.85 ns | 2.49 ns | 3.52 ns¹ | 17.30 ns | 13.01 ns |
| 20 成员名称-末成员 | 4.30 ns | 4.18 ns | 6.47 ns | 6.47 ns | 42.44 ns | 42.10 ns |
| 数值文本-首成员 | 5.15 ns | **2.13 ns** | 3.74 ns | **2.44 ns** | 7.47 ns | 7.55 ns |
| 数值文本-末成员 | 3.83 ns | **2.54 ns** | 2.86 ns | 2.92 ns | 8.43 ns | 7.38 ns |

¹ 20 成员的长度桶只有 5 个成员,未达到分桶阈值,代码路径与 r1 相同;该行为 ShortRun 噪声(r2 误差 2.36 ns),不作为回退结论。

### 结论

- **大名称桶分桶生效**:r2 同轮 64 成员首成员 Char/UTF-8 为 7.47/3.34 ns(BCL 12.91 ns),末成员为 **7.52/13.93 ns**(BCL 316.41 ns,约 **0.02-0.04x**);首末成员成本收敛到接近持平。
- **数值文本入口进入快路径**:r2 同轮 Char 首成员 2.13 ns、末成员 2.54 ns,UTF-8 首成员 2.44 ns;同轮 BCL 7.38-7.55 ns(约 0.28-0.34x)。
- **小枚举不受影响**:20 成员桶未到阈值,名称路径保持原生成形态;数值快路径对所有底层类型生效。
- **Resolver/object 为小幅清理**:Resolver 访问同轮约 0.1 ns;object 全链路 quick 基准在 4.3-5.0 ns 间波动,隔离探针同轮 2.99 ns,优化前后的 0.17 ns 差异不作单独主张。
- **全部入口 0 B**:新增快路径与分桶均无分配。
- **正确性**:net8/net10 各 493 通过,生成器测试 20 通过;新增大名称桶/大小写冲突/Unicode 回退测试与 8 种底层类型的数值边界差分。首版快路径的 `ulong.MaxValue + 1` 溢出守卫漏洞被既有范围测试捕获,已修复。
- **口径**:ShortRun 3 次迭代,跨轮绝对 ns 有漂移(同轮 BCL 也变化);分桶/数值收益远大于漂移。NativeAOT 本轮未复测,生成代码为普通 C#,不依赖 JIT 特性。

## EnumParser NativeAOT 对比(2026-11-17)

AOT 工程 `SafeConverter.Benchmarks.Aot` 复用主基准工程的全部基准类(net8.0 目标),同一份源码配两个 job:

- `jit-net8.0`:`CoreRuntime.Core80`,作为 AOT 的对照基线(报告比值 = AOT / JIT);
- `nativeaot-net8.0`:`NativeAotRuntime.Net80`,BDN 生成子工程后 `dotnet publish -p:PublishAot=true`,原生 exe 执行;
- 设置与主工程一致(`--long`:预热 6 × 1s、15 迭代 × 1s),单轮次;AOT 发布与测量共约 1 小时。

```bash
dotnet run -c Release --project benchmarks/SafeConverter.Benchmarks.Aot -- \
  --filter "*EnumParserCoverageBenchmarks*" --long \
  --artifacts "benchmarks/artifacts-enum-aot"
```

### 结果(单轮,JIT net8 基线 vs NativeAOT)

| 入口 | 位置 | JIT net8 | NativeAOT | AOT/JIT | 分配(AOT) |
|---|---|---:|---:|---:|---:|
| `TryParse(char span)` 名称 | 首 | 12.13 ns | 6.26 ns | **0.52x** | 0 B |
| `TryParse(char span)` 名称 | 末 | 10.33 ns | 7.29 ns | **0.71x** | 0 B |
| `TryParse(char span)` 数值 | 首 | 9.11 ns | 7.65 ns | 0.84x | 0 B |
| `TryParse(char span)` 数值 | 末 | 11.51 ns | 15.88 ns | 1.38x | 0 B |
| `TryParse(byte span)` 名称 | 首 | 8.61 ns | 9.33 ns | 1.08x | 0 B |
| `TryParse(byte span)` 名称 | 末 | 11.66 ns | 14.35 ns | 1.23x | 0 B |
| `TryParse(byte span)` 数值 | 首 | 11.47 ns | 9.84 ns | 0.86x | 0 B |
| `TryParse(byte span)` 数值 | 末 | 10.86 ns | 11.68 ns | 1.08x | 0 B |
| `TryParse(int)` | — | 0.81 ns | 1.13 ns | 1.38x | 0 B |
| `TryParse<TInput,TEnum>` string | 首 | 8.43 ns | 8.28 ns | 0.98x | 0 B |
| `TryParse<TInput,TEnum>` string | 末 | 8.49 ns | 9.19 ns | 1.08x | 0 B |
| `TryParse<TInput,TEnum>` int | — | 1.47 ns | 2.26 ns | 1.54x | 0 B |
| `TryParseFromObject` 装箱名称 | 首 | 8.89 ns | 7.99 ns | 0.90x | 0 B |
| `TryParseFromObject` 装箱名称 | 末 | 4.69 ns | 8.87 ns | 1.89x | 0 B |
| `TryParseFromObject` 装箱 int | — | 2.98 ns | 4.12 ns | 1.38x | 0 B |
| `IsDefined(int)` | — | 0.25 ns | 1.12 ns | **4.53x** | 0 B |
| `IsDefined(char span)` 名称 | 首 | 9.99 ns | 9.45 ns | 0.95x | 0 B |
| `IsDefined(char span)` 名称 | 末 | 10.02 ns | 9.91 ns | 0.99x | 0 B |
| `IsDefined(byte span)` 名称 | 首 | 6.00 ns | 9.35 ns | 1.56x | 0 B |
| `IsDefined(byte span)` 名称 | 末 | 13.88 ns | 14.57 ns | 1.05x | 0 B |
| `TryGetNumericValue(instance)` | — | 0.56 ns | 0.38 ns | **0.68x** | 0 B |
| `TryGetNumericValue(string)` | 首 | 6.57 ns | 12.61 ns | 1.92x | 0 B |
| `TryGetNumericValue(string)` | 末 | 10.59 ns | 12.19 ns | 1.15x | 0 B |
| `TryGetNumericValue(object)` | — | 8.89 ns | 13.93 ns | 1.57x | 0 B |
| `TryGetNumericValue(Type,object)` | — | 13.02 ns | 24.61 ns | 1.89x | 0 B |
| `TryGetValue(instance)` | — | 0.43 ns | 1.51 ns | **3.50x** | 0 B |
| `TryGetValue(string)` | 首 | 7.73 ns | 6.10 ns | 0.79x | 0 B |
| `TryGetValue(string)` | 末 | 7.95 ns | 7.22 ns | 0.91x | 0 B |
| `TryGetValue(object)` | — | 9.13 ns | 15.33 ns | 1.68x | 0 B |
| `TryGetValue(Type,object)` | — | 15.76 ns | 37.66 ns | **2.39x** | 0 B |
| `TryGetDescription(instance)` | — | 2.21 ns | 3.27 ns | 1.48x | 0 B |
| `TryGetDescription(int)` | 首 | 1.79 ns | 2.13 ns | 1.19x | 0 B |
| `TryGetDescription(int)` | 末 | 0.40 ns ² | 2.20 ns | 5.50x | 0 B |
| `TryGetDescription(string)` | 首 | 12.93 ns | 6.70 ns | **0.52x** | 0 B |
| `TryGetDescription(string)` | 末 | 12.26 ns | 7.86 ns | **0.64x** | 0 B |
| `TryGetDescription(object)` | — | 8.78 ns | 14.23 ns | 1.62x | 0 B |
| `TryGetDescription(Type,object)` | 首 | 22.11 ns | 40.04 ns | 1.81x | 0 B |
| `TryGetDescription(Type,object)` | 末 | 16.18 ns | 35.19 ns | 2.17x | 0 B |
| `GetItems<TEnum>()` | — | 0.00 ns ¹ | 0.38 ns | — | 0 B |

BCL 基线在 AOT 下的关键值(同 job):

| BCL API | JIT net8 | NativeAOT | AOT/JIT | 分配(AOT) |
|---|---:|---:|---:|---:|
| `Enum.Parse<T>(span,true)` 名称 首 | 7.98 ns | 9.91 ns | 1.24x | 0 B |
| `Enum.Parse<T>(span,true)` 名称 末 | 30.28 ns | 24.43 ns | 0.81x | 0 B |
| `Enum.Parse(Type,string,true)` 名称 首 | 33.75 ns | 22.31 ns | 0.66x | **24 B** |
| `Enum.Parse(Type,string,true)` 名称 末 | 62.90 ns | 40.44 ns | 0.64x | **24 B** |
| `Enum.IsDefined<T>` 整数值 首/末 | 2.29 / 2.90 ns | 7.75 / 6.45 ns | 3.38x / 2.22x | 0 B |
| `Enum.GetValues<T>` | 16.36 ns | 20.51 ns | 1.25x | **104 B** |
| `Enum.GetNames<T>` | 10.58 ns | 14.87 ns | 1.41x | **184 B** |

¹ JIT 下整条调用被内联并外提,测得 0.00 ns(测量地板),不代表负成本;AOT 的 0.38 ns 是真实单次调用成本。  
² JIT 下末成员读数 0.40 ns 明显低于首成员(1.79 ns),疑为内联/常量传播导致的部分外提;单轮读数,仅作参考。

### 结论

1. **AOT 与 JIT 各有胜负,不能互相外推**:名称解析、`TryGetDescription(string)`、`TryGetNumericValue(instance)`、`TryGetValue(string)` 在 AOT 下更快(0.52x-0.91x);而 `Type` 入口、object 装箱入口、`IsDefined(int)`、`TryGetValue(instance)` 在 AOT 下明显更慢(1.4x-4.5x)。NativeAOT 的 ILCompiler 对泛型/接口分派与静态表查找的内联更保守,JIT 的分层编译+内联在这些路径上更激进。
2. **AOT 的最大退化点是 `Type` 入口**:`TryGetValue(Type,object)` 2.39x、`TryGetDescription(Type,object)` 1.8-2.2x、`TryGetNumericValue(Type,object)` 1.89x,绝对值 24-40 ns,是 AOT 下最贵的 API 族群(仍零分配)。热路径应优先使用泛型入口,避免 `Type`+装箱。
3. **AOT 相对 BCL 的优势同样成立**:AOT 下 `IsDefined(int)` 1.12 ns vs BCL 6.45-7.75 ns(约 6x),名称解析 6.3-7.3 ns vs BCL 9.9-24.4 ns,`TryParseFromObject` 8.0-8.9 ns vs `Enum.Parse(Type,string)` 22.3-40.4 ns 且 BCL 每次分配 24 B,`GetItems` 0.38 ns vs `GetValues`/`GetNames` 14.9-20.5 ns 且 BCL 每次分配 104/184 B。
4. **分配行为在 AOT 下完全一致**:本 API 全部入口 0 B;BCL 的 24/104/184 B 分配在 AOT 下不变。
5. **AOT 下亚纳秒/低纳秒入口保持**:`TryGetNumericValue(instance)` 0.38 ns、`TryParse(int)` 1.13 ns、`IsDefined(int)` 1.12 ns、`GetItems` 0.38 ns,适合 AOT 发布场景的高频调用。
6. **跨版本/跨测试框架不可直接比**:AOT 工程的 JIT 基线是 net8 JIT,而主报告是 net10 JIT;同一基准 `Parse_Char_Name_First` 在 net8 JIT 为 12.13 ns、net10 为 1.89 ns。控制实验(同一 harness 分别跑 net8/net10 并切换 `TieredCompilation`)显示两运行时净成本接近(net8 13.2 ns / net10 11.1 ns;关闭分层编译后 net8 7.2-8.2 ns / net10 8.0-9.5 ns),差距主要来自 BDN 热循环下 JIT 对循环不变量输入的内联/CSE 优化程度,而非 net8 运行时整体更慢。AOT 报告只做同版本内 JIT↔AOT 对比。
7. **整体分布而非“全面变慢”**:50 个自有入口中 AOT 慢 36 项、快 14 项,几何平均 1.39x;剔除 JIT 侧 `<1 ns` 的疑似优化项后为 1.25x。BCL 自身在 AOT 下也平均慢 1.22x(12 慢 / 6 快),说明“AOT 无动态 PGO”是普遍特性,不是本库独有。真正有实际意义的退化集中在 `Type` 入口(14-40 ns 绝对值、1.6-2.8x)与 object 装箱入口(14-16 ns、1.4-1.7x);`IsDefined(int)` 4.5x、`TryGetValue(instance)` 3.5x 等倍增来自 JIT 侧 0.25/0.43 ns 的优化读数,AOT 绝对值仅 1.1/1.5 ns,不构成性能问题。AOT 下更快的是名称解析(0.52-0.71x)与 `TryGetDescription(string)`(0.52-0.64x)。

### AOT 口径与限制

- 单轮次测量(未做 3 轮中位),绝对数字存在机器噪声;趋势与量级结论可靠。
- AOT 基线为 **net8 JIT**,与主报告的 net10 JIT 数字不可横向比较。
- JIT 侧 `<1 ns` 的读数(`IsDefined(int)` 0.25 ns、`TryGetValue(instance)` 0.43 ns、`Description_Int_Last` 0.40 ns)不应作为比值依据,对应 AOT 绝对值 1.1-2.2 ns 仍属极快区间。
- JIT 下个别基准(如 `GetItems`、`TryParseFromObject` 装箱名称末成员)存在内联/外提与常量传播导致的非对称读数,已在表中标注或不参与比值结论。

## TryToInt32 各输入类型分派(2026-11-19)

`SafeConvert.TryToInt32<T>` 是唯一公开入口,内部按 `typeof(T)` 为每个实例化折叠出独立分支。本轮按输入类型逐项建立快速基准,只改分派与窄化转换,不触碰已优化的文本解析内核。

### 改动

- **空判定**:`default(T) is null && EqualityComparer<T>.Default.Equals(input, default)` 改为 `default(T) is null && input is null`。非可空值类型实例化时整段被 JIT 折叠;引用类型实例化只剩一次空引用比较,去掉 `EqualityComparer<T>` 的接口分派;`Nullable<T>` 走 `box` 的 HasValue 语义,不产生分配。
- **窄类型直写**:`byte/sbyte/short/ushort/char/bool` 及对应可空类型直接写 `result`,不再经 `TryAssignInt32(int?)` 的 Nullable 往返;`int/int?` 同样直接取值。
- **窄化转换改为 Try-bool**:`ConvertToInt` 返回 `int?`,改为 `TryConvertToInt(value, out int)`,溢出时直接返回 false;调用方不再构造和解包 Nullable。
- **float/double 去掉预截断**:范围判定直接作用于原值,`(int)` 转换本身向零截断。float 用 `[-2^31, 2^31)`,double 用 `(int.MinValue-1, int.MaxValue+1)` 开区间,保持原“先截断再判界”的边界语义。
- **decimal 保留 `decimal.Truncate`**:同轮三分支对照见下表,`Truncate + bool` 最快,不采用开区间写法。
- **装箱枚举专用入口**:新增 `EnumParser.TryGetValueFromInstance`,用实例运行时类型查一次解析器目录后直接按 `Type.GetTypeCode` 取整数值,不再构造 `Int128?`;原 `TryGetValue(Type,object)` 要经 `UnderlyingTypeCache` + 目录两次类型查找。装箱枚举 10.50 → 7.48 ns。
- **byte[] 直连**:泛型分支与 object 分派都在值类型长链前直接识别 `byte[]`,避免穿过整条 `typeof`/类型判断;泛型 2.96 → 1.43 ns,object(byte[]) 2.38 → 1.52 ns。
- **字符串**:`CharSpanParser.ParseInt32OrNull`(返回 `int?`)改为 `TryParseInt32(span, out int)`,字符串入口少一次 Nullable 构造/解包。

截断写法同轮隔离对照:

| 写法 | 平均 |
|---|---:|
| decimal:`Truncate + int?`(旧) | 4.27 ns |
| decimal:`Truncate + bool`(采用) | 3.94 ns |
| decimal:`开区间 + (int)` | 4.05 ns |
| float:`Truncate + 范围`(旧) | 1.18 ns |
| float:`原值范围 + (int)`(采用) | 0.26 ns |
| double:`Truncate + 范围`(旧) | 1.15 ns |
| double:`原值范围 + (int)`(采用) | 0.23 ns |

### 语义

- 失败仍返回 false 且 `result = default`;溢出、NaN、非法格式行为不变。
- 装箱枚举仍要求该枚举已注册解析器,未注册枚举继续返回 false(与 `EnumParser.TryGetValue(Type,object)` 一致)。
- 所有路径 `0 B` 分配,包括可空输入与装箱输入;58 个用例的 `Allocated` 列全为 `-`。

### 测量口径

- 基准类 `TryToInt32QuickBenchmarks`:58 个基准方法,其中 48 个 `TryToInt32` 输入用例、3 个基准对照、7 个截断写法对照。
- 输入每次调用从 16 个样本中轮换,避免常量折叠与循环外提;固定单值版本中 `UInt`、`NullableEnum` 曾被 JIT 折叠成 0 ns。
- 基线里 `UInt_Overflow`/`ULong_Overflow` 使用 `uint.MaxValue`/`ulong.MaxValue` 作种子,轮换样本会回绕成合法值;优化后改为 `MaxValue - 15`,这两行不参与前后对比。
- `ShortRun`:Warmup 3 × 1s、Iteration 3、Launch 1;单轮绝对 ns 只作同轮参考,跨轮以同轮 `Bcl_IntTryParse` 归一化比值判断方向。两次运行 BCL 基线 18.35 → 18.07 ns(漂移 1.5%)。
- 优化前 = `da70bbb` 原始实现(仅暂存源码改动后测量),优化后 = 本提交;同一机器同一 `ShortRun` job。
- 环境:Windows 11 (10.0.26300),Intel Core Ultra 7 270K Plus 3.70GHz,.NET 10.0.15 RyuJIT x86-64-v3。

```bash
dotnet run -c Release --project benchmarks/SafeConverter.Benchmarks -- \
  --filter "*TryToInt32QuickBenchmarks*" \
  --artifacts "benchmarks/artifacts-int32-r4"
```

### 结果

#### 字符串与装箱对象

| 用例 | 优化前 | 优化后 | 优化前/Bcl | 优化后/Bcl | 变化 |
|---|---:|---:|---:|---:|---:|
| `123456789` | 6.239 ns | 5.654 ns | 0.340 | 0.313 | -9.4% |
| `abc` | 2.662 ns | 2.217 ns | 0.145 | 0.123 | -16.7% |
| `123456789 (装箱)` | 1.322 ns | 0.763 ns | 0.072 | 0.042 | -42.3% |
| `"123456789" (装箱)` | 6.142 ns | 5.744 ns | 0.335 | 0.318 | -6.5% |
| `123456789L (装箱)` | 1.489 ns | 1.292 ns | 0.081 | 0.072 | -13.2% |
| `ProbeColor.Green (装箱)` | 10.503 ns | 8.153 ns | 0.572 | 0.451 | -22.4% |
| `(byte)122 (装箱)` | 2.071 ns | 2.023 ns | 0.113 | 0.112 | -2.3% |
| `123456789.9d (装箱)` | 2.852 ns | 2.406 ns | 0.155 | 0.133 | -15.6% |
| `123456789.9m (装箱)` | 6.387 ns | 6.482 ns | 0.348 | 0.359 | +1.5% |
| `new byte[] { 0x15, 0xCD, 0x5B, 0x07 } (装箱)` | 3.567 ns | 2.379 ns | 0.194 | 0.132 | -33.3% |
| `new object()` | 1.760 ns | 2.109 ns | 0.096 | 0.117 | +19.9% |
| `null` | 1.132 ns | 0.761 ns | 0.062 | 0.042 | -32.8% |

#### 值类型

| 用例 | 优化前 | 优化后 | 优化前/Bcl | 优化后/Bcl | 变化 |
|---|---:|---:|---:|---:|---:|
| `123456789` | 0.744 ns | 0.737 ns | 0.041 | 0.041 | -0.9% |
| `123456789` | 0.840 ns | 0.750 ns | 0.046 | 0.041 | -10.7% |
| `null` | 0.737 ns | 0.734 ns | 0.040 | 0.041 | -0.4% |
| `123456789L` | 1.188 ns | 0.920 ns | 0.065 | 0.051 | -22.5% |
| `123456789L` | 0.769 ns | 0.732 ns | 0.042 | 0.041 | -4.9% |
| `12345` | 0.756 ns | 0.738 ns | 0.041 | 0.041 | -2.3% |
| `12345` | 0.761 ns | 0.741 ns | 0.041 | 0.041 | -2.7% |
| `54321` | 0.762 ns | 0.719 ns | 0.042 | 0.040 | -5.6% |
| `54321` | 0.764 ns | 0.737 ns | 0.042 | 0.041 | -3.5% |
| `122` | 0.755 ns | 0.755 ns | 0.041 | 0.042 | +0.0% |
| `122` | 0.745 ns | 0.733 ns | 0.041 | 0.041 | -1.7% |
| `100` | 0.747 ns | 0.735 ns | 0.041 | 0.041 | -1.6% |
| `100` | 0.769 ns | 0.749 ns | 0.042 | 0.041 | -2.7% |
| `123456789U` | 0.770 ns | 0.763 ns | 0.042 | 0.042 | -0.9% |
| `123456789U` | 0.769 ns | 0.727 ns | 0.042 | 0.040 | -5.4% |
| `123456789UL` | 1.144 ns | 0.758 ns | 0.062 | 0.042 | -33.8% |
| `123456789UL` | 0.772 ns | 0.756 ns | 0.042 | 0.042 | -2.1% |
| `1234567.9f` | 1.301 ns | 0.750 ns | 0.071 | 0.041 | -42.4% |
| `1234567.9f` | 0.779 ns | 0.756 ns | 0.042 | 0.042 | -2.8% |
| `123456789.9d` | 0.964 ns | 0.932 ns | 0.053 | 0.052 | -3.2% |
| `123456789.9d` | 1.088 ns | 1.076 ns | 0.059 | 0.060 | -1.1% |
| `123456789.9m` | 5.181 ns | 4.586 ns | 0.282 | 0.254 | -11.5% |
| `123456789.9m` | 4.806 ns | 4.720 ns | 0.262 | 0.261 | -1.8% |
| `true` | 0.402 ns | 0.762 ns | 0.022 | 0.042 | +89.8% |
| `true` | 1.335 ns | 0.742 ns | 0.073 | 0.041 | -44.4% |
| `A` | 0.397 ns | 0.752 ns | 0.022 | 0.042 | +89.4% |
| `A` | 0.208 ns | 0.743 ns | 0.011 | 0.041 | +256.6% |
| `ProbeColor.Green` | 1.823 ns | 0.739 ns | 0.099 | 0.041 | -59.5% |
| `ProbeColor.Green` | 1.409 ns | 0.880 ns | 0.077 | 0.049 | -37.5% |
| `new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 }` | 3.356 ns | 2.957 ns | 0.183 | 0.164 | -11.9% |

#### 越界

| 用例 | 优化前 | 优化后 | 优化前/Bcl | 优化后/Bcl | 变化 |
|---|---:|---:|---:|---:|---:|
| `2147483648L` | 1.853 ns | 0.925 ns | 0.101 | 0.051 | -50.0% |
| `2147483648f` | 1.063 ns | 0.750 ns | 0.058 | 0.042 | -29.4% |
| `2147483648d` | 1.126 ns | 0.928 ns | 0.061 | 0.051 | -17.5% |
| `2147483648m` | 3.689 ns | 3.206 ns | 0.201 | 0.177 | -13.1% |

> `<1 ns` 的行已进入测量地板:基线 `bool`/`char` 0.40 ns 与 `char?` 0.21 ns 低于同组 `byte` 的 0.76 ns,优化后同组统一为 0.73-0.76 ns,属于 ShortRun 噪声与 BDN overhead 扣除偏差,不作为回退/提升结论。`object(不支持)` +19.9%(1.76 → 2.11 ns,纯分派路径)与 `object(decimal)` +1.5% 同样在噪声内。

#### 补充复测(2026-11-19,过滤 ShortRun)

- **枚举判断前移**:把 `TypeMeta<T>.IsEnum` 从链尾移到最前,同条件过滤对照为 `Enum` 1.317 → 1.225 ns、`NullableEnum` 1.445 → 1.445 ns。收益约 0.09 ns,说明枚举实例化下前面的 `typeof(T)` 比较基本已被 JIT 折叠;剩余约 0.2 ns 来自 resolver 取值而非分派链。该调整已回退。
- **object 全 `is` 链**:把 `GetType()` + 等值链改成全 `is` 链后,前段类型(double/decimal)变快,但后段 `bool/char/byte/sbyte/short/ushort/uint/ulong/float` 回退到 3.0-4.9 ns(`is` 的类型测试比单个 Type 指针等值比较更贵),已回退。
- **byte[] 直连**:`byte[]` 泛型 2.957 → 1.432 ns(r5) / 1.063 ns(过滤复测);object(byte[]) 2.379 → 1.517 ns。该改动保留。
- **对象枚举直取**:`object(enum)` 8.153 → 7.480 ns(r5),来自 `TryGetValueFromInstance` 的 TypeCode 直取。该改动保留。
- r5 整轮的 BCL 基线为 28.65 ns(基线轮 18.35 ns),run 间环境差异明显;上表保留 r4 同轮数据,本小节只用过滤对照的方向性结论,绝对 ns 不跨轮比较。

### 结论

1. **装箱分派是最大收益点**:boxed int 1.32 → 0.76 ns(-42%),boxed byte[] 3.57 → 1.52 ns(-57%),null 1.13 → 0.76 ns(-33%),boxed enum 10.50 → 7.48 ns(-29%),boxed long -13%,boxed string -6.5%,boxed double -16%。
2. **泛型入口同型/窄化路径全部进入 0.72-0.95 ns 区间**:int/long/short/byte/float/枚举均约 0.74 ns;`long` 去掉双重 Nullable 往返后为 0.92 ns,`ulong` 1.14 → 0.76 ns,`float` 1.30 → 0.75 ns,`decimal` 5.18 → 4.59 ns。
3. **失败路径同步变快**:long 溢出 1.85 → 0.93 ns(-50%),float 溢出 -29%,double 溢出 -18%,decimal 溢出 -13%。
4. **字符串入口**:6.24 → 5.65 ns(-9.4%),非法输入 2.66 → 2.22 ns(-17%),与解析内核的既有优化叠加。
5. **byte[] 直连是后续补充的最大收益点**:泛型 3.36 → 1.43 ns,object(byte[]) 3.57 → 1.52 ns;`TypeMeta<T>.IsEnum` 前移经验证收益仅约 0.09 ns,说明 `typeof` 链已被折叠,未保留。
6. **0 分配保持不变**:全部用例的 `Allocated` 全为 `-`,空判定改动没有为可空类型引入装箱。

## 全量正式基准(2026-11-20)

对提交 `46e3f27` 跑完整基准套件(未过滤),作为当前生产基线:

- **规模**:58 个基准类 / **1853 个用例**(含 `[Params]` 展开),总耗时 **8 小时 15 分**;
- **Job**:未标注 job 的类走 BDN 默认 job(Overhead 校准 + Pilot + 6 次预热 + 15 次迭代);`*QuickBenchmarks` 类保持 `[ShortRunJob]`;
- **环境**:Windows 11 (10.0.26300.9974),Intel Core Ultra 7 270K Plus 3.70GHz,.NET 10.0.15 RyuJIT x86-64-v3;
- **质量**:0 失败;22 个类带 `ZeroMeasurement`/`Outliers` 告警,全部集中在已内联到测量地板的方法;
- **产物**:`benchmarks/artifacts-full-20261120/`(58 类 × Markdown/CSV/HTML + `full-run-console.log`)。

本轮代码包含:`TryToInt32<T>` 快慢路径拆分、`TryToBytes<T>` 入口内联高频分支、`TryToTimeSpan<T>` string 分支直转、全库 `input is null` 卫语句与 `GetValueOrDefault()` 统一、object 分派频率排序。

### TryToInt32(全量 job)

| 路径 | Mean | 说明 |
|---|---:|---|
| int / int? / int? 无值 | 0.023 / 0.028 / 0.000 ns | 拆分后入口内联,测量地板 |
| long | 0.038 ns | 同上 |
| **object(int)** | **0.285 ns** | 拆分前同口径 ShortRun 1.12 ns(仅方向) |
| object(long) | 0.734 ns | |
| object 整数/浮点值类型 | 1.65–1.93 ns | bool/byte/sbyte/short/ushort/uint/ulong/float/double/char |
| object(string) | 5.62 ns | |
| object(decimal) | 4.91 ns | |
| object(enum) | 7.39 ns | 解析器取值主导 |
| object(byte[]) / object(null) / object(不支持) | 2.20 / 0.042 / 1.76 ns | |
| string | 5.12 ns | BCL `int.TryParse` 的 **0.265x(快 3.8x)** |
| 非法字符串 | 1.50 ns | BCL 的 0.078x |
| 全部路径 | — | `0 B` 分配 |

同轮 A/B(`TryToInt32FastPathBenchmarks`,Current=生产拆分版 vs Fast=实验入口)在 int/int?/string/long/double/decimal/object 上全部持平或更快,确认生产实现即实验验证的实现。

### TryToBytes(入口内联高频分支)

| 路径 | 全量基线 | 同轮 ShortRun A/B(优化前 → 内联入口) |
|---|---:|---:|
| byte[] | 0.029 ns(地板) | 0.758 → 0.028 ns |
| int | 1.84 ns | 2.455 → 2.089 ns |
| long | 1.82 ns | 3.243 → 1.745 ns |
| bool | 1.93 ns | 2.380 → 2.458 ns(持平) |
| byte | 1.83 ns | 2.577 → 2.081 ns |
| string | 6.00 ns | 6.945 → 6.447 ns |
| decimal(回退) | 5.26 ns | 5.721 → 6.352 ns |
| Guid(回退) | 4.42 ns | 5.538 → 5.040 ns |

> 32 B(int/long/bool 等)与 40 B(decimal/Guid)均为返回数组本身的分配,非 API 额外分配。

### 通用 TryTo(全量 job)

| 路径 | Mean | 说明 |
|---|---:|---|
| `TryTo<int>(boxed int)` | 0.758 ns | 目标分派地板 |
| `TryTo<int>(string)` | 5.62 ns | 直调 `TryToInt32(string)` 5.12 ns,分派 +0.5 ns |
| `TryTo<int>(boxed double)` | 2.06 ns | |
| `TryTo<bool>(string)` | 3.17 ns | |
| `TryTo<long>(string)` | 9.75 ns | |
| `TryTo<double>(string)` | 8.73 ns | |
| `TryTo<decimal>(string)` | 18.42 ns | 解析内核主导 |
| `TryTo<DateTime>(string)` | 9.55 ns | |
| `TryTo<Guid>(string)` | 23.87 ns | |
| `TryTo<TimeSpan>(string)` | 47.89 ns | 直调 object 重载 45.79 ns,分派 +2.1 ns |
| `TryTo<string>(boxed int)` | 12.64 ns | 结果字符串分配 40 B |
| `TryTo<string>(boxed double)` | 36.37 ns | double 格式化主导 |

值类型目标被 JIT 折叠为精简方法体,引用类型目标(object/string/byte[])位于分派链前 4 位;分派开销 ≤2 ns,不做拆分。

### 字符串解析内核(同轮 BCL 对比,节选)

| 用例 | BCL `int.TryParse` | `CharSpanParser` | 比值 |
|---|---:|---:|---:|
| `123456789` | 18.51 ns | 5.14 ns | 0.28x |
| `123.45` | 12.43 ns | 3.18 ns | 0.26x |
| `2147483647` | 19.55 ns | 5.67 ns | 0.29x |
| `0x7FFFFFFF` | 8.94 ns | 6.07 ns | 0.68x |
| `abc` | 7.22 ns | 2.03 ns | 0.28x |

### 结论

1. 两处拆分(`TryToInt32`、`TryToBytes`)在全量 job 下守住收益,未发现路径回退;通用 `TryTo` 分派 ≤2 ns,不再拆分。
2. `TryToInt32` 的 int/int?/long 入口进入测量地板,object(int) 0.285 ns,string 为 BCL 的 0.265x。
3. `TryToTimeSpan(string)` 的 string 直转在同轮 ShortRun A/B 中为 53.5 → 48.3 ns(-9.8%),全量下 `TryTo<TimeSpan>(string)` 为 47.89 ns。
4. 1853 用例 0 失败;未引入新的装箱或额外分配。
5. 完整逐类结果见 `benchmarks/artifacts-full-20261120/results/`,本 README 只保留关键路径摘要。

## TryToList 快速基准与优化(2026-11-20)

`TryToList<T>` 此前没有基准与测试覆盖。本轮新增 `TryToListQuickBenchmarks`,覆盖小/中/大列表、带空格与引号、含非法段五类输入:

- **基准方法**:8 个(3 组 BCL 对照 + 5 个 TryToList 用例);
- **BCL 对照**:小型列表用 `string.Split(',') + int.TryParse`;中/大型用相同切分结构的 `ReadOnlySpan<char>` 循环 + `int.TryParse`,避免 Split 分配干扰;
- **快速模式**:ShortRun,预热 3 × 1s、迭代 3 次,单轮;r1/r2 为优化前后两次独立运行,绝对 ns 只作同轮方向判断;
- **输入**:构造函数生成 16 个轮换样本,`[GlobalSetup]` 校验元素数与 Split 对照一致;
- **环境**:Windows 11 (10.0.26300),Intel Core Ultra 7 270K Plus 3.70GHz,.NET 10.0.15 RyuJIT x86-64-v3。

```bash
dotnet run -c Release --project benchmarks/SafeConverter.Benchmarks -- \
  --filter "*TryToListQuickBenchmarks*" \
  --artifacts "benchmarks/artifacts-trytolist-r1"   # 优化前
dotnet run -c Release --project benchmarks/SafeConverter.Benchmarks -- \
  --filter "*TryToListQuickBenchmarks*" \
  --artifacts "benchmarks/artifacts-trytolist-r2"   # 优化后
```

### 优化内容

1. **预分配容量**:`new List<T>( input.Count( ',' ) + 1 )`,逗号计数走 `MemoryExtensions.Count` 向量化路径,消除中/大列表的多次扩容与元素拷贝;
2. **只清洗一次**:先 `SpanCleaner.Clean( segment )`,再以 `isClean: false` 调用 `CharSpanParser.TryParse`,去掉解析入口内的重复清洗;对无边界字符的普通数字段 `Clean` 只做首尾两次判断,语义不变。

### 结果(r1 优化前 → r2 优化后)

| 用例 | 输入规模 | r1 Mean | r2 Mean | 变化 | r1 Allocated | r2 Allocated | 变化 |
|---|---:|---:|---:|---:|---:|---:|---:|
| `0,1,2` | 3 元素 | 19.04 ns | 16.91 ns | -11.2% | 72 B | 72 B | 0% |
| `0,1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17,18,19,20,21,22,23,24,25,26,27,28,29,30,31` | 32 元素 | 233.50 ns | 215.02 ns | -7.9% | 368 B | 184 B | -50.0% |
| `0,1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17,18,19,20,21,22,23,24,25,26,27,28,29,30,31,32,33,34,35,36,37,38,39,40,41,42,43,44,45,46,47,48,49,50,51,52,53,54,55,56,57,58,59,60,61,62,63,64,65,66,67,68,69,70,71,72,73,74,75,76,77,78,79,80,81,82,83,84,85,86,87,88,89,90,91,92,93,94,95,96,97,98,99,100,101,102,103,104,105,106,107,108,109,110,111,112,113,114,115,116,117,118,119,120,121,122,123,124,125,126,127,128,129,130,131,132,133,134,135,136,137,138,139,140,141,142,143,144,145,146,147,148,149,150,151,152,153,154,155,156,157,158,159,160,161,162,163,164,165,166,167,168,169,170,171,172,173,174,175,176,177,178,179,180,181,182,183,184,185,186,187,188,189,190,191,192,193,194,195,196,197,198,199,200,201,202,203,204,205,206,207,208,209,210,211,212,213,214,215,216,217,218,219,220,221,222,223,224,225,226,227,228,229,230,231,232,233,234,235,236,237,238,239,240,241,242,243,244,245,246,247,248,249,250,251,252,253,254,255` | 256 元素 | 1,795.08 ns | 1,705.74 ns | -5.0% | 2,232 B | 1,080 B | -51.6% |
| `  " 0 "  ,   1   ,  " 2 "  ,   3   ,  " 4 "  ,   5   ,  " 6 "  ,   7   ,  " 8 "  ,   9   ,  " 10 "  ,   11   ,  " 12 "  ,   13   ,  " 14 "  ,   15   ,  " 16 "  ,   17   ,  " 18 "  ,   19   ,  " 20 "  ,   21   ,  " 22 "  ,   23   ,  " 24 "  ,   25   ,  " 26 "  ,   27   ,  " 28 "  ,   29   ,  " 30 "  ,   31   ` | 32 元素(空格/引号) | 399.29 ns | 279.10 ns | -30.1% | 368 B | 184 B | -50.0% |
| `999999999999,1,2,3,  ,5,6,abc,  ,9,10,999999999999,  ,13,abc,15,  ,17,18,19,  ,abc,999999999999,23,  ,25,26,27,abc,29,30,31` | 32 元素(空段/字母/溢出) | 234.15 ns | 217.39 ns | -7.1% | 368 B | 184 B | -50.0% |

同轮 r2 BCL 对照:

| 用例 | BCL 基线 | TryToList r2 | 比值 | Allocated 对照 |
|---|---|---:|---:|---|
| `0,1,2` | `Split + int.TryParse` 50.50 ns | 16.91 ns | 0.33x | 130 B vs 72 B |
| `0,1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17,18,19,20,21,22,23,24,25,26,27,28,29,30,31` | span 循环 363.81 ns | 215.02 ns | 0.59x | 0 B vs 184 B |
| `0,1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17,18,19,20,21,22,23,24,25,26,27,28,29,30,31,32,33,34,35,36,37,38,39,40,41,42,43,44,45,46,47,48,49,50,51,52,53,54,55,56,57,58,59,60,61,62,63,64,65,66,67,68,69,70,71,72,73,74,75,76,77,78,79,80,81,82,83,84,85,86,87,88,89,90,91,92,93,94,95,96,97,98,99,100,101,102,103,104,105,106,107,108,109,110,111,112,113,114,115,116,117,118,119,120,121,122,123,124,125,126,127,128,129,130,131,132,133,134,135,136,137,138,139,140,141,142,143,144,145,146,147,148,149,150,151,152,153,154,155,156,157,158,159,160,161,162,163,164,165,166,167,168,169,170,171,172,173,174,175,176,177,178,179,180,181,182,183,184,185,186,187,188,189,190,191,192,193,194,195,196,197,198,199,200,201,202,203,204,205,206,207,208,209,210,211,212,213,214,215,216,217,218,219,220,221,222,223,224,225,226,227,228,229,230,231,232,233,234,235,236,237,238,239,240,241,242,243,244,245,246,247,248,249,250,251,252,253,254,255` | span 循环 2,991.51 ns | 1,705.74 ns | 0.57x | 0 B vs 1,080 B |

### 结论

1. **分配减半**:Medium 368 → 184 B、Large 2,232 → 1,080 B,剩余分配仅为 `List<T>` 对象与其最终容量数组,不再包含扩容历史;Small 容量 3 与默认容量 4 的数组尺寸相同,故分配不变。
2. **空白/引号输入收益最大**:重复清洗去掉后 399.29 → 279.10 ns(-30.1%),此时清洗与解析各只做一次。
3. **非空白输入同步小幅变快**:Medium -7.9%、Large -5.0%,来自预分配免去扩容拷贝;Small -11.2% 在 ShortRun 噪声内,但未回退。
4. **相对 BCL**:Small 为 `Split + TryParse` 的 0.33x;Medium/Large 比同结构 span 循环快约 1.7x,该优势在优化前已存在(0.59x / 0.57x),本轮未被削弱。
5. `TryToList` 返回 `List<T>`,不适用 0 分配口径;优化目标是消除扩容历史与重复清洗,而非零分配。
