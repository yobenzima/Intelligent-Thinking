using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class Applicant : BaseEntity
    {        
        public int FileId { get; set; }
        public string Code { get; set; } = null!;
        public int? LegalEntityId { get; set; }
        public long SyncTS { get; set; }
    }
}
