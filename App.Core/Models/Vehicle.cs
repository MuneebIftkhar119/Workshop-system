namespace App.Core.Models;

public class Vehicle
{
    public string VehicleId { get; set; } = string.Empty;
    public string CustomerId { get; set; } = string.Empty;
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }
    public string LicensePlate { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;

    // Display-only, populated by joins in the service layer (not stored in DB)
    public string CustomerName { get; set; } = string.Empty;
}
