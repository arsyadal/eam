namespace EAM.Core.Entities;

public class MaintenanceLog
{
    public int Id { get; set; }
    public int AssetId { get; set; }
    public DateOnly ServiceDate { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Cost { get; set; }
    public string PerformedBy { get; set; } = string.Empty;
    public DateOnly? NextServiceDate { get; set; }

    public Asset? Asset { get; set; }
}
