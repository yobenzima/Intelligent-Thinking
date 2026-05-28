using AuditNow.Core;
using AuditNow.Core.Data;
using AuditNow.Core.Domain.Models.Branches;
using AuditNow.Core.Infrastructure;
using AuditNow.Services.Branches;

using Microsoft.AspNetCore.Http;
using Microsoft.Net.Http.Headers;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Web.Framework;

public partial class WebBranchContext : IBranchContext
{
    protected readonly IHttpContextAccessor mHttpContextAccessor;
    protected readonly IRepository<Branch> mBranchRepository;
    protected readonly IBranchService mBranchService;

    public WebBranchContext(IHttpContextAccessor httpContextAccessor,
               IRepository<Branch> branchRepository, IBranchService branchService)
    {
        mHttpContextAccessor = httpContextAccessor;
        mBranchRepository = branchRepository;
        mBranchService = branchService;
    }

    public async Task<int> GetActiveBranchScopeConfigurationAsync()
    { 
        //TODO: Implement this method
        if((await mBranchService.GetAllBranchesAsync()).Count > 1)
            return 1;
        return 0;    
    }

    public Branch GetCurrentBranch()
    {
        // Get branch from the current request
        string? tHost = mHttpContextAccessor.HttpContext?.Request.Headers[HeaderNames.Host];
        var tBranches = mBranchService.GetAllBranches();
        var tBranch = tBranches.FirstOrDefault(b => mBranchService.ContainsHostValue(b, tHost)) ?? tBranches.FirstOrDefault();

        return tBranch;
    }

    public virtual async Task<Branch> GetCurrentBranchAsync()
    {
        // Get branch from the current request
        string? tHost = mHttpContextAccessor.HttpContext?.Request.Headers[HeaderNames.Host];
        var tBranches = await mBranchService.GetAllBranchesAsync();
        var tBranch = tBranches.FirstOrDefault(b => mBranchService.ContainsHostValue(b, tHost)) ?? tBranches.FirstOrDefault();

        return tBranch;
    }
}
