# SafeConverter 性能基准

基于 BenchmarkDotNet 的基准工程,用于复现并守护性能主张:

- **0 分配**:`Allocated` 列中 SafeConverter 路径应为 `0 B`(`TryToList` 等返回集合的 API 除外);
- **失败路径收益**:脏数据下与 `System.Convert` + `try/catch` 对照;
- **诚实对照**:成功路径与 BCL 专用 API 同输入对比,比值即语义(容错、泛型分发、窄化检查)的成本;
- **回归护栏**:优化前后在同一机器跑同一组基准,以 `Mean`/`Allocated` 变化判断是否回退。
- **轮次口径**:表格内所有比值必须取自同一次运行;跨轮只比较同轮 BCL 归一化比值,不比较绝对 ns。

当前规模:**27 个基准类、556 个基准方法**。数值、布尔、字符、日期时间、Guid、枚举、可空目标、object 分发、二进制读写与公开辅助类均有独立基准。

## 运行

```bash
# 全量(必须 Release,Debug 数字无意义);默认 job 预计 1.5 小时以上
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
- 快速模式:BenchmarkDotNet `ShortRun`,预热 3 × 1s、迭代 3 次,单轮;绝对数字用于前后对比,不作为最终长跑报告;
- 输入经 `[GlobalSetup]` 写入实例字段,避免常量折叠;
- 环境:Windows 11 (10.0.26300),Intel Core Ultra 7 270K Plus 3.70GHz,.NET 10.0.15 RyuJIT x86-64-v3。

```bash
dotnet run -c Release --project benchmarks/SafeConverter.Benchmarks -- \
  --filter "*LongParserQuickBenchmarks*" \
  --artifacts "benchmarks/artifacts-long-r2"
```

### 结果(单轮 ShortRun,优化前 r1 → 优化后 r2)

| 用例 | 输入示例 | Char 优化前 | Char 优化后 | Byte 优化前 | Byte 优化后 | BCL 基线 |
|---|---|---:|---:|---:|---:|---:|
| digits | `1234567890123` | 7.54 ns | 7.50 ns | 7.72 ns | 7.57 ns | 24.86 ns |
| max | `9223372036854775807` | 13.94 ns | 10.77 ns | 13.85 ns | 10.85 ns | 35.91 ns |
| min | `-9223372036854775808` | 56.15 ns | 10.92 ns | 55.11 ns | 11.27 ns | 36.05 ns |
| signed | `-1234567890123` | 41.13 ns | 7.35 ns | 44.56 ns | 7.87 ns | 24.30 ns |
| plus | `+1234567890123` | 40.54 ns | 7.33 ns | 43.62 ns | 7.86 ns | 29.30 ns |
| thousands | `1,234,567,890,123` | 49.32 ns | 10.06 ns | 53.72 ns | 9.68 ns | 29.24 ns |
| max_thousands | `9,223,372,036,854,775,807` | 63.22 ns | 13.79 ns | 68.39 ns | 13.56 ns | 41.26 ns |
| fraction | `1234567890123.45` | 63.88 ns | 7.84 ns | 59.78 ns | 7.90 ns | 22.98 ns |
| signed_fraction | `-1234567890123.45` | 81.54 ns | 7.86 ns | 82.14 ns | 8.30 ns | 22.73 ns |
| hex | `0x7FFFFFFFFFFFFFFF` | 20.35 ns | 9.96 ns | 17.17 ns | 9.36 ns | 9.35 ns |
| hex_min | `0x8000000000000000` | 20.37 ns | 9.97 ns | 17.18 ns | 9.40 ns | 9.19 ns |
| overflow | `9223372036854775808` | 62.33 ns | 10.10 ns | 60.82 ns | 10.11 ns | 33.69 ns |
| underflow | `-9223372036854775809` | 51.65 ns | 10.14 ns | 55.45 ns | 10.15 ns | 35.64 ns |
| whitespace | `" 1234567890123 "` | 12.18 ns | 9.00 ns | 14.02 ns | 10.43 ns | 26.80 ns |
| multidot | `1.2.3` | 4.54 ns | 2.51 ns | 4.93 ns | 2.75 ns | 9.19 ns |
| invalid | `abc` | 9.03 ns | 2.08 ns | 9.62 ns | 8.77 ns | 7.28 ns |
| suffix | `1234567890123abc` | 41.82 ns | 7.51 ns | 43.40 ns | 7.37 ns | 22.40 ns |

所有用例堆分配均为 `0 B`。

### 结论

1. **符号与小数不再回退 BCL**:`signed` / `plus` / `fraction` / `signed_fraction` 从 40-82 ns 降到 7-8 ns,降幅 82%-90%。
2. **边界与失败路径收益最大**:`min` 从 56 ns 降至 11 ns,`overflow` / `underflow` 从 52-62 ns 降至约 10 ns,`suffix` 从 42 ns 降至 7.5 ns;失败输入在状态机内直接返回,不再执行后续 BCL 尝试。
3. **千分位获得独立快路径**:普通千分位从约 50 ns 降至 10 ns,带千分位的 `long.MaxValue` 从 63-68 ns 降至约 14 ns。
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

### 结果(ShortRun,r1 优化前 → r2 优化后,同口径)

基准:`DoubleParserQuickBenchmarks`,5 用例 × 5 方法;`Convert.ToDouble` 外层 `try/catch`,`Bcl_DoubleTryParse` 使用 `ReadOnlySpan<char>` + `Float | AllowThousands`。优化前列取 r1,优化后与 BCL/Convert 列取 r2。

| 用例 | Char 优化前 | Char 优化后 | Byte 优化前 | Byte 优化后 | BCL `double.TryParse` | `Convert.ToDouble` |
|---|---:|---:|---:|---:|---:|---:|
| integer | 35.62 ns | **6.90 ns** | 36.57 ns | **6.86 ns** | 23.89 ns | 30.49 ns |
| decimal | 35.38 ns | **7.23 ns** | 40.05 ns | **7.24 ns** | 23.68 ns | 25.13 ns |
| exponent | 34.65 ns | 28.85 ns | 38.71 ns | 28.83 ns | 23.45 ns | 25.42 ns |
| thousands | 38.33 ns | 29.68 ns | 36.77 ns | 31.09 ns | 26.23 ns | 27.68 ns |
| invalid | 19.18 ns | 11.64 ns | 24.53 ns | 17.44 ns | 9.76 ns | 1,145.53 ns / 480 B |

### 千分位专项复测(r3,同口径 ShortRun,仅 2 个用例)

r3 用同一基准类只复测 `decimal` / `thousands`,此时整数部分千分位已并入快路径:

| 用例 | Char | Byte | BCL `double.TryParse` | `Convert.ToDouble` |
|---|---:|---:|---:|---:|
| decimal | 9.84 ns | 10.38 ns | 30.59 ns | 34.37 ns |
| thousands | 10.45 ns | 10.84 ns | 34.12 ns | 36.53 ns |

全部 `0 B`。跨轮绝对 ns 不可比,按同轮 BCL 归一化:
- `thousands`:r2 29.68 / 26.23 ≈ **1.13×**(略慢于 BCL) → r3 10.45 / 34.12 ≈ **0.31×**(快约 3.3x);
- `decimal`:r2 7.23 / 23.68 ≈ **0.31×** → r3 9.84 / 30.59 ≈ **0.32×**,收益稳定。

### 结论

- **简单整数/小数收益最大**:约 6.9-7.2 ns,比 BCL `TryParse` 快 3.3-3.5x,比优化前低约 80%;两种 Span 入口均为 `0 B`。
- **千分位在 r3 并入快路径**:整数部分允许任意位置逗号(前导逗号与小数部分逗号仍回退);r2 时仍回退 BCL(29.68 / 31.09 ns,约为同轮 BCL 的 1.13x),r3 同轮降到 10.45 / 10.84 ns、BCL 为 34.12 ns,约 0.31x BCL;小数回归用例 r3 同轮为 9.84 / 10.38 ns,仍约 0.32x BCL。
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
| iso | `2023-01-15 12:34:56` | 11.25 ns | 10.55 ns | 12.70 ns | 12.09 ns | 71.11 ns | 71.00 ns |
| iso_t | `2023-01-15T12:34:56` | 11.68 ns | 10.02 ns | 12.78 ns | 12.19 ns | 67.00 ns | 49.05 ns |
| compact | `20230115123456` | 28.81 ns | **6.64 ns** | 25.19 ns | **7.33 ns** | 16.16 ns | 817.98 ns / 424 B |
| compact_date | `20230115` | 11.50 ns | **5.77 ns** | 11.07 ns | **7.17 ns** | 13.96 ns | 821.74 ns / 392 B |
| date_only | `2023-01-15` | 61.03 ns | **8.78 ns** | 66.88 ns | **7.44 ns** | 42.31 ns | 41.24 ns |
| timestamp | `1673757296` | 15.37 ns | **8.86 ns** | 15.41 ns | **9.72 ns** | 21.23 ns | 964.99 ns / 408 B |
| invalid¹ | `2023-99-99` | 103.13 ns | **13.86 ns** | 112.28 ns | **13.08 ns** | 47.98 ns | 979.18 ns / 408 B |

¹ invalid 行为早退改动后的 r3 同轮读数;其余行为 r2 同轮(早退只影响结构匹配但分量非法的输入,不影响这些成功路径)。

### 结论

- **紧凑格式收益最大**:14 位从 28.8/25.2 ns 降到 6.6/7.3 ns,8 位从 11.5/11.1 ns 降到 5.8/7.2 ns;此前 14 位会先走完整时间戳解析再被范围拒绝。
- **纯日期补齐快路径**:`2023-01-15` 从 61.0/66.9 ns 降到 8.8/7.4 ns,约 7x。
- **时间戳单遍解析**:从 15.4 ns 降到 8.9/9.7 ns。
- **非法结构早退**:`2023-99-99` 从 103.1/112.3 ns 降到 13.9/13.1 ns,约 7.4x,已快于 BCL 的 48.0 ns;`Convert.ToDateTime` 因异常达 979 ns 且分配 408 B。
- **口径提醒**:BCL `DateTime.TryParse` 不支持紧凑格式与 Unix 时间戳语义,这些行的 BCL 读数多数是快速失败返回,不是同语义成功路径;ISO/纯日期行才是可比的成功路径。全部本库入口 `0 B`。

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

Byte 实现与基线完全相同,两轮读数几乎重合(1.67 → 1.68、1.87 → 1.86),可作为同条件控制组;在此前提下,Char 的 ASCII 折叠把 true/false 从 2.57/2.80 ns 降到 1.56/1.65 ns,约 **-39%/-41%**。

### 结论

- Char 侧收益成立:去掉每字符 `char.ToLowerInvariant` 后,true/false 约降 40%,同轮的 Byte 控制组证明不是机器漂移。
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
