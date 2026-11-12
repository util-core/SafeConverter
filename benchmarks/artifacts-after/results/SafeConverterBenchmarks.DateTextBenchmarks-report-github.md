```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.9974)
Intel Core Ultra 7 270K Plus 3.70GHz, 1 CPU, 24 logical and 24 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3  

```
| Method                        | Categories          | Mean       | Error      | StdDev    | Ratio | RatioSD | Allocated | Alloc Ratio |
|------------------------------ |-------------------- |-----------:|-----------:|----------:|------:|--------:|----------:|------------:|
| CompactDate8_Bcl              | compact-date-8      |  73.893 ns | 16.4205 ns | 0.9001 ns |  1.00 |    0.01 |         - |          NA |
| CompactDate8_SafeConvert      | compact-date-8      |   8.092 ns |  1.2168 ns | 0.0667 ns |  0.11 |    0.00 |         - |          NA |
| CompactDate8_Generic          | compact-date-8      |   8.217 ns |  1.1391 ns | 0.0624 ns |  0.11 |    0.00 |         - |          NA |
| CompactDate8_Utf8             | compact-date-8      |   8.736 ns |  1.0841 ns | 0.0594 ns |  0.12 |    0.00 |         - |          NA |
|                               |                     |            |            |           |       |         |           |             |
| CompactDateTime14_Bcl         | compact-datetime-14 |  68.120 ns | 27.4823 ns | 1.5064 ns |  1.00 |    0.03 |         - |          NA |
| CompactDateTime14_SafeConvert | compact-datetime-14 |  24.101 ns |  1.7193 ns | 0.0942 ns |  0.35 |    0.01 |         - |          NA |
| CompactDateTime14_Utf8        | compact-datetime-14 |  23.774 ns |  4.7757 ns | 0.2618 ns |  0.35 |    0.01 |         - |          NA |
|                               |                     |            |            |           |       |         |           |             |
| DateOnly_Bcl                  | dateonly            |  53.686 ns |  6.3556 ns | 0.3484 ns |  1.00 |    0.01 |         - |          NA |
| DateOnly_SafeConvert          | dateonly            |  54.893 ns |  5.4045 ns | 0.2962 ns |  1.02 |    0.01 |         - |          NA |
| DateOnly_Utf8                 | dateonly            |  60.097 ns | 11.3990 ns | 0.6248 ns |  1.12 |    0.01 |         - |          NA |
|                               |                     |            |            |           |       |         |           |             |
| Offset_Bcl                    | datetimeoffset      |  94.173 ns | 10.9482 ns | 0.6001 ns |  1.00 |    0.01 |         - |          NA |
| Offset_SafeConvert            | datetimeoffset      | 110.620 ns | 15.3533 ns | 0.8416 ns |  1.17 |    0.01 |         - |          NA |
| Offset_Utf8                   | datetimeoffset      | 111.263 ns | 29.4783 ns | 1.6158 ns |  1.18 |    0.02 |         - |          NA |
|                               |                     |            |            |           |       |         |           |             |
| Duration_Parser               | duration-text       |  45.990 ns |  6.9706 ns | 0.3821 ns |     ? |       ? |         - |           ? |
| Duration_SafeConvert          | duration-text       |  46.607 ns | 15.4223 ns | 0.8453 ns |     ? |       ? |         - |           ? |
| Duration_Utf8                 | duration-text       |  52.307 ns |  5.2186 ns | 0.2860 ns |     ? |       ? |         - |           ? |
|                               |                     |            |            |           |       |         |           |             |
| Iso_Bcl                       | iso-datetime        |  90.138 ns | 16.5534 ns | 0.9073 ns |  1.00 |    0.01 |         - |          NA |
| Iso_SafeConvert               | iso-datetime        |   8.284 ns |  1.0627 ns | 0.0582 ns |  0.09 |    0.00 |         - |          NA |
| Iso_Generic                   | iso-datetime        |   8.046 ns |  0.3697 ns | 0.0203 ns |  0.09 |    0.00 |         - |          NA |
| Iso_Utf8                      | iso-datetime        |  11.026 ns |  2.0481 ns | 0.1123 ns |  0.12 |    0.00 |         - |          NA |
|                               |                     |            |            |           |       |         |           |             |
| TimeOnly_Bcl                  | timeonly            |  72.463 ns |  2.2586 ns | 0.1238 ns |  1.00 |    0.00 |         - |          NA |
| TimeOnly_SafeConvert          | timeonly            |  73.897 ns |  9.5549 ns | 0.5237 ns |  1.02 |    0.01 |         - |          NA |
| TimeOnly_Utf8                 | timeonly            |  78.032 ns |  6.0094 ns | 0.3294 ns |  1.08 |    0.00 |         - |          NA |
|                               |                     |            |            |           |       |         |           |             |
| TimeSpan_Bcl                  | timespan            |  41.767 ns |  0.5406 ns | 0.0296 ns |  1.00 |    0.00 |         - |          NA |
| TimeSpan_SafeConvert          | timespan            |  76.770 ns |  9.0420 ns | 0.4956 ns |  1.84 |    0.01 |         - |          NA |
|                               |                     |            |            |           |       |         |           |             |
| Unix_Seconds                  | unix-timestamp      |  15.882 ns |  0.1013 ns | 0.0056 ns |     ? |       ? |         - |           ? |
| Unix_Milliseconds             | unix-timestamp      |  18.138 ns |  0.4707 ns | 0.0258 ns |     ? |       ? |         - |           ? |
| Unix_Utf8Seconds              | unix-timestamp      |  16.706 ns |  1.9851 ns | 0.1088 ns |     ? |       ? |         - |           ? |
| Unix_Utf8Milliseconds         | unix-timestamp      |  19.852 ns |  1.3332 ns | 0.0731 ns |     ? |       ? |         - |           ? |
