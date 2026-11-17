```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.9974)
Intel Core Ultra 7 270K Plus 3.70GHz, 1 CPU, 24 logical and 24 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3  

```
| Method                  | Case    | Mean      | Error     | StdDev    | Allocated |
|------------------------ |-------- |----------:|----------:|----------:|----------:|
| **Bcl_BoolTryParse**        | **empty**   | **1.5321 ns** | **0.0662 ns** | **0.0036 ns** |         **-** |
| CharSpanParser_TryParse | empty   | 0.9242 ns | 0.3760 ns | 0.0206 ns |         - |
| ByteSpanParser_TryParse | empty   | 0.3951 ns | 0.0502 ns | 0.0028 ns |         - |
| **Bcl_BoolTryParse**        | **false**   | **0.7451 ns** | **0.0527 ns** | **0.0029 ns** |         **-** |
| CharSpanParser_TryParse | false   | 2.8030 ns | 0.0680 ns | 0.0037 ns |         - |
| ByteSpanParser_TryParse | false   | 1.8695 ns | 0.0697 ns | 0.0038 ns |         - |
| **Bcl_BoolTryParse**        | **FaLsE**   | **0.7522 ns** | **0.0366 ns** | **0.0020 ns** |         **-** |
| CharSpanParser_TryParse | FaLsE   | 2.8226 ns | 0.0722 ns | 0.0040 ns |         - |
| ByteSpanParser_TryParse | FaLsE   | 1.8558 ns | 0.1081 ns | 0.0059 ns |         - |
| **Bcl_BoolTryParse**        | **FALSE**   | **0.7536 ns** | **0.0810 ns** | **0.0044 ns** |         **-** |
| CharSpanParser_TryParse | FALSE   | 2.8174 ns | 0.2563 ns | 0.0140 ns |         - |
| ByteSpanParser_TryParse | FALSE   | 1.8734 ns | 0.1145 ns | 0.0063 ns |         - |
| **Bcl_BoolTryParse**        | **invalid** | **1.5289 ns** | **0.0511 ns** | **0.0028 ns** |         **-** |
| CharSpanParser_TryParse | invalid | 2.9875 ns | 0.2766 ns | 0.0152 ns |         - |
| ByteSpanParser_TryParse | invalid | 2.1853 ns | 0.1849 ns | 0.0101 ns |         - |
| **Bcl_BoolTryParse**        | **no**      | **1.5272 ns** | **0.0664 ns** | **0.0036 ns** |         **-** |
| CharSpanParser_TryParse | no      | 2.7724 ns | 0.5961 ns | 0.0327 ns |         - |
| ByteSpanParser_TryParse | no      | 2.0935 ns | 0.6376 ns | 0.0350 ns |         - |
| **Bcl_BoolTryParse**        | **No**      | **0.9747 ns** | **0.2740 ns** | **0.0150 ns** |         **-** |
| CharSpanParser_TryParse | No      | 1.7947 ns | 0.3000 ns | 0.0164 ns |         - |
| ByteSpanParser_TryParse | No      | 1.4183 ns | 0.2359 ns | 0.0129 ns |         - |
| **Bcl_BoolTryParse**        | **one**     | **1.6870 ns** | **0.1925 ns** | **0.0106 ns** |         **-** |
| CharSpanParser_TryParse | one     | 1.5070 ns | 0.0786 ns | 0.0043 ns |         - |
| ByteSpanParser_TryParse | one     | 1.4779 ns | 2.4096 ns | 0.1321 ns |         - |
| **Bcl_BoolTryParse**        | **suffix**  | **1.9046 ns** | **0.3251 ns** | **0.0178 ns** |         **-** |
| CharSpanParser_TryParse | suffix  | 2.7030 ns | 0.1776 ns | 0.0097 ns |         - |
| ByteSpanParser_TryParse | suffix  | 1.6131 ns | 0.2317 ns | 0.0127 ns |         - |
| **Bcl_BoolTryParse**        | **true**    | **0.5715 ns** | **0.0531 ns** | **0.0029 ns** |         **-** |
| CharSpanParser_TryParse | true    | 2.5671 ns | 0.6086 ns | 0.0334 ns |         - |
| ByteSpanParser_TryParse | true    | 1.6737 ns | 0.0093 ns | 0.0005 ns |         - |
| **Bcl_BoolTryParse**        | **TrUe**    | **0.5696 ns** | **0.0724 ns** | **0.0040 ns** |         **-** |
| CharSpanParser_TryParse | TrUe    | 2.5402 ns | 0.1580 ns | 0.0087 ns |         - |
| ByteSpanParser_TryParse | TrUe    | 1.7041 ns | 0.3972 ns | 0.0218 ns |         - |
| **Bcl_BoolTryParse**        | **TRUE**    | **0.6193 ns** | **1.5403 ns** | **0.0844 ns** |         **-** |
| CharSpanParser_TryParse | TRUE    | 2.5462 ns | 0.2319 ns | 0.0127 ns |         - |
| ByteSpanParser_TryParse | TRUE    | 1.6871 ns | 0.0194 ns | 0.0011 ns |         - |
| **Bcl_BoolTryParse**        | **wrapped** | **2.4568 ns** | **0.4763 ns** | **0.0261 ns** |         **-** |
| CharSpanParser_TryParse | wrapped | 3.9946 ns | 0.8482 ns | 0.0465 ns |         - |
| ByteSpanParser_TryParse | wrapped | 4.4884 ns | 0.2517 ns | 0.0138 ns |         - |
| **Bcl_BoolTryParse**        | **yes**     | **1.6909 ns** | **0.2387 ns** | **0.0131 ns** |         **-** |
| CharSpanParser_TryParse | yes     | 2.1786 ns | 0.7834 ns | 0.0429 ns |         - |
| ByteSpanParser_TryParse | yes     | 1.6526 ns | 0.9181 ns | 0.0503 ns |         - |
| **Bcl_BoolTryParse**        | **YES**     | **1.7044 ns** | **0.1177 ns** | **0.0064 ns** |         **-** |
| CharSpanParser_TryParse | YES     | 2.1255 ns | 0.0088 ns | 0.0005 ns |         - |
| ByteSpanParser_TryParse | YES     | 2.2897 ns | 0.4330 ns | 0.0237 ns |         - |
| **Bcl_BoolTryParse**        | **zero**    | **1.7142 ns** | **0.0192 ns** | **0.0011 ns** |         **-** |
| CharSpanParser_TryParse | zero    | 1.5964 ns | 0.2227 ns | 0.0122 ns |         - |
| ByteSpanParser_TryParse | zero    | 1.5083 ns | 0.2109 ns | 0.0116 ns |         - |
