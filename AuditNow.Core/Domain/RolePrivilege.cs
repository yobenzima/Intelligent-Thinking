using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class RolePrivilege : BaseSubEntity
    {
        public int RoleId { get; set; }
        public int PrivilegeId { get; set; }
        public string PrivilegeKey { get; set; } = null!;
        public string? Settings { get; set; }
        public Boolean CanUpdate { get; set; }
        public string? Signature { get; set; }
    }
}
