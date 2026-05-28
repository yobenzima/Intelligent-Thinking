using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class Department : BaseEntity
    {
        public int SiteId { get; set; }
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public long? SyncTS { get; set; }
    }
}
