using AuditNow.Core;
using AuditNow.Core.Common;
using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.Accounts;

namespace AuditNow.Services.Accounts;

public class AccountsService
{
	private readonly IEntityService<Account> mAccountService;

	public AccountsService(IEntityService<Account> accountService)
	{
		mAccountService = accountService;
	}

	public async Task<IList<AccountsResponse>> GetAllAsync(bool includeInactive = true)
	{
		var records = await mAccountService.GetAllAsync();
		var filtered = includeInactive ? records : records.Where(x => x.Active).ToList();
		return filtered.Select(MapToResponse).ToList();
	}

	public async Task<IPagedList<AccountsResponse>> GetPagedAsync(int pageIndex, int pageSize, bool includeInactive)
	{
		var paged = await mAccountService.GetPagedAsync(pageIndex, pageSize, showHidden: includeInactive);
		var items = paged.Select(MapToResponse).ToList();
		return new PagedList<AccountsResponse>(items, pageIndex, pageSize, paged.TotalCount);
	}

	public async Task<AccountsResponse?> GetByIdAsync(int id)
	{
		var entity = await mAccountService.GetByIdAsync(id);
		return entity == null ? null : MapToResponse(entity);
	}

	public async Task<Result<int>> CreateAsync(CreateAccountsRequest request, string? username)
	{
		var entity = new Account
		{
			AccountName = request.Name?.Trim() ?? string.Empty,
			Address1 = "N/A",
			Address2 = "N/A",
			Active = request.Active,
			UpdatedBy = string.IsNullOrWhiteSpace(username) ? "System" : username,
			LastUpdated = DateTime.UtcNow,
			ReplID = Guid.NewGuid()
		};

		return await mAccountService.InsertAsync(entity);
	}

	public async Task<Result<int>> UpdateAsync(int id, UpdateAccountsRequest request, string? username)
	{
		var existing = await mAccountService.GetByIdAsync(id);
		if (existing == null)
			return Result<int>.Failure($"Accounts with ID {id} was not found.", ErrorCodes.NotFound);

		existing.AccountName = request.Name?.Trim() ?? existing.AccountName;
		existing.Active = request.Active;
		existing.LastUpdated = DateTime.UtcNow;
		if (!string.IsNullOrWhiteSpace(username))
			existing.UpdatedBy = username;

		return await mAccountService.UpdateAsync(id, existing);
	}

	public async Task<Result<int>> DeleteAsync(int id)
	{
		var existing = await mAccountService.GetByIdAsync(id);
		if (existing == null)
			return Result<int>.Failure($"Accounts with ID {id} was not found.", ErrorCodes.NotFound);

		return await mAccountService.DeleteAsync(existing);
	}

	private static AccountsResponse MapToResponse(Account entity)
	{
		return new AccountsResponse
		{
			Id = entity.AccountID,
			Name = entity.AccountName,
			Description = entity.Website,
			Active = entity.Active,
			LastUpdated = entity.LastUpdated,
			UpdatedBy = entity.UpdatedBy
		};
	}
}
