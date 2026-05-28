using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class AccountGroupLink : BaseSubEntity
    {        
        public int AccountGroupId { get; set; }        
        public int AccountId { get; set; }        
        public int SortIndex { get; set; }        
    }
}
