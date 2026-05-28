using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class Location : BaseEntity
    {
        public int? ProvinceId { get; set; }
        public string Name { get; set; } = null!;
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public long SyncTS { get; set; }
    }
}
