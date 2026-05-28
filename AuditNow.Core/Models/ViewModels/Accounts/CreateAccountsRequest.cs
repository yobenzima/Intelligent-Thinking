namespace AuditNow.Core.Models.ViewModels.Accounts;

public record CreateAccountsRequest
{
    public string? Name { get; init; }
    public string? Description { get; init; }
    public bool Active { get; init; } = true;
}
