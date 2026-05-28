using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class PortfolioRegister : BaseSubEntity
    {
        public int SurveyId { get; set; }
        public int PortfolioId { get; set; }
        public int PortfolioTypeId { get; set; }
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
    }
}
