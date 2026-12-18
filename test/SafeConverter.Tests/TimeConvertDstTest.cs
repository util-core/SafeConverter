namespace SafeConverter;

/// <summary>
/// 注入固定 DST 时区验证归一化使用注入时区
/// </summary>
[Collection( "TimeConvertGlobalSwitches" )]
public class TimeConvertDstTest {

    private static readonly TimeZoneInfo NyZone = CreateNyZone();

    private static TimeZoneInfo CreateNyZone() {
        TimeZoneInfo.TransitionTime dstStart = TimeZoneInfo.TransitionTime.CreateFloatingDateRule(
            new DateTime( 1, 1, 1, 2, 0, 0 ), 3, 2, DayOfWeek.Sunday );
        TimeZoneInfo.TransitionTime dstEnd = TimeZoneInfo.TransitionTime.CreateFloatingDateRule(
            new DateTime( 1, 1, 1, 2, 0, 0 ), 11, 1, DayOfWeek.Sunday );
        TimeZoneInfo.AdjustmentRule rule = TimeZoneInfo.AdjustmentRule.CreateAdjustmentRule(
            DateTime.MinValue.Date, DateTime.MaxValue.Date, TimeSpan.FromHours( 1 ), dstStart, dstEnd );
        return TimeZoneInfo.CreateCustomTimeZone(
            "Test/NY", TimeSpan.FromHours( -5 ), "Test NY", "Test STD", "Test DST", new[] { rule } );
    }

    private sealed class Scope : IDisposable {
        private readonly TimeZoneInfo savedZone;
        private readonly bool savedUseUtc;
        private readonly bool savedUnspecifiedIsUtc;

        public Scope( bool useUtc = false, bool unspecifiedIsUtc = false ) {
            savedZone = TimeConvert.LocalZone;
            savedUseUtc = TimeConvert.IsUseUtc;
            savedUnspecifiedIsUtc = TimeConvert.UnspecifiedIsUtc;
            TimeConvert.LocalZone = NyZone;
            TimeConvert.IsUseUtc = useUtc;
            TimeConvert.UnspecifiedIsUtc = unspecifiedIsUtc;
        }

        public void Dispose() {
            TimeConvert.LocalZone = savedZone;
            TimeConvert.IsUseUtc = savedUseUtc;
            TimeConvert.UnspecifiedIsUtc = savedUnspecifiedIsUtc;
        }
    }

    [Fact]
    public void TestNormalizeToUtc_LocalKind_DstBoundary_UsesInjectedZone() {
        using var scope = new Scope( useUtc: true );
        var ambiguous = new DateTime( 2024, 11, 3, 1, 30, 0, DateTimeKind.Local );
        DateTime ambiguousResult = TimeConvert.Normalize( ambiguous );
        Assert.Equal( DateTimeKind.Utc, ambiguousResult.Kind );
        Assert.Equal( new DateTime( 2024, 11, 3, 6, 30, 0, DateTimeKind.Utc ), ambiguousResult );

        var invalid = new DateTime( 2024, 3, 10, 2, 30, 0, DateTimeKind.Local );
        DateTime invalidResult = TimeConvert.Normalize( invalid );
        Assert.Equal( DateTimeKind.Utc, invalidResult.Kind );
        Assert.Equal( new DateTime( 2024, 3, 10, 7, 30, 0, DateTimeKind.Utc ), invalidResult );
    }

    [Fact]
    public void TestTryNormalizeLocal_LocalKind_DstBoundary_UsesInjectedZone() {
        using var scope = new Scope();
        var ambiguous = new DateTime( 2024, 11, 3, 1, 30, 0, DateTimeKind.Local );
        Assert.True( TimeConvert.TryNormalizeLocal( ambiguous, out DateTimeOffset ambiguousResult ) );
        var ambiguousExpected = new DateTimeOffset( 2024, 11, 3, 1, 30, 0, TimeSpan.FromHours( -5 ) );
        Assert.True( ambiguousResult.EqualsExact( ambiguousExpected ), $"歧义实际 {ambiguousResult:O}, 期望 {ambiguousExpected:O}" );

        var invalid = new DateTime( 2024, 3, 10, 2, 30, 0, DateTimeKind.Local );
        Assert.True( TimeConvert.TryNormalizeLocal( invalid, out DateTimeOffset invalidResult ) );
        var invalidExpected = new DateTimeOffset( 2024, 3, 10, 3, 30, 0, TimeSpan.FromHours( -4 ) );
        Assert.True( invalidResult.EqualsExact( invalidExpected ), $"无效实际 {invalidResult:O}, 期望 {invalidExpected:O}" );
    }

    [Fact]
    public void TestTryToDateTimeOffset_LocalKind_DstBoundary_UsesInjectedZone() {
        using var scope = new Scope();
        var ambiguous = new DateTime( 2024, 11, 3, 1, 30, 0, DateTimeKind.Local );
        var expected = new DateTimeOffset( 2024, 11, 3, 1, 30, 0, TimeSpan.FromHours( -5 ) );
        Assert.True( SafeConvert.TryToDateTimeOffset( ambiguous, out DateTimeOffset fromObject ) );
        Assert.True( fromObject.EqualsExact( expected ), $"对象实际 {fromObject:O}, 期望 {expected:O}" );
        Assert.True( SafeConvert.TryToDateTimeOffset<DateTime>( ambiguous, out DateTimeOffset fromGeneric ) );
        Assert.True( fromGeneric.EqualsExact( expected ), $"泛型实际 {fromGeneric:O}, 期望 {expected:O}" );
        Assert.True( SafeConvert.TryToDateTimeOffset<DateTime?>( (DateTime?)ambiguous, out DateTimeOffset fromNullable ) );
        Assert.True( fromNullable.EqualsExact( expected ), $"可空实际 {fromNullable:O}, 期望 {expected:O}" );
    }

    [Fact]
    public void TestNormalizeToUtc_AmbiguousWall_UsesStandardOffset() {
        using var scope = new Scope( useUtc: true );
        var input = new DateTime( 2024, 11, 3, 1, 30, 0, DateTimeKind.Unspecified );
        DateTime result = TimeConvert.Normalize( input );
        Assert.Equal( DateTimeKind.Utc, result.Kind );
        Assert.Equal( new DateTime( 2024, 11, 3, 6, 30, 0, DateTimeKind.Utc ), result );
    }

    [Fact]
    public void TestNormalizeToUtc_InvalidWall_DoesNotThrow() {
        using var scope = new Scope( useUtc: true );
        var input = new DateTime( 2024, 3, 10, 2, 30, 0, DateTimeKind.Unspecified );
        DateTime result = TimeConvert.Normalize( input );
        Assert.Equal( DateTimeKind.Utc, result.Kind );
        Assert.Equal( new DateTime( 2024, 3, 10, 7, 30, 0, DateTimeKind.Utc ), result );
    }

    [Fact]
    public void TestNormalizeOffsetToLocal_UsesInjectedZone() {
        using var scope = new Scope();
        var input = new DateTimeOffset( 2024, 7, 1, 16, 0, 0, TimeSpan.Zero );
        DateTimeOffset result = TimeConvert.Normalize( input );
        var expected = new DateTimeOffset( 2024, 7, 1, 12, 0, 0, TimeSpan.FromHours( -4 ) );
        Assert.True( result.EqualsExact( expected ), $"实际 {result:O}, 期望 {expected:O}" );
    }

    [Fact]
    public void TestGetTimeFromUnixTimeSeconds_UsesInjectedZone() {
        using var scope = new Scope();
        long seconds = new DateTimeOffset( 2024, 1, 15, 12, 0, 0, TimeSpan.Zero ).ToUnixTimeSeconds();
        DateTime result = TimeConvert.GetTimeFromUnixTimeSeconds( seconds );
        Assert.Equal( DateTimeKind.Local, result.Kind );
        Assert.Equal( new DateTime( 2024, 1, 15, 7, 0, 0, DateTimeKind.Local ), result );
    }

    [Fact]
    public void TestTryNormalizeOffset_UsesInjectedZone() {
        using var scope = new Scope();
        var wall = new DateTime( 2024, 7, 1, 12, 0, 0, DateTimeKind.Unspecified );
        Assert.True( TimeConvert.TryNormalizeOffset( wall, TimeSpan.FromHours( -4 ), out DateTimeOffset result ) );
        var expected = new DateTimeOffset( 2024, 7, 1, 12, 0, 0, TimeSpan.FromHours( -4 ) );
        Assert.True( result.EqualsExact( expected ), $"实际 {result:O}, 期望 {expected:O}" );
    }

    [Fact]
    public void TestTryNormalizeLocal_DstBoundary_UsesInjectedZone() {
        using var scope = new Scope();
        var ambiguous = new DateTime( 2024, 11, 3, 1, 30, 0, DateTimeKind.Unspecified );
        Assert.True( TimeConvert.TryNormalizeLocal( ambiguous, out DateTimeOffset ambiguousResult ) );
        var ambiguousExpected = new DateTimeOffset( 2024, 11, 3, 1, 30, 0, TimeSpan.FromHours( -5 ) );
        Assert.True( ambiguousResult.EqualsExact( ambiguousExpected ), $"歧义实际 {ambiguousResult:O}, 期望 {ambiguousExpected:O}" );

        var invalid = new DateTime( 2024, 3, 10, 2, 30, 0, DateTimeKind.Unspecified );
        Assert.True( TimeConvert.TryNormalizeLocal( invalid, out DateTimeOffset invalidResult ) );
        var invalidExpected = new DateTimeOffset( 2024, 3, 10, 3, 30, 0, TimeSpan.FromHours( -4 ) );
        Assert.True( invalidResult.EqualsExact( invalidExpected ), $"无效实际 {invalidResult:O}, 期望 {invalidExpected:O}" );
    }

    [Fact]
    public void TestParseTimestampToDateTimeOffset_DstAmbiguous_KeepsInstant() {
        using var scope = new Scope();
        var instant = new DateTime( 2024, 11, 3, 5, 30, 0, DateTimeKind.Utc );
        foreach( string text in new[] { "1730611800", "1730611800000" } ) {
            Assert.True( CharSpanParser.TryParse<DateTimeOffset>( text.AsSpan(), out DateTimeOffset charResult ) );
            Assert.Equal( instant, charResult.UtcDateTime );
            Assert.True( ByteSpanParser.TryParse<DateTimeOffset>( Encoding.UTF8.GetBytes( text ), out DateTimeOffset byteResult ) );
            Assert.Equal( instant, byteResult.UtcDateTime );
        }
    }

    [Fact]
    public void TestNormalizeUtcToLocal_DstBoundary_UsesInjectedZone() {
        using var scope = new Scope();
        var firstOccurrence = new DateTime( 2024, 11, 3, 5, 30, 0, DateTimeKind.Utc );
        DateTime firstResult = TimeConvert.Normalize( firstOccurrence );
        Assert.Equal( DateTimeKind.Local, firstResult.Kind );
        Assert.Equal( new DateTime( 2024, 11, 3, 1, 30, 0 ).Ticks, firstResult.Ticks );

        var secondOccurrence = new DateTime( 2024, 11, 3, 6, 30, 0, DateTimeKind.Utc );
        DateTime secondResult = TimeConvert.Normalize( secondOccurrence );
        Assert.Equal( DateTimeKind.Local, secondResult.Kind );
        Assert.Equal( new DateTime( 2024, 11, 3, 1, 30, 0 ).Ticks, secondResult.Ticks );

        var gapInstant = new DateTime( 2024, 3, 10, 6, 30, 0, DateTimeKind.Utc );
        DateTime gapResult = TimeConvert.Normalize( gapInstant );
        Assert.Equal( DateTimeKind.Local, gapResult.Kind );
        Assert.Equal( new DateTime( 2024, 3, 10, 1, 30, 0 ).Ticks, gapResult.Ticks );
    }
}
