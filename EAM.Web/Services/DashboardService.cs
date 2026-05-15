using Dapper;
using EAM.Infrastructure.Data;

namespace EAM.Web.Services;

public class DashboardService
{
    private readonly DapperContext _context;

    public DashboardService(DapperContext context)
    {
        _context = context;
    }

    public async Task<DashboardData> GetDashboardAsync()
    {
        using var db = _context.CreateConnection();

        var rows = await db.QueryAsync<StatusCount>(SqlQueries.Dashboard.AssetCountByStatus);
        var statusCounts = rows
            .Where(r => r.Status != null)
            .ToDictionary(r => r.Status!, r => (long)r.Count);

        var totalValue = await db.QuerySingleAsync<decimal>(SqlQueries.Dashboard.TotalValue);

        return new DashboardData
        {
            TotalAssets = statusCounts.Values.Sum(),
            ActiveCount = statusCounts.GetValueOrDefault("Active"),
            InRepairCount = statusCounts.GetValueOrDefault("InRepair"),
            DisposedCount = statusCounts.GetValueOrDefault("Disposed"),
            TotalValue = totalValue
        };
    }
}

public class StatusCount
{
    public string? Status { get; set; }
    public int Count { get; set; }
}

public class DashboardData
{
    public long TotalAssets { get; set; }
    public long ActiveCount { get; set; }
    public long InRepairCount { get; set; }
    public long DisposedCount { get; set; }
    public decimal TotalValue { get; set; }
}
