using AuditNow.Core;
using AuditNow.Core.Common;
using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.RootCauses;
using AuditNow.Services.API.Helpers;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuditNow.Services.API.Controllers;

[Route("api/rootcause")]
[ApiController]
public class RootCauseController : ApiController
{
    private readonly IEntityService<RootCause> mRootCauseService;
    private readonly ILogger<RootCauseController> mLogger;
    private readonly IMapper mMapper;

    public RootCauseController(
        IEntityService<RootCause> rootCauseService,
        ILogger<RootCauseController> logger,
        IMapper mapper)
    {
        mRootCauseService = rootCauseService;
        mLogger = logger;
        mMapper = mapper;
    }

    [HttpGet("GetAllRootCauses")]
    public IActionResult GetAllRootCauses()
    {
        var tRootCauses = mRootCauseService.GetAll();
        return Ok(tRootCauses);
    }

    [HttpGet("GetAllRootCausesAsync")]
    public async Task<IActionResult> GetAllRootCausesAsync()
    {
        var tRootCauses = await mRootCauseService.GetAllAsync();
        return Ok(tRootCauses);
    }

    [HttpGet("GetRootCauseById")]
    public IActionResult GetRootCauseById(int id)
    {
        try
        {
            var tRootCause = mRootCauseService.GetById(id);
            return Ok(tRootCause);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpGet("GetRootCauseByIdAsync")]
    public async Task<IActionResult> GetRootCauseByIdAsync(int id)
    {
        try
        {
            var tRootCause = await mRootCauseService.GetByIdAsync(id);
            return Ok(tRootCause);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [Authorize(Roles = "Admin, Manager")]
    [HttpGet("GetRootCausesPagedAsync/{skip:int?}/{take:int?}")]
    public async Task<IActionResult> GetRootCausesPagedAsync(int skip = 0, int take = 10, bool? active = null)
    {
        var tPageSize = take > 0 ? take : int.MaxValue;
        var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

        IPagedList<RootCause> tPaged;

        if (!active.HasValue)
            tPaged = await mRootCauseService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
        else if (active.Value)
            tPaged = await mRootCauseService.GetPagedAsync(tPageIndex, tPageSize, showHidden: false);
        else
        {
            var tAllRecords = await mRootCauseService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
            var tInactiveRecords = tAllRecords.Where(rc => !rc.Active).ToList();
            tPaged = new PagedList<RootCause>(tInactiveRecords, tPageIndex, tPageSize);
        }

        return Ok(new
        {
            result = tPaged.ToList(),
            count = tPaged.TotalCount
        });
    }

    [Authorize]
    [HttpPost("InsertRootCauseAsync")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> InsertRootCauseAsync([FromBody] CreateRootCauseRequest request)
    {
        mLogger.LogInformation("Creating new root cause: {RootCauseName}", request?.RootCauseName);

        if (request is null)
            return this.ToActionResult(this.FailureResult<int>(
                "Invalid data received.",
                ErrorCodes.InvalidRequest,
                "Create request payload was null."));

        try
        {
            var tRootCause = mMapper.Map<RootCause>(request);
            tRootCause.UpdatedBy = GetCurrentUsername();
            tRootCause.LastUpdated = DateTime.Now;
            tRootCause.Active = true;

            var tResult = await mRootCauseService.InsertAsync(tRootCause);
            if (tResult.IsSuccess && string.IsNullOrWhiteSpace(tResult.Message))
                tResult = this.SuccessResult(tResult.Value, "Root cause created successfully.");

            return this.ToActionResult(tResult);
        }
        catch (Exception ex)
        {
            mLogger.LogError(ex, "Creating new root cause: {RootCauseName}", request?.RootCauseName);
            return this.ToActionResult(this.FailureResult<int>(
                "An unexpected error occurred while creating root cause.",
                ErrorCodes.InternalError,
                ex.Message));
        }
    }

    [Authorize]
    [HttpPut("UpdateRootCauseAsync/{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdateRootCauseAsync(int id, [FromBody] UpdateRootCauseRequest request)
    {
        mLogger.LogInformation("Updating root cause ID: {Id} by user: {User}", id, GetCurrentUsername());

        if (request is null)
            return this.ToActionResult(this.FailureResult<int>(
                "Invalid data received.",
                ErrorCodes.InvalidRequest,
                "Update request payload was null."));

        if (id != request.RootCauseID)
            return this.ToActionResult(this.FailureResult<int>(
                "ID in URL does not match ID in request body.",
                ErrorCodes.IDMismatch,
                $"URL id '{id}' does not match payload id '{request.RootCauseID}'."));

        try
        {
            var tExistingRootCause = await mRootCauseService.GetByIdAsync(id);
            if (tExistingRootCause is null)
                return this.ToActionResult(this.FailureResult<int>(
                    $"Root Cause with ID {id} not found.",
                    ErrorCodes.NotFound));

            var tUpdate = mMapper.Map<RootCause>(request);
            tUpdate.UpdatedBy = GetCurrentUsername();
            tUpdate.LastUpdated = DateTime.Now;

            var tResult = await mRootCauseService.UpdateAsync(id, tUpdate);
            if (tResult.IsSuccess && string.IsNullOrWhiteSpace(tResult.Message))
                tResult = this.SuccessResult(tResult.Value, "Root cause updated successfully.");

            return this.ToActionResult(tResult);
        }
        catch (Exception ex)
        {
            mLogger.LogError(ex, "Error updating root cause with ID: {Id}", id);
            return this.ToActionResult(this.FailureResult<int>(
                "An unexpected error occurred while updating root cause.",
                ErrorCodes.InternalError,
                ex.Message));
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("DeleteRootCauseAsync/{id:int}")]
    public async Task<IActionResult> DeleteRootCauseAsync(int id)
    {
        try
        {
            var tRootCause = await mRootCauseService.GetByIdAsync(id);

            if (tRootCause == null)
                return NotFound(new { message = $"Root Cause with ID {id} not found." });

            var tResult = await mRootCauseService.DeleteAsync(tRootCause);
            if (tResult.IsSuccess)
                return Ok(new { message = "Root Cause deleted successfully.", deletedId = id });

            return BadRequest(new { message = "Failed to delete root cause. No rows affected." });
        }
        catch (Exception ex)
        {
            mLogger.LogError(ex, "Error deleting root cause with ID {Id}", id);
            return StatusCode(500, new { message = "An error occurred while deleting the root cause.", error = ex.Message });
        }
    }

    private string GetCurrentUsername()
    {
        return User?.Identity?.Name ?? "System";
    }
}