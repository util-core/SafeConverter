using System;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Environments;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Running;
using Perfolizer.Horology;

namespace SafeConverterBenchmarks;

/// <summary>
/// NativeAOT 性能基准入口。基准类与输入设施经 csproj 的 Compile 链接复用主基准工程,
/// 本工程只提供带 NativeAOT job 的运行配置。
/// JIT 的内联结论不能外推到 AOT:NativeAOT 的内联决策发生在发布期 ILCompiler,
/// 默认启发式比 RyuJIT 保守,转发链在两套管线下的表现差异显著,需要独立测量。
/// </summary>
internal static class Program {
    private static void Main( string[] args ) {
        var assembly = typeof( Program ).Assembly;
        var config = ManualConfig.Create( DefaultConfig.Instance );
        // --long:拉满测量时长(预热 6 次、每迭代 1s、15 次迭代),与主基准工程的长跑设置对齐
        bool isLongRun = ContainsOption( args, "--long" );
        args = RemoveOption( args, "--long" );
        // JIT net8.0 作为基线(报告 Ratio = AOT 相对 JIT);--no-jit 时仅跑 AOT
        if ( !ContainsOption( args, "--no-jit" ) ) {
            config.AddJob( CreateJob( CoreRuntime.Core80, "jit-net8.0", isLongRun ) );
        }
        // NativeAOT:BDN 生成子工程后执行 dotnet publish -p:PublishAot=true,原生 exe 运行全部 job 内基准
        config.AddJob( CreateJob( NativeAotRuntime.Net80, "nativeaot-net8.0", isLongRun ) );
        args = RemoveOption( args, "--no-jit" );

        if ( args.Length == 0 ) {
            // 无参数时跑全量,避免进入交互式选择。
            // 全量需要 AOT 发布且耗时很长,日常建议加 --filter 选择基准类别
            BenchmarkRunner.Run( assembly, config );
            return;
        }
        // 带参数但未指定过滤条件时同样跑全量,避免 BDN 进入交互式选择
        if ( !ContainsOption( args, "--filter" ) && !ContainsOption( args, "--list" ) ) {
            var extended = new string[args.Length + 2];
            extended[0] = "--filter";
            extended[1] = "*";
            Array.Copy( args, 0, extended, 2, args.Length );
            args = extended;
        }
        BenchmarkSwitcher.FromAssembly( assembly ).Run( args, config );
    }

    private static bool ContainsOption( string[] args, string option ) {
        foreach ( var arg in args ) {
            if ( arg.Equals( option, StringComparison.OrdinalIgnoreCase ) )
                return true;
        }
        return false;
    }

    /// <summary>
    /// 构建 job:--long 时预热 6 次、每迭代 1s、15 次迭代,否则保持原有快速设置
    /// </summary>
    private static Job CreateJob( Runtime runtime, string id, bool isLongRun ) {
        var job = Job.Default.WithRuntime( runtime ).WithId( id );
        return isLongRun
            ? job.WithWarmupCount( 6 ).WithIterationTime( TimeInterval.Millisecond * 1000 ).WithIterationCount( 15 )
            : job.WithWarmupCount( 3 ).WithIterationCount( 12 );
    }

    private static string[] RemoveOption( string[] args, string option ) {
        int count = 0;
        foreach ( var arg in args ) {
            if ( arg.Equals( option, StringComparison.OrdinalIgnoreCase ) )
                count++;
        }
        if ( count == 0 )
            return args;
        var remaining = new string[args.Length - count];
        int index = 0;
        foreach ( var arg in args ) {
            if ( arg.Equals( option, StringComparison.OrdinalIgnoreCase ) == false )
                remaining[index++] = arg;
        }
        return remaining;
    }
}
