namespace SafeConverter.Sample.Verifiers;

/// <summary>
/// SafeConvert 全重载调用验证
/// </summary>
public static class SafeConvertVerifier {

    #region 字段

    /// <summary>
    /// 二进制缓冲区
    /// </summary>
    private static readonly byte[] _bytes = new byte[64];

    #endregion

    #region Verify

    /// <summary>
    /// 调用 SafeConvert 的全部公开重载
    /// </summary>
    public static void Verify() {
        Span<byte> writable = stackalloc byte[64];
        SafeConvert.TryTo<int>( (object)42, out _ );
        SafeConvert.TryTo<int>( "42".AsSpan(), out _ );
        SafeConvert.TryTo<int, int>( 42, out _ );
        SafeConvert.TryToInt32<int>( 42, out _ );
        SafeConvert.TryToInt32( (object)42, out _ );
        SafeConvert.TryToInt32( "42", out _ );
        SafeConvert.TryToInt32( "42".AsSpan(), out _ );
        SafeConvert.TryToInt32( _bytes, true, out _ );
        SafeConvert.TryToInt32FromUtf8( _bytes, out _ );
        SafeConvert.TryToInt32<int>( 42, out _ );
        SafeConvert.TryToInt32( (object)42, out _ );
        SafeConvert.TryToInt32( "42", out _ );
        SafeConvert.TryToInt32( "42".AsSpan(), out _ );
        SafeConvert.TryToInt32( _bytes, true, out _ );
        SafeConvert.TryToInt32FromUtf8( _bytes, out _ );
        SafeConvert.TryToBool<int>( 42, out _ );
        SafeConvert.TryToBool( (object)42, out _ );
        SafeConvert.TryToBool( "42", out _ );
        SafeConvert.TryToBool( "42".AsSpan(), out _ );
        SafeConvert.TryToBool( _bytes, out _ );
        SafeConvert.TryToBoolFromUtf8( _bytes, out _ );
        SafeConvert.TryToByte<int>( 42, out _ );
        SafeConvert.TryToByte( (object)42, out _ );
        SafeConvert.TryToByte( "42", out _ );
        SafeConvert.TryToByte( "42".AsSpan(), out _ );
        SafeConvert.TryToByte( _bytes, out _ );
        SafeConvert.TryToByteFromUtf8( _bytes, out _ );
        SafeConvert.TryToSByte<int>( 42, out _ );
        SafeConvert.TryToSByte( (object)42, out _ );
        SafeConvert.TryToSByte( "42", out _ );
        SafeConvert.TryToSByte( "42".AsSpan(), out _ );
        SafeConvert.TryToSByte( _bytes, out _ );
        SafeConvert.TryToSByteFromUtf8( _bytes, out _ );
        SafeConvert.TryToInt16<int>( 42, out _ );
        SafeConvert.TryToInt16( (object)42, out _ );
        SafeConvert.TryToInt16( "42", out _ );
        SafeConvert.TryToInt16( "42".AsSpan(), out _ );
        SafeConvert.TryToInt16( _bytes, true, out _ );
        SafeConvert.TryToInt16FromUtf8( _bytes, out _ );
        SafeConvert.TryToInt16<int>( 42, out _ );
        SafeConvert.TryToInt16( (object)42, out _ );
        SafeConvert.TryToInt16( "42", out _ );
        SafeConvert.TryToInt16( "42".AsSpan(), out _ );
        SafeConvert.TryToInt16( _bytes, true, out _ );
        SafeConvert.TryToInt16FromUtf8( _bytes, out _ );
        SafeConvert.TryToUInt16<int>( 42, out _ );
        SafeConvert.TryToUInt16( (object)42, out _ );
        SafeConvert.TryToUInt16( "42", out _ );
        SafeConvert.TryToUInt16( "42".AsSpan(), out _ );
        SafeConvert.TryToUInt16( _bytes, true, out _ );
        SafeConvert.TryToUInt16FromUtf8( _bytes, out _ );
        SafeConvert.TryToUInt16<int>( 42, out _ );
        SafeConvert.TryToUInt16( (object)42, out _ );
        SafeConvert.TryToUInt16( "42", out _ );
        SafeConvert.TryToUInt16( "42".AsSpan(), out _ );
        SafeConvert.TryToUInt16( _bytes, true, out _ );
        SafeConvert.TryToUInt16FromUtf8( _bytes, out _ );
        SafeConvert.TryToUInt32<int>( 42, out _ );
        SafeConvert.TryToUInt32( (object)42, out _ );
        SafeConvert.TryToUInt32( "42", out _ );
        SafeConvert.TryToUInt32( "42".AsSpan(), out _ );
        SafeConvert.TryToUInt32( _bytes, true, out _ );
        SafeConvert.TryToUInt32FromUtf8( _bytes, out _ );
        SafeConvert.TryToUInt32<int>( 42, out _ );
        SafeConvert.TryToUInt32( (object)42, out _ );
        SafeConvert.TryToUInt32( "42", out _ );
        SafeConvert.TryToUInt32( "42".AsSpan(), out _ );
        SafeConvert.TryToUInt32( _bytes, true, out _ );
        SafeConvert.TryToUInt32FromUtf8( _bytes, out _ );
        SafeConvert.TryToInt64<int>( 42, out _ );
        SafeConvert.TryToInt64( (object)42, out _ );
        SafeConvert.TryToInt64( "42", out _ );
        SafeConvert.TryToInt64( "42".AsSpan(), out _ );
        SafeConvert.TryToInt64( _bytes, true, out _ );
        SafeConvert.TryToInt64FromUtf8( _bytes, out _ );
        SafeConvert.TryToInt64<int>( 42, out _ );
        SafeConvert.TryToInt64( (object)42, out _ );
        SafeConvert.TryToInt64( "42", out _ );
        SafeConvert.TryToInt64( "42".AsSpan(), out _ );
        SafeConvert.TryToInt64( _bytes, true, out _ );
        SafeConvert.TryToInt64FromUtf8( _bytes, out _ );
        SafeConvert.TryToUInt64<int>( 42, out _ );
        SafeConvert.TryToUInt64( (object)42, out _ );
        SafeConvert.TryToUInt64( "42", out _ );
        SafeConvert.TryToUInt64( "42".AsSpan(), out _ );
        SafeConvert.TryToUInt64( _bytes, true, out _ );
        SafeConvert.TryToUInt64FromUtf8( _bytes, out _ );
        SafeConvert.TryToUInt64<int>( 42, out _ );
        SafeConvert.TryToUInt64( (object)42, out _ );
        SafeConvert.TryToUInt64( "42", out _ );
        SafeConvert.TryToUInt64( "42".AsSpan(), out _ );
        SafeConvert.TryToUInt64( _bytes, true, out _ );
        SafeConvert.TryToUInt64FromUtf8( _bytes, out _ );
        SafeConvert.TryToSingle<int>( 42, out _ );
        SafeConvert.TryToSingle( (object)42, out _ );
        SafeConvert.TryToSingle( "42", out _ );
        SafeConvert.TryToSingle( "42".AsSpan(), out _ );
        SafeConvert.TryToSingle( _bytes, true, out _ );
        SafeConvert.TryToSingleFromUtf8( _bytes, out _ );
        SafeConvert.TryToSingle<int>( 42, out _ );
        SafeConvert.TryToSingle( (object)42, out _ );
        SafeConvert.TryToSingle( "42", out _ );
        SafeConvert.TryToSingle( "42".AsSpan(), out _ );
        SafeConvert.TryToSingle( _bytes, true, out _ );
        SafeConvert.TryToSingleFromUtf8( _bytes, out _ );
        SafeConvert.TryToDouble<int>( 42, out _ );
        SafeConvert.TryToDouble( (object)42, out _ );
        SafeConvert.TryToDouble( "42", out _ );
        SafeConvert.TryToDouble( "42".AsSpan(), out _ );
        SafeConvert.TryToDouble( _bytes, true, out _ );
        SafeConvert.TryToDoubleFromUtf8( _bytes, out _ );
        SafeConvert.TryToDecimal<int>( 42, out _ );
        SafeConvert.TryToDecimal( (object)42, out _ );
        SafeConvert.TryToDecimal( "42", out _ );
        SafeConvert.TryToDecimal( "42".AsSpan(), out _ );
        SafeConvert.TryToDecimal( _bytes, true, out _ );
        SafeConvert.TryToDecimalFromUtf8( _bytes, out _ );
        SafeConvert.TryToDateTime<int>( 42, out _ );
        SafeConvert.TryToDateTime( (object)42, out _ );
        SafeConvert.TryToDateTime( "42", out _ );
        SafeConvert.TryToDateTime( "42".AsSpan(), out _ );
        SafeConvert.TryToDateTime( _bytes, true, out _ );
        SafeConvert.TryToDateTimeFromUtf8( _bytes, out _ );
        SafeConvert.TryToGuid<int>( 42, out _ );
        SafeConvert.TryToGuid( (object)42, out _ );
        SafeConvert.TryToGuid( "42", out _ );
        SafeConvert.TryToGuid( "42".AsSpan(), out _ );
        SafeConvert.TryToGuid( _bytes, true, out _ );
        SafeConvert.TryToGuidFromUtf8( _bytes, out _ );
        SafeConvert.TryToTimeSpan<int>( 42, out _ );
        SafeConvert.TryToTimeSpan( (object)42, out _ );
        SafeConvert.TryToTimeSpan( "42", out _ );
        SafeConvert.TryToTimeSpan( "42".AsSpan(), out _ );
        SafeConvert.TryToTimeSpan( _bytes, true, out _ );
        SafeConvert.TryToTimeSpanFromUtf8( _bytes, out _ );
        SafeConvert.TryToDateTimeOffset<int>( 42, out _ );
        SafeConvert.TryToDateTimeOffset( (object)42, out _ );
        SafeConvert.TryToDateTimeOffset( "42", out _ );
        SafeConvert.TryToDateTimeOffset( "42".AsSpan(), out _ );
        SafeConvert.TryToDateTimeOffsetFromUtf8( _bytes, out _ );
        SafeConvert.TryToDateOnly<int>( 42, out _ );
        SafeConvert.TryToDateOnly( (object)42, out _ );
        SafeConvert.TryToDateOnly( "42", out _ );
        SafeConvert.TryToDateOnly( "42".AsSpan(), out _ );
        SafeConvert.TryToDateOnlyFromUtf8( _bytes, out _ );
        SafeConvert.TryToTimeOnly<int>( 42, out _ );
        SafeConvert.TryToTimeOnly( (object)42, out _ );
        SafeConvert.TryToTimeOnly( "42", out _ );
        SafeConvert.TryToTimeOnly( "42".AsSpan(), out _ );
        SafeConvert.TryToTimeOnlyFromUtf8( _bytes, out _ );
        SafeConvert.TryToChar<int>( 42, out _ );
        SafeConvert.TryToChar( (object)42, out _ );
        SafeConvert.TryToChar( "42", out _ );
        SafeConvert.TryToChar( "42".AsSpan(), out _ );
        SafeConvert.TryToCharFromUtf8( _bytes, out _ );
    }

    #endregion
}
