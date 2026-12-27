namespace LagerGate.Core;

public enum BinZone
{
    Receiving,
    Bulk,
    Pick,
    Pack,
    Quarantine
}

public class Bin
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public BinZone Zone { get; set; }
    public decimal MaxWeightKg { get; set; }
    public bool IsActive { get; set; } = true;
}
