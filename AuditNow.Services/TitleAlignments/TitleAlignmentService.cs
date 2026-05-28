using AuditNow.Core;
using AuditNow.Core.Common;
using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.TitleAlignments;
using AuditNow.Data;

using Microsoft.EntityFrameworkCore;

namespace AuditNow.Services.TitleAlignments;

public class TitleAlignmentService
{
	private readonly AuditNowDbContext mDbContext;

	public TitleAlignmentService(AuditNowDbContext dbContext)
	{
		mDbContext = dbContext;
	}

	public async Task<IList<TitleAlignmentResponse>> GetAllAsync(bool includeInactive = true)
	{
		var query = mDbContext.Set<Alignment>().AsQueryable();
		if (!includeInactive)
			query = query.Where(x => x.Active == true);

		var items = await query.OrderBy(x => x.AlignmentID).ToListAsync();
		return items.Select(MapToResponse).ToList();
	}

	public async Task<IPagedList<TitleAlignmentResponse>> GetPagedAsync(int pageIndex, int pageSize, bool includeInactive)
	{
		var query = mDbContext.Set<Alignment>().AsQueryable();
		if (!includeInactive)
			query = query.Where(x => x.Active == true);

		var total = await query.CountAsync();
		var items = await query
			.OrderBy(x => x.AlignmentID)
			.Skip(pageIndex * pageSize)
			.Take(pageSize)
			.ToListAsync();

		return new PagedList<TitleAlignmentResponse>(items.Select(MapToResponse).ToList(), pageIndex, pageSize, total);
	}

	public async Task<TitleAlignmentResponse?> GetByIdAsync(int id)
	{
		var item = await mDbContext.Set<Alignment>().FirstOrDefaultAsync(x => x.AlignmentID == id);
		return item == null ? null : MapToResponse(item);
	}

	public async Task<Result<int>> CreateAsync(CreateTitleAlignmentRequest request)
	{
		var entity = new Alignment
		{
			AlignmentText = request.Name?.Trim(),
			Active = request.Active
		};

		mDbContext.Set<Alignment>().Add(entity);
		await mDbContext.SaveChangesAsync();

		return Result<int>.Success(entity.AlignmentID, "TitleAlignment created successfully.");
	}

	public async Task<Result<int>> UpdateAsync(int id, UpdateTitleAlignmentRequest request)
	{
		var existing = await mDbContext.Set<Alignment>().FirstOrDefaultAsync(x => x.AlignmentID == id);
		if (existing == null)
			return Result<int>.Failure($"TitleAlignment with ID {id} was not found.", ErrorCodes.NotFound);

		existing.AlignmentText = request.Name?.Trim();
		existing.Active = request.Active;
		await mDbContext.SaveChangesAsync();

		return Result<int>.Success(id, "TitleAlignment updated successfully.");
	}

	public async Task<Result<int>> DeleteAsync(int id)
	{
		var existing = await mDbContext.Set<Alignment>().FirstOrDefaultAsync(x => x.AlignmentID == id);
		if (existing == null)
			return Result<int>.Failure($"TitleAlignment with ID {id} was not found.", ErrorCodes.NotFound);

		existing.Active = false;
		await mDbContext.SaveChangesAsync();

		return Result<int>.Success(id, "TitleAlignment deleted successfully.");
	}

	private static TitleAlignmentResponse MapToResponse(Alignment entity)
	{
		return new TitleAlignmentResponse
		{
			Id = entity.AlignmentID,
			Name = entity.AlignmentText,
			Description = null,
			Active = entity.Active ?? true,
			LastUpdated = null,
			UpdatedBy = null
		};
	}
}
