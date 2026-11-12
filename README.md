# SafeConverter

Zero-throw, allocation-free primitive type conversion for .NET. The source generator ships inside the NuGet package.

零抛错、0 分配的基元类型安全转换库,枚举元数据源生成器随 NuGet 包自动嵌入。

```csharp
using SafeConverter;
using TypeMetadata;

SafeConvert.ToInt("abc")            // 0,不抛
SafeConvert.ToDecimalOrNull(dirty)  // null
SafeConvert.To<Guid>(boxed)         // 泛型入口
TypeMeta<MyEnum>.IsEnum             // 底座:每类型元数据
```

核心承诺:任何输入都不抛异常;解析全程 0 分配;脏数据失败路径比异常式实现快 52 倍;InvariantCulture,不受服务器文化影响。

详细背景、实测数据与迁移方案见 [document/migration-plan.md](document/migration-plan.md)。

## 性能基准

基于 BenchmarkDotNet 的基准工程见 [benchmarks/README.md](benchmarks/README.md):

```bash
dotnet run -c Release --project benchmarks/SafeConverter.Benchmarks
```

## License

MIT
