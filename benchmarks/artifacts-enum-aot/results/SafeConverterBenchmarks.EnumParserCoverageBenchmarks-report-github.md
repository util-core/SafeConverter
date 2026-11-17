```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.9974)
Intel Core Ultra 7 270K Plus 3.70GHz, 1 CPU, 24 logical and 24 physical cores
.NET SDK 11.0.100
  [Host]           : .NET 8.0.30 (8.0.30, 8.0.3026.36720), X64 RyuJIT x86-64-v3
  jit-net8.0       : .NET 8.0.30 (8.0.30, 8.0.3026.36720), X64 RyuJIT x86-64-v3
  nativeaot-net8.0 : .NET 8.0.34, X64 NativeAOT x86-64-v3

IterationCount=15  IterationTime=1s  WarmupCount=6  

```
| Method                            | Job              | Runtime       | Mean       | Error     | StdDev    | Median     | Gen0   | Gen1   | Allocated |
|---------------------------------- |----------------- |-------------- |-----------:|----------:|----------:|-----------:|-------:|-------:|----------:|
| Parse_Char_Name_First             | jit-net8.0       | .NET 8.0      | 12.1339 ns | 0.0085 ns | 0.0071 ns | 12.1344 ns |      - |      - |         - |
| Parse_Char_Name_Last              | jit-net8.0       | .NET 8.0      | 10.3286 ns | 0.0158 ns | 0.0123 ns | 10.3234 ns |      - |      - |         - |
| Parse_Char_Value_First            | jit-net8.0       | .NET 8.0      |  9.1099 ns | 0.1357 ns | 0.1203 ns |  9.0801 ns |      - |      - |         - |
| Parse_Char_Value_Last             | jit-net8.0       | .NET 8.0      | 11.5098 ns | 0.2313 ns | 0.2050 ns | 11.4612 ns |      - |      - |         - |
| Parse_Utf8_Name_First             | jit-net8.0       | .NET 8.0      |  8.6114 ns | 0.0125 ns | 0.0098 ns |  8.6110 ns |      - |      - |         - |
| Parse_Utf8_Name_Last              | jit-net8.0       | .NET 8.0      | 11.6641 ns | 0.1736 ns | 0.1624 ns | 11.6517 ns |      - |      - |         - |
| Parse_Utf8_Value_First            | jit-net8.0       | .NET 8.0      | 11.4678 ns | 0.5466 ns | 0.4845 ns | 11.3846 ns |      - |      - |         - |
| Parse_Utf8_Value_Last             | jit-net8.0       | .NET 8.0      | 10.8649 ns | 0.6624 ns | 0.6196 ns | 10.8763 ns |      - |      - |         - |
| Parse_Int_First                   | jit-net8.0       | .NET 8.0      |  0.8144 ns | 0.0060 ns | 0.0053 ns |  0.8120 ns |      - |      - |         - |
| Parse_Int_Last                    | jit-net8.0       | .NET 8.0      |  0.8131 ns | 0.0015 ns | 0.0013 ns |  0.8130 ns |      - |      - |         - |
| Parse_Generic_String_First        | jit-net8.0       | .NET 8.0      |  8.4294 ns | 0.0116 ns | 0.0097 ns |  8.4339 ns |      - |      - |         - |
| Parse_Generic_String_Last         | jit-net8.0       | .NET 8.0      |  8.4887 ns | 0.9776 ns | 0.7632 ns |  8.6983 ns |      - |      - |         - |
| Parse_Generic_Int_First           | jit-net8.0       | .NET 8.0      |  1.4655 ns | 0.0087 ns | 0.0081 ns |  1.4612 ns |      - |      - |         - |
| Parse_Generic_Int_Last            | jit-net8.0       | .NET 8.0      |  1.4569 ns | 0.0012 ns | 0.0009 ns |  1.4570 ns |      - |      - |         - |
| ParseObject_BoxedName_First       | jit-net8.0       | .NET 8.0      |  8.8893 ns | 0.0404 ns | 0.0378 ns |  8.9059 ns |      - |      - |         - |
| ParseObject_BoxedName_Last        | jit-net8.0       | .NET 8.0      |  4.6937 ns | 0.0184 ns | 0.0172 ns |  4.6900 ns |      - |      - |         - |
| ParseObject_BoxedInt_First        | jit-net8.0       | .NET 8.0      |  2.9844 ns | 0.0121 ns | 0.0113 ns |  2.9793 ns |      - |      - |         - |
| ParseObject_BoxedInt_Last         | jit-net8.0       | .NET 8.0      |  2.9781 ns | 0.0099 ns | 0.0093 ns |  2.9812 ns |      - |      - |         - |
| IsDefined_Int_First               | jit-net8.0       | .NET 8.0      |  0.2466 ns | 0.0015 ns | 0.0012 ns |  0.2468 ns |      - |      - |         - |
| IsDefined_Int_Last                | jit-net8.0       | .NET 8.0      |  0.2487 ns | 0.0028 ns | 0.0025 ns |  0.2476 ns |      - |      - |         - |
| IsDefined_Char_Name_First         | jit-net8.0       | .NET 8.0      |  9.9884 ns | 0.0788 ns | 0.0615 ns |  9.9889 ns |      - |      - |         - |
| IsDefined_Char_Name_Last          | jit-net8.0       | .NET 8.0      | 10.0233 ns | 0.0392 ns | 0.0328 ns | 10.0076 ns |      - |      - |         - |
| IsDefined_Utf8_Name_First         | jit-net8.0       | .NET 8.0      |  6.0001 ns | 0.0213 ns | 0.0199 ns |  5.9889 ns |      - |      - |         - |
| IsDefined_Utf8_Name_Last          | jit-net8.0       | .NET 8.0      | 13.8788 ns | 0.0325 ns | 0.0304 ns | 13.8893 ns |      - |      - |         - |
| Numeric_Instance_First            | jit-net8.0       | .NET 8.0      |  0.5593 ns | 0.0048 ns | 0.0040 ns |  0.5598 ns |      - |      - |         - |
| Numeric_Instance_Last             | jit-net8.0       | .NET 8.0      |  0.5442 ns | 0.0072 ns | 0.0067 ns |  0.5447 ns |      - |      - |         - |
| Numeric_String_Name_First         | jit-net8.0       | .NET 8.0      |  6.5749 ns | 0.1882 ns | 0.1469 ns |  6.5327 ns |      - |      - |         - |
| Numeric_String_Name_Last          | jit-net8.0       | .NET 8.0      | 10.5931 ns | 0.0918 ns | 0.0717 ns | 10.5486 ns |      - |      - |         - |
| Numeric_Object_Instance_First     | jit-net8.0       | .NET 8.0      |  8.8892 ns | 0.0025 ns | 0.0022 ns |  8.8892 ns |      - |      - |         - |
| Numeric_Object_Instance_Last      | jit-net8.0       | .NET 8.0      |  8.8799 ns | 0.0318 ns | 0.0297 ns |  8.8633 ns |      - |      - |         - |
| Numeric_Type_Instance_First       | jit-net8.0       | .NET 8.0      | 13.0152 ns | 0.1098 ns | 0.1027 ns | 12.9854 ns |      - |      - |         - |
| Numeric_Type_Instance_Last        | jit-net8.0       | .NET 8.0      | 12.9473 ns | 0.0654 ns | 0.0612 ns | 12.9778 ns |      - |      - |         - |
| Value_Instance_First              | jit-net8.0       | .NET 8.0      |  0.4318 ns | 0.0056 ns | 0.0050 ns |  0.4295 ns |      - |      - |         - |
| Value_Instance_Last               | jit-net8.0       | .NET 8.0      |  0.4280 ns | 0.0010 ns | 0.0009 ns |  0.4283 ns |      - |      - |         - |
| Value_String_Name_First           | jit-net8.0       | .NET 8.0      |  7.7263 ns | 0.0285 ns | 0.0238 ns |  7.7166 ns |      - |      - |         - |
| Value_String_Name_Last            | jit-net8.0       | .NET 8.0      |  7.9500 ns | 0.0450 ns | 0.0376 ns |  7.9302 ns |      - |      - |         - |
| Value_Object_Instance_First       | jit-net8.0       | .NET 8.0      |  9.1268 ns | 0.0019 ns | 0.0018 ns |  9.1265 ns |      - |      - |         - |
| Value_Object_Instance_Last        | jit-net8.0       | .NET 8.0      |  8.9401 ns | 0.8560 ns | 0.8007 ns |  9.1241 ns |      - |      - |         - |
| Value_Type_Instance_First         | jit-net8.0       | .NET 8.0      | 15.7597 ns | 0.0091 ns | 0.0085 ns | 15.7588 ns |      - |      - |         - |
| Value_Type_Instance_Last          | jit-net8.0       | .NET 8.0      | 13.6459 ns | 3.2805 ns | 3.0686 ns | 16.1698 ns |      - |      - |         - |
| Description_Instance_First        | jit-net8.0       | .NET 8.0      |  2.2084 ns | 0.0176 ns | 0.0156 ns |  2.2005 ns |      - |      - |         - |
| Description_Instance_Last         | jit-net8.0       | .NET 8.0      |  2.1989 ns | 0.0026 ns | 0.0023 ns |  2.1996 ns |      - |      - |         - |
| Description_Int_First             | jit-net8.0       | .NET 8.0      |  1.7905 ns | 0.0043 ns | 0.0041 ns |  1.7903 ns |      - |      - |         - |
| Description_Int_Last              | jit-net8.0       | .NET 8.0      |  0.4006 ns | 0.0117 ns | 0.0091 ns |  0.3954 ns |      - |      - |         - |
| Description_String_Name_First     | jit-net8.0       | .NET 8.0      | 12.9315 ns | 2.4696 ns | 2.3101 ns | 13.5031 ns |      - |      - |         - |
| Description_String_Name_Last      | jit-net8.0       | .NET 8.0      | 12.2603 ns | 0.3945 ns | 0.3690 ns | 12.1057 ns |      - |      - |         - |
| Description_Object_Instance_First | jit-net8.0       | .NET 8.0      |  8.7800 ns | 2.1798 ns | 2.0390 ns | 10.4473 ns |      - |      - |         - |
| Description_Object_Instance_Last  | jit-net8.0       | .NET 8.0      |  8.7860 ns | 2.0887 ns | 1.9538 ns |  7.1991 ns |      - |      - |         - |
| Description_Type_Instance_First   | jit-net8.0       | .NET 8.0      | 22.1061 ns | 4.4662 ns | 4.1777 ns | 24.5051 ns |      - |      - |         - |
| Description_Type_Instance_Last    | jit-net8.0       | .NET 8.0      | 16.1816 ns | 0.0624 ns | 0.0584 ns | 16.1921 ns |      - |      - |         - |
| GetItems                          | jit-net8.0       | .NET 8.0      |  0.0000 ns | 0.0000 ns | 0.0000 ns |  0.0000 ns |      - |      - |         - |
| Bcl_Parse_Name_First              | jit-net8.0       | .NET 8.0      |  7.9764 ns | 1.6689 ns | 1.5611 ns |  7.0582 ns |      - |      - |         - |
| Bcl_Parse_Name_Last               | jit-net8.0       | .NET 8.0      | 30.2831 ns | 0.1222 ns | 0.1083 ns | 30.2369 ns |      - |      - |         - |
| Bcl_Parse_Value_First             | jit-net8.0       | .NET 8.0      |  2.7471 ns | 0.0028 ns | 0.0022 ns |  2.7474 ns |      - |      - |         - |
| Bcl_Parse_Value_Last              | jit-net8.0       | .NET 8.0      |  5.2249 ns | 1.3075 ns | 1.2230 ns |  5.8590 ns |      - |      - |         - |
| Bcl_TryParse_Name_First           | jit-net8.0       | .NET 8.0      |  7.7038 ns | 1.3042 ns | 1.2200 ns |  6.9977 ns |      - |      - |         - |
| Bcl_TryParse_Name_Last            | jit-net8.0       | .NET 8.0      | 29.3682 ns | 2.5825 ns | 2.0163 ns | 30.1900 ns |      - |      - |         - |
| Bcl_TryParse_Value_First          | jit-net8.0       | .NET 8.0      |  5.7245 ns | 0.0292 ns | 0.0273 ns |  5.7245 ns |      - |      - |         - |
| Bcl_TryParse_Value_Last           | jit-net8.0       | .NET 8.0      |  6.0742 ns | 0.0476 ns | 0.0445 ns |  6.0792 ns |      - |      - |         - |
| Bcl_Parse_Type_String_First       | jit-net8.0       | .NET 8.0      | 33.7500 ns | 8.4640 ns | 7.9172 ns | 39.0098 ns | 0.0013 |      - |      24 B |
| Bcl_Parse_Type_String_Last        | jit-net8.0       | .NET 8.0      | 62.8972 ns | 0.0932 ns | 0.0826 ns | 62.9108 ns | 0.0013 |      - |      24 B |
| Bcl_IsDefined_Int_First           | jit-net8.0       | .NET 8.0      |  2.2925 ns | 0.0025 ns | 0.0024 ns |  2.2934 ns |      - |      - |         - |
| Bcl_IsDefined_Int_Last            | jit-net8.0       | .NET 8.0      |  2.9006 ns | 0.0032 ns | 0.0030 ns |  2.9013 ns |      - |      - |         - |
| Bcl_IsDefined_String_First        | jit-net8.0       | .NET 8.0      |  9.9586 ns | 0.0057 ns | 0.0048 ns |  9.9591 ns |      - |      - |         - |
| Bcl_IsDefined_String_Last         | jit-net8.0       | .NET 8.0      | 37.9244 ns | 0.2687 ns | 0.2514 ns | 37.9839 ns |      - |      - |         - |
| Bcl_TryParse_Name_IntCast_First   | jit-net8.0       | .NET 8.0      |  7.1142 ns | 0.0240 ns | 0.0225 ns |  7.1027 ns |      - |      - |         - |
| Bcl_TryParse_Name_IntCast_Last    | jit-net8.0       | .NET 8.0      | 24.1768 ns | 0.1469 ns | 0.1227 ns | 24.1414 ns |      - |      - |         - |
| Bcl_GetValues                     | jit-net8.0       | .NET 8.0      | 16.3575 ns | 0.1043 ns | 0.0924 ns | 16.3287 ns | 0.0055 |      - |     104 B |
| Bcl_GetNames                      | jit-net8.0       | .NET 8.0      | 10.5801 ns | 0.1021 ns | 0.0905 ns | 10.5632 ns | 0.0098 | 0.0000 |     184 B |
| Parse_Char_Name_First             | nativeaot-net8.0 | NativeAOT 8.0 |  6.2570 ns | 2.0434 ns | 1.9114 ns |  5.1294 ns |      - |      - |         - |
| Parse_Char_Name_Last              | nativeaot-net8.0 | NativeAOT 8.0 |  7.2862 ns | 1.8931 ns | 1.7708 ns |  7.6609 ns |      - |      - |         - |
| Parse_Char_Value_First            | nativeaot-net8.0 | NativeAOT 8.0 |  7.6464 ns | 0.0075 ns | 0.0067 ns |  7.6451 ns |      - |      - |         - |
| Parse_Char_Value_Last             | nativeaot-net8.0 | NativeAOT 8.0 | 15.8769 ns | 0.0456 ns | 0.0426 ns | 15.8644 ns |      - |      - |         - |
| Parse_Utf8_Name_First             | nativeaot-net8.0 | NativeAOT 8.0 |  9.3320 ns | 0.0267 ns | 0.0250 ns |  9.3213 ns |      - |      - |         - |
| Parse_Utf8_Name_Last              | nativeaot-net8.0 | NativeAOT 8.0 | 14.3481 ns | 0.0603 ns | 0.0564 ns | 14.3210 ns |      - |      - |         - |
| Parse_Utf8_Value_First            | nativeaot-net8.0 | NativeAOT 8.0 |  9.8395 ns | 0.0343 ns | 0.0304 ns |  9.8351 ns |      - |      - |         - |
| Parse_Utf8_Value_Last             | nativeaot-net8.0 | NativeAOT 8.0 | 11.6828 ns | 0.0315 ns | 0.0295 ns | 11.6901 ns |      - |      - |         - |
| Parse_Int_First                   | nativeaot-net8.0 | NativeAOT 8.0 |  1.1252 ns | 0.0046 ns | 0.0043 ns |  1.1242 ns |      - |      - |         - |
| Parse_Int_Last                    | nativeaot-net8.0 | NativeAOT 8.0 |  1.1261 ns | 0.0046 ns | 0.0041 ns |  1.1256 ns |      - |      - |         - |
| Parse_Generic_String_First        | nativeaot-net8.0 | NativeAOT 8.0 |  8.2794 ns | 0.0017 ns | 0.0013 ns |  8.2794 ns |      - |      - |         - |
| Parse_Generic_String_Last         | nativeaot-net8.0 | NativeAOT 8.0 |  9.1925 ns | 0.0048 ns | 0.0043 ns |  9.1928 ns |      - |      - |         - |
| Parse_Generic_Int_First           | nativeaot-net8.0 | NativeAOT 8.0 |  2.2583 ns | 0.0048 ns | 0.0045 ns |  2.2594 ns |      - |      - |         - |
| Parse_Generic_Int_Last            | nativeaot-net8.0 | NativeAOT 8.0 |  2.2842 ns | 0.0106 ns | 0.0094 ns |  2.2810 ns |      - |      - |         - |
| ParseObject_BoxedName_First       | nativeaot-net8.0 | NativeAOT 8.0 |  7.9913 ns | 0.0284 ns | 0.0222 ns |  7.9794 ns |      - |      - |         - |
| ParseObject_BoxedName_Last        | nativeaot-net8.0 | NativeAOT 8.0 |  8.8692 ns | 0.0145 ns | 0.0121 ns |  8.8649 ns |      - |      - |         - |
| ParseObject_BoxedInt_First        | nativeaot-net8.0 | NativeAOT 8.0 |  4.1230 ns | 0.0128 ns | 0.0107 ns |  4.1270 ns |      - |      - |         - |
| ParseObject_BoxedInt_Last         | nativeaot-net8.0 | NativeAOT 8.0 |  4.1017 ns | 0.0123 ns | 0.0109 ns |  4.0983 ns |      - |      - |         - |
| IsDefined_Int_First               | nativeaot-net8.0 | NativeAOT 8.0 |  1.1172 ns | 0.0054 ns | 0.0051 ns |  1.1167 ns |      - |      - |         - |
| IsDefined_Int_Last                | nativeaot-net8.0 | NativeAOT 8.0 |  1.1209 ns | 0.0054 ns | 0.0051 ns |  1.1196 ns |      - |      - |         - |
| IsDefined_Char_Name_First         | nativeaot-net8.0 | NativeAOT 8.0 |  9.4496 ns | 0.0280 ns | 0.0262 ns |  9.4336 ns |      - |      - |         - |
| IsDefined_Char_Name_Last          | nativeaot-net8.0 | NativeAOT 8.0 |  9.9063 ns | 0.0050 ns | 0.0039 ns |  9.9046 ns |      - |      - |         - |
| IsDefined_Utf8_Name_First         | nativeaot-net8.0 | NativeAOT 8.0 |  9.3464 ns | 0.0260 ns | 0.0243 ns |  9.3484 ns |      - |      - |         - |
| IsDefined_Utf8_Name_Last          | nativeaot-net8.0 | NativeAOT 8.0 | 14.5730 ns | 0.0475 ns | 0.0444 ns | 14.5768 ns |      - |      - |         - |
| Numeric_Instance_First            | nativeaot-net8.0 | NativeAOT 8.0 |  0.3783 ns | 0.0027 ns | 0.0025 ns |  0.3767 ns |      - |      - |         - |
| Numeric_Instance_Last             | nativeaot-net8.0 | NativeAOT 8.0 |  0.3803 ns | 0.0041 ns | 0.0039 ns |  0.3789 ns |      - |      - |         - |
| Numeric_String_Name_First         | nativeaot-net8.0 | NativeAOT 8.0 | 12.6094 ns | 0.0613 ns | 0.0574 ns | 12.5665 ns |      - |      - |         - |
| Numeric_String_Name_Last          | nativeaot-net8.0 | NativeAOT 8.0 | 12.1857 ns | 0.0507 ns | 0.0474 ns | 12.1795 ns |      - |      - |         - |
| Numeric_Object_Instance_First     | nativeaot-net8.0 | NativeAOT 8.0 | 13.9309 ns | 2.0630 ns | 1.9298 ns | 15.3698 ns |      - |      - |         - |
| Numeric_Object_Instance_Last      | nativeaot-net8.0 | NativeAOT 8.0 | 12.3632 ns | 0.0381 ns | 0.0356 ns | 12.3366 ns |      - |      - |         - |
| Numeric_Type_Instance_First       | nativeaot-net8.0 | NativeAOT 8.0 | 24.6105 ns | 0.0531 ns | 0.0496 ns | 24.6176 ns |      - |      - |         - |
| Numeric_Type_Instance_Last        | nativeaot-net8.0 | NativeAOT 8.0 | 24.6036 ns | 0.0684 ns | 0.0640 ns | 24.6227 ns |      - |      - |         - |
| Value_Instance_First              | nativeaot-net8.0 | NativeAOT 8.0 |  1.5117 ns | 0.0100 ns | 0.0094 ns |  1.5094 ns |      - |      - |         - |
| Value_Instance_Last               | nativeaot-net8.0 | NativeAOT 8.0 |  1.5106 ns | 0.0191 ns | 0.0159 ns |  1.5053 ns |      - |      - |         - |
| Value_String_Name_First           | nativeaot-net8.0 | NativeAOT 8.0 |  6.1004 ns | 0.1516 ns | 0.1418 ns |  6.0239 ns |      - |      - |         - |
| Value_String_Name_Last            | nativeaot-net8.0 | NativeAOT 8.0 |  7.2168 ns | 0.0130 ns | 0.0115 ns |  7.2125 ns |      - |      - |         - |
| Value_Object_Instance_First       | nativeaot-net8.0 | NativeAOT 8.0 | 15.3299 ns | 1.7289 ns | 1.5326 ns | 16.0527 ns |      - |      - |         - |
| Value_Object_Instance_Last        | nativeaot-net8.0 | NativeAOT 8.0 | 15.5839 ns | 1.3753 ns | 1.1484 ns | 16.0822 ns |      - |      - |         - |
| Value_Type_Instance_First         | nativeaot-net8.0 | NativeAOT 8.0 | 37.6558 ns | 0.0532 ns | 0.0471 ns | 37.6690 ns |      - |      - |         - |
| Value_Type_Instance_Last          | nativeaot-net8.0 | NativeAOT 8.0 | 37.6112 ns | 0.0688 ns | 0.0644 ns | 37.6095 ns |      - |      - |         - |
| Description_Instance_First        | nativeaot-net8.0 | NativeAOT 8.0 |  3.2743 ns | 0.0018 ns | 0.0016 ns |  3.2743 ns |      - |      - |         - |
| Description_Instance_Last         | nativeaot-net8.0 | NativeAOT 8.0 |  3.0946 ns | 0.0042 ns | 0.0039 ns |  3.0949 ns |      - |      - |         - |
| Description_Int_First             | nativeaot-net8.0 | NativeAOT 8.0 |  2.1265 ns | 0.0016 ns | 0.0014 ns |  2.1263 ns |      - |      - |         - |
| Description_Int_Last              | nativeaot-net8.0 | NativeAOT 8.0 |  2.2028 ns | 0.0278 ns | 0.0260 ns |  2.1866 ns |      - |      - |         - |
| Description_String_Name_First     | nativeaot-net8.0 | NativeAOT 8.0 |  6.6982 ns | 0.0270 ns | 0.0211 ns |  6.7047 ns |      - |      - |         - |
| Description_String_Name_Last      | nativeaot-net8.0 | NativeAOT 8.0 |  7.8644 ns | 0.0521 ns | 0.0462 ns |  7.8418 ns |      - |      - |         - |
| Description_Object_Instance_First | nativeaot-net8.0 | NativeAOT 8.0 | 14.2266 ns | 0.0229 ns | 0.0203 ns | 14.2185 ns |      - |      - |         - |
| Description_Object_Instance_Last  | nativeaot-net8.0 | NativeAOT 8.0 | 14.2171 ns | 0.0722 ns | 0.0676 ns | 14.2062 ns |      - |      - |         - |
| Description_Type_Instance_First   | nativeaot-net8.0 | NativeAOT 8.0 | 40.0375 ns | 7.8565 ns | 7.3490 ns | 34.8471 ns |      - |      - |         - |
| Description_Type_Instance_Last    | nativeaot-net8.0 | NativeAOT 8.0 | 35.1948 ns | 0.1339 ns | 0.1187 ns | 35.1452 ns |      - |      - |         - |
| GetItems                          | nativeaot-net8.0 | NativeAOT 8.0 |  0.3801 ns | 0.0049 ns | 0.0045 ns |  0.3774 ns |      - |      - |         - |
| Bcl_Parse_Name_First              | nativeaot-net8.0 | NativeAOT 8.0 |  9.9126 ns | 0.0318 ns | 0.0298 ns |  9.8968 ns |      - |      - |         - |
| Bcl_Parse_Name_Last               | nativeaot-net8.0 | NativeAOT 8.0 | 24.4298 ns | 0.4303 ns | 0.4025 ns | 24.6205 ns |      - |      - |         - |
| Bcl_Parse_Value_First             | nativeaot-net8.0 | NativeAOT 8.0 |  4.2440 ns | 0.0095 ns | 0.0089 ns |  4.2491 ns |      - |      - |         - |
| Bcl_Parse_Value_Last              | nativeaot-net8.0 | NativeAOT 8.0 |  5.5835 ns | 1.6184 ns | 1.5139 ns |  4.7027 ns |      - |      - |         - |
| Bcl_TryParse_Name_First           | nativeaot-net8.0 | NativeAOT 8.0 |  9.9327 ns | 0.0340 ns | 0.0284 ns |  9.9329 ns |      - |      - |         - |
| Bcl_TryParse_Name_Last            | nativeaot-net8.0 | NativeAOT 8.0 | 25.0365 ns | 0.4340 ns | 0.4060 ns | 25.1418 ns |      - |      - |         - |
| Bcl_TryParse_Value_First          | nativeaot-net8.0 | NativeAOT 8.0 |  4.3008 ns | 0.0111 ns | 0.0104 ns |  4.3000 ns |      - |      - |         - |
| Bcl_TryParse_Value_Last           | nativeaot-net8.0 | NativeAOT 8.0 |  7.0433 ns | 1.6068 ns | 1.5030 ns |  7.9817 ns |      - |      - |         - |
| Bcl_Parse_Type_String_First       | nativeaot-net8.0 | NativeAOT 8.0 | 22.3065 ns | 0.0920 ns | 0.0860 ns | 22.2642 ns | 0.0013 |      - |      24 B |
| Bcl_Parse_Type_String_Last        | nativeaot-net8.0 | NativeAOT 8.0 | 40.4364 ns | 0.2143 ns | 0.1900 ns | 40.4256 ns | 0.0013 |      - |      24 B |
| Bcl_IsDefined_Int_First           | nativeaot-net8.0 | NativeAOT 8.0 |  7.7547 ns | 0.0524 ns | 0.0490 ns |  7.7516 ns |      - |      - |         - |
| Bcl_IsDefined_Int_Last            | nativeaot-net8.0 | NativeAOT 8.0 |  6.4466 ns | 0.2634 ns | 0.2464 ns |  6.4490 ns |      - |      - |         - |
| Bcl_IsDefined_String_First        | nativeaot-net8.0 | NativeAOT 8.0 | 21.5311 ns | 0.0674 ns | 0.0630 ns | 21.5082 ns |      - |      - |         - |
| Bcl_IsDefined_String_Last         | nativeaot-net8.0 | NativeAOT 8.0 | 37.0278 ns | 0.3134 ns | 0.2931 ns | 36.9845 ns |      - |      - |         - |
| Bcl_TryParse_Name_IntCast_First   | nativeaot-net8.0 | NativeAOT 8.0 | 13.1183 ns | 2.2580 ns | 2.1122 ns | 14.4644 ns |      - |      - |         - |
| Bcl_TryParse_Name_IntCast_Last    | nativeaot-net8.0 | NativeAOT 8.0 | 25.5377 ns | 0.5045 ns | 0.4719 ns | 25.6838 ns |      - |      - |         - |
| Bcl_GetValues                     | nativeaot-net8.0 | NativeAOT 8.0 | 20.5123 ns | 0.4594 ns | 0.4297 ns | 20.6696 ns | 0.0055 |      - |     104 B |
| Bcl_GetNames                      | nativeaot-net8.0 | NativeAOT 8.0 | 14.8666 ns | 0.1469 ns | 0.1375 ns | 14.8651 ns | 0.0098 |      - |     184 B |
