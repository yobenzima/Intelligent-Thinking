using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class UoMType : BaseEntity
    {
        public int BaseUoMId { get; set; }
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public long SyncTS { get; set; }
    }
}
