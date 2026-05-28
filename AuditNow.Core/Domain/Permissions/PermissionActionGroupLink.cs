using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain.Permissions
{
    public class PermissionActionGroupLink : BaseSubEntity
    {
        public int PermissionId { get; set; }
        public int GroupId { get; set; }
        public int PermissionActionId { get; set; }
    }
}
