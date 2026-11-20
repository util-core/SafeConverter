# SafeConverter vs BCL:执行时间与堆分配

> 数据源:`benchmarks/artifacts-full-20261120/results/`(提交 `46e3f27`,全量默认 job)。
> 时间=Mean(ns);分配=每次调用堆分配(B);`<1 ns` 为测量地板;BCL 基线见表头。

## 一、字符串 → T:本库 vs `xx.TryParse`

### int

| 用例 | 本库 ns | BCL `int.TryParse` ns | 本库分配 | BCL分配 | 对比 |
|---|---:|---:|---:|---:|---:|
| digits | 5.14 | 18.51 | 0 B | 0 B | 0.28x |
| fraction | 3.18 | 12.43 | 0 B | 0 B | 0.26x |
| hex | 6.07 | 8.94 | 0 B | 0 B | 0.68x |
| invalid | 2.03 | 7.22 | 0 B | 0 B | 0.28x |
| max | 5.67 | 19.55 | 0 B | 0 B | 0.29x |
| multidot | 2.50 | 10.36 | 0 B | 0 B | 0.24x |
| overflow | 5.12 | 19.13 | 0 B | 0 B | 0.27x |
| signed | 5.04 | 19.07 | 0 B | 0 B | 0.26x |
| thousands | 5.92 | 18.19 | 0 B | 0 B | 0.33x |
| whitespace | 6.55 | 20.42 | 0 B | 0 B | 0.32x |

### long

| 用例 | 本库 ns | BCL `long.TryParse` ns | 本库分配 | BCL分配 | 对比 |
|---|---:|---:|---:|---:|---:|
| digits | 7.35 | 24.70 | 0 B | 0 B | 0.30x |
| fraction | 7.75 | 18.68 | 0 B | 0 B | 0.42x |
| hex | 9.94 | 9.31 | 0 B | 0 B | 1.07x |
| hex_min | 9.87 | 9.30 | 0 B | 0 B | 1.06x |
| invalid | 2.25 | 7.21 | 0 B | 0 B | 0.31x |
| max | 10.68 | 37.49 | 0 B | 0 B | 0.28x |
| max_thousands | 13.43 | 39.40 | 0 B | 0 B | 0.34x |
| min | 10.85 | 33.73 | 0 B | 0 B | 0.32x |
| multidot | 2.68 | 9.27 | 0 B | 0 B | 0.29x |
| overflow | 9.95 | 38.26 | 0 B | 0 B | 0.26x |
| plus | 7.27 | 26.54 | 0 B | 0 B | 0.27x |
| signed | 7.28 | 24.45 | 0 B | 0 B | 0.30x |
| signed_fraction | 7.71 | 21.71 | 0 B | 0 B | 0.35x |
| suffix | 7.25 | 22.85 | 0 B | 0 B | 0.32x |
| thousands | 9.95 | 28.61 | 0 B | 0 B | 0.35x |
| underflow | 19.10 | 35.41 | 0 B | 0 B | 0.54x |
| whitespace | 9.03 | 26.94 | 0 B | 0 B | 0.34x |

### short

| 用例 | 本库 ns | BCL `short.TryParse` ns | 本库分配 | BCL分配 | 对比 |
|---|---:|---:|---:|---:|---:|
| digits | 3.08 | 12.14 | 0 B | 0 B | 0.25x |
| fraction | 3.56 | 12.30 | 0 B | 0 B | 0.29x |
| hex | 4.92 | 9.44 | 0 B | 0 B | 0.52x |
| hex_min | 4.94 | 8.96 | 0 B | 0 B | 0.55x |
| invalid | 2.21 | 7.47 | 0 B | 0 B | 0.30x |
| max | 3.51 | 14.27 | 0 B | 0 B | 0.25x |
| max_thousands | 5.43 | 15.09 | 0 B | 0 B | 0.36x |
| min | 3.50 | 18.61 | 0 B | 0 B | 0.19x |
| multidot | 2.55 | 8.86 | 0 B | 0 B | 0.29x |
| overflow | 3.33 | 13.65 | 0 B | 0 B | 0.24x |
| plus | 3.12 | 12.07 | 0 B | 0 B | 0.26x |
| signed | 3.12 | 13.08 | 0 B | 0 B | 0.24x |
| signed_fraction | 3.51 | 13.38 | 0 B | 0 B | 0.26x |
| suffix | 3.30 | 13.33 | 0 B | 0 B | 0.25x |
| thousands | 4.38 | 13.80 | 0 B | 0 B | 0.32x |
| underflow | 3.32 | 14.19 | 0 B | 0 B | 0.23x |
| whitespace | 5.29 | 13.19 | 0 B | 0 B | 0.40x |

### ushort

| 用例 | 本库 ns | BCL `ushort.TryParse` ns | 本库分配 | BCL分配 | 对比 |
|---|---:|---:|---:|---:|---:|
| digits | 3.02 | 13.24 | 0 B | 0 B | 0.23x |
| fraction | 3.68 | 12.40 | 0 B | 0 B | 0.30x |
| hex | 4.97 | 9.51 | 0 B | 0 B | 0.52x |
| hex_max | 4.94 | 9.46 | 0 B | 0 B | 0.52x |
| hex_overflow | 5.05 | 8.77 | 0 B | 0 B | 0.58x |
| invalid | 1.86 | 7.77 | 0 B | 0 B | 0.24x |
| max | 3.39 | 13.63 | 0 B | 0 B | 0.25x |
| max_thousands | 5.08 | 14.81 | 0 B | 0 B | 0.34x |
| min | 1.92 | 8.74 | 0 B | 0 B | 0.22x |
| multidot | 2.47 | 8.72 | 0 B | 0 B | 0.28x |
| negative | 3.12 | 13.37 | 0 B | 0 B | 0.23x |
| overflow | 3.35 | 14.00 | 0 B | 0 B | 0.24x |
| plus | 3.04 | 12.37 | 0 B | 0 B | 0.25x |
| suffix | 3.56 | 12.26 | 0 B | 0 B | 0.29x |
| thousands | 4.16 | 13.07 | 0 B | 0 B | 0.32x |
| underflow | 2.00 | 9.11 | 0 B | 0 B | 0.22x |
| whitespace | 4.85 | 13.22 | 0 B | 0 B | 0.37x |

### uint

| 用例 | 本库 ns | BCL `uint.TryParse` ns | 本库分配 | BCL分配 | 对比 |
|---|---:|---:|---:|---:|---:|
| digits | 3.78 | 14.70 | 0 B | 0 B | 0.26x |
| fraction | 4.56 | 14.18 | 0 B | 0 B | 0.32x |
| hex | 6.31 | 9.48 | 0 B | 0 B | 0.66x |
| hex_max | 6.31 | 9.49 | 0 B | 0 B | 0.67x |
| hex_overflow | 6.25 | 8.98 | 0 B | 0 B | 0.70x |
| invalid | 1.92 | 6.50 | 0 B | 0 B | 0.30x |
| max | 5.85 | 19.39 | 0 B | 0 B | 0.30x |
| max_thousands | 7.34 | 24.08 | 0 B | 0 B | 0.30x |
| min | 1.91 | 9.35 | 0 B | 0 B | 0.20x |
| multidot | 2.52 | 9.82 | 0 B | 0 B | 0.26x |
| negative | 2.88 | 12.53 | 0 B | 0 B | 0.23x |
| overflow | 5.22 | 20.24 | 0 B | 0 B | 0.26x |
| plus | 2.58 | 11.24 | 0 B | 0 B | 0.23x |
| signed_fraction | 6.88 | 12.32 | 0 B | 0 B | 0.56x |
| suffix | 4.20 | 15.12 | 0 B | 0 B | 0.28x |
| thousands | 6.41 | 17.85 | 0 B | 0 B | 0.36x |
| underflow | 2.10 | 14.67 | 0 B | 0 B | 0.14x |
| whitespace | 5.39 | 14.76 | 0 B | 0 B | 0.37x |

### ulong

| 用例 | 本库 ns | BCL `ulong.TryParse` ns | 本库分配 | BCL分配 | 对比 |
|---|---:|---:|---:|---:|---:|
| digits | 6.76 | 21.93 | 0 B | 0 B | 0.31x |
| fraction | 6.97 | 19.08 | 0 B | 0 B | 0.37x |
| hex | 9.26 | 9.19 | 0 B | 0 B | 1.01x |
| hex_max | 9.26 | 9.86 | 0 B | 0 B | 0.94x |
| hex_overflow | 9.38 | 9.30 | 0 B | 0 B | 1.01x |
| invalid | 1.96 | 6.89 | 0 B | 0 B | 0.28x |
| max | 12.97 | 39.27 | 0 B | 0 B | 0.33x |
| max_thousands | 15.86 | 42.58 | 0 B | 0 B | 0.37x |
| min | 1.86 | 8.95 | 0 B | 0 B | 0.21x |
| multidot | 2.57 | 10.06 | 0 B | 0 B | 0.26x |
| negative | 2.77 | 11.74 | 0 B | 0 B | 0.24x |
| overflow | 12.40 | 37.96 | 0 B | 0 B | 0.33x |
| plus | 2.79 | 11.20 | 0 B | 0 B | 0.25x |
| signed_fraction | 3.63 | 12.50 | 0 B | 0 B | 0.29x |
| suffix | 6.82 | 18.36 | 0 B | 0 B | 0.37x |
| thousands | 9.98 | 24.16 | 0 B | 0 B | 0.41x |
| underflow | 2.03 | 9.37 | 0 B | 0 B | 0.22x |
| whitespace | 8.31 | 23.24 | 0 B | 0 B | 0.36x |

### byte

| 用例 | 本库 ns | BCL `byte.TryParse` ns | 本库分配 | BCL分配 | 对比 |
|---|---:|---:|---:|---:|---:|
| digits | 2.67 | 11.20 | 0 B | 0 B | 0.24x |
| fraction | 3.34 | 11.37 | 0 B | 0 B | 0.29x |
| hex | 3.83 | 9.50 | 0 B | 0 B | 0.40x |
| hex_max | 3.83 | 9.33 | 0 B | 0 B | 0.41x |
| hex_overflow | 4.06 | 9.45 | 0 B | 0 B | 0.43x |
| invalid | 1.88 | 7.22 | 0 B | 0 B | 0.26x |
| max | 2.68 | 12.27 | 0 B | 0 B | 0.22x |
| max_thousands | 4.12 | 12.67 | 0 B | 0 B | 0.32x |
| min | 1.91 | 8.92 | 0 B | 0 B | 0.21x |
| multidot | 2.51 | 10.06 | 0 B | 0 B | 0.25x |
| negative | 2.81 | 12.78 | 0 B | 0 B | 0.22x |
| overflow | 2.25 | 12.13 | 0 B | 0 B | 0.19x |
| plus | 2.49 | 11.39 | 0 B | 0 B | 0.22x |
| suffix | 3.22 | 12.23 | 0 B | 0 B | 0.26x |
| thousands | 3.76 | 13.65 | 0 B | 0 B | 0.28x |
| underflow | 2.06 | 10.47 | 0 B | 0 B | 0.20x |
| whitespace | 4.04 | 11.20 | 0 B | 0 B | 0.36x |

### sbyte

| 用例 | 本库 ns | BCL `sbyte.TryParse` ns | 本库分配 | BCL分配 | 对比 |
|---|---:|---:|---:|---:|---:|
| digits | 2.73 | 11.90 | 0 B | 0 B | 0.23x |
| fraction | 3.29 | 12.06 | 0 B | 0 B | 0.27x |
| hex | 3.94 | 8.96 | 0 B | 0 B | 0.44x |
| hex_min | 3.96 | 9.29 | 0 B | 0 B | 0.43x |
| hex_overflow | 4.12 | 9.50 | 0 B | 0 B | 0.43x |
| invalid | 2.08 | 6.54 | 0 B | 0 B | 0.32x |
| max | 2.77 | 11.26 | 0 B | 0 B | 0.25x |
| max_thousands | 4.35 | 13.54 | 0 B | 0 B | 0.32x |
| min | 2.81 | 12.15 | 0 B | 0 B | 0.23x |
| multidot | 2.51 | 9.33 | 0 B | 0 B | 0.27x |
| negative | 2.81 | 12.18 | 0 B | 0 B | 0.23x |
| overflow | 2.39 | 11.07 | 0 B | 0 B | 0.22x |
| plus | 2.78 | 16.48 | 0 B | 0 B | 0.17x |
| signed_fraction | 3.28 | 12.56 | 0 B | 0 B | 0.26x |
| suffix | 3.18 | 11.42 | 0 B | 0 B | 0.28x |
| thousands | 4.37 | 13.83 | 0 B | 0 B | 0.32x |
| underflow | 2.57 | 12.13 | 0 B | 0 B | 0.21x |
| whitespace | 4.48 | 12.33 | 0 B | 0 B | 0.36x |

### float

| 用例 | 本库 ns | BCL `float.TryParse` ns | 本库分配 | BCL分配 | 对比 |
|---|---:|---:|---:|---:|---:|
| decimal | 7.14 | 18.09 | 0 B | 0 B | 0.39x |
| exponent | 30.61 | 24.11 | 0 B | 0 B | 1.27x |
| infinity | 11.88 | 9.82 | 0 B | 0 B | 1.21x |
| integer | 6.39 | 17.04 | 0 B | 0 B | 0.38x |
| invalid | 11.71 | 14.97 | 0 B | 0 B | 0.78x |
| many_digits | 8.32 | 24.56 | 0 B | 0 B | 0.34x |
| max | 29.24 | 22.75 | 0 B | 0 B | 1.29x |
| min | 29.87 | 23.46 | 0 B | 0 B | 1.27x |
| multidot | 16.01 | 12.75 | 0 B | 0 B | 1.26x |
| nan | 11.50 | 8.75 | 0 B | 0 B | 1.31x |
| short | 4.06 | 11.73 | 0 B | 0 B | 0.35x |
| signed | 5.75 | 15.64 | 0 B | 0 B | 0.37x |
| small | 6.46 | 13.55 | 0 B | 0 B | 0.48x |
| suffix | 24.90 | 18.56 | 0 B | 0 B | 1.34x |
| thousands | 8.66 | 27.55 | 0 B | 0 B | 0.31x |
| whitespace | 8.02 | 17.16 | 0 B | 0 B | 0.47x |

### double

| 用例 | 本库 ns | BCL `double.TryParse` ns | 本库分配 | BCL分配 | 对比 |
|---|---:|---:|---:|---:|---:|
| decimal | 7.46 | 23.83 | 0 B | 0 B | 0.31x |
| exponent | 29.07 | 23.52 | 0 B | 0 B | 1.24x |
| integer | 7.02 | 23.71 | 0 B | 0 B | 0.30x |
| invalid | 11.56 | 10.07 | 0 B | 0 B | 1.15x |
| thousands | 7.69 | 26.46 | 0 B | 0 B | 0.29x |

### decimal

| 用例 | 本库 ns | BCL `decimal.TryParse` ns | 本库分配 | BCL分配 | 对比 |
|---|---:|---:|---:|---:|---:|
| int | 6.44 | 14.42 | 0 B | 0 B | 0.45x |
| invalid | 2.78 | 7.11 | 0 B | 0 B | 0.39x |
| max | 26.23 | 60.60 | 0 B | 0 B | 0.43x |
| overflow | 24.22 | 55.63 | 0 B | 0 B | 0.44x |
| precision28 | 26.86 | 56.16 | 0 B | 0 B | 0.48x |
| simple | 9.21 | 18.76 | 0 B | 0 B | 0.49x |
| thousands | 9.55 | 22.65 | 0 B | 0 B | 0.42x |

### bool

| 用例 | 本库 ns | BCL `bool.TryParse` ns | 本库分配 | BCL分配 | 对比 |
|---|---:|---:|---:|---:|---:|
| empty | 1.13 | 1.69 | 0 B | 0 B | 0.67x |
| false | 1.65 | 0.93 | 0 B | 0 B | 1.78x |
| FaLsE | 1.61 | 0.93 | 0 B | 0 B | 1.74x |
| FALSE | 1.64 | 0.92 | 0 B | 0 B | 1.78x |
| invalid | 1.48 | 1.68 | 0 B | 0 B | 0.89x |
| no | 1.50 | 1.70 | 0 B | 0 B | 0.89x |
| No | 1.50 | 1.69 | 0 B | 0 B | 0.89x |
| one | 1.49 | 1.69 | 0 B | 0 B | 0.88x |
| suffix | 1.49 | 1.88 | 0 B | 0 B | 0.79x |
| true | 1.54 | 0.57 | 0 B | 0 B | 2.71x |
| TrUe | 1.55 | 0.57 | 0 B | 0 B | 2.73x |
| TRUE | 1.54 | 0.56 | 0 B | 0 B | 2.77x |
| wrapped | 3.34 | 2.41 | 0 B | 0 B | 1.39x |
| yes | 1.48 | 1.68 | 0 B | 0 B | 0.88x |
| YES | 1.48 | 1.67 | 0 B | 0 B | 0.89x |
| zero | 1.49 | 1.69 | 0 B | 0 B | 0.88x |

### char

| 用例 | 本库 ns | BCL `char.TryParse` ns | 本库分配 | BCL分配 | 对比 |
|---|---:|---:|---:|---:|---:|
| ascii | 1.49 | 0.37 | 0 B | 0 B | 4.05x |
| cjk | 1.49 | 0.37 | 0 B | 0 B | 4.03x |
| digit | 1.49 | 0.36 | 0 B | 0 B | 4.15x |
| emoji | 1.49 | 0.00 | 0 B | 0 B | - |
| empty | 1.11 | 0.01 | 0 B | 0 B | 195.44x |
| latin | 1.50 | 0.36 | 0 B | 0 B | 4.14x |
| quoted | 2.61 | 0.00 | 0 B | 0 B | 8689.33x |
| replacement | 1.48 | 0.37 | 0 B | 0 B | 3.98x |
| two_chars | 1.50 | 0.00 | 0 B | 0 B | - |
| whitespace | 2.22 | 0.00 | 0 B | 0 B | - |

### DateTime

| 用例 | 本库 ns | BCL `DateTime.TryParse` ns | 本库分配 | BCL分配 | 对比 |
|---|---:|---:|---:|---:|---:|
| compact | 11.72 | 19.96 | 0 B | 0 B | 0.59x |
| compact_date | 10.51 | 17.77 | 0 B | 0 B | 0.59x |
| date_only | 11.53 | 42.03 | 0 B | 0 B | 0.27x |
| invalid | 8.73 | 36.44 | 0 B | 0 B | 0.24x |
| iso | 11.31 | 71.82 | 0 B | 0 B | 0.16x |
| iso_t | 11.84 | 49.56 | 0 B | 0 B | 0.24x |
| timestamp | 5.90 | 17.28 | 0 B | 0 B | 0.34x |

### DateTimeOffset

| 用例 | 本库 ns | BCL `DateTimeOffset.TryParse` ns | 本库分配 | BCL分配 | 对比 |
|---|---:|---:|---:|---:|---:|
| compact | 8.83 | 16.75 | 0 B | 0 B | 0.53x |
| compact_date | 8.03 | 14.00 | 0 B | 0 B | 0.57x |
| date_only | 9.40 | 44.73 | 0 B | 0 B | 0.21x |
| invalid | 9.19 | 37.11 | 0 B | 0 B | 0.25x |
| iso | 9.56 | 74.24 | 0 B | 0 B | 0.13x |
| iso_offset | 9.18 | 70.07 | 0 B | 0 B | 0.13x |
| iso_t | 9.56 | 53.80 | 0 B | 0 B | 0.18x |
| iso_z | 10.30 | 55.67 | 0 B | 0 B | 0.18x |
| timestamp | 8.89 | 14.62 | 0 B | 0 B | 0.61x |

### DateOnly

| 用例 | 本库 ns | BCL `DateOnly.TryParse` ns | 本库分配 | BCL分配 | 对比 |
|---|---:|---:|---:|---:|---:|
| compact | 5.44 | 13.49 | 0 B | 0 B | 0.40x |
| compact_time | 5.96 | 14.56 | 0 B | 0 B | 0.41x |
| invalid | 7.08 | 35.77 | 0 B | 0 B | 0.20x |
| iso | 4.34 | 41.24 | 0 B | 0 B | 0.11x |
| iso_t | 6.10 | 49.54 | 0 B | 0 B | 0.12x |
| named | 66.91 | 64.77 | 0 B | 0 B | 1.03x |
| non_padded | 41.54 | 39.16 | 0 B | 0 B | 1.06x |
| slash | 4.30 | 40.62 | 0 B | 0 B | 0.11x |
| us | 46.26 | 44.75 | 0 B | 0 B | 1.03x |

### TimeOnly

| 用例 | 本库 ns | BCL `TimeOnly.TryParse` ns | 本库分配 | BCL分配 | 对比 |
|---|---:|---:|---:|---:|---:|
| ampm | 75.08 | 71.31 | 0 B | 0 B | 1.05x |
| date_t | 8.18 | 50.09 | 0 B | 0 B | 0.16x |
| date_t_hm | 49.59 | 47.84 | 0 B | 0 B | 1.04x |
| fraction8 | 82.56 | 76.30 | 0 B | 0 B | 1.08x |
| hhmm | 3.57 | 48.12 | 0 B | 0 B | 0.07x |
| hhmmss | 3.03 | 60.74 | 0 B | 0 B | 0.05x |
| hhmmss_fraction | 5.92 | 74.39 | 0 B | 0 B | 0.08x |
| invalid | 2.62 | 52.60 | 0 B | 0 B | 0.05x |
| non_padded | 2.75 | 52.52 | 0 B | 0 B | 0.05x |

### TimeSpan

| 用例 | 本库 ns | BCL `TimeSpan.TryParse` ns | 本库分配 | BCL分配 | 对比 |
|---|---:|---:|---:|---:|---:|
| combined | 9.84 | 107.09 | 0 B | 424 B | 0.09x |
| fraction | 19.38 | 107.33 | 0 B | 424 B | 0.18x |
| invalid | 13.46 | 11.77 | 0 B | 0 B | 1.14x |
| negative | 15.41 | 156.97 | 0 B | 424 B | 0.10x |
| plain_days | 24.20 | 21.35 | 0 B | 0 B | 1.13x |
| single_ms | 5.84 | 96.65 | 0 B | 424 B | 0.06x |
| single_s | 5.58 | 105.56 | 0 B | 424 B | 0.05x |
| standard | 48.05 | 43.87 | 0 B | 0 B | 1.10x |
| standard_short | 35.99 | 32.24 | 0 B | 0 B | 1.12x |

### Guid

| 用例 | 本库 ns | BCL `Guid.TryParse` ns | 本库分配 | BCL分配 | 对比 |
|---|---:|---:|---:|---:|---:|
| b | 11.56 | 15.69 | 0 B | 0 B | 0.74x |
| d | 11.34 | 16.00 | 0 B | 0 B | 0.71x |
| hex | 11.65 | 0.91 | 0 B | 0 B | 12.77x |
| invalid | 11.25 | 17.94 | 0 B | 0 B | 0.63x |
| long_invalid | 2.76 | 1.47 | 0 B | 0 B | 1.88x |
| n | 16.45 | 15.39 | 0 B | 0 B | 1.07x |
| p | 11.71 | 16.08 | 0 B | 0 B | 0.73x |
| quoted | 13.46 | 1.09 | 0 B | 0 B | 12.30x |
| x | 88.33 | 88.59 | 0 B | 0 B | 1.00x |

## 二、装箱文本 → T:本库 vs `Convert.ToXXX`

| 目标类型 | 本库 ns | Convert ns | 本库分配 | Convert分配 | 对比 |
|---|---:|---:|---:|---:|---:|
| bool | 7.55 | 0.00* | 0 B | 0 B | 不可用(地板) |
| byte | 3.30 | 2.27 | 0 B | 0 B | 1.45x |
| char | 2.23 | 0.01* | 0 B | 0 B | 不可用(地板) |
| datetime | 7.66 | 69.89 | 0 B | 0 B | 0.11x |
| decimal | 13.54 | 19.46 | 0 B | 0 B | 0.70x |
| double | 11.22 | 23.62 | 0 B | 0 B | 0.48x |
| float | 12.89 | 24.48 | 0 B | 0 B | 0.53x |
| int | 5.03 | 5.08 | 0 B | 0 B | 0.99x |
| long | 7.77 | 6.12 | 0 B | 0 B | 1.27x |
| sbyte | 3.88 | 2.65 | 0 B | 0 B | 1.46x |
| short | 4.98 | 3.83 | 0 B | 0 B | 1.30x |
| uint | 6.59 | 4.06 | 0 B | 0 B | 1.62x |
| ulong | 13.16 | 9.38 | 0 B | 0 B | 1.40x |
| ushort | 4.42 | 3.04 | 0 B | 0 B | 1.46x |

> `*` 为测量地板伪值(bool/char 的 Convert 行);其余为 `Convert.ToXXX(object, InvariantCulture)` 对装箱文本。

## 三、失败路径:BCL `Parse` + try/catch

| 类型 | 用例 | 本库 ns | 本库分配 | BCL Parse+catch ns | BCL分配 |
|---|---|---:|---:|---:|---:|
| DateTimeOffset | compact | 8.83 | 0 B | 849.72 | 424 B |
| DateTimeOffset | compact_date | 8.03 | 0 B | 832.79 | 392 B |
| DateTimeOffset | date_only | 9.40 | 0 B | 43.81 | 0 B |
| DateTimeOffset | invalid | 9.19 | 0 B | 860.82 | 408 B |
| DateTimeOffset | iso | 9.56 | 0 B | 73.95 | 0 B |
| DateTimeOffset | iso_offset | 9.18 | 0 B | 72.67 | 0 B |
| DateTimeOffset | iso_t | 9.56 | 0 B | 53.20 | 0 B |
| DateTimeOffset | iso_z | 10.30 | 0 B | 52.90 | 0 B |
| DateTimeOffset | timestamp | 8.89 | 0 B | 833.29 | 408 B |
| DateOnly | compact | 5.44 | 0 B | 75.02 | 496 B |
| DateOnly | compact_time | 5.96 | 0 B | 72.42 | 528 B |
| DateOnly | invalid | 7.08 | 0 B | 114.57 | 512 B |
| DateOnly | iso | 4.34 | 0 B | 40.87 | 0 B |
| DateOnly | iso_t | 6.10 | 0 B | 50.78 | 0 B |
| DateOnly | named | 66.91 | 0 B | 65.80 | 0 B |
| DateOnly | non_padded | 41.54 | 0 B | 40.16 | 0 B |
| DateOnly | slash | 4.30 | 0 B | 41.65 | 0 B |
| DateOnly | us | 46.26 | 0 B | 44.98 | 0 B |
| TimeOnly | ampm | 75.08 | 0 B | 71.78 | 0 B |
| TimeOnly | date_t | 8.18 | 0 B | 50.25 | 0 B |
| TimeOnly | date_t_hm | 49.59 | 0 B | 48.87 | 0 B |
| TimeOnly | fraction8 | 82.56 | 0 B | 80.13 | 0 B |
| TimeOnly | hhmm | 3.57 | 0 B | 45.40 | 0 B |
| TimeOnly | hhmmss | 3.03 | 0 B | 55.29 | 0 B |
| TimeOnly | hhmmss_fraction | 5.92 | 0 B | 75.32 | 0 B |
| TimeOnly | invalid | 2.62 | 0 B | 137.85 | 496 B |
| TimeOnly | non_padded | 2.75 | 0 B | 52.77 | 0 B |
| TimeSpan | combined | 9.84 | 0 B | 513.03 | 1080 B |
| TimeSpan | fraction | 19.38 | 0 B | 479.29 | 1072 B |
| TimeSpan | invalid | 13.46 | 0 B | 83.11 | 528 B |
| TimeSpan | negative | 15.41 | 0 B | 754.56 | 1096 B |
| TimeSpan | plain_days | 24.20 | 0 B | 32.16 | 0 B |
| TimeSpan | single_ms | 5.84 | 0 B | 482.33 | 1072 B |
| TimeSpan | single_s | 5.58 | 0 B | 465.95 | 1072 B |
| TimeSpan | standard | 48.05 | 0 B | 42.43 | 0 B |
| TimeSpan | standard_short | 35.99 | 0 B | 30.81 | 0 B |
