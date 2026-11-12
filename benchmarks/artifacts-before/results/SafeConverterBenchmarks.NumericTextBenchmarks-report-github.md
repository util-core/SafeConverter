```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.9974)
Intel Core Ultra 7 270K Plus 3.70GHz, 1 CPU, 24 logical and 24 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3  

```
| Method                   | Categories    | Mean      | Error      | StdDev    | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|------------------------- |-------------- |----------:|-----------:|----------:|------:|--------:|-------:|----------:|------------:|
| Bcl_IntParse             | digits-&gt;int   |  5.182 ns | 11.9652 ns | 0.6559 ns |  1.01 |    0.15 |      - |         - |          NA |
| SafeConvert_String       | digits-&gt;int   | 20.546 ns |  3.6965 ns | 0.2026 ns |  4.01 |    0.42 |      - |         - |          NA |
| SafeConvert_Span         | digits-&gt;int   | 20.948 ns | 10.5989 ns | 0.5810 ns |  4.08 |    0.44 |      - |         - |          NA |
| CharSpanParser_Generic   | digits-&gt;int   | 26.509 ns |  4.0706 ns | 0.2231 ns |  5.17 |    0.54 |      - |         - |          NA |
| SafeConvert_GenericSpan  | digits-&gt;int   | 20.979 ns |  4.4948 ns | 0.2464 ns |  4.09 |    0.43 |      - |         - |          NA |
| ByteSpanParser_Utf8      | digits-&gt;int   | 24.746 ns |  4.7096 ns | 0.2581 ns |  4.82 |    0.51 |      - |         - |          NA |
| Bcl_Utf8TryParse         | digits-&gt;int   |  4.817 ns |  1.5760 ns | 0.0864 ns |  0.94 |    0.10 |      - |         - |          NA |
|                          |               |           |            |           |       |         |        |           |             |
| Bcl_LongParse            | digits-&gt;long  |  4.567 ns |  1.5263 ns | 0.0837 ns |  1.00 |    0.02 |      - |         - |          NA |
| SafeConvert_Long         | digits-&gt;long  | 47.158 ns | 64.8947 ns | 3.5571 ns | 10.33 |    0.69 | 0.0017 |      32 B |          NA |
| ByteSpanParser_Utf8Long  | digits-&gt;long  | 26.414 ns |  4.0358 ns | 0.2212 ns |  5.79 |    0.10 |      - |         - |          NA |
|                          |               |           |            |           |       |         |        |           |             |
| Bcl_EnumTryParse         | enum-variants |  9.256 ns |  0.5905 ns | 0.0324 ns |  1.00 |    0.00 |      - |         - |          NA |
| SafeConvert_Name         | enum-variants | 10.054 ns |  5.2050 ns | 0.2853 ns |  1.09 |    0.03 |      - |         - |          NA |
| SafeConvert_IgnoreCase   | enum-variants | 10.490 ns |  1.1115 ns | 0.0609 ns |  1.13 |    0.01 |      - |         - |          NA |
| SafeConvert_Numeric      | enum-variants | 20.079 ns |  0.5739 ns | 0.0315 ns |  2.17 |    0.01 |      - |         - |          NA |
| SafeConvert_Flags        | enum-variants | 21.593 ns |  7.3604 ns | 0.4034 ns |  2.33 |    0.04 |      - |         - |          NA |
| SafeConvert_Undefined    | enum-variants | 22.065 ns |  2.2468 ns | 0.1232 ns |  2.38 |    0.01 |      - |         - |          NA |
| ByteSpanParser_Utf8Name  | enum-variants | 12.785 ns |  0.7740 ns | 0.0424 ns |  1.38 |    0.01 |      - |         - |          NA |
|                          |               |           |            |           |       |         |        |           |             |
| MultipleDots_Typed       | multiple-dots |  1.705 ns |  0.7468 ns | 0.0409 ns |     ? |       ? |      - |         - |           ? |
| MultipleDots_CharGeneric | multiple-dots |  3.211 ns |  3.9173 ns | 0.2147 ns |     ? |       ? |      - |         - |           ? |
| MultipleDots_Utf8        | multiple-dots |  4.297 ns |  0.0622 ns | 0.0034 ns |     ? |       ? |      - |         - |           ? |
|                          |               |           |            |           |       |         |        |           |             |
| HexPrefix                | tolerant-&gt;int | 11.415 ns |  1.1798 ns | 0.0647 ns |     ? |       ? |      - |         - |           ? |
| FractionTruncate         | tolerant-&gt;int | 23.268 ns |  1.6822 ns | 0.0922 ns |     ? |       ? |      - |         - |           ? |
| Thousands                | tolerant-&gt;int | 19.236 ns |  3.9713 ns | 0.2177 ns |     ? |       ? |      - |         - |           ? |
| LeadingSign              | tolerant-&gt;int | 20.924 ns |  1.8680 ns | 0.1024 ns |     ? |       ? |      - |         - |           ? |
| QuotedAndTrimmed         | tolerant-&gt;int | 21.589 ns |  0.2531 ns | 0.0139 ns |     ? |       ? |      - |         - |           ? |
