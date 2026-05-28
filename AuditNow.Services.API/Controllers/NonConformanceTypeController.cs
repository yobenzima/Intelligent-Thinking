using AuditNow.Core;
using AuditNow.Core.Common;
using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.NonConformanceTypes;
using AuditNow.Services.API.Helpers;

using AutoMapper;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuditNow.Services.API.Controllers;

[Route("api/nonconformancetype")]
[ApiController]
public class NonConformanceTypeController : ApiController
{
    private readonly IEntityService<NonConformanceType> mService;
    private readonly IMapper mMapper;

    public NonConformanceTypeController(IEntityService<NonConformanceType> service, IMapper mapper)
    {
        mService = service;
        mMapper = mapper;
    }

    [HttpGet("GetAllNonConformanceTypesAsync")]
    public async Task<IActionResult> GetAllNonConformanceTypesAsync() => Ok(await mService.GetAllAsync());

    [HttpGet("GetNonConformanceTypeByIdAsync")]
    public async Task<IActionResult> GetNonConformanceTypeByIdAsync(int id)
    {
        try { return Ok(await mService.GetByIdAsync(id)); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [Authorize(Roles = "Admin, Manager")]
    [HttpGet("GetNonConformanceTypesPagedAsync/{skip:int?}/{take:int?}")]
    public async Task<IActionResult> GetNonConformanceTypesPagedAsync(int skip = 0, int take = 10, bool? active = null)
    {
        var pageSize = take > 0 ? take : int.MaxValue;
        var pageIndex = pageSize > 0 ? (skip / pageSize) : 0;

        IPagedList<NonConformanceType> paged;
        if (!active.HasValue)
            paged = await mService.GetPagedAsync(pageIndex, pageSize, true);
        else if (active.Value)
            paged = await mService.GetPagedAsync(pageIndex, pageSize, false);
        else
        {
            var all = await mService.GetPagedAsync(pageIndex, pageSize, true);
            paged = new PagedList<NonConformanceType>(all.Where(x => !x.Active).ToList(), pageIndex, pageSize);
        }

        return Ok(new { result = paged.ToList(), count = paged.TotalCount });
    }

    [Authorize]
    [HttpPost("InsertNonConformanceTypeAsync")]
    public async Task<IActionResult> InsertNonConformanceTypeAsync([FromBody] CreateNonConformanceTypeRequest request)
    {
        if (request == null)
            return this.ToActionResult(this.FailureResult<int>(
                "Invalid data received.",
                ErrorCodes.InvalidRequest,
                "Create request payload was null."));

        var entity = mMapper.Map<NonConformanceType>(request);
        entity.UpdatedBy = GetCurrentUsername();
        entity.LastUpdated = DateTime.Now;
        entity.Active = true;
        entity.ReplID = Guid.NewGuid();

        try
        {
            var result = await mService.InsertAsync(entity);
            if (result.IsSuccess && string.IsNullOrWhiteSpace(result.Message))
                result = this.SuccessResult(result.Value, "Non-Conformance Type created successfully.");

            return this.ToActionResult(result);
        }
        catch (Exception ex)
        {
            return this.ToActionResult(this.FailureResult<int>(
                "An unexpected error occurred while creating non-conformance type.",
                ErrorCodes.InternalError,
                ex.Message));
        }
    }

    [Authorize]
    [HttpPut("UpdateNonConformanceTypeAsync/{id}")]
    public async Task<IActionResult> UpdateNonConformanceTypeAsync(int id, [FromBody] UpdateNonConformanceTypeRequest request)
    {
        if (request == null)
            return this.ToActionResult(this.FailureResult<int>(
                "Invalid data received.",
                ErrorCodes.InvalidRequest,
                "Update request payload was null."));

        if (id != request.NonConformanceTypeID)
            return this.ToActionResult(this.FailureResult<int>(
                "ID in URL does not match ID in request body.",
                ErrorCodes.IDMismatch,
                $"URL id '{id}' does not match payload id '{request.NonConformanceTypeID}'."));

        NonConformanceType existing;
        try
        {
            existing = (await mService.GetByIdAsync(id))!;
        }
        catch (KeyNotFoundException)
        {
            return this.ToActionResult(this.FailureResult<int>(
                $"Non-Conformance Type with ID {id} not found.",
                ErrorCodes.NotFound));
        }

        var update = mMapper.Map<NonConformanceType>(request);
        update.LastUpdated = DateTime.Now;
        update.UpdatedBy = GetCurrentUsername();
        update.ReplID = existing.ReplID;

        try
        {
            var result = await mService.UpdateAsync(id, update);
            if (result.IsSuccess && string.IsNullOrWhiteSpace(result.Message))
                result = this.SuccessResult(result.Value, "Non-Conformance Type updated successfully.");

            return this.ToActionResult(result);
        }
        catch (Exception ex)
        {
            return this.ToActionResult(this.FailureResult<int>(
                "An unexpected error occurred while updating non-conformance type.",
                ErrorCodes.InternalError,
                ex.Message));
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("DeleteNonConformanceTypeAsync/{id:int}")]
    public async Task<IActionResult> DeleteNonConformanceTypeAsync(int id)
    {
        NonConformanceType existing;
        try
        {
            existing = (await mService.GetByIdAsync(id))!;
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { message = $"Non-Conformance Type with ID {id} not found." });
        }

        var result = await mService.DeleteAsync(existing);
        if (!result.IsSuccess)
            return BadRequest(new { message = result.ErrorMessage ?? "Failed to delete non-conformance type." });

        return Ok(new { message = "Non-Conformance Type deleted successfully.", deletedId = id });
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
