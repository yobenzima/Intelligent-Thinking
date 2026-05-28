using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain.UserGroup
{
    public class GroupUser : BaseSubEntity
    {
        public int GroupId { get; set; }
        public int UserId { get; set; }
    }
}
