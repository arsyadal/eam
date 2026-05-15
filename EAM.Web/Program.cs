using EAM.Core.Interfaces;
using EAM.Core.Services;
using EAM.Infrastructure.Data;
using EAM.Infrastructure.Repositories;
using EAM.Web.Components;
using EAM.Web.Services;
using Quartz;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var connString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Host=localhost;Database=eam;Username=postgres;Password=postgres";

builder.Services.AddSingleton(new DapperContext(connString));
builder.Services.AddScoped<IAssetRepository, AssetRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IMaintenanceRepository, MaintenanceRepository>();
builder.Services.AddScoped<IDepreciationService, DepreciationService>();
builder.Services.AddScoped<QRCodeService>();
builder.Services.AddScoped<DashboardService>();

builder.Services.AddQuartz(q =>
{
    q.AddJob<MaintenanceReminderJob>(j => j.WithIdentity("MaintenanceReminderJob"));
    q.AddTrigger(t => t
        .ForJob("MaintenanceReminderJob")
        .WithSimpleSchedule(s => s
            .WithIntervalInHours(24)
            .RepeatForever())
        .StartAt(DateBuilder.TomorrowAt(8, 0, 0)));
});
builder.Services.AddQuartzHostedService(q => q.WaitForJobsToComplete = true);

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}

app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
