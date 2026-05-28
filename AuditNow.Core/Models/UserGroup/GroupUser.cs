using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Domain.Models.UserGroup
{
    public class GroupUser : TimelineBaseEntity
    {
        public int GroupId { get; set; }
        public int UserId { get; set; }
    }
}
