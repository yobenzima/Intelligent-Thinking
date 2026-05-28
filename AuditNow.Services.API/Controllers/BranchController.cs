using AuditNow.Core.Domain.Identity;
using AuditNow.Services.Branches;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using AuditNow.Core.Domain.Models.Branches;

namespace AuditNow.Services.API.Controllers;

[Route("branch")]
[ApiController]
public class BranchController : ApiController
{
    private readonly IBranchService mBranchService;
    private readonly ILogger<BranchController> mLogger;

    public BranchController(IBranchService branchService, ILogger<BranchController> logger)
    {
        mBranchService = branchService;
        mLogger = logger;
    }

    [HttpGet]
    [Route("GetBranchAsync")]
    public async Task<List<Branch>> GetAllAsync()
    {
        var tBranches = await mBranchService.GetAllBranchesAsync();
        List<Branch> result = new List<Branch>();
        return result ;
    }
}
