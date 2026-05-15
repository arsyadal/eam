using EAM.Core.Entities;

namespace EAM.Core.Interfaces;

public interface IAssetRepository
{
    Task<IEnumerable<Asset>> GetAllAsync();
    Task<Asset?> GetByIdAsync(int id);
    Task<int> CreateAsync(Asset asset);
    Task<bool> UpdateAsync(Asset asset);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<Asset>> GetDueMaintenanceAsync();
    Task<IEnumerable<Asset>> GetByStatusAsync(string status);
}
