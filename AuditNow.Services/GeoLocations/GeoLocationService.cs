using AuditNow.Core;
using AuditNow.Core.Common;
using AuditNow.Core.Events;
using AuditNow.Core.GuardClauses;
using AuditNow.Core.Models;
using AuditNow.Data;

using Microsoft.EntityFrameworkCore;

namespace AuditNow.Services.GeoLocations;

public class GeoLocationService : IEntityService<GeoLocation>
{
    #region Fields
    private readonly IEventPublisher mEventPublisher;
    private readonly AuditNowDbContext mDbContext;
    #endregion

    #region Ctor
    public GeoLocationService(
        IEventPublisher eventPublisher,
        AuditNowDbContext dbContext)
    {
        mEventPublisher = eventPublisher;
        mDbContext = dbContext;
    }
    #endregion

    #region Methods
    public Task<Result<int>> Delete(GeoLocation entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        var tExistingEntity = mDbContext.GeoLocation.Find(entity.LocationID);

        if (tExistingEntity == null)
            return Task.FromResult(Result<int>.Failure(
                $"GeoLocation with ID {entity.LocationID} does not exist.",
                ErrorCodes.NotFound));

        if (tExistingEntity.LocationID != entity.LocationID)
            return Task.FromResult(Result<int>.Failure(
                "Entity ID mismatch.",
                ErrorCodes.IDMismatch));

        tExistingEntity.Active = false;
        tExistingEntity.LastUpdated = DateTime.Now;
        int tRowsAffected = mDbContext.SaveChanges();

        return Task.FromResult(Result<int>.Success(tRowsAffected));
    }

    public async Task<Result<int>> DeleteAsync(GeoLocation entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        var tExistingEntity = await mDbContext.GeoLocation.FindAsync(entity.LocationID);

        if (tExistingEntity == null)
            return Result<int>.Failure(
                $"GeoLocation with ID {entity.LocationID} does not exist.",
                ErrorCodes.NotFound);

        if (tExistingEntity.LocationID != entity.LocationID)
            return Result<int>.Failure(
                "Entity ID mismatch.",
                ErrorCodes.IDMismatch);

        tExistingEntity.Active = false;
        tExistingEntity.LastUpdated = DateTime.Now;
        int tRowsAffected = await mDbContext.SaveChangesAsync();

        return Result<int>.Success(tRowsAffected);
    }

    public GeoLocation? GetById(int id)
    {
        Guard.Against.Null(id, nameof(id));

        var tGeoLocation = mDbContext.GeoLocation.Find(id);

        if (tGeoLocation is null)
            throw new KeyNotFoundException($"Entity with Id {id} not found.");

        return tGeoLocation;
    }

    public async Task<GeoLocation?> GetByIdAsync(int id)
    {
        Guard.Against.Null(id, nameof(id));

        var tGeoLocation = await mDbContext.GeoLocation.FindAsync(id);

        if (tGeoLocation is null)
            throw new KeyNotFoundException($"Entity with Id {id} not found.");

        return tGeoLocation;
    }

    public IList<GeoLocation> GetByIds(int[] ids)
    {
        Guard.Against.Null(ids, nameof(ids));

        List<GeoLocation> tGeoLocations = new();
        foreach (var tId in ids)
        {
            var tGeoLocation = mDbContext.GeoLocation.Find(tId);
            if (tGeoLocation is not null)
                tGeoLocations.Add(tGeoLocation);
        }

        return tGeoLocations;
    }

    public async Task<IList<GeoLocation>> GetAllAsync()
    {
        return await mDbContext.GeoLocation
            .OrderBy(gl => gl.LocationID)
            .ThenBy(gl => gl.Location)
            .ToListAsync();
    }

    public IList<GeoLocation> GetAll()
    {
        return mDbContext.GeoLocation
            .OrderBy(gl => gl.LocationID)
            .ThenBy(gl => gl.Location)
            .ToList();
    }

    public IPagedList<GeoLocation> GetPaged(int pageIndex = 0, int pageSize = int.MaxValue, bool showHidden = false)
    {
        IQueryable<GeoLocation> tQuery = mDbContext.GeoLocation;

        if (!showHidden)
            tQuery = tQuery.Where(gl => gl.Active);

        tQuery = tQuery
            .OrderBy(gl => gl.LocationID)
            .ThenBy(gl => gl.Location);

        var tTotal = tQuery.Count();
        var tItems = tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToList();

        return new PagedList<GeoLocation>(tItems, pageIndex, pageSize, tTotal);
    }

    public async Task<IPagedList<GeoLocation>> GetPagedAsync(int pageIndex = 0, int pageSize = int.MaxValue, bool showHidden = false)
    {
        IQueryable<GeoLocation> tQuery = mDbContext.GeoLocation;

        if (!showHidden)
            tQuery = tQuery.Where(gl => gl.Active);

        tQuery = tQuery
            .OrderBy(gl => gl.LocationID)
            .ThenBy(gl => gl.Location);

        var tTotal = await tQuery.CountAsync();
        var tItems = await tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedList<GeoLocation>(tItems, pageIndex, pageSize, tTotal);
    }

    public Task<Result<int>> Insert(GeoLocation entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        if (Exists(entity.Location, entity.ParentLocationID))
            return Task.FromResult(Result<int>.Failure(
                $"GeoLocation '{entity.Location}' already exists.",
                ErrorCodes.DuplicateName));

        entity.Active = true;
        entity.LastUpdated = DateTime.Now;
        entity.UpdatedBy = string.IsNullOrWhiteSpace(entity.UpdatedBy) ? "System" : entity.UpdatedBy;
        entity.ReplID = entity.ReplID == Guid.Empty ? Guid.NewGuid() : entity.ReplID;

        mDbContext.GeoLocation.Add(entity);
        mDbContext.SaveChanges();

        return Task.FromResult(Result<int>.Success(entity.LocationID));
    }

    public async Task<Result<int>> InsertAsync(GeoLocation entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        if (Exists(entity.Location, entity.ParentLocationID))
            return Result<int>.Failure(
                $"GeoLocation '{entity.Location}' already exists.",
                ErrorCodes.DuplicateName);

        entity.Active = true;
        entity.LastUpdated = DateTime.Now;
        entity.UpdatedBy = string.IsNullOrWhiteSpace(entity.UpdatedBy) ? "System" : entity.UpdatedBy;
        entity.ReplID = entity.ReplID == Guid.Empty ? Guid.NewGuid() : entity.ReplID;

        mDbContext.GeoLocation.Add(entity);
        await mDbContext.SaveChangesAsync();

        return Result<int>.Success(entity.LocationID);
    }

    public Task<Result<int>> Update(int id, GeoLocation entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        var tExistingEntity = mDbContext.GeoLocation.Find(id);

        if (tExistingEntity == null)
            return Task.FromResult(Result<int>.Failure(
                $"GeoLocation with ID {id} does not exist.",
                ErrorCodes.NotFound));

        if (id != entity.LocationID)
            return Task.FromResult(Result<int>.Failure(
                "Entity ID mismatch.",
                ErrorCodes.IDMismatch));

        if (Exists(entity.Location, entity.ParentLocationID, id))
            return Task.FromResult(Result<int>.Failure(
                $"GeoLocation '{entity.Location}' already exists.",
                ErrorCodes.DuplicateName));

        tExistingEntity.Location = entity.Location?.Trim() ?? string.Empty;
        tExistingEntity.ParentLocationID = entity.ParentLocationID;
        tExistingEntity.Active = entity.Active;
        tExistingEntity.UpdatedBy = string.IsNullOrWhiteSpace(entity.UpdatedBy)
            ? tExistingEntity.UpdatedBy
            : entity.UpdatedBy;
        tExistingEntity.LastUpdated = DateTime.Now;

        int tRowsAffected = mDbContext.SaveChanges();
        return Task.FromResult(Result<int>.Success(tRowsAffected));
    }

    public async Task<Result<int>> UpdateAsync(int id, GeoLocation entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        var tExistingEntity = await mDbContext.GeoLocation.FindAsync(id);

        if (tExistingEntity == null)
            return Result<int>.Failure(
                $"GeoLocation with ID {id} does not exist.",
                ErrorCodes.NotFound);

        if (id != entity.LocationID)
            return Result<int>.Failure(
                "Entity ID mismatch.",
                ErrorCodes.IDMismatch);

        if (Exists(entity.Location, entity.ParentLocationID, id))
            return Result<int>.Failure(
                $"GeoLocation '{entity.Location}' already exists.",
                ErrorCodes.DuplicateName);

        tExistingEntity.Location = entity.Location?.Trim() ?? string.Empty;
        tExistingEntity.ParentLocationID = entity.ParentLocationID;
        tExistingEntity.Active = entity.Active;
        tExistingEntity.UpdatedBy = string.IsNullOrWhiteSpace(entity.UpdatedBy)
            ? tExistingEntity.UpdatedBy
            : entity.UpdatedBy;
        tExistingEntity.LastUpdated = DateTime.Now;

        int tRowsAffected = await mDbContext.SaveChangesAsync();
        return Result<int>.Success(tRowsAffected);
    }

    private bool Exists(string location, int? parentLocationId, int excludingId = 0)
    {
        if (string.IsNullOrWhiteSpace(location))
            return false;

        var tNormalizedLocation = location.Trim();

        return mDbContext.GeoLocation.Any(gl =>
            gl.Location.Trim() == tNormalizedLocation
            && gl.ParentLocationID == parentLocationId
            && gl.LocationID != excludingId);
    }
    #endregion
}
