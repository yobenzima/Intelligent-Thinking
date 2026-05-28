using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class AssetCategory : BaseEntity
    {        
        public int PortfolioId { get; set; }        
        public int AssetTypeId { get; set; }        
        public string Code { get; set; } = null!;
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Notes { get; set; }        
        public long SyncTS { get; set; }
    }
}
