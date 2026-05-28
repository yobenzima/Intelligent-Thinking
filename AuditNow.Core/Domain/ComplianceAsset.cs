using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class ComplianceAsset : BaseSubEntity
    {        
        public int ComplianceDefinitionId { get; set; }
        public int? AssetId { get; set; }        
        public Boolean? IsManualUpdate { get; set; }
        public string? UpdateInterval { get; set; }
        public string? PreparationPeriod { get; set; }
    }
}
