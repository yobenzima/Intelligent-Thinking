using Microsoft.AspNetCore.Authorization;

using System;
using System.Collections.Generic;
using System.Text;

namespace AuditNow.CrossCutting.Identity.Security;

public class PermissionAttribute : AuthorizeAttribute
{
    public PermissionAttribute(string permission)
    {
        Policy = $"Permission:{permission}";
    }
}
