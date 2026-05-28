using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain.UserGroup
{
    public class Group : BaseEntity
    {
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public long SyncTS { get; set; }

    }
}
