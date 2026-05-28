using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Domain.Models.UserGroup
{
    public class Group : BaseEntity
    {
        public string Code { get; set; } 
        public string Name { get; set; } 
        public string? Description { get; set; }
    }
}
