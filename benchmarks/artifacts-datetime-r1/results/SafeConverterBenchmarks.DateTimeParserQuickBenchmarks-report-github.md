```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.9974)
Intel Core Ultra 7 270K Plus 3.70GHz, 1 CPU, 24 logical and 24 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3  

```
| Method                  | Case         | Mean      | Error      | StdDev   | Gen0   | Allocated |
|------------------------ |------------- |----------:|-----------:|---------:|-------:|----------:|
| **Convert_ToDateTime**      | **compact**      | **824.55 ns** |  **68.369 ns** | **3.748 ns** | **0.0219** |     **424 B** |
| Bcl_DateTimeTryParse    | compact      |  27.71 ns |  39.456 ns | 2.163 ns |      - |         - |
| CharSpanParser_TryParse | compact      |  28.81 ns |   2.546 ns | 0.140 ns |      - |         - |
| ByteSpanParser_TryParse | compact      |  25.19 ns |   2.956 ns | 0.162 ns |      - |         - |
| **Convert_ToDateTime**      | **compact_date** | **943.47 ns** |  **80.281 ns** | **4.400 ns** | **0.0200** |     **392 B** |
| Bcl_DateTimeTryParse    | compact_date |  20.65 ns |  46.353 ns | 2.541 ns |      - |         - |
| CharSpanParser_TryParse | compact_date |  11.50 ns |   2.009 ns | 0.110 ns |      - |         - |
| ByteSpanParser_TryParse | compact_date |  11.07 ns |   8.301 ns | 0.455 ns |      - |         - |
| **Convert_ToDateTime**      | **date_only**    |  **55.77 ns** | **106.879 ns** | **5.858 ns** |      **-** |         **-** |
| Bcl_DateTimeTryParse    | date_only    |  56.16 ns |   9.105 ns | 0.499 ns |      - |         - |
| CharSpanParser_TryParse | date_only    |  61.03 ns |   0.969 ns | 0.053 ns |      - |         - |
| ByteSpanParser_TryParse | date_only    |  66.88 ns |  15.813 ns | 0.867 ns |      - |         - |
| **Convert_ToDateTime**      | **invalid**      | **981.99 ns** |  **22.852 ns** | **1.253 ns** | **0.0210** |     **408 B** |
| Bcl_DateTimeTryParse    | invalid      |  48.75 ns |  17.089 ns | 0.937 ns |      - |         - |
| CharSpanParser_TryParse | invalid      | 103.13 ns |   7.410 ns | 0.406 ns |      - |         - |
| ByteSpanParser_TryParse | invalid      | 112.28 ns |  12.032 ns | 0.660 ns |      - |         - |
| **Convert_ToDateTime**      | **iso**          |  **91.30 ns** |  **18.788 ns** | **1.030 ns** |      **-** |         **-** |
| Bcl_DateTimeTryParse    | iso          |  92.80 ns |  40.874 ns | 2.240 ns |      - |         - |
| CharSpanParser_TryParse | iso          |  11.25 ns |   3.158 ns | 0.173 ns |      - |         - |
| ByteSpanParser_TryParse | iso          |  12.70 ns |   3.353 ns | 0.184 ns |      - |         - |
| **Convert_ToDateTime**      | **iso_t**        |  **66.79 ns** |   **9.016 ns** | **0.494 ns** |      **-** |         **-** |
| Bcl_DateTimeTryParse    | iso_t        |  66.67 ns |   8.357 ns | 0.458 ns |      - |         - |
| CharSpanParser_TryParse | iso_t        |  11.68 ns |   6.645 ns | 0.364 ns |      - |         - |
| ByteSpanParser_TryParse | iso_t        |  12.78 ns |   1.759 ns | 0.096 ns |      - |         - |
| **Convert_ToDateTime**      | **timestamp**    | **952.81 ns** |  **48.726 ns** | **2.671 ns** | **0.0210** |     **408 B** |
| Bcl_DateTimeTryParse    | timestamp    |  20.23 ns |  46.764 ns | 2.563 ns |      - |         - |
| CharSpanParser_TryParse | timestamp    |  15.37 ns |   4.577 ns | 0.251 ns |      - |         - |
| ByteSpanParser_TryParse | timestamp    |  15.41 ns |   1.950 ns | 0.107 ns |      - |         - |
