using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Axios.Core.Domain
{
    public class Attachment : BaseEntity
    {
        public string FileName { get; set; } = null!;
        public string Extension { get; set; } = null!;
        public byte[]? Data { get; set; }
        public byte[]? CheckSum { get; set; }
        public byte[]? Signature { get; set; }
        public long SyncTS { get; set; }
    }
}
