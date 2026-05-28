using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class Address : BaseEntity
    {
        public int AddressTypeId { get; set; }
        public int LocationId { get; set; }
        public string? Street { get; set; }
        public string? City { get; set; }
        public string? Province { get; set; }
        public string? PostalCode { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public long SyncTS { get; set; }
    }
}
