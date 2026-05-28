using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class AssetLink : BaseSubEntity
    {        
        public int AssetId { get; set; }        
        public int LinkedAssetId { get; set; }        
        public int SortIndex { get; set; }        
    }
}
