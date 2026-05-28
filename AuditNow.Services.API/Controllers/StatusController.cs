using AuditNow.Core;
using AuditNow.Core.Common;
using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.Statuses;
using AuditNow.Services.API.Helpers;

using AutoMapper;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuditNow.Services.API.Controllers;

[Route("api/status")]
[ApiController]
public class StatusController : ApiController
{
    private readonly IEntityService<Status> mService;
    private readonly IMapper mMapper;

    public StatusController(IEntityService<Status> service, IMapper mapper)
    {
        mService = service;
        mMapper = mapper;
    }

    [HttpGet("GetAllStatusesAsync")]
    public async Task<IActionResult> GetAllStatusesAsync() => Ok(await mService.GetAllAsync());

    [HttpGet("GetStatusByIdAsync")]
    public async Task<IActionResult> GetStatusByIdAsync(int id)
    {
        try { return Ok(await mService.GetByIdAsync(id)); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [Authorize(Roles = "Admin, Manager")]
    [HttpGet("GetStatusesPagedAsync/{skip:int?}/{take:int?}")]
    public async Task<IActionResult> GetStatusesPagedAsync(int skip = 0, int take = 10, bool? active = null)
    {
        var pageSize = take > 0 ? take : int.MaxValue;
        var pageIndex = pageSize > 0 ? (skip / pageSize) : 0;

        IPagedList<Status> paged;
        if (!active.HasValue)
            paged = await mService.GetPagedAsync(pageIndex, pageSize, true);
        else if (active.Value)
            paged = await mService.GetPagedAsync(pageIndex, pageSize, false);
        else
        {
            var all = await mService.GetPagedAsync(pageIndex, pageSize, true);
            paged = new PagedList<Status>(all.Where(x => !x.Active).ToList(), pageIndex, pageSize);
        }

        return Ok(new { result = paged.ToList(), count = paged.TotalCount });
    }

    [Authorize]
    [HttpPost("InsertStatusAsync")]
    public async Task<IActionResult> InsertStatusAsync([FromBody] CreateStatusRequest request)
    {
        if (request == null)
            return this.ToActionResult(this.FailureResult<int>(
                "Invalid data received.",
                ErrorCodes.InvalidRequest,
                "Create request payload was null."));

        var entity = mMapper.Map<Status>(request);
        entity.UpdatedBy = GetCurrentUsername();
        entity.LastUpdated = DateTime.Now;
        entity.Active = true;

        try
        {
            var result = await mService.InsertAsync(entity);
            if (result.IsSuccess && string.IsNullOrWhiteSpace(result.Message))
                result = this.SuccessResult(result.Value, "Status created successfully.");

            return this.ToActionResult(result);
        }
        catch (Exception ex)
        {
            return this.ToActionResult(this.FailureResult<int>(
                "An unexpected error occurred while creating status.",
                ErrorCodes.InternalError,
                ex.Message));
        }
    }

    [Authorize]
    [HttpPut("UpdateStatusAsync/{id}")]
    public async Task<IActionResult> UpdateStatusAsync(int id, [FromBody] UpdateStatusRequest request)
    {
        if (request == null)
            return this.ToActionResult(this.FailureResult<int>(
                "Invalid data received.",
                ErrorCodes.InvalidRequest,
                "Update request payload was null."));

        if (id != request.StatusID)
            return this.ToActionResult(this.FailureResult<int>(
                "ID in URL does not match ID in request body.",
                ErrorCodes.IDMismatch,
                $"URL id '{id}' does not match payload id '{request.StatusID}'."));

        try
        {
            _ = await mService.GetByIdAsync(id);
        }
        catch (KeyNotFoundException)
        {
            return this.ToActionResult(this.FailureResult<int>(
                $"Status with ID {id} not found.",
                ErrorCodes.NotFound));
        }

        var update = mMapper.Map<Status>(request);
        update.LastUpdated = DateTime.Now;
        update.UpdatedBy = GetCurrentUsername();

        try
        {
            var result = await mService.UpdateAsync(id, update);
            if (result.IsSuccess && string.IsNullOrWhiteSpace(result.Message))
                result = this.SuccessResult(result.Value, "Status updated successfully.");

            return this.ToActionResult(result);
        }
        catch (Exception ex)
        {
            return this.ToActionResult(this.FailureResult<int>(
                "An unexpected error occurred while updating status.",
                ErrorCodes.InternalError,
                ex.Message));
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("DeleteStatusAsync/{id:int}")]
    public async Task<IActionResult> DeleteStatusAsync(int id)
    {
        Status existing;
        try
        {
            existing = (await mService.GetByIdAsync(id))!;
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { message = $"Status with ID {id} not found." });
        }

        var result = await mService.DeleteAsync(existing);
        if (!result.IsSuccess)
            return BadRequest(new { message = result.ErrorMessage ?? "Failed to delete status." });

        return Ok(new { message = "Status deleted successfully.", deletedId = id });
    }

    #region Helper Methods

    /// <summary>
    /// Gets the current authenticated username from the JWT token or identity.
    /// </summary>
    /// <returns>The username or "System" if not authenticated</returns>
    private string GetCurrentUsername()
    {
        return User?.Identity?.Name ?? "System";
    }
    #endregion
}
