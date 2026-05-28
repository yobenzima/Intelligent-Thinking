using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class AccountTreeNodeLink : BaseSubEntity
    {        
        public int AccountTreeNodeId { get; set; }        
        public int AccountGroupId { get; set; }        
        public int SortIndex { get; set; }        
    }
}
