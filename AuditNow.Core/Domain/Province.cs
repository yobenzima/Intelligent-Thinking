using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class Province : BaseEntity
    {
        public int CountryId { get; set; }
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public long SyncTS { get; set; }
    }
}
