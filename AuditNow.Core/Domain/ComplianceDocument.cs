using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class ComplianceDocument : BaseEntity
    {        
        public int ComplianceDefinitionId { get; set; }
        public int AssetId { get; set; }
        public string AcquiredDate { get; set; } = null!;
        public int? AttachmentId { get; set; }
        public DateTime DocumentDate { get; set; }
        public string Reference { get; set; } = null!;
        public DateTime ValidFrom { get; set; }
        public DateTime ValidTo { get; set; }
        public string? Notes { get; set; }        
        public long SyncTS { get; set; }
    }
}
