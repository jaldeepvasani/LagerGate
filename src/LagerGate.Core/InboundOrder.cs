namespace LagerGate.Core;

public enum InboundOrderStatus
{
    Expected,
    Arrived,
    PartiallyReceived,
    Completed,
    Discrepancy
}

public class InboundOrder
{
    public int Id { get; set; }
    public string AsnNumber { get; set; } = string.Empty;
    public string IdempotencyKey { get; set; } = string.Empty;
    public InboundOrderStatus Status { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public List<InboundOrderLine> Lines { get; set; } = [];
}

public class InboundOrderLine
{
    public int Id { get; set; }
    public int InboundOrderId { get; set; }
    public InboundOrder InboundOrder { get; set; } = null!;
    public int ItemId { get; set; }
    public Item Item { get; set; } = null!;
    public decimal ExpectedQty { get; set; }
    public decimal ReceivedQty { get; set; }
    public string LotNumber { get; set; } = string.Empty;
    public DateOnly? ExpiryDate { get; set; }
}
