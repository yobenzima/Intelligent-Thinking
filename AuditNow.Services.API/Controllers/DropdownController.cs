using AuditNow.Services.Dropdowns;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuditNow.Services.API.Controllers;

[Route("api/dropdown")]
[ApiController]
public class DropdownController : ControllerBase
{
    private readonly IServiceScopeFactory mScopeFactory;
    private readonly ILogger<DropdownController> mLogger;

    public DropdownController(IServiceScopeFactory scopeFactory, ILogger<DropdownController> logger)
    {
        mScopeFactory = scopeFactory;
        mLogger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAccountSelectFieldTypes()
    {
        using var tScope = mScopeFactory.CreateScope();
        var tDropdownHelperService = tScope.ServiceProvider.GetRequiredService<DropdownHelperService>();
        var tResults = await tDropdownHelperService.GetAccountSelectFieldTypesAsync();
        return Ok(tResults);
    }

    [HttpGet]
    public async Task<IActionResult> GetSiteAuditSelectFieldTypesAsync()
    {
        using var tScope = mScopeFactory.CreateScope();
        var tDropdownHelperService = tScope.ServiceProvider.GetRequiredService<DropdownHelperService>();
        var tResults = await tDropdownHelperService.GetSiteAuditSelectFieldTypesAsync();
        return Ok(tResults);
    }

    [HttpGet]
    public async Task<IActionResult> GetAuditorSelectFieldTypesAsync()
    {
        using var tScope = mScopeFactory.CreateScope();
        var tDropdownHelperService = tScope.ServiceProvider.GetRequiredService<DropdownHelperService>();
        var tResults = await tDropdownHelperService.GetAuditorSelectFieldTypesAsync();
        return Ok(tResults);
    }

    [HttpGet]
    public async Task<IActionResult> GetContactSelectFieldTypesAsync()
    {
        using var tScope = mScopeFactory.CreateScope();
        var tDropdownHelperService = tScope.ServiceProvider.GetRequiredService<DropdownHelperService>();
        var tResults = await tDropdownHelperService.GetContactSelectFieldTypesAsync();
        return Ok(tResults);
    }

    [HttpGet]
    public async Task<IActionResult> GetSiteSelectFieldTypesAsync()
    {
        using var tScope = mScopeFactory.CreateScope();
        var tDropdownHelperService = tScope.ServiceProvider.GetRequiredService<DropdownHelperService>();
        var tResults = await tDropdownHelperService.GetSiteSelectFieldTypesAsync();
        return Ok(tResults);
    }

    [HttpGet("GetAllHandheldsAsync")]
    public async Task<IActionResult> GetAllHandheldsAsync()
    {
        using var tScope = mScopeFactory.CreateScope();
        var tDropdownHelperService = tScope.ServiceProvider.GetRequiredService<DropdownHelperService>();
        var tResults = await tDropdownHelperService.GetHandheldsForComboAsync();
        return Ok(tResults);
    }

    [HttpGet("GetAllResponsiblePersonsAsync")]
    public async Task<IActionResult> GetAllResponsiblePersonsAsync()
    {
        using var tScope = mScopeFactory.CreateScope();
        var tDropdownHelperService = tScope.ServiceProvider.GetRequiredService<DropdownHelperService>();
        var tResults = await tDropdownHelperService.GetResponsiblePersonsAsync();
        return Ok(tResults);
    }

    [HttpGet("GetAllUserManagersAsync/{id}")]
    public async Task<IActionResult> GetAllUserManagersAsync(int id)
    {
        using var tScope = mScopeFactory.CreateScope();
        var tDropdownHelperService = tScope.ServiceProvider.GetRequiredService<DropdownHelperService>();
        var tResults = await tDropdownHelperService.GetUserManagersAsync(id);
        return Ok(tResults);
    }


    [HttpGet("GetAllUserHandheldProfilesAsync")]
    public async Task<IActionResult> GetAllUserHandheldProfilesAsync()
    {
        using var tScope = mScopeFactory.CreateScope();
        var tDropdownHelperService = tScope.ServiceProvider.GetRequiredService<DropdownHelperService>();
        var tResults = await tDropdownHelperService.GetUserHandheldProfilesAsync();
        return Ok(tResults);
    }

    [HttpGet("GetAllUnitTypesAsync")]
    public async Task<IActionResult> GetAllUnitTypesAsync()
    {
        using var tScope = mScopeFactory.CreateScope();
        var tDropdownHelperService = tScope.ServiceProvider.GetRequiredService<DropdownHelperService>();
        var tResults = await tDropdownHelperService.GetUnitTypesAsync();
        return Ok(tResults);
    }

    [HttpGet("GetAllQuestionsAsync")]
    public async Task<IActionResult> GetAllQuestionsAsync()
    {
        using var tScope = mScopeFactory.CreateScope();
        var tDropdownHelperService = tScope.ServiceProvider.GetRequiredService<DropdownHelperService>();
        var tResults = await tDropdownHelperService.GetQuestionsAsync();
        return Ok(tResults);
    }

    [HttpGet("GetAllClausesAsync")]
    public async Task<IActionResult> GetAllClausesAsync()
    {
        using var tScope = mScopeFactory.CreateScope();
        var tDropdownHelperService = tScope.ServiceProvider.GetRequiredService<DropdownHelperService>();
        var tResults = await tDropdownHelperService.GetClausesAsync();
        return Ok(tResults);
    }
}
