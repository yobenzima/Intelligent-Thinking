
namespace Axios.Core.Domain
{
    public class Account : BaseEntity
    {
        public int PortfolioId { get; set; }
        public int AccountTypeId { get; set; }
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public string? Notes { get; set; }
        public long SyncTS { get; set; }
    }
}
