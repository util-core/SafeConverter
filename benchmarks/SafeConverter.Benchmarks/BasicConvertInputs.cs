using System;
using System.Collections.Generic;
using System.Globalization;

namespace SafeConverterBenchmarks;

/// <summary>
/// 基础类型转换性能表统一输入。所有方法小节使用同一组用例与 16 路轮换,
/// 避免常量折叠并保证 Convert.ToXXX 与 SafeConvert 在相同输入上对比。
/// </summary>
internal static class BasicConvertInputs {
    public const int SampleCount = 16;

    public static readonly string[] Strings = CreateStrings();
    public static readonly string[] InvalidStrings = CreateInvalidStrings();
    public static readonly object[] BoxedInts = CreateBoxed<int>( 123456789 );
    public static readonly object[] BoxedLongs = CreateBoxed<long>( 123456789L );
    public static readonly object[] BoxedStrings = CreateBoxed<string>( "123456789" );
    public static readonly object[] BoxedDecimals = CreateBoxed<decimal>( 123456789.9m );
    public static readonly object[] BoxedEnums = CreateBoxed<ProbeColor>( ProbeColor.Green );
    public static readonly object[] BoxedByteArrays = CreateBoxed<byte[]>( new byte[] { 0x15, 0xCD, 0x5B, 0x07 } );
    public static readonly object[] BoxedNulls = new object[SampleCount];
    public static readonly object[] Unsupported = CreateUnsupported();

    public static readonly DateTime[] DateTimes = CreateDateTimes();
    public static readonly Guid[] Guids = CreateGuids();
    public static readonly TimeSpan[] TimeSpans = CreateTimeSpans();
    public static readonly DateOnly[] DateOnlies = CreateDateOnlies();
    public static readonly TimeOnly[] TimeOnlies = CreateTimeOnlies();

    private static string[] CreateStrings() {
        var values = new string[SampleCount];
        for ( int i = 0; i < SampleCount; i++ )
            values[i] = i == 0 ? "123456789" : ( 123456789 + i ).ToString( CultureInfo.InvariantCulture );
        return values;
    }

    private static string[] CreateInvalidStrings() {
        var values = new string[SampleCount];
        for ( int i = 0; i < SampleCount; i++ )
            values[i] = i == 0 ? "abc" : "abc" + (char)( 'a' + i );
        return values;
    }

    private static object[] CreateBoxed<T>( T seed ) {
        var values = new object[SampleCount];
        for ( int i = 0; i < SampleCount; i++ )
            values[i] = seed;
        return values;
    }

    private static object[] CreateUnsupported() {
        var values = new object[SampleCount];
        for ( int i = 0; i < SampleCount; i++ )
            values[i] = new object();
        return values;
    }

    private static DateTime[] CreateDateTimes() {
        var values = new DateTime[SampleCount];
        for ( int i = 0; i < SampleCount; i++ )
            values[i] = new DateTime( 2020, 1, 1 ).AddDays( i );
        return values;
    }

    private static Guid[] CreateGuids() {
        var values = new Guid[SampleCount];
        for ( int i = 0; i < SampleCount; i++ )
            values[i] = new Guid( "3F2504E0-4F89-11D3-9A0C-0305E82C330" + ( i % 10 ) );
        return values;
    }

    private static TimeSpan[] CreateTimeSpans() {
        var values = new TimeSpan[SampleCount];
        for ( int i = 0; i < SampleCount; i++ )
            values[i] = TimeSpan.FromSeconds( i + 1 );
        return values;
    }

    private static DateOnly[] CreateDateOnlies() {
        var values = new DateOnly[SampleCount];
        for ( int i = 0; i < SampleCount; i++ )
            values[i] = new DateOnly( 2020, 1, 1 ).AddDays( i );
        return values;
    }

    private static TimeOnly[] CreateTimeOnlies() {
        var values = new TimeOnly[SampleCount];
        for ( int i = 0; i < SampleCount; i++ )
            values[i] = new TimeOnly( 0, 0, i );
        return values;
    }
}
