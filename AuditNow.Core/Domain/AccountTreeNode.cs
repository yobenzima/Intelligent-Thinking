using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class AccountTreeNode : BaseEntity
    {        
        public int PortfolioId { get; set; }        
        public int AccountTreeId { get; set; }
        public int? ParentId { get; set; }        
        public int SortIndex { get; set; }        
        public string Name { get; set; } = null!;
        public string? Description { get; set; }        
        public long SyncTS { get; set; }
    }
}
