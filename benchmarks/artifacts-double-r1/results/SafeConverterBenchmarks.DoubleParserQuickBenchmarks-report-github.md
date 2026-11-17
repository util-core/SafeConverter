```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.9974)
Intel Core Ultra 7 270K Plus 3.70GHz, 1 CPU, 24 logical and 24 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3  

```
| Method                       | Case      | Mean        | Error      | StdDev   | Gen0   | Allocated |
|----------------------------- |---------- |------------:|-----------:|---------:|-------:|----------:|
| **Convert_ToDouble**             | **decimal**   |    **34.31 ns** |  **15.505 ns** | **0.850 ns** |      **-** |         **-** |
| Bcl_DoubleTryParse           | decimal   |    31.90 ns |   8.745 ns | 0.479 ns |      - |         - |
| Bcl_DoubleTryParse_FloatOnly | decimal   |    31.36 ns |  24.760 ns | 1.357 ns |      - |         - |
| CharSpanParser_TryParse      | decimal   |    35.38 ns |   2.432 ns | 0.133 ns |      - |         - |
| ByteSpanParser_TryParse      | decimal   |    40.05 ns | 114.416 ns | 6.272 ns |      - |         - |
| **Convert_ToDouble**             | **exponent**  |    **33.20 ns** |   **2.178 ns** | **0.119 ns** |      **-** |         **-** |
| Bcl_DoubleTryParse           | exponent  |    29.92 ns |   5.617 ns | 0.308 ns |      - |         - |
| Bcl_DoubleTryParse_FloatOnly | exponent  |    30.58 ns |   1.851 ns | 0.101 ns |      - |         - |
| CharSpanParser_TryParse      | exponent  |    34.65 ns |   2.224 ns | 0.122 ns |      - |         - |
| ByteSpanParser_TryParse      | exponent  |    38.71 ns |  72.997 ns | 4.001 ns |      - |         - |
| **Convert_ToDouble**             | **integer**   |    **32.74 ns** |  **11.352 ns** | **0.622 ns** |      **-** |         **-** |
| Bcl_DoubleTryParse           | integer   |    30.51 ns |   0.658 ns | 0.036 ns |      - |         - |
| Bcl_DoubleTryParse_FloatOnly | integer   |    34.50 ns |  97.296 ns | 5.333 ns |      - |         - |
| CharSpanParser_TryParse      | integer   |    35.62 ns |   2.355 ns | 0.129 ns |      - |         - |
| ByteSpanParser_TryParse      | integer   |    36.57 ns |   8.486 ns | 0.465 ns |      - |         - |
| **Convert_ToDouble**             | **invalid**   | **1,295.39 ns** |  **70.232 ns** | **3.850 ns** | **0.0248** |     **480 B** |
| Bcl_DoubleTryParse           | invalid   |    16.87 ns |   1.833 ns | 0.100 ns |      - |         - |
| Bcl_DoubleTryParse_FloatOnly | invalid   |    16.58 ns |   4.048 ns | 0.222 ns |      - |         - |
| CharSpanParser_TryParse      | invalid   |    19.18 ns |  10.920 ns | 0.599 ns |      - |         - |
| ByteSpanParser_TryParse      | invalid   |    24.53 ns |   0.525 ns | 0.029 ns |      - |         - |
| **Convert_ToDouble**             | **thousands** |    **35.93 ns** |   **6.075 ns** | **0.333 ns** |      **-** |         **-** |
| Bcl_DoubleTryParse           | thousands |    32.82 ns |   4.802 ns | 0.263 ns |      - |         - |
| Bcl_DoubleTryParse_FloatOnly | thousands |    21.03 ns |   2.229 ns | 0.122 ns |      - |         - |
| CharSpanParser_TryParse      | thousands |    38.33 ns |   3.163 ns | 0.173 ns |      - |         - |
| ByteSpanParser_TryParse      | thousands |    36.77 ns |   1.053 ns | 0.058 ns |      - |         - |
