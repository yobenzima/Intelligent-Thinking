namespace Axios.Core.Domain
{
    public class AccountCategoryLink : BaseSubEntity
    {        
        public int AccountCategoryId { get; set; } 
        public int AccountTypeId { get; set; }
        public int AccountGroupId { get; set; }        
        public int SortIndex { get; set; }        
    }
}
