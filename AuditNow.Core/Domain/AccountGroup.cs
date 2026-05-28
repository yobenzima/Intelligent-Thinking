using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class AccountGroup : BaseEntity
    {        
        public int PortfolioId { get; set; }        
        public string Name { get; set; } = null!;
        public string? Description { get; set; }        
        public long SyncTS { get; set; }
    }
}
