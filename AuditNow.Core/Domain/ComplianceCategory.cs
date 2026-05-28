using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class ComplianceCategory : BaseSubEntity
    {
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string? Description { get; set; }        
    }
}
