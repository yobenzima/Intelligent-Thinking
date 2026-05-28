using System.Collections.Generic;

namespace AuditNow.CrossCutting.Identity.Models;

public class UserToken
{
    public dynamic? Id { get; set; }
    public string? Email { get; set; }
    public IEnumerable<UserClaim>? Claims { get; set; }
}
