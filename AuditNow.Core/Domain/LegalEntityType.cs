using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class LegalEntityType : BaseEntity
    {        
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public string IdentificationNumberPattern { get; set; } = null!;
        public long SyncTS { get; set; }
    }
}
