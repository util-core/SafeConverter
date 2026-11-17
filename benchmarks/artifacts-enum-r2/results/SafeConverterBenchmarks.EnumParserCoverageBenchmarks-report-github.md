```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.9974)
Intel Core Ultra 7 270K Plus 3.70GHz, 1 CPU, 24 logical and 24 physical cores
.NET SDK 11.0.100
  [Host]     : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  Job-YRGQGM : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

IterationCount=15  IterationTime=1s  WarmupCount=6  

```
| Method                            | Mean       | Error     | StdDev    | Gen0   | Gen1   | Allocated |
|---------------------------------- |-----------:|----------:|----------:|-------:|-------:|----------:|
| Parse_Char_Name_First             |  2.2139 ns | 0.0075 ns | 0.0070 ns |      - |      - |         - |
| Parse_Char_Name_Last              |  3.1216 ns | 0.0129 ns | 0.0114 ns |      - |      - |         - |
| Parse_Char_Value_First            |  3.4182 ns | 0.0072 ns | 0.0068 ns |      - |      - |         - |
| Parse_Char_Value_Last             |  3.6995 ns | 0.0140 ns | 0.0131 ns |      - |      - |         - |
| Parse_Utf8_Name_First             |  2.3913 ns | 0.0074 ns | 0.0069 ns |      - |      - |         - |
| Parse_Utf8_Name_Last              |  4.2245 ns | 0.0118 ns | 0.0111 ns |      - |      - |         - |
| Parse_Utf8_Value_First            |  2.4209 ns | 0.0037 ns | 0.0033 ns |      - |      - |         - |
| Parse_Utf8_Value_Last             |  2.6111 ns | 0.0093 ns | 0.0087 ns |      - |      - |         - |
| Parse_Int_First                   |  0.6064 ns | 0.0052 ns | 0.0046 ns |      - |      - |         - |
| Parse_Int_Last                    |  0.6084 ns | 0.0028 ns | 0.0025 ns |      - |      - |         - |
| Parse_Generic_String_First        |  2.2183 ns | 0.0059 ns | 0.0056 ns |      - |      - |         - |
| Parse_Generic_String_Last         |  3.5764 ns | 0.0779 ns | 0.0729 ns |      - |      - |         - |
| Parse_Generic_Int_First           |  0.6067 ns | 0.0066 ns | 0.0062 ns |      - |      - |         - |
| Parse_Generic_Int_Last            |  0.6096 ns | 0.0044 ns | 0.0041 ns |      - |      - |         - |
| ParseObject_BoxedName_First       |  2.4190 ns | 0.0202 ns | 0.0189 ns |      - |      - |         - |
| ParseObject_BoxedName_Last        |  3.5356 ns | 0.0190 ns | 0.0168 ns |      - |      - |         - |
| ParseObject_BoxedInt_First        |  1.9378 ns | 0.0141 ns | 0.0132 ns |      - |      - |         - |
| ParseObject_BoxedInt_Last         |  1.9315 ns | 0.0150 ns | 0.0140 ns |      - |      - |         - |
| IsDefined_Int_First               |  0.2626 ns | 0.0042 ns | 0.0040 ns |      - |      - |         - |
| IsDefined_Int_Last                |  0.2623 ns | 0.0049 ns | 0.0045 ns |      - |      - |         - |
| IsDefined_Char_Name_First         |  1.9504 ns | 0.0072 ns | 0.0067 ns |      - |      - |         - |
| IsDefined_Char_Name_Last          |  3.0782 ns | 0.0107 ns | 0.0090 ns |      - |      - |         - |
| IsDefined_Utf8_Name_First         |  2.4004 ns | 0.0060 ns | 0.0056 ns |      - |      - |         - |
| IsDefined_Utf8_Name_Last          |  4.2514 ns | 0.0244 ns | 0.0228 ns |      - |      - |         - |
| Numeric_Instance_First            |  0.0573 ns | 0.0023 ns | 0.0022 ns |      - |      - |         - |
| Numeric_Instance_Last             |  0.0587 ns | 0.0019 ns | 0.0018 ns |      - |      - |         - |
| Numeric_String_Name_First         |  1.8683 ns | 0.0081 ns | 0.0076 ns |      - |      - |         - |
| Numeric_String_Name_Last          |  3.0371 ns | 0.0091 ns | 0.0081 ns |      - |      - |         - |
| Numeric_Object_Instance_First     |  3.8976 ns | 0.0197 ns | 0.0185 ns |      - |      - |         - |
| Numeric_Object_Instance_Last      |  7.9228 ns | 0.0281 ns | 0.0262 ns |      - |      - |         - |
| Numeric_Type_Instance_First       |  6.2719 ns | 0.0337 ns | 0.0315 ns |      - |      - |         - |
| Numeric_Type_Instance_Last        |  6.2566 ns | 0.0150 ns | 0.0141 ns |      - |      - |         - |
| Value_Instance_First              |  0.2385 ns | 0.0052 ns | 0.0046 ns |      - |      - |         - |
| Value_Instance_Last               |  0.2357 ns | 0.0055 ns | 0.0051 ns |      - |      - |         - |
| Value_String_Name_First           |  2.0618 ns | 0.0067 ns | 0.0063 ns |      - |      - |         - |
| Value_String_Name_Last            |  3.4865 ns | 0.0165 ns | 0.0154 ns |      - |      - |         - |
| Value_Object_Instance_First       |  3.9877 ns | 0.0084 ns | 0.0075 ns |      - |      - |         - |
| Value_Object_Instance_Last        |  4.0042 ns | 0.0165 ns | 0.0155 ns |      - |      - |         - |
| Value_Type_Instance_First         |  6.9795 ns | 0.0225 ns | 0.0200 ns |      - |      - |         - |
| Value_Type_Instance_Last          |  6.9722 ns | 0.0192 ns | 0.0170 ns |      - |      - |         - |
| Description_Instance_First        |  1.1230 ns | 0.0115 ns | 0.0107 ns |      - |      - |         - |
| Description_Instance_Last         |  1.1093 ns | 0.0060 ns | 0.0057 ns |      - |      - |         - |
| Description_Int_First             |  0.9449 ns | 0.0070 ns | 0.0065 ns |      - |      - |         - |
| Description_Int_Last              |  1.1213 ns | 0.0080 ns | 0.0075 ns |      - |      - |         - |
| Description_String_Name_First     |  2.5111 ns | 0.0131 ns | 0.0116 ns |      - |      - |         - |
| Description_String_Name_Last      |  3.9805 ns | 0.0117 ns | 0.0110 ns |      - |      - |         - |
| Description_Object_Instance_First |  4.6059 ns | 0.0153 ns | 0.0136 ns |      - |      - |         - |
| Description_Object_Instance_Last  |  4.6146 ns | 0.0142 ns | 0.0133 ns |      - |      - |         - |
| Description_Type_Instance_First   | 12.0599 ns | 0.0546 ns | 0.0511 ns |      - |      - |         - |
| Description_Type_Instance_Last    | 10.0095 ns | 0.0252 ns | 0.0224 ns |      - |      - |         - |
| GetItems                          |  0.3638 ns | 0.0059 ns | 0.0055 ns |      - |      - |         - |
| Bcl_Parse_Name_First              |  7.9408 ns | 0.0234 ns | 0.0218 ns |      - |      - |         - |
| Bcl_Parse_Name_Last               | 34.2515 ns | 0.1693 ns | 0.1583 ns |      - |      - |         - |
| Bcl_Parse_Value_First             |  7.1157 ns | 0.0293 ns | 0.0274 ns |      - |      - |         - |
| Bcl_Parse_Value_Last              |  2.8077 ns | 0.0114 ns | 0.0106 ns |      - |      - |         - |
| Bcl_TryParse_Name_First           |  5.2743 ns | 0.0156 ns | 0.0146 ns |      - |      - |         - |
| Bcl_TryParse_Name_Last            | 34.2414 ns | 0.1077 ns | 0.0899 ns |      - |      - |         - |
| Bcl_TryParse_Value_First          |  6.8329 ns | 0.0257 ns | 0.0228 ns |      - |      - |         - |
| Bcl_TryParse_Value_Last           |  7.4890 ns | 0.0434 ns | 0.0406 ns |      - |      - |         - |
| Bcl_Parse_Type_String_First       |  8.1823 ns | 0.0348 ns | 0.0326 ns | 0.0013 |      - |      24 B |
| Bcl_Parse_Type_String_Last        | 21.2714 ns | 0.2456 ns | 0.2297 ns | 0.0013 |      - |      24 B |
| Bcl_IsDefined_Int_First           |  0.9312 ns | 0.0087 ns | 0.0081 ns |      - |      - |         - |
| Bcl_IsDefined_Int_Last            |  1.4439 ns | 0.0055 ns | 0.0048 ns |      - |      - |         - |
| Bcl_IsDefined_String_First        |  3.1744 ns | 0.0053 ns | 0.0050 ns |      - |      - |         - |
| Bcl_IsDefined_String_Last         | 10.9900 ns | 0.1364 ns | 0.1275 ns |      - |      - |         - |
| Bcl_TryParse_Name_IntCast_First   |  7.1239 ns | 0.0153 ns | 0.0143 ns |      - |      - |         - |
| Bcl_TryParse_Name_IntCast_Last    | 34.0008 ns | 0.1084 ns | 0.1014 ns |      - |      - |         - |
| Bcl_GetValues                     |  9.4912 ns | 0.0192 ns | 0.0170 ns | 0.0055 |      - |     104 B |
| Bcl_GetNames                      | 12.0226 ns | 0.0611 ns | 0.0571 ns | 0.0098 | 0.0000 |     184 B |
