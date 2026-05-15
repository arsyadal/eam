using EAM.Core.Interfaces;

namespace EAM.Core.Services;

public class DepreciationService : IDepreciationService
{
    public decimal CalculateAnnualDepreciation(decimal purchasePrice, decimal residualValuePercent, int usefulLifeYears)
    {
        var residualValue = purchasePrice * (residualValuePercent / 100m);
        return (purchasePrice - residualValue) / usefulLifeYears;
    }

    public decimal CalculateBookValue(decimal purchasePrice, decimal residualValuePercent, int usefulLifeYears, DateOnly purchaseDate, DateOnly asOfDate)
    {
        if (usefulLifeYears <= 0) return purchasePrice;

        var residualValue = purchasePrice * (residualValuePercent / 100m);
        var depreciableAmount = purchasePrice - residualValue;

        var monthsElapsed = ((asOfDate.Year - purchaseDate.Year) * 12) + (asOfDate.Month - purchaseDate.Month);
        if (monthsElapsed < 0) return purchasePrice;

        var totalMonths = usefulLifeYears * 12;
        var monthsDepreciated = Math.Min(monthsElapsed, totalMonths);

        var accumulatedDepreciation = (depreciableAmount / totalMonths) * monthsDepreciated;
        var bookValue = purchasePrice - accumulatedDepreciation;

        return Math.Max(bookValue, residualValue);
    }
}
