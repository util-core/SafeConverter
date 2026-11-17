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
| Parse_Char_Name_First             |  1.8709 ns | 0.0064 ns | 0.0060 ns |  1.8695 ns |      - |      - |         - |
| Parse_Char_Name_Last              |  3.1255 ns | 0.0119 ns | 0.0112 ns |  3.1263 ns |      - |      - |         - |
| Parse_Char_Value_First            |  3.4221 ns | 0.0086 ns | 0.0081 ns |  3.4219 ns |      - |      - |         - |
| Parse_Char_Value_Last             |  3.7140 ns | 0.0151 ns | 0.0141 ns |  3.7129 ns |      - |      - |         - |
| Parse_Utf8_Name_First             |  2.4117 ns | 0.0041 ns | 0.0034 ns |  2.4119 ns |      - |      - |         - |
| Parse_Utf8_Name_Last              |  4.2248 ns | 0.0181 ns | 0.0169 ns |  4.2271 ns |      - |      - |         - |
| Parse_Utf8_Value_First            |  2.4233 ns | 0.0052 ns | 0.0046 ns |  2.4221 ns |      - |      - |         - |
| Parse_Utf8_Value_Last             |  2.6277 ns | 0.0130 ns | 0.0122 ns |  2.6301 ns |      - |      - |         - |
| Parse_Int_First                   |  0.6107 ns | 0.0045 ns | 0.0042 ns |  0.6095 ns |      - |      - |         - |
| Parse_Int_Last                    |  0.5981 ns | 0.0045 ns | 0.0042 ns |  0.5977 ns |      - |      - |         - |
| Parse_Generic_String_First        |  1.8517 ns | 0.0060 ns | 0.0056 ns |  1.8526 ns |      - |      - |         - |
| Parse_Generic_String_Last         |  3.2213 ns | 0.0153 ns | 0.0143 ns |  3.2257 ns |      - |      - |         - |
| Parse_Generic_Int_First           |  0.6134 ns | 0.0071 ns | 0.0067 ns |  0.6168 ns |      - |      - |         - |
| Parse_Generic_Int_Last            |  0.6112 ns | 0.0053 ns | 0.0050 ns |  0.6135 ns |      - |      - |         - |
| ParseObject_BoxedName_First       |  2.0509 ns | 0.0124 ns | 0.0116 ns |  2.0508 ns |      - |      - |         - |
| ParseObject_BoxedName_Last        |  3.5381 ns | 0.0151 ns | 0.0133 ns |  3.5331 ns |      - |      - |         - |
| ParseObject_BoxedInt_First        |  1.8650 ns | 0.0222 ns | 0.0185 ns |  1.8595 ns |      - |      - |         - |
| ParseObject_BoxedInt_Last         |  1.8290 ns | 0.0062 ns | 0.0055 ns |  1.8281 ns |      - |      - |         - |
| IsDefined_Int_First               |  0.2631 ns | 0.0038 ns | 0.0035 ns |  0.2627 ns |      - |      - |         - |
| IsDefined_Int_Last                |  0.2601 ns | 0.0043 ns | 0.0040 ns |  0.2605 ns |      - |      - |         - |
| IsDefined_Char_Name_First         |  1.8675 ns | 0.0092 ns | 0.0086 ns |  1.8663 ns |      - |      - |         - |
| IsDefined_Char_Name_Last          |  3.1088 ns | 0.0114 ns | 0.0107 ns |  3.1125 ns |      - |      - |         - |
| IsDefined_Utf8_Name_First         |  2.4233 ns | 0.0115 ns | 0.0107 ns |  2.4234 ns |      - |      - |         - |
| IsDefined_Utf8_Name_Last          |  4.2806 ns | 0.0154 ns | 0.0144 ns |  4.2882 ns |      - |      - |         - |
| Numeric_Instance_First            |  0.0641 ns | 0.0013 ns | 0.0011 ns |  0.0639 ns |      - |      - |         - |
| Numeric_Instance_Last             |  0.0703 ns | 0.0030 ns | 0.0028 ns |  0.0711 ns |      - |      - |         - |
| Numeric_String_Name_First         |  1.8724 ns | 0.0085 ns | 0.0080 ns |  1.8766 ns |      - |      - |         - |
| Numeric_String_Name_Last          |  3.0657 ns | 0.0121 ns | 0.0114 ns |  3.0692 ns |      - |      - |         - |
| Numeric_Object_Instance_First     |  3.9233 ns | 0.0146 ns | 0.0137 ns |  3.9289 ns |      - |      - |         - |
| Numeric_Object_Instance_Last      |  3.9227 ns | 0.0209 ns | 0.0195 ns |  3.9295 ns |      - |      - |         - |
| Numeric_Type_Instance_First       |  6.5472 ns | 0.0274 ns | 0.0256 ns |  6.5490 ns |      - |      - |         - |
| Numeric_Type_Instance_Last        |  6.2892 ns | 0.0340 ns | 0.0318 ns |  6.2917 ns |      - |      - |         - |
| Value_Instance_First              |  0.2398 ns | 0.0040 ns | 0.0037 ns |  0.2404 ns |      - |      - |         - |
| Value_Instance_Last               |  0.2241 ns | 0.0053 ns | 0.0044 ns |  0.2242 ns |      - |      - |         - |
| Value_String_Name_First           |  2.0937 ns | 0.0080 ns | 0.0071 ns |  2.0960 ns |      - |      - |         - |
| Value_String_Name_Last            |  3.4040 ns | 0.0104 ns | 0.0087 ns |  3.4072 ns |      - |      - |         - |
| Value_Object_Instance_First       |  8.1394 ns | 0.0386 ns | 0.0361 ns |  8.1119 ns |      - |      - |         - |
| Value_Object_Instance_Last        |  8.1357 ns | 0.0349 ns | 0.0326 ns |  8.1185 ns |      - |      - |         - |
| Value_Type_Instance_First         | 10.1941 ns | 0.0568 ns | 0.0531 ns | 10.2049 ns |      - |      - |         - |
| Value_Type_Instance_Last          | 10.1364 ns | 0.0495 ns | 0.0463 ns | 10.1054 ns |      - |      - |         - |
| Description_Instance_First        |  0.6078 ns | 0.0144 ns | 0.0134 ns |  0.6011 ns |      - |      - |         - |
| Description_Instance_Last         |  0.0000 ns | 0.0000 ns | 0.0000 ns |  0.0000 ns |      - |      - |         - |
| Description_Int_First             |  0.9585 ns | 0.0094 ns | 0.0088 ns |  0.9593 ns |      - |      - |         - |
| Description_Int_Last              |  0.0000 ns | 0.0000 ns | 0.0000 ns |  0.0000 ns |      - |      - |         - |
| Description_String_Name_First     |  2.3923 ns | 0.0479 ns | 0.0400 ns |  2.3727 ns |      - |      - |         - |
| Description_String_Name_Last      |  5.1718 ns | 1.8241 ns | 1.7062 ns |  4.0066 ns |      - |      - |         - |
| Description_Object_Instance_First |  8.6266 ns | 0.0555 ns | 0.0519 ns |  8.5936 ns |      - |      - |         - |
| Description_Object_Instance_Last  |  3.2922 ns | 0.0030 ns | 0.0024 ns |  3.2922 ns |      - |      - |         - |
| Description_Type_Instance_First   | 10.2044 ns | 0.2191 ns | 0.1830 ns | 10.1144 ns |      - |      - |         - |
| Description_Type_Instance_Last    | 11.8758 ns | 0.0389 ns | 0.0345 ns | 11.8842 ns |      - |      - |         - |
| GetItems                          |  0.3691 ns | 0.0049 ns | 0.0044 ns |  0.3685 ns |      - |      - |         - |
| Bcl_Parse_Name_First              |  7.4586 ns | 0.0201 ns | 0.0188 ns |  7.4685 ns |      - |      - |         - |
| Bcl_Parse_Name_Last               | 34.4882 ns | 0.0766 ns | 0.0717 ns | 34.5030 ns |      - |      - |         - |
| Bcl_Parse_Value_First             |  3.8666 ns | 0.0159 ns | 0.0149 ns |  3.8611 ns |      - |      - |         - |
| Bcl_Parse_Value_Last              |  2.8068 ns | 0.0132 ns | 0.0117 ns |  2.8089 ns |      - |      - |         - |
| Bcl_TryParse_Name_First           |  5.3047 ns | 0.0260 ns | 0.0243 ns |  5.2970 ns |      - |      - |         - |
| Bcl_TryParse_Name_Last            | 34.5320 ns | 0.1378 ns | 0.1221 ns | 34.5756 ns |      - |      - |         - |
| Bcl_TryParse_Value_First          |  6.8706 ns | 0.0181 ns | 0.0169 ns |  6.8697 ns |      - |      - |         - |
| Bcl_TryParse_Value_Last           |  7.3488 ns | 0.0326 ns | 0.0305 ns |  7.3601 ns |      - |      - |         - |
| Bcl_Parse_Type_String_First       |  8.2346 ns | 0.0890 ns | 0.0789 ns |  8.2211 ns | 0.0013 |      - |      24 B |
| Bcl_Parse_Type_String_Last        | 21.2412 ns | 0.2453 ns | 0.2295 ns | 21.2053 ns | 0.0013 |      - |      24 B |
| Bcl_IsDefined_Int_First           |  0.9361 ns | 0.0059 ns | 0.0049 ns |  0.9362 ns |      - |      - |         - |
| Bcl_IsDefined_Int_Last            |  1.4359 ns | 0.0083 ns | 0.0077 ns |  1.4325 ns |      - |      - |         - |
| Bcl_IsDefined_String_First        |  3.1662 ns | 0.0162 ns | 0.0152 ns |  3.1659 ns |      - |      - |         - |
| Bcl_IsDefined_String_Last         | 11.0148 ns | 0.0935 ns | 0.0874 ns | 11.0449 ns |      - |      - |         - |
| Bcl_TryParse_Name_IntCast_First   |  8.0024 ns | 0.0503 ns | 0.0470 ns |  8.0206 ns |      - |      - |         - |
| Bcl_TryParse_Name_IntCast_Last    | 43.3410 ns | 0.2958 ns | 0.2767 ns | 43.3912 ns |      - |      - |         - |
| Bcl_GetValues                     | 13.8015 ns | 0.3213 ns | 0.3005 ns | 13.8612 ns | 0.0055 |      - |     104 B |
| Bcl_GetNames                      | 13.8460 ns | 0.5878 ns | 0.4908 ns | 13.6469 ns | 0.0098 | 0.0000 |     184 B |
