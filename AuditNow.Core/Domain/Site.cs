using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class Site : BaseEntity
    {
        public int LocationId { get; set; }
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public long SyncTS { get; set; }
    }
}
