using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class LegalEntityBranch : BaseEntity
    {        
        public int LegalEntityId { get; set; }
        public string Name { get; set; } = null!;
        public long SyncTS { get; set; }
    }
}
