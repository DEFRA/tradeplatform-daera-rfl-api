// Copyright DEFRA (c). All rights reserved.
// Licensed under the Open Government Licence v3.0.

using Defra.Trade.Common.Api.Infrastructure;
using Defra.Trade.Common.AppConfig;
using Defra.Trade.Common.ExternalApi.ApimIdentity;
using Defra.Trade.Common.ExternalApi.Auditing;
using Defra.Trade.Common.Sql.Infrastructure;
using DEFRA.Trade.API.DAERA.RFL.Infrastructure;
using DEFRA.Trade.API.DAERA.RFL.Logic.Extensions;
using DEFRA.Trade.API.DAERA.RFL.Logic.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.ConfigureTradeAppConfiguration(opt =>
{
    opt.UseKeyVaultSecrets = true;
    opt.RefreshKeys.Add($"{ExtApiAppConfig.AppConfigSettingsName}:{ExtApiAppConfig.RefreshKey}");
    opt.Select<QueueOptions>("Queues:EhcoRfl:Update");
});

builder.Services.AddTradeApi(builder.Configuration);
builder.Services.AddTradeExternalApimIdentity(builder.Configuration);
builder.Services.AddTradeExternalAuditing(builder.Configuration);
builder.Services.AddTradeSql(builder.Configuration);
builder.Services.AddServiceRegistrations(builder.Configuration);

var app = builder.Build();

var logger = app.Services.GetRequiredService<ILogger<Program>>();
logger.LogStartup(
    app.Environment.EnvironmentName,
    app.Environment.ApplicationName,
    app.Environment.ContentRootPath);

app.UseRouting();
app.UseTradeExternalAuditing();
app.UseTradeApp(app.Environment);

await app.RunAsync();

/// <summary>
/// Partial Program class to enable integration test WebApplicationFactory access.
/// </summary>
public partial class Program;
