namespace SafeConverter.Sample.Samples;

/// <summary>
/// 示例订单状态枚举,20 个成员名称长度不一,用于观察名称表按长度分桶后的查找顺序
/// </summary>
public enum SampleProbeTwenty {
    /// <summary>
    /// 新建
    /// </summary>
    New = 1,
    /// <summary>
    /// 草稿
    /// </summary>
    Draft = 2,
    /// <summary>
    /// 已下单
    /// </summary>
    Placed = 3,
    /// <summary>
    /// 已支付
    /// </summary>
    Paid = 4,
    /// <summary>
    /// 已打包
    /// </summary>
    Packed = 5,
    /// <summary>
    /// 已发货
    /// </summary>
    Shipped = 6,
    /// <summary>
    /// 已送达
    /// </summary>
    Delivered = 7,
    /// <summary>
    /// 已完成
    /// </summary>
    Completed = 8,
    /// <summary>
    /// 已取消
    /// </summary>
    Cancelled = 9,
    /// <summary>
    /// 已退款
    /// </summary>
    Refunded = 10,
    /// <summary>
    /// 已退货
    /// </summary>
    Returned = 11,
    /// <summary>
    /// 失败
    /// </summary>
    Failed = 12,
    /// <summary>
    /// 已过期
    /// </summary>
    Expired = 13,
    /// <summary>
    /// 挂起
    /// </summary>
    OnHold = 14,
    /// <summary>
    /// 处理中
    /// </summary>
    Processing = 15,
    /// <summary>
    /// 待支付
    /// </summary>
    AwaitingPayment = 16,
    /// <summary>
    /// 待发货
    /// </summary>
    AwaitingShipment = 17,
    /// <summary>
    /// 部分退款
    /// </summary>
    PartiallyRefunded = 18,
    /// <summary>
    /// 争议中
    /// </summary>
    Disputed = 19,
    /// <summary>
    /// 已关闭
    /// </summary>
    Closed = 20
}
