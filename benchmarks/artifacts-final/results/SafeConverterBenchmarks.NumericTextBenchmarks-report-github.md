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
| Bcl_IntParse             | digits-&gt;int   |  6.783 ns |  1.3465 ns | 0.0738 ns |  1.00 |    0.01 |         - |          NA |
| SafeConvert_String       | digits-&gt;int   |  4.883 ns |  1.2961 ns | 0.0710 ns |  0.72 |    0.01 |         - |          NA |
| SafeConvert_Span         | digits-&gt;int   |  4.489 ns |  0.1290 ns | 0.0071 ns |  0.66 |    0.01 |         - |          NA |
| CharSpanParser_Generic   | digits-&gt;int   |  4.640 ns |  0.8086 ns | 0.0443 ns |  0.68 |    0.01 |         - |          NA |
| SafeConvert_GenericSpan  | digits-&gt;int   |  4.612 ns |  0.0238 ns | 0.0013 ns |  0.68 |    0.01 |         - |          NA |
| ByteSpanParser_Utf8      | digits-&gt;int   |  6.029 ns |  0.7820 ns | 0.0429 ns |  0.89 |    0.01 |         - |          NA |
| Bcl_Utf8TryParse         | digits-&gt;int   |  6.816 ns |  2.2884 ns | 0.1254 ns |  1.00 |    0.02 |         - |          NA |
|                          |               |           |            |           |       |         |           |             |
| Bcl_LongParse            | digits-&gt;long  |  6.715 ns |  0.0407 ns | 0.0022 ns |  1.00 |    0.00 |         - |          NA |
| SafeConvert_Long         | digits-&gt;long  |  4.347 ns |  0.2558 ns | 0.0140 ns |  0.65 |    0.00 |         - |          NA |
| ByteSpanParser_Utf8Long  | digits-&gt;long  |  6.028 ns |  1.0145 ns | 0.0556 ns |  0.90 |    0.01 |         - |          NA |
|                          |               |           |            |           |       |         |           |             |
| Bcl_EnumTryParse         | enum-variants | 22.942 ns |  0.1693 ns | 0.0093 ns |  1.00 |    0.00 |         - |          NA |
| SafeConvert_Name         | enum-variants |  9.519 ns |  1.9225 ns | 0.1054 ns |  0.41 |    0.00 |         - |          NA |
| SafeConvert_IgnoreCase   | enum-variants |  9.418 ns |  2.1095 ns | 0.1156 ns |  0.41 |    0.00 |         - |          NA |
| SafeConvert_Numeric      | enum-variants | 19.956 ns |  8.4850 ns | 0.4651 ns |  0.87 |    0.02 |         - |          NA |
| SafeConvert_Flags        | enum-variants | 18.547 ns |  2.6919 ns | 0.1476 ns |  0.81 |    0.01 |         - |          NA |
| SafeConvert_Undefined    | enum-variants | 23.244 ns |  2.4887 ns | 0.1364 ns |  1.01 |    0.01 |         - |          NA |
| ByteSpanParser_Utf8Name  | enum-variants | 15.154 ns |  2.5349 ns | 0.1389 ns |  0.66 |    0.01 |         - |          NA |
|                          |               |           |            |           |       |         |           |             |
| MultipleDots_Typed       | multiple-dots |  2.426 ns |  0.4511 ns | 0.0247 ns |     ? |       ? |         - |           ? |
| MultipleDots_CharGeneric | multiple-dots |  2.832 ns |  0.2631 ns | 0.0144 ns |     ? |       ? |         - |           ? |
| MultipleDots_Utf8        | multiple-dots |  4.135 ns |  0.3431 ns | 0.0188 ns |     ? |       ? |         - |           ? |
|                          |               |           |            |           |       |         |           |             |
| HexPrefix                | tolerant-&gt;int | 19.064 ns |  1.5690 ns | 0.0860 ns |     ? |       ? |         - |           ? |
| FractionTruncate         | tolerant-&gt;int | 35.149 ns |  4.0580 ns | 0.2224 ns |     ? |       ? |         - |           ? |
| Thousands                | tolerant-&gt;int | 31.426 ns | 10.7023 ns | 0.5866 ns |     ? |       ? |         - |           ? |
| LeadingSign              | tolerant-&gt;int | 31.243 ns |  2.3547 ns | 0.1291 ns |     ? |       ? |         - |           ? |
| QuotedAndTrimmed         | tolerant-&gt;int |  8.777 ns |  3.8348 ns | 0.2102 ns |     ? |       ? |         - |           ? |
