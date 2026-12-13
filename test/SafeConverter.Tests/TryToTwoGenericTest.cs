namespace SafeConverter.Tests;

/// <summary>
/// TryTo&lt;TInput,TResult&gt; 双泛型入口:引用类型快速路径、值类型兜底与枚举校验。
/// </summary>
public class TryToTwoGenericTest {

    private interface IProbe {
    }

    private class ProbeBase {
    }

    private sealed class ProbeDerived : ProbeBase {
    }

    private sealed class ProbeImpl : IProbe {
    }

    private struct ProbeStruct {
        public int Value;
    }

    /// <summary>
    /// 引用类型源与可赋值引用类型目标应直接返回同一个实例
    /// </summary>
    [Fact]
    public void ReferenceTarget_Assignable_ReturnsSameInstance() {
        string text = "hello";

        Assert.True( SafeConvert.TryTo<string, string>( text, out string sameText ) );
        Assert.Same( text, sameText );

        Assert.True( SafeConvert.TryTo<string, object>( text, out object boxedText ) );
        Assert.Same( text, boxedText );

        Assert.True( SafeConvert.TryTo<object, string>( boxedText, out string fromObject ) );
        Assert.Same( text, fromObject );

        Assert.True( SafeConvert.TryTo<object, object>( boxedText, out object identity ) );
        Assert.Same( text, identity );

        Assert.True( SafeConvert.TryTo<string, IEnumerable<char>>( text, out IEnumerable<char> chars ) );
        Assert.Same( text, chars );

        byte[] buffer = new byte[] { 1, 2, 3 };
        Assert.True( SafeConvert.TryTo<byte[], byte[]>( buffer, out byte[] sameBuffer ) );
        Assert.Same( buffer, sameBuffer );

        ProbeDerived derived = new ProbeDerived();
        Assert.True( SafeConvert.TryTo<ProbeDerived, ProbeBase>( derived, out ProbeBase baseValue ) );
        Assert.Same( derived, baseValue );

        ProbeImpl impl = new ProbeImpl();
        Assert.True( SafeConvert.TryTo<ProbeImpl, IProbe>( impl, out IProbe probe ) );
        Assert.Same( impl, probe );
    }

    /// <summary>
    /// 引用类型源与不可赋值引用类型目标应返回 false
    /// </summary>
    [Fact]
    public void ReferenceTarget_NotAssignable_ReturnsFalse() {
        Assert.False( SafeConvert.TryTo<string, Version>( "not-a-version", out Version version ) );
        Assert.Null( version );

        object text = "hello";
        Assert.False( SafeConvert.TryTo<object, Version>( text, out Version fromObject ) );
        Assert.Null( fromObject );

        ProbeBase baseValue = new ProbeDerived();
        Assert.False( SafeConvert.TryTo<ProbeBase, Version>( baseValue, out Version fromBase ) );
        Assert.Null( fromBase );
    }

    /// <summary>
    /// 引用类型源持有装箱值时应能命中未显式列出的值类型目标
    /// </summary>
    [Fact]
    public void ReferenceTarget_UnhandledValueType_BoxedIdentity() {
        ValueType boxedIntPtr = (IntPtr)42;
        Assert.True( SafeConvert.TryTo<ValueType, IntPtr>( boxedIntPtr, out IntPtr intPtr ) );
        Assert.Equal( (IntPtr)42, intPtr );

        ValueType boxedStruct = new ProbeStruct { Value = 7 };
        Assert.True( SafeConvert.TryTo<ValueType, ProbeStruct>( boxedStruct, out ProbeStruct probeStruct ) );
        Assert.Equal( 7, probeStruct.Value );

        Assert.True( SafeConvert.TryTo<ValueType, IntPtr?>( boxedIntPtr, out IntPtr? nullableIntPtr ) );
        Assert.Equal( (IntPtr?)42, nullableIntPtr );

        Assert.True( SafeConvert.TryTo<object, IntPtr>( (object)(IntPtr)42, out IntPtr fromObject ) );
        Assert.Equal( (IntPtr)42, fromObject );
    }

    /// <summary>
    /// 引用类型源命中枚举目标时,定义值校验不能被快速路径绕过
    /// </summary>
    [Fact]
    public void EnumTarget_StillValidatesDefinedValues() {
        ValueType boxedDefined = R3FixNonFlags.A;
        Assert.True( SafeConvert.TryTo<ValueType, R3FixNonFlags>( boxedDefined, out R3FixNonFlags defined ) );
        Assert.Equal( R3FixNonFlags.A, defined );

        ValueType boxedUndefined = (R3FixNonFlags)99;
        Assert.False( SafeConvert.TryTo<ValueType, R3FixNonFlags>( boxedUndefined, out R3FixNonFlags undefined ) );
        Assert.Equal( default( R3FixNonFlags ), undefined );

        Assert.True( SafeConvert.TryTo<string, R3FixNonFlags>( "B", out R3FixNonFlags parsed ) );
        Assert.Equal( R3FixNonFlags.B, parsed );
        Assert.False( SafeConvert.TryTo<string, R3FixNonFlags>( "99", out R3FixNonFlags invalid ) );
        Assert.Equal( default( R3FixNonFlags ), invalid );
    }

    /// <summary>
    /// 值类型枚举源命中同类型目标时仍校验定义,并保留可空形态
    /// </summary>
    [Fact]
    public void EnumTarget_SameType_StillValidatesDefinedValues() {
        Assert.True( SafeConvert.TryTo<R3FixNonFlags, R3FixNonFlags>( R3FixNonFlags.A, out R3FixNonFlags defined ) );
        Assert.Equal( R3FixNonFlags.A, defined );
        Assert.False( SafeConvert.TryTo<R3FixNonFlags, R3FixNonFlags>( (R3FixNonFlags)99, out R3FixNonFlags undefined ) );
        Assert.Equal( default( R3FixNonFlags ), undefined );

        R3FixNonFlags? nullableDefined = R3FixNonFlags.B;
        R3FixNonFlags? nullableUndefined = (R3FixNonFlags)99;
        Assert.True( SafeConvert.TryTo<R3FixNonFlags?, R3FixNonFlags?>( nullableDefined, out R3FixNonFlags? nullableResult ) );
        Assert.Equal( R3FixNonFlags.B, nullableResult );
        Assert.False( SafeConvert.TryTo<R3FixNonFlags?, R3FixNonFlags?>( nullableUndefined, out R3FixNonFlags? nullableInvalid ) );
        Assert.Null( nullableInvalid );
        Assert.False( SafeConvert.TryTo<R3FixNonFlags?, R3FixNonFlags?>( null, out R3FixNonFlags? nullableNone ) );
        Assert.Null( nullableNone );
    }

    /// <summary>
    /// 无解析器的枚举源与 EnumParser 保持一致,不再按原始数值跨枚举转换
    /// </summary>
    [Fact]
    public void EnumTarget_IgnoredSourceEnum_ReturnsFalse() {
        Assert.False( SafeConvert.TryTo<IgnoredColor, R3FixFlagsNoComposite>( IgnoredColor.Yellow, out R3FixFlagsNoComposite converted ) );
        Assert.Equal( default( R3FixFlagsNoComposite ), converted );

        IgnoredColor? nullable = IgnoredColor.Yellow;
        Assert.False( SafeConvert.TryTo<IgnoredColor?, R3FixFlagsNoComposite>( nullable, out R3FixFlagsNoComposite nullableConverted ) );
        Assert.Equal( default( R3FixFlagsNoComposite ), nullableConverted );

        Assert.False( SafeConvert.TryTo<IgnoredColor, IgnoredColor>( IgnoredColor.Yellow, out _ ) );
    }

    /// <summary>
    /// 值类型源不走装箱兜底,但显式目标分支保持可用
    /// </summary>
    [Fact]
    public void ValueTypeSource_DoesNotUseBoxingFallback() {
        Assert.False( SafeConvert.TryTo<int, IComparable>( 42, out IComparable comparable ) );
        Assert.Null( comparable );

        Assert.True( SafeConvert.TryTo<int, int>( 42, out int sameValue ) );
        Assert.Equal( 42, sameValue );

        Assert.True( SafeConvert.TryTo<int, object>( 42, out object boxed ) );
        Assert.IsType<int>( boxed );
        Assert.Equal( 42, (int)boxed );
    }

    /// <summary>
    /// 可空值类型源无值时,所有目标都返回 false
    /// </summary>
    [Fact]
    public void NullableSource_None_ReturnsFalse() {
        int? none = null;
        R3FixNonFlags? noneEnum = null;

        Assert.False( SafeConvert.TryTo<int?, object>( none, out object boxed ) );
        Assert.Null( boxed );

        Assert.False( SafeConvert.TryTo<int?, string>( none, out string text ) );
        Assert.Null( text );

        Assert.False( SafeConvert.TryTo<int?, int>( none, out int number ) );
        Assert.Equal( 0, number );

        Assert.False( SafeConvert.TryTo<int?, byte[]>( none, out byte[] bytes ) );
        Assert.Null( bytes );

        Assert.False( SafeConvert.TryTo<int?, R3FixNonFlags>( none, out R3FixNonFlags enumValue ) );
        Assert.Equal( default( R3FixNonFlags ), enumValue );

        Assert.False( SafeConvert.TryTo<R3FixNonFlags?, object>( noneEnum, out object enumBoxed ) );
        Assert.Null( enumBoxed );

        int? some = 42;
        Assert.True( SafeConvert.TryTo<int?, object>( some, out object boxedValue ) );
        Assert.Equal( 42, (int)boxedValue );

        Assert.True( SafeConvert.TryTo<int?, string>( some, out string formatted ) );
        Assert.Equal( "42", formatted );
    }

    /// <summary>
    /// 可空值类型目标应正确写入值或默认状态
    /// </summary>
    [Fact]
    public void NullableTarget_WritesValueOrDefault() {
        Assert.True( SafeConvert.TryTo<string, int?>( "42", out int? number ) );
        Assert.Equal( 42, number );

        Assert.False( SafeConvert.TryTo<string, int?>( "abc", out int? failed ) );
        Assert.Null( failed );

        Assert.True( SafeConvert.TryTo<string, DateTime?>( "2024-01-02", out DateTime? date ) );
        Assert.Equal( new DateTime( 2024, 1, 2 ), date );

        Assert.False( SafeConvert.TryTo<string, DateTime?>( "abc", out DateTime? failedDate ) );
        Assert.Null( failedDate );
    }

    /// <summary>
    /// 引用类型目标遇到 null 输入时应返回 false
    /// </summary>
    [Fact]
    public void NullInput_ReturnsFalseForReferenceTargets() {
        Assert.False( SafeConvert.TryTo<string, string>( null, out string text ) );
        Assert.Null( text );

        Assert.False( SafeConvert.TryTo<string, object>( null, out object boxed ) );
        Assert.Null( boxed );

        Assert.False( SafeConvert.TryTo<object, object>( null, out object identity ) );
        Assert.Null( identity );

        Assert.False( SafeConvert.TryTo<ValueType, IntPtr>( null, out IntPtr intPtr ) );
        Assert.Equal( IntPtr.Zero, intPtr );

        Assert.False( SafeConvert.TryTo<ProbeBase, ProbeBase>( null, out ProbeBase baseValue ) );
        Assert.Null( baseValue );
    }
}
