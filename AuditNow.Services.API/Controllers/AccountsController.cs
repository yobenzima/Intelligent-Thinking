using AuditNow.Core.Models.ViewModels.Accounts;
using AuditNow.Services.Accounts;

using Microsoft.AspNetCore.Mvc;

namespace AuditNow.Services.API.Controllers;

[Route("api/accounts")]
[ApiController]
public class AccountsController : ControllerBase
{
    private readonly AccountsService mAccountsService;

    public AccountsController(AccountsService accountsService)
    {
        mAccountsService = accountsService;
    }

    [HttpGet("GetAllAccountsAsync")]
    public async Task<IActionResult> GetAllAccountsAsync(bool includeInactive = true)
    {
        var items = await mAccountsService.GetAllAsync(includeInactive);
        return Ok(items);
    }

    [HttpGet("GetAccountByIdAsync/{id:int}")]
    public async Task<IActionResult> GetAccountByIdAsync(int id)
    {
        var item = await mAccountsService.GetByIdAsync(id);
        if (item == null)
            return NotFound(new { message = $"Accounts with ID {id} not found." });

        return Ok(item);
    }

    [HttpGet("GetAccountsPagedAsync/{skip:int?}/{take:int?}")]
    public async Task<IActionResult> GetAccountsPagedAsync(int skip = 0, int take = 10, bool active = true)
    {
        var pageSize = take > 0 ? take : int.MaxValue;
        var pageIndex = pageSize > 0 ? skip / pageSize : 0;
        var paged = await mAccountsService.GetPagedAsync(pageIndex, pageSize, includeInactive: !active);
        return Ok(new { result = paged.ToList(), count = paged.TotalCount });
    }

    [HttpPost("InsertAccountsAsync")]
    public async Task<IActionResult> InsertAccountsAsync([FromBody] CreateAccountsRequest request)
    {
        if (request == null)
            return BadRequest(new { message = "Invalid data received." });

        var result = await mAccountsService.CreateAsync(request, User?.Identity?.Name);
        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpPut("UpdateAccountsAsync/{id:int}")]
    [HttpPatch("PatchAccounts/{id:int}")]
    public async Task<IActionResult> UpdateAccountsAsync(int id, [FromBody] UpdateAccountsRequest request)
    {
        if (request == null)
            return BadRequest(new { message = "Invalid data received." });
        if (id != request.Id)
            return BadRequest(new { message = "ID in URL does not match ID in payload." });

        var result = await mAccountsService.UpdateAsync(id, request, User?.Identity?.Name);
        if (!result.IsSuccess)
            return result.ErrorCode == AuditNow.Core.Common.ErrorCodes.NotFound ? NotFound(result) : BadRequest(result);

        return Ok(result);
    }

    [HttpDelete("DeleteAccountsAsync/{id:int}")]
    public async Task<IActionResult> DeleteAccountsAsync(int id)
    {
        var result = await mAccountsService.DeleteAsync(id);
        if (!result.IsSuccess)
            return result.ErrorCode == AuditNow.Core.Common.ErrorCodes.NotFound ? NotFound(result) : BadRequest(result);

        return Ok(result);
    }
}
