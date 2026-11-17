```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.9974)
Intel Core Ultra 7 270K Plus 3.70GHz, 1 CPU, 24 logical and 24 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3  

```
| Method                  | Case      | Mean      | Error     | StdDev   | Gen0   | Allocated |
|------------------------ |---------- |----------:|----------:|---------:|-------:|----------:|
| **Convert_ToDateTime**      | **date_only** |  **54.53 ns** | **15.083 ns** | **0.827 ns** |      **-** |         **-** |
| Bcl_DateTimeTryParse    | date_only |  57.58 ns | 12.734 ns | 0.698 ns |      - |         - |
| CharSpanParser_TryParse | date_only |  10.30 ns |  5.653 ns | 0.310 ns |      - |         - |
| ByteSpanParser_TryParse | date_only |  12.02 ns |  4.656 ns | 0.255 ns |      - |         - |
| **Convert_ToDateTime**      | **invalid**   | **979.18 ns** | **70.311 ns** | **3.854 ns** | **0.0210** |     **408 B** |
| Bcl_DateTimeTryParse    | invalid   |  47.98 ns | 15.600 ns | 0.855 ns |      - |         - |
| CharSpanParser_TryParse | invalid   |  13.86 ns |  1.406 ns | 0.077 ns |      - |         - |
| ByteSpanParser_TryParse | invalid   |  13.08 ns |  1.935 ns | 0.106 ns |      - |         - |
