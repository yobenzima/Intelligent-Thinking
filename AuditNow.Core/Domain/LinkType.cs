using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class LinkType : BaseEntity
    {
        public string ForLinkedType { get; set; } = null!;
        public string ForEntityType { get; set; } = null!;
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public long SyncTS { get; set; }
    }
}
