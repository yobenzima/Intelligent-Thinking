using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class AddressLink : BaseSubEntity
    {       
        public int LinkTypeId { get; set; }        
        public int OwnerEntityId { get; set; }        
        public int AddressId { get; set; }        
    }
}
