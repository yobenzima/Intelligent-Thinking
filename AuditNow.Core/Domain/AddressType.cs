using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Axios.Core.Domain
{
    public class AddressType : BaseEntity
    {
        public string? SortKey { get; set; }
        public string Code { get; set; } = null!;
        public string? Name { get; set; }
        public string? Description { get; set; }
        public long SyncTS { get; set; }
    }
}
