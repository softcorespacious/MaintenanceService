using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MaintenanceService.Configuration;
using MaintenanceService.Constants;
using MaintenanceService.DTOs.Hardware;
using MaintenanceService.Models;
using MaintenanceService.Services.Interfaces;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;

namespace MaintenanceService.Services;

/// <summary>
/// MongoDB-backed hardware inventory service.
/// </summary>
public sealed class HardwareInventoryService : IHardwareInventoryService
{
    private readonly IMongoCollection<HardwareItem> _hardwareCollection;
    private readonly MaintenanceSettings _settings;

    public HardwareInventoryService(IMongoDatabase database, IOptions<MaintenanceSettings> options)
    {
        _settings = options.Value;
        _hardwareCollection = database.GetCollection<HardwareItem>(_settings.HardwareCollectionName);
    }

    /// <inheritdoc />
    public async Task<List<HardwareResponseDto>> GetAllAsync(
        string? labName,
        string? equipmentId,
        string? condition,
        string? equipmentType,
        CancellationToken cancellationToken = default)
    {
        var filter = Builders<HardwareItem>.Filter.Eq(x => x.IsDeleted, false);

        if (!string.IsNullOrWhiteSpace(labName))
        {
            filter &= Builders<HardwareItem>.Filter.Eq(x => x.LabName, labName);
        }

        if (!string.IsNullOrWhiteSpace(equipmentId))
        {
            filter &= Builders<HardwareItem>.Filter.Eq(x => x.EquipmentId, equipmentId);
        }

        if (!string.IsNullOrWhiteSpace(condition))
        {
            filter &= Builders<HardwareItem>.Filter.Eq(x => x.Condition, condition);
        }

        if (!string.IsNullOrWhiteSpace(equipmentType))
        {
            filter &= Builders<HardwareItem>.Filter.Eq(x => x.EquipmentType, equipmentType);
        }

        var items = await _hardwareCollection.Find(filter).ToListAsync(cancellationToken);

        return items
            .Select(x => HardwareResponseDto.FromModel(x, _settings.ExpiryAlertThresholdDays))
            .ToList();
    }

    /// <inheritdoc />
    public async Task<HardwareResponseDto?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(id, out _))
        {
            return null;
        }

        var filter = Builders<HardwareItem>.Filter.Eq(x => x.Id, id)
            & Builders<HardwareItem>.Filter.Eq(x => x.IsDeleted, false);

        var item = await _hardwareCollection.Find(filter).FirstOrDefaultAsync(cancellationToken);
        return item is null
            ? null
            : HardwareResponseDto.FromModel(item, _settings.ExpiryAlertThresholdDays);
    }

    /// <inheritdoc />
    public async Task<HardwareResponseDto> CreateAsync(CreateHardwareDto dto, string userId, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;

        var item = new HardwareItem
        {
            EquipmentId = dto.EquipmentId,
            EquipmentType = dto.EquipmentType,
            LabName = dto.LabName,
            Brand = dto.Brand,
            PurchaseDate = dto.PurchaseDate.ToUniversalTime(),
            WarrantyExpiry = dto.WarrantyExpiry.ToUniversalTime(),
            Condition = dto.Condition,
            UserId = userId,
            AddedBy = userId,
            CreatedAt = now,
            UpdatedAt = now,
            IsDeleted = false,
        };

        await _hardwareCollection.InsertOneAsync(item, cancellationToken: cancellationToken);
        return HardwareResponseDto.FromModel(item, _settings.ExpiryAlertThresholdDays);
    }

    /// <inheritdoc />
    public async Task<HardwareResponseDto?> UpdateAsync(string id, UpdateHardwareDto dto, CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(id, out _))
        {
            return null;
        }

        var filter = Builders<HardwareItem>.Filter.Eq(x => x.Id, id)
            & Builders<HardwareItem>.Filter.Eq(x => x.IsDeleted, false);

        var updates = new List<UpdateDefinition<HardwareItem>>();

        if (!string.IsNullOrWhiteSpace(dto.EquipmentId))
        {
            updates.Add(Builders<HardwareItem>.Update.Set(x => x.EquipmentId, dto.EquipmentId));
        }

        if (!string.IsNullOrWhiteSpace(dto.EquipmentType))
        {
            updates.Add(Builders<HardwareItem>.Update.Set(x => x.EquipmentType, dto.EquipmentType));
        }

        if (!string.IsNullOrWhiteSpace(dto.LabName))
        {
            updates.Add(Builders<HardwareItem>.Update.Set(x => x.LabName, dto.LabName));
        }

        if (dto.Brand is not null)
        {
            updates.Add(Builders<HardwareItem>.Update.Set(x => x.Brand, dto.Brand));
        }

        if (dto.PurchaseDate.HasValue)
        {
            updates.Add(Builders<HardwareItem>.Update.Set(x => x.PurchaseDate, dto.PurchaseDate.Value.ToUniversalTime()));
        }

        if (dto.WarrantyExpiry.HasValue)
        {
            updates.Add(Builders<HardwareItem>.Update.Set(x => x.WarrantyExpiry, dto.WarrantyExpiry.Value.ToUniversalTime()));
        }

        if (!string.IsNullOrWhiteSpace(dto.Condition))
        {
            updates.Add(Builders<HardwareItem>.Update.Set(x => x.Condition, dto.Condition));
        }

        updates.Add(Builders<HardwareItem>.Update.Set(x => x.UpdatedAt, DateTime.UtcNow));

        var update = Builders<HardwareItem>.Update.Combine(updates);
        var options = new FindOneAndUpdateOptions<HardwareItem>
        {
            ReturnDocument = ReturnDocument.After,
        };

        var updated = await _hardwareCollection.FindOneAndUpdateAsync(filter, update, options, cancellationToken);
        return updated is null
            ? null
            : HardwareResponseDto.FromModel(updated, _settings.ExpiryAlertThresholdDays);
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(id, out _))
        {
            return false;
        }

        var filter = Builders<HardwareItem>.Filter.Eq(x => x.Id, id)
            & Builders<HardwareItem>.Filter.Eq(x => x.IsDeleted, false);

        var update = Builders<HardwareItem>.Update
            .Set(x => x.IsDeleted, true)
            .Set(x => x.UpdatedAt, DateTime.UtcNow);

        var result = await _hardwareCollection.UpdateOneAsync(filter, update, cancellationToken: cancellationToken);
        return result.ModifiedCount > 0;
    }

    /// <inheritdoc />
    public async Task<HardwareResponseDto?> UpdateConditionAsync(string id, string condition, CancellationToken cancellationToken = default)
    {
        if (!MaintenanceConstants.Condition.All.Contains(condition))
        {
            return null;
        }

        if (!ObjectId.TryParse(id, out _))
        {
            return null;
        }

        var filter = Builders<HardwareItem>.Filter.Eq(x => x.Id, id)
            & Builders<HardwareItem>.Filter.Eq(x => x.IsDeleted, false);

        var update = Builders<HardwareItem>.Update
            .Set(x => x.Condition, condition)
            .Set(x => x.UpdatedAt, DateTime.UtcNow);

        var options = new FindOneAndUpdateOptions<HardwareItem>
        {
            ReturnDocument = ReturnDocument.After,
        };

        var updated = await _hardwareCollection.FindOneAndUpdateAsync(filter, update, options, cancellationToken);
        return updated is null
            ? null
            : HardwareResponseDto.FromModel(updated, _settings.ExpiryAlertThresholdDays);
    }

    /// <inheritdoc />
    public async Task<List<HardwareItem>> GetExpiringSoonAsync(int thresholdDays, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var upper = now.AddDays(thresholdDays);

        var filter = Builders<HardwareItem>.Filter.Eq(x => x.IsDeleted, false)
            & Builders<HardwareItem>.Filter.Gte(x => x.WarrantyExpiry, now)
            & Builders<HardwareItem>.Filter.Lte(x => x.WarrantyExpiry, upper);

        return await _hardwareCollection.Find(filter).ToListAsync(cancellationToken);
    }
}

