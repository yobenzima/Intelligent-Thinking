using AuditNow.Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuditNow.Services.API.Controllers;

[Route("api/departmentcategory")]
[ApiController]
public class DepartmentCategoryController : ControllerBase
{
    private readonly IEntityService<DepartmentCategory> mDepartmentCategoryService;
    private readonly ILogger<DepartmentCategoryController> mLogger;

    public DepartmentCategoryController(IEntityService<DepartmentCategory> departmentCategoryService, ILogger<DepartmentCategoryController> logger)
    {
        mDepartmentCategoryService = departmentCategoryService;
        mLogger = logger;
    }

    [HttpGet("GetPaged")]
    public IActionResult GetAll()
    {
        var items = mDepartmentCategoryService.GetAll();
        return Ok(items);
    }

    [HttpGet("GetPagedAsync")]
    public async Task<IActionResult> GetAllAsync()
    {
        var items = await mDepartmentCategoryService.GetAllAsync();
        return Ok(items);
    }

    [HttpGet("GetById/{id}")]
    public IActionResult GetById(int id)
    {
        var item = mDepartmentCategoryService.GetById(id);
        if (item == null)
            return NotFound();
        return Ok(item);
    }

    [HttpGet("GetByIdAsync/{id}")]
    public async Task<IActionResult> GetByIdAsync(int id)
    {
        var item = await mDepartmentCategoryService.GetByIdAsync(id);
        if (item == null)
            return NotFound();
        return Ok(item);
    }

    [Authorize(Roles = "Admin, Manager")]
    [HttpPost("Insert")]
    public IActionResult Insert([FromBody] DepartmentCategory model)
    {
        var result = mDepartmentCategoryService.Insert(model);
        return Ok(result);
    }

    [Authorize(Roles = "Admin, Manager")]
    [HttpPost("InsertAsync")]
    public async Task<IActionResult> InsertAsync([FromBody] DepartmentCategory model)
    {
        var result = await mDepartmentCategoryService.InsertAsync(model);
        return Ok(result);
    }

    [Authorize(Roles = "Admin, Manager")]
    [HttpPut("Update/{id}")]
    public IActionResult Update(int id, [FromBody] DepartmentCategory model)
    {
        mDepartmentCategoryService.Update(id, model);
        return NoContent();
    }

    [Authorize(Roles = "Admin, Manager")]
    [HttpPut("UpdateAsync/{id}")]
    public async Task<IActionResult> UpdateAsync(int id, [FromBody] DepartmentCategory model)
    {
        await mDepartmentCategoryService.UpdateAsync(id, model);
        return NoContent();
    }
}