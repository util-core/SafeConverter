using System;
using BenchmarkDotNet.Running;

namespace SafeConverterBenchmarks;

internal static class Program {
    private static void Main( string[] args ) {
        var assembly = typeof( Program ).Assembly;
        if ( args.Length == 0 ) {
            // 无参数时跑全量,避免进入交互式选择
            BenchmarkRunner.Run( assembly );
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
        BenchmarkSwitcher.FromAssembly( assembly ).Run( args );
    }

    private static bool ContainsOption( string[] args, string option ) {
        foreach ( var arg in args ) {
            if ( arg.Equals( option, StringComparison.OrdinalIgnoreCase ) )
                return true;
        }
        return false;
    }
}
