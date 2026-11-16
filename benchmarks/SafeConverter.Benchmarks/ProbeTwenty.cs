namespace SafeConverterBenchmarks;

/// <summary>
/// 20 成员订单状态枚举,名称长度贴近真实业务分布,用于观察名称表按长度分桶后的查找成本
/// </summary>
public enum ProbeTwenty {
    New = 1,
    Draft = 2,
    Placed = 3,
    Paid = 4,
    Packed = 5,
    Shipped = 6,
    Delivered = 7,
    Completed = 8,
    Cancelled = 9,
    Refunded = 10,
    Returned = 11,
    Failed = 12,
    Expired = 13,
    OnHold = 14,
    Processing = 15,
    AwaitingPayment = 16,
    AwaitingShipment = 17,
    PartiallyRefunded = 18,
    Disputed = 19,
    Closed = 20
}
