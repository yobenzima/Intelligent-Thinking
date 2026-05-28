using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class AssetType : BaseEntity
    {        
        public int SortIndex { get; set; }        
        public string Code { get; set; } = null!;
        public string? Name { get; set; }
        public string? Description { get; set; }        
        public int UoMTypeId { get; set; }        
        public Boolean IsContainer { get; set; }        
        public Boolean IsStructural { get; set; }
        public int? LimitToParentId { get; set; }
        public string? Notes { get; set; }        
        public long SyncTS { get; set; }
    }
}
