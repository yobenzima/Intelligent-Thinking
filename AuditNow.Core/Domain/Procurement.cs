using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class Procurement : BaseEntity
    {
        public int AssetId { get; set; }
        public DateTime DateProcured { get; set; }
        public int? AccountId { get; set; }
        public string? PurchaseOrderNumber { get; set; }
        public int? OrganisationId { get; set; }
        public string? InvoiceNumber { get; set; }
        public string? InvoiceDate { get; set; }
        public decimal? UnitCost { get; set; }
        public decimal? SalvageValue { get; set; }
        public decimal? ReplacementValue { get; set; }
        public decimal? HistoricCost { get; set; }
        public string? UsefulLife { get; set; }
        public string? DisposalDate { get; set; }
        public string? ReferenceVoteNumber { get; set; }
        public DateTime? ReferenceVoteDate { get; set; }
        public string? Warranty { get; set; }
        public string? WarrantyReference { get; set; }
        public string? Guarantee { get; set; }
        public string? GuaranteeReference { get; set; }
        public long? SyncTS { get; set; }
    }
}
