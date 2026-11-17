```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.9974)
Intel Core Ultra 7 270K Plus 3.70GHz, 1 CPU, 24 logical and 24 physical cores
.NET SDK 11.0.100
  [Host]     : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  Job-YRGQGM : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

IterationCount=15  IterationTime=1s  WarmupCount=6  

```
| Method                            | Mean       | Error     | StdDev    | Median     | Gen0   | Gen1   | Allocated |
|---------------------------------- |-----------:|----------:|----------:|-----------:|-------:|-------:|----------:|
| Parse_Char_Name_First             |  1.8888 ns | 0.0113 ns | 0.0094 ns |  1.8909 ns |      - |      - |         - |
| Parse_Char_Name_Last              |  3.1516 ns | 0.0085 ns | 0.0076 ns |  3.1531 ns |      - |      - |         - |
| Parse_Char_Value_First            |  3.4483 ns | 0.0060 ns | 0.0050 ns |  3.4471 ns |      - |      - |         - |
| Parse_Char_Value_Last             |  3.6871 ns | 0.0141 ns | 0.0132 ns |  3.6936 ns |      - |      - |         - |
| Parse_Utf8_Name_First             |  2.4391 ns | 0.0137 ns | 0.0114 ns |  2.4430 ns |      - |      - |         - |
| Parse_Utf8_Name_Last              |  4.2790 ns | 0.0190 ns | 0.0178 ns |  4.2872 ns |      - |      - |         - |
| Parse_Utf8_Value_First            |  2.4364 ns | 0.0071 ns | 0.0059 ns |  2.4375 ns |      - |      - |         - |
| Parse_Utf8_Value_Last             |  2.6557 ns | 0.0127 ns | 0.0119 ns |  2.6577 ns |      - |      - |         - |
| Parse_Int_First                   |  0.6091 ns | 0.0050 ns | 0.0047 ns |  0.6079 ns |      - |      - |         - |
| Parse_Int_Last                    |  0.6090 ns | 0.0045 ns | 0.0042 ns |  0.6080 ns |      - |      - |         - |
| Parse_Generic_String_First        |  2.2315 ns | 0.0115 ns | 0.0107 ns |  2.2397 ns |      - |      - |         - |
| Parse_Generic_String_Last         |  3.5653 ns | 0.0671 ns | 0.0627 ns |  3.5475 ns |      - |      - |         - |
| Parse_Generic_Int_First           |  0.6128 ns | 0.0046 ns | 0.0043 ns |  0.6143 ns |      - |      - |         - |
| Parse_Generic_Int_Last            |  0.6122 ns | 0.0066 ns | 0.0062 ns |  0.6100 ns |      - |      - |         - |
| ParseObject_BoxedName_First       |  2.6051 ns | 0.0120 ns | 0.0112 ns |  2.6090 ns |      - |      - |         - |
| ParseObject_BoxedName_Last        |  3.5572 ns | 0.0146 ns | 0.0137 ns |  3.5538 ns |      - |      - |         - |
| ParseObject_BoxedInt_First        |  1.9535 ns | 0.0138 ns | 0.0129 ns |  1.9574 ns |      - |      - |         - |
| ParseObject_BoxedInt_Last         |  1.9422 ns | 0.0164 ns | 0.0154 ns |  1.9495 ns |      - |      - |         - |
| IsDefined_Int_First               |  0.2640 ns | 0.0034 ns | 0.0030 ns |  0.2632 ns |      - |      - |         - |
| IsDefined_Int_Last                |  0.2687 ns | 0.0051 ns | 0.0048 ns |  0.2710 ns |      - |      - |         - |
| IsDefined_Char_Name_First         |  1.8759 ns | 0.0083 ns | 0.0077 ns |  1.8736 ns |      - |      - |         - |
| IsDefined_Char_Name_Last          |  3.0972 ns | 0.0131 ns | 0.0123 ns |  3.1015 ns |      - |      - |         - |
| IsDefined_Utf8_Name_First         |  2.4382 ns | 0.0100 ns | 0.0094 ns |  2.4436 ns |      - |      - |         - |
| IsDefined_Utf8_Name_Last          |  4.2998 ns | 0.0158 ns | 0.0148 ns |  4.3049 ns |      - |      - |         - |
| Numeric_Instance_First            |  0.0724 ns | 0.0024 ns | 0.0023 ns |  0.0711 ns |      - |      - |         - |
| Numeric_Instance_Last             |  0.0680 ns | 0.0029 ns | 0.0027 ns |  0.0673 ns |      - |      - |         - |
| Numeric_String_Name_First         |  1.8651 ns | 0.0082 ns | 0.0077 ns |  1.8713 ns |      - |      - |         - |
| Numeric_String_Name_Last          |  3.0920 ns | 0.0125 ns | 0.0117 ns |  3.0959 ns |      - |      - |         - |
| Numeric_Object_Instance_First     |  3.9370 ns | 0.0105 ns | 0.0098 ns |  3.9370 ns |      - |      - |         - |
| Numeric_Object_Instance_Last      |  3.9369 ns | 0.0162 ns | 0.0152 ns |  3.9450 ns |      - |      - |         - |
| Numeric_Type_Instance_First       |  9.6810 ns | 0.0331 ns | 0.0310 ns |  9.6980 ns |      - |      - |         - |
| Numeric_Type_Instance_Last        |  6.3046 ns | 0.0350 ns | 0.0327 ns |  6.2991 ns |      - |      - |         - |
| Value_Instance_First              |  0.2344 ns | 0.0053 ns | 0.0047 ns |  0.2363 ns |      - |      - |         - |
| Value_Instance_Last               |  0.2337 ns | 0.0039 ns | 0.0036 ns |  0.2347 ns |      - |      - |         - |
| Value_String_Name_First           |  2.0790 ns | 0.0137 ns | 0.0128 ns |  2.0813 ns |      - |      - |         - |
| Value_String_Name_Last            |  3.4642 ns | 0.0127 ns | 0.0119 ns |  3.4611 ns |      - |      - |         - |
| Value_Object_Instance_First       |  4.0166 ns | 0.0231 ns | 0.0216 ns |  4.0102 ns |      - |      - |         - |
| Value_Object_Instance_Last        |  3.9851 ns | 0.0097 ns | 0.0091 ns |  3.9886 ns |      - |      - |         - |
| Value_Type_Instance_First         |  6.9903 ns | 0.0158 ns | 0.0140 ns |  6.9936 ns |      - |      - |         - |
| Value_Type_Instance_Last          |  6.9787 ns | 0.0234 ns | 0.0219 ns |  6.9842 ns |      - |      - |         - |
| Description_Instance_First        |  0.9504 ns | 0.0075 ns | 0.0070 ns |  0.9523 ns |      - |      - |         - |
| Description_Instance_Last         |  1.1225 ns | 0.0085 ns | 0.0079 ns |  1.1225 ns |      - |      - |         - |
| Description_Int_First             |  0.9483 ns | 0.0110 ns | 0.0103 ns |  0.9489 ns |      - |      - |         - |
| Description_Int_Last              |  0.9375 ns | 0.0121 ns | 0.0113 ns |  0.9378 ns |      - |      - |         - |
| Description_String_Name_First     |  2.3484 ns | 0.0085 ns | 0.0080 ns |  2.3508 ns |      - |      - |         - |
| Description_String_Name_Last      |  3.8660 ns | 0.0123 ns | 0.0115 ns |  3.8630 ns |      - |      - |         - |
| Description_Object_Instance_First |  4.5826 ns | 0.0077 ns | 0.0072 ns |  4.5827 ns |      - |      - |         - |
| Description_Object_Instance_Last  |  4.6403 ns | 0.0151 ns | 0.0141 ns |  4.6415 ns |      - |      - |         - |
| Description_Type_Instance_First   | 10.0420 ns | 0.0263 ns | 0.0246 ns | 10.0430 ns |      - |      - |         - |
| Description_Type_Instance_Last    | 10.1887 ns | 0.0360 ns | 0.0337 ns | 10.1840 ns |      - |      - |         - |
| GetItems                          |  0.3647 ns | 0.0049 ns | 0.0046 ns |  0.3637 ns |      - |      - |         - |
| Bcl_Parse_Name_First              |  7.3826 ns | 0.0170 ns | 0.0159 ns |  7.3884 ns |      - |      - |         - |
| Bcl_Parse_Name_Last               | 34.0592 ns | 0.0960 ns | 0.0802 ns | 34.0932 ns |      - |      - |         - |
| Bcl_Parse_Value_First             |  3.8462 ns | 0.0107 ns | 0.0100 ns |  3.8451 ns |      - |      - |         - |
| Bcl_Parse_Value_Last              |  2.8003 ns | 0.0063 ns | 0.0059 ns |  2.8015 ns |      - |      - |         - |
| Bcl_TryParse_Name_First           |  5.2750 ns | 0.0171 ns | 0.0160 ns |  5.2711 ns |      - |      - |         - |
| Bcl_TryParse_Name_Last            | 34.1206 ns | 0.1166 ns | 0.1090 ns | 34.1373 ns |      - |      - |         - |
| Bcl_TryParse_Value_First          |  6.6629 ns | 0.0145 ns | 0.0129 ns |  6.6677 ns |      - |      - |         - |
| Bcl_TryParse_Value_Last           |  7.3144 ns | 0.0341 ns | 0.0303 ns |  7.3209 ns |      - |      - |         - |
| Bcl_Parse_Type_String_First       |  8.1749 ns | 0.0367 ns | 0.0326 ns |  8.1834 ns | 0.0013 |      - |      24 B |
| Bcl_Parse_Type_String_Last        | 21.0872 ns | 0.2572 ns | 0.2405 ns | 21.0459 ns | 0.0013 |      - |      24 B |
| Bcl_IsDefined_Int_First           |  0.9250 ns | 0.0060 ns | 0.0056 ns |  0.9249 ns |      - |      - |         - |
| Bcl_IsDefined_Int_Last            |  1.4365 ns | 0.0048 ns | 0.0043 ns |  1.4366 ns |      - |      - |         - |
| Bcl_IsDefined_String_First        |  3.1404 ns | 0.0108 ns | 0.0101 ns |  3.1415 ns |      - |      - |         - |
| Bcl_IsDefined_String_Last         | 10.8603 ns | 0.0918 ns | 0.0859 ns | 10.8511 ns |      - |      - |         - |
| Bcl_TryParse_Name_IntCast_First   |  7.5713 ns | 0.0206 ns | 0.0192 ns |  7.5715 ns |      - |      - |         - |
| Bcl_TryParse_Name_IntCast_Last    | 34.0357 ns | 0.1015 ns | 0.0949 ns | 34.0783 ns |      - |      - |         - |
| Bcl_GetValues                     |  9.4718 ns | 0.0478 ns | 0.0424 ns |  9.4669 ns | 0.0055 |      - |     104 B |
| Bcl_GetNames                      | 11.9882 ns | 0.0684 ns | 0.0640 ns | 11.9808 ns | 0.0098 | 0.0000 |     184 B |
