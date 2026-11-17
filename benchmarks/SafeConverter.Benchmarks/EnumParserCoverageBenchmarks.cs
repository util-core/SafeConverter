using System;
using System.Collections.Generic;
using BenchmarkDotNet.Attributes;
using SafeConverter;
using SafeConverter.Enums;

namespace SafeConverterBenchmarks;

/// <summary>
/// EnumParser 全量覆盖:全部公开方法与重载,20 成员枚举首尾成员(New=1/Closed=20),
/// 名称、数值、UTF-8、装箱四种输入形态。
/// BCL System.Enum 具有对应功能的入口配同语义基线(生成解析器为 OrdinalIgnoreCase,BCL 一律 ignoreCase:true);
/// UTF-8 解析、int→实例、泛型分发、object 分发、取值与描述查找在 BCL 无对应功能,只测本 API。
/// </summary>
[MemoryDiagnoser]
[BenchmarkCategory( "enum-parser-coverage" )]
public class EnumParserCoverageBenchmarks {
    private const int IntFirst = 1;
    private const int IntLast = 20;
    private static string NameFirst = "New";
    private static string NameLast = "Closed";
    private static string ValueFirst = "1";
    private static string ValueLast = "20";
    private static byte[] Utf8NameFirst = "New"u8.ToArray();
    private static byte[] Utf8NameLast = "Closed"u8.ToArray();
    private static byte[] Utf8ValueFirst = "1"u8.ToArray();
    private static byte[] Utf8ValueLast = "20"u8.ToArray();
    private static object BoxedNameFirst = NameFirst;
    private static object BoxedNameLast = NameLast;
    private static object BoxedIntFirst = IntFirst;
    private static object BoxedIntLast = IntLast;
    private static object BoxedInstanceFirst = ProbeTwenty.New;
    private static object BoxedInstanceLast = ProbeTwenty.Closed;

    // int 与枚举实例经 GlobalSetup 运行期写入,避免 JIT 把常量输入整链折叠成空操作
    private int _intFirst;
    private int _intLast;
    private ProbeTwenty _instanceFirst;
    private ProbeTwenty _instanceLast;

    /// <summary>
    /// 写入首末成员的运行期输入值
    /// </summary>
    [GlobalSetup]
    public void Setup() {
        _intFirst = IntFirst;
        _intLast = IntLast;
        _instanceFirst = ProbeTwenty.New;
        _instanceLast = ProbeTwenty.Closed;
    }

    #region TryParse(ReadOnlySpan<char>)

    [Benchmark]
    public bool Parse_Char_Name_First() {
        return EnumParser.TryParse<ProbeTwenty>( NameFirst.AsSpan(), out _ );
    }

    [Benchmark]
    public bool Parse_Char_Name_Last() {
        return EnumParser.TryParse<ProbeTwenty>( NameLast.AsSpan(), out _ );
    }

    [Benchmark]
    public bool Parse_Char_Value_First() {
        return EnumParser.TryParse<ProbeTwenty>( ValueFirst.AsSpan(), out _ );
    }

    [Benchmark]
    public bool Parse_Char_Value_Last() {
        return EnumParser.TryParse<ProbeTwenty>( ValueLast.AsSpan(), out _ );
    }

    #endregion

    #region TryParse(ReadOnlySpan<byte>)

    [Benchmark]
    public bool Parse_Utf8_Name_First() {
        return EnumParser.TryParse<ProbeTwenty>( Utf8NameFirst, out _ );
    }

    [Benchmark]
    public bool Parse_Utf8_Name_Last() {
        return EnumParser.TryParse<ProbeTwenty>( Utf8NameLast, out _ );
    }

    [Benchmark]
    public bool Parse_Utf8_Value_First() {
        return EnumParser.TryParse<ProbeTwenty>( Utf8ValueFirst, out _ );
    }

    [Benchmark]
    public bool Parse_Utf8_Value_Last() {
        return EnumParser.TryParse<ProbeTwenty>( Utf8ValueLast, out _ );
    }

    #endregion

    #region TryParse(int)

    [Benchmark]
    public bool Parse_Int_First() {
        return EnumParser.TryParse<ProbeTwenty>( _intFirst, out _ );
    }

    [Benchmark]
    public bool Parse_Int_Last() {
        return EnumParser.TryParse<ProbeTwenty>( _intLast, out _ );
    }

    #endregion

    #region TryParse<TInput,TEnum> 泛型分发

    [Benchmark]
    public bool Parse_Generic_String_First() {
        return EnumParser.TryParse<string, ProbeTwenty>( NameFirst, out _ );
    }

    [Benchmark]
    public bool Parse_Generic_String_Last() {
        return EnumParser.TryParse<string, ProbeTwenty>( NameLast, out _ );
    }

    [Benchmark]
    public bool Parse_Generic_Int_First() {
        return EnumParser.TryParse<int, ProbeTwenty>( _intFirst, out _ );
    }

    [Benchmark]
    public bool Parse_Generic_Int_Last() {
        return EnumParser.TryParse<int, ProbeTwenty>( _intLast, out _ );
    }

    #endregion

    #region TryParseFromObject(object)

    [Benchmark]
    public bool ParseObject_BoxedName_First() {
        return EnumParser.TryParseFromObject<ProbeTwenty>( BoxedNameFirst, out _ );
    }

    [Benchmark]
    public bool ParseObject_BoxedName_Last() {
        return EnumParser.TryParseFromObject<ProbeTwenty>( BoxedNameLast, out _ );
    }

    [Benchmark]
    public bool ParseObject_BoxedInt_First() {
        return EnumParser.TryParseFromObject<ProbeTwenty>( BoxedIntFirst, out _ );
    }

    [Benchmark]
    public bool ParseObject_BoxedInt_Last() {
        return EnumParser.TryParseFromObject<ProbeTwenty>( BoxedIntLast, out _ );
    }

    #endregion

    #region IsDefined

    [Benchmark]
    public bool IsDefined_Int_First() {
        return EnumParser.IsDefined<ProbeTwenty>( _intFirst );
    }

    [Benchmark]
    public bool IsDefined_Int_Last() {
        return EnumParser.IsDefined<ProbeTwenty>( _intLast );
    }

    [Benchmark]
    public bool IsDefined_Char_Name_First() {
        return EnumParser.IsDefined<ProbeTwenty>( NameFirst.AsSpan() );
    }

    [Benchmark]
    public bool IsDefined_Char_Name_Last() {
        return EnumParser.IsDefined<ProbeTwenty>( NameLast.AsSpan() );
    }

    [Benchmark]
    public bool IsDefined_Utf8_Name_First() {
        return EnumParser.IsDefined<ProbeTwenty>( Utf8NameFirst );
    }

    [Benchmark]
    public bool IsDefined_Utf8_Name_Last() {
        return EnumParser.IsDefined<ProbeTwenty>( Utf8NameLast );
    }

    #endregion

    #region TryGetNumericValue

    [Benchmark]
    public Int128 Numeric_Instance_First() {
        return EnumParser.TryGetNumericValue<ProbeTwenty>( _instanceFirst, out Int128 value ) ? value : default;
    }

    [Benchmark]
    public Int128 Numeric_Instance_Last() {
        return EnumParser.TryGetNumericValue<ProbeTwenty>( _instanceLast, out Int128 value ) ? value : default;
    }

    [Benchmark]
    public Int128 Numeric_String_Name_First() {
        return EnumParser.TryGetNumericValue<ProbeTwenty>( NameFirst, out Int128 value ) ? value : default;
    }

    [Benchmark]
    public Int128 Numeric_String_Name_Last() {
        return EnumParser.TryGetNumericValue<ProbeTwenty>( NameLast, out Int128 value ) ? value : default;
    }

    [Benchmark]
    public Int128 Numeric_Object_Instance_First() {
        return EnumParser.TryGetNumericValue<ProbeTwenty>( BoxedInstanceFirst, out Int128 value ) ? value : default;
    }

    [Benchmark]
    public Int128 Numeric_Object_Instance_Last() {
        return EnumParser.TryGetNumericValue<ProbeTwenty>( BoxedInstanceLast, out Int128 value ) ? value : default;
    }

    [Benchmark]
    public Int128 Numeric_Type_Instance_First() {
        return EnumParser.TryGetNumericValue( typeof( ProbeTwenty ), BoxedInstanceFirst, out Int128 value ) ? value : default;
    }

    [Benchmark]
    public Int128 Numeric_Type_Instance_Last() {
        return EnumParser.TryGetNumericValue( typeof( ProbeTwenty ), BoxedInstanceLast, out Int128 value ) ? value : default;
    }

    #endregion

    #region TryGetValue

    [Benchmark]
    public int Value_Instance_First() {
        return EnumParser.TryGetValue<ProbeTwenty>( _instanceFirst, out int value ) ? value : -1;
    }

    [Benchmark]
    public int Value_Instance_Last() {
        return EnumParser.TryGetValue<ProbeTwenty>( _instanceLast, out int value ) ? value : -1;
    }

    [Benchmark]
    public int Value_String_Name_First() {
        return EnumParser.TryGetValue<ProbeTwenty>( NameFirst, out int value ) ? value : -1;
    }

    [Benchmark]
    public int Value_String_Name_Last() {
        return EnumParser.TryGetValue<ProbeTwenty>( NameLast, out int value ) ? value : -1;
    }

    [Benchmark]
    public int Value_Object_Instance_First() {
        return EnumParser.TryGetValue<ProbeTwenty>( BoxedInstanceFirst, out int value ) ? value : -1;
    }

    [Benchmark]
    public int Value_Object_Instance_Last() {
        return EnumParser.TryGetValue<ProbeTwenty>( BoxedInstanceLast, out int value ) ? value : -1;
    }

    [Benchmark]
    public int Value_Type_Instance_First() {
        return EnumParser.TryGetValue( typeof( ProbeTwenty ), BoxedInstanceFirst, out int value ) ? value : -1;
    }

    [Benchmark]
    public int Value_Type_Instance_Last() {
        return EnumParser.TryGetValue( typeof( ProbeTwenty ), BoxedInstanceLast, out int value ) ? value : -1;
    }

    #endregion

    #region TryGetDescription

    [Benchmark]
    public string Description_Instance_First() {
        EnumParser.TryGetDescription<ProbeTwenty>( _instanceFirst, out string description );
        return description;
    }

    [Benchmark]
    public string Description_Instance_Last() {
        EnumParser.TryGetDescription<ProbeTwenty>( _instanceLast, out string description );
        return description;
    }

    [Benchmark]
    public string Description_Int_First() {
        EnumParser.TryGetDescription<ProbeTwenty>( _intFirst, out string description );
        return description;
    }

    [Benchmark]
    public string Description_Int_Last() {
        EnumParser.TryGetDescription<ProbeTwenty>( _intLast, out string description );
        return description;
    }

    [Benchmark]
    public string Description_String_Name_First() {
        EnumParser.TryGetDescription<ProbeTwenty>( NameFirst, out string description );
        return description;
    }

    [Benchmark]
    public string Description_String_Name_Last() {
        EnumParser.TryGetDescription<ProbeTwenty>( NameLast, out string description );
        return description;
    }

    [Benchmark]
    public string Description_Object_Instance_First() {
        EnumParser.TryGetDescription<ProbeTwenty>( BoxedInstanceFirst, out string description );
        return description;
    }

    [Benchmark]
    public string Description_Object_Instance_Last() {
        EnumParser.TryGetDescription<ProbeTwenty>( BoxedInstanceLast, out string description );
        return description;
    }

    [Benchmark]
    public string Description_Type_Instance_First() {
        EnumParser.TryGetDescription( typeof( ProbeTwenty ), BoxedInstanceFirst, out string description );
        return description;
    }

    [Benchmark]
    public string Description_Type_Instance_Last() {
        EnumParser.TryGetDescription( typeof( ProbeTwenty ), BoxedInstanceLast, out string description );
        return description;
    }

    #endregion

    #region GetItems

    [Benchmark]
    public IReadOnlyList<EnumItem> GetItems() {
        return EnumParser.GetItems<ProbeTwenty>();
    }

    #endregion

    #region BCL 基线:Enum.Parse / Enum.TryParse / Enum.IsDefined / GetValues / GetNames

    [Benchmark]
    public ProbeTwenty Bcl_Parse_Name_First() {
        return Enum.Parse<ProbeTwenty>( NameFirst.AsSpan(), true );
    }

    [Benchmark]
    public ProbeTwenty Bcl_Parse_Name_Last() {
        return Enum.Parse<ProbeTwenty>( NameLast.AsSpan(), true );
    }

    [Benchmark]
    public ProbeTwenty Bcl_Parse_Value_First() {
        return Enum.Parse<ProbeTwenty>( ValueFirst.AsSpan(), true );
    }

    [Benchmark]
    public ProbeTwenty Bcl_Parse_Value_Last() {
        return Enum.Parse<ProbeTwenty>( ValueLast.AsSpan(), true );
    }

    [Benchmark]
    public bool Bcl_TryParse_Name_First() {
        return Enum.TryParse<ProbeTwenty>( NameFirst.AsSpan(), true, out _ );
    }

    [Benchmark]
    public bool Bcl_TryParse_Name_Last() {
        return Enum.TryParse<ProbeTwenty>( NameLast.AsSpan(), true, out _ );
    }

    [Benchmark]
    public bool Bcl_TryParse_Value_First() {
        return Enum.TryParse<ProbeTwenty>( ValueFirst.AsSpan(), true, out _ );
    }

    [Benchmark]
    public bool Bcl_TryParse_Value_Last() {
        return Enum.TryParse<ProbeTwenty>( ValueLast.AsSpan(), true, out _ );
    }

    [Benchmark]
    public object Bcl_Parse_Type_String_First() {
        return Enum.Parse( typeof( ProbeTwenty ), NameFirst, true );
    }

    [Benchmark]
    public object Bcl_Parse_Type_String_Last() {
        return Enum.Parse( typeof( ProbeTwenty ), NameLast, true );
    }

    [Benchmark]
    public bool Bcl_IsDefined_Int_First() {
        return Enum.IsDefined<ProbeTwenty>( (ProbeTwenty)_intFirst );
    }

    [Benchmark]
    public bool Bcl_IsDefined_Int_Last() {
        return Enum.IsDefined<ProbeTwenty>( (ProbeTwenty)_intLast );
    }

    /// <summary>
    /// BCL IsDefined(Type, object) 名称比较为大小写敏感,与本 API(OrdinalIgnoreCase)语义不同,比值仅供参考
    /// </summary>
    [Benchmark]
    public bool Bcl_IsDefined_String_First() {
        return Enum.IsDefined( typeof( ProbeTwenty ), BoxedNameFirst );
    }

    /// <summary>
    /// BCL IsDefined(Type, object) 名称比较为大小写敏感,与本 API(OrdinalIgnoreCase)语义不同,比值仅供参考
    /// </summary>
    [Benchmark]
    public bool Bcl_IsDefined_String_Last() {
        return Enum.IsDefined( typeof( ProbeTwenty ), BoxedNameLast );
    }

    [Benchmark]
    public int Bcl_TryParse_Name_IntCast_First() {
        return Enum.TryParse<ProbeTwenty>( NameFirst, true, out var value ) ? (int)value : -1;
    }

    [Benchmark]
    public int Bcl_TryParse_Name_IntCast_Last() {
        return Enum.TryParse<ProbeTwenty>( NameLast, true, out var value ) ? (int)value : -1;
    }

    [Benchmark]
    public ProbeTwenty[] Bcl_GetValues() {
        return Enum.GetValues<ProbeTwenty>();
    }

    [Benchmark]
    public string[] Bcl_GetNames() {
        return Enum.GetNames<ProbeTwenty>();
    }

    #endregion
}
