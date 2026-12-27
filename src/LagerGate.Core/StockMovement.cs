namespace LagerGate.Core;

public enum MovementType
{
    GoodsReceipt,
    Putaway,
    Pick,
    ShortPick,
    DamageHold,
    Shipment,
    Adjustment
}

public class StockMovement
{
    public int Id { get; init; }
    public MovementType MovementType { get; init; }
    public int ItemId { get; init; }
    public Item Item { get; init; } = null!;
    public int? FromBinId { get; init; }
    public Bin? FromBin { get; init; }
    public int? ToBinId { get; init; }
    public Bin? ToBin { get; init; }
    public string LotNumber { get; init; } = string.Empty;
    public decimal Quantity { get; init; }
    public string ReferenceDoc { get; init; } = string.Empty;
    public string StationId { get; init; } = string.Empty;
    public string ReasonCode { get; init; } = string.Empty;
    public DateTime CreatedAtUtc { get; init; }
}
