namespace SafeConverter.Sample.Verifiers;

/// <summary>
/// SpecialVerifier 类型入口验证
/// </summary>
public static class SpecialVerifier {
    /// <summary>
    /// 验证 Guid 全部入口
    /// </summary>
    public static void VerifyGuid() {
        Require( SafeConvert.TryToGuid( "0f8fad5b-d9cb-469f-a165-70867728950e", out Guid v1 ) && v1 == Guid.Parse( "0f8fad5b-d9cb-469f-a165-70867728950e" ), "TryToGuid(string)" );
        Require( SafeConvert.TryToGuid( string.Empty, out _ ) == false, "TryToGuid(empty)" );
        Require( SafeConvert.TryToGuid( "0f8fad5b-d9cb-469f-a165-70867728950e".AsSpan(), out Guid v2 ) && v2 == Guid.Parse( "0f8fad5b-d9cb-469f-a165-70867728950e" ), "TryToGuid(span<char>)" );
        Require( SafeConvert.TryToGuid( (object)"0f8fad5b-d9cb-469f-a165-70867728950e", out Guid v3 ) && v3 == Guid.Parse( "0f8fad5b-d9cb-469f-a165-70867728950e" ), "TryToGuid(object)" );
        Require( SafeConvert.TryToGuid( Guid.Parse( "0f8fad5b-d9cb-469f-a165-70867728950e" ), out Guid v4 ), "TryToGuid<TInput>" );
        Require( SafeConvert.TryTo<Guid>( "0f8fad5b-d9cb-469f-a165-70867728950e", out Guid v5 ) && v5 == Guid.Parse( "0f8fad5b-d9cb-469f-a165-70867728950e" ), "TryTo<TResult>" );
        SafeConvert.TryToGuidFromUtf8( Encoding.UTF8.GetBytes( "0f8fad5b-d9cb-469f-a165-70867728950e" ), out _ );
        SafeConvert.TryToGuid( new ReadOnlySpan<byte>( new byte[16] ), true, out _ );
    }

    /// <summary>
    /// 验证 Char 全部入口
    /// </summary>
    public static void VerifyChar() {
        Require( SafeConvert.TryToChar( "A", out char v1 ) && v1 == 'A', "TryToChar(string)" );
        Require( SafeConvert.TryToChar( string.Empty, out _ ) == false, "TryToChar(empty)" );
        Require( SafeConvert.TryToChar( "A".AsSpan(), out char v2 ) && v2 == 'A', "TryToChar(span<char>)" );
        Require( SafeConvert.TryToChar( (object)"A", out char v3 ) && v3 == 'A', "TryToChar(object)" );
        Require( SafeConvert.TryToChar( 'A', out char v4 ), "TryToChar<TInput>" );
        Require( SafeConvert.TryTo<char>( "A", out char v5 ) && v5 == 'A', "TryTo<TResult>" );
        SafeConvert.TryToCharFromUtf8( Encoding.UTF8.GetBytes( "A" ), out _ );
    }
}
