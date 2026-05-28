using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class Role : BaseEntity
    {
        public string Name { get; set; } = null!;
        public long SyncTS { get; set; }
    }
}
