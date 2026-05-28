using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.CrossCutting.Identity.Models;

public static class UserRoles
{
    public const string Admin = "Admin";
    public const string Member = "Member";
    public const string Manager = "Manager";
    public const string Auditor = "Auditor";
    public const string ReadOnly = "ReadOnly";
}
