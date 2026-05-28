using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class ComplianceDefinition : BaseEntity
    {        
        public int ComplianceCategoryId { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public string? Notes { get; set; }
        public bool IsManualUpdate { get; set; }
        public int UpdateInterval { get; set; }
        public int PreparationPeriod { get; set; }        
        public long SyncTS { get; set; }
    }
}
