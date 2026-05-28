using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class Depreciation : BaseSubEntity
    {
        public int DepreciationTypeId { get; set; }
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public float Life { get; set; }
        public float Percentage { get; set; }
        public float LifeTax { get; set; }
        public float PercentageTax { get; set; }
        public float ReplacementIndex { get; set; }
        public float InsuranceIndex { get; set; }
    }
}
