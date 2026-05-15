using EAM.Core.Interfaces;
using Quartz;

namespace EAM.Web.Services;

[DisallowConcurrentExecution]
public class MaintenanceReminderJob : IJob
{
    private readonly IAssetRepository _assetRepo;
    private readonly ILogger<MaintenanceReminderJob> _logger;

    public MaintenanceReminderJob(IAssetRepository assetRepo, ILogger<MaintenanceReminderJob> logger)
    {
        _assetRepo = assetRepo;
        _logger = logger;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        var dueAssets = await _assetRepo.GetDueMaintenanceAsync();
        var assetList = dueAssets.ToList();

        if (assetList.Count == 0)
        {
            _logger.LogInformation("No assets due for maintenance today.");
            return;
        }

        foreach (var asset in assetList)
        {
            _logger.LogWarning("MAINTENANCE DUE: Asset {Code} - {Name} (Next: {Date})",
                asset.AssetCode, asset.Name, asset.NextMaintenance);
        }
    }
}
