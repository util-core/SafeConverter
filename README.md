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
- [环境要求](#环境要求)
- [安装](#安装)
  - [安装 NuGet 包](#安装-nuget-包)
    - [NuGet 依赖](#nuget-依赖)
- [入门](#入门)
- [最佳实践](#最佳实践)
- [开发指南](#开发指南)
  - [SafeConvert](#safeconvert)
    - [TryTo&lt;T&gt;](#tryto-t)
    - [TryTo&lt;TInput,TResult&gt;](#tryto-tinput-tresult)
    - [TryToList](#trytolist)
    - [TryToInt32](#trytoint32)
    - [TryToBool](#trytobool)
    - [TryToByte](#trytobyte)
    - [TryToSByte](#trytosbyte)
    - [TryToInt16](#trytoint16)
    - [TryToUInt16](#trytouint16)
    - [TryToUInt32](#trytouint32)
    - [TryToInt64](#trytoint64)
    - [TryToUInt64](#trytouint64)
    - [TryToSingle](#trytosingle)
    - [TryToDouble](#trytodouble)
    - [TryToDecimal](#trytodecimal)
    - [TryToDateTime](#trytodatetime)
    - [TryToGuid](#trytoguid)
    - [TryToTimeSpan](#trytotimespan)
    - [TryToDateTimeOffset](#trytodatetimeoffset)
    - [TryToDateOnly](#trytodateonly)
    - [TryToTimeOnly](#trytotimeonly)
    - [TryToChar](#trytochar)
    - [TryToBytes](#trytobytes)
  - [CharSpanParser](#charspanparser)
    - [方法](#charspan-方法)
      - [TryParse\<T\>](#charspan-tryparse)
      - [TryParseBool](#charspan-tryparsebool)
      - [TryParseSByte](#charspan-tryparsesbyte)
      - [TryParseByte](#charspan-tryparsebyte)
      - [TryParseInt16](#charspan-tryparseint16)
      - [TryParseUInt16](#charspan-tryparseuint16)
      - [TryParseInt32](#charspan-tryparseint32)
      - [TryParseUInt32](#charspan-tryparseuint32)
      - [TryParseInt64](#charspan-tryparseint64)
      - [TryParseUInt64](#charspan-tryparseuint64)
      - [TryParseSingle](#charspan-tryparsesingle)
      - [TryParseDouble](#charspan-tryparsedouble)
      - [TryParseDecimal](#charspan-tryparsedecimal)
      - [TryParseChar](#charspan-tryparsechar)
      - [TryParseDateTime](#charspan-tryparsedatetime)
      - [TryParseDateTimeOffset](#charspan-tryparsedatetimeoffset)
      - [TryParseDateOnly](#charspan-tryparsedateonly)
      - [TryParseTimeOnly](#charspan-tryparsetimeonly)
      - [TryParseTimeSpan](#charspan-tryparsetimespan)
      - [TryParseGuid](#charspan-tryparseguid)
      - [TryParseBytes](#charspan-tryparsebytes)
      - [TryParseString](#charspan-tryparsestring)
      - [TryParseObject](#charspan-tryparseobject)
    - [解析规则](#charspan-解析规则)
      - [清洗规则](#清洗规则)
      - [数字文本](#数字文本)
      - [布尔文本](#布尔文本)
      - [日期时间文本](#日期时间文本)
      - [DateOnly 与 TimeOnly](#dateonly-与-timeonly)
      - [TimeSpan 文本](#timespan-文本)
      - [Guid 文本](#guid-文本)
      - [char 文本](#char-文本)
      - [string、byte\[\] 与 object](#stringbyte-与-object)
  - [ByteSpanParser](#bytespanparser)
    - [方法](#bytespan-方法)
      - [TryParse\<T\>](#bytespan-tryparse)
      - [TryParseBool](#bytespan-tryparsebool)
      - [TryParseSByte](#bytespan-tryparsesbyte)
      - [TryParseByte](#bytespan-tryparsebyte)
      - [TryParseInt16](#bytespan-tryparseint16)
      - [TryParseUInt16](#bytespan-tryparseuint16)
      - [TryParseInt32](#bytespan-tryparseint32)
      - [TryParseUInt32](#bytespan-tryparseuint32)
      - [TryParseInt64](#bytespan-tryparseint64)
      - [TryParseUInt64](#bytespan-tryparseuint64)
      - [TryParseSingle](#bytespan-tryparsesingle)
      - [TryParseDouble](#bytespan-tryparsedouble)
      - [TryParseDecimal](#bytespan-tryparsedecimal)
      - [TryParseChar](#bytespan-tryparsechar)
      - [TryParseDateTime](#bytespan-tryparsedatetime)
      - [TryParseDateTimeOffset](#bytespan-tryparsedatetimeoffset)
      - [TryParseDateOnly](#bytespan-tryparsedateonly)
      - [TryParseTimeOnly](#bytespan-tryparsetimeonly)
      - [TryParseTimeSpan](#bytespan-tryparsetimespan)
      - [TryParseGuid](#bytespan-tryparseguid)
      - [TryParseBytes](#bytespan-tryparsebytes)
      - [TryParseString](#bytespan-tryparsestring)
      - [TryParseObject](#bytespan-tryparseobject)
    - [解析规则](#bytespan-解析规则)
      - [清洗规则](#bytespan-清洗规则)
      - [数字文本](#bytespan-数字文本)
      - [布尔文本](#bytespan-布尔文本)
      - [日期时间文本](#bytespan-日期时间文本)
      - [DateOnly 与 TimeOnly](#bytespan-dateonly-与-timeonly)
      - [TimeSpan 文本](#bytespan-timespan-文本)
      - [Guid 文本](#bytespan-guid-文本)
      - [char 文本](#bytespan-char-文本)
      - [string、byte\[\] 与 object](#bytespan-stringbyte-与-object)
  - [EnumParser](#enumparser)
    - [方法](#enum-方法)
      - [TryParse](#tryparse)
      - [TryParseFromObject](#tryparsefromobject)
      - [IsDefined](#isdefined)
      - [TryGetNumericValue](#trygetnumericvalue)
      - [TryGetValue](#trygetvalue)
      - [TryGetDescription](#trygetdescription)
      - [GetItems](#getitems)
    - [特性](#特性)
      - [EnumParseAttribute](#enumparseattribute)
      - [IgnoreEnumResolverAttribute](#ignoreenumresolverattribute)
    - [Flags](#flags)
  - [TimeConvert](#timeconvert)
    - [IsUseUtc](#timeconvert-isuseutc)
    - [UnspecifiedIsUtc](#timeconvert-unspecifiedisutc)
    - [Normalize](#timeconvert-normalize)
    - [GetTimeFromUnixTimeMilliseconds](#timeconvert-gettimefromunixtimemilliseconds)
    - [GetTimeFromUnixTimeSeconds](#timeconvert-gettimefromunixtimeseconds)
- [性能测试](#性能测试)
  - [测试环境](#测试环境)
  - [文本类型转换](#文本类型转换)
  - [基础类型转换](#基础类型转换)
  - [枚举类型转换](#枚举类型转换)
- [说明](#说明)
- [作者](#作者)
- [许可](#许可)
- [待整理](#待整理)
  - [时间归一化配置( 可选 )](#时间归一化配置-可选-)
  - [枚举解析器配置( 可选 )](#枚举解析器配置-可选-)
  - [低级类型桥接](#低级类型桥接)
  - [AOT 与裁剪](#aot-与裁剪)
  - [诊断](#诊断)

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

## 环境要求

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

- 目标框架: .NET 8.0 及以上。

## 安装

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

### 安装 NuGet 包

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

```bash
dotnet add package SafeConverter
```

#### NuGet 依赖

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

- `TypeMetadata`:提供 `TypeMeta<T>` 的类型缓存,供枚举判断与可空解包使用。
- `SafeConverter.Generators` 源生成器编译期内嵌进 `SafeConverter` 包,随包分发,无需单独安装。

## 入门

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**目标类型确定时调用具体转换方法**

```csharp
using SafeConverter;

SafeConvert.TryToInt32( 1.9, out int fromDouble );
SafeConvert.TryToInt32( " 42 ", out int cleaned );
```

**目标类型不确定时调用通用转换方法**

```csharp
static T GetEnv<T>( string name ) {
    string raw = Environment.GetEnvironmentVariable( name );
    if( SafeConvert.TryTo<T>( raw, out T value ) )
        return value;
    return default;
}

int port = GetEnv<int>( "PORT" );   // 环境变量 "8080" → 8080
```

```csharp
static List<TResult> Map<TInput, TResult>( TInput[] values ) {
    List<TResult> result = new();
    foreach( TInput item in values )
        if( SafeConvert.TryTo<TInput, TResult>( item, out TResult value ) )
            result.Add( value );
    return result;
}

List<int> ports = Map<string, int>( new[] { "42", "abc", "80" } ); // [42, 80]
```

## 最佳实践

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

- 目标类型确定时优先使用 `SafeConvert.TryToInt32<T>`等具体转换方法,避免通用转换方法的额外开销。

## 开发指南

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

SafeConverter 包含以下转换操作类:

- `SafeConvert` 是类型转换统一入口。
- `CharSpanParser` 用于解析 `ReadOnlySpan<char>` 类型参数,并转换为指定类型。
- `ByteSpanParser` 用于解析 `ReadOnlySpan<byte>` 类型参数,并转换为指定类型。
- `EnumParser` 用于解析枚举类型。
- `TimeConvert` 用于时间归一化,并统一处理 UTC 与本地时间。

### SafeConvert

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

功能: 类型转换统一入口。

  - 对于ReadOnlySpan,枚举和日期类型的参数,在内部委托给其它转换类完成。

**API**

| 方法 | 说明 |
|---|---|
| `TryTo<T>( object input, out T result )` | 通用转换,装箱对象转目标类型 |
| `TryTo<TInput, TResult>( TInput input, out TResult result )` | 通用转换,双类型参数,不装箱 |
| `TryToInt32<T>( T input, out int result )` | 转 int |
| `TryToBool<T>( T input, out bool result )` | 转 bool |
| `TryToByte<T>( T input, out byte result )` | 转 byte |
| `TryToSByte<T>( T input, out sbyte result )` | 转 sbyte |
| `TryToInt16<T>( T input, out short result )` | 转 short |
| `TryToUInt16<T>( T input, out ushort result )` | 转 ushort |
| `TryToUInt32<T>( T input, out uint result )` | 转 uint |
| `TryToInt64<T>( T input, out long result )` | 转 long |
| `TryToUInt64<T>( T input, out ulong result )` | 转 ulong |
| `TryToSingle<T>( T input, out float result )` | 转 float |
| `TryToDouble<T>( T input, out double result )` | 转 double |
| `TryToDecimal<T>( T input, out decimal result )` | 转 decimal |
| `TryToDateTime<T>( T input, out DateTime result )` | 转 DateTime |
| `TryToGuid<T>( T input, out Guid result )` | 转 Guid |
| `TryToTimeSpan<T>( T input, out TimeSpan result )` | 转 TimeSpan |
| `TryToDateTimeOffset<T>( T input, out DateTimeOffset result )` | 转 DateTimeOffset |
| `TryToDateOnly<T>( T input, out DateOnly result )` | 转 DateOnly |
| `TryToTimeOnly<T>( T input, out TimeOnly result )` | 转 TimeOnly |
| `TryToChar<T>( T input, out char result )` | 转 char |
| `TryToBytes<T>( T input, out byte[] result )` | 写为 byte[] |
| `TryToList<T>( ReadOnlySpan<char> input, out List<T> result )` | 解析逗号分隔列表 |

**示例**

```csharp
object raw = "42";
SafeConvert.TryTo<int>( raw, out int a );                                              // true, 42
SafeConvert.TryTo<long, int>( 42L, out int b );                                        // true, 42

SafeConvert.TryToInt32( 1.9, out int c );                                              // true, 1
SafeConvert.TryToBool( 1, out bool d );                                                // true, true
SafeConvert.TryToByte( 7, out byte e );                                                // true, 7
SafeConvert.TryToSByte( -7, out sbyte f );                                             // true, -7
SafeConvert.TryToInt16( 42L, out short g );                                            // true, 42
SafeConvert.TryToUInt16( 42, out ushort h );                                           // true, 42
SafeConvert.TryToUInt32( 42L, out uint i );                                            // true, 42
SafeConvert.TryToInt64( 42, out long j );                                              // true, 42
SafeConvert.TryToUInt64( 42, out ulong k );                                            // true, 42
SafeConvert.TryToSingle( 1.25, out float l );                                          // true, 1.25
SafeConvert.TryToDouble( 1.25m, out double m );                                        // true, 1.25
SafeConvert.TryToDecimal( 1.25, out decimal n );                                       // true, 1.25
SafeConvert.TryToDateTime( 1673757296L, out DateTime o );                             // true,Unix 秒
Guid seed = Guid.Parse( "0f8fad5b-d9cb-469f-a165-70867728950e" );
SafeConvert.TryToGuid( seed, out Guid p );                                              // true,种子 Guid
SafeConvert.TryToTimeSpan( 54000000000L, out TimeSpan q );                            // true, 01:30:00
SafeConvert.TryToDateTimeOffset( new DateTimeOffset( 2023, 1, 15, 12, 0, 0, TimeSpan.Zero ), out DateTimeOffset r ); // true
SafeConvert.TryToDateOnly( new DateTime( 2023, 1, 15 ), out DateOnly s );              // true
SafeConvert.TryToTimeOnly( new DateTime( 2023, 1, 15, 12, 30, 0 ), out TimeOnly t );   // true, 12:30
SafeConvert.TryToChar( 'A', out char u );                                              // true, 'A'
SafeConvert.TryToBytes( 123, out byte[] v );                                           // true, 7B 00 00 00
SafeConvert.TryToList<int>( "1,2,3", out List<int> w );                                // true, [1, 2, 3]
```

#### <a id="tryto-t"></a>TryTo&lt;T&gt;

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**使用场景**: 将 object 实例转换为目标类型。

**方法签名**

```csharp
public static bool TryTo<T>( object input, out T result )
```

**示例**

```csharp
object row = "0x1F";
if( SafeConvert.TryTo<int>( row, out int port ) )
    Console.WriteLine( port ); // 31

object flag = 0;
Console.WriteLine( SafeConvert.TryTo<bool>( flag, out bool enabled ) ); // True
Console.WriteLine( enabled ); // False
```


#### <a id="tryto-tinput-tresult"></a>TryTo&lt;TInput,TResult&gt;

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**使用场景**: 输入类型与目标类型都为泛型时使用。

**方法签名**

```csharp
public static bool TryTo<TInput, TResult>( TInput input, out TResult result )
```

**示例**

```csharp
static List<TResult> Map<TInput, TResult>( TInput[] values ) {
    List<TResult> result = new();
    foreach( TInput item in values )
        if( SafeConvert.TryTo<TInput, TResult>( item, out TResult value ) )
            result.Add( value );
    return result;
}

List<int> ports = Map<string, int>( new[] { "42", "abc", "80" } ); // [42, 80]
```


#### TryToList

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**使用场景**: 需要把逗号分隔的文本解析为列表时使用。

**方法签名**

```csharp
public static bool TryToList<T>( ReadOnlySpan<char> input, out List<T> result )
```

**示例**

```csharp
SafeConvert.TryToList<int>( "1,2,abc,3", out List<int> values ); // true, [1, 2, 3]
SafeConvert.TryToList<int>( "a,b,c", out List<int> failed );     // false, null
SafeConvert.TryToList<int>( "", out List<int> empty );           // true, []
```

#### TryToInt32

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**使用场景**: 目标类型确定为 `int` 时使用。

**方法签名**

```csharp
public static bool TryToInt32<T>( T input, out int result )
public static bool TryToInt32( object input, out int result )
public static bool TryToInt32( string input, out int result )
```

**示例**

```csharp
SafeConvert.TryToInt32( 1.9, out int truncated );          // true, 1
SafeConvert.TryToInt32( "-12.9", out int text );           // true, -12
SafeConvert.TryToInt32( "0x10", out int hex );             // true, 16
```

#### TryToBool

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**使用场景**: 目标类型确定为 `bool` 时使用。

**方法签名**

```csharp
public static bool TryToBool<T>( T input, out bool result )
public static bool TryToBool( object input, out bool result )
public static bool TryToBool( string input, out bool result )
```

**示例**

```csharp
SafeConvert.TryToBool( 1, out bool enabled );  // true, true
```

#### TryToByte

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**使用场景**: 目标类型确定为 `byte` 时使用。

**方法签名**

```csharp
public static bool TryToByte<T>( T input, out byte result )
public static bool TryToByte( object input, out byte result )
public static bool TryToByte( string input, out byte result )
```

**示例**

```csharp
SafeConvert.TryToByte( 7, out byte value );  // true, 7
```

#### TryToSByte

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**使用场景**: 目标类型确定为 `sbyte` 时使用。

**方法签名**

```csharp
public static bool TryToSByte<T>( T input, out sbyte result )
public static bool TryToSByte( object input, out sbyte result )
public static bool TryToSByte( string input, out sbyte result )
```

**示例**

```csharp
SafeConvert.TryToSByte( -7, out sbyte value );  // true, -7
```

#### TryToInt16

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**使用场景**: 目标类型确定为 `short` 时使用。

**方法签名**

```csharp
public static bool TryToInt16<T>( T input, out short result )
public static bool TryToInt16( object input, out short result )
public static bool TryToInt16( string input, out short result )
```

**示例**

```csharp
SafeConvert.TryToInt16( 42L, out short value );  // true, 42
```

#### TryToUInt16

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**使用场景**: 目标类型确定为 `ushort` 时使用。

**方法签名**

```csharp
public static bool TryToUInt16<T>( T input, out ushort result )
public static bool TryToUInt16( object input, out ushort result )
public static bool TryToUInt16( string input, out ushort result )
```

**示例**

```csharp
SafeConvert.TryToUInt16( 42, out ushort value );  // true, 42
```

#### TryToUInt32

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**使用场景**: 目标类型确定为 `uint` 时使用。

**方法签名**

```csharp
public static bool TryToUInt32<T>( T input, out uint result )
public static bool TryToUInt32( object input, out uint result )
public static bool TryToUInt32( string input, out uint result )
```

**示例**

```csharp
SafeConvert.TryToUInt32( 42L, out uint value );  // true, 42
```

#### TryToInt64

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**使用场景**: 目标类型确定为 `long` 时使用。

**方法签名**

```csharp
public static bool TryToInt64<T>( T input, out long result )
public static bool TryToInt64( object input, out long result )
public static bool TryToInt64( string input, out long result )
```

**示例**

```csharp
SafeConvert.TryToInt64( 42, out long value );  // true, 42
```

#### TryToUInt64

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**使用场景**: 目标类型确定为 `ulong` 时使用。

**方法签名**

```csharp
public static bool TryToUInt64<T>( T input, out ulong result )
public static bool TryToUInt64( object input, out ulong result )
public static bool TryToUInt64( string input, out ulong result )
```

**示例**

```csharp
SafeConvert.TryToUInt64( 42, out ulong value );  // true, 42
```

#### TryToSingle

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**使用场景**: 目标类型确定为 `float` 时使用。

**方法签名**

```csharp
public static bool TryToSingle<T>( T input, out float result )
public static bool TryToSingle( object input, out float result )
public static bool TryToSingle( string input, out float result )
public static bool TryToSingle<T>( T input, int? digits, out float result )
public static bool TryToSingle( object input, int? digits, out float result )
public static bool TryToSingle( string input, int? digits, out float result )
public static bool TryToSingle( ReadOnlySpan<char> input, int? digits, out float result )
```

**示例**

```csharp
SafeConvert.TryToSingle( 1.25, out float value );        // true, 1.25
SafeConvert.TryToSingle( "1.23456", 2, out float money ); // true, 1.23
```

**参数说明**

- `digits`
  - 转换后按此小数位四舍五入,`null` 或负数保持原值。
  - 最多支持 6 位小数,超出按 6 处理。
  - 舍入模式为 `MidpointRounding.AwayFromZero`,待舍部分>=5则进位。
- 非有限值输入
  - 输入是 `float.NaN`、`float.PositiveInfinity` 或 `float.NegativeInfinity` 时转换失败,返回 `false`。

#### TryToDouble

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**使用场景**: 目标类型确定为 `double` 时使用。

**方法签名**

```csharp
public static bool TryToDouble<T>( T input, out double result )
public static bool TryToDouble( object input, out double result )
public static bool TryToDouble( string input, out double result )
public static bool TryToDouble<T>( T input, int? digits, out double result )
public static bool TryToDouble( object input, int? digits, out double result )
public static bool TryToDouble( string input, int? digits, out double result )
public static bool TryToDouble( ReadOnlySpan<char> input, int? digits, out double result )
```

**示例**

```csharp
SafeConvert.TryToDouble( 1.25m, out double value );     // true, 1.25
SafeConvert.TryToDouble( 1.25, 1, out double rounded ); // true, 1.3
```

**参数说明**

- `digits`
  - 转换后按此小数位四舍五入,`null` 或负数保持原值。
  - 最多支持 15 位小数,超出按 15 处理。
  - 舍入模式为 `MidpointRounding.AwayFromZero`,待舍部分>=5则进位。
- 非有限值输入
  - 输入是 `double.NaN`、`double.PositiveInfinity` 或 `double.NegativeInfinity` 时转换失败,返回 `false`。

#### TryToDecimal

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**使用场景**: 目标类型确定为 `decimal` 时使用。

**方法签名**

```csharp
public static bool TryToDecimal<T>( T input, out decimal result )
public static bool TryToDecimal( object input, out decimal result )
public static bool TryToDecimal( string input, out decimal result )
public static bool TryToDecimal<T>( T input, int? digits, out decimal result )
public static bool TryToDecimal( object input, int? digits, out decimal result )
public static bool TryToDecimal( string input, int? digits, out decimal result )
public static bool TryToDecimal( ReadOnlySpan<char> input, int? digits, out decimal result )
```

**示例**

```csharp
SafeConvert.TryToDecimal( 1.25, out decimal value );            // true, 1.25
SafeConvert.TryToDecimal( "1.23456", 2, out decimal money );    // true, 1.23
```

**参数说明**

- `digits`
  - 转换后按此小数位四舍五入,`null` 或负数保持原值。
  - 最多支持 28 位小数,超出按 28 处理。
  - 舍入模式为 `MidpointRounding.AwayFromZero`,待舍部分>=5则进位。

#### TryToDateTime

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**使用场景**: 目标类型确定为 `DateTime` 时使用。

**方法签名**

```csharp
public static bool TryToDateTime<T>( T input, out DateTime result )
public static bool TryToDateTime( object input, out DateTime result )
public static bool TryToDateTime( string input, out DateTime result )
```

**示例**

```csharp
SafeConvert.TryToDateTime( 1673757296L, out DateTime a );           // true, Unix 秒,基准 2023-01-15 04:34:56 UTC,默认返回本地时间
SafeConvert.TryToDateTime( 1673757296000L, out DateTime b );        // true, Unix 毫秒,与上一行为同一时刻
SafeConvert.TryToDateTime( 638093376000000000L, out DateTime c );   // true, ticks → 2023-01-15
SafeConvert.TryToDateTime( "2023-01-15 12:34:56", out DateTime d ); // true, ISO 文本
SafeConvert.TryToDateTime( "20230115123456", out DateTime e );      // true, 紧凑格式
```

**说明**

- 传入 `DateTimeOffset` 时按 `TimeConvert.IsUseUtc` 归一化: 为 `true` 时取 `UtcDateTime`(`Kind=Utc`),否则取 `LocalDateTime`(`Kind=Local`),不再保留原偏移下的 `Unspecified` 墙上时间。
- 传入 `DateTime` 时同样经 `TimeConvert.Normalize` 归一化,返回目标时区对应的 `Kind` 与刻度。
- 传入 `DateOnly` 时与 `"yyyy-MM-dd"` 文本路径一致: 先取无时区零点,再经 `TimeConvert.Normalize` 按 `IsUseUtc` 与 `UnspecifiedIsUtc` 归一化。
- 传入 `byte[]` 时按 `BufferConvert` 的归一化读取语义处理,返回目标时区的 `Utc` 或 `Local` 类型。

#### TryToGuid

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**使用场景**: 目标类型确定为 `Guid` 时使用。

**方法签名**

```csharp
public static bool TryToGuid<T>( T input, out Guid result )
public static bool TryToGuid( object input, out Guid result )
public static bool TryToGuid( string input, out Guid result )
```

**示例**

```csharp
Guid seed = Guid.Parse( "0f8fad5b-d9cb-469f-a165-70867728950e" );
SafeConvert.TryToGuid( seed, out Guid a );                                    // true, Guid 原值
SafeConvert.TryToGuid( "0f8fad5b-d9cb-469f-a165-70867728950e", out Guid b );  // true, D 格式文本
```

#### TryToTimeSpan

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**使用场景**: 目标类型确定为 `TimeSpan` 时使用。

**方法签名**

```csharp
public static bool TryToTimeSpan<T>( T input, out TimeSpan result )
public static bool TryToTimeSpan( object input, out TimeSpan result )
public static bool TryToTimeSpan( string input, out TimeSpan result )
```

**示例**

```csharp
SafeConvert.TryToTimeSpan( 54000000000L, out TimeSpan a );  // true, ticks → 01:30:00
SafeConvert.TryToTimeSpan( "1h30m", out TimeSpan b );       // true, Duration 语法 → 01:30:00
SafeConvert.TryToTimeSpan( "01:30:00", out TimeSpan c );    // true, BCL 标准格式
```

#### TryToDateTimeOffset

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**使用场景**: 目标类型确定为 `DateTimeOffset` 时使用。

**方法签名**

```csharp
public static bool TryToDateTimeOffset<T>( T input, out DateTimeOffset result )
public static bool TryToDateTimeOffset( object input, out DateTimeOffset result )
public static bool TryToDateTimeOffset( string input, out DateTimeOffset result )
```

**示例**

```csharp
var value = new DateTimeOffset( 2023, 1, 15, 12, 0, 0, TimeSpan.Zero );
SafeConvert.TryToDateTimeOffset( value, out DateTimeOffset a );                        // true, 按全局开关归一化偏移,默认本地时区
SafeConvert.TryToDateTimeOffset( "2023-01-15T12:34:56+08:00", out DateTimeOffset b );  // true, 带偏移 ISO
SafeConvert.TryToDateTimeOffset( "2023-01-15T12:34:56Z", out DateTimeOffset c );       // true, Z 后缀
```

**说明**

- 所有输入形态(含已有 `DateTimeOffset` 对象)都会按 `TimeConvert.IsUseUtc` 归一化输出偏移: 为 `true` 时偏移 `+00:00`,否则为本地时区偏移,绝对时刻保持不变。
- 传入 `DateTime`/`DateOnly` 时先按 `Kind` 与 `TimeConvert.UnspecifiedIsUtc` 解释为指定或无时区时间,再归一化输出;本地时区换算越界返回 `false`,不抛异常。

#### TryToDateOnly

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**使用场景**: 目标类型确定为 `DateOnly` 时使用。

**方法签名**

```csharp
public static bool TryToDateOnly<T>( T input, out DateOnly result )
public static bool TryToDateOnly( object input, out DateOnly result )
public static bool TryToDateOnly( string input, out DateOnly result )
```

**示例**

```csharp
SafeConvert.TryToDateOnly( "2023-01-15", out DateOnly a );           // true, ISO 日期
SafeConvert.TryToDateOnly( "20230115", out DateOnly b );             // true, 紧凑格式
SafeConvert.TryToDateOnly( new DateTime( 2023, 1, 15 ), out DateOnly c ); // true, 归一化后取日期部分
```

**说明**

- 传入 `DateTime`/`DateTimeOffset` 时先按 `TimeConvert.IsUseUtc` 归一化,再取目标时区下的日期部分;字符串与 `DateOnly` 本身无时区信息,不做时区换算。

#### TryToTimeOnly

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**使用场景**: 目标类型确定为 `TimeOnly` 时使用。

**方法签名**

```csharp
public static bool TryToTimeOnly<T>( T input, out TimeOnly result )
public static bool TryToTimeOnly( object input, out TimeOnly result )
public static bool TryToTimeOnly( string input, out TimeOnly result )
```

**示例**

```csharp
SafeConvert.TryToTimeOnly( "12:30", out TimeOnly a );                               // true, 文本
SafeConvert.TryToTimeOnly( new DateTime( 2023, 1, 15, 12, 30, 0 ), out TimeOnly b ); // true, 归一化后取时间部分
SafeConvert.TryToTimeOnly( TimeSpan.FromHours( 1 ), out TimeOnly c );               // true, 01:00
```

**说明**

- 传入 `DateTime`/`DateTimeOffset` 时先按 `TimeConvert.IsUseUtc` 归一化,再取目标时区下的时间部分;字符串与 `TimeOnly` 本身无时区信息,不做时区换算。

#### TryToChar

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**使用场景**: 目标类型确定为 `char` 时使用。

**方法签名**

```csharp
public static bool TryToChar<T>( T input, out char result )
public static bool TryToChar( object input, out char result )
public static bool TryToChar( string input, out char result )
```

**示例**

```csharp
SafeConvert.TryToChar( 'A', out char a );  // true, 字符
SafeConvert.TryToChar( "A", out char b );  // true, 单字符文本
```


#### TryToBytes

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**使用场景**: 需要把输入按二进制布局写为 `byte[]` 时使用。

**方法签名**

```csharp
public static bool TryToBytes<T>( T input, out byte[] result )
```

**示例**

```csharp
SafeConvert.TryToBytes( 123, out byte[] value );              // 7B 00 00 00
SafeConvert.TryToBytes( "abc", out byte[] text );             // 61 62 63
```

### CharSpanParser

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

功能: 解析 `ReadOnlySpan<char>` 文本并转换为指定类型。

  - 字符串参数使用 `CharSpanParser` 解析。

#### <a id="charspan-方法"></a>方法

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**API**

| 方法 | 说明 |
|---|---|
| `TryParse<T>( ReadOnlySpan<char> input, out T result )` | 文本转目标类型,主入口方法 |
| `TryParse<T>( ReadOnlySpan<char> input, bool isClean, out T result )` | 文本转目标类型,可关闭清洗,主入口方法 |
| `TryParseBool( ReadOnlySpan<char> value, out bool result )` | 解析 bool |
| `TryParseSByte( ReadOnlySpan<char> value, out sbyte result )` | 解析 sbyte |
| `TryParseByte( ReadOnlySpan<char> value, out byte result )` | 解析 byte |
| `TryParseInt16( ReadOnlySpan<char> value, out short result )` | 解析 short |
| `TryParseUInt16( ReadOnlySpan<char> value, out ushort result )` | 解析 ushort |
| `TryParseInt32( ReadOnlySpan<char> value, out int result )` | 解析 int |
| `TryParseUInt32( ReadOnlySpan<char> value, out uint result )` | 解析 uint |
| `TryParseInt64( ReadOnlySpan<char> value, out long result )` | 解析 long |
| `TryParseUInt64( ReadOnlySpan<char> value, out ulong result )` | 解析 ulong |
| `TryParseSingle( ReadOnlySpan<char> value, out float result )` | 解析 float |
| `TryParseDouble( ReadOnlySpan<char> value, out double result )` | 解析 double |
| `TryParseDecimal( ReadOnlySpan<char> value, out decimal result )` | 解析 decimal |
| `TryParseChar( ReadOnlySpan<char> value, out char result )` | 解析 char |
| `TryParseDateTime( ReadOnlySpan<char> value, out DateTime result )` | 解析 DateTime |
| `TryParseDateTimeOffset( ReadOnlySpan<char> value, out DateTimeOffset result )` | 解析 DateTimeOffset |
| `TryParseDateOnly( ReadOnlySpan<char> value, out DateOnly result )` | 解析 DateOnly |
| `TryParseTimeOnly( ReadOnlySpan<char> value, out TimeOnly result )` | 解析 TimeOnly |
| `TryParseTimeSpan( ReadOnlySpan<char> value, out TimeSpan result )` | 解析 TimeSpan |
| `TryParseGuid( ReadOnlySpan<char> input, out Guid result )` | 解析 Guid |
| `TryParseBytes( ReadOnlySpan<char> value, out byte[] result )` | 解析 byte[] |
| `TryParseString( ReadOnlySpan<char> value, out string result )` | 解析 string |
| `TryParseObject( ReadOnlySpan<char> value, out object result )` | 文本转 object |

##### <a id="charspan-tryparse"></a>TryParse&lt;T&gt;

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**方法签名**

```csharp
public static bool TryParse<T>( ReadOnlySpan<char> input, out T result )
public static bool TryParse<T>( ReadOnlySpan<char> input, bool isClean, out T result )
```

**示例**

string 可隐式转换为 `ReadOnlySpan<char>`,无需显式调用 `AsSpan()`。

```csharp
CharSpanParser.TryParse<int>( "  \"1,234\"  ", out int value ); // true, 1234
CharSpanParser.TryParse<int>( "42", false, out int raw );       // true, 42
```

##### <a id="charspan-tryparsebool"></a>TryParseBool

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**方法签名**

```csharp
public static bool TryParseBool( ReadOnlySpan<char> value, out bool result )
```

**示例**

```csharp
CharSpanParser.TryParseBool( "yes", out bool value ); // true, true
```

##### <a id="charspan-tryparsesbyte"></a>TryParseSByte

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**方法签名**

```csharp
public static bool TryParseSByte( ReadOnlySpan<char> value, out sbyte result )
```

**示例**

```csharp
CharSpanParser.TryParseSByte( "-12", out sbyte value ); // true, -12
```

##### <a id="charspan-tryparsebyte"></a>TryParseByte

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**方法签名**

```csharp
public static bool TryParseByte( ReadOnlySpan<char> value, out byte result )
```

**示例**

```csharp
CharSpanParser.TryParseByte( "255", out byte value ); // true, 255
```

##### <a id="charspan-tryparseint16"></a>TryParseInt16

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**方法签名**

```csharp
public static bool TryParseInt16( ReadOnlySpan<char> value, out short result )
```

**示例**

```csharp
CharSpanParser.TryParseInt16( "-1234", out short value ); // true, -1234
```

##### <a id="charspan-tryparseuint16"></a>TryParseUInt16

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**方法签名**

```csharp
public static bool TryParseUInt16( ReadOnlySpan<char> value, out ushort result )
```

**示例**

```csharp
CharSpanParser.TryParseUInt16( "65535", out ushort value ); // true, 65535
```

##### <a id="charspan-tryparseint32"></a>TryParseInt32

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**方法签名**

```csharp
public static bool TryParseInt32( ReadOnlySpan<char> value, out int result )
```

**示例**

```csharp
CharSpanParser.TryParseInt32( "1,234", out int value ); // true, 1234
```

##### <a id="charspan-tryparseuint32"></a>TryParseUInt32

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**方法签名**

```csharp
public static bool TryParseUInt32( ReadOnlySpan<char> value, out uint result )
```

**示例**

```csharp
CharSpanParser.TryParseUInt32( "4000000000", out uint value ); // true, 4000000000
```

##### <a id="charspan-tryparseint64"></a>TryParseInt64

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**方法签名**

```csharp
public static bool TryParseInt64( ReadOnlySpan<char> value, out long result )
```

**示例**

```csharp
CharSpanParser.TryParseInt64( "-1234567890123", out long value ); // true, -1234567890123
```

##### <a id="charspan-tryparseuint64"></a>TryParseUInt64

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**方法签名**

```csharp
public static bool TryParseUInt64( ReadOnlySpan<char> value, out ulong result )
```

**示例**

```csharp
CharSpanParser.TryParseUInt64( "12345678901234567890", out ulong value ); // true, 12345678901234567890
```

##### <a id="charspan-tryparsesingle"></a>TryParseSingle

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**方法签名**

```csharp
public static bool TryParseSingle( ReadOnlySpan<char> value, out float result )
```

**示例**

```csharp
CharSpanParser.TryParseSingle( "1.5", out float value ); // true, 1.5
```

##### <a id="charspan-tryparsedouble"></a>TryParseDouble

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**方法签名**

```csharp
public static bool TryParseDouble( ReadOnlySpan<char> value, out double result )
```

**示例**

```csharp
CharSpanParser.TryParseDouble( "1,234.5", out double value ); // true, 1234.5
```

##### <a id="charspan-tryparsedecimal"></a>TryParseDecimal

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**方法签名**

```csharp
public static bool TryParseDecimal( ReadOnlySpan<char> value, out decimal result )
```

**示例**

```csharp
CharSpanParser.TryParseDecimal( "1.2300", out decimal value ); // true, 1.2300
```

##### <a id="charspan-tryparsechar"></a>TryParseChar

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**方法签名**

```csharp
public static bool TryParseChar( ReadOnlySpan<char> value, out char result )
```

**示例**

```csharp
CharSpanParser.TryParseChar( "A", out char value ); // true, 'A'
```

##### <a id="charspan-tryparsedatetime"></a>TryParseDateTime

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**方法签名**

```csharp
public static bool TryParseDateTime( ReadOnlySpan<char> value, out DateTime result )
```

**示例**

```csharp
CharSpanParser.TryParseDateTime( "2023-01-15T12:34:56", out DateTime value ); // true
```

##### <a id="charspan-tryparsedatetimeoffset"></a>TryParseDateTimeOffset

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**方法签名**

```csharp
public static bool TryParseDateTimeOffset( ReadOnlySpan<char> value, out DateTimeOffset result )
```

**示例**

```csharp
CharSpanParser.TryParseDateTimeOffset( "2023-01-15T12:34:56+08:00", out DateTimeOffset value ); // true
```

##### <a id="charspan-tryparsedateonly"></a>TryParseDateOnly

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**方法签名**

```csharp
public static bool TryParseDateOnly( ReadOnlySpan<char> value, out DateOnly result )
```

**示例**

```csharp
CharSpanParser.TryParseDateOnly( "2023-01-15", out DateOnly value ); // true
```

##### <a id="charspan-tryparsetimeonly"></a>TryParseTimeOnly

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**方法签名**

```csharp
public static bool TryParseTimeOnly( ReadOnlySpan<char> value, out TimeOnly result )
```

**示例**

```csharp
CharSpanParser.TryParseTimeOnly( "12:34:56", out TimeOnly value ); // true
```

##### <a id="charspan-tryparsetimespan"></a>TryParseTimeSpan

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**方法签名**

```csharp
public static bool TryParseTimeSpan( ReadOnlySpan<char> value, out TimeSpan result )
```

**示例**

```csharp
CharSpanParser.TryParseTimeSpan( "1h30m", out TimeSpan value ); // true, 01:30:00
```

##### <a id="charspan-tryparseguid"></a>TryParseGuid

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**方法签名**

```csharp
public static bool TryParseGuid( ReadOnlySpan<char> input, out Guid result )
```

**示例**

```csharp
CharSpanParser.TryParseGuid( "0f8fad5b-d9cb-469f-a165-70867728950e", out Guid value ); // true
```

##### <a id="charspan-tryparsebytes"></a>TryParseBytes

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**方法签名**

```csharp
public static bool TryParseBytes( ReadOnlySpan<char> value, out byte[] result )
```

**示例**

```csharp
CharSpanParser.TryParseBytes( "abc", out byte[] value ); // true, 61 62 63
```

##### <a id="charspan-tryparsestring"></a>TryParseString

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**方法签名**

```csharp
public static bool TryParseString( ReadOnlySpan<char> value, out string result )
```

**示例**

```csharp
CharSpanParser.TryParseString( "abc", out string value ); // true, "abc"
```

##### <a id="charspan-tryparseobject"></a>TryParseObject

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**方法签名**

```csharp
public static bool TryParseObject( ReadOnlySpan<char> value, out object result )
```

**示例**

```csharp
CharSpanParser.TryParseObject( "42", out object value ); // true, 42(int)
```

#### <a id="charspan-解析规则"></a>解析规则

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

##### 清洗规则

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

`CharSpanParser` 的泛型 `TryParse<T>` 默认先清洗输入,再执行解析;公开的 `TryParseBool` / `TryParseInt32` 等特化方法不清洗。

清洗由 `SpanCleaner.Clean` 完成,只在首字符或末字符属于可清洗字符时执行:

- 去除首尾: 空格、`\t`、`\n`、`\r`、UTF‑8 BOM(`EF BB BF`)或 `U+FEFF`。
- 去除成对引号: `"`、`'`、`` ` ``;只有首尾引号相同且成对时去除。

```csharp
CharSpanParser.TryParse<int>( "  \"42\"  ", out int value ); // true, 42
CharSpanParser.TryParse<int>( "\uFEFF42", out int bom );     // true, 42
CharSpanParser.TryParse<char>( "'A'", out char c );          // true, A
```

**说明**

- 引号只在成对时去除;`"42'` 不会被清洗成 `42`。
- 需要保留原始空白时传 `isClean: false` 关闭清洗。
- `TryParse<T>` 默认清洗,具体解析方法 `TryParseXxx` 不清洗。


##### 数字文本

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


##### 布尔文本

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

接受以下文本,大小写不敏感:

| 文本 | 结果 |
|---|---|
| `1`、`yes`、`true` | `true` |
| `0`、`no`、`false` | `false` |

- 长度必须精确匹配;`01`、`on`、`off`、`t`、`y`、`2` 均返回 `false`。
- 没有数字回退;`"1.0"` 返回 `false`。
- 泛型 `TryParse<T>` 清洗后的首尾空白与引号会被去除;直接调用 `TryParseBool` 不清洗。

```csharp
SafeConvert.TryToBool( "YES", out bool a );  // true, true
SafeConvert.TryToBool( "2", out bool b );    // false, false
SafeConvert.TryToBool( "'0'", out bool c );  // true, false
```


##### 日期时间文本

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
2. 紧凑 8/14 位,无时区,按本地时区解释(`UnspecifiedIsUtc` 打开时按 UTC)。
3. 带偏移 ISO: 19 位日期时间 + `Z`/`z`(20 位)或 `±HH:mm`(25 位)。
4. 无偏移 ISO 19 位,无时区,按本地时区解释(`UnspecifiedIsUtc` 打开时按 UTC)。
5. 纯日期 10 位,无时区,按本地时区解释(`UnspecifiedIsUtc` 打开时按 UTC)。
6. BCL `DateTimeOffset.TryParse`。

- 偏移上限 `±14:00`,`+14:01`、`+15:00`、`+08:60` 直接失败。
- 结构匹配但分量/偏移非法时直接返回 `false`。
- 无时区文本按本地时区解释,`TimeConvert.UnspecifiedIsUtc = true` 时按 UTC;小数秒、非 ISO 格式等 BCL 回退形态同样遵循该开关,带显式偏移的文本不受影响。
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


##### DateOnly 与 TimeOnly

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


##### TimeSpan 文本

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


##### Guid 文本

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

支持 BCL 的 `N`、`D`、`B`、`P`、`X` 格式,以及 `0x` + 32 位十六进制前缀形式。

- 泛型 `TryParse<T>` / `SafeConvert` 会先清洗首尾空白/BOM/引号;直接调用 `TryParseGuid` 不清洗。
- `0x` 前缀按 32 位 `N` 格式解析。
- `ByteSpanParser` 的 UTF‑8 标准格式走 `Utf8Parser` 或 `Guid.TryParse(ReadOnlySpan<byte>)`,零分配。
- 其他格式回退字符解析,`ByteSpanParser` 回退前有 256 字节上限。

```csharp
SafeConvert.TryToGuid( "0f8fad5b-d9cb-469f-a165-70867728950e", out Guid a );
SafeConvert.TryToGuid( "0f8fad5bd9cb469fa16570867728950e", out Guid b );
SafeConvert.TryToGuid( "0x0f8fad5bd9cb469fa16570867728950e", out Guid c );
```


##### char 文本

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**字符入口**

- 泛型 `TryParse<T>` 清洗后长度必须为 1;直接调用 `TryParseChar` 不清洗。长度 2 的代理对不会被识别。
- 空白、空串、多个字符返回 `false`。

**UTF‑8 字节入口**

- 单字节 ASCII 直接转换。
- 2 字节(`C2`‑`DF`)与 3 字节(`E0`‑`EF`)合法序列手写解码。
- 4 字节及以上直接返回 `false`,非 BMP 字符无法解析为 `char`。
- 非法、截断与过长编码回退 `Encoding.UTF8.GetChars`,保留 U+FFFD 替换语义;若解码结果恰好 1 个字符则成功。
- 这意味着某些非法字节可能成功返回 U+FFFD,而不是失败。

```csharp
CharSpanParser.TryParseChar( "A", out char a );                    // A
CharSpanParser.TryParseChar( "中", out char b );                   // 中
ByteSpanParser.TryParseChar( "中"u8, out char c );                 // 中
ByteSpanParser.TryParseChar( new byte[] { 0x80 }, out char d );    // 可能为 U+FFFD
```


##### <a id="stringbyte-与-object"></a>string、byte\[\] 与 object

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**string 目标**

- 字符入口直接复制文本为 `string`;泛型 `TryParse<T>` 会先清洗。
- 字节入口按 UTF‑8 解码,非法序列替换为 U+FFFD。
- 泛型 `TryParse<T>` 对空输入返回 `false`;直接调用 `CharSpanParser.TryParseString` / `ByteSpanParser.TryParseString` 对空输入返回 `string.Empty`。

**byte[] 目标**

- 字符入口: 把文本按 UTF‑8 编码为字节数组;泛型 `TryParse<T>` 会先清洗。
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


### ByteSpanParser

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

功能: 解析 `ReadOnlySpan<byte>` UTF‑8 文本并转换为指定类型,不分配中间字符串。

#### <a id="bytespan-方法"></a>方法

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**API**

| 方法 | 说明 |
|---|---|
| `TryParse<T>( ReadOnlySpan<byte> input, out T result )` | 文本转目标类型,主入口方法 |
| `TryParse<T>( ReadOnlySpan<byte> input, bool isClean, out T result )` | 文本转目标类型,可关闭清洗,主入口方法 |
| `TryParseBool( ReadOnlySpan<byte> value, out bool result )` | 解析 bool |
| `TryParseSByte( ReadOnlySpan<byte> value, out sbyte result )` | 解析 sbyte |
| `TryParseByte( ReadOnlySpan<byte> value, out byte result )` | 解析 byte |
| `TryParseInt16( ReadOnlySpan<byte> value, out short result )` | 解析 short |
| `TryParseUInt16( ReadOnlySpan<byte> value, out ushort result )` | 解析 ushort |
| `TryParseInt32( ReadOnlySpan<byte> value, out int result )` | 解析 int |
| `TryParseUInt32( ReadOnlySpan<byte> value, out uint result )` | 解析 uint |
| `TryParseInt64( ReadOnlySpan<byte> value, out long result )` | 解析 long |
| `TryParseUInt64( ReadOnlySpan<byte> value, out ulong result )` | 解析 ulong |
| `TryParseSingle( ReadOnlySpan<byte> value, out float result )` | 解析 float |
| `TryParseDouble( ReadOnlySpan<byte> value, out double result )` | 解析 double |
| `TryParseDecimal( ReadOnlySpan<byte> value, out decimal result )` | 解析 decimal |
| `TryParseChar( ReadOnlySpan<byte> value, out char result )` | 解析 char |
| `TryParseDateTime( ReadOnlySpan<byte> value, out DateTime result )` | 解析 DateTime |
| `TryParseDateTimeOffset( ReadOnlySpan<byte> value, out DateTimeOffset result )` | 解析 DateTimeOffset |
| `TryParseDateOnly( ReadOnlySpan<byte> value, out DateOnly result )` | 解析 DateOnly |
| `TryParseTimeOnly( ReadOnlySpan<byte> value, out TimeOnly result )` | 解析 TimeOnly |
| `TryParseTimeSpan( ReadOnlySpan<byte> value, out TimeSpan result )` | 解析 TimeSpan |
| `TryParseGuid( ReadOnlySpan<byte> input, out Guid result )` | 解析 Guid |
| `TryParseBytes( ReadOnlySpan<byte> value, out byte[] result )` | 解析 byte[] |
| `TryParseString( ReadOnlySpan<byte> value, out string result )` | 解析 string |
| `TryParseObject( ReadOnlySpan<byte> value, out object result )` | 文本转 object |

##### <a id="bytespan-tryparse"></a>TryParse&lt;T&gt;

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**方法签名**

```csharp
public static bool TryParse<T>( ReadOnlySpan<byte> input, out T result )
public static bool TryParse<T>( ReadOnlySpan<byte> input, bool isClean, out T result )
```

**示例**

```csharp
ByteSpanParser.TryParse<int>( " 42 "u8, out int value );  // true, 42
ByteSpanParser.TryParse<int>( "42"u8, false, out int raw ); // true, 42
```

##### <a id="bytespan-tryparsebool"></a>TryParseBool

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**方法签名**

```csharp
public static bool TryParseBool( ReadOnlySpan<byte> value, out bool result )
```

**示例**

```csharp
ByteSpanParser.TryParseBool( "yes"u8, out bool value ); // true, true
```

##### <a id="bytespan-tryparsesbyte"></a>TryParseSByte

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**方法签名**

```csharp
public static bool TryParseSByte( ReadOnlySpan<byte> value, out sbyte result )
```

**示例**

```csharp
ByteSpanParser.TryParseSByte( "-12"u8, out sbyte value ); // true, -12
```

##### <a id="bytespan-tryparsebyte"></a>TryParseByte

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**方法签名**

```csharp
public static bool TryParseByte( ReadOnlySpan<byte> value, out byte result )
```

**示例**

```csharp
ByteSpanParser.TryParseByte( "255"u8, out byte value ); // true, 255
```

##### <a id="bytespan-tryparseint16"></a>TryParseInt16

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**方法签名**

```csharp
public static bool TryParseInt16( ReadOnlySpan<byte> value, out short result )
```

**示例**

```csharp
ByteSpanParser.TryParseInt16( "-1234"u8, out short value ); // true, -1234
```

##### <a id="bytespan-tryparseuint16"></a>TryParseUInt16

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**方法签名**

```csharp
public static bool TryParseUInt16( ReadOnlySpan<byte> value, out ushort result )
```

**示例**

```csharp
ByteSpanParser.TryParseUInt16( "65535"u8, out ushort value ); // true, 65535
```

##### <a id="bytespan-tryparseint32"></a>TryParseInt32

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**方法签名**

```csharp
public static bool TryParseInt32( ReadOnlySpan<byte> value, out int result )
```

**示例**

```csharp
ByteSpanParser.TryParseInt32( "1,234"u8, out int value ); // true, 1234
```

##### <a id="bytespan-tryparseuint32"></a>TryParseUInt32

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**方法签名**

```csharp
public static bool TryParseUInt32( ReadOnlySpan<byte> value, out uint result )
```

**示例**

```csharp
ByteSpanParser.TryParseUInt32( "4000000000"u8, out uint value ); // true, 4000000000
```

##### <a id="bytespan-tryparseint64"></a>TryParseInt64

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**方法签名**

```csharp
public static bool TryParseInt64( ReadOnlySpan<byte> value, out long result )
```

**示例**

```csharp
ByteSpanParser.TryParseInt64( "-1234567890123"u8, out long value ); // true, -1234567890123
```

##### <a id="bytespan-tryparseuint64"></a>TryParseUInt64

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**方法签名**

```csharp
public static bool TryParseUInt64( ReadOnlySpan<byte> value, out ulong result )
```

**示例**

```csharp
ByteSpanParser.TryParseUInt64( "12345678901234567890"u8, out ulong value ); // true, 12345678901234567890
```

##### <a id="bytespan-tryparsesingle"></a>TryParseSingle

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**方法签名**

```csharp
public static bool TryParseSingle( ReadOnlySpan<byte> value, out float result )
```

**示例**

```csharp
ByteSpanParser.TryParseSingle( "1.5"u8, out float value ); // true, 1.5
```

##### <a id="bytespan-tryparsedouble"></a>TryParseDouble

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**方法签名**

```csharp
public static bool TryParseDouble( ReadOnlySpan<byte> value, out double result )
```

**示例**

```csharp
ByteSpanParser.TryParseDouble( "1,234.5"u8, out double value ); // true, 1234.5
```

##### <a id="bytespan-tryparsedecimal"></a>TryParseDecimal

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**方法签名**

```csharp
public static bool TryParseDecimal( ReadOnlySpan<byte> value, out decimal result )
```

**示例**

```csharp
ByteSpanParser.TryParseDecimal( "1.2300"u8, out decimal value ); // true, 1.2300
```

##### <a id="bytespan-tryparsechar"></a>TryParseChar

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**方法签名**

```csharp
public static bool TryParseChar( ReadOnlySpan<byte> value, out char result )
```

**示例**

```csharp
ByteSpanParser.TryParseChar( "A"u8, out char value ); // true, 'A'
```

##### <a id="bytespan-tryparsedatetime"></a>TryParseDateTime

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**方法签名**

```csharp
public static bool TryParseDateTime( ReadOnlySpan<byte> value, out DateTime result )
```

**示例**

```csharp
ByteSpanParser.TryParseDateTime( "2023-01-15T12:34:56"u8, out DateTime value ); // true
```

##### <a id="bytespan-tryparsedatetimeoffset"></a>TryParseDateTimeOffset

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**方法签名**

```csharp
public static bool TryParseDateTimeOffset( ReadOnlySpan<byte> value, out DateTimeOffset result )
```

**示例**

```csharp
ByteSpanParser.TryParseDateTimeOffset( "2023-01-15T12:34:56+08:00"u8, out DateTimeOffset value ); // true
```

##### <a id="bytespan-tryparsedateonly"></a>TryParseDateOnly

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**方法签名**

```csharp
public static bool TryParseDateOnly( ReadOnlySpan<byte> value, out DateOnly result )
```

**示例**

```csharp
ByteSpanParser.TryParseDateOnly( "2023-01-15"u8, out DateOnly value ); // true
```

##### <a id="bytespan-tryparsetimeonly"></a>TryParseTimeOnly

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**方法签名**

```csharp
public static bool TryParseTimeOnly( ReadOnlySpan<byte> value, out TimeOnly result )
```

**示例**

```csharp
ByteSpanParser.TryParseTimeOnly( "12:34:56"u8, out TimeOnly value ); // true
```

##### <a id="bytespan-tryparsetimespan"></a>TryParseTimeSpan

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**方法签名**

```csharp
public static bool TryParseTimeSpan( ReadOnlySpan<byte> value, out TimeSpan result )
```

**示例**

```csharp
ByteSpanParser.TryParseTimeSpan( "1h30m"u8, out TimeSpan value ); // true, 01:30:00
```

##### <a id="bytespan-tryparseguid"></a>TryParseGuid

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**方法签名**

```csharp
public static bool TryParseGuid( ReadOnlySpan<byte> input, out Guid result )
```

**示例**

```csharp
ByteSpanParser.TryParseGuid( "0f8fad5b-d9cb-469f-a165-70867728950e"u8, out Guid value ); // true
```

##### <a id="bytespan-tryparsebytes"></a>TryParseBytes

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**方法签名**

```csharp
public static bool TryParseBytes( ReadOnlySpan<byte> value, out byte[] result )
```

**示例**

```csharp
ByteSpanParser.TryParseBytes( "abc"u8, out byte[] value ); // true, 61 62 63
```

##### <a id="bytespan-tryparsestring"></a>TryParseString

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**方法签名**

```csharp
public static bool TryParseString( ReadOnlySpan<byte> value, out string result )
```

**示例**

```csharp
ByteSpanParser.TryParseString( "hello"u8, out string value ); // true, "hello"
```

##### <a id="bytespan-tryparseobject"></a>TryParseObject

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**方法签名**

```csharp
public static bool TryParseObject( ReadOnlySpan<byte> value, out object result )
```

**示例**

```csharp
ByteSpanParser.TryParseObject( "42"u8, out object value ); // true, 42(int)
```

#### <a id="bytespan-解析规则"></a>解析规则

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

##### <a id="bytespan-清洗规则"></a>清洗规则

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

`ByteSpanParser` 的泛型 `TryParse<T>` 默认先清洗输入,再执行解析;公开的 `TryParseBool` / `TryParseDateTime` 等特化方法不清洗。

清洗由 `SpanCleaner.Clean` 完成,只在首字节或末字节属于可清洗字节时执行:

- 去除首尾: 空格、`\t`、`\n`、`\r`、UTF‑8 BOM(`EF BB BF`)。
- 去除成对引号: `"`、`'`、`` ` ``;只有首尾字节相同且成对时去除。

```csharp
ByteSpanParser.TryParse<int>( "  \"42\"  "u8, out int value ); // true, 42
ByteSpanParser.TryParse<int>( "\uFEFF42"u8, out int bom );     // true, 42
ByteSpanParser.TryParse<char>( "'A'"u8, out char c );          // true, A
```

**说明**

- 引号只在成对时去除;`"42'` 不会被清洗成 `42`。
- 需要保留原始空白时传 `isClean: false` 关闭清洗。
- `TryParse<T>` 默认清洗,具体解析方法 `TryParseXxx` 不清洗。


##### <a id="bytespan-数字文本"></a>数字文本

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

1. 自研快路径(状态机或 AsciiNumberParser)。
2. 千分位分组路径。
3. `0x` 十六进制路径。
4. BCL `TryParse`。
5. 唯一小数点截断后的 BCL 解析。

失败与溢出的快路径结果为 `Invalid`/`Overflow` 时直接返回;千分位等不确定形态继续回退 BCL。

```csharp
ByteSpanParser.TryParseInt32( "1,234.56"u8, out int a );    // true, 1234
ByteSpanParser.TryParseInt32( "0x10"u8, out int b );        // true, 16
ByteSpanParser.TryParseInt32( "-12.9"u8, out int c );       // true, -12
ByteSpanParser.TryParseInt32( "0xFFFFFFFF"u8, out int d );  // true, -1(补码)
ByteSpanParser.TryParseInt32( "1.2.3"u8, out int e );       // false
```

**浮点**

- 简单十进制走自研快路径: 可选符号、整数位、小数点、小数位、整数部分千分位。
- `double` 快路径要求小数位 ≤22 且尾数 ≤`2^53`;`float` 要求小数位 ≤10 且尾数 ≤`2^24`。
- 纯整数直接转换,不先拼小数。
- 指数、`NaN`、`Infinity`、超长尾数、多小数点、非法字符回退 BCL `Float | AllowThousands`。
- `-0` 保留负零。

```csharp
ByteSpanParser.TryParseDouble( "1,234.5"u8, out double a ); // true, 1234.5
ByteSpanParser.TryParseDouble( "1.25E+3"u8, out double b ); // true, 1250
```

**decimal**

- 尾数先累加到 `ulong`,超过 `10^18` 后升级到 `UInt128`,上限 `2^96-1`。
- 小数位 ≤28;尾数溢出且已有小数位时回退 BCL,可能被舍入救回。
- 纯整数超上限、重复小数点、逗号位置非法、非法字符直接失败。
- 不支持指数,`1e5` 返回 `false`。
- 保留输入 scale,`0.0000` 的 scale 为 4。

```csharp
ByteSpanParser.TryParseDecimal( "0.0000"u8, out decimal a ); // true, 0.0000
ByteSpanParser.TryParseDecimal( "1.2300"u8, out decimal b ); // true, 1.2300
ByteSpanParser.TryParseDecimal( "1e5"u8, out decimal c );     // false
```


##### <a id="bytespan-布尔文本"></a>布尔文本

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

接受以下文本,大小写不敏感:

| 文本 | 结果 |
|---|---|
| `1`、`yes`、`true` | `true` |
| `0`、`no`、`false` | `false` |

- 长度必须精确匹配;`01`、`on`、`off`、`t`、`y`、`2` 均返回 `false`。
- 没有数字回退;`"1.0"` 返回 `false`。
- `TryParseBool` 不清洗输入;带首尾空白或引号的字节需用泛型 `TryParse<T>`。

```csharp
ByteSpanParser.TryParseBool( "YES"u8, out bool a );  // true, true
ByteSpanParser.TryParseBool( "2"u8, out bool b );    // false, false
ByteSpanParser.TryParse<bool>( "'0'"u8, out bool c );      // true, false
```


##### <a id="bytespan-日期时间文本"></a>日期时间文本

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
ByteSpanParser.TryParseDateTime( "2023-01-15 12:34:56"u8, out DateTime a );
ByteSpanParser.TryParseDateTime( "20230115123456"u8, out DateTime b );
ByteSpanParser.TryParseDateTime( "1673757296"u8, out DateTime c ); // Unix 秒
```

**DateTimeOffset**

解析顺序:

1. Unix 时间戳。
2. 紧凑 8/14 位,无时区,按本地时区解释(`UnspecifiedIsUtc` 打开时按 UTC)。
3. 带偏移 ISO: 19 位日期时间 + `Z`/`z`(20 位)或 `±HH:mm`(25 位)。
4. 无偏移 ISO 19 位,无时区,按本地时区解释(`UnspecifiedIsUtc` 打开时按 UTC)。
5. 纯日期 10 位,无时区,按本地时区解释(`UnspecifiedIsUtc` 打开时按 UTC)。
6. BCL `DateTimeOffset.TryParse`。

- 偏移上限 `±14:00`,`+14:01`、`+15:00`、`+08:60` 直接失败。
- 结构匹配但分量/偏移非法时直接返回 `false`。
- 无时区文本按本地时区解释,`TimeConvert.UnspecifiedIsUtc = true` 时按 UTC;小数秒、非 ISO 格式等 BCL 回退形态同样遵循该开关,带显式偏移的文本不受影响。
- 默认把结果归一化到本地时区;`TimeConvert.IsUseUtc = true` 时统一为 UTC。
- BCL 回退上限为 256 字节。

```csharp
ByteSpanParser.TryParseDateTimeOffset( "2023-01-15T12:34:56+08:00"u8, out DateTimeOffset a );
ByteSpanParser.TryParseDateTimeOffset( "2023-01-15T12:34:56Z"u8, out DateTimeOffset b );
```

```text
a = 2023-01-15 12:34:56 +08:00
b = 2023-01-15 20:34:56 +08:00   // 默认本地时区为 GMT+8
```


##### <a id="bytespan-dateonly-与-timeonly"></a>DateOnly 与 TimeOnly

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**DateOnly**

- 8/14 位紧凑格式: 14 位同时校验时间分量,只取日期部分。
- 10 位 ISO 日期: `yyyy-MM-dd`、`yyyy/MM/dd`。
- 19 位 `yyyy-MM-ddTHH:mm:ss` / `t` 分隔: 只取日期部分。
- 19 位空格分隔的日期时间与 BCL 一致返回 `false`。
- 结构匹配但分量非法时直接返回 `false`。
- 其他格式回退 BCL `DateOnly.TryParse`。

```csharp
ByteSpanParser.TryParseDateOnly( "2023-01-15"u8, out DateOnly a );
ByteSpanParser.TryParseDateOnly( "20230115"u8, out DateOnly b );
ByteSpanParser.TryParseDateOnly( "2023-01-15T12:34:56"u8, out DateOnly c );
```

**TimeOnly**

- 19 位 ISO 日期时间: 取时间部分。
- `H:mm`、`H:mm:ss`、`H:mm:ss.f...`: 1‑2 位时分秒,1‑7 位小数秒。
- 8 位及以上小数秒回退 BCL,由其完成四舍五入。
- `12:34.` 接受为 0 小数秒;`12:30.5`(无秒)回退 BCL。
- 分量越界(如 `24:00:00`)直接返回 `false`。
- AM/PM 与其他格式回退 BCL `TimeOnly.TryParse`。

```csharp
ByteSpanParser.TryParseTimeOnly( "12:30"u8, out TimeOnly a );
ByteSpanParser.TryParseTimeOnly( "12:34:56.123"u8, out TimeOnly b );
ByteSpanParser.TryParseTimeOnly( "2023-01-15T12:34:56"u8, out TimeOnly c );
```


##### <a id="bytespan-timespan-文本"></a>TimeSpan 文本

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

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

转码/标准回退上限为 4096 字节;全 ASCII 且无小数点的整数时长走字节直解,不受该上限影响。

```csharp
ByteSpanParser.TryParseTimeSpan( "1h30m"u8, out TimeSpan a );      // true, 01:30:00
ByteSpanParser.TryParseTimeSpan( "1.5h"u8, out TimeSpan b );       // true, 01:30:00
ByteSpanParser.TryParseTimeSpan( "-1h30m10s"u8, out TimeSpan c );  // true, -01:30:10
ByteSpanParser.TryParseTimeSpan( "1:30"u8, out TimeSpan d );       // true, 01:30:00
ByteSpanParser.TryParseTimeSpan( "1,5h"u8, out TimeSpan e );       // false(逗号不是小数点)
```


##### <a id="bytespan-guid-文本"></a>Guid 文本

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

支持 BCL 的 `N`、`D`、`B`、`P`、`X` 格式,以及 `0x` + 32 位十六进制前缀形式。

- UTF‑8 标准格式走 `Utf8Parser` 或 `Guid.TryParse(ReadOnlySpan<byte>)`,零分配。
- `0x` 前缀按 32 位 `N` 格式解析。
- 其他格式回退字符解析,回退前有 256 字节上限。

```csharp
ByteSpanParser.TryParseGuid( "0f8fad5b-d9cb-469f-a165-70867728950e"u8, out Guid a );
ByteSpanParser.TryParseGuid( "0f8fad5bd9cb469fa16570867728950e"u8, out Guid b );
ByteSpanParser.TryParseGuid( "0x0f8fad5bd9cb469fa16570867728950e"u8, out Guid c );
```


##### <a id="bytespan-char-文本"></a>char 文本

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

- 单字节 ASCII 直接转换。
- 2 字节(`C2`‑`DF`)与 3 字节(`E0`‑`EF`)合法序列手写解码。
- 4 字节及以上直接返回 `false`,非 BMP 字符无法解析为 `char`。
- 非法、截断与过长编码回退 `Encoding.UTF8.GetChars`,保留 U+FFFD 替换语义;若解码结果恰好 1 个字符则成功。
- 这意味着某些非法字节可能成功返回 U+FFFD,而不是失败。

```csharp
ByteSpanParser.TryParseChar( "A"u8, out char a );                    // A
ByteSpanParser.TryParseChar( "中"u8, out char b );                   // 中
ByteSpanParser.TryParseChar( new byte[] { 0x80 }, out char c );      // 可能为 U+FFFD
```


##### <a id="bytespan-stringbyte-与-object"></a>string、byte\[\] 与 object

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**string 目标**

- 按 UTF‑8 解码,非法序列替换为 U+FFFD。
- 泛型 `TryParse<T>` 对空输入返回 `false`;直接调用 `TryParseString` 对空字节返回 `string.Empty`。

**byte[] 目标**

- 原样复制输入字节。
- 不是十六进制解析;`"0AFF"u8` 得到 ASCII 字节 `30 41 46 46`。
- 十六进制请使用 `BufferConvert.ToBytesFromHex` / `TryToBytesFromHex` / `ToBytesAuto`。

**object 推断**

`ByteSpanParser.TryParse<object>` / `TryParseObject` 的推断顺序:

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

```csharp
ByteSpanParser.TryParseObject( "true"u8, out object c ); // true, true(bool)
```


### EnumParser

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

EnumParser 是一个枚举解析器,由源生成器在编译期生成解析器。

功能:

- 通过枚举文本、枚举值解析枚举实例
- 通过枚举文本、枚举实例解析枚举值
- 判断枚举值是否已定义
- 读取枚举数值与描述
- 获取全部成员信息

**API**

| 方法 | 说明 |
|---|---|
| `TryParse<TEnum>( ReadOnlySpan<byte> input, out TEnum result )` | 枚举文本、枚举值转枚举实例 |
| `TryParseFromObject<TEnum>( object input, out TEnum result )` | 装箱文本、整数或枚举实例转枚举实例 |
| `IsDefined<TEnum>( int input )` | 判断枚举值是否定义 |
| `TryGetNumericValue<TEnum>( TEnum input, out Int128 value )` | 读取枚举实例的 Int128 数值 |
| `TryGetValue<TEnum>( TEnum input, out int value )` | 读取枚举实例的 int 数值 |
| `TryGetDescription<TEnum>( TEnum input, out string description )` | 读取枚举实例的描述 |
| `GetItems<TEnum>(  )` | 获取全部枚举成员的名称、数值与描述 |

#### <a id="enum-方法"></a>方法

##### TryParse

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**方法签名**

```csharp
public static bool TryParse<TEnum>( ReadOnlySpan<byte> input, out TEnum result )
public static bool TryParse<TEnum>( ReadOnlySpan<byte> input, bool isClean, out TEnum result )
public static bool TryParse<TEnum>( ReadOnlySpan<char> value, out TEnum result )
public static bool TryParse<TEnum>( ReadOnlySpan<char> value, bool isClean, out TEnum result )
public static bool TryParse<TEnum>( int value, out TEnum result )
public static bool TryParse<TInput, TEnum>( TInput input, out TEnum result )
```

**示例**

```csharp
public enum Color { Red = 1, Green = 2 }

EnumParser.TryParse<Color>( "green", out Color a );    // true, Green
EnumParser.TryParse<Color>( " green ", out Color b );  // true, Green,清理首尾空白
EnumParser.TryParse<Color>( "2", out Color c );        // true, Green,按数值解析
EnumParser.TryParse<Color>( "2"u8, out Color d );      // true, Green,UTF-8 字节
EnumParser.TryParse<Color>( 2, out Color e );          // true, Green
EnumParser.TryParse<int, Color>( 2, out Color f );     // true, Green
```

**说明**

- `isClean` 默认 `true`,解析前清理首尾空白与引号;传 `false` 时按原始输入解析。
- 文本入口按成员名或数值解析,Flags 枚举还支持逗号组合。
- 未定义的值返回 `false`,`result` 为默认值;字节入口输入超过 64 KB 时直接返回 `false`。


##### TryParseFromObject

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**方法签名**

```csharp
public static bool TryParseFromObject<TEnum>( object input, out TEnum result )
```

**示例**

```csharp
public enum Color { Red = 1, Green = 2 }

EnumParser.TryParseFromObject<Color>( (object)"green", out Color a ); // true, Green
EnumParser.TryParseFromObject<Color>( (object)2, out Color b );       // true, Green
EnumParser.TryParseFromObject<Color>( Color.Green, out Color c );     // true, Green
EnumParser.TryParseFromObject<Color>( null, out Color d );            // false
```

**说明**

- 装箱输入可以是枚举名称、整数或同类型枚举实例。
- `null`、其它枚举类型、非数值类型与未定义值均返回 `false`。


##### IsDefined

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**方法签名**

```csharp
public static bool IsDefined<TEnum>( int input )
public static bool IsDefined<TEnum>( ReadOnlySpan<char> input )
public static bool IsDefined<TEnum>( ReadOnlySpan<byte> input )
```

**示例**

```csharp
public enum Color { Red = 1, Green = 2 }

EnumParser.IsDefined<Color>( 2 );       // true
EnumParser.IsDefined<Color>( "green" ); // true,忽略大小写
EnumParser.IsDefined<Color>( "3" );     // false,未定义值
EnumParser.IsDefined<Color>( "2"u8 );   // true,UTF-8 字节
```

**说明**

- 文本入口支持成员名或数值,解析前清理首尾空白与引号。
- Flags 组合值按掩码子集校验,未声明的位返回 `false`。


##### TryGetNumericValue

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**方法签名**

```csharp
public static bool TryGetNumericValue<TEnum>( TEnum input, out Int128 value )
public static bool TryGetNumericValue<TEnum>( string input, out Int128 value )
public static bool TryGetNumericValue<TEnum>( object input, out Int128 value )
public static bool TryGetNumericValue( Type enumType, object input, out Int128 value )
```

**示例**

```csharp
public enum Color { Red = 1, Green = 2 }

EnumParser.TryGetNumericValue( Color.Green, out Int128 a );          // true, 2
EnumParser.TryGetNumericValue<Color>( "green", out Int128 b );       // true, 2
EnumParser.TryGetNumericValue<Color>( " Green ", out Int128 c );     // true, 2,清理空白
EnumParser.TryGetNumericValue( typeof( Color ), "2", out Int128 d ); // true, 2
```

**说明**

- 以 `Int128` 返回,可容纳 `ulong` 等宽底层类型的完整数值。
- 枚举实例重载直接取值,不校验是否已定义;文本与数值重载只接受已定义值。
- `Type` 重载依赖解析器目录中已注册的解析器。


##### TryGetValue

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**方法签名**

```csharp
public static bool TryGetValue<TEnum>( TEnum input, out int value )
public static bool TryGetValue<TEnum>( string input, out int value )
public static bool TryGetValue<TEnum>( object input, out int value )
public static bool TryGetValue( Type enumType, object input, out int value )
```

**示例**

```csharp
public enum Color { Red = 1, Green = 2 }

EnumParser.TryGetValue( Color.Green, out int a );              // true, 2
EnumParser.TryGetValue<Color>( " green ", out int b );         // true, 2
EnumParser.TryGetValue<Color>( (object)2, out int c );         // true, 2
EnumParser.TryGetValue( typeof( Color ), "green", out int d ); // true, 2
```

**说明**

- 以 `int` 返回,数值超出 `int` 范围时返回 `false`。
- 枚举实例重载直接取值,不校验是否已定义。
- `Type` 重载依赖解析器目录中已注册的解析器。


##### TryGetDescription

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**方法签名**

```csharp
public static bool TryGetDescription<TEnum>( TEnum input, out string description )
public static bool TryGetDescription<TEnum>( int value, out string description )
public static bool TryGetDescription<TEnum>( string input, out string description )
public static bool TryGetDescription<TEnum>( object input, out string description )
public static bool TryGetDescription( Type enumType, object input, out string description )
```

**示例**

```csharp
public enum Status {
    [Description( "新建" )] New = 1,
    [Description( "已关闭" )] Closed = 20
}

EnumParser.TryGetDescription( Status.New, out string a );          // true, "新建"
EnumParser.TryGetDescription<Status>( "Closed", out string b );    // true, "已关闭"
EnumParser.TryGetDescription( typeof( Status ), 1, out string c ); // true, "新建"
```

**说明**

- 描述来自 `DescriptionAttribute` 的构造函数参数,未声明时回退成员名。
- 同值别名只保留第一个声明成员的描述;Flags 组合值没有描述,返回 `false`。
- `Type` 重载依赖解析器目录中已注册的解析器。


##### GetItems

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**方法签名**

```csharp
public static IReadOnlyList<EnumItem> GetItems<TEnum>()
```

**示例**

```csharp
public enum Status {
    [Description( "新建" )] New = 1,
    [Description( "已关闭" )] Closed = 20
}

foreach( EnumItem item in EnumParser.GetItems<Status>() )
    Console.WriteLine( $"{item.Name}:{item.Value}:{item.Description}" );
// New:1:新建
// Closed:20:已关闭
```

**说明**

`EnumItem` 包含:

| 成员 | 类型 | 含义 |
|---|---|---|
| `Name` | `string` | 成员名 |
| `Value` | `Int128` | 成员值 |
| `Description` | `string` | 描述,未声明时为成员名 |

- 返回静态数组,按声明顺序排列,同值别名只保留第一个。
- 调用不分配,可直接遍历或缓存引用。

#### 特性

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

枚举支持以下特性。

| 特性 | 作用目标 | 功能 |
|---|---|---|
| `[EnumParse]` | 方法 | 标记枚举解析入口,让源生成器收集调用点传入的枚举类型 |
| `[IgnoreEnumResolver]` | 程序集 | 排除指定枚举,不为它生成解析器 |

##### EnumParseAttribute

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

当自定义泛型方法解析枚举时需要标注该特性。

**示例**

```csharp
public static class EnumHelper {
    [EnumParse]
    public static bool Parse<TEnum>( string text, out TEnum result ) {
        return EnumParser.TryParse<TEnum>( text, out result );
    }
}

// 调用点的 ExternalStatus 来自第三方库,会被源生成器收集并生成解析器
EnumHelper.Parse<ExternalStatus>( "Active", out _ );
```

**说明**

- 只能标注带类型参数的方法。
- 未标注的自定义方法,调用点传入的枚举不会被收集,解析返回 `false`。

##### IgnoreEnumResolverAttribute

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

不需要解析的枚举,在程序集级声明排除。被排除的枚举不生成解析器,解析时返回 `false`。

**示例**

```csharp
// 按类型排除
[assembly: IgnoreEnumResolver( typeof( InternalState ) )]

// 按类型全名排除
[assembly: IgnoreEnumResolver( FullName = "ThirdParty.Legacy.*" )]

// 按所属程序集名排除
[assembly: IgnoreEnumResolver( AssemblyName = "ThirdParty.Legacy.*" )]
```

**说明**

- `FullName` 与 `AssemblyName` 支持 `*` 通配符;三种方式可声明多条,命中任一即排除。
- 只影响当前程序集,引用程序集上的声明不生效。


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


### TimeConvert

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

功能: 时间归一化,统一处理 UTC 与本地时间。

**API**

| 方法 | 说明 |
|---|---|
| `IsUseUtc { get; set; }` | 是否使用 UTC,默认 `false` |
| `UnspecifiedIsUtc { get; set; }` | 未指定时区日期是否按 UTC 解释,默认 `false` |
| `Normalize( DateTime? date )` | 归一化时间 |
| `GetTimeFromUnixTimeMilliseconds( long milliseconds )` | Unix 毫秒转时间 |
| `GetTimeFromUnixTimeSeconds( long seconds )` | Unix 秒转时间 |

#### <a id="timeconvert-isuseutc"></a>IsUseUtc

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**功能**: 控制全局归一化与时间戳解析的时区语义。

**方法签名**

```csharp
public static bool IsUseUtc { get; set; }
```

**示例**

```csharp
TimeConvert.IsUseUtc = true; // 全局改用 UTC
```

**说明**

- 影响 `Normalize` 与全部时间族转换入口(文本解析、`SafeConvert.TryToDateTime` / `TryToDateTimeOffset` / `TryToDateOnly` / `TryToTimeOnly`、Unix 时间戳及 `BufferConvert` 日期时间读写)的结果。
- 需要固定语义时在启动阶段设置。

#### <a id="timeconvert-unspecifiedisutc"></a>UnspecifiedIsUtc

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**功能**: 控制 `Kind == Unspecified` 的日期是否按 UTC 解释。

**方法签名**

```csharp
public static bool UnspecifiedIsUtc { get; set; }
```

**示例**

```csharp
TimeConvert.IsUseUtc = true;
TimeConvert.UnspecifiedIsUtc = true; // 无时区数据一律当 UTC,不做时区换算
```

**说明**

- 默认 `false`,即未指定时区的日期按本地时间解释。
- 适用于「存储与传输一律 UTC」的系统: 无时区数据本就是 UTC,不应再换算。
- 同时作用于 `DateTime` 与 `DateTimeOffset` 的文本解析,快路径与 BCL 回退形态(如小数秒、非 ISO 格式)一视同仁;带显式偏移的文本(如 `2023-01-15T12:34:56+08:00`)不受影响。
- `SafeConvert` 的 `DateTime` / `DateTimeOffset` / `DateOnly` / `TimeOnly` 转换与 `BufferConvert` 日期时间写入同样跟随该开关;`Kind` 为 `Utc` / `Local` 的值不受影响,所有转换入口的输出统一按 `IsUseUtc` 归一化。
- 传入 `TimeConvertOptions` 时整体覆盖全局值,未设置的字段按 `false` 处理。

#### <a id="timeconvert-normalize"></a>Normalize

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**功能**: 把 `DateTime` / `DateTimeOffset` 统一到本地时间或 UTC。

**方法签名**

```csharp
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

- `UnspecifiedIsUtc` 只对 `Kind == Unspecified` 生效;全局 `TimeConvert.UnspecifiedIsUtc` 提供默认值,传入 options 时整体覆盖,未设置的字段按 `false` 处理。
- `Normalize` 是纯函数,不修改输入;返回新的 `DateTime`/`DateTimeOffset`;`DateTime.MinValue` 与普通值走同一规则,返回值 `Kind` 始终为目标时区。
- 夏令时边界沿用系统默认语义,不抛异常: 歧义时刻(时钟回拨,同一墙上时间出现两次)取标准时偏移,无效时刻(时钟前拨,墙上时间不存在)按标准时偏移解释。转换在本地时区换算越界时钳制到 `DateTime.MinValue`/`MaxValue`。
- 所有时间族转换入口(文本解析、`SafeConvert.TryToDateTime`、`TryToDateTimeOffset`、`TryToDateOnly`、`TryToTimeOnly`、Unix 时间戳及 `BufferConvert` 日期时间读写)统一按上述规则归一化。


#### <a id="timeconvert-gettimefromunixtimemilliseconds"></a>GetTimeFromUnixTimeMilliseconds

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**功能**: Unix 毫秒时间戳转日期。

**方法签名**

```csharp
public static DateTime GetTimeFromUnixTimeMilliseconds( long milliseconds )
```

**示例**

```csharp
DateTime value = TimeConvert.GetTimeFromUnixTimeMilliseconds( 1673757296000 );
```

**说明**

- 超出 `DateTime` 可表示范围时返回 `default(DateTime)`(即 `DateTime.MinValue`)。
- `IsUseUtc` 为 `true` 时返回 `UtcDateTime`,否则返回 `LocalDateTime`。

#### <a id="timeconvert-gettimefromunixtimeseconds"></a>GetTimeFromUnixTimeSeconds

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

**功能**: Unix 秒时间戳转日期。

**方法签名**

```csharp
public static DateTime GetTimeFromUnixTimeSeconds( long seconds )
```

**示例**

```csharp
DateTime value = TimeConvert.GetTimeFromUnixTimeSeconds( 1673757296 );
```

**说明**

- 超出 `DateTime` 可表示范围时返回 `default(DateTime)`(即 `DateTime.MinValue`)。
- `IsUseUtc` 为 `true` 时返回 `UtcDateTime`,否则返回 `LocalDateTime`。
- 文本解析中的 Unix 时间戳常见形态为 10 位秒、11‑13 位毫秒;其余长度或数值继续按其他格式解析。
- 数值入口 `TryToDateTime( long )` 先按 Unix 时间戳判断,失败后把值当作 ticks;`0` 会得到 `DateTime.MinValue`。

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
| `double` | `abc` | 9.37 ns | 1,220.71 ns / 480 B | 2.24 ns | 2.13 ns |
| `decimal` | `12345` | 22.35 ns | 25.36 ns | 9.87 ns | 11.19 ns |
| `decimal` | `79228162514264337593543950335` | 75.23 ns | 85.00 ns | 37.18 ns | 36.30 ns |
| `decimal` | `79228162514264337593543950336` | 57.21 ns | 1,481.82 ns / 488 B | 23.89 ns | 23.89 ns |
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
| `DateTimeOffset` | `2023-99-99` | 37.28 ns | — | 8.61 ns | 7.58 ns |
| `DateOnly` | `2023-01-15` | 55.68 ns | — | 6.46 ns | 7.96 ns |
| `DateOnly` | `20230115` | 17.92 ns | — | 7.55 ns | 8.51 ns |
| `DateOnly` | `2023-99-99` | 35.76 ns | — | 6.39 ns | 6.29 ns |
| `DateOnly` | `Jan 15, 2023` | 96.50 ns | — | 97.95 ns | 110.47 ns |
| `TimeOnly` | `12:34:56` | 55.82 ns | — | 3.04 ns | 4.20 ns |
| `TimeOnly` | `12:34` | 45.77 ns | — | 3.58 ns | 4.80 ns |
| `TimeOnly` | `2023-01-15T12:34:56` | 50.28 ns | — | 6.19 ns | 6.98 ns |
| `TimeOnly` | `12:34:56 PM` | 73.26 ns | — | 81.24 ns | 81.19 ns |
| `TimeOnly` | `24:00:00` | 51.22 ns | — | 2.89 ns | 6.61 ns |
| `TimeSpan` | `1h30m` | 113.69 ns / 424 B | — | 9.72 ns | 9.76 ns |
| `TimeSpan` | `10s` | 133.02 ns / 424 B | — | 8.37 ns | 8.52 ns |
| `TimeSpan` | `01:30:00` | 52.53 ns | — | 14.16 ns | 13.99 ns |
| `TimeSpan` | `not-a-duration` | 11.03 ns | — | 3.67 ns | 3.80 ns |
| `Guid` | `0f8fad5b-d9cb-469f-a165-70867728950e` | 20.66 ns | — | 13.15 ns | 13.82 ns |
| `Guid` | `0f8fad5bd9cb469fa16570867728950e` | 18.85 ns | — | 13.31 ns | 14.12 ns |
| `Guid` | `0x0f8fad5bd9cb469fa16570867728950e` | 1.49 ns | — | 12.99 ns | 14.09 ns |
| `Guid` | `{0x0f8fad5b,0xd9cb,0x469f,{0xa1,0x65,0x70,0x86,0x77,0x28,0x95,0x0e}}` | 97.16 ns | — | 103.97 ns | 113.16 ns |

**类型推断**

- `CharSpanParser.TryParse<object>` 与 `ByteSpanParser.TryParse<object>` 按固定顺序推断文本类型。

| 用例 | CharSpanParser | ByteSpanParser | 推断结果 |
|---|---:|---:|---|
| `true` | 4.99 ns | 5.13 ns | `bool` |
| `123456` | 7.01 ns | 7.02 ns | `int` |
| `9223372036854775807` | 18.45 ns | 18.48 ns | `long` |
| `18446744073709551615` | 31.38 ns | 31.71 ns | `ulong` |
| `12345.678` | 32.55 ns | 29.81 ns | `double` |
| `d3b07384-d9a0-4c9e-8a2b-9f9f6a1e2b3c` | 15.41 ns | 16.13 ns | `Guid` |
| `2023-01-15` | 24.70 ns | 25.04 ns | `DateTime` |
| `1h30m` | 24.87 ns | 28.17 ns | `TimeSpan` |
| `hello` | 8.05 ns | 10.26 ns | `string` |
| `xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx` | 28.21 ns | 32.18 ns | `string` |
| `123abc` | 203.69 ns / 40 B | 229.95 ns / 40 B | `string` |

### 基础类型转换

- 基础类型转换使用 BCL 对应转换操作与本库 `SafeConvert` 进行性能比较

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
| `object` | `new object()` | 5,512.15 ns / 960 B | 1.71 ns | 0.00031x |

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
| `object` | `new object()` | 5,528.69 ns / 960 B | 3.10 ns | 0.00056x |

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
| `object` | `new object()` | 5,521.27 ns / 960 B | 2.85 ns | 0.00052x |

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
| `object` | `new object()` | 5,551.13 ns / 960 B | 0.550 ns | 0.000099x |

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
| `object` | `new object()` | 0.735 ns | 1.49 ns | 2.02x |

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
| `object` | `new object()` | 5,719.21 ns / 960 B | 1.33 ns | 0.00023x |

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
| `object` | `new object()` | 0.442 ns | 0.766 ns | 1.73x |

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
| `object` | `new object()` | 5,823.05 ns / 960 B | 1.91 ns | 0.00033x |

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
| `object` | `new object()` | 5,544.76 ns / 960 B | 1.89 ns | 0.00034x |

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
| `object` | `new object()` | 0.352 ns | 6.16 ns | 17.5x |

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
| `object` | `new object()` | 5,539.43 ns / 960 B | 3.82 ns | 0.00069x |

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
| `object` | `new object()` | 5,566.12 ns / 960 B | 1.93 ns | 0.00035x |

**TryToList**

| 数据类型 | 用例值 | SafeConvert |
|---|---|---:|
| `string` | `123456789` | 10.04 ns / 64 B |
| `string` | `abc` | 3.34 ns |
| `string` | `1,2,3` | 14.85 ns / 72 B |
| `string` | `1, abc, 3` | 21.03 ns / 72 B |
| `string` | ` 1, 2, 3, 4` | 25.84 ns / 72 B |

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
| `object` | `new object()` | 5,534.07 ns / 960 B | 3.71 ns | 0.00067x |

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
| `object` | `new object()` | 5,487.72 ns / 960 B | 1.97 ns | 0.00036x |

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
| `object` | `new object()` | 0.940 ns | 1.67 ns | 1.77x |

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
| `object` | `new object()` | 1.35 ns | 1.69 ns | 1.26x |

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
| `object` | `new object()` | 5,501.59 ns / 960 B | 3.56 ns | 0.00065x |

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
| `object` | `new object()` | 5,506.95 ns / 960 B | 1.81 ns | 0.00033x |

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
| `object` | `new object()` | 5,537.63 ns / 960 B | 1.85 ns | 0.00033x |

### 枚举类型转换

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

- 枚举类型转换使用 Enum 转换操作与本库 EnumParser 进行性能比较。
- 被测枚举包含 20 个成员。
- 全部成员带 `[Description]`。
- `首`/`末`指声明顺序第 1 个成员 `New` 与第 20 个成员 `Closed`。

| 用例 | Enum 转换 | Enum 耗时 | EnumParser 转换 | EnumParser 耗时 |
|---|---|---:|---|---:|
| `"New"`(首成员) | `Enum.Parse<T>(span,true)` | 7.46 ns | `TryParse(ReadOnlySpan<char>)` | 1.89 ns |
| `"Closed"`(末成员) | `Enum.Parse<T>(span,true)` | 34.25 ns | `TryParse(ReadOnlySpan<char>)` | 3.13 ns |
| `"1"`(首成员数值) | `Enum.Parse<T>(span,true)` | 3.87 ns | `TryParse(ReadOnlySpan<char>)` | 3.42 ns |
| `"20"`(末成员数值) | `Enum.Parse<T>(span,true)` | 2.81 ns | `TryParse(ReadOnlySpan<char>)` | 3.70 ns |
| `"New"`(装箱) | `Enum.Parse(Type,string,true)` | 8.18 ns / 24 B | `TryParseFromObject` | 2.42 ns |
| `"Closed"`(装箱) | `Enum.Parse(Type,string,true)` | 21.24 ns / 24 B | `TryParseFromObject` | 3.54 ns |
| `1`(首成员) | `Enum.IsDefined<T>` | 0.93 ns | `IsDefined(int)` | 0.26 ns |
| `"New"`(首成员) | `Enum.IsDefined(Type,object)` | 3.17 ns | `IsDefined(ReadOnlySpan<char>)` | 1.88 ns |
| `"New"`(名称→int) | `Enum.TryParse<T>` + cast | 7.57 ns | `TryGetValue(string)` | 2.08 ns |
| 全部 20 项 | `Enum.GetValues<T>` | 9.49 ns / 104 B | `GetItems<TEnum>()` | 0.36 ns |
| 全部 20 项 | `Enum.GetNames<T>` | 12.02 ns / 184 B | `GetItems<TEnum>()` | 0.36 ns |
| `"New"`(首成员 UTF‑8) |  |  | `TryParse(ReadOnlySpan<byte>)` | 2.41 ns |
| `"Closed"`(末成员 UTF‑8) |  |  | `TryParse(ReadOnlySpan<byte>)` | 4.22 ns |
| `"1"`(首成员数值 UTF‑8) |  |  | `TryParse(ReadOnlySpan<byte>)` | 2.42 ns |
| `"20"`(末成员数值 UTF‑8) |  |  | `TryParse(ReadOnlySpan<byte>)` | 2.63 ns |
| `1`(首成员) |  |  | `TryParse(int)` | 0.61 ns |
| `20`(末成员) |  |  | `TryParse(int)` | 0.61 ns |
| `ProbeTwenty.New` |  |  | `TryGetNumericValue(instance)` | 0.06 ns |
| `ProbeTwenty.Closed` |  |  | `TryGetNumericValue(instance)` | 0.07 ns |
| `ProbeTwenty.New` |  |  | `TryGetDescription(instance)` | 0.95 ns |
| `ProbeTwenty.Closed` |  |  | `TryGetDescription(instance)` | 1.11 ns |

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
- `SafeConvert.TryToDateTimeOffset` 接收 `DateTime`/`DateOnly` 时先按 `Kind` 与 `TimeConvert.UnspecifiedIsUtc` 确定时区语义,再归一化输出;换算结果超出 `DateTimeOffset` 可表示范围时返回 `false`,不抛异常;所有输入形态的输出偏移统一按 `TimeConvert.IsUseUtc` 归一化。
- `DateTimeOffset` 默认归一化到本地时区;需要 UTC 时在启动阶段设置 `TimeConvert.IsUseUtc = true`。
- `BufferConvert` 的 `DateTime` 字节读写按 `TimeConvert` 归一化: 写入前归一化并保存目标时区刻度,读取时按 `IsUseUtc` 赋予 `Utc` 或 `Local` 类型;不保留原 `Kind`,非法刻度读取返回 `null`/`default`。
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

## 待整理

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

### 时间归一化配置( 可选 )

<div align="right"><a href="#目录">⬆ 回到顶部</a></div>

默认按本地时间归一化。需要统一使用 UTC 时,在启动阶段配置一次:

```csharp
SafeConverter.TimeConvert.IsUseUtc = true;
```

无时区数据本就是 UTC 时,再打开 `UnspecifiedIsUtc`:

```csharp
SafeConverter.TimeConvert.UnspecifiedIsUtc = true;
```

- `IsUseUtc` 是全局静态属性,影响所有日期时间解析与 `TimeConvert.Normalize`。
- `UnspecifiedIsUtc` 控制 `Kind == Unspecified` 的时间是否按 UTC 解释,默认 `false`;同时作用于全部无时区文本解析(含小数秒与 BCL 回退形态)与所有时间族转换入口,详见 [UnspecifiedIsUtc](#timeconvert-unspecifiedisutc)。
- 两个属性都可在任意线程读写,但并发写入的可见性不保证;请在启动阶段设置,不要在热路径反复切换。
- 需要按调用粒度覆盖时,使用 `TimeConvert.Normalize( value, options )` 传入 `TimeConvertOptions`;传入 options 时整体覆盖全局值,未设置的字段按 `false` 处理。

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

// 调用点传入的外部枚举会进入源生成器的收集范围
EnumDefaults.DefaultOf<ExternalStatus>();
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
- 源生成器产物随包分发,消费项目无需额外引用。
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

- 枚举解析返回 `false`: 确认枚举在源生成器收集范围内,或已通过 `EnumResolverCatalog.Add` 注册。
- 外部枚举未生成: 在调用点使用 `SafeConvert.TryTo<ExternalEnum>` / `EnumParser.TryParse<ExternalEnum>`,或给自定义泛型入口标注 `[EnumParse]`。
- 枚举被忽略: 检查程序集级 `[IgnoreEnumResolver]` 规则是否命中。
- 源生成器未运行: 确认包引用正常,`obj` 下能看到 `SafeConverter.Internal.Generated` 产物;设置 `EmitCompilerGeneratedFiles` 可输出到磁盘查看。
