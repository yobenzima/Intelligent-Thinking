using AuditNow.Core.Models.ViewModels.RiskPrioritys;
using AuditNow.Services.RiskPriorities;

using Microsoft.AspNetCore.Mvc;

namespace AuditNow.Services.API.Controllers;

[Route("api/riskpriority")]
[ApiController]
public class RiskPriorityController : ControllerBase
{
    private readonly RiskPriorityService mRiskPriorityService;

    public RiskPriorityController(RiskPriorityService riskPriorityService)
    {
        mRiskPriorityService = riskPriorityService;
    }

    [HttpGet("GetAllRiskPrioritiesAsync")]
    public async Task<IActionResult> GetAllRiskPrioritiesAsync(bool includeInactive = true)
    {
        var items = await mRiskPriorityService.GetAllAsync(includeInactive);
        return Ok(items);
    }

    [HttpGet("GetRiskPriorityByIdAsync/{id:int}")]
    public async Task<IActionResult> GetRiskPriorityByIdAsync(int id)
    {
        var item = await mRiskPriorityService.GetByIdAsync(id);
        if (item == null)
            return NotFound(new { message = $"RiskPriority with ID {id} not found." });

        return Ok(item);
    }

    [HttpGet("GetRiskPrioritiesPagedAsync/{skip:int?}/{take:int?}")]
    public async Task<IActionResult> GetRiskPrioritiesPagedAsync(int skip = 0, int take = 10, bool active = true)
    {
        var pageSize = take > 0 ? take : int.MaxValue;
        var pageIndex = pageSize > 0 ? skip / pageSize : 0;
        var paged = await mRiskPriorityService.GetPagedAsync(pageIndex, pageSize, includeInactive: !active);
        return Ok(new { result = paged.ToList(), count = paged.TotalCount });
    }

    [HttpPost("InsertRiskPriorityAsync")]
    public async Task<IActionResult> InsertRiskPriorityAsync([FromBody] CreateRiskPriorityRequest request)
    {
        if (request == null)
            return BadRequest(new { message = "Invalid data received." });

        var result = await mRiskPriorityService.CreateAsync(request, User?.Identity?.Name);
        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpPut("UpdateRiskPriorityAsync/{id:int}")]
    [HttpPatch("PatchRiskPriority/{id:int}")]
    public async Task<IActionResult> UpdateRiskPriorityAsync(int id, [FromBody] UpdateRiskPriorityRequest request)
    {
        if (request == null)
            return BadRequest(new { message = "Invalid data received." });
        if (id != request.Id)
            return BadRequest(new { message = "ID in URL does not match ID in payload." });

        var result = await mRiskPriorityService.UpdateAsync(id, request, User?.Identity?.Name);
        if (!result.IsSuccess)
            return result.ErrorCode == AuditNow.Core.Common.ErrorCodes.NotFound ? NotFound(result) : BadRequest(result);

        return Ok(result);
    }

    [HttpDelete("DeleteRiskPriorityAsync/{id:int}")]
    public async Task<IActionResult> DeleteRiskPriorityAsync(int id)
    {
        var result = await mRiskPriorityService.DeleteAsync(id);
        if (!result.IsSuccess)
            return result.ErrorCode == AuditNow.Core.Common.ErrorCodes.NotFound ? NotFound(result) : BadRequest(result);

        return Ok(result);
    }
}
