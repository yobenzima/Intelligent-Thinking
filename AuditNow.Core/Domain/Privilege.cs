using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class Privilege : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string PrivilegeType { get; set; } = null!;
        public long SyncTS { get; set; }
    }
}
