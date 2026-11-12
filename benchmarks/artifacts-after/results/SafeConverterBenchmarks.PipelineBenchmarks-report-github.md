```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.9974)
Intel Core Ultra 7 270K Plus 3.70GHz, 1 CPU, 24 logical and 24 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3  

```
| Method            | Categories       | Mean       | Error      | StdDev    | Median     | Gen0   | Allocated |
|------------------ |----------------- |-----------:|-----------:|----------:|-----------:|-------:|----------:|
| Alloc_ToList      | allocating-apis  | 74.7269 ns |  7.8815 ns | 0.4320 ns | 74.6550 ns | 0.0038 |      72 B |
| Alloc_ToGuidList  | allocating-apis  | 48.5955 ns | 10.1712 ns | 0.5575 ns | 48.5608 ns | 0.0063 |     120 B |
| Alloc_ToBase64    | allocating-apis  | 21.9309 ns |  4.2732 ns | 0.2342 ns | 21.8166 ns | 0.0085 |     160 B |
| Alloc_ToBytes     | allocating-apis  |  2.4271 ns |  0.4161 ns | 0.0228 ns |  2.4145 ns | 0.0017 |      32 B |
| Alloc_TryWrite    | allocating-apis  |  0.0037 ns |  0.1095 ns | 0.0060 ns |  0.0004 ns |      - |         - |
|                   |                  |            |            |           |            |        |           |
| CleanByte_Plain   | clean-byte       |  0.5974 ns |  0.0213 ns | 0.0012 ns |  0.5978 ns |      - |         - |
| CleanByte_Quoted  | clean-byte       |  5.5405 ns |  2.7100 ns | 0.1485 ns |  5.5801 ns |      - |         - |
|                   |                  |            |            |           |            |        |           |
| CleanChar_Plain   | clean-char       |  0.0000 ns |  0.0000 ns | 0.0000 ns |  0.0000 ns |      - |         - |
| CleanChar_Quoted  | clean-char       |  5.5492 ns |  0.2745 ns | 0.0150 ns |  5.5568 ns |      - |         - |
| CleanChar_TrimAll | clean-char       |  4.1425 ns |  0.4810 ns | 0.0264 ns |  4.1343 ns |      - |         - |
|                   |                  |            |            |           |            |        |           |
| Generic_Int       | generic-vs-typed |  4.6635 ns |  0.0886 ns | 0.0049 ns |  4.6654 ns |      - |         - |
| Typed_Int         | generic-vs-typed |  4.6456 ns |  4.7910 ns | 0.2626 ns |  4.5998 ns |      - |         - |
| Generic_Guid      | generic-vs-typed | 10.7409 ns |  0.2834 ns | 0.0155 ns | 10.7327 ns |      - |         - |
| Typed_Guid        | generic-vs-typed | 12.9783 ns |  0.2310 ns | 0.0127 ns | 12.9785 ns |      - |         - |
| Generic_Decimal   | generic-vs-typed | 33.9289 ns |  4.5222 ns | 0.2479 ns | 33.8562 ns |      - |         - |
| Typed_Decimal     | generic-vs-typed | 35.4554 ns | 57.5485 ns | 3.1544 ns | 33.6708 ns |      - |         - |
| Generic_DateTime  | generic-vs-typed |  8.0486 ns |  0.5400 ns | 0.0296 ns |  8.0446 ns |      - |         - |
| Typed_DateTime    | generic-vs-typed |  8.2700 ns |  0.0861 ns | 0.0047 ns |  8.2676 ns |      - |         - |
|                   |                  |            |            |           |            |        |           |
| Utf8_Bool         | utf8-primitives  |  1.5755 ns |  0.6657 ns | 0.0365 ns |  1.5748 ns |      - |         - |
| Utf8_Decimal      | utf8-primitives  | 35.4952 ns | 15.8111 ns | 0.8667 ns | 35.0955 ns |      - |         - |
| Utf8_Guid         | utf8-primitives  | 13.8783 ns |  4.2869 ns | 0.2350 ns | 13.7857 ns |      - |         - |
| Utf8_Enum         | utf8-primitives  | 15.0684 ns |  3.0629 ns | 0.1679 ns | 15.0634 ns |      - |         - |
