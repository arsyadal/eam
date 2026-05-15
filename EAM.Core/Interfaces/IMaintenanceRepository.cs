using EAM.Core.Entities;

namespace EAM.Core.Interfaces;

public interface IMaintenanceRepository
{
    Task<IEnumerable<MaintenanceLog>> GetByAssetIdAsync(int assetId);
    Task<int> CreateAsync(MaintenanceLog log);
    Task<IEnumerable<MaintenanceLog>> GetUpcomingAsync(int daysAhead);
}
