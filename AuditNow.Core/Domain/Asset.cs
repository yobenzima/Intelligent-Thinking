using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class Asset : BaseSubEntity
    {        
        public int PortfolioId { get; set; }        
        public int AssetTypeId { get; set; }        
        public int AssetCategoryId { get; set; }
        public int? ModelId { get; set; }
        public int ManufacturerId { get; set; }
        public int? OrganisationId { get; set; }
        public int? LocationId { get; set; }
        public int? DepartmentId { get; set; }
        public int StatusId { get; set; }
        public int ProcurementTypeId { get; set; }
        public int DepreciationTypeId { get; set; }
        public string Code { get; set; } = null!;
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? ModelNumber { get; set; }
        public string? SerialNumber { get; set; }
        public string? RFId { get; set; }
        public DateTime PurchaseDate { get; set; }
        public Decimal PurchasePrice { get; set; }
        public int WarrantyPeriod { get; set; }
        public DateTime WarrantyExpiry { get; set; }
        public Decimal DepreciationValue { get; set; }
        public string? OldBarcode { get; set; }
        public string? Notes { get; set; }
    }
}
