# SafeConverter 迁移方案

> 状态:方案已确认,待实施
> 日期:2026-11-12
> 来源:Util 框架 `Util.Core` 转换簇抽包

---

## 一、背景

### 1.1 现状

Util 框架的核心转换能力集中在 `Util.Core` 内,是一个运行多年、覆盖面完整的转换簇:

| 组件 | 位置 | 规模 | 说明 |
|---|---|---|---|
| 转换门面 | `Helpers/Convert.cs` + `Convert.Object.cs` | 4067 + 922 行 | 14 种基元类型 × T/object/string/span/byte[] × 非空/OrNull 全矩阵 |
| 泛型桥接 | `Converts/GenericTypeConverter.cs` | 799 行 | 纯 `Unsafe.As` 双向桥,零依赖 |
| 数值/日期转换器 | `Converts/NumericConverter.cs`、`DateConverter.cs` | 97 + 63 行 | |
| span 解析 | `Spans/CharSpanParser.cs`、`ByteSpanParser.cs`、`TimeSpanParser.cs` | 728 + 820 + 134 行 | InvariantCulture,支持紧凑日期、hex、unix 时间戳 |
| 二进制读写 | `Helpers/Buffer.cs` | 1730 行 | 字节序读写(D2R 专用冷功能;迁入后改名 `BufferConvert`) |
| 测试 | `test/Util.Core.Tests/Helpers/ConvertTest.cs` 等 | 4590 行 + Span 系列 | 质量凭证,必须随迁 |

内部使用面:51 个文件调用 `Util.Helpers.Convert`,是框架地基。

### 1.2 为什么抽成独立包

**定位:独立第三方组件库。Util 只是它的用户之一,不是它的品牌。**

- 命名与 Util 解耦(已确认:不用 `Util.*` 前缀,详见第四节);
- 目标受众是所有有转换需求的 .NET 开发者,不只是 Util 生态用户;
- Util.Core 改为引用该包,51 个调用点机械改名。

---

## 二、库的价值(全部为实测数据)

### 2.1 四条核心主张

| 主张 | 结论 | 证据 |
|---|---|---|
| 零抛错 | ✔ 44/45 通过,1 个例外已定位 | 45 项脏输入(null/空串/溢出/错误装箱类型)全部安全返回默认值;唯一例外见 5.4 |
| 0 分配 | ✔ 完全成立 | 所有路径 0 B/op;BCL 自己的 `TryParseExact` 反而有 40 B/op |
| 高性能 | ✔ 强在失败路径与脏数据 | 失败路径 32ns/0B vs BCL 异常式 1661ns/624B(**52 倍**) |
| 容错 | ✔ 最强的一项 | 见 2.2 |

### 2.2 文化压力对比(经典生产事故场景)

| 文化 | 输入 | System.Convert | 本库 |
|---|---|---|---|
| zh-CN | `"1.5"` | 1.5 | 1.5 |
| de-DE | `"1.5"` | **15**(小数点被当千位符) | 1.5 |
| tr-TR | `"1.5"` | **15** | 1.5 |
| ar-SA | `"1.5"` | **抛 FormatException** | 1.5 |
| ar-SA | `"2023-01-01"` | **抛 FormatException** | 2023-01-01 |

### 2.3 容错格式支持(实测输出)

`"true"/"TRUE"/"1"`→bool、`" 12 "`(空白修剪)、`"0x10"`(hex)、`"12.9"`→12(截断)、
`yyyyMMdd`/`yyyyMMddHHmmss` 紧凑日期、unix 秒/毫秒量级自动识别、Guid D/N/16 字节、
byte[] 字节序读取、csv→`List<T>`、窄化越界返回 null(300L→byte)。

### 2.4 成功路径与 BCL 的关系(诚实表述)

- 成功路径比 BCL 专用 API 慢 2~4x(string→int 38 vs 12ns)——**这是语义换来的成本**(泛型分发、容错检查),不是缺陷;
- BCL 没有可比 API:没有 OrNull 语义、没有泛型入口 `To<T>(object)`、没有窄化范围检查、没有枚举转换;
- **对外叙事钉死:不写"比 BCL 快"**,写"脏数据吞吐 52 倍 + 全程 0 分配 + BCL 没有的能力"。自定义处理代码不可能反超 BCL 专用实现,这是结构性事实。

### 2.5 市场扫描:无同类可用库

| 候选 | 零抛错 | 高性能 | 结论 |
|---|---|---|---|
| `System.Convert` | ✘ 抛异常+文化敏感 | — | de-DE 下 1.5→15 |
| `int.TryParse` 家族 | ✔ 单点 | ✔ | 只支持 string→单类型,矩阵要自己写 |
| UniversalTypeConverter | ✘ 抛 InvalidConversionException | ✘ 反射 | 不合格 |
| Transformations(NuGet) | 半 ✔(ConvertTo 抛) | ✘ 非 span | 大杂烩库,PolyForm Strict 限制许可 |
| NewLife.Core Convert | ✔ 默认值语义 | ✘ try/catch 兜底+反射 | 思路最接近,绑死 NewLife 生态 |
| Furion / Masuit.Tools 的 ToInt | ✔ | ✘ try/catch 兜底 | 异常照样上失败路径 |
| ComponentModel TypeConverter | ✘ 抛 | ✘ 反射 | 老方案,AOT 不友好 |
| `IParsable`/`ISpanParsable`(.NET 7+) | ✘ Parse 抛 | ✔ | 基础设施,非成品转换 API |

**结论:零抛错 + 0 分配 + 泛型入口 + 窄化语义 + 文化免疫 + 容错格式的组合,两个市场均无现成库。**

---

## 三、技术选型:泛型 typeof 分发 vs BCL 式重载打散(实测已定案)

### 3.1 争议

现有设计用泛型 `ToIntOrNull<T>(T input)`,内部 `typeof(T)` 判断,依靠 JIT 常量折叠与内联提速。
备选方案是 BCL 做法:每个参数类型一个重载(`ToIntOrNull(string)`、`ToIntOrNull(long)`……),彻底编译期绑定。

理论差异:**值类型**(int/long)泛型按类型特化,typeof 被常量折叠,零开销;**引用类型**(string/object/byte[])泛型走共享规范实例化(__Canon),typeof 是运行时句柄比较。因此理论上只有引用类型路径重载可能占优。

### 3.2 A/B 实测(解析逻辑完全一致,仅入口形态不同)

| 场景 | 泛型(同层) | 重载(同层) | 真实 Util 路径 |
|---|---|---|---|
| string→int | **20.8 ns** | 23.7~31.0 ns | 38.0 ns |
| object→int | 7.4 ns | 7.1 ns | 13.0 ns |
| int→int 直返 | 3.8 ns | 3.6 ns | 7.3 ns |
| long→byte 窄化 | — | **3.6 ns** | 10.0 ns |

(环境:.NET 10,Release,2M 次迭代,GC 分配差值法;复跑稳定)

### 3.3 结论

1. **typeof 分发机制本身开销 ≈ 0。** 值类型如理论预期被折叠;引用类型的运行时句柄比较实测 0~3ns,且调用点内联后 JIT 做类型参数替换,string 路径泛型反而略快。
2. **打散重载换不来性能**,还要付出 API 面积爆炸(14 目标 × ~16 源 × 2 语义 ≈ 450 个方法)与维护成本。**维持泛型 API 不变。**
3. 真实开销在**层数**:`Util.ToInt(string)` 38ns vs 同逻辑单层 20.8ns(差 17ns:`GenericTypeConverter.ToString` 包装、`Parse→TryParse` 二级链、`FromInt` 等中间层);`ToByte(long)` 10ns vs 单层 3.6ns(差 6ns:`ToByteOrNull→Rest→ConvertToByte` 链)。

### 3.4 迁移中的性能动作

- **热路径扁平化**:string/object/byte[]/主要值类型的入口直达解析核心,砍掉中间包装层,预期把 string→int 从 38ns 压到 ~21ns、long→byte 从 10ns 压到 ~4ns;
- 行为语义不变(容错格式、OrNull 语义、InvariantCulture 全保留),4590 行测试护栏;
- 可选:为最热入口提供少量非泛型重载作语法糖(纯 API 体验,性能等价),默认不做。

---

## 四、命名(已查重确认)

| 项 | 值 | 说明 |
|---|---|---|
| 底座包 NuGet ID | `TypeMetadata` | 查重可用;命名空间与包同名,刻意 ≠ 类名 `TypeMeta`(避免双名);元数据语义,其它基础设施另抽包 |
| 转换包 NuGet ID | `SafeConverter` | 查重可用;名词形式;与 2015 年死包 `SafeConvert` 无关 |
| 底座入口类 | `TypeMeta<T>` | 类名保持 Util 原名不变,Util 接入时仅改 using |
| 根命名空间 | `SafeConverter` | 与包 ID 一致;刻意避开与类名同名(避免 C# 解析歧义) |
| 入口类 | `SafeConvert` | 与 `System.Convert` 不同名,零冲突 |
| 伴生生成器(后期) | `SafeConverter.Generators` | 枚举元数据源生成器,产物注册到底座目录 |
| 仓库 | `components` 多包仓库 | `src/TypeMetadata` + `src/SafeConverter` 同仓演进 |

调用点形态:

```csharp
using SafeConverter;
using TypeMetadata;

SafeConvert.ToInt("abc")           // 0,不抛
SafeConvert.ToDecimalOrNull(dirty) // null
SafeConvert.To<Guid>(boxed)        // 泛型入口
TypeMeta<MyEnum>.IsEnum            // 底座:每类型元数据,全应用唯一缓存
```

---

## 五、迁移方案

### 5.1 分层架构:底座包 TypeMetadata(每类型元数据的唯一权威)

**问题**:`TypeMeta<T>` 是泛型静态类,每个 T 一份静态元数据缓存。如果转换库私有一套 `TypeMeta<T>`,Util 与未来的其它组件又各有一套,同一个枚举类型会在多个静态类里重复产生元数据——浪费内存,且语义分裂。

**解法**:把最基础的类型元数据抽成独立底座包,转换库、未来的组件、Util 重构后都引用同一份。底座只装元数据语义,未来其它基础设施另抽独立包:

```
TypeMetadata  ← 底座包(NuGet ID 查重可用;命名空间 = 包名,刻意 ≠ 类名 TypeMeta,无双名)
└── TypeMeta<T>          Type/UnderlyingType/IsNullable/IsValueType/IsEnum/IsInteger,纯类型事实静态缓存
                         (枚举元数据与解析工厂不在此包,见 SafeConverter)

      ↑ 引用                                ↑ 重构后引用
  SafeConverter                             Util
  (转换库 + 枚举体系 + 嵌入生成器)           (未来)
```

**枚举体系归 SafeConverter**(决策:枚举不进 TypeMeta,要么独立包要么进转换库——因枚举的唯一消费方是转换,选后者):

```
SafeConverter.nupkg(单一包,生成器嵌入 analyzers/dotnet/cs,CallSiteAop 打包模式)
├── 转换门面 SafeConvert / BufferConvert 全量 / CharSpanParser / ByteSpanParser / TimeSpanParser
├── 枚举体系 IEnumMeta(IReadOnlyDictionary) / EnumMetaCatalog / EnumParser / EnumHelper
│           EnumMeta<T>(per-T 枚举元数据+解析器缓存,一次固化)
└── SafeConverter.Generators(工程 IsPackable=false,DLL 打进主包 analyzers 通道)
    枚举收集:消费程序集全部枚举 + [EnumParse] 标记方法调用点上的枚举(含 BCL)
    产物:XMeta : IEnumMeta<X>, IEnumMeta<X?> + [ModuleInitializer] 注册
```

**设计原则**:泛型静态类的 per-T 缓存是隐式单例,谁私有一份,谁就制造重复内存——底座包是这类缓存的唯一所有权(单一事实来源)。生成器产物注册到底座目录,转换库与未来的 UI 显示等消费方共享同一份元数据。

**过渡期说明**:本次迁移**不动 Util** → Util 自有的 `Util.Reflections.TypeMeta<T>` 与底座包并存,同一枚举类型在过渡期内各缓存一份(内存开销可接受,行为互不影响);Util 重构接入后归一为一份。

### 5.2 节奏

- **第一步(纯搬迁,不动 Util)**:在 components 仓库内建 `src/TypeMetadata`(底座)与 `src/SafeConverter`(引用底座)+ 测试,行为零变化;
- **第二步(优化)**:热路径扁平化 + 矩阵样板源生成化;
- **Util 接入:不在本次范围**,待 Util 重构时统一进行(见 5.6)。

### 5.3 边界清单

| 处置 | 内容 | 去向 |
|---|---|---|
| 迁入底座 | `TypeMeta<T>`(69 行,类名不变)、`IEnumMeta`(29)、`IEnumMeta<T>`(14)、`EnumParseAttribute`(8)、`IgnoreEnumMetaAttribute`(44)、`EnumMetaCatalog`(28)、`EnumParser`(95);`Validation.IsIntegerType` 逻辑内联进 `TypeMeta<T>` 静态构造 | `TypeMetadata` |
| 直接迁移 | `GenericTypeConverter`(799 行,零依赖)、`NumericConverter`(97)、`CharSpanParser`(728)、`ByteSpanParser`(820)、`TimeSpanParser`(134)、基元转换矩阵、`ToList<T>(span)` | `SafeConverter` |
| 小改造 | `DateConverter`(63,复制 `Time.Normalize`/`GetTimeFromUnixTime*` 为私有实现)、`To<T>` 砍掉 JsonElement fallback(保持零依赖) | `SafeConverter` |
| 留在 Util.Core(本次不动) | `Buffer`(1730,D2R 专用)、`ToProperties`/`ToDictionary`(`IProperty` 体系)、`Helpers/Enum.cs`(838)、`Enums/EnumHelper.cs`(138,不被底座引用)、`Reflections/TypeMeta.cs` 原件 | — |

底座零 NuGet 依赖(net10.0 单目标起步);SafeConverter 引用 TypeMetadata,生成器引用 Microsoft.CodeAnalysis 与 SourceGenerators.Shared(仅编译期/分析器)。

### 5.4 枚举接入决策(已全部落定并实施)

1. **TypeMeta 纯类型事实化**:枚举元数据与解析工厂(`CreateEnumParser`)全部移出,`TypeMeta<T>` 只保留 Type/UnderlyingType/IsNullable/IsValueType/IsEnum/IsInteger;枚举 per-T 缓存 = SafeConverter 的 `EnumMeta<T>`(Meta + TypedMeta 缓存)。
2. **元数据驱动,不搞反射**:无元数据时解析返回 false、取值返回 null,零抛错;不做反射解析回退。ModuleInitializer 时序保证生成器场景注册先于首次访问,晚注册在首次访问时补齐。
3. **IEnumMeta 字典只读化**:`IReadOnlyDictionary` 契约,生成器产物属性类型同步调整。
4. **生成器产物沿用 Util 形态**:双接口(含可空)+ OrdinalIgnoreCase + ModuleInitializer,注册目标改指 SafeConverter。
5. **生成器嵌入主包**:CallSiteAop 打包模式,单一 NuGet,安装即有生成器。
6. **门面标记 `[EnumParse]`**:SafeConvert 全部泛型入口标记,消费方调用点上的枚举(含 BCL)被生成器自动收集——Util 门面未标记导致 ConsoleColor 抛异常的实测坑被结构性消除。
7. **object 装箱路径保留 IConvertible**:运行时动态枚举的唯一全类型正确机制(Util 原行为)。

### 5.5 实施状态(第一步已完成)

1. ✔ `TypeMetadata/` 底座(net10.0,零依赖):TypeMeta<T> 纯类型事实,6 测试全绿;
2. ✔ `SafeConverter/` 转换库:全量迁移 + Convert→SafeConvert 改名 + 门面 [EnumParse] 标记 + 枚举体系(去除反射回退);`BufferConvert` 全量随迁(ToBytes 依赖 TryWrite 族,裁剪会级联,修正原"留 D2R"计划——字节转换工具本属转换包);
3. ✔ `SafeConverter.Generators/`:EnumMetaGenerator retarget(SourceGenerators.Shared 接入),嵌入主包 analyzers 通道;
4. ✔ 测试:ConvertTest + Span 全套 + 新语义/评估回归 + TDD 缺陷回归,**258/258 全绿**;生成器单元测试 7/7 全绿;
5. ✔ 基准复跑(`C:\temp\SafeConvertPerf`):零抛错 **45/45**(含此前崩溃的 `To<ConsoleColor>`,现直接解析成功)、0 分配全路径、失败路径 32.7ns/0B vs 1612ns/624B(**49 倍**)、enum→int 12.4ns/0B,与 Util 基线数字对齐;
6. ⬜ NuGet 占位包推送锁 ID(TypeMetadata、SafeConverter)、中英双语 XML 注释;✔ CI 已加入 build/test/pack 与时区复跑。

### 5.6 后续:Util 重构时接入(不在本次范围)

- Util.Core 引用 `TypeMetadata` 与 `SafeConverter` 两个包;
- 删除自有 `Reflections/TypeMeta.cs`、`Enums/*` 体系与转换簇文件,`ReflectionPropertyFactory` 等留在原地;
- 51 个调用点 `Convert` → `SafeConvert` 机械改名,顺带消除 `BufferConvert.cs:980` 的 `System.Convert.` 全限定;
- 元数据归一:`Util.Reflections.TypeMeta<T>` 类名不变,切换为底座包实现,71 处 `TypeMeta<` 引用仅改 using。

### 5.7 护栏

- 4590 行测试先行迁移,新包测试全绿才算第一步完成;
- 基准复跑对齐:零抛错 45/45、失败路径 52x、0 分配全路径,任何指标回退即停;
- 第一步不做任何语义变更(枚举反射回退除外,它修复的是缺陷);
- 第二步开始前,第一步的基准数字先固化存档,扁平化以后对照。

---

## 附:实测工程

- 基准与验证套件:`C:\temp\UtilConvertPerf\`(console,net10.0,引用 Util.Core + EnumMetaGenerator Analyzer),`dotnet run -c Release` 复现;
- 仓库内基准工程:`benchmarks/SafeConverter.Benchmarks`(BenchmarkDotNet,`dotnet run -c Release --project benchmarks/SafeConverter.Benchmarks`),作为后续优化与回归对照入口;
- 数据来源:2026-11-12,.NET Runtime 10.0.15,Windows 10.0.26300。
