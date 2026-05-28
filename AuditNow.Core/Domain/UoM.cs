using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class UoM : BaseEntity
    {
        public int UoMTypeId { get; set; }
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public decimal ConversionFactor { get; set; }
        public string Precision { get; set; } = null!;
        public string? FormatString { get; set; }
        public string? Symbol { get; set; }
        public long SyncTS { get; set; }
    }
}
