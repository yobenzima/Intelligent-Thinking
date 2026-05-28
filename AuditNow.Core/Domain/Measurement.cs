using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class Measurement : BaseEntity
    {
        public int? MeasurementProjectId { get; set; }
        public int ResourceId { get; set; }
        public int MeasurementUnitId { get; set; }
        public decimal PhysicalSize { get; set; }
        public decimal FinancialSize { get; set; }
        public string? Notes { get; set; }
        public int OwnerId { get; set; }
        public long SyncTS { get; set; }
    }
}
