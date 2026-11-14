using SafeConverter.Enums;

namespace SafeConverter.Sample;

/// <summary>
/// 全类型转换入口 AOT 验证程序
/// </summary>
public static class Program {
    /// <summary>
    /// 调用所有目标类型的转换入口,全部通过返回 0
    /// </summary>
    public static int Main() {
        EnumMetaCatalog.Add( typeof( SampleColor ), new SampleColorMeta() );
        AllocationVerifier.Verify();
        NumericVerifier.VerifyBool();
        NumericVerifier.VerifyByte();
        NumericVerifier.VerifySByte();
        NumericVerifier.VerifyInt16();
        NumericVerifier.VerifyUInt16();
        NumericVerifier.VerifyInt32();
        NumericVerifier.VerifyUInt32();
        NumericVerifier.VerifyInt64();
        NumericVerifier.VerifyUInt64();
        NumericVerifier.VerifySingle();
        NumericVerifier.VerifyDouble();
        NumericVerifier.VerifyDecimal();
        TemporalVerifier.VerifyDateTime();
        TemporalVerifier.VerifyTimeSpan();
        TemporalVerifier.VerifyDateTimeOffset();
        TemporalVerifier.VerifyDateOnly();
        TemporalVerifier.VerifyTimeOnly();
        SpecialVerifier.VerifyGuid();
        SpecialVerifier.VerifyChar();
        FullApiVerifier.Verify();
        VerifyGenericEntries();
        Console.WriteLine( "SafeConverter.Sample: all entries passed" );
        return 0;
    }

    /// <summary>
    /// 验证通用泛型与枚举入口
    /// </summary>
    private static void VerifyGenericEntries() {
        Require( SafeConvert.TryTo<SampleColor>( "Green", out SampleColor color ) && color == SampleColor.Green, "TryTo<enum>" );
        Require( SafeConvert.TryTo<long, int>( 42L, out int twoGeneric ) && twoGeneric == 42, "TryTo<TInput,TResult>" );
        Require( BufferConvert.ToBytesFromHex( "DE-AD" ).AsSpan().SequenceEqual( new byte[] { 0xDE, 0xAD } ), "hex bytes" );
    }

    /// <summary>
    /// 断言转换结果
    /// </summary>
    /// <param name="condition">条件</param>
    /// <param name="name">入口名称</param>
    public static void Require( bool condition, string name ) {
        if( condition == false )
            throw new InvalidOperationException( $"{name} failed" );
    }
}
