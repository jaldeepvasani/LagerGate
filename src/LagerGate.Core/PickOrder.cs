namespace LagerGate.Core;

public enum PickOrderStatus
{
    Created,
    Allocated,
    Picking,
    Packed,
    Shipped,
    ShortPicked
}

public class PickOrder
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string IdempotencyKey { get; set; } = string.Empty;
    public PickOrderStatus Status { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public List<PickOrderLine> Lines { get; set; } = [];
}

public class PickOrderLine
{
    public int Id { get; set; }
    public int PickOrderId { get; set; }
    public PickOrder PickOrder { get; set; } = null!;
    public int ItemId { get; set; }
    public Item Item { get; set; } = null!;
    public decimal RequestedQty { get; set; }
    public decimal PickedQty { get; set; }
    public string LotNumber { get; set; } = string.Empty;
}
