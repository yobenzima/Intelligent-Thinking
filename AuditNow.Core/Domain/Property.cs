using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class Property : BaseEntity
    {
        public string GlobalKey { get; set; } = null!;
        public string? ExternalKey { get; set; }
        public string Code { get; set; } = null!;
        public long SyncTS { get; set; }
    }
}
