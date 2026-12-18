# SafeConverter

[中文](README.md) | **English**

SafeConverter is a high-performance type conversion library for .NET.

## Table of Contents

- [Background](#background)
  - [Explicit cast](#bg-cast)
  - [TryParse](#bg-tryparse)
  - [Convert.ToXXX](#bg-convert)
  - [SafeConverter](#bg-safeconverter)
- [Features](#features)
  - [Generic entry point](#generic-entry-point)
  - [No exceptions on failure](#no-exceptions-on-failure)
  - [High performance](#high-performance)
  - [ReadOnlySpan support](#readonlyspan-support)
  - [AOT support](#aot-support)
- [Requirements](#requirements)
- [Installation](#installation)
  - [Install the NuGet package](#install-the-nuget-package)
    - [NuGet dependencies](#nuget-dependencies)
- [Getting started](#getting-started)
- [Best practices](#best-practices)
- [Developer guide](#developer-guide)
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
    - [Methods](#charspan-方法)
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
    - [Parsing rules](#charspan-解析规则)
      - [Cleaning rules](#cleaning-rules)
      - [Number text](#number-text)
      - [Boolean text](#boolean-text)
      - [Date and time text](#date-and-time-text)
      - [DateOnly and TimeOnly](#dateonly-and-timeonly)
      - [TimeSpan text](#timespan-text)
      - [Guid text](#guid-text)
      - [char text](#char-text)
      - [string, byte\[\] and object](#stringbyte-与-object)
  - [ByteSpanParser](#bytespanparser)
    - [Methods](#bytespan-方法)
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
    - [Parsing rules](#bytespan-解析规则)
      - [Cleaning rules](#bytespan-清洗规则)
      - [Number text](#bytespan-数字文本)
      - [Boolean text](#bytespan-布尔文本)
      - [Date and time text](#bytespan-日期时间文本)
      - [DateOnly and TimeOnly](#bytespan-dateonly-与-timeonly)
      - [TimeSpan text](#bytespan-timespan-文本)
      - [Guid text](#bytespan-guid-文本)
      - [char text](#bytespan-char-文本)
      - [string, byte\[\] and object](#bytespan-stringbyte-与-object)
  - [EnumParser](#enumparser)
    - [Methods](#enum-方法)
      - [TryParse](#tryparse)
      - [TryParseFromObject](#tryparsefromobject)
      - [IsDefined](#isdefined)
      - [TryGetNumericValue](#trygetnumericvalue)
      - [TryGetValue](#trygetvalue)
      - [TryGetDescription](#trygetdescription)
      - [GetItems](#getitems)
    - [Attributes](#attributes)
      - [EnumParseAttribute](#enumparseattribute)
      - [IgnoreEnumResolverAttribute](#ignoreenumresolverattribute)
    - [Flags](#flags)
  - [TimeConvert](#timeconvert)
    - [IsUseUtc](#timeconvert-isuseutc)
    - [UnspecifiedIsUtc](#timeconvert-unspecifiedisutc)
    - [Normalize](#timeconvert-normalize)
    - [GetTimeFromUnixTimeMilliseconds](#timeconvert-gettimefromunixtimemilliseconds)
    - [GetTimeFromUnixTimeSeconds](#timeconvert-gettimefromunixtimeseconds)
- [Diagnostics](#diagnostics)
- [Benchmarks](#benchmarks)
  - [Test environment](#test-environment)
  - [Text type conversion](#text-type-conversion)
  - [Primitive type conversion](#primitive-type-conversion)
  - [Enum type conversion](#enum-type-conversion)
- [Donate](#donate)
- [Author](#author)
- [License](#license)

## Background

.NET offers several ways to convert types, and their performance and robustness differ significantly.

### <a id="bg-cast"></a>Explicit cast

`(T)value` is an explicit cast.

```csharp
// Conversion succeeds
long id = 42L;
int value = (int)id;          // 42, in range
double ratio = 1.9;
int truncated = (int)ratio;   // 1, truncated toward zero
object boxed = 42;
int unboxed = (int)boxed;     // 42, the boxed type is exactly int
```

```csharp
// Conversion fails
object boxedLong = 1L;
int wrongType = (int)boxedLong;       // InvalidCastException
object nullValue = null;
int fromNull = (int)nullValue;        // NullReferenceException
object value = new Order();
User user = (User)value;              // InvalidCastException: Order is not User

// int fromText = (int)"42";          // Does not compile: string cannot be cast to int directly
```

If you can guarantee that the conversion always succeeds, an explicit cast gives the best performance.

Explicit casts are inflexible: for values that come from outside, casting is very likely to throw.

### <a id="bg-tryparse"></a>TryParse

Most primitive types provide TryParse, which returns false when the conversion fails.

However, it only accepts text and span arguments. If the value you receive is not of that type, you have to convert it to text first, which may cause a heap allocation.

```csharp
int.TryParse( "42", out int a );      // true, 42
int.TryParse( "abc", out int b );     // false, 0

byte input = 42;
int.TryParse( input.ToString(), out int c );     // heap allocation
```

### <a id="bg-convert"></a>Convert.ToXXX

The Convert.ToXxx methods provide a unified, somewhat fault-tolerant conversion entry point for primitive types.

But they still throw when the conversion fails.

Most teams convert with Convert.ToXxx and wrap it in try/catch so that exceptions do not break the normal flow.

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

On hot paths that run frequently, throwing exceptions severely degrades performance and causes unnecessary heap allocations.

### <a id="bg-safeconverter"></a>SafeConverter

SafeConverter provides generic conversion entry points for common types and returns false on failure instead of throwing.

## Features

### Generic entry point

Conversion methods take generic parameters, avoiding the boxing caused by object.

### No exceptions on failure

A failed conversion returns false; no exception is thrown.

### High performance

Generic constant folding, compile-time parsing by the source generator, type reinterpretation and dedicated fast paths keep it fast with zero heap allocations.

### ReadOnlySpan support

Supports `ReadOnlySpan<byte>` and `ReadOnlySpan<char>` arguments.

### AOT support

Enum parsers are generated at compile time by the source generator; all other conversions and parsers are ordinary methods. No reflection or dynamic code generation is used at run time.

## Requirements

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

- Target framework: .NET 8.0 or later.

## Installation

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

### Install the NuGet package

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

```bash
dotnet add package SafeConverter --version 1.0.0
```

#### NuGet dependencies

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

- `TypeMetadata`: provides the `TypeMeta<T>` type cache used for enum checks and nullable unwrapping.
- The `SafeConverter.Generators` source generator is embedded in the `SafeConverter` package at build time and ships with it, so no separate install is needed.

## Getting started

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Call a specific conversion method when the target type is known**

```csharp
using SafeConverter;

SafeConvert.TryToInt32( 1.9, out int fromDouble );
SafeConvert.TryToInt32( " 42 ", out int cleaned );
```

**Call the general conversion method when the target type is not known**

```csharp
static T GetEnv<T>( string name ) {
    string raw = Environment.GetEnvironmentVariable( name );
    if( SafeConvert.TryTo<T>( raw, out T value ) )
        return value;
    return default;
}

int port = GetEnv<int>( "PORT" );   // environment variable "8080" → 8080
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

## Best practices

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

- When the target type is known, prefer specific methods such as `SafeConvert.TryToInt32<T>` to avoid the extra overhead of the general entry points.

## Developer guide

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

SafeConverter contains the following conversion classes:

- `SafeConvert` is the unified entry point for type conversion.
- `CharSpanParser` parses `ReadOnlySpan<char>` arguments and converts them to the specified type.
- `ByteSpanParser` parses `ReadOnlySpan<byte>` arguments and converts them to the specified type.
- `EnumParser` parses enum types.
- `TimeConvert` normalizes time and handles UTC and local time consistently.

### SafeConvert

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

Purpose: the unified entry point for type conversion.

  - Arguments of ReadOnlySpan, enum and date types are delegated internally to the other conversion classes.

**API**

| Method | Description |
|---|---|
| `TryTo<T>( object input, out T result )` | General conversion, boxed object to the target type |
| `TryTo<TInput, TResult>( TInput input, out TResult result )` | General conversion with two type parameters, no boxing |
| `TryToInt32<T>( T input, out int result )` | To int |
| `TryToBool<T>( T input, out bool result )` | To bool |
| `TryToByte<T>( T input, out byte result )` | To byte |
| `TryToSByte<T>( T input, out sbyte result )` | To sbyte |
| `TryToInt16<T>( T input, out short result )` | To short |
| `TryToUInt16<T>( T input, out ushort result )` | To ushort |
| `TryToUInt32<T>( T input, out uint result )` | To uint |
| `TryToInt64<T>( T input, out long result )` | To long |
| `TryToUInt64<T>( T input, out ulong result )` | To ulong |
| `TryToSingle<T>( T input, out float result )` | To float |
| `TryToDouble<T>( T input, out double result )` | To double |
| `TryToDecimal<T>( T input, out decimal result )` | To decimal |
| `TryToDateTime<T>( T input, out DateTime result )` | To DateTime |
| `TryToGuid<T>( T input, out Guid result )` | To Guid |
| `TryToTimeSpan<T>( T input, out TimeSpan result )` | To TimeSpan |
| `TryToDateTimeOffset<T>( T input, out DateTimeOffset result )` | To DateTimeOffset |
| `TryToDateOnly<T>( T input, out DateOnly result )` | To DateOnly |
| `TryToTimeOnly<T>( T input, out TimeOnly result )` | To TimeOnly |
| `TryToChar<T>( T input, out char result )` | To char |
| `TryToBytes<T>( T input, out byte[] result )` | Write as byte[] |
| `TryToList<T>( ReadOnlySpan<char> input, out List<T> result )` | Parse a comma-separated list |

**Example**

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
SafeConvert.TryToDateTime( 1673757296L, out DateTime o );                             // true, Unix seconds
Guid seed = Guid.Parse( "0f8fad5b-d9cb-469f-a165-70867728950e" );
SafeConvert.TryToGuid( seed, out Guid p );                                              // true, seed Guid
SafeConvert.TryToTimeSpan( 54000000000L, out TimeSpan q );                            // true, 01:30:00
SafeConvert.TryToDateTimeOffset( new DateTimeOffset( 2023, 1, 15, 12, 0, 0, TimeSpan.Zero ), out DateTimeOffset r ); // true
SafeConvert.TryToDateOnly( new DateTime( 2023, 1, 15 ), out DateOnly s );              // true
SafeConvert.TryToTimeOnly( new DateTime( 2023, 1, 15, 12, 30, 0 ), out TimeOnly t );   // true, 12:30
SafeConvert.TryToChar( 'A', out char u );                                              // true, 'A'
SafeConvert.TryToBytes( 123, out byte[] v );                                           // true, 7B 00 00 00
SafeConvert.TryToList<int>( "1,2,3", out List<int> w );                                // true, [1, 2, 3]
```

#### <a id="tryto-t"></a>TryTo&lt;T&gt;

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**When to use**: converting an object instance to the target type.

**Signature**

```csharp
public static bool TryTo<T>( object input, out T result )
```

**Example**

```csharp
object row = "0x1F";
if( SafeConvert.TryTo<int>( row, out int port ) )
    Console.WriteLine( port ); // 31

object flag = 0;
Console.WriteLine( SafeConvert.TryTo<bool>( flag, out bool enabled ) ); // True
Console.WriteLine( enabled ); // False
```


#### <a id="tryto-tinput-tresult"></a>TryTo&lt;TInput,TResult&gt;

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**When to use**: when both the input type and the target type are generic.

**Signature**

```csharp
public static bool TryTo<TInput, TResult>( TInput input, out TResult result )
```

**Example**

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

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**When to use**: parsing comma-separated text into a list.

**Signature**

```csharp
public static bool TryToList<T>( ReadOnlySpan<char> input, out List<T> result )
```

**Example**

```csharp
SafeConvert.TryToList<int>( "1,2,abc,3", out List<int> values ); // true, [1, 2, 3]
SafeConvert.TryToList<int>( "a,b,c", out List<int> failed );     // false, null
SafeConvert.TryToList<int>( "", out List<int> empty );           // true, []
```

#### TryToInt32

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**When to use**: when the target type is `int`.

**Signature**

```csharp
public static bool TryToInt32<T>( T input, out int result )
public static bool TryToInt32( object input, out int result )
public static bool TryToInt32( string input, out int result )
```

**Example**

```csharp
SafeConvert.TryToInt32( 1.9, out int truncated );          // true, 1
SafeConvert.TryToInt32( "-12.9", out int text );           // true, -12
SafeConvert.TryToInt32( "0x10", out int hex );             // true, 16
```

#### TryToBool

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**When to use**: when the target type is `bool`.

**Signature**

```csharp
public static bool TryToBool<T>( T input, out bool result )
public static bool TryToBool( object input, out bool result )
public static bool TryToBool( string input, out bool result )
```

**Example**

```csharp
SafeConvert.TryToBool( 1, out bool enabled );  // true, true
```

#### TryToByte

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**When to use**: when the target type is `byte`.

**Signature**

```csharp
public static bool TryToByte<T>( T input, out byte result )
public static bool TryToByte( object input, out byte result )
public static bool TryToByte( string input, out byte result )
```

**Example**

```csharp
SafeConvert.TryToByte( 7, out byte value );  // true, 7
```

#### TryToSByte

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**When to use**: when the target type is `sbyte`.

**Signature**

```csharp
public static bool TryToSByte<T>( T input, out sbyte result )
public static bool TryToSByte( object input, out sbyte result )
public static bool TryToSByte( string input, out sbyte result )
```

**Example**

```csharp
SafeConvert.TryToSByte( -7, out sbyte value );  // true, -7
```

#### TryToInt16

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**When to use**: when the target type is `short`.

**Signature**

```csharp
public static bool TryToInt16<T>( T input, out short result )
public static bool TryToInt16( object input, out short result )
public static bool TryToInt16( string input, out short result )
```

**Example**

```csharp
SafeConvert.TryToInt16( 42L, out short value );  // true, 42
```

#### TryToUInt16

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**When to use**: when the target type is `ushort`.

**Signature**

```csharp
public static bool TryToUInt16<T>( T input, out ushort result )
public static bool TryToUInt16( object input, out ushort result )
public static bool TryToUInt16( string input, out ushort result )
```

**Example**

```csharp
SafeConvert.TryToUInt16( 42, out ushort value );  // true, 42
```

#### TryToUInt32

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**When to use**: when the target type is `uint`.

**Signature**

```csharp
public static bool TryToUInt32<T>( T input, out uint result )
public static bool TryToUInt32( object input, out uint result )
public static bool TryToUInt32( string input, out uint result )
```

**Example**

```csharp
SafeConvert.TryToUInt32( 42L, out uint value );  // true, 42
```

#### TryToInt64

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**When to use**: when the target type is `long`.

**Signature**

```csharp
public static bool TryToInt64<T>( T input, out long result )
public static bool TryToInt64( object input, out long result )
public static bool TryToInt64( string input, out long result )
```

**Example**

```csharp
SafeConvert.TryToInt64( 42, out long value );  // true, 42
```

#### TryToUInt64

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**When to use**: when the target type is `ulong`.

**Signature**

```csharp
public static bool TryToUInt64<T>( T input, out ulong result )
public static bool TryToUInt64( object input, out ulong result )
public static bool TryToUInt64( string input, out ulong result )
```

**Example**

```csharp
SafeConvert.TryToUInt64( 42, out ulong value );  // true, 42
```

#### TryToSingle

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**When to use**: when the target type is `float`.

**Signature**

```csharp
public static bool TryToSingle<T>( T input, out float result )
public static bool TryToSingle( object input, out float result )
public static bool TryToSingle( string input, out float result )
public static bool TryToSingle<T>( T input, int? digits, out float result )
public static bool TryToSingle( object input, int? digits, out float result )
public static bool TryToSingle( string input, int? digits, out float result )
public static bool TryToSingle( ReadOnlySpan<char> input, int? digits, out float result )
```

**Example**

```csharp
SafeConvert.TryToSingle( 1.25, out float value );        // true, 1.25
SafeConvert.TryToSingle( "1.23456", 2, out float money ); // true, 1.23
```

**Parameters**

- `digits`
  - Round the result to this number of decimal places; `null` or a negative value keeps the original value.
  - Up to 6 decimal places are supported; larger values are treated as 6.
  - The rounding mode is `MidpointRounding.AwayFromZero`: the value is rounded up when the discarded part is >= 5.
- Non-finite input
  - The conversion fails and returns `false` when the input is `float.NaN`, `float.PositiveInfinity` or `float.NegativeInfinity`.

#### TryToDouble

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**When to use**: when the target type is `double`.

**Signature**

```csharp
public static bool TryToDouble<T>( T input, out double result )
public static bool TryToDouble( object input, out double result )
public static bool TryToDouble( string input, out double result )
public static bool TryToDouble<T>( T input, int? digits, out double result )
public static bool TryToDouble( object input, int? digits, out double result )
public static bool TryToDouble( string input, int? digits, out double result )
public static bool TryToDouble( ReadOnlySpan<char> input, int? digits, out double result )
```

**Example**

```csharp
SafeConvert.TryToDouble( 1.25m, out double value );     // true, 1.25
SafeConvert.TryToDouble( 1.25, 1, out double rounded ); // true, 1.3
```

**Parameters**

- `digits`
  - Round the result to this number of decimal places; `null` or a negative value keeps the original value.
  - Up to 15 decimal places are supported; larger values are treated as 15.
  - The rounding mode is `MidpointRounding.AwayFromZero`: the value is rounded up when the discarded part is >= 5.
- Non-finite input
  - The conversion fails and returns `false` when the input is `double.NaN`, `double.PositiveInfinity` or `double.NegativeInfinity`.

#### TryToDecimal

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**When to use**: when the target type is `decimal`.

**Signature**

```csharp
public static bool TryToDecimal<T>( T input, out decimal result )
public static bool TryToDecimal( object input, out decimal result )
public static bool TryToDecimal( string input, out decimal result )
public static bool TryToDecimal<T>( T input, int? digits, out decimal result )
public static bool TryToDecimal( object input, int? digits, out decimal result )
public static bool TryToDecimal( string input, int? digits, out decimal result )
public static bool TryToDecimal( ReadOnlySpan<char> input, int? digits, out decimal result )
```

**Example**

```csharp
SafeConvert.TryToDecimal( 1.25, out decimal value );            // true, 1.25
SafeConvert.TryToDecimal( "1.23456", 2, out decimal money );    // true, 1.23
```

**Parameters**

- `digits`
  - Round the result to this number of decimal places; `null` or a negative value keeps the original value.
  - Up to 28 decimal places are supported; larger values are treated as 28.
  - The rounding mode is `MidpointRounding.AwayFromZero`: the value is rounded up when the discarded part is >= 5.

#### TryToDateTime

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**When to use**: when the target type is `DateTime`.

**Signature**

```csharp
public static bool TryToDateTime<T>( T input, out DateTime result )
public static bool TryToDateTime( object input, out DateTime result )
public static bool TryToDateTime( string input, out DateTime result )
```

**Example**

```csharp
SafeConvert.TryToDateTime( 1673757296L, out DateTime a );           // true, Unix seconds, base 2023-01-15 04:34:56 UTC, local time by default
SafeConvert.TryToDateTime( 1673757296000L, out DateTime b );        // true, Unix milliseconds, same instant as above
SafeConvert.TryToDateTime( 638093376000000000L, out DateTime c );   // true, ticks → 2023-01-15
SafeConvert.TryToDateTime( "2023-01-15 12:34:56", out DateTime d ); // true, ISO text
SafeConvert.TryToDateTime( "20230115123456", out DateTime e );      // true, compact format
```

**Notes**

- A `DateTimeOffset` input is normalized according to `TimeConvert.IsUseUtc`: when `true` the `UtcDateTime` (`Kind=Utc`) is taken, otherwise the `LocalDateTime` (`Kind=Local`); the `Unspecified` wall-clock time under the original offset is not preserved.
- A `DateTime` input is normalized through `TimeConvert.Normalize` as well, returning the `Kind` and ticks of the target time zone.
- A `DateOnly` input behaves like the `"yyyy-MM-dd"` text path: it first takes midnight without a time zone, then is normalized by `TimeConvert.Normalize` according to `IsUseUtc` and `UnspecifiedIsUtc`.
- A `byte[]` input follows the normalized read semantics of `BufferConvert` and returns the `Utc` or `Local` kind of the target time zone.

#### TryToGuid

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**When to use**: when the target type is `Guid`.

**Signature**

```csharp
public static bool TryToGuid<T>( T input, out Guid result )
public static bool TryToGuid( object input, out Guid result )
public static bool TryToGuid( string input, out Guid result )
```

**Example**

```csharp
Guid seed = Guid.Parse( "0f8fad5b-d9cb-469f-a165-70867728950e" );
SafeConvert.TryToGuid( seed, out Guid a );                                    // true, the Guid itself
SafeConvert.TryToGuid( "0f8fad5b-d9cb-469f-a165-70867728950e", out Guid b );  // true, D format text
```

#### TryToTimeSpan

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**When to use**: when the target type is `TimeSpan`.

**Signature**

```csharp
public static bool TryToTimeSpan<T>( T input, out TimeSpan result )
public static bool TryToTimeSpan( object input, out TimeSpan result )
public static bool TryToTimeSpan( string input, out TimeSpan result )
```

**Example**

```csharp
SafeConvert.TryToTimeSpan( 54000000000L, out TimeSpan a );  // true, ticks → 01:30:00
SafeConvert.TryToTimeSpan( "1h30m", out TimeSpan b );       // true, Duration syntax → 01:30:00
SafeConvert.TryToTimeSpan( "01:30:00", out TimeSpan c );    // true, BCL standard format
```

#### TryToDateTimeOffset

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**When to use**: when the target type is `DateTimeOffset`.

**Signature**

```csharp
public static bool TryToDateTimeOffset<T>( T input, out DateTimeOffset result )
public static bool TryToDateTimeOffset( object input, out DateTimeOffset result )
public static bool TryToDateTimeOffset( string input, out DateTimeOffset result )
```

**Example**

```csharp
var value = new DateTimeOffset( 2023, 1, 15, 12, 0, 0, TimeSpan.Zero );
SafeConvert.TryToDateTimeOffset( value, out DateTimeOffset a );                        // true, offset normalized by the global switch, local time zone by default
SafeConvert.TryToDateTimeOffset( "2023-01-15T12:34:56+08:00", out DateTimeOffset b );  // true, ISO with offset
SafeConvert.TryToDateTimeOffset( "2023-01-15T12:34:56Z", out DateTimeOffset c );       // true, Z suffix
```

**Notes**

- Every input form (including an existing `DateTimeOffset` object) has its output offset normalized according to `TimeConvert.IsUseUtc`: offset `+00:00` when `true`, otherwise the local time zone offset; the absolute instant is unchanged.
- A `DateTime`/`DateOnly` input is first interpreted as a zoned or zoneless time according to `Kind` and `TimeConvert.UnspecifiedIsUtc`, then normalized for output; if the local time zone conversion goes out of range it returns `false` instead of throwing.

#### TryToDateOnly

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**When to use**: when the target type is `DateOnly`.

**Signature**

```csharp
public static bool TryToDateOnly<T>( T input, out DateOnly result )
public static bool TryToDateOnly( object input, out DateOnly result )
public static bool TryToDateOnly( string input, out DateOnly result )
```

**Example**

```csharp
SafeConvert.TryToDateOnly( "2023-01-15", out DateOnly a );           // true, ISO date
SafeConvert.TryToDateOnly( "20230115", out DateOnly b );             // true, compact format
SafeConvert.TryToDateOnly( new DateTime( 2023, 1, 15 ), out DateOnly c ); // true, date part after normalization
```

**Notes**

- A `DateTime`/`DateTimeOffset` input is first normalized according to `TimeConvert.IsUseUtc`, then the date part in the target time zone is taken; strings and `DateOnly` carry no time zone information, so no time zone conversion is applied.

#### TryToTimeOnly

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**When to use**: when the target type is `TimeOnly`.

**Signature**

```csharp
public static bool TryToTimeOnly<T>( T input, out TimeOnly result )
public static bool TryToTimeOnly( object input, out TimeOnly result )
public static bool TryToTimeOnly( string input, out TimeOnly result )
```

**Example**

```csharp
SafeConvert.TryToTimeOnly( "12:30", out TimeOnly a );                               // true, text
SafeConvert.TryToTimeOnly( new DateTime( 2023, 1, 15, 12, 30, 0 ), out TimeOnly b ); // true, time part after normalization
SafeConvert.TryToTimeOnly( TimeSpan.FromHours( 1 ), out TimeOnly c );               // true, 01:00
```

**Notes**

- A `DateTime`/`DateTimeOffset` input is first normalized according to `TimeConvert.IsUseUtc`, then the time part in the target time zone is taken; strings and `TimeOnly` carry no time zone information, so no time zone conversion is applied.

#### TryToChar

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**When to use**: when the target type is `char`.

**Signature**

```csharp
public static bool TryToChar<T>( T input, out char result )
public static bool TryToChar( object input, out char result )
public static bool TryToChar( string input, out char result )
```

**Example**

```csharp
SafeConvert.TryToChar( 'A', out char a );  // true, character
SafeConvert.TryToChar( "A", out char b );  // true, single-character text
```


#### TryToBytes

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**When to use**: writing the input as `byte[]` in its binary layout.

**Signature**

```csharp
public static bool TryToBytes<T>( T input, out byte[] result )
```

**Example**

```csharp
SafeConvert.TryToBytes( 123, out byte[] value );              // 7B 00 00 00
SafeConvert.TryToBytes( "abc", out byte[] text );             // 61 62 63
```

### CharSpanParser

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

Purpose: parse `ReadOnlySpan<char>` text and convert it to the specified type.

  - String arguments are parsed with `CharSpanParser`.

#### <a id="charspan-方法"></a>Methods

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**API**

| Method | Description |
|---|---|
| `TryParse<T>( ReadOnlySpan<char> input, out T result )` | Text to the target type, main entry point |
| `TryParse<T>( ReadOnlySpan<char> input, bool isClean, out T result )` | Text to the target type with cleaning optionally disabled, main entry point |
| `TryParseBool( ReadOnlySpan<char> value, out bool result )` | Parse bool |
| `TryParseSByte( ReadOnlySpan<char> value, out sbyte result )` | Parse sbyte |
| `TryParseByte( ReadOnlySpan<char> value, out byte result )` | Parse byte |
| `TryParseInt16( ReadOnlySpan<char> value, out short result )` | Parse short |
| `TryParseUInt16( ReadOnlySpan<char> value, out ushort result )` | Parse ushort |
| `TryParseInt32( ReadOnlySpan<char> value, out int result )` | Parse int |
| `TryParseUInt32( ReadOnlySpan<char> value, out uint result )` | Parse uint |
| `TryParseInt64( ReadOnlySpan<char> value, out long result )` | Parse long |
| `TryParseUInt64( ReadOnlySpan<char> value, out ulong result )` | Parse ulong |
| `TryParseSingle( ReadOnlySpan<char> value, out float result )` | Parse float |
| `TryParseDouble( ReadOnlySpan<char> value, out double result )` | Parse double |
| `TryParseDecimal( ReadOnlySpan<char> value, out decimal result )` | Parse decimal |
| `TryParseChar( ReadOnlySpan<char> value, out char result )` | Parse char |
| `TryParseDateTime( ReadOnlySpan<char> value, out DateTime result )` | Parse DateTime |
| `TryParseDateTimeOffset( ReadOnlySpan<char> value, out DateTimeOffset result )` | Parse DateTimeOffset |
| `TryParseDateOnly( ReadOnlySpan<char> value, out DateOnly result )` | Parse DateOnly |
| `TryParseTimeOnly( ReadOnlySpan<char> value, out TimeOnly result )` | Parse TimeOnly |
| `TryParseTimeSpan( ReadOnlySpan<char> value, out TimeSpan result )` | Parse TimeSpan |
| `TryParseGuid( ReadOnlySpan<char> input, out Guid result )` | Parse Guid |
| `TryParseBytes( ReadOnlySpan<char> value, out byte[] result )` | Parse byte[] |
| `TryParseString( ReadOnlySpan<char> value, out string result )` | Parse string |
| `TryParseObject( ReadOnlySpan<char> value, out object result )` | Text to object |

##### <a id="charspan-tryparse"></a>TryParse&lt;T&gt;

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Signature**

```csharp
public static bool TryParse<T>( ReadOnlySpan<char> input, out T result )
public static bool TryParse<T>( ReadOnlySpan<char> input, bool isClean, out T result )
```

**Example**

A string converts implicitly to `ReadOnlySpan<char>`, so there is no need to call `AsSpan()` explicitly.

```csharp
CharSpanParser.TryParse<int>( "  \"1,234\"  ", out int value ); // true, 1234
CharSpanParser.TryParse<int>( "42", false, out int raw );       // true, 42
```

##### <a id="charspan-tryparsebool"></a>TryParseBool

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Signature**

```csharp
public static bool TryParseBool( ReadOnlySpan<char> value, out bool result )
```

**Example**

```csharp
CharSpanParser.TryParseBool( "yes", out bool value ); // true, true
```

##### <a id="charspan-tryparsesbyte"></a>TryParseSByte

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Signature**

```csharp
public static bool TryParseSByte( ReadOnlySpan<char> value, out sbyte result )
```

**Example**

```csharp
CharSpanParser.TryParseSByte( "-12", out sbyte value ); // true, -12
```

##### <a id="charspan-tryparsebyte"></a>TryParseByte

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Signature**

```csharp
public static bool TryParseByte( ReadOnlySpan<char> value, out byte result )
```

**Example**

```csharp
CharSpanParser.TryParseByte( "255", out byte value ); // true, 255
```

##### <a id="charspan-tryparseint16"></a>TryParseInt16

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Signature**

```csharp
public static bool TryParseInt16( ReadOnlySpan<char> value, out short result )
```

**Example**

```csharp
CharSpanParser.TryParseInt16( "-1234", out short value ); // true, -1234
```

##### <a id="charspan-tryparseuint16"></a>TryParseUInt16

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Signature**

```csharp
public static bool TryParseUInt16( ReadOnlySpan<char> value, out ushort result )
```

**Example**

```csharp
CharSpanParser.TryParseUInt16( "65535", out ushort value ); // true, 65535
```

##### <a id="charspan-tryparseint32"></a>TryParseInt32

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Signature**

```csharp
public static bool TryParseInt32( ReadOnlySpan<char> value, out int result )
```

**Example**

```csharp
CharSpanParser.TryParseInt32( "1,234", out int value ); // true, 1234
```

##### <a id="charspan-tryparseuint32"></a>TryParseUInt32

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Signature**

```csharp
public static bool TryParseUInt32( ReadOnlySpan<char> value, out uint result )
```

**Example**

```csharp
CharSpanParser.TryParseUInt32( "4000000000", out uint value ); // true, 4000000000
```

##### <a id="charspan-tryparseint64"></a>TryParseInt64

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Signature**

```csharp
public static bool TryParseInt64( ReadOnlySpan<char> value, out long result )
```

**Example**

```csharp
CharSpanParser.TryParseInt64( "-1234567890123", out long value ); // true, -1234567890123
```

##### <a id="charspan-tryparseuint64"></a>TryParseUInt64

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Signature**

```csharp
public static bool TryParseUInt64( ReadOnlySpan<char> value, out ulong result )
```

**Example**

```csharp
CharSpanParser.TryParseUInt64( "12345678901234567890", out ulong value ); // true, 12345678901234567890
```

##### <a id="charspan-tryparsesingle"></a>TryParseSingle

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Signature**

```csharp
public static bool TryParseSingle( ReadOnlySpan<char> value, out float result )
```

**Example**

```csharp
CharSpanParser.TryParseSingle( "1.5", out float value ); // true, 1.5
```

##### <a id="charspan-tryparsedouble"></a>TryParseDouble

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Signature**

```csharp
public static bool TryParseDouble( ReadOnlySpan<char> value, out double result )
```

**Example**

```csharp
CharSpanParser.TryParseDouble( "1,234.5", out double value ); // true, 1234.5
```

##### <a id="charspan-tryparsedecimal"></a>TryParseDecimal

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Signature**

```csharp
public static bool TryParseDecimal( ReadOnlySpan<char> value, out decimal result )
```

**Example**

```csharp
CharSpanParser.TryParseDecimal( "1.2300", out decimal value ); // true, 1.2300
```

##### <a id="charspan-tryparsechar"></a>TryParseChar

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Signature**

```csharp
public static bool TryParseChar( ReadOnlySpan<char> value, out char result )
```

**Example**

```csharp
CharSpanParser.TryParseChar( "A", out char value ); // true, 'A'
```

##### <a id="charspan-tryparsedatetime"></a>TryParseDateTime

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Signature**

```csharp
public static bool TryParseDateTime( ReadOnlySpan<char> value, out DateTime result )
```

**Example**

```csharp
CharSpanParser.TryParseDateTime( "2023-01-15T12:34:56", out DateTime value ); // true
```

##### <a id="charspan-tryparsedatetimeoffset"></a>TryParseDateTimeOffset

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Signature**

```csharp
public static bool TryParseDateTimeOffset( ReadOnlySpan<char> value, out DateTimeOffset result )
```

**Example**

```csharp
CharSpanParser.TryParseDateTimeOffset( "2023-01-15T12:34:56+08:00", out DateTimeOffset value ); // true
```

##### <a id="charspan-tryparsedateonly"></a>TryParseDateOnly

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Signature**

```csharp
public static bool TryParseDateOnly( ReadOnlySpan<char> value, out DateOnly result )
```

**Example**

```csharp
CharSpanParser.TryParseDateOnly( "2023-01-15", out DateOnly value ); // true
```

##### <a id="charspan-tryparsetimeonly"></a>TryParseTimeOnly

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Signature**

```csharp
public static bool TryParseTimeOnly( ReadOnlySpan<char> value, out TimeOnly result )
```

**Example**

```csharp
CharSpanParser.TryParseTimeOnly( "12:34:56", out TimeOnly value ); // true
```

##### <a id="charspan-tryparsetimespan"></a>TryParseTimeSpan

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Signature**

```csharp
public static bool TryParseTimeSpan( ReadOnlySpan<char> value, out TimeSpan result )
```

**Example**

```csharp
CharSpanParser.TryParseTimeSpan( "1h30m", out TimeSpan value ); // true, 01:30:00
```

##### <a id="charspan-tryparseguid"></a>TryParseGuid

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Signature**

```csharp
public static bool TryParseGuid( ReadOnlySpan<char> input, out Guid result )
```

**Example**

```csharp
CharSpanParser.TryParseGuid( "0f8fad5b-d9cb-469f-a165-70867728950e", out Guid value ); // true
```

##### <a id="charspan-tryparsebytes"></a>TryParseBytes

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Signature**

```csharp
public static bool TryParseBytes( ReadOnlySpan<char> value, out byte[] result )
```

**Example**

```csharp
CharSpanParser.TryParseBytes( "abc", out byte[] value ); // true, 61 62 63
```

##### <a id="charspan-tryparsestring"></a>TryParseString

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Signature**

```csharp
public static bool TryParseString( ReadOnlySpan<char> value, out string result )
```

**Example**

```csharp
CharSpanParser.TryParseString( "abc", out string value ); // true, "abc"
```

##### <a id="charspan-tryparseobject"></a>TryParseObject

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Signature**

```csharp
public static bool TryParseObject( ReadOnlySpan<char> value, out object result )
```

**Example**

```csharp
CharSpanParser.TryParseObject( "42", out object value ); // true, 42(int)
```

#### <a id="charspan-解析规则"></a>Parsing rules

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

##### Cleaning rules

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

The generic `TryParse<T>` of `CharSpanParser` cleans the input before parsing by default; the public specialized methods such as `TryParseBool` / `TryParseInt32` do not clean.

Cleaning is done by `SpanCleaner.Clean` and only runs when the first or last character is cleanable:

- Removes leading and trailing: spaces, `\t`, `\n`, `\r`, the UTF-8 BOM (`EF BB BF`) or `U+FEFF`.
- Removes paired quotes: `"`, `'`, `` ` ``; they are removed only when the first and last quotes match and form a pair.

```csharp
CharSpanParser.TryParse<int>( "  \"42\"  ", out int value ); // true, 42
CharSpanParser.TryParse<int>( "\uFEFF42", out int bom );     // true, 42
CharSpanParser.TryParse<char>( "'A'", out char c );          // true, A
```

**Notes**

- Quotes are removed only in pairs; `"42'` is not cleaned to `42`.
- Pass `isClean: false` to disable cleaning when the original whitespace must be kept.
- `TryParse<T>` cleans by default; the specific `TryParseXxx` methods do not.


##### Number text

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Integers**

Supported text forms:

- Optional leading `+` / `-`.
- ASCII digits.
- Thousands separators are allowed in the integer part; the grouping position is not strictly validated, so both `1,2,3` and `1,2,3,456` are accepted.
- At most one decimal point; the digits after it are truncated for integer targets: `1.9 -> 1`, `-1.9 -> -1`, `1. -> 1`.
- The `0x` / `0X` prefix is parsed as hexadecimal; only unsigned values are supported, `-0x10` is not recognized.
- For unsigned types `-0` parses to `0`; any other negative value returns `false`.

Parse order:

1. Custom state-machine fast path.
2. Thousands-grouping path.
3. `0x` hexadecimal path.
4. BCL `TryParse( Integer | AllowThousands, InvariantCulture )`.
5. BCL parsing after truncating the single decimal point.

When the fast path reports `Invalid`/`Overflow` the result is returned directly; ambiguous forms such as thousands separators continue to fall back to the BCL.

```csharp
SafeConvert.TryToInt32( "1,234.56", out int a );    // 1234
SafeConvert.TryToInt32( "0x10", out int b );        // 16
SafeConvert.TryToInt32( "-12.9", out int c );       // -12
SafeConvert.TryToInt32( "0xFFFFFFFF", out int d );  // -1 (two's complement)
SafeConvert.TryToInt32( "1.2.3", out int e );       // false
```

**Floating point**

- Simple decimals take the custom fast path: optional sign, integer digits, decimal point, fractional digits and thousands separators in the integer part.
- The `double` fast path requires at most 22 fractional digits and a mantissa ≤ `2^53`; `float` requires at most 10 fractional digits and a mantissa ≤ `2^24`.
- Pure integers are converted directly, without building a fraction first.
- Exponents, `NaN`, `Infinity`, very long mantissas, multiple decimal points and invalid characters fall back to the BCL with `Float | AllowThousands`.
- `-0` keeps the negative zero.

```csharp
SafeConvert.TryToDouble( "1,234.5", out double a ); // 1234.5
SafeConvert.TryToDouble( "1.25E+3", out double b ); // 1250
```

**decimal**

- The mantissa is first accumulated in a `ulong`; beyond `10^18` it is promoted to `UInt128`, with an upper bound of `2^96-1`.
- At most 28 fractional digits; when the mantissa overflows and fractional digits are present it falls back to the BCL, which may recover the value by rounding.
- Pure integers above the limit, repeated decimal points, misplaced commas and invalid characters fail immediately.
- Exponents are not supported; `1e5` returns `false`.
- The input scale is preserved: `0.0000` has a scale of 4.

```csharp
SafeConvert.TryToDecimal( "0.0000", out decimal a ); // 0.0000
SafeConvert.TryToDecimal( "1.2300", out decimal b ); // 1.2300
SafeConvert.TryToDecimal( "1e5", out decimal c );     // false
```


##### Boolean text

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

The following texts are accepted, case-insensitively:

| Text | Result |
|---|---|
| `1`, `yes`, `true` | `true` |
| `0`, `no`, `false` | `false` |

- The length must match exactly; `01`, `on`, `off`, `t`, `y` and `2` all return `false`.
- There is no numeric fallback; `"1.0"` returns `false`.
- The generic `TryParse<T>` strips leading/trailing whitespace and quotes; calling `TryParseBool` directly does not clean.

```csharp
SafeConvert.TryToBool( "YES", out bool a );  // true, true
SafeConvert.TryToBool( "2", out bool b );    // false, false
SafeConvert.TryToBool( "'0'", out bool c );  // true, false
```


##### Date and time text

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**DateTime**

Parse order:

1. Unix timestamp: pure digits of length ≥ 10; 10 digits are seconds, 11-13 digits are milliseconds.
2. Compact formats: 8 digits `yyyyMMdd`, 14 digits `yyyyMMddHHmmss`.
3. 19-character ISO: `yyyy-MM-dd HH:mm:ss`, `yyyy-MM-ddTHH:mm:ss`, `yyyy/MM/dd HH:mm:ss`, etc.
4. 10-character date only: `yyyy-MM-dd`, `yyyy/MM/dd`.
5. BCL `DateTime.TryParse( InvariantCulture, AllowWhiteSpaces )`.
6. Compact formats are retried with `TryParseExact`.

- When the structure matches exactly but a component is invalid (such as `2023-99-99`), `false` is returned without falling back to the BCL.
- Successful results are normalized by `TimeConvert.Normalize`.
- A 10-digit number is interpreted as Unix seconds first; `2024010112` is not a compact date.

```csharp
SafeConvert.TryToDateTime( "2023-01-15 12:34:56", out DateTime a );
SafeConvert.TryToDateTime( "20230115123456", out DateTime b );
SafeConvert.TryToDateTime( "1673757296", out DateTime c ); // Unix seconds
```

**DateTimeOffset**

Parse order:

1. Unix timestamp.
2. Compact 8/14 digits without a time zone, interpreted in the local time zone (as UTC when `UnspecifiedIsUtc` is on).
3. ISO with offset: 19-character date and time plus `Z`/`z` (20 characters) or `±HH:mm` (25 characters).
4. 19-character ISO without offset, no time zone, interpreted in the local time zone (as UTC when `UnspecifiedIsUtc` is on).
5. 10-character date only, no time zone, interpreted in the local time zone (as UTC when `UnspecifiedIsUtc` is on).
6. BCL `DateTimeOffset.TryParse`.

- The offset limit is `±14:00`; `+14:01`, `+15:00` and `+08:60` fail immediately.
- When the structure matches but a component or the offset is invalid, `false` is returned directly.
- Text without a time zone is interpreted in the local time zone, or as UTC when `TimeConvert.UnspecifiedIsUtc = true`; BCL fallback forms such as fractional seconds and non-ISO formats follow the same switch, while text with an explicit offset is unaffected.
- Results are normalized to the local time zone by default, or to UTC when `TimeConvert.IsUseUtc = true`.
- The BCL fallback of `ByteSpanParser` is limited to 256 bytes.

```csharp
SafeConvert.TryToDateTimeOffset( "2023-01-15T12:34:56+08:00", out DateTimeOffset a );
SafeConvert.TryToDateTimeOffset( "2023-01-15T12:34:56Z", out DateTimeOffset b );
```

```text
a = 2023-01-15 12:34:56 +08:00
b = 2023-01-15 20:34:56 +08:00   // the default local time zone is GMT+8
```


##### DateOnly and TimeOnly

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**DateOnly**

- Compact 8/14-digit formats: the 14-digit form also validates the time components; only the date part is taken.
- 10-character ISO date: `yyyy-MM-dd`, `yyyy/MM/dd`.
- 19 characters with `yyyy-MM-ddTHH:mm:ss` / `t` separator: only the date part is taken.
- 19-character date and time separated by a space returns `false`, consistent with the BCL.
- When the structure matches but a component is invalid, `false` is returned directly.
- Other formats fall back to the BCL `DateOnly.TryParse`.

```csharp
SafeConvert.TryToDateOnly( "2023-01-15", out DateOnly a );
SafeConvert.TryToDateOnly( "20230115", out DateOnly b );
SafeConvert.TryToDateOnly( "2023-01-15T12:34:56", out DateOnly c );
```

**TimeOnly**

- 19-character ISO date and time: the time part is taken.
- `H:mm`, `H:mm:ss`, `H:mm:ss.f...`: 1-2 digit hours, minutes and seconds, with 1-7 fractional-second digits.
- 8 or more fractional-second digits fall back to the BCL, which performs the rounding.
- `12:34.` is accepted as 0 fractional seconds; `12:30.5` (no seconds) falls back to the BCL.
- Out-of-range components (such as `24:00:00`) return `false` directly.
- AM/PM and other formats fall back to the BCL `TimeOnly.TryParse`.

```csharp
SafeConvert.TryToTimeOnly( "12:30", out TimeOnly a );
SafeConvert.TryToTimeOnly( "12:34:56.123", out TimeOnly b );
SafeConvert.TryToTimeOnly( "2023-01-15T12:34:56", out TimeOnly c );
```


##### TimeSpan text

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Purpose**: parsing Duration syntax and BCL standard formats.

Duration syntax:

- Units: `d`, `h`, `m`, `s`, `ms`, case-insensitive.
- Each component is `number[.number]unit`; the number part only allows ASCII digits and at most one decimal point.
- Multiple components can be concatenated: `1h30m`, `1d2h3m4s`.
- Whitespace is allowed between components and between a number and its unit.
- An optional global `+` / `-` may appear only at the very beginning.
- Fractional components are converted with `double` semantics and checked for overflow.
- Integer components are multiplied exactly into ticks when the product does not exceed `2^52`; beyond that they fall back to `double` semantics.
- Returns `false` when the sum of the components exceeds `long.MaxValue`.

When parsing fails it falls back to the BCL `TimeSpan.TryParse( InvariantCulture )`, therefore:

- `"10"` means 10 days under BCL semantics.
- `"01:30:00"` and `"1:30"` are parsed as BCL standard formats.
- `"not-a-duration"` returns `false`.

The transcoding/standard fallback of `ByteSpanParser` is limited to 4096 bytes; all-ASCII integer durations without a decimal point are parsed directly from bytes and are not affected by that limit.

```csharp
SafeConvert.TryToTimeSpan( "1h30m", out TimeSpan a );      // 01:30:00
SafeConvert.TryToTimeSpan( "1.5h", out TimeSpan b );       // 01:30:00
SafeConvert.TryToTimeSpan( "-1h30m10s", out TimeSpan c );  // -01:30:10
SafeConvert.TryToTimeSpan( "1:30", out TimeSpan d );       // 01:30:00
SafeConvert.TryToTimeSpan( "1,5h", out TimeSpan e );       // false (a comma is not a decimal point)
```


##### Guid text

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

Supports the BCL `N`, `D`, `B`, `P` and `X` formats, as well as the `0x` prefix followed by 32 hexadecimal digits.

- The generic `TryParse<T>` / `SafeConvert` clean leading/trailing whitespace, BOM and quotes first; calling `TryParseGuid` directly does not clean.
- The `0x` prefix is parsed as the 32-digit `N` format.
- The UTF-8 standard formats of `ByteSpanParser` go through `Utf8Parser` or `Guid.TryParse(ReadOnlySpan<byte>)` with zero allocation.
- Other formats fall back to character parsing; `ByteSpanParser` enforces a 256-byte limit before falling back.

```csharp
SafeConvert.TryToGuid( "0f8fad5b-d9cb-469f-a165-70867728950e", out Guid a );
SafeConvert.TryToGuid( "0f8fad5bd9cb469fa16570867728950e", out Guid b );
SafeConvert.TryToGuid( "0x0f8fad5bd9cb469fa16570867728950e", out Guid c );
```


##### char text

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Character entry**

- After cleaning, the generic `TryParse<T>` requires a length of exactly 1; calling `TryParseChar` directly does not clean. A surrogate pair of length 2 is not recognized.
- Whitespace, an empty string and multiple characters return `false`.

**UTF-8 byte entry**

- Single-byte ASCII is converted directly.
- Valid 2-byte (`C2`-`DF`) and 3-byte (`E0`-`EF`) sequences are decoded by hand.
- 4 bytes or more return `false` directly; non-BMP characters cannot be parsed as `char`.
- Invalid, truncated and overlong encodings fall back to `Encoding.UTF8.GetChars`, keeping the U+FFFD replacement semantics; it succeeds if the decoded result is exactly 1 character.
- This means some invalid bytes may successfully return U+FFFD instead of failing.

```csharp
CharSpanParser.TryParseChar( "A", out char a );                    // A
CharSpanParser.TryParseChar( "中", out char b );                   // 中
ByteSpanParser.TryParseChar( "中"u8, out char c );                 // 中
ByteSpanParser.TryParseChar( new byte[] { 0x80 }, out char d );    // may be U+FFFD
```


##### <a id="stringbyte-与-object"></a>string, byte\[\] and object

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**string target**

- The character entry copies the text into a `string`; the generic `TryParse<T>` cleans it first.
- The byte entry decodes UTF-8 and replaces invalid sequences with U+FFFD.
- The generic `TryParse<T>` returns `false` for empty input; calling `CharSpanParser.TryParseString` / `ByteSpanParser.TryParseString` directly returns `string.Empty` for empty input.

**byte[] target**

- Character entry: encodes the text as a UTF-8 byte array; the generic `TryParse<T>` cleans it first.
- Byte entry: copies the input bytes as they are.
- This is not hexadecimal parsing; `"0AFF"` yields the ASCII bytes `30 41 46 46`.
- For hexadecimal use `BufferConvert.ToBytesFromHex` / `TryToBytesFromHex` / `ToBytesAuto`.

**object inference**

The inference order of `CharSpanParser.TryParse<object>` / `ByteSpanParser.TryParse<object>`:

1. Empty input → `string.Empty` (only when calling `TryParseObject` directly).
2. `1`/`0`/`yes`/`no`/`true`/`false` → `bool`.
3. Numeric shape → `int` → `long` → `ulong` → `double`.
4. `NaN` / `Infinity` → `double`.
5. Guid shape → `Guid`.
6. Text without ASCII digits → `string`.
7. Duration shape (`d/h/m/s`) → `TimeSpan`.
8. `DateTime`.
9. `DateTimeOffset`.
10. Duration shape containing `:` → `TimeSpan`.
11. Fallback `string`.

Consequences:

- `"1"` is inferred as `bool`, not `int`.
- `"1.5"` is inferred as `double`.
- `decimal` and `float` are never inferred.
- `"123456789012345678901"` exceeds `ulong`, so it is inferred as `double` and loses precision.
- `"10:30"` is usually parsed by `DateTime` as a time of the current day, not as a `TimeSpan`.
- `"0xFFFFFFFF"` is inferred as `int -1`.


### ByteSpanParser

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

Purpose: parse `ReadOnlySpan<byte>` UTF-8 text and convert it to the specified type without allocating an intermediate string.

#### <a id="bytespan-方法"></a>Methods

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**API**

| Method | Description |
|---|---|
| `TryParse<T>( ReadOnlySpan<byte> input, out T result )` | Text to the target type, main entry point |
| `TryParse<T>( ReadOnlySpan<byte> input, bool isClean, out T result )` | Text to the target type with cleaning optionally disabled, main entry point |
| `TryParseBool( ReadOnlySpan<byte> value, out bool result )` | Parse bool |
| `TryParseSByte( ReadOnlySpan<byte> value, out sbyte result )` | Parse sbyte |
| `TryParseByte( ReadOnlySpan<byte> value, out byte result )` | Parse byte |
| `TryParseInt16( ReadOnlySpan<byte> value, out short result )` | Parse short |
| `TryParseUInt16( ReadOnlySpan<byte> value, out ushort result )` | Parse ushort |
| `TryParseInt32( ReadOnlySpan<byte> value, out int result )` | Parse int |
| `TryParseUInt32( ReadOnlySpan<byte> value, out uint result )` | Parse uint |
| `TryParseInt64( ReadOnlySpan<byte> value, out long result )` | Parse long |
| `TryParseUInt64( ReadOnlySpan<byte> value, out ulong result )` | Parse ulong |
| `TryParseSingle( ReadOnlySpan<byte> value, out float result )` | Parse float |
| `TryParseDouble( ReadOnlySpan<byte> value, out double result )` | Parse double |
| `TryParseDecimal( ReadOnlySpan<byte> value, out decimal result )` | Parse decimal |
| `TryParseChar( ReadOnlySpan<byte> value, out char result )` | Parse char |
| `TryParseDateTime( ReadOnlySpan<byte> value, out DateTime result )` | Parse DateTime |
| `TryParseDateTimeOffset( ReadOnlySpan<byte> value, out DateTimeOffset result )` | Parse DateTimeOffset |
| `TryParseDateOnly( ReadOnlySpan<byte> value, out DateOnly result )` | Parse DateOnly |
| `TryParseTimeOnly( ReadOnlySpan<byte> value, out TimeOnly result )` | Parse TimeOnly |
| `TryParseTimeSpan( ReadOnlySpan<byte> value, out TimeSpan result )` | Parse TimeSpan |
| `TryParseGuid( ReadOnlySpan<byte> input, out Guid result )` | Parse Guid |
| `TryParseBytes( ReadOnlySpan<byte> value, out byte[] result )` | Parse byte[] |
| `TryParseString( ReadOnlySpan<byte> value, out string result )` | Parse string |
| `TryParseObject( ReadOnlySpan<byte> value, out object result )` | Text to object |

##### <a id="bytespan-tryparse"></a>TryParse&lt;T&gt;

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Signature**

```csharp
public static bool TryParse<T>( ReadOnlySpan<byte> input, out T result )
public static bool TryParse<T>( ReadOnlySpan<byte> input, bool isClean, out T result )
```

**Example**

```csharp
ByteSpanParser.TryParse<int>( " 42 "u8, out int value );  // true, 42
ByteSpanParser.TryParse<int>( "42"u8, false, out int raw ); // true, 42
```

##### <a id="bytespan-tryparsebool"></a>TryParseBool

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Signature**

```csharp
public static bool TryParseBool( ReadOnlySpan<byte> value, out bool result )
```

**Example**

```csharp
ByteSpanParser.TryParseBool( "yes"u8, out bool value ); // true, true
```

##### <a id="bytespan-tryparsesbyte"></a>TryParseSByte

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Signature**

```csharp
public static bool TryParseSByte( ReadOnlySpan<byte> value, out sbyte result )
```

**Example**

```csharp
ByteSpanParser.TryParseSByte( "-12"u8, out sbyte value ); // true, -12
```

##### <a id="bytespan-tryparsebyte"></a>TryParseByte

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Signature**

```csharp
public static bool TryParseByte( ReadOnlySpan<byte> value, out byte result )
```

**Example**

```csharp
ByteSpanParser.TryParseByte( "255"u8, out byte value ); // true, 255
```

##### <a id="bytespan-tryparseint16"></a>TryParseInt16

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Signature**

```csharp
public static bool TryParseInt16( ReadOnlySpan<byte> value, out short result )
```

**Example**

```csharp
ByteSpanParser.TryParseInt16( "-1234"u8, out short value ); // true, -1234
```

##### <a id="bytespan-tryparseuint16"></a>TryParseUInt16

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Signature**

```csharp
public static bool TryParseUInt16( ReadOnlySpan<byte> value, out ushort result )
```

**Example**

```csharp
ByteSpanParser.TryParseUInt16( "65535"u8, out ushort value ); // true, 65535
```

##### <a id="bytespan-tryparseint32"></a>TryParseInt32

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Signature**

```csharp
public static bool TryParseInt32( ReadOnlySpan<byte> value, out int result )
```

**Example**

```csharp
ByteSpanParser.TryParseInt32( "1,234"u8, out int value ); // true, 1234
```

##### <a id="bytespan-tryparseuint32"></a>TryParseUInt32

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Signature**

```csharp
public static bool TryParseUInt32( ReadOnlySpan<byte> value, out uint result )
```

**Example**

```csharp
ByteSpanParser.TryParseUInt32( "4000000000"u8, out uint value ); // true, 4000000000
```

##### <a id="bytespan-tryparseint64"></a>TryParseInt64

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Signature**

```csharp
public static bool TryParseInt64( ReadOnlySpan<byte> value, out long result )
```

**Example**

```csharp
ByteSpanParser.TryParseInt64( "-1234567890123"u8, out long value ); // true, -1234567890123
```

##### <a id="bytespan-tryparseuint64"></a>TryParseUInt64

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Signature**

```csharp
public static bool TryParseUInt64( ReadOnlySpan<byte> value, out ulong result )
```

**Example**

```csharp
ByteSpanParser.TryParseUInt64( "12345678901234567890"u8, out ulong value ); // true, 12345678901234567890
```

##### <a id="bytespan-tryparsesingle"></a>TryParseSingle

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Signature**

```csharp
public static bool TryParseSingle( ReadOnlySpan<byte> value, out float result )
```

**Example**

```csharp
ByteSpanParser.TryParseSingle( "1.5"u8, out float value ); // true, 1.5
```

##### <a id="bytespan-tryparsedouble"></a>TryParseDouble

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Signature**

```csharp
public static bool TryParseDouble( ReadOnlySpan<byte> value, out double result )
```

**Example**

```csharp
ByteSpanParser.TryParseDouble( "1,234.5"u8, out double value ); // true, 1234.5
```

##### <a id="bytespan-tryparsedecimal"></a>TryParseDecimal

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Signature**

```csharp
public static bool TryParseDecimal( ReadOnlySpan<byte> value, out decimal result )
```

**Example**

```csharp
ByteSpanParser.TryParseDecimal( "1.2300"u8, out decimal value ); // true, 1.2300
```

##### <a id="bytespan-tryparsechar"></a>TryParseChar

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Signature**

```csharp
public static bool TryParseChar( ReadOnlySpan<byte> value, out char result )
```

**Example**

```csharp
ByteSpanParser.TryParseChar( "A"u8, out char value ); // true, 'A'
```

##### <a id="bytespan-tryparsedatetime"></a>TryParseDateTime

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Signature**

```csharp
public static bool TryParseDateTime( ReadOnlySpan<byte> value, out DateTime result )
```

**Example**

```csharp
ByteSpanParser.TryParseDateTime( "2023-01-15T12:34:56"u8, out DateTime value ); // true
```

##### <a id="bytespan-tryparsedatetimeoffset"></a>TryParseDateTimeOffset

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Signature**

```csharp
public static bool TryParseDateTimeOffset( ReadOnlySpan<byte> value, out DateTimeOffset result )
```

**Example**

```csharp
ByteSpanParser.TryParseDateTimeOffset( "2023-01-15T12:34:56+08:00"u8, out DateTimeOffset value ); // true
```

##### <a id="bytespan-tryparsedateonly"></a>TryParseDateOnly

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Signature**

```csharp
public static bool TryParseDateOnly( ReadOnlySpan<byte> value, out DateOnly result )
```

**Example**

```csharp
ByteSpanParser.TryParseDateOnly( "2023-01-15"u8, out DateOnly value ); // true
```

##### <a id="bytespan-tryparsetimeonly"></a>TryParseTimeOnly

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Signature**

```csharp
public static bool TryParseTimeOnly( ReadOnlySpan<byte> value, out TimeOnly result )
```

**Example**

```csharp
ByteSpanParser.TryParseTimeOnly( "12:34:56"u8, out TimeOnly value ); // true
```

##### <a id="bytespan-tryparsetimespan"></a>TryParseTimeSpan

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Signature**

```csharp
public static bool TryParseTimeSpan( ReadOnlySpan<byte> value, out TimeSpan result )
```

**Example**

```csharp
ByteSpanParser.TryParseTimeSpan( "1h30m"u8, out TimeSpan value ); // true, 01:30:00
```

##### <a id="bytespan-tryparseguid"></a>TryParseGuid

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Signature**

```csharp
public static bool TryParseGuid( ReadOnlySpan<byte> input, out Guid result )
```

**Example**

```csharp
ByteSpanParser.TryParseGuid( "0f8fad5b-d9cb-469f-a165-70867728950e"u8, out Guid value ); // true
```

##### <a id="bytespan-tryparsebytes"></a>TryParseBytes

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Signature**

```csharp
public static bool TryParseBytes( ReadOnlySpan<byte> value, out byte[] result )
```

**Example**

```csharp
ByteSpanParser.TryParseBytes( "abc"u8, out byte[] value ); // true, 61 62 63
```

##### <a id="bytespan-tryparsestring"></a>TryParseString

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Signature**

```csharp
public static bool TryParseString( ReadOnlySpan<byte> value, out string result )
```

**Example**

```csharp
ByteSpanParser.TryParseString( "hello"u8, out string value ); // true, "hello"
```

##### <a id="bytespan-tryparseobject"></a>TryParseObject

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Signature**

```csharp
public static bool TryParseObject( ReadOnlySpan<byte> value, out object result )
```

**Example**

```csharp
ByteSpanParser.TryParseObject( "42"u8, out object value ); // true, 42(int)
```

#### <a id="bytespan-解析规则"></a>Parsing rules

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

##### <a id="bytespan-清洗规则"></a>Cleaning rules

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

The generic `TryParse<T>` of `ByteSpanParser` cleans the input before parsing by default; the public specialized methods such as `TryParseBool` / `TryParseDateTime` do not clean.

Cleaning is done by `SpanCleaner.Clean` and only runs when the first or last byte is cleanable:

- Removes leading and trailing: spaces, `\t`, `\n`, `\r` and the UTF-8 BOM (`EF BB BF`).
- Removes paired quotes: `"`, `'`, `` ` ``; they are removed only when the first and last bytes match and form a pair.

```csharp
ByteSpanParser.TryParse<int>( "  \"42\"  "u8, out int value ); // true, 42
ByteSpanParser.TryParse<int>( "\uFEFF42"u8, out int bom );     // true, 42
ByteSpanParser.TryParse<char>( "'A'"u8, out char c );          // true, A
```

**Notes**

- Quotes are removed only in pairs; `"42'` is not cleaned to `42`.
- Pass `isClean: false` to disable cleaning when the original whitespace must be kept.
- `TryParse<T>` cleans by default; the specific `TryParseXxx` methods do not.


##### <a id="bytespan-数字文本"></a>Number text

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Integers**

Supported text forms:

- Optional leading `+` / `-`.
- ASCII digits.
- Thousands separators are allowed in the integer part; the grouping position is not strictly validated, so both `1,2,3` and `1,2,3,456` are accepted.
- At most one decimal point; the digits after it are truncated for integer targets: `1.9 -> 1`, `-1.9 -> -1`, `1. -> 1`.
- The `0x` / `0X` prefix is parsed as hexadecimal; only unsigned values are supported, `-0x10` is not recognized.
- For unsigned types `-0` parses to `0`; any other negative value returns `false`.

Parse order:

1. Custom fast path (state machine or AsciiNumberParser).
2. Thousands-grouping path.
3. `0x` hexadecimal path.
4. BCL `TryParse`.
5. BCL parsing after truncating the single decimal point.

When the fast path reports `Invalid`/`Overflow` the result is returned directly; ambiguous forms such as thousands separators continue to fall back to the BCL.

```csharp
ByteSpanParser.TryParseInt32( "1,234.56"u8, out int a );    // true, 1234
ByteSpanParser.TryParseInt32( "0x10"u8, out int b );        // true, 16
ByteSpanParser.TryParseInt32( "-12.9"u8, out int c );       // true, -12
ByteSpanParser.TryParseInt32( "0xFFFFFFFF"u8, out int d );  // true, -1 (two's complement)
ByteSpanParser.TryParseInt32( "1.2.3"u8, out int e );       // false
```

**Floating point**

- Simple decimals take the custom fast path: optional sign, integer digits, decimal point, fractional digits and thousands separators in the integer part.
- The `double` fast path requires at most 22 fractional digits and a mantissa ≤ `2^53`; `float` requires at most 10 fractional digits and a mantissa ≤ `2^24`.
- Pure integers are converted directly, without building a fraction first.
- Exponents, `NaN`, `Infinity`, very long mantissas, multiple decimal points and invalid characters fall back to the BCL with `Float | AllowThousands`.
- `-0` keeps the negative zero.

```csharp
ByteSpanParser.TryParseDouble( "1,234.5"u8, out double a ); // true, 1234.5
ByteSpanParser.TryParseDouble( "1.25E+3"u8, out double b ); // true, 1250
```

**decimal**

- The mantissa is first accumulated in a `ulong`; beyond `10^18` it is promoted to `UInt128`, with an upper bound of `2^96-1`.
- At most 28 fractional digits; when the mantissa overflows and fractional digits are present it falls back to the BCL, which may recover the value by rounding.
- Pure integers above the limit, repeated decimal points, misplaced commas and invalid characters fail immediately.
- Exponents are not supported; `1e5` returns `false`.
- The input scale is preserved: `0.0000` has a scale of 4.

```csharp
ByteSpanParser.TryParseDecimal( "0.0000"u8, out decimal a ); // true, 0.0000
ByteSpanParser.TryParseDecimal( "1.2300"u8, out decimal b ); // true, 1.2300
ByteSpanParser.TryParseDecimal( "1e5"u8, out decimal c );     // false
```


##### <a id="bytespan-布尔文本"></a>Boolean text

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

The following texts are accepted, case-insensitively:

| Text | Result |
|---|---|
| `1`, `yes`, `true` | `true` |
| `0`, `no`, `false` | `false` |

- The length must match exactly; `01`, `on`, `off`, `t`, `y` and `2` all return `false`.
- There is no numeric fallback; `"1.0"` returns `false`.
- `TryParseBool` does not clean the input; bytes with leading/trailing whitespace or quotes need the generic `TryParse<T>`.

```csharp
ByteSpanParser.TryParseBool( "YES"u8, out bool a );  // true, true
ByteSpanParser.TryParseBool( "2"u8, out bool b );    // false, false
ByteSpanParser.TryParse<bool>( "'0'"u8, out bool c );      // true, false
```


##### <a id="bytespan-日期时间文本"></a>Date and time text

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**DateTime**

Parse order:

1. Unix timestamp: pure digits of length ≥ 10; 10 digits are seconds, 11-13 digits are milliseconds.
2. Compact formats: 8 digits `yyyyMMdd`, 14 digits `yyyyMMddHHmmss`.
3. 19-character ISO: `yyyy-MM-dd HH:mm:ss`, `yyyy-MM-ddTHH:mm:ss`, `yyyy/MM/dd HH:mm:ss`, etc.
4. 10-character date only: `yyyy-MM-dd`, `yyyy/MM/dd`.
5. BCL `DateTime.TryParse( InvariantCulture, AllowWhiteSpaces )`.
6. Compact formats are retried with `TryParseExact`.

- When the structure matches exactly but a component is invalid (such as `2023-99-99`), `false` is returned without falling back to the BCL.
- Successful results are normalized by `TimeConvert.Normalize`.
- A 10-digit number is interpreted as Unix seconds first; `2024010112` is not a compact date.

```csharp
ByteSpanParser.TryParseDateTime( "2023-01-15 12:34:56"u8, out DateTime a );
ByteSpanParser.TryParseDateTime( "20230115123456"u8, out DateTime b );
ByteSpanParser.TryParseDateTime( "1673757296"u8, out DateTime c ); // Unix seconds
```

**DateTimeOffset**

Parse order:

1. Unix timestamp.
2. Compact 8/14 digits without a time zone, interpreted in the local time zone (as UTC when `UnspecifiedIsUtc` is on).
3. ISO with offset: 19-character date and time plus `Z`/`z` (20 characters) or `±HH:mm` (25 characters).
4. 19-character ISO without offset, no time zone, interpreted in the local time zone (as UTC when `UnspecifiedIsUtc` is on).
5. 10-character date only, no time zone, interpreted in the local time zone (as UTC when `UnspecifiedIsUtc` is on).
6. BCL `DateTimeOffset.TryParse`.

- The offset limit is `±14:00`; `+14:01`, `+15:00` and `+08:60` fail immediately.
- When the structure matches but a component or the offset is invalid, `false` is returned directly.
- Text without a time zone is interpreted in the local time zone, or as UTC when `TimeConvert.UnspecifiedIsUtc = true`; BCL fallback forms such as fractional seconds and non-ISO formats follow the same switch, while text with an explicit offset is unaffected.
- Results are normalized to the local time zone by default, or to UTC when `TimeConvert.IsUseUtc = true`.
- The BCL fallback is limited to 256 bytes.

```csharp
ByteSpanParser.TryParseDateTimeOffset( "2023-01-15T12:34:56+08:00"u8, out DateTimeOffset a );
ByteSpanParser.TryParseDateTimeOffset( "2023-01-15T12:34:56Z"u8, out DateTimeOffset b );
```

```text
a = 2023-01-15 12:34:56 +08:00
b = 2023-01-15 20:34:56 +08:00   // the default local time zone is GMT+8
```


##### <a id="bytespan-dateonly-与-timeonly"></a>DateOnly and TimeOnly

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**DateOnly**

- Compact 8/14-digit formats: the 14-digit form also validates the time components; only the date part is taken.
- 10-character ISO date: `yyyy-MM-dd`, `yyyy/MM/dd`.
- 19 characters with `yyyy-MM-ddTHH:mm:ss` / `t` separator: only the date part is taken.
- 19-character date and time separated by a space returns `false`, consistent with the BCL.
- When the structure matches but a component is invalid, `false` is returned directly.
- Other formats fall back to the BCL `DateOnly.TryParse`.

```csharp
ByteSpanParser.TryParseDateOnly( "2023-01-15"u8, out DateOnly a );
ByteSpanParser.TryParseDateOnly( "20230115"u8, out DateOnly b );
ByteSpanParser.TryParseDateOnly( "2023-01-15T12:34:56"u8, out DateOnly c );
```

**TimeOnly**

- 19-character ISO date and time: the time part is taken.
- `H:mm`, `H:mm:ss`, `H:mm:ss.f...`: 1-2 digit hours, minutes and seconds, with 1-7 fractional-second digits.
- 8 or more fractional-second digits fall back to the BCL, which performs the rounding.
- `12:34.` is accepted as 0 fractional seconds; `12:30.5` (no seconds) falls back to the BCL.
- Out-of-range components (such as `24:00:00`) return `false` directly.
- AM/PM and other formats fall back to the BCL `TimeOnly.TryParse`.

```csharp
ByteSpanParser.TryParseTimeOnly( "12:30"u8, out TimeOnly a );
ByteSpanParser.TryParseTimeOnly( "12:34:56.123"u8, out TimeOnly b );
ByteSpanParser.TryParseTimeOnly( "2023-01-15T12:34:56"u8, out TimeOnly c );
```


##### <a id="bytespan-timespan-文本"></a>TimeSpan text

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

Duration syntax:

- Units: `d`, `h`, `m`, `s`, `ms`, case-insensitive.
- Each component is `number[.number]unit`; the number part only allows ASCII digits and at most one decimal point.
- Multiple components can be concatenated: `1h30m`, `1d2h3m4s`.
- Whitespace is allowed between components and between a number and its unit.
- An optional global `+` / `-` may appear only at the very beginning.
- Fractional components are converted with `double` semantics and checked for overflow.
- Integer components are multiplied exactly into ticks when the product does not exceed `2^52`; beyond that they fall back to `double` semantics.
- Returns `false` when the sum of the components exceeds `long.MaxValue`.

When parsing fails it falls back to the BCL `TimeSpan.TryParse( InvariantCulture )`, therefore:

- `"10"` means 10 days under BCL semantics.
- `"01:30:00"` and `"1:30"` are parsed as BCL standard formats.
- `"not-a-duration"` returns `false`.

The transcoding/standard fallback is limited to 4096 bytes; all-ASCII integer durations without a decimal point are parsed directly from bytes and are not affected by that limit.

```csharp
ByteSpanParser.TryParseTimeSpan( "1h30m"u8, out TimeSpan a );      // true, 01:30:00
ByteSpanParser.TryParseTimeSpan( "1.5h"u8, out TimeSpan b );       // true, 01:30:00
ByteSpanParser.TryParseTimeSpan( "-1h30m10s"u8, out TimeSpan c );  // true, -01:30:10
ByteSpanParser.TryParseTimeSpan( "1:30"u8, out TimeSpan d );       // true, 01:30:00
ByteSpanParser.TryParseTimeSpan( "1,5h"u8, out TimeSpan e );       // false (a comma is not a decimal point)
```


##### <a id="bytespan-guid-文本"></a>Guid text

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

Supports the BCL `N`, `D`, `B`, `P` and `X` formats, as well as the `0x` prefix followed by 32 hexadecimal digits.

- The UTF-8 standard formats go through `Utf8Parser` or `Guid.TryParse(ReadOnlySpan<byte>)` with zero allocation.
- The `0x` prefix is parsed as the 32-digit `N` format.
- Other formats fall back to character parsing, with a 256-byte limit before the fallback.

```csharp
ByteSpanParser.TryParseGuid( "0f8fad5b-d9cb-469f-a165-70867728950e"u8, out Guid a );
ByteSpanParser.TryParseGuid( "0f8fad5bd9cb469fa16570867728950e"u8, out Guid b );
ByteSpanParser.TryParseGuid( "0x0f8fad5bd9cb469fa16570867728950e"u8, out Guid c );
```


##### <a id="bytespan-char-文本"></a>char text

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

- Single-byte ASCII is converted directly.
- Valid 2-byte (`C2`-`DF`) and 3-byte (`E0`-`EF`) sequences are decoded by hand.
- 4 bytes or more return `false` directly; non-BMP characters cannot be parsed as `char`.
- Invalid, truncated and overlong encodings fall back to `Encoding.UTF8.GetChars`, keeping the U+FFFD replacement semantics; it succeeds if the decoded result is exactly 1 character.
- This means some invalid bytes may successfully return U+FFFD instead of failing.

```csharp
ByteSpanParser.TryParseChar( "A"u8, out char a );                    // A
ByteSpanParser.TryParseChar( "中"u8, out char b );                   // 中
ByteSpanParser.TryParseChar( new byte[] { 0x80 }, out char c );      // may be U+FFFD
```


##### <a id="bytespan-stringbyte-与-object"></a>string, byte\[\] and object

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**string target**

- Decodes UTF-8 and replaces invalid sequences with U+FFFD.
- The generic `TryParse<T>` returns `false` for empty input; calling `TryParseString` directly returns `string.Empty` for empty bytes.

**byte[] target**

- Copies the input bytes as they are.
- This is not hexadecimal parsing; `"0AFF"u8` yields the ASCII bytes `30 41 46 46`.
- For hexadecimal use `BufferConvert.ToBytesFromHex` / `TryToBytesFromHex` / `ToBytesAuto`.

**object inference**

The inference order of `ByteSpanParser.TryParse<object>` / `TryParseObject`:

1. Empty input → `string.Empty` (only when calling `TryParseObject` directly).
2. `1`/`0`/`yes`/`no`/`true`/`false` → `bool`.
3. Numeric shape → `int` → `long` → `ulong` → `double`.
4. `NaN` / `Infinity` → `double`.
5. Guid shape → `Guid`.
6. Text without ASCII digits → `string`.
7. Duration shape (`d/h/m/s`) → `TimeSpan`.
8. `DateTime`.
9. `DateTimeOffset`.
10. Duration shape containing `:` → `TimeSpan`.
11. Fallback `string`.

Consequences:

- `"1"` is inferred as `bool`, not `int`.
- `"1.5"` is inferred as `double`.
- `decimal` and `float` are never inferred.
- `"123456789012345678901"` exceeds `ulong`, so it is inferred as `double` and loses precision.
- `"10:30"` is usually parsed by `DateTime` as a time of the current day, not as a `TimeSpan`.
- `"0xFFFFFFFF"` is inferred as `int -1`.

```csharp
ByteSpanParser.TryParseObject( "true"u8, out object c ); // true, true(bool)
```


### EnumParser

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

EnumParser is an enum parser generated at compile time by the source generator.

Purpose:

- Parse enum instances from enum text or enum values
- Read enum values from enum text or enum instances
- Check whether an enum value is defined
- Read the numeric value and description of an enum member
- Get information about all members

**API**

| Method | Description |
|---|---|
| `TryParse<TEnum>( ReadOnlySpan<byte> input, out TEnum result )` | Enum text or enum value to an enum instance |
| `TryParseFromObject<TEnum>( object input, out TEnum result )` | Boxed text, integer or enum instance to an enum instance |
| `IsDefined<TEnum>( int input )` | Check whether an enum value is defined |
| `TryGetNumericValue<TEnum>( TEnum input, out Int128 value )` | Read the Int128 value of an enum instance |
| `TryGetValue<TEnum>( TEnum input, out int value )` | Read the int value of an enum instance |
| `TryGetDescription<TEnum>( TEnum input, out string description )` | Read the description of an enum instance |
| `GetItems<TEnum>(  )` | Get the name, value and description of all enum members |

#### <a id="enum-方法"></a>Methods

##### TryParse

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Purpose**: parse enum text, a numeric value or UTF-8 bytes into an enum instance.

**Signature**

```csharp
public static bool TryParse<TEnum>( ReadOnlySpan<byte> input, out TEnum result )
public static bool TryParse<TEnum>( ReadOnlySpan<byte> input, bool isClean, out TEnum result )
public static bool TryParse<TEnum>( ReadOnlySpan<char> value, out TEnum result )
public static bool TryParse<TEnum>( ReadOnlySpan<char> value, bool isClean, out TEnum result )
public static bool TryParse<TEnum>( int value, out TEnum result )
public static bool TryParse<TInput, TEnum>( TInput input, out TEnum result )
```

**Example**

```csharp
public enum Color { Red = 1, Green = 2 }

EnumParser.TryParse<Color>( "green", out Color a );    // true, Green
EnumParser.TryParse<Color>( " green ", out Color b );  // true, Green, leading/trailing whitespace removed
EnumParser.TryParse<Color>( "2", out Color c );        // true, Green, parsed by value
EnumParser.TryParse<Color>( "2"u8, out Color d );      // true, Green, UTF-8 bytes
EnumParser.TryParse<Color>( 2, out Color e );          // true, Green
EnumParser.TryParse<int, Color>( 2, out Color f );     // true, Green
```

**Notes**

- `isClean` defaults to `true` and removes leading/trailing whitespace and quotes before parsing; pass `false` to parse the raw input.
- The text entry parses by member name or numeric value; Flags enums also support comma-separated combinations.
- Undefined values return `false` with `result` set to the default value; the byte entry returns `false` directly when the input exceeds 64 KB.


##### TryParseFromObject

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Purpose**: parse an enum instance from boxed text, an integer or an enum instance of the same type.

**Signature**

```csharp
public static bool TryParseFromObject<TEnum>( object input, out TEnum result )
```

**Example**

```csharp
public enum Color { Red = 1, Green = 2 }

EnumParser.TryParseFromObject<Color>( (object)"green", out Color a ); // true, Green
EnumParser.TryParseFromObject<Color>( (object)2, out Color b );       // true, Green
EnumParser.TryParseFromObject<Color>( Color.Green, out Color c );     // true, Green
EnumParser.TryParseFromObject<Color>( null, out Color d );            // false
```

**Notes**

- The boxed input can be an enum name, an integer or an enum instance of the same type.
- `null`, other enum types, non-numeric types and undefined values all return `false`.


##### IsDefined

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Purpose**: check whether a numeric value or enum text is a defined member.

**Signature**

```csharp
public static bool IsDefined<TEnum>( int input )
public static bool IsDefined<TEnum>( ReadOnlySpan<char> input )
public static bool IsDefined<TEnum>( ReadOnlySpan<byte> input )
```

**Example**

```csharp
public enum Color { Red = 1, Green = 2 }

EnumParser.IsDefined<Color>( 2 );       // true
EnumParser.IsDefined<Color>( "green" ); // true, case-insensitive
EnumParser.IsDefined<Color>( "3" );     // false, undefined value
EnumParser.IsDefined<Color>( "2"u8 );   // true, UTF-8 bytes
```

**Notes**

- The text entry supports member names and numeric values, and removes leading/trailing whitespace and quotes before parsing.
- Flags combinations are validated as a subset of the mask; undeclared bits return `false`.


##### TryGetNumericValue

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Purpose**: read the full numeric value of an enum member or a defined enum value.

**Signature**

```csharp
public static bool TryGetNumericValue<TEnum>( TEnum input, out Int128 value )
public static bool TryGetNumericValue<TEnum>( string input, out Int128 value )
public static bool TryGetNumericValue<TEnum>( object input, out Int128 value )
public static bool TryGetNumericValue( Type enumType, object input, out Int128 value )
```

**Example**

```csharp
public enum Color { Red = 1, Green = 2 }

EnumParser.TryGetNumericValue( Color.Green, out Int128 a );          // true, 2
EnumParser.TryGetNumericValue<Color>( "green", out Int128 b );       // true, 2
EnumParser.TryGetNumericValue<Color>( " Green ", out Int128 c );     // true, 2, whitespace removed
EnumParser.TryGetNumericValue( typeof( Color ), "2", out Int128 d ); // true, 2
```

**Notes**

- Returned as `Int128`, which holds the full value of wide underlying types such as `ulong`.
- The enum instance overload reads the value directly without checking whether it is defined; the text and numeric overloads only accept defined values.
- The `Type` overload relies on the parsers registered in the parser catalog.


##### TryGetValue

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Purpose**: read the int value of an enum member or a defined enum value.

**Signature**

```csharp
public static bool TryGetValue<TEnum>( TEnum input, out int value )
public static bool TryGetValue<TEnum>( string input, out int value )
public static bool TryGetValue<TEnum>( object input, out int value )
public static bool TryGetValue( Type enumType, object input, out int value )
```

**Example**

```csharp
public enum Color { Red = 1, Green = 2 }

EnumParser.TryGetValue( Color.Green, out int a );              // true, 2
EnumParser.TryGetValue<Color>( " green ", out int b );         // true, 2
EnumParser.TryGetValue<Color>( (object)2, out int c );         // true, 2
EnumParser.TryGetValue( typeof( Color ), "green", out int d ); // true, 2
```

**Notes**

- Returned as `int`; returns `false` when the value is outside the `int` range.
- The enum instance overload reads the value directly without checking whether it is defined.
- The `Type` overload relies on the parsers registered in the parser catalog.


##### TryGetDescription

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Purpose**: read the description text of an enum member or a defined enum value.

**Signature**

```csharp
public static bool TryGetDescription<TEnum>( TEnum input, out string description )
public static bool TryGetDescription<TEnum>( int value, out string description )
public static bool TryGetDescription<TEnum>( string input, out string description )
public static bool TryGetDescription<TEnum>( object input, out string description )
public static bool TryGetDescription( Type enumType, object input, out string description )
```

**Example**

```csharp
public enum Status {
    [Description( "新建" )] New = 1,
    [Description( "已关闭" )] Closed = 20
}

EnumParser.TryGetDescription( Status.New, out string a );          // true, "新建"
EnumParser.TryGetDescription<Status>( "Closed", out string b );    // true, "已关闭"
EnumParser.TryGetDescription( typeof( Status ), 1, out string c ); // true, "新建"
```

**Notes**

- The description comes from the constructor argument of `DescriptionAttribute` and falls back to the member name when not declared.
- For aliases with the same value only the description of the first declared member is kept; Flags combinations have no description and return `false`.
- The `Type` overload relies on the parsers registered in the parser catalog.


##### GetItems

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Purpose**: get the name, value and description of all enum members.

**Signature**

```csharp
public static IReadOnlyList<EnumItem> GetItems<TEnum>()
```

**Example**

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

**Notes**

`EnumItem` contains:

| Member | Type | Meaning |
|---|---|---|
| `Name` | `string` | Member name |
| `Value` | `Int128` | Member value |
| `Description` | `string` | Description, the member name when not declared |

- Returns a static array in declaration order; for aliases with the same value only the first is kept.
- The call does not allocate, so you can enumerate it directly or cache the reference.

#### Attributes

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

Enums support the following attributes.

| Attribute | Target | Purpose |
|---|---|---|
| `[EnumParse]` | Method | Marks an enum parsing entry point so the source generator collects the enum types passed at the call sites |
| `[IgnoreEnumResolver]` | Assembly | Excludes the specified enums so that no parser is generated for them |

##### EnumParseAttribute

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

Mark a custom generic method with this attribute when it parses enums.

**Example**

```csharp
public static class EnumHelper {
    [EnumParse]
    public static bool Parse<TEnum>( string text, out TEnum result ) {
        return EnumParser.TryParse<TEnum>( text, out result );
    }
}

// The ExternalStatus at the call site comes from a third-party library; the source generator collects it and generates a parser
EnumHelper.Parse<ExternalStatus>( "Active", out _ );
```

**Notes**

- It can only be applied to methods that have type parameters.
- Enums passed at the call sites of unmarked custom methods are not collected, and parsing returns `false`.

##### IgnoreEnumResolverAttribute

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

Enums that do not need parsing can be excluded at assembly level. No parser is generated for an excluded enum, and parsing returns `false`.

**Example**

```csharp
// Exclude by type
[assembly: IgnoreEnumResolver( typeof( InternalState ) )]

// Exclude by full type name
[assembly: IgnoreEnumResolver( FullName = "ThirdParty.Legacy.*" )]

// Exclude by owning assembly name
[assembly: IgnoreEnumResolver( AssemblyName = "ThirdParty.Legacy.*" )]
```

**Notes**

- `FullName` and `AssemblyName` support the `*` wildcard; all three forms can be declared multiple times, and matching any one of them excludes the enum.
- It only affects the current assembly; declarations on referenced assemblies have no effect.


#### Flags

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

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
EnumParser.IsDefined<Permission>( 3 );                                // true (Read|Write)
```

- Each segment of a comma-separated combination is `Trim`med, parsed by name or value, and then combined with a bitwise OR.
- Empty segments and a trailing comma are invalid.
- A combination must pass the mask subset check; undeclared bits return `false`; all-bits members (such as `All = -1`) are not part of the mask and only match exactly.
- `0` is usually treated as defined for Flags enums.


### TimeConvert

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

Purpose: time normalization, handling UTC and local time consistently.

**API**

| Method | Description |
|---|---|
| `IsUseUtc { get; set; }` | Whether to use UTC, `false` by default |
| `UnspecifiedIsUtc { get; set; }` | Whether dates without a time zone are interpreted as UTC, `false` by default |
| `Normalize( DateTime? date )` | Normalize time |
| `GetTimeFromUnixTimeMilliseconds( long milliseconds )` | Unix milliseconds to a date |
| `GetTimeFromUnixTimeSeconds( long seconds )` | Unix seconds to a date |

#### <a id="timeconvert-isuseutc"></a>IsUseUtc

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Purpose**: controls the time zone semantics of global normalization and timestamp parsing.

**Signature**

```csharp
public static bool IsUseUtc { get; set; }
```

**Example**

```csharp
TimeConvert.IsUseUtc = true; // switch to UTC globally
```

**Notes**

- Affects the results of `Normalize` and of every time-family conversion entry point (text parsing, `SafeConvert.TryToDateTime` / `TryToDateTimeOffset` / `TryToDateOnly` / `TryToTimeOnly`, Unix timestamps and `BufferConvert` date/time reads and writes).
- It is a global static property that can be read and written from any thread, but visibility of concurrent writes is not guaranteed; set it during startup and do not toggle it repeatedly on hot paths.

#### <a id="timeconvert-unspecifiedisutc"></a>UnspecifiedIsUtc

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Purpose**: controls whether dates with `Kind == Unspecified` are interpreted as UTC.

**Signature**

```csharp
public static bool UnspecifiedIsUtc { get; set; }
```

**Example**

```csharp
TimeConvert.IsUseUtc = true;
TimeConvert.UnspecifiedIsUtc = true; // treat all zoneless data as UTC, no time zone conversion
```

**Notes**

- Defaults to `false`, meaning dates without a time zone are interpreted as local time.
- Useful for systems that store and transmit UTC only: zoneless data is already UTC and should not be converted again.
- It applies to text parsing of both `DateTime` and `DateTimeOffset`, treating the fast path and BCL fallback forms (such as fractional seconds and non-ISO formats) alike; text with an explicit offset (such as `2023-01-15T12:34:56+08:00`) is unaffected.
- The `DateTime` / `DateTimeOffset` / `DateOnly` / `TimeOnly` conversions of `SafeConvert` and the date/time writes of `BufferConvert` follow this switch as well; values whose `Kind` is `Utc` / `Local` are unaffected, and the output of every conversion entry point is normalized according to `IsUseUtc`.
- Passing `TimeConvertOptions` overrides the global values as a whole; fields that are not set are treated as `false`.

#### <a id="timeconvert-normalize"></a>Normalize

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Purpose**: unify `DateTime` / `DateTimeOffset` to local time or UTC.

**Signature**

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

**Rules**

- `IsUseUtc == true`:
  - `Kind == Utc`: returned as is.
  - `Kind == Local`: `ToUniversalTime()`.
  - `Kind == Unspecified`: marked as UTC directly when `UnspecifiedIsUtc == true`, otherwise converted from local time to UTC.
- `IsUseUtc == false`:
  - `Kind == Local`: returned as is.
  - `Kind == Unspecified`: marked as Local directly when `UnspecifiedIsUtc == false`, otherwise converted from UTC to local time.
  - `Kind == Utc`: `ToLocalTime()`.
- `DateTimeOffset` normalization: `ToUniversalTime()` when `IsUseUtc` is `true`, otherwise `ToLocalTime()`.

**Example**

```csharp
TimeConvert.IsUseUtc = true;
DateTime utc = TimeConvert.Normalize( new DateTime( 2023, 1, 15, 12, 0, 0, DateTimeKind.Local ) );
```

**Notes**

- `UnspecifiedIsUtc` only applies to `Kind == Unspecified`; the global `TimeConvert.UnspecifiedIsUtc` provides the default, passing options overrides it as a whole, and fields that are not set are treated as `false`.
- `Normalize` is a pure function that does not modify the input; it returns a new `DateTime`/`DateTimeOffset`; `DateTime.MinValue` follows the same rules as ordinary values, and the returned `Kind` is always that of the target time zone.
- Daylight saving boundaries follow the system default semantics and never throw: ambiguous instants (clock rolled back, the same wall-clock time occurs twice) use the standard-time offset, and invalid instants (clock rolled forward, the wall-clock time does not exist) are interpreted with the standard-time offset. When the local time zone conversion goes out of range the result is clamped to `DateTime.MinValue`/`MaxValue`.
- Every time-family conversion entry point (text parsing, `SafeConvert.TryToDateTime`, `TryToDateTimeOffset`, `TryToDateOnly`, `TryToTimeOnly`, Unix timestamps and `BufferConvert` date/time reads and writes) is normalized by the rules above.


#### <a id="timeconvert-gettimefromunixtimemilliseconds"></a>GetTimeFromUnixTimeMilliseconds

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Purpose**: Unix millisecond timestamp to a date.

**Signature**

```csharp
public static DateTime GetTimeFromUnixTimeMilliseconds( long milliseconds )
```

**Example**

```csharp
DateTime value = TimeConvert.GetTimeFromUnixTimeMilliseconds( 1673757296000 );
```

**Notes**

- Returns `default(DateTime)` (that is, `DateTime.MinValue`) when the value is outside the range representable by `DateTime`.
- Returns `UtcDateTime` when `IsUseUtc` is `true`, otherwise `LocalDateTime`.

#### <a id="timeconvert-gettimefromunixtimeseconds"></a>GetTimeFromUnixTimeSeconds

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**Purpose**: Unix second timestamp to a date.

**Signature**

```csharp
public static DateTime GetTimeFromUnixTimeSeconds( long seconds )
```

**Example**

```csharp
DateTime value = TimeConvert.GetTimeFromUnixTimeSeconds( 1673757296 );
```

**Notes**

- Returns `default(DateTime)` (that is, `DateTime.MinValue`) when the value is outside the range representable by `DateTime`.
- Returns `UtcDateTime` when `IsUseUtc` is `true`, otherwise `LocalDateTime`.
- In text parsing the common Unix timestamp forms are 10-digit seconds and 11-13 digit milliseconds; other lengths or values continue to be parsed as other formats.
- The numeric entry `TryToDateTime( long )` first tries a Unix timestamp and treats the value as ticks if that fails; `0` yields `DateTime.MinValue`.

## Diagnostics

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

| Diagnostic | Level | Trigger | Handling |
|---|---|---|---|
| `SCGEN001` | Warning | An exception occurs while generating a parser for an enum | Skip that enum and output the exception details; other enums and the build are unaffected |

**Troubleshooting checklist**

- Enum parsing returns `false`: make sure the enum is within the collection scope of the source generator, or that it has been registered through `EnumResolverCatalog.Add`.
- No parser generated for an external enum: use `SafeConvert.TryTo<ExternalEnum>` / `EnumParser.TryParse<ExternalEnum>` at the call site, or mark your custom generic entry point with `[EnumParse]`.
- The enum is ignored: check whether an assembly-level `[IgnoreEnumResolver]` rule matches it.
- The source generator did not run: make sure the package reference is correct and that `SafeConverter.Internal.Generated` output exists under `obj`; set `EmitCompilerGeneratedFiles` to write the files to disk for inspection.

## Benchmarks

### Test environment
- BenchmarkDotNet 0.15.8.
- Windows 11 (10.0.26300), Intel Core Ultra 7 270K Plus 3.70GHz, .NET 10.0.15 RyuJIT x86-64-v3, SDK 11.0.100.

### Text type conversion

- Text type conversion compares the BCL `xx.TryParse` and `Convert.ToXXX` with this library's `ByteSpanParser` and `CharSpanParser`.

| Target | Case | xx.TryParse | Convert.ToXXX | CharSpanParser | ByteSpanParser |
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

**Type inference**

- `CharSpanParser.TryParse<object>` and `ByteSpanParser.TryParse<object>` infer the text type in a fixed order.

| Case | CharSpanParser | ByteSpanParser | Inferred type |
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

### Primitive type conversion

- Primitive type conversion compares the corresponding BCL conversion operations with this library's `SafeConvert`.

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

**TryTo**

| Type | Value | Convert / Guid / TimeSpan | SafeConvert | Ratio |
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

| Type | Value | Convert.ToInt32 | SafeConvert | Ratio |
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

| Type | Value | BitConverter / Encoding / decimal / Guid | SafeConvert | Ratio |
|---|---|---:|---:|---:|
| `byte[]` | `00 01 02 03` | 1.99 ns | 0.726 ns | 0.364x |
| `int` | `123456789` | 1.97 ns / 32 B | 2.13 ns / 32 B | 1.08x |
| `long` | `123456789` | 1.95 ns / 32 B | 1.96 ns / 32 B | 1.00x |
| `bool` | `false` | 1.96 ns / 32 B | 1.96 ns / 32 B | 0.998x |
| `string` | `sample0` | 5.08 ns / 32 B | 5.99 ns / 32 B | 1.18x |
| `decimal` | `123456789.9` | 2.22 ns / 40 B | 2.84 ns / 40 B | 1.28x |
| `Guid` | `3F2504E0-4F89-11D3-9A0C-0305E82C3300` | 2.09 ns / 40 B | 2.18 ns / 40 B | 1.04x |

**TryToBool**

| Type | Value | Convert.ToBoolean | SafeConvert | Ratio |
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

| Type | Value | Convert.ToByte | SafeConvert | Ratio |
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

| Type | Value | Convert.ToChar | SafeConvert | Ratio |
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

| Type | Value | DateOnly | SafeConvert | Ratio |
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

| Type | Value | Convert.ToDateTime | SafeConvert | Ratio |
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

| Type | Value | DateTimeOffset | SafeConvert | Ratio |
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

| Type | Value | Convert.ToDecimal | SafeConvert | Ratio |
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

| Type | Value | Convert.ToDouble | SafeConvert | Ratio |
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

| Type | Value | Guid | SafeConvert | Ratio |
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

| Type | Value | Convert.ToInt16 | SafeConvert | Ratio |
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

| Type | Value | Convert.ToInt64 | SafeConvert | Ratio |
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

| Type | Value | SafeConvert |
|---|---|---:|
| `string` | `123456789` | 10.04 ns / 64 B |
| `string` | `abc` | 3.34 ns |
| `string` | `1,2,3` | 14.85 ns / 72 B |
| `string` | `1, abc, 3` | 21.03 ns / 72 B |
| `string` | ` 1, 2, 3, 4` | 25.84 ns / 72 B |

**TryToSByte**

| Type | Value | Convert.ToSByte | SafeConvert | Ratio |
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

| Type | Value | Convert.ToSingle | SafeConvert | Ratio |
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

| Type | Value | TimeOnly | SafeConvert | Ratio |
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

| Type | Value | TimeSpan / BitConverter | SafeConvert | Ratio |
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

| Type | Value | Convert.ToUInt16 | SafeConvert | Ratio |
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

| Type | Value | Convert.ToUInt32 | SafeConvert | Ratio |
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

| Type | Value | Convert.ToUInt64 | SafeConvert | Ratio |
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

### Enum type conversion

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

- Enum type conversion compares the Enum conversion operations with this library's EnumParser.
- The enum under test has 20 members.
- All members carry `[Description]`.
- `first`/`last` refer to the first declared member `New` and the 20th member `Closed`.

| Case | Enum conversion | Enum time | EnumParser conversion | EnumParser time |
|---|---|---:|---|---:|
| `"New"`(first member) | `Enum.Parse<T>(span,true)` | 7.46 ns | `TryParse(ReadOnlySpan<char>)` | 1.89 ns |
| `"Closed"`(last member) | `Enum.Parse<T>(span,true)` | 34.25 ns | `TryParse(ReadOnlySpan<char>)` | 3.13 ns |
| `"1"`(first member value) | `Enum.Parse<T>(span,true)` | 3.87 ns | `TryParse(ReadOnlySpan<char>)` | 3.42 ns |
| `"20"`(last member value) | `Enum.Parse<T>(span,true)` | 2.81 ns | `TryParse(ReadOnlySpan<char>)` | 3.70 ns |
| `"New"`(boxed) | `Enum.Parse(Type,string,true)` | 8.18 ns / 24 B | `TryParseFromObject` | 2.42 ns |
| `"Closed"`(boxed) | `Enum.Parse(Type,string,true)` | 21.24 ns / 24 B | `TryParseFromObject` | 3.54 ns |
| `1`(first member) | `Enum.IsDefined<T>` | 0.93 ns | `IsDefined(int)` | 0.26 ns |
| `"New"`(first member) | `Enum.IsDefined(Type,object)` | 3.17 ns | `IsDefined(ReadOnlySpan<char>)` | 1.88 ns |
| `"New"`(name→int) | `Enum.TryParse<T>` + cast | 7.57 ns | `TryGetValue(string)` | 2.08 ns |
| All 20 items | `Enum.GetValues<T>` | 9.49 ns / 104 B | `GetItems<TEnum>()` | 0.36 ns |
| All 20 items | `Enum.GetNames<T>` | 12.02 ns / 184 B | `GetItems<TEnum>()` | 0.36 ns |
| `"New"`(first member UTF-8) |  |  | `TryParse(ReadOnlySpan<byte>)` | 2.41 ns |
| `"Closed"`(last member UTF-8) |  |  | `TryParse(ReadOnlySpan<byte>)` | 4.22 ns |
| `"1"`(first member value UTF-8) |  |  | `TryParse(ReadOnlySpan<byte>)` | 2.42 ns |
| `"20"`(last member value UTF-8) |  |  | `TryParse(ReadOnlySpan<byte>)` | 2.63 ns |
| `1`(first member) |  |  | `TryParse(int)` | 0.61 ns |
| `20`(last member) |  |  | `TryParse(int)` | 0.61 ns |
| `ProbeTwenty.New` |  |  | `TryGetNumericValue(instance)` | 0.06 ns |
| `ProbeTwenty.Closed` |  |  | `TryGetNumericValue(instance)` | 0.07 ns |
| `ProbeTwenty.New` |  |  | `TryGetDescription(instance)` | 0.95 ns |
| `ProbeTwenty.Closed` |  |  | `TryGetDescription(instance)` | 1.11 ns |

## Donate

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

If this project helps you, you can buy the author a coffee:

<p>
  <img src="build/images/donate/wechat.jpg" alt="WeChat" width="220" />
  <img src="build/images/donate/alipay.jpg" alt="Alipay" width="220" />
</p>

## Author

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

何镇汐

## License

<div align="right"><a href="#table-of-contents">⬆ Back to top</a></div>

MIT
