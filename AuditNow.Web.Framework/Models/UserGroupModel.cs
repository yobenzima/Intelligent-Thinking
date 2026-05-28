namespace AuditNow.Web.Framework.Models;

public record UserGroupModel : BaseAuditNowEntityModel
{
    public string? Name { get; set; }
}