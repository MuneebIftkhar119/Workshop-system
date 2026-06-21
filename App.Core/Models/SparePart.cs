namespace App.Core.Models;

public class SparePart
{
    public string PartId { get; set; } = string.Empty;
    public string PartName { get; set; } = string.Empty;
    public string PartNumber { get; set; } = string.Empty;
    public int QuantityInStock { get; set; }
    public int LowStockThreshold { get; set; } = 5;
    public decimal UnitPrice { get; set; }

    public bool IsLowStock => QuantityInStock <= LowStockThreshold;
}
