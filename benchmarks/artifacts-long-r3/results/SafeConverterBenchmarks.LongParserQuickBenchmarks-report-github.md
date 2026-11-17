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
| **Bcl_LongTryParse**        | **digits**          | **24.820 ns** | **25.1206 ns** | **1.3769 ns** |         **-** |
| CharSpanParser_TryParse | digits          |  7.452 ns |  0.6078 ns | 0.0333 ns |         - |
| ByteSpanParser_TryParse | digits          |  7.496 ns |  0.7970 ns | 0.0437 ns |         - |
| **Bcl_LongTryParse**        | **fraction**        | **22.436 ns** |  **0.4050 ns** | **0.0222 ns** |         **-** |
| CharSpanParser_TryParse | fraction        |  7.840 ns |  0.6016 ns | 0.0330 ns |         - |
| ByteSpanParser_TryParse | fraction        |  7.937 ns |  0.9879 ns | 0.0541 ns |         - |
| **Bcl_LongTryParse**        | **hex**             |  **9.015 ns** |  **0.8853 ns** | **0.0485 ns** |         **-** |
| CharSpanParser_TryParse | hex             |  9.936 ns |  0.9371 ns | 0.0514 ns |         - |
| ByteSpanParser_TryParse | hex             |  9.575 ns |  2.6438 ns | 0.1449 ns |         - |
| **Bcl_LongTryParse**        | **hex_min**         |  **9.023 ns** |  **0.6792 ns** | **0.0372 ns** |         **-** |
| CharSpanParser_TryParse | hex_min         |  9.435 ns |  0.8359 ns | 0.0458 ns |         - |
| ByteSpanParser_TryParse | hex_min         |  9.384 ns |  0.8359 ns | 0.0458 ns |         - |
| **Bcl_LongTryParse**        | **invalid**         |  **7.845 ns** |  **0.8420 ns** | **0.0462 ns** |         **-** |
| CharSpanParser_TryParse | invalid         |  2.083 ns |  0.1864 ns | 0.0102 ns |         - |
| ByteSpanParser_TryParse | invalid         |  1.381 ns |  0.0840 ns | 0.0046 ns |         - |
| **Bcl_LongTryParse**        | **max**             | **38.751 ns** |  **8.0152 ns** | **0.4393 ns** |         **-** |
| CharSpanParser_TryParse | max             | 10.754 ns |  0.0965 ns | 0.0053 ns |         - |
| ByteSpanParser_TryParse | max             | 10.856 ns |  0.6305 ns | 0.0346 ns |         - |
| **Bcl_LongTryParse**        | **max_thousands**   | **41.756 ns** |  **5.2046 ns** | **0.2853 ns** |         **-** |
| CharSpanParser_TryParse | max_thousands   | 13.825 ns |  0.1022 ns | 0.0056 ns |         - |
| ByteSpanParser_TryParse | max_thousands   | 13.525 ns |  1.0132 ns | 0.0555 ns |         - |
| **Bcl_LongTryParse**        | **min**             | **36.416 ns** | **23.8271 ns** | **1.3060 ns** |         **-** |
| CharSpanParser_TryParse | min             | 10.838 ns |  0.8830 ns | 0.0484 ns |         - |
| ByteSpanParser_TryParse | min             | 14.082 ns |  8.6054 ns | 0.4717 ns |         - |
| **Bcl_LongTryParse**        | **multidot**        | **14.198 ns** |  **2.1507 ns** | **0.1179 ns** |         **-** |
| CharSpanParser_TryParse | multidot        |  3.790 ns |  1.0724 ns | 0.0588 ns |         - |
| ByteSpanParser_TryParse | multidot        |  4.781 ns |  0.5785 ns | 0.0317 ns |         - |
| **Bcl_LongTryParse**        | **overflow**        | **49.186 ns** |  **1.5457 ns** | **0.0847 ns** |         **-** |
| CharSpanParser_TryParse | overflow        | 13.597 ns |  1.0361 ns | 0.0568 ns |         - |
| ByteSpanParser_TryParse | overflow        | 13.546 ns |  5.3317 ns | 0.2923 ns |         - |
| **Bcl_LongTryParse**        | **plus**            | **33.330 ns** |  **0.7976 ns** | **0.0437 ns** |         **-** |
| CharSpanParser_TryParse | plus            | 10.460 ns |  3.8701 ns | 0.2121 ns |         - |
| ByteSpanParser_TryParse | plus            | 10.397 ns |  2.5902 ns | 0.1420 ns |         - |
| **Bcl_LongTryParse**        | **signed**          | **40.038 ns** |  **0.6097 ns** | **0.0334 ns** |         **-** |
| CharSpanParser_TryParse | signed          | 10.356 ns |  2.7248 ns | 0.1494 ns |         - |
| ByteSpanParser_TryParse | signed          | 10.587 ns |  6.9892 ns | 0.3831 ns |         - |
| **Bcl_LongTryParse**        | **signed_fraction** | **32.562 ns** |  **1.5158 ns** | **0.0831 ns** |         **-** |
| CharSpanParser_TryParse | signed_fraction | 10.938 ns |  1.1379 ns | 0.0624 ns |         - |
| ByteSpanParser_TryParse | signed_fraction |  8.383 ns |  1.3554 ns | 0.0743 ns |         - |
| **Bcl_LongTryParse**        | **suffix**          | **27.326 ns** |  **3.5794 ns** | **0.1962 ns** |         **-** |
| CharSpanParser_TryParse | suffix          |  7.360 ns |  0.5552 ns | 0.0304 ns |         - |
| ByteSpanParser_TryParse | suffix          |  7.425 ns |  0.6907 ns | 0.0379 ns |         - |
| **Bcl_LongTryParse**        | **thousands**       | **29.040 ns** |  **5.8640 ns** | **0.3214 ns** |         **-** |
| CharSpanParser_TryParse | thousands       | 10.106 ns |  0.6059 ns | 0.0332 ns |         - |
| ByteSpanParser_TryParse | thousands       |  9.686 ns |  0.8173 ns | 0.0448 ns |         - |
| **Bcl_LongTryParse**        | **underflow**       | **36.598 ns** | **16.5150 ns** | **0.9052 ns** |         **-** |
| CharSpanParser_TryParse | underflow       | 10.131 ns |  1.0951 ns | 0.0600 ns |         - |
| ByteSpanParser_TryParse | underflow       | 10.181 ns |  0.8216 ns | 0.0450 ns |         - |
| **Bcl_LongTryParse**        | **whitespace**      | **25.622 ns** |  **4.6598 ns** | **0.2554 ns** |         **-** |
| CharSpanParser_TryParse | whitespace      |  9.034 ns |  0.9327 ns | 0.0511 ns |         - |
| ByteSpanParser_TryParse | whitespace      | 10.513 ns |  0.4747 ns | 0.0260 ns |         - |
