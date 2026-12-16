namespace Business;

public sealed class SparePart
{
    public string PartNumber { get; set; } = "";
    public string Name { get; set; } = "";
    public int Stock { get; set; }
    public int MinimumStock { get; set; }
    public string PrimarySupplier { get; set; } = "";
}

public sealed class StockChange
{
    public string PartNumber { get; set; } = "";
    public string PartName { get; set; } = "";
    public int QuantityChange { get; set; }
    public DateTime Date { get; set; }
    public string Employee { get; set; } = "";
    public string Type { get; set; } = "";
}
