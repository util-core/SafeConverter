# SafeConverter

零抛错、低分配的基元类型安全转换库。枚举元数据源生成器随 NuGet 包自动嵌入，安装即用。

Zero-throw, low-allocation primitive type conversion for .NET. The enum metadata source generator ships inside the NuGet package.

> 当前版本：`0.2.0-beta.1`（beta 版）  
> 目标框架：`net8.0` / `net10.0`  
> 依赖：`TypeMetadata`

## 特点

- **零抛错**：`SafeConvert` 全部入口以默认值、`null` 或 `false` 报告失败，不抛异常。
- **低分配**：常规长度的文本、span、装箱数值与枚举解析路径不产生堆分配；装箱枚举数值路径已改为直接拆箱（0 B/call）。超过 256 字节的 UTF-8 文本解析使用 `ArrayPool`，返回数组、集合、Base64 的 API 除外。
- **文化无关**：全程使用 `InvariantCulture`，不受服务器区域设置影响。
- **容错解析**：自动清洗首尾空格、BOM 与成对引号；支持 `0x` 十六进制、小数截断、Unix 时间戳、紧凑日期、宽松布尔等格式。
- **二进制友好**：`BufferConvert` 提供 `Read*` / `TryWrite*` / `ToBytes`，带字节序与长度校验。
- **编译期枚举元数据**：源生成器收集程序集枚举与 `[EnumParse]` 调用点上的外部枚举，生成 `IEnumMeta<T>` 并在模块初始化时注册；运行期不做反射回退。
- **无运行时反射**：适合对启动性能和裁剪敏感的场景。

## 目录

- [安装](#安装)
- [环境要求](#环境要求)
- [快速开始](#快速开始)
- [核心语义](#核心语义)
- [API 总览](#api-总览)
- [类型支持矩阵](#类型支持矩阵)
- [类型说明](#类型说明)
  - [bool](#bool)
  - [byte](#byte)
  - [sbyte](#sbyte)
  - [short](#short)
  - [ushort](#ushort)
  - [int](#int)
  - [uint](#uint)
  - [long](#long)
  - [ulong](#ulong)
  - [float](#float)
  - [double](#double)
  - [decimal](#decimal)
  - [char](#char)
  - [DateTime](#datetime)
  - [DateTimeOffset](#datetimeoffset)
  - [DateOnly](#dateonly)
  - [TimeOnly](#timeonly)
  - [TimeSpan](#timespan)
  - [Guid](#guid)
  - [string](#string)
  - [enum](#enum)
  - [byte[]](#byte-1)
  - [object 与通用泛型](#object-与通用泛型)
- [字节流 BufferConvert](#字节流-bufferconvert)
- [枚举元数据生成器](#枚举元数据生成器)
- [SpanCleaner](#spancleaner)
- [时间工具](#时间工具)
- [低层解析器](#低层解析器)
- [性能测试报告](#性能测试报告)
- [构建与测试](#构建与测试)
- [已知限制](#已知限制)
- [作者](#作者)
- [许可](#许可)

## 安装

```bash
dotnet add package SafeConverter --version 0.2.0-beta.1
```

包内已包含源生成器（`analyzers/dotnet/cs/SafeConverter.Generators.dll`），不需要额外安装分析器包。

NuGet 依赖：

| 包 | 用途 |
|---|---|
| `TypeMetadata` | 泛型类型元数据缓存，提供 `Nullable`、枚举、整数类型判断 |

## 环境要求

- .NET 8.0 或 .NET 10.0 运行时 / SDK（包内提供 `net8.0` 与 `net10.0` 资产）。
- 消费方使用源生成器时无需额外配置；生成器随包引用自动生效。
- C# 12 及以上可直接使用字符串字面量调用 `To<T>("...")`；显式 `string` 重载避免了低语言版本的二义性。

## 快速开始

```csharp
using SafeConverter;

// 失败返回默认值，不抛异常
SafeConvert.ToInt("abc")              // 0
SafeConvert.ToInt(" 42 ")             // 42
SafeConvert.ToInt("0x1F")             // 31
SafeConvert.ToIntOrNull("abc")        // null

// 宽松布尔
SafeConvert.ToBool("yes")             // true
SafeConvert.ToBool("0")               // false

// 数值窄化：越界返回默认值
SafeConvert.ToByte("300")             // 0
SafeConvert.ToByteOrNull("300")       // null

// 小数位四舍五入
SafeConvert.ToDecimal("12.345", 2)    // 12.35

// 日期：Unix 时间戳、紧凑日期、常规格式
SafeConvert.ToDateTime("1672599845")          // 2023-01-02 03:04:05（本地时区）
SafeConvert.ToDateTime("20231231")            // 2023-12-31
SafeConvert.ToDateTime("2023-12-31 23:59:59") // 常规格式

// Guid：标准格式与 0x 前缀十六进制
SafeConvert.ToGuid("0x12345678123412341234123456789abc")

// 二进制
byte[] buffer = SafeConvert.ToBytes( 123 );   // 4 字节小端
int value = SafeConvert.ToInt( buffer.AsSpan() ); // 123（按二进制读取）

// 文本 ↔ 字节：ToBytes 始终按 UTF-8 文本；十六进制用显式 API
byte[] textBytes = SafeConvert.To<byte[]>( "hello" );       // UTF-8 文本
byte[] hexBytes = BufferConvert.ToBytesFromHex( "DE-AD" );  // 显式十六进制
byte[] autoBytes = BufferConvert.ToBytesAuto( "DEADBEEF" ); // 旧版嗅探兼容

// 可判失败：TryTo 返回 bool，ToOrNull 失败返回 null/default
bool parsedOk = SafeConvert.TryTo( "123", out int number ); // true, 123
int? nullable = SafeConvert.ToOrNull<int?>( "abc" );        // null

// 枚举：需要元数据（生成器自动生成或手动注册）
MyEnum e = SafeConvert.To<MyEnum>( "MemberName" );
bool ok = EnumParser.TryParse<MyEnum>( "MemberName", out var parsed );
```

## 核心语义

### 失败返回值

| API 形态 | 失败返回 |
|---|---|
| `ToX(...)` | 目标类型的 `default`（`0`、`false`、`'\0'`、`Guid.Empty`、`default(DateTime)`、`null`） |
| `ToXOrNull(...)` | `null` |
| `TryParse(...)` / `TryTo(...)` | `false`，`out` 参数为 `default` |
| `ToOrNull<T>(...)` | 值类型为 `default`，引用类型为 `null` |
| `To<T>(...)` 目标类型不支持 | `default` |
| `ToBytes<T>(...)` 输入类型不支持 | `null` |
| `ToList<T>(...)` | 跳过空段与解析失败的段，返回已解析元素 |
| `BufferConvert.Read*` | 长度不足返回默认值 |
| `BufferConvert.Read*OrNull` | 长度不足返回 `null` |

### 文本清洗

多数文本入口（数值、布尔、`Guid`、`decimal` 等）在解析前执行 `SpanCleaner.Clean`：

- 去除首尾全部空格与 BOM；
- 去除首尾成对的单引号、双引号、反引号；
- 制表符、换行、回车与 BOM 同样会被去除（`TrimAll` 行为）；整数等允许空白的解析样式仍可处理。

`DateTime` 的 `string` 与 `ReadOnlySpan<char>` 重载走同一解析实现：都会执行 `SpanCleaner.Clean`，支持引号包裹、首尾空白，以及 10~13 位 Unix 秒/毫秒时间戳。

```csharp
SafeConvert.ToInt( "  \"42\"  " )  // 42
SafeConvert.ToInt( " 0x1F " )      // 31
```

### 文本解析规则

| 类别 | 规则 |
|---|---|
| 整数 | `NumberStyles.Integer \| AllowThousands`；全部整数类型支持 `0x` / `0X` 十六进制前缀；带小数点的输入截断小数部分（`"12.9"` → `12`），小数部分必须全部为数字（`"12.abc"`、`"12.-3"` 判定失败），包含多个小数点的输入判定失败 |
| 浮点 | `NumberStyles.Float \| AllowThousands`，支持指数与千分位 |
| `decimal` | `AllowDecimalPoint \| AllowLeadingSign \| AllowThousands` |
| `bool` | `true` / `false` / `yes` / `no` / `1` / `0`，忽略大小写 |
| 数值输入转 `bool` | 非零为 `true`，零为 `false` |
| `char` | 清洗后必须恰好一个字符 |
| 日期 | Unix 秒/毫秒（10~13 位数字，按数值区间识别；整数输入支持 `int`/`uint`/`long`/`ulong`）、`yyyyMMdd`、`yyyyMMddHHmmss`、InvariantCulture 常规格式 |
| `Guid` | 标准 D/N/B/P/X 格式，以及 `0x` + 32 位十六进制 |

### 二进制输入

`ReadOnlySpan<byte>` 入口是**二进制读取**，不是 UTF-8 文本：

- 数值按固定字节数读取，默认小端序，可用 `isLittleEndian` 切换；通用入口 `To<T>(byte[])` / `To<T>(ReadOnlySpan<byte>)` 也提供该参数；
- `bool` 读 1 字节（非 0 为 `true`）；
- `char` 读 2 字节，`TimeSpan` 读 8 字节 `Ticks`；
- `DateTime` 读 8 字节 `Ticks`，**保持原始 Ticks，不应用 `TimeConvert.Normalize`**；
- `Guid` 读 16 字节；
- `string` 通过 `BufferConvert.ReadString` 按指定编码解码，默认 UTF-8。

> `To<T>(byte[])` 的 `byte[]`/`object` 目标保留对象路径语义；其余目标（含 `string`）委托给 `To<T>(ReadOnlySpan<byte>)`，`string` 按 UTF-8 解码，与 span 入口一致。

如需解析 UTF-8 **文本**字节，请使用 `ByteSpanParser.Parse<T>` / `TryParse<T>`。

### 窄化与小数

- 宽类型转窄类型先做范围检查，越界返回默认值或 `null`；
- 浮点、`decimal` 转整数向零截断（`12.9` → `12`）；
- `float` / `double` / `decimal` 的 `digits` 参数表示保留小数位数，使用 `MidpointRounding.AwayFromZero` 四舍五入，`null` 表示保持原值。

### 日期标准化

`DateTime` / `DateTimeOffset` 解析结果统一经过 `TimeConvert.Normalize`：

| 设置 | 默认值 | 行为 |
|---|---|---|
| `TimeConvert.IsUseUtc` | `false` | `false` 转为本地时间；`true` 转为 UTC |
| `TimeConvert.UnspecifiedIsUtc` | `false` | `Kind == Unspecified` 且该值为 `true` 时按 UTC 处理，否则按本地时间处理 |

这两个设置是进程级全局开关，应在启动阶段设置。多租户/并行场景可使用局部选项，避免全局状态相互影响：

```csharp
var options = new TimeConvertOptions { IsUseUtc = true, UnspecifiedIsUtc = true };
DateTime normalized = TimeConvert.Normalize( date, options );
```

## API 总览

| 类 | 职责 |
|---|---|
| `SafeConvert` | 主门面：类型化 `ToX` / `ToXOrNull`、`To<T>`、`TryTo<T>`、`ToOrNull<T>`、`ToList`、`ToGuidList`、`ToBytes`、`ToBase64`、日期/时间/字符专用入口 |
| `BufferConvert` | 二进制读写：`Read*` / `Read*OrNull` / `ToBytes` / `ToBytesFromHex` / `ToBytesAuto` / `TryWrite*` |
| `CharSpanParser` | UTF-16 文本 → 类型 |
| `ByteSpanParser` | UTF-8 文本字节 → 类型 |
| `TimeSpanParser` | 时长文本解析 |
| `SpanCleaner` | 文本清洗与引号去除 |
| `EnumParser` | 元数据驱动的枚举解析 |
| `EnumHelper` | 枚举定义判断、取值、解析 |
| `EnumMeta<T>` | 每枚举类型一份元数据缓存 |
| `EnumMetaCatalog` | 枚举元数据注册表 |
| `TimeConvert` / `TimestampHelper` | 日期标准化与 Unix 时间戳 |
| `GenericTypeConverter` | 低层泛型转换（`Unsafe.As` 同布局转换） |

## 类型支持矩阵

| 类型 | `SafeConvert.ToX` | `SafeConvert.To<T>` | 文本解析 | 二进制读取 |
|---|---|---|---|---|
| `bool` | `ToBool` / `ToBoolOrNull` | ✔ | ✔ | 1 字节 |
| `byte` | `ToByte` / `ToByteOrNull` | ✔ | ✔ | 1 字节 |
| `sbyte` | `ToSByte` / `ToSByteOrNull` | ✔ | ✔ | 1 字节 |
| `short` | `ToShort` / `ToInt16` | ✔ | ✔ | 2 字节 |
| `ushort` | `ToUShort` / `ToUInt16` | ✔ | ✔ | 2 字节 |
| `int` | `ToInt` / `ToInt32` | ✔ | ✔ | 4 字节 |
| `uint` | `ToUInt` / `ToUInt32` | ✔ | ✔ | 4 字节 |
| `long` | `ToLong` / `ToInt64` | ✔ | ✔ | 8 字节 |
| `ulong` | `ToULong` / `ToUInt64` | ✔ | ✔ | 8 字节 |
| `float` | `ToFloat` / `ToSingle` | ✔ | ✔ | 4 字节 |
| `double` | `ToDouble` | ✔ | ✔ | 8 字节 |
| `decimal` | `ToDecimal` | ✔ | ✔ | 16 字节 |
| `char` | `ToChar` / `ToCharOrNull` | ✔（文本 span） | ✔ | 2 字节 |
| `DateTime` | `ToDateTime` | ✔ | ✔ | 8 字节 `Ticks` |
| `DateTimeOffset` | `ToDateTimeOffset` / `ToDateTimeOffsetOrNull` | ✔（文本 span） | ✔ | — |
| `DateOnly` | `ToDateOnly` / `ToDateOnlyOrNull` | ✔（文本 span） | ✔ | — |
| `TimeOnly` | `ToTimeOnly` / `ToTimeOnlyOrNull` | ✔（文本 span） | ✔ | — |
| `TimeSpan` | `ToTimeSpan` / `ToTimeSpanOrNull` | ✔（文本 span） | ✔ | 8 字节 `Ticks` |
| `Guid` | `ToGuid` / `ToGuidOrNull` | ✔ | ✔ | 16 字节 |
| `string` | —（用 `To<string>`） | ✔ | ✔ | `BufferConvert.ReadString` |
| 枚举 | —（用 `To<TEnum>`） | ✔ | ✔ | — |
| `byte[]` | `ToBytes<T>` | ✔（string/span 按 UTF-8 文本） | — | ✔ |

> `SafeConvert.To<T>` 提供显式 `To<T>(string)`、`To<T>(ReadOnlySpan<char>)` 与 `To<T>(object)` 重载；字符串字面量优先绑定 `string` 重载，`To<byte[]>("...")` 与 `To<object>("...")` 的结果不再随语言版本或重载选择变化。

## 类型说明

### bool

| 方法 | 输入 | 失败返回 |
|---|---|---|
| `ToBool<T>(T)` | 布尔、数值、字符串、`byte[]`、可空值 | `false` |
| `ToBool(string)` / `ToBool(ReadOnlySpan<char>)` | 文本 | `false` |
| `ToBool(ReadOnlySpan<byte>)` | 1 字节二进制 | `false` |
| `ToBoolOrNull<T>(T)` / `ToBoolOrNull(ReadOnlySpan<char>)` | 同上 | `null` |
| `ToBoolOrNull(ReadOnlySpan<byte>)` | 1 字节二进制 | `null` |

文本接受 `true` / `false` / `yes` / `no` / `1` / `0`，忽略大小写。数值输入非零为 `true`。

### byte

| 方法 | 输入 | 失败返回 |
|---|---|---|
| `ToByte<T>(T)` | 数值、字符串、布尔、枚举、`byte[]`、`object`、可空值 | `0` |
| `ToByte(ReadOnlySpan<char>)` | 文本 | `0` |
| `ToByte(ReadOnlySpan<byte>)` | 1 字节二进制 | `0` |
| `ToByteOrNull<T>(T)` / `ToByteOrNull(ReadOnlySpan<char>)` | 同上 | `null` |
| `ToByteOrNull(ReadOnlySpan<byte>)` | 1 字节二进制 | `null` |

文本支持符号与 `0x` 十六进制；带小数点时截断小数部分；从宽类型转换时做范围检查。

### sbyte

| 方法 | 输入 | 失败返回 |
|---|---|---|
| `ToSByte<T>(T)` | 数值、字符串、布尔、枚举、`byte[]`、`object`、可空值 | `0` |
| `ToSByte(ReadOnlySpan<char>)` | 文本 | `0` |
| `ToSByte(ReadOnlySpan<byte>)` | 1 字节二进制 | `0` |
| `ToSByteOrNull<T>(T)` / `ToSByteOrNull(ReadOnlySpan<char>)` | 同上 | `null` |
| `ToSByteOrNull(ReadOnlySpan<byte>)` | 1 字节二进制 | `null` |

文本支持符号、`0x` 十六进制与小数截断；越界返回失败值。

### short

| 方法 | 输入 | 失败返回 |
|---|---|---|
| `ToShort<T>(T)` / `ToInt16<T>(T)` | 数值、字符串、布尔、枚举、`byte[]`、`object`、可空值 | `0` |
| `ToShort(ReadOnlySpan<char>)` / `ToInt16(ReadOnlySpan<char>)` | 文本 | `0` |
| `ToShort(ReadOnlySpan<byte>, bool isLittleEndian = true)` / `ToInt16(...)` | 2 字节二进制 | `0` |
| `ToShortOrNull<T>(T)` / `ToInt16OrNull<T>(T)` 及 span 重载 | 同上 | `null` |

文本支持符号、`0x` 十六进制与小数截断；越界返回失败值。

### ushort

| 方法 | 输入 | 失败返回 |
|---|---|---|
| `ToUShort<T>(T)` / `ToUInt16<T>(T)` | 数值、字符串、布尔、枚举、`byte[]`、`object`、可空值 | `0` |
| `ToUShort(ReadOnlySpan<char>)` / `ToUInt16(ReadOnlySpan<char>)` | 文本 | `0` |
| `ToUShort(ReadOnlySpan<byte>, bool isLittleEndian = true)` / `ToUInt16(...)` | 2 字节二进制 | `0` |
| `ToUShortOrNull<T>(T)` / `ToUInt16OrNull<T>(T)` 及 span 重载 | 同上 | `null` |

文本支持 `0x` 十六进制与小数截断。

### int

| 方法 | 输入 | 失败返回 |
|---|---|---|
| `ToInt<T>(T)` / `ToInt32<T>(T)` | 数值、字符串、布尔、枚举、`byte[]`、`object`、可空值 | `0` |
| `ToInt(string)` / `ToInt32(string)` | 文本 | `0` |
| `ToInt(ReadOnlySpan<char>)` / `ToInt32(ReadOnlySpan<char>)` | 文本 | `0` |
| `ToInt(ReadOnlySpan<byte>, bool isLittleEndian = true)` / `ToInt32(...)` | 4 字节二进制 | `0` |
| `ToIntOrNull<T>(T)` / `ToInt32OrNull<T>(T)` 及 string/span 重载 | 同上 | `null` |

文本支持符号、`0x` 十六进制与小数截断；浮点/`decimal` 输入向零截断并做范围检查。

### uint

| 方法 | 输入 | 失败返回 |
|---|---|---|
| `ToUInt<T>(T)` / `ToUInt32<T>(T)` | 数值、字符串、布尔、枚举、`byte[]`、`object`、可空值 | `0` |
| `ToUInt(ReadOnlySpan<char>)` / `ToUInt32(ReadOnlySpan<char>)` | 文本 | `0` |
| `ToUInt(ReadOnlySpan<byte>, bool isLittleEndian = true)` / `ToUInt32(...)` | 4 字节二进制 | `0` |
| `ToUIntOrNull<T>(T)` / `ToUInt32OrNull<T>(T)` 及 span 重载 | 同上 | `null` |

文本支持 `0x` 十六进制与小数截断；负值或越界返回失败值。

### long

| 方法 | 输入 | 失败返回 |
|---|---|---|
| `ToLong<T>(T)` / `ToInt64<T>(T)` | 数值、字符串、布尔、枚举、`byte[]`、`object`、可空值 | `0` |
| `ToLong(ReadOnlySpan<char>)` / `ToInt64(ReadOnlySpan<char>)` | 文本 | `0` |
| `ToLong(ReadOnlySpan<byte>, bool isLittleEndian = true)` / `ToInt64(...)` | 8 字节二进制 | `0` |
| `ToLongOrNull<T>(T)` / `ToInt64OrNull<T>(T)` 及 span 重载 | 同上 | `null` |

文本支持符号、`0x` 十六进制与小数截断。

### ulong

| 方法 | 输入 | 失败返回 |
|---|---|---|
| `ToULong<T>(T)` / `ToUInt64<T>(T)` | 数值、字符串、布尔、枚举、`byte[]`、`object`、可空值 | `0` |
| `ToULong(ReadOnlySpan<char>)` / `ToUInt64(ReadOnlySpan<char>)` | 文本 | `0` |
| `ToULong(ReadOnlySpan<byte>, bool isLittleEndian = true)` / `ToUInt64(...)` | 8 字节二进制 | `0` |
| `ToULongOrNull<T>(T)` / `ToUInt64OrNull<T>(T)` 及 span 重载 | 同上 | `null` |

文本支持 `0x` 十六进制与小数截断；负值返回失败值。

### float

| 方法 | 输入 | 失败返回 |
|---|---|---|
| `ToFloat<T>(T, int? digits = null)` / `ToSingle<T>(...)` | 数值、字符串、布尔、枚举、`byte[]`、`object`、可空值 | `0f` |
| `ToFloat(ReadOnlySpan<char>, int? digits = null)` / `ToSingle(...)` | 文本 | `0f` |
| `ToFloat(ReadOnlySpan<byte>, bool isLittleEndian = true, int? digits = null)` / `ToSingle(...)` | 4 字节二进制 | `0f` |
| `ToFloatOrNull...` / `ToSingleOrNull...` | 同上 | `null` |

`digits` 按 `AwayFromZero` 四舍五入。

### double

| 方法 | 输入 | 失败返回 |
|---|---|---|
| `ToDouble<T>(T, int? digits = null)` | 数值、字符串、布尔、枚举、`byte[]`、`object`、可空值 | `0d` |
| `ToDouble(ReadOnlySpan<char>, int? digits = null)` | 文本 | `0d` |
| `ToDouble(ReadOnlySpan<byte>, bool isLittleEndian = true, int? digits = null)` | 8 字节二进制 | `0d` |
| `ToDoubleOrNull...` | 同上 | `null` |

文本支持指数与千分位；`digits` 按 `AwayFromZero` 四舍五入。

### decimal

| 方法 | 输入 | 失败返回 |
|---|---|---|
| `ToDecimal<T>(T, int? digits = null)` | 数值、字符串、布尔、枚举、`byte[]`、`object`、可空值 | `0m` |
| `ToDecimal(string, int? digits = null)` | 文本 | `0m` |
| `ToDecimal(ReadOnlySpan<char>, int? digits = null)` | 文本 | `0m` |
| `ToDecimal(ReadOnlySpan<byte>, bool isLittleEndian = true, int? digits = null)` | 16 字节二进制 | `0m` |
| `ToDecimalOrNull...` | 同上 | `null` |

文本支持符号、小数点与千分位；`digits` 按 `AwayFromZero` 四舍五入。

### char

| 方法 | 输入 | 失败返回 |
|---|---|---|
| `SafeConvert.ToChar(string)` / `ToChar(ReadOnlySpan<char>)` / `ToCharOrNull...` | 清洗后恰好一个字符 | `'\0'` / `null` |
| `SafeConvert.To<char>(ReadOnlySpan<char>)` / `To<char?>(...)` | 同上 | `'\0'` / `null` |
| `CharSpanParser.Parse<char>(ReadOnlySpan<char>)` | 同上 | `'\0'` |
| `BufferConvert.ReadChar(ReadOnlySpan<byte>, bool isLittleEndian = true)` | 2 字节二进制 | `'\0'` |
| `SafeConvert.ToBytes<char>(char)` / `BufferConvert.ToBytes(char)` | 写出 2 字节 | — |

### DateTime

| 方法 | 输入 | 失败返回 |
|---|---|---|
| `ToDateTime<T>(T)` | `DateTime`、`DateTime?`、`string`、整数时间戳、`byte[]` | `default` |
| `ToDateTime(string)` / `ToDateTime(ReadOnlySpan<char>)` | 文本 | `default` |
| `ToDateTime(ReadOnlySpan<byte>, bool isLittleEndian = true)` | 8 字节 `Ticks` 二进制 | `default` |
| `ToDateTimeOrNull...` | 同上 | `null` |

文本支持：

- 10 位 Unix 秒时间戳（`1672599845`）；
- 11~13 位 Unix 毫秒时间戳（`1672599845678`，按数值区间识别）；
- 紧凑日期 `yyyyMMdd`（`20231231`）；
- 紧凑日期时间 `yyyyMMddHHmmss`（`20231231235959`）；
- InvariantCulture 常规日期格式（`2023-12-31`、`2023/12/31 23:59:59`、ISO 8601 等）。

整数输入先按秒/毫秒量级时间戳识别，不匹配时按 `DateTime.Ticks` 处理。解析结果按 [日期标准化](#日期标准化) 规则转换。

### DateTimeOffset

| 方法 | 输入 | 失败返回 |
|---|---|---|
| `SafeConvert.ToDateTimeOffset` / `ToDateTimeOffsetOrNull` | `string` / `ReadOnlySpan<char>` | `default` / `null` |
| `SafeConvert.To<DateTimeOffset>(ReadOnlySpan<char>)` / `To<DateTimeOffset?>(...)` | 文本 | `default` / `null` |
| `CharSpanParser.Parse<DateTimeOffset>(ReadOnlySpan<char>)` | 文本 | `default` |
| `ByteSpanParser.Parse<DateTimeOffset>(ReadOnlySpan<byte>)` | UTF-8 文本字节 | `default` |
| `GenericTypeConverter.FromDateTimeOffset<T>` / `ToDateTimeOffset<T>` | 具体类型与可空 | 类型不匹配时 `NotSupportedException` |

支持 Unix 时间戳、InvariantCulture 常规格式与紧凑日期格式，结果按 [日期标准化](#日期标准化) 转换。

### DateOnly

| 方法 | 输入 | 失败返回 |
|---|---|---|
| `SafeConvert.ToDateOnly` / `ToDateOnlyOrNull` | `string` / `ReadOnlySpan<char>` | `default` / `null` |
| `SafeConvert.To<DateOnly>(ReadOnlySpan<char>)` / `To<DateOnly?>(...)` | 文本 | `default` / `null` |
| `CharSpanParser.Parse<DateOnly>(ReadOnlySpan<char>)` | 文本 | `default` |
| `ByteSpanParser.Parse<DateOnly>(ReadOnlySpan<byte>)` | UTF-8 文本字节 | `default` |
| `GenericTypeConverter.FromDateOnly<T>` / `ToDateOnly<T>` | 具体类型与可空 | 类型不匹配时 `NotSupportedException` |

支持 InvariantCulture 常规日期格式；紧凑格式由 `DateOnly.TryParseExact` 的日期模式处理。

### TimeOnly

| 方法 | 输入 | 失败返回 |
|---|---|---|
| `SafeConvert.ToTimeOnly` / `ToTimeOnlyOrNull` | `string` / `ReadOnlySpan<char>` | `default` / `null` |
| `SafeConvert.To<TimeOnly>(ReadOnlySpan<char>)` / `To<TimeOnly?>(...)` | 文本 | `default` / `null` |
| `CharSpanParser.Parse<TimeOnly>(ReadOnlySpan<char>)` | 文本 | `default` |
| `ByteSpanParser.Parse<TimeOnly>(ReadOnlySpan<byte>)` | UTF-8 文本字节 | `default` |
| `GenericTypeConverter.FromTimeOnly<T>` / `ToTimeOnly<T>` | 具体类型与可空 | 类型不匹配时 `NotSupportedException` |

### TimeSpan

| 方法 | 输入 | 失败返回 |
|---|---|---|
| `SafeConvert.ToTimeSpan` / `ToTimeSpanOrNull` | `string` / `ReadOnlySpan<char>` / `ReadOnlySpan<byte>` | `default` / `null` |
| `SafeConvert.To<TimeSpan>(ReadOnlySpan<char>)` / `To<TimeSpan?>(...)` | 文本 | `default` / `null` |
| `TimeSpanParser.TryParse(ReadOnlySpan<char>, out TimeSpan)` | 文本 | `false` |
| `TimeSpanParser.TryParse(ReadOnlySpan<byte>, out TimeSpan)` | UTF-8 文本字节 | `false` |
| `GenericTypeConverter.FromTimeSpan<T>` / `ToTimeSpan<T>` | 具体类型与可空 | 类型不匹配时 `NotSupportedException` |

简易时长格式支持 `d` / `h` / `m` / `s` / `ms` 单位，可组合与带符号：

```csharp
TimeSpanParser.TryParse( "1h30m", out var t1 );   // 01:30:00
TimeSpanParser.TryParse( "1.5d", out var t2 );    // 1.12:00:00
TimeSpanParser.TryParse( "-30s", out var t3 );    // -00:00:30
```

无法按简易格式解析时回退到 `TimeSpan.TryParse(InvariantCulture)`。

### Guid

| 方法 | 输入 | 失败返回 |
|---|---|---|
| `ToGuid<T>(T)` | `Guid`、`Guid?`、`string`、`byte[]` | `Guid.Empty` |
| `ToGuid(string)` / `ToGuid(ReadOnlySpan<char>)` | 文本 | `Guid.Empty` |
| `ToGuid(ReadOnlySpan<byte>)` / `ToGuid(ReadOnlySpan<byte>, bool)` | 16 字节二进制 | `Guid.Empty` |
| `ToGuidOrNull...` | 同上 | `null` |
| `ToGuidList(ReadOnlySpan<char>)` | 逗号分隔的 Guid 文本 | 空列表/跳过失败项 |

文本支持标准 `Guid.TryParse` 格式、`0x` + 32 位十六进制，以及首尾成对引号清洗。二进制按 `isLittleEndian` 处理前三段字节序。

### string

| 方法 | 说明 |
|---|---|
| `SafeConvert.To<string>(object)` | `IFormattable` 使用 `InvariantCulture`；`null` → `null` |
| `SafeConvert.To<string>(ReadOnlySpan<char>)` | 返回清洗后的文本 |
| `SafeConvert.ToBase64(string)` | 将 UTF-8 文本编码为 Base64；空/空白返回 `""` |
| `BufferConvert.ReadString(ReadOnlySpan<byte>, Encoding? encoding = null)` | 按编码解码，默认 UTF-8，解码回退异常时返回空字符串 |
| `BufferConvert.ToBytes(string, Encoding? encoding = null)` | **始终按编码转换为文本**，默认 UTF-8；显式传入的编码不会被十六进制嗅探覆盖 |
| `BufferConvert.ToBytesFromHex(string)` / `TryToBytesFromHex(string, out byte[])` | 显式十六进制转换，支持 `0x` 前缀及空格、`-`、`:` 分隔；非法输入返回空数组/`false` |
| `BufferConvert.ToBytesAuto(string, Encoding? encoding = null)` | 旧版兼容入口：命中十六进制格式时按十六进制解码，否则按编码编码 |

> `BufferConvert.ToBytes(string)` 不再嗅探十六进制，`"dead"`、`"cafe"`、`"DEADBEEF"` 均按普通文本编码，`ReadString(ToBytes(text))` 可逆。需要十六进制语义时必须显式调用 `ToBytesFromHex` 或 `ToBytesAuto`。
>
> `TryWriteString` 对空文本写入空缓冲区返回 `true`（写入 0 字节）；文本非空而缓冲区为 0 长度时返回 `false`。
>
> `ToBase64` 只做编码，不做 Base64 解码。

### enum

| 方法 | 说明 |
|---|---|
| `SafeConvert.To<TEnum>(...)` | 文本、数值、装箱枚举 → 枚举；失败返回 `default` |
| `EnumParser.Parse<TEnum>(ReadOnlySpan<char/byte>)` | 元数据驱动解析，失败返回 `default` |
| `EnumParser.TryParse<TEnum>(ReadOnlySpan<char/byte>, out TEnum)` | 元数据驱动解析，失败返回 `false` |
| `EnumHelper.Parse<TEnum>(ReadOnlySpan<char>)` / `Parse<TEnum>(int)` / `Parse<TInput, TEnum>` | 文本/数值/泛型解析，失败返回 `default` |
| `EnumHelper.IsDefined<TEnum>(int/string)` | 是否已定义或为合法 Flags 组合，依赖已注册的元数据 |
| `EnumHelper.GetValue<TEnum>(...)` / `GetValue(Type, object)` | 取 int 值并校验定义；未定义、跨枚举类型、无元数据或超出 int 范围返回 `null` |
| `EnumHelper.GetIntValue<TEnum>(...)` / `GetIntValueFromObject(object)` | 原始数值语义，不校验定义 |
| `EnumHelper.GetDescription<TEnum>(...)` / `ParseDescription<TEnum>(...)` / `TryParseDescription<TEnum>(...)` | 读取/按描述解析 `ValueToDescriptionMap` |
| `EnumMeta<TEnum>.Meta` / `TypedMeta` | 元数据、强类型元数据；目录版本变化时自动刷新，最后注册生效 |
| `EnumMetaCatalog.GetMeta(Type)` / `Add(Type, IEnumMeta)` / `TryAdd(Type, IEnumMeta)` | 查询/手动注册元数据，线程安全；`Add` 校验枚举类型与 `DataType`，非法时抛 `ArgumentException`，`TryAdd` 返回 `false` |

文本解析规则：

- 成员名忽略大小写，首尾空白/BOM/成对引号会被清洗；
- 支持 `Enum.TryParse` 的逗号组合写法；
- 非 `[Flags]` 枚举会校验解析结果的原始值必须已定义，名称组合得到未定义值时解析失败；
- `[Flags]` 枚举额外接受全部已定义位的合法组合（例如 `1 | 2` 接受 `"3"`），数值、装箱、文本三条路径使用同一掩码校验（`To<TEnum>(3)`、`To<TEnum>((object)3)`、`To<TEnum>("3")` 结果一致）；
- 没有元数据时不做反射回退，直接返回失败。

枚举源到其它目标的转换：`ToBool`（非零为 `true`）、`ToByte/SByte/Short/UShort/Int/UInt/Long/ULong`（范围检查）、`ToFloat/ToDouble/ToDecimal`（数值）、`ToDateTime`（按 Ticks/时间戳规则）、`ToGuid`（枚举整数值写入 Guid 首段，其余为零）。

枚举元数据的生成与注册见 [枚举元数据生成器](#枚举元数据生成器)。

### byte[]

| 方法 | 说明 |
|---|---|
| `SafeConvert.ToBytes<T>(T input, bool isLittleEndian = true)` | 支持布尔、字符、全部数值、`DateTime`、`Guid`、`string`；不支持的类型返回 `null` |
| `SafeConvert.To<T>(byte[] input)` | 把二进制按目标类型读取；目标类型受支持矩阵限制 |
| `BufferConvert.ToBytes(...)` | 每个类型一个重载，返回新数组 |
| `BufferConvert.TryWrite<T>(T input, Span<byte> buffer, bool isLittleEndian = true)` | 写入现有缓冲区，成功返回 `true` |
| `BufferConvert.TryWrite<T>(T input, byte[] buffer, int startIndex = 0, bool isLittleEndian = true)` | 写入数组指定位置 |
| `BufferConvert.TryWriteByteArray(byte[] input, Span<byte> buffer)` | 原样复制字节数组 |

目标为数值、布尔、`DateTime`、`Guid` 时，`SafeConvert.To<T>(byte[])` / `To<T>(ReadOnlySpan<byte>)` 按二进制读取；目标为 `string` 时两个入口均按 UTF-8 解码，结果一致。

二进制布局见 [字节流 BufferConvert](#字节流-bufferconvert)。

### object 与通用泛型

| 方法 | 说明 |
|---|---|
| `SafeConvert.To<T>(object input)` | 运行期类型分派；支持布尔、整数、浮点、`decimal`、`DateTime`、`Guid`、`string`、枚举、`byte[]`、`char`、`TimeSpan`、`DateTimeOffset`、`DateOnly`、`TimeOnly` 及对应可空类型 |
| `SafeConvert.To<TInput, TResult>(TInput input)` | 泛型转换；支持上述类型与 `byte[]`，包括 `char`/`TimeSpan`/`DateTimeOffset`/`DateOnly`/`TimeOnly` 文本目标；目标类型不支持时返回 `default` |
| `SafeConvert.To<T>(ReadOnlySpan<char>)` | 文本 → 任意 `CharSpanParser` 支持的类型 |
| `SafeConvert.To<T>(ReadOnlySpan<byte>, bool isLittleEndian = true)` | 二进制 → 目标类型；目标为 `string` 时按 UTF-8 解码 |
| `SafeConvert.To<T>(byte[], bool isLittleEndian = true)` | 二进制 → 目标类型；`string`/`byte[]`/`object` 目标保留对象路径语义，其余委托给 span 入口 |

`To<T>(object)` 与 `To<TInput, TResult>` 不做反射，只按预定义类型链分派；不支持的目标类型返回 `default`。

## 字节流 BufferConvert

### 读取

| 方法族 | 说明 |
|---|---|
| `ReadBool` / `ReadBoolOrNull` | 1 字节，非 0 为 `true` |
| `ReadChar` / `ReadCharOrNull` | 2 字节 |
| `ReadByte` / `ReadSByte` | 1 字节 |
| `ReadInt16` / `ReadUInt16` | 2 字节 |
| `ReadInt32` / `ReadUInt32` | 4 字节 |
| `ReadInt64` / `ReadUInt64` | 8 字节 |
| `ReadSingle` / `ReadDouble` | 4 / 8 字节 IEEE 754 |
| `ReadDecimal` / `ReadDecimalOrNull` | 16 字节（4 个 `int` 位段） |
| `ReadString` | 按编码解码，默认 UTF-8 |
| `ReadDateTime` / `ReadDateTimeOrNull` | 8 字节 `Ticks` |
| `ReadTimeSpan` / `ReadTimeSpanOrNull` | 8 字节 `Ticks` |
| `ReadGuid` / `ReadGuidOrNull` | 16 字节 |

- 每个 `Read*` 都有 `ReadOnlySpan<byte>` 与 `byte[]` 重载；
- 多字节 `byte[]` 重载均支持 `startIndex`，`startIndex < 0` 或长度不足时返回失败值；`ReadString` 以 `index`/`count` 形式提供偏移；
- 非 `OrNull` 版本在长度不足时返回默认值，`OrNull` 版本返回 `null`；
- `ReadGuidOrNull` 接受长度 ≥ 16 的缓冲区，按 `startIndex` 读取前 16 字节；
- 默认小端序，`isLittleEndian: false` 切换为大端。

### 写入与转换

| 方法族 | 说明 |
|---|---|
| `ToBytes(...)` | 分配新数组并写入 |
| `TryWriteBool/Char/Byte/SByte/Int16/UInt16/Int32/UInt32/Int64/UInt64/Single/Double/Decimal/String/DateTime/TimeSpan/Guid` | 写入 `Span<byte>` 或 `byte[]`，成功返回 `true` |
| `TryWriteByteArray` | 复制字节数组 |
| `TryWrite<T>` | 按类型分派到上述方法 |

### 二进制布局

| 类型 | 字节数 | 说明 |
|---|---:|---|
| `bool` | 1 | `0` / `1` |
| `char` | 2 | UTF-16 码元 |
| `byte` / `sbyte` | 1 | 原值 |
| `short` / `ushort` | 2 | 按字节序 |
| `int` / `uint` / `float` | 4 | 按字节序 |
| `long` / `ulong` / `double` | 8 | 按字节序 |
| `decimal` | 16 | 四个 `int` 位段；大端模式为整个 16 字节块反转（与自身读写对称，跨系统互操作需按此约定） |
| `DateTime` | 8 | `Ticks`（原始值，不做时区标准化） |
| `TimeSpan` | 8 | `Ticks` |
| `Guid` | 16 | 前三段按字节序转换 |
| `string` | 可变 | `BufferConvert.ToBytes` 始终按文本编码（默认 UTF-8，可指定编码）；十六进制使用 `ToBytesFromHex` / `ToBytesAuto` |

> `TryWriteString` 在目标缓冲区不足或编码失败时返回 `false` 且不修改缓冲区；成功时只写入实际字节，不清除缓冲区尾部。`TryWriteByteArray` 在输入为 `null`、`startIndex < 0` 或缓冲区不足时返回 `false`。`ToBytes(string, encoding)` 与 `ReadString` 在编码器抛出回退异常时分别返回空数组与空字符串，不向外抛错。

## 枚举元数据生成器

### 收集规则

源生成器在消费方编译期工作：

1. 收集当前程序集声明的全部枚举；
2. 收集当前程序集类型的字段、属性、方法返回值/参数中使用的外部枚举；
3. 收集标记了 `[EnumParse]` 的方法调用点上的枚举类型实参、所在泛型容器类型实参与实参表达式类型；
4. 跳过不可访问（含文件局部类型）、开放泛型容器内、被 `[IgnoreEnumMeta]` 匹配的枚举。

`SafeConvert` 的泛型入口与 `EnumParser` / `EnumHelper` 的泛型入口都带有 `[EnumParse]`，因此常见调用会自动收集枚举，包括 BCL 枚举。

### 忽略

```csharp
[assembly: IgnoreEnumMeta( typeof( MyEnum ) )]
[assembly: IgnoreEnumMeta( "MyCompany.*.InternalEnum" )]
[assembly: IgnoreEnumMeta( AssemblyName = "ThirdParty.*" )]
```

| 属性 | 说明 |
|---|---|
| `EnumType` | 按枚举类型忽略 |
| `FullName` | 按枚举全名忽略，支持 `*` 通配符 |
| `AssemblyName` | 按枚举所属程序集名忽略，支持 `*` 通配符 |

### 生成的元数据

每个枚举生成一个 `internal sealed` 元数据类，实现 `IEnumMeta<T>` 与 `IEnumMeta<T?>`：

| 成员 | 含义 |
|---|---|
| `DataType` | 枚举底层类型 |
| `IsFlags` | 枚举是否标记 `[Flags]` |
| `NameToValueMap` | 名称 → `Int128` 值，忽略大小写 |
| `ValueToNameMap` | `Int128` 值 → 名称；别名值与忽略大小写后同名的成员均取先声明者 |
| `ValueToDescriptionMap` | `Int128` 值 → `[Description]` 文本，缺省用成员名 |
| `DefinedMask` | 全部已定义成员的位掩码，Flags 组合校验 O(1) |
| `TryParse(ReadOnlySpan<char>, out T)` / `out T?` / `out Int128` | 成员名/数值解析 |

三个字典通过 `System.Lazy<T>` 在首次访问时构建，模块初始化只注册轻量元数据对象，降低大量枚举程序集的启动分配。

值映射使用 `Int128`，因此 `long` / `ulong` 底层枚举的全部取值都能无损保存。单个枚举生成失败时报告 `SCGEN001` 警告并跳过该枚举，不会以 `CS8785` 中断编译。

生成文件还包括一个 `[ModuleInitializer]`，启动时调用 `EnumMetaCatalog.Add` 注册全部元数据。

### 手动注册

```csharp
using SafeConverter;

public sealed class MyEnumMeta : IEnumMeta<MyEnum>, IEnumMeta<MyEnum?> {
    public Type DataType => typeof( int );
    public bool IsFlags => false;
    public IReadOnlyDictionary<string, Int128> NameToValueMap { get; } = new Dictionary<string, Int128>( StringComparer.OrdinalIgnoreCase ) { ["A"] = 1 };
    public IReadOnlyDictionary<Int128, string> ValueToNameMap { get; } = new Dictionary<Int128, string> { [1] = "A" };
    public IReadOnlyDictionary<Int128, string> ValueToDescriptionMap { get; } = new Dictionary<Int128, string> { [1] = "A" };
    public bool TryParse( ReadOnlySpan<char> input, out Int128 value ) => Int128.TryParse( input, NumberStyles.Integer, CultureInfo.InvariantCulture, out value ) && ValueToNameMap.ContainsKey( value );
    public bool TryParse( ReadOnlySpan<char> input, out MyEnum value ) { /* ... */ }
    public bool TryParse( ReadOnlySpan<char> input, out MyEnum? value ) { /* ... */ }
}

EnumMetaCatalog.Add( typeof( MyEnum ), new MyEnumMeta() );
```

> `EnumMetaCatalog.Add` 会校验 `enumType` 必须是枚举（可空枚举自动解包）且 `meta.DataType` 必须等于 `Enum.GetUnderlyingType(enumType)`；非法注册抛 `ArgumentException`，需要零抛错时使用 `TryAdd`（返回 `false`）。
>
> `EnumMeta<T>` 的缓存与目录版本绑定：晚注册、重复注册或替换元数据后，下一次访问会自动刷新，以最后一次成功注册为准。全局注册仍建议在启动阶段完成。

## SpanCleaner

| 方法 | 行为 |
|---|---|
| `Trim(ReadOnlySpan<char/byte>, bool trimAll = false)` | 去除首尾空格与 BOM；默认每端最多 2 个，`trimAll` 去除全部 |
| `TrimAll(ReadOnlySpan<char/byte>)` | 去除首尾全部空格、制表符、换行、回车与 BOM |
| `Unquote(ReadOnlySpan<char/byte>)` | 去除首尾成对的单引号、双引号、反引号 |
| `Clean(ReadOnlySpan<char/byte>)` | `TrimAll` + `Unquote` + `TrimAll`，文本入口默认使用；引号内的首尾空白同样会被裁剪 |

## 时间工具

| 方法 | 说明 |
|---|---|
| `TimeConvert.Normalize(DateTime/DateTimeOffset)` | 按 `IsUseUtc` / `UnspecifiedIsUtc` 标准化 |
| `TimeConvert.GetTimeFromUnixTimeSeconds(long)` | Unix 秒 → `DateTime`；越界返回 `default` |
| `TimeConvert.GetTimeFromUnixTimeMilliseconds(long)` | Unix 毫秒 → `DateTime`；越界返回 `default` |
| `TimestampHelper.TryConvert(long, out DateTime)` | 自动识别 10 位秒 / 11~13 位毫秒时间戳 |
| `TimestampHelper.ToDateTimeOrNull(long)` | 时间戳 → 标准化日期，失败返回 `null` |

## 低层解析器

| 类 | 说明 |
|---|---|
| `CharSpanParser.Parse<T>` / `TryParse<T>` | UTF-16 文本解析，支持 `isClean` 开关 |
| `ByteSpanParser.Parse<T>` / `TryParse<T>` | UTF-8 文本字节解析，超过 256 字节时临时分配字符缓冲 |
| `TimeSpanParser.TryParse` | 简易时长与标准 `TimeSpan` 文本 |
| `GenericTypeConverter.FromX<T>` / `ToX<T>` / `ToNullableX<T>` | 同布局泛型转换，类型不匹配时抛 `NotSupportedException` |
| `GenericTypeConverter.To<TSource, TTarget>` | `Unsafe.As` 重解释；校验引用/值类型类别、引用类型可赋值方向、值类型尺寸与是否含引用，不匹配时抛 `NotSupportedException` |

> `GenericTypeConverter` 是低层基础设施，不遵守 `SafeConvert` 的零抛错约定；业务代码优先使用 `SafeConvert`。

## 性能测试报告

### 测试环境与方法

| 项 | 值 |
|---|---|
| 日期 | 2026-11-12 |
| 运行时 | .NET 10.0.15 |
| 系统 | Windows 11 10.0.26300 |
| CPU | Intel Core Ultra 7 270K Plus |
| 工具 | BenchmarkDotNet 0.15.8 ShortRun |
| 输入 | 进程启动时构造的固定值；廉价操作每次轮换 16 个样本 |
| 文化 | 所有 BCL 对照显式使用 `InvariantCulture` |

绝对数字仅用于同机相对比较，不是跨机器基线。完整场景矩阵与复现方式见 [benchmarks/README.md](benchmarks/README.md)。

### 与 BCL 内置方法对照

| 场景 | SafeConverter | BCL 最佳对照 | 比值 |
|---|---:|---:|---:|
| `string→int` | 6.70 ns | `int.Parse` 6.56 ns | 1.02x |
| `span→int` | 6.72 ns | `int.Parse` 6.56 ns | 1.02x |
| `object→int` | 0.51 ns | `Convert.ToInt32(object)` 0.62 ns | **0.82x（更快）** |
| `string→decimal` | 19.61 ns | `decimal.Parse` 21.64 ns | **0.91x（更快）** |
| `string→DateTime` | 71.40 ns | `DateTime.Parse` 69.80 ns | 1.02x |
| 紧凑日期 | 65.34 ns | `DateTime.TryParseExact` 62.47 ns | 1.05x |
| `string→enum` | 9.31 ns | `Enum.Parse` 6.09 ns / `Enum.TryParse(span)` 7.56 ns | 1.53x / 1.23x |
| `string→Guid` | 12.39 ns | `Guid.Parse` 8.08 ns / `Guid.TryParse(span)` 14.75 ns | 1.53x / **0.84x（更快）** |
| `int→int` | 0.203 ns | 直接返回 0.204 ns | 1.00x |
| `long→byte` | 0.235 ns | 手写范围检查 0.204 ns | 1.15x |
| `enum→int` | 0.203 ns | 直接强转 0.203 ns | 1.00x |
| `byte[8]→long` | 0.293 ns | `BinaryPrimitives` 0.275 ns | 1.07x |

说明：

- `string→bool` 的 BCL 基线在固定输入下被 BenchmarkDotNet 完全常量化（0 ns），不可比；SafeConverter 实测 2.29 ns。
- 固定输入下 `Guid.Parse` 可能被提前计算；轮换 16 个 Guid 输入复测时，`Guid.Parse` 为 9.4~11.7 ns，SafeConverter 为 11.3 ns，实际约 1.0~1.2x；`Guid.TryParse(span)` 为 14.0 ns，SafeConverter span 入口更快。
- `long→byte`、`byte[8]→long` 的差距来自越界/长度校验语义，不是分发开销。

### 失败路径

| 场景 | SafeConverter | `System.Convert` + `try/catch` | 收益 |
|---|---:|---:|---:|
| 脏字符串 → `int`（默认值） | 1.74 ns / 0 B | 1254 ns / 480 B | **约 720x** |
| 窄化溢出 → `byte`（默认值） | 2.11 ns / 0 B | 1033 ns / 320 B | **约 490x** |
| 脏字符串 → `int`（`OrNull`） | 4.44 ns / 0 B | — | — |

失败路径不抛异常、不产生异常对象，因此没有异常栈与 GC 成本。

### 热路径优化前后

| 场景 | 优化前 | 优化后 | 变化 |
|---|---:|---:|---:|
| `string→int` | 8.25 ns | 6.70 ns | **-19%** |
| `span→int` | 8.26 ns | 6.72 ns | **-19%** |
| `object→int` | 1.61 ns | 0.51 ns | **-68%** |
| `string→enum` | 24.10 ns | 9.31 ns | **-61%** |
| `string→decimal` | 35.90 ns | 19.61 ns | **-45%** |
| `string→Guid` | 22.88 ns | 12.39 ns | **-46%** |
| `string→bool` | 5.66 ns | 2.29 ns | **-60%** |
| `string→DateTime` | 91.65 ns | 71.40 ns | **-22%** |
| 紧凑日期 | 95.55 ns | 65.34 ns | **-32%** |
| 脏字符串 → `int`（默认值） | 5.63 ns | 1.74 ns | **-69%** |
| `int→int` | 0.202 ns | 0.203 ns | 持平 |
| `long→byte` | 0.240 ns | 0.235 ns | 持平 |
| `enum→int` | 0.204 ns | 0.203 ns | 持平 |
| `byte[8]→long` | 0.293 ns | 0.293 ns | 持平 |

完整记录见 [document/performance-optimization.md](document/performance-optimization.md)。

### 第二轮系统性优化

基准工程新增 76 项,覆盖 UTF-8 文本、泛型入口、日期族类型、文本清洗、枚举变体与分配路径。下表为同次运行内相对 BCL 基线的 `Ratio`(越小越快),两次运行的机器负载不同,故不以跨次绝对纳秒数为准。

| 场景 | 优化前 | 优化后 | 变化 |
|---|---:|---:|---:|
| `string→int` | 4.01 | 0.72 | **-82%** |
| `span→int` | 4.08 | 0.66 | **-84%** |
| UTF-8→int | 4.82 | 0.89 | **-82%** |
| `string→long` | 10.33 | 0.65 | **-94%** |
| 8 位紧凑日期 | 1.68 | 0.11 | **-93%** |
| 14 位紧凑日期 | 2.02 | 0.35 | **-83%** |
| ISO 日期时间 | 1.40 | 0.09 | **-94%** |
| UTF-8 ISO 日期时间 | 1.14 | 0.12 | **-89%** |
| 枚举名称 | 1.09 | 0.57 | **-48%** |

主要改动:纯 ASCII 数字快路径、固定格式日期手写解析(UTF-8 侧同步)、多点校验短路、UTF-8 清洗快路径、文本入口改为非可空解析。优化后 `ToInt("123456789")` 为 4.88 ns(同次 `int.Parse` 6.78 ns),ISO 日期时间为 8.28 ns(同次 `DateTime.Parse` 90.14 ns)。多点脏串失败路径经专项修复后回到 2.43 ns。完整改动与边界见 [performance-optimization.md](document/performance-optimization.md)。

### 分配

基准工程中 SafeConverter 的成功与失败路径 `Allocated` 列均为 `0 B`，包括：

- 文本、`ReadOnlySpan<char>`、装箱数值、枚举解析；
- 脏数据失败路径与窄化溢出路径；
- UTF-8 文本、日期族类型与 `long` 文本入口（第二轮消除可空泛型路径的 32 B 分配）。

例外：返回新数组/集合的 API（`ToBytes`、`ToList`、`ToGuidList`、`ToBase64`）会分配；超过 256 字节的 UTF-8 文本解析使用 `ArrayPool`（池预热后不再分配），超过 64 KB 的 UTF-8 枚举名称输入直接拒绝。

### 复现

```bash
# 全量（约 10~15 分钟）
dotnet run -c Release --project benchmarks/SafeConverter.Benchmarks

# 快速回归
dotnet run -c Release --project benchmarks/SafeConverter.Benchmarks -- --job short

# 只跑失败路径
dotnet run -c Release --project benchmarks/SafeConverter.Benchmarks -- --filter "*FailurePathBenchmarks*"
```

## 构建与测试

```bash
# 构建
dotnet build SafeConverter.slnx -c Release

# 测试
dotnet test test/SafeConverter.Tests/SafeConverter.Tests.csproj -c Release

# 打包（生成器 DLL 会嵌入 analyzers/dotnet/cs）
dotnet pack src/SafeConverter/SafeConverter.csproj -c Release
```

当前测试：315 个运行期用例（`net8.0` 与 `net10.0` 各跑一遍）、12 个生成器单元用例、1 个 C# 12 编译冒烟用例与 AOT 冒烟工程全部通过。覆盖可空枚举、非 int 底层枚举、`[Flags]` 数值/文本/装箱全路径、UTF-8 枚举、手动元数据校验与替换、Guid 全格式、二进制读写与 `startIndex` 偏移、参数边界、数字/日期快速路径的溢出与非法分量、浮点上界、缓冲区索引溢出、文件局部枚举跳过、大小写冲突成员、时间转换局部选项、TryTo/ToOrNull、跨日期类型、TimeSpan Ticks、枚举描述，以及 byte/sbyte 截断、object 枚举大值、char 二进制、通用入口字节序与双泛型目标矩阵等回归场景。

## 已知限制

- 提供 `net8.0` 与 `net10.0` 资产；更早的 TFM 暂不支持。
- 项目有意不使用可空引用类型（NRT），保持 `<Nullable>disable</Nullable>`，公共 API 不提供可空性注解。区分「转换失败」与「真实空值」请使用 `SafeConvert.TryTo<T>`（返回 `bool`）或 `ToOrNull<T>`；其余可空返回值按文档/API 名称判断。此为设计决策，不计划改造。
- 枚举解析依赖生成器或手动注册的元数据；没有元数据时返回失败值，不做反射回退。`EnumHelper.GetValue` 仅在存在元数据时校验定义，BCL 枚举无元数据时保留原始数值语义。
- `TimeConvert.IsUseUtc` / `UnspecifiedIsUtc` 是进程级全局开关，应在启动阶段设置；并行/多租户场景请使用 `TimeConvertOptions` 重载。
- UTC 与本地时区互转接近 `DateTime.MaxValue` / `DateTime.MinValue` 时，.NET 会把结果钳制到可表示范围，极端边界无法同时保持时刻与范围；调用方应避免在边界附近做时区转换。
- `DateTime.MinValue` 不参与时区换算，`TimeConvert.Normalize` 保留其原始 `Kind`。
- `SafeConvert.To<T>(ReadOnlySpan<byte>)` 与 `To<T>(byte[])` 按二进制读取（`string` 目标例外，按 UTF-8 解码），文本语义请使用 `string` / `ReadOnlySpan<char>` 重载。
- `BufferConvert.ToBytes(string)` 始终按文本编码；十六进制必须显式使用 `ToBytesFromHex` 或 `ToBytesAuto`。
- `ToList<T>` 按逗号分隔，跳过空段与解析失败的段。
- `ToBase64` 只做编码，不提供解码。
- `TryWriteString` 在目标缓冲区不足或编码失败时返回 `false`，不写入；成功时只写实际字节，不清除尾部。`TryWriteByteArray` 在输入为 `null` 时返回 `false`。
- `null` 字面量在 `ToX(...)` 的 `string` 与 `ReadOnlySpan<byte>` 重载之间，以及泛型 `To<T>(null)` 的多个可空源重载之间仍存在编译期二义；请显式转换为具体类型（如 `(string)null`、`ReadOnlySpan<byte>.Empty`）。
- `GenericTypeConverter.To<TSource, TTarget>` 会校验引用/值类型类别、引用类型可赋值方向、值类型尺寸与是否含引用；引用类型只允许安全向上转换或运行时类型确实匹配的向下转换，不满足时抛 `NotSupportedException`。
- `To<T>(object)` 与 `To<TInput, TResult>` 不为任意自定义类型做反射转换，未列出的目标类型返回 `default`。
- `InvariantCulture` + `AllowThousands` 会把逗号视为千分位：`"1,5"` 解析为 `15`，不是 `1.5`；需要小数逗号语义时应先按目标文化规范化。
- 自定义 `Encoding` 使用异常回退时，`BufferConvert.ReadString` 返回空字符串、`ToBytes(string, encoding)` 返回空数组、`TryWriteString` 返回 `false`；三者均不抛错，但解码失败与空输入不可区分。
- 二进制 `DateTime` / `TimeSpan` 是原始 Ticks，不应用 `TimeConvert.Normalize`。
- 大端 `decimal` 为整个 16 字节块反转，不是四个 `int` 位段各自大端；跨系统互操作需确认字节序约定。
- `DateTime.TryParse` 的宽松回退会把 `"12:30"`、`"1/1"` 补成当天/当年；需要严格日期时应使用显式格式或 `DateOnly`/`TimeOnly`。

## 说明

- 性能优化过程与逐项改动见 [document/performance-optimization.md](document/performance-optimization.md)。
- 基准场景矩阵与复现命令见 [benchmarks/README.md](benchmarks/README.md)。

## 作者

何镇汐

## 许可

MIT
