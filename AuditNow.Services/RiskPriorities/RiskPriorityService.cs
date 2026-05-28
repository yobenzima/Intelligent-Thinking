using AuditNow.Core;
using AuditNow.Core.Common;
using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.RiskPrioritys;

namespace AuditNow.Services.RiskPriorities;

public class RiskPriorityService
{
	private readonly IEntityService<RiskPriorityType> mRiskPriorityTypeService;

	public RiskPriorityService(IEntityService<RiskPriorityType> riskPriorityTypeService)
	{
		mRiskPriorityTypeService = riskPriorityTypeService;
	}

	public async Task<IList<RiskPriorityResponse>> GetAllAsync(bool includeInactive = true)
	{
		var records = await mRiskPriorityTypeService.GetAllAsync();
		var filtered = includeInactive ? records : records.Where(x => x.Active).ToList();
		return filtered.Select(MapToResponse).ToList();
	}

	public async Task<IPagedList<RiskPriorityResponse>> GetPagedAsync(int pageIndex, int pageSize, bool includeInactive)
	{
		var paged = await mRiskPriorityTypeService.GetPagedAsync(pageIndex, pageSize, showHidden: includeInactive);
		var items = paged.Select(MapToResponse).ToList();
		return new PagedList<RiskPriorityResponse>(items, pageIndex, pageSize, paged.TotalCount);
	}

	public async Task<RiskPriorityResponse?> GetByIdAsync(int id)
	{
		var entity = await mRiskPriorityTypeService.GetByIdAsync(id);
		return entity == null ? null : MapToResponse(entity);
	}

	public async Task<Result<int>> CreateAsync(CreateRiskPriorityRequest request, string? username)
	{
		var entity = new RiskPriorityType
		{
			RiskPriority = request.Name?.Trim(),
			Description = request.Description,
			Active = request.Active,
			UpdatedBy = string.IsNullOrWhiteSpace(username) ? "System" : username,
			LastUpdated = DateTime.UtcNow
		};

		return await mRiskPriorityTypeService.InsertAsync(entity);
	}

	public async Task<Result<int>> UpdateAsync(int id, UpdateRiskPriorityRequest request, string? username)
	{
		var existing = await mRiskPriorityTypeService.GetByIdAsync(id);
		if (existing == null)
			return Result<int>.Failure($"RiskPriority with ID {id} was not found.", ErrorCodes.NotFound);

		existing.RiskPriority = request.Name?.Trim();
		existing.Description = request.Description;
		existing.Active = request.Active;
		existing.LastUpdated = DateTime.UtcNow;
		if (!string.IsNullOrWhiteSpace(username))
			existing.UpdatedBy = username;

		return await mRiskPriorityTypeService.UpdateAsync(id, existing);
	}

	public async Task<Result<int>> DeleteAsync(int id)
	{
		var existing = await mRiskPriorityTypeService.GetByIdAsync(id);
		if (existing == null)
			return Result<int>.Failure($"RiskPriority with ID {id} was not found.", ErrorCodes.NotFound);

		return await mRiskPriorityTypeService.DeleteAsync(existing);
	}

	private static RiskPriorityResponse MapToResponse(RiskPriorityType entity)
	{
		return new RiskPriorityResponse
		{
			Id = entity.RiskPriorityTypeID,
			Name = entity.RiskPriority,
			Description = entity.Description,
			Active = entity.Active,
			LastUpdated = entity.LastUpdated,
			UpdatedBy = entity.UpdatedBy
		};
	}
}
