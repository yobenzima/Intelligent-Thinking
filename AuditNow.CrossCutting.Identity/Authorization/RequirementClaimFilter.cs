using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.CrossCutting.Identity.Authorization;

internal class RequirementClaimFilter : IAuthorizationFilter
{
    private readonly Claim mClaim;

    public RequirementClaimFilter(Claim claim)
    {
        mClaim = claim;
    }

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        if(!context.HttpContext.User.Identity.IsAuthenticated)
        {
            context.Result = new StatusCodeResult(401);
            return;
        }

        if(!CustomAuthorizationValidation.UserHasValidClaim(context.HttpContext, mClaim.Type, mClaim.Value))
            context.Result = new StatusCodeResult(403);
    }
}
