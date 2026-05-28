using AuditNow.Core;
using AuditNow.Core.Models;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuditNow.Services.API.Controllers;

[Route("api/actionsquestioncategory")]
[ApiController]
public class ActionsQuestionCategoryController : ApiController
{
    private readonly IEntityService<ActionsQuestionCategory> mService;

    public ActionsQuestionCategoryController(IEntityService<ActionsQuestionCategory> service)
    {
        mService = service;
    }

    [HttpGet("GetAllActionsQuestionCategoriesAsync")]
    public async Task<IActionResult> GetAllActionsQuestionCategoriesAsync() => Ok(await mService.GetAllAsync());

    [HttpGet("GetActionsQuestionCategoryByIdAsync")]
    public async Task<IActionResult> GetActionsQuestionCategoryByIdAsync(int id)
    {
        try
        {
            return Ok(await mService.GetByIdAsync(id));
        }
        catch(KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [Authorize(Roles = "Admin, Manager")]
    [HttpGet("GetActionsQuestionCategoriesPagedAsync/{skip:int?}/{take:int?}")]
    public async Task<IActionResult> GetActionsQuestionCategoriesPagedAsync(int skip = 0, int take = 10, bool? active = null)
    {
        var pageSize = take > 0 ? take : int.MaxValue;
        var pageIndex = pageSize > 0 ? (skip / pageSize) : 0;

        IPagedList<ActionsQuestionCategory> paged;
        if(!active.HasValue)
            paged = await mService.GetPagedAsync(pageIndex, pageSize, true);
        else if(active.Value)
            paged = await mService.GetPagedAsync(pageIndex, pageSize, false);
        else
        {
            var all = await mService.GetPagedAsync(pageIndex, pageSize, true);
            paged = new PagedList<ActionsQuestionCategory>(all.Where(x => !x.Active).ToList(), pageIndex, pageSize);
        }

        return Ok(new { result = paged.ToList(), count = paged.TotalCount });
    }

    [Authorize]
    [HttpPost("InsertActionsQuestionCategoryAsync")]
    public async Task<IActionResult> InsertActionsQuestionCategoryAsync([FromBody] ActionsQuestionCategory request)
    {
        if(request == null)
            return BadRequest(new { success = false, message = "Invalid data received" });

        request.ActionQuestionCategoryID = 0;
        request.LastUpdated = DateTime.Now;
        request.UpdatedBy = User?.Identity?.Name ?? "System";
        request.Active = true;

        var result = await mService.InsertAsync(request);
        if(!result.IsSuccess)
            return BadRequest(new { success = false, message = result.ErrorMessage });

        return Ok(new { success = true, id = result.Value, message = "Actions question category created successfully" });
    }

    [Authorize]
    [HttpPut("UpdateActionsQuestionCategoryAsync/{id}")]
    public async Task<IActionResult> UpdateActionsQuestionCategoryAsync(int id, [FromBody] ActionsQuestionCategory request)
    {
        if(request == null)
            return BadRequest(new { success = false, message = "Invalid data received" });

        if(id != request.ActionQuestionCategoryID)
            return BadRequest(new { success = false, message = "ID in URL does not match ID in request body" });

        try
        {
            _ = await mService.GetByIdAsync(id);
        }
        catch(KeyNotFoundException)
        {
            return NotFound(new { success = false, message = $"Actions question category with ID {id} not found." });
        }

        request.LastUpdated = DateTime.Now;
        request.UpdatedBy = User?.Identity?.Name ?? "System";

        var result = await mService.UpdateAsync(id, request);
        if(!result.IsSuccess)
            return BadRequest(new { success = false, message = result.ErrorMessage });

        return Ok(new { success = true, id = result.Value, message = "Actions question category updated successfully" });
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("DeleteActionsQuestionCategoryAsync/{id:int}")]
    public async Task<IActionResult> DeleteActionsQuestionCategoryAsync(int id)
    {
        ActionsQuestionCategory existing;
        try
        {
            existing = (await mService.GetByIdAsync(id))!;
        }
        catch(KeyNotFoundException)
        {
            return NotFound(new { message = $"Actions question category with ID {id} not found." });
        }

        var result = await mService.DeleteAsync(existing);
        if(!result.IsSuccess)
            return BadRequest(new { message = result.ErrorMessage ?? "Failed to delete actions question category." });

        return Ok(new { message = "Actions question category deleted successfully.", deletedId = id });
    }
}
