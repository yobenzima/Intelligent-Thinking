using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class RoleGroup : BaseSubEntity
    {
        public int RoleId { get; set; }
        public int GroupId { get; set; }
    }
}
