using AuditNow.Core.Models.ViewModels.TitleAlignments;
using AuditNow.Services.TitleAlignments;

using Microsoft.AspNetCore.Mvc;

namespace AuditNow.Services.API.Controllers;

[Route("api/titlealignment")]
[ApiController]
public class TitleAlignmentController : ControllerBase
{
    private readonly TitleAlignmentService mTitleAlignmentService;

    public TitleAlignmentController(TitleAlignmentService titleAlignmentService)
    {
        mTitleAlignmentService = titleAlignmentService;
    }

    [HttpGet("GetAllTitleAlignmentsAsync")]
    public async Task<IActionResult> GetAllTitleAlignmentsAsync(bool includeInactive = true)
    {
        var items = await mTitleAlignmentService.GetAllAsync(includeInactive);
        return Ok(items);
    }

    [HttpGet("GetTitleAlignmentByIdAsync/{id:int}")]
    public async Task<IActionResult> GetTitleAlignmentByIdAsync(int id)
    {
        var item = await mTitleAlignmentService.GetByIdAsync(id);
        if (item == null)
            return NotFound(new { message = $"TitleAlignment with ID {id} not found." });

        return Ok(item);
    }

    [HttpGet("GetTitleAlignmentsPagedAsync/{skip:int?}/{take:int?}")]
    public async Task<IActionResult> GetTitleAlignmentsPagedAsync(int skip = 0, int take = 10, bool active = true)
    {
        var pageSize = take > 0 ? take : int.MaxValue;
        var pageIndex = pageSize > 0 ? skip / pageSize : 0;
        var paged = await mTitleAlignmentService.GetPagedAsync(pageIndex, pageSize, includeInactive: !active);
        return Ok(new { result = paged.ToList(), count = paged.TotalCount });
    }

    [HttpPost("InsertTitleAlignmentAsync")]
    public async Task<IActionResult> InsertTitleAlignmentAsync([FromBody] CreateTitleAlignmentRequest request)
    {
        if (request == null)
            return BadRequest(new { message = "Invalid data received." });

        var result = await mTitleAlignmentService.CreateAsync(request);
        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpPut("UpdateTitleAlignmentAsync/{id:int}")]
    [HttpPatch("PatchTitleAlignment/{id:int}")]
    public async Task<IActionResult> UpdateTitleAlignmentAsync(int id, [FromBody] UpdateTitleAlignmentRequest request)
    {
        if (request == null)
            return BadRequest(new { message = "Invalid data received." });
        if (id != request.Id)
            return BadRequest(new { message = "ID in URL does not match ID in payload." });

        var result = await mTitleAlignmentService.UpdateAsync(id, request);
        if (!result.IsSuccess)
            return result.ErrorCode == AuditNow.Core.Common.ErrorCodes.NotFound ? NotFound(result) : BadRequest(result);

        return Ok(result);
    }

    [HttpDelete("DeleteTitleAlignmentAsync/{id:int}")]
    public async Task<IActionResult> DeleteTitleAlignmentAsync(int id)
    {
        var result = await mTitleAlignmentService.DeleteAsync(id);
        if (!result.IsSuccess)
            return result.ErrorCode == AuditNow.Core.Common.ErrorCodes.NotFound ? NotFound(result) : BadRequest(result);

        return Ok(result);
    }
}
