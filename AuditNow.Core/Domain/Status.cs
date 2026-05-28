using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class Status : BaseEntity
    {
        public int ForEntityTypeId { get; set; }
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public string? Notes { get; set; }
        public long SyncTS { get; set; }
    }
}
