using AuditNow.Core.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuditNow.Services.API.Controllers
{
    [Route("api/accountgroup")]
    [ApiController]
    public class AccountGroupController : ApiController
    {
        private readonly IEntityService<AccountGroup> mAccountGroupService;
        private readonly ILogger<AccountGroupController> mLogger;

        #region Ctr
        public AccountGroupController(IEntityService<AccountGroup> accountGroupService, ILogger<AccountGroupController> logger)
        {
            mAccountGroupService = accountGroupService;
            mLogger = logger;
        }
        #endregion

        #region Methods
        [HttpGet("GetAllAccountGroups")]
        public IActionResult GetAllAccountGroups()
        {
            var tAccountGroups = mAccountGroupService.GetAll();
            return Ok(tAccountGroups);
        }

        [HttpGet("GetAllAccountGroupsAsync")]
        public async Task<IActionResult> GetAllAccountGroupsAsync()
        {
            var tAccountGroups = await mAccountGroupService.GetAllAsync();
            return Ok(tAccountGroups);
        }

        [HttpGet("GetAccountGroupById")]
        public IActionResult GetAccountGroupById(int id)
        {
            var tAccountGroup = mAccountGroupService.GetById(id);
            return Ok(tAccountGroup);
        }

        [HttpGet("GetAccountGroupByIdAsync")]
        public async Task<IActionResult> GetAccountGroupByIdAsync(int id)
        {
            var tAccountGroup = await mAccountGroupService.GetByIdAsync(id);
            return Ok(tAccountGroup);
        }
        #endregion
    }
}
