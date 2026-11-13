# 更新日志

## 0.2.0-beta.1（未发布）

### 新增

- `net8.0` 与 `net10.0` 双目标框架资产
- `TryTo<T>` / `ToOrNull<T>` 可判失败的通用转换入口
- `TimeConvertOptions` 局部时间选项，替代进程级全局开关
- `BufferConvert.ToBytesFromHex` / `TryToBytesFromHex` / `ToBytesAuto` 显式十六进制入口
- `IEnumMeta.DefinedMask`，生成器输出编译期常量
- `EnumMetaCatalog.TryAdd` 与注册时的底层类型校验
- `EnumHelper.GetDescription`
- CI 覆盖率门槛、AOT 冒烟与 C# 12 编译冒烟
- NuGet 符号包（`.snupkg`）

### 修复

- `EnumMeta<T>` 按目录版本刷新，消除重复注册后的缓存陈旧
- Flags 合法数值组合在所有入口一致，不再被静默置零
- `EnumHelper.GetValue` 拒绝未定义值与跨枚举类型
- `BufferConvert.ToBytes(string)` 默认按文本编码，显式编码不再被十六进制嗅探覆盖
- `SafeConvert.To<byte[]>(string)` 与 `To<object>(string)` 落到 string 重载
- UTF-8 枚举输入 64 KB 上限，避免内存放大
- `DateTime.MinValue` 经 `Normalize` 后保留原始 `Kind`
- `SafeConvert.To<string>(byte[])` 按 UTF-8 解码，与 span 入口一致
- `BufferConvert.ReadString` 在解码回退异常时返回空字符串，不向外抛错
- 手动 `IEnumMeta` 使用 `Dictionary` 时 `DefinedMask` 计算零分配

### 变更

- 版本由 `0.1.0-alpha.1` 升为 `0.2.0-beta.1`
- `EnumMetaCatalog.Add` 对非法注册抛 `ArgumentException`，零抛错场景请使用 `TryAdd`
- `To<string>(byte[])` 由返回类型名改为 UTF-8 解码；依赖旧行为请改用 `To<string>((object)bytes)` 的显式路径
