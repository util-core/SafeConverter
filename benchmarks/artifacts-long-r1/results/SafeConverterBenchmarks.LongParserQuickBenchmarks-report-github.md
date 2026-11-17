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
| **Bcl_LongTryParse**        | **digits**          | **25.845 ns** | **16.5976 ns** | **0.9098 ns** |         **-** |
| CharSpanParser_TryParse | digits          |  7.539 ns |  0.4297 ns | 0.0236 ns |         - |
| ByteSpanParser_TryParse | digits          |  7.718 ns |  0.4485 ns | 0.0246 ns |         - |
| **Bcl_LongTryParse**        | **fraction**        | **21.879 ns** |  **8.5042 ns** | **0.4661 ns** |         **-** |
| CharSpanParser_TryParse | fraction        | 63.881 ns | 10.9369 ns | 0.5995 ns |         - |
| ByteSpanParser_TryParse | fraction        | 59.780 ns |  6.6053 ns | 0.3621 ns |         - |
| **Bcl_LongTryParse**        | **hex**             |  **9.982 ns** |  **9.7718 ns** | **0.5356 ns** |         **-** |
| CharSpanParser_TryParse | hex             | 20.350 ns |  3.8490 ns | 0.2110 ns |         - |
| ByteSpanParser_TryParse | hex             | 17.173 ns |  2.9253 ns | 0.1603 ns |         - |
| **Bcl_LongTryParse**        | **hex_min**         |  **9.579 ns** |  **3.1629 ns** | **0.1734 ns** |         **-** |
| CharSpanParser_TryParse | hex_min         | 20.373 ns |  2.3929 ns | 0.1312 ns |         - |
| ByteSpanParser_TryParse | hex_min         | 17.180 ns |  0.7027 ns | 0.0385 ns |         - |
| **Bcl_LongTryParse**        | **invalid**         |  **7.304 ns** |  **0.1713 ns** | **0.0094 ns** |         **-** |
| CharSpanParser_TryParse | invalid         |  9.031 ns |  0.1566 ns | 0.0086 ns |         - |
| ByteSpanParser_TryParse | invalid         |  9.623 ns |  1.7602 ns | 0.0965 ns |         - |
| **Bcl_LongTryParse**        | **max**             | **36.974 ns** | **13.5653 ns** | **0.7436 ns** |         **-** |
| CharSpanParser_TryParse | max             | 13.944 ns |  0.3024 ns | 0.0166 ns |         - |
| ByteSpanParser_TryParse | max             | 13.852 ns |  1.1999 ns | 0.0658 ns |         - |
| **Bcl_LongTryParse**        | **max_thousands**   | **60.825 ns** |  **4.8931 ns** | **0.2682 ns** |         **-** |
| CharSpanParser_TryParse | max_thousands   | 63.222 ns |  2.3514 ns | 0.1289 ns |         - |
| ByteSpanParser_TryParse | max_thousands   | 68.389 ns | 20.3138 ns | 1.1135 ns |         - |
| **Bcl_LongTryParse**        | **min**             | **52.240 ns** |  **3.5841 ns** | **0.1965 ns** |         **-** |
| CharSpanParser_TryParse | min             | 56.150 ns |  4.3780 ns | 0.2400 ns |         - |
| ByteSpanParser_TryParse | min             | 55.111 ns | 16.9829 ns | 0.9309 ns |         - |
| **Bcl_LongTryParse**        | **multidot**        | **13.969 ns** |  **2.4661 ns** | **0.1352 ns** |         **-** |
| CharSpanParser_TryParse | multidot        |  4.540 ns |  0.2458 ns | 0.0135 ns |         - |
| ByteSpanParser_TryParse | multidot        |  4.926 ns |  0.0852 ns | 0.0047 ns |         - |
| **Bcl_LongTryParse**        | **overflow**        | **50.638 ns** |  **1.3376 ns** | **0.0733 ns** |         **-** |
| CharSpanParser_TryParse | overflow        | 62.334 ns | 57.8806 ns | 3.1726 ns |         - |
| ByteSpanParser_TryParse | overflow        | 60.822 ns | 18.6038 ns | 1.0197 ns |         - |
| **Bcl_LongTryParse**        | **plus**            | **36.607 ns** |  **6.3379 ns** | **0.3474 ns** |         **-** |
| CharSpanParser_TryParse | plus            | 40.539 ns |  2.4612 ns | 0.1349 ns |         - |
| ByteSpanParser_TryParse | plus            | 43.620 ns | 16.2856 ns | 0.8927 ns |         - |
| **Bcl_LongTryParse**        | **signed**          | **39.968 ns** |  **1.9157 ns** | **0.1050 ns** |         **-** |
| CharSpanParser_TryParse | signed          | 41.127 ns |  2.9364 ns | 0.1610 ns |         - |
| ByteSpanParser_TryParse | signed          | 44.555 ns | 10.7723 ns | 0.5905 ns |         - |
| **Bcl_LongTryParse**        | **signed_fraction** | **33.912 ns** |  **6.6013 ns** | **0.3618 ns** |         **-** |
| CharSpanParser_TryParse | signed_fraction | 81.544 ns |  4.4709 ns | 0.2451 ns |         - |
| ByteSpanParser_TryParse | signed_fraction | 82.139 ns | 12.8554 ns | 0.7046 ns |         - |
| **Bcl_LongTryParse**        | **suffix**          | **31.442 ns** |  **0.3996 ns** | **0.0219 ns** |         **-** |
| CharSpanParser_TryParse | suffix          | 41.820 ns |  3.2425 ns | 0.1777 ns |         - |
| ByteSpanParser_TryParse | suffix          | 43.400 ns |  7.4799 ns | 0.4100 ns |         - |
| **Bcl_LongTryParse**        | **thousands**       | **43.155 ns** | **10.5133 ns** | **0.5763 ns** |         **-** |
| CharSpanParser_TryParse | thousands       | 49.324 ns | 12.3918 ns | 0.6792 ns |         - |
| ByteSpanParser_TryParse | thousands       | 53.718 ns | 84.9950 ns | 4.6589 ns |         - |
| **Bcl_LongTryParse**        | **underflow**       | **52.946 ns** | **76.2684 ns** | **4.1805 ns** |         **-** |
| CharSpanParser_TryParse | underflow       | 51.649 ns |  8.6357 ns | 0.4734 ns |         - |
| ByteSpanParser_TryParse | underflow       | 55.452 ns |  3.2872 ns | 0.1802 ns |         - |
| **Bcl_LongTryParse**        | **whitespace**      | **35.325 ns** |  **2.0094 ns** | **0.1101 ns** |         **-** |
| CharSpanParser_TryParse | whitespace      | 12.182 ns |  0.6262 ns | 0.0343 ns |         - |
| ByteSpanParser_TryParse | whitespace      | 14.022 ns |  0.5795 ns | 0.0318 ns |         - |
