using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class PhoneLink : BaseSubEntity
    {
        public int LinkTypeId { get; set; }
        public string ForEntityType { get; set; } = null!;
        public int ForEntityId { get; set; }
        public int PhoneId { get; set; }
    }
}
