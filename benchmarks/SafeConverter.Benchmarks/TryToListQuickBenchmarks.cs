using System;
using System.Text;
using BenchmarkDotNet.Attributes;
using SafeConverter;

namespace SafeConverterBenchmarks;

/// <summary>
/// TryToList 快速基准:小/中/大列表、含空白与引号、含非法段三类输入。
/// 输入按调用轮换 16 个样本,避免常量折叠与循环外提。
/// </summary>
[MemoryDiagnoser]
[ShortRunJob]
public class TryToListQuickBenchmarks {
    private const int WhitespaceElementCount = 32;
    private const int InvalidElementCount = 32;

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

    #region 小型列表

    [Benchmark]
    public int TryToList_Int_Small() {
        return SafeConvert.TryToList<int>( Sample( _smallTexts ), out var values ) ? values.Count : 0;
    }

    #endregion

    #region 中型列表

    [Benchmark]
    public int TryToList_Int_Medium() {
        return SafeConvert.TryToList<int>( Sample( _mediumTexts ), out var values ) ? values.Count : 0;
    }

    #endregion

    #region 大型列表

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
