using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class OwnershipRegister : BaseSubEntity
    {
        public int CompanyId { get; set; }        
        public int PortfolioId { get; set; }
        public int? PropertyId { get; set; }
        public int? BuildingId { get; set; }
        public int? FloorId { get; set; }
        public int? SpaceId { get; set; }
    }
}
