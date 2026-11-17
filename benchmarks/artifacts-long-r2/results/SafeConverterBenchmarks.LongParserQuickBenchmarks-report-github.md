```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.9974)
Intel Core Ultra 7 270K Plus 3.70GHz, 1 CPU, 24 logical and 24 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3  

```
| Method                  | Case            | Mean      | Error      | StdDev    | Allocated |
|------------------------ |---------------- |----------:|-----------:|----------:|----------:|
| **Bcl_LongTryParse**        | **digits**          | **24.856 ns** |  **9.2467 ns** | **0.5068 ns** |         **-** |
| CharSpanParser_TryParse | digits          |  7.495 ns |  1.5740 ns | 0.0863 ns |         - |
| ByteSpanParser_TryParse | digits          |  7.568 ns |  1.6855 ns | 0.0924 ns |         - |
| **Bcl_LongTryParse**        | **fraction**        | **22.976 ns** |  **0.9287 ns** | **0.0509 ns** |         **-** |
| CharSpanParser_TryParse | fraction        |  7.841 ns |  0.0476 ns | 0.0026 ns |         - |
| ByteSpanParser_TryParse | fraction        |  7.898 ns |  0.5276 ns | 0.0289 ns |         - |
| **Bcl_LongTryParse**        | **hex**             |  **9.345 ns** |  **0.0255 ns** | **0.0014 ns** |         **-** |
| CharSpanParser_TryParse | hex             |  9.958 ns |  0.1431 ns | 0.0078 ns |         - |
| ByteSpanParser_TryParse | hex             |  9.356 ns |  0.4048 ns | 0.0222 ns |         - |
| **Bcl_LongTryParse**        | **hex_min**         |  **9.189 ns** |  **0.5294 ns** | **0.0290 ns** |         **-** |
| CharSpanParser_TryParse | hex_min         |  9.971 ns |  0.6165 ns | 0.0338 ns |         - |
| ByteSpanParser_TryParse | hex_min         |  9.395 ns |  0.1486 ns | 0.0081 ns |         - |
| **Bcl_LongTryParse**        | **invalid**         |  **7.283 ns** |  **0.5205 ns** | **0.0285 ns** |         **-** |
| CharSpanParser_TryParse | invalid         |  2.081 ns |  0.1456 ns | 0.0080 ns |         - |
| ByteSpanParser_TryParse | invalid         |  8.767 ns |  0.4547 ns | 0.0249 ns |         - |
| **Bcl_LongTryParse**        | **max**             | **35.914 ns** |  **6.3201 ns** | **0.3464 ns** |         **-** |
| CharSpanParser_TryParse | max             | 10.767 ns |  0.9152 ns | 0.0502 ns |         - |
| ByteSpanParser_TryParse | max             | 10.849 ns |  0.4496 ns | 0.0246 ns |         - |
| **Bcl_LongTryParse**        | **max_thousands**   | **41.256 ns** |  **7.9380 ns** | **0.4351 ns** |         **-** |
| CharSpanParser_TryParse | max_thousands   | 13.792 ns |  0.7311 ns | 0.0401 ns |         - |
| ByteSpanParser_TryParse | max_thousands   | 13.563 ns |  0.6057 ns | 0.0332 ns |         - |
| **Bcl_LongTryParse**        | **min**             | **36.050 ns** | **37.5875 ns** | **2.0603 ns** |         **-** |
| CharSpanParser_TryParse | min             | 10.916 ns |  0.9377 ns | 0.0514 ns |         - |
| ByteSpanParser_TryParse | min             | 11.269 ns |  0.3424 ns | 0.0188 ns |         - |
| **Bcl_LongTryParse**        | **multidot**        |  **9.191 ns** |  **0.0424 ns** | **0.0023 ns** |         **-** |
| CharSpanParser_TryParse | multidot        |  2.511 ns |  0.1715 ns | 0.0094 ns |         - |
| ByteSpanParser_TryParse | multidot        |  2.751 ns |  0.6995 ns | 0.0383 ns |         - |
| **Bcl_LongTryParse**        | **overflow**        | **33.685 ns** |  **5.5866 ns** | **0.3062 ns** |         **-** |
| CharSpanParser_TryParse | overflow        | 10.097 ns |  0.1944 ns | 0.0107 ns |         - |
| ByteSpanParser_TryParse | overflow        | 10.113 ns |  0.4590 ns | 0.0252 ns |         - |
| **Bcl_LongTryParse**        | **plus**            | **29.304 ns** |  **3.4399 ns** | **0.1886 ns** |         **-** |
| CharSpanParser_TryParse | plus            |  7.333 ns |  0.5017 ns | 0.0275 ns |         - |
| ByteSpanParser_TryParse | plus            |  7.856 ns |  0.5506 ns | 0.0302 ns |         - |
| **Bcl_LongTryParse**        | **signed**          | **24.296 ns** |  **0.8908 ns** | **0.0488 ns** |         **-** |
| CharSpanParser_TryParse | signed          |  7.352 ns |  0.2427 ns | 0.0133 ns |         - |
| ByteSpanParser_TryParse | signed          |  7.868 ns |  0.5655 ns | 0.0310 ns |         - |
| **Bcl_LongTryParse**        | **signed_fraction** | **22.734 ns** | **12.4598 ns** | **0.6830 ns** |         **-** |
| CharSpanParser_TryParse | signed_fraction |  7.861 ns |  2.2140 ns | 0.1214 ns |         - |
| ByteSpanParser_TryParse | signed_fraction |  8.303 ns |  0.0698 ns | 0.0038 ns |         - |
| **Bcl_LongTryParse**        | **suffix**          | **22.401 ns** | **10.4189 ns** | **0.5711 ns** |         **-** |
| CharSpanParser_TryParse | suffix          |  7.509 ns |  3.6992 ns | 0.2028 ns |         - |
| ByteSpanParser_TryParse | suffix          |  7.371 ns |  0.0740 ns | 0.0041 ns |         - |
| **Bcl_LongTryParse**        | **thousands**       | **29.241 ns** |  **2.4326 ns** | **0.1333 ns** |         **-** |
| CharSpanParser_TryParse | thousands       | 10.064 ns |  0.5736 ns | 0.0314 ns |         - |
| ByteSpanParser_TryParse | thousands       |  9.677 ns |  0.3439 ns | 0.0189 ns |         - |
| **Bcl_LongTryParse**        | **underflow**       | **35.644 ns** |  **1.2779 ns** | **0.0700 ns** |         **-** |
| CharSpanParser_TryParse | underflow       | 10.135 ns |  0.8191 ns | 0.0449 ns |         - |
| ByteSpanParser_TryParse | underflow       | 10.154 ns |  0.5774 ns | 0.0316 ns |         - |
| **Bcl_LongTryParse**        | **whitespace**      | **26.802 ns** |  **8.7201 ns** | **0.4780 ns** |         **-** |
| CharSpanParser_TryParse | whitespace      |  8.996 ns |  0.4834 ns | 0.0265 ns |         - |
| ByteSpanParser_TryParse | whitespace      | 10.426 ns |  0.7333 ns | 0.0402 ns |         - |
