namespace EAM.Core.Interfaces;

public interface IDepreciationService
{
    decimal CalculateBookValue(decimal purchasePrice, decimal residualValuePercent, int usefulLifeYears, DateOnly purchaseDate, DateOnly asOfDate);
    decimal CalculateAnnualDepreciation(decimal purchasePrice, decimal residualValuePercent, int usefulLifeYears);
}
