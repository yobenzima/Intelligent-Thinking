using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class LegalEntity : BaseEntity
    {
        public int LegalEntityTypeId { get; set; }
        public string Name { get; set; } = null!;
        public string IdentificationNumber { get; set; } = null!;
        public string? TaxNumber { get; set; }
        public long SyncTS { get; set; }
    }
}
