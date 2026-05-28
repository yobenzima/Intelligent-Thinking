using AuditNow.Core;
using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.QuestionTypes;

using AutoMapper;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuditNow.Services.API.Controllers;

[Route("api/questiontype")]
[ApiController]
public class QuestionTypeController : ApiController
{
    private readonly IEntityService<QuestionType> mService;
    private readonly IMapper mMapper;

    public QuestionTypeController(IEntityService<QuestionType> service, IMapper mapper)
    {
        mService = service;
        mMapper = mapper;
    }

    [HttpGet("GetAllQuestionTypesAsync")]
    public async Task<IActionResult> GetAllQuestionTypesAsync() => Ok(await mService.GetAllAsync());

    [HttpGet("GetQuestionTypeByIdAsync")]
    public async Task<IActionResult> GetQuestionTypeByIdAsync(int id)
    {
        try { return Ok(await mService.GetByIdAsync(id)); }
        catch(KeyNotFoundException) { return NotFound(); }
    }

    [Authorize(Roles = "Admin, Manager")]
    [HttpGet("GetQuestionTypesPagedAsync/{skip:int?}/{take:int?}")]
    public async Task<IActionResult> GetQuestionTypesPagedAsync(int skip = 0, int take = 10, bool? active = null)
    {
        var pageSize = take > 0 ? take : int.MaxValue;
        var pageIndex = pageSize > 0 ? (skip / pageSize) : 0;

        IPagedList<QuestionType> paged;
        if(!active.HasValue)
            paged = await mService.GetPagedAsync(pageIndex, pageSize, true);
        else if(active.Value)
            paged = await mService.GetPagedAsync(pageIndex, pageSize, false);
        else
        {
            var all = await mService.GetPagedAsync(pageIndex, pageSize, true);
            paged = new PagedList<QuestionType>(all.Where(x => !x.Active).ToList(), pageIndex, pageSize);
        }

        return Ok(new { result = paged.ToList(), count = paged.TotalCount });
    }

    [Authorize]
    [HttpPost("InsertQuestionTypeAsync")]
    public async Task<IActionResult> InsertQuestionTypeAsync([FromBody] CreateQuestionTypeRequest request)
    {
        if(request == null)
            return BadRequest(new { success = false, message = "Invalid data received" });

        var entity = mMapper.Map<QuestionType>(request);
        entity.UpdatedBy = GetCurrentUsername();
        entity.LastUpdated = DateTime.Now;
        entity.Active = true;
        entity.ReplID = Guid.NewGuid();

        var result = await mService.InsertAsync(entity);
        if(!result.IsSuccess)
            return BadRequest(new { success = false, message = result.ErrorMessage });

        return Ok(new { success = true, questionTypeId = result.Value, message = "Question Type created successfully" });
    }

    [Authorize]
    [HttpPut("UpdateQuestionTypeAsync/{id}")]
    public async Task<IActionResult> UpdateQuestionTypeAsync(int id, [FromBody] UpdateQuestionTypeRequest request)
    {
        if(request == null)
            return BadRequest(new { success = false, message = "Invalid data received" });

        if(id != request.QuestionTypeID)
            return BadRequest(new { success = false, message = "ID in URL does not match ID in request body" });

        QuestionType existing;
        try
        {
            existing = (await mService.GetByIdAsync(id))!;
        }
        catch(KeyNotFoundException)
        {
            return NotFound(new { success = false, message = $"Question Type with ID {id} not found." });
        }

        var update = mMapper.Map<QuestionType>(request);
        update.LastUpdated = DateTime.Now;
        update.UpdatedBy = GetCurrentUsername();
        update.ReplID = existing.ReplID;

        var result = await mService.UpdateAsync(id, update);
        if(!result.IsSuccess)
            return BadRequest(new { success = false, message = result.ErrorMessage });

        return Ok(new { success = true, questionTypeId = result.Value, message = "Question Type updated successfully" });
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("DeleteQuestionTypeAsync/{id:int}")]
    public async Task<IActionResult> DeleteQuestionTypeAsync(int id)
    {
        QuestionType existing;
        try
        {
            existing = (await mService.GetByIdAsync(id))!;
        }
        catch(KeyNotFoundException)
        {
            return NotFound(new { message = $"Question Type with ID {id} not found." });
        }

        var result = await mService.DeleteAsync(existing);
        if(!result.IsSuccess)
            return BadRequest(new { message = result.ErrorMessage ?? "Failed to delete question type." });

        return Ok(new { message = "Question Type deleted successfully.", deletedId = id });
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
