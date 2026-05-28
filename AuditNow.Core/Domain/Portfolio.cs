using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class Portfolio : BaseSubEntity
    {
        public string GlobalKey { get; set; } = null!;
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
    }
}
