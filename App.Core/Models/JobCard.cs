using App.Core.Enums;

namespace App.Core.Models;

public class JobCard
{
    public string JobCardId { get; set; } = string.Empty;
    public string VehicleId { get; set; } = string.Empty;
    public string TechnicianId { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public JobStatus Status { get; set; } = JobStatus.Received;
    public DateTime ReceivedAt { get; set; } = DateTime.Now;
    public DateTime? CompletedAt { get; set; }
    public decimal LabourCost { get; set; }

    // Display-only, populated by joins in the service layer (not stored in DB)
    public string VehiclePlate { get; set; } = string.Empty;
    public string TechnicianName { get; set; } = string.Empty;
}
