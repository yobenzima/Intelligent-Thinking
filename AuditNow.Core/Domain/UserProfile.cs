using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class UserProfile : BaseEntity
    {
        public string Name { get; set; } = null!;
        public long SyncTS { get; set; }
    }
}
