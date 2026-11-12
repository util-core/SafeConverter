```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.9974)
Intel Core Ultra 7 270K Plus 3.70GHz, 1 CPU, 24 logical and 24 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3  

```
| Method                   | Categories    | Mean      | Error      | StdDev    | Ratio | RatioSD | Allocated | Alloc Ratio |
|------------------------- |-------------- |----------:|-----------:|----------:|------:|--------:|----------:|------------:|
| Bcl_IntParse             | digits-&gt;int   |  6.730 ns |  0.2009 ns | 0.0110 ns |  1.00 |    0.00 |         - |          NA |
| SafeConvert_String       | digits-&gt;int   |  4.358 ns |  0.0288 ns | 0.0016 ns |  0.65 |    0.00 |         - |          NA |
| SafeConvert_Span         | digits-&gt;int   |  4.399 ns |  0.9998 ns | 0.0548 ns |  0.65 |    0.01 |         - |          NA |
| CharSpanParser_Generic   | digits-&gt;int   |  4.792 ns |  0.1384 ns | 0.0076 ns |  0.71 |    0.00 |         - |          NA |
| SafeConvert_GenericSpan  | digits-&gt;int   |  4.628 ns |  0.3093 ns | 0.0170 ns |  0.69 |    0.00 |         - |          NA |
| ByteSpanParser_Utf8      | digits-&gt;int   |  6.081 ns |  0.0366 ns | 0.0020 ns |  0.90 |    0.00 |         - |          NA |
| Bcl_Utf8TryParse         | digits-&gt;int   |  6.832 ns |  0.9486 ns | 0.0520 ns |  1.02 |    0.01 |         - |          NA |
|                          |               |           |            |           |       |         |           |             |
| Bcl_LongParse            | digits-&gt;long  |  6.826 ns |  1.4858 ns | 0.0814 ns |  1.00 |    0.01 |         - |          NA |
| SafeConvert_Long         | digits-&gt;long  |  4.403 ns |  0.9250 ns | 0.0507 ns |  0.65 |    0.01 |         - |          NA |
| ByteSpanParser_Utf8Long  | digits-&gt;long  |  5.994 ns |  0.2760 ns | 0.0151 ns |  0.88 |    0.01 |         - |          NA |
|                          |               |           |            |           |       |         |           |             |
| Bcl_EnumTryParse         | enum-variants | 14.456 ns |  0.0408 ns | 0.0022 ns |  1.00 |    0.00 |         - |          NA |
| SafeConvert_Name         | enum-variants |  8.202 ns | 35.4521 ns | 1.9433 ns |  0.57 |    0.12 |         - |          NA |
| SafeConvert_IgnoreCase   | enum-variants | 10.138 ns |  2.3241 ns | 0.1274 ns |  0.70 |    0.01 |         - |          NA |
| SafeConvert_Numeric      | enum-variants | 21.299 ns |  8.1416 ns | 0.4463 ns |  1.47 |    0.03 |         - |          NA |
| SafeConvert_Flags        | enum-variants | 19.490 ns |  3.7127 ns | 0.2035 ns |  1.35 |    0.01 |         - |          NA |
| SafeConvert_Undefined    | enum-variants | 22.133 ns |  1.4261 ns | 0.0782 ns |  1.53 |    0.00 |         - |          NA |
| ByteSpanParser_Utf8Name  | enum-variants | 14.829 ns |  0.5848 ns | 0.0321 ns |  1.03 |    0.00 |         - |          NA |
|                          |               |           |            |           |       |         |           |             |
| MultipleDots_Typed       | multiple-dots | 17.608 ns |  1.4112 ns | 0.0774 ns |     ? |       ? |         - |           ? |
| MultipleDots_CharGeneric | multiple-dots | 16.751 ns |  1.2471 ns | 0.0684 ns |     ? |       ? |         - |           ? |
| MultipleDots_Utf8        | multiple-dots | 17.972 ns | 11.8802 ns | 0.6512 ns |     ? |       ? |         - |           ? |
|                          |               |           |            |           |       |         |           |             |
| HexPrefix                | tolerant-&gt;int | 18.021 ns |  1.1809 ns | 0.0647 ns |     ? |       ? |         - |           ? |
| FractionTruncate         | tolerant-&gt;int | 33.604 ns | 27.6592 ns | 1.5161 ns |     ? |       ? |         - |           ? |
| Thousands                | tolerant-&gt;int | 30.218 ns |  8.0957 ns | 0.4438 ns |     ? |       ? |         - |           ? |
| LeadingSign              | tolerant-&gt;int | 27.211 ns |  1.9043 ns | 0.1044 ns |     ? |       ? |         - |           ? |
| QuotedAndTrimmed         | tolerant-&gt;int |  8.331 ns |  1.2319 ns | 0.0675 ns |     ? |       ? |         - |           ? |
