using AuditNow.Core;
using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.ResponsiblePersons;

using AutoMapper;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuditNow.Services.API.Controllers;

[Route("api/responsibleperson")]
[ApiController]
public class ResponsiblePersonController : ApiController
{
    private readonly IEntityService<ResponsiblePerson> mService;
    private readonly IMapper mMapper;

    public ResponsiblePersonController(IEntityService<ResponsiblePerson> service, IMapper mapper)
    {
        mService = service;
        mMapper = mapper;
    }

    [HttpGet("GetAllResponsiblePersonsAsync")]
    public async Task<IActionResult> GetAllResponsiblePersonsAsync() => Ok(await mService.GetAllAsync());

    [HttpGet("GetResponsiblePersonByIdAsync")]
    public async Task<IActionResult> GetResponsiblePersonByIdAsync(int id)
    {
        try { return Ok(await mService.GetByIdAsync(id)); }
        catch(KeyNotFoundException) { return NotFound(); }
    }

    [Authorize(Roles = "Admin, Manager")]
    [HttpGet("GetResponsiblePersonsPagedAsync/{skip:int?}/{take:int?}")]
    public async Task<IActionResult> GetResponsiblePersonsPagedAsync(int skip = 0, int take = 10, bool? active = null)
    {
        var pageSize = take > 0 ? take : int.MaxValue;
        var pageIndex = pageSize > 0 ? (skip / pageSize) : 0;

        IPagedList<ResponsiblePerson> paged;
        if(!active.HasValue)
            paged = await mService.GetPagedAsync(pageIndex, pageSize, true);
        else if(active.Value)
            paged = await mService.GetPagedAsync(pageIndex, pageSize, false);
        else
        {
            var all = await mService.GetPagedAsync(pageIndex, pageSize, true);
            paged = new PagedList<ResponsiblePerson>(all.Where(x => !x.Active).ToList(), pageIndex, pageSize);
        }

        return Ok(new { result = paged.ToList(), count = paged.TotalCount });
    }

    [Authorize]
    [HttpPost("InsertResponsiblePersonAsync")]
    public async Task<IActionResult> InsertResponsiblePersonAsync([FromBody] CreateResponsiblePersonRequest request)
    {
        if(request == null)
            return BadRequest(new { success = false, message = "Invalid data received" });

        var entity = mMapper.Map<ResponsiblePerson>(request);
        entity.UpdatedBy = GetCurrentUsername();
        entity.LastUpdated = DateTime.Now;
        entity.Active = true;
        entity.ReplID = Guid.NewGuid();

        var result = await mService.InsertAsync(entity);
        if(!result.IsSuccess)
            return BadRequest(new { success = false, message = result.ErrorMessage });

        return Ok(new { success = true, responsiblePersonId = result.Value, message = "Responsible Person created successfully" });
    }

    [Authorize]
    [HttpPut("UpdateResponsiblePersonAsync/{id}")]
    public async Task<IActionResult> UpdateResponsiblePersonAsync(int id, [FromBody] UpdateResponsiblePersonRequest request)
    {
        if(request == null)
            return BadRequest(new { success = false, message = "Invalid data received" });

        if(id != request.ResponsiblePersonID)
            return BadRequest(new { success = false, message = "ID in URL does not match ID in request body" });

        ResponsiblePerson existing;
        try
        {
            existing = (await mService.GetByIdAsync(id))!;
        }
        catch(KeyNotFoundException)
        {
            return NotFound(new { success = false, message = $"Responsible Person with ID {id} not found." });
        }

        var update = mMapper.Map<ResponsiblePerson>(request);
        update.LastUpdated = DateTime.Now;
        update.UpdatedBy = GetCurrentUsername();
        update.ReplID = existing.ReplID;

        var result = await mService.UpdateAsync(id, update);
        if(!result.IsSuccess)
            return BadRequest(new { success = false, message = result.ErrorMessage });

        return Ok(new { success = true, responsiblePersonId = result.Value, message = "Responsible Person updated successfully" });
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("DeleteResponsiblePersonAsync/{id:int}")]
    public async Task<IActionResult> DeleteResponsiblePersonAsync(int id)
    {
        ResponsiblePerson existing;
        try
        {
            existing = (await mService.GetByIdAsync(id))!;
        }
        catch(KeyNotFoundException)
        {
            return NotFound(new { message = $"Responsible Person with ID {id} not found." });
        }

        var result = await mService.DeleteAsync(existing);
        if(!result.IsSuccess)
            return BadRequest(new { message = result.ErrorMessage ?? "Failed to delete responsible person." });

        return Ok(new { message = "Responsible Person deleted successfully.", deletedId = id });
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
