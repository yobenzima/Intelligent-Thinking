using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class RoleUser : BaseSubEntity
    {
        public int RoleId { get; set; }
        public int UserProfileId { get; set; }
    }
}
