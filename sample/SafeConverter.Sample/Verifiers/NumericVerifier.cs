namespace SafeConverter.Sample.Verifiers;

/// <summary>
/// NumericVerifier 类型入口验证
/// </summary>
public static class NumericVerifier {
    /// <summary>
    /// 验证 Bool 全部入口
    /// </summary>
    public static void VerifyBool() {
        Require( SafeConvert.TryToBool( "true", out bool v1 ) && v1 == true, "TryToBool(string)" );
        Require( SafeConvert.TryToBool( string.Empty, out _ ) == false, "TryToBool(empty)" );
        Require( SafeConvert.TryToBool( (object)"true", out bool v3 ) && v3 == true, "TryToBool(object)" );
        Require( SafeConvert.TryToBool( true, out bool v4 ), "TryToBool<TInput>" );
        Require( SafeConvert.TryTo<bool>( "true", out bool v5 ) && v5 == true, "TryTo<TResult>" );
    }

    /// <summary>
    /// 验证 Byte 全部入口
    /// </summary>
    public static void VerifyByte() {
        Require( SafeConvert.TryToByte( "42", out byte v1 ) && v1 == (byte)42, "TryToByte(string)" );
        Require( SafeConvert.TryToByte( string.Empty, out _ ) == false, "TryToByte(empty)" );
        Require( SafeConvert.TryToByte( (object)"42", out byte v3 ) && v3 == (byte)42, "TryToByte(object)" );
        Require( SafeConvert.TryToByte( (byte)42, out byte v4 ), "TryToByte<TInput>" );
        Require( SafeConvert.TryTo<byte>( "42", out byte v5 ) && v5 == (byte)42, "TryTo<TResult>" );
    }

    /// <summary>
    /// 验证 SByte 全部入口
    /// </summary>
    public static void VerifySByte() {
        Require( SafeConvert.TryToSByte( "42", out sbyte v1 ) && v1 == (sbyte)42, "TryToSByte(string)" );
        Require( SafeConvert.TryToSByte( string.Empty, out _ ) == false, "TryToSByte(empty)" );
        Require( SafeConvert.TryToSByte( (object)"42", out sbyte v3 ) && v3 == (sbyte)42, "TryToSByte(object)" );
        Require( SafeConvert.TryToSByte( (sbyte)42, out sbyte v4 ), "TryToSByte<TInput>" );
        Require( SafeConvert.TryTo<sbyte>( "42", out sbyte v5 ) && v5 == (sbyte)42, "TryTo<TResult>" );
    }

    /// <summary>
    /// 验证 Int16 全部入口
    /// </summary>
    public static void VerifyInt16() {
        Require( SafeConvert.TryToInt16( "42", out short v1 ) && v1 == (short)42, "TryToInt16(string)" );
        Require( SafeConvert.TryToInt16( string.Empty, out _ ) == false, "TryToInt16(empty)" );
        Require( SafeConvert.TryToInt16( (object)"42", out short v3 ) && v3 == (short)42, "TryToInt16(object)" );
        Require( SafeConvert.TryToInt16( (short)42, out short v4 ), "TryToInt16<TInput>" );
        Require( SafeConvert.TryTo<short>( "42", out short v5 ) && v5 == (short)42, "TryTo<TResult>" );
        Require( SafeConvert.TryToInt16( "42", out short a1 ) && a1 == (short)42, "TryToInt16(string)" );
        Require( SafeConvert.TryToInt16( (short)42, out short a2 ), "TryToInt16<TInput>" );
    }

    /// <summary>
    /// 验证 UInt16 全部入口
    /// </summary>
    public static void VerifyUInt16() {
        Require( SafeConvert.TryToUInt16( "42", out ushort v1 ) && v1 == (ushort)42, "TryToUInt16(string)" );
        Require( SafeConvert.TryToUInt16( string.Empty, out _ ) == false, "TryToUInt16(empty)" );
        Require( SafeConvert.TryToUInt16( (object)"42", out ushort v3 ) && v3 == (ushort)42, "TryToUInt16(object)" );
        Require( SafeConvert.TryToUInt16( (ushort)42, out ushort v4 ), "TryToUInt16<TInput>" );
        Require( SafeConvert.TryTo<ushort>( "42", out ushort v5 ) && v5 == (ushort)42, "TryTo<TResult>" );
        Require( SafeConvert.TryToUInt16( "42", out ushort a1 ) && a1 == (ushort)42, "TryToUInt16(string)" );
        Require( SafeConvert.TryToUInt16( (ushort)42, out ushort a2 ), "TryToUInt16<TInput>" );
    }

    /// <summary>
    /// 验证 Int32 全部入口
    /// </summary>
    public static void VerifyInt32() {
        Require( SafeConvert.TryToInt32( "42", out int v1 ) && v1 == 42, "TryToInt32(string)" );
        Require( SafeConvert.TryToInt32( string.Empty, out _ ) == false, "TryToInt32(empty)" );
        Require( SafeConvert.TryToInt32( (object)"42", out int v3 ) && v3 == 42, "TryToInt32(object)" );
        Require( SafeConvert.TryToInt32( 42, out int v4 ), "TryToInt32<TInput>" );
        Require( SafeConvert.TryTo<int>( "42", out int v5 ) && v5 == 42, "TryTo<TResult>" );
        Require( SafeConvert.TryToInt32( "42", out int a1 ) && a1 == 42, "TryToInt32(string)" );
        Require( SafeConvert.TryToInt32( 42, out int a2 ), "TryToInt32<TInput>" );
    }

    /// <summary>
    /// 验证 UInt32 全部入口
    /// </summary>
    public static void VerifyUInt32() {
        Require( SafeConvert.TryToUInt32( "42", out uint v1 ) && v1 == 42U, "TryToUInt32(string)" );
        Require( SafeConvert.TryToUInt32( string.Empty, out _ ) == false, "TryToUInt32(empty)" );
        Require( SafeConvert.TryToUInt32( (object)"42", out uint v3 ) && v3 == 42U, "TryToUInt32(object)" );
        Require( SafeConvert.TryToUInt32( 42U, out uint v4 ), "TryToUInt32<TInput>" );
        Require( SafeConvert.TryTo<uint>( "42", out uint v5 ) && v5 == 42U, "TryTo<TResult>" );
        Require( SafeConvert.TryToUInt32( "42", out uint a1 ) && a1 == 42U, "TryToUInt32(string)" );
        Require( SafeConvert.TryToUInt32( 42U, out uint a2 ), "TryToUInt32<TInput>" );
    }

    /// <summary>
    /// 验证 Int64 全部入口
    /// </summary>
    public static void VerifyInt64() {
        Require( SafeConvert.TryToInt64( "42", out long v1 ) && v1 == 42L, "TryToInt64(string)" );
        Require( SafeConvert.TryToInt64( string.Empty, out _ ) == false, "TryToInt64(empty)" );
        Require( SafeConvert.TryToInt64( (object)"42", out long v3 ) && v3 == 42L, "TryToInt64(object)" );
        Require( SafeConvert.TryToInt64( 42L, out long v4 ), "TryToInt64<TInput>" );
        Require( SafeConvert.TryTo<long>( "42", out long v5 ) && v5 == 42L, "TryTo<TResult>" );
        Require( SafeConvert.TryToInt64( "42", out long a1 ) && a1 == 42L, "TryToInt64(string)" );
        Require( SafeConvert.TryToInt64( 42L, out long a2 ), "TryToInt64<TInput>" );
    }

    /// <summary>
    /// 验证 UInt64 全部入口
    /// </summary>
    public static void VerifyUInt64() {
        Require( SafeConvert.TryToUInt64( "42", out ulong v1 ) && v1 == 42UL, "TryToUInt64(string)" );
        Require( SafeConvert.TryToUInt64( string.Empty, out _ ) == false, "TryToUInt64(empty)" );
        Require( SafeConvert.TryToUInt64( (object)"42", out ulong v3 ) && v3 == 42UL, "TryToUInt64(object)" );
        Require( SafeConvert.TryToUInt64( 42UL, out ulong v4 ), "TryToUInt64<TInput>" );
        Require( SafeConvert.TryTo<ulong>( "42", out ulong v5 ) && v5 == 42UL, "TryTo<TResult>" );
        Require( SafeConvert.TryToUInt64( "42", out ulong a1 ) && a1 == 42UL, "TryToUInt64(string)" );
        Require( SafeConvert.TryToUInt64( 42UL, out ulong a2 ), "TryToUInt64<TInput>" );
    }

    /// <summary>
    /// 验证 Single 全部入口
    /// </summary>
    public static void VerifySingle() {
        Require( SafeConvert.TryToSingle( "42.5", out float v1 ) && v1 == 42.5f, "TryToSingle(string)" );
        Require( SafeConvert.TryToSingle( string.Empty, out _ ) == false, "TryToSingle(empty)" );
        Require( SafeConvert.TryToSingle( (object)"42.5", out float v3 ) && v3 == 42.5f, "TryToSingle(object)" );
        Require( SafeConvert.TryToSingle( 42.5f, out float v4 ), "TryToSingle<TInput>" );
        Require( SafeConvert.TryTo<float>( "42.5", out float v5 ) && v5 == 42.5f, "TryTo<TResult>" );
        Require( SafeConvert.TryToSingle( "42.5", out float a1 ) && a1 == 42.5f, "TryToSingle(string)" );
        Require( SafeConvert.TryToSingle( 42.5f, out float a2 ), "TryToSingle<TInput>" );
    }

    /// <summary>
    /// 验证 Double 全部入口
    /// </summary>
    public static void VerifyDouble() {
        Require( SafeConvert.TryToDouble( "42.5", out double v1 ) && v1 == 42.5, "TryToDouble(string)" );
        Require( SafeConvert.TryToDouble( string.Empty, out _ ) == false, "TryToDouble(empty)" );
        Require( SafeConvert.TryToDouble( (object)"42.5", out double v3 ) && v3 == 42.5, "TryToDouble(object)" );
        Require( SafeConvert.TryToDouble( 42.5, out double v4 ), "TryToDouble<TInput>" );
        Require( SafeConvert.TryTo<double>( "42.5", out double v5 ) && v5 == 42.5, "TryTo<TResult>" );
    }

    /// <summary>
    /// 验证 Decimal 全部入口
    /// </summary>
    public static void VerifyDecimal() {
        Require( SafeConvert.TryToDecimal( "42.5", out decimal v1 ) && v1 == 42.5m, "TryToDecimal(string)" );
        Require( SafeConvert.TryToDecimal( string.Empty, out _ ) == false, "TryToDecimal(empty)" );
        Require( SafeConvert.TryToDecimal( (object)"42.5", out decimal v3 ) && v3 == 42.5m, "TryToDecimal(object)" );
        Require( SafeConvert.TryToDecimal( 42.5m, out decimal v4 ), "TryToDecimal<TInput>" );
        Require( SafeConvert.TryTo<decimal>( "42.5", out decimal v5 ) && v5 == 42.5m, "TryTo<TResult>" );
    }
}
