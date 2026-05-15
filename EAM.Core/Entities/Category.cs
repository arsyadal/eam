namespace EAM.Core.Entities;

public class Category
{
    public int Id { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public int UsefulLifeYears { get; set; }
    public decimal ResidualValuePercent { get; set; }
}
