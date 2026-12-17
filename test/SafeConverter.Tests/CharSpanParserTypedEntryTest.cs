using SafeConverter;

namespace SafeConverter.Tests;

/// <summary>
/// CharSpanParser 强类型公共入口测试
/// </summary>
public class CharSpanParserTypedEntryTest {
    /// <summary>
    /// 测试公开特化入口采用强类型签名
    /// </summary>
    [Fact]
    public void TestSpecializedEntry_TypedSignatures() {
        Assert.True( CharSpanParser.TryParseBool( "true", out bool boolValue ) && boolValue );
        Assert.False( CharSpanParser.TryParseBool( "maybe", out bool boolDefault ) );
        Assert.False( boolDefault );

        Assert.True( CharSpanParser.TryParseSByte( "-12", out sbyte sbyteValue ) && sbyteValue == -12 );
        Assert.True( CharSpanParser.TryParseByte( "255", out byte byteValue ) && byteValue == 255 );
        Assert.True( CharSpanParser.TryParseInt16( "-1234", out short shortValue ) && shortValue == -1234 );
        Assert.True( CharSpanParser.TryParseUInt16( "65535", out ushort ushortValue ) && ushortValue == 65535 );
        Assert.True( CharSpanParser.TryParseInt32( "1,234", out int intValue ) && intValue == 1234 );
        Assert.False( CharSpanParser.TryParseInt32( "bad", out int intDefault ) );
        Assert.Equal( default, intDefault );
        Assert.True( CharSpanParser.TryParseUInt32( "4000000000", out uint uintValue ) && uintValue == 4000000000u );
        Assert.True( CharSpanParser.TryParseInt64( "-1234567890123", out long longValue ) && longValue == -1234567890123L );
        Assert.True( CharSpanParser.TryParseUInt64( "12345678901234567890", out ulong ulongValue ) && ulongValue == 12345678901234567890UL );

        Assert.True( CharSpanParser.TryParseSingle( "1.5", out float singleValue ) && singleValue == 1.5f );
        Assert.True( CharSpanParser.TryParseDouble( "1,234.5", out double doubleValue ) && doubleValue == 1234.5d );
        Assert.True( CharSpanParser.TryParseDecimal( "1.2300", out decimal decimalValue ) && decimalValue == 1.2300m );
        Assert.True( CharSpanParser.TryParseChar( "A", out char charValue ) && charValue == 'A' );
        Assert.True( CharSpanParser.TryParseTimeSpan( "1h30m", out TimeSpan timeSpanValue ) && timeSpanValue == TimeSpan.FromMinutes( 90 ) );
        Assert.True( CharSpanParser.TryParseBytes( "abc", out byte[] bytesValue ) );
        Assert.Equal( "abc"u8.ToArray(), bytesValue );

        Assert.True( CharSpanParser.TryParseDateTime( "2023-01-15", out DateTime dateTime ) );
        Assert.Equal( new DateTime( 2023, 1, 15 ), dateTime.Date );
        Assert.False( CharSpanParser.TryParseDateTime( "bad", out DateTime dateDefault ) );
        Assert.Equal( default, dateDefault );

        Assert.True( CharSpanParser.TryParseDateTimeOffset( "2023-01-15T12:34:56+08:00", out DateTimeOffset offset ) );
        Assert.Equal( 2023, offset.Year );

        Assert.True( CharSpanParser.TryParseDateOnly( "2023-01-15", out DateOnly dateOnly ) );
        Assert.Equal( new DateOnly( 2023, 1, 15 ), dateOnly );

        Assert.True( CharSpanParser.TryParseTimeOnly( "12:34:56", out TimeOnly timeOnly ) );
        Assert.Equal( new TimeOnly( 12, 34, 56 ), timeOnly );

        Assert.True( CharSpanParser.TryParseGuid( "0f8fad5b-d9cb-469f-a165-70867728950e", out Guid guid ) );
        Assert.Equal( Guid.Parse( "0f8fad5b-d9cb-469f-a165-70867728950e" ), guid );
        Assert.False( CharSpanParser.TryParseGuid( "bad", out Guid guidDefault ) );
        Assert.Equal( default, guidDefault );

        Assert.True( CharSpanParser.TryParseString( ReadOnlySpan<char>.Empty, out string empty ) );
        Assert.Equal( string.Empty, empty );
        Assert.True( CharSpanParser.TryParseString( "abc", out string text ) );
        Assert.Equal( "abc", text );

        Assert.True( CharSpanParser.TryParseBytes( ReadOnlySpan<char>.Empty, out byte[] emptyBytes ) );
        Assert.Empty( emptyBytes );

        Assert.True( CharSpanParser.TryParseObject( "true", out object obj ) && obj is true );
    }

    /// <summary>
    /// 测试公开特化入口均为非泛型强类型方法
    /// </summary>
    [Fact]
    public void TestSpecializedEntry_NonGenericSignatures() {
        AssertNonGenericMethod( nameof( CharSpanParser.TryParseBool ), typeof( bool ) );
        AssertNonGenericMethod( nameof( CharSpanParser.TryParseSByte ), typeof( sbyte ) );
        AssertNonGenericMethod( nameof( CharSpanParser.TryParseByte ), typeof( byte ) );
        AssertNonGenericMethod( nameof( CharSpanParser.TryParseInt16 ), typeof( short ) );
        AssertNonGenericMethod( nameof( CharSpanParser.TryParseUInt16 ), typeof( ushort ) );
        AssertNonGenericMethod( nameof( CharSpanParser.TryParseInt32 ), typeof( int ) );
        AssertNonGenericMethod( nameof( CharSpanParser.TryParseUInt32 ), typeof( uint ) );
        AssertNonGenericMethod( nameof( CharSpanParser.TryParseInt64 ), typeof( long ) );
        AssertNonGenericMethod( nameof( CharSpanParser.TryParseUInt64 ), typeof( ulong ) );
        AssertNonGenericMethod( nameof( CharSpanParser.TryParseSingle ), typeof( float ) );
        AssertNonGenericMethod( nameof( CharSpanParser.TryParseDouble ), typeof( double ) );
        AssertNonGenericMethod( nameof( CharSpanParser.TryParseDecimal ), typeof( decimal ) );
        AssertNonGenericMethod( nameof( CharSpanParser.TryParseChar ), typeof( char ) );
        AssertNonGenericMethod( nameof( CharSpanParser.TryParseTimeSpan ), typeof( TimeSpan ) );
        AssertNonGenericMethod( nameof( CharSpanParser.TryParseBytes ), typeof( byte[] ) );
        AssertNonGenericMethod( nameof( CharSpanParser.TryParseDateTime ), typeof( DateTime ) );
        AssertNonGenericMethod( nameof( CharSpanParser.TryParseDateTimeOffset ), typeof( DateTimeOffset ) );
        AssertNonGenericMethod( nameof( CharSpanParser.TryParseDateOnly ), typeof( DateOnly ) );
        AssertNonGenericMethod( nameof( CharSpanParser.TryParseTimeOnly ), typeof( TimeOnly ) );
        AssertNonGenericMethod( nameof( CharSpanParser.TryParseGuid ), typeof( Guid ) );
        AssertNonGenericMethod( nameof( CharSpanParser.TryParseString ), typeof( string ) );
        AssertNonGenericMethod( nameof( CharSpanParser.TryParseObject ), typeof( object ) );
    }

    private static void AssertNonGenericMethod( string name, Type resultType ) {
        var method = typeof( CharSpanParser ).GetMethod(
            name,
            System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static,
            null,
            [ typeof( ReadOnlySpan<char> ), resultType.MakeByRefType() ],
            null );
        Assert.NotNull( method );
        Assert.False( method.IsGenericMethod );
    }

    /// <summary>
    /// 测试可空目标经泛型 TryParse 分派仍可用
    /// </summary>
    [Fact]
    public void TestSpecializedEntry_NullableViaGenericDispatch() {
        Assert.True( CharSpanParser.TryParse<bool?>( "true", out bool? boolValue ) && boolValue == true );
        Assert.True( CharSpanParser.TryParse<DateTime?>( "2023-01-15", out DateTime? dateTime ) && dateTime.HasValue );
        Assert.True( CharSpanParser.TryParse<Guid?>( "0f8fad5b-d9cb-469f-a165-70867728950e", out Guid? guid ) && guid.HasValue );
        Assert.True( CharSpanParser.TryParse<TimeSpan?>( "1h30m", out TimeSpan? timeSpan ) && timeSpan.HasValue );
    }

    /// <summary>
    /// 测试具体入口不清洗,清洗由泛型入口完成
    /// </summary>
    [Fact]
    public void TestSpecializedEntry_NoCleanAndGenericClean() {
        Assert.False( CharSpanParser.TryParseInt32( "\"42\"", out int uncleanInt ) );
        Assert.Equal( default, uncleanInt );
        Assert.True( CharSpanParser.TryParse<int>( "\"42\"", out int cleanedInt ) && cleanedInt == 42 );

        Assert.False( CharSpanParser.TryParseBool( " true ", out bool uncleanBool ) );
        Assert.True( CharSpanParser.TryParse<bool>( " true ", out bool cleanedBool ) && cleanedBool );

        Assert.False( CharSpanParser.TryParseDecimal( " 123.45 ", out decimal uncleanDecimal ) );
        Assert.True( CharSpanParser.TryParse<decimal>( " 123.45 ", out decimal cleanedDecimal ) && cleanedDecimal == 123.45m );

        Assert.False( CharSpanParser.TryParseGuid( "\"0f8fad5b-d9cb-469f-a165-70867728950e\"", out Guid uncleanGuid ) );
        Assert.True( CharSpanParser.TryParse<Guid>( "\"0f8fad5b-d9cb-469f-a165-70867728950e\"", out Guid cleanedGuid ) && cleanedGuid != Guid.Empty );
    }
}
