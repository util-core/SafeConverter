```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.9974)
Intel Core Ultra 7 270K Plus 3.70GHz, 1 CPU, 24 logical and 24 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3  

```
| Method                  | Case  | Mean      | Error     | StdDev    | Allocated |
|------------------------ |------ |----------:|----------:|----------:|----------:|
| **Convert_ToBoolean**       | **false** | **0.5691 ns** | **0.0165 ns** | **0.0009 ns** |         **-** |
| Bcl_BoolTryParse        | false | 0.7442 ns | 0.0846 ns | 0.0046 ns |         - |
| CharSpanParser_TryParse | false | 1.6469 ns | 0.2232 ns | 0.0122 ns |         - |
| ByteSpanParser_TryParse | false | 1.8584 ns | 0.0173 ns | 0.0009 ns |         - |
| **Convert_ToBoolean**       | **true**  | **0.3741 ns** | **0.0402 ns** | **0.0022 ns** |         **-** |
| Bcl_BoolTryParse        | true  | 0.5700 ns | 0.0707 ns | 0.0039 ns |         - |
| CharSpanParser_TryParse | true  | 1.5558 ns | 0.0876 ns | 0.0048 ns |         - |
| ByteSpanParser_TryParse | true  | 1.6812 ns | 0.1120 ns | 0.0061 ns |         - |
