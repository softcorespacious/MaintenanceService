using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MaintenanceService.Configuration;
using MaintenanceService.Constants;
using MaintenanceService.DTOs.Software;
using MaintenanceService.Models;
using MaintenanceService.Services.Interfaces;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;

namespace MaintenanceService.Services;

/// <summary>
/// MongoDB-backed software inventory service.
/// </summary>
public sealed class SoftwareInventoryService : ISoftwareInventoryService
{
    private readonly IMongoCollection<SoftwareItem> _softwareCollection;
    private readonly MaintenanceSettings _settings;

    public SoftwareInventoryService(IMongoDatabase database, IOptions<MaintenanceSettings> options)
    {
        _settings = options.Value;
        _softwareCollection = database.GetCollection<SoftwareItem>(_settings.SoftwareCollectionName);
    }

    /// <inheritdoc />
    public async Task<List<SoftwareResponseDto>> GetAllAsync(string? labName, string? softwareName, CancellationToken cancellationToken = default)
    {
        var filter = Builders<SoftwareItem>.Filter.Eq(x => x.IsDeleted, false);

        if (!string.IsNullOrWhiteSpace(labName))
        {
            filter &= Builders<SoftwareItem>.Filter.Eq(x => x.LabName, labName);
        }

        if (!string.IsNullOrWhiteSpace(softwareName))
        {
            filter &= Builders<SoftwareItem>.Filter.Regex(x => x.SoftwareName, new BsonRegularExpression(softwareName, "i"));
        }

        var items = await _softwareCollection.Find(filter).ToListAsync(cancellationToken);

        return items
            .Select(x => SoftwareResponseDto.FromModel(x, _settings.ExpiryAlertThresholdDays))
            .ToList();
    }

    /// <inheritdoc />
    public async Task<SoftwareResponseDto?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(id, out _))
        {
            return null;
        }

        var filter = Builders<SoftwareItem>.Filter.Eq(x => x.Id, id)
            & Builders<SoftwareItem>.Filter.Eq(x => x.IsDeleted, false);

        var item = await _softwareCollection.Find(filter).FirstOrDefaultAsync(cancellationToken);
        return item is null
            ? null
            : SoftwareResponseDto.FromModel(item, _settings.ExpiryAlertThresholdDays);
    }

    /// <inheritdoc />
    public async Task<SoftwareResponseDto> CreateAsync(CreateSoftwareDto dto, string userId, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;

        var item = new SoftwareItem
        {
            SoftwareName = dto.SoftwareName,
            LabName = dto.LabName,
            Version = dto.Version,
            LicenseKey = dto.LicenseKey,
            InstallationDate = dto.InstallationDate.ToUniversalTime(),
            ExpiryDate = dto.ExpiryDate.ToUniversalTime(),
            UserId = userId,
            InstalledBy = userId,
            CreatedAt = now,
            UpdatedAt = now,
            IsDeleted = false,
        };

        await _softwareCollection.InsertOneAsync(item, cancellationToken: cancellationToken);
        return SoftwareResponseDto.FromModel(item, _settings.ExpiryAlertThresholdDays);
    }

    /// <inheritdoc />
    public async Task<SoftwareResponseDto?> UpdateAsync(string id, UpdateSoftwareDto dto, CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(id, out _))
        {
            return null;
        }

        var filter = Builders<SoftwareItem>.Filter.Eq(x => x.Id, id)
            & Builders<SoftwareItem>.Filter.Eq(x => x.IsDeleted, false);

        var updates = new List<UpdateDefinition<SoftwareItem>>();

        if (!string.IsNullOrWhiteSpace(dto.SoftwareName))
        {
            updates.Add(Builders<SoftwareItem>.Update.Set(x => x.SoftwareName, dto.SoftwareName));
        }

        if (!string.IsNullOrWhiteSpace(dto.LabName))
        {
            updates.Add(Builders<SoftwareItem>.Update.Set(x => x.LabName, dto.LabName));
        }

        if (dto.Version is not null)
        {
            updates.Add(Builders<SoftwareItem>.Update.Set(x => x.Version, dto.Version));
        }

        if (dto.LicenseKey is not null)
        {
            updates.Add(Builders<SoftwareItem>.Update.Set(x => x.LicenseKey, dto.LicenseKey));
        }

        if (dto.InstallationDate.HasValue)
        {
            updates.Add(Builders<SoftwareItem>.Update.Set(x => x.InstallationDate, dto.InstallationDate.Value.ToUniversalTime()));
        }

        if (dto.ExpiryDate.HasValue)
        {
            updates.Add(Builders<SoftwareItem>.Update.Set(x => x.ExpiryDate, dto.ExpiryDate.Value.ToUniversalTime()));
        }

        updates.Add(Builders<SoftwareItem>.Update.Set(x => x.UpdatedAt, DateTime.UtcNow));

        var update = Builders<SoftwareItem>.Update.Combine(updates);
        var options = new FindOneAndUpdateOptions<SoftwareItem>
        {
            ReturnDocument = ReturnDocument.After,
        };

        var updated = await _softwareCollection.FindOneAndUpdateAsync(filter, update, options, cancellationToken);
        return updated is null
            ? null
            : SoftwareResponseDto.FromModel(updated, _settings.ExpiryAlertThresholdDays);
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(id, out _))
        {
            return false;
        }

        var filter = Builders<SoftwareItem>.Filter.Eq(x => x.Id, id)
            & Builders<SoftwareItem>.Filter.Eq(x => x.IsDeleted, false);

        var update = Builders<SoftwareItem>.Update
            .Set(x => x.IsDeleted, true)
            .Set(x => x.UpdatedAt, DateTime.UtcNow);

        var result = await _softwareCollection.UpdateOneAsync(filter, update, cancellationToken: cancellationToken);
        return result.ModifiedCount > 0;
    }

    /// <inheritdoc />
    public async Task<List<SoftwareItem>> GetExpiringSoonAsync(int thresholdDays, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var upper = now.AddDays(thresholdDays);

        var filter = Builders<SoftwareItem>.Filter.Eq(x => x.IsDeleted, false)
            & Builders<SoftwareItem>.Filter.Gte(x => x.ExpiryDate, now)
            & Builders<SoftwareItem>.Filter.Lte(x => x.ExpiryDate, upper);

        return await _softwareCollection.Find(filter).ToListAsync(cancellationToken);
    }

}

