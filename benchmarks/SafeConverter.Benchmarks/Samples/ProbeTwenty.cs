using System.ComponentModel;

namespace SafeConverterBenchmarks;

/// <summary>
/// 20 成员订单状态枚举,名称长度贴近真实业务分布,用于观察名称表按长度分桶后的查找成本;
/// 全成员带描述特性,覆盖描述查找路径
/// </summary>
public enum ProbeTwenty {
    /// <summary>
    /// 新建
    /// </summary>
    [Description( "新建" )]
    New = 1,
    /// <summary>
    /// 草稿
    /// </summary>
    [Description( "草稿" )]
    Draft = 2,
    /// <summary>
    /// 已下单
    /// </summary>
    [Description( "已下单" )]
    Placed = 3,
    /// <summary>
    /// 已支付
    /// </summary>
    [Description( "已支付" )]
    Paid = 4,
    /// <summary>
    /// 已打包
    /// </summary>
    [Description( "已打包" )]
    Packed = 5,
    /// <summary>
    /// 已发货
    /// </summary>
    [Description( "已发货" )]
    Shipped = 6,
    /// <summary>
    /// 已送达
    /// </summary>
    [Description( "已送达" )]
    Delivered = 7,
    /// <summary>
    /// 已完成
    /// </summary>
    [Description( "已完成" )]
    Completed = 8,
    /// <summary>
    /// 已取消
    /// </summary>
    [Description( "已取消" )]
    Cancelled = 9,
    /// <summary>
    /// 已退款
    /// </summary>
    [Description( "已退款" )]
    Refunded = 10,
    /// <summary>
    /// 已退货
    /// </summary>
    [Description( "已退货" )]
    Returned = 11,
    /// <summary>
    /// 失败
    /// </summary>
    [Description( "失败" )]
    Failed = 12,
    /// <summary>
    /// 已过期
    /// </summary>
    [Description( "已过期" )]
    Expired = 13,
    /// <summary>
    /// 挂起
    /// </summary>
    [Description( "挂起" )]
    OnHold = 14,
    /// <summary>
    /// 处理中
    /// </summary>
    [Description( "处理中" )]
    Processing = 15,
    /// <summary>
    /// 待支付
    /// </summary>
    [Description( "待支付" )]
    AwaitingPayment = 16,
    /// <summary>
    /// 待发货
    /// </summary>
    [Description( "待发货" )]
    AwaitingShipment = 17,
    /// <summary>
    /// 部分退款
    /// </summary>
    [Description( "部分退款" )]
    PartiallyRefunded = 18,
    /// <summary>
    /// 争议中
    /// </summary>
    [Description( "争议中" )]
    Disputed = 19,
    /// <summary>
    /// 已关闭
    /// </summary>
    [Description( "已关闭" )]
    Closed = 20
}
