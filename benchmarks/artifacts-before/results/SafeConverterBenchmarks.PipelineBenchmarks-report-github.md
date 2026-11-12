```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.9974)
Intel Core Ultra 7 270K Plus 3.70GHz, 1 CPU, 24 logical and 24 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3  

```
| Method            | Categories       | Mean        | Error       | StdDev    | Median      | Gen0   | Allocated |
|------------------ |----------------- |------------:|------------:|----------:|------------:|-------:|----------:|
| Alloc_ToList      | allocating-apis  | 107.2398 ns |   2.1940 ns | 0.1203 ns | 107.2340 ns | 0.0038 |      72 B |
| Alloc_ToGuidList  | allocating-apis  |  62.6517 ns |  24.8560 ns | 1.3624 ns |  62.3216 ns | 0.0063 |     120 B |
| Alloc_ToBase64    | allocating-apis  |  26.0267 ns |  30.8743 ns | 1.6923 ns |  25.1790 ns | 0.0085 |     160 B |
| Alloc_ToBytes     | allocating-apis  |   2.7450 ns |   6.6564 ns | 0.3649 ns |   2.6224 ns | 0.0017 |      32 B |
| Alloc_TryWrite    | allocating-apis  |   0.0494 ns |   0.2137 ns | 0.0117 ns |   0.0428 ns |      - |         - |
|                   |                  |             |             |           |             |        |           |
| CleanByte_Plain   | clean-byte       |   1.7206 ns |   0.2967 ns | 0.0163 ns |   1.7262 ns |      - |         - |
| CleanByte_Quoted  | clean-byte       |   3.7830 ns |   3.8344 ns | 0.2102 ns |   3.6900 ns |      - |         - |
|                   |                  |             |             |           |             |        |           |
| CleanChar_Plain   | clean-char       |   0.0008 ns |   0.0198 ns | 0.0011 ns |   0.0003 ns |      - |         - |
| CleanChar_Quoted  | clean-char       |   2.5708 ns |   6.7705 ns | 0.3711 ns |   2.3802 ns |      - |         - |
| CleanChar_TrimAll | clean-char       |   2.1763 ns |   1.4162 ns | 0.0776 ns |   2.1868 ns |      - |         - |
|                   |                  |             |             |           |             |        |           |
| Generic_Int       | generic-vs-typed |  21.2294 ns |   3.1298 ns | 0.1716 ns |  21.2025 ns |      - |         - |
| Typed_Int         | generic-vs-typed |  21.5758 ns |  11.7484 ns | 0.6440 ns |  21.6181 ns |      - |         - |
| Generic_Guid      | generic-vs-typed |  15.0791 ns |   1.7612 ns | 0.0965 ns |  15.1328 ns |      - |         - |
| Typed_Guid        | generic-vs-typed |  11.0282 ns |   0.6157 ns | 0.0338 ns |  11.0375 ns |      - |         - |
| Generic_Decimal   | generic-vs-typed |  27.6987 ns |   5.8767 ns | 0.3221 ns |  27.5612 ns |      - |         - |
| Typed_Decimal     | generic-vs-typed |  19.6133 ns |   1.2746 ns | 0.0699 ns |  19.6513 ns |      - |         - |
| Generic_DateTime  | generic-vs-typed |  79.4504 ns |  64.1437 ns | 3.5159 ns |  78.0283 ns |      - |         - |
| Typed_DateTime    | generic-vs-typed |  96.1001 ns |   8.7872 ns | 0.4817 ns |  96.3422 ns | 0.0017 |      32 B |
|                   |                  |             |             |           |             |        |           |
| Utf8_Bool         | utf8-primitives  |   3.7018 ns |   0.4415 ns | 0.0242 ns |   3.6963 ns |      - |         - |
| Utf8_Decimal      | utf8-primitives  |  31.0322 ns | 123.4394 ns | 6.7661 ns |  27.1763 ns |      - |         - |
| Utf8_Guid         | utf8-primitives  |  18.3291 ns |   4.1760 ns | 0.2289 ns |  18.3057 ns |      - |         - |
| Utf8_Enum         | utf8-primitives  |  20.3582 ns |   4.9149 ns | 0.2694 ns |  20.2075 ns |      - |         - |
