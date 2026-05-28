using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class AssetHierarchy : BaseSubEntity
    {        
        public int PortfolioId { get; set; }        
        public int ParentAssetId { get; set; }        
        public int ChildAssetId { get; set; }        
    }
}
