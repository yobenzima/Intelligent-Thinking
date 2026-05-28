using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class EmailLink : BaseEntity
    {
        public int LinkTypeId { get; set; }
        public string ForEntityType { get; set; } = null!;
        public int ForEntityId { get; set; }
        public int EmailId { get; set; }
        public long SyncTS { get; set; }
    }
}
