using AuditNow.Core.Common;
using AuditNow.CrossCutting.Identity.Data;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AuditNow.Services.UserRoles;

public class UserRoleService
{
	private readonly RoleManager<ApplicationRole> mRoleManager;

	public UserRoleService(RoleManager<ApplicationRole> roleManager)
	{
		mRoleManager = roleManager;
	}

	public async Task<IList<UserRoleRecord>> GetAllAsync()
	{
		var roles = await mRoleManager.Roles
			.OrderBy(x => x.Name)
			.ToListAsync();

		return roles.Select(Map).ToList();
	}

	public async Task<UserRoleRecord?> GetByIdAsync(string roleId)
	{
		if (!Guid.TryParse(roleId, out var parsed))
			return null;

		var role = await mRoleManager.FindByIdAsync(parsed.ToString());
		return role == null ? null : Map(role);
	}

	public async Task<Result<string>> CreateAsync(string? roleName)
	{
		var normalizedName = roleName?.Trim();
		if (string.IsNullOrWhiteSpace(normalizedName))
			return Result<string>.Failure("Role name is required.", ErrorCodes.ValidationError);

		var existing = await mRoleManager.FindByNameAsync(normalizedName);
		if (existing != null)
			return Result<string>.Failure($"Role '{normalizedName}' already exists.", ErrorCodes.DuplicateName);

		var role = new ApplicationRole { Name = normalizedName };
		var result = await mRoleManager.CreateAsync(role);
		if (!result.Succeeded)
			return Result<string>.Failure(string.Join("; ", result.Errors.Select(x => x.Description)), ErrorCodes.InsertFailed);

		return Result<string>.Success(role.Id.ToString(), "UserRole created successfully.");
	}

	public async Task<Result<string>> UpdateAsync(string roleId, string? roleName)
	{
		if (!Guid.TryParse(roleId, out var parsed))
			return Result<string>.Failure("Invalid role ID format.", ErrorCodes.ValidationError);

		var role = await mRoleManager.FindByIdAsync(parsed.ToString());
		if (role == null)
			return Result<string>.Failure($"UserRole with ID {roleId} was not found.", ErrorCodes.NotFound);

		var normalizedName = roleName?.Trim();
		if (string.IsNullOrWhiteSpace(normalizedName))
			return Result<string>.Failure("Role name is required.", ErrorCodes.ValidationError);

		role.Name = normalizedName;
		var result = await mRoleManager.UpdateAsync(role);
		if (!result.Succeeded)
			return Result<string>.Failure(string.Join("; ", result.Errors.Select(x => x.Description)), ErrorCodes.UpdateFailed);

		return Result<string>.Success(role.Id.ToString(), "UserRole updated successfully.");
	}

	public async Task<Result<int>> DeleteAsync(string roleId)
	{
		if (!Guid.TryParse(roleId, out var parsed))
			return Result<int>.Failure("Invalid role ID format.", ErrorCodes.ValidationError);

		var role = await mRoleManager.FindByIdAsync(parsed.ToString());
		if (role == null)
			return Result<int>.Failure($"UserRole with ID {roleId} was not found.", ErrorCodes.NotFound);

		var result = await mRoleManager.DeleteAsync(role);
		if (!result.Succeeded)
			return Result<int>.Failure(string.Join("; ", result.Errors.Select(x => x.Description)), ErrorCodes.DeleteFailed);

		return Result<int>.Success(1, "UserRole deleted successfully.");
	}

	private static UserRoleRecord Map(ApplicationRole role)
	{
		return new UserRoleRecord
		{
			Id = role.Id.ToString(),
			Name = role.Name ?? string.Empty
		};
	}

	public sealed class UserRoleRecord
	{
		public string Id { get; init; } = string.Empty;
		public string Name { get; init; } = string.Empty;
	}
}
