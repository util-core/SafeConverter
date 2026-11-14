namespace SafeConverter.Sample.Verifiers;

/// <summary>
/// EnumHelper 全重载调用验证
/// </summary>
public static class EnumHelperVerifier {

    #region 字段

    /// <summary>
    /// 二进制缓冲区
    /// </summary>
    private static readonly byte[] _bytes = new byte[64];

    #endregion

    #region Verify

    /// <summary>
    /// 调用 EnumHelper 的全部公开重载
    /// </summary>
    public static void Verify() {
        Span<byte> writable = stackalloc byte[64];
        EnumHelper.IsDefined<SampleColor>( 42 );
        EnumHelper.IsDefined<SampleColor>( "42" );
        EnumHelper.GetIntValue<SampleColor>( default );
        EnumHelper.GetIntValueFromObject( (object)42 );
        EnumHelper.GetValue<SampleColor>( default );
        EnumHelper.GetValue<SampleColor>( (object)42 );
        EnumHelper.GetValue( default, (object)42 );
        EnumHelper.GetDescription<SampleColor>( default );
        EnumHelper.ParseDescription<SampleColor>( "42" );
        EnumHelper.TryParseDescription<SampleColor>( "42", out _ );
        EnumHelper.Parse<SampleColor>( "42".AsSpan() );
        EnumHelper.Parse<SampleColor>( 42 );
        EnumHelper.Parse<int, SampleColor>( 42 );
        EnumHelper.ParseFromObject<SampleColor>( (object)42 );
    }

    #endregion
}
