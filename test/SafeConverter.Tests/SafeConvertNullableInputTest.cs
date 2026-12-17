namespace SafeConverter.Tests;

/// <summary>
/// 泛型转换入口可空值类型输入测试
/// </summary>
[Collection( "TimeConvertGlobalSwitches" )]
public class SafeConvertNullableInputTest {

    #region 可空字符输入

    /// <summary>
    /// 测试可空字符输入 - 数值与布尔目标与字符输入行为一致,空值失败并置默认
    /// </summary>
    [Fact]
    public void TestNullableChar_NumericAndBoolTargets() {
        char? value = 'A';
        char? zero = '\0';

        Assert.True( SafeConvert.TryToBool<char?>( value, out bool boolValue ) );
        Assert.True( boolValue );
        Assert.True( SafeConvert.TryToBool<char?>( zero, out bool boolZero ) );
        Assert.False( boolZero );
        Assert.False( SafeConvert.TryToBool<char?>( (char?)null, out bool boolNull ) );
        Assert.False( boolNull );

        Assert.True( SafeConvert.TryToByte<char?>( value, out byte byteValue ) );
        Assert.Equal( (byte)65, byteValue );
        Assert.False( SafeConvert.TryToByte<char?>( (char?)null, out byte byteNull ) );
        Assert.Equal( default( byte ), byteNull );

        Assert.True( SafeConvert.TryToSByte<char?>( value, out sbyte sbyteValue ) );
        Assert.Equal( (sbyte)65, sbyteValue );
        Assert.True( SafeConvert.TryToInt16<char?>( value, out short int16Value ) );
        Assert.Equal( (short)65, int16Value );
        Assert.True( SafeConvert.TryToUInt16<char?>( value, out ushort uint16Value ) );
        Assert.Equal( (ushort)65, uint16Value );
        Assert.True( SafeConvert.TryToUInt32<char?>( value, out uint uint32Value ) );
        Assert.Equal( 65u, uint32Value );
        Assert.True( SafeConvert.TryToInt64<char?>( value, out long int64Value ) );
        Assert.Equal( 65L, int64Value );
        Assert.True( SafeConvert.TryToUInt64<char?>( value, out ulong uint64Value ) );
        Assert.Equal( 65UL, uint64Value );
        Assert.True( SafeConvert.TryToSingle<char?>( value, out float singleValue ) );
        Assert.Equal( 65f, singleValue );
        Assert.True( SafeConvert.TryToDouble<char?>( value, out double doubleValue ) );
        Assert.Equal( 65d, doubleValue );
        Assert.True( SafeConvert.TryToDecimal<char?>( value, out decimal decimalValue ) );
        Assert.Equal( 65m, decimalValue );
    }

    /// <summary>
    /// 测试可空字符输入 - 日期、Guid 与字符目标与字符输入行为一致
    /// </summary>
    [Fact]
    public void TestNullableChar_TemporalGuidAndCharTargets() {
        char? value = 'A';
        DateTime expectedDate = new DateTime( 65 );
        Guid expectedGuid = new Guid( 'A', 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 );

        Assert.True( SafeConvert.TryToDateTime<char?>( value, out DateTime dateValue ) );
        Assert.Equal( expectedDate, dateValue );
        Assert.False( SafeConvert.TryToDateTime<char?>( (char?)null, out DateTime dateNull ) );
        Assert.Equal( default( DateTime ), dateNull );

        Assert.True( SafeConvert.TryToGuid<char?>( value, out Guid guidValue ) );
        Assert.Equal( expectedGuid, guidValue );
        Assert.False( SafeConvert.TryToGuid<char?>( (char?)null, out Guid guidNull ) );
        Assert.Equal( default( Guid ), guidNull );

        Assert.True( SafeConvert.TryToChar<char?>( value, out char charValue ) );
        Assert.Equal( 'A', charValue );
        Assert.False( SafeConvert.TryToChar<char?>( (char?)null, out char charNull ) );
        Assert.Equal( default( char ), charNull );
    }

    #endregion

    #region 可空时间输入

    /// <summary>
    /// 测试可空时间跨度输入 - TimeSpan?、int? 与 long? 按刻度转换,空值失败并置默认
    /// </summary>
    [Fact]
    public void TestNullableTimeSpanInput() {
        TimeSpan? timeSpan = TimeSpan.FromSeconds( 5 );
        Assert.True( SafeConvert.TryToTimeSpan<TimeSpan?>( timeSpan, out TimeSpan fromTimeSpan ) );
        Assert.Equal( TimeSpan.FromSeconds( 5 ), fromTimeSpan );
        Assert.True( SafeConvert.TryToTimeSpan<int?>( (int?)42, out TimeSpan fromInt ) );
        Assert.Equal( TimeSpan.FromTicks( 42 ), fromInt );
        Assert.True( SafeConvert.TryToTimeSpan<long?>( (long?)123, out TimeSpan fromLong ) );
        Assert.Equal( TimeSpan.FromTicks( 123 ), fromLong );

        Assert.False( SafeConvert.TryToTimeSpan<TimeSpan?>( (TimeSpan?)null, out TimeSpan nullTimeSpan ) );
        Assert.Equal( default( TimeSpan ), nullTimeSpan );
        Assert.False( SafeConvert.TryToTimeSpan<int?>( (int?)null, out TimeSpan nullInt ) );
        Assert.Equal( default( TimeSpan ), nullInt );
        Assert.False( SafeConvert.TryToTimeSpan<long?>( (long?)null, out TimeSpan nullLong ) );
        Assert.Equal( default( TimeSpan ), nullLong );
    }

    /// <summary>
    /// 测试可空日期时间偏移输入 - DateTime?、DateTimeOffset? 与 DateOnly? 正常转换,空值失败并置默认
    /// </summary>
    [Fact]
    public void TestNullableDateTimeOffsetInput() {
        DateTime dateTime = new DateTime( 2024, 1, 2, 3, 4, 5 );
        DateTimeOffset offset = new DateTimeOffset( 2024, 1, 2, 3, 4, 5, TimeSpan.Zero );
        DateOnly dateOnly = new DateOnly( 2024, 1, 2 );

        Assert.True( SafeConvert.TryToDateTimeOffset<DateTime?>( (DateTime?)dateTime, out DateTimeOffset fromDateTime ) );
        Assert.Equal( new DateTimeOffset( dateTime ), fromDateTime );
        Assert.True( SafeConvert.TryToDateTimeOffset<DateTimeOffset?>( (DateTimeOffset?)offset, out DateTimeOffset fromOffset ) );
        Assert.Equal( offset, fromOffset );
        Assert.True( SafeConvert.TryToDateTimeOffset<DateOnly?>( (DateOnly?)dateOnly, out DateTimeOffset fromDateOnly ) );
        Assert.Equal( new DateTimeOffset( dateOnly.ToDateTime( TimeOnly.MinValue ) ), fromDateOnly );

        Assert.False( SafeConvert.TryToDateTimeOffset<DateTime?>( (DateTime?)null, out DateTimeOffset nullDateTime ) );
        Assert.Equal( default( DateTimeOffset ), nullDateTime );
        Assert.False( SafeConvert.TryToDateTimeOffset<DateTimeOffset?>( (DateTimeOffset?)null, out DateTimeOffset nullOffset ) );
        Assert.Equal( default( DateTimeOffset ), nullOffset );
        Assert.False( SafeConvert.TryToDateTimeOffset<DateOnly?>( (DateOnly?)null, out DateTimeOffset nullDateOnly ) );
        Assert.Equal( default( DateTimeOffset ), nullDateOnly );
    }

    /// <summary>
    /// 测试可空日期输入 - DateTime?、DateTimeOffset? 与 DateOnly? 正常转换,空值失败并置默认
    /// </summary>
    [Fact]
    public void TestNullableDateOnlyInput() {
        DateTime dateTime = new DateTime( 2024, 1, 2, 3, 4, 5 );
        DateTimeOffset offset = new DateTimeOffset( 2024, 1, 2, 3, 4, 5, TimeSpan.Zero );
        DateOnly dateOnly = new DateOnly( 2024, 1, 2 );

        Assert.True( SafeConvert.TryToDateOnly<DateTime?>( (DateTime?)dateTime, out DateOnly fromDateTime ) );
        Assert.Equal( dateOnly, fromDateTime );
        Assert.True( SafeConvert.TryToDateOnly<DateTimeOffset?>( (DateTimeOffset?)offset, out DateOnly fromOffset ) );
        Assert.Equal( DateOnly.FromDateTime( offset.ToLocalTime().DateTime ), fromOffset );
        Assert.True( SafeConvert.TryToDateOnly<DateOnly?>( (DateOnly?)dateOnly, out DateOnly fromDateOnly ) );
        Assert.Equal( dateOnly, fromDateOnly );

        Assert.False( SafeConvert.TryToDateOnly<DateTime?>( (DateTime?)null, out DateOnly nullDateTime ) );
        Assert.Equal( default( DateOnly ), nullDateTime );
        Assert.False( SafeConvert.TryToDateOnly<DateTimeOffset?>( (DateTimeOffset?)null, out DateOnly nullOffset ) );
        Assert.Equal( default( DateOnly ), nullOffset );
        Assert.False( SafeConvert.TryToDateOnly<DateOnly?>( (DateOnly?)null, out DateOnly nullDateOnly ) );
        Assert.Equal( default( DateOnly ), nullDateOnly );
    }

    /// <summary>
    /// 测试可空时间输入 - DateTime?、DateTimeOffset?、TimeOnly? 与 TimeSpan? 正常转换,空值与越界失败
    /// </summary>
    [Fact]
    public void TestNullableTimeOnlyInput() {
        DateTime dateTime = new DateTime( 2024, 1, 2, 3, 4, 5 );
        DateTimeOffset offset = new DateTimeOffset( 2024, 1, 2, 3, 4, 5, TimeSpan.Zero );
        TimeOnly timeOnly = new TimeOnly( 3, 4, 5 );
        TimeSpan timeSpan = TimeSpan.FromHours( 3 );

        Assert.True( SafeConvert.TryToTimeOnly<DateTime?>( (DateTime?)dateTime, out TimeOnly fromDateTime ) );
        Assert.Equal( timeOnly, fromDateTime );
        Assert.True( SafeConvert.TryToTimeOnly<DateTimeOffset?>( (DateTimeOffset?)offset, out TimeOnly fromOffset ) );
        Assert.Equal( TimeOnly.FromDateTime( offset.ToLocalTime().DateTime ), fromOffset );
        Assert.True( SafeConvert.TryToTimeOnly<TimeOnly?>( (TimeOnly?)timeOnly, out TimeOnly fromTimeOnly ) );
        Assert.Equal( timeOnly, fromTimeOnly );
        Assert.True( SafeConvert.TryToTimeOnly<TimeSpan?>( (TimeSpan?)timeSpan, out TimeOnly fromTimeSpan ) );
        Assert.Equal( new TimeOnly( 3, 0 ), fromTimeSpan );

        Assert.False( SafeConvert.TryToTimeOnly<TimeSpan?>( (TimeSpan?)TimeSpan.FromDays( 1 ), out TimeOnly outOfRange ) );
        Assert.Equal( default( TimeOnly ), outOfRange );
        Assert.False( SafeConvert.TryToTimeOnly<DateTime?>( (DateTime?)null, out TimeOnly nullDateTime ) );
        Assert.Equal( default( TimeOnly ), nullDateTime );
        Assert.False( SafeConvert.TryToTimeOnly<DateTimeOffset?>( (DateTimeOffset?)null, out TimeOnly nullOffset ) );
        Assert.Equal( default( TimeOnly ), nullOffset );
        Assert.False( SafeConvert.TryToTimeOnly<TimeOnly?>( (TimeOnly?)null, out TimeOnly nullTimeOnly ) );
        Assert.Equal( default( TimeOnly ), nullTimeOnly );
        Assert.False( SafeConvert.TryToTimeOnly<TimeSpan?>( (TimeSpan?)null, out TimeOnly nullTimeSpan ) );
        Assert.Equal( default( TimeOnly ), nullTimeSpan );
    }

    /// <summary>
    /// 测试可空日期偏移输入 - DateTime? 目标支持 DateTimeOffset? 与 DateOnly? 输入
    /// </summary>
    [Fact]
    public void TestNullableDateTimeInput() {
        DateTimeOffset offset = new DateTimeOffset( 2024, 1, 2, 3, 4, 5, TimeSpan.Zero );
        DateOnly dateOnly = new DateOnly( 2024, 1, 2 );

        Assert.True( SafeConvert.TryToDateTime<DateTimeOffset?>( (DateTimeOffset?)offset, out DateTime fromOffset ) );
        Assert.Equal( DateTimeKind.Local, fromOffset.Kind );
        Assert.Equal( offset.LocalDateTime, fromOffset );
        Assert.True( SafeConvert.TryToDateTime<DateOnly?>( (DateOnly?)dateOnly, out DateTime fromDateOnly ) );
        Assert.Equal( dateOnly.ToDateTime( TimeOnly.MinValue ), fromDateOnly );

        Assert.False( SafeConvert.TryToDateTime<DateTimeOffset?>( (DateTimeOffset?)null, out DateTime nullOffset ) );
        Assert.Equal( default( DateTime ), nullOffset );
        Assert.False( SafeConvert.TryToDateTime<DateOnly?>( (DateOnly?)null, out DateTime nullDateOnly ) );
        Assert.Equal( default( DateTime ), nullDateOnly );
    }

    /// <summary>
    /// 测试两泛型入口 - 可空输入经泛型目标路径保持一致
    /// </summary>
    [Fact]
    public void TestNullableInput_TwoGenericEntry() {
        DateTime dateTime = new DateTime( 2024, 1, 2, 3, 4, 5 );
        TimeSpan timeSpan = TimeSpan.FromSeconds( 5 );
        DateOnly dateOnly = new DateOnly( 2024, 1, 2 );

        Assert.True( SafeConvert.TryTo<DateTime?, DateTimeOffset>( (DateTime?)dateTime, out DateTimeOffset resultOffset ) );
        Assert.Equal( new DateTimeOffset( dateTime ), resultOffset );
        Assert.True( SafeConvert.TryTo<TimeSpan?, TimeSpan>( (TimeSpan?)timeSpan, out TimeSpan resultTimeSpan ) );
        Assert.Equal( timeSpan, resultTimeSpan );
        Assert.True( SafeConvert.TryTo<DateOnly?, DateTime>( (DateOnly?)dateOnly, out DateTime resultDateTime ) );
        Assert.Equal( dateOnly.ToDateTime( TimeOnly.MinValue ), resultDateTime );
    }

    #endregion
}
