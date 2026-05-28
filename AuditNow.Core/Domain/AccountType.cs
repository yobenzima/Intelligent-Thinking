using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class AccountType : BaseEntity
    {
        public int? ParentId { get; set; }
        public string? SortKey { get; set; }
        public string Code { get; set; } = null!;
        public string? Name { get; set; }
        public string? Description { get; set; }        
        public Boolean IsInternal { get; set; }        
        public long SyncTS { get; set; }
    }
}
