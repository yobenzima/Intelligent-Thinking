using AuditNow.Core;
using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.ProductGroups;

using AutoMapper;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuditNow.Services.API.Controllers;

[Route("api/productgroup")]
[ApiController]
public class ProductGroupController : ApiController
{
    private readonly IEntityService<ProductGroup> mService;
    private readonly ILogger<ProductGroupController> mLogger;
    private readonly IMapper mMapper;

    public ProductGroupController(IEntityService<ProductGroup> service, ILogger<ProductGroupController> logger, IMapper mapper)
    {
        mService = service;
        mLogger = logger;
        mMapper = mapper;
    }

    [HttpGet("GetAllProductGroupsAsync")]
    public async Task<IActionResult> GetAllProductGroupsAsync() => Ok(await mService.GetAllAsync());

    [HttpGet("GetProductGroupByIdAsync")]
    public async Task<IActionResult> GetProductGroupByIdAsync(int id)
    {
        try { return Ok(await mService.GetByIdAsync(id)); }
        catch(KeyNotFoundException) { return NotFound(); }
    }

    [Authorize(Roles = "Admin, Manager")]
    [HttpGet("GetProductGroupsPagedAsync/{skip:int?}/{take:int?}")]
    public async Task<IActionResult> GetProductGroupsPagedAsync(int skip = 0, int take = 10, bool? active = null)
    {
        var pageSize = take > 0 ? take : int.MaxValue;
        var pageIndex = pageSize > 0 ? (skip / pageSize) : 0;

        IPagedList<ProductGroup> paged;
        if(!active.HasValue)
            paged = await mService.GetPagedAsync(pageIndex, pageSize, true);
        else if(active.Value)
            paged = await mService.GetPagedAsync(pageIndex, pageSize, false);
        else
        {
            var all = await mService.GetPagedAsync(pageIndex, pageSize, true);
            paged = new PagedList<ProductGroup>(all.Where(x => !x.Active).ToList(), pageIndex, pageSize);
        }

        return Ok(new { result = paged.ToList(), count = paged.TotalCount });
    }

    [Authorize]
    [HttpPost("InsertProductGroupAsync")]
    public async Task<IActionResult> InsertProductGroupAsync([FromBody] CreateProductGroupRequest request)
    {
        if(request == null)
            return BadRequest(new { success = false, message = "Invalid data received" });

        var entity = mMapper.Map<ProductGroup>(request);
        entity.UpdatedBy = GetCurrentUsername();
        entity.LastUpdated = DateTime.Now;
        entity.Active = true;

        var result = await mService.InsertAsync(entity);
        if(!result.IsSuccess)
            return BadRequest(new { success = false, message = result.ErrorMessage });

        return Ok(new { success = true, productGroupId = result.Value, message = "Product Group created successfully" });
    }

    [Authorize]
    [HttpPut("UpdateProductGroupAsync/{id}")]
    public async Task<IActionResult> UpdateProductGroupAsync(int id, [FromBody] UpdateProductGroupRequest request)
    {
        if(request == null)
            return BadRequest(new { success = false, message = "Invalid data received" });

        if(id != request.ProductGroupID)
            return BadRequest(new { success = false, message = "ID in URL does not match ID in request body" });

        ProductGroup existing;
        try
        {
            existing = (await mService.GetByIdAsync(id))!;
        }
        catch(KeyNotFoundException)
        {
            return NotFound(new { success = false, message = $"Product Group with ID {id} not found." });
        }

        var update = mMapper.Map<ProductGroup>(request);
        update.LastUpdated = DateTime.Now;
        update.UpdatedBy = GetCurrentUsername();

        var result = await mService.UpdateAsync(id, update);
        if(!result.IsSuccess)
            return BadRequest(new { success = false, message = result.ErrorMessage });

        return Ok(new { success = true, productGroupId = result.Value, message = "Product Group updated successfully" });
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("DeleteProductGroupAsync/{id:int}")]
    public async Task<IActionResult> DeleteProductGroupAsync(int id)
    {
        ProductGroup existing;
        try
        {
            existing = (await mService.GetByIdAsync(id))!;
        }
        catch(KeyNotFoundException)
        {
            return NotFound(new { message = $"Product Group with ID {id} not found." });
        }

        var result = await mService.DeleteAsync(existing);
        if(!result.IsSuccess)
            return BadRequest(new { message = result.ErrorMessage ?? "Failed to delete product group." });

        return Ok(new { message = "Product Group deleted successfully.", deletedId = id });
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
