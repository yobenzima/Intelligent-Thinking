using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Domain.Models.Permissions
{
    public class PermissionActionGroupLink : TimelineBaseEntity
    {
        public int PermissionId { get; set; }
        public int GroupId { get; set; }
        public int PermissionActionId { get; set; }
    }
}
