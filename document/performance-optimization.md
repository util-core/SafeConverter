# 热路径性能优化记录

> 日期:2026-11-12
> 环境:.NET 10.0.15 / Windows 11 10.0.26300 / Intel Core Ultra 7 270K Plus
> 方法:BenchmarkDotNet 0.15.8 ShortRun,固定输入,同机前后对照。绝对数字仅用于本次相对比较,不是跨机器基线。

## 一、累计优化结果

| 场景 | 优化前 | 优化后 | 变化 |
|---|---:|---:|---:|
| string→int | 8.25 ns | 6.70 ns | **-19%** |
| span→int | 8.26 ns | 6.72 ns | **-19%** |
| object→int | 1.61 ns | 0.51 ns | **-68%** |
| string→enum | 24.10 ns | 9.31 ns | **-61%** |
| string→decimal | 35.90 ns | 19.61 ns | **-45%** |
| string→Guid | 22.88 ns | 12.39 ns | **-46%** |
| string→bool | 5.66 ns | 2.29 ns | **-60%** |
| string→DateTime | 91.65 ns | 71.40 ns | **-22%** |
| 紧凑日期 | 95.55 ns | 65.34 ns | **-32%** |
| 脏字符串→int(默认值) | 5.63 ns | 1.74 ns | **-69%** |
| 脏字符串→int(OrNull) | 6.16 ns | 4.44 ns | -28% |
| 窄化溢出→byte(默认值) | 2.21 ns | 2.11 ns | -4% |
| int→int | 0.202 ns | 0.203 ns | 持平 |
| long→byte | 0.240 ns | 0.235 ns | 持平 |
| enum→int | 0.204 ns | 0.203 ns | 持平 |
| byte[8]→long | 0.293 ns | 0.293 ns | 持平 |

## 二、与 BCL 内置方法对照

| 场景 | SafeConverter | BCL 最佳对照 | 比值 |
|---|---:|---:|---:|
| string→int | 6.70 ns | `int.Parse` 6.56 ns | 1.02x |
| span→int | 6.72 ns | `int.Parse` 6.56 ns | 1.02x |
| object→int | 0.51 ns | `Convert.ToInt32(object)` 0.62 ns | **0.82x(更快)** |
| string→decimal | 19.61 ns | `decimal.Parse` 21.64 ns | **0.91x(更快)** |
| string→DateTime | 71.40 ns | `DateTime.Parse` 69.80 ns | 1.02x |
| 紧凑日期 | 65.34 ns | `DateTime.TryParseExact` 62.47 ns | 1.05x |
| string→enum | 9.31 ns | `Enum.Parse` 6.09 ns / `Enum.TryParse(span)` 7.56 ns | 1.53x / 1.23x |
| string→Guid | 12.39 ns | `Guid.Parse` 8.08 ns / `Guid.TryParse(span)` 14.75 ns | 1.53x / **0.84x(更快)** |
| int→int | 0.203 ns | 直接返回 0.204 ns | 1.00x |
| long→byte | 0.235 ns | 手写范围检查 0.204 ns | 1.15x |
| enum→int | 0.203 ns | 直接强转 0.203 ns | 1.00x |
| byte[8]→long | 0.293 ns | `BinaryPrimitives` 0.275 ns | 1.07x |
| 脏数据失败路径 | 1.74 ns / 0 B | `Convert` + try/catch 1254 ns / 480 B | **约 720x(更快)** |
| 窄化溢出失败路径 | 2.11 ns / 0 B | `Convert` + try/catch 1033 ns / 320 B | **约 490x(更快)** |

说明:

- `string→bool` 的 BCL 基线在固定输入下被 BDN 完全常量化(0 ns),不可比;SafeConverter 实测 2.29 ns。
- 固定输入下 `Guid.Parse` 可能被 BDN 提前计算。轮换 16 个 Guid 输入复测(基准工程 `guid-rotating` 类别):BCL `Guid.Parse` 9.4~11.7 ns,SafeConverter 11.3 ns,实际约 1.0~1.2x;`Guid.TryParse(span)` 为 14.0 ns,SafeConverter span 入口更快。
- long→byte、byte[8]→long 的差距来自越界/长度校验语义,不是分发开销。

## 三、改动

### 1. int 热路径扁平化

- `ToInt<T>` / `ToInt32<T>` / span 重载直达 `ToIntOrNull`,去掉中间包装层;
- 新增 `CharSpanParser.ParseInt32OrNull` 与 `TryParseInt32` 核心:字符串与 span 入口跳过 `Parse<int?>` 的泛型分发和 `FromInt<int?>` 桥接;
- `ToIntOrNull<T>` 增加 object 早分流,string 分支直连解析核心;
- `ToIntOrNullFromObject` 用 `is` 模式匹配代替 `GetType()` + 类型句柄比较,object→int 快于 BCL。

### 2. 枚举解析去重

- `EnumParser.TryParse<T>` 改为直接调用强类型元数据 `EnumMeta<T>.TypedMeta.TryParse`,去掉委托与 tuple 层;
- 删除对同一输入的第二次 `Enum.TryParse`:int 底层枚举的名称由 `Enum.TryParse` 自身保证已定义,仅数字/符号/逗号输入需要值映射校验;非 int 底层(值映射以 int 为键)始终校验。该边界由既有 long 底层枚举测试锁定;
- `SafeConvert.To<T>(object)` 将枚举分流提前到目标类型链首位,string 输入直接进入 `EnumParser.Parse<T>`。

### 3. 字符串入口去泛型化

为热字符串入口补充非泛型重载,避免引用类型泛型共享实例化的 `typeof(T)` 运行时开销:

- `ToInt` / `ToInt32` / `ToIntOrNull` / `ToInt32OrNull`;
- `ToBool` / `ToBoolOrNull`;
- `ToDecimal` / `ToDecimalOrNull`;
- `ToDateTime` / `ToDateTimeOrNull`;
- `ToGuid` / `ToGuidOrNull`。

### 4. 大结构体避免可空返回

- Guid 新增非可空 `TryParseGuid(string/span, out Guid)`;`ToGuid` 直返回 16 字节 Guid,避免 `Nullable<Guid>` 通过内存返回。读路径 16.5→12.4 ns,span 路径 23→12.4 ns;
- decimal 新增 `TryParseDecimal(string/span, out decimal)` 与非可空 `Rounding` 重载;`decimal.Parse` 对照从 1.10x 降到 **0.91x**。

### 5. 其余热路径

- `SpanCleaner.Clean` 对首尾均无空格/BOM/引号的输入直接返回,跳过 `Trim`/`Unquote`;
- `CharSpanParser.Parse<T>` 删除与 `TryParse<T>` 重复的空串判断;
- `ToByteOrNull<T>` 提前 object 分流,`long`/`long?` 从 Rest 链前移到 string 之后;
- `To<T>(object)` 将常见非空目标类型(int/long/double/bool/DateTime/Guid/string)前移到可空类型之前;
- 紧凑日期(8/14 位纯数字)直接走 `TryParseExact(DateTimeStyles.None)`,跳过必定失败的 `DateTime.TryParse`,且不再为全数字输入支付空白解析成本。

## 四、护栏

- 175/175 测试通过,含可空枚举、long 底层枚举、UTF8 枚举、手动注册元数据、Guid 全格式/0x 格式等边界;
- 0 分配保持:基准 `Allocated` 列全为 0 B;
- 容错格式(hex/小数截断/宽松 bool/Unix 时间戳)、OrNull 语义、InvariantCulture、窄化越界返回 null 均保持不变;
- 唯一收紧点:长整型底层枚举超出 int 范围时统一返回 false(与既有测试语义一致)。

## 五、复现

```bash
dotnet run -c Release --project benchmarks/SafeConverter.Benchmarks -- --job short
```

完整命令与场景矩阵见 [benchmarks/README.md](../benchmarks/README.md)。

## 六、第二轮系统性优化

> 日期:2026-11-12
> 方法:同机 BenchmarkDotNet 0.15.8 ShortRun,优化前后各跑一次相同的 76 项新增基准,报告分别保存在 `benchmarks/artifacts-before/results/` 与 `benchmarks/artifacts-after/results/`。
> 两次运行期间机器负载不同,BCL 基线绝对耗时整体上浮 20%~40%,因此以同次运行内相对 BCL 基线的 `Ratio` 判断收益,不以跨次绝对纳秒数为准。

### 1. 基准覆盖扩充

原有基准只覆盖 `string→int/decimal/DateTime/bool/Guid/enum`、装箱、失败路径、二进制读 long 与 Guid 轮换。本轮新增三个基准类共 76 项:

- `NumericTextBenchmarks`:纯数字 char/UTF-8、泛型入口、容错格式(hex/小数截断/千分位/符号/引号)、多点失败、枚举变体;
- `DateTextBenchmarks`:8 位与 14 位紧凑日期、ISO 日期时间、Unix 秒/毫秒、DateOnly/TimeOnly/TimeSpan/DateTimeOffset,均含 UTF-8 对照;
- `PipelineBenchmarks`:`SpanCleaner` char/byte、UTF-8 基元、泛型与专用入口对照、返回集合/数组的分配路径。

### 2. 改动

- **纯 ASCII 数字快路径**:新增 `Internal/AsciiNumberParser.cs`,一次扫描完成无溢出累加,命中时直接返回;符号、千分位、空白、十六进制与小数截断仍回退 BCL,`NumberStyles` 语义不变;
- **移除入口固定成本**:两个 span 解析器的 `TryParse<T>` 不再无条件执行 `IsNumeric<T>()` 与全串多点扫描,多点校验下沉到整数截断分支;
- **多点失败路径短路**:实测多点校验下沉后脏串从 1.7 ns 退化到 17.6 ns,随即在 int/long 核心的快路径之后补回短路;最终复测为 2.43 ns / 2.83 ns / 4.14 ns(char、char 泛型、UTF-8),与优化前同量级,且纯数字路径不受影响;
- **固定格式日期手写解析**:新增 `Internal/DateTextParser.cs`,8/14 位紧凑日期与 19 位 `yyyy-MM-dd HH:mm:ss`(含 `/`、`T` 变体)按位解析并做完整范围校验,非法输入回退 BCL;UTF-8 侧同步接入,紧凑/ISO 日期不再转码;
- **UTF-8 清洗对齐**:`SpanCleaner.Clean(byte)` 补齐与 char 版一致的干净输入直接返回快路径;
- **非可空文本入口**:`ToXOrNull(ReadOnlySpan<char>)` 系列由 `Parse<T?>` 改为非可空 `TryParse<T>`,消除大结构体可空返回;基准中 long/DateTime 路径原有的 32 B 分配随之归零;
- **边界护栏**:新增 `AsciiNumberParserTest` 与 `DateTextParserTest` 共 10 个用例,锁定溢出、非纯数字回退、多点截断与日期非法分量。

### 3. 收益

`Ratio` 为该类别内相对 BCL 基线的倍数,数值越小越快。

| 场景 | 优化前 Ratio | 优化后 Ratio | 变化 |
|---|---:|---:|---:|
| string→int | 4.01 | 0.72 | **-82%** |
| span→int | 4.08 | 0.66 | **-84%** |
| 泛型 `Parse<int>` | 5.17 | 0.68 | **-87%** |
| UTF-8→int | 4.82 | 0.89 | **-82%** |
| string→long | 10.33 | 0.65 | **-94%** |
| UTF-8→long | 5.79 | 0.90 | **-84%** |
| 8 位紧凑日期 | 1.68 | 0.11 | **-93%** |
| 14 位紧凑日期 | 2.02 | 0.35 | **-83%** |
| ISO 日期时间 | 1.40 | 0.09 | **-94%** |
| 泛型 ISO 日期时间 | 1.08 | 0.09 | **-92%** |
| UTF-8 ISO 日期时间 | 1.14 | 0.12 | **-89%** |
| 枚举名称 | 1.09 | 0.57 | **-48%** |

数字与多点路径取最终复测 `artifacts-final/results/`(含多点短路修复),其余类别取 `artifacts-after/results/`(该修复不影响这些类别)。优化后 `SafeConvert.ToInt( "123456789" )` 为 4.88 ns,同次运行 `int.Parse` 为 6.78 ns;ISO 日期时间为 8.28 ns,同次运行 `DateTime.Parse` 为 90.14 ns。

管线类补充:UTF-8 干净文本清洗 1.72 → 0.60 ns,泛型 `To<int>(span)` 21.23 → 4.66 ns,泛型 `To<DateTime>(span)` 79.45 → 8.05 ns,专用 `ToDateTime(span)` 96.10 → 8.27 ns 且 32 B 分配归零。

### 4. 分配

优化前 `SafeConvert_Long`、`CompactDate8_SafeConvert`、`CompactDateTime14_SafeConvert`、`Iso_SafeConvert`、`Unix_Seconds`、`Unix_Milliseconds`、`Typed_DateTime` 均报 32 B;优化后这些项全部为 `0 B`,零分配主张扩展到 long 与日期文本入口。返回数组/集合的 API 仍按预期分配。

### 5. 护栏

- 213 个运行期用例与 5 个生成器用例全部通过;
- 新增基准中新增类别的 `Allocated` 列除返回集合/数组的 API 外均为 `0 B`;
- 多点串(`1.2.3`)、hex、小数截断、千分位、符号、引号包裹与 BOM、非法日期、非 int 底层枚举等语义保持不变;
- 已知边界:int/long 的多点失败输入已短路至 2~4 ns;byte/sbyte/short/ushort/uint/ulong 仍走完整解析链(约 17 ns),远低于 `System.Convert` + try/catch 的异常路径,该路径不是热路径,后续可按需补同样的短路。

### 6. 复现

```bash
dotnet run -c Release --project benchmarks/SafeConverter.Benchmarks -- --job short --filter "*NumericTextBenchmarks*" "*DateTextBenchmarks*" "*PipelineBenchmarks*" --artifacts "benchmarks/artifacts-after"

# 只复测数值类(多点短路修复后的最终口径)
dotnet run -c Release --project benchmarks/SafeConverter.Benchmarks -- --job short --filter "*NumericTextBenchmarks*" --artifacts "benchmarks/artifacts-final"
```

## 七、分配盲区修复

> 日期:2026-11-13
> 方法:TDD。先加语义快照与分配断言,红灯后改实现,绿灯后全量回归;BDN Dry/ShortRun 复核稳态分配。

### 1. 十六进制文本转字节数组

`BufferConvert.HexToBytes` 原实现每字节 `Substring(i*2, 2)` 再 `Convert.ToByte(string, 16)`。32 字符输入实测 **552 B/op**:16 次 `Substring` 共 512 B + `byte[16]` 40 B。改为 `ReadOnlySpan<char>` 两趟遍历:先统计有效半字节,再按 nibble 查表写入;`Trim`/`Replace`/`0x` 前缀处理由 span 跳过分隔符与前缀取代。

| 场景 | 优化前 | 优化后 |
|---|---:|---:|
| hex 文本→byte[](32 字符) | 552 B/op | **40 B/op**(仅结果数组) |

`Validation.IsHexString` 判定语义不变:大小写、0x 前缀、`-`/`:`/空格分隔符、首尾空白、非 hex 文本回退 UTF-8 均保持。对已被判定拒绝的非法字符,新实现返回空数组而非抛异常,与零抛错主张一致。

### 2. 基准护栏

新增 `CoverageGapBenchmarks` 三类:`nullable-targets`(可空目标泛型)、`object-targets`(object→long/double/bool/DateTime/Guid/TimeSpan 与 BCL 对照)、`flags-value`(Flags 数值组合掩码路径)。`PipelineBenchmarks` 的 `allocating-apis` 补 `Alloc_ToBytesHex`。

ShortRun 复核 `Flags_NumericCombination` 19.25 ns / 0 B、`Flags_NameCombination` 13.30 ns / 0 B;Dry 单次运行的 48 B / 440 B 是元数据一次性初始化,不是稳态分配。

### 3. 护栏

- 260 个运行期用例与 7 个生成器用例全部通过;
- 新增 `BufferConvertHexTest` 锁定 13 组 hex 格式快照与零中间分配断言;
- `Alloc_ToBytesHex` 的 `Allocated` 列由 552 B 降至 40 B,其余新增类别稳态为 0 B。

## 八、枚举名称解析生成期查表

> 日期:2026-11-13
> 方法:TDD。生成器产物契约断言先红,运行时语义快照锁定 BCL 行为后改生成器;同机前后各跑一次 ShortRun `string->enum` 类别。

### 1. 改动

`EnumMetaGenerator.BuildMetaClass` 生成 `TryParseName( ReadOnlySpan<char>, out TEnum )`:按名称长度分桶,桶内用 `StringComparison.OrdinalIgnoreCase` 比较,命中直接赋枚举常量。三个 `TryParse` 重载改为「先查表,未命中再回退 `Enum.TryParse`」,数字、符号与逗号组合输入语义不变。

大小写冲突处理:BCL `Enum.TryParse(ignoreCase:true)` 实测对 `{ A=1, a=2 }` 与 `{ a=2, A=1 }` 一律返回**值最小**的成员,与生成侧 `NameToValueMap` 的「先声明者」口径不同。生成期按 `OrdinalIgnoreCase` 分组,冲突组不进查表、整组回退 BCL,避免语义回归。关键字成员名经标识符转义后引用,全冲突枚举不生成空 switch。

### 2. 收益

| 场景 | 改造前 | 改造后 | 变化 |
|---|---:|---:|---:|
| `string→enum`(同机前后) | 16.253 ns | 9.635 ns | **-41%** |
| 相对 `Enum.Parse` 的 Ratio | 2.68 | 1.64 | **-39%** |

两次运行的 BCL 基线为 6.069 ns / 5.870 ns,可比;`Allocated` 均为 0 B。第一节记录的 9.31 ns 属跨次口径,不与本次绝对值直接比较。

### 3. 护栏

- 262 个运行期用例 + 8 个生成器用例全部通过,0 警告 0 错误;
- 新增 `EnumParserNameLookupTest` 锁定名称、大小写、冲突反转、关键字成员名、数值与未定义值、Flags 组合、long 底层大值、UTF-8、可空、手动注册与无元数据;
- 新增 `EnumNameLookupSample` 与生成器产物契约断言。

### 4. 剩余空间

名称路径仍慢于 BCL `Enum.Parse`(9.64 vs 5.87 ns),剩余成本在 `EnumParser` 的 `GetRawValue` + `IsDefinedValue` 定义校验回表、接口虚分派与静态元数据访问。UTF-8 入口仍先转码到 char 再查表,零转码需新增运行时契约,属独立议题。

## 九、UTF-8 枚举名称零转码

> 日期:2026-11-13
> 方法:TDD。生成器产物契约与长名称分配断言先红,语义护栏锁定后实现;仅还原 `EnumParser.cs` 做同机前后 ShortRun 对照。

### 1. 契约与改动

新增独立 public 接口 `IUtf8EnumMeta<TEnum>`(`IUtf8EnumMeta.cs`),`IEnumMeta<T>` 与 `IEnumMeta` 一字未改。生成类在实现原有两个接口之外再实现 `IUtf8EnumMeta<TEnum>` 与 `IUtf8EnumMeta<TEnum?>`,输出两份 `TryParseName( ReadOnlySpan<byte>, out TEnum/TEnum? )`:按 UTF-8 字节长度分桶,桶内用 `"Name"u8` 常量逐字节做 ASCII 大小写不敏感比较,命中直接赋枚举常量。

`EnumParser.TryParse<T>( ReadOnlySpan<byte> )` 用 `typed is IUtf8EnumMeta<T>` 探测:命中则完成定义校验后直接返回,未命中(数字、Flags 组合、手动注册、无元数据、非 ASCII 名称)保留原 `Encoding.UTF8.GetChars` 转码回退。默认行为由回退分支承担,不引入接口默认实现,**用户侧 0 改动、0 配置**。

### 2. 边界与两处收紧

- 只把全 ASCII 且无大小写冲突的成员名放进字节查表。非 ASCII 名称不做 Unicode 折叠、整组回退 char 路径(比原计划的「精确字节比较」更保守),避免与 `StringComparison.OrdinalIgnoreCase` 的 Unicode 折叠语义分叉,也避开 u8 字面量的转义差异;
- 查表命中即名称输入,`NeedsDefinitionCheck` 恒为 false,**不需要补 byte 版**。定义校验条件退化为 `meta.IsFlags == false || meta.DataType != typeof( int )`,与 char 版在名称输入下完全一致;
- `IEnumMeta<T>` 未改动,手动注册实现与已编译第三方实现不受影响;生成器未生效时自动回退到转码路径,功能正确只是不加速。

### 3. 收益

| 场景 | 改造前 | 改造后 | 变化 |
|---|---:|---:|---:|
| UTF-8 短名称(`utf8-enum`,同机前后) | 17.327 ns | 12.671 ns | **-27%** |
| 相对 `Encoding.UTF8.GetChars` 的 Ratio | 6.64 | 4.88 | **-27%** |
| UTF-8 长名称(278 字节)分配 | 600 B/op | **0 B/op** | 归零 |

两次运行 BCL 基线为 2.611 / 2.596 ns,可比;短名称 `Allocated` 均为 0 B。

### 4. 护栏

- 264 个运行期用例 + 9 个生成器用例全部通过,0 警告 0 错误;
- 新增 `EnumParserUtf8LookupTest`:长名称零分配断言,以及精确名、ASCII 大小写折叠、数值与未定义值、Flags 组合、可空枚举、手动注册、无元数据、非 ASCII 回退;
- 新增 `LongNameEnum`、`AccentNameEnum` 样本与生成器产物契约断言;`CoverageGapBenchmarks` 补 `utf8-enum` 类别。

UTF-8 短名称仍为 12.67 ns,高于单独的 `GetChars`(2.60 ns),剩余成本仍是定义校验回表与元数据访问,属下一议题。

## 十、名称命中消除定义校验回表

> 日期:2026-11-13
> 方法:TDD。生成器契约与接口探测断言先红,语义护栏锁定后改 `EnumParser` 与生成器;同机前后各跑一次 ShortRun `string->enum` 与 `utf8-enum` 类别,基线为第九节末态(UTF-8 命中处带定义校验、char 走 `typed.TryParse`)。

### 1. 改动

新增独立 public 接口 `INameEnumMeta<TEnum>`(`INameEnumMeta.cs`),`IEnumMeta<T>` 与 `IUtf8EnumMeta<TEnum>` 一字未改。生成类再实现 `INameEnumMeta<TEnum>` 与 `INameEnumMeta<TEnum?>`,把第八节的私有 `TryParseName` 查表升级为接口公开实现(两份签名)。

`EnumParser` 两条命中路径改为直达返回:char 入口 `typed is INameEnumMeta<T>` 命中即返回,不再经 `typed.TryParse` 绕行;UTF-8 入口命中后不再做定义校验(第九节末态仍校验)。查表命中返回的必然是生成期枚举常量,`GetRawValue` + `IsDefinedValue` 回表纯属冗余。未命中路径(数字、Flags 组合、逗号组合、大小写冲突组、非 ASCII 名称、手动注册、无元数据)保留原校验与转码逻辑,语义不变。默认行为仍由回退分支承担,**用户侧 0 改动、0 配置**。

### 2. 收益

| 场景 | 改造前 | 改造后 | 变化 |
|---|---:|---:|---:|
| `string→enum`(同机前后) | 9.652 ns | 1.977 ns | **-79%** |
| 相对 `Enum.TryParse` 的 Ratio | 0.98 | 0.20 | **-79%** |
| UTF-8 短名称(`utf8-enum`,同机前后) | 13.655 ns | 5.987 ns | **-56%** |
| 相对 `Encoding.UTF8.GetChars` 的 Ratio | 5.29 | 2.28 | **-57%** |

两次运行 `Enum.TryParse` 为 9.889/9.672 ns、`GetChars` 为 2.582/2.622 ns,可比;`Allocated` 均为 0 B。基线场 `string→enum` 9.652 ns 与第八节末态 9.635 ns 互证;改造后场 `Enum.Parse` 均值受一次离群影响(中位 5.864 ns 与基线场 5.849 ns 一致)。

名称路径首次快于 BCL `Enum.Parse`(1.98 vs 5.85 ns),第八节遗留的「仍慢于 BCL」反转。累计:名称路径 16.253 → 9.635 → 1.977 ns(八、十),UTF-8 路径 17.327 → 12.671 → 5.987 ns(九、十)。

### 3. 护栏

- 266 个运行期用例 + 10 个生成器用例全部通过,0 警告 0 错误;
- 新增 `TestGeneratedMeta_NameLookupContract`(产物含 `INameEnumMeta` 与 `public bool TryParseName`)与 `TestTryParse_NameLookupContract`(反射断言运行时接口实现);
- 新增 `TestTryParse_DefinitionCheckFallback` 锁定未命中路径语义:`FixNonFlags` 的 `"A,B"`/`"A,C"` 必须 false、`"A"` true;`TestFlags` 组合与未定义值行为不变;`EnumParserUtf8LookupTest` 补 UTF-8 `"A,B"u8` 拒绝护栏。

### 4. 剩余空间

命中路径剩余成本仅接口虚分派、静态元数据访问与一次短名称比较,已低于 `Enum.Parse` 三倍,继续压缩需 SIMD 比较或泛型静态缓存,边际收益不值得。数字与 Flags 组合输入仍走 BCL + 校验,属语义必需,非性能欠账。
