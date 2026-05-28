using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class Country : BaseEntity
    {
        public string Name { get; set; } = null!;
        public int ISO { get; set; }
        public string A3 { get; set; } = null!;
        public string A2 { get; set; } = null!;
        public string? DialingCodes { get; set; } = null!;
        public long SyncTS { get; set; }
    }
}
