using AuditNow.Core;
using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;

namespace AuditNow.Services.API.Controllers;

[Route("api/account")]
[ApiController]
public class AccountController : ControllerBase
{
    #region Fields
    private readonly IEntityService<Account> mAccountService;
    private readonly ILogger<AccountController> mLogger;
    #endregion

    #region Ctor
    public AccountController(IEntityService<Account> accountService, ILogger<AccountController> logger)
    {
        mAccountService = accountService;
        mLogger = logger;
    }
    #endregion

    #region Methods
    [HttpGet("GetAllAccounts")]
    public IActionResult GetAllAccount()
    {
        var tAccounts = mAccountService.GetAll();
        return Ok(tAccounts);
    }

    [HttpGet("GetAllAccountsAsync")]
    public async Task<IActionResult> GetAllAccountsAsyc()
    {
        var tAccounts = await mAccountService.GetAllAsync();
        return Ok(tAccounts);
    }

    [Authorize(Roles = "Admin, Manager")]
    [HttpGet("GetAccountsPagedAsync/{skip:int?}/{take:int?}")]
    public async Task<IActionResult> GetAccountsPagedAsync(int skip = 0, int take = 10, bool? active = null)
    {
        var tPageSize = take > 0 ? take : int.MaxValue;
        var tPageIndex = tPageSize > 0 ? (skip / tPageSize) : 0;

        IPagedList<Account> tPaged;

        if (!active.HasValue)
        {
            tPaged = await mAccountService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
        }
        else if (active.Value)
        {
            tPaged = await mAccountService.GetPagedAsync(tPageIndex, tPageSize, showHidden: false);
        }
        else
        {
            var tAll = await mAccountService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
            var tInactive = tAll.Where(x => !x.Active).ToList();
            tPaged = new PagedList<Account>(tInactive, tPageIndex, tPageSize);
        }

        return Ok(new
        {
            result = tPaged.ToList(),
            count = tPaged.TotalCount
        });
    }

    [HttpGet("GetAccountById")]
    public IActionResult GetAccountById(int id)
    {
        var tAccount = mAccountService.GetById(id);
        return Ok(tAccount);
    }

    [HttpGet("GetAccountByIdAsync")]
    public async Task<IActionResult> GetAccountByIdAsync(int id)
    {
        var tAccount = await mAccountService.GetByIdAsync(id);
        return Ok(tAccount);
    }

    [Authorize(Roles = "Admin, Manager")]
    [HttpPost("InsertAccount")]
    public IActionResult InsertAccount([FromBody] AccountsViewModel auditInsertDto)
    {
        var tAccount = GenerateInsertAccount(auditInsertDto);

        var tResult = mAccountService.Insert(tAccount);

        return Ok(tResult);
    }

    [Authorize(Roles = "Admin, Manager")]
    [HttpPost("InsertAccountAsync")]
    public async Task<IActionResult> InsertAccountAsync([FromBody] AccountsViewModel auditInsertDto)
    {
        var tAccount = GenerateInsertAccount(auditInsertDto);

        var tResult = await mAccountService.InsertAsync(tAccount);

        return Ok(tResult);
    }

    [Authorize(Roles = "Admin, Manager")]
    [HttpPut("UpdateAccountAsync/{id}")]
    public async Task<IActionResult> UpdateAccountAsync(int id, [FromBody] AccountsViewModel accountUpdateDto)
    {
        if (id != accountUpdateDto.AccountID)
            return BadRequest("ID in URL does not match payload.");

        var tAccount = GenerateInsertAccount(accountUpdateDto);
        var tResult = await mAccountService.UpdateAsync(id, tAccount);
        return Ok(tResult);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("DeleteAccountAsync/{id}")]
    public async Task<IActionResult> DeleteAccountAsync(int id)
    {
        var tExisting = await mAccountService.GetByIdAsync(id);
        if (tExisting == null)
            return NotFound();

        var tResult = await mAccountService.DeleteAsync(tExisting);
        return Ok(tResult);
    }

    [HttpPatch("PatchAccount {id}")]
    public async Task<IActionResult> PatchAccount(int id, [FromBody] JsonPatchDocument<Account> auditGroup)
    {
        // UI validation
        var tAccount = await mAccountService.GetByIdAsync(id);

        if (tAccount == null)
            return NotFound();

        // Extract the patch document ID matches the URL ID
        //if (auditGroup.Operations.First().path != $"/{tAccount.AccountID}")
        //    return BadRequest();

        // Apply the patch operations to the retrieved object
        auditGroup.ApplyTo(tAccount);

        // Save the changes to the database
        await mAccountService.UpdateAsync(id, tAccount);

        return NoContent();
    }

    #region Helpers
    private Account GenerateInsertAccount(AccountsViewModel auditInsertDto)
    {
        if (auditInsertDto == null)
            throw new ArgumentNullException(nameof(auditInsertDto));

        var tAccount = new Account()
        {
            AccountID = auditInsertDto.AccountID,
            AccountName = auditInsertDto.AccountName,
            AccountGroupID = auditInsertDto.AccountGroupID,
            ParentAccountID = auditInsertDto.ParentAccountID,
            Logo = auditInsertDto.Logo,
            LogoPath = auditInsertDto.LogoPath,
            Telephone = auditInsertDto.Telephone,
            Fax = auditInsertDto.Fax,
            Email = auditInsertDto.Email,
            Website = auditInsertDto.Website,
            Address1 = auditInsertDto.Address1,
            Address2 = auditInsertDto.Address2,
            Address3 = auditInsertDto.Address3,
            Address4 = auditInsertDto.Address4,
            PostCode = auditInsertDto.PostCode,
            DateRange = auditInsertDto.DateRange,
            LastUpdated = auditInsertDto.LastUpdated,
            UpdatedBy = auditInsertDto.UpdatedBy,
            Active = auditInsertDto.Active,
        };

        return tAccount;
    }
    #endregion

    #endregion
}
