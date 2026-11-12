```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.9974)
Intel Core Ultra 7 270K Plus 3.70GHz, 1 CPU, 24 logical and 24 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3  

```
| Method                        | Categories          | Mean      | Error     | StdDev   | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|------------------------------ |-------------------- |----------:|----------:|---------:|------:|--------:|-------:|----------:|------------:|
| CompactDate8_Bcl              | compact-date-8      |  52.73 ns |  6.555 ns | 0.359 ns |  1.00 |    0.01 |      - |         - |          NA |
| CompactDate8_SafeConvert      | compact-date-8      |  88.53 ns |  8.116 ns | 0.445 ns |  1.68 |    0.01 | 0.0017 |      32 B |          NA |
| CompactDate8_Generic          | compact-date-8      |  57.70 ns | 13.771 ns | 0.755 ns |  1.09 |    0.01 |      - |         - |          NA |
| CompactDate8_Utf8             | compact-date-8      |  80.33 ns | 36.619 ns | 2.007 ns |  1.52 |    0.03 |      - |         - |          NA |
|                               |                     |           |           |          |       |         |        |           |             |
| CompactDateTime14_Bcl         | compact-datetime-14 |  42.85 ns |  5.437 ns | 0.298 ns |  1.00 |    0.01 |      - |         - |          NA |
| CompactDateTime14_SafeConvert | compact-datetime-14 |  86.72 ns | 53.622 ns | 2.939 ns |  2.02 |    0.06 | 0.0017 |      32 B |          NA |
| CompactDateTime14_Utf8        | compact-datetime-14 |  83.24 ns | 29.927 ns | 1.640 ns |  1.94 |    0.04 |      - |         - |          NA |
|                               |                     |           |           |          |       |         |        |           |             |
| DateOnly_Bcl                  | dateonly            |  41.90 ns |  8.808 ns | 0.483 ns |  1.00 |    0.01 |      - |         - |          NA |
| DateOnly_SafeConvert          | dateonly            |  45.18 ns | 19.375 ns | 1.062 ns |  1.08 |    0.02 |      - |         - |          NA |
| DateOnly_Utf8                 | dateonly            |  48.53 ns | 15.960 ns | 0.875 ns |  1.16 |    0.02 |      - |         - |          NA |
|                               |                     |           |           |          |       |         |        |           |             |
| Offset_Bcl                    | datetimeoffset      |  76.50 ns | 69.818 ns | 3.827 ns |  1.00 |    0.06 |      - |         - |          NA |
| Offset_SafeConvert            | datetimeoffset      |  81.14 ns |  7.567 ns | 0.415 ns |  1.06 |    0.05 |      - |         - |          NA |
| Offset_Utf8                   | datetimeoffset      |  87.31 ns | 18.732 ns | 1.027 ns |  1.14 |    0.05 |      - |         - |          NA |
|                               |                     |           |           |          |       |         |        |           |             |
| Duration_Parser               | duration-text       |  31.85 ns | 11.082 ns | 0.607 ns |     ? |       ? |      - |         - |           ? |
| Duration_SafeConvert          | duration-text       |  33.65 ns |  9.140 ns | 0.501 ns |     ? |       ? |      - |         - |           ? |
| Duration_Utf8                 | duration-text       |  39.66 ns |  9.166 ns | 0.502 ns |     ? |       ? |      - |         - |           ? |
|                               |                     |           |           |          |       |         |        |           |             |
| Iso_Bcl                       | iso-datetime        |  71.43 ns |  5.084 ns | 0.279 ns |  1.00 |    0.00 |      - |         - |          NA |
| Iso_SafeConvert               | iso-datetime        | 100.16 ns | 23.611 ns | 1.294 ns |  1.40 |    0.02 | 0.0017 |      32 B |          NA |
| Iso_Generic                   | iso-datetime        |  77.02 ns | 30.290 ns | 1.660 ns |  1.08 |    0.02 |      - |         - |          NA |
| Iso_Utf8                      | iso-datetime        |  81.71 ns |  9.574 ns | 0.525 ns |  1.14 |    0.01 |      - |         - |          NA |
|                               |                     |           |           |          |       |         |        |           |             |
| TimeOnly_Bcl                  | timeonly            |  57.98 ns | 24.476 ns | 1.342 ns |  1.00 |    0.03 |      - |         - |          NA |
| TimeOnly_SafeConvert          | timeonly            |  58.99 ns |  7.651 ns | 0.419 ns |  1.02 |    0.02 |      - |         - |          NA |
| TimeOnly_Utf8                 | timeonly            |  68.03 ns | 37.504 ns | 2.056 ns |  1.17 |    0.04 |      - |         - |          NA |
|                               |                     |           |           |          |       |         |        |           |             |
| TimeSpan_Bcl                  | timespan            |  41.95 ns |  1.482 ns | 0.081 ns |  1.00 |    0.00 |      - |         - |          NA |
| TimeSpan_SafeConvert          | timespan            |  58.83 ns |  3.612 ns | 0.198 ns |  1.40 |    0.00 |      - |         - |          NA |
|                               |                     |           |           |          |       |         |        |           |             |
| Unix_Seconds                  | unix-timestamp      |  35.35 ns |  9.871 ns | 0.541 ns |     ? |       ? | 0.0017 |      32 B |           ? |
| Unix_Milliseconds             | unix-timestamp      |  37.50 ns | 17.720 ns | 0.971 ns |     ? |       ? | 0.0017 |      32 B |           ? |
| Unix_Utf8Seconds              | unix-timestamp      |  15.29 ns |  5.348 ns | 0.293 ns |     ? |       ? |      - |         - |           ? |
| Unix_Utf8Milliseconds         | unix-timestamp      |  17.47 ns |  2.359 ns | 0.129 ns |     ? |       ? |      - |         - |           ? |
