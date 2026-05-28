using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class PropertyRegister : BaseEntity
    {
        public int SurveyId { get; set; }
        public int PropertyId { get; set; }
        public string BeginDate { get; set; } = null!;
        public string? EndDate { get; set; }
        public int PortfolioId { get; set; }
        public int PropertyTypeId { get; set; }
        public string InternalName { get; set; } = null!;
        public string OfficialName { get; set; } = null!;
        public string? Description { get; set; }
        public string LedgerSegment { get; set; } = null!;
        public int CountUoMId { get; set; }
        public int AreaUoMId { get; set; }
        public decimal UsableArea { get; set; }
        public int RentableCount { get; set; }
        public decimal RentableArea { get; set; }
        public decimal CountableArea { get; set; }
        public string? Notes { get; set; }
        public long SyncTS { get; set; }
    }
}
