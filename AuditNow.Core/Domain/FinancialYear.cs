using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class FinancialYear : BaseSubEntity
    {
        public string YearNumber { get; set; } = null!;
    }
}
