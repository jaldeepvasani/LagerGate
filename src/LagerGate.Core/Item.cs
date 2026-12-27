namespace LagerGate.Core;

public class Item
{
    public int Id { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal WeightKg { get; set; }
    public bool RequiresLotExpiry { get; set; }
}
