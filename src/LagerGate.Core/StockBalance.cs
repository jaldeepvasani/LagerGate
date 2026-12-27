namespace LagerGate.Core;

public class StockBalance
{
    public int Id { get; set; }
    public int BinId { get; set; }
    public Bin Bin { get; set; } = null!;
    public int ItemId { get; set; }
    public Item Item { get; set; } = null!;
    // Empty string represents non-lotted stock because SQLite treats NULLs as distinct in UNIQUE indexes.
    public string LotNumber { get; set; } = string.Empty;
    public DateOnly? ExpiryDate { get; set; }
    public decimal Quantity { get; private set; }
    // Application-managed concurrency token; SQLite has no auto-incrementing rowversion column.
    public long Version { get; private set; }

    public void AdjustQuantity(decimal delta)
    {
        var updated = Quantity + delta;
        if (updated < 0m)
        {
            throw new DomainException(
                "ERR-INV-001",
                $"Stock cannot go negative (binId={BinId}, itemId={ItemId}, lot='{LotNumber}', current={Quantity}, delta={delta}).");
        }

        Quantity = updated;
        Version++;
    }
}
