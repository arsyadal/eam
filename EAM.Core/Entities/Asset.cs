namespace EAM.Core.Entities;

public class Asset
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public string AssetCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? SerialNumber { get; set; }
    public DateOnly PurchaseDate { get; set; }
    public decimal PurchasePrice { get; set; }
    public string Location { get; set; } = string.Empty;
    public string Status { get; set; } = "Active";
    public string? QRCodeUrl { get; set; }
    public DateOnly? NextMaintenance { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public Category? Category { get; set; }
}
