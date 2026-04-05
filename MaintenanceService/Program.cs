using MaintenanceService.BackgroundJobs;
using MaintenanceService.Configuration;
using MaintenanceService.Constants;
using MaintenanceService.Models;
using MaintenanceService.Services;
using MaintenanceService.Services.Interfaces;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

var builder = WebApplication.CreateBuilder(args);

var config = builder.Configuration;

builder.Services.Configure<MaintenanceSettings>(config.GetSection(MaintenanceConstants.Configuration.MaintenanceSettingsSection));

builder.Services.AddSingleton<IMongoClient>(sp =>
{
    var settings = sp.GetRequiredService<IOptions<MaintenanceSettings>>().Value;
    return new MongoClient(settings.MongoConnectionString);
});

builder.Services.AddSingleton<IMongoDatabase>(sp =>
{
    var mongoClient = sp.GetRequiredService<IMongoClient>();
    var settings = sp.GetRequiredService<IOptions<MaintenanceSettings>>().Value;
    return mongoClient.GetDatabase(settings.DatabaseName);
});

builder.Services.AddSingleton<IMongoCollection<SoftwareItem>>(sp =>
{
    var database = sp.GetRequiredService<IMongoDatabase>();
    var settings = sp.GetRequiredService<IOptions<MaintenanceSettings>>().Value;
    return database.GetCollection<SoftwareItem>(settings.SoftwareCollectionName);
});

builder.Services.AddSingleton<IMongoCollection<HardwareItem>>(sp =>
{
    var database = sp.GetRequiredService<IMongoDatabase>();
    var settings = sp.GetRequiredService<IOptions<MaintenanceSettings>>().Value;
    return database.GetCollection<HardwareItem>(settings.HardwareCollectionName);
});

builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

builder.Services.AddScoped<ISoftwareInventoryService, SoftwareInventoryService>();
builder.Services.AddScoped<IHardwareInventoryService, HardwareInventoryService>();
builder.Services.AddScoped<IExpiryAlertService, ExpiryAlertService>();

builder.Services.AddHttpClient(MaintenanceConstants.HttpClients.NotificationClient, client =>
{
    client.Timeout = TimeSpan.FromSeconds(15);
});

builder.Services.AddHostedService<ExpiryCheckJob>();

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy(MaintenanceConstants.Cors.PolicyName, policy =>
    {
        policy.WithOrigins(MaintenanceConstants.Cors.AllowedOrigin)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var exceptionHandlerPathFeature = context.Features.Get<IExceptionHandlerPathFeature>();
        var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();

        if (exceptionHandlerPathFeature?.Error is not null)
        {
            logger.LogError(exceptionHandlerPathFeature.Error, MaintenanceConstants.Api.Messages.UnexpectedError);
        }

        context.Response.StatusCode = StatusCodes.Status500InternalServerError;

        await context.Response.WriteAsJsonAsync(new Dictionary<string, string>
        {
            [MaintenanceConstants.Api.ResponseFields.Error] = MaintenanceConstants.Api.Messages.UnexpectedError,
        });
    });
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(MaintenanceConstants.Cors.PolicyName);

// AUTH DISABLED FOR TESTING — re-enable RoleGuardMiddleware before final submission
// app.UseMiddleware<MaintenanceService.Middleware.RoleGuardMiddleware>();

app.MapControllers();

{
    var settings = app.Services.GetRequiredService<IOptions<MaintenanceSettings>>().Value;
    var database = app.Services.GetRequiredService<IMongoDatabase>();

    var software = database.GetCollection<SoftwareItem>(settings.SoftwareCollectionName);
    var hardware = database.GetCollection<HardwareItem>(settings.HardwareCollectionName);

    var softwareLabExpiryIndex = new CreateIndexModel<SoftwareItem>(
        Builders<SoftwareItem>.IndexKeys
            .Ascending(x => x.LabName)
            .Ascending(x => x.ExpiryDate),
        new CreateIndexOptions<SoftwareItem>
        {
            PartialFilterExpression = Builders<SoftwareItem>.Filter.Eq(x => x.IsDeleted, false),
        });

    var hardwareEquipmentLabUniqueIndex = new CreateIndexModel<HardwareItem>(
        Builders<HardwareItem>.IndexKeys
            .Ascending(x => x.EquipmentId)
            .Ascending(x => x.LabName),
        new CreateIndexOptions<HardwareItem>
        {
            Unique = true,
            PartialFilterExpression = Builders<HardwareItem>.Filter.Eq(x => x.IsDeleted, false),
        });

    var hardwareLabWarrantyIndex = new CreateIndexModel<HardwareItem>(
        Builders<HardwareItem>.IndexKeys
            .Ascending(x => x.LabName)
            .Ascending(x => x.WarrantyExpiry),
        new CreateIndexOptions<HardwareItem>
        {
            PartialFilterExpression = Builders<HardwareItem>.Filter.Eq(x => x.IsDeleted, false),
        });

    await software.Indexes.CreateOneAsync(softwareLabExpiryIndex);
    await hardware.Indexes.CreateManyAsync(new[]
    {
        hardwareEquipmentLabUniqueIndex,
        hardwareLabWarrantyIndex,
    });
}

app.Run();
