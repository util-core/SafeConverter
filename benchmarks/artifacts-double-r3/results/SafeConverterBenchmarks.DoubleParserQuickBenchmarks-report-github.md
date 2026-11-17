```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.9974)
Intel Core Ultra 7 270K Plus 3.70GHz, 1 CPU, 24 logical and 24 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3  

```
| Method                       | Case      | Mean      | Error      | StdDev    | Allocated |
|----------------------------- |---------- |----------:|-----------:|----------:|----------:|
| **Convert_ToDouble**             | **decimal**   | **34.367 ns** | **16.0469 ns** | **0.8796 ns** |         **-** |
| Bcl_DoubleTryParse           | decimal   | 30.592 ns |  0.6622 ns | 0.0363 ns |         - |
| Bcl_DoubleTryParse_FloatOnly | decimal   | 31.205 ns | 19.8684 ns | 1.0891 ns |         - |
| CharSpanParser_TryParse      | decimal   |  9.843 ns |  2.0722 ns | 0.1136 ns |         - |
| ByteSpanParser_TryParse      | decimal   | 10.385 ns |  3.2170 ns | 0.1763 ns |         - |
| **Convert_ToDouble**             | **thousands** | **36.533 ns** |  **5.6962 ns** | **0.3122 ns** |         **-** |
| Bcl_DoubleTryParse           | thousands | 34.119 ns |  0.6014 ns | 0.0330 ns |         - |
| Bcl_DoubleTryParse_FloatOnly | thousands | 20.574 ns |  5.3946 ns | 0.2957 ns |         - |
| CharSpanParser_TryParse      | thousands | 10.451 ns |  0.3221 ns | 0.0177 ns |         - |
| ByteSpanParser_TryParse      | thousands | 10.842 ns |  1.0891 ns | 0.0597 ns |         - |
