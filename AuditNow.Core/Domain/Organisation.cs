using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class Organisation : BaseSubEntity
    {
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public Boolean? IsSupplier { get; set; }
        public Boolean? IsManufacturer { get; set; }
        public Boolean? IsCourier { get; set; }
        public Boolean? IsRepairer { get; set; }
        public Boolean? IsInsurer { get; set; }
        public Boolean? IsPurchaser { get; set; }
    }
}
