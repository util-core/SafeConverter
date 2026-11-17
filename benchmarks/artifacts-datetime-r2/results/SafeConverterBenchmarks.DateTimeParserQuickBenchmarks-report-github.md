```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.9974)
Intel Core Ultra 7 270K Plus 3.70GHz, 1 CPU, 24 logical and 24 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3  

```
| Method                  | Case         | Mean       | Error      | StdDev    | Gen0   | Allocated |
|------------------------ |------------- |-----------:|-----------:|----------:|-------:|----------:|
| **Convert_ToDateTime**      | **compact**      | **817.979 ns** | **57.5483 ns** | **3.1544 ns** | **0.0219** |     **424 B** |
| Bcl_DateTimeTryParse    | compact      |  16.159 ns |  1.1754 ns | 0.0644 ns |      - |         - |
| CharSpanParser_TryParse | compact      |   6.642 ns |  2.1482 ns | 0.1177 ns |      - |         - |
| ByteSpanParser_TryParse | compact      |   7.325 ns |  0.8662 ns | 0.0475 ns |      - |         - |
| **Convert_ToDateTime**      | **compact_date** | **821.737 ns** | **66.3255 ns** | **3.6355 ns** | **0.0200** |     **392 B** |
| Bcl_DateTimeTryParse    | compact_date |  13.955 ns |  4.7789 ns | 0.2619 ns |      - |         - |
| CharSpanParser_TryParse | compact_date |   5.765 ns |  1.1666 ns | 0.0639 ns |      - |         - |
| ByteSpanParser_TryParse | compact_date |   7.173 ns |  7.6633 ns | 0.4201 ns |      - |         - |
| **Convert_ToDateTime**      | **date_only**    |  **41.244 ns** |  **2.6616 ns** | **0.1459 ns** |      **-** |         **-** |
| Bcl_DateTimeTryParse    | date_only    |  42.307 ns | 24.9477 ns | 1.3675 ns |      - |         - |
| CharSpanParser_TryParse | date_only    |   8.776 ns |  0.6261 ns | 0.0343 ns |      - |         - |
| ByteSpanParser_TryParse | date_only    |   7.441 ns |  0.7827 ns | 0.0429 ns |      - |         - |
| **Convert_ToDateTime**      | **invalid**      | **846.572 ns** | **27.6176 ns** | **1.5138 ns** | **0.0210** |     **408 B** |
| Bcl_DateTimeTryParse    | invalid      |  36.507 ns |  2.5758 ns | 0.1412 ns |      - |         - |
| CharSpanParser_TryParse | invalid      |  79.659 ns |  8.4444 ns | 0.4629 ns |      - |         - |
| ByteSpanParser_TryParse | invalid      |  82.797 ns |  7.3289 ns | 0.4017 ns |      - |         - |
| **Convert_ToDateTime**      | **iso**          |  **70.999 ns** | **22.1063 ns** | **1.2117 ns** |      **-** |         **-** |
| Bcl_DateTimeTryParse    | iso          |  71.108 ns |  8.0227 ns | 0.4398 ns |      - |         - |
| CharSpanParser_TryParse | iso          |  10.554 ns |  3.2357 ns | 0.1774 ns |      - |         - |
| ByteSpanParser_TryParse | iso          |  12.087 ns |  3.9977 ns | 0.2191 ns |      - |         - |
| **Convert_ToDateTime**      | **iso_t**        |  **49.052 ns** |  **1.2015 ns** | **0.0659 ns** |      **-** |         **-** |
| Bcl_DateTimeTryParse    | iso_t        |  67.002 ns |  9.0020 ns | 0.4934 ns |      - |         - |
| CharSpanParser_TryParse | iso_t        |  10.023 ns |  3.4567 ns | 0.1895 ns |      - |         - |
| ByteSpanParser_TryParse | iso_t        |  12.185 ns |  2.0463 ns | 0.1122 ns |      - |         - |
| **Convert_ToDateTime**      | **timestamp**    | **964.992 ns** | **42.1675 ns** | **2.3113 ns** | **0.0210** |     **408 B** |
| Bcl_DateTimeTryParse    | timestamp    |  21.227 ns | 34.7342 ns | 1.9039 ns |      - |         - |
| CharSpanParser_TryParse | timestamp    |   8.858 ns |  7.0402 ns | 0.3859 ns |      - |         - |
| ByteSpanParser_TryParse | timestamp    |   9.724 ns |  4.1592 ns | 0.2280 ns |      - |         - |
