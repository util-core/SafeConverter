```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.9974)
Intel Core Ultra 7 270K Plus 3.70GHz, 1 CPU, 24 logical and 24 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3  

```
| Method                       | Case      | Mean         | Error      | StdDev    | Gen0   | Allocated |
|----------------------------- |---------- |-------------:|-----------:|----------:|-------:|----------:|
| **Convert_ToDouble**             | **decimal**   |    **25.132 ns** |  **1.4331 ns** | **0.0786 ns** |      **-** |         **-** |
| Bcl_DoubleTryParse           | decimal   |    23.682 ns |  2.2475 ns | 0.1232 ns |      - |         - |
| Bcl_DoubleTryParse_FloatOnly | decimal   |    24.208 ns |  1.3103 ns | 0.0718 ns |      - |         - |
| CharSpanParser_TryParse      | decimal   |     7.227 ns |  0.3186 ns | 0.0175 ns |      - |         - |
| ByteSpanParser_TryParse      | decimal   |     7.237 ns |  0.2520 ns | 0.0138 ns |      - |         - |
| **Convert_ToDouble**             | **exponent**  |    **25.423 ns** |  **0.2117 ns** | **0.0116 ns** |      **-** |         **-** |
| Bcl_DoubleTryParse           | exponent  |    23.452 ns |  0.5246 ns | 0.0288 ns |      - |         - |
| Bcl_DoubleTryParse_FloatOnly | exponent  |    23.253 ns |  0.9935 ns | 0.0545 ns |      - |         - |
| CharSpanParser_TryParse      | exponent  |    28.850 ns |  1.9953 ns | 0.1094 ns |      - |         - |
| ByteSpanParser_TryParse      | exponent  |    28.833 ns |  2.4836 ns | 0.1361 ns |      - |         - |
| **Convert_ToDouble**             | **integer**   |    **30.493 ns** |  **2.7336 ns** | **0.1498 ns** |      **-** |         **-** |
| Bcl_DoubleTryParse           | integer   |    23.887 ns |  2.0546 ns | 0.1126 ns |      - |         - |
| Bcl_DoubleTryParse_FloatOnly | integer   |    23.449 ns |  0.1628 ns | 0.0089 ns |      - |         - |
| CharSpanParser_TryParse      | integer   |     6.904 ns |  0.6784 ns | 0.0372 ns |      - |         - |
| ByteSpanParser_TryParse      | integer   |     6.864 ns |  0.1656 ns | 0.0091 ns |      - |         - |
| **Convert_ToDouble**             | **invalid**   | **1,145.530 ns** | **78.8772 ns** | **4.3235 ns** | **0.0248** |     **480 B** |
| Bcl_DoubleTryParse           | invalid   |     9.761 ns |  0.3117 ns | 0.0171 ns |      - |         - |
| Bcl_DoubleTryParse_FloatOnly | invalid   |     9.765 ns |  0.6163 ns | 0.0338 ns |      - |         - |
| CharSpanParser_TryParse      | invalid   |    11.642 ns |  0.6570 ns | 0.0360 ns |      - |         - |
| ByteSpanParser_TryParse      | invalid   |    17.438 ns |  1.2805 ns | 0.0702 ns |      - |         - |
| **Convert_ToDouble**             | **thousands** |    **27.680 ns** |  **0.7394 ns** | **0.0405 ns** |      **-** |         **-** |
| Bcl_DoubleTryParse           | thousands |    26.227 ns |  2.2598 ns | 0.1239 ns |      - |         - |
| Bcl_DoubleTryParse_FloatOnly | thousands |    12.611 ns |  0.3395 ns | 0.0186 ns |      - |         - |
| CharSpanParser_TryParse      | thousands |    29.675 ns |  2.0007 ns | 0.1097 ns |      - |         - |
| ByteSpanParser_TryParse      | thousands |    31.087 ns |  4.3901 ns | 0.2406 ns |      - |         - |
