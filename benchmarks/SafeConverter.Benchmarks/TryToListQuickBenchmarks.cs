using System;
using System.Globalization;
using System.Text;
using BenchmarkDotNet.Attributes;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// TryToList 快速基准:小/中/大列表、含空白与引号、含非法段三类输入。
/// 对照 string.Split + int.TryParse 与同结构 span 循环,输入按调用轮换 16 个样本,避免常量折叠与循环外提。
/// </summary>
[MemoryDiagnoser]
[ShortRunJob]
public class TryToListQuickBenchmarks {
    private const NumberStyles IntegerStyle = NumberStyles.Integer | NumberStyles.AllowThousands;
    private const int WhitespaceElementCount = 32;
    private const int InvalidElementCount = 32;
    private static readonly CultureInfo InvariantCulture = CultureInfo.InvariantCulture;

    private readonly string[] _smallTexts;
    private readonly string[] _mediumTexts;
    private readonly string[] _largeTexts;
    private readonly string[] _whitespaceTexts;
    private readonly string[] _invalidTexts;
    private readonly int _invalidExpectedCount;

    private int _cursor;

    public TryToListQuickBenchmarks() {
        _smallTexts = CreateNumbers( 3 );
        _mediumTexts = CreateNumbers( 32 );
        _largeTexts = CreateNumbers( 256 );
        _whitespaceTexts = CreateWhitespaceTexts();
        _invalidTexts = CreateInvalidTexts();
        _invalidExpectedCount = CountValidInvalidSegments();
    }

    [GlobalSetup]
    public void Validate() {
        for ( int i = 0; i < 16; i++ ) {
            EnsureCount( _smallTexts[i], 3, "small" );
            EnsureCount( _mediumTexts[i], 32, "medium" );
            EnsureCount( _largeTexts[i], 256, "large" );
            EnsureCount( _whitespaceTexts[i], WhitespaceElementCount, "whitespace" );
            EnsureCount( _invalidTexts[i], _invalidExpectedCount, "invalid" );
        }
    }

    private string Sample( string[] values ) {
        return values[_cursor++ & 15];
    }

    private static void EnsureCount( string text, int expected, string caseName ) {
        if ( SafeConvert.TryToList<int>( text, out var values ) == false || values.Count != expected )
            throw new InvalidOperationException( $"{caseName}: 期望 {expected} 个元素,实际 {values?.Count ?? -1}" );
        int splitCount = ParseCountWithSplit( text );
        if ( caseName != "whitespace" && caseName != "invalid" && splitCount != expected )
            throw new InvalidOperationException( $"{caseName}: Split 对照 {splitCount} != {expected}" );
    }

    private static string[] CreateNumbers( int count ) {
        var values = new string[16];
        for ( int i = 0; i < values.Length; i++ ) {
            var builder = new StringBuilder( count * 4 );
            for ( int j = 0; j < count; j++ ) {
                if ( j > 0 )
                    builder.Append( ',' );
                builder.Append( j + i );
            }
            values[i] = builder.ToString();
        }
        return values;
    }

    private static string[] CreateWhitespaceTexts() {
        var values = new string[16];
        for ( int i = 0; i < values.Length; i++ ) {
            var builder = new StringBuilder( WhitespaceElementCount * 8 );
            for ( int j = 0; j < WhitespaceElementCount; j++ ) {
                if ( j > 0 )
                    builder.Append( ',' );
                builder.Append( "  " );
                if ( j % 2 == 0 )
                    builder.Append( '"' );
                builder.Append( ' ' ).Append( j + i ).Append( ' ' );
                if ( j % 2 == 0 )
                    builder.Append( '"' );
                builder.Append( "  " );
            }
            values[i] = builder.ToString();
        }
        return values;
    }

    private static string[] CreateInvalidTexts() {
        var values = new string[16];
        for ( int i = 0; i < values.Length; i++ ) {
            var builder = new StringBuilder( InvalidElementCount * 8 );
            for ( int j = 0; j < InvalidElementCount; j++ ) {
                if ( j > 0 )
                    builder.Append( ',' );
                if ( j % 11 == 0 )
                    builder.Append( "999999999999" );
                else if ( j % 7 == 0 )
                    builder.Append( "abc" );
                else if ( j % 4 == 0 )
                    builder.Append( "  " );
                else
                    builder.Append( j + i );
            }
            values[i] = builder.ToString();
        }
        return values;
    }

    private static int CountValidInvalidSegments() {
        int count = 0;
        for ( int j = 0; j < InvalidElementCount; j++ ) {
            if ( j % 11 != 0 && j % 7 != 0 && j % 4 != 0 )
                count++;
        }
        return count;
    }

    private static int ParseCountWithSplit( string text ) {
        string[] parts = text.Split( ',' );
        int count = 0;
        foreach ( string part in parts ) {
            if ( int.TryParse( part, IntegerStyle, InvariantCulture, out _ ) )
                count++;
        }
        return count;
    }

    private static int ParseCountWithSpanLoop( string text ) {
        ReadOnlySpan<char> input = text;
        int count = 0;
        int startIndex = 0;
        while ( startIndex <= input.Length ) {
            ReadOnlySpan<char> remaining = input.Slice( startIndex );
            int commaIndex = remaining.IndexOf( ',' );
            ReadOnlySpan<char> segment = commaIndex < 0 ? remaining : remaining.Slice( 0, commaIndex );
            if ( int.TryParse( segment, IntegerStyle, InvariantCulture, out _ ) )
                count++;
            if ( commaIndex < 0 )
                break;
            startIndex += commaIndex + 1;
        }
        return count;
    }

    #region 小型列表

    [Benchmark( Baseline = true )]
    public int Bcl_Split_Int_Small() {
        return ParseCountWithSplit( Sample( _smallTexts ) );
    }

    [Benchmark]
    public int TryToList_Int_Small() {
        return SafeConvert.TryToList<int>( Sample( _smallTexts ), out var values ) ? values.Count : 0;
    }

    #endregion

    #region 中型列表

    [Benchmark]
    public int Bcl_SpanLoop_Int_Medium() {
        return ParseCountWithSpanLoop( Sample( _mediumTexts ) );
    }

    [Benchmark]
    public int TryToList_Int_Medium() {
        return SafeConvert.TryToList<int>( Sample( _mediumTexts ), out var values ) ? values.Count : 0;
    }

    #endregion

    #region 大型列表

    [Benchmark]
    public int Bcl_SpanLoop_Int_Large() {
        return ParseCountWithSpanLoop( Sample( _largeTexts ) );
    }

    [Benchmark]
    public int TryToList_Int_Large() {
        return SafeConvert.TryToList<int>( Sample( _largeTexts ), out var values ) ? values.Count : 0;
    }

    #endregion

    #region 空白与非法段

    [Benchmark]
    public int TryToList_Int_Whitespace() {
        return SafeConvert.TryToList<int>( Sample( _whitespaceTexts ), out var values ) ? values.Count : 0;
    }

    [Benchmark]
    public int TryToList_Int_Invalid() {
        return SafeConvert.TryToList<int>( Sample( _invalidTexts ), out var values ) ? values.Count : 0;
    }

    #endregion
}
