namespace SafeConverter.Tests;

/// <summary>
/// 逗号分隔列表解析测试
/// </summary>
public class SafeConvertTryToListTest {

    #region TryToList

    /// <summary>
    /// 测试逗号分隔列表解析 - 正常分段与空白清洗
    /// </summary>
    [Fact]
    public void TestTryToList_AllSegmentsParsed() {
        Assert.True( SafeConvert.TryToList<int>( "1,2,3", out List<int> values ) );
        Assert.Equal( new[] { 1, 2, 3 }, values );

        Assert.True( SafeConvert.TryToList<int>( " 1 , 2 ", out List<int> cleaned ) );
        Assert.Equal( new[] { 1, 2 }, cleaned );

        Assert.True( SafeConvert.TryToList<double>( "1.5,2.5", out List<double> doubles ) );
        Assert.Equal( new[] { 1.5d, 2.5d }, doubles );
    }

    /// <summary>
    /// 测试逗号分隔列表解析 - 部分分段无法解析时跳过且整体成功
    /// </summary>
    [Fact]
    public void TestTryToList_PartialSegmentsSkipped() {
        Assert.True( SafeConvert.TryToList<int>( "1,2,abc,3", out List<int> mixed ) );
        Assert.Equal( new[] { 1, 2, 3 }, mixed );

        Assert.True( SafeConvert.TryToList<int>( "1,,2", out List<int> emptySegment ) );
        Assert.Equal( new[] { 1, 2 }, emptySegment );

        Assert.True( SafeConvert.TryToList<int>( "1,2,", out List<int> trailingComma ) );
        Assert.Equal( new[] { 1, 2 }, trailingComma );
    }

    /// <summary>
    /// 测试逗号分隔列表解析 - 没有任何分段解析成功时返回失败且结果为空
    /// </summary>
    [Fact]
    public void TestTryToList_AllSegmentsFailed() {
        Assert.False( SafeConvert.TryToList<int>( "a,b,c", out List<int> allFailed ) );
        Assert.Null( allFailed );

        Assert.False( SafeConvert.TryToList<int>( "abc", out List<int> singleFailed ) );
        Assert.Null( singleFailed );

        Assert.False( SafeConvert.TryToList<int>( ",,", out List<int> emptySegments ) );
        Assert.Null( emptySegments );

        Assert.False( SafeConvert.TryToList<int>( "   ", out List<int> whitespaceOnly ) );
        Assert.Null( whitespaceOnly );
    }

    /// <summary>
    /// 测试逗号分隔列表解析 - 空输入返回空列表
    /// </summary>
    [Fact]
    public void TestTryToList_EmptyInput() {
        Assert.True( SafeConvert.TryToList<int>( "", out List<int> empty ) );
        Assert.Empty( empty );

        Assert.True( SafeConvert.TryToList<int>( ReadOnlySpan<char>.Empty, out List<int> emptySpan ) );
        Assert.Empty( emptySpan );
    }

    /// <summary>
    /// 测试逗号分隔列表解析 - 枚举目标类型
    /// </summary>
    [Fact]
    public void TestTryToList_EnumTarget() {
        Assert.True( SafeConvert.TryToList<Int32RangeEnum>( "Min,Max", out List<Int32RangeEnum> values ) );
        Assert.Equal( new[] { Int32RangeEnum.Min, Int32RangeEnum.Max }, values );

        Assert.False( SafeConvert.TryToList<Int32RangeEnum>( "None,Other", out List<Int32RangeEnum> failed ) );
        Assert.Null( failed );
    }

    #endregion
}
