using Dapper;
using EAM.Core.Entities;
using EAM.Core.Interfaces;
using EAM.Infrastructure.Data;

namespace EAM.Infrastructure.Repositories;

public class AssetRepository : IAssetRepository
{
    private readonly DapperContext _context;

    public AssetRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Asset>> GetAllAsync()
    {
        using var db = _context.CreateConnection();
        var lookup = new Dictionary<int, Asset>();
        await db.QueryAsync<Asset, Category, Asset>(
            SqlQueries.Assets.GetAll,
            (asset, category) =>
            {
                if (!lookup.TryGetValue(asset.Id, out var existing))
                    lookup.Add(asset.Id, existing = asset);
                existing.Category = category;
                return existing;
            },
            splitOn: "Id");
        return lookup.Values;
    }

    public async Task<Asset?> GetByIdAsync(int id)
    {
        using var db = _context.CreateConnection();
        var result = await db.QueryAsync<Asset, Category, Asset>(
            SqlQueries.Assets.GetById,
            (asset, category) =>
            {
                asset.Category = category;
                return asset;
            },
            new { Id = id },
            splitOn: "Id");
        return result.FirstOrDefault();
    }

    public async Task<int> CreateAsync(Asset asset)
    {
        using var db = _context.CreateConnection();
        return await db.QuerySingleAsync<int>(SqlQueries.Assets.Create, new
        {
            asset.CategoryId,
            asset.AssetCode,
            asset.Name,
            asset.SerialNumber,
            asset.PurchaseDate,
            asset.PurchasePrice,
            asset.Location,
            asset.Status,
            asset.QRCodeUrl,
            asset.NextMaintenance,
            CreatedAt = DateTime.UtcNow
        });
    }

    public async Task<bool> UpdateAsync(Asset asset)
    {
        using var db = _context.CreateConnection();
        var rows = await db.ExecuteAsync(SqlQueries.Assets.Update, new
        {
            asset.Id,
            asset.CategoryId,
            asset.AssetCode,
            asset.Name,
            asset.SerialNumber,
            asset.PurchaseDate,
            asset.PurchasePrice,
            asset.Location,
            asset.Status,
            asset.QRCodeUrl,
            asset.NextMaintenance,
            UpdatedAt = DateTime.UtcNow
        });
        return rows > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var db = _context.CreateConnection();
        var rows = await db.ExecuteAsync(SqlQueries.Assets.Delete, new { Id = id });
        return rows > 0;
    }

    public async Task<IEnumerable<Asset>> GetDueMaintenanceAsync()
    {
        using var db = _context.CreateConnection();
        return await db.QueryAsync<Asset, Category, Asset>(
            SqlQueries.Assets.GetDueMaintenance,
            (asset, category) =>
            {
                asset.Category = category;
                return asset;
            },
            new { Today = DateOnly.FromDateTime(DateTime.UtcNow) },
            splitOn: "Id");
    }

    public async Task<IEnumerable<Asset>> GetByStatusAsync(string status)
    {
        using var db = _context.CreateConnection();
        return await db.QueryAsync<Asset, Category, Asset>(
            SqlQueries.Assets.GetByStatus,
            (asset, category) =>
            {
                asset.Category = category;
                return asset;
            },
            new { Status = status },
            splitOn: "Id");
    }
}
