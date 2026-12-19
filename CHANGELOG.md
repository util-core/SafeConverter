# 更新日志

## 1.0.2

### 修复

- 修复 README 捐赠图片在 GitHub 与 NuGet 无法显示的问题,改用绝对地址的 Markdown 图片

## 1.0.1

### 文档

- 新增英文 README 与中英文切换链接
- 修复 README 在 NuGet 下原始 HTML 被转义导致目录与回到顶部锚点失效
- 标题支持点击回到顶部，并兼容 VS、GitHub 与 NuGet 的锚点规则

## 1.0.0

### 新增

- `SafeConvert` 通用与逐类型 `TryTo*` 转换入口，覆盖文本、数值、可空、枚举、集合与 `byte[]`
- `EnumParser` 枚举解析器由源生成器编译期生成，支持名称、数值、UTF-8、`Flags` 组合与描述查询
- `EnumParser.GetItems<TEnum>` 返回共享只读枚举项列表（名称、数值、描述）
- `CharSpanParser` / `ByteSpanParser` 强类型文本解析入口与统一清洗规则
- `TimeConvert` 时间归一化，支持 `IsUseUtc`、`UnspecifiedIsUtc` 与 `TimeConvertOptions`
- `BufferConvert` 二进制缓冲读写与十六进制转换
- `SafeConverter.Generators` 源生成器随主包内嵌分发
- `net8.0` / `net10.0` 双目标框架与 NativeAOT 冒烟

### 修复

- 统一时间转换全链路 UTC 归一化语义，保留绝对时刻并正确标记 `Kind`
- 修复 DST 墙上时间二次解释问题
- 修复 `TryToDateTimeOffset` 极值日期本地换算越界
- 修复 Flags 组合掩码、枚举定义校验与 `TryToList` 全失败返回
- 修复泛型枚举解析入口装箱分配与多线程缓存可见性

### 性能

- 数字、布尔、日期时间、TimeSpan 与枚举文本解析热路径优化
- 枚举解析下沉生成解析器与首字符分派
- `TryTo` 分派、`TryToList`、`TryToBytes` 分配与路径优化
