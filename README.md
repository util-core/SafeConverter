# SafeConverter

SafeConverter 是一个 .Net 高性能类型转换库。

## 目录

- [背景](#背景)
  - [强制类型转换](#bg-cast)
  - [TryParse](#bg-tryparse)
  - [Convert.ToXXX](#bg-convert)
  - [SafeConverter](#bg-safeconverter)
- [特点](#特点)
  - [泛型入口](#泛型入口)
  - [转换失败不抛异常](#转换失败不抛异常)
  - [高性能](#高性能)
  - [ReadOnlySpan 支持](#readonlyspan-支持)
- [性能测试](#性能测试)
  - [测试环境](#测试环境)
  - [文本类型转换](#文本类型转换)
  - [基础类型转换](#基础类型转换)
  - [枚举](#枚举)
  - [失败路径](#失败路径)
  - [分配](#分配)
- [环境要求](#环境要求)
- [安装与配置](#安装与配置)
  - [安装 NuGet 包](#安装-nuget-包)
    - [NuGet 依赖](#nuget-依赖)
  - [源生成器集成](#源生成器集成)
  - [时间归一化配置( 可选 )](#时间归一化配置-可选-)
  - [枚举解析器配置( 可选 )](#枚举解析器配置-可选-)
- [入门](#入门)
- [最佳实践](#最佳实践)
- [开发指南](#开发指南)
  - [类型转换](#类型转换)
    - [TryTo&lt;T&gt;](#tryto-t)
    - [TryTo&lt;TInput,TResult&gt;](#tryto-tinput-tresult)
    - [TryToXxx](#trytoxxx)
    - [可空目标](#可空目标)
    - [舍入参数](#舍入参数)
    - [TryToBytes](#trytobytes)
    - [TryToList](#trytolist)
    - [支持矩阵](#支持矩阵)
  - [文本解析](#文本解析)
    - [CharSpanParser](#charspanparser)
    - [ByteSpanParser](#bytespanparser)
    - [清洗规则](#清洗规则)
    - [数字文本](#数字文本)
    - [布尔文本](#布尔文本)
    - [日期时间文本](#日期时间文本)
    - [DateOnly 与 TimeOnly](#dateonly-与-timeonly)
    - [TimeSpan 文本](#timespan-文本)
    - [Guid 文本](#guid-文本)
    - [char 文本](#char-文本)
    - [string、byte\[\] 与 object](#stringbyte-与-object)
  - [二进制转换](#二进制转换)
    - [读取](#读取)
    - [OrNull 读取](#ornull-读取)
    - [写入](#写入)
    - [端序与布局](#端序与布局)
    - [十六进制](#十六进制)
  - [枚举解析](#枚举解析)
    - [源生成器](#源生成器)
    - [EnumParser](#enumparser)
    - [描述与元数据](#描述与元数据)
    - [Flags](#flags)
    - [自定义解析器](#自定义解析器)
    - [忽略枚举](#忽略枚举)
  - [时间转换](#时间转换)
    - [归一化](#归一化)
    - [Unix 时间戳](#unix-时间戳)
  - [低级类型桥接](#低级类型桥接)
  - [AOT 与裁剪](#aot-与裁剪)
  - [诊断](#诊断)
- [说明](#说明)
- [作者](#作者)
- [许可](#许可)

## 背景

在 .Net 中有多种类型转换方法,每种方法的性能和健壮性差异很大。

### <a id="bg-cast"></a>强制类型转换

`(T)value` 即强制类型转换。

```csharp
// 转换成功
long id = 42L;
int value = (int)id;          // 42,范围足够
double ratio = 1.9;
int truncated = (int)ratio;   // 1,向零截断
object boxed = 42;
int unboxed = (int)boxed;     // 42,装箱类型恰好是 int
```

```csharp
// 转换失败
object boxedLong = 1L;
int wrongType = (int)boxedLong;       // InvalidCastException
object nullValue = null;
int fromNull = (int)nullValue;        // NullReferenceException
object value = new Order();
User user = (User)value;              // InvalidCastException:Order 不是 User

// int fromText = (int)"42";          // 编译失败:string 不能直接转为 int
```

如果能保证类型转换一定成功,使用强制类型转换可以获得最好的性能.

强制类型转换的兼容能力很差,对于外部传递的参数,采用强制类型转换很容易引发异常.

### <a id="bg-tryparse"></a>TryParse

基础数据类型大多支持 TryParse 方法,当转换失败时,能返回 false .

不过它仅支持文本和span类型参数,如果你接收到的参数不是该类型,需要先转换为文本,这可能导致堆分配.

```csharp
int.TryParse( "42", out int a );      // true, 42
int.TryParse( "abc", out int b );     // false, 0

byte input = 42;
int.TryParse( input.ToString(), out int c );     //堆分配
```

### <a id="bg-convert"></a>Convert.ToXXX

Convert.ToXxx 方法为基础类型提供具有一定容错能力的统一转换入口.

不过转换失败同样会抛出异常.

大多数团队都使用 Convert.ToXxx 进行转换,并使用 try catch 防止抛出异常打断正常业务流程.

```csharp
public static bool TryConvertToInt32( object value, out int result )
{
    try
    {
        result = Convert.ToInt32( value );
        return true;
    }
    catch( Exception )
    {
        result = default;
        return false;
    }
}
```

在高频调用的热路径下,频繁的抛出异常会严重降低性能,且造成不必要的堆分配.

### <a id="bg-safeconverter"></a>SafeConverter

SafeConverter 为常用类型提供泛型转换入口,并在转换失败返回 false 而不会抛异常。

## 特点

### 泛型入口

转换方法接收泛型参数,避免使用 object 类型导致装箱.

### 转换失败不抛异常

转换失败返回 false,不会抛出异常。

### 高性能

通过泛型常量折叠,源生成器编译期解析,类型重解释,专用快路径等手段,从而保证高性能与零堆分配.

### ReadOnlySpan 支持

支持 `ReadOnlySpan<byte>` 与 `ReadOnlySpan<char>` 类型参数.

## 性能测试

### 测试环境
- BenchmarkDotNet 0.15.8。
- Windows 11 (10.0.26300),Intel Core Ultra 7 270K Plus 3.70GHz,.NET 10.0.15 RyuJIT x86‑64‑v3,SDK 11.0.100。

### 文本类型转换

- 文本类型转换使用 BCL `xx.TryParse`、`Convert.ToXXX` 与本库 `ByteSpanParser`、`CharSpanParser` 进行性能比较

| 目标 | 用例 | xx.TryParse | Convert.ToXXX | CharSpanParser | ByteSpanParser |
|---|---|---:|---:|---:|---|
| `int` | `123456789` | 7.45 ns | 7.48 ns | 7.18 ns | 7.63 ns |
| `int` | `-123456789` | 8.35 ns | 7.70 ns | 7.02 ns | 8.14 ns |
| `int` | ` 123456789 ` | 7.93 ns | 7.99 ns | 8.20 ns | 7.87 ns |
| `int` | `2147483648` | 8.13 ns | 1,149.29 ns / 320 B | 7.34 ns | 7.53 ns |
| `int` | `abc` | 3.04 ns | 1,262.63 ns / 480 B | 2.92 ns | 3.11 ns |
| `long` | `1234567890123` | 7.82 ns | 10.43 ns | 7.48 ns | 7.53 ns |
| `long` | `9223372036854775807` | 10.29 ns | 10.36 ns | 10.79 ns | 10.94 ns |
| `long` | `-9223372036854775808` | 10.38 ns | 10.47 ns | 10.81 ns | 11.09 ns |
| `long` | `9223372036854775808` | 10.25 ns | 1,006.83 ns / 320 B | 9.74 ns | 9.86 ns |
| `short` | `1234` | 3.07 ns | 3.21 ns | 3.18 ns | 3.34 ns |
| `ushort` | `1234` | 2.88 ns | 3.04 ns | 3.11 ns | 2.98 ns |
| `uint` | `123456` | 3.02 ns | 3.24 ns | 3.50 ns | 3.56 ns |
| `ulong` | `1234567890` | 5.04 ns | 5.09 ns | 4.80 ns | 5.79 ns |
| `byte` | `123` | 2.70 ns | 2.79 ns | 2.69 ns | 4.77 ns |
| `sbyte` | `123` | 3.15 ns | 3.24 ns | 2.71 ns | 2.96 ns |
| `float` | `123456` | 26.53 ns | 30.88 ns | 9.39 ns | 10.27 ns |
| `float` | `123.456` | 29.48 ns | 20.03 ns | 10.21 ns | 10.36 ns |
| `float` | `1.2345678E+10` | 31.21 ns | 35.13 ns | 41.64 ns | 46.43 ns |
| `double` | `123456789` | 23.91 ns | 30.71 ns | 9.70 ns | 10.50 ns |
| `double` | `12345.678` | 31.51 ns | 33.23 ns | 9.93 ns | 10.66 ns |
| `double` | `1.2345678E+10` | 30.19 ns | 33.75 ns | 37.38 ns | 38.96 ns |
| `decimal` | `12345` | 22.35 ns | 25.36 ns | 9.87 ns | 11.19 ns |
| `decimal` | `79228162514264337593543950335` | 75.23 ns | 85.00 ns | 37.18 ns | 36.30 ns |
| `decimal` | `0.1234567890123456789012345678` | 56.27 ns | 75.95 ns | 33.42 ns | 33.55 ns |
| `bool` | `true` | 0.57 ns | 0.40 ns | 1.64 ns | 1.52 ns |
| `bool` | `false` | 0.74 ns | 0.55 ns | 1.64 ns | 1.68 ns |
| `bool` | `abc` | 1.69 ns | 1,063.84 ns / 480 B | 1.52 ns | 1.30 ns |
| `char` | `A` | 0.52 ns | 0.26 ns | 1.82 ns | 2.11 ns |
| `DateTime` | `2023-01-15 12:34:56` | 71.10 ns | 70.33 ns | 11.54 ns | 11.88 ns |
| `DateTime` | `2023-01-15` | 41.60 ns | 41.05 ns | 11.73 ns | 11.78 ns |
| `DateTime` | `20230115123456` | 20.01 ns | 827.02 ns / 424 B | 11.64 ns | 12.14 ns |
| `DateTime` | `1673757296` | 13.65 ns | 815.79 ns / 408 B | 5.97 ns | 6.41 ns |
| `DateTime` | `2023-99-99` | 36.70 ns | 857.83 ns / 408 B | 9.01 ns | 9.45 ns |
| `DateTimeOffset` | `2023-01-15 12:34:56` | 74.87 ns | — | 9.61 ns | 10.10 ns |
| `DateTimeOffset` | `2023-01-15T12:34:56+08:00` | 70.61 ns | — | 9.26 ns | 9.27 ns |
| `DateTimeOffset` | `2023-01-15T12:34:56Z` | 54.47 ns | — | 8.08 ns | 9.35 ns |
| `DateTimeOffset` | `1673757296` | 14.24 ns | — | 8.90 ns | 8.44 ns |
| `DateTimeOffset` | `2023-99-99` | 37.36 ns | — | 9.48 ns | 9.57 ns |
| `DateOnly` | `2023-01-15` | 55.68 ns | — | 6.46 ns | 7.96 ns |
| `DateOnly` | `20230115` | 17.92 ns | — | 7.55 ns | 8.51 ns |
| `DateOnly` | `2023-99-99` | 47.30 ns | — | 11.43 ns | 11.87 ns |
| `DateOnly` | `Jan 15, 2023` | 96.50 ns | — | 97.95 ns | 110.47 ns |
| `TimeOnly` | `12:34:56` | 55.82 ns | — | 3.04 ns | 4.20 ns |
| `TimeOnly` | `12:34` | 45.77 ns | — | 3.58 ns | 4.80 ns |
| `TimeOnly` | `2023-01-15T12:34:56` | 50.28 ns | — | 6.19 ns | 6.98 ns |
| `TimeOnly` | `12:34:56 PM` | 73.26 ns | — | 81.24 ns | 81.19 ns |
| `TimeSpan` | `1h30m` | 113.69 ns / 424 B | — | 9.72 ns | 9.76 ns |
| `TimeSpan` | `10s` | 133.02 ns / 424 B | — | 8.37 ns | 8.52 ns |
| `TimeSpan` | `01:30:00` | 52.53 ns | — | 14.16 ns | 13.99 ns |
| `TimeSpan` | `not-a-duration` | 16.22 ns | — | 3.87 ns | 3.73 ns |
| `Guid` | `0f8fad5b-d9cb-469f-a165-70867728950e` | 20.66 ns | — | 13.15 ns | 13.82 ns |
| `Guid` | `0f8fad5bd9cb469fa16570867728950e` | 18.85 ns | — | 13.31 ns | 14.12 ns |
| `Guid` | `0x0f8fad5bd9cb469fa16570867728950e` | 1.49 ns | — | 12.99 ns | 14.09 ns |
| `Guid` | `Guid.ToString("X")` | 97.16 ns | — | 103.97 ns | 113.16 ns |

**类型推断**

| 用例 | CharSpanParser | ByteSpanParser | 推断结果 |
|---|---:|---:|---|
| `true` | 4.99 ns | 5.13 ns | `bool` |
| `123456` | 7.01 ns | 7.02 ns | `int` |
| `9223372036854775807` | 18.45 ns | 18.48 ns | `long` |
| `18446744073709551615` | 31.38 ns | 31.71 ns | `ulong` |
| `12345.678` | 32.55 ns | 29.81 ns | `double` |
| Guid D 格式 | 15.41 ns | 16.13 ns | `Guid` |
| `2023-01-15` | 24.70 ns | 25.04 ns | `DateTime` |
| `1h30m` | 24.87 ns | 28.17 ns | `TimeSpan` |
| `hello` | 8.05 ns | 10.26 ns | `string` |
| 64 × `x` | 28.21 ns | 32.18 ns | `string` |
| `123abc` | 203.69 ns | 229.95 ns | `string`(40 B) |

### 基础类型转换

- 基础类型转换使用 BCL 对应转换操作与本库 `SafeConvert` 进行性能比较
- 表头直接标出该列 BCL 基线使用的类与方法;同一列存在多种方法时仅标出类名。有 `Convert.ToXXX` 入口时基线为 `Convert.ToXXX`,无对应入口时使用最接近的 BCL 操作:`TryParse`(时间/Guid)、`BitConverter.GetBytes`/`Encoding.UTF8.GetBytes`/`decimal.GetBits`/`Guid.ToByteArray`(`TryToBytes`)、`Split` + `int.TryParse`(`TryToList`);`object` 行按 BCL 类型分派后进入对应操作,不支持的类型返回 `false`。
- 各方法统一使用相同用例并按 16 路轮换输入(`TryToList` 使用 5 组逗号分隔字符串);抛出异常的用例计入 `try/catch` 开销与分配;比例 = `SafeConvert` / `BCL 基线`,小于 1 表示 `SafeConvert` 更快。

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**TryTo**

| 数据类型 | 用例值 | Convert / Guid / TimeSpan | SafeConvert | 比例 |
|---|---|---:|---:|---:|
| `int` | `123456789`(int) | 0.716 ns | 0.749 ns | 1.05x |
| `int` | `123456789` | 4.34 ns | 5.26 ns | 1.21x |
| `int` | `1.5`(double) | 1.06 ns | 2.08 ns | 1.96x |
| `bool` | `true` | 0.576 ns | 2.68 ns | 4.66x |
| `long` | `123456789` | 4.37 ns | 6.63 ns | 1.52x |
| `double` | `1.5` | 12.26 ns | 5.91 ns | 0.482x |
| `decimal` | `1.5` | 12.41 ns | 8.17 ns | 0.658x |
| `DateTime` | `2020-01-01 00:00:00` | 70.87 ns | 9.08 ns | 0.128x |
| `Guid` | `3F2504E0-4F89-11D3-9A0C-0305E82C3300` | 9.09 ns | 17.70 ns | 1.95x |
| `TimeSpan` | `00:00:01` | 40.53 ns | 10.53 ns | 0.260x |
| `string` | `123456789`(int) | 4.44 ns / 40 B | 12.28 ns / 40 B | 2.77x |
| `string` | `1.5`(double) | 29.26 ns / 32 B | 38.11 ns / 32 B | 1.30x |
| 全部路径 | — | — | 0 B(除 string 结果) | — |

**TryToInt32**

| 数据类型 | 用例值 | Convert.ToInt32 | SafeConvert | 比例 |
|---|---|---:|---:|---:|
| `string` | `123456789` | 4.43 ns | 5.22 ns | 1.18x |
| `string` | `abc` | 1,196.16 ns / 480 B | 1.66 ns | 0.0014x |
| `object` | `123456789`(int) | 0.494 ns | 0.462 ns | 0.934x |
| `object` | `123456789`(long) | 0.760 ns | 0.738 ns | 0.972x |
| `object` | `123456789`(string) | 4.63 ns | 6.24 ns | 1.35x |
| `object` | `123456789.9`(decimal) | 4.76 ns | 4.73 ns | 0.992x |
| `object` | `ProbeColor.Green` | 3.99 ns / 24 B | 6.49 ns | 1.63x |
| `object` | `15 CD 5B 07`(byte[]) | 5,482.96 ns / 960 B | 2.13 ns | 0.00039x |
| `object` | `null` | 0.746 ns | 0.757 ns | 1.01x |
| `object` | `new object()` | 5,512.15 ns / 960 B | 1.71 ns | 0.00031x |
| 全部路径 | — | — | 0 B 分配 | — |

**TryToBytes**

| 数据类型 | 用例值 | BitConverter / Encoding / decimal / Guid | SafeConvert | 比例 |
|---|---|---:|---:|---:|
| `byte[]` | `00 01 02 03` | 1.99 ns | 0.726 ns | 0.364x |
| `int` | `123456789` | 1.97 ns / 32 B | 2.13 ns / 32 B | 1.08x |
| `long` | `123456789` | 1.95 ns / 32 B | 1.96 ns / 32 B | 1.00x |
| `bool` | `false` | 1.96 ns / 32 B | 1.96 ns / 32 B | 0.998x |
| `string` | `sample0` | 5.08 ns / 32 B | 5.99 ns / 32 B | 1.18x |
| `decimal` | `123456789.9` | 2.22 ns / 40 B | 2.84 ns / 40 B | 1.28x |
| `Guid` | `3F2504E0-4F89-11D3-9A0C-0305E82C3300` | 2.09 ns / 40 B | 2.18 ns / 40 B | 1.04x |
| 全部路径 | — | — | 仅结果数组 | — |

**TryToBool**

| 数据类型 | 用例值 | Convert.ToBoolean | SafeConvert | 比例 |
|---|---|---:|---:|---:|
| `string` | `123456789` | 1,079.19 ns / 496 B | 1.29 ns | 0.0012x |
| `string` | `abc` | 1,074.81 ns / 480 B | 1.35 ns | 0.0013x |
| `object` | `123456789`(int) | 0.572 ns | 1.30 ns | 2.27x |
| `object` | `123456789`(long) | 0.570 ns | 1.47 ns | 2.58x |
| `object` | `123456789`(string) | 1,067.80 ns / 496 B | 1.87 ns | 0.0018x |
| `object` | `123456789.9`(decimal) | 2.04 ns | 2.41 ns | 1.18x |
| `object` | `ProbeColor.Green` | 3.96 ns / 24 B | 3.30 ns | 0.833x |
| `object` | `15 CD 5B 07`(byte[]) | 5,534.91 ns / 960 B | 1.29 ns | 0.00023x |
| `object` | `null` | 0.519 ns | 0.748 ns | 1.44x |
| `object` | `new object()` | 5,528.69 ns / 960 B | 3.10 ns | 0.00056x |
| 全部路径 | — | — | 0 B 分配 | — |

**TryToByte**

| 数据类型 | 用例值 | Convert.ToByte | SafeConvert | 比例 |
|---|---|---:|---:|---:|
| `string` | `123456789` | 1,109.69 ns / 320 B | 2.64 ns | 0.0024x |
| `string` | `abc` | 897.32 ns / 376 B | 1.92 ns | 0.0021x |
| `object` | `123456789`(int) | 931.30 ns / 320 B | 1.29 ns | 0.0014x |
| `object` | `123456789`(long) | 945.73 ns / 320 B | 1.48 ns | 0.0016x |
| `object` | `123456789`(string) | 1,011.42 ns / 320 B | 2.84 ns | 0.0028x |
| `object` | `123456789.9`(decimal) | 1,323.66 ns / 488 B | 3.20 ns | 0.0024x |
| `object` | `ProbeColor.Green` | 3.88 ns / 24 B | 7.11 ns | 1.83x |
| `object` | `15 CD 5B 07`(byte[]) | 5,585.39 ns / 960 B | 1.48 ns | 0.00026x |
| `object` | `null` | 0.939 ns | 0.726 ns | 0.773x |
| `object` | `new object()` | 5,521.27 ns / 960 B | 2.85 ns | 0.00052x |
| 全部路径 | — | — | 0 B 分配 | — |

**TryToChar**

| 数据类型 | 用例值 | Convert.ToChar | SafeConvert | 比例 |
|---|---|---:|---:|---:|
| `string` | `123456789` | 684.40 ns / 216 B | 1.19 ns | 0.0017x |
| `string` | `abc` | 681.90 ns / 216 B | 1.20 ns | 0.0018x |
| `object` | `123456789`(int) | 939.23 ns / 320 B | 0.565 ns | 0.00060x |
| `object` | `123456789`(long) | 943.56 ns / 320 B | 0.548 ns | 0.00058x |
| `object` | `123456789`(string) | 686.07 ns / 216 B | 1.49 ns | 0.0022x |
| `object` | `123456789.9`(decimal) | 1,162.28 ns / 424 B | 0.546 ns | 0.00047x |
| `object` | `ProbeColor.Green` | 4.01 ns / 24 B | 0.555 ns | 0.138x |
| `object` | `15 CD 5B 07`(byte[]) | 5,594.61 ns / 960 B | 0.748 ns | 0.00013x |
| `object` | `null` | 0.951 ns | 0.350 ns | 0.368x |
| `object` | `new object()` | 5,551.13 ns / 960 B | 0.550 ns | 0.000099x |
| 全部路径 | — | — | 0 B 分配 | — |

**TryToDateOnly**

| 数据类型 | 用例值 | DateOnly | SafeConvert | 比例 |
|---|---|---:|---:|---:|
| `string` | `123456789` | 13.08 ns | 4.88 ns | 0.373x |
| `string` | `abc` | 31.72 ns | 2.20 ns | 0.069x |
| `object` | `123456789`(int) | 0.739 ns | 1.50 ns | 2.03x |
| `object` | `123456789`(long) | 4.66 ns | 1.49 ns | 0.319x |
| `object` | `123456789`(string) | 13.07 ns | 7.55 ns | 0.578x |
| `object` | `123456789.9`(decimal) | 0.735 ns | 1.47 ns | 2.00x |
| `object` | `ProbeColor.Green` | 0.732 ns | 1.49 ns | 2.04x |
| `object` | `15 CD 5B 07`(byte[]) | 0.746 ns | 1.51 ns | 2.02x |
| `object` | `null` | 0.536 ns | 0.747 ns | 1.39x |
| `object` | `new object()` | 0.735 ns | 1.49 ns | 2.02x |
| 全部路径 | — | — | 0 B 分配 | — |

**TryToDateTime**

| 数据类型 | 用例值 | Convert.ToDateTime | SafeConvert | 比例 |
|---|---|---:|---:|---:|
| `string` | `123456789` | 821.87 ns / 400 B | 3.19 ns | 0.0039x |
| `string` | `abc` | 873.67 ns / 504 B | 2.43 ns | 0.0028x |
| `object` | `123456789`(int) | 1,405.07 ns / 592 B | 2.21 ns | 0.0016x |
| `object` | `123456789`(long) | 1,416.21 ns / 592 B | 2.09 ns | 0.0015x |
| `object` | `123456789`(string) | 1,093.70 ns / 504 B | 4.23 ns | 0.0039x |
| `object` | `123456789.9`(decimal) | 1,427.75 ns / 600 B | 1.65 ns | 0.0012x |
| `object` | `ProbeColor.Green` | 1,398.85 ns / 592 B | 5.13 ns | 0.0037x |
| `object` | `15 CD 5B 07`(byte[]) | 5,723.56 ns / 960 B | 2.02 ns | 0.00035x |
| `object` | `null` | 0.750 ns | 0.543 ns | 0.725x |
| `object` | `new object()` | 5,719.21 ns / 960 B | 1.33 ns | 0.00023x |
| 全部路径 | — | — | 0 B 分配 | — |

**TryToDateTimeOffset**

| 数据类型 | 用例值 | DateTimeOffset | SafeConvert | 比例 |
|---|---|---:|---:|---:|
| `string` | `123456789` | 13.52 ns | 4.12 ns | 0.304x |
| `string` | `abc` | 33.09 ns | 3.02 ns | 0.091x |
| `object` | `123456789`(int) | 0.452 ns | 0.746 ns | 1.65x |
| `object` | `123456789`(long) | 0.643 ns | 0.744 ns | 1.16x |
| `object` | `123456789`(string) | 13.33 ns | 4.26 ns | 0.320x |
| `object` | `123456789.9`(decimal) | 0.673 ns | 0.750 ns | 1.11x |
| `object` | `ProbeColor.Green` | 0.453 ns | 0.735 ns | 1.62x |
| `object` | `15 CD 5B 07`(byte[]) | 0.438 ns | 0.754 ns | 1.72x |
| `object` | `null` | 1.01 ns | 0.345 ns | 0.340x |
| `object` | `new object()` | 0.442 ns | 0.766 ns | 1.73x |
| 全部路径 | — | — | 0 B 分配 | — |

**TryToDecimal**

| 数据类型 | 用例值 | Convert.ToDecimal | SafeConvert | 比例 |
|---|---|---:|---:|---:|
| `string` | `123456789` | 23.14 ns | 8.66 ns | 0.374x |
| `string` | `abc` | 1,275.57 ns / 480 B | 2.74 ns | 0.0021x |
| `object` | `123456789`(int) | 0.819 ns | 1.81 ns | 2.21x |
| `object` | `123456789`(long) | 0.790 ns | 1.82 ns | 2.31x |
| `object` | `123456789`(string) | 22.85 ns | 11.07 ns | 0.484x |
| `object` | `123456789.9`(decimal) | 0.746 ns | 0.929 ns | 1.25x |
| `object` | `ProbeColor.Green` | 2.95 ns / 24 B | 4.17 ns | 1.41x |
| `object` | `15 CD 5B 07`(byte[]) | 5,872.13 ns / 960 B | 3.20 ns | 0.00055x |
| `object` | `null` | 0.775 ns | 0.536 ns | 0.692x |
| `object` | `new object()` | 5,823.05 ns / 960 B | 1.91 ns | 0.00033x |
| 全部路径 | — | — | 0 B 分配 | — |

**TryToDouble**

| 数据类型 | 用例值 | Convert.ToDouble | SafeConvert | 比例 |
|---|---|---:|---:|---:|
| `string` | `123456789` | 30.01 ns | 7.01 ns | 0.234x |
| `string` | `abc` | 1,185.75 ns / 480 B | 2.51 ns | 0.0021x |
| `object` | `123456789`(int) | 0.736 ns | 0.926 ns | 1.26x |
| `object` | `123456789`(long) | 0.729 ns | 1.12 ns | 1.53x |
| `object` | `123456789`(string) | 24.83 ns | 7.70 ns | 0.310x |
| `object` | `123456789.9`(decimal) | 1.01 ns | 1.63 ns | 1.61x |
| `object` | `ProbeColor.Green` | 3.97 ns / 24 B | 4.27 ns | 1.07x |
| `object` | `15 CD 5B 07`(byte[]) | 5,565.01 ns / 960 B | 2.13 ns | 0.00038x |
| `object` | `null` | 0.613 ns | 0.548 ns | 0.894x |
| `object` | `new object()` | 5,544.76 ns / 960 B | 1.89 ns | 0.00034x |
| 全部路径 | — | — | 0 B 分配 | — |

**TryToGuid**

| 数据类型 | 用例值 | Guid | SafeConvert | 比例 |
|---|---|---:|---:|---:|
| `string` | `123456789` | 0.567 ns | 1.45 ns | 2.55x |
| `string` | `abc` | 0.926 ns | 1.47 ns | 1.59x |
| `object` | `123456789`(int) | 0.350 ns | 6.15 ns | 17.6x |
| `object` | `123456789`(long) | 0.754 ns | 6.32 ns | 8.38x |
| `object` | `123456789`(string) | 0.759 ns | 1.51 ns | 1.99x |
| `object` | `123456789.9`(decimal) | 0.344 ns | 6.16 ns | 17.9x |
| `object` | `ProbeColor.Green` | 0.456 ns | 5.14 ns | 11.3x |
| `object` | `15 CD 5B 07`(byte[]) | 1,041.28 ns / 456 B | 5.65 ns | 0.0054x |
| `object` | `null` | 1.11 ns | 0.725 ns | 0.654x |
| `object` | `new object()` | 0.352 ns | 6.16 ns | 17.5x |
| 全部路径 | — | — | 0 B 分配 | — |

**TryToInt16**

| 数据类型 | 用例值 | Convert.ToInt16 | SafeConvert | 比例 |
|---|---|---:|---:|---:|
| `string` | `123456789` | 1,021.38 ns / 320 B | 3.35 ns | 0.0033x |
| `string` | `abc` | 912.14 ns / 376 B | 2.10 ns | 0.0023x |
| `object` | `123456789`(int) | 950.76 ns / 320 B | 0.940 ns | 0.00099x |
| `object` | `123456789`(long) | 950.14 ns / 320 B | 4.14 ns | 0.0044x |
| `object` | `123456789`(string) | 1,014.69 ns / 320 B | 3.87 ns | 0.0038x |
| `object` | `123456789.9`(decimal) | 1,322.58 ns / 488 B | 5.66 ns | 0.0043x |
| `object` | `ProbeColor.Green` | 4.32 ns / 24 B | 13.84 ns | 3.20x |
| `object` | `15 CD 5B 07`(byte[]) | 5,533.77 ns / 960 B | 4.44 ns | 0.00080x |
| `object` | `null` | 0.715 ns | 0.734 ns | 1.03x |
| `object` | `new object()` | 5,539.43 ns / 960 B | 3.82 ns | 0.00069x |
| 全部路径 | — | — | 0 B 分配 | — |

**TryToInt64**

| 数据类型 | 用例值 | Convert.ToInt64 | SafeConvert | 比例 |
|---|---|---:|---:|---:|
| `string` | `123456789` | 5.05 ns | 4.97 ns | 0.984x |
| `string` | `abc` | 1,181.69 ns / 480 B | 2.24 ns | 0.0019x |
| `object` | `123456789`(int) | 0.497 ns | 0.945 ns | 1.90x |
| `object` | `123456789`(long) | 0.757 ns | 0.938 ns | 1.24x |
| `object` | `123456789`(string) | 4.57 ns | 5.30 ns | 1.16x |
| `object` | `123456789.9`(decimal) | 4.20 ns | 6.08 ns | 1.45x |
| `object` | `ProbeColor.Green` | 4.04 ns / 24 B | 4.01 ns | 0.991x |
| `object` | `15 CD 5B 07`(byte[]) | 5,639.78 ns / 960 B | 2.10 ns | 0.00037x |
| `object` | `null` | 0.949 ns | 0.724 ns | 0.763x |
| `object` | `new object()` | 5,566.12 ns / 960 B | 1.93 ns | 0.00035x |
| 全部路径 | — | — | 0 B 分配 | — |

**TryToList**

| 数据类型 | 用例值 | String / Int32 | SafeConvert | 比例 |
|---|---|---:|---:|---:|
| `string` | `123456789` | 29.00 ns / 96 B | 10.04 ns / 64 B | 0.346x |
| `string` | `abc` | 16.07 ns / 96 B | 3.34 ns | 0.208x |
| `string` | `1,2,3` | 51.11 ns / 196 B | 14.85 ns / 72 B | 0.291x |
| `string` | `1, abc, 3` | 49.23 ns / 208 B | 21.03 ns / 72 B | 0.427x |
| `string` | ` 1, 2, 3, 4` | 66.43 ns / 256 B | 25.84 ns / 72 B | 0.389x |
| 全部路径 | — | — | 列表与内部数组 | — |

- `TryToList<T>` 仅接受 `ReadOnlySpan<char>`;BCL 基线为 `string.Split(',')` 后逐项 `int.TryParse` 并写入 `List<int>`。

**TryToSByte**

| 数据类型 | 用例值 | Convert.ToSByte | SafeConvert | 比例 |
|---|---|---:|---:|---:|
| `string` | `123456789` | 1,035.43 ns / 320 B | 2.72 ns | 0.0026x |
| `string` | `abc` | 903.20 ns / 376 B | 2.16 ns | 0.0024x |
| `object` | `123456789`(int) | 947.13 ns / 320 B | 0.942 ns | 0.00099x |
| `object` | `123456789`(long) | 954.15 ns / 320 B | 4.03 ns | 0.0042x |
| `object` | `123456789`(string) | 1,020.99 ns / 320 B | 3.42 ns | 0.0033x |
| `object` | `123456789.9`(decimal) | 1,324.12 ns / 488 B | 5.77 ns | 0.0044x |
| `object` | `ProbeColor.Green` | 4.41 ns / 24 B | 11.12 ns | 2.52x |
| `object` | `15 CD 5B 07`(byte[]) | 5,545.54 ns / 960 B | 4.32 ns | 0.00078x |
| `object` | `null` | 0.194 ns | 0.734 ns | 3.79x |
| `object` | `new object()` | 5,534.07 ns / 960 B | 3.71 ns | 0.00067x |
| 全部路径 | — | — | 0 B 分配 | — |

**TryToSingle**

| 数据类型 | 用例值 | Convert.ToSingle | SafeConvert | 比例 |
|---|---|---:|---:|---:|
| `string` | `123456789` | 24.50 ns | 11.79 ns | 0.481x |
| `string` | `abc` | 915.66 ns / 376 B | 2.77 ns | 0.0030x |
| `object` | `123456789`(int) | 0.724 ns | 0.974 ns | 1.35x |
| `object` | `123456789`(long) | 0.723 ns | 1.11 ns | 1.53x |
| `object` | `123456789`(string) | 31.02 ns | 11.63 ns | 0.375x |
| `object` | `123456789.9`(decimal) | 1.14 ns | 1.74 ns | 1.52x |
| `object` | `ProbeColor.Green` | 4.20 ns / 24 B | 3.70 ns | 0.881x |
| `object` | `15 CD 5B 07`(byte[]) | 5,536.83 ns / 960 B | 2.35 ns | 0.00043x |
| `object` | `null` | 0.627 ns | 0.718 ns | 1.14x |
| `object` | `new object()` | 5,487.72 ns / 960 B | 1.97 ns | 0.00036x |
| 全部路径 | — | — | 0 B 分配 | — |

**TryToTimeOnly**

| 数据类型 | 用例值 | TimeOnly | SafeConvert | 比例 |
|---|---|---:|---:|---:|
| `string` | `123456789` | 12.86 ns | 3.81 ns | 0.296x |
| `string` | `abc` | 31.86 ns | 2.49 ns | 0.078x |
| `object` | `123456789`(int) | 0.936 ns | 5.07 ns | 5.41x |
| `object` | `123456789`(long) | 0.932 ns | 1.69 ns | 1.81x |
| `object` | `123456789`(string) | 12.78 ns | 5.04 ns | 0.394x |
| `object` | `123456789.9`(decimal) | 0.946 ns | 1.69 ns | 1.78x |
| `object` | `ProbeColor.Green` | 0.943 ns | 1.68 ns | 1.79x |
| `object` | `15 CD 5B 07`(byte[]) | 0.940 ns | 1.60 ns | 1.70x |
| `object` | `null` | 0.548 ns | 0.730 ns | 1.33x |
| `object` | `new object()` | 0.940 ns | 1.67 ns | 1.77x |
| 全部路径 | — | — | 0 B 分配 | — |

**TryToTimeSpan**

| 数据类型 | 用例值 | TimeSpan / BitConverter | SafeConvert | 比例 |
|---|---|---:|---:|---:|
| `string` | `123456789` | 22.26 ns | 38.63 ns | 1.74x |
| `string` | `abc` | 11.79 ns | 2.98 ns | 0.253x |
| `object` | `123456789`(int) | 0.544 ns | 2.31 ns | 4.25x |
| `object` | `123456789`(long) | 0.684 ns | 2.42 ns | 3.54x |
| `object` | `123456789`(string) | 22.47 ns | 33.75 ns | 1.50x |
| `object` | `123456789.9`(decimal) | 1.35 ns | 1.68 ns | 1.24x |
| `object` | `ProbeColor.Green` | 4.82 ns / 24 B | 1.69 ns | 0.351x |
| `object` | `15 CD 5B 07`(byte[]) | 959.11 ns / 328 B | 1.99 ns | 0.0021x |
| `object` | `null` | 1.86 ns | 1.47 ns | 0.791x |
| `object` | `new object()` | 1.35 ns | 1.69 ns | 1.26x |
| 全部路径 | — | — | 0 B 分配 | — |

**TryToUInt16**

| 数据类型 | 用例值 | Convert.ToUInt16 | SafeConvert | 比例 |
|---|---|---:|---:|---:|
| `string` | `123456789` | 1,041.54 ns / 320 B | 3.06 ns | 0.0029x |
| `string` | `abc` | 937.93 ns / 376 B | 1.89 ns | 0.0020x |
| `object` | `123456789`(int) | 953.38 ns / 320 B | 0.927 ns | 0.00097x |
| `object` | `123456789`(long) | 948.48 ns / 320 B | 3.58 ns | 0.0038x |
| `object` | `123456789`(string) | 1,045.20 ns / 320 B | 3.66 ns | 0.0035x |
| `object` | `123456789.9`(decimal) | 1,418.51 ns / 488 B | 6.23 ns | 0.0044x |
| `object` | `ProbeColor.Green` | 4.06 ns / 24 B | 10.81 ns | 2.66x |
| `object` | `15 CD 5B 07`(byte[]) | 5,545.23 ns / 960 B | 5.13 ns | 0.00093x |
| `object` | `null` | 0.951 ns | 0.734 ns | 0.772x |
| `object` | `new object()` | 5,501.59 ns / 960 B | 3.56 ns | 0.00065x |
| 全部路径 | — | — | 0 B 分配 | — |

**TryToUInt32**

| 数据类型 | 用例值 | Convert.ToUInt32 | SafeConvert | 比例 |
|---|---|---:|---:|---:|
| `string` | `123456789` | 3.86 ns | 4.36 ns | 1.13x |
| `string` | `abc` | 933.17 ns / 376 B | 2.24 ns | 0.0024x |
| `object` | `123456789`(int) | 0.864 ns | 0.931 ns | 1.08x |
| `object` | `123456789`(long) | 0.465 ns | 1.65 ns | 3.54x |
| `object` | `123456789`(string) | 4.51 ns | 4.49 ns | 0.996x |
| `object` | `123456789.9`(decimal) | 5.05 ns | 5.43 ns | 1.07x |
| `object` | `ProbeColor.Green` | 3.95 ns / 24 B | 4.32 ns | 1.09x |
| `object` | `15 CD 5B 07`(byte[]) | 5,570.37 ns / 960 B | 2.18 ns | 0.00039x |
| `object` | `null` | 0.531 ns | 0.360 ns | 0.678x |
| `object` | `new object()` | 5,506.95 ns / 960 B | 1.81 ns | 0.00033x |
| 全部路径 | — | — | 0 B 分配 | — |

**TryToUInt64**

| 数据类型 | 用例值 | Convert.ToUInt64 | SafeConvert | 比例 |
|---|---|---:|---:|---:|
| `string` | `123456789` | 4.86 ns | 3.95 ns | 0.812x |
| `string` | `abc` | 925.37 ns / 376 B | 2.04 ns | 0.0022x |
| `object` | `123456789`(int) | 0.497 ns | 0.914 ns | 1.84x |
| `object` | `123456789`(long) | 0.403 ns | 1.73 ns | 4.29x |
| `object` | `123456789`(string) | 4.55 ns | 4.83 ns | 1.06x |
| `object` | `123456789.9`(decimal) | 4.64 ns | 6.68 ns | 1.44x |
| `object` | `ProbeColor.Green` | 4.37 ns / 24 B | 4.24 ns | 0.971x |
| `object` | `15 CD 5B 07`(byte[]) | 5,588.01 ns / 960 B | 2.19 ns | 0.00039x |
| `object` | `null` | 0.937 ns | 0.354 ns | 0.378x |
| `object` | `new object()` | 5,537.63 ns / 960 B | 1.85 ns | 0.00033x |
| 全部路径 | — | — | 0 B 分配 | — |

### 枚举

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

被测枚举为 20 成员订单状态枚举,全部成员带 `[Description]`;第一列为 3 轮独立运行的逐基准中位数。

| 入口 | 输入 | 位置 | 本库 | BCL 基线 | BCL | 对比 | 分配(本/BCL) |
|---|---|---|---:|---|---:|---|---|
| `TryParse(char span)` | 名称 | 首 | 1.89 ns | `Enum.Parse<T>(span,true)` | 7.46 ns | 快 3.9x | 0 B / 0 B |
| `TryParse(char span)` | 名称 | 末 | 3.13 ns | `Enum.Parse<T>(span,true)` | 34.25 ns | 快 10.9x | 0 B / 0 B |
| `TryParse(char span)` | 数值文本 | 首 | 3.42 ns | `Enum.Parse<T>(span,true)` | 3.87 ns | 快 1.1x | 0 B / 0 B |
| `TryParse(char span)` | 数值文本 | 末 | 3.70 ns | `Enum.Parse<T>(span,true)` | 2.81 ns | 慢 1.3x | 0 B / 0 B |
| `TryParseFromObject` | 装箱名称 | 首 | 2.42 ns | `Enum.Parse(Type,string,true)` | 8.18 ns | 快 3.4x | 0 B / 24 B |
| `TryParseFromObject` | 装箱名称 | 末 | 3.54 ns | `Enum.Parse(Type,string,true)` | 21.24 ns | 快 6.0x | 0 B / 24 B |
| `IsDefined(int)` | 整数值 | 首 | 0.26 ns | `Enum.IsDefined<T>` | 0.93 ns | 快 3.6x | 0 B / 0 B |
| `IsDefined(char span)` | 名称 | 首 | 1.88 ns | `Enum.IsDefined(Type,object)` | 3.17 ns | 快 1.7x | 0 B / 0 B |
| `TryGetValue(string)` | 名称→int | 首 | 2.08 ns | `Enum.TryParse<T>` + cast | 7.57 ns | 快 3.6x | 0 B / 0 B |
| `GetItems<TEnum>()` | — | — | 0.36 ns | `Enum.GetValues<T>` | 9.49 ns | 快 26.4x | 0 B / 104 B |
| `GetItems<TEnum>()` | — | — | 0.36 ns | `Enum.GetNames<T>` | 12.02 ns | 快 33.4x | 0 B / 184 B |

无 BCL 对应入口的参考读数:

| 入口 | 输入 | 首成员 | 末成员 | 分配 |
|---|---|---:|---:|---:|
| `TryParse(byte span)` | 名称 UTF‑8 | 2.41 ns | 4.22 ns | 0 B |
| `TryParse(byte span)` | 数值 UTF‑8 | 2.42 ns | 2.63 ns | 0 B |
| `TryParse(int)` | 整数值 | 0.61 ns | 0.61 ns | 0 B |
| `TryGetNumericValue(instance)` | 枚举实例 | 0.06 ns | 0.07 ns | 0 B |
| `TryGetDescription(instance)` | 枚举实例 | 0.95 ns | 1.11 ns | 0 B |

**结论**

- 名称解析全面领先 BCL,且成员越靠后优势越大:首成员快 3.9x,末成员快 10.9x;BCL 的名称表查找随表位置从 7.46 ns 涨到 34.25 ns,本库仅从 1.89 ns 涨到 3.13 ns。
- 数值文本解析与 BCL 基本持平:首成员 1.1x,末成员慢 1.3x(绝对差约 0.9 ns),这是保留“名称/数值双形态”语义的代价。
- 数值/实例入口进入亚纳秒级:`TryParse(int)` 0.61 ns,`TryGetNumericValue(instance)` 0.06 ns。
- `GetItems` 是最大收益点:比 `Enum.GetValues` 快 26.4x、比 `Enum.GetNames` 快 33.4x,且从每次分配 104/184 B 变为绝对零分配。
- `EnumParser` 全部 51 个自有 API 基准每次调用 `0 B`;每个枚举首次使用有一次性的静态表/字符串初始化分配,预热期吸收。

### 失败路径

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

脏数据是转换库的主要成本来源。下表对照 `Parse` + `try/catch` 的失败路径。

> 本表按类型取各自优化轮次的同轮读数,只作失败路径量级对照,不与上方全量表逐行比较。

| 类型 | 用例 | 本库 | 本库分配 | `Parse` + catch | BCL 分配 |
|---|---|---:|---:|---:|---:|
| `DateTimeOffset` | `2023-99-99` | 9.19 ns | 0 B | 860.82 ns | 408 B |
| `DateOnly` | `2023-99-99` | 7.08 ns | 0 B | 114.57 ns | 512 B |
| `TimeOnly` | `24:00:00` | 2.62 ns | 0 B | 137.85 ns | 496 B |
| `TimeSpan` | `not-a-duration` | 13.46 ns | 0 B | 83.11 ns | 528 B |
| `decimal` | 溢出 | 24.22 ns | 0 B | 1,537.89 ns | 488 B |
| `double` | `abc` | 11.56 ns | 0 B | 1,145.53 ns | 480 B |

- 本库失败路径不构造异常对象,也不进入异常控制流。
- BCL `Parse` + `catch` 的主要成本是异常构造与堆栈捕获,通常为 0.08‑1.5 µs,并分配 400‑1100 B。
- 快路径的失败早退让非法结构、溢出与越界不再执行后续 BCL 尝试链。

### 分配

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

- 标量、时间、Guid、枚举的文本解析、装箱分派与二进制读取均为 `0 B`,成功与失败路径一致。
- `string` 目标只分配结果字符串;`byte[]` 目标只分配结果数组;`List<T>` 目标只分配列表与内部数组。
- `TryWrite<T>` 写入调用方缓冲区为 `0 B`;`ToBytes<T>` 只分配返回数组。
- 枚举解析器在首次使用时初始化静态表与名称字符串,属于一次性分配,不按调用计费。
- `TryTo<T>` 的装箱输入要求调用方已经完成装箱;API 自身不新增装箱。

## 环境要求

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

- 目标框架:`net8.0` 与 `net10.0`;消费项目需面向 .NET 8 及以上。
- 构建 SDK:项目 `global.json` 固定 `10.0.100`,允许向前滚动到更高主版本。
- 源生成器随 NuGet 包分发,位于 `analyzers/dotnet/cs`,无需额外安装或配置。
- 原生 AOT 与裁剪兼容;CI 会发布并运行 AOT 冒烟程序。
- 库自身关闭可空引用类型(NRT),不影响消费项目的 NRT 设置。
- 时间归一化依赖运行环境的 `TimeZoneInfo.Local`;跨时区行为见[时间转换](#时间转换)。

## 安装与配置

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

### 安装 NuGet 包

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

```bash
dotnet add package SafeConverter
```

#### NuGet 依赖

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

- `TypeMetadata` 1.0.3:提供 `TypeMeta<T>` 的类型缓存,供枚举判断与可空解包使用。
- `SafeConverter.Generators` 源生成器编译期内嵌进 `SafeConverter` 包,随包分发,无需单独安装。
- 发布产物包含 README;同时生成 `.snupkg` 符号包。目标框架 `net8.0`、`net10.0` 各一份程序集。

### 源生成器集成

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

安装包后无需任何配置。源生成器会自动:

- 收集当前编译单元内所有可访问的枚举(含嵌套类型中的枚举)。
- 收集当前类型成员使用的外部 public 枚举。
- 收集标记了 `[EnumParse]` 的方法在调用点传入的类型实参中的枚举。
- 调用点扫描只处理带泛型类型实参的调用与名称以 `Try` 开头的调用,其它调用点不触发语义查询,以减少编译期开销; 推断泛型且名称不以 `Try` 开头的自定义入口,请在调用点显式写出类型实参。
- 为每个枚举生成 `IEnumResolver<TEnum>` 实现与模块初始化器,自动注册到 `EnumResolverCatalog`。

生成产物位于 `SafeConverter.Internal.Generated` 命名空间,为 `internal` 类型,不污染消费方的公开 API。

当枚举来自其他程序集且没有出现在当前类型成员中时,在调用点使用泛型实参即可触发收集:

```csharp
// SafeConvert 与 EnumParser 的泛型入口本身标记了 [EnumParse]
SafeConvert.TryTo<ExternalStatus>( "Active", out ExternalStatus status );
```

### 时间归一化配置( 可选 )

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

默认按本地时间归一化。需要统一使用 UTC 时,在启动阶段配置一次:

```csharp
SafeConverter.TimeConvert.IsUseUtc = true;
```

- `IsUseUtc` 是全局静态属性,影响所有日期时间解析与 `TimeConvert.Normalize`。
- 该属性可在任意线程读写,但并发写入的可见性不保证;请在启动阶段设置,不要在热路径反复切换。
- 需要按调用粒度覆盖时,使用 `TimeConvert.Normalize( value, options )` 传入 `TimeConvertOptions`。
- `TimeConvertOptions.UnspecifiedIsUtc` 只影响 `Kind == Unspecified` 的时间,详见[归一化](#归一化)。

### 枚举解析器配置( 可选 )

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**忽略枚举**

不需要生成解析器的枚举,在程序集级声明忽略规则:

```csharp
[assembly: IgnoreEnumResolver( typeof( LegacyStatus ) )]
[assembly: IgnoreEnumResolver( FullName = "ThirdParty.Legacy.*" )]
[assembly: IgnoreEnumResolver( AssemblyName = "ThirdParty.Legacy.*" )]
```

- `FullName` 与 `AssemblyName` 支持 `*` 通配符。
- 忽略只影响当前程序集的生成;引用程序集上的同名特性不生效。
- 被忽略的枚举在解析时返回 `false`。

**自定义解析器**

需要接管某个枚举的解析规则时,实现 `IEnumResolver<TEnum>` 并注册:

```csharp
EnumResolverCatalog.Add( typeof( LegacyStatus ), new LegacyStatusResolver() );
```

注册必须发生在首次解析该枚举之前;`EnumResolvers<T>.Resolver` 会缓存首次解析结果。

**扩展入口收集**

自定义的泛型入口需要收集调用点传入的枚举时,标注 `[EnumParse]`:

```csharp
public static class EnumDefaults {
    [EnumParse]
    public static TEnum DefaultOf<TEnum>() where TEnum : struct, Enum {
        return default;
    }
}

// 调用点传入的外部枚举会进入生成器的收集范围
EnumDefaults.DefaultOf<ExternalStatus>();
```

## 入门

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

三步上手: 安装包 → 选择入口 → 检查返回值。

**字符串转数值与时间**

```csharp
using SafeConverter;

SafeConvert.TryToInt32( "1,234.56", out int count );        // true, 1234
SafeConvert.TryToInt32( "0x10", out int port );             // true, 16
SafeConvert.TryToDecimal( "0.0000", out decimal amount );   // true, 0.0000(保留 4 位 scale)
SafeConvert.TryToTimeSpan( "1h30m", out TimeSpan timeout ); // true, 01:30:00
```

```text
count   = 1234
port    = 16
amount  = 0.0000
timeout = 01:30:00
```

- 整数入口会截断单个小数点后的部分,`1,234.56` 得到 `1234`。
- `0x` 前缀按十六进制解析,只支持无符号前缀形式。
- decimal 保留输入的小数位数,`0.0000` 的 scale 为 4。
- Duration 支持 `d/h/m/s/ms` 组合,`1h30m` 是 90 分钟。

**装箱对象转目标类型**

```csharp
object value = "0x1F";
if( SafeConvert.TryTo<int>( value, out int result ) )
    Console.WriteLine( result ); // 31
```

- `TryTo<int>` 的目标类型已知,内部直接走 `TryToInt32`。
- 输入可以是字符串、装箱数值、枚举、`byte[]` 或目标类型的实例。
- 失败时 `result` 为 `0`,返回 `false`。

**枚举解析**

```csharp
using System.ComponentModel;
using SafeConverter;
using SafeConverter.Enums;

public enum OrderStatus {
    [Description( "新建" )] New = 1,
    [Description( "已关闭" )] Closed = 20
}

EnumParser.TryParse<OrderStatus>( "closed", out OrderStatus status ); // true, Closed
EnumParser.TryGetDescription( status, out string text );               // true, "已关闭"

foreach( EnumItem item in EnumParser.GetItems<OrderStatus>() )
    Console.WriteLine( $"{item.Name}={item.Value}({item.Description})" );
```

```text
New=1(新建)
Closed=20(已关闭)
```

- 名称解析忽略大小写。
- 描述来自 `[Description]`,未声明时回退成员名。
- `GetItems<TEnum>()` 返回生成器共享的静态数组,不分配。

**UTF‑8 与二进制**

```csharp
ReadOnlySpan<byte> utf8 = "1,234"u8;
ByteSpanParser.TryParse<int>( utf8, out int number ); // true, 1234

byte[] buffer = BufferConvert.ToBytes( 123 );          // 7B 00 00 00
int value = BufferConvert.ReadInt32( buffer );         // 123
```

- `ByteSpanParser` 把输入按 UTF‑8 文本解析,不分配字符串。
- `BufferConvert` 按固定二进制布局读写,默认小端序。

## 最佳实践

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

- 已知目标类型时优先使用 `SafeConvert.TryToInt32<T>` / `TryToInt32(string)` 等具体入口,避免 `TryTo<T>` 的额外分派。
- 已知输入是 `object` 时,先判断实际类型再选择入口,比让 API 推断更可控。
- 热路径优先使用 `CharSpanParser` / `ByteSpanParser`,避免 `Substring`、`ToLower`、`Trim` 等中间字符串分配。
- 输入已经是 UTF‑8 字节时使用 `ByteSpanParser`,不要先解码成 `string` 再解析。
- 二进制数据使用 `BufferConvert.ReadXxxOrNull` 判断长度,使用 `TryWrite<T>` 写入调用方缓冲区以避免结果数组。
- 枚举解析使用 `EnumParser`,不要回退 `Enum.Parse`;`GetItems` 返回静态数组,可直接缓存遍历。
- 日期时间在启动阶段确定 `TimeConvert.IsUseUtc`,不要在多线程中反复切换。
- `SafeConvert.TryToDouble("NaN")` 与 `TryToDouble("Infinity")` 返回 `false`;需要保留非有限值语义时直接使用 `CharSpanParser.TryParse<double>`。
- `TryToList<T>` 是宽松的逗号分隔解析,不处理 CSV 引号与转义;需要 CSV 语义时请使用专用库。
- `BufferConvert.ToBytes(string)` 始终按 UTF‑8 文本编码;十六进制文本请显式使用 `ToBytesFromHex` / `TryToBytesFromHex` / `ToBytesAuto`。
- 始终检查 `TryXxx` 返回值,不要依赖 `out` 参数的默认值表达失败。

## 开发指南

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

SafeConverter 的公开 API 分为五组:

- `SafeConvert`:统一类型转换入口,覆盖目标类型已知、输入已装箱与跨类型数值转换。
- `CharSpanParser` / `ByteSpanParser`:文本 Span 解析,目标类型由泛型参数指定。
- `BufferConvert`:二进制缓冲区读写、十六进制转换与泛型写入。
- `EnumParser` / `EnumResolverCatalog`:枚举解析、描述与元数据。
- `TimeConvert`:时间归一化与 Unix 时间戳转换。

下面的示例覆盖常见业务场景: 配置读取、数据导入、枚举映射、二进制协议与时间归一化。

### 类型转换

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

#### <a id="tryto-t"></a>TryTo&lt;T&gt;

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**功能**: 目标类型已知、输入为装箱对象时使用。

**方法签名**

```csharp
public static bool TryTo<T>( object input, out T result )
```

**行为**

- `input == null` 返回 `false`。
- 输入已经是 `T` 时直接返回,不装箱。
- 目标是 `object` 时,返回装箱输入本身(引用类型)或装箱值。
- 目标是 `string` 时,用 `InvariantCulture` 格式化;格式化异常返回空字符串,但方法仍返回 `true`。
- 目标是 `byte[]` 且输入是 `string` 时,按 UTF‑8 文本编码。
- 目标是枚举时,走枚举解析器;未注册解析器返回 `false`。
- 目标是基元类型或其可空类型时,按[支持矩阵](#支持矩阵)选择文本、装箱数值或二进制路径。
- 其余不支持的目标返回 `false`。

**示例**

```csharp
object row = "0x1F";
if( SafeConvert.TryTo<int>( row, out int port ) )
    Console.WriteLine( port ); // 31

object flag = 0;
Console.WriteLine( SafeConvert.TryTo<bool>( flag, out bool enabled ) ); // True
Console.WriteLine( enabled ); // False
```

**说明**

- `TryTo<T>` 不做对象图映射,也不递归转换属性。
- 目标为 `string` 时任何非 `null` 输入都返回 `true`,`ToString` 失败只是得到空字符串;需要判断“是否有意义”时请自行检查结果。
- 目标为 `byte[]` 的 object 重载只接受 `string` 输入;其他源类型请使用 `TryToBytes<T>` 或 `TryTo<TInput,TResult>`。

#### <a id="tryto-tinput-tresult"></a>TryTo&lt;TInput,TResult&gt;

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**功能**: 输入类型与目标类型都已知时使用,避免装箱分派。

**方法签名**

```csharp
public static bool TryTo<TInput, TResult>( TInput input, out TResult result )
```

**行为**

- 两个类型都是引用类型且输入已经是 `TResult` 时,直接返回同一引用。
- `TInput == object` 时转调 `TryTo<TResult>( object )`。
- 目标是 `string` 时按 `InvariantCulture` 格式化;输入是 `null` 引用时返回 `false`。
- 目标是 `object` 时直接装箱/引用转换。
- 目标是 `byte[]` 时转调 `TryToBytes<TInput>`,默认小端序。
- 目标是基元/时间/Guid/枚举时,选择对应 `TryToXxx`。
- 输入是引用类型且目标不是已知类型时,回退到 `TryTo<TResult>( object )`。
- 输入是值类型且目标不支持时返回 `false`。

**示例**

```csharp
SafeConvert.TryTo<long, int>( 42L, out int value );         // true, 42
SafeConvert.TryTo<double, decimal>( 1.25, out decimal d );  // true, 1.25
SafeConvert.TryTo<string, int>( "42", out int number );     // true, 42
```

**说明**

- `TryTo<long,int>` 会做范围检查,溢出返回 `false`,不是截断。
- `TryTo<double,decimal>` 走数值转换,不是位重解释。
- 需要位级重解释时使用[低级类型桥接](#低级类型桥接)中的 `GenericTypeConverter`,但请只在明确知道位布局时使用。

#### TryToXxx

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**功能**: 每个目标类型提供三组重载,分别面向泛型输入、装箱输入与字符串输入。

以 `int` 为例:

```csharp
public static bool TryToInt32<T>( T input, out int result )
public static bool TryToInt32( object input, out int result )
public static bool TryToInt32( string input, out int result )
```

**泛型入口**

- 按 `typeof(T)` 为每个实例化生成独立分支,JIT 可常量折叠。
- 按目标类型提供同类型、对应可空值类型、窄化数值、文本、二进制或枚举路径。
- 输入是引用类型但不在已知列表时,回退到 object 分派。
- 输入是未知值类型时返回 `false`。

**装箱入口**

- 按运行时类型判断;各目标类型的 object 重载按[支持矩阵](#支持矩阵)处理对应输入。
- 数值转换会做范围检查;`float`/`double` 向零截断,`decimal` 先截断再检查范围。
- 装箱枚举需要该枚举已注册解析器。

**字符串入口**

- 直接进入文本解析内核,等价于 `CharSpanParser.TryParse<T>( input, out result )`。
- `null` 或空输入返回 `false`。
- 清洗、快路径与回退规则见[文本解析](#文本解析)。

**示例**

```csharp
SafeConvert.TryToInt32( 1.9, out int truncated );          // true, 1
SafeConvert.TryToInt32( (object)1.9, out int boxed );      // true, 1
SafeConvert.TryToInt32( "-12.9", out int text );           // true, -12
SafeConvert.TryToInt32( "1,234.56", out int grouped );     // true, 1234
SafeConvert.TryToInt32( "0x10", out int hex );             // true, 16
```

```text
truncated = 1
boxed     = 1
text      = -12
grouped   = 1234
hex       = 16
```

**说明**

- 窄化转换溢出返回 `false`,不抛 `OverflowException`。
- `float.NaN`、`float.PositiveInfinity`、`double.NaN` 等非有限值在 `TryToInt32` 中返回 `false`。
- `TryToInt32( char )` 返回字符的 UTF‑16 码点,`'A'` 得到 65。
- `TryToInt32( bool )` 返回 1/0。
- `TryToInt32( byte[] )` 读取 4 字节二进制 Int32,不是文本。

#### 可空目标

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**功能**: 目标类型为 `T?` 时,成功写入值,失败写入 `null`。

```csharp
SafeConvert.TryTo<int?>( "42", out int? number );   // true, 42
SafeConvert.TryTo<int?>( "abc", out int? failed );  // false, null
SafeConvert.TryTo<DateTime?>( "2023-01-15", out DateTime? date ); // true
```

**说明**

- 可空目标在 `TryTo<T>` 中受支持;`TryToXxx<T>` 的泛型输入同样支持对应可空值类型,空值返回 `false` 并写入 `default`。
- 输入为 `null` 时返回 `false`,结果写入 `default`(可空类型即为 `null`)。
- 可空枚举需要枚举解析器已注册。

#### 舍入参数

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**功能**: `float`、`double`、`decimal` 提供带 `digits` 参数的重载,在转换后按指定小数位四舍五入。

```csharp
public static bool TryToDouble<T>( T input, int? digits, out double result )
public static bool TryToDecimal<T>( T input, int? digits, out decimal result )
public static bool TryToSingle<T>( T input, int? digits, out float result )
```

**规则**

- `digits == null` 或 `digits < 0` 时保持原值。
- 舍入模式为 `MidpointRounding.AwayFromZero`。
- 上限:`float` 最多 6 位,`double` 最多 15 位,`decimal` 最多 28 位;超过上限按上限处理。
- `float`/`double` 的 `NaN` 与 `Infinity` 在舍入入口返回 `false`。
- 浮点与 decimal 还提供 `ReadOnlySpan<char>` / `ReadOnlySpan<byte>` 的 `digits` 重载;字节版本按二进制读取后再舍入。

**示例**

```csharp
SafeConvert.TryToDecimal( "1.23456", 2, out decimal money ); // true, 1.23
SafeConvert.TryToDouble( 1.25, 1, out double rounded );      // true, 1.3
```

#### TryToBytes

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**功能**: 把输入按二进制布局写为 `byte[]`。

```csharp
public static bool TryToBytes<T>( T input, out byte[] result )
public static bool TryToBytes<T>( T input, bool isLittleEndian, out byte[] result )
```

**行为**

- 标量、可空标量、`char`、`DateTime`、`TimeSpan`、`Guid`、`decimal` 按二进制写出。
- `string` 按 UTF‑8 文本编码;空串返回 `Array.Empty<byte>()`。
- `byte[]` 直接返回原引用,不复制。
- 多字节类型默认小端序,`isLittleEndian` 控制端序。
- 不支持 `DateTimeOffset`、`DateOnly`、`TimeOnly`、枚举与 `object`。
- 失败时 `result` 保持 `null`。

```csharp
SafeConvert.TryToBytes( 123, out byte[] little );              // 7B 00 00 00
SafeConvert.TryToBytes( 123, false, out byte[] big );          // 00 00 00 7B
SafeConvert.TryToBytes( "abc", out byte[] text );              // 61 62 63
```

**说明**

- 返回数组只分配结果本身,`TryToBytes( byte[] )` 零分配。
- 需要写入调用方缓冲区时使用 `BufferConvert.TryWrite<T>`,见[写入](#写入)。

#### TryToList

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**功能**: 把逗号分隔的文本解析为列表。

```csharp
public static bool TryToList<T>( ReadOnlySpan<char> input, out List<T> result )
```

**行为**

- 按逗号分段,每段先清洗再调用 `CharSpanParser.TryParse<T>`。
- 无法解析的段会被跳过,只要有一个分段解析成功就返回 `true`。
- 非空输入没有任何分段解析成功时返回 `false`,`result` 为 `null`。
- 空输入返回空列表并返回 `true`。
- 不做 CSV 引号、转义与嵌套逗号处理。

```csharp
SafeConvert.TryToList<int>( "1,2,abc,3", out List<int> values ); // true, [1, 2, 3]
SafeConvert.TryToList<int>( "a,b,c", out List<int> failed );     // false, null
SafeConvert.TryToList<int>( "", out List<int> empty );           // true, []
```

**说明**

- 需要严格校验每一段时,请自行拆分并检查 `TryParse` 结果。
- 需要 CSV 语义时请使用专用库。

#### 支持矩阵

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**输入形态支持**

| 目标类型 | 文本入口 | 装箱对象 | 二进制 `byte[]` | 可空目标 |
|---|:---:|:---:|:---:|:---:|
| `bool` | ✓ | ✓ | ✓ | ✓ |
| `byte` / `sbyte` | ✓ | ✓ | ✓ | ✓ |
| `short` / `ushort` | ✓ | ✓ | ✓ | ✓ |
| `int` / `uint` | ✓ | ✓ | ✓ | ✓ |
| `long` / `ulong` | ✓ | ✓ | ✓ | ✓ |
| `float` / `double` / `decimal` | ✓ | ✓ | ✓ | ✓ |
| `char` | ✓ | ✓ | ✓ | ✓ |
| `DateTime` | ✓ | ✓ | ✓ | ✓ |
| `TimeSpan` | ✓ | ✓ | ✓ | ✓ |
| `Guid` | ✓ | ✓ | ✓ | ✓ |
| `DateTimeOffset` | ✓ | ✓ | ✗ | ✓ |
| `DateOnly` | ✓ | ✓ | ✗ | ✓ |
| `TimeOnly` | ✓ | ✓ | ✗ | ✓ |
| `string` | ✓ | 格式化 | ✗ | — |
| `byte[]` | UTF‑8 编码 | 部分 | 原样 | — |
| 枚举 | ✓ | ✓ | ✗ | ✓ |

- “文本入口”包括 `CharSpanParser`、`ByteSpanParser` 与 `SafeConvert.TryToXxx(string)`。
- “装箱对象”包括 `SafeConvert.TryToXxx(object)` 与 `TryTo<T>(object)`。
- 二进制列为 `SafeConvert.TryToXxx(byte[])` 与 `BufferConvert` 的读取能力;`DateTimeOffset`、`DateOnly`、`TimeOnly` 没有二进制布局。
- `string` 的装箱对象列表示 `TryTo<string>` 使用 `ToString` 格式化,不是从字节解码。
- `byte[]` 的文本入口是 UTF‑8 编码,不是十六进制解码。

**文本目标类型**

`CharSpanParser.TryParse<T>` 与 `ByteSpanParser.TryParse<T>` 支持:

`bool`、`byte`、`sbyte`、`short`、`ushort`、`int`、`uint`、`long`、`ulong`、`float`、`double`、`decimal`、`char`、`DateTime`、`DateTimeOffset`、`DateOnly`、`TimeOnly`、`TimeSpan`、`Guid`、`string`、`object`、`byte[]`、枚举,以及它们的可空类型。

### 文本解析

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

#### CharSpanParser

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**功能**: 解析 `ReadOnlySpan<char>` 文本。

**方法签名**

```csharp
public static bool TryParse<T>( ReadOnlySpan<char> input, out T result )
public static bool TryParse<T>( ReadOnlySpan<char> input, bool isClean, out T result )
```

- 默认 `isClean = true`,先执行 `SpanCleaner.Clean`。
- `isClean = false` 跳过清洗,但空输入仍返回 `false`。
- 目标类型由泛型参数决定,支持可空类型。

**示例**

```csharp
ReadOnlySpan<char> text = "  \"1,234\"  ";
CharSpanParser.TryParse<int>( text, out int value ); // true, 1234
```

#### ByteSpanParser

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**功能**: 解析 UTF‑8 字节片段,不分配中间字符串。

**方法签名**

```csharp
public static bool TryParse<T>( ReadOnlySpan<byte> input, out T result )
public static bool TryParse<T>( ReadOnlySpan<byte> input, bool isClean, out T result )
```

- 输入按 UTF‑8 文本解释;唯一例外是目标 `byte[]`,直接复制原始字节。
- 默认清洗规则与字符入口一致。
- 部分 BCL 回退路径有长度上限,见各类型说明。

**示例**

```csharp
ReadOnlySpan<byte> utf8 = "1,234"u8;
ByteSpanParser.TryParse<int>( utf8, out int value ); // true, 1234
```

#### 清洗规则

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

`SpanCleaner.Clean` 只在首字符或末字符属于可清洗字符时执行:

- 去除首尾: 空格、`\t`、`\n`、`\r`、UTF‑8 BOM(`EF BB BF`)或 `U+FEFF`。
- 去除成对引号: `"`、`'`、`` ` ``;只有首尾引号相同且成对时去除。
- 顺序: 先 `TrimAll` → `Unquote` → 再 `TrimAll`。
- 不清除内部空白,不处理 `\f`、`\v` 与其他 Unicode 空白,不做大小写规范化。

```csharp
CharSpanParser.TryParse<int>( "  \"42\"  ", out int value ); // true, 42
CharSpanParser.TryParse<int>( "\uFEFF42", out int bom );     // true, 42
CharSpanParser.TryParse<char>( "'A'", out char c );          // true, A
```

**说明**

- 引号只在成对时去除;`"42'` 不会被清洗成 `42`。
- 清洗是文本解析的默认行为;需要保留原始空白时传 `isClean: false`。
- `ByteSpanParser` 的公开特化方法(如 `TryParseDateTime`)不自动清洗;只有泛型 `TryParse<T>` 会清洗。

#### 数字文本

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**整数**

支持的文本形态:

- 可选前导 `+` / `-`。
- ASCII 数字。
- 整数部分允许千分位逗号;逗号分组位置不严格校验,`1,2,3` 与 `1,2,3,456` 均可。
- 最多一个小数点,小数点后的数字在整数目标中直接截断;`1.9 -> 1`,`-1.9 -> -1`,`1. -> 1`。
- `0x` / `0X` 前缀按十六进制解析;只支持无符号前缀,`-0x10` 不识别。
- 无符号类型的 `-0` 解析为 `0`,其余负数返回 `false`。

解析顺序:

1. 自研状态机快路径。
2. 千分位分组路径。
3. `0x` 十六进制路径。
4. BCL `TryParse( Integer | AllowThousands, InvariantCulture )`。
5. 唯一小数点截断后的 BCL 解析。

失败与溢出的快路径结果为 `Invalid`/`Overflow` 时直接返回;千分位等不确定形态继续回退 BCL。

```csharp
SafeConvert.TryToInt32( "1,234.56", out int a );    // 1234
SafeConvert.TryToInt32( "0x10", out int b );        // 16
SafeConvert.TryToInt32( "-12.9", out int c );       // -12
SafeConvert.TryToInt32( "0xFFFFFFFF", out int d );  // -1(补码)
SafeConvert.TryToInt32( "1.2.3", out int e );       // false
```

**浮点**

- 简单十进制走自研快路径: 可选符号、整数位、小数点、小数位、整数部分千分位。
- `double` 快路径要求小数位 ≤22 且尾数 ≤`2^53`;`float` 要求小数位 ≤10 且尾数 ≤`2^24`。
- 纯整数直接转换,不先拼小数。
- 指数、`NaN`、`Infinity`、超长尾数、多小数点、非法字符回退 BCL `Float | AllowThousands`。
- `-0` 保留负零。

```csharp
SafeConvert.TryToDouble( "1,234.5", out double a ); // 1234.5
SafeConvert.TryToDouble( "1.25E+3", out double b ); // 1250
```

**decimal**

- 尾数先累加到 `ulong`,超过 `10^18` 后升级到 `UInt128`,上限 `2^96-1`。
- 小数位 ≤28;尾数溢出且已有小数位时回退 BCL,可能被舍入救回。
- 纯整数超上限、重复小数点、逗号位置非法、非法字符直接失败。
- 不支持指数,`1e5` 返回 `false`。
- 保留输入 scale,`0.0000` 的 scale 为 4。

```csharp
SafeConvert.TryToDecimal( "0.0000", out decimal a ); // 0.0000
SafeConvert.TryToDecimal( "1.2300", out decimal b ); // 1.2300
SafeConvert.TryToDecimal( "1e5", out decimal c );     // false
```

#### 布尔文本

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

接受以下文本,大小写不敏感:

| 文本 | 结果 |
|---|---|
| `1`、`yes`、`true` | `true` |
| `0`、`no`、`false` | `false` |

- 长度必须精确匹配;`01`、`on`、`off`、`t`、`y`、`2` 均返回 `false`。
- 没有数字回退;`"1.0"` 返回 `false`。
- 清洗后的首尾空白与引号会被去除。

```csharp
SafeConvert.TryToBool( "YES", out bool a );  // true, true
SafeConvert.TryToBool( "2", out bool b );    // false, false
SafeConvert.TryToBool( "'0'", out bool c );  // true, false
```

#### 日期时间文本

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**DateTime**

解析顺序:

1. Unix 时间戳: 长度 ≥10 的纯数字,10 位按秒,11‑13 位按毫秒。
2. 紧凑格式: 8 位 `yyyyMMdd`,14 位 `yyyyMMddHHmmss`。
3. ISO 19 位: `yyyy-MM-dd HH:mm:ss`、`yyyy-MM-ddTHH:mm:ss`、`yyyy/MM/dd HH:mm:ss` 等。
4. 纯日期 10 位: `yyyy-MM-dd`、`yyyy/MM/dd`。
5. BCL `DateTime.TryParse( InvariantCulture, AllowWhiteSpaces )`。
6. 紧凑格式再尝试 `TryParseExact`。

- 结构完全匹配但分量非法(如 `2023-99-99`)直接返回 `false`,不再回退 BCL。
- 成功结果经 `TimeConvert.Normalize` 归一化。
- 10 位纯数字优先按 Unix 秒解释,`2024010112` 不是紧凑日期。

```csharp
SafeConvert.TryToDateTime( "2023-01-15 12:34:56", out DateTime a );
SafeConvert.TryToDateTime( "20230115123456", out DateTime b );
SafeConvert.TryToDateTime( "1673757296", out DateTime c ); // Unix 秒
```

**DateTimeOffset**

解析顺序:

1. Unix 时间戳。
2. 紧凑 8/14 位,按本地时区解释。
3. 带偏移 ISO: 19 位日期时间 + `Z`/`z`(20 位)或 `±HH:mm`(25 位)。
4. 无偏移 ISO 19 位,按本地时区解释。
5. 纯日期 10 位。
6. BCL `DateTimeOffset.TryParse`。

- 偏移上限 `±14:00`,`+14:01`、`+15:00`、`+08:60` 直接失败。
- 结构匹配但分量/偏移非法时直接返回 `false`。
- 默认把结果归一化到本地时区;`TimeConvert.IsUseUtc = true` 时统一为 UTC。
- `ByteSpanParser` 的 BCL 回退上限为 256 字节。

```csharp
SafeConvert.TryToDateTimeOffset( "2023-01-15T12:34:56+08:00", out DateTimeOffset a );
SafeConvert.TryToDateTimeOffset( "2023-01-15T12:34:56Z", out DateTimeOffset b );
```

```text
a = 2023-01-15 12:34:56 +08:00
b = 2023-01-15 20:34:56 +08:00   // 默认本地时区为 GMT+8
```

#### DateOnly 与 TimeOnly

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**DateOnly**

- 8/14 位紧凑格式: 14 位同时校验时间分量,只取日期部分。
- 10 位 ISO 日期: `yyyy-MM-dd`、`yyyy/MM/dd`。
- 19 位 `yyyy-MM-ddTHH:mm:ss` / `t` 分隔: 只取日期部分。
- 19 位空格分隔的日期时间与 BCL 一致返回 `false`。
- 结构匹配但分量非法时直接返回 `false`。
- 其他格式回退 BCL `DateOnly.TryParse`。

```csharp
SafeConvert.TryToDateOnly( "2023-01-15", out DateOnly a );
SafeConvert.TryToDateOnly( "20230115", out DateOnly b );
SafeConvert.TryToDateOnly( "2023-01-15T12:34:56", out DateOnly c );
```

**TimeOnly**

- 19 位 ISO 日期时间: 取时间部分。
- `H:mm`、`H:mm:ss`、`H:mm:ss.f...`: 1‑2 位时分秒,1‑7 位小数秒。
- 8 位及以上小数秒回退 BCL,由其完成四舍五入。
- `12:34.` 接受为 0 小数秒;`12:30.5`(无秒)回退 BCL。
- 分量越界(如 `24:00:00`)直接返回 `false`。
- AM/PM 与其他格式回退 BCL `TimeOnly.TryParse`。

```csharp
SafeConvert.TryToTimeOnly( "12:30", out TimeOnly a );
SafeConvert.TryToTimeOnly( "12:34:56.123", out TimeOnly b );
SafeConvert.TryToTimeOnly( "2023-01-15T12:34:56", out TimeOnly c );
```

#### TimeSpan 文本

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**功能**: 解析 Duration 语法与 BCL 标准格式。

Duration 语法:

- 单位: `d`、`h`、`m`、`s`、`ms`,大小写不敏感。
- 每个分量: `数字[.数字]单位`,数字部分只允许 ASCII 数字与最多一个小数点。
- 可多分量拼接: `1h30m`、`1d2h3m4s`。
- 分量之间、数字与单位之间允许空白。
- 可选全局 `+` / `-`,只能出现在最开头。
- 小数分量按 `double` 语义换算并检查溢出。
- 整数分量乘积不超过 `2^52` 时精确乘 tick,超过后回退 `double` 语义。
- 分量总和超过 `long.MaxValue` 返回 `false`。

解析失败后回退 BCL `TimeSpan.TryParse( InvariantCulture )`,因此:

- `"10"` 按 BCL 语义为 10 天。
- `"01:30:00"`、`"1:30"` 按 BCL 标准格式解析。
- `"not-a-duration"` 返回 `false`。

`ByteSpanParser` 的转码/标准回退上限为 4096 字节;全 ASCII 且无小数点的整数时长走字节直解,不受该上限影响。

```csharp
SafeConvert.TryToTimeSpan( "1h30m", out TimeSpan a );      // 01:30:00
SafeConvert.TryToTimeSpan( "1.5h", out TimeSpan b );       // 01:30:00
SafeConvert.TryToTimeSpan( "-1h30m10s", out TimeSpan c );  // -01:30:10
SafeConvert.TryToTimeSpan( "1:30", out TimeSpan d );       // 01:30:00
SafeConvert.TryToTimeSpan( "1,5h", out TimeSpan e );       // false(逗号不是小数点)
```

#### Guid 文本

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

支持 BCL 的 `N`、`D`、`B`、`P`、`X` 格式,以及 `0x` + 32 位十六进制前缀形式。

- `Clean` 先去除首尾空白/BOM/引号。
- `0x` 前缀按 32 位 `N` 格式解析。
- `ByteSpanParser` 的 UTF‑8 标准格式走 `Utf8Parser` 或 `Guid.TryParse(ReadOnlySpan<byte>)`,零分配。
- 其他格式回退字符解析,`ByteSpanParser` 回退前有 256 字节上限。

```csharp
SafeConvert.TryToGuid( "0f8fad5b-d9cb-469f-a165-70867728950e", out Guid a );
SafeConvert.TryToGuid( "0f8fad5bd9cb469fa16570867728950e", out Guid b );
SafeConvert.TryToGuid( "0x0f8fad5bd9cb469fa16570867728950e", out Guid c );
```

#### char 文本

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**字符入口**

- 清洗后长度必须为 1;长度 2 的代理对不会被识别。
- 空白、空串、多个字符返回 `false`。

**UTF‑8 字节入口**

- 单字节 ASCII 直接转换。
- 2 字节(`C2`‑`DF`)与 3 字节(`E0`‑`EF`)合法序列手写解码。
- 4 字节及以上直接返回 `false`,非 BMP 字符无法解析为 `char`。
- 非法、截断与过长编码回退 `Encoding.UTF8.GetChars`,保留 U+FFFD 替换语义;若解码结果恰好 1 个字符则成功。
- 这意味着某些非法字节可能成功返回 U+FFFD,而不是失败。

```csharp
SafeConvert.TryToChar( "A", out char a );                    // A
ByteSpanParser.TryParse<char>( "中"u8, out char b );          // 中
ByteSpanParser.TryParse<char>( new byte[] { 0x80 }, out char c ); // 可能为 U+FFFD
```

#### <a id="stringbyte-与-object"></a>string、byte\[\] 与 object

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**string 目标**

- 字符入口返回清洗后的 `new string( input )`。
- 字节入口按 UTF‑8 解码,非法序列替换为 U+FFFD。
- 泛型 `TryParse<T>` 对空输入返回 `false`;直接调用 `ByteSpanParser.TryParseString` 对空字节返回 `string.Empty`。

**byte[] 目标**

- 字符入口: 把清洗后的文本按 UTF‑8 编码为字节数组。
- 字节入口: 原样复制输入字节。
- 不是十六进制解析;`"0AFF"` 得到 ASCII 字节 `30 41 46 46`。
- 十六进制请使用 `BufferConvert.ToBytesFromHex` / `TryToBytesFromHex` / `ToBytesAuto`。

**object 推断**

`CharSpanParser.TryParse<object>` / `ByteSpanParser.TryParse<object>` 的推断顺序:

1. 空输入 → `string.Empty`(仅直接调用 `TryParseObject`)。
2. `1`/`0`/`yes`/`no`/`true`/`false` → `bool`。
3. 数字形状 → `int` → `long` → `ulong` → `double`。
4. `NaN` / `Infinity` → `double`。
5. Guid 形状 → `Guid`。
6. 不含 ASCII 数字的文本 → `string`。
7. Duration 形状(`d/h/m/s`) → `TimeSpan`。
8. `DateTime`。
9. `DateTimeOffset`。
10. 含 `:` 的时长形状 → `TimeSpan`。
11. 回退 `string`。

由此产生的结果:

- `"1"` 推断为 `bool`,不是 `int`。
- `"1.5"` 推断为 `double`。
- 永远不会推断出 `decimal` 或 `float`。
- `"123456789012345678901"` 超出 `ulong`,推断为 `double` 并损失精度。
- `"10:30"` 通常先被 `DateTime` 解析为当天时间,不是 `TimeSpan`。
- `"0xFFFFFFFF"` 推断为 `int -1`。

### 二进制转换

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

#### 读取

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

`BufferConvert` 提供以下读取方法:

| 类型 | 方法 | 字节数 |
|---|---|---:|
| `bool` | `ReadBool` | 1 |
| `char` | `ReadChar` | 2(UTF‑16 code unit) |
| `byte` / `sbyte` | `ReadByte` / `ReadSByte` | 1 |
| `short` / `ushort` | `ReadInt16` / `ReadUInt16` | 2 |
| `int` / `uint` | `ReadInt32` / `ReadUInt32` | 4 |
| `long` / `ulong` | `ReadInt64` / `ReadUInt64` | 8 |
| `float` / `double` | `ReadSingle` / `ReadDouble` | 4 / 8 |
| `decimal` | `ReadDecimal` | 16 |
| `DateTime` | `ReadDateTime` | 8(Ticks) |
| `TimeSpan` | `ReadTimeSpan` | 8(Ticks) |
| `Guid` | `ReadGuid` | 16 |
| `string` | `ReadString` | 剩余全部字节(UTF‑8) |

- 所有多字节类型默认小端序,通过 `isLittleEndian` 参数切换。
- 长度不足、数组为 `null`、`startIndex` 越界时,`ReadXxxOrNull` 返回 `null`,`ReadXxx` 返回 `default`。
- `ReadString` 对空/越界片段返回 `string.Empty`,解码失败也返回空串。
- `ReadDateTime` 校验 ticks 范围;`ReadDecimal` 校验 scale ≤28,非法时返回 `null`/`default`。

```csharp
byte[] buffer = { 0x7B, 0x00, 0x00, 0x00 };
int value = BufferConvert.ReadInt32( buffer ); // 123
```

#### OrNull 读取

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**功能**: 用 `null` 区分“数据不足”与“值恰好为默认值”。

```csharp
int? value = BufferConvert.ReadInt32OrNull( new byte[2] ); // null
int fallback = BufferConvert.ReadInt32( new byte[2] );     // 0
```

- 除 `ReadString` 外,每个 `ReadXxx` 都有对应的 `ReadXxxOrNull`。
- `ReadXxxOrNull` 对长度不足、`null` 数组、非法索引返回 `null`。
- `ReadDecimalOrNull` 额外拒绝 scale >28。
- `ReadDateTimeOrNull` 额外拒绝越界 ticks。

#### 写入

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**返回数组**

```csharp
public static byte[] ToBytes( int input, bool isLittleEndian = true )
public static byte[] ToBytes( decimal input, bool isLittleEndian = true )
public static byte[] ToBytes( string input )
```

- 标量返回精确大小的新数组,只分配结果数组。
- `string` 按 UTF‑8 编码;空串返回 `Array.Empty<byte>()`。
- `ToBytesFromHex` / `TryToBytesFromHex` / `ToBytesAuto` 处理十六进制文本。

**写入调用方缓冲区**

```csharp
public static bool TryWrite<T>( T input, Span<byte> buffer, bool isLittleEndian = true )
public static bool TryWriteString( string input, Span<byte> buffer, Encoding encoding = null )
```

- 成功返回 `true`,缓冲区不足返回 `false`。
- 零分配,适合复用缓冲区的高频场景。
- 支持 `string`、`byte[]`、所有标量、可空标量、`DateTime`、`TimeSpan`、`Guid`、`decimal`。
- 不支持 `DateTimeOffset`、`DateOnly`、`TimeOnly`、枚举与 `object`。

```csharp
Span<byte> buffer = stackalloc byte[4];
BufferConvert.TryWrite( 123, buffer );          // true
int value = BufferConvert.ReadInt32( buffer );  // 123
```

#### 端序与布局

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

- 默认小端序;`isLittleEndian: false` 切换为大端。
- `bool`: 1 字节,非 0 为 `true`。
- `char`: 按 `ushort` 读写,不做代理对校验。
- `float`/`double`: IEEE 754 位模式。
- `decimal`: 16 字节,按 `decimal.GetBits` 的 `lo, mid, hi, flags` 顺序;大端模式是整块 16 字节反转,不是逐 int 只翻内部字节。
- `DateTime`: 仅写 `Ticks`,`Kind` 不保存,读回为 `Unspecified`。
- `TimeSpan`: 仅写 `Ticks`。
- `Guid`: 默认 .NET 内存布局(Data1/Data2/Data3 小端,Data4 原样);大端模式把前三字段改为大端,等价 RFC 4122 字节顺序。
- `string`: 无长度前缀、无终止符,读取传入的整个 span/slice。

**示例: 协议帧**

```csharp
Span<byte> frame = stackalloc byte[22];
BufferConvert.TryWrite( (ushort)0x1234, frame.Slice( 0, 2 ), isLittleEndian: false );
BufferConvert.TryWrite( 42.5f, frame.Slice( 2, 4 ) );
BufferConvert.TryWrite( Guid.Parse( "0f8fad5b-d9cb-469f-a165-70867728950e" ), frame.Slice( 6, 16 ) );
```

#### 十六进制

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

| 方法 | 行为 |
|---|---|
| `ToBytesFromHex( string )` | 非法或空输入返回空数组 |
| `TryToBytesFromHex( string, out byte[] )` | 非法格式返回 `false`,空输入返回 `true` + 空数组 |
| `ToBytesAuto( string )` | 命中十六进制格式时解码,否则按文本编码 |

- 支持 `0x`/`0X` 前缀与 `-`、`:`、空格分隔。
- 有效十六进制位数必须为偶数。
- `ToBytes(string)` 不会自动嗅探十六进制,始终按文本处理。

```csharp
BufferConvert.ToBytesFromHex( "DE-AD" );      // DE AD
BufferConvert.ToBytesFromHex( "0x0A0B" );     // 0A 0B
BufferConvert.ToBytesAuto( "hello" );         // UTF-8 文本
BufferConvert.ToBytes( "DE-AD" );             // ASCII 文本,不是十六进制
```

### 枚举解析

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

#### 源生成器

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**收集范围**

- 当前编译单元内所有可访问枚举,包括嵌套类型中的枚举。
- 当前类型成员(字段、属性、方法返回值/参数)使用的外部 public 枚举。
- 标记 `[EnumParse]` 的方法在调用点传入的类型实参中的枚举。
- 可空、数组与泛型实参中的枚举会递归展开。

**不收集的情况**

- 文件局部类型(`file` 修饰)中的枚举。
- 开放泛型容器中的枚举。
- 非 public 的外部枚举。
- 被 `[IgnoreEnumResolver]` 规则命中的枚举。

**生成内容**

- 每个枚举一个 `internal sealed` 解析器,实现 `IEnumResolver<TEnum>` 与 `IEnumResolver<TEnum?>`。
- 名称按长度分桶,大桶再按区分度最高的字符位置分桶。
- 数值文本快路径按底层类型做范围检查。
- Flags 枚举生成掩码子集校验与逗号组合解析。
- `EnumItem` 静态数组与描述字符串。
- 模块初始化器把解析器注册到 `EnumResolverCatalog`。

**注意**

- 解析器是 `internal` 的,不进入消费方的公开 API。
- 未生成解析器时,枚举解析返回 `false`,不会回退到反射。
- 生成失败会产生 `SCGEN001` 警告,不影响编译。

#### EnumParser

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**解析**

```csharp
public static bool TryParse<TEnum>( ReadOnlySpan<char> value, out TEnum result )
public static bool TryParse<TEnum>( ReadOnlySpan<byte> value, out TEnum result )
public static bool TryParse<TEnum>( int value, out TEnum result )
public static bool TryParse<TInput, TEnum>( TInput input, out TEnum result )
public static bool TryParseFromObject<TEnum>( object input, out TEnum result )
```

- 名称解析忽略大小写;UTF‑8 输入先按 ASCII 忽略大小写比较,含非 ASCII 时回退字符解析。
- UTF‑8 枚举输入上限为 64 KiB,超长直接返回 `false`。
- 数值文本解析后必须通过 `IsDefined` 校验;未定义数值返回 `false`。
- Flags 枚举接受“声明位的任意组合”,即使没有显式声明该组合。
- `TryParse<TInput,TEnum>` 支持 `string`、`int`、整数族、枚举、可空与 object;输入已是目标枚举类型时同样按 `IsDefined` 校验,未定义值与无解析器的枚举返回 `false`。

**判断与取值**

```csharp
public static bool IsDefined<TEnum>( int input )
public static bool IsDefined<TEnum>( ReadOnlySpan<char> input )
public static bool IsDefined<TEnum>( ReadOnlySpan<byte> input )

public static bool TryGetNumericValue<TEnum>( TEnum input, out Int128 value )
public static bool TryGetNumericValue<TEnum>( string input, out Int128 value )
public static bool TryGetNumericValue<TEnum>( object input, out Int128 value )
public static bool TryGetNumericValue( Type enumType, object input, out Int128 value )

public static bool TryGetValue<TEnum>( TEnum input, out int value )
public static bool TryGetValue<TEnum>( string input, out int value )
public static bool TryGetValue<TEnum>( object input, out int value )
public static bool TryGetValue( Type enumType, object input, out int value )
```

- `TryGetNumericValue` 返回 `Int128`,覆盖 `ulong` 底层类型。
- `TryGetValue` 返回 `int`;超出 `int` 范围返回 `false`。
- `Type` 重载通过 `EnumResolverCatalog` 查找解析器,适合不知道泛型参数的场景。

**示例**

```csharp
public enum Color { Red = 1, Green = 2, Blue = 3 }

EnumParser.TryParse<Color>( "green", out Color a );       // true, Green
EnumParser.TryParse<Color>( "2", out Color b );           // true, Green
EnumParser.TryParse<Color>( "99", out Color c );          // false, 0
EnumParser.IsDefined<Color>( 2 );                         // true
EnumParser.IsDefined<Color>( 99 );                        // false
EnumParser.TryGetValue( Color.Green, out int value );     // true, 2
```

#### 描述与元数据

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**描述**

```csharp
public static bool TryGetDescription<TEnum>( TEnum input, out string description )
public static bool TryGetDescription<TEnum>( int value, out string description )
public static bool TryGetDescription<TEnum>( string input, out string description )
public static bool TryGetDescription<TEnum>( object input, out string description )
public static bool TryGetDescription( Type enumType, object input, out string description )
```

- 描述来自 `System.ComponentModel.DescriptionAttribute` 的构造函数参数。
- 未声明描述时回退成员名。
- 同值别名只保留第一个声明成员的描述。
- Flags 组合值没有描述,返回 `false`。

**元数据**

```csharp
public static IReadOnlyList<EnumItem> GetItems<TEnum>()
```

`EnumItem` 包含:

| 成员 | 类型 | 含义 |
|---|---|---|
| `Name` | `string` | 成员名 |
| `Value` | `Int128` | 成员值 |
| `Description` | `string` | 描述,未声明时为成员名 |

- 返回静态数组,按声明顺序排列,同值别名只保留第一个。
- 调用不分配,可直接遍历或缓存引用。

```csharp
public enum Status {
    [Description( "新建" )] New = 1,
    [Description( "已关闭" )] Closed = 20
}

foreach( EnumItem item in EnumParser.GetItems<Status>() )
    Console.WriteLine( $"{item.Name}:{item.Value}:{item.Description}" );
```

```text
New:1:新建
Closed:20:已关闭
```

#### Flags

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

```csharp
[Flags]
public enum Permission {
    None = 0,
    Read = 1,
    Write = 2,
    Execute = 4
}

EnumParser.TryParse<Permission>( "Read, Execute", out Permission p ); // true
EnumParser.TryParse<Permission>( "8", out Permission q );             // false
EnumParser.IsDefined<Permission>( 3 );                                // true(Read|Write)
```

- 逗号组合逐段 `Trim` 后按名称或数值解析,再按位 OR。
- 空段、末尾逗号非法。
- 组合值必须满足掩码子集校验;未声明的位返回 `false`;全位成员(如 `All = -1`)不计入掩码,仅按精确成员匹配。
- `0` 对 Flags 枚举通常视为已定义。

#### 自定义解析器

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

当枚举来自无法修改的库、或需要自定义名称/描述规则时,实现 `IEnumResolver<TEnum>`:

```csharp
using System;
using System.Collections.Generic;
using System.Text;
using SafeConverter.Enums;

public enum LegacyStatus { Unknown = 0, Active = 1 }

public sealed class LegacyStatusResolver : IEnumResolver<LegacyStatus> {
    private static readonly EnumItem[] Items = {
        new( "Unknown", 0, "未知" ),
        new( "Active", 1, "启用" )
    };

    public bool TryParseValue( ReadOnlySpan<char> input, out Int128 value ) {
        foreach( EnumItem item in Items ) {
            if( input.Equals( item.Name, StringComparison.OrdinalIgnoreCase ) ) {
                value = item.Value;
                return true;
            }
        }
        if( int.TryParse( input, out int numeric ) && IsDefined( numeric ) ) {
            value = numeric;
            return true;
        }
        value = 0;
        return false;
    }

    public bool TryParseValue( ReadOnlySpan<byte> input, out Int128 value ) {
        if( input.Length > 4096 ) {
            value = 0;
            return false;
        }
        Span<char> chars = stackalloc char[input.Length];
        Encoding.UTF8.GetChars( input, chars );
        return TryParseValue( chars, out value );
    }

    public bool IsDefined( Int128 value ) => value == 0 || value == 1;

    public bool TryGetName( Int128 value, out string name ) {
        foreach( EnumItem item in Items ) {
            if( item.Value == value ) {
                name = item.Name;
                return true;
            }
        }
        name = null;
        return false;
    }

    public bool TryGetDescription( Int128 value, out string description ) {
        foreach( EnumItem item in Items ) {
            if( item.Value == value ) {
                description = item.Description;
                return true;
            }
        }
        description = null;
        return false;
    }

    public IReadOnlyList<EnumItem> GetItems() => Items;

    public Int128? GetValue( LegacyStatus input ) => (int)input;

    public bool TryGetInstance( Int128 value, out LegacyStatus result ) {
        result = (LegacyStatus)(int)value;
        return IsDefined( value );
    }
}
```

注册:

```csharp
EnumResolverCatalog.Add( typeof( LegacyStatus ), new LegacyStatusResolver() );
```

**说明**

- 注册以最后一次为准;`EnumResolvers<T>.Resolver` 会缓存首次解析结果,因此必须在首次解析前完成注册。
- `Add` 会校验解析器实现的 `IEnumResolver<TEnum>` 与枚举类型一致;不匹配时抛出 `ArgumentException`,且不会覆盖已有注册。
- 可空枚举解析要求解析器同时实现 `IEnumResolver<TEnum?>`;源生成器会同时实现两者,手工解析器仅实现非可空接口时可空泛型入口返回 `false`。
- `TryGetInstance` 应在内部做定义校验,或依赖调用方先校验。
- `IEnumResolver` 的字节入口自行处理 UTF‑8 解码,注意长度上限与分配。

#### 忽略枚举

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

```csharp
[assembly: IgnoreEnumResolver( typeof( LegacyStatus ) )]
[assembly: IgnoreEnumResolver( FullName = "ThirdParty.Legacy.*" )]
[assembly: IgnoreEnumResolver( AssemblyName = "ThirdParty.Legacy.*" )]
```

- 特性只能标注在程序集上。
- `FullName` 与 `AssemblyName` 支持 `*` 通配符,多星模式会回溯匹配。
- 命中规则的枚举不生成解析器,解析返回 `false`。
- 忽略只作用于当前程序集。

### 时间转换

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

#### 归一化

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**功能**: 把 `DateTime` / `DateTimeOffset` 统一到本地时间或 UTC。

```csharp
public static bool IsUseUtc { get; set; }

public static DateTime? Normalize( DateTime? date )
public static DateTime? Normalize( DateTime? date, TimeConvertOptions options )
public static DateTime Normalize( DateTime date )
public static DateTime Normalize( DateTime date, TimeConvertOptions options )
public static DateTimeOffset? Normalize( DateTimeOffset? offsetTime )
public static DateTimeOffset? Normalize( DateTimeOffset? offsetTime, TimeConvertOptions options )
public static DateTimeOffset Normalize( DateTimeOffset offsetTime )
public static DateTimeOffset Normalize( DateTimeOffset offsetTime, TimeConvertOptions options )
```

**规则**

- `DateTime.MinValue` 特殊处理: 只保留原 `Kind`,不做时区换算。
- `IsUseUtc == true`:
  - `Kind == Utc`: 原样返回。
  - `Kind == Local`: `ToUniversalTime()`。
  - `Kind == Unspecified`: `UnspecifiedIsUtc == true` 时直接标记为 UTC,否则按本地时间转 UTC。
- `IsUseUtc == false`:
  - `Kind == Local`: 原样返回。
  - `Kind == Unspecified`: `UnspecifiedIsUtc == false` 时直接标记为 Local,否则按 UTC 转本地。
  - `Kind == Utc`: `ToLocalTime()`。
- `DateTimeOffset` 归一化: `IsUseUtc` 为 `true` 时 `ToUniversalTime()`,否则 `ToLocalTime()`。

**示例**

```csharp
TimeConvert.IsUseUtc = true;
DateTime utc = TimeConvert.Normalize( new DateTime( 2023, 1, 15, 12, 0, 0, DateTimeKind.Local ) );
```

**说明**

- `TimeConvertOptions.UnspecifiedIsUtc` 只对 `Kind == Unspecified` 生效。
- `Normalize` 是纯函数,不修改输入;返回新的 `DateTime`/`DateTimeOffset`。
- 全局 `IsUseUtc` 影响文本解析与 `SafeConvert.TryToDateTime` 的结果;需要固定语义时在启动阶段设置。

#### Unix 时间戳

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

```csharp
public static DateTime GetTimeFromUnixTimeMilliseconds( long milliseconds )
public static DateTime GetTimeFromUnixTimeSeconds( long seconds )
```

- 超出 `DateTime` 可表示范围时返回 `default(DateTime)`(即 `DateTime.MinValue`)。
- `IsUseUtc` 为 `true` 时返回 `UtcDateTime`,否则返回 `LocalDateTime`。
- 文本解析中的 Unix 时间戳常见形态为 10 位秒、11‑13 位毫秒;其余长度或数值继续按其他格式解析。
- 数值入口 `TryToDateTime( long )` 先按 Unix 时间戳判断,失败后把值当作 ticks;`0` 会得到 `DateTime.MinValue`。

```csharp
DateTime a = TimeConvert.GetTimeFromUnixTimeSeconds( 1673757296 );
DateTime b = TimeConvert.GetTimeFromUnixTimeMilliseconds( 1673757296000 );
```

### 低级类型桥接

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

`GenericTypeConverter` 是库内使用的基础类型桥接,公开但**不是数值转换器**:

- `FromInt<T>` 接受 `int` / `int?`,`ToInt<T>` 只接受 `int`,`ToNullableInt<T>` 只接受 `int?`;不做 `long -> int` 之类的数值转换。
- 所有 `FromXxx` / `ToXxx` 都只处理同类型与对应可空类型。
- `To<TSource,TTarget>` 在尺寸相同且不含引用时使用 `Unsafe.As` 做位重解释。
- 引用类型之间按继承/实现关系转换。
- 不支持的组合抛 `NotSupportedException`。

```csharp
GenericTypeConverter.To<int, uint>( -1 );                        // 4294967295(位重解释)
GenericTypeConverter.To<DateTime, long>( new DateTime( 2023, 1, 15 ) ); // ticks
// GenericTypeConverter.ToInt<long>( 1L );                       // 抛 NotSupportedException
```

**注意**

- 需要数值转换时使用 `SafeConvert.TryToInt32` 等入口,不要使用 `GenericTypeConverter`。
- 位重解释不检查范围与符号,只在明确知道二进制布局时使用。
- 该类型主要服务于库内泛型分发与自定义扩展;普通业务代码不需要直接调用。

`SpanCleaner` 位于 `SafeConverter.Internal` 命名空间,公开了 `Trim`、`TrimAll`、`Unquote`、`Clean` 等方法,供需要复用清洗规则的高级场景使用。它属于低级辅助 API,不在稳定 API 的兼容承诺内。

### AOT 与裁剪

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

- 枚举解析器在编译期生成,解析路径运行期无反射、无 `MakeGenericType`、无动态 IL;手工注册校验仅检查解析器实现的接口。
- 生成器产物随包分发,消费项目无需额外引用。
- `EnumResolverCatalog` 使用 `ConcurrentDictionary` 注册解析器,模块初始化器在程序集加载时完成注册。
- CI 在 `linux-x64` 上发布并运行 `SafeConverter.AotSmoke`,验证:
  - 模块初始化器注册解析器。
  - `BufferConvert` 十六进制转换。
  - `SafeConvert.TryTo` 基本转换。
  - `EnumParser` 的定义判断、描述与 `GetItems`。
- 裁剪时不需要 `DynamicDependency` 或 `rd.xml`。

**限制**

- `EnumParser.TryGetDescription( Type, object )` 等 `Type` 重载依赖解析器目录;未注册的枚举返回 `false`。
- 自定义解析器需要自行保证 AOT 安全,避免在解析路径使用反射。

### 诊断

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

| 诊断 | 级别 | 触发场景 | 处理方式 |
|---|---|---|---|
| `SCGEN001` | Warning | 为某个枚举生成解析器时发生异常 | 跳过该枚举,输出异常信息,不影响其他枚举与编译 |

**排查清单**

- 枚举解析返回 `false`: 确认枚举在生成器收集范围内,或已通过 `EnumResolverCatalog.Add` 注册。
- 外部枚举未生成: 在调用点使用 `SafeConvert.TryTo<ExternalEnum>` / `EnumParser.TryParse<ExternalEnum>`,或给自定义泛型入口标注 `[EnumParse]`。
- 枚举被忽略: 检查程序集级 `[IgnoreEnumResolver]` 规则是否命中。
- 生成器未运行: 确认包引用正常,`obj` 下能看到 `SafeConverter.Internal.Generated` 产物;设置 `EmitCompilerGeneratedFiles` 可输出到磁盘查看。

## 说明

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

- SafeConverter 只处理基元类型、时间类型、Guid、枚举、`string` 与 `byte[]`;不递归转换对象图,不解析 JSON/CSV 结构。
- 文本解析统一使用 `InvariantCulture`;需要其他区域文化时请使用 BCL `TryParse` 并显式传入 `CultureInfo`。
- 清洗只处理首尾空白、BOM 与成对引号,不处理内部空白、转义字符与其他 Unicode 空白。
- 整数千分位校验是宽松的,`1,2,3` 会被解析为 `123`;需要严格分组校验时请使用 BCL `TryParse`。
- `decimal` 不支持指数形式;`1e5` 返回 `false`。
- `SafeConvert.TryToDouble("NaN")` / `TryToSingle("NaN")` 返回 `false`,因为舍入层把非有限值视为不可转换;需要保留 `NaN`/`Infinity` 时直接使用 `CharSpanParser.TryParse<double>` / `TryParse<float>`。
- `TryParse<object>` 的推断顺序固定: `"1"` 是 `bool`,`"1.5"` 是 `double`,`"10:30"` 通常是 `DateTime`;需要特定类型时请使用具体目标入口。
- `SafeConvert.TryToDateTime( long )` 先按 Unix 时间戳判断,失败后按 ticks 解释;`0` 会得到 `DateTime.MinValue`。
- `SafeConvert.TryToDateTimeOffset` 接收 `DateTime`/`DateOnly` 时按本地时区换算,换算结果超出 `DateTimeOffset` 可表示范围时返回 `false`,不抛异常。
- `DateTimeOffset` 默认归一化到本地时区;需要 UTC 时在启动阶段设置 `TimeConvert.IsUseUtc = true`。
- `ByteSpanParser` 的 BCL 回退有长度上限: 日期时间/Guid 为 256 字节,`TimeSpan` 为 4096 字节;超长输入直接返回 `false`。
- `char` 的 UTF‑8 字节入口不支持 4 字节序列,非 BMP 字符无法解析;非法 UTF‑8 可能返回 U+FFFD 而不是失败。
- `BufferConvert.ToBytes(string)` 始终按 UTF‑8 文本编码,不会自动识别十六进制;十六进制请使用 `ToBytesFromHex` / `TryToBytesFromHex` / `ToBytesAuto`。
- `GenericTypeConverter` 是位级桥接,不是数值转换器;需要数值转换请使用 `SafeConvert`。
- `SafeConvert.LegacyExperiment` 是临时 A/B 对照入口,不属于稳定 API,后续版本会删除。
- `TimeConvert.IsUseUtc` 是全局可变静态属性,请只在启动阶段配置。
- 所有 `TryXxx` 入口失败时写入 `default`,调用方应检查返回值,不要依赖默认值表达失败。

## 作者

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

何镇汐

## 许可

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

MIT
