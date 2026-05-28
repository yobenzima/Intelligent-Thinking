using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class Municipality : BaseEntity
    {
        public int ProvinceId { get; set; }
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string? Seat { get; set; }
        public string? District { get; set; }        
        public long SyncTS { get; set; }
    }
}
