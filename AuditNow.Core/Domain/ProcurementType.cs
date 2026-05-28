using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class ProcurementType : BaseEntity
    {
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public long? SyncTS { get; set; }
    }
}
