using Dapper;
using EAM.Core.Entities;
using EAM.Core.Interfaces;
using EAM.Infrastructure.Data;

namespace EAM.Infrastructure.Repositories;

public class MaintenanceRepository : IMaintenanceRepository
{
    private readonly DapperContext _context;

    public MaintenanceRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<MaintenanceLog>> GetByAssetIdAsync(int assetId)
    {
        using var db = _context.CreateConnection();
        return await db.QueryAsync<MaintenanceLog>(SqlQueries.Maintenance.GetByAssetId, new { AssetId = assetId });
    }

    public async Task<int> CreateAsync(MaintenanceLog log)
    {
        using var db = _context.CreateConnection();
        return await db.QuerySingleAsync<int>(SqlQueries.Maintenance.Create, log);
    }

    public async Task<IEnumerable<MaintenanceLog>> GetUpcomingAsync(int daysAhead)
    {
        using var db = _context.CreateConnection();
        return await db.QueryAsync<MaintenanceLog>(SqlQueries.Maintenance.GetUpcoming,
            new { UntilDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(daysAhead)) });
    }
}
