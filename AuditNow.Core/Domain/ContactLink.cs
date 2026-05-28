using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class ContactLink : BaseSubEntity
    {
        public int ContactId { get; set; }
        public int LinkTypeId { get; set; }
    }
}
